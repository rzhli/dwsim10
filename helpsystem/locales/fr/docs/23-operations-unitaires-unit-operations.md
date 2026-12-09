# Opérations unitaires (*Unit Operations*)

#### **Mélangeur**

##### Vue d’ensemble

Le mélangeur est une opération unitaire qui combine deux courants de matière ou plus en un seul courant de sortie. Il effectue des bilans de matière et d’énergie rigoureux sur toutes les alimentations connectées, en calculant la composition, la température, la pression et l’enthalpie de sortie à partir des principes fondamentaux. Le mélangeur est une unité passive. Il n’ajoute ni travail sur l’arbre, ni chaleur, ni pression, et il modélise un point de mélange adiabatique idéal.

##### Connexions

Le mélangeur accepte jusqu’à six entrées de courants de matière et produit exactement une sortie de courant de matière. Au moins une entrée et la sortie doivent être connectées pour que le calcul se poursuive.

| **Port**   | **Direction** | **Type** | **Description**                     |
|:-----------|:--------------|:---------|:------------------------------------|
| Entrée 1–6 | Entrée        | Matière  | Jusqu’à six courants d’alimentation |
| Sortie     | Sortie        | Matière  | Courant mélangé combiné             |

Connexions du mélangeur

##### Calcul

Le mélangeur résout les bilans suivants sur l’ensemble des $N$ courants d’entrée connectés, indexés par $k$ .

###### Débit massique total: {#débit-massique-total-.unnumbered}



\[
\dot{m}_{\text{out}}=\sum_{k=1}^{N}\dot{m}_{k}
\]


###### Fractions massiques des constituants (règle de mélange massique): {#fractions-massiques-des-constituants-règle-de-mélange-massique-.unnumbered}



\[
w_{i,\text{out}}=\frac{{\displaystyle \sum_{k=1}^{N}\dot{m}_{k}\,w_{i,k}}}{\dot{m}_{\text{out}}}
\]


où $w_{i,k}$ est la fraction massique du constituant $i$ dans le courant $k$ .

###### Enthalpie spécifique (bilan d’énergie, adiabatique): {#enthalpie-spécifique-bilan-dénergie-adiabatique-.unnumbered}



\[
h_{\text{out}}=\frac{{\displaystyle \sum_{k=1}^{N}\dot{m}_{k}\,h_{k}}}{\dot{m}_{\text{out}}}
\]


##### Pression de sortie (configurable par l’utilisateur)

La température de sortie et l’état de phase ne sont pas définis directement. Le courant de sortie est envoyé à un calcul de flash à la valeur calculée de $(P_{\text{out}},h_{\text{out}})$ , et le paquet de propriétés thermodynamiques détermine la température et les fractions de phases.

Lorsqu’un seul courant d’entrée a un débit non nul, la sortie est affectée directement à partir de ce courant, sans flash de mélange, ce qui améliore l’efficacité du calcul.

##### Mode de calcul de la pression (*Pressure Calculation Mode*)

Comme les courants d’entrée peuvent arriver à des pressions différentes, l’utilisateur doit choisir comment la pression de sortie est déterminée:

| **Mode** | **Description** |
|:---|:---|
| Minimum (par défaut) | La pression de sortie est égale à la plus basse pression parmi tous les courants d’entrée connectés. C’est le choix physiquement prudent, car il représente le niveau de pression auquel tous les courants peuvent coexister sans refoulement. |
| Maximum | La pression de sortie est égale à la plus haute pression parmi tous les courants d’entrée. Utile pour modéliser un point de mélange en aval d’un clapet antiretour où le courant à la plus haute pression fixe la pression du système. |
| Moyenne | La pression de sortie est la moyenne arithmétique de toutes les pressions d’entrée. Convient comme approximation lorsque les pressions d’entrée sont proches les unes des autres. |

Modes de calcul de la pression du mélangeur

##### Mode dynamique

Le mélangeur prend en charge la simulation dynamique. En mode dynamique, la pression de sortie est propagée en retour à tous les courants d’entrée (au lieu d’être déduite de ceux-ci), de sorte que les équipements amont imposent la pression. Les bilans de matière et d’énergie restent identiques à ceux du régime permanent.

#### **Diviseur**

##### Vue d’ensemble

Le diviseur répartit un seul courant de matière en deux ou trois courants de sortie. Toutes les sorties ont la même température, la même pression, la même composition et la même enthalpie spécifique que l’entrée. Le diviseur n’effectue aucune séparation de phases, aucun échange de chaleur et aucun changement de composition. C’est un dispositif de répartition de débit purement mécanique, analogue à un té de conduite ou à un collecteur.

##### Connexions

Le diviseur a une entrée de courant de matière et jusqu’à trois sorties de courants de matière. Les ports de sortie doivent être connectés dans l’ordre: le port 2 ne peut pas être utilisé tant que le port 1 n’est pas connecté, et le port 3 ne peut pas être utilisé tant que le port 2 n’est pas connecté.

| **Port** | **Direction** | **Type** | **Description**                           |
|:---------|:--------------|:---------|:------------------------------------------|
| Entrée   | Entrée        | Matière  | Courant d’alimentation unique             |
| Sortie 1 | Sortie        | Matière  | Premier courant de produit                |
| Sortie 2 | Sortie        | Matière  | Deuxième courant de produit (facultatif)  |
| Sortie 3 | Sortie        | Matière  | Troisième courant de produit (facultatif) |

Connexions du diviseur

##### Modes de fonctionnement

Le diviseur prend en charge trois modes de fonctionnement qui contrôlent la façon dont les débits de sortie sont spécifiés:

| **Mode** | **Description** |
|:---|:---|
| Taux de répartition (*Split Ratios*) (par défaut) | L’utilisateur spécifie des fractions de répartition adimensionnelles $\alpha_1, \alpha_2, \ldots$ pour chaque sortie. La somme des fractions doit valoir 1. La dernière fraction est toujours calculée automatiquement comme le complément des autres. |
| Spécification du débit massique du courant (*Stream Mass Flow Specification*) | L’utilisateur spécifie le débit massique (kg/s) des sorties 1 et (facultativement) 2. La sortie restante reçoit le complément du débit massique d’entrée. Les débits spécifiés ne doivent pas dépasser le débit massique total d’entrée. |
| Spécification du débit molaire du courant (*Stream Mole Flow Specification*) | L’utilisateur spécifie le débit molaire (kmol/s) des sorties 1 et (facultativement) 2. La sortie restante reçoit le complément du débit molaire d’entrée. Les débits spécifiés ne doivent pas dépasser le débit molaire total d’entrée. |

Modes de fonctionnement du diviseur

##### Calcul

###### Mode Taux de répartition: débits massiques de sortie {#mode-taux-de-répartition-débits-massiques-de-sortie-.unnumbered}



\[
\dot{m}_{i}=\alpha_{i}\,\dot{m}_{\text{in}},\qquad\sum_{i=1}^{n}\alpha_{i}=1
\]


La dernière fraction de répartition est toujours calculée comme le complément:



\[
\alpha_{n}=1-\sum_{i=1}^{n-1}\alpha_{i}
\]


###### Mode Spécification du débit massique du courant: {#mode-spécification-du-débit-massique-du-courant-.unnumbered}



\[
\begin{align}
\dot{m}_{1} & =\dot{m}_{\text{spec},1}\\
\dot{m}_{2} & =\dot{m}_{\text{spec},2}\quad\text{(if three outlets)}\\
\dot{m}_{n} & =\dot{m}_{\text{in}}-\sum_{i=1}^{n-1}\dot{m}_{\text{spec},i}
\end{align}
\]


avec la contrainte $\dot{m}{\text{spec},1}+\dot{m}{\text{spec},2}\leq\dot{m}_{\text{in}}$ .

###### Mode Spécification du débit molaire du courant (*Stream Mole Flow Specification*) {#mode-spécification-du-débit-molaire-du-courant-stream-mole-flow-specification-.unnumbered}

De structure identique à la spécification du débit massique, appliquée aux débits molaires $\dot{n}_{i}$ .

###### Propagation des propriétés {#propagation-des-propriétés-.unnumbered}

Pour chaque sortie $i$ , quel que soit le mode:



\[
T_{i}=T_{\text{in}},\quad P_{i}=P_{\text{in}},\quad h_{i}=h_{\text{in}},\quad x_{c,i}=x_{c,\text{in}}\;\forall c
\]


Aucun calcul de flash n’est effectué sur les courants de sortie: ils héritent à l’identique de l’état de phase et de la composition de l’entrée.

##### Spécifications des fractions de répartition

| **Propriété** | **Accès** | **Description** |
|:---|:---|:---|
| $\alpha_1$ (SR1) | Lecture/écriture | Fraction de répartition de la sortie 1 |
| $\alpha_2$ (SR2) | Lecture/écriture | Fraction de répartition de la sortie 2 (mode à trois sorties uniquement) |
| $\alpha_3$ (SR3) | Lecture seule | Complément calculé automatiquement: $1 - \alpha_1 - \alpha_2$ |

Propriétés des fractions de répartition

##### Mode dynamique

Le diviseur prend en charge la simulation dynamique. En mode dynamique, le débit d’entrée est recalculé comme la somme de tous les débits de sortie, ce qui permet aux spécifications de pression aval de piloter la répartition. La composition et les propriétés thermiques continuent de se propager de l’entrée vers toutes les sorties sans changement.

##### Contraintes et validation

Les ports de sortie doivent être connectés dans l’ordre.

Dans le mode Taux de répartition (*Split Ratios*), toutes les fractions doivent appartenir à $[0,1]$ et leur somme doit valoir 1.

Dans les modes de spécification du débit massique ou molaire, la somme des débits de sortie spécifiés ne doit pas dépasser le débit total d’entrée; la simulation génère une erreur si cette contrainte n’est pas respectée.

#### **Ballon séparateur**

##### Vue d’ensemble

Le ballon séparateur (*Separator Vessel*), aussi appelé ballon de flash, est une opération unitaire qui sépare un courant d’alimentation mélangé en ses phases vapeur et liquide selon l’équilibre thermodynamique. C’est l’un des équipements les plus courants de la simulation des procédés chimiques, et il représente les récipients où une réduction de pression ou un apport ou retrait de chaleur provoque la vaporisation ou la condensation partielle d’une alimentation, ce qui permet de recueillir séparément les phases obtenues.

Dans DWSIM, le ballon séparateur accepte jusqu’à six courants de matière d’entrée et un courant d’énergie (chaleur) facultatif. Il produit jusqu’à quatre courants de matière de sortie, un pour la phase vapeur, un ou deux pour les phases liquides et une sortie auxiliaire, ainsi qu’un courant d’énergie de sortie facultatif.

##### Modes de fonctionnement

Le ballon séparateur prend en charge deux modes de séparation de phases:

- **Séparation diphasique**: le récipient sépare l’alimentation en une phase vapeur et une seule phase liquide. C’est le mode standard de la plupart des applications de ballon de flash.

- **Séparation triphasique:** le récipient sépare l’alimentation en une phase vapeur, une phase liquide légère et une phase liquide lourde. Ce mode est utilisé lorsque deux phases liquides non miscibles se forment (par exemple, une phase aqueuse et une phase organique). Le liquide le plus léger (de plus faible masse volumique) est dirigé vers la première sortie liquide, et le liquide le plus lourd (de plus forte masse volumique) vers la deuxième sortie liquide. Si de la matière en phase solide est présente, elle est répartie proportionnellement entre les sorties liquides selon leurs rapports de débit massique respectifs.

##### Modes de calcul

Quatre modes de calcul sont disponibles, chacun définissant la façon dont les conditions d’équilibre du flash sont déterminées:

- **Adiabatique (*Adiabatic*):** le récipient fonctionne sans échange de chaleur avec l’environnement. Lorsque plusieurs courants d’entrée sont présents, ils sont mélangés et un flash pression-enthalpie (PH) est effectué aux conditions du mélange. Pour un seul courant d’entrée, les conditions de sortie sont celles de l’entrée, sans calcul d’équilibre supplémentaire.

- **Ancien (*Legacy*):** la séparation est effectuée à une température et à une pression spécifiées. L’utilisateur peut remplacer la température d’entrée, la pression d’entrée, ou les deux. Si un courant d’énergie est connecté, sa puissance thermique est ajoutée au système avant le calcul de flash.

- **Isotherme (chauffage/refroidissement)**: une quantité de chaleur spécifiée est ajoutée au système ou retirée de celui-ci à température constante. Le récipient ajuste sa pression de fonctionnement pour satisfaire le bilan d’énergie à la température donnée.

- **Isobare (chauffage/refroidissement):** une quantité de chaleur spécifiée est ajoutée au système ou retirée de celui-ci à pression constante. Le récipient ajuste sa température de fonctionnement pour satisfaire le bilan d’énergie à la pression donnée.

##### Gestion de la pression d’entrée

Lorsque plusieurs courants d’entrée sont connectés, le récipient doit déterminer une seule pression de fonctionnement pour le calcul de flash. Trois options sont disponibles:

- **Minimum (par défaut)**: utilise la plus basse pression parmi tous les courants d’entrée connectés.

- **Maximum:** utilise la plus haute pression parmi tous les courants d’entrée connectés.

- **Moyen (*Average*):** utilise la moyenne arithmétique des pressions de tous les courants d’entrée.

##### Transfert de chaleur et courants d’énergie (*Energy Streams*)

Un courant d’énergie d’entrée facultatif peut être connecté pour fournir de la chaleur au récipient ou en retirer. De plus, une option de bilan thermique rigoureux est disponible, qui tient compte du transfert de chaleur à travers les parois du récipient, y compris la conductivité thermique du matériau de la paroi, les couches d’isolation, la température ambiante et, éventuellement, le rayonnement solaire. Lorsqu’elle est activée, le bilan thermique rigoureux calcule les coefficients de transfert thermique interne et externe et ajuste en conséquence le bilan d’énergie du récipient.

##### Dimensionnement du récipient

Le ballon séparateur (*Separator Vessel*) comprend des calculs de dimensionnement intégrés pour les orientations verticale et horizontale. La routine de dimensionnement estime le diamètre et la longueur (ou la hauteur) du récipient d’après la vitesse de désengagement de la vapeur, qui est fonction de l’écart de masse volumique entre le liquide et la vapeur. Les principaux paramètres de dimensionnement sont:

- **Rapport de dimensions:** le rapport longueur/diamètre (par défaut: 3).

- **Facteur de surcapacité (*Surge Factor*):** un multiplicateur de surdimensionnement appliqué au volume calculé (par défaut: 1.2).

- **Temps de séjour (*Residence Time*):** le temps de séjour du liquide requis, en secondes (par défaut: 5 s).

- **Épaisseur de la paroi (*Wall Thickness*):** l’épaisseur de la virole du récipient, en mètres (par défaut: 0.01 m).

- **Matériau de la paroi (*Wall Material*):** les options comprennent Acier, Acier au carbone (*Carbon Steel*), Fonte (*Cast Iron*), Acier inoxydable (*Stainless Steel*) et Cuivre commercial (*Commercial Copper*).

- **Type de fond (*Head Type*):** la géométrie du fond du récipient, comme ellipsoïdal (2:1), hémisphérique ou torisphérique (ASME F&D).

Les diamètres des tubulures d’entrée, de sortie de vapeur et de sortie de liquide sont aussi estimés d’après des contraintes de vitesse.

##### Mode dynamique

Le ballon séparateur (*Separator Vessel*) prend en charge la simulation dynamique (dépendante du temps). En mode dynamique, le récipient suit au cours du temps la rétention de liquide et de vapeur à l’intérieur du récipient, et le niveau de liquide change lorsque les débits d’entrée et de sortie varient. Les principaux paramètres dynamiques comprennent le volume du récipient, le niveau de liquide, la pression de fonctionnement et une contrainte de pression minimale. Le contenu du récipient peut être initialisé à partir d’un courant d’entrée ou remis à vide au début d’une exécution dynamique.

#### Soupape de sûreté (soupape de sûreté de pression / soupape de décharge) {#soupape-de-sûreté-soupape-de-sûreté-de-pression-soupape-de-décharge}

##### Vue d’ensemble

La soupape de sûreté, aussi appelée soupape de sûreté de pression (PSV) ou soupape de décharge, est une opération unitaire conçue pour les simulations dynamiques. Elle modélise un dispositif de décharge de pression à ressort destiné à protéger les équipements sous pression (comme les ballons séparateurs, les conduites, les réservoirs et les réacteurs) contre le dépassement des limites de pression de fonctionnement sûres. Lorsque la pression d’entrée dépasse une consigne définie par l’utilisateur, la soupape s’ouvre progressivement et laisse le fluide s’écouler jusqu’à ce que la pression soit relâchée. Lorsque la pression retombe sous la consigne, la soupape se ferme.

Dans DWSIM, la soupape de sûreté est classée comme changeur de pression et utilise le préfixe de nom « PSV- ». Elle se connecte à l’équipement sous pression côté entrée et à un collecteur de décharge, un ballon de purge ou l’atmosphère côté sortie. Comme elle est conçue spécialement pour la simulation dynamique, sa méthode Calculate en régime permanent n’effectue aucun calcul: la soupape ne s’active que pendant les exécutions de l’intégrateur dynamique.

##### Connexions

La soupape de sûreté a deux ports de connexion:

| **Port** | **Direction** | **Description** |
|:---|:---|:---|
| Entrée | Entrée | Connectée à l’équipement sous pression (récipient, conduite, etc.) |
| Sortie | Sortie | Connectée à la destination de la décharge (système de purge, torche, atmosphère) |

Ports de connexion de la soupape de sûreté

Les courants d’entrée et de sortie doivent tous deux avoir leur type de spécification dynamique réglé sur Pression pour que la soupape fonctionne correctement pendant la simulation dynamique.

##### Consignes de pression

Deux seuils de pression gouvernent le comportement de la soupape:

- **Pression de consigne (*Set Point Pressure*):** la pression à laquelle la soupape commence à s’ouvrir. En dessous de cette pression, la soupape reste entièrement fermée et aucun débit ne la traverse.

- **Pression d’ouverture complète:** la pression à laquelle la soupape atteint son ouverture maximale. Entre la consigne et cette valeur, l’ouverture de la soupape varie de façon continue.

Le pourcentage d’ouverture de la soupape est calculé par:



\[
\text{Opening} (\%) = \frac{P_{\text{inlet}} - P_{\text{set point}}}{P_{\text{fully opened}} - P_{\text{set point}}}
\]


Cette valeur est limitée entre 0% (entièrement fermée) et 100% (entièrement ouverte), ce qui donne une action modulante plutôt qu’un simple comportement tout ou rien.

| **Lettre** | **Section (in<sup>2</sup>)** | **Section (cm<sup>2</sup>)** |
|:-----------|-----------------------------:|-----------------------------:|
| D          |                         0.11 |                         0.71 |
| E          |                         0.20 |                         1.26 |
| F          |                         0.31 |                         1.98 |
| G          |                         0.50 |                         3.24 |
| H          |                         0.79 |                         5.06 |
| J          |                         1.29 |                         8.30 |
| K          |                         1.84 |                        11.85 |
| L          |                         2.85 |                        18.40 |
| M          |                         3.60 |                        23.23 |
| N          |                         4.34 |                        28.00 |
| P          |                         6.38 |                        41.16 |
| Q          |                        11.05 |                        71.29 |
| R          |                        16.00 |                       103.22 |
| T          |                        26.00 |                       167.74 |

Tailles d’orifice normalisées (*Standard Orifice*) API 526

##### Coefficients de correction (*Correction Coefficients*)

Trois coefficients adimensionnels permettent à l’utilisateur de tenir compte des écarts réels par rapport à l’écoulement idéal dans une tuyère:

- **Coefficient de décharge (*Discharge Coefficient*) ( $K_{d}$ ):** tient compte des pertes dues à la géométrie réelle de la soupape par rapport à une tuyère idéale. Par défaut: 1.0.

- **Coefficient de contre-pression (*Back Pressure Coefficient*) ( $K_{b}$ ):** corrige l’effet de la pression aval (contre-pression) sur la capacité de décharge de la soupape, ce qui est particulièrement important pour les soupapes à soufflet équilibré ou pilotées. Par défaut: 1.0.

- **Coefficient de viscosité (*Viscosity Coefficient*) ( $K_{v}$ ):** corrige l’effet de la viscosité du fluide sur l’écoulement à travers l’orifice, ce qui concerne les liquides très visqueux. Par défaut: 1.0.

##### Courbes caractéristiques de la soupape

La relation entre le pourcentage d’ouverture de la soupape et son coefficient de débit effectif ( $K_{v}/K_{v,\text{max}}$ ) peut être configurée avec l’un des cinq types de caractéristique suivants:

- **Linéaire (*Linear*):** le coefficient de débit est directement proportionnel au pourcentage d’ouverture. C’est le type par défaut.

- **Égal pourcentage (*Equal Percentage*):** le coefficient de débit suit une courbe exponentielle, qui produit de petites variations de débit aux faibles ouvertures et de grandes variations près de l’ouverture complète. Un paramètre caractéristique contrôle la forme de la courbe.

- **Ouverture rapide (*Quick Opening*):** le coefficient de débit suit une courbe en racine carrée, qui produit une forte augmentation initiale du débit aux faibles ouvertures, puis qui s’atténue à mesure que la soupape s’ouvre davantage.

- **Expression définie par l’utilisateur (*User-Defined Expression*):** une expression mathématique est évaluée à l’exécution. La variable $OP$ représente le pourcentage d’ouverture (0–100), et les fonctions mathématiques standard sont disponibles.

- **Table de données (*Data Table*):** l’utilisateur fournit une table de couples pourcentage d’ouverture et pourcentage de $K_{v}/K_{v,\text{max}}$ , et la soupape interpole entre eux pendant la simulation.

Les équations correspondantes sont:



\[
K_{vc} = \frac{OP}{100} \quad \text{(Linear)}
\]




\[
K_{vc} = R^{\left(\frac{OP}{100} - 1\right)} \quad \text{(Equal Percentage, where } R \text{ is the characteristic parameter)}
\]




\[
K_{vc} = \sqrt{\frac{OP}{100}} \quad \text{(Quick Opening)}
\]


##### Calcul du débit

À chaque pas de temps dynamique, la soupape détermine le débit massique à travers l’orifice d’après la phase du fluide d’entrée.

- **Écoulement de vapeur (gaz)**: la soupape vérifie d’abord si l’écoulement est critique (sonique) en comparant le rapport de pression sortie/entrée au rapport de pression critique:



\[
r_c = \left(\frac{2}{\gamma + 1}\right)^{\frac{\gamma}{\gamma - 1}}
\]


où $\gamma=C_{p}/C_{v}$ est le rapport des capacités calorifiques du gaz.

- **Écoulement critique** (*Choked flow*) (lorsque $P_{2}/P_{1}\geq r_{c}$ ):



\[
\dot{m} = A \cdot K_{vc} \cdot K_d \cdot K_b \cdot
\sqrt{\frac{P_1 \cdot \gamma}{v_1} \cdot
\left(\frac{2}{\gamma + 1}\right)^{\frac{\gamma - 1}{\gamma + 1}}}
\]


- **Écoulement non critique** (lorsque $P_{2}/P_{1}<r_{c}$ ):



\[
\dot{m} = A \cdot K_{vc} \cdot K_d \cdot
\sqrt{\frac{P_1}{v_1} \cdot \frac{2\gamma}{\gamma + 1} \cdot
\left[\left(\frac{P_2}{P_1}\right)^{\frac{2}{\gamma}} -
\left(\frac{P_2}{P_1}\right)^{\frac{\gamma + 1}{\gamma}}\right]}
\]


- **Écoulement de liquide:**



\[
\dot{m} = A \cdot K_{vc} \cdot K_d \cdot K_v \cdot
\sqrt{2 \cdot (P_1 - P_2) \cdot \rho}
\]


où $A$ est la section de l’orifice, $P_{1}$ et $P_{2}$ sont les pressions d’entrée et de sortie, $v_{1}$ est le volume massique à l’entrée, et \$\rho\$ est la masse volumique du liquide à l’entrée.

La détente à travers la soupape est traitée comme isenthalpique: l’enthalpie du courant de sortie est égale à celle du courant d’entrée, et la composition du fluide est conservée sans changement.

**Remarque:** l’écoulement diphasique (mélange vapeur-liquide) à travers la soupape n’est actuellement pas pris en charge. Si la fraction de vapeur à l’entrée est comprise entre 0.01 et 0.99, le calcul génère une erreur.

##### Récapitulatif des spécifications principales

| **Propriété** | **Description** | **Par défaut** |
|:---|:---|:--:|
| Pression de consigne | Pression à laquelle la soupape commence à s’ouvrir | 0 Pa |
| Pression d’ouverture complète | Pression à laquelle la soupape est ouverte à 100% | 0 Pa |
| Section de l’orifice | Section d’écoulement effective de la tuyère de la soupape | 0.71 cm<sup>2</sup> (lettre D) |
| Coefficient de décharge ($K_d$) | Correction des pertes d’écoulement géométriques | 1.0 |
| Coefficient de contre-pression ($K_b$) | Correction de la pression aval | 1.0 |
| Coefficient de viscosité ($K_v$) | Correction de la viscosité du fluide | 1.0 |
| Type de caractéristique | Courbe de relation ouverture-$K_v$ | Linéaire |

Spécifications principales de la soupape de sûreté

##### Remarques d’utilisation

- La soupape de sûreté n’est active que pendant les exécutions de simulation dynamique. En régime permanent, elle n’effectue aucun calcul.

- Connectez le port d’entrée à une opération unitaire sous pression (ballon séparateur, segment de conduite, réservoir) et la sortie à la destination de la décharge.

- Les deux courants connectés doivent utiliser le type de spécification dynamique **Pression** (*Pressure*).

- Réglez la pression de consigne sur la pression de service maximale admissible (MAWP) de l’équipement ou sur le seuil de décharge souhaité, et la pression d’ouverture complète sur la pression d’accumulation (généralement 10–21% au-dessus de la consigne, selon les codes applicables).

- Sélectionnez la taille d’orifice API 526 appropriée ou utilisez l’utilitaire de dimensionnement de PSV intégré pour déterminer la section d’orifice correcte pour votre scénario.

- Ajustez les coefficients de correction d’après les données du fabricant de la soupape ou la norme applicable (API 520/521).

##### Section de l’orifice (*Orifice Area*)

La section de l’orifice définit la section d’écoulement effective de la soupape lorsqu’elle est entièrement ouverte. L’utilisateur peut saisir une valeur personnalisée ou choisir parmi un ensemble de lettres d’orifice normalisées API 526:

#### **Réservoir**

Dans DWSIM, le modèle de réservoir (*Tank*) applique une perte de charge spécifiée par l’utilisateur au fluide de procédé à température constante (fonctionnement adiabatique).

###### *Paramètres d’entrée* {#paramètres-dentrée-.unnumbered}

- Perte de charge: différence de pression entre les courants de sortie et d’entrée.

###### *Méthode de calcul* {#méthode-de-calcul-.unnumbered}

La pression de sortie est calculée comme la pression d’entrée moins la perte de charge spécifiée. La température est supposée constante (pas d’échange de chaleur). Un flash TP est ensuite effectué aux conditions de sortie pour déterminer la répartition des phases et les propriétés thermodynamiques du courant de sortie.

###### *Paramètres de sortie* {#paramètres-de-sortie-1-.unnumbered}

Cet objet n’a aucun paramètre de sortie.

#### **Segment de conduite**

L’opération unitaire segment de conduite (*Pipe Segment*) modélise l’écoulement monophasique et diphasique d’un fluide dans des réseaux de tuyauterie, en calculant la perte de charge et le transfert de chaleur sur la longueur de la conduite. Plusieurs corrélations de perte de charge très utilisées sont disponibles (voir ci-dessous). Le profil thermique peut être calculé de façon rigoureuse en spécifiant des coefficients de transfert thermique et les conditions ambiantes. En combinant plusieurs segments de conduite avec l’opération logique Recyclage, on peut modéliser des réseaux de tuyauterie complexes (par exemple, des réseaux de distribution d’eau).

La conduite est subdivisée en sections, dont chacune peut représenter un tube droit, un raccord (vanne, coude, té, etc.) ou un changement d’élévation. Chaque section est en outre discrétisée en un nombre d’incréments spécifié par l’utilisateur pour l’intégration numérique des profils de pression et de température.

###### *Paramètres d’entrée* {#paramètres-dentrée-1-.unnumbered}

- Profil hydraulique: l’éditeur de profil hydraulique de la conduite permet à l’utilisateur de définir le type de chaque section (tube droit, raccord, etc.), le nombre d’incréments de calcul, le matériau de la conduite, la longueur, le changement d’élévation, les diamètres interne et externe et, pour une section droite, son azimut en plan.

- Corrélation de perte de charge: sélectionnez le modèle à utiliser pour le calcul de la perte de charge dans le segment de conduite.

- Profil thermique: dans l’éditeur de profil thermique, il est possible de définir comment le profil de température dans la conduite doit être calculé. Les configurations de cette fenêtre sont valables pour **tout** le segment de conduite. Les modifications sont enregistrées automatiquement.

###### *Tracé du parcours en 2.5D* {#tracé-du-parcours-en-2.5d-.unnumbered}

Le bouton Dessiner en 2.5D de l’éditeur de profil hydraulique ouvre le parcours de la conduite dans une vue 2.5D, dans les interfaces classique et multiplateforme. La vue fonctionne comme le Plant Designer du réseau de conduites (Pipe Network): chaque section droite est un tronçon qui commence là où le précédent se termine, sa longueur et son changement d’élévation fixent sa portée et sa montée, et son azimut fixe son cap en plan, en degrés depuis l’est (+X) vers le nord (+Y). Les raccords se trouvent aux points entre les tronçons, et la vue les dessine dans le plan de la conduite comme le fait un isométrique de tuyauterie: les tiges de vanne pointent vers le haut, les coudes arrondissent leurs angles, et les réductions, les tés, les orifices, l’entrée et la sortie ont des symboles qui leur sont propres. Le calcul ne lit pas l’azimut, de sorte que le parcours en plan ne change pas les résultats.

Avec l’outil de conduite, l’utilisateur trace le parcours sur une grille de cubes, un coin par clic, et les commandes Niveau, Pas, Magnétisme et d’axes fonctionnent comme dans le Plant Designer. Lorsqu’un raccord est choisi dans la zone Raccord, un clic sur un point l’y place. Les zones de conduite et de matériau définissent la taille et le matériau de paroi des tronçons que l’utilisateur trace ensuite, et des tronçons sélectionnés. Appliquer au profil (*Apply to Profile*) réécrit le dessin dans le profil sous forme de sections, dans l’ordre à partir de l’entrée, et l’éditeur les affiche aussitôt. Si Coudes aux nouveaux angles est coché, Appliquer au profil ajoute aussi un coude à chaque nouvel angle qui n’a pas de coude. Lorsqu’une section provient du profil, elle conserve ses incréments, sa rugosité et la conductivité de sa paroi. Lire le profil (*Read Profile*) redessine le profil, et Lire le profil comme Fermer demandent confirmation avant d’abandonner des modifications que l’utilisateur n’a pas encore appliquées.

Lorsque Élévations est activé, la vue marque chaque tronçon de conduite de niveau situé au-dessus ou en dessous du niveau 0 par une ligne en tirets jusqu’au niveau 0 et par son élévation par rapport à celui-ci, par exemple EL +5.00 m. Le niveau 0 est la hauteur de l’entrée. Étiquettes affiche les noms des raccords, Tailles ajoute les tailles de conduite, et Exporter en PNG (*Export PNG*) enregistre la vue sous forme d’image.

Le profil conserve aussi le point où la conduite commence dans l’usine. Lorsque l’assistant Importer un segment de conduite depuis un isométrique de tuyauterie (*Import Pipe Segment from Piping Isometric*) ou le réseau de conduites (*Pipe Network*) écrit un profil, il donne à chaque tronçon son azimut et au profil son point de départ, de sorte que la vue 2.5D et le modèle 3D dessinent la conduite là où l’isométrique ou le réseau la place.




![Le parcours d’un segment de conduite dans la vue 2.5D de l’interface classique, avec ses vannes à opercule, ses clapets et ses vannes à boisseau sphérique, les coudes à ses angles et l’élévation de son tronçon supérieur.](images/screens_pipe/route_designer.png)

*Le parcours d’un segment de conduite dans la vue 2.5D de l’interface classique, avec ses vannes à opercule, ses clapets et ses vannes à boisseau sphérique, les coudes à ses angles et l’élévation de son tronçon supérieur.*



###### *Méthode de calcul* {#méthode-de-calcul-1-.unnumbered}

Le segment de conduite est résolu par une progression incrémentale sur la longueur de la conduite, avec des bilans de matière et d’énergie couplés à chaque incrément. L’algorithme utilise trois boucles d’itération imbriquées: la boucle externe avance d’incrément en incrément, la boucle intermédiaire fait converger la température et la boucle interne fait converger la pression. La procédure à chaque incrément est la suivante:

1.  La température et la pression d’entrée servent à estimer la pression et la température de sortie de l’incrément.

2.  Les propriétés du fluide sont évaluées à la moyenne arithmétique des conditions d’entrée et des conditions de sortie estimées.

3.  Les propriétés calculées et la pression d’entrée servent à calculer la perte de charge. Avec celle-ci, la pression de sortie est calculée.

4.  La pression de sortie calculée est comparée à l’estimation initiale; si l’écart dépasse la tolérance de convergence, l’estimation est mise à jour et les étapes 2–3 sont répétées.

5.  Une fois la boucle interne convergée, la température de sortie est calculée. Si le coefficient global de transfert de chaleur (U) a été donné, la température de sortie est calculée à partir de l’équation suivante:\


\[
Q=UA\Delta T_{ml}
\]


    \
    où: $Q$ = chaleur transférée, $A$ = surface d’échange thermique (surface externe) et $\Delta T_{ml}$ = différence de température moyenne logarithmique.

6.  La température calculée est comparée à celle estimée, et si leur écart dépasse la tolérance spécifiée, une nouvelle température est estimée et de nouvelles propriétés sont calculées (retour à l’étape 2).

7.  Une fois que la pression et la température ont toutes deux convergé dans leurs tolérances respectives, les conditions de sortie calculées deviennent les conditions d’entrée de l’incrément suivant, et la procédure se répète.

###### *Paramètres de sortie* {#paramètres-de-sortie-2-.unnumbered}

- Delta-T: variation de température dans le segment de conduite.

- Delta-P: variation de pression dans le segment de conduite.

- Chaleur échangée: quantité de chaleur échangée avec l’environnement, ou perdue par frottement dans les parois de la conduite.

- Résultats (tableau): les résultats sont affichés section par section dans un tableau.

- Résultats (graphique): un graphique montre les profils de température, de pression, de rétention de liquide, de vitesse et de chaleur échangée.

##### Description des méthodes de calcul

###### Bilan de matière et de chaleur

Pour chaque section de chaque segment, procédez comme suit:







Étape 1 Lire les propriétés du fluide qui entre dans la section

Étape 2 Pour le calcul de la viscosité d’une émulsion:





\[
\phi=\frac{Q_{l1}}{Q_{l1}+Q_{l2}}
\]




\[
\eta_{lh}=\eta_{l1}\exp\left[3.6\left(1-\phi\right)\right]
\]




\[
\eta_{ll}=\eta_{l2}\left(1+2.5\phi\frac{\left(\eta_{l1}+0.4\eta_{l2}\right)}{\left(\eta_{l1}+\eta_{l2}\right)}\right)
\]




\[
\begin{align}
\phi & >0.5:\eta_{liq}=\eta_{lh}\\
\phi & <0.33:\eta_{liq}=\eta_{ll}\\
0.33<\phi & <0.5:\eta_{liq}=\frac{\phi-0.33}{0.17}\eta_{lh}+\left(1-\frac{\phi-0.33}{0.17}\right)\eta_{ll}
\end{align}
\]








Étape 3 Pour le calcul de la viscosité d’une suspension:





\[
\phi_{s}=\frac{Q_{s}}{Q_{l}+Q_{s}}
\]




\[
\eta_{r}=1+3\frac{\phi_{s}}{1-\frac{\phi_{s}}{0.52}}
\]




\[
\eta_{slurry}=\eta_{liq}\times\eta_{r}
\]








Étape 4 Démarrer le bilan thermique de la section, avec une estimation initiale de $T_{2}$ :





\[
T_{ext}>T_{1}:T_{2}=1.005T_{1}
\]




\[
T_{ext}<T_{1}:T_{2}=\nicefrac{T_{1}}{1.005}
\]








Étape 5 La boucle de convergence de la température commence

Étape 6 Calculer la perte de charge de la section avec les modèles de Beggs-Brill (), de Lockhart-Martinelli () ou de Petalas-Aziz (). Le calcul utilise par défaut la corrélation de Darcy-Weisbach pour les fluides monophasiques:





\[
\Delta P_{f}=f\frac{Lv^{2}}{2gD}
\]




\[
\begin{align}
Re & <2100:f=\frac{64}{Re}\\
Re & >4000:f=\log\left[\frac{\left(\frac{k}{D}\right)}{2.8257}^{1.1096}+\left(\frac{5.8506}{Re}\right)^{0.8961}\right]\\
2100\leq Re & \leq4000:f=8\left(\frac{\left(\frac{8}{Re}\right)^{12}}{\left(\left(2.457\log\left(\frac{1}{\left(\frac{7}{Re}\right)^{0.9}+0.27\frac{\varepsilon}{D}}\right)^{16}\right)+\left(\frac{37530}{Re}\right)^{16}\right)^{1.5}}\right)^{\frac{1}{12}}
\end{align}
\]




\[
\Delta P_{h}=9.8\rho\sin\left(\arcsin\left(\frac{\Delta h}{L}\right)\right)L
\]




\[
\Delta P_{t}=\Delta P_{h}+\Delta P_{f}
\]








Étape 7 Calculer la pression de sortie $P_{2}$ et la comparer au calcul précédent. Après 3 itérations sur la pression, accélérer la convergence avec une procédure de la sécante:





\[
P_{2}=P_{1}-\Delta P_{t}
\]




\[
n_{iterations,P}>3:P_{2}=P_{2}-f_{P}\frac{P_{2}-P_{2,i-1}}{f_{P}-f_{P,i-1}}
\]


où



\[
f_{P}=P_{2}-P_{2,i-1}
\]




\[
f_{P,i-1}=P_{2,i-1}-P_{2,i-2}
\]








Étape 8 Calculer le coefficient global de transfert de chaleur (*Overall Heat Transfer Coefficient*) ( $U$ )



Si $U$ a été défini par l’utilisateur, lire la valeur directement dans la saisie. Sinon, la calculer avec



\[
\frac{1}{U}=\frac{1}{h_{i}}+\frac{D_{i}}{\log\left(\frac{D_{e}}{D_{i}}\right)k_{wall}}+\frac{D_{e}}{\ln\left(\frac{D_{e}+2L_{ins}}{D_{e}}\right)k_{ins}}+\frac{D_{i}}{\left(D_{e}+2L_{ins}\right)h_{e}}
\]




\[
h_{i}=\frac{k_{fluid}}{D_{i}}\frac{f}{8}\left(Re-1000\right)\frac{Pr}{1+12.7\sqrt{\frac{f}{8}}\left(Pr^{2/3}-1\right)}
\]




\[
h_{e}=0.25\frac{k_{fluid,e}}{D_{e}}Re^{0.6}Pr^{0.38}
\]








Étape 9 Calculer la chaleur échangée (*Heat Exchanged*) ( $Q$ )





\[
\Delta Q=\frac{\left(T_{2}-T_{1}\right)}{\ln\left(\frac{T_{ext}-T_{1}}{T_{ext}-T_{2}}\right)}UA
\]




\[
A=\pi D_{e}L
\]


Si le rayonnement solaire (*Solar Irradiation*) est inclus, alors



\[
\Delta Q=\Delta Q+Q_{solar}
\]




\[
Q_{solar}=\frac{S_{r}}{t_{flux}}A
\]




\[
t_{flux}=\pi\frac{D_{e}^{2}}{4}L\left(Q_{v}+Q_{l}+Q_{s}\right)
\]


$Q_{v}$ , $Q_{l}$ et $Q_{s}$ sont respectivement les débits volumiques de vapeur, de liquide et de solide.







Étape 8 Calculer la température de sortie $T_{2}$ et la comparer au calcul précédent:





\[
f_{T}=T_{2}-T_{2,i-1}
\]


Si $f_{T}$ est inférieur à la tolérance de convergence, la température a convergé et l’algorithme passe à la section suivante. Sinon, calculer les nouvelles propriétés moyennes du fluide avec $P_{avg}=\frac{\left(P_{1}-P_{2}\right)}{2}$ et $T_{avg}=\frac{\left(T_{1}-T_{2}\right)}{2}$ et retourner à l’étape 2.

#### **Vanne**

La vanne modélise un processus de laminage isenthalpique: le fluide subit une réduction de pression à enthalpie constante, et la température de sortie et l’état de phase sont déterminés par un flash pression–enthalpie (PH) à la pression réduite.

###### *Paramètres d’entrée* {#paramètres-dentrée-2-.unnumbered}

- Perte de charge: différence de pression entre les courants de sortie et d’entrée.

###### *Méthode de calcul* {#méthode-de-calcul-2-.unnumbered}

La pression de sortie est calculée comme la pression d’entrée moins la perte de charge spécifiée. Un flash pression–enthalpie (PH) à la pression de sortie et à l’enthalpie d’entrée détermine alors la température de sortie et l’état de phase. Comme le processus est isenthalpique, la température de sortie est généralement égale ou inférieure à la température d’entrée (refroidissement de Joule–Thomson), sauf pour les fluides dont le coefficient de Joule–Thomson est négatif aux conditions de fonctionnement.

###### *Paramètres de sortie* {#paramètres-de-sortie-3-.unnumbered}

- Delta-T: chute de température observée dans le processus de détente de la vanne.

##### Types de relation entre l’ouverture (OP) et le coefficient de débit (Kv\[Cv\])

- **Linéaire**



\[
K_{V}=K_{Vmax}\times OP
\]


- **Ouverture rapide**



\[
K_{V}=K_{Vmax}\times\sqrt{OP}
\]


- **Égal pourcentage**



\[
K_{V}=K_{Vmax}\times R^{OP-1}
\]


où $R$ est le paramètre caractéristique (plage: 20 - 50)

- **Expression définie par l’utilisateur**



\[
K_{V}=K_{Vmax}\times f(OP)
\]


- **Table de données**

La valeur réelle du coefficient de débit est déterminée par interpolation des données d’une table définie par l’utilisateur.

#### **Pompe**

La pompe augmente la pression d’un courant liquide en convertissant le travail sur l’arbre en énergie hydraulique. Le travail idéal (isentropique) est corrigé par un rendement adiabatique spécifié par l’utilisateur afin de tenir compte des irréversibilités (frottements, pertes de recirculation, etc.).

###### *Modes de calcul* {#modes-de-calcul-1-.unnumbered}

Le mode de calcul décide quelles valeurs l’utilisateur spécifie et lesquelles la pompe calcule.

- Élévation de pression (*Pressure Increase*): l’élévation de pression est spécifiée; la pression de sortie, la puissance et la température de sortie sont calculées.

- Pression de sortie (*Outlet Pressure*): la pression de refoulement est spécifiée; le reste en découle comme dans le mode précédent.

- Puissance: la puissance sur l’arbre est spécifiée; l’élévation de pression est calculée.

- Courant d’énergie (*Energy Stream*): comme dans le mode Puissance, la puissance étant lue dans le courant d’énergie connecté à la pompe.

- Courbes caractéristiques (*Performance Curves*): le point de fonctionnement est lu sur les courbes de hauteur, de rendement, de puissance et de NPSHr (voir ci-dessous).

- Déplacement positif: le débit provient de la cylindrée, de la vitesse et du rendement volumétrique (voir ci-dessous).

###### *Paramètres d’entrée* {#paramètres-dentrée-3-.unnumbered}

- Rendement (%): rendement adiabatique de la pompe. Il est utilisé dans tous les modes, sauf Courbes caractéristiques avec une courbe de rendement.

- Élévation de pression, Pression de sortie ou Puissance: la spécification du mode sélectionné.

- Courbes caractéristiques: les courbes et la vitesse de fonctionnement.

- Déplacement positif: la cylindrée par tour, le rendement volumétrique, le réglage de la soupape de décharge, la vitesse de fonctionnement et la pression de sortie.

###### *Méthode de calcul* {#méthode-de-calcul-3-.unnumbered}

Dans les modes Élévation de pression et Pression de sortie, la pression de refoulement est connue:



\[
P_{2}=P_{1}+\Delta P
\]


La puissance sur l’arbre et l’enthalpie de sortie découlent de l’élévation de pression, de la masse volumique du liquide à l’entrée et du rendement:



\[
Pot=\frac{W\,\Delta P}{\rho\,\eta}
\]




\[
H_{2}=H_{1}+\frac{Pot}{W}
\]


Le travail perdu à cause du rendement reste dans le liquide sous forme de chaleur, si bien que la sortie est légèrement plus chaude que l’entrée. La température de sortie provient d’un flash PH à $P_{2}$ et $H_{2}$ .

Dans les modes Puissance et Courant d’énergie, la puissance est connue et l’élévation de pression est calculée. La partie efficace de la puissance élève la pression, et toute la puissance parvient au liquide sous forme d’enthalpie, le reste sous forme de chaleur, comme dans les deux autres modes:



\[
P_{2}=P_{1}+\frac{\rho\,\eta\,Pot}{W}
\]




\[
H_{2}=H_{1}+\frac{Pot}{W}
\]


La température de sortie provient de nouveau d’un flash PH. La NPSH disponible est calculée à partir de la pression de bulle de l’alimentation à la température d’entrée:



\[
NPSH_{a}=\frac{P_{1}-P_{bub}\left(T_{1}\right)}{\rho\,g}
\]


où:







$Pot$ puissance sur l’arbre

$W$ débit massique

$\rho$ masse volumique du liquide à l’entrée

$\eta$ rendement de la pompe

$H_{1},H_{2}$ enthalpie spécifique d’entrée et de sortie

$P_{1},P_{2}$ pression d’entrée et de sortie

$P_{bub}$ pression de bulle de l’alimentation

$g$ accélération de la pesanteur



###### *Paramètres de sortie* {#paramètres-de-sortie-4-.unnumbered}

- Élévation de pression et Pression de sortie, lorsqu’elles ne sont pas la spécification.

- Puissance requise (*Power Required*): puissance sur l’arbre.

- Écart de température (*Temperature Difference*): élévation de température du liquide.

- Hauteur manométrique: élévation de pression exprimée en hauteur de liquide.

- NPSH disponible (*Available NPSH*).

###### *Courbes caractéristiques* {#courbes-caractéristiques-.unnumbered}

Dans le mode de calcul Courbes caractéristiques (*Performance Curves*), la pompe est décrite par ses courbes mesurées plutôt que par un rendement fixe: hauteur, puissance, rendement et NPSHr en fonction du débit, chacune sous forme de table de points avec ses propres unités, modifiable dans l’éditeur de courbes de l’une ou l’autre interface. La courbe de hauteur est obligatoire; lorsque la courbe de rendement est désactivée, la pompe revient au rendement saisi dans l’éditeur, et lorsque la courbe de puissance est désactivée, la puissance découle de la hauteur et du rendement. La pompe refuse d’extrapoler: un débit situé en dehors de la plage d’une courbe est signalé comme une erreur au lieu d’être deviné.

Une pompe entraînée par un variateur de fréquence fonctionne à une vitesse différente de celle à laquelle ses courbes ont été mesurées. Le champ Vitesse de fonctionnement (*Operating Speed*) définit cette vitesse; si on le laisse à zéro, la pompe fonctionne à la vitesse de ses courbes. Lorsque la pompe n’a qu’un seul jeu de courbes, les autres vitesses sont couvertes par les lois de similitude: le point de fonctionnement est lu au débit divisé par le rapport de vitesses, la hauteur et le NPSHr sont mis à l’échelle par le carré de ce rapport, la puissance par son cube, et le rendement est considéré comme invariant le long de la parabole de similitude. C’est la bonne approximation pour une pompe ayant une seule courbe publiée.

Un fabricant publie généralement un jeu de données pour une pompe à fréquence variable: un jeu de courbes par vitesse mesurée. L’éditeur de courbes accepte un nombre quelconque de jeux, chacun repéré par la vitesse à laquelle il a été mesuré et étiqueté avec la fréquence d’alimentation qui entraînerait la pompe à cette vitesse, laquelle découle de la fréquence donnée pour la vitesse de référence. Entre deux vitesses mesurées, la pompe lit le point de fonctionnement sur les deux jeux au débit réel et interpole linéairement entre les deux lectures, si bien que le rendement et le NPSHr mesurés sont suivis au lieu d’être supposés. Au-dessus de la vitesse mesurée la plus élevée ou en dessous de la plus basse, le jeu le plus proche est mis à l’échelle avec les lois de similitude et le journal du schéma de procédé indique que les courbes ont été extrapolées. Les jeux sont enregistrés avec la simulation, et l’éditeur de courbes classique exporte et importe l’ensemble du jeu de données sous forme de fichier JSON.

###### *Déplacement positif* {#déplacement-positif-.unnumbered}

Une pompe doseuse, de dosage ou à piston est l’opposé d’une pompe centrifuge: elle délivre le volume qu’elle balaie par tour, multiplié par sa vitesse et son rendement volumétrique, si bien que le débit est linéaire en fonction de la rotation et ne dépend pas de la pression de refoulement. Le mode de calcul Déplacement positif modélise la machine de cette façon. La cylindrée, le rendement volumétrique et le réglage de décharge sont saisis avec les autres données de la pompe; la pression au refoulement est celle qu’impose la ligne, limitée par le réglage de décharge, qui représente la soupape de décharge dont toute machine de ce type a besoin. La puissance sur l’arbre découle du débit délivré, de l’élévation de pression et du rendement de la pompe.

Les débits volumique et massique délivrés sont rapportés comme propriétés de la pompe, et le journal du schéma de procédé signale lorsque le courant d’alimentation apporte un débit différent de celui que la pompe déplace, ce qui, dans une installation réelle, est ce qu’absorbent l’accumulateur d’aspiration ou la soupape de décharge. En mode dynamique, la machine joue le rôle de source de débit de sa ligne: le débit délivré suit la vitesse d’entraînement par l’inertie et le couple du moteur, si bien qu’un régulateur de débit qui écrit la vitesse est la boucle qui fixe la dose. Les lois de similitude ne s’appliquent pas à cette machine, et il n’y a aucune courbe de hauteur à mettre à l’échelle.

#### **Compresseur/détendeur**

Le compresseur/détendeur modélise la compression ou la détente d’un courant en phase vapeur. Le processus de référence idéal est isentropique (entropie constante); les irréversibilités sont prises en compte par un rendement spécifié par l’utilisateur. L’utilisateur choisit entre un trajet thermodynamique adiabatique (isentropique) ou polytropique, selon les données de performance disponibles.

###### *Paramètres d’entrée* {#paramètres-dentrée-4-.unnumbered}

- Delta-P: variation de pression dans l’équipement.

- Rendement: rendement adiabatique/polytropique;

- Ignorer le liquide du courant d’entrée: définit si le calculateur doit ignorer tout liquide présent dans le courant d’entrée;

- Trajet thermodynamique: sélectionnez le trajet thermodynamique selon les données expérimentales/de terrain disponibles.

###### *Méthode de calcul* {#méthode-de-calcul-4-.unnumbered}

La puissance isentropique (adiabatique) ou polytropique est calculée par:



\[
P=\frac{H_{2s}-H_{1}}{\eta}W
\]


pour un compresseur, et



\[
P=\left(H_{2s}-H_{1}\right)\times W\times\eta
\]


pour un détendeur, où:







$H_{2s}$ Enthalpie de sortie (*Outlet Enthalpy*) pour un processus isentropique

$H_{1}$ Enthalpie d’entrée (*Inlet Enthalpy*)

$W$ Débit massique

$\eta$ Rendement adiabatique ou polytropique



Les coefficients isentropique (adiabatique) et polytropique sont calculés par:



\[
n_{i}=\frac{\ln\left(P_{2}/P_{1}\right)}{\ln\left(\rho_{2i}/\rho_{1}\right)}
\]




\[
n_{p}=\frac{\ln\left(P_{2}/P_{1}\right)}{\ln\left(\rho_{2}/\rho_{1}\right)}
\]


où:







$\rho_{2i}$ Masse volumique du gaz en sortie, calculée avec l’entropie du gaz à l’entrée



Les hauteurs adiabatique et polytropique sont calculées par:



\[
H=\frac{P}{W\times g}
\]








où:

$H$ Hauteur adiabatique ou polytropique

$P$ Puissance adiabatique ou polytropique

$W$ Débit massique

$\eta$ Rendement adiabatique ou polytropique

$g$ Constante gravitationnelle (9.8 m/s2)



#### **Réchauffeur/refroidisseur**

Le réchauffeur et le refroidisseur sont des modèles d’échange de chaleur à un seul côté: ils ajoutent de l’énergie thermique à un courant de procédé ou en retirent, sans modéliser explicitement le fluide du côté utilité. Ils servent à représenter des fours, des réchauffeurs électriques, des échangeurs à eau de refroidissement ou tout autre dispositif dont la puissance ou la condition de sortie est connue, mais dont le courant d’utilité n’a pas besoin d’être simulé.

###### *Modes de calcul* {#modes-de-calcul-2-.unnumbered}

- **Courant d’énergie (*Energy Stream*):** le flux d’énergie d’un courant connecté sert à chauffer ou à refroidir le courant d’entrée.

- **Définir la température de sortie (*Define Outlet Temperature*):** la température de sortie est définie, et la quantité de chaleur ajoutée ou retirée est calculée et écrite dans le courant d’énergie.

- **Définir la fraction vapeur en sortie (*Define Outlet Vapor Fraction*):** le titre du fluide de sortie est défini, et la quantité de chaleur à ajouter ou à retirer est écrite dans le courant d’énergie.

- **Variation de température (*Temperature Change*):** l’écart de température est défini, et la quantité de chaleur à ajouter ou à retirer est écrite dans le courant d’énergie.

- **Chaleur ajoutée/retirée (*Heat Added/Removed*):** la chaleur ajoutée ou retirée est définie directement à partir de l’opération unitaire.

###### *Paramètres d’entrée/sortie* {#paramètres-dentréesortie-.unnumbered}

- **Perte de charge (*Pressure Drop*) (entrée uniquement):** définit la perte de charge dans le réchauffeur/refroidisseur.

- **Chauffage/refroidissement (*Heating/Cooling*):** utilisé comme entrée dans le mode de calcul *Chaleur ajoutée/retirée*, sinon c’est une valeur calculée.

- **Rendement (entrée uniquement):** rendement de chauffage/refroidissement.

- **Fraction vapeur en sortie (*Outlet Vapor Fraction*):** utilisée comme entrée dans le mode *Définir la fraction vapeur en sortie*, sinon c’est une valeur calculée.

- **Température de sortie (*Outlet Temperature*):** utilisée comme entrée dans le mode *Définir la température de sortie*, sinon c’est une valeur calculée.

- **Variation de température:** utilisée comme entrée dans le mode *Variation de température*, sinon c’est une valeur calculée.

#### Colonne shortcut (*Shortcut Column*)

##### Vue d’ensemble

La colonne shortcut est une opération unitaire qui effectue des calculs approchés de conception de distillation avec des méthodes simplifiées classiques. Au lieu de résoudre les équations MESH complètes, étage par étage, d’une colonne rigoureuse, elle applique la méthode de Fenske–Underwood–Gilliland (FUG) pour estimer rapidement le nombre minimal d’étages, le taux de reflux minimal, le nombre réel d’étages idéaux, l’emplacement optimal de l’étage d’alimentation, les débits internes et les puissances du condenseur et du rebouilleur. Elle convient bien à la conception de procédés en phase préliminaire, aux études de dimensionnement d’équipements et à la production d’estimations initiales pour des simulations de colonnes rigoureuses.

La colonne shortcut accepte un seul courant d’alimentation multiconstituant et produit un distillat et un produit de fond. La séparation est caractérisée en spécifiant un constituant **clé léger** et un **constituant clé lourd**, dont les taux de récupération dans les produits de tête et de fond définissent la séparation souhaitée. La colonne utilise le paquet de propriétés thermodynamiques connecté pour calculer les valeurs K, les volatilités relatives et les enthalpies des produits aux conditions de fonctionnement.

##### Connexions

| **Port** | **Direction** | **Type** | **Description** |
|:---|:---|:---|:---|
| Alimentation | Entrée | Matière | Courant d’alimentation unique |
| Distillat | Sortie | Matière | Produit de tête |
| Résidu | Sortie | Matière | Produit de fond |
| Puissance thermique du condenseur | Sortie | Énergie | Chaleur retirée par le condenseur (facultatif) |
| Puissance thermique du rebouilleur | Entrée | Énergie | Chaleur ajoutée au rebouilleur (facultatif) |

Connexions de la colonne shortcut

##### Types de condenseur

| **Type** | **Description** |
|:---|:---|
| Condenseur total | Toute la vapeur de tête est condensée. Le distillat est soutiré sous forme de liquide saturé ou sous-refroidi. Le reflux est renvoyé sous forme liquide. La température du distillat est calculée au point de bulle. |
| Condenseur partiel | La vapeur de tête n’est que partiellement condensée. Le distillat est soutiré sous forme de vapeur saturée en équilibre avec le liquide de reflux. La température du distillat est calculée au point de rosée. |

Types de condenseur

##### Spécification et récupération des constituants clés (*Key Component*)

L’utilisateur désigne un constituant comme **clé légère (LK)**, le plus volatil des deux constituants clés, qui doit se retrouver principalement dans le distillat, et un autre comme **clé lourde (HK)**, le moins volatil des deux, qui doit se retrouver principalement dans le résidu. Tous les constituants plus légers que la LK sont supposés se retrouver entièrement dans le distillat (non-clés légers); tous les constituants plus lourds que la HK sont supposés se retrouver entièrement dans le résidu (non-clés lourds).

La récupération est contrôlée indirectement par deux spécifications de pureté:

- **Fraction molaire de la clé lourde dans le distillat** ( $x_{D,\text{HK}}$ ): contrôle la quantité de HK autorisée dans le produit de tête (par défaut: 0.01).

- **Fraction molaire de la clé légère dans le résidu** ( $x_{B,\text{LK}}$ ): contrôle la quantité de LK autorisée dans le produit de fond (par défaut: 0.01).

La répartition de tous les autres constituants non clés (distribués) entre les deux produits est ensuite résolue de façon itérative.

##### Séquence de calcul

###### Étape 1: caractérisation de l’alimentation {#étape-1-caractérisation-de-lalimentation-.unnumbered}

Le paramètre de condition thermique de l’alimentation $q$ est calculé à partir de l’enthalpie de l’alimentation relativement à ses enthalpies de point de bulle et de point de rosée:



\[
q=1+\frac{h_{\text{bub}}-h_{F}}{h_{\text{dew}}-h_{\text{bub}}}
\]


où $h_{F}$ est l’enthalpie molaire de l’alimentation, $h_{\text{bub}}$ est l’enthalpie au point de bulle et $h_{\text{dew}}$ est l’enthalpie au point de rosée à la pression de l’alimentation.

###### Étape 2: volatilités relatives {#étape-2-volatilités-relatives-.unnumbered}

Les valeurs K de tous les constituants sont évaluées à la température et à la pression de l’alimentation avec le paquet de propriétés sélectionné. La volatilité relative de chaque constituant est définie par rapport à la clé lourde:



\[
\alpha_{i}=\frac{K_{i}}{K_{\text{HK}}}
\]


Les constituants sont ensuite classés en non-clés légers ( $\alpha_{i}>\alpha_{\text{LK}}$ ), non-clés distribués ( $\alpha_{\text{HK}}<\alpha_{i}<\alpha_{\text{LK}}$ ) ou non-clés lourds ( $\alpha_{i}<\alpha_{\text{HK}}$ ).

###### Étape 3: nombre minimal d’étages (équation de Fenske) (*Minimum Number of Stages*) {#étape-3-nombre-minimal-détages-équation-de-fenske-minimum-number-of-stages-.unnumbered}

Le nombre minimal d’étages idéaux à reflux total est:



\[
N_{\min}=\frac{\ln\!\left(\dfrac{x_{D,\text{LK}}}{x_{D,\text{HK}}}\cdot\dfrac{x_{B,\text{HK}}}{x_{B,\text{LK}}}\right)}{\ln\!\left(\dfrac{\alpha_{\text{LK}}}{\alpha_{\text{HK}}}\right)}
\]


L’équation de Fenske est aussi utilisée de façon itérative pour répartir chaque constituant non clé entre les deux produits, de manière cohérente avec les récupérations spécifiées des clés.

###### Étape 4: taux de reflux minimal (méthode d’Underwood) (*Minimum Reflux Ratio*) {#étape-4-taux-de-reflux-minimal-méthode-dunderwood-minimum-reflux-ratio-.unnumbered}

L’équation d’Underwood donne la racine \$\theta\$ (dans l’intervalle $\alpha_{\text{HK}}<\theta<\alpha_{\text{LK}}$ ) de:



\[
\sum_{i=1}^{C}\frac{\alpha_{i}\,z_{i}}{\alpha_{i}-\theta}=1-q
\]


Le taux de reflux minimal est alors:



\[
R_{\min}=\sum_{i=1}^{C}\frac{\alpha_{i}\,x_{D,i}}{\alpha_{i}-\theta}-1
\]


Lorsque des non-clés distribués sont présents, il existe plusieurs racines $\theta$ (une entre chaque paire de valeurs $\alpha$ adjacentes des constituants) et le système d’équations obtenu est résolu par inversion de matrice. Si le taux de reflux spécifié est inférieur à $R_{\min}$ , le calcul génère une erreur.

###### Étape 5: nombre réel d’étages (corrélation de Gilliland) (*Actual Number of Stages*) {#étape-5-nombre-réel-détages-corrélation-de-gilliland-actual-number-of-stages-.unnumbered}

Le nombre réel d’étages idéaux est obtenu avec la corrélation de Gilliland:



\[
X=\frac{R-R_{\min}}{R+1}
\]




\[
Y=0.75\left(1-X^{0.5668}\right)
\]




\[
N=\frac{Y+N_{\min}}{1-Y}
\]


où $R$ est le taux de reflux opératoire spécifié.

###### Étape 6: débits internes {#étape-6-débits-internes-.unnumbered}

Les débits molaires dans chaque section de la colonne sont:



\[
\begin{align}
L &= R \cdot D & &\text{(rectifying liquid)} \\
V &= D + L & &\text{(rectifying vapor)} \\
L' &= L + q \cdot F & &\text{(stripping liquid)} \\
V' &= L' - B & &\text{(stripping vapor)}
\end{align}
\]


où $D$ est le débit molaire du distillat, $B$ est le débit molaire du résidu et $F$ est le débit molaire de l’alimentation.

###### Étape 7: étage d’alimentation optimal (Kirkbride/Fenske) (*Optimal Feed Stage*) {#étape-7-étage-dalimentation-optimal-kirkbridefenske-optimal-feed-stage-.unnumbered}

L’emplacement optimal de l’étage d’alimentation, compté depuis le haut, est estimé par:



\[
N_{F}=\frac{N_{\min,S}}{N_{\min}}\cdot N
\]


où $N_{\min,S}$ est le nombre minimal d’étages de Fenske pour la seule section d’épuisement, calculé avec la volatilité relative de la section d’épuisement et les compositions des constituants clés du résidu.

###### Étape 8: températures et enthalpies des produits {#étape-8-températures-et-enthalpies-des-produits-.unnumbered}

La température du distillat est calculée en effectuant un flash de la composition du distillat à la pression du condenseur jusqu’à une fraction de vapeur de 0 (condenseur total) ou de 1 (condenseur partiel).

La température du résidu est calculée en effectuant un flash de la composition du résidu à la pression du rebouilleur jusqu’à une fraction de vapeur de 0 (point de bulle).

###### Étape 9: puissances thermiques {#étape-9-puissances-thermiques-.unnumbered}

**Puissance du condenseur** (*Condenser duty*) (négative, retrait de chaleur):

Pour un condenseur total:



\[
Q_{C}=-\left(h_{L}-h_{V}^{\text{sat}}\right)\left(L+D\right)
\]


Pour un condenseur partiel:



\[
Q_{C}=-\left(h_{L}-h_{D}\right)L
\]


où $h_{L}$ est l’enthalpie du liquide saturé à la pression du condenseur et $h_{V}^{\text{sat}}$ (ou $h_{D}$ ) est l’enthalpie de la vapeur saturée.

**Puissance du rebouilleur** (*Reboiler duty*) (positive, apport de chaleur), obtenue à partir du bilan d’énergie global de la colonne:



\[
Q_{R}=D\,h_{D}+B\,h_{B}-F\,h_{F}-Q_{C}
\]


Toutes les enthalpies sont exprimées en base molaire.

#### Colonne de distillation rigoureuse (*Distillation Column*)

##### Vue d’ensemble

La colonne de distillation rigoureuse (*Distillation Column*) est une opération unitaire qui modélise la séparation d’un mélange multiconstituant en deux courants de produit ou plus en exploitant les différences de volatilité des constituants sur une série d’étages d’équilibre. Contrairement à la colonne shortcut (*Shortcut Column*), qui repose sur des corrélations approchées (Fenske, Underwood, Gilliland), le modèle rigoureux résout simultanément pour chaque étage l’ensemble complet des équations MESH (bilans de Matière, relations d’Équilibre, contraintes de Sommation et bilans de chaleur (enthalpie), ou Heat).

Dans DWSIM, la colonne de distillation prend en charge plusieurs courants d’alimentation à des étages arbitraires, des soutirages latéraux de liquide et de vapeur, des échangeurs de chaleur inter-étages et des circuits de reprise. La colonne est limitée par un condenseur en tête et un rebouilleur en fond. Elle peut aussi être configurée comme absorbeur avec rebouilleur (*Reboiled Absorber*) (sans condenseur) ou comme absorbeur avec reflux (*Refluxed Absorber*) (sans rebouilleur) pour modéliser indépendamment les sections d’épuisement et d’enrichissement.

##### Structure de la colonne

Une colonne de distillation rigoureuse se compose de $N$ étages d’équilibre numérotés de haut en bas. L’étage 1 est le condenseur et l’étage $N$ est le rebouilleur. Chaque étage $j$ reçoit du liquide de l’étage situé au-dessus ( $L_{j-1}$ ), de la vapeur de l’étage situé en dessous ( $V_{j+1}$ ) et, éventuellement, un courant d’alimentation ( $F_{j}$ ). Des soutirages latéraux de liquide et de vapeur ( $U_{j}$ et $W_{j}$ , respectivement) et une puissance thermique d’étage ( $Q_{j}$ ) peuvent aussi être spécifiés.

##### Équations MESH

Pour chaque étage $j$ et chaque constituant $i$ , le solveur rigoureux satisfait le système d’équations suivant:

- **Bilan de matière (M):**



\[
M_{i,j}=L_{j-1}\,x_{i,j-1}+V_{j+1}\,y_{i,j+1}+F_{j}\,z_{i,j}-(L_{j}+U_{j})\,x_{i,j}-(V_{j}+W_{j})\,y_{i,j}=0
\]


où $x_{i,j}$ et $y_{i,j}$ sont les fractions molaires de liquide et de vapeur du constituant $i$ à l’étage \$j\$, $z_{i,j}$ est la composition de l’alimentation, $U_{j}$ est le débit de soutirage latéral de liquide et $W_{j}$ est le débit de soutirage latéral de vapeur.

- **Relation d’équilibre (E):**



\[
E_{i,j}=y_{i,j}-\eta_{j}\,K_{i,j}\,x_{i,j}-(1-\eta_{j})\,y_{i,j}^{*}=0
\]


où $K_{i,j}$ est le rapport d’équilibre liquide-vapeur évalué par le paquet de propriétés thermodynamiques sélectionné et $\eta_{j}$ est le rendement d’étage de Murphree (par défaut: 1.0 pour un étage idéal).

- **Contraintes de sommation (S):**



\[
S_{j}^{L}=\sum_{i=1}^{C}x_{i,j}-1=0\qquad\qquad S_{j}^{V}=\sum_{i=1}^{C}y_{i,j}-1=0
\]


- **Bilan d’énergie (H):**



\[
H_{j}=L_{j-1}\,h_{j-1}^{L}+V_{j+1}\,h_{j+1}^{V}+F_{j}\,h_{j}^{F}-(L_{j}+U_{j})\,h_{j}^{L}-(V_{j}+W_{j})\,h_{j}^{V}-Q_{j}=0
\]


où $h^{L}$ , $h^{V}$ et $h^{F}$ sont les enthalpies molaires du liquide, de la vapeur et de l’alimentation.

##### Types de condenseur

Le condenseur de la colonne peut être configuré selon l’un de trois modes:

| **Type** | **Description** |
|:---|:---|
| Condenseur total | Toute la vapeur de tête est condensée en liquide. Le distillat |
|  | est soutiré sous forme de liquide sous-refroidi ou saturé. Un |
|  | sous-refroidissement $\Delta T$ facultatif peut être spécifié. |
| Condenseur partiel | Seule une partie de la vapeur de tête est condensée. Le distillat |
|  | est soutiré sous forme de vapeur en équilibre avec le liquide de reflux. |
| Reflux total (*Full Reflux*) | Tout le liquide condensé est renvoyé à la colonne comme reflux. |
|  | Aucun produit de distillat n’est soutiré. |

Types de condenseur

Deux spécifications indépendantes sont nécessaires pour définir complètement la colonne: l’une associée au condenseur et l’autre au rebouilleur. Les types de spécification disponibles sont:

| **Type de spécification** | **Description** |
|:---|:---|
| Puissance thermique (*Heat Duty*) | Puissance du condenseur ou du rebouilleur ($Q$, en W) |
| Débit molaire du produit (*Product Molar Flow Rate*) | Débit molaire total du distillat ou du résidu (mol/s) |
| Débit massique du produit (*Product Mass Flow Rate*) | Débit massique total du distillat ou du résidu (kg/s) |
| Débit molaire d’un constituant | Débit molaire d’un constituant précis dans le produit (mol/s) |
| Débit massique d’un constituant | Débit massique d’un constituant précis dans le produit (kg/s) |
| Fraction d’un constituant | Fraction molaire ou massique d’un constituant dans le produit |
| Récupération d’un constituant | Fraction d’un constituant de l’alimentation récupérée dans le produit (%) |
| Rapport de courant | Taux de reflux ($L/D$) ou taux de rebouillage ($V/B$) |
| Température | Température de l’étage (K) |
| Récupération de l’alimentation (*Feed Recovery*) | Récupération globale de l’alimentation dans le produit (%) |

Types de spécification de la colonne

##### Méthodes de résolution

DWSIM propose quatre méthodes de résolution intégrées pour la colonne rigoureuse, chacune avec ses points forts:

| **Méthode** | **Description** |
|:---|:---|
| Wang-Henke (point de bulle) | Méthode matricielle tridiagonale classique. Utilise les températures d’étage $T_j$ et les débits de vapeur $V_j$ comme variables de coupure. Résout le bilan de matière linéarisé avec l’algorithme de Thomas et met à jour les températures par des calculs de point de bulle. Convient surtout aux systèmes à intervalle d’ébullition étroit où la température est une forte fonction de la composition. |
| Wang-Henke modifiée | Variante améliorée de la méthode du point de bulle, avec un meilleur comportement de convergence pour les systèmes difficiles ou à large intervalle d’ébullition. |
| Naphtali-Sandholm (correction simultanée) | Résout simultanément toutes les équations MESH avec une méthode de Newton-Raphson et une matrice jacobienne complète. Plus robuste pour les systèmes très non idéaux, les colonnes à plusieurs alimentations et soutirages latéraux, et les problèmes où la méthode du point de bulle ne converge pas. |
| Burningham-Otto (somme des débits) | Met à jour les débits de liquide à partir de la somme des bilans de matière par constituant plutôt qu’à partir des bilans d’énergie. Conçue pour les absorbeurs et les colonnes d’épuisement où le profil de température est relativement plat et où la méthode du point de bulle est mal conditionnée. |

Méthodes de résolution disponibles

Des solveurs externes (tiers) peuvent aussi être enregistrés par l’interface de plug-ins.

Lorsque les méthodes du point de bulle (Wang-Henke et Wang-Henke modifiée) ne convergent pas, DWSIM essaie tour à tour les étapes suivantes et s’arrête à la première qui converge:

- le solveur s’exécute avec le pas de température propre à la colonne (la fraction du pas de température (*Temperature Step Fraction*) des paramètres de convergence) et avec tout son budget d’itérations;

- le pas de température est réduit à 0.25, puis à 0.1, chaque tentative avec un budget d’itérations plus petit;

- la voie pour les mélanges à large intervalle d’ébullition, qui déplace les températures d’étage par pas de Broyden; sa solution n’est acceptée que si les points de bulle des étages se referment dans la tolérance;

- la colonne est résolue de nouveau à partir de nouvelles estimations initiales, construites à partir des produits répartis par volatilité;

- le solveur de Naphtali-Sandholm, à partir des mêmes estimations initiales.

Un avertissement dans le journal signale chaque étape. Lorsque toutes les étapes échouent, l’erreur du solveur du point de bulle est rapportée. Une colonne qui converge à la première étape est résolue exactement comme auparavant.

##### Stratégies d’initialisation

De bonnes estimations initiales sont essentielles à la convergence des calculs de colonne rigoureuse. DWSIM propose quatre schémas d’initialisation:

- **Direct:** utilise la spécification brute du problème, sans modification.

- **Valeurs K idéales:** initialise les rapports d’équilibre avec la loi de Raoult ( $K_{i}=P_{i}^{\text{sat}}/P$ ), ce qui donne un point de départ simple pour le profil de composition.

- **Enthalpies idéales:** initialise les enthalpies d’étage avec les règles de mélange idéal.

- **Valeurs K et enthalpies idéales:** combine les deux idéalisations pour la plus large simplification initiale.

L’utilisateur peut aussi fournir des estimations initiales manuelles des températures d’étage, des débits de vapeur et de liquide, et des compositions. Si l’option **Mise à jour automatique des estimations initiales** (*Auto-Update Initial Estimates*) est activée, la solution convergée de l’exécution précédente est stockée et réutilisée comme point de départ des calculs suivants.

##### Paramètres de convergence (*Convergence Parameters*)

| **Paramètre** | **Description** | **Par défaut** |
|:---|:---|:--:|
| Nombre maximal d’itérations | Limite supérieure du nombre d’itérations du solveur | 100 |
| Tolérance de la boucle interne | Critère de convergence de la boucle interne | $1 \times 10^{-5}$ |
| Tolérance de la boucle externe | Critère de convergence de la boucle externe | $1 \times 10^{-5}$ |
| Accélération de Broyden | Utiliser la méthode de Broyden pour accélérer | Activée |
|  | les mises à jour par substitution successive |  |

Paramètres de convergence

Un rapport de convergence détaillé peut éventuellement être généré, qui enregistre la norme de l’erreur à chaque itération.

##### Propriétés des étages (*Stage Properties*)

Chaque étage d’équilibre a les propriétés configurables suivantes:

| **Propriété** | **Description** | **Par défaut** |
|:---|:---|:--:|
| Pression ($P_j$) | Pression de fonctionnement de l’étage (Pa) | — |
| Rendement ($\eta_j$) | Rendement de plateau de Murphree (0–1) | 1.0 |
| Puissance thermique ($Q_j$) | Chaleur externe ajoutée ou retirée (W) | 0 |
| Soutirage latéral de liquide ($U_j$) | Débit de soutirage de liquide (mol/s) | 0 |
| Soutirage latéral de vapeur ($W_j$) | Débit de soutirage de vapeur (mol/s) | 0 |

Propriétés des étages

Des paramètres hydrauliques de plateau supplémentaires sont disponibles pour la conception détaillée: coefficient de perte de charge du plateau sec, section totale des trous, longueur du déversoir, hauteur du déversoir et coefficients de l’équation du débit de liquide.

##### Connexions

| **Port** | **Direction** | **Type** | **Description** |
|:---|:---|:---|:---|
| Alimentation(s) | Entrée | Matière | Une ou plusieurs alimentations à n’importe quel étage |
| Distillat | Sortie | Matière | Produit liquide de tête (condenseur total) |
|  |  |  | ou produit vapeur de tête (condenseur partiel) |
| Résidu | Sortie | Matière | Produit liquide de fond |
| Vapeur de tête | Sortie | Matière | Vapeur issue du condenseur partiel (le cas échéant) |
| Soutirage(s) latéral(aux) de liquide | Sortie | Matière | Liquide soutiré aux étages intermédiaires |
| Soutirage(s) latéral(aux) de vapeur | Sortie | Matière | Vapeur soutirée aux étages intermédiaires |
| Puissance thermique du condenseur | Sortie | Énergie | Chaleur retirée par le condenseur |
| Puissance thermique du rebouilleur | Entrée | Énergie | Chaleur fournie au rebouilleur |
| Échangeurs intermédiaires | Ent./Sort. | Énergie | Puissances de chauffage ou de refroidissement au niveau des étages |

Connexions de la colonne de distillation

##### Spécifications secondaires (*Secondary Specifications*)<span id="sec:column-secondary-specs" label="sec:column-secondary-specs"></span>

Les spécifications du condenseur et du rebouilleur fixent des grandeurs de la colonne elle-même: taux de reflux, débits des produits, puissances, compositions. Une tour de raffinerie est exploitée pour respecter des qualités de produit, comme le point D86 à 95 % du gazole ou le point d’éclair du kérosène. Les spécifications secondaires fixent directement ces qualités: chacune désigne une propriété d’un produit de la colonne et une valeur cible, et déplace l’une des variables libres de la colonne jusqu’à ce que le produit atteigne la cible.

**Où les trouver:** dans l’interface Windows, ouvrez l’éditeur de la colonne et sélectionnez l’onglet Secondaire dans la zone des spécifications. Dans l’interface multiplateforme, l’onglet Secondaire se trouve sous Spécifications dans l’éditeur de la colonne. Chaque ligne est une spécification, avec les champs suivants:

- **Produit (*Product*):** le produit de la colonne sur lequel la propriété est lue (distillat, vapeur de tête, résidu ou soutirage latéral).

- **Propriété (*Property*):** un point de courbe de distillation comme `D86 95%` ou `TBP 10%`, une propriété de produit de l’utilitaire Courbes de distillation (*Distillation Curves*) comme `Flash Point (Closed Cup)` (point d’éclair en vase clos) ou `Density @ 20 C` (Section [Courbes de distillation et propriétés des produits pétroliers](266-autres-proprietes.md#sec:distillation-curves)), ou l’identifiant de n’importe quelle propriété d’un courant de matière.

- **Cible et tolérance:** la valeur à atteindre et l’écart le plus grand acceptable par rapport à celle-ci. Une tolérance nulle prend 0.1 % de la cible.

- **Variable manipulée (*Manipulated variable*):** la valeur de la spécification du condenseur, la valeur de la spécification du rebouilleur ou le débit molaire d’un soutirage latéral.

- **Minimum et maximum:** limites de la variable manipulée, dans ses propres unités. Des limites égales laissent la variable non bornée.

**Solution:** les spécifications secondaires forment une boucle externe autour du solveur de la colonne, et chaque évaluation est une résolution complète de la colonne. La boucle part de la colonne résolue aux valeurs actuelles des variables, construit une jacobienne par différences finies (un pas de 2 % de chaque variable) et effectue des pas de Newton, en mettant à jour la jacobienne par la méthode de Broyden après chacun. Aucune variable ne se déplace de plus de la moitié de sa valeur en un pas, et le pas est divisé par deux tant que les résidus ne diminuent pas. La propriété de chaque produit est évaluée sur une copie du produit à la température et à la pression de l’étage, avec les mêmes calculs que l’utilitaire Courbes de distillation (*Distillation Curves*). Les produits ne sont écrits qu’une fois, à partir de la solution finale.

**Règles:** chaque variable ne sert qu’une seule spécification, et le nombre de spécifications actives ne peut pas dépasser les variables libres de la colonne (les spécifications du condenseur et du rebouilleur, plus une par soutirage latéral). Lorsqu’une cible n’est pas atteinte en 30 itérations, la colonne conserve la solution la plus proche trouvée et un avertissement nomme les spécifications manquées. Les itérations sont listées dans le journal des spécifications secondaires de la colonne. Si les produits et les soutirages latéraux sont tous spécifiés par leur débit, le bilan de matière global ne laisse aucun débit libre de se déplacer: une extrémité de la colonne a alors besoin d’un taux de reflux ou d’une puissance comme spécification.

**Automatisation:** la FluentAPI ajoute une spécification avec `WithSecondarySpec` sur le constructeur de la colonne de distillation (cible et tolérance en unités SI).

**Exemple (*Example*):** sur une tour de distillation atmosphérique de brut avec des soutirages latéraux de kérosène et de gazole, les spécifications kérosène D86 95 % = 259 °C et gazole D86 95 % = 377 °C, en déplaçant les deux débits de soutirage latéral, convergent en 3 itérations et 7 résolutions de la colonne.

##### Dimensions physiques

La colonne estime ses dimensions physiques à partir de la solution convergée:

- **Diamètre (*Diameter*):** estimé à partir du trafic maximal de vapeur et de liquide avec des corrélations d’engorgement.

- **Hauteur (*Height*):** calculée comme $H=N_{s}\cdot\Delta h+h_{\text{top}}+h_{\text{bottom}}$ , où $\Delta h$ est l’espacement des plateaux (0.5 m par défaut), $h_{\text{top}}$ est le dégagement en tête (0.1 m par défaut) et $h_{\text{bottom}}$ est la hauteur du puisard en fond (0.5 m par défaut).

##### Mode dynamique

La colonne de distillation (*Distillation Column*) prend en charge la simulation dynamique (dépendante du temps). En mode dynamique, le solveur suit au cours du temps la rétention de liquide et de vapeur de chaque étage avec des courants d’accumulation par étage. Trois paramètres contrôlent la variation maximale admissible par pas de temps:

| **Paramètre** | **Description** | **Par défaut** |
|:---|:---|:--:|
| Variation max. de P (%) | Variation maximale de pression par pas | 10% |
| Variation max. de L (%) | Variation maximale du débit de liquide par pas | 10% |
| Variation max. de V (%) | Variation maximale du débit de vapeur par pas | 10% |

Paramètres du mode dynamique

La colonne peut être initialisée à partir de sa solution en régime permanent avant de lancer une exécution dynamique.

#### Colonne d’absorption rigoureuse (*Absorption Column*)

##### Vue d’ensemble

La colonne d’absorption (*Absorption Column*) modélise des opérations d’absorption gaz-liquide et d’extraction liquide-liquide avec une approche rigoureuse, étage par étage. Elle partage le même cadre mathématique et la même classe de base que la colonne de distillation (*Distillation Column*), mais fonctionne par défaut sans condenseur ni rebouilleur. Le produit de tête sort sous forme de vapeur (en mode absorption) et le produit de fond sort sous forme de liquide, sans reflux ni rebouillage générés en interne. La séparation est entièrement pilotée par le contact entre le gaz d’alimentation et le solvant.

##### Modes de fonctionnement

La colonne d’absorption (*Absorption Column*) prend en charge deux modes de fonctionnement:

| **Mode** | **Description** |
|:---|:---|
| Absorbeur | Absorption gaz-liquide. Une alimentation gazeuse entre près du fond et un solvant pauvre entre près du sommet. Les constituants solubles passent de la phase gazeuse à la phase liquide pendant que les deux courants circulent à contre-courant à travers les étages. Le produit de tête est le gaz épuré (vapeur) et le produit de fond est le solvant riche (liquide). |
| Extracteur | Extraction liquide-liquide. Deux alimentations liquides non miscibles se rencontrent à contre-courant. Les constituants passent d’une phase liquide à l’autre selon leurs coefficients de partage. Le solveur utilise des calculs d’équilibre liquide-liquide (ELL) et nécessite des compositions d’essai pour les deux phases liquides afin de s’initialiser. |

Modes de fonctionnement de la colonne d’absorption

##### Différences avec la colonne de distillation (*Distillation Column*)

| **Caractéristique** | **Colonne de distillation** | **Colonne d’absorption** |
|:---|:---|:---|
| Condenseur | Oui (total, partiel ou reflux total (*Full Reflux*)) | Aucun |
| Rebouilleur | Oui | Aucun |
| Solveur par défaut | Wang-Henke (point de bulle) | Burningham-Otto (somme des débits) |
| Produit de tête | Distillat (liquide ou vapeur) | Vapeur de tête (ou liquide |
|  |  | en mode extracteur) |
| Extraction ELL | Non prise en charge | Prise en charge |
| Soutirages latéraux | Pris en charge | Pris en charge |
| Mode dynamique | Pris en charge | Pris en charge |

Comparaison: colonne de distillation et colonne d’absorption

Deux configurations variantes comblent l’écart entre les deux types de colonnes:

- **Absorbeur avec rebouilleur (*Reboiled Absorber*):** une colonne d’absorption avec un rebouilleur à l’étage du fond, utilisée pour des opérations d’épuisement où une génération de vapeur supplémentaire est nécessaire pour extraire les constituants dissous du solvant riche.

- **Absorbeur avec reflux (*Refluxed Absorber*):** une colonne d’absorption avec un condenseur à l’étage de tête, utilisée lorsqu’une condensation partielle de la vapeur de tête est nécessaire pour améliorer la séparation.

##### Méthodes de résolution

La colonne d’absorption (*Absorption Column*) utilise les méthodes de résolution suivantes:

- **Burningham-Otto (somme des débits)**: la méthode par défaut. Elle met à jour les débits de liquide à partir de la somme des bilans de matière par constituant, ce qui convient bien aux absorbeurs et aux colonnes d’épuisement où le profil de température est presque plat et où le bilan d’énergie a une faible influence sur la solution. En cas de difficultés de convergence, le solveur réessaie automatiquement avec une relaxation des mises à jour de la température et de la composition.

- **Naphtali-Sandholm (correction simultanée)**: disponible comme solution de rechange pour les systèmes plus fortement couplés.

Pour le mode extracteur, le solveur nécessite plusieurs jeux de compositions d’essai pour les deux phases liquides. Il itère sur chaque jeu d’estimations d’essai jusqu’à ce que l’un d’eux mène à la convergence; si tous les essais échouent, le calcul génère une erreur.

##### Connexions

| **Port** | **Direction** | **Type** | **Description** |
|:---|:---|:---|:---|
| Alimentation(s) | Entrée | Matière | Alimentations de gaz et de solvant à n’importe quel étage |
| Produit de tête | Sortie | Matière | Gaz épuré (vapeur) ou extrait (liquide) |
| Produit de fond | Sortie | Matière | Solvant riche (liquide) ou raffinat |
| Soutirage(s) latéral(aux) de liquide | Sortie | Matière | Liquide issu des étages intermédiaires |
| Soutirage(s) latéral(aux) de vapeur | Sortie | Matière | Vapeur issue des étages intermédiaires |

Connexions de la colonne d’absorption

##### Paramètres de convergence (*Convergence Parameters*)

La colonne d’absorption (*Absorption Column*) utilise les mêmes paramètres de convergence que la colonne de distillation (*Distillation Column*):

| **Paramètre** | **Description** | **Par défaut** |
|:---|:---|:--:|
| Nombre maximal d’itérations | Limite supérieure du nombre d’itérations du solveur | 100 |
| Tolérance de convergence | Seuil de la norme de l’erreur pour la convergence | $1 \times 10^{-5}$ |
| Accélération de Broyden | Accélérer la substitution successive | Activée |
| Générer un rapport | Produire un rapport de convergence détaillé | Désactivé |

Paramètres de convergence de la colonne d’absorption

##### Propriétés des étages (*Stage Properties*)

Chaque étage de la colonne d’absorption (*Absorption Column*) a les mêmes propriétés configurables que dans la colonne de distillation (*Distillation Column*): pression, rendement de Murphree, puissance thermique et débits de soutirage latéral de liquide/de vapeur. Les paramètres hydrauliques de plateau (section des trous, géométrie du déversoir, coefficient de perte de charge du plateau sec) sont aussi disponibles pour la conception détaillée.

##### Mode dynamique

La colonne d’absorption (*Absorption Column*) prend en charge la simulation dynamique, avec le même suivi de l’accumulation par étage et les mêmes contraintes de variation maximale (pression, débit de liquide, débit de vapeur) que la colonne de distillation (*Distillation Column*). Un courant d’accumulation du résidu suit la rétention de liquide dans le puisard de la colonne. La colonne peut être initialisée à partir de sa solution en régime permanent avant de lancer une exécution transitoire.

##### Remarques d’utilisation

Pour l’absorption de gaz, connectez l’alimentation gazeuse à un étage proche du fond et le solvant pauvre à un étage proche du sommet, afin que les deux phases circulent à contre-courant.

- Pour l’extraction liquide-liquide, fournissez des compositions d’essai pour les deux phases liquides dans les estimations initiales afin d’aider le solveur ELL à converger.

- Si le solveur de Burningham-Otto ne converge pas, essayez la méthode de Naphtali-Sandholm ou ajustez les pressions des étages et le profil de température initial.

- Pour les applications d’épuisement qui nécessitent une source de chaleur au fond, utilisez la variante **Absorbeur avec rebouilleur** (*Reboiled Absorber*). Pour les applications qui nécessitent une condensation partielle en tête, utilisez la variante **Absorbeur avec reflux** (*Refluxed Absorber*).

- Le profil de pression des étages doit être spécifié de façon cohérente: DWSIM ne calcule pas automatiquement les pertes de charge hydrauliques entre les étages; l’utilisateur doit définir la pression de chaque étage ou spécifier une perte de charge globale de la colonne.

#### Échangeur de chaleur (*Heat Exchanger*)

L’échangeur de chaleur (*Heat Exchanger*) modélise un dispositif d’échange de chaleur à contre-courant entre deux courants. Il prend en charge le changement de phase (ébullition, condensation) et l’écoulement multiphasique de chaque côté, en évaluant les variations d’enthalpie avec le paquet de propriétés sélectionné afin de tenir correctement compte des effets de chaleur latente.

###### *Paramètres d’entrée* {#paramètres-dentrée-5-.unnumbered}

L’échangeur de chaleur de DWSIM a sept modes de calcul:

1.  Calculer la température de sortie du fluide chaud: vous devez fournir la température de sortie du fluide froid et la surface d’échange pour calculer la température du fluide chaud.

2.  Calculer la température de sortie du fluide froid: dans ce mode, DWSIM a besoin de la température de sortie du fluide chaud et de la surface d’échange pour calculer la température du fluide froid.

3.  Calculer les deux températures: dans ce mode, DWSIM a besoin de la surface d’échange et de la chaleur échangée pour calculer les deux températures.

4.  Calculer la surface: dans ce mode, vous devez fournir le CTC et les deux températures pour calculer la surface d’échange.

5.  Évaluer un échangeur à calandre et tubes: dans ce mode, vous devez fournir la géométrie de l’échangeur et DWSIM calculera les températures de sortie, la perte de charge côté calandre et côté tubes, le CTC global, la LMTD et la surface d’échange.

6.  Point de pincement (écart de température minimal entre les courants de sortie)

7.  Spécifier la fraction vapeur en sortie (*Outlet Vapor Fraction*) (courant 1 ou courant 2)

###### *Mode de calcul (Calculation Mode*) {#mode-de-calcul-calculation-mode-.unnumbered}

Tous les modes de calcul reposent sur l’équation fondamentale du taux de transfert de chaleur:



\[
Q=UA\Delta T_{ml},
\]


\
où: $Q$ = chaleur transférée, $A$ = surface d’échange thermique (surface externe) et $\Delta T_{ml}$ = différence de température moyenne logarithmique (LMTD). Le bilan d’énergie de chaque courant est:



\[
Q=\dot{m}\,\Delta H,
\]


\
où $\dot{m}$ est le débit massique et $\Delta H$ est la variation d’enthalpie spécifique entre la sortie et l’entrée.

Selon le mode sélectionné, les inconnues sont résolues comme suit:

1.  Calculer la température de sortie du fluide chaud: CTC (coefficient de transfert de chaleur), température de sortie du fluide chaud, charge thermique et LMTD.

2.  Calculer la température de sortie du fluide froid: CTC, température de sortie du fluide froid, charge thermique et LMTD.

3.  Calculer les deux températures: CTC, températures de sortie des fluides froid et chaud et LMTD.

4.  Calculer la surface: surface d’échange et LMTD.

5.  Évaluer un échangeur à calandre et tubes: informations sur la géométrie de l’échangeur.

###### ***Résultats*** {#résultats-1-.unnumbered}

Les grandeurs de sortie calculées par l’échangeur de chaleur dépendent du mode sélectionné:

1.  Calculer la température de sortie du fluide chaud: CTC global, température de sortie du fluide chaud, charge thermique et LMTD.

2.  Calculer la température de sortie du fluide froid: CTC global, température de sortie du fluide froid, charge thermique et LMTD.

3.  Calculer les deux températures: CTC global, températures de sortie des fluides froid et chaud et LMTD.

4.  Calculer la surface: surface d’échange et LMTD.

5.  Évaluer un échangeur à calandre et tubes: surface, LMTD, facteur de correction de la LMTD (F), CTC global, température de sortie du fluide chaud, température de sortie du fluide froid, perte de charge du fluide chaud (calandre/tubes uniquement), perte de charge du fluide froid (calandre/tubes uniquement).

##### Description des méthodes de calcul

###### Calandre et tubes

La méthode de calcul pour la conception et l’évaluation d’un échangeur à calandre et tubes repose sur la méthode de Tinker ().

###### Équations fondamentales

Le transfert de chaleur $Q$ entre les fluides chaud et froid dans un échangeur à calandre et tubes peut s’écrire:



\[
Q=m_{t}C_{pt}(T_{t1}-T_{t2})
\]




\[
Q=m_{s}C_{ps}(T_{s1}-T_{s2})
\]




\[
Q=h_{i}A_{ti}(T_{t}-T_{ti})
\]




\[
Q=\frac{2k_{t}\pi nL}{\ln\frac{d_{e}}{d_{i}}}(T_{ti}-T_{te})
\]




\[
Q=h_{e}A_{te}(T_{te}-T_{s})
\]




\[
Q=UA_{te}\Delta T_{m}
\]


Les pertes de chaleur vers l’environnement ne sont pas prises en compte.

Symboles:







$m_{t}$ débit côté tubes

$C_{pt}$ capacité calorifique moyenne du fluide côté tubes

$T_{t1}$ température d’entrée du fluide côté tubes

$T_{t2}$ température de sortie du fluide côté tubes

$m_{s}$ débit côté calandre

$C_{ps}$ capacité calorifique moyenne du fluide côté calandre

$T_{s1}$ température d’entrée du fluide côté calandre

$T_{s2}$ température de sortie du fluide côté calandre

$h_{i}$ coefficient de film moyen sur la paroi interne du tube

$A_{ti}$ surface d’échange thermique de la surface interne du tube

$T_{t}$ température moyenne du fluide dans le tube

$T_{ti}$ température moyenne de la surface interne du tube

$k_{t}$ conductivité thermique du tube

$L$ longueur totale du tube

$n$ nombre total de tubes dans l’échangeur

$d_{i}$ diamètre interne du tube

$d_{e}$ diamètre externe du tube

$T_{te}$ température moyenne de la surface externe du tube

$h_{e}$ coefficient de film moyen sur la paroi externe du tube

$A_{te}$ surface d’échange thermique de la surface externe du tube

$T_{s}$ température moyenne du fluide côté calandre

$U$ coefficient d’échange thermique global

$\triangle T_{m}$ écart de température moyen



Le flux massique $G_{t}$ de l’écoulement côté tubes peut s’écrire:



\[
G_{t}=\rho_{t}V_{t}=\frac{m_{t}}{\frac{n}{N_{t}}S_{ti}}
\]


où:







$\rho_{t}$ masse volumique du fluide côté tubes

$V_{t}$ vitesse d’écoulement côté tubes

$N_{t}$ nombre de passes dans les tubes

$S_{ti}$ section de passage interne du tube:


\[
S_{ti}=\frac{\pi d_{i}^{2}}{4}
\]



Le flux massique $G_{s}$ de l’écoulement côté calandre peut s’écrire:



\[
G_{s}=\frac{m_{b}}{S_{s}}
\]


où:







$m_{b}$ fraction du débit total qui traverse le faisceau de tubes

$S_{s}$ section de passage à travers le faisceau de tubes:





\[
S_{s}=C_{a}lD_{f}
\]


où:







$l$ distance entre deux chicanes adjacentes

$D_{f}$ diamètre du faisceau





\[
C_{a}=C_{b}\frac{s-d_{e}}{s}
\]


où $s$ est la passe dans les tubes et







$C_{b}=0.97$ pour ▷ et □

$C_{b}=1.37$ pour ◇



Pour déterminer le coefficient de film de l’écoulement côté calandre, nous avons:



\[
G_{sh}=\frac{m_{s}}{S_{sh}}
\]




\[
S_{sh}=\frac{S_{s}M}{F_{h}}
\]




\[
F_{h}=\frac{1}{1+N_{h}\sqrt{\frac{D_{i}}{s}}}
\]








$S_{sh}$ section effective pour l’échange de chaleur

$F_{h}$ fraction du débit total qui traverse $S_{s}$



$M$ et $N_{h}$ sont des facteurs de correction obtenus à partir des tables des Figures [1](#fig:Shell-side-heat-transfer), [2](#fig:Shell-side-pressure-drop), [3](#fig:Shell-side-heat-transfer-1), [4](#fig:Shell-side-pressure-drop-1), [5](#fig:Shell-side-heat-transfer-2) et [6](#fig:Shell-side-pressure-drop-2).



<a id="fig:Shell-side-heat-transfer"></a>
![<span id="fig:Shell-side-heat-transfer" data-label="fig:Shell-side-heat-transfer"></span>Caractéristique de transfert de chaleur côté calandre pour une disposition triangulaire.](images/screens90/tinker1.png)

*Figure 1: <span id="fig:Shell-side-heat-transfer" data-label="fig:Shell-side-heat-transfer"></span>Caractéristique de transfert de chaleur côté calandre pour une disposition triangulaire.*





<a id="fig:Shell-side-pressure-drop"></a>
![<span id="fig:Shell-side-pressure-drop" data-label="fig:Shell-side-pressure-drop"></span>Caractéristique de perte de charge côté calandre pour une disposition triangulaire.](images/screens90/tinker2.png)

*Figure 2: <span id="fig:Shell-side-pressure-drop" data-label="fig:Shell-side-pressure-drop"></span>Caractéristique de perte de charge côté calandre pour une disposition triangulaire.*





<a id="fig:Shell-side-heat-transfer-1"></a>
![<span id="fig:Shell-side-heat-transfer-1" data-label="fig:Shell-side-heat-transfer-1"></span>Caractéristique de transfert de chaleur côté calandre pour une disposition carrée.](images/screens90/tinker3.png)

*Figure 3: <span id="fig:Shell-side-heat-transfer-1" data-label="fig:Shell-side-heat-transfer-1"></span>Caractéristique de transfert de chaleur côté calandre pour une disposition carrée.*





<a id="fig:Shell-side-pressure-drop-1"></a>
![<span id="fig:Shell-side-pressure-drop-1" data-label="fig:Shell-side-pressure-drop-1"></span>Caractéristique de perte de charge côté calandre pour une disposition carrée.](images/screens90/tinker4.png)

*Figure 4: <span id="fig:Shell-side-pressure-drop-1" data-label="fig:Shell-side-pressure-drop-1"></span>Caractéristique de perte de charge côté calandre pour une disposition carrée.*





<a id="fig:Shell-side-heat-transfer-2"></a>
![<span id="fig:Shell-side-heat-transfer-2" data-label="fig:Shell-side-heat-transfer-2"></span>Caractéristique de transfert de chaleur côté calandre pour une disposition carrée tournée.](images/screens90/tinker5.png)

*Figure 5: <span id="fig:Shell-side-heat-transfer-2" data-label="fig:Shell-side-heat-transfer-2"></span>Caractéristique de transfert de chaleur côté calandre pour une disposition carrée tournée.*





<a id="fig:Shell-side-pressure-drop-2"></a>
![<span id="fig:Shell-side-pressure-drop-2" data-label="fig:Shell-side-pressure-drop-2"></span>Caractéristique de perte de charge côté calandre pour une disposition carrée tournée.](images/screens90/tinker6.png)

*Figure 6: <span id="fig:Shell-side-pressure-drop-2" data-label="fig:Shell-side-pressure-drop-2"></span>Caractéristique de perte de charge côté calandre pour une disposition carrée tournée.*



###### Coefficient global de transfert de chaleur (*Overall Heat Transfer Coefficient*)

Le CTC global (*Overall HTC*) $U$ est donné par l’expression



\[
U=\frac{1}{\frac{d_{e}}{h_{i}d_{i}}+\frac{R_{di}d_{e}}{d_{i}}+\frac{d_{e}}{2k_{t}}\ln\frac{d_{e}}{d_{i}}+R_{de}+\frac{1}{h_{e}}}
\]


où







$R_{di}$ résistance due aux dépôts sur la surface interne du tube

$R_{de}$ résistance due aux dépôts sur la surface externe du tube



###### Écart de température moyen

L’équation de base du transfert de chaleur à utiliser dans la conception d’un échangeur de chaleur est



\[
U=\intop U\Delta TdA
\]


Les températures des fluides ne sont pas constantes: elles changent en chaque point à mesure que la chaleur est transférée du fluide chaud au fluide froid, ce qui entraîne une variation des écarts de température entre les fluides à travers l’échangeur.

Les propriétés thermiques des fluides et des matériaux sont associées aux variations de température, ce qui entraîne des variations des résistances thermiques et donc du coefficient global $U$ .

Lors de la conception d’un échangeur, cependant, on calcule généralement une valeur moyenne de $U$ , les propriétés de chaque fluide sont évaluées à la moyenne arithmétique des températures aux extrémités, et la valeur obtenue est supposée constante. On peut donc écrire:



\[
Q=UA\Delta T_{m}
\]


où



\[
\Delta T_{m}=\frac{1}{A}\intop_{0}^{A}\Delta TdA
\]


En connaissant la façon dont $\Delta T$ varie à l’intérieur de l’échangeur, l’expression ci-dessus peut être intégrée, ce qui donne quelque chose comme



\[
\Delta T_{m}=F\times LMTD
\]


où $LMTD$ est l’écart de température moyen logarithmique pour les conditions de l’échangeur, calculé comme si l’échangeur était à contre-courant, avec une seule passe côté calandre et une seule passe côté tubes.

$F$ est un facteur de correction donné par des formules et des abaques, comme celui de la Figure [7](#fig:Shell-side-heat-transfer-3), où P et R sont donnés par



\[
P=\frac{T_{t2}-T_{t1}}{T_{s1}-T_{t1}}
\]




\[
R=\frac{T_{s1}-T_{s2}}{T_{t2}-T_{t1}}
\]




<a id="fig:Shell-side-heat-transfer-3"></a>
![<span id="fig:Shell-side-heat-transfer-3" data-label="fig:Shell-side-heat-transfer-3"></span>Facteur de correction de la LMTD.](images/screens90/tinker7.png)

*Figure 7: <span id="fig:Shell-side-heat-transfer-3" data-label="fig:Shell-side-heat-transfer-3"></span>Facteur de correction de la LMTD.*



###### Coefficient de film

Le coefficient de film $h_{e}$ est obtenu à partir des abaques des Figures [1](#fig:Shell-side-heat-transfer), [3](#fig:Shell-side-heat-transfer-1) et [5](#fig:Shell-side-heat-transfer-2) en fonction du nombre de Reynolds $Re_{h}$ et du $\nicefrac{s}{d_{e}}$ :



\[
Re_{h}=\frac{G_{sh}d_{e}}{\mu_{s}}
\]


###### Perte de charge côté tubes



\[
P_{1}-P_{2}=f_{D}\frac{L}{d_{i}}\frac{\rho_{t}V_{t}^{2}}{2}
\]




\[
\frac{1}{\sqrt{f_{d}}}=-2\log\left(\frac{\varepsilon/d_{i}}{3.7}+\frac{2.51}{Re\sqrt{f_{D}}}\right)
\]


Valeur initiale de $f_{D}$ :



\[
f_{D0}=0.25\left[\log\left(\frac{\varepsilon/d_{i}}{3.7}+\frac{5.74}{\sqrt{Re}}\right)\right]^{-2}
\]


Correction de viscosité:



\[
f_{Dc}=f_{D}\left(\frac{\mu_{ti}}{\mu_{t}}\right)^{0.14}
\]


###### Perte de charge côté calandre



\[
\Delta P_{s}=4f_{s}\frac{G_{sf}^{2}}{2\rho_{c}}C_{x}\left(1-\frac{H}{D_{i}}\right)\frac{D_{i}}{s}N'_{B}\left(1+\frac{Ys}{D_{i}}\right)\left(\frac{\mu_{te}}{\mu_{s}}\right)^{0.14}
\]








$C_{x}=1.154$ pour la disposition ▷

$C_{x}=1.0$ pour la disposition □

$C_{x}=1.414$ pour la disposition ◇



$\left(1+\frac{Ys}{D_{i}}\right)$ est obtenu à partir des abaques des Figures [1](#fig:Shell-side-heat-transfer), [3](#fig:Shell-side-heat-transfer-1) et [5](#fig:Shell-side-heat-transfer-2). $N'_{B}$ est le nombre d’espaces entre chicanes, donné par $N'_{B}=N_{B}+1$ où $N_{B}$ est le nombre de chicanes.

#### Aéroréfrigérant (*Air Cooler*)




![Modèle d’aéroréfrigérant](images/screens80/aircooler.png)

*Modèle d’aéroréfrigérant*



L’aéroréfrigérant (*Air Cooler*) modélise un échangeur de chaleur à ailettes ventilé dans lequel le fluide de procédé circule dans des faisceaux de tubes et l’air ambiant est le fluide de refroidissement côté calandre (externe). Le calcul repose sur une variante simplifiée du modèle de transfert de chaleur des échangeurs à calandre et tubes.

###### *Paramètres d’entrée* {#paramètres-dentrée-6-.unnumbered}

Le modèle d’aéroréfrigérant de DWSIM a trois modes de calcul:

- Spécifier la température de sortie (*Specify Outlet Temperature*): vous devez fournir la température de sortie du fluide et DWSIM calculera l’UA global (*Overall UA*) et la chaleur échangée (*Heat Exchanged*).

- Spécifier la géométrie des tubes (*Specify Tube Geometry*): dans ce mode, vous devez fournir la géométrie des tubes et DWSIM calculera les températures de sortie, la perte de charge dans les tubes, le CTC global (U), la LMTD et la surface d’échange. Ce mode de calcul utilise une version simplifiée de la méthode de Tinker pour les calculs d’échangeurs à calandre et tubes, avec une modification du coefficient de transfert de chaleur extérieur (convection).

- Spécifier l’UA global (*Specify Overall UA*): dans ce mode, vous devez fournir l’UA global et DWSIM calculera la chaleur échangée et la température de sortie.

Vous pouvez fournir la perte de charge du fluide chaud dans l’échangeur uniquement pour les modes 1 et 3.

###### *Mode de calcul (Calculation Mode*) {#mode-de-calcul-calculation-mode-1-.unnumbered}

L’aéroréfrigérant (*Air Cooler*) est calculé avec l’équation fondamentale du taux de transfert de chaleur:



\[
Q=UA\Delta T_{ml},
\]


\
où: $Q$ = chaleur transférée, $A$ = surface d’échange thermique (surface externe) et $\Delta T_{ml}$ = différence de température moyenne logarithmique (LMTD). Le bilan d’énergie de chaque courant est:



\[
Q=\dot{m}\,\Delta H,
\]


\
où $\dot{m}$ est le débit massique et $\Delta H$ est la variation d’enthalpie spécifique entre la sortie et l’entrée.

#### Séparateur de constituants (*Component Separator*)

Le séparateur de constituants (*Component Separator*) est une opération unitaire idéalisée de bilan de matière qui répartit les constituants de l’alimentation entre deux courants de produit selon des fractions de répartition ou des débits absolus spécifiés par l’utilisateur. Aucun équilibre thermodynamique n’est résolu pour la séparation elle-même; une fois la répartition des constituants appliquée, le bilan d’énergie et les états de phase des courants de sortie sont calculés par des calculs de flash.

###### *Paramètres d’entrée* {#paramètres-dentrée-7-.unnumbered}

- Courant spécifié: définit le courant auquel les spécifications de séparation seront appliquées. ”0” correspond au courant de sortie 1 (tête) et ”1” correspond au courant de sortie 2 (fond).

###### ***Résultats*** {#résultats-2-.unnumbered}

- Déséquilibre énergétique: différence entre l’enthalpie des courants de sortie et celle des courants d’entrée. Dans certains cas, il peut être interprété comme l’énergie nécessaire pour effectuer la séparation.

#### Plaque à orifice (*Orifice Plate*)

Ce modèle met en œuvre la norme ISO 5167 pour les débitmètres à plaque à orifice mince. Il calcule la pression différentielle aux bornes de l’orifice ainsi que la perte de charge permanente. Utilisé avec l’opération logique Ajustement, il peut servir à retrouver par calcul inverse les débits d’un courant à partir d’une pression différentielle mesurée.

###### *Paramètres d’entrée* {#paramètres-dentrée-8-.unnumbered}

- Prises de pression: sélectionnez l’option qui correspond à la disposition des prises pour la lecture de la pression.

- Diamètre de l’orifice: diamètre intérieur de la plaque.

- Bêta (d/D): rapport entre les diamètres intérieur et extérieur de la plaque.

- Facteur de correction: multiplicateur du débit massique utilisé dans le calcul de la perte de charge à travers l’orifice. La valeur par défaut est 1.

###### ***Résultats*** {#résultats-3-.unnumbered}

- Perte de charge de l’orifice: perte de charge à travers l’orifice. C’est la valeur lue aux prises.

- Perte de charge globale: perte de charge permanente après la récupération de pression en aval. Cette valeur est toujours inférieure ou égale à la pression différentielle de l’orifice.

- Delta T: chute de température à travers l’orifice, en considérant que le processus est une détente adiabatique.

#### Opération unitaire personnalisée (*Custom Unit Operation*)

L’opération unitaire personnalisée (*Custom Unit Operation*) permet à l’utilisateur de définir la logique de calcul avec un script exécuté dans la méthode Calculate() appelée par le solveur du schéma de procédé. Jusqu’à six courants de matière sont disponibles: trois entrées et trois sorties.

Les langages pris en charge sont IronPython, IronRuby, VBScript et JScript. Vous pouvez utiliser dans votre script quelques variables de référence prédéfinies, définies comme des raccourcis vers les objets les plus courants:







**ims1** Courant de matière d’entrée (*Material Stream*) dans l’emplacement 1 (instance de la classe MaterialStream)

**ims2** Courant de matière d’entrée dans l’emplacement 2 (instance de la classe MaterialStream)

**ims3** Courant de matière d’entrée dans l’emplacement 3 (instance de la classe MaterialStream)

**oms1** Courant de matière de sortie dans l’emplacement 1 (instance de la classe MaterialStream)

**oms2** Courant de matière de sortie dans l’emplacement 2 (instance de la classe MaterialStream)

**oms3** Courant de matière de sortie dans l’emplacement 3 (instance de la classe MaterialStream)

**Me** Variable de référence vers l’instance de l’objet UO personnalisé (classe CustomUO UnitOperation)

**Flowsheet** Variable de référence vers l’objet du schéma de procédé actif (classe FormChild) (*Flowsheet*)

**Solver** Instance de la classe du solveur du schéma de procédé, utilisée pour envoyer des commandes au calculateur (classe COMSolver)

**Spreadsheet** Variable de référence vers l’objet Feuille de calcul.



#### Séparateur de solides (*Solids Separator*)

Le séparateur de solides (*Solids Separator*) répartit un courant d’alimentation multiphasique en un produit liquide et un produit solide, selon des efficacités de séparation spécifiées par l’utilisateur pour chaque phase.

###### *Paramètres d’entrée* {#paramètres-dentrée-9-.unnumbered}

- Efficacité de séparation des solides (*Solids Separation Efficiency*): définit la quantité de solides dans le courant liquide. Une efficacité de 100% signifie qu’il n’y a pas de solides dans le courant liquide.

- Efficacité de séparation des liquides (*Liquids Separation Efficiency*): définit la quantité de liquide dans le courant solide. Une efficacité de 100% signifie qu’il n’y a pas de liquide dans le courant solide.

###### *Méthode de calcul* {#méthode-de-calcul-5-.unnumbered}

Le séparateur de solides effectue un bilan de matière par constituant, en répartissant les phases solide et liquide du courant d’entrée entre deux courants de produit distincts selon les efficacités spécifiées.

#### Filtre à gâteau continu (*Continuous Cake Filter*)

Dans un filtre continu, l’alimentation, le filtrat et le gâteau se déplacent à des débits constants en régime permanent. Il est évident que le procédé se compose de plusieurs étapes en série - formation du gâteau, lavage, séchage et décharge - et que chaque étape implique un changement progressif et continu des conditions. La perte de charge à travers le filtre pendant la formation du gâteau est cependant maintenue constante.

###### *Méthode de calcul* {#méthode-de-calcul-6-.unnumbered}

Pour un filtre à gâteau continu, l’équation qui relie les caractéristiques du filtre au taux de production de solides est



\[
\frac{\dot{m_{c}}}{A_{T}}=\frac{\left[2c\alpha\triangle Pfn/\mu+\left(nR_{m}\right)^{2}\right]^{0,5}-nR_{m}}{\alpha},
\]








où:

$\dot{m_{c}}$ taux de production de solides, $kg/s$

$A_{T}$ surface totale du filtre, $m^{2}$

$\Delta P$ perte de charge totale, $Pa$

$f$ fraction de la surface du filtre disponible pour la formation du gâteau

$c$ concentration en solides dans le courant de solides

$\alpha$ résistance spécifique du gâteau, $m/kg$

$R_{m}$ résistance du support filtrant, $m^{-1}$

$n$ vitesse du tambour, $s^{-1}$



###### *Paramètres d’entrée et de sortie* {#paramètres-dentrée-et-de-sortie-.unnumbered}

- Résistance du média filtrant (*Filter Medium Resistance*): résistance du média filtrant à l’écoulement;

- Résistance spécifique du gâteau (*Specific Cake Resistance*): résistance spécifique du gâteau à l’écoulement;

- Durée du cycle (*Cycle Time*): durée du cycle du filtre.

- Humidité relative du gâteau: humidité du gâteau de filtration en % sur base humide;

- Mode de calcul du filtre (*Filter Calculation Mode*): Dimensionnement ou Simulation. Si ***Dimensionnement*** est sélectionné, DWSIM calcule la surface du filtre à partir de la perte de charge totale. Si ***Simulation*** est sélectionné, il fait l’inverse;

- Surface filtrante totale (*Total Filter Area*): surface du filtre mesurée perpendiculairement à la direction de l’écoulement;

- Perte de charge: perte de charge totale à travers le filtre (gâteau + média).

#### Opération unitaire Excel (*Unit Operation*)

L’opération unitaire Excel (tableur) permet d’implémenter des modèles de calcul définis par l’utilisateur dans un classeur Microsoft Excel externe.

Chaque instance de cette opération unitaire est associée à un fichier Excel distinct qui suit un modèle prédéfini. À chaque itération du solveur, DWSIM écrit dans le classeur les données des courants d’entrée et les paramètres définis par l’utilisateur, déclenche le calcul du tableur, puis relit les résultats pour renseigner les courants de sortie. Les paramètres définis par l’utilisateur peuvent être transférés dans les deux sens. Jusqu’à quatre courants de matière peuvent être connectés du côté de l’entrée comme du côté de la sortie. Un courant d’énergie reçoit l’énergie calculée à partir du bilan d’enthalpie global.

###### Paramètres de calcul (*Calculation Parameters*)

Les paramètres de calcul sont définis dans le fichier de définition Excel en tant que paramètres d’entrée.

**Éditeur :** affiche le fichier Excel associé à cette opération unitaire. Cliquez sur le nom du fichier pour ouvrir l’éditeur de l’unité. Une fois le modèle du tableur évalué, DWSIM calcule le bilan d’enthalpie global entre tous les courants d’entrée et de sortie afin de déterminer la chaleur nette apportée ou retirée. Les paramètres de sortie supplémentaires définis dans le classeur sont également relus dans DWSIM.

**Bouton de recherche :** permet de rechercher le fichier Excel à associer à l’opération unitaire

**Bouton Créer :** crée un nouveau fichier de définition à partir du modèle intégré. Le fichier peut ensuite être ouvert et modifié directement dans Excel, et les modifications sont enregistrées depuis Excel.

**Fichier de définition Excel :** le fichier de définition Excel a une structure fixe qui ne doit pas être modifiée. Si vous modifiez la disposition, DWSIM ne pourra plus lire ni écrire correctement les données.

###### Onglet d’entrée

DWSIM écrit les propriétés de tous les courants d’entrée connectés dans la zone bleue. À partir de la ligne 12, tous les composés et leurs débits molaires sont listés. La zone rouge contient les paramètres nécessaires au calcul. Ces paramètres sont affichés dans DWSIM sous le nom « Paramètres de calcul » dans l’onglet des propriétés de ExcelUO. Vous pouvez y lister autant de propriétés que vous le souhaitez. DWSIM lit la liste vers le bas, à partir de l’en-tête, jusqu’à ce qu’il trouve une cellule vide. Chaque paramètre comporte un nom, une valeur, une unité et une annotation.

###### Onglet de sortie

L’onglet de sortie a la même structure que l’onglet d’entrée. Les débits molaires de chaque composé de chaque courant de sortie doivent être écrits dans leurs champs par les procédures de calcul définies par l’utilisateur. Vous devez également calculer la température et la pression de tous les courants qui quittent l’unité. L’enthalpie de chaque courant est calculée automatiquement par DWSIM une fois les calculs Excel terminés.

###### Résultats

DWSIM calcule le bilan d’enthalpie de l’unité comme l’enthalpie des courants de sortie moins l’enthalpie des courants d’entrée. Le résultat de ce calcul est écrit dans le courant d’énergie. Une fois les calculs terminés dans Excel, DWSIM vérifie le bilan matière de l’unité. Si le bilan matière n’est pas correct, DWSIM affiche un message d’erreur.

#### Opération unitaire de schéma de procédé

L’opération unitaire de schéma de procédé (*Flowsheet Unit Operation*) vous permet d’exécuter un fichier de simulation XML comme un bloc à l’intérieur d’un autre schéma de procédé. Cela peut être utile si vous avez une simulation volumineuse et que vous souhaitez la scinder en plusieurs blocs plus petits, qui peuvent être exécutés comme des simulations indépendantes, ce qui facilite la maintenance, les modifications et la correction des erreurs dans les blocs plus petits.

Le transfert de matière entre les schémas de procédé s’effectue composé par composé : tout composé qui ne figure pas dans les deux simulations verra ses données de débit effacées dans le schéma de procédé interne et sera ignoré dans le schéma externe. La matière est transférée vers et depuis le schéma de procédé interne en faisant correspondre les courants d’entrée et de sortie

de matière connectés à l’opération unitaire de schéma de procédé avec des courants du schéma de procédé interne. Outre les informations de débit massique et molaire, la température, la pression et l’enthalpie sont également écrites dans le schéma interne et lues depuis celui-ci.

DWSIM utilise les modèles du paquet de propriétés définis dans le schéma de procédé interne pour effectuer les bilans de matière et d’énergie. Seuls les réglages tels que les calculs en parallèle sur CPU et sur GPU modifient la façon dont DWSIM effectue ses calculs à l’intérieur du bloc, car il utilise les paramètres définis lors de la dernière sauvegarde du schéma de procédé interne.

Vous pouvez sélectionner des paramètres et des propriétés d’objets du schéma de procédé interne pour les exposer au schéma de procédé externe. Vous pouvez ainsi utiliser ces paramètres dans des cas d’optimisation et d’analyse de sensibilité, dans des blocs de script, et aussi les afficher dans le schéma externe.

###### Connexions

Dix ports d’entrée et dix ports de sortie pour courants de matière sont disponibles pour se connecter aux courants de matière du schéma de procédé interne.

Après avoir connecté des courants aux ports, vous devez ouvrir le panneau de commande pour associer les courants connectés aux courants du schéma de procédé interne.

###### Paramètres de calcul

**Fichier de simulation :** sélectionne le fichier de simulation XML à utiliser comme schéma de procédé interne.

**Panneau de commande :** ouvre le panneau de commande pour initialiser le schéma de procédé, définir l’association des courants, exposer les paramètres d’entrée et de sortie du schéma de procédé interne et définir le mode de transfert de matière.

**Initialiser au chargement :** si l’option est activée, initialise le schéma de procédé interne lors de l’ouverture du schéma de procédé principal.

**Mettre à jour les données de procédé à l’enregistrement :** lors de l’enregistrement du fichier de simulation principal, DWSIM met à jour les données de procédé du schéma interne dans le fichier XML sélectionné. Seules les données de procédé des objets calculées par le solveur sont mises à jour. Les autres réglages restent inchangés.

**Rediriger les messages du calculateur :** affiche les détails de calcul du schéma de procédé interne dans la fenêtre de journal du schéma de procédé principal.

**Afficher le schéma de procédé :** affiche le PFD du schéma de procédé interne.

###### Paramètres d’entrée liés

Cette section affiche les paramètres que vous avez sélectionnés dans le panneau de commande pour les utiliser comme paramètres d’entrée dans le schéma de procédé externe. Ils peuvent être modifiés à tout moment et déclenchent alors le calcul du bloc de schéma de procédé.

###### Paramètres de sortie liés

Cette section affiche les paramètres que vous avez sélectionnés dans le panneau de commande pour les utiliser comme paramètres de sortie dans le schéma de procédé externe. Ils sont en lecture seule et ne sont mis à jour qu’une fois le bloc de schéma de procédé calculé avec succès.

###### Résultats

**Erreur du bilan matière :** affiche l’erreur du bilan matière en %. Elle peut servir à détecter les courants orphelins dans le schéma de procédé interne, c’est-à-dire les courants qui jouent le rôle de courants d’entrée ou de sortie dans le schéma interne mais ne sont connectés à aucun courant du schéma principal, car cela peut entraîner de grandes erreurs de bilan matière.

**Panneau de commande :** utilisez le panneau de commande pour initialiser le schéma de procédé. Ce n’est qu’après l’initialisation que vous pourrez établir la connexion et exposer des paramètres du schéma de procédé interne. Vous pouvez aussi utiliser le bouton « Initialiser/Recharger » pour recharger le fichier de simulation après avoir modifié la simulation en l’ouvrant dans une autre fenêtre de DWSIM.

###### Affichage du schéma de procédé interne

En cliquant sur le bouton « Afficher le schéma de procédé » dans la grille des propriétés, vous pouvez consulter le schéma de procédé interne, vérifier les propriétés des objets et la disposition d’ensemble. Vous ne pouvez rien modifier ici, et toute tentative de modification provoquera une erreur.

#### Pile à combustible PEM




![Modèle de pile à combustible PEM](images/screens80/pemfc.png)

*Modèle de pile à combustible PEM*



Les **piles à combustible à membrane échangeuse de protons (PEMFC)**, également appelées piles à combustible à membrane électrolyte polymère (PEM), sont un type de pile à combustible développé principalement pour les applications de transport, ainsi que pour les applications de piles à combustible stationnaires et portables. Leurs caractéristiques distinctives comprennent des plages de température et de pression plus basses (50 à 100 °C) et une membrane électrolyte polymère spéciale conductrice de protons. Les PEMFC produisent de l’électricité et fonctionnent selon le principe inverse de l’électrolyse PEM, qui consomme de l’électricité.

Le modèle de pile à combustible PEM de DWSIM est une interface vers le **modèle statique d’Amphlett** de la **bibliothèque Python OPEM** (<https://www.ecsim.ir/opem/>).

Le modèle statique d’Amphlett a été utilisé pour prédire les performances d’une pile à combustible à membrane échangeuse de protons. Les concepts clés du modèle statique d’Amphlett sont la tension de Nernst, la perte par polarisation d’activation, la perte par polarisation ohmique et la perte par polarisation de concentration. Le modèle statique d’Amphlett adopte une approche mécaniste et empirique pour décrire les performances d’une pile à combustible à membrane échangeuse de protons. Le potentiel standard idéal d’une pile à combustible H2/O2 est de 1.229 V avec de l’eau liquide comme produit. Le potentiel réel de la cellule est inférieur à son potentiel de référence en raison des pertes irréversibles.

Pour plus d’informations sur les entrées et les sorties du modèle, veuillez consulter [https://www.ecsim.ir/opem/doc/Static/Amphlett.html](this link).

#### Électrolyseur d’eau




![Modèle d’électrolyseur d’eau](images/screens80/electrolyzer.png)

*Modèle d’électrolyseur d’eau*



L’électrolyse de l’eau, également appelée décomposition électrochimique de l’eau, est le procédé qui consiste à utiliser de l’électricité pour décomposer l’eau en oxygène et en hydrogène gazeux, par un processus appelé électrolyse. L’hydrogène gazeux ainsi libéré peut être utilisé comme carburant, ou être remélangé à l’oxygène pour produire un gaz oxhydrique, qui est utilisé pour le soudage et d’autres applications.

L’électrolyse de l’eau nécessite une différence de potentiel minimale de 1.23 volt, mais à cette tension, un apport de chaleur externe provenant de l’environnement est nécessaire.

###### Guide de configuration et de calcul {#guide-de-configuration-et-de-calcul-.unnumbered}

- Le modèle d’électrolyseur d’eau (*Water Electrolyzer*) nécessite que l’eau, l’hydrogène et l’oxygène soient ajoutés à la simulation, avec de l’eau liquide présente dans le courant d’entrée.

- Paramètres d’entrée : tension totale et nombre de cellules.

- Paramètres de sortie : tension de la cellule, courant, transfert d’électrons et chaleur perdue.

- Après le calcul, la puissance produite est dirigée vers le courant d’énergie, tandis que la chaleur perdue est ajoutée au courant de matière de sortie, ce qui augmente sa température.

#### Turbine hydroélectrique




![Modèle de turbine hydroélectrique](images/screens80/hydroelectricturbine.png)

*Modèle de turbine hydroélectrique*



Une turbine hydroélectrique (*Hydroelectric Turbine*) est une machine rotative qui convertit l’énergie cinétique et l’énergie potentielle de l’eau en travail mécanique.

Les turbines hydrauliques ont été mises au point au XIXe siècle et ont été largement utilisées comme source d’énergie industrielle avant l’arrivée des réseaux électriques. Aujourd’hui, elles servent surtout à produire de l’électricité. On les trouve principalement dans les barrages, où elles produisent de l’électricité à partir de l’énergie potentielle de l’eau.

###### Guide de configuration et de calcul {#guide-de-configuration-et-de-calcul-1-.unnumbered}

- Le modèle de turbine hydroélectrique convertit la hauteur et la vitesse du courant d’entrée en énergie utilisable par le procédé.

- Paramètres d’entrée : hauteur statique, vitesse d’entrée, vitesse de sortie et rendement.

- Paramètres de sortie : hauteur cinétique, hauteur totale, puissance produite.

- La puissance produite est calculée à partir de



\[
P=\eta\,\rho\,g\,h\,q
\]


où :







$P$ puissance produite (W)

$\eta$ rendement (0.00-1.00)

$\rho$ masse volumique du fluide (kg/m3)

$g$ accélération de la pesanteur (9.81 m/s2)

$h$ hauteur totale (m)



- La hauteur totale est calculée à partir de



\[
h=h_{s}+h_{v}
\]


où







$h_{s}$ hauteur statique (m)

$h_{v}$ hauteur cinétique (m), calculée à partir de





\[
h_{v}=\frac{v_{in}^{2}-v_{out}^{2}}{2g}
\]


#### Éolienne




![Modèle d’éolienne](images/screens80/windturbine.png)

*Modèle d’éolienne*



Une éolienne est un dispositif qui convertit l’énergie cinétique du vent en énergie électrique. Des centaines de milliers de grandes éoliennes sont regroupées dans des installations appelées parcs éoliens. Elles constituent une source d’énergie renouvelable intermittente de plus en plus importante et sont utilisées dans de nombreux pays pour réduire les coûts de l’énergie et la dépendance aux combustibles fossiles.

###### Guide de configuration et de calcul {#guide-de-configuration-et-de-calcul-2-.unnumbered}

- Le modèle d’éolienne (*Wind Turbine*) convertit l’énergie de l’air (le vent) en énergie utilisable par le procédé.

- Paramètres d’entrée : vitesse du vent, température et pression atmosphériques, humidité relative, diamètre du rotor, rendement et nombre d’unités.

- Paramètres de sortie : puissance produite, puissance théorique maximale et masse volumique de l’air calculée.

- Les conditions atmosphériques sont utilisées pour calculer la masse volumique de l’air.

- La conservation de la masse exige que la quantité d’air qui entre dans une turbine soit égale à celle qui en sort. En conséquence, la loi de Betz donne la puissance éolienne maximale qu’une éolienne peut extraire, soit 16⁄27 (59.3 %) du taux auquel l’énergie cinétique de l’air arrive sur la turbine (réf. [T̈he Physics of Wind Turbines Kira Grogg Carleton College, 2005, p. 8̈](http://apps.carleton.edu/campus/library/digitalcommons/assets/pacp_7.pdf)).

- La puissance théorique maximale d’une machine éolienne est donc égale à 16/27 fois le taux auquel l’énergie cinétique de l’air arrive sur la surface effective du disque de la machine. Si la surface effective du disque est $A$ et la vitesse du vent $v$ , la puissance théorique maximale $P_{max}$ est :



\[
{\displaystyle P_{max}=\frac{16}{27}\frac{1}{2}\rho v^{3}A=\frac{8}{27}\rho v^{3}A},
\]


où $ρ$ est la masse volumique de l’air. La puissance réellement produite est donnée par



\[
{\displaystyle P=}n\,\eta\,P_{max}
\]


#### Panneau solaire




![Modèle de panneau solaire](images/screens80/solarpanel.png)

*Modèle de panneau solaire*



Un panneau de cellules solaires, panneau solaire électrique, module photovoltaïque (PV) ou panneau solaire est un assemblage de cellules photovoltaïques monté dans un cadre en vue de son installation. Les panneaux solaires utilisent la lumière du soleil comme source d’énergie pour produire de l’électricité en courant continu. Un ensemble de modules PV s’appelle un panneau PV, et un système de panneaux PV s’appelle un champ. Les champs d’un système photovoltaïque fournissent de l’électricité solaire aux équipements électriques.

###### Guide de configuration et de calcul {#guide-de-configuration-et-de-calcul-3-.unnumbered}

- Le panneau solaire (*Solar Panel*) convertit l’énergie du rayonnement solaire en énergie utilisable par le procédé.

- Paramètres d’entrée : rayonnement solaire (kW/m2), surface du panneau, rendement du panneau et nombre de panneaux.

- Paramètres de sortie : puissance produite.

- La puissance produite est calculée à partir de



\[
{\displaystyle P=}\eta\,n\,S\,A\,
\]


où







$P$ puissance produite (kW)

$\eta$ rendement du panneau

$n$ nombre de panneaux

$S$ rayonnement solaire (kW/m2)

$A$ surface du panneau (m2)



#### Four

##### Vue d’ensemble

Le four (*Fired Heater*), également appelé four de procédé ou four à chauffe directe, est une opération unitaire très utilisée dans le raffinage du pétrole et les procédés pétrochimiques. Il transfère la chaleur dégagée par la combustion d’un combustible, généralement du gaz combustible de raffinerie ou du gaz naturel, à un fluide de procédé qui circule dans des tubes à l’intérieur du four.

Cette implémentation de DWSIM modélise un four à deux zones composé d’une section de radiation, d’une section de choc facultative et d’une section de convection, surmontées d’une cheminée. Le modèle accepte deux courants de matière en entrée : le fluide de procédé à chauffer et le courant de gaz combustible. Il produit deux courants de sortie : le fluide de procédé chauffé et les fumées évacuées.

##### Configurations de four prises en charge

Le modèle prend en charge trois géométries de four : cylindrique vertical à chauffe par le bas (enveloppe cylindrique avec un serpentin de tubes vertical et des brûleurs au sol), boîte horizontale (cabine rectangulaire avec des passes de tubes horizontales) et boîte verticale (cabine rectangulaire avec des passes de tubes verticales le long des parois latérales et des brûleurs au sol, la configuration la plus courante dans le raffinage du pétrole).

##### Modes de fonctionnement

Le four peut être spécifié selon trois modes. En mode température de sortie, l’utilisateur spécifie la température de sortie souhaitée du procédé et le modèle calcule la consommation de combustible nécessaire. En mode puissance, l’utilisateur spécifie la puissance totale absorbée et le modèle calcule la consommation de combustible et la température de sortie du procédé. En mode débit de combustible, l’utilisateur spécifie le débit du courant de combustible sous la forme d’un courant de matière et le modèle calcule la puissance absorbée et la température de sortie du procédé.

##### Connexions

L’opération unitaire comporte quatre connexions de courants. L’entrée procédé est un courant de matière qui transporte le fluide de procédé froid entrant dans la section de convection, et pour lequel la température, la pression, le débit et la composition sont requis. L’entrée combustible est un courant de matière qui transporte le gaz combustible ou le combustible liquide entrant dans les brûleurs, dont la composition sert aux calculs de combustion stœchiométrique. La sortie procédé est un courant de matière qui transporte le fluide de procédé chaud quittant la section de radiation. La sortie des fumées est un courant de matière qui transporte les produits de combustion quittant la section de convection, avec une composition comprenant $CO_{2}$ , $H_{2}O$ , $N_{2}$ , $O_{2}$ et $SO_{2}$ .

##### Modèle de combustion

Le modèle de combustion calcule la combustion stœchiométrique du courant de combustible à partir de sa composition molaire. Chaque composé combustible subit une oxydation complète.

###### Réactions de combustion

Pour un hydrocarbure général $\text{C}_{n}\text{H}_{m}$ :



\[
\text{C}_{n}\text{H}_{m}+\left(n+\frac{m}{4}\right)\text{O}_{2}\rightarrow n\,\text{CO}_{2}+\frac{m}{2}\,\text{H}_{2}\text{O}
\]


Pour l’hydrogène :



\[
\text{H}_{2}+\frac{1}{2}\,\text{O}_{2}\rightarrow\text{H}_{2}\text{O}
\]


Pour le monoxyde de carbone :



\[
\text{CO}+\frac{1}{2}\,\text{O}_{2}\rightarrow\text{CO}_{2}
\]


Pour le sulfure d’hydrogène :



\[
\text{H}_{2}\text{S}+\frac{3}{2}\,\text{O}_{2}\rightarrow\text{SO}_{2}+\text{H}_{2}\text{O}
\]


###### Composés combustibles pris en charge

| **Composé** | **Formule** | $\nu_{\text{O}_{2}}$ | $\nu_{\text{CO}_{2}}$ | $\nu_{\text{H}_{2}\text{O}}$ | **PCI \[kJ/mol\]** |
|:---|:--:|:--:|:--:|:--:|:--:|
| Méthane | CH$_{4}$ | 2.0 | 1 | 2 | 802.3 |
| Éthane | C$_{2}$H$_{6}$ | 3.5 | 2 | 3 | 1427.8 |
| Propane | C$_{3}$H$_{8}$ | 5.0 | 3 | 4 | 2043.9 |
| n-Butane | C$_{4}$H$_{10}$ | 6.5 | 4 | 5 | 2657.3 |
| n-Pentane | C$_{5}$H$_{12}$ | 8.0 | 5 | 6 | 3272.1 |
| Hydrogène | H$_{2}$ | 0.5 | 0 | 1 | 241.8 |
| Monoxyde de carbone | CO | 0.5 | 1 | 0 | 283.0 |
| Sulfure d’hydrogène | H$_{2}$S | 1.5 | 0 | 1 | 518.0 |
| Éthylène | C$_{2}$H$_{4}$ | 3.0 | 2 | 2 | 1323.1 |
| Propylène | C$_{3}$H$_{6}$ | 4.5 | 3 | 3 | 1926.4 |

Coefficients stœchiométriques et pouvoirs calorifiques inférieurs des composés combustibles pris en charge.

###### Besoin en air

Le besoin total en oxygène stœchiométrique est :



\[
\dot{n}_{\text{O}_{2},\text{stoich}}=\sum_{i}\dot{n}_{f,i}\;\nu_{\text{O}_{2},i}
\]


où $\dot{n}_{f,i}$ est le débit molaire du composant combustible $i$ , $\nu_{\text{O}_{2},i}$ est le coefficient stœchiométrique de $\text{O}_{2}$ pour ce composant, et la sommation porte sur toutes les espèces combustibles du courant de combustible.

Le débit molaire d’air réel, qui tient compte de l’excès d’air fractionnaire $e_{a}$ , est :



\[
\dot{n}_{\text{air}}=\frac{\dot{n}_{\text{O}_{2},\text{stoich}}}{y_{\text{O}_{2},\text{air}}}\left(1+e_{a}\right)
\]


où $y_{\text{O}_{2},\text{air}}=0.2095$ est la fraction molaire de $\text{O}_{2}$ dans l’air sec et $e_{a}$ est l’excès d’air fractionnaire (p. ex. $e_{a}=0.15$ pour $15\%$ d’excès). La composition de l’air est supposée égale à $20.95\%$ $\text{O}_{2}$ , $78.08\%$ $\text{N}_{2}$ et $0.93\%$ $\text{Ar}$ en base molaire, avec environ $1\%$ d’humidité.

###### Chaleur dégagée

La chaleur totale dégagée par la combustion, sur la base du pouvoir calorifique inférieur, est :



\[
Q_{\text{rel}}=\sum_{i}\dot{n}_{f,i}\cdot\text{LHV}_{i}
\]


où $\text{LHV}_{i}$ est le pouvoir calorifique inférieur du composant combustible $i$ en $\text{J}/\text{mol}$ .

###### Température adiabatique de flamme

La température adiabatique de flamme $T_{\text{flame}}$ est obtenue en résolvant le bilan d’enthalpie par itération :



\[
Q_{\text{rel}}+\dot{n}_{\text{air}}\int_{T_{\text{ref}}}^{T_{\text{air}}}C_{p,\text{air}}(T)\,dT=\sum_{j}\dot{n}_{fg,j}\int_{T_{\text{ref}}}^{T_{\text{flame}}}C_{p,j}(T)\,dT
\]


où $T_{\text{ref}}=298.15\;\text{K}$ est la température de référence, $T_{\text{air}}$ est la température d’entrée de l’air de combustion, $C_{p,j}(T)$ sont des fonctions polynomiales de capacité calorifique pour chaque espèce $j$ des fumées, et $\dot{n}_{fg,j}$ est le débit molaire de l’espèce $j$ des fumées. Le modèle utilise l’itération de Newton–Raphson pour résoudre $T_{\text{flame}}$ .

###### Corrélations de capacité calorifique

Les capacités calorifiques molaires $C_{p}$ \[ $\text{J}/(\text{mol}\cdot\text{K})$ \] sont exprimées sous la forme de polynômes du troisième ordre en fonction de la température $T$ \[K\] :



\[
C_{p}(T)=a+bT+cT^{2}+dT^{3}
\]


où $a$ , $b$ , $c$ et $d$ sont des coefficients propres à chaque espèce, listés dans le Tableau  [1](#tab:Cp_coefficients) .



<a id="tab:Cp_coefficients"></a>



| **Espèces** | $a$ | $b$ | $c$ | $d$ |
|:---|:--:|:--:|:--:|:--:|
| $\text{CO}_{2}$ | 22.26 | $5.981\times10^{-2}$ | $-3.501\times10^{-5}$ | $7.469\times10^{-9}$ |
| $\text{H}_{2}\text{O}$ | 32.24 | $1.924\times10^{-3}$ | $1.055\times10^{-5}$ | $-3.596\times10^{-9}$ |
| $\text{N}_{2}$ | 28.90 | $-1.571\times10^{-3}$ | $8.081\times10^{-6}$ | $-2.873\times10^{-9}$ |
| $\text{O}_{2}$ | 25.48 | $1.520\times10^{-2}$ | $-7.156\times10^{-6}$ | $1.312\times10^{-9}$ |
| $\text{SO}_{2}$ | 25.78 | $5.795\times10^{-2}$ | $-3.812\times10^{-5}$ | $8.612\times10^{-9}$ |
| $\text{Ar}$ | 20.786 | 0 | 0 | 0 |

Tableau 1: Coefficients polynomiaux de la capacité calorifique molaire $C_{p}$ \[$\text{J}/(\text{mol}\cdot\text{K})$\].



##### Modèle de la section de radiation

La section de radiation est la principale zone de transfert de chaleur, dans laquelle le fluide de procédé absorbe la chaleur essentiellement par rayonnement thermique des gaz de combustion chauds et des parois réfractaires. Le modèle utilise la méthode de Lobo–Evans (Lobo et Evans, 1939).

###### Longueur moyenne de parcours du rayonnement

La longueur moyenne de parcours du rayonnement $L_{b}$ pour le volume de gaz de combustion est calculée comme suit :



\[
L_{b}=0.9\times\frac{3.6\,V_{\text{chamber}}}{A_{\text{chamber}}}
\]


où $V_{\text{chamber}}$ est le volume de la chambre \[ $\text{m}^{3}$ \] et $A_{\text{chamber}}$ est la surface interne totale \[ $\text{m}^{2}$ \]. Le facteur $0.9$ est la correction qui permet de passer de la limite optiquement mince à la longueur moyenne de parcours réelle.

###### Émissivité des gaz (méthode de Hottel)

L’émissivité totale des gaz de combustion $\varepsilon_{g}$ est calculée comme la somme des contributions de $\text{CO}_{2}$ et de $\text{H}_{2}\text{O}$ avec une correction de recouvrement $\Delta\varepsilon$ :



\[
\varepsilon_{g}=\varepsilon_{\text{CO}_{2}}+\varepsilon_{\text{H}_{2}\text{O}}-\Delta\varepsilon
\]


Les émissivités individuelles $\varepsilon_{\text{CO}_{2}}$ et $\varepsilon_{\text{H}_{2}\text{O}}$ sont des fonctions du produit de la pression partielle par la longueur de parcours $pL$ \[ $\text{atm}\cdot\text{m}$ \] et de la température du gaz, évaluées à partir de corrélations de Hottel simplifiées. La correction de recouvrement $\Delta\varepsilon$ tient compte de l’interférence spectrale entre les bandes de $\text{CO}_{2}$ et de $\text{H}_{2}\text{O}$ :



\[
\Delta\varepsilon=0.02\;\frac{p_{\text{H}_{2}\text{O}}L}{(p_{\text{CO}_{2}}+p_{\text{H}_{2}\text{O}})L}\;\left(1-\frac{p_{\text{H}_{2}\text{O}}L}{(p_{\text{CO}_{2}}+p_{\text{H}_{2}\text{O}})L}\right)\;(p_{\text{CO}_{2}}+p_{\text{H}_{2}\text{O}})L
\]


où $p_{\text{CO}_{2}}$ et $p_{\text{H}_{2}\text{O}}$ sont les pressions partielles de $\text{CO}_{2}$ et de $\text{H}_{2}\text{O}$ dans les fumées \[atm\] et $L$ est la longueur moyenne de parcours du rayonnement $L_{b}$ \[m\].

###### Facteur d’échange

Le facteur d’échange total $\mathcal{F}$ tient compte de la disposition géométrique des tubes et des parois réfractaires à l’aide de la formulation de Lobo–Evans :



\[
\mathcal{F}=\frac{1}{\dfrac{1}{\varepsilon_{g}}+\dfrac{A_{cp}}{A_{cp}+A_{r}}\left(\dfrac{1}{\varepsilon_{t}}-1\right)}
\]


où $\varepsilon_{g}$ est l’émissivité des gaz, $\varepsilon_{t}$ est l’émissivité de la surface des tubes (typiquement $0.9$ pour l’acier oxydé), $A_{cp}$ est la surface du plan froid (la surface projetée du faisceau de tubes vue depuis la flamme) \[ $\text{m}^{2}$ \], et $A_{r}$ est la surface réfractaire exposée \[ $\text{m}^{2}$ \].

###### Facteur de surface du plan froid (alpha)

La fraction du plan de tubes qui intercepte le rayonnement est caractérisée par le facteur alpha $\alpha$ , qui dépend du diamètre extérieur des tubes $D_{o}$ et de l’entraxe des tubes $S$ :



\[
\alpha=1-\left(1-\frac{D_{o}}{S}\right)\sqrt{1-\left(\frac{D_{o}}{S}\right)^{2}}-\frac{1}{\pi}\arcsin\left(\frac{D_{o}}{S}\right)
\]


La surface effective du plan froid est alors $A_{cp,\text{eff}}=\alpha\;A_{cp}$ , où $A_{cp}=N_{t}\;D_{o}\;L_{t}$ est la surface totale du plan projeté, $N_{t}$ est le nombre de tubes et $L_{t}$ est la longueur effective des tubes.

###### Transfert de chaleur par rayonnement

La chaleur absorbée dans la section de radiation $Q_{\text{rad}}$ comprend une composante radiative dominante et une composante convective mineure :



\[
Q_{\text{rad}}=\mathcal{F}\;\sigma\;A_{cp,\text{eff}}\left(T_{g,\text{mean}}^{4}-T_{t}^{4}\right)+h_{c,\text{rad}}\;A_{t}\left(T_{g,\text{mean}}-T_{t}\right)
\]


où $\sigma=5.67\times10^{-8}$ $\text{W}/(\text{m}^{2}\cdot\text{K}^{4})$ est la constante de Stefan–Boltzmann, $T_{g,\text{mean}}=(T_{\text{flame}}+T_{bw})/2$ est la température moyenne des gaz dans la section de radiation, $T_{t}$ est la température moyenne de la surface des tubes \[K\], $A_{t}$ est la surface extérieure totale des tubes $A_{t}=N_{t}\;\pi\;D_{o}\;L_{t}$ \[ $\text{m}^{2}$ \], et $h_{c,\text{rad}}\approx11.4$ $\text{W}/(\text{m}^{2}\cdot\text{K})$ est le coefficient de convection naturelle à l’intérieur de la chambre de radiation.

###### Température du bridgewall

La température du bridgewall $T_{bw}$ (température des gaz à la sortie de la section de radiation, à l’entrée de la section de convection) est obtenue par résolution itérative du bilan énergétique :



\[
Q_{\text{rad}}+\dot{n}_{fg}\;C_{p,fg}(T_{bw})\;\left(T_{bw}-T_{\text{ref}}\right)=Q_{\text{rel}}\left(1-f_{\text{wall}}\right)
\]


où $\dot{n}_{fg}$ est le débit molaire total des fumées \[ $\text{mol}/\text{s}$ \], $C_{p,fg}(T_{bw})$ est la capacité calorifique molaire moyenne du mélange de fumées évaluée à $T_{bw}$ \[ $\text{J}/(\text{mol}\cdot\text{K})$ \], $T_{\text{ref}}=298.15\;\text{K}$ est la température de référence, $Q_{\text{rel}}$ est la chaleur totale dégagée par la combustion \[W\], et $f_{\text{wall}}$ est la fraction de perte de chaleur à travers les parois du four (typiquement $0.02$ ). L’itération est effectuée avec la méthode de Newton–Raphson.

###### Température de peau des tubes

La température moyenne du métal des tubes (température de peau) $T_{\text{skin}}$ est essentielle pour le dimensionnement métallurgique et est calculée à partir du modèle de résistances thermiques de l’intérieur vers l’extérieur :



\[
T_{\text{skin}}=T_{\text{process}}+\dot{q}_{\text{avg}}\left(\frac{D_{o}}{D_{i}\;h_{\text{int}}}+\frac{D_{o}}{2k_{w}}\ln\frac{D_{o}}{D_{i}}\right)
\]


où $T_{\text{process}}$ est la température du fluide de procédé dans la masse \[K\], $\dot{q}_{\text{avg}}=Q_{\text{rad}}/A_{t}$ est le flux thermique moyen \[ $\text{W}/\text{m}^{2}$ \], $D_{o}$ est le diamètre extérieur des tubes \[m\], $D_{i}$ est le diamètre intérieur des tubes \[m\], $h_{\text{int}}$ est le coefficient de film interne du fluide de procédé \[ $\text{W}/(\text{m}^{2}\cdot\text{K})$ \], et $k_{w}$ est la conductivité thermique du matériau de la paroi des tubes \[ $\text{W}/(\text{m}\cdot\text{K})$ \].

La température de peau maximale $T_{\text{skin,max}}$ tient compte de la variation circonférentielle du flux thermique grâce à un facteur $f_{\text{circ}}\approx1.5$ pour les tubes à rangée unique adossés au réfractaire :



\[
T_{\text{skin,max}}=T_{\text{process}}+f_{\text{circ}}\;\dot{q}_{\text{avg}}\left(\frac{D_{o}}{D_{i}\;h_{\text{int}}}+\frac{D_{o}}{2k_{w}}\ln\frac{D_{o}}{D_{i}}\right)
\]


##### Modèle de la section de choc

La section de choc se compose d’une ou deux rangées de tubes nus (sans ailettes) situées entre la section de radiation et la section de convection. Ces tubes reçoivent à la fois le rayonnement direct de la chambre de radiation et le transfert de chaleur par convection des fumées qui les traversent. La puissance totale absorbée par la section de choc $Q_{\text{shield}}$ est :



\[
Q_{\text{shield}}=f_{r}\;\varepsilon_{g}\;\sigma\;A_{\text{shield}}\left(T_{bw}^{4}-T_{t,s}^{4}\right)+h_{c,s}\;A_{\text{shield}}\left(T_{bw}-T_{t,s}\right)
\]


où $f_{r}$ est la fraction de la chaleur radiante qui atteint la section de choc (typiquement $0.08$ - $0.12$ ), $A_{\text{shield}}$ est la surface totale des tubes dans la section de choc \[ $\text{m}^{2}$ \], $T_{t,s}$ est la température de surface des tubes dans la section de choc \[K\], et $h_{c,s}$ est le coefficient de convection pour les fumées qui traversent les tubes de la section de choc \[ $\text{W}/(\text{m}^{2}\cdot\text{K})$ \].

La température des gaz à la sortie de la section de choc $T_{g,\text{out,shield}}$ est obtenue à partir du bilan énergétique du côté des gaz :



\[
T_{g,\text{out,shield}}=T_{bw}-\frac{Q_{\text{shield}}}{\dot{n}_{fg}\;C_{p,fg}(T_{bw})}
\]


##### Modèle de la section de convection

La section de convection récupère de la chaleur supplémentaire des fumées lorsqu’elles traversent un faisceau de tubes (souvent à ailettes) avant de sortir par la cheminée. Le modèle utilise la corrélation de Zukauskas pour l’écoulement transversal sur des faisceaux de tubes.

###### Coefficient de transfert de chaleur externe

Le nombre de Nusselt $\text{Nu}$ pour un écoulement transversal sur un faisceau de tubes est :



\[
\text{Nu}=C_{1}\;C_{2}\;\text{Re}^{m}\;\text{Pr}^{0.36}
\]


où $\text{Re}=\rho_{g}\;V_{\max}\;D_{o}/\mu_{g}$ est le nombre de Reynolds basé sur la vitesse maximale $V_{\max}$ dans la section de passage minimale, $\text{Pr}=\mu_{g}\;C_{p,g}/(k_{g}\;M_{fg})$ est le nombre de Prandtl des fumées, $\rho_{g}$ est la masse volumique du gaz \[ $\text{kg}/\text{m}^{3}$ \], $\mu_{g}$ est la viscosité dynamique \[ $\text{Pa}\cdot\text{s}$ \], $k_{g}$ est la conductivité thermique \[ $\text{W}/(\text{m}\cdot\text{K})$ \], et les constantes $C_{1}$ et $m$ dépendent de la plage de Reynolds et de la disposition des tubes, comme indiqué dans le Tableau  [2](#tab:zukauskas) .



<a id="tab:zukauskas"></a>



<table>
<caption>Tableau 2: Constantes de la corrélation de Zukauskas pour l’écoulement transversal sur des faisceaux de tubes.</caption>
<thead>
<tr>
<th style="text-align: left;"><strong>Plage de Re</strong></th>
<th colspan="2" style="text-align: center;"><strong>En ligne</strong></th>
<th style="text-align: center;"></th>
<th colspan="2" style="text-align: center;"><strong>En quinconce</strong></th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;"><span>2-3</span></td>
<td style="text-align: center;"><span class="math inline">\(C_{1}\)</span></td>
<td style="text-align: center;"><span class="math inline">\(m\)</span></td>
<td style="text-align: center;"></td>
<td style="text-align: center;"><span class="math inline">\(C_{1}\)</span></td>
<td style="text-align: center;"><span class="math inline">\(m\)</span></td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(\text{Re}&lt;500\)</span></td>
<td style="text-align: center;">0.9</td>
<td style="text-align: center;">0.4</td>
<td style="text-align: center;"></td>
<td style="text-align: center;">1.04</td>
<td style="text-align: center;">0.4</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(500\leq\text{Re}&lt;10^{3}\)</span></td>
<td style="text-align: center;">0.52</td>
<td style="text-align: center;">0.5</td>
<td style="text-align: center;"></td>
<td style="text-align: center;">0.71</td>
<td style="text-align: center;">0.5</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(10^{3}\leq\text{Re}&lt;2\times10^{5}\)</span></td>
<td style="text-align: center;">0.27</td>
<td style="text-align: center;">0.63</td>
<td style="text-align: center;"></td>
<td style="text-align: center;">0.35</td>
<td style="text-align: center;">0.63</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(\text{Re}\geq2\times10^{5}\)</span></td>
<td style="text-align: center;">0.033</td>
<td style="text-align: center;">0.8</td>
<td style="text-align: center;"></td>
<td style="text-align: center;">0.031</td>
<td style="text-align: center;">0.8</td>
</tr>
</tbody>
</table>



Le facteur de correction de rangées $C_{2}$ tient compte du nombre de rangées de tubes $N_{r}$ :



\[
C_{2}\approx0.70+0.30\;\frac{N_{r}}{20}\quad\text{for }N_{r}<20;\quad C_{2}=1\quad\text{for }N_{r}\geq20
\]


Le coefficient de transfert de chaleur externe $h_{o}$ \[ $\text{W}/(\text{m}^{2}\cdot\text{K})$ \] est alors :



\[
h_{o}=\frac{\text{Nu}\;k_{g}}{D_{o}}
\]


où $k_{g}$ est la conductivité thermique des fumées \[ $\text{W}/(\text{m}\cdot\text{K})$ \] et $D_{o}$ est le diamètre extérieur des tubes \[m\].

###### Rendement des ailettes

Pour les tubes à ailettes, le rendement de l’ailette annulaire $\eta_{f}$ est calculé à l’aide de la solution de Harper-Brown :



\[
\eta_{f}=\frac{\tanh(m\,r_{1}\,\phi)}{m\,r_{1}\,\phi}
\]


où le paramètre $m$ et la correction géométrique $\phi$ sont définis comme suit :



\[
\begin{align}
m & =\sqrt{\frac{2\,h_{o}}{k_{f}\,t_{f}}}\\
\phi & =\left(\frac{r_{2}}{r_{1}}-1\right)\left(1+0.35\ln\frac{r_{2}}{r_{1}}\right)
\end{align}
\]


avec $r_{1}=D_{o}/2$ le rayon extérieur du tube \[m\], $r_{2}=r_{1}+H_{f}$ le rayon en bout d’ailette \[m\], $H_{f}$ la hauteur de l’ailette \[m\], $k_{f}$ la conductivité thermique du matériau de l’ailette \[ $\text{W}/(\text{m}\cdot\text{K})$ \], et $t_{f}$ l’épaisseur de l’ailette \[m\].

###### Coefficient de transfert de chaleur global

Le coefficient de transfert de chaleur global $U$ \[ $\text{W}/(\text{m}^{2}\cdot\text{K})$ \], rapporté à la surface externe, est :



\[
U=\frac{1}{\dfrac{1}{h_{o}\,\eta_{f}}+R_{\text{foul}}+\dfrac{D_{o}}{2k_{w}}\ln\dfrac{D_{o}}{D_{i}}+\dfrac{D_{o}}{D_{i}\,h_{\text{int}}}}
\]


où $h_{o}$ est le coefficient de transfert de chaleur externe (côté gaz), $\eta_{f}$ est le rendement des ailettes (égal à $1.0$ pour des tubes nus), $R_{\text{foul}}$ est la résistance d’encrassement \[ $\text{m}^{2}\cdot\text{K}/\text{W}$ \] (typiquement $0.0002$ pour un service avec des fumées propres), $k_{w}$ est la conductivité thermique de la paroi des tubes \[ $\text{W}/(\text{m}\cdot\text{K})$ \], $D_{o}$ et $D_{i}$ sont les diamètres extérieur et intérieur des tubes \[m\], et $h_{\text{int}}$ est le coefficient de film interne (côté procédé) \[ $\text{W}/(\text{m}^{2}\cdot\text{K})$ \].

###### Calcul de la puissance

La chaleur transférée dans la section de convection $Q_{\text{conv}}$ \[W\] est :



\[
Q_{\text{conv}}=U\;A_{\text{eff}}\;\Delta T_{\text{lm}}
\]


où $A_{\text{eff}}$ est la surface effective (pondérée par les ailettes) \[ $\text{m}^{2}$ \] et $\Delta T_{\text{lm}}$ est la différence de température moyenne logarithmique pour un écoulement à contre-courant \[K\] :



\[
\Delta T_{\text{lm}}=\frac{\left(T_{g,\text{in}}-T_{p,\text{out}}\right)-\left(T_{g,\text{out}}-T_{p,\text{in}}\right)}{\ln\dfrac{T_{g,\text{in}}-T_{p,\text{out}}}{T_{g,\text{out}}-T_{p,\text{in}}}}
\]


Ici, $T_{g,\text{in}}$ est la température d’entrée des gaz dans le faisceau de convection (égale à $T_{g,\text{out,shield}}$ , la sortie de la section de choc) \[K\], $T_{g,\text{out}}$ est la température de sortie des gaz \[K\], $T_{p,\text{in}}$ est la température d’entrée du fluide de procédé dans la section de convection \[K\], et $T_{p,\text{out}}$ est la température du fluide de procédé à la sortie de la section de convection et à l’entrée de la section de radiation \[K\].

##### Modèle de tirage

###### Tirage naturel

Le tirage disponible $\Delta P_{\text{draft}}$ \[Pa\] de la cheminée est généré par la différence de masse volumique entre l’air ambiant et les fumées chaudes :



\[
\Delta P_{\text{draft}}=g\;H_{\text{stack}}\left(\rho_{\text{amb}}-\rho_{fg}\right)
\]


où $g=9.81$ $\text{m}/\text{s}^{2}$ est l’accélération de la pesanteur, $H_{\text{stack}}$ est la hauteur de la cheminée \[m\], $\rho_{\text{amb}}$ est la masse volumique de l’air ambiant \[ $\text{kg}/\text{m}^{3}$ \], et $\rho_{fg}$ est la masse volumique des fumées à la température de la cheminée \[ $\text{kg}/\text{m}^{3}$ \], calculée à partir de la loi des gaz parfaits :



\[
\rho_{fg}=\frac{P\;M_{fg}}{R\;T_{\text{stack}}}
\]


où $P$ est la pression absolue \[Pa\], $M_{fg}$ est la masse molaire moyenne des fumées \[ $\text{kg}/\text{mol}$ \], $R=8.314$ $\text{J}/(\text{mol}\cdot\text{K})$ est la constante universelle des gaz parfaits, et $T_{\text{stack}}$ est la température des fumées à la cheminée \[K\]. La loi des gaz parfaits convient au calcul de la masse volumique des fumées et de l’air ambiant, car ces gaz sont à une pression proche de la pression atmosphérique et à température élevée, où le facteur de compressibilité $Z\approx1.000$ . La masse volumique côté procédé, en revanche, est obtenue à partir du paquet de propriétés (voir Perte de charge côté procédé ci-dessous).

###### Pertes de charge

La perte de charge de la section de convection $\Delta P_{\text{conv}}$ \[Pa\] est estimée par une approche fondée sur le nombre d’Euler :



\[
\Delta P_{\text{conv}}=\text{Eu}\;N_{r}\;\frac{\rho_{g}\;V_{\max}^{2}}{2}
\]


où $\text{Eu}$ est le nombre d’Euler (environ $1.0$ pour une disposition en quinconce et $0.7$ pour une disposition en ligne), $N_{r}$ est le nombre de rangées de tubes, $\rho_{g}$ est la masse volumique du gaz à la température moyenne de convection \[ $\text{kg}/\text{m}^{3}$ \], et $V_{\max}$ est la vitesse maximale du gaz dans la section de passage minimale \[ $\text{m}/\text{s}$ \].

La perte de charge par frottement dans la cheminée $\Delta P_{\text{stack}}$ \[Pa\] est estimée par l’équation de Darcy–Weisbach :



\[
\Delta P_{\text{stack}}=f\;\frac{H_{\text{stack}}}{D_{\text{stack}}}\;\frac{\rho_{fg}\;V_{\text{stack}}^{2}}{2}
\]


où $f$ est le facteur de frottement de Darcy (typiquement $0.02$ ), $D_{\text{stack}}$ est le diamètre intérieur de la cheminée \[m\], $\rho_{fg}$ est la masse volumique des fumées dans les conditions de la cheminée \[ $\text{kg}/\text{m}^{3}$ \], et $V_{\text{stack}}$ est la vitesse des fumées à l’intérieur de la cheminée \[ $\text{m}/\text{s}$ \].

Le tirage net $\Delta P_{\text{net}}$ \[Pa\] est :



\[
\Delta P_{\text{net}}=\Delta P_{\text{draft}}-\Delta P_{\text{conv}}-\Delta P_{\text{rad}}-\Delta P_{\text{stack}}
\]


où $\Delta P_{\text{rad}}$ est la perte de charge à travers la chambre de radiation (typiquement faible, d’environ $5\;\text{Pa}$ pour une chambre de combustion ouverte). Une valeur positive de $\Delta P_{\text{net}}$ indique que le système est à tirage naturel, tandis qu’une valeur négative signifie qu’un tirage forcé ou induit est nécessaire.

##### Efficacité thermique

L’efficacité thermique globale $\eta$ est :



\[
\eta=1-\frac{Q_{\text{stack}}}{Q_{\text{rel}}}-f_{\text{wall}}
\]


où $Q_{\text{rel}}$ est la chaleur totale dégagée par la combustion \[W\], $f_{\text{wall}}$ est la fraction de perte par les parois, et la perte à la cheminée $Q_{\text{stack}}$ \[W\] est :



\[
Q_{\text{stack}}=\dot{n}_{fg}\;C_{p,fg}(T_{\text{stack}})\;\left(T_{\text{stack}}-T_{\text{amb}}\right)
\]


où $\dot{n}_{fg}$ est le débit molaire total des fumées \[ $\text{mol}/\text{s}$ \], $C_{p,fg}(T_{\text{stack}})$ est la capacité calorifique molaire moyenne des fumées évaluée à la température de la cheminée \[ $\text{J}/(\text{mol}\cdot\text{K})$ \], $T_{\text{stack}}$ est la température de sortie des fumées \[K\], et $T_{\text{amb}}$ est la température ambiante \[K\]. Les efficacités thermiques typiques des fours de procédé bien conçus vont de $80\%$ à $92\%$ , selon la température de la cheminée et l’excès d’air.

##### Émissions

###### $CO_{2}$ et $SO_{2}$

Elles sont calculées directement à partir de la stœchiométrie de la combustion :



\[
\begin{align}
\dot{m}_{\text{CO}_{2}} & =\dot{n}_{\text{CO}_{2}}\;M_{\text{CO}_{2}}\\
\dot{m}_{\text{SO}_{2}} & =\dot{n}_{\text{SO}_{2}}\;M_{\text{SO}_{2}}
\end{align}
\]


où $\dot{n}_{\text{CO}_{2}}$ et $\dot{n}_{\text{SO}_{2}}$ sont les débits molaires issus du modèle de combustion \[ $\text{mol}/\text{s}$ \], $M_{\text{CO}_{2}}=0.04401$ $\text{kg}/\text{mol}$ est la masse molaire du dioxyde de carbone, et $M_{\text{SO}_{2}}=0.06406$ $\text{kg}/\text{mol}$ est la masse molaire du dioxyde de soufre.

###### $NO_{x}$

La formation de $\text{NO}_{x}$ est estimée à l’aide d’une corrélation empirique qui tient compte de la température maximale de flamme $T_{\text{flame}}$ et de la concentration en oxygène en excès $y_{\text{O}_{2}}$ :



\[
C_{\text{NO}_{x}}\;\text{[mg/Nm}^{3}\text{]}=4.0\times10^{-8}\;\exp\left(0.01\;T_{\text{flame}}\right)\;\sqrt{y_{\text{O}_{2}}\times100}
\]


où $T_{\text{flame}}$ est la température adiabatique de flamme \[K\] et $y_{\text{O}_{2}}$ est la fraction molaire de $\text{O}_{2}$ en excès dans les fumées. Il s’agit d’une estimation simplifiée adaptée aux brûleurs à gaz conventionnels. Pour les performances des brûleurs à faibles émissions de $\text{NO}_{x}$ , l’utilisateur doit consulter les données du fabricant.

###### Perte de charge côté procédé

La perte de charge dans les tubes de procédé $\Delta P_{\text{process}}$ \[Pa\] est calculée à l’aide de l’équation de Darcy–Weisbach avec des corrections pour les coudes de retour :



\[
\Delta P_{\text{process}}=f\;\frac{L_{\text{total}}+L_{\text{eq,bends}}}{D_{i}}\;\frac{\rho_{p}\;V_{p}^{2}}{2}
\]


où $f$ est le facteur de frottement de Darcy, $L_{\text{total}}=L_{\text{tube}}\times N_{\text{passes}}$ est la longueur totale des tubes \[m\], $L_{\text{eq,bends}}=(N_{\text{passes}}-1)\times30\;D_{i}$ est la longueur équivalente des coudes de retour \[m\], $D_{i}$ est le diamètre intérieur des tubes \[m\], $\rho_{p}$ est la masse volumique du fluide de procédé \[ $\text{kg}/\text{m}^{3}$ \] obtenue à partir du paquet de propriétés (masse volumique de la phase globale du courant d’entrée procédé), $V_{p}$ est la vitesse du fluide de procédé dans les tubes \[ $\text{m}/\text{s}$ \], $L_{\text{tube}}$ est la longueur effective des tubes par passe \[m\], et $N_{\text{passes}}$ est le nombre de passes du fluide de procédé dans le four. La vitesse du fluide de procédé est calculée comme suit :



\[
V_{p}=\frac{\dot{m}_{p}}{\rho_{p}\;A_{\text{flow}}}
\]


où $\dot{m}_{p}$ est le débit massique total du procédé \[ $\text{kg}/\text{s}$ \] et $A_{\text{flow}}=N_{\text{tubes/pass}}\;\pi\;D_{i}^{2}/4$ est la section de passage totale par passe \[ $\text{m}^{2}$ \]. L’utilisation de la masse volumique issue du paquet de propriétés garantit une estimation correcte de la perte de charge pour les fluides de procédé liquides comme gazeux, y compris dans les services à haute pression ou supercritiques où la loi des gaz parfaits serait inexacte.

##### Algorithme de résolution

La procédure de calcul globale suit les étapes suivantes :

1.  Lire les propriétés des courants d’entrée procédé et d’entrée combustible (température, pression, débit, composition).

2.  Selon le mode de fonctionnement, estimer le débit de combustible ou la température de sortie.

3.  Calculer la stœchiométrie de la combustion, la chaleur dégagée $Q_{\text{rel}}$ et la température adiabatique de flamme $T_{\text{flame}}$ .

4.  Supposer une répartition initiale de la puissance entre rayonnement et convection ( $70/30$ ).

5.  Itérer le modèle de la section de radiation pour trouver la température du bridgewall $T_{bw}$ .

6.  Calculer la puissance de la section de choc $Q_{\text{shield}}$ et la température de sortie des gaz $T_{g,\text{out,shield}}$ .

7.  Calculer la puissance de la section de convection $Q_{\text{conv}}$ , la température de sortie des gaz $T_{g,\text{out}}$ et le coefficient global $U$ .

8.  Mettre à jour la répartition de la puissance et la température intermédiaire du procédé, puis répéter à partir de l’étape 5 jusqu’à convergence (variation de température $<0.5\;\text{K}$ entre les itérations).

9.  Calculer le tirage $\Delta P_{\text{net}}$ , les émissions ( $\dot{m}_{\text{CO}_{2}}$ , $\dot{m}_{\text{SO}_{2}}$ , $C_{\text{NO}_{x}}$ ) et l’efficacité thermique $\eta$ .

10. Mettre à jour tous les courants de sortie.

La convergence est généralement atteinte en $10$ – $30$ itérations externes, avec un facteur de sous-relaxation de $0.4$ pour assurer la stabilité.

##### Paramètres d’entrée



<a id="tab:radiant_params"></a>



| **Paramètre** | **Description** | **Unité** |
|:---|:---|:--:|
| Length | Longueur interne de la chambre | m |
| Width | Largeur interne de la chambre | m |
| Height | Hauteur interne de la chambre | m |
| TubeOuterDiameter | Diamètre extérieur des tubes ($D_{o}$) | m |
| TubeWallThickness | Épaisseur de paroi des tubes | m |
| TubeEffectiveLength | Longueur chauffée des tubes ($L_{t}$) | m |
| NumberOfTubes | Nombre total de tubes dans la section de radiation ($N_{t}$) | – |
| NumberOfPasses | Passes du fluide de procédé ($N_{\text{passes}}$) | – |
| TubePitch | Entraxe ($S$) | m |
| TubeToWallDistance | Distance entre l’axe du tube et la paroi réfractaire | m |
| TubeThermalConductivity | Conductivité du matériau des tubes ($k_{w}$) | $\text{W}/(\text{m}\cdot\text{K})$ |
| TubeEmissivity | Émissivité de la surface oxydée des tubes ($\varepsilon_{t}$) | – |
| RefractoryEmissivity | Émissivité de la paroi réfractaire | – |
| RefractoryThickness | Épaisseur du revêtement réfractaire | m |

Tableau 3: Paramètres de géométrie de la section de radiation.





<a id="tab:convection_params"></a>



| **Paramètre** | **Description** | **Unité** |
|:---|:---|:--:|
| TubeOuterDiameter | Diamètre extérieur des tubes ($D_{o}$) | m |
| TubeWallThickness | Épaisseur de paroi des tubes | m |
| TubeEffectiveLength | Longueur des tubes | m |
| NumberOfTubes | Nombre total de tubes | – |
| NumberOfRows | Rangées de tubes perpendiculaires à l’écoulement des gaz ($N_{r}$) | – |
| NumberOfPasses | Passes du fluide de procédé | – |
| TransversePitch | Pas perpendiculaire à l’écoulement des gaz ($S_{T}$) | m |
| LongitudinalPitch | Pas dans le sens de l’écoulement des gaz ($S_{L}$) | m |
| Arrangement | En ligne ou en quinconce | – |
| FinType | Nu, ailette pleine ou ailette dentelée | – |
| FinHeight | Hauteur de l’ailette à partir de la surface du tube ($H_{f}$) | m |
| FinThickness | Épaisseur de l’ailette ($t_{f}$) | m |
| FinDensity | Ailettes par unité de longueur | $1/\text{m}$ |
| FinThermalConductivity | Conductivité du matériau de l’ailette ($k_{f}$) | $\text{W}/(\text{m}\cdot\text{K})$ |

Tableau 4: Paramètres de géométrie de la section de convection.





<a id="tab:stack_params"></a>



| **Paramètre** | **Description** | **Unité** |
|:---|:---|:--:|
| StackHeight | Hauteur de la cheminée ($H_{\text{stack}}$) | m |
| StackInnerDiameter | Diamètre intérieur de la cheminée ($D_{\text{stack}}$) | m |
| AmbientTemperature | Température de l’air environnant ($T_{\text{amb}}$) | K |
| AmbientPressure | Pression atmosphérique ($P$) | Pa |
| ExcessAir | Excès d’air fractionnaire ($e_{a}$, p. ex. $0.15=15\%$) | – |
| WallHeatLossFraction | Perte de chaleur en fraction de $Q_{\text{rel}}$ ($f_{\text{wall}}$) | – |
| DraftType | Naturel, forcé ou induit | – |

Tableau 5: Paramètres de la cheminée et paramètres généraux de fonctionnement.



##### Variables de sortie

Le modèle fournit les résultats suivants : puissance totale absorbée $Q_{\text{total}}$ \[W\], efficacité thermique $\eta$ \[ $\%$ \], consommation de combustible \[ $\text{kg}/\text{s}$ \], température du bridgewall $T_{bw}$ \[K\], températures de peau des tubes moyenne et maximale $T_{\text{skin}}$ et $T_{\text{skin,max}}$ \[K\], flux thermique moyen et maximal $\dot{q}_{\text{avg}}$ et $\dot{q}_{\max}$ \[ $\text{W}/\text{m}^{2}$ \], température de sortie des fumées $T_{g,\text{out}}$ \[K\], tirage disponible et net $\Delta P_{\text{draft}}$ et $\Delta P_{\text{net}}$ \[Pa\], vitesse des fumées dans la cheminée $V_{\text{stack}}$ \[ $\text{m}/\text{s}$ \], taux d’émission de $\text{CO}_{2}$ $\dot{m}_{\text{CO}_{2}}$ \[ $\text{kg}/\text{h}$ \], taux d’émission de $\text{SO}_{2}$ $\dot{m}_{\text{SO}_{2}}$ \[ $\text{g}/\text{h}$ \], concentration de $\text{NO}_{x}$ $C_{\text{NO}_{x}}$ \[ $\text{mg}/\text{Nm}^{3}$ \], ainsi que le profil de température complet à travers toutes les sections.

#### Adsorbeur à zéolite

##### Aperçu

L’**Adsorbeur à zéolite** (*Zeolite Adsorber*) est une opération unitaire d’adsorption en phase gazeuse à usage général, qui modélise la séparation de mélanges gazeux multi-composés sur de la zéolite (ou d’autres adsorbants microporeux). Le modèle prend en charge deux modes de fonctionnement :

- **Mode équilibre** : un calcul simplifié en régime permanent basé sur la capacité utile aux conditions d’adsorption et de désorption spécifiées.

- **Mode cycle PSA** : un cycle simplifié de Skarstrom en quatre étapes d’adsorption modulée en pression (ou en température) qui donne des débits de raffinat et de désorbat moyennés sur le cycle.

Trois familles d’isothermes sont disponibles : Langmuir à site unique, Langmuir à double site (DSL) et Freundlich. La compétition entre plusieurs composés est traitée par les règles de mélange de Langmuir étendu (compétitif) et de DSL.

##### Topologie des courants

L’opération unitaire a les ports de connexion suivants :







| **Port**      | **Direction**    | **Description**                       |
|:--------------|:-----------------|:--------------------------------------|
| Feed Gas In   | Entrée (matière) | Courant d’alimentation en gaz mixte   |
| Raffinate Out | Sortie (matière) | Produit peu ou pas adsorbé            |
| Desorbate Out | Sortie (matière) | Produit adsorbé (gaz de régénération) |



##### Modèles d’isotherme {#sec:isotherms}

Tous les calculs d’isotherme utilisent la pression partielle $p_i = y_i P$ comme variable indépendante, où $y_i$ est la fraction molaire du composé $i$ et $P$ est la pression totale. Les charges sont exprimées en mol kg$^{-1}$ (mol d’adsorbat par kg d’adsorbant sec).

###### Dépendance en température des constantes d’affinité

Pour les modèles de Langmuir et de DSL, la constante d’affinité suit une relation de van’t Hoff :


<a id="eq:vantHoff"></a>

\[
b_i(T) = b_{0,i} \exp\!\left(\frac{\Delta H_i}{R T}\right)\tag{1}
\]


où $b_{0,i}$ est le facteur préexponentiel (Pa$^{-1}$), $\Delta H_i > 0$ est la chaleur isostérique d’adsorption (J mol$^{-1}$, convention de signe : positive pour une adsorption exothermique), $R = 8.314$ J mol$^{-1}$ K$^{-1}$ est la constante universelle des gaz et $T$ est la température absolue (K). Cette convention garantit que $b_i$ augmente lorsque la température diminue, ce qui est physiquement correct pour la physisorption.

###### Langmuir à site unique (SSL)

L’isotherme de Langmuir à site unique d’un composé pur est


<a id="eq:langmuir_pure"></a>

\[
q_i = \frac{q_{\mathrm{sat},i}\, b_i(T)\, p_i}
               {1 + b_i(T)\, p_i}\tag{2}
\]


où $q_{\mathrm{sat},i}$ (mol kg$^{-1}$) est la capacité de saturation.

Pour un mélange de plusieurs composés, on applique la règle de mélange de **Langmuir étendu** :


<a id="eq:langmuir_multi"></a>

\[
q_i = \frac{q_{\mathrm{sat},i}\, b_i(T)\, p_i}
               {1 + \displaystyle\sum_{j=1}^{N} b_j(T)\, p_j}\tag{3}
\]


Cette expression n’est thermodynamiquement cohérente (elle ne satisfait Gibbs–Duhem) que si toutes les capacités de saturation sont égales ; elle est utilisée comme approximation pratique pour des valeurs de $q_{\mathrm{sat}}$ inégales.

###### Langmuir à double site (DSL)

Les zéolites présentent souvent deux sites d’adsorption structurellement distincts (par exemple les sites cationiques et les sites de fenêtre dans la zéolite 5A, ou les sites de cage et de fenêtre dans la zéolite 13X). L’isotherme DSL d’un composé pur est


<a id="eq:DSL_pure"></a>

\[
q_i = \frac{q_{\mathrm{sat}1,i}\, b_{1,i}(T)\, p_i}
               {1 + b_{1,i}(T)\, p_i}
        + \frac{q_{\mathrm{sat}2,i}\, b_{2,i}(T)\, p_i}
               {1 + b_{2,i}(T)\, p_i}\tag{4}
\]


Pour un mélange, chaque type de site est traité comme indépendant et la règle de mélange de Langmuir compétitif est appliquée site par site :


<a id="eq:DSL_multi"></a>

\[
q_i = \frac{q_{\mathrm{sat}1,i}\, b_{1,i}(T)\, p_i}
               {1 + \displaystyle\sum_j b_{1,j}(T)\, p_j}
        + \frac{q_{\mathrm{sat}2,i}\, b_{2,i}(T)\, p_i}
               {1 + \displaystyle\sum_j b_{2,j}(T)\, p_j}\tag{5}
\]


###### Freundlich

L’isotherme de Freundlich est une expression empirique en loi de puissance :


<a id="eq:freundlich"></a>

\[
q_i = K_i\, p_i^{1/n_i}\tag{6}
\]


où $K_i$ (mol kg$^{-1}$ Pa$^{-1/n}$) est le préfacteur de Freundlich et $n_i > 0$ est l’indice d’hétérogénéité. Pour $n_i > 1$, l’isotherme est sous-linéaire (concave), ce qui est typique des surfaces hétérogènes. Comme aucune extension IAST rigoureuse n’est disponible pour l’isotherme de Freundlich, une approximation additive (indépendante) est utilisée pour les mélanges ; elle n’est valable que si la compétition entre composés est faible.

###### Remarque sur la dépendance en température

L’implémentation actuelle traite $K_i$ comme indépendant de la température. Les utilisateurs qui doivent tenir compte des effets de la température devraient fournir des valeurs de $K_i$ mesurées à la température de fonctionnement souhaitée.

##### Capacité utile {#sec:working_capacity}

La capacité *utile* (ou *delta*) est la différence de charge à l’équilibre entre les conditions d’adsorption et de désorption :


<a id="eq:working_capacity"></a>

\[
\Delta q_i = q_i(T_{\mathrm{ads}}, p_i^{\mathrm{ads}})
               - q_i(T_{\mathrm{des}}, p_i^{\mathrm{des}})\tag{7}
\]


où les pressions partielles de désorption sont approchées par


<a id="eq:des_partial"></a>

\[
p_i^{\mathrm{des}} = y_i^{\mathrm{feed}}\, P_{\mathrm{des}}\tag{8}
\]


Cela suppose que les fractions molaires de l’alimentation restent inchangées pendant la régénération, ce qui est une approximation d’autant plus exacte pour les systèmes dilués et pour les procédés PSA où la décompression est rapide.

##### Mode équilibre (simplifié) {#sec:equilibrium_mode}

En mode équilibre, le modèle convertit la capacité utile du cycle en un débit molaire équivalent en régime permanent des espèces adsorbées, en prenant le temps de cycle $t_{\mathrm{cyc}}$ (s) comme base de temps :


<a id="eq:ads_flow"></a>

\[
\dot{n}_{i}^{\mathrm{ads}} = \frac{\Delta q_i\, M_{\mathrm{ads}}}
                                       {t_{\mathrm{cyc}}}\tag{9}
\]


où $M_{\mathrm{ads}}$ (kg) est la masse totale d’adsorbant.

Le débit de raffinat avant la correction de purge est


<a id="eq:raff_gross"></a>

\[
\dot{n}_{i}^{\mathrm{raff,0}} = \dot{n}_{i}^{\mathrm{feed}}
                                  - \dot{n}_{i}^{\mathrm{ads}}\tag{10}
\]


Une fraction $\phi_{\mathrm{purge}}$ du raffinat net est recyclée comme gaz de purge pour aider la régénération. Les débits finaux de raffinat et de désorbat sont


<a id="eq:raff_net"></a><a id="eq:des_flow"></a>

\[
\begin{align}
    \dot{n}_{i}^{\mathrm{raff}} &= \dot{n}_{i}^{\mathrm{raff,0}}
                                 \left(1 - \phi_{\mathrm{purge}}\right)
    \tag{11}\\[4pt]
    \dot{n}_{i}^{\mathrm{des}}  &= \dot{n}_{i}^{\mathrm{ads}}
                                 + \phi_{\mathrm{purge}}\,
                                   \dot{n}_{i}^{\mathrm{raff,0}}
    \tag{12}
\end{align}
\]


Une contrainte physique est appliquée pour que le débit adsorbé ne puisse pas dépasser le débit d’alimentation ($\dot{n}_{i}^{\mathrm{ads}} \le \dot{n}_{i}^{\mathrm{feed}}$).

##### Mode cycle PSA {#sec:psa_mode}

Le mode cycle PSA simule un **cycle de Skarstrom** simplifié en quatre étapes fonctionnant à l’équilibre local (approximation du front abrupt). Les quatre étapes et leurs bilans matière sont décrits ci-dessous. Toutes les quantités molaires se rapportent à un seul lit ; les débits moyennés sur le cycle s’obtiennent en divisant par $t_{\mathrm{cyc}}$.

Le temps de cycle est réparti comme suit. Soit $f_{\mathrm{press}}$ la fraction du cycle consacrée à la mise en pression ; le temps restant est partagé à parts égales entre l’adsorption/alimentation et la décompression+purge :


\[
\begin{align*}
    t_{\mathrm{press}} &= f_{\mathrm{press}}\, t_{\mathrm{cyc}} \\
    t_{\mathrm{feed}}  &= \tfrac{1}{2}(1 - f_{\mathrm{press}})\, t_{\mathrm{cyc}} \\
    t_{\mathrm{blow}}  &= t_{\mathrm{purge}}
                        = \tfrac{1}{4}(1 - f_{\mathrm{press}})\, t_{\mathrm{cyc}}
\end{align*}
\]


###### Étape 1 – Mise en pression {#étape-1-mise-en-pression}

Le lit est mis en pression de $P_{\mathrm{des}}$ à $P_{\mathrm{ads}}$ avec du gaz de raffinat (côté produit). Le nombre total de moles consommées est


<a id="eq:pressurisation"></a>

\[
\Delta n_{\mathrm{press}}
        = \underbrace{\frac{V_{\mathrm{void}}(P_{\mathrm{ads}}-P_{\mathrm{des}})}{Z\,R\,T_{\mathrm{ads}}}}_{\text{void filling}}
        + \underbrace{f_{\mathrm{press}} \sum_i \Delta q_i\, M_{\mathrm{ads}}}_{\text{adsorbent loading}}\tag{13}
\]


où $Z$ est le facteur de compressibilité du gaz aux conditions d’adsorption, dérivé de la masse volumique molaire du paquet de propriétés : $Z = P_{\mathrm{ads}} / (\rho_{\mathrm{mol}}\, R\, T_{\mathrm{ads}})$. où $V_{\mathrm{void}} = V_{\mathrm{bed}}\,\varepsilon$ est le volume vide du lit (m$^3$) et $\varepsilon$ est la fraction de vide. Le volume du lit est


<a id="eq:bed_volume"></a>

\[
V_{\mathrm{bed}} = \frac{M_{\mathrm{ads}}}{\rho_{\mathrm{bulk}}(1-\varepsilon)}\tag{14}
\]


Aucun produit n’est soutiré pendant cette étape.

###### Étape 2 – Alimentation / adsorption {#étape-2-alimentation-adsorption}

Le gaz d’alimentation entre dans le lit à $P_{\mathrm{ads}}$. Le composé lourd (le plus adsorbé) se fixe sur l’adsorbant et le produit léger sort comme raffinat. Moles adsorbées par composé pendant cette étape :


<a id="eq:adsorption_step"></a>

\[
\Delta n_{i}^{\mathrm{feed}} = \frac{1-f_{\mathrm{press}}}{2}
                                   \Delta q_i\, M_{\mathrm{ads}}\tag{15}
\]


Le raffinat par composé de cette étape est


<a id="eq:raff_step"></a>

\[
\Delta n_{i}^{\mathrm{raff}} = \max\!\left(0,\;
        \dot{n}_{i}^{\mathrm{feed}}\, t_{\mathrm{feed}}
        - \Delta n_{i}^{\mathrm{feed}}\right)\tag{16}
\]


###### Étape 3 – Décompression {#étape-3-décompression}

La pression passe de $P_{\mathrm{ads}}$ à $P_{\mathrm{des}}$ à co-courant. Le gaz libéré comprend le gaz de l’espace vide et l’adsorbat désorbé. La moitié de la capacité utile est attribuée à cette étape :


<a id="eq:blowdown_void"></a><a id="eq:blowdown_des"></a>

\[
\begin{align}
    \Delta n_{\mathrm{void}}^{\mathrm{blow}}
        &= \frac{V_{\mathrm{void}}(P_{\mathrm{ads}}-P_{\mathrm{des}})}{Z\,R\,T_{\mathrm{des}}}
    \tag{17}\\[4pt]
    \Delta n_{i}^{\mathrm{des,blow}}
        &= \tfrac{1}{2}\,\Delta q_i\, M_{\mathrm{ads}}
    \tag{18}
\end{align}
\]


L’effluent de décompression est ajouté au courant de désorbat.

###### Étape 4 – Purge {#étape-4-purge}

Une fraction $\phi_{\mathrm{purge}}$ du débit de raffinat net est envoyée à contre-courant dans le lit à $P_{\mathrm{des}}$ pour entraîner l’adsorbat résiduel. L’autre moitié de la capacité utile est désorbée pendant cette étape. L’évacuation de purge (gaz de purge dans le gaz désorbé $+$) fait partie du courant de désorbat.

###### Bilan matière moyenné sur le cycle

Les débits molaires moyennés sur le cycle (mol s$^{-1}$) renvoyés aux courants de DWSIM sont :


<a id="eq:des_avg"></a><a id="eq:raff_avg"></a>

\[
\begin{align}
    \dot{n}_{i}^{\mathrm{des}} &=
        \frac{\Delta n_{i}^{\mathrm{blow}} + \Delta n_{i}^{\mathrm{purge,out}}}
             {t_{\mathrm{cyc}}}
    \tag{19}\\[4pt]
    \dot{n}_{i}^{\mathrm{raff}} &=
        \max\!\left(0,\;\frac{\Delta n_{i}^{\mathrm{raff}}}{t_{\mathrm{cyc}}}
        - \frac{\Delta n_{\mathrm{press}}}{t_{\mathrm{cyc}}}\,y_i
        - \phi_{\mathrm{purge}}\,\dot{n}_{i}^{\mathrm{raff}}\right)
    \tag{20}
\end{align}
\]


où la pénalité de mise en pression est répartie sur le courant de raffinat proportionnellement aux fractions molaires de l’alimentation.

##### Indicateurs de performance de séparation

Le modèle indique les indicateurs clés de performance suivants pour le composé le plus adsorbé (*clé*) $k$ :



<a id="eq:recovery"></a><a id="eq:purity_des"></a><a id="eq:purity_raff"></a>

\[
\begin{align}
    \text{Recovery} &= \frac{\dot{n}_k^{\mathrm{des}}}
                            {\dot{n}_k^{\mathrm{feed}}}
    \tag{21}\\[6pt]
    \text{Purity (desorbate)} &= \frac{\dot{n}_k^{\mathrm{des}}}
                                      {\displaystyle\sum_i \dot{n}_i^{\mathrm{des}}}
    \tag{22}\\[6pt]
    \text{Purity (raffinate)} &= \frac{\dot{n}_k^{\mathrm{raff}}}
                                      {\displaystyle\sum_i \dot{n}_i^{\mathrm{raff}}}
    \tag{23}
\end{align}
\]


##### Perte de charge (équation d’Ergun) {#sec:pressure_drop}

Lorsque les paramètres géométriques du lit (diamètre du récipient, longueur du lit, diamètre des particules, sphéricité des particules) sont spécifiés, le modèle calcule la perte de charge dans le lit fixe avec l’**équation d’Ergun** :


<a id="eq:ergun"></a>

\[
\frac{\Delta P}{L}
    = \frac{150\,\mu\,u\,(1-\varepsilon)^2}
           {\varphi^2\,d_p^2\,\varepsilon^3}
    + \frac{1.75\,\rho\,u^2\,(1-\varepsilon)}
           {\varphi\,d_p\,\varepsilon^3}\tag{24}
\]


où $L$ (m) est la longueur du lit, $\mu$ (Pa s) est la viscosité dynamique du gaz, $u$ (m s$^{-1}$) est la vitesse superficielle du gaz, $\varepsilon$ est la fraction de vide du lit, $\varphi$ est la sphéricité des particules, $d_p$ (m) est le diamètre moyen des particules et $\rho$ (kg m$^{-3}$) est la masse volumique du gaz.

Le premier terme représente les pertes visqueuses (Blake–Kozeny) et le second les pertes inertielles (Burke–Plummer). La perte de charge totale est


<a id="eq:dp_total"></a>

\[
\Delta P = \frac{\Delta P}{L}\, L\tag{25}
\]


La vitesse superficielle est calculée *par lit* à partir du débit d’alimentation total divisé par le nombre de lits en parallèle $N_{\mathrm{beds}}$ :


<a id="eq:superficial_vel"></a>

\[
u = \frac{Q_{\mathrm{vol}}}{A_{\mathrm{cross}}}
    \;,\qquad
    Q_{\mathrm{vol}} = \frac{\dot{m}_{\mathrm{total}}}
                            {\rho\, N_{\mathrm{beds}}}
    \;,\qquad
    A_{\mathrm{cross}} = \frac{\pi}{4}\,D^2\tag{26}
\]


où $D$ (m) est le diamètre du récipient, $\dot{m}_{\mathrm{total}}$ (kg s$^{-1}$) est le débit massique total et $\rho$ (kg m$^{-3}$) est la masse volumique du gaz obtenue du paquet de propriétés (phase vapeur).

La pression de sortie (raffinat) est fixée à $P_{\mathrm{raff}} = P_{\mathrm{ads}} - \Delta P$, avec un plancher minimal de 1 kPa. Si un paramètre géométrique est nul ou non défini, la perte de charge est prise égale à zéro et la pression de sortie est égale à la pression d’entrée.

###### Paramètres géométriques du lit







| **Paramètre**             | **Symbole** | **Unité SI** | **Par défaut** |
|:--------------------------|:------------|:-------------|:---------------|
| Diamètre du récipient     | $D$       | m            | 1.0            |
| Longueur du lit           | $L$       | m            | 3.0            |
| Diamètre des particules   | $d_p$     | m            | 0.002          |
| Sphéricité des particules | $\varphi$ | –            | 1.0            |



##### Estimation de la chaleur d’adsorption

Une puissance thermique approximative associée à l’adsorption est calculée à partir des chaleurs isostériques et des débits adsorbés moyennés sur le cycle :


<a id="eq:heat_ads"></a>

\[
\dot{Q}_{\mathrm{ads}} = \sum_i \dot{n}_i^{\mathrm{ads}}\,\Delta H_i\tag{27}
\]


Cette estimation ne tient pas compte de la chaleur sensible nécessaire pour chauffer le lit pendant la régénération TSA. Pour des bilans énergétiques rigoureux, un modèle dynamique détaillé est recommandé.

Avec une variation de température, le raffinat reçoit cette chaleur : son enthalpie est l’enthalpie de l’alimentation plus $\dot{Q}_{\mathrm{ads}}$, et la chaleur de régénération vient de l’extérieur. Avec une variation de pression, l’adsorption et la désorption se font à la même température, de sorte que, sur un cycle, la désorption reprend la chaleur au lit, et le raffinat et le désorbat sortent tous deux à la température d’adsorption.

##### Paramètres du modèle {#sec:parameters}

###### Paramètres du lit







| **Paramètre** | **Symbole** | **Unité SI** | **Par défaut** |
|:---|:---|:---|:---|
| Masse d’adsorbant | $M_{\mathrm{ads}}$ | kg | 1000 |
| Fraction de vide | $\varepsilon$ | – | 0.40 |
| Masse volumique apparente | $\rho_{\mathrm{bulk}}$ | kg m$^{-3}$ | 700 |
| Nombre de lits | $N_{\mathrm{beds}}$ | – | 2 |



###### Paramètres du cycle







| **Paramètre** | **Symbole** | **Unité** | **Par défaut** |
|:---|:---|:---|:---|
| Temps de cycle | $t_{\mathrm{cyc}}$ | s | 600 |
| Fraction de purge | $\phi_{\mathrm{purge}}$ | – | 0.10 |
| Fraction du temps de mise en pression | $f_{\mathrm{press}}$ | – | 0.10 |
| Pression d’adsorption | $P_{\mathrm{ads}}$ | Pa | (du courant d’alimentation) |
| Pression de désorption | $P_{\mathrm{des}}$ | Pa | 20 000 |
| Température d’adsorption | $T_{\mathrm{ads}}$ | K | (du courant d’alimentation) |
| Température de désorption | $T_{\mathrm{des}}$ | K | 423.15 |



###### Paramètres de l’isotherme (par composé)







| **Paramètre** | **Symbole** | **Modèle applicable** | **Unité** |  |
|:---|:---|:---|:---|:---|
| Capacité de saturation (site 1) | $q_{\mathrm{sat}1}$ | SSL, DSL | mol kg$^{-1}$ |  |
| Affinité préexp. (site 1) | $b_{0,1}$ | SSL, DSL | Pa$^{-1}$ |  |
| Chaleur isostérique (site 1) | $\Delta H_1$ | SSL, DSL | J mol$^{-1}$ |  |
| Capacité de saturation (site 2) | $q_{\mathrm{sat}2}$ | DSL uniquement | mol kg$^{-1}$ |  |
| Affinité préexp. (site 2) | $b_{0,2}$ | DSL uniquement | Pa$^{-1}$ |  |
| Chaleur isostérique (site 2) | $\Delta H_2$ | DSL uniquement | J mol$^{-1}$ |  |
| Préfacteur de Freundlich | $K$ | Freundlich | mol kg$^{-1}$ Pa$^{-1/n}$ |  |
| Exposant de Freundlich | $n$ | Freundlich | – |  |



##### Préréglages de zéolites intégrés

Des paramètres indicatifs de Langmuir et de DSL pour des systèmes zéolite–gaz courants sont fournis comme préréglages de départ. Ces valeurs proviennent de la littérature publiée et devraient être remplacées par des données expérimentales avant d’effectuer des calculs d’ingénierie.







| **Préréglage** | **Taille des pores** | **Séparation visée** |
|:---|:---|:---|
| Zéolite 3A | $\approx 3$ Å | Élimination de l’eau (hydrocarbures insaturés) |
| Zéolite 4A | $\approx 4$ Å | Séchage général, élimination du CO$_2$ |
| Zéolite 5A | $\approx 5$ Å | Séparation de l’air O$_2$/N$_2$ |
| Zéolite 13X | $\approx 10$ Å | Valorisation du biogaz CO$_2$/CH$_4$ |



##### Hypothèses et limites

1.  **Équilibre local** : le modèle suppose un équilibre instantané entre la phase gazeuse et la phase adsorbée (vitesse de transfert de matière infinie). Les colonnes réelles présentent des zones de transfert de matière dispersives ; le résultat simplifié représente la meilleure performance atteignable pour un jeu donné de données d’équilibre.

2.  **Moyenne de cycle en régime permanent** : le mode cycle PSA convertit un procédé cyclique en flux équivalents en régime permanent. Les profils de concentration instantanés au sein d’un cycle ne sont pas résolus.

3.  **Gaz réel dans l’espace vide** : l’inventaire de l’espace vide utilise le facteur de compressibilité $Z$ dérivé de la masse volumique molaire du paquet de propriétés aux conditions d’adsorption. Le même $Z$ est appliqué aux conditions de désorption à titre d’approximation.

4.  **Composition de désorption simplifiée** : les pressions partielles de désorption sont approchées avec les fractions molaires de l’alimentation ([8](#eq:des_partial)). En réalité, le désorbat est enrichi en composé lourd ; un traitement plus rigoureux exige de résoudre itérativement le bilan matière de la colonne.

5.  **Fonctionnement isotherme** : pour les calculs PSA, la température du lit est maintenue constante. Les effets thermiques dus à l’adsorption et à la désorption ne sont pas réinjectés dans le bilan d’énergie ; ils sont indiqués séparément sous la forme $\dot{Q}_{\mathrm{ads}}$ ([27](#eq:heat_ads)).

6.  **Perte de charge d’Ergun** : la perte de charge est estimée avec l’équation d’Ergun ([24](#eq:ergun)) en utilisant la masse volumique et la viscosité du gaz issues du paquet de propriétés. Le calcul suppose un écoulement de gaz monophasique uniforme et isotherme à travers un lit fixe homogène.

##### Procédure de résolution numérique

1.  Déterminer les conditions du courant d’alimentation : $T$, $P$, $\{y_i\}$, $\dot{n}_{\mathrm{total}}$.

2.  Synchroniser la liste des données d’isotherme des composés avec la liste des composés du courant d’alimentation.

3.  Calculer les pressions partielles $p_i = y_i P_{\mathrm{ads}}$.

4.  Évaluer les charges à l’équilibre aux conditions d’adsorption $q_i^{\mathrm{ads}}$ avec l’isotherme choisie ([3](#eq:langmuir_multi), [5](#eq:DSL_multi) ou [6](#eq:freundlich)).

5.  Évaluer les charges à l’équilibre aux conditions de désorption $q_i^{\mathrm{des}}$.

6.  Calculer les capacités utiles $\Delta q_i$ ([7](#eq:working_capacity)).

7.  Obtenir la masse volumique molaire du gaz $\rho_{\mathrm{mol}}$ à partir de la masse volumique de la phase vapeur du paquet de propriétés et des débits massique et molaire de l’alimentation. En déduire $Z = P/({\rho_{\mathrm{mol}}\,R\,T})$ pour les calculs de l’espace vide.

8.  *Mode équilibre :* appliquer [9](#eq:ads_flow)–[12](#eq:des_flow).\
    *Mode cycle PSA :* exécuter les quatre étapes de Skarstrom et calculer les débits moyennés sur le cycle ([13](#eq:pressurisation)–[20](#eq:raff_avg)).

9.  Calculer la perte de charge du lit avec l’équation d’Ergun ([24](#eq:ergun)) si les paramètres géométriques sont spécifiés.

10. Définir les températures, les pressions et les débits molaires des courants de sortie. La pression du raffinat est réduite de $\Delta P$.

11. Calculer les indicateurs de performance de séparation ([21](#eq:recovery)–[23](#eq:purity_raff)) et l’estimation de la chaleur d’adsorption ([27](#eq:heat_ads)).

Aucune itération n’est nécessaire dans l’un ou l’autre mode ; le calcul est explicite étant donnés les paramètres d’isotherme et les conditions opératoires.

##### Déroulement typique d’utilisation

1.  Ajoutez le bloc *Adsorbeur à zéolite* (*Zeolite Adsorber*) au schéma de procédé et connectez les courants de matière d’alimentation, de raffinat et de désorbat.

2.  Spécifiez le mode de fonctionnement (*Équilibre* ou *Cycle PSA*) et le modèle d’isotherme dans l’onglet **Paramètres**.

3.  Sélectionnez un préréglage de zéolite ou saisissez des paramètres d’isotherme personnalisés dans l’onglet **Paramètres de l’isotherme**. Si un courant d’alimentation est connecté, le tableau des composés est rempli automatiquement.

4.  Définissez la pression d’adsorption (prise du courant d’alimentation) et les conditions de désorption ($P_{\mathrm{des}}$, $T_{\mathrm{des}}$).

5.  En mode PSA, ajustez le temps de cycle, la fraction de purge et la fraction du temps de mise en pression.

6.  Lancez la simulation et consultez l’onglet **Résultats** pour les résumés des courants, les charges par composé et les indicateurs de performance de séparation.

#### Adsorbeur de mercure à lit de cuivre

##### Aperçu

L’**Adsorbeur de mercure à lit de cuivre** (*Copper Bed Mercury Adsorber*) modélise un récipient de garde à lit fixe utilisé pour éliminer le mercure élémentaire ($\ce{Hg^0}$) des courants de gaz naturel, de liquides de gaz naturel et de GNL. L’unité représente un lit de sorbant à passage unique, non régénérable, à base de sulfure de cuivre (CuS/Al$_2$O$_3$), de cuivre métallique sur charbon actif (Cu/C) ou de charbon actif imprégné de soufre (SIAC).

Le mercure est présent dans le gaz naturel à l’état de traces (typiquement 0.001–10,000 μg/Nm$^3$) et doit être éliminé pour protéger les échangeurs de chaleur en aluminium, les lits de catalyseur et les équipements en aval, ainsi que pour respecter les spécifications de qualité du produit . Le principal mécanisme d’élimination est la chimisorption irréversible :


<a id="eq:hg_cus"></a><a id="eq:hg_amal"></a>

\[
\begin{align}
    \ce{Hg^0 + CuS &-> HgS + Cu}      \tag{28}\\
    \ce{Hg^0 + Cu  &-> Cu\text{--}Hg} \quad \text{(amalgam)} \tag{29}
\end{align}
\]


Comme la réaction est essentiellement irréversible, la régénération n’est pas pratiquée ; le lit est remplacé lorsque la capacité en mercure est épuisée.

Deux modes de calcul sont disponibles :

- **Mode basé sur la capacité** : un modèle de dimensionnement simplifié qui utilise la capacité maximale en mercure donnée par le fournisseur $q_{\max}$ pour calculer la durée de vie du lit à une concentration d’entrée et à un débit de gaz donnés. On suppose une élimination complète (concentration de sortie égale à la spécification de percée) jusqu’à l’épuisement de la capacité.

- **Mode Wheeler-Jonas** : un modèle rigoureux de percée basé sur l’équation de Wheeler-Jonas , combinée à une isotherme d’adsorption de Langmuir ou de Freundlich. Le modèle prédit la concentration de Hg en sortie au cours du temps en fonction de l’âge du lit, des conditions d’entrée et de la cinétique de transfert de matière.

##### Topologie des courants

L’opération unitaire a les ports de connexion suivants :







| **Port**        | **Direction**    | **Description**                          |
|:----------------|:-----------------|:-----------------------------------------|
| Feed Gas In     | Entrée (matière) | Gaz brut contenant des traces de mercure |
| Treated Gas Out | Sortie (matière) | Gaz épuré à teneur réduite en Hg         |



Aucune seconde sortie n’est prévue, car le sorbant est un consommable ; le lit usé est retiré du service plutôt que régénéré.

Le mercure est identifié dans le courant d’alimentation par le nom de composé configurable (par défaut : `Mercury`). Si ce composé est absent de la liste des composés, l’utilisateur peut à la place spécifier directement la concentration de Hg en entrée en μg/Nm$^3$.

##### Concentrations en mercure et conversions d’unités {#sec:hg_units}

Les concentrations en mercure du gaz naturel sont le plus souvent indiquées aux *conditions normales* (0 °C, 101 325 Pa) en μg/Nm$^3$. Le modèle utilise en interne les conditions *réelles* (de fonctionnement $T$, $P$) et convertit pour l’affichage.

###### De la fraction molaire à la concentration réelle

La concentration massique du mercure aux conditions de fonctionnement est


<a id="eq:c_act"></a>

\[
C_{\mathrm{act}} \; [\mu\text{g/m}^3]
    = y_{\mathrm{Hg}}\, \rho_{\mathrm{mol}}\, M_{\mathrm{Hg}} \times 10^6\tag{30}
\]


où $y_{\mathrm{Hg}}$ est la fraction molaire du mercure, $\rho_{\mathrm{mol}}$ (mol m$^{-3}$) est la masse volumique molaire du gaz issue du paquet de propriétés, et $M_{\mathrm{Hg}} = 200.59$ g mol$^{-1}$. La masse volumique molaire est calculée par $\rho_{\mathrm{mol}} = \dot{n}_{\mathrm{total}} / Q$, où $Q$ est le débit volumique réel obtenu à partir du débit massique et de la masse volumique du paquet de propriétés.

###### Des conditions réelles aux conditions normales



<a id="eq:c_norm"></a>

\[
C_{\mathrm{Nm}^3} \; [\mu\text{g/Nm}^3]
    = C_{\mathrm{act}} \cdot \frac{\rho_{\mathrm{mol}}^{\mathrm{NTP}}}
                                   {\rho_{\mathrm{mol}}}\tag{31}
\]


où $\rho_{\mathrm{mol}}^{\mathrm{NTP}} = P_{\mathrm{NTP}}/(R\,T_{\mathrm{NTP}})
\approx 44.6$ mol m$^{-3}$ est la masse volumique molaire du gaz parfait aux conditions normales ($T_{\mathrm{NTP}} = 273.15$ K, $P_{\mathrm{NTP}} = 101{,}325$ Pa). La conversion inverse sert à ramener les concentrations d’entrée indiquées par l’utilisateur (données aux conditions normales) aux conditions réelles pour le bilan matière.

##### Modèles d’isotherme {#sec:hg_isotherms}

Les deux modèles d’isotherme utilisent la pression partielle de Hg $p_{\mathrm{Hg}} = y_{\mathrm{Hg}}\,P$ comme variable indépendante. Les charges sont exprimées en mol kg$^{-1}$ et converties en mg Hg g$^{-1}$ pour l’affichage par


<a id="eq:loading_conv"></a>

\[
q \; [\text{mg Hg/g}] = q \; [\text{mol/kg}] \times M_{\mathrm{Hg}} \; [\text{g/mol}]\tag{32}
\]


###### Isotherme de Langmuir

Le modèle de Langmuir à site unique avec une constante d’affinité dépendant de la température est


<a id="eq:langmuir_hg"></a>

\[
q = \frac{q_{\mathrm{sat}}\, b(T)\, p_{\mathrm{Hg}}}
             {1 + b(T)\, p_{\mathrm{Hg}}}\tag{33}
\]


où $q_{\mathrm{sat}}$ (mol kg$^{-1}$) est la capacité de saturation et la constante d’affinité dépendant de la température suit une relation de van’t Hoff :


<a id="eq:vanthoff_hg"></a>

\[
b(T) = b_0 \exp\!\left(\frac{\Delta H}{R T}\right)\tag{34}
\]


Ici $b_0$ (Pa$^{-1}$) est le facteur préexponentiel et $\Delta H > 0$ (J mol$^{-1}$) est la chaleur isostérique de chimisorption (convention de signe : positive pour l’exothermique). Pour la chimisorption sur le sulfure de cuivre, $\Delta H$ se situe typiquement entre 50,000 et 80,000 J mol$^{-1}$, ce qui reflète une liaison Hg–soufre très forte.

Aux concentrations de traces rencontrées dans le gaz naturel ($p_{\mathrm{Hg}} \ll
1/b(T)$), l’isotherme de Langmuir se rapproche du comportement de la loi de Henry :


<a id="eq:henry_limit"></a>

\[
q \approx q_{\mathrm{sat}}\, b(T)\, p_{\mathrm{Hg}}
    \qquad (b\,p_{\mathrm{Hg}} \ll 1)\tag{35}
\]


Inversement, à des concentrations élevées ou avec des sorbants à forte chimisorption ($b\,p_{\mathrm{Hg}} \gg 1$), la charge tend vers $q_{\mathrm{sat}}$, ce qui indique que le sorbant fonctionne à saturation ou près de la saturation.

###### Isotherme de Freundlich

Le modèle empirique de Freundlich est


<a id="eq:freundlich_hg"></a>

\[
q = K_F\, p_{\mathrm{Hg}}^{1/n_F}\tag{36}
\]


où $K_F$ (mol kg$^{-1}$ Pa$^{-1/n_F}$) est le préfacteur et $n_F > 0$ est l’indice d’hétérogénéité. Pour la chimisorption à des concentrations de traces, $n_F > 1$ donne une isotherme favorable (concave). L’implémentation actuelle traite $K_F$ et $n_F$ comme indépendants de la température ; les utilisateurs devraient fournir des valeurs mesurées à la température de fonctionnement de conception.

##### Mode basé sur la capacité {#sec:capacity_mode}

Dans ce mode simplifié, le sorbant est caractérisé uniquement par sa *capacité utile maximale* $q_{\max}$ (mg Hg g$^{-1}$), qui est typiquement obtenue de la fiche technique du fournisseur de sorbant ou d’essais accélérés en laboratoire.

La capacité totale de stockage du mercure du lit est


<a id="eq:total_cap"></a>

\[
\hat{N} = q_{\max} \; [\text{mg/g}] \times W_s \; [\text{kg}] \times 10^3
    \; [\text{g/kg}]  \quad [\text{mg Hg}]\tag{37}
\]


Le débit volumique réel du gaz aux conditions de fonctionnement est


<a id="eq:vol_flow"></a>

\[
Q = \frac{\dot{m}_{\mathrm{total}}}{\rho}\tag{38}
\]


où $\dot{m}_{\mathrm{total}}$ (kg s$^{-1}$) est le débit massique total d’alimentation et $\rho$ (kg m$^{-3}$) est la masse volumique du gaz issue du paquet de propriétés.

La durée de vie du lit (temps entre la mise en service et la percée) est


<a id="eq:lifetime_cap"></a>

\[
t_b = \frac{\hat{N} \; [\text{mg Hg}] \times 10^3 \; [\mu\text{g/mg}]}
               {C_{\mathrm{in}} \; [\mu\text{g/m}^3] \times Q \; [\text{m}^3/\text{s}]}
         = \frac{q_{\max}\, W_s \times 10^6}
               {C_{\mathrm{in}}\, Q}\tag{39}
\]


La concentration de sortie est égale à la spécification de percée $C_b$ (correspondant à une moyenne entre le lit neuf et la percée), ce qui représente la limite de conception d’un lit de garde en service.

##### Modèle de percée de Wheeler-Jonas {#sec:wheeler_jonas}

L’équation de Wheeler-Jonas fournit une estimation sous forme explicite du temps de percée d’un adsorbeur à lit fixe avec une cinétique de transfert de matière du premier ordre et une isotherme favorable (concave). Elle est largement utilisée pour dimensionner des systèmes de sorbants en phase gazeuse, y compris les lits de garde de mercure en service gaz naturel .

###### Temps de percée stœchiométrique

Le temps de percée stœchiométrique correspond au front de transfert de matière idéal (infiniment abrupt) et vaut le rapport entre la capacité totale du lit et le débit massique de Hg en alimentation :


<a id="eq:t_stoich"></a>

\[
t_s = \frac{q_e \; [\text{mg/g}] \times W_s \; [\text{kg}] \times 10^6}
               {C_{\mathrm{in}} \; [\mu\text{g/m}^3] \times Q \; [\text{m}^3/\text{s}]}\tag{40}
\]


où $q_e$ est la charge à l’équilibre à la concentration d’entrée, obtenue de l’Éq. [33](#eq:langmuir_hg) ou de l’Éq. [36](#eq:freundlich_hg) et convertie par l’Éq. [32](#eq:loading_conv). Le facteur $10^6$ convertit kg mg/g $\to$ μg de manière cohérente avec $C_{\mathrm{in}}$ exprimé en μg/m$^3$.

###### Temps de percée de Wheeler-Jonas

La zone de transfert de matière (MTZ) décale la courbe de percée par rapport au front stœchiométrique. Le temps de percée corrigé de Wheeler-Jonas est


<a id="eq:wj_time"></a>

\[
t_b = t_s - \frac{1}{k_v} \ln\!\left(\frac{C_{\mathrm{in}}}{C_b} - 1\right)\tag{41}
\]


où $k_v$ (s$^{-1}$) est le coefficient global volumique de transfert de matière du premier ordre et $C_b$ (μg/m$^3$) est la concentration de percée (spécification de sortie aux conditions réelles).

Le second terme de l’Éq. [41](#eq:wj_time) est la correction de transfert de matière $\delta t = k_v^{-1} \ln(C_{\mathrm{in}}/C_b - 1)$, qui est négative lorsque $C_b < C_{\mathrm{in}}/2$ (typique des spécifications sévères), ce qui signifie que les lits réels percent *plus tôt* que la prédiction stœchiométrique. Les équations [40](#eq:t_stoich) et [41](#eq:wj_time) sont valables à condition que $C_b < C_{\mathrm{in}}$.

###### Profil de concentration de percée

À tout temps de service écoulé $t$ (s), la concentration de sortie est donnée par la courbe de percée logistique (en S)


<a id="eq:wj_profile"></a>

\[
C_{\mathrm{out}}(t) = \frac{C_{\mathrm{in}}}
                              {1 + \exp\!\left[k_v \left(t_b - t\right)\right]}\tag{42}
\]


Cette expression reproduit le comportement attendu : $C_{\mathrm{out}} \to 0$ pour $t \ll t_b$ (lit neuf) et $C_{\mathrm{out}} \to C_{\mathrm{in}}$ pour $t \gg t_b$ (lit épuisé). La pente de la courbe en S est contrôlée par $k_v$ ; lorsque $k_v \to \infty$, le profil tend vers la limite du front abrupt.

###### Fraction de saturation du lit

La fraction de la capacité du lit consommée à l’âge $t$ est approchée par


<a id="eq:saturation"></a>

\[
f_{\mathrm{sat}} = \min\!\left(1,\; \frac{t}{t_b}\right)\tag{43}
\]


elle est indiquée à des fins de suivi et sert à définir la propriété de sortie *Saturation du lit* (*Bed Saturation*).

##### Bilan matière du mercure {#sec:hg_balance}

Le débit molaire de mercure éliminé est calculé à partir de l’écart de concentration réel et du débit volumique de gaz :


<a id="eq:hg_removed_mass"></a><a id="eq:hg_removed_mol"></a>

\[
\begin{align}
    \dot{m}_{\mathrm{Hg}}^{\mathrm{removed}} \; [\mu\text{g/s}]
        &= \left(C_{\mathrm{in}} - C_{\mathrm{out}}\right) \times Q
    \tag{44}\\[6pt]
    \dot{n}_{\mathrm{Hg}}^{\mathrm{removed}} \; [\text{mol/s}]
        &= \frac{\dot{m}_{\mathrm{Hg}}^{\mathrm{removed}}}{M_{\mathrm{Hg}} \times 10^6}
    \tag{45}
\end{align}
\]


où le facteur $10^6$ convertit μg mol$^{-1}$ en g mol$^{-1}$. Le débit molaire de mercure en sortie est


<a id="eq:hg_out"></a>

\[
\dot{n}_{\mathrm{Hg}}^{\mathrm{out}} =
        \max\!\left(0,\; \dot{n}_{\mathrm{Hg}}^{\mathrm{feed}}
        - \dot{n}_{\mathrm{Hg}}^{\mathrm{removed}}\right)\tag{46}
\]


Tous les autres composés traversent le lit sans changement.

###### Rendement d’élimination



<a id="eq:removal_eff"></a>

\[
\eta = \frac{C_{\mathrm{in}} - C_{\mathrm{out}}}{C_{\mathrm{in}}}\tag{47}
\]


##### Perte de charge (équation d’Ergun) {#sec:hg_pressure_drop}

Lorsque les paramètres géométriques du lit (diamètre du récipient, longueur du lit, diamètre des particules, sphéricité des particules) sont spécifiés, la perte de charge dans le lit fixe est calculée avec l’**équation d’Ergun** :


<a id="eq:ergun_hg"></a>

\[
\frac{\Delta P}{L}
    = \frac{150\,\mu\,u\,(1-\varepsilon)^2}
           {\varphi^2\,d_p^2\,\varepsilon^3}
    + \frac{1.75\,\rho\,u^2\,(1-\varepsilon)}
           {\varphi\,d_p\,\varepsilon^3}\tag{48}
\]


où $L$ (m) est la longueur du lit, $\mu$ (Pa s) est la viscosité dynamique du gaz, $u$ (m s$^{-1}$) est la vitesse superficielle du gaz, $\varepsilon$ est la fraction de vide du lit, $\varphi$ est la sphéricité des particules, $d_p$ (m) est le diamètre moyen des particules et $\rho$ (kg m$^{-3}$) est la masse volumique du gaz.

Le premier terme rend compte des pertes visqueuses (Blake–Kozeny) et le second des pertes inertielles (Burke–Plummer). La perte de charge totale est $\Delta P = (\Delta P / L)\, L$.

La vitesse superficielle est calculée à partir du débit massique et de la masse volumique du gaz obtenue du paquet de propriétés :


<a id="eq:vel_density_hg"></a>

\[
u = \frac{Q}{A}
    \;,\qquad
    Q = \frac{\dot{m}_{\mathrm{total}}}{\rho}
    \;,\qquad
    A = \frac{\pi}{4}\,D^2\tag{49}
\]


où $D$ (m) est le diamètre du récipient, $\dot{m}_{\mathrm{total}}$ (kg s$^{-1}$) est le débit massique total et $\rho$ (kg m$^{-3}$) est la masse volumique du gaz issue du paquet de propriétés (phase vapeur).

La pression de sortie est fixée à $P_{\mathrm{out}} = P_{\mathrm{in}} - \Delta P$, avec un plancher minimal de 1 kPa. Si un paramètre géométrique est nul ou non défini, la perte de charge est nulle par défaut.

###### Paramètres géométriques du lit







| **Paramètre**             | **Symbole** | **Unité SI** | **Par défaut** |
|:--------------------------|:------------|:-------------|:---------------|
| Diamètre du récipient     | $D$       | m            | 1.0            |
| Longueur du lit           | $L$       | m            | 3.0            |
| Diamètre des particules   | $d_p$     | m            | 0.002          |
| Sphéricité des particules | $\varphi$ | –            | 1.0            |



##### Préréglages de sorbants {#sec:hg_presets}

Des paramètres représentatifs de trois types de sorbants courants sont fournis comme préréglages de départ. Les valeurs proviennent de la littérature publiée et de fiches techniques de lits de garde disponibles dans le commerce. **Ces paramètres devraient toujours être remplacés par des données expérimentales propres au site avant d’effectuer des calculs d’ingénierie.**







| **Préréglage** | **Mécanisme** | $q_{\max}$ \[mg/g\] | $k_v$ \[s$^{-1}$\] |
|:---|:---|:---|:---|
| CuS / Al$_2$O$_3$ | Hg + CuS $\to$ HgS + Cu | 100 | 0.002 |
| Cu / charbon actif | Amalgame + sulfure | 200 | 0.003 |
| Charbon imprégné de soufre | Hg + S $\to$ HgS | 150 | 0.003 |



Les paramètres de l’isotherme de Langmuir de chaque préréglage correspondent à un comportement proche de la saturation aux conditions typiques du gaz naturel, ce qui reflète le mécanisme de chimisorption essentiellement irréversible : $\Delta H \approx 55\text{--}60$ kJ/mol avec de très grandes valeurs de $b(T)$ (le lit fonctionne dans la zone de plateau de l’isotherme).

##### Paramètres du modèle {#sec:hg_parameters}

###### Paramètres du lit







| **Paramètre**             | **Symbole**     | **Unité SI**  | **Par défaut** |
|:--------------------------|:----------------|:--------------|:---------------|
| Masse de sorbant          | $W_s$         | kg            | 1000           |
| Masse volumique apparente | $\rho_b$      | kg m$^{-3}$ | 700            |
| Fraction de vide          | $\varepsilon$ | –             | 0.40           |



###### Paramètres du mode basé sur la capacité







| **Paramètre**       | **Symbole**  | **Unité** | **Par défaut** |
|:--------------------|:-------------|:----------|:---------------|
| Capacité max. en Hg | $q_{\max}$ | mg Hg/g   | 100            |



###### Paramètres de l’isotherme (mode Wheeler-Jonas)







| **Paramètre** | **Symbole** | **Modèle** | **Unité** | **Par défaut** |
|:---|:---|:---|:---|:---|
| Capacité de saturation | $q_{\mathrm{sat}}$ | Langmuir | mol kg$^{-1}$ | 0.5 |
| Constante d’affinité préexp. | $b_0$ | Langmuir | Pa$^{-1}$ | $2\times 10^{-6}$ |
| Chaleur isostérique | $\Delta H$ | Langmuir | J mol$^{-1}$ | 60,000 |
| Préfacteur de Freundlich | $K_F$ | Freundlich | mol kg$^{-1}$ Pa$^{-1/n_F}$ | 10 |
| Exposant de Freundlich | $n_F$ | Freundlich | – | 3 |



###### Paramètres de Wheeler-Jonas et de fonctionnement







| **Paramètre** | **Symbole** | **Unité** | **Par défaut** |
|:---|:---|:---|:---|
| Coefficient de transfert de matière | $k_v$ | s$^{-1}$ | 0.002 |
| Âge du lit | $t$ | h | 0 |
| Spéc. de percée | $C_b$ | μg/Nm$^3$ | 1.0 |
| Concentration de Hg en entrée$^\dagger$ | $C_{\mathrm{in}}$ | μg/Nm$^3$ | 100 |
| Température de fonctionnement | $T$ | K | (du courant d’alimentation) |



$^\dagger$Utilisée uniquement lorsque le composé mercure est absent du courant d’alimentation ; sinon la concentration est dérivée de la fraction molaire par l’Éq. [30](#eq:c_act).

##### Hypothèses et limites

1.  **Chimisorption irréversible** : le sorbant est modélisé comme non régénérable. Le mode basé sur la capacité suppose que le sorbant est pleinement efficace (100 % d’élimination) jusqu’à la percée ; la cinétique de désactivation et les réactions concurrentes ne sont pas modélisées.

2.  **Mercure élémentaire uniquement** : seul le Hg$^0$ élémentaire est pris en compte. Les composés organomercuriels (par exemple le diméthylmercure) et les espèces ioniques (Hg$^{2+}$) ont un comportement d’adsorption différent et exigent un traitement distinct.

3.  **Équilibre local en mode Wheeler-Jonas** : le modèle suppose que la dispersion axiale et la résistance du film externe sont regroupées dans le seul paramètre $k_v$. Une analyse rigoureuse du transfert de matière (par exemple des modèles à force motrice linéaire ou de diffusion dans les pores) dépasse le cadre de cette opération unitaire.

4.  **Perte de charge d’Ergun** : la perte de charge est estimée avec l’équation d’Ergun ([48](#eq:ergun_hg)) en utilisant la masse volumique et la viscosité du gaz issues du paquet de propriétés. Le calcul suppose un écoulement de gaz monophasique uniforme et isotherme à travers un lit fixe homogène.

5.  **Fonctionnement isotherme** : la température du gaz en sortie est fixée égale à celle de l’entrée. La chaleur dégagée par la chimisorption ($\Delta H \approx 50\text{--}80$ kJ/mol) n’est pas réinjectée dans le bilan d’énergie ; elle est rendue implicitement par le débit molaire éliminé et le paramètre de chaleur isostérique.

6.  **Propriétés de gaz réel** : tous les débits volumiques, les masses volumiques du gaz et les conversions de concentration en mercure utilisent la masse volumique molaire du gaz issue du paquet de propriétés, qui tient compte des effets de compressibilité du gaz réel. Les grandeurs aux conditions normales (Nm$^3$) utilisent la masse volumique molaire du gaz parfait aux CNTP, selon la définition standard.

7.  **Pas d’adsorption compétitive** : les paramètres de l’isotherme décrivent uniquement l’interaction Hg–sorbant. L’adsorption compétitive par H$_2$S, COS ou des hydrocarbures lourds (qui peut réduire la capacité effective en Hg) n’est pas modélisée.

8.  **Profil de concentration uniforme** : l’équation de Wheeler-Jonas suppose une charge initiale en Hg axialement uniforme. Elle ne résout pas le profil spatial de concentration dans le lit.

##### Procédure de résolution numérique

1.  Déterminer les conditions du courant d’alimentation : $T$, $P$, $\{y_i\}$, $\dot{n}_{\mathrm{total}}$.

2.  Déterminer la concentration de Hg en entrée $C_{\mathrm{in,act}}$ (μg/m$^3$) à partir de la fraction molaire du courant (Éq. [30](#eq:c_act)) ou de la valeur indiquée par l’utilisateur, convertie par l’inverse de l’Éq. [31](#eq:c_norm).

3.  Calculer le débit volumique réel $Q$ à partir du débit massique et de la masse volumique du paquet de propriétés (Éq. [38](#eq:vol_flow)), et en déduire la masse volumique molaire du gaz $\rho_{\mathrm{mol}} = \dot{n}_{\mathrm{total}} / Q$.

4.  Convertir la spécification de percée $C_b$ de μg/Nm$^3$ aux conditions réelles avec l’Éq. [31](#eq:c_norm).

5.  *Mode basé sur la capacité :*

    1.  Calculer la capacité totale du lit $\hat{N}$ (Éq. [37](#eq:total_cap)).

    2.  Calculer la durée de vie du lit $t_b$ (Éq. [39](#eq:lifetime_cap)).

    3.  Fixer $C_{\mathrm{out}} = C_b$ (hypothèse de conception).

6.  *Mode Wheeler-Jonas :*

    1.  Calculer $p_{\mathrm{Hg}} = y_{\mathrm{Hg}} P$ et évaluer la charge à l’équilibre $q_e$ avec l’isotherme choisie (Éqs. [33](#eq:langmuir_hg) ou [36](#eq:freundlich_hg)).

    2.  Convertir $q_e$ en mg/g (Éq. [32](#eq:loading_conv)).

    3.  Calculer le temps de percée stœchiométrique $t_s$ (Éq. [40](#eq:t_stoich)) et le temps de percée de Wheeler-Jonas $t_b$ (Éq. [41](#eq:wj_time)).

    4.  Calculer la concentration de sortie à l’âge de lit spécifié (Éq. [42](#eq:wj_profile)).

    5.  Calculer la fraction de saturation du lit (Éq. [43](#eq:saturation)).

7.  Calculer le rendement d’élimination du Hg $\eta$ (Éq. [47](#eq:removal_eff)) et le débit molaire éliminé (Éqs. [44](#eq:hg_removed_mass) et [45](#eq:hg_removed_mol)).

8.  Calculer la perte de charge du lit avec l’équation d’Ergun ([48](#eq:ergun_hg)) si les paramètres géométriques sont spécifiés.

9.  Définir le courant de sortie : tous les composés autres que le Hg inchangés ; débit molaire de mercure fixé à $\dot{n}_{\mathrm{Hg}}^{\mathrm{out}}$ (Éq. [46](#eq:hg_out)) ; $T$ égal à la valeur d’entrée ; $P_{\mathrm{out}} = P_{\mathrm{in}} - \Delta P$.

Le calcul est explicite (aucune itération n’est nécessaire) dans les deux modes.

##### Déroulement typique d’utilisation

1.  Ajoutez le bloc *Adsorbeur de Hg à lit de cuivre* (*Copper Bed Hg Adsorber*) au schéma de procédé et connectez les courants de matière d’alimentation et de gaz traité.

2.  Dans l’onglet **Paramètres**, sélectionnez le mode de fonctionnement (*CapacityBased* ou *WheelerJonas*).

3.  Choisissez un préréglage de sorbant ou saisissez des paramètres personnalisés. Si le courant de gaz contient un composé mercure, assurez-vous que le champ **Nom du constituant Hg** correspond au nom du composé dans DWSIM et réglez **Hg Concentration Source** sur *From Stream*. Sinon, sélectionnez *Specified* et saisissez la concentration d’entrée en μg/Nm$^3$.

4.  Saisissez la géométrie du lit (masse, masse volumique apparente, fraction de vide) et la spécification de percée $C_b$.

5.  En mode *WheelerJonas*, saisissez les paramètres d’isotherme (utilisez un préréglage comme point de départ) et le coefficient de transfert de matière $k_v$. Pour obtenir la concentration de sortie à un âge de lit donné, réglez le champ **Bed Age** sur le nombre d’heures de service écoulées.

6.  Lancez la simulation et consultez l’onglet **Résultats** pour les concentrations de Hg en entrée et en sortie, le rendement d’élimination, la capacité à l’équilibre, la capacité totale du lit et la durée de vie du lit.

7.  Pour les études de conception, utilisez l’outil *Sensibilité* ou *Optimiseur* de DWSIM pour évaluer comment la durée de vie du lit varie avec la masse de sorbant, la concentration d’entrée ou la spécification de percée.

##### Exemple commenté

Un courant de gaz naturel à 50 bar et 40 °C, avec une concentration de mercure en entrée de 100 μg/Nm$^3$, circule à 500 Nm$^3$/h dans un lit de garde de CuS chargé de 500 kg de sorbant ($q_{\max} = 100$ mg/g).

Le débit volumique réel (en supposant $Z \approx 0.9$ issu du paquet de propriétés à 50 bar, 313 K) est


\[
Q = \frac{500\,\text{Nm}^3/\text{h} \times \tfrac{1}{3600}\,\text{h/s}
              \times 313.15\,\text{K}}
             {273.15\,\text{K}} \times \frac{101\,325\,\text{Pa}}{50 \times 10^5\,\text{Pa}}
             \times Z
      \approx 2.91 \times 10^{-3}\,\text{m}^3/\text{s}
\]


(En pratique, le modèle obtient $Q$ directement à partir du débit massique du courant et de la masse volumique du paquet de propriétés ; le calcul ci-dessus est donné à titre d’illustration.)

La concentration réelle en entrée utilise la masse volumique molaire du paquet de propriétés $\rho_{\mathrm{mol}} = P/(ZRT) \approx 2186$ mol/m$^3$ :


\[
C_{\mathrm{in,act}} = 100 \times \frac{\rho_{\mathrm{mol}}}{\rho_{\mathrm{mol}}^{\mathrm{NTP}}}
      \approx 100 \times \frac{2186}{44.6}
      \approx 4899\,\mu\text{g/m}^3
\]


D’après l’Éq. [39](#eq:lifetime_cap), la durée de vie du lit en mode basé sur la capacité est


\[
t_b = \frac{100 \times 500 \times 10^6}{4899 \times 2.91 \times 10^{-3}}
        \approx 3.51 \times 10^9\,\text{s}
        \approx 40{,}600\,\text{days}
\]


Cette durée de vie peu réaliste montre que, pour ce faible débit, le goulot d’étranglement n’est pas la capacité volumique mais la masse de mercure accumulée. Réduire la masse du lit à 10 kg donne un résultat plus typique de $\approx 828$ jours.

#### Réseau de conduites

##### Aperçu

L’opération unitaire **Réseau de conduites** (*Pipe Network*) effectue une simulation rigoureuse en régime permanent de l’écoulement de fluide, de la distribution de pression et du transfert de chaleur dans des systèmes de conduites connectés de façon arbitraire. Le modèle résout simultanément les bilans de matière, de quantité de mouvement et d’énergie pour tous les segments et tous les nœuds de jonction du réseau, et prend en charge les écoulements monophasiques et diphasiques (gaz–liquide) avec une intégration complète des propriétés thermodynamiques.

Le réseau est construit en plaçant et en connectant un ensemble d’*objets de réseau* (conduites, nœuds, pompes, compresseurs, vannes, séparateurs, sources et puits) sur un canevas graphique. Un solveur d’équations non linéaires détermine ensuite les débits massiques, les pressions et les températures dans tout le réseau qui satisfont simultanément tous les bilans.

##### Objets de réseau {#sec:network_objects}







| **Objet** | **Entrées / sorties** | **Rôle** |
|:---|:---|:---|
| Source | 0 ent. / 1 sort. | Entrée à condition aux limites |
| Puits | 1 ent. / 0 sort. | Sortie à condition aux limites |
| Nœud | $\le10$ ent. / $\le10$ sort. | Jonction de division ou de mélange des débits |
| Conduite | 1 ent. / 1 sort. | Segment de perte de charge et de transfert de chaleur |
| Pompe | 1 ent. / 1 sort. | Surpresseur de liquide |
| Compresseur | 1 ent. / 1 sort. | Surpresseur de gaz |
| Vanne | 1 ent. / 1 sort. | Élément de détente ou de régulation |
| Séparateur | 1 ent. / 2 sort. | Séparateur flash gaz–liquide |
| Pontage | 1 ent. / 1 sort. | Connexion de dérivation sans mélange |



###### Source et puits

Les sources et les puits imposent des conditions aux limites au réseau. Chacun peut être spécifié indépendamment selon sept modes :







| **Mode de spécification**  | **Grandeurs fixées** |
|:---------------------------|:---------------------|
| Pression seule             | $P$                |
| Débit massique seul        | $\dot{m}$          |
| Débit molaire seul         | $\dot{n}$          |
| Débit volumique seul       | $\dot{V}$          |
| Pression & débit massique  | $P$, $\dot{m}$   |
| Pression & débit molaire   | $P$, $\dot{n}$   |
| Pression & débit vol.      | $P$, $\dot{V}$   |
| Aucune (entièrement libre) | —                    |



Une source alimentée par une autre opération unitaire du schéma de procédé, comme un diviseur ou un compresseur, peut prendre son débit dans ce courant : lorsque *Débit du courant connecté* est coché, les consignes de débit massique, molaire et volumique sont copiées du courant de matière associé avant chaque résolution, et le réseau calcule la pression dont il a besoin à la source. Le cocher transforme une source à pression seule (ou libre) en source à débit massique. Sans cela, une source spécifiée par la pression calcule son propre débit et l’écrit par-dessus le débit de l’unité en amont, ce qui rompt le bilan matière du schéma de procédé autour de cette unité.

###### Nœud

Les nœuds de jonction mélangent ou divisent les courants. Le modèle impose des bilans globaux de matière, de pression et d’énergie par nœud (voir [Équations de bilan d’un nœud](#sec:node_balances)). Un mode facultatif de *bilan thermique rigoureux* utilise l’enthalpie complète du courant issue du paquet de propriétés thermodynamiques plutôt qu’une approximation de mélange idéal.

###### Conduite

Le segment de conduite calcule la perte de charge et le profil thermique d’une seule section de conduite, à partir de sa géométrie, de son orientation et de la corrélation d’écoulement diphasique choisie (voir [Perte de charge (équation d’Ergun)](#sec:pressure_drop)). Un flash d’équilibre par segment peut être effectué à des intervalles configurables pour mettre à jour les propriétés thermodynamiques du courant le long de la conduite.

###### Pompe, compresseur et vanne

Ces objets encapsulent les opérations unitaires de base correspondantes de DWSIM en mode de calcul $\Delta P$, ce qui permet de les intégrer directement au réseau sans connexions séparées du schéma de procédé.

Une vanne est résolue à partir de son coefficient de débit, et la façon dont l’ouverture aboutit à ce coefficient relève de la vanne elle-même : lorsque la relation entre l’ouverture et $K_v$ est activée, le coefficient suit l’ouverture selon la caractéristique choisie à cet endroit (linéaire, à pourcentage égal, à ouverture rapide, une table ou une expression), ce qui permet à un régulateur, ou à l’actionneur de [Mode dynamique](#sec:pn_dynamic), de déplacer la vanne pendant une exécution. Lorsque la relation est désactivée, ce qui est le cas par défaut, le coefficient saisi dans la vanne reste en vigueur quelle que soit l’ouverture. Un coefficient nul correspond à une branche fermée.

###### Séparateur

Effectue une séparation flash adiabatique. La sortie vapeur fournit le courant de phase gazeuse et la sortie liquide fournit le courant de phase liquide au réseau en aval.

###### Blocs supplémentaires (solveur nodal)

Avec le solveur nodal de Newton ([Solveur du réseau](#sec:solver)), la palette ajoute des blocs pour la distribution d’eau et la production pétrolière : une **conduite d’eau** (**Water Pipe**) (une conduite monophasique légère utilisant la corrélation de Hazen–Williams  ou de Darcy–Weisbach avec charge statique, pour les réseaux d’eau), une limite à charge fixe **Réservoir** (**Reservoir/Tank**), une **vanne de régulation de pression** (**Pressure Control Valve**) (un détendeur PRV qui maintient la pression en aval, une soupape de maintien PSV qui maintient la pression en amont, ou une vanne de régulation de débit FCV qui maintient le débit volumique qui la traverse et s’ouvre entièrement lorsque la pression en amont ne peut pas pousser ce débit), un bloc de puits à courbe de productivité (**Inflow Performance (IPR)**), et une restriction de type duse **Choke** (voir [Puits de production et analyse nodale](#sec:pn_nodal)).

##### Équations de bilan d’un nœud {#sec:node_balances}

Pour un nœud $k$ avec $n_{\mathrm{in}}$ entrées et $n_{\mathrm{out}}$ sorties, trois résidus adimensionnels sont formés et minimisés par le solveur du réseau.

###### Bilan matière



<a id="eq:mass_balance"></a>

\[
r_{m,k} = \frac{\displaystyle\sum_{i \in \mathrm{in}} \dot{m}_i
                  - \displaystyle\sum_{j \in \mathrm{out}} \dot{m}_j}
                   {\dot{m}_{\mathrm{total}}}\tag{50}
\]


###### Bilan de pression

Tous les courants qui quittent un nœud partagent la même pression de nœud $P_k$. Les courants qui arrivent au nœud sont supposés correspondre à $P_k$ après les éléments de perte de charge en amont. Le résidu est défini par



<a id="eq:pressure_balance"></a>

\[
r_{P,k} = \frac{1}{n_{\mathrm{in}}}
               \sum_{i \in \mathrm{in}} \left(\frac{P_i}{P_k}\right)^{\!2}
             - \frac{1}{n_{\mathrm{out}}}
               \sum_{j \in \mathrm{out}} \left(\frac{P_j}{P_k}\right)^{\!2}\tag{51}
\]


###### Bilan d’énergie



<a id="eq:energy_balance"></a>

\[
r_{E,k} = \frac{\displaystyle\sum_{i \in \mathrm{in}} \dot{m}_i h_i
                  - \displaystyle\sum_{j \in \mathrm{out}} \dot{m}_j h_j}
                   {\dot{H}_{\mathrm{total}}}\tag{52}
\]


où $h_i$ est l’enthalpie spécifique du courant $i$ et $\dot{H}_{\mathrm{total}}$ est une échelle d’enthalpie de référence pour la normalisation.

##### Modèles de perte de charge des conduites {#sec:pressure_drop}

L’utilisateur choisit une corrélation de perte de charge indépendamment pour chaque segment de conduite. Trois corrélations diphasiques sont disponibles, ainsi que l’équation de Darcy–Weisbach monophasique sous-jacente.

###### Écoulement monophasique (Darcy–Weisbach)

Pour une conduite de longueur $L$, de diamètre intérieur $D$ et de facteur de frottement $f$ véhiculant un fluide de masse volumique $\rho$ à la vitesse moyenne $u$ :



<a id="eq:dw"></a>

\[
\Delta P = f \frac{L}{D} \frac{\rho u^2}{2} + \rho g L \sin\theta\tag{53}
\]


où $\theta$ est l’angle d’inclinaison de la conduite par rapport à l’horizontale et $g$ est l’accélération de la pesanteur. Le facteur de frottement de Fanning $f$ est évalué à partir de l’équation implicite de **Colebrook–White** :



<a id="eq:colebrook"></a>

\[
\frac{1}{\sqrt{f}} = -2\log_{10}\!\left(
        \frac{\varepsilon}{3.7\,D} + \frac{2.51}{Re\sqrt{f}}
    \right)\tag{54}
\]


où $\varepsilon$ est la rugosité de la conduite et $Re = \rho u D / \mu$ est le nombre de Reynolds. L’équation [54](#eq:colebrook) est résolue de façon itérative (ou par l’approximation explicite de Swamee–Jain pour l’initialisation).

###### Beggs et Brill (1973)

La corrélation de Beggs–Brill est la méthode par défaut pour l’écoulement diphasique gaz–liquide. Elle prédit la rétention de liquide in situ $H_L$ et un multiplicateur de frottement diphasique $\phi_{tp}$ à partir du nombre de Froude du mélange $Fr_m$, de la fraction volumique de liquide à l’entrée $\lambda_L$ et des nombres de vitesse $N_{vL}$, $N_{vG}$.

Le gradient de pression total se décompose en



<a id="eq:bb_gradient"></a>

\[
\left.\frac{dP}{dz}\right|_{\mathrm{total}} =
        \left.\frac{dP}{dz}\right|_{\mathrm{fric}}
      + \left.\frac{dP}{dz}\right|_{\mathrm{el}}
      + \left.\frac{dP}{dz}\right|_{\mathrm{acc}}\tag{55}
\]


Le terme de frottement utilise la masse volumique du mélange $\rho_m$ et le facteur de frottement diphasique $f_{tp}$ :


<a id="eq:bb_fric"></a>

\[
\left.\frac{dP}{dz}\right|_{\mathrm{fric}}
        = f_{tp}\,\frac{\rho_m u_m^2}{2D}\tag{56}
\]


Le terme d’élévation (hydrostatique) utilise la masse volumique moyenne in situ :


<a id="eq:bb_el"></a>

\[
\left.\frac{dP}{dz}\right|_{\mathrm{el}}
        = \bar{\rho}\,g\sin\theta,
    \qquad
    \bar{\rho} = \rho_L H_L + \rho_G (1 - H_L)\tag{57}
\]


La carte des régimes d’écoulement identifie quatre régimes (ségrégué, intermittent, distribué et de transition) et la corrélation de rétention est appliquée par régime avec un facteur de correction d’inclinaison $\psi(\theta, H_L)$. Le facteur de frottement est corrigé par un multiplicateur empirique $e^S$ qui dépend de $\lambda_L / H_L^2$ :


<a id="eq:bb_ftwo"></a>

\[
f_{tp} = f_{ns}\,e^S\tag{58}
\]


où $f_{ns}$ est le facteur de frottement sans glissement évalué au nombre de Reynolds du mélange.

###### Lockhart et Martinelli (1949)

La corrélation de Lockhart–Martinelli relie le gradient de pression diphasique au gradient du liquide seul par le multiplicateur diphasique $\phi_L^2$ :



<a id="eq:lm_multiplier"></a>

\[
\left.\frac{dP}{dz}\right|_{tp}
        = \phi_L^2 \left.\frac{dP}{dz}\right|_{L}\tag{59}
\]


Le multiplicateur est corrélé au paramètre de Martinelli $X$ :


<a id="eq:martinelli_X"></a>

\[
X = \sqrt{\frac{(dP/dz)_L}{(dP/dz)_G}}\tag{60}
\]


La paramétrisation de Chisholm  est utilisée pour $\phi_L^2$ :


<a id="eq:chisholm"></a>

\[
\phi_L^2 = 1 + \frac{C}{X} + \frac{1}{X^2}\tag{61}
\]


où la constante $C$ dépend du régime laminaire ($C$ = 5 ou 10) ou turbulent ($C$ = 12 ou 20) de chaque phase.

###### Petalas et Aziz (2000)

Le modèle de Petalas–Aziz est une approche unifiée mécaniste qui utilise une classification complète des régimes d’écoulement et des relations de fermeture distinctes pour chaque régime, notamment les écoulements stratifié, annulaire-brouillard, à bouchons et à bulles dispersées. Il est recommandé pour les applications à haute pression et à fort GOR, où les corrélations empiriques peuvent être moins fiables.

##### Modèle thermique {#sec:thermal}

Le profil de température le long de chaque segment de conduite est déterminé à partir du bilan d’énergie en régime permanent :



<a id="eq:energy_pipe"></a>

\[
\dot{m}\,\frac{dh}{dz} = q(z) - \dot{m}\,g\sin\theta\tag{62}
\]


où $q(z) = U_o \pi D_o [T_{\mathrm{amb}}(z) - T(z)]$ est le flux thermique par unité de longueur, $U_o$ est le coefficient global de transfert thermique rapporté au diamètre extérieur $D_o$ et $T_{\mathrm{amb}}(z)$ est la température ambiante.

Une **correction de Joule-Thomson** facultative rend compte de la variation de température isenthalpique qui accompagne la perte de charge dans les fluides compressibles. Le coefficient de Joule-Thomson est évalué à partir de l’équation d’état par



<a id="eq:jt"></a>

\[
\mu_{JT} = \left(\frac{\partial T}{\partial P}\right)_h
             = -\frac{1}{\dot{m}\,c_P}\left(\frac{\partial H}{\partial P}\right)_T\tag{63}
\]


Pour les écoulements d’émulsion huile-eau, une **correction de viscosité d’émulsion** facultative (Yoshida et al.) ajuste la viscosité du mélange pour tenir compte de l’augmentation de viscosité induite par les gouttelettes, qui peut influencer fortement la perte de charge par frottement dans les émulsions à phase continue huileuse.

##### Solveur du réseau {#sec:solver}

###### Formulation du problème

Le réseau est formulé comme un problème d’optimisation non linéaire. Les variables de décision $\mathbf{x}$ sont les pressions et/ou les débits massiques inconnus des sources. Pour garantir des valeurs physiquement significatives (strictement positives), les variables sont transformées par un logarithme :



<a id="eq:log_transform"></a>

\[
x_i = \ln\!\left(\frac{v_i}{s_i}\right),
    \qquad v_i = s_i\,e^{x_i}\tag{64}
\]


où $v_i$ est la grandeur physique (Pa ou kg s$^{-1}$) et $s_i$ est un facteur d’échelle ($P_{\max}$ ou $\dot{m}_{\max}$).

La fonction objectif à minimiser est la somme des carrés des résidus des nœuds :



<a id="eq:objective"></a>

\[
F(\mathbf{x}) = \sum_k \left(r_{m,k}^2 + r_{P,k}^2 + r_{E,k}^2\right)\tag{65}
\]


À chaque évaluation de $F$, tous les blocs du réseau sont calculés séquentiellement (d’abord les sources, puis les conduites, les pompes, les compresseurs, les vannes et les séparateurs) et les résidus des nœuds sont assemblés à partir des conditions des courants obtenues.

###### Options du solveur

Deux méthodes numériques sont disponibles :

- **Simplex** (par défaut) : méthode du simplexe de Nelder–Mead sans dérivées . Robuste pour des réseaux de taille moyenne et n’exige pas d’information sur le gradient.

- **IPOPT** : optimisation par points intérieurs  avec des gradients numériques calculés par différences finies. Peut converger plus vite pour des réseaux grands ou raides.

Les deux méthodes ci-dessus posent le réseau comme un problème de moindres carrés sur les pressions et les débits aux limites et sont conservées pour la compatibilité ascendante ; elles ne représentent ni les réseaux bouclés ni l’inversion de débit, et sont plus lentes que le solveur nodal de Newton décrit ci-après.

###### Solveur nodal de Newton (Todini–Pilati)

La valeur par défaut recommandée pour les nouveaux réseaux est une méthode de Newton nodale creuse fondée sur l’algorithme du gradient global de Todini et Pilati . Les inconnues sont les pressions nodales, obtenues en résolvant à chaque itération un système linéaire réduit, symétrique et défini positif ; les débits des branches se déduisent des pressions nodales. Comme chaque débit de branche porte un signe, les réseaux bouclés (maillés) et l’inversion de débit sont traités automatiquement, quel que soit le sens dans lequel la conduite a été dessinée, et la méthode converge en quelques itérations vers une continuité à la précision machine.

###### Modèles d’écoulement

Le solveur nodal de Newton offre deux modèles d’écoulement. Dans le modèle **incompressible** (monophasique), chaque conduite est une loi de perte de charge explicite, de Hazen–Williams  ou de Darcy–Weisbach avec le facteur de frottement de Churchill , plus la charge statique ; c’est le modèle des réseaux de distribution d’eau. Dans le modèle **compositionnel** (multiphasique), chaque conduite encapsule le segment de conduite diphasique complet ([Perte de charge (équation d’Ergun)](#sec:pressure_drop)) comme une boîte noire, et une boucle externe actualise la pression et la température de chaque branche pendant que le pas de Newton interne résout l’hydraulique ; c’est le modèle des réseaux de collecte et de production pétrolière.

###### Discrétisation spatiale et extrapolation de Richardson

Dans le modèle d’écoulement compositionnel, chaque conduite est parcourue incrément par incrément, et ce parcours est d’*ordre un* en la taille de l’incrément : diviser l’incrément par deux supprime environ la moitié de l’erreur restante. Pour une conduite de liquide monophasique, la question est sans objet, parce que le gradient de pression est pratiquement constant le long de la conduite et que toute discrétisation donne la même réponse. Pour l’écoulement multiphasique, il n’en va pas de même : la rétention, la masse volumique in situ et les vitesses de phase varient toutes le long de la conduite, et sur un réseau de collecte ou de production, le débit calculé peut varier de quelques pour cent entre la discrétisation avec laquelle le réseau a été dessiné et une grille assez fine pour avoir convergé. Raffiner la grille est coûteux dans ce cas, puisqu’avec une convergence d’ordre un, huit fois plus de travail n’apporte qu’une erreur environ six fois plus faible.

Deux grilles et une extrapolation apportent nettement plus. En notant $f(h)$ l’état de sortie calculé avec la taille d’incrément $h$, une erreur d’ordre un donne



<a id="eq:richardson"></a>

\[
f_{\mathrm{exact}} \;\approx\; 2\,f(h/2) - f(h),\tag{66}
\]


ce qui annule le terme dominant. Lorsque l’**extrapolation de Richardson** est activée, chaque conduite est évaluée sur sa propre grille et sur une grille deux fois plus fine, et [66](#eq:richardson) est appliqué à la pression et à la température de sortie. Elle coûte trois calculs de conduite là où il y en avait un, et en échange elle atteint généralement une réponse convergée à partir de la discrétisation que le réseau possède déjà.

L’extrapolation n’est appliquée que là où elle a un sens. Lorsque les deux grilles diffèrent de plus d’un quart de la perte de charge, le couple n’est pas dans le domaine asymptotique, il n’y a pas de terme dominant unique à annuler, et la grille la plus fine est fournie sans extrapolation ; le même repli s’applique si l’état extrapolé était non physique. Cela fixe aussi l’attente raisonnable pour cette fonction : elle corrige une discrétisation déjà proche de la solution, et elle ne remplace pas une discrétisation trop grossière pour être dans le domaine asymptotique. Un réseau dont le débit varie encore sensiblement entre des raffinements successifs de la grille a besoin de plus d’incréments, pas d’extrapolation.

L’option est désactivée par défaut, parce qu’elle triple le coût de chaque évaluation de conduite et qu’elle modifie le résultat d’un réseau existant.

###### Degrés de liberté

Avant la résolution, le modèle vérifie que le réseau est correctement spécifié. Pour chaque source, le nombre de grandeurs fixées (pression, débit massique ou les deux) détermine les degrés de liberté qu’elle apporte au système. Un réseau avec des sources non connectées ou des conditions aux limites insuffisantes ne convergera pas.

##### Mode dynamique {#sec:pn_dynamic}

Le réseau de conduites participe à une simulation dynamique (dans le domaine temporel). C’est un participant *quasi stationnaire* : à chaque pas pression-débit de l’intégration, le réseau est résolu de nouveau en régime permanent avec les conditions aux limites de cet instant, en utilisant le solveur et le modèle d’écoulement configurés pour lui. Le réseau lui-même ne contient aucun inventaire, de sorte que rien ne s’y accumule entre les pas et que la seule mémoire qu’il garde d’un pas au suivant est sa solution convergée.

###### Validité

Le traitement quasi stationnaire est valable chaque fois que la dynamique étudiée est plus lente que le temps de transit de la conduite, ce qui couvre tout ce que pilote la régulation : boucles de niveau et de pression, mouvements de vannes et de duses, fermetures de puits, demande en rampe. Ce n’est *pas* un modèle hydraulique transitoire. Le linepack, les surpressions et le coup de bélier ne sont pas représentés, et un cas dont la réponse en dépend doit être posé autrement. Un arrangement naturel est donc celui où l’inventaire se trouve ailleurs dans le schéma de procédé, dans un récipient ou un réservoir, et où le réseau fournit l’hydraulique : la conduite se stabilise en quelques secondes alors que le récipient met des dizaines de minutes, de sorte que le réseau est la partie algébrique du problème et que le récipient porte l’état.

###### Structure d’un pas

L’intégrateur de DWSIM sépare chaque pas en une partie pression-débit et une partie équilibre, et peut les exécuter à des cadences différentes. Le réseau ne bouge que sur la partie pression-débit, parce que, sans inventaire, il n’y a rien à relaxer pour la partie équilibre. Sur un pas où l’équilibre n’est pas programmé, le réseau résout quand même son hydraulique mais ignore le flash de ses courants aux limites.

###### Démarrage à chaud

Chaque pas initialise le solveur avec les pressions des nœuds, les débits des branches, les températures et les compositions mélangées du pas précédent. C’est ce qui rend le fonctionnement dynamique praticable sur des réseaux compositionnels : un cas de champ qui demande des minutes à partir d’un démarrage à froid résout un pas en quelques secondes dès qu’il suit sa propre solution.

###### État entre les tentatives

Une intégration implicite ou à doublement de pas résout le même intervalle plusieurs fois à partir du même point de départ, en restaurant entre-temps l’état de chaque objet. Le réseau transmet le démarrage à chaud, les cibles d’actionneurs commandées, la file des commandes encore dans leur temps mort et les positions actuelles des actionneurs. La restauration de ces quatre éléments est ce qui permet aux tentatives répétées de partir de la même estimation et de la même géométrie ; sans elle, l’estimation de l’erreur mesurerait l’initialisation du solveur plutôt que l’intégration.

Comme le réseau ne contient aucun inventaire, il ne signale aucun contenu à l’intégrateur adaptatif et ne participe donc pas à l’estimation de l’erreur qui fixe le pas. Le pas est régi par les objets qui accumulent effectivement.

###### Dynamique des actionneurs

Un régulateur qui écrit un échelon dans un bloc du réseau crée une discontinuité : le solveur reçoit un réseau qui a sauté, le démarrage à chaud ne le décrit plus, et le modèle de branche peut être poussé dans une zone où il n’offre aucun gradient à suivre. Les organes de réglage réels ne peuvent pas non plus faire d’échelon. Les blocs dont la grandeur manipulée est normalement pilotée par un régulateur se déplacent donc vers une valeur commandée par un retard du premier ordre avec temps mort.







| **Bloc** | **Grandeur actionnée** |
|:---|:---|
| Vanne | Ouverture |
| Duse | Diamètre de la duse |
| Pompe (ESP) | Fréquence de fonctionnement |
| Vanne de régulation de pression | Pression de consigne (consigne de débit en mode FCV) |
| Gas lift | Pression du tubage en surface |



Une commande émise à l’instant $t$ devient la cible $x_{\mathrm{sp}}$ une fois le temps mort $t_d$ écoulé, puis la position de l’actionneur $x$ progresse sur un pas d’intégration $\Delta t$ selon la solution exacte de $\tau\,\dot{x} = x_{\mathrm{sp}} - x$ :



<a id="eq:pn_actuator"></a>

\[
x(t + \Delta t) = x(t)
        + \left[x_{\mathrm{sp}} - x(t)\right]
          \left(1 - e^{-\Delta t / \tau}\right)\tag{67}
\]


Utiliser la forme explicite plutôt qu’un incrément explicite signifie que le résultat ne dépend pas de la façon dont l’intégrateur a découpé l’intervalle, et qu’un grand pas ne peut pas dépasser la cible. La constante de temps $\tau$ et le temps mort $t_d$ sont des propriétés de chaque bloc et sont enregistrés avec le schéma de procédé. Les deux valent zéro par défaut, ce qui reproduit exactement un mouvement instantané, de sorte qu’un réseau construit avant l’existence des actionneurs se comporte comme il l’a toujours fait. Aucun des deux n’a d’effet sur une résolution en régime permanent.

###### Régulation du réseau

Chaque bloc à l’intérieur du réseau publie ses propres propriétés dans le schéma de procédé sous un nom composé de la forme `<block>: <property>`. Un régulateur PID placé sur le schéma de procédé peut donc lire la pression d’un nœud ou le débit d’une branche comme variable de procédé et écrire l’ouverture d’une vanne, une duse ou le réglage d’une vanne de régulation de pression comme variable manipulée, sans que le régulateur ait besoin de savoir que les deux se trouvent à l’intérieur d’une même opération unitaire.

Lorsque les grandeurs régulée et manipulée sont dans des unités différentes et d’ordres de grandeur différents, ce qui est le cas habituel ici (un débit en kg s$^{-1}$ maintenu par une pression en Pa), la *plage de la variable manipulée* du régulateur devrait être réglée de façon que sa sortie soit mise à l’échelle de la variable manipulée elle-même autour d’un biais, plutôt qu’autour de la consigne de la variable régulée.

###### Règles de spécification

Le mode dynamique est plus strict que le régime permanent pour les conditions aux limites, et les règles sont vérifiées avant le premier pas plutôt qu’au milieu d’une exécution. Au moins une limite doit fixer une pression : si toutes les limites sont en débit, le réseau n’a pas de niveau de pression et le système nodal est singulier, ce qu’une résolution en régime permanent ne referme jamais que par hasard. Le réseau écrit le débit massique de ses courants aux limites, de sorte que ces courants devraient porter une spécification dynamique en *débit* ; un courant aux limites laissé sur une spécification de pression entre en concurrence avec le réseau pour la même variable et la réponse devient dépendante de l’ordre de calcul.

###### Paramètres







| **Paramètre** | **Unité** | **Par défaut** |
|:---|:---|:---|
| Cadence de calcul pression-débit | pas | 1 |
| Mode de défaillance | — | Conserver la dernière solution |
| Temps de résolution maximal | s | 0 (sans limite) |
| Cadence de rafraîchissement du schéma | pas | 1 |
| Constante de temps de l’actionneur $\tau$ | s | 0 |
| Temps mort de l’actionneur $t_d$ | s | 0 |



Les quatre premiers sont des propriétés du réseau et se règlent dans l’onglet **Dynamique** (**Dynamics**) de son éditeur ; les deux derniers sont des propriétés de chaque bloc actionné. Augmenter la cadence de calcul pression-débit ne résout de nouveau le réseau que tous les $N$ pas, ce qui vaut la peine lorsqu’un grand réseau compositionnel est trop lent à résoudre à chaque pas et que son hydraulique est bien plus rapide que la boucle étudiée. Le mode de défaillance décide de ce qui se passe lorsqu’un pas ne se résout pas : conserver la dernière solution et avertir permet à une intégration de survivre à un seul mauvais pas, alors que l’abandon arrête l’exécution à cet endroit. Le temps de résolution maximal est un plafond en temps réel pour un pas, et la cadence de rafraîchissement du schéma limite la fréquence à laquelle l’éditeur de réseau ouvert est reconstruit pendant une exécution.

Exécuter un réseau de conduites en mode dynamique exige le niveau d’abonnement supérieur. Contrairement au choix du solveur, qui se dégrade vers une méthode plus lente, il n’y a ici rien vers quoi se dégrader.

##### Puits de production et analyse nodale {#sec:pn_nodal}

Avec le solveur nodal de Newton et le modèle d’écoulement compositionnel, le réseau de conduites sert aussi d’outil de réseau de production et d’analyse nodale en régime permanent. Un puits de production est assemblé à partir d’une **relation de performance d’afflux** (**Inflow Performance Relationship**, IPR) à la face du sable, d’une colonne de production formée d’un ou de plusieurs segments de conduite multiphasiques et d’une **duse** (**Choke**) en tête de puits ; des manifolds et des conduites d’export rassemblent ensuite plusieurs puits dans un système commun.

###### Performance d’afflux (IPR)

Le bloc IPR fixe le débit que le réservoir fournit au fond de puits en fonction de la dépression $P_r - P_{wf}$, où $P_r$ est la pression du réservoir et $P_{wf}$ la pression d’écoulement au fond de puits . Deux formes sont disponibles : un indice de productivité linéaire,


<a id="eq:ipr_pi"></a>

\[
q = J\,(P_r - P_{wf}),\tag{68}
\]


et la relation de Vogel pour les réservoirs saturés à gaz dissous,


<a id="eq:ipr_vogel"></a>

\[
\frac{q}{q_{\max}} = 1 - 0.2\,\frac{P_{wf}}{P_r}
                          - 0.8\left(\frac{P_{wf}}{P_r}\right)^{\!2}.\tag{69}
\]


Placée entre la limite du réservoir et le nœud de fond de puits, l’IPR complète l’analyse afflux–écoulement (IPR $\times$ VLP) avec la colonne de production qui remonte le fluide à la surface.

###### Duse de tête de puits

La duse est une restriction subcritique définie par un diamètre de duse et un coefficient de décharge. Pour l’écoulement critique (sonique), elle offre un modèle mécaniste d’orifice, qui plafonne le débit à la perte de charge critique à travers la duse, et une corrélation de duse de tête de puits de type Gilbert ,


<a id="eq:gilbert"></a>

\[
P_1 = \frac{A\,q_L\,\mathrm{GLR}^{B}}{d^{C}},\tag{70}
\]


où $P_1$ est la pression en amont, $q_L$ le débit brut de liquide, GLR le rapport gaz–liquide produit et $d$ la taille de la duse, avec des jeux de coefficients au choix (Gilbert, Ros, Baxendell, Achong ou un jeu personnalisé ajustable). Le GLR et le débit de liquide proviennent d’un flash du fluide produit aux conditions standard, de sorte que le modèle de Gilbert s’applique sur un réseau compositionnel ; un courant de gaz sec ou d’huile morte revient à l’orifice mécaniste.

###### Remontée artificielle

Un bloc **Pompe** (**Pump**) sur la colonne de production représente une pompe submersible électrique (ESP). Sa réduction facultative pour gaz libre modélise la perte de hauteur due au gaz libre à l’aspiration : la fraction volumique de gaz (GVF) à l’aspiration est lue à partir d’un flash à la pression d’aspiration courante, et la hauteur développée est mise à l’échelle par un facteur qui décroît linéairement de un (en dessous d’un GVF de début ajustable) à zéro à un GVF de blocage par le gaz ajustable . Comme la pression d’aspiration est prise en direct dans la résolution, la réduction suit le point de fonctionnement. L’injection de **gas lift** est modélisée en un nœud, où le gaz injecté se mélange au fluide produit et subit un flash avec lui ; la production suit alors la courbe classique de performance du gas lift, qui augmente avec l’injection jusqu’à un optimum puis diminue lorsque le gaz ajouté accroît le gradient de frottement .

##### Contrôles d’assurance d’écoulement {#sec:pn_flowassurance}

Sélectionner un segment de conduite résolu et choisir *Assurance d’écoulement* (*Flow Assurance*) dans le menu Outils du concepteur soumet la conduite à un ensemble de limites d’intégrité sur sa longueur. Chaque contrôle lit le profil hydraulique convergé du segment, de sorte que les résultats sont cohérents avec le réseau résolu ; un fluide qui n’a pas la phase ou les données dont un contrôle a besoin indique simplement l’absence de risque pour ce contrôle.

- **Érosion** : la limite de vitesse d’érosion de l’API RP 14E , $V_e = C/\sqrt{\rho_{ns}}$, évaluée avec la masse volumique du mélange sans glissement $\rho_{ns} = \lambda_L\rho_L + (1-\lambda_L)\rho_g$ ; le graphique trace la vitesse du mélange par rapport à la limite et signale tout incrément où le rapport atteint l’unité.

- **Hydrate** : la température de formation des hydrates aux pressions de la conduite, selon les modèles d’hydrates de gaz naturel (van der Waals–Platteeuw tel qu’implémenté par Parrish et Prausnitz, Klauda–Sandler et Chen–Guo)

- **Paraffine** : la température d’apparition de la paraffine (point de trouble), prise comme la température la plus élevée à laquelle une phase solide de paraffine précipite pour la première fois à la pression de la conduite, dans le flash d’équilibre solide–liquide du moteur  ; les incréments où la température d’écoulement passe en dessous sont signalés. Exige des composés avec des données de fusion (paraffines lourdes).

- **Asphaltène** : un criblage indicatif de stabilité de de Boer  qui classe l’huile (pas de problème, léger à modéré ou sévère) à partir de sa masse volumique en réservoir de stockage et de la sursaturation $P_r - P_b$ à l’entrée, et trace le profil du point de bulle calculé rigoureusement par rapport à la pression d’écoulement, en signalant où la conduite franchit le point de bulle. DWSIM n’a pas de modèle d’asphaltène issu des premiers principes, de sorte que les limites de de Boer sont un criblage indicatif à ajuster à l’expérience du champ. Exige une huile avec un point de bulle.

- **Chargement en liquide** : pour les puits de gaz, le critère de gouttelette de Turner , avec la vitesse critique du gaz


<a id="eq:turner"></a>

\[
V_c = \frac{C\,\sigma^{1/4}(\rho_L - \rho_g)^{1/4}}{\rho_g^{1/2}}\tag{71}
\]


  (constante SI $C = 6.558$, la valeur ajustée de 20 % ; la valeur non ajustée de Coleman est 5.464) tracée par rapport à la vitesse superficielle du gaz ; les incréments où la vitesse du gaz tombe en dessous de $V_c$ sont signalés comme chargement. Exige un écoulement diphasique gaz–liquide.

##### Analyse de l’entartrage et de la corrosion {#sec:pn_scaling}

Sélectionner un segment de conduite résolu et choisir *Entartrage & corrosion* dans le menu Outils couple la chimie de l’eau électrolytique à la conduite d’écoulement, une fonction que les outils standard de réseaux nodaux n’ont pas. Incrément par incrément, à partir du pH in situ et de la spéciation ionique, il calcule la vitesse de corrosion $\mathrm{CO_{2}}$/$\mathrm{H_{2}S}$/$\mathrm{O_{2}}$ (de Waard–Milliams avec le facteur de film NORSOK M-506, et criblage de la fissuration sous contrainte par les sulfures selon NACE MR0175)  et la tendance à l’entartrage minéral, exprimée en indices de saturation pour la calcite, la barytine, le gypse, l’anhydrite, la célestine, la sidérite et d’autres,


<a id="eq:si"></a>

\[
\mathrm{SI} = \log_{10}\!\left(\frac{\mathrm{IAP}}{K_{sp}}\right) > 0\tag{72}
\]


ce qui indique une sursaturation . La vue trace la vitesse de corrosion et les indices de saturation en fonction de la distance et affiche le rapport complet de l’extension, y compris le dosage d’inhibiteur et les estimations de durée de vie restante selon API 570/579 . Elle exige que l’eau produite contienne les composés ioniques de la saumure (les espèces *(ion)* de la base de données d’électrolytes de DWSIM) avec $\mathrm{CO_{2}}$/$\mathrm{H_{2}S}$, et que l’extension *Corrosion & Scaling* soit installée.

##### Fluides Black Oil et calibration PVT {#sec:pn_blackoil}

Pour les réseaux pétroliers, un fluide peut être modélisé avec le paquet de propriétés **Black Oil**, qui représente le fluide produit par son rapport gaz dissous–huile $R_s$, son facteur volumétrique de formation de l’huile $B_o$, son point de bulle $P_b$ et ses viscosités de phase, plutôt que par une description compositionnelle complète. Les corrélations sont celles de Standing pour $R_s$, $P_b$ et $B_o$ , de Beggs–Robinson pour la viscosité de l’huile  et de Dranchuk–Abou-Kassem pour le facteur de compressibilité du gaz .

Comme ces corrélations sont génériques, le créateur de composé Black Oil propose une étape de calibration sur des PVT de laboratoire. Saisissez les points PVT mesurés (pression, température et l’une quelconque des grandeurs $R_s$, $B_o$ et la viscosité de l’huile) avec un point de bulle mesuré et la température du réservoir, et *Calibrer* (*Calibrate*) ajuste un multiplicateur de correction pour chaque grandeur, égal à la moyenne des rapports mesuré sur corrélé. Les quatre multiplicateurs (un par défaut, ce qui signifie non calibré) sont stockés avec le composé (`BO_RsMult`, `BO_BoMult`, `BO_PbMult`, `BO_OilViscMult`) et appliqués à $R_s$, $B_o$, $P_b$ et à la viscosité de l’huile à chaque évaluation et dans la séparation flash, de sorte qu’un fluide black oil peut être calé sur un rapport de laboratoire sans quitter le modèle black oil.

##### Outils d’analyse et graphiques {#sec:pn_tools}

Le menu Outils du concepteur rassemble les vues d’analyse. Outre *Assurance d’écoulement* et *Entartrage & corrosion*, il propose :

- **Tracer les profils des conduites sélectionnées** : ordonne les segments de conduite sélectionnés de la tête à la queue d’après leurs nœuds communs et concatène leurs profils par incrément selon la distance cumulée, ce qui donne un profil unique le long d’une colonne de puits ou d’un trajet d’écoulement (pression, température, rétention, vitesses de phase, etc.).

- **Tracé d’analyse nodale (IPR $\times$ VLP)** : pour un puits de production, trace les courbes d’afflux (IPR) et de sortie (VLP) en pression d’écoulement au fond de puits en fonction du débit et marque le point de fonctionnement à leur intersection. Les courbes sont construites avec les mêmes modèles de branches que ceux du solveur , de sorte que le point de fonctionnement correspond au réseau résolu.

- **Rapport du champ**, **Allocation du gas lift** et **Objectif du champ** complètent les outils d’analyse de production.

- **Rapport du réseau de conduites...** (*Pipe Network Report...*) : ouvre le rapport du réseau dans la fenêtre de rapports du schéma de procédé, avec des tableaux des blocs par type et des profils continus le long de chemins de plusieurs segments de conduite (Section [Rapport du réseau de conduites](#sec:pn_report)).

##### Réseaux de torche et de décharge {#sec:pn_flare}

Un réseau de torche est un réseau de conduites dont les sources sont des dispositifs de décharge de pression et dont la seule limite de pression est l’atmosphère derrière le bout de torche. Le solveur nodal renvoie alors implicitement la contre-pression accumulée à chaque dispositif. Quatre blocs et un modèle d’écoulement servent cette fonction.

Deux questions différentes se posent à propos d’un tel réseau, et chacune a sa propre commande dans le menu Outils de l’éditeur de réseau. Lorsque le réseau existe déjà et que la question est de savoir s’il supporte les charges de décharge, *Vérifier le réseau de torche existant (vérification)* (*Rate Existing Flare Network (Rating)*) prend les tailles de conduites et les orifices tels qu’ils sont, exécute les scénarios et rapporte ce qui est conforme et ce qui ne l’est pas; elle ne modifie aucune taille. Lorsque le réseau est en cours de conception et que la question est de savoir quelles tailles il demande, *Dimensionner le réseau de torche* (*Size Flare Network*) agrandit les conduites jusqu’à ce que toutes les limites soient respectées. Les deux lisent les mêmes données d’entrée: les dispositifs de décharge, les conduites et les scénarios de décharge décrits ci-dessous.

###### Dispositif de décharge

Une source spécialisée (soupape PSV, soupape à soufflet d’équilibrage ou pilotée, disque de rupture) qui injecte son débit de décharge, sa composition (son courant associé) et sa température dans le nœud à sa bride de sortie. À partir de la pression du nœud résolue, elle indique, selon API 520 Partie I , la contre-pression totale et accumulée en pourcentage de la pression de tarage manométrique, par rapport à la valeur admissible de son type : la contre-pression accumulée d’une soupape conventionnelle ne doit pas dépasser sa surpression admissible (10 % à 10 % de surpression), la contre-pression totale d’une soupape à soufflet d’équilibrage est limitée à 30 % (avec le facteur de correction de capacité de la Figure 30 $K_b$ pour une surpression admissible allant jusqu’à 50 %) et celle d’une soupape pilotée à 50 %. Elle indique aussi le régime d’écoulement (critique lorsque la contre-pression est inférieure à la pression d’écoulement critique), la section effective dont son débit a besoin (gaz, liquide avec la correction de viscosité et le facteur de la Figure 31 $K_w$, ou diphasique par la méthode omega), l’orifice API 526  qui la contient, et la capacité nominale de l’orifice installé à cette contre-pression. En mode *Capacité nominale* (*Rated Capacity*), le débit injecté est la capacité de l’orifice installé ; en mode *Dimensionnement* (*Sizing*), le débit est donné et l’orifice est indiqué.

###### Modèle d’écoulement de gaz compressible

Pour les collecteurs de gaz, le réseau exécute le modèle d’écoulement *Compressible Gas* : chaque conduite est parcourue par incréments avec le bilan de quantité de mouvement


<a id="eq:pn_gasmarch"></a>

\[
-\mathrm{d}p = \frac{f}{D}\,\frac{\rho v^2}{2}\,\mathrm{d}x
    + K_f\,\frac{\rho v^2}{2}\,\frac{\mathrm{d}x}{L}
    + G^2\,\mathrm{d}\!\left(\frac{1}{\rho}\right) + \rho g\,\mathrm{d}z\tag{73}
\]


où $G$ est le flux massique, $f$ le facteur de frottement de Churchill et $K_f$ la résistance des raccords répartie sur la longueur ; l’état du gaz suit par défaut le chemin isotherme, que l’API 521 recommande pour les tuyauteries de décharge comme le plus conservateur, ou le chemin adiabatique (Fanno). Chaque conduite indique son nombre de Mach maximal et de sortie par rapport à une limite par conduite (0.5 dans les collecteurs, 0.7 dans les branches latérales pour de courtes charges de pointe ), la pression de sortie sonique lorsqu’elle s’amorce, la température minimale le long de la conduite et les parts de frottement, d’accélération et de statique de sa perte de charge. Une conduite amorcée ne peut pas passer plus que son débit sonique, ce que le solveur impose par une barrière lisse de sorte que le réseau converge quand même ; la décharge diphasique conserve le modèle compositionnel.

###### Ballon de détente, pot de garde hydraulique et bout de torche

Le ballon de détente est le séparateur en ligne avec le contrôle de dimensionnement de l’API 521 : la vitesse de vapeur admissible issue de la décantation de la gouttelette de calcul (300 à 600 $\mu$m) par rapport à la vitesse réelle, et le volume de rétention dont a besoin le liquide du scénario par rapport à celui qui est disponible. Le pot de garde hydraulique est une branche à sens unique dont la perte de charge est la hauteur de garde $\rho_s g h$ plus une perte de charge de vitesse. Le bout de torche supprime la charge de vitesse de sortie à la masse volumique de sortie, plafonne le débit à la valeur sonique du bout et vérifie le nombre de Mach de sortie ; il calcule aussi le dégagement de chaleur à partir du pouvoir calorifique inférieur du mélange, la longueur de flamme $L = 0.00326\,Q^{0.478}$, la flamme inclinée par le vent selon l’abaque de distorsion de l’API 521 (ses extensions horizontale et verticale en fonction du rapport entre la vitesse du vent et la vitesse de sortie, le centre de la flamme à la moitié de chacune), la chaleur rayonnée en une cible


<a id="eq:pn_radiation"></a>

\[
K = \frac{\tau F Q}{4 \pi D^2}\tag{74}
\]


avec la transmissivité API 521 $\tau$ et la fraction rayonnée $F$, la hauteur de cheminée qui ramène $K$ à une limite (4.73 kW m$^{-2}$ lorsque des actions d’urgence de quelques minutes sont nécessaires, 1.58 kW m$^{-2}$ pour une exposition continue), et le niveau de pression acoustique à 30 m, $L_{30} = L(\mathrm{PR}) + 10\log_{10}(\tfrac{1}{2} m c^2)$, atténué par $20\log_{10}(r/30)$ jusqu’à la cible .

###### Scénarios de décharge et cas de charge

Un scénario est une éventualité : les dispositifs qui déchargent ensemble et leurs débits ; un dispositif que le scénario ne nomme pas reste fermé. *Scénarios de décharge* (*Relief Scenarios*) dans le menu Outils conserve le tableau dispositif par scénario, exécute chaque scénario à tour de rôle (chaque résolution démarrant à chaud à partir de la précédente) et nomme le scénario déterminant par dispositif (la plus grande marge par rapport à la contre-pression admissible), par conduite (le nombre de Mach le plus élevé) et globalement ; le réseau est laissé résolu dans le scénario déterminant, et la propriété *Active Relief Scenario* sélectionne le scénario que chaque résolution ultérieure impose. *Cas de charge de décharge* (*Relief Load Cases*) calcule les débits à partir du schéma de procédé selon les méthodes de l’API 521 : feu sur un récipient mouillé ($Q = C F A^{0.82}$ sur la surface mouillée dans la zone d’incendie, $W = Q/\lambda$ à la pression de décharge), feu sur un récipient rempli de gaz (forme en température de paroi), sortie bloquée derrière une pompe (courbe de hauteur) ou une vanne de régulation grande ouverte (formes ISA pour le gaz, le liquide et le diphasique), défaillance en ouverture d’une vanne de régulation et passage de gaz, perte de refroidissement et apport de chaleur anormal ($W = Q/\lambda$), dilatation thermique d’un liquide bloqué ($W = \alpha_v Q/c_p$), rupture de tube d’échangeur (deux fois la section du tube : gaz amorcé ou subsonique, liquide à l’orifice, diphasique omega) et cas composites qui additionnent d’autres cas. L’objet protégé du schéma de procédé fournit la géométrie, la puissance, la courbe et les pressions ; un cas écrit dans un scénario est recalculé à chaque exécution par lots. Le *Rapport du réseau de torche* (*Flare Network Report*) rassemble les tableaux des dispositifs, des conduites, des équipements et du rayonnement de tous les scénarios.

###### Vérification d’un réseau existant

*Vérifier le réseau de torche existant (vérification)* dans le menu Outils indique si un réseau déjà construit supporte ses charges de décharge. La procédure est la suivante.

1.  Dessinez le réseau tel qu’il est construit: un *Dispositif de décharge* par soupape ou disque, les piquages, les collecteurs secondaires et les collecteurs principaux comme blocs *Conduite* avec leur longueur réelle et leur diamètre intérieur, le ballon de torche, le pot de garde hydraulique et le bout de torche si le système en a, et un *Puits* avec une spécification de pression (l’atmosphère) à l’extrémité.

2.  Sur chaque dispositif de décharge, sélectionnez le flux de matière associé (le fluide qu’il décharge), saisissez la pression de tarage et la surpression, choisissez le type de dispositif et sélectionnez l’*Orifice installé* qui figure sur sa plaque signalétique.

3.  Dans *Paramètres*, sélectionnez le solveur *Newton nodal* et le modèle d’écoulement *Gaz compressible*.

4.  Ouvrez *Vérifier le réseau de torche existant (vérification)*, cliquez sur *Scénarios de décharge* et ajoutez un scénario par éventualité (incendie de l’unité, perte d’alimentation électrique, sortie bloquée), avec le débit de chaque dispositif qui décharge dans ce scénario. Si les débits ne sont pas connus, *Cas de charge de décharge* les calcule à partir du flowsheet par les méthodes de l’API 521.

5.  Lisez l’onglet *Liste de contrôle des entrées*. Chaque ligne nomme un bloc, indique ce qui manque et où le saisir. Les lignes marquées *Corriger* bloquent la vérification, les lignes marquées *Revoir* méritent un coup d’œil, et les lignes marquées *Remarque* sont données à titre d’information. Cliquez sur *Contrôler les entrées* après chaque correction.

6.  Cliquez sur *Vérifier le réseau*.

La vérification exécute ensuite chaque scénario sur le réseau tel qu’il est construit. Si l’option *Exécuter aussi chaque dispositif seul à la capacité nominale de son orifice* est cochée, elle ajoute une exécution par dispositif à la capacité de son orifice installé, parce que l’API 520 Partie II (Section 5.3)  vérifie le collecteur secondaire et le piquage d’un dispositif à sa capacité nominale. Les tailles de conduites et les orifices sont les mêmes après l’exécution qu’avant, et le diagramme est laissé résolu sous le pire des scénarios de la liste.

Les résultats sont répartis en cinq onglets. *Constats* énumère ce qui n’est pas conforme sous forme de phrases: le dispositif ou la conduite, le scénario, la valeur comparée à sa limite, et, pour un dispositif au-dessus de sa contre-pression admissible, la conduite ayant la plus grande perte de charge sur son trajet vers la torche, qui est le premier candidat pour une taille supérieure. *Dispositifs de décharge* donne deux verdicts par dispositif. Le verdict de capacité compare la section d’orifice que la plus grande charge demande à la contre-pression de ce scénario (API 520 Partie I) avec la section installée, en pourcentage: au-dessus de 100 %, l’orifice installé est trop petit pour la charge. Le verdict de contre-pression compare la contre-pression accumulée d’une soupape conventionnelle, ou la contre-pression totale des autres types, avec la contre-pression admissible. Si la contre-pression atteint la pression de décharge dans un scénario, le dispositif ne peut pas du tout décharger et la ligne le signale. *Conduites* donne le nombre de Mach le plus élevé de chaque conduite comparé à sa limite et indique si elle est en écoulement bloqué, avec le scénario déterminant. *Ballon, pot de garde et bout de torche* donne la vitesse de vapeur du ballon de torche, la perte de charge du pot de garde et le nombre de Mach de sortie du bout de torche comparés à leurs limites. *Rapport* contient les mêmes tableaux sous la forme d’un seul document, que *Copier le rapport* place dans le presse-papiers. *Détails du scénario* ouvre le Rapport du réseau de torche avec les tableaux de chaque scénario, y compris ceux du rayonnement.

Le réseau est conforme lorsque chaque dispositif, chaque conduite et chaque équipement respecte ses limites dans toutes les exécutions; la propriété *Flare Rating Pass* du bloc vaut alors 1. Si un scénario ne converge pas, la vérification l’indique dans les constats et les valeurs de ce scénario doivent être lues à titre indicatif.

###### Conception

*Dimensionner le réseau de torche* est la commande de conception: elle modifie les tailles de conduites, ce n’est donc pas celle à utiliser sur un réseau que l’on ne fait que vérifier. Elle agrandit les conduites marquées pour le dimensionnement en suivant les diamètres nominaux ASME B36.10  (paroi standard ou extra-forte), en exécutant chaque scénario à chaque passe, plus un scénario par dispositif seul à la capacité nominale de son orifice installé, puisque l’API 520 Partie II (Section 5.3)  dimensionne les collecteurs secondaires et les piquages d’un dispositif sur sa capacité nominale et les collecteurs principaux sur les capacités requises, jusqu’à ce qu’aucune conduite ne dépasse sa limite de Mach ni ne se bloque et que chaque dispositif respecte sa contre-pression admissible: une violation de Mach fait passer l’alésage à $\sqrt{\mathrm{Ma}/\mathrm{Ma}_{\max}}$ fois sa valeur, et une violation de contre-pression agrandit la conduite à la plus grande perte de charge sur le trajet du dispositif vers la torche. Les dispositifs en mode Dimensionnement reçoivent l’orifice API 526 que leur scénario déterminant demande. Les constats sur le ballon, le pot de garde et le bout de torche restent dans le rapport pour l’ingénieur.

###### Outil de dimensionnement de la cheminée de torche

*Dimensionner la cheminée de torche* (*Size Flare Stack*) dans le menu Outils prend le bout de torche sélectionné (son gaz issu de la dernière résolution) ou des données saisies, et suit les Sections 4.4.2 et 5.4.3 de l’API RP 521  : le diamètre du bout pour un nombre de Mach de calcul (5.4.3.1.1, équation 24 ; 0.2 pour les débits normaux, 0.5 pour une courte pointe), la perte de charge du bout, le dégagement de chaleur et la longueur de flamme (Figure 9), la flamme inclinée par le vent (Figure 10), la hauteur de cheminée qui maintient une limite de rayonnement en une cible (équation 20 avec la transmissivité C-2, rayonnement solaire ajouté), et les profils radiaux sous le vent et au vent de la cheminée de la chaleur rayonnée, de la température d’équilibre d’une surface exposée (le bilan thermique de 4.4.2.3.2, rayonnement absorbé contre convection et re-rayonnement), du temps d’exposition jusqu’au seuil de douleur (Tableau 7) et du bruit (5.4.4.3). Il fait aussi remonter le gaz dans le tube de montée, isotherme ou adiabatique avec frottement, raccords et gravité, et indique les profils de pression, de température, de vitesse et de Mach ainsi que la pression à la base que la cheminée impose au collecteur. Le bout et la cheminée dimensionnés peuvent être écrits dans le bloc.

###### Outil de dimensionnement du ballon de détente

*Dimensionner le ballon de séparation* (*Size Knockout Drum*) suit 5.4.2.1 : la vitesse de décantation de la gouttelette de calcul à partir du coefficient de traînée (Figure 20, équations 30 et 32), un ballon vertical par la section de vapeur et la rétention de liquide (équations 46 à 49), et le ballon horizontal par le tableau d’essais de la norme (Tableaux 13 et 14) : pour chaque diamètre, les segments de liquide de rejet et de rétention, l’espace de vapeur restant, le temps de décantation à travers lui, la vitesse de la vapeur pour une ou deux passes et la longueur cylindrique minimale ; la plus petite enveloppe est retenue et tout essai réalisable peut être écrit dans le bloc.

###### La torche dans la fenêtre 3D

*Torche en 3D* (*Flare in 3D*), ouverte depuis la boîte de dialogue Dimensionnement de la cheminée de torche (*Flare Stack Sizing*) et depuis le Rapport du réseau de torche, dessine la cheminée d’un bout de torche à sa taille réelle dans la fenêtre 3D de DWSIM, avec la flamme le long de son axe de la Figure 10, et le champ de rayonnement de l’approche simple de l’API RP 521  sur l’installation. La cheminée se dresse à la position du nœud d’entrée du bout dans le repère du modèle 3D de l’installation, et l’utilisateur peut la faire glisser dans la fenêtre vers un nouvel emplacement, que le nœud conserve. Le centre de la flamme se trouve à mi-longueur de l’axe de la flamme (C.2.5), et en tout point le rayonnement est $K = \tau F Q / (4 \pi D^2)$, avec $D$ mesuré depuis le centre de la flamme et $\tau$ issu de l’équation C-2. Les courbes au sol aux niveaux du Tableau 8 (1.58, 4.73, 6.31, 9.46 et 15.77 kW/m$^2$, ou ceux de l’utilisateur) proviennent d’une grille par marching squares, au niveau du sol ou à une élévation choisie, et les isothermes d’une surface exposée proviennent du même bilan thermique que l’outil de dimensionnement. Avec toutes les directions de vent, le pire vent incline le centre de la flamme vers chaque point, de sorte que le champ ne dépend que de la distance $\rho$ à l’axe de la cheminée, avec une distance horizontale $|\rho - \Sigma\Delta x/2|$ au centre de la flamme, et ses courbes sont l’enveloppe à partir de laquelle une zone stérile est dessinée. Une coupe verticale de la cheminée dans le sens du vent montre le champ aux plates-formes et la cheminée elle-même. Les équipements du modèle 3D de l’installation et les bâtiments du site 3D sont vérifiés au point de leur emprise le plus proche du centre de la flamme par rapport à une limite pour un bâtiment (1.58 kW/m$^2$, exposition continue) et une pour un équipement (9.46 kW/m$^2$, action d’urgence rapide), et les rapports gagnent la portée de chaque niveau sous le vent, au vent et avec toutes les directions de vent, ainsi que ce tableau d’exposition. Les niveaux peuvent être comparés avec la flamme seule, comme le sont la hauteur de cheminée et le rayonnement à la cible, ou avec la flamme et le soleil. Le long des axes sous le vent et au vent, le champ reproduit les profils radiaux de l’outil de dimensionnement, et les courbes d’une flamme sans vent sont des cercles du rayon analytique. La méthode garde les limites de l’approche simple : une source ponctuelle au centre de la flamme, un sol plat et aucun écran formé par les équipements ou les bâtiments.

###### Validation par rapport aux exemples résolus de l’API

Les calculs du réseau de décharge ont été vérifiés par rapport aux exemples résolus de l’API RP 520 Partie I  et de l’API RP 521 , exécutés avec le même code que celui des blocs. Le tableau [6](#tab:pn_flare_valid) liste les cas, la section de la norme dont chacun provient, la valeur que donne la norme et la valeur que DWSIM renvoie.



<a id="tab:pn_flare_valid"></a>



| **Cas** | **Référence** | **Norme** | **DWSIM** |
|:---|:---|:---|:---|
| Section de décharge de gaz, écoulement critique (24 260 kg/h, $M$ = 65, 348 K, 670 kPa, $Z$ = 0.84, $k$ = 1.09) | API 520 Pt I, 3.6.2.2 | 3179 mm$^2$ | 3185 mm$^2$ |
| Section de décharge de gaz, écoulement subcritique (contre-pression 532 kPa) | API 520 Pt I, 3.6.3.2 | 3610 mm$^2$ | 3644 mm$^2$ |
| Pression d’écoulement critique du même cas | API 520 Pt I, Tableau 7 | 395 kPa | 393 kPa |
| Section de décharge de liquide (6814 L/min, $G$ = 0.90, $K_d$ = 0.65, $K_w$ = 0.97) | API 520 Pt I, 3.8.2 | 3066 mm$^2$ | 3067 mm$^2$ |
| Idem, avec la correction de viscosité $K_v$ = 0.964 | API 520 Pt I, 3.8.2.5 | 3180 mm$^2$ | 3188 mm$^2$ |
| $K_b$ du soufflet d’équilibrage, 10 % de surpression, 40 % du tarage | API 520 Pt I, Fig. 30 | 0.85 | 0.85 |
| $K_w$ du soufflet d’équilibrage (liquide), 50 % du tarage | API 520 Pt I, Fig. 31 | 0.67 | 0.67 |
| Longueur de flamme à $Q$ = 6.3 $\times$ 10$^8$ W | API 521, Fig. 9 | 52 m | 52.4 m |
| Distorsion de la flamme, $U_\infty/U_j$ = 0.156 ($\Sigma\Delta x$, $\Sigma\Delta y$) | API 521, C.2.4, Fig. 10 | 44.2 m, 18.2 m | 44.3 m, 18.1 m |
| Distorsion de la flamme, $U_\infty/U_j$ = 0.062 | API 521, C.2.4, Fig. 10 | 37.4 m, 27.6 m | 37.5 m, 27.5 m |
| Hauteur de cheminée pour 6.3 kW/m$^2$ à 45.7 m, Mach du bout 0.2 | API 521, C.2.5 | 33.7 m | 33.7 m |
| Hauteur de cheminée pour 6.3 kW/m$^2$ à 45.7 m, Mach du bout 0.5 | API 521, C.2.5 | 27 m | 27.0 m |
| Distance au centre de la flamme pour 9.5 kW/m$^2$ ($Q$ = 6.3 $\times$ 10$^6$ kW, $F$ = 0.3) | API 521, C.3.4 | 126 m | 125.8 m |
| Transmissivité, 50 % d’humidité, 30.5 m | API 521, éq. C-2 | 0.825 | 0.825 |
| Diamètre du bout pour Mach 0.2 et 0.5 (45 455 kg/h, $M$ = 46.1, 422 K) | API 521, C.2.2 | 0.46 m, 0.29 m | 0.457 m, 0.289 m |
| Vitesse de décantation du ballon de détente (300 $\mu$m, 496.6 / 2.9 kg/m$^3$, 0.01 cP) | API 521, 5.4.2.1 | 0.71 m/s | 0.69 m/s |
| Essai de ballon horizontal, $D$ = 2.44 m : section de vapeur, vitesse de vapeur, longueur minimale | API 521, Tableau 14 | 1.89 m$^2$, 3.9 m/s, 5.6 m | 1.89 m$^2$, 3.88 m/s, 5.83 m |
| Diamètre du ballon vertical pour le même cas | API 521, éq. 49 | 3.6 m | 3.68 m |
| Bruit de la torche à 30 m (14.6 kg/s, $c$ = 353 m/s, PR = 3) | API 521, 5.4.4.3 | 114 dB | 113.6 dB |

Tableau 6: Calculs du réseau de torche par rapport aux exemples résolus de l’API RP 520 / 521



La section de gaz subcritique et la vitesse de décantation diffèrent de la norme par la lecture d’un abaque : la norme lit $F_2$ = 0.86 sur la Figure 34 et le coefficient de traînée $C$ = 1.3 sur la Figure 20, alors que DWSIM évalue l’expression de $F_2$ et la courbe standard de traînée d’une sphère. Les autres différences proviennent des arrondis dans les calculs de la norme. Les charges de décharge suivent la Section 3 de l’API 521 : feu sur un récipient mouillé par les équations 3 et 4 avec les facteurs d’environnement du Tableau 5 (3.15.2.1), feu sur un récipient rempli de gaz par l’équation 8 (3.15.2.1.2), chaleur latente minimale de 50 Btu/lb près du point critique (3.15.3.1), rupture de tube comme deux orifices (3.18.3) et défaillance d’alimentation électrique comme la somme des charges concernées (3.17). La tuyauterie de décharge suit la Section 5.4.1.3 : écoulement isotherme par défaut (5.4.1.3.2), pression critique à la sortie d’une conduite (équations 25 et 26), résistances des raccords du Tableau 11 saisies sous la forme $K_f$, limite de contre-pression accumulée d’environ 10 % du tarage pour les soupapes conventionnelles et de 30 à 50 % pour les soupapes équilibrées (5.4.1.3.1), et vitesse en bout de torche allant jusqu’à Mach 0.5 pour les débits de pointe (5.4.3.1.1). La hauteur du joint hydraulique suit l’équation 51 (5.4.2.2) et le contrôle du ballon suit la procédure de la vitesse de décantation de 5.4.2.1.

##### Réseaux d’eau incendie {#sec:pn_fire}

Un réseau d’eau incendie est un réseau d’eau incompressible dont les sorties sont des sorties d’incendie : poteaux d’incendie, dévidoirs, moniteurs, buses d’arrosage, sprinklers et chambres à mousse. Le réseau est vérifié par rapport à un *profil d’exigences*, qui est la réglementation incendie d’un État ou de la NFPA, dans l’édition que l’utilisateur choisit pour chaque zone protégée de l’installation (une *zone*). Une installation construite par étapes peut avoir une zone par étape, chacune avec le profil de l’année de son approbation. Les outils de protection incendie (Protection incendie, *Fire Protection*) se trouvent dans le menu Outils du concepteur, dans les deux interfaces, et les mêmes calculs sont disponibles par l’API d’automatisation.

###### Sortie d’incendie

Une sortie d’incendie est une branche allant de son nœud vers l’atmosphère. En tant qu’*émetteur*, son débit suit la pression à sa vanne, $p_v$ :


<a id="eq:pn_fire_k"></a>

\[
q = K \sqrt{p_v}\tag{75}
\]


avec $K$ en L min$^{-1}$ bar$^{-1/2}$, l’unité qu’utilisent les catalogues, ou par un tuyau et un embout, où la perte de Hazen-Williams du tuyau et la montée jusqu’à la buse sont soustraites avant que l’embout ne débite $q = C_d A_t \sqrt{2 p_n / \rho}$ à la pression de buse $p_n$. Avec une *demande imposée*, la sortie tire son débit requis et le contrôle porte sur la pression que le réseau lui donne, ce qui est la façon dont les codes énoncent l’exigence (un débit à une pression minimale, lue à la vanne ou à la buse). Lorsque le dispositif propre à la sortie est connu, la vanne doit aussi avoir la pression dont ce dispositif a besoin pour laisser passer le débit requis, $(Q/K)^2$ pour un facteur K, de sorte qu’une buse sous-dimensionnée échoue au contrôle même lorsque le réseau respecte la pression minimale du code. Le proportionneur de mousse est une branche dont la perte croît avec le carré du débit d’eau à partir de son point nominal ; il indique le concentré qu’il dose (la concentration multipliée par le débit de solution) et si le débit d’eau se situe dans sa plage de fonctionnement. Une conduite d’eau prend la forme de Hazen-Williams de son profil : la forme SI $J = 10.67\,Q^{1.852}C^{-1.852}D^{-4.871}$ ou la forme des codes incendie brésiliens $J = 605\,Q^{1.85}C^{-1.85}D^{-4.87}\,10^4$ ($Q$ en L min$^{-1}$, $D$ en mm), les raccords étant donnés comme une longueur équivalente ou comme une somme de $K$ .

###### Profils d’exigences

Un profil est un fichier JSON en unités fixes (L min$^{-1}$, mca, m, mm) avec les types de systèmes de poteaux d’incendie (le débit, la pression et l’endroit où elle est lue, le tuyau et la buse), le nombre de sorties ouvertes simultanément, les limites (vitesses, pressions maximales, facteurs de pompe, plage de pression du parc de réservoirs) et les débits pour les risques protégés (refroidissement, mousse, lignes supplémentaires, arrosage sur les récipients de GPL), chaque valeur avec sa source et un indicateur lorsqu’elle doit encore être vérifiée par rapport au texte. La bibliothèque est livrée avec les instructions de São Paulo de 2011, 2019 et 2025 , les codes des autres États brésiliens (dont plusieurs adoptent ceux de São Paulo), la NBR 13714  et la NFPA ; un réseau conserve une copie des profils que ses zones utilisent, de sorte que le fichier porte ses propres exigences, et la copie peut être modifiée et enregistrée comme profil utilisateur. Lorsqu’un réseau a un profil de comparaison, la vérification est relancée par rapport à lui et le rapport liste les verdicts qui changent.

###### Scénarios d’incendie

Un scénario nomme les sorties ouvertes lors d’un incendie, les vannes de sectionnement ou les conduites hors service, les pompes indisponibles et si la réserve est à son niveau minimal ; il est imposé au réseau pour une résolution puis retiré ensuite. Une pompe de secours reste à l’arrêt dans un scénario, sauf si une pompe principale est hors service. Le générateur écrit, pour chaque zone, l’ensemble des poteaux d’incendie ou des dévidoirs que le profil ouvre simultanément et qui donne la plus faible marge par rapport à l’exigence (toutes les combinaisons jusqu’à dix candidats, une recherche gloutonne sur les pires sorties individuelles au-delà), la même recherche avec chaque vanne de sectionnement ou chaque pompe principale hors service (les sorties que la vanne isole sont omises), la réserve à son niveau minimal et un incendie sur chaque risque protégé.

###### Risques protégés

Un risque protégé est un réservoir, une sphère ou un récipient sous pression avec sa géométrie, sa classe de produit, sa position sur le plan de l’installation et les sorties qui le protègent. Un incendie sur celui-ci est transformé en demandes de sorties à partir du profil de la zone : chaque ligne est


<a id="eq:pn_fire_risk"></a>

\[
Q = r\,A\,f\,F\tag{76}
\]


avec le débit $r$ du profil, la surface $A$ (la robe du réservoir en feu, le toit ou la surface du joint pour la mousse, la surface d’une sphère), la fraction $f$ (la moitié de la robe d’un voisin, par exemple) et un facteur $F$ pour la méthode d’application ; les voisins sont les risques dont les robes se trouvent dans l’espacement du profil, et les lignes de mousse supplémentaires suivent le plus grand réservoir de la cuvette. Chaque ligne porte sa durée, de sorte que l’eau et le concentré du scénario sont leurs débits multipliés par leurs durées.

###### Vérification

Chaque scénario est résolu et vérifié par rapport à la limite la plus stricte des profils de ses zones : le débit et la pression de chaque sortie ouverte, la pression maximale à la buse, les vitesses dans les conduites et à l’aspiration des pompes, la plage de pression des poteaux d’incendie d’un parc de réservoirs et la pression statique du réseau au repos, les pompes sur leurs courbes (la pression à débit nul, la hauteur à 150 % du débit nominal par rapport à 65 % de la hauteur nominale, le NPSH au point de fonctionnement et à 150 % du débit nominal, le point nominal sur la courbe) , la pompe jockey, la réserve d’incendie (le tableau du profil, ou le plus grand débit multiplié par la durée des scénarios) et le concentré de mousse, deux fois le plus grand besoin lorsqu’il doit couvrir un remplissage. Le rapport de calcul (HTML ou Markdown, en portugais ou en anglais, en unités métriques ou américaines) contient les bases, le schéma, la dérivation de la demande de chaque risque, les tableaux hydrauliques de chaque scénario avec les marges, les courbes de pompe avec leurs points de fonctionnement, les contrôles avec leurs sources et le bloc de signature.

###### Évaluation d’un réseau existant

Un essai de débit de poteau d’incendie lit la pression statique à un manomètre, puis la pression résiduelle pendant qu’un ou plusieurs poteaux débitent à des débits mesurés. Le débit disponible à une pression résiduelle de référence suit la NFPA 291  :


<a id="eq:pn_fire_nfpa291"></a>

\[
Q_R = Q_F \left(\frac{h_R}{h_F}\right)^{0.54}\tag{77}
\]


avec les deux chutes comptées à partir de la pression statique. Les essais calibrent le réseau  : les conduites sont regroupées (par âge, matériau ou zone) et un facteur sur le C de Hazen-Williams de chaque groupe est ajusté par Levenberg-Marquardt  sur le logarithme des facteurs, de sorte que la chute calculée entre la lecture statique et la lecture résiduelle corresponde à celle mesurée ; la chute élimine les erreurs d’altitude et de courbe de pompe que les deux lectures partagent. Un groupe dans lequel les essais ne font pas passer d’eau conserve son facteur de un. Un essai annuel de pompe donne le débit, les pressions d’aspiration et de refoulement et la vitesse à chaque point ; la hauteur nette ajoute la hauteur du manomètre et les hauteurs de vitesse, les points sont corrigés à la vitesse de la courbe par les lois d’affinité ($Q \propto N$, $H \propto N^2$), comparés à la courbe du fabricant (la NFPA 25 demande une investigation en dessous de 95 % de la courbe d’acceptation ) et ajustés par un polynôme du second degré que le solveur peut utiliser à la place de la courbe du fabricant. Lorsque le réseau échoue à ses contrôles, une étude de mise à niveau donne le plus petit diamètre nominal qui ramène chaque conduite sous sa limite de vitesse et deux solutions pour les sorties en dessous de leur pression : le rapport de vitesse des pompes incendie qui satisfait chaque scénario (par bissection, avec les nouveaux points de fonctionnement) ou des conduites plus grandes, d’un diamètre à la fois sur la conduite ayant la plus grande perte par frottement en amont de la sortie la plus défavorable.

###### Importation et exportation

Les fichiers d’entrée EPANET  entrent dans le réseau avec leurs jonctions, réservoirs, bâches, conduites (clapets anti-retour et conduites fermées compris), pompes avec leurs courbes de hauteur, vannes, demandes et émetteurs, et le réseau est réécrit sous forme de fichier EPANET avec les sorties ouvertes d’un scénario comme demandes ou émetteurs. Un tableau de tranchées issu d’un tableur (CSV ou XLSX, avec les tableaux des conduites, des nœuds, des sorties et des réservoirs) construit aussi le réseau. Le réseau d’un fichier EPANET se résout ici à moins de 3 mm près des pressions que donne EPANET à chaque jonction.

Un modèle AFT Fathom (le fichier `.fth` de Fathom 12 et suivants) est importé à partir de son scénario de base. Les conduites apportent leur longueur, leur diamètre intérieur, leur rugosité ou leur C de Hazen–Williams, les altitudes de leurs extrémités et leurs raccords (coudes et tés comme longueurs équivalentes NFPA 13 sur les conduites de Hazen–Williams, et comme valeurs K de Crane sur les autres), et le facteur de conception de frottement d’une conduite devient une longueur équivalente supplémentaire. Les branches, les tés et les coudes deviennent des nœuds, et le K d’un coude est attribué à la conduite qui y arrive. Les réservoirs et les pressions imposées deviennent des réservoirs, et les décharges d’arrosage et les sprinklers deviennent des sorties avec leur facteur K. Les pompes prennent les polynômes de hauteur, de rendement et de NPSHR de la configuration que le modèle utilise, les vannes leur K, les vannes de régulation leur mode et leur consigne, et les échangeurs de chaleur sont importés comme des vannes avec le Kv de leur courbe de perte de charge. Les autres scénarios, les pertes des tés et le transfert de chaleur des échangeurs restent exclus, et le rapport d’importation les liste. Sur l’exemple Hot Water System de Fathom, les vannes de régulation de débit maintiennent 220 gal/min, les trois pompes fonctionnent à 82 % à 85 % de leur débit de meilleur rendement, et elles absorbent ensemble 5.668 hp contre 5.671 hp pour l’exemple.

###### Dynamique

Dans une exécution dynamique (Section [Mode dynamique](#sec:pn_dynamic)), les pressostats agissent sur les pompes incendie : une pompe avec une pression de démarrage lance sa temporisation après que la pression à son refoulement est tombée sous le réglage, une pompe jockey s’arrête au-dessus de sa pression d’arrêt, et une pompe incendie sans pression d’arrêt continue de fonctionner une fois démarrée, comme la NFPA 20 le demande d’un contrôleur automatique. Le pressostat d’une pompe de secours se réinitialise lorsqu’une autre pompe ramène la pression avant la fin de sa temporisation. Après chaque pas, les réservoirs se vident de leur débit sortant sur leur surface, $\mathrm{d}L/\mathrm{d}t = -Q/A$, et les réservoirs de mousse du concentré dosé ; l’exécution enregistre les pressostats, les démarrages et les arrêts, la réserve à son niveau minimal et le concentré épuisé.

###### Géométrie de l’installation

Les dessins, le modèle 3D et la portée des tuyaux ont besoin du réseau sur l’installation : une position (est, nord et altitude, en m) sur chaque nœud et chaque sortie et un tracé sur chaque conduite, qui est la liste de ses coins entre les deux nœuds. Les positions proviennent d’un agencement CAO (DXF, ou DWG par CADCraft), où les sorties sont associées par l’étiquette de leur bloc et les nœuds par un texte placé près de la ligne, et la topologie place les nœuds qui n’ont pas d’étiquette. Elles proviennent aussi des isométriques de tuyauterie lus par les outils de CAO (*CAD Tools*), des colonnes X, Y et altitude d’un tableur de tranchées, des coordonnées et des sommets d’un fichier EPANET, ou approximativement du schéma du réseau, et chaque position enregistre son origine. Le plan de l’installation contient les contours des zones protégées, des bâtiments, des cuvettes et des obstacles. Le contrôle de géométrie compare chaque conduite à son tracé : si la longueur hydraulique est plus courte que le tracé, ou si la variation d’altitude diffère des altitudes de ses nœuds, le contrôle signale la conduite, et les longueurs et les variations d’altitude peuvent être reprises des tracés.

###### Portée des tuyaux

Le contrôle de la portée des tuyaux couvre chaque zone protégée avec une grille de points et demande si un poteau d’incendie ou un dévidoir atteint chaque point avec son tuyau plus le jet du profil . Les points situés dans le rayon d’une sortie sont ensuite vérifiés le long du chemin qu’un tuyau peut suivre : le tuyau suit le plus court chemin autour des bâtiments, des obstacles et des réservoirs, avec un dégagement aux coins, et le jet couvre le dernier tronçon droit en vue du point. Les cuvettes ne bloquent pas le tuyau. Le contrôle indique la fraction de chaque zone que les tuyaux atteignent et les zones qu’ils n’atteignent pas, avec la sortie la plus proche et la longueur de tuyau manquante, et la vérification fait échouer une zone dont la surface protégée n’est pas entièrement atteinte.

###### Dessins et modèles

L’onglet Documents de la fenêtre Protection incendie dessine le réseau dans CADCraft et SolidCraft, les programmes de l’extension d’outils de CAO, et chaque dessin est enregistré en DXF, DWG, PDF et PNG avec un cadre et un cartouche :

- Le P&ID simplifié est dessiné à partir du schéma du réseau. Chaque conduite devient une ligne entre ses deux nœuds avec son numéro de ligne, son diamètre nominal et sa flèche de débit, et le réservoir, les pompes avec leurs points de fonctionnement, les vannes, les proportionneurs et les sorties reçoivent leurs symboles. Le P&ID est plus facile à lire lorsque le schéma a d’abord été disposé de façon orthogonale.

- Le plan des poteaux d’incendie montre le plan de l’installation à une échelle adaptée à la feuille, le réseau par diamètre, les sorties, le cercle de portée de chaque poteau et les zones que les tuyaux n’atteignent pas, avec le tableau des sorties et le résumé de la portée.

- Les isométriques de lignes prennent chaque ligne (les conduites de même étiquette de ligne, ou un diamètre entre points de branchement) avec son tracé et ses cotes.

- Les fiches techniques couvrent les pompes incendie (point nominal, débit nul, point à 150 %, NPSH, entraînement et pressostats), les proportionneurs, les réservoirs et les sorties.

- La liste des lignes et le métré des matériaux donnent les conduites par diamètre et par matériau, les coudes à partir des coins du tracé, les tés et les réductions aux nœuds, les vannes, les poteaux d’incendie, les tuyaux et les buses, en XLSX et CSV.

- Le modèle 3D est construit dans SolidCraft (STEP, fichier de conception et images), avec les débits d’un scénario sur les lignes et un contrôle des collisions, et le modèle IFC4  porte les résultats hydrauliques de chaque élément dans un jeu de propriétés.

###### Jeu de documents

Le jeu de documents enregistre chaque dessin et chaque modèle dans un seul dossier et les numérote comme un seul jeu (la liste des dessins, le P&ID, le plan des poteaux d’incendie, les isométriques, les fiches techniques, les modèles 3D et IFC et le métré), et le nom de fichier de chaque document commence par son numéro. La liste des dessins est écrite en XLSX et CSV et conservée dans le fichier du réseau, de sorte que le rapport de calcul cite les dessins dans sa propre section. Les données du cartouche (projet, propriétaire, zone, révision, statut, noms de ceux qui ont préparé, vérifié et approuvé, préfixe des numéros de documents et langue) sont aussi conservées dans le fichier du réseau et figurent sur chaque feuille.

###### Coup de bélier

L’onglet Coup de bélier de la fenêtre Protection incendie exécute des régimes transitoires par la méthode des caractéristiques . Chaque conduite est découpée en tronçons qu’une onde de pression traverse en un pas de temps $\Delta t$, et le long des caractéristiques, la pression piézométrique $P = p + \rho g z$ et le débit $Q$ obéissent à


<a id="eq:pn_moc"></a>

\[
P_i = C_P - B\,Q_i, \qquad P_i = C_M + B\,Q_i, \qquad B = \frac{\rho a}{A}\tag{78}
\]


où $C_P$ et $C_M$ portent les valeurs des tronçons voisins au pas précédent et le frottement du tronçon. Le frottement est la perte propre de Hazen-Williams ou de Darcy-Weisbach de la conduite au débit de l’instant, de sorte que le régime permanent dont part le régime transitoire est conservé exactement. La célérité des ondes de chaque conduite est


<a id="eq:pn_wavespeed"></a>

\[
a = \sqrt{\frac{K/\rho}{1 + \dfrac{K}{E}\,\dfrac{D}{e}\,c_1}}\tag{79}
\]


avec le module de compressibilité $K$ de l’eau, le module $E$ et l’épaisseur $e$ de la paroi, et le facteur $c_1$ d’une conduite à paroi épaisse ancrée sur toute sa longueur, à son extrémité amont seulement ou avec des joints de dilatation . Le pas de temps fait entrer un nombre entier de tronçons dans chaque conduite, et chaque célérité est modifiée d’au plus 10 % pour les y faire entrer. Une conduite beaucoup plus courte que les autres se comporte comme une colonne d’eau rigide.

Les pompes, les vannes, les sorties, les proportionneurs et les dispositifs de protection sont des éléments localisés entre les extrémités des conduites. À chaque pas, les nœuds que les éléments joignent et les débits de ces éléments sont résolus ensemble par la méthode de Newton. Lorsque la pression en un tronçon ou en un nœud tombe à la pression de vapeur, une cavité de vapeur discrète se forme et s’effondre lorsque son volume revient à zéro (séparation de colonne). Une pompe suit sa propre courbe dans sa zone normale par les lois d’affinité. En dehors de la zone normale, elle suit les données publiées en quatre quadrants d’une pompe radiale sous la forme de Suter (vitesse spécifique 25, SI), et le décalage qui raccorde les deux courbes s’estompe en s’éloignant des bords de la zone. Après un déclenchement, la pompe ralentit sur son inertie, $I\,\mathrm{d}\omega/\mathrm{d}t = -T$ ; lorsque l’inertie n’est pas donnée, elle est estimée à partir de la puissance et de la vitesse par les corrélations de Thorley . Le clapet anti-retour de refoulement se ferme lorsque le débit s’inverse, immédiatement ou après un délai, et une pompe démarrée monte à sa vitesse nominale dans son temps de montée en vitesse. Un réservoir d’air contient un coussin de gaz qui suit une loi polytropique derrière un orifice avec des pertes différentes vers le réservoir et hors de celui-ci. Un robinet d’air laisse entrer de l’air par son orifice d’entrée lorsque la pression tombe en dessous de l’atmosphère, et la poche sort ensuite par l’orifice de sortie plus petit ; les débits d’air sont ceux d’un orifice subsonique ou amorcé. Une soupape de décharge s’ouvre au-dessus de son réglage dans son temps d’ouverture et décharge à l’atmosphère.

Un cas part d’un scénario d’incendie, avec les sorties ouvertes fonctionnant comme émetteurs et avec des sorties fermées ou des pompes arrêtées au départ lorsque le cas les ouvre ou les démarre. Générer les cas (*Generate Cases*) écrit, pour chaque zone, une défaillance d’alimentation électrique, le déclenchement de chaque pompe incendie en marche, les sorties ouvertes qui se ferment en 2 s et le départ de l’incendie (les sorties s’ouvrent pendant que les pompes incendie démarrent après leurs temporisations). Chaque exécution donne l’enveloppe de pression de chaque conduite, les historiques aux nœuds, les vitesses et les débits des pompes et les états des dispositifs, ainsi que les contrôles : la pression la plus élevée par rapport à la pression admissible de chaque conduite, les cavités de vapeur, les pressions inférieures à l’atmosphère et les pompes qui tournent à l’envers. Le rapport de calcul les présente dans sa propre section. Sur un réservoir, une conduite et une sortie qui se ferme, la surpression est celle de Joukowsky $\rho a \Delta V$ plus l’accumulation dans la ligne, et l’onde revient après $2L/a$. Sur un réseau bouclé, les hauteurs concordent avec TSNet  à 0.1 % près de l’amplitude.

##### Vue de l’unité et concepteur d’installation {#sec:pn_plant_designer}

Lorsque les nœuds ont des positions dans l’installation (voir la géométrie de l’installation à la section [Réseaux d’eau incendie](#sec:pn_fire)), la vue de l’unité (*Plant View*) montre le réseau sur l’installation dans une projection parallèle que l’utilisateur fait tourner autour de lui. Le concepteur d’installation (*Plant Designer*), dans la même fenêtre, permet à l’utilisateur de dessiner le réseau sur l’installation avec la souris, puis construit ou met à jour les blocs du réseau à partir du dessin. Les deux s’ouvrent depuis le menu Outils du concepteur de réseau, dans l’interface classique et dans l’interface multiplateforme.

###### Vue de l’unité

La vue tourne autour de son centre par un glissement avec le bouton droit, se déplace par un glissement avec le bouton du milieu (ou un glissement avec le bouton gauche qui commence sur un espace vide) et se zoome avec la molette autour du curseur. Les touches 1 à 4 la tournent vers les quatre vues isométriques, 5 vers le plan, 6 et 7 vers les élévations de face et de côté, et Q et E la tournent de 90°; la vue se déplace vers la nouvelle direction dans une courte animation. Les lignes les plus éloignées de l’observateur s’estompent vers l’arrière-plan, de sorte que la profondeur apparaît sans perspective. Les vannes, les vannes de régulation de pression, les duses et les proportionneurs de mousse sont dessinés dans le plan de leur conduite, comme les dessine un isométrique de tuyauterie, alors que les pompes et les compresseurs font face à l’observateur. Les conduites peuvent être colorées selon le débit, la vitesse ou la perte de charge par longueur de la dernière résolution, et les nœuds selon leur pression, en cinq bandes d’un seul dégradé de bleu avec une légende ; les résultats peuvent aussi provenir d’un scénario d’incendie, que la vue résout lorsque l’utilisateur le choisit. Une carte en haut à droite liste les raccourcis de la souris et du clavier de l’outil en cours, et F1 la masque. Une minicarte en bas à droite montre tout le réseau avec la partie à l’écran, et un clic dessus y déplace la vue. Un double-clic sur une conduite, un nœud ou une sortie ouvre son bloc dans le concepteur de réseau. La vue peut être enregistrée sous forme d’image, et le rapport de calcul d’un réseau d’eau incendie contient une vue isométrique avec les étiquettes et les diamètres des conduites à côté du schéma du réseau.

###### Dessin sur la grille de cubes

Le concepteur dessine sur une grille de cubes dont l’utilisateur règle les arêtes horizontales et verticales, et sur un niveau de travail, qui est un plan horizontal à un nombre entier d’arêtes verticales. Avec l’outil conduite, le premier clic prend un point : un point existant du dessin, un point sur une conduite (à un nombre entier d’arêtes de son début, ce qui crée un té à cet endroit) ou un point de la grille du niveau de travail. Lorsque la souris bouge, le tronçon suivant suit l’axe vers lequel pointe la souris, est-ouest, nord-sud ou vertical, et sa longueur s’aligne sur des arêtes entières de cube. Chaque clic fixe un coin et le tracé continue à partir de lui. Les touches H et V maintiennent le tronçon horizontal ou vertical, X, Y et Z le maintiennent sur un axe, et Page précédente et Page suivante déplacent le niveau de travail ; le niveau de travail suit aussi la hauteur du tracé, de sorte que le point suivant après une montée reste au sommet de celle-ci. Un nombre saisi pendant un tracé, suivi de Entrée, donne au tronçon cette longueur exacte en mètres. Si le tronçon rencontre un point existant sur son axe, ou croise une conduite, il s’arrête là et rejoint le réseau, et le tracé est terminé ; Échap, un clic droit ou un double-clic terminent aussi le tracé.

Avec l’outil de sélection, un clic sélectionne un tronçon de conduite, un point ou un élément, et le glissement d’un point le déplace le long d’un axe pendant que ses tronçons le suivent. La touche Suppr supprime la sélection, et chaque modification peut être annulée et rétablie avec Ctrl+Z et Ctrl+Y. L’outil de placement met les blocs du réseau dans le dessin : poteaux d’incendie, dévidoirs, moniteurs, buses d’arrosage, sprinklers, chambres à mousse, réservoirs, sources et puits se posent sur un point, et les pompes, les vannes, les vannes de régulation de pression, les proportionneurs de mousse, les duses et les compresseurs vont à l’intérieur de la conduite sous la souris, dans le sens où la conduite a été dessinée. Une copie à moitié transparente du bloc montre où le clic le placerait.

###### Plume et propriétés

Les conduites sont dessinées avec une plume : le type de conduite (conduite d’eau ou conduite multiphasique), le diamètre, choisi parmi les diamètres de paroi standard de l’ASME B36.10M de DN 15 à DN 600 ou donné comme diamètre intérieur, le matériau, l’étiquette de ligne et le coefficient de Hazen-Williams. Un panneau à gauche de la fenêtre montre la plume lorsque rien n’est sélectionné, et sinon les propriétés de la sélection : la plume, la longueur, la direction et l’étiquette d’un tronçon de conduite, le type, l’étiquette, la longueur et le sens d’écoulement d’un bloc en ligne, le type et l’étiquette d’un élément, et la position d’un point. Lorsque l’utilisateur change la longueur d’un tronçon qui ne fait pas partie d’une boucle, tout ce qui se trouve au-delà du tronçon se déplace avec son extrémité, de sorte que les coins suivants restent d’équerre.

###### Mise à jour du réseau

Mettre à jour le diagramme 2D (*Update 2D Diagram*) transforme le dessin en blocs. Un nœud est placé à chaque extrémité, branche, élément et bloc en ligne, et en chaque point où la plume change ; une conduite est placée sur chaque suite de tronçons entre deux nœuds, avec ses coins comme tracé. La conversion est incrémentale, parce que chaque élément du dessin garde le nom du bloc qu’il est devenu. Les blocs des nouveaux éléments sont créés ; les blocs déjà présents reçoivent leur géométrie, leur diamètre, leur matériau, leur étiquette de ligne et leur position dans l’installation, et gardent tout le reste de ce que l’utilisateur y a saisi ; les connexions qui ont changé sont recâblées ; et les blocs des éléments supprimés du dessin sont retirés après que l’utilisateur a confirmé la liste. Une nouvelle conduite d’eau prend sa longueur et sa variation d’altitude de son tracé et compte chaque coin comme un coude à 90°, avec $K = 30 f_T$ de Crane TP-410 , ajouté à la résistance de ses raccords. Une conduite que le dessin n’a pas déplacée garde sa longueur hydraulique, sa variation d’altitude et ses coudes, de sorte qu’un réseau placé sur un agencement CAO, dont les longueurs hydrauliques peuvent différer des tracés, peut être étendu dans le concepteur sans modifier les conduites qu’il avait déjà. Une nouvelle conduite part du réservoir ou de la source le plus proche, de sorte que son débit sort positif. Les nouveaux blocs vont sur le schéma dans la disposition orthogonale lorsque le schéma est vide, ou comme un plan oblique du dessin. Lire le réseau (*Read Network*) fait l’inverse : il reconstruit le dessin à partir des positions dans l’installation et des tracés du réseau après des modifications du schéma, en une seule étape qui peut être annulée.

Un tracé multiphasique devient une conduite de réseau dont le profil hydraulique a un tronçon droit par segment, avec la longueur et la variation d’altitude du segment et les diamètres de la plume ; les coins vont dans les coudes du bloc, que le modèle de gaz compressible ajoute à la résistance de ses raccords. Le profil conserve aussi l’azimut de chaque segment et le point où le tracé commence, de sorte que Dessiner en 2.5D (*Draw in 2.5D*) dans l’éditeur de profil de la conduite et le modèle 3D la dessinent là où le réseau la place. Lorsque l’utilisateur ne change que la plume d’un tel tracé, le profil conserve les sections et les incréments que l’utilisateur a modifiés, et le concepteur ne le réécrit que lorsque le tracé ou le diamètre change. Après lecture de l’exemple de réseau d’eau incendie et reconversion, le réseau conserve chaque bloc, chaque connexion, chaque longueur, chaque variation d’altitude, chaque diamètre et chaque raccord, et il se résout aux mêmes débits. La FluentAPI expose les mêmes opérations (`SetPlantPen`, `DrawPlantRun`, `PlacePlantBlock`, `UpdateFromPlantDrawing`, `ReadPlantDrawing` et `RenderPlantView`), et l’exemple `Pipe Network - Plant Designer` a été dessiné avec elles.

###### Importation d’un isométrique

Importer un isométrique (*Import Isometric*) dessine un isométrique de tuyauterie dans le concepteur. Le fichier est soit une lecture que CAD Tools \> Import Isometric a enregistrée en JSON, soit un PDF ou une image que l’assistant IA lit par l’extension d’outils de CAO, tronçon par tronçon, avec la direction, la longueur et la montée de chaque tronçon et les raccords qui s’y trouvent. La ligne commence au point sélectionné lorsqu’un point est sélectionné, sinon aux coordonnées écrites sur la feuille, sinon à côté du dessin sur le niveau de travail, et elle rejoint le dessin là où elle commence ou finit sur un point ou une conduite. Lorsque la feuille écrit les deux extrémités, le concepteur avertit si les tronçons se terminent à plus de 0.1 m des coordonnées de l’extrémité. Les nouvelles conduites prennent le diamètre nominal de la feuille (avec le diamètre extérieur et la paroi lorsqu’elle les écrit), le matériau avec une rugosité absolue typique et son coefficient de Hazen-Williams de la NFPA 13 pour les systèmes humides, et le numéro de ligne comme étiquette de ligne. Les vannes à opercule, à soupape, à boisseau sphérique, papillon, à boisseau et les clapets anti-retour à battant et les tés (écoulement dans le passage) vont dans le coefficient de raccords du tronçon où ils se trouvent, comme $K = n f_T$ avec les valeurs de Crane TP-410 , et une conduite formée de plusieurs tronçons additionne leurs coefficients en plus des coudes de ses coins. Un coude à l’extrémité du dernier tronçon est compté de la même manière, alors que les coudes aux coins sont laissés à la conversion. Les vannes de régulation deviennent des vannes en ligne au milieu de leur tronçon, dans le sens de l’écoulement. L’importation est une seule étape qui peut être annulée, et le rapport liste les éléments qu’elle n’a pas comptés (crépines, orifices) afin que l’utilisateur puisse saisir leurs coefficients. Lorsqu’une ligne s’étend sur plusieurs feuilles, l’utilisateur choisit toutes les feuilles ensemble, ou un PDF avec une page par feuille, et le concepteur les joint en une seule ligne. Les feuilles sont prises dans l’ordre des numéros de feuille que leurs cartouches écrivent, ou dans l’ordre donné lorsque les feuilles ne les écrivent pas, et leurs tronçons se suivent. Le concepteur avertit lorsque les feuilles portent des numéros de ligne ou des diamètres différents, lorsqu’une feuille ne commence pas là où la précédente se termine (lorsque les deux écrivent leurs coordonnées), et lorsqu’une feuille de la ligne manque. La FluentAPI fait de même avec `ImportPlantIsometric`.

##### Paramètres du modèle {#sec:pn_parameters}

###### Paramètres du solveur







| **Paramètre**               | **Symbole**  | **Unité** | **Par défaut** |
|:----------------------------|:-------------|:----------|:---------------|
| Méthode du solveur          | —            | —         | Newton nodal   |
| Nombre maximal d’itérations | $N_{\max}$ | —         | 1000           |
| Tolérance de convergence    | $\epsilon$ | —         | $10^{-4}$    |
| Extrapolation de Richardson | —            | —         | Désactivée     |



###### Paramètres d’un segment de conduite







| **Paramètre** | **Symbole** | **Unité** | **Description** |
|:---|:---|:---|:---|
| Diamètre intérieur | $D$ | m | Alésage de la conduite |
| Longueur | $L$ | m | Longueur du segment |
| Rugosité de la paroi | $\varepsilon$ | m | Rugosité absolue |
| Angle d’inclinaison | $\theta$ | $^\circ$ | Angle par rapport à l’horizontale |
| Température ambiante | $T_{\mathrm{amb}}$ | K | Température environnante |
| CTC global | $U_o$ | W m$^{-2}$ K$^{-1}$ | Rapporté au diamètre extérieur |
| Incréments par section | — | — | Cellules dans lesquelles le segment est parcouru |
| Modèle de perte de charge | — | — | BB / LM / PA |
| Correction de Joule-Thomson | — | — | Activée / Désactivée |
| Correction d’émulsion | — | — | Activée / Désactivée |
| Itérations max. du segment | — | — | Limite de convergence par conduite |



###### Abréviations : {#abréviations}

BB = Beggs & Brill ; LM = Lockhart & Martinelli ; PA = Petalas & Aziz ; CTC = coefficient de transfert thermique.

##### Résultats indiqués {#sec:pn_results}

Pour chaque objet du réseau, le solveur indique :







| **Grandeur**                  | **Symbole**  | **Unité**          |
|:------------------------------|:-------------|:-------------------|
| Débit massique                | $\dot{m}$  | kg s$^{-1}$      |
| Débit molaire                 | $\dot{n}$  | mol s$^{-1}$     |
| Débit volumique               | $\dot{V}$  | m$^3$ s$^{-1}$ |
| Pression (ent./sort./moy.)    | $P$        | Pa                 |
| Température (ent./sort./moy.) | $T$        | K                  |
| Perte de charge               | $\Delta P$ | Pa                 |
| Variation de température      | $\Delta T$ | K                  |



Pour chaque nœud, le solveur fournit aussi les résidus adimensionnels des bilans de matière, de pression et d’énergie ($r_m$, $r_P$, $r_E$) comme indicateurs de convergence. Une solution convergée du réseau a ses trois résidus inférieurs à la tolérance spécifiée $\epsilon$.

##### Rapport du réseau de conduites {#sec:pn_report}

L’élément *Rapport du réseau de conduites...* (*Pipe Network Report...*) en haut du menu Outils (*Tools*) du concepteur ouvre la fenêtre de rapports du schéma de procédé sur un rapport nommé *Réseau de conduites* (*Pipe Network*) suivi de l’étiquette du bloc. Si ce rapport n’existe pas encore, DWSIM le crée avec les six sections du réseau de conduites, et s’il existe, la fenêtre le sélectionne, de sorte que les modifications qui y ont été apportées sont conservées. Le rapport fonctionne comme les autres rapports du schéma de procédé : la fenêtre affiche un aperçu des pages, et *Exporter...* (*Export...*) l’écrit en PDF, Word (DOCX), Excel (XLSX), HTML, CSV ou texte. Dans le fichier Excel, chaque tableau et chaque graphique reçoit sa propre feuille, de sorte que les données du réseau peuvent aller directement dans un tableur. Les six sections figurent aussi dans la liste *Ajouter...* (*Add...*) de chaque rapport du schéma de procédé, afin qu’un rapport de simulation puisse montrer les réseaux de conduites à côté du reste de l’installation. Lorsque le schéma de procédé contient plus d’un réseau, l’option *Réseau de conduites* (*Pipe network*) de chaque section choisit l’un d’eux ou tous. Le rapport nécessite un abonnement Premium ou Premium+ actif.

- **Résumé du réseau de conduites** (*Pipe Network Summary*) : le solveur, le modèle d’écoulement, l’état de la dernière solution, les résidus des bilans de matière, de pression et d’énergie, le nombre de blocs de chaque type, et un tableau des débits qui traversent la frontière du réseau. Ce tableau regroupe les sources, les puits et les autres blocs de frontière par type et se termine par le total qui entre dans le réseau et le total qui en sort.

- **Diagramme du réseau de conduites** (*Pipe Network Diagram*) : l’image du diagramme, ajustée à la page. Si l’image devient plus grande lorsqu’elle est tournée de 90 degrés vers la gauche, la section la tourne, et l’option *Tourner de 90 degrés vers la gauche* (*Turn 90 degrees to the left*) permet de forcer ou d’empêcher la rotation. L’option *Légende* (*Caption*) écrit un texte sous l’image.

- **Blocs du réseau de conduites** (*Pipe Network Blocks*) : un tableau pour chaque type de bloc (sources, segments de conduite, pompes, vannes, dispositifs de décharge, etc.), avec les blocs en colonnes et leurs propriétés en lignes. L’onglet *Objets* (*Objects*) choisit les blocs, et l’onglet *Propriétés* (*Properties*) liste les propriétés regroupées par type, de sorte que chaque type a ses propres lignes. Si un type n’a aucune propriété cochée, son tableau affiche les propriétés par défaut, et l’option *Toutes les propriétés de chaque bloc* (*Every property of each block*) les affiche toutes.

- **Connexions du réseau de conduites** (*Pipe Network Connections*) : une ligne pour chaque connexion entre un bloc et un nœud, avec le débit massique, molaire et volumique, la pression, la température, la fraction massique de vapeur et la masse volumique du courant à l’endroit où la connexion rejoint son nœud.

- **Profils du réseau de conduites** (*Pipe Network Profiles*) : un graphique pour chaque segment de conduite et chaque variable, le long du segment. Les variables sont les mêmes que dans les tracés de profils du concepteur, y compris l’élévation.

- **Profils de chemins du réseau de conduites** (*Pipe Network Path Profiles*) : des profils continus le long de chemins constitués de plusieurs segments de conduite, avec une courbe pour chaque chemin sur le même graphique, comme dans les tracés de profils multi-branches des simulateurs de puits et de conduites. La distance sur l’axe horizontal va du début du premier segment à la fin du dernier.

Parce qu’un réseau peut comporter des centaines de segments de conduite, le rapport de simulation par défaut du schéma de procédé n’inclut pas les deux sections de profils. Elles sont incluses dans le rapport que le concepteur ouvre, et elles le sont aussi lorsque vous les ajoutez à un rapport avec *Ajouter...*.

###### Chemins : {#chemins}

Il existe deux façons d’indiquer les chemins de la section *Profils de chemins du réseau de conduites*. Lorsque l’option *Chemins* (*Paths*) est vide, la section prend les segments de conduite cochés dans l’onglet *Objets*, ou tous les segments si aucun n’est coché, et les enchaîne dans le sens de l’écoulement. Elle suit l’écoulement depuis chaque segment à travers les nœuds et à travers les blocs qui ne sont pas des conduites, comme les pompes, compresseurs, vannes et duses, jusqu’à atteindre le segment coché suivant, de sorte que les segments d’un chemin n’ont pas besoin de se toucher. Un segment qui n’a pas de segment coché en amont commence un chemin. L’option *Chemins* peut aussi énumérer les chemins à la main : les étiquettes des segments sont données dans l’ordre de l’écoulement, séparées par des virgules, et un point-virgule sépare un chemin du suivant, comme dans `FL-W1, SUCTION, EXPORT; FL-W2, SUCTION, EXPORT`. Si une étiquette n’existe pas dans le réseau, ou si un segment n’a pas encore de résultats, le rapport l’omet et écrit un avertissement. La section commence par un tableau des chemins, avec leurs segments et leur longueur totale, puis trace un graphique pour chaque variable cochée. L’option *Tableau des points sous chaque graphique* (*Table of the points under each chart*) ajoute les valeurs de chaque courbe sous son graphique, et *Taille du graphique* (*Chart size*) définit la taille des graphiques sur la page.

##### Hypothèses et limites

1.  **Régime permanent ou quasi permanent**: le modèle ne résout pas les comportements transitoires tels que le pompage, le coup de bélier ou l’amorçage d’un bouchon. Tous les débits et toutes les pressions représentent des conditions moyennées dans le temps en régime permanent. Dans une simulation dynamique, le réseau est quand même résolu en régime permanent à chaque pas, avec les conditions aux limites de cet instant ([Mode dynamique](#sec:pn_dynamic)); ce qui change avec le temps, ce sont les limites et les positions des actionneurs, et non l’état du fluide dans la conduite.

2.  **Écoulement unidimensionnel**: chaque segment de conduite est traité comme un élément à écoulement piston 1-D. Les gradients radiaux de température et de concentration dans la section de la conduite sont négligés.

3.  **Mélange homogène dans les conduites**: tant qu’aucune corrélation diphasique rigoureuse n’est sélectionnée, les deux phases sont traitées comme un mélange homogène pour le calcul des propriétés. Le glissement entre les phases est pris en compte par les corrélations de rétention de liquide des méthodes de Beggs–Brill et de Lockhart–Martinelli.

4.  **Pas de condensation ni de vaporisation le long des conduites par défaut**: le changement de phase dans une conduite n’est pris en compte que si l’option de flash d’équilibre par segment est activée. Sinon, la composition globale du courant qui entre dans chaque segment est supposée constante.

5.  **Mélange instantané aux nœuds**: si des courants se mélangent à un nœud de jonction, on suppose qu’ils atteignent l’équilibre thermodynamique instantanément. La séparation de phases aux nœuds n’est pas modélisée; utilisez pour cela un objet *Séparateur* (*Separator*).

6.  **Pompe, compresseur et vanne adiabatiques par défaut**: les effets thermiques dans les éléments de pompe, de compresseur et de vanne suivent les hypothèses standard des opérations unitaires de base de DWSIM.

7.  **Composition unique dans tout le réseau**: le réseau ne prend pas encore en charge les réactions. Les changements de composition ne proviennent que de l’équilibre de phases dans un séparateur ou dans des objets conduite avec le flash d’équilibre activé.

8.  **Discrétisation spatiale**: le parcours par incréments le long d’une conduite est du premier ordre, donc le nombre d’incréments en lesquels un segment est divisé est un paramètre de précision et pas seulement une résolution d’affichage des résultats. En écoulement multiphasique, le débit calculé peut varier de quelques pour cent entre une discrétisation grossière et une discrétisation convergée, ce qui, sur un tel réseau, est une erreur plus grande que celle de n’importe laquelle des tolérances numériques. Affinez un segment jusqu’à ce que la réponse ne bouge plus, ou activez l’extrapolation de Richardson décrite à la [Solveur du réseau](#sec:solver). Une conduite de liquide monophasique n’est pas concernée, car son gradient est pratiquement constant le long de la conduite.

9.  **Domaine de validité des corrélations de perte de charge**: les corrélations empiriques (Beggs–Brill, Lockhart–Martinelli) ont été établies à partir de jeux de données couvrant des domaines précis de pression, de vitesse et de propriétés du fluide. Une extrapolation au-delà de ces domaines peut réduire la précision. Le modèle mécaniste de Petalas–Aziz a en général un domaine d’application plus large.

##### Procédure de résolution numérique

1.  Analyser la topologie du réseau: identifier tous les objets, les connexions, les sources, les puits et les nœuds.

2.  Vérifier les degrés de liberté: comparer le nombre de conditions aux limites indépendantes aux pressions et aux débits inconnus.

3.  Initialiser toutes les conditions des courants internes en propageant les valeurs aux limites des sources à travers le réseau.

4.  Former le vecteur des variables de décision $\mathbf{x}$ à partir des pressions et/ou des débits des sources transformés par le logarithme ([64](#eq:log_transform)).

5.  À chaque itération du solveur:

    1.  Retrouver les valeurs physiques $v_i = s_i\,e^{x_i}$.

    2.  Affecter les valeurs retrouvées aux courants source correspondants.

    3.  Calculer tous les blocs du réseau l’un après l’autre: conduites, pompes, compresseurs, vannes, séparateurs.

    4.  Assembler les résidus des nœuds $r_{m,k}$, $r_{P,k}$, $r_{E,k}$ ([50](#eq:mass_balance)–[52](#eq:energy_balance)).

    5.  Évaluer la fonction objectif $F(\mathbf{x})$ ([65](#eq:objective)).

6.  Continuer jusqu’à ce que $F < \epsilon^2$ ou que le nombre maximal d’itérations $N_{\max}$ soit atteint.

7.  Mettre à jour tous les résultats des objets du réseau et indiquer l’état de convergence.

##### Déroulement typique d’utilisation

1.  Ouvrez un flowsheet DWSIM nouveau ou existant et ajoutez le bloc *Réseau de conduites* (*Pipe Network*) depuis la palette des opérations unitaires.

2.  Double-cliquez sur le bloc pour ouvrir l’éditeur de canevas du réseau.

3.  Faites glisser des objets *Source* et *Puits* sur le canevas et spécifiez leurs conditions aux limites (pression, débit et composition). La composition des flux est héritée des flux de matière DWSIM connectés.

4.  Ajoutez des objets *Conduite*, *Nœud*, *Pompe* et d’autres objets selon les besoins pour construire la topologie du réseau. Connectez les objets en traçant des liaisons entre les ports d’entrée et de sortie.

5.  Pour chaque tronçon de conduite, spécifiez la géométrie (diamètre, longueur, rugosité, angle), les conditions thermiques (température ambiante, coefficient global de transfert de chaleur) et la corrélation de perte de charge préférée.

6.  Sélectionnez la méthode du solveur et les paramètres de convergence dans l’onglet **Solveur**.

7.  Revenez au flowsheet principal et exécutez la simulation. Le solveur itère jusqu’à ce que la fonction objectif passe sous la tolérance de convergence ou que la limite d’itérations soit atteinte.

8.  Examinez les résultats en ouvrant l’éditeur de réseau: chaque objet affiche ses résultats de pression, de température et de débit, et les nœuds montrent leurs résidus de bilan comme indicateurs de convergence.

9.  Pour un réseau de torche, suivez la Section [Réseaux de torche et de décharge](#sec:pn_flare): utilisez *Vérifier le réseau de torche existant (vérification)* (*Rate Existing Flare Network (Rating)*) pour contrôler un réseau déjà construit, ou *Dimensionner le réseau de torche* pour trouver les tailles d’un nouveau réseau.

10. Pour reprendre le réseau convergé dans une exécution dynamique, réglez les flux aux limites sur une spécification de débit, donnez aux blocs actionnés une constante de temps dans leurs éditeurs, passez en revue l’onglet **Dynamique** de l’éditeur de réseau, et pilotez-le depuis le Gestionnaire de dynamique du flowsheet ([Mode dynamique](#sec:pn_dynamic)).

#### Diaphragme de restriction {#sec:restriction_orifice}

##### Aperçu

L’opération unitaire **Diaphragme de restriction** modélise une plaque à orifice concentrique à arête vive installée sur une conduite de gaz. Le bloc remplit deux fonctions à la fois: il agit comme un *élément de restriction de débit* en imposant une perte de charge permanente spécifiée par l’utilisateur à la partie du courant qui traverse l’orifice, et comme un *diviseur de débit* en envoyant la fraction restante du débit d’entrée vers une sortie de dérivation à la pression d’entrée initiale.

Le coefficient de décharge suit la norme **ISO 5167-2** pour les plaques à orifice concentriques avec prises de pression en coin . Un facteur de détente de compressibilité $Y$ tient compte des variations de masse volumique du gaz à travers l’orifice. Deux modes de fonctionnement sont disponibles: le *mode de dimensionnement* (calcul du diamètre de l’orifice pour un débit cible) et le *mode de fonctionnement* (calcul du débit réel à travers un orifice connu).

##### Topologie des courants







| **Port** | **Sens** | **Description** |
|:---|:---|:---|
| Port d’entrée 1 | Entrée (matière) | Courant de gaz amont à $P_1$, $T_1$ |
| Port de sortie 1 | Sortie (matière) | Courant traversant l’orifice à $P_2 = P_1 - \Delta P_{\mathrm{perm}}$ |
| Port de sortie 2 | Sortie (matière) | Courant de dérivation à $P_1$ |



Le courant d’entrée doit être à 100 % en phase vapeur. Les deux courants de sortie héritent de la composition et de la température d’entrée; seuls le débit massique et la pression de la sortie 1 sont modifiés.

##### Modes de calcul

1.  **Mode de dimensionnement** (`SizingMode = True`): l’utilisateur spécifie le diamètre intérieur de la conduite $D$, la perte de charge permanente $\Delta P_{\mathrm{perm}}$ et le débit massique *cible* $\dot{m}_{\mathrm{spec}}$; le modèle itère pour trouver le diamètre d’orifice requis $d_o$.

2.  **Mode de fonctionnement** (`SizingMode = False`): l’utilisateur spécifie $D$, $\Delta P_{\mathrm{perm}}$ et le diamètre de l’orifice $d_o$; le modèle itère pour trouver le débit volumique réel $Q$ (et donc le débit massique $\dot{m}$) à travers l’orifice.

##### Géométrie de l’orifice

Le rapport des diamètres (rapport bêta) est


<a id="eq:ro_beta"></a>

\[
\beta = \frac{d_o}{D}\tag{80}
\]


et la section de passage de l’orifice est


<a id="eq:ro_area"></a>

\[
A_o = \frac{\pi d_o^2}{4}\tag{81}
\]


##### Relations de pression

L’utilisateur spécifie la perte de charge *permanente* (irrécupérable) $\Delta P_{\mathrm{perm}}$. La pression différentielle entre les prises de l’orifice, $\Delta P_o$, est reliée à la perte permanente par


<a id="eq:ro_dp"></a>

\[
\Delta P_o = \frac{\Delta P_{\mathrm{perm}}}{1 - \beta^2}\tag{82}
\]


La pression en aval à la sortie 1 est


<a id="eq:ro_P2"></a>

\[
P_2 = P_1 - \Delta P_{\mathrm{perm}}\tag{83}
\]


et le rapport de pression utilisé dans le calcul du facteur de détente est


<a id="eq:ro_Pi"></a>

\[
\Pi = \frac{P_2}{P_1}\tag{84}
\]


##### Nombre de Reynolds de l’orifice

Le nombre de Reynolds est calculé à partir du diamètre de l’orifice et des conditions locales d’écoulement:


<a id="eq:ro_Re"></a>

\[
Re = \frac{\dot{m}\,d_o}{A_o\,\mu}\tag{85}
\]


où $\mu$ (Pa s) est la viscosité dynamique de la phase gazeuse évaluée aux conditions d’entrée.

##### Coefficient de décharge (ISO 5167-2, prises en coin)

Le coefficient de décharge $C$ est calculé à partir de la corrélation de l’ISO 5167-2 pour les **prises en coin** ($L_1 = L_2 = 0$) . Le paramètre auxiliaire de rugosité est d’abord évalué:


<a id="eq:ro_A1"></a>

\[
A_1 = \left(\frac{19000\,\beta}{Re}\right)^{0.8}\tag{86}
\]


Les trois composantes additives de $C$ sont:

###### Terme de base $c_1$



<a id="eq:ro_c1"></a>

\[
c_1 = 0.5961
        + 0.0261\beta^2
        - 0.216\beta^8
        + 0.000521\!\left(\frac{10^6\beta}{Re}\right)^{\!0.7}
        + \left(0.0188 + 0.0063 A_1\right)\beta^{3.5}
          \left(\frac{10^6}{Re}\right)^{\!0.3}\tag{87}
\]


###### Terme de récupération de pression des prises en coin $c_2$

Pour des prises en coin, les coefficients de position des prises de l’ISO 5167-2 valent zéro, ce qui donne


<a id="eq:ro_c2"></a>

\[
c_2 = (0.043 + 0.080 - 0.123)(1 - 0.11 A_1)
          \frac{\beta^4}{1-\beta^4} = 0\tag{88}
\]


###### Correction pour petit orifice $c_3$



<a id="eq:ro_c3"></a>

\[
c_3 = \begin{cases}
        0.011(0.75 - \beta)
        \!\left(2.8 - \dfrac{d_o\,[\text{mm}]}{25.4}\right) &
        d_o < 71.12\ \text{mm} \\[8pt]
        0 & d_o \geq 71.12\ \text{mm}
    \end{cases}\tag{89}
\]


###### Coefficient de décharge combiné



<a id="eq:ro_C"></a>

\[
C = c_1 + c_2 + c_3 = c_1 + c_3\tag{90}
\]


Les valeurs typiques se situent dans l’intervalle $0.60 < C < 0.75$ pour $0.10 < \beta < 0.75$ et $Re > 5\times10^3$.

##### Facteur de détente (ISO 5167-2)

Le facteur de détente $Y$ corrige la diminution de la masse volumique du gaz lorsqu’il accélère à travers l’orifice . Deux sous-corrélations sont utilisées selon le rapport de pression $\Pi$:

###### Écoulement subsonique ($\Pi \geq 0.63$) {#écoulement-subsonique-pi-geq-0.63}



<a id="eq:ro_Y_sub"></a>

\[
Y = 1 - \frac{1-\Pi}{\kappa}\left(0.41 + 0.35\beta^4\right)\tag{91}
\]


###### Forte perte de charge ($\Pi < 0.63$) {#forte-perte-de-charge-pi-0.63}



<a id="eq:ro_Y_hi"></a>

\[
Y = 1 - \frac{0.4604}{\kappa}
          - \frac{0.413}{\kappa}\beta^4
          + \left(0.49 + 0.45\beta^4\right)\frac{\Pi}{\kappa}\tag{92}
\]


Dans les deux équations, $\kappa = C_p/C_v$ est l’exposant isentropique du gaz évalué aux conditions d’entrée. Pour un fluide incompressible, $Y \to 1$.

##### Équation fondamentale de l’écoulement

En combinant tous les facteurs, le débit volumique à travers l’orifice est


<a id="eq:ro_Q"></a>

\[
Q = A_o\,C\,Y\,\sqrt{\frac{2\,\Delta P_o}{\rho_1}}\tag{93}
\]


et le débit massique correspondant est


<a id="eq:ro_mdot"></a>

\[
\dot{m} = \rho_1\,Q\tag{94}
\]


où $\rho_1$ (kg m$^{-3}$) est la masse volumique de la phase gazeuse à l’entrée.

##### Procédure de résolution itérative

Comme $C$ dépend de $Re$ et que $Re$ dépend de $\dot{m}$ (ou de $d_o$), le système est résolu par itération de point fixe.

###### Mode de dimensionnement

En réarrangeant [93](#eq:ro_Q) pour $d_o$, on obtient la mise à jour d’itération:


<a id="eq:ro_iter_sizing"></a>

\[
d_o^{(k+1)} = \left[
        \frac{4Q_{\mathrm{spec}}}{\pi\,C^{(k)}\,Y^{(k)}}
        \sqrt{\frac{\rho_1}{2\,\Delta P_o^{(k)}}}
    \right]^{1/2}\tag{95}
\]


où $Q_{\mathrm{spec}} = \dot{m}_{\mathrm{spec}}/\rho_1$.

###### Mode de fonctionnement

En substituant le $d_o$ fixé directement dans [93](#eq:ro_Q), on obtient la mise à jour:


<a id="eq:ro_iter_op"></a>

\[
Q^{(k+1)} = A_o\,C^{(k)}\,Y^{(k)}
                \sqrt{\frac{2\,\Delta P_o}{\rho_1}}\tag{96}
\]


###### Convergence

Les deux modes itèrent jusqu’à ce que la variation absolue de la variable principale passe sous $10^{-8}$ (m pour $d_o$; m$^3$ s$^{-1}$ pour $Q$):


<a id="eq:ro_conv"></a>

\[
\left|x^{(k+1)} - x^{(k)}\right| < 10^{-8}\tag{97}
\]


L’itération est limitée à 100 pas; la convergence est en général atteinte en 5–15 itérations.

##### Affectation des courants de sortie

Après la convergence, les deux courants de sortie sont définis comme suit:







| **Propriété** | **Sortie 1 (à travers l’orifice)** | **Sortie 2 (dérivation)** |
|:---|:---|:---|
| Débit massique | $\dot{m}$ | $\dot{m}_{\mathrm{in}} - \dot{m}$ |
| Pression | $P_2 = P_1 - \Delta P_{\mathrm{perm}}$ | $P_1$ |
| Température | $T_1$ (adiabatique) | $T_1$ |
| Composition | Identique à l’entrée | Identique à l’entrée |
| Spécification du flash | Pression & enthalpie | — |



Une contrainte physique impose $\dot{m} \le \dot{m}_{\mathrm{in}}$; une exception est levée si le débit calculé ou spécifié dépasse le débit d’entrée.

##### Paramètres du modèle {#paramètres-du-modèle}







| **Paramètre** | **Symbole** | **Unité** | **Par défaut** |
|:---|:---|:---|:---|
| Diamètre intérieur de la conduite | $D$ | m | 0.0254 |
| Perte de charge permanente | $\Delta P_{\mathrm{perm}}$ | Pa | 0 |
| Diamètre de l’orifice | $d_o$ | m | 0.005 |
| Débit massique cible (dimensionnement) | $\dot{m}_{\mathrm{spec}}$ | kg s$^{-1}$ | 0 |
| Mode de dimensionnement | — | — | Vrai |



##### Résultats fournis







| **Grandeur**                            | **Symbole**       | **Unité**     |
|:----------------------------------------|:------------------|:--------------|
| Rapport bêta                            | $\beta$         | —             |
| Section de l’orifice                    | $A_o$           | m$^2$       |
| Nombre de Reynolds                      | $Re$            | —             |
| Coefficient de décharge                 | $C$             | —             |
| Facteur de détente                      | $Y$             | —             |
| Perte de charge de l’orifice            | $\Delta P_o$    | Pa            |
| Rapport de pression                     | $\Pi = P_2/P_1$ | —             |
| Diamètre de l’orifice (dimensionnement) | $d_o$           | m             |
| Débit massique (fonctionnement)         | $\dot{m}$       | kg s$^{-1}$ |



##### Hypothèses et limites

1.  **Phase gazeuse uniquement**: le courant d’entrée doit être à 100 % vapeur. Les courants liquides ou diphasiques sont rejetés avec un message d’erreur.

2.  **Prises en coin**: le coefficient de décharge est évalué pour une géométrie à prises en coin ($L_1 = L_2 = 0$). Le terme de récupération de pression $c_2$ s’annule identiquement pour cette configuration ([88](#eq:ro_c2)).

3.  **Domaine d’application de l’ISO 5167**: la corrélation est validée pour $0.10 < \beta < 0.75$ et $Re > 4000$ (écoulement turbulent). Les résultats hors de ces domaines ne sont pas fiables.

4.  **Écoulement subsonique**: aucune limite d’écoulement bloqué (sonique) n’est modélisée. Les corrélations du facteur de détente supposent $\Pi > 0$; pour de très fortes pertes de charge ($\Pi \to 0$), le modèle peut ne pas converger ou donner des résultats non physiques.

5.  **Adiabatique, sans correction de Joule-Thomson**: la température de sortie est égale à la température d’entrée. La chute de température isentropique à travers l’orifice n’est pas calculée.

6.  **Propriétés d’entrée constantes**: la masse volumique $\rho_1$, la viscosité $\mu$ et l’exposant isentropique $\kappa$ sont évalués une seule fois aux conditions d’entrée et maintenus fixes pendant l’itération.

7.  **Pas d’effets d’épaisseur de plaque ni de longueur de décharge**: le modèle s’applique strictement à une plaque mince à arête vive. Les tuyères, les éléments de Venturi ou les orifices à long alésage exigent d’autres coefficients.

8.  **Conduite horizontale supposée**: aucune correction de hauteur gravitationnelle n’est appliquée.

9.  **Exigence Premium**: la routine de calcul exige un abonnement DWSIM Premium Supporter actif.

##### Déroulement typique d’utilisation

1.  Connectez un courant de matière gazeux au **Port d’entrée 1** (*Inlet Port 1*) et deux courants de matière au **Port de sortie 1** (*Outlet Port 1*, débit restreint) et au **Port de sortie 2** (*Outlet Port 2*, dérivation).

2.  Dans l’onglet **Paramètres** (*Parameters*), saisissez le diamètre intérieur de la conduite et la perte de charge permanente.

3.  *Mode de dimensionnement*: activez *Mode de dimensionnement* (*Sizing Mode*), saisissez le débit massique souhaité et lancez la simulation. Lisez le diamètre d’orifice calculé dans les résultats.

4.  *Mode de fonctionnement*: désactivez *Mode de dimensionnement*, saisissez le diamètre d’orifice de l’étape de conception et lancez la simulation. Lisez le débit réel à travers l’orifice et le débit de dérivation dans les courants de sortie.

5.  Vérifiez que $\beta$ se situe entre 0.10 et 0.75 et que $Re > 4000$ dans le panneau des résultats; ajustez la géométrie si nécessaire.

#### Échangeur de chaleur avancé {#sec:ahx}

##### Aperçu

L’**Échangeur de chaleur avancé** (*Advanced Heat Exchanger*) est un modèle rigoureux d’échangeur à faisceau et calandre qui effectue une intégration incrémentale (zone par zone) du transfert de chaleur et de la perte de charge le long de l’échangeur. Contrairement à l’échangeur de chaleur standard de DWSIM, cette opération unitaire évalue les propriétés thermophysiques locales à chaque incrément d’intégration, gère les changements de phase (condensation et vaporisation) côté calandre et côté tubes, et utilise la méthode complète de Bell–Delaware  pour les calculs thermohydrauliques côté calandre.

Quatre modes de calcul sont disponibles:

- **Vérification** (*Rating*): calculer la puissance thermique, les températures de sortie et les pertes de charge à partir d’une géométrie entièrement spécifiée.

- **Dimensionnement** (*Design*): dimensionner l’échangeur (nombre de tubes et diamètre de calandre) pour atteindre une température de sortie spécifiée.

- **Simulation**: utiliser un coefficient global $U$ fourni par l’utilisateur pour calculer la puissance et les températures de sortie.

- **Facteur d’encrassement** (*Fouling Factor*): calculer en retour la résistance d’encrassement globale à partir des températures d’entrée et de sortie connues.

##### Topologie des courants







| **Port**          | **Sens**         | **Description**              |
|:------------------|:-----------------|:-----------------------------|
| Entrée côté chaud | Entrée (matière) | Courant d’entrée côté chaud  |
| Entrée côté froid | Entrée (matière) | Courant d’entrée côté froid  |
| Sortie côté chaud | Sortie (matière) | Courant de sortie côté chaud |
| Sortie côté froid | Sortie (matière) | Courant de sortie côté froid |



L’un ou l’autre fluide peut être affecté au côté calandre ou au côté tubes au moyen des paramètres `Shell_Fluid` et `Tube_Fluid`.

##### Géométrie {#sec:ahx:geometry}

La géométrie de l’échangeur est définie par la classe de données `STHXPropertiesAdvanced`. Les principales données saisies par l’utilisateur sont:

###### Paramètres de la calandre

Diamètre intérieur de la calandre $D_s$ (mm), nombre de passes côté calandre, nombre de calandres en série, désignation TEMA du type de calandre, type de chicane (segmentée simple, segmentée double ou sans tubes dans la fenêtre), coupe de chicane $B_c$ (%), espacement central des chicanes $L_b$ (m), espacements des chicanes d’entrée et de sortie $L_{bi}$ et $L_{bo}$ (m), jeu diamétral calandre-chicane $D_{sb}$ (mm), nombre de paires de bandes d’étanchéité $N_{ss}$ et facteur d’encrassement côté calandre $R_{f,s}$ (m$^2$ K/W).

###### Paramètres des tubes

Diamètre extérieur des tubes $d_o$ (mm), diamètre intérieur $d_i$ (mm), longueur des tubes $L_t$ (m), nombre de tubes $N_t$, passes côté tubes $N_{tp}$, pas des tubes $P_t$ (mm), disposition des tubes (triangulaire à 30° , carrée à 90° , triangulaire tournée à 60° ou carrée tournée à 45°), conductivité thermique de la paroi des tubes $k_w$ (W/m K), rugosité intérieure $\varepsilon$ (mm), jeu tube-chicane $d_{tb}$ (mm) et facteur d’encrassement côté tubes $R_{f,t}$ (m$^2$ K/W).

###### Paramètres des tubulures

Diamètres intérieurs des tubulures d’entrée et de sortie côté calandre et côté tubes (mm).

###### Grandeurs dérivées

Les grandeurs intermédiaires suivantes sont calculées une seule fois à partir des données saisies par l’utilisateur :


<a id="eq:ahx:Dotl"></a><a id="eq:ahx:Dctl"></a><a id="eq:ahx:Nb"></a><a id="eq:ahx:Sm"></a><a id="eq:ahx:Asb"></a><a id="eq:ahx:Atb"></a>

\[
\begin{align}
  D_\mathit{otl}  &= D_s - D_{sb},                              \tag{98} \\
  D_\mathit{ctl}  &= D_\mathit{otl} - d_o,                      \tag{99} \\
  N_b              &= \left\lfloor\frac{L_t - L_{bi} - L_{bo}}{L_b}\right\rfloor + 1,  \tag{100} \\
  S_m              &= L_b\left(D_s - D_\mathit{otl} + D_\mathit{ctl}\,\frac{P_t' - d_o}{P_t'}\right),  \tag{101} \\
  A_\mathit{sb}    &= \pi\,D_s\,\frac{D_{sb}}{2}\,(1 - B_c),   \tag{102} \\
  A_\mathit{tb}    &= \frac{\pi}{4}\bigl[(d_o + d_{tb})^2 - d_o^2\bigr]\,N_t\,(1-F_w),  \tag{103}
\end{align}
\]


où $P_t'$ est le pas effectif (ajusté pour les dispositions tournées), $F_w$ est la fraction de tubes dans la zone de la fenêtre et $S_m$ est la section de passage en écoulement croisé à l’axe du faisceau.

La surface totale d’échange extérieure est:


<a id="eq:ahx:area"></a>

\[
A = N_t\,\pi\,d_o\,L_t.\tag{104}
\]


##### Intégration incrémentale (mode vérification) {#sec:ahx:rating}

L’échangeur est divisé en $N$ incréments de même surface. À chaque incrément $k$, les propriétés thermophysiques locales (masse volumique, viscosité, conductivité thermique, capacité calorifique, fraction vapeur) sont évaluées par un flash pression–température aux conditions locales. La puissance thermique locale est:


<a id="eq:ahx:dQ"></a>

\[
\delta Q_k = U_k\,\delta A\,\Delta T_k,\tag{105}
\]


où $U_k$ est le coefficient global local, $\delta A = A/N$ est la surface de l’incrément et $\Delta T_k = T_{h,k} - T_{c,k}$ est l’écart de température local.

Après chaque incrément, les nouvelles enthalpies sont:


<a id="eq:ahx:Hh"></a><a id="eq:ahx:Hc"></a>

\[
\begin{align}
  H_{h,k+1} &= H_{h,k} - \frac{\delta Q_k}{\dot{m}_h}, \tag{106} \\
  H_{c,k+1} &= H_{c,k} + \frac{\delta Q_k}{\dot{m}_c}, \tag{107}
\end{align}
\]


et les températures locales sont retrouvées par un flash pression–enthalpie. L’itération est répétée jusqu’à ce que la puissance totale $Q = \sum_k \delta Q_k$ converge.

##### Transfert de chaleur côté calandre (méthode de Bell–Delaware) {#sec:ahx:belldelaware}

###### Coefficient idéal en écoulement croisé

Le coefficient de transfert de chaleur idéal (non corrigé) côté calandre est calculé à partir de la corrélation en facteur $j$ de Taborek :


<a id="eq:ahx:hid"></a>

\[
h_\mathit{id} = j_i\,\frac{c_p\,G_s}{\Pr^{2/3}}
                  \left(\frac{\mu}{\mu_w}\right)^{0.14},\tag{108}
\]


où $G_s = \dot{m}_s / S_m$ est la vitesse massique côté calandre, $\Pr$ est le nombre de Prandtl, $\mu/\mu_w$ est la correction de viscosité et le facteur $j$ est:


<a id="eq:ahx:ji"></a>

\[
j_i = a_1\left(\frac{1.33}{P_t/d_o}\right)^{a}\,\Re_s^{a_2},
  \qquad
  a = \frac{a_3}{1 + 0.14\,\Re_s^{a_4}},\tag{109}
\]


avec des constantes $a_1$–$a_4$ tabulées par Taborek pour chaque disposition de tubes et chaque plage de nombre de Reynolds ($\Re_s = d_o\,G_s/\mu$).

###### Facteurs de correction

Le coefficient réel côté calandre est:


<a id="eq:ahx:hs"></a>

\[
h_s = h_\mathit{id}\,J_c\,J_l\,J_b\,J_s\,J_r,\tag{110}
\]


où les cinq facteurs de correction de Bell–Delaware rendent compte des effets suivants:







| **Facteur** | **Description** |
|:---|:---|
| $J_c = 0.55 + 0.72\,F_c$ | Correction de coupe de chicane; $F_c$ est la fraction de tubes dans la zone d’écoulement croisé. |
| $J_l$ | Correction des fuites aux chicanes pour les courants de jeu calandre–chicane ($A_{sb}$) et tube–chicane ($A_{tb}$). |
| $J_b = \exp\!\bigl[-C_{bh}\,F_{sbp}\,(1 - (2N_{ss}/N_{cl})^{1/3})\bigr]$ | Correction de contournement du faisceau; $C_{bh} = 1.35$ (laminaire) ou $1.25$ (turbulent); $F_{sbp}$ est la fraction de contournement; $N_{ss}$ est le nombre de paires de bandes d’étanchéité. |
| $J_s$ | Correction d’espacement inégal des chicanes pour les espacements d’entrée et de sortie par rapport à l’espacement central. |
| $J_r$ | Correction d’écoulement laminaire ($\Re_s < 100$) pour les gradients de température défavorables. |



##### Transfert de chaleur côté tubes {#sec:ahx:tubeside}

Le coefficient monophasique côté tubes est calculé à partir de la corrélation de Gnielinski  en régime turbulent ($\Re \geq 10\,000$), de la corrélation de Sieder–Tate  en régime laminaire ($\Re \leq 2300$) et par interpolation linéaire dans la zone de transition:

###### Gnielinski (turbulent)



<a id="eq:ahx:gnielinski"></a>

\[
\Nu = \frac{(f/8)\,(\Re - 1000)\,\Pr}
             {1 + 12.7\,\sqrt{f/8}\,(\Pr^{2/3} - 1)}
       \left(\frac{\mu}{\mu_w}\right)^{0.14},\tag{111}
\]


où $f = (0.79\ln\Re - 1.64)^{-2}$ est le facteur de frottement de Petukhov.

###### Sieder–Tate (laminaire)



<a id="eq:ahx:sieder"></a>

\[
\Nu = \max\!\left(3.66,\; 1.86\,\Gz^{1/3}\left(\frac{\mu}{\mu_w}\right)^{0.14}\right),\tag{112}
\]


où $\Gz = \Re\,\Pr\,(d_i/L_t)$ est le nombre de Graetz.

##### Corrélations diphasiques {#sec:ahx:twophase}

###### Détection du régime d’écoulement

À chaque incrément d’intégration, les fractions de vapeur locales des deux côtés sont comparées à celles de l’incrément précédent pour classer le régime d’écoulement comme liquide monophasique, vapeur monophasique, condensation, vaporisation ou diphasique (titre inchangé). La corrélation diphasique appropriée est ensuite sélectionnée.

###### Paramètre de Lockhart–Martinelli

Le paramètre de Martinelli turbulent–turbulent est utilisé par plusieurs corrélations:


<a id="eq:ahx:Xtt"></a>

\[
X_\mathit{tt} = \left(\frac{1-x}{x}\right)^{0.9}
                  \left(\frac{\rho_V}{\rho_L}\right)^{0.5}
                  \left(\frac{\mu_L}{\mu_V}\right)^{0.1},\tag{113}
\]


où $x$ est le titre en vapeur local.

###### Condensation côté calandre

Le coefficient de condensation côté calandre est pris comme le maximum d’une contribution gouvernée par la gravité (film de Nusselt) et d’une contribution gouvernée par le cisaillement (McNaught/Boyko–Kruzhilin) :


<a id="eq:ahx:nusselt_cond"></a><a id="eq:ahx:mcnaught"></a>

\[
\begin{align}
  h_\mathrm{grav} &= 0.725\left[\frac{\rho_L(\rho_L - \rho_V)\,g\,h_{fg}\,k_L^3}
                     {N_r\,\mu_L\,d_o\,\Delta T_\mathrm{film}}\right]^{0.25},
                     \tag{114} \\
  h_\mathrm{shear} &= h_{L}\sqrt{\frac{\rho_L}{\rho_\mathit{TP}}},
                     \tag{115}
\end{align}
\]


où $N_r$ est le nombre de rangées de tubes, $h_{fg}$ est la chaleur latente et $\rho_\mathit{TP}$ est la masse volumique du mélange diphasique.

###### Condensation côté tubes (Shah)

La corrélation de condensation de Shah  modifie le coefficient liquide seul:


<a id="eq:ahx:shah_cond"></a>

\[
h_\mathrm{cond} = h_L\left(0.55 + \frac{2.09}{X_\mathit{tt}^{0.38}}\right).\tag{116}
\]


###### Vaporisation côté calandre (Chen)

L’ébullition côté calandre utilise la superposition de Chen  de l’ébullition nucléée en réservoir (corrélation de Mostinski ) et de l’amélioration par convection forcée:


<a id="eq:ahx:chen_shell"></a>

\[
h_\mathrm{boil} = S\,h_\mathit{nb} + F\,h_L,\tag{117}
\]


où $h_\mathit{nb}$ est le coefficient d’ébullition nucléée de Mostinski:


<a id="eq:ahx:mostinski"></a>

\[
h_\mathit{nb} = 0.00417\,P_c^{0.69}\,q^{0.7}\,F_P,
  \qquad
  F_P = 1.8\,P_r^{0.17} + 4\,P_r^{1.2} + 10\,P_r^{10},\tag{118}
\]


et le facteur d’amélioration de Chen $F$ et le facteur de suppression $S$ sont:


<a id="eq:ahx:chen_F"></a><a id="eq:ahx:chen_S"></a>

\[
\begin{align}
  F &= \max\!\left(1,\; 2.35\,(1/X_\mathit{tt} + 0.213)^{0.736}\right),
      \tag{119} \\
  S &= \frac{1}{1 + 2.53 \times 10^{-6}\,\Re_\mathit{TP}^{1.17}},
      \quad \Re_\mathit{TP} = \Re_L\,F^{1.25}.
      \tag{120}
\end{align}
\]


###### Vaporisation côté tubes (Chen/Forster–Zuber)

L’ébullition en écoulement côté tubes utilise la corrélation complète de Chen  avec le coefficient d’ébullition nucléée de Forster–Zuber:


<a id="eq:ahx:forster_zuber"></a>

\[
h_\mathit{FZ} = 0.00122\,
      \frac{k_L^{0.79}\,c_{p,L}^{0.45}\,\rho_L^{0.49}}
           {\sigma^{0.5}\,\mu_L^{0.29}\,h_{fg}^{0.24}\,\rho_V^{0.24}}
      \,\Delta T_\mathrm{sat}^{0.24}\,\Delta P_\mathrm{sat}^{0.75},\tag{121}
\]


et $h_\mathrm{boil} = S\,h_\mathit{FZ} + F\,h_L$ avec les mêmes facteurs $F$ et $S$ que ci-dessus.

###### Flux thermique critique

Le flux thermique maximal (critique) est vérifié avec la corrélation de Zuber :


<a id="eq:ahx:zuber"></a>

\[
q_\mathrm{max} = 0.149\,h_{fg}\,\rho_V
      \left[\frac{\sigma\,g\,(\rho_L - \rho_V)}{\rho_V^2}\right]^{0.25}
      \!\cdot f_b,\tag{122}
\]


où $f_b \approx 0.5$ est un facteur de correction de faisceau.

##### Coefficient global de transfert de chaleur {#sec:ahx:overallU}

Le coefficient global local rapporté à la surface extérieure des tubes est:


<a id="eq:ahx:overallU"></a>

\[
\frac{1}{U} = \frac{1}{h_s} + R_{f,s}
                + \frac{d_o\,\ln(d_o/d_i)}{2\,k_w}
                + \frac{d_o}{d_i}\,R_{f,t}
                + \frac{d_o}{d_i}\,\frac{1}{h_t},\tag{123}
\]


où $h_s$ et $h_t$ sont les coefficients côté calandre et côté tubes, $k_w$ est la conductivité thermique de la paroi des tubes, et $R_{f,s}$, $R_{f,t}$ sont les résistances d’encrassement côté calandre et côté tubes.

##### DTLM et facteur de correction F {#sec:ahx:lmtd}

La différence de température moyenne logarithmique pour un écoulement à contre-courant est:


<a id="eq:ahx:lmtd"></a>

\[
\Delta T_\mathrm{lm} = \frac{(T_{h,\mathrm{in}} - T_{c,\mathrm{out}})
                               - (T_{h,\mathrm{out}} - T_{c,\mathrm{in}})}
                              {\ln\!\dfrac{T_{h,\mathrm{in}} - T_{c,\mathrm{out}}}
                                          {T_{h,\mathrm{out}} - T_{c,\mathrm{in}}}}.\tag{124}
\]


Pour les configurations à plusieurs passes, le facteur de correction de la DTLM $F$ est calculé par la méthode $P$–$R$ pour un échangeur à faisceau et calandre 1–$N$:


<a id="eq:ahx:PR"></a>

\[
P = \frac{T_{c,\mathrm{out}} - T_{c,\mathrm{in}}}
           {T_{h,\mathrm{in}} - T_{c,\mathrm{in}}},
  \qquad
  R = \frac{T_{h,\mathrm{in}} - T_{h,\mathrm{out}}}
           {T_{c,\mathrm{out}} - T_{c,\mathrm{in}}},\tag{125}
\]


avec la formule analytique de $F$ en fonction de $P$, $R$ et du nombre de passes côté calandre.

##### Perte de charge {#sec:ahx:pressuredrop}

###### Perte de charge côté calandre (Bell–Delaware)

La perte de charge totale côté calandre comprend quatre contributions:


<a id="eq:ahx:dPs"></a>

\[
\Delta P_s = \Delta P_\mathrm{cross} + \Delta P_\mathrm{window}
             + \Delta P_\mathrm{end} + \Delta P_\mathrm{nozzle}.\tag{126}
\]


La perte de charge idéale en écoulement croisé par espace entre chicanes est:


<a id="eq:ahx:dPid"></a>

\[
\Delta P_\mathrm{id} = 2\,f_i\,N_{cl}\,\frac{G_s^2}{\rho_s},\tag{127}
\]


où $f_i$ est le facteur de frottement idéal (tabulé selon la disposition et $\Re_s$) et $N_{cl}$ est le nombre de rangées de tubes traversées. Les contributions de l’écoulement croisé, de la fenêtre et des zones d’extrémité sont alors :


<a id="eq:ahx:dPcross"></a><a id="eq:ahx:dPwin"></a><a id="eq:ahx:dPend"></a>

\[
\begin{align}
  \Delta P_\mathrm{cross}  &= (N_b - 1)\,\Delta P_\mathrm{id}\,R_l\,R_b,
      \tag{128} \\
  \Delta P_\mathrm{window} &= N_b\,(2 + 0.6\,N_{tw})\,\frac{G_w^2}{2\,\rho_s}\,R_l,
      \tag{129} \\
  \Delta P_\mathrm{end}    &= 2\,\Delta P_\mathrm{id}
      \left(1 + \frac{N_{cw}}{N_{cl}}\right) R_b,
      \tag{130}
\end{align}
\]


où $G_w = \dot{m}_s / \sqrt{S_m\,A_w}$ est la vitesse massique moyenne géométrique dans la zone de la fenêtre, $N_{tw}$ est le nombre de rangées de tubes dans la fenêtre, $N_{cw}$ est le nombre de rangées en écoulement croisé dans la zone d’extrémité, et $R_l$, $R_b$ sont les facteurs de correction de fuite et de contournement (numériquement égaux à $J_l$ et $J_b$). Les pertes dans les tubulures sont calculées par $\frac{1}{2}\rho v_n^2$ pour chaque tubulure.

###### Perte de charge côté tubes

La perte de charge côté tubes est calculée avec l’équation de Darcy–Weisbach et le facteur de frottement de Churchill  (valable pour tous les régimes d’écoulement):


<a id="eq:ahx:dPt"></a>

\[
\Delta P_t = N_{tp}\,f\,\frac{L_t}{d_i}\,\frac{\rho\,v^2}{2}
             + N_{tp}\,4\,\frac{\rho\,v^2}{2}
             + \Delta P_\mathrm{nozzle},\tag{131}
\]


où le premier terme est la perte par frottement, le second la perte dans les coudes de retour ($4\times$ hauteur dynamique par passe), et les pertes dans les tubulures sont de nouveau $\frac{1}{2}\rho v_n^2$ pour chaque tubulure.

###### Perte de charge diphasique

Lorsqu’un écoulement diphasique est détecté, les pertes de charge monophasiques sont multipliées par le multiplicateur diphasique de Lockhart–Martinelli :


<a id="eq:ahx:LM_mult"></a>

\[
\phi_L^2 = 1 + \frac{C}{X_\mathit{tt}} + \frac{1}{X_\mathit{tt}^2},\tag{132}
\]


avec $C = 20$ (turbulent–turbulent). Côté calandre, la corrélation de Grant fournit un multiplicateur alternatif:


<a id="eq:ahx:grant"></a>

\[
\phi_\mathrm{Grant}^2 = 1 + x\left(\frac{\rho_L}{\rho_V} - 1\right).\tag{133}
\]


##### Analyse vibratoire {#sec:ahx:vibration}

Une vérification des vibrations des tubes est effectuée à la fin de chaque calcul de vérification. Trois mécanismes sont évalués:

1.  **Fréquence propre.** La fréquence propre du premier mode d’une portée de tube encastrée aux deux extrémités entre deux chicanes est:


<a id="eq:ahx:fn"></a>

\[
f_n = \frac{22.4}{2\pi}\sqrt{\frac{EI}{m_\mathrm{total}\,L_b^4}},\tag{134}
\]


    où $E$ est le module d’Young du tube (200 GPa par défaut, acier au carbone), $I$ est le moment quadratique et $m_\mathrm{total}$ est la masse par unité de longueur (paroi du tube + fluide intérieur + masse ajoutée extérieure).

2.  **Détachement tourbillonnaire.** La fréquence de détachement tourbillonnaire $f_{vs} = 0.2\,v_\mathrm{cross}/d_o$ est comparée à $f_n$. Un avertissement est émis lorsque $0.8 < f_{vs}/f_n < 1.2$.

3.  **Instabilité fluide-élastique (critère de Connors).** La vitesse critique en écoulement croisé est:


<a id="eq:ahx:vcrit"></a>

\[
v_\mathrm{crit} = 3.3\,f_n\,d_o
              \sqrt{\frac{2\pi\,\zeta\,m_\mathrm{total}}{\rho_s\,d_o^2}},\tag{135}
\]


    où $\zeta = 0.01$ est le taux d’amortissement supposé. Un avertissement est émis lorsque $v_\mathrm{cross}/v_\mathrm{crit} > 0.7$.

##### Mode dimensionnement {#sec:ahx:design}

En mode dimensionnement, l’utilisateur spécifie une température de sortie. Le modèle estime d’abord la surface requise par un calcul de DTLM simplifié avec un $U = 500$ W/m$^2$ K supposé, calcule le nombre initial de tubes par $N_t = A_\mathrm{req}/(\pi\,d_o\,L_t)$, et déduit le diamètre de calandre de la règle de comptage des tubes $D_\mathrm{otl}^2 = (4/\pi)(C_L/C_\mathrm{TP})\,N_t\,p_t^2$ ($C_L = 1$ pour les dispositions carrées et $0.866$ pour les dispositions triangulaires, $C_\mathrm{TP}$ le facteur de partition des passes), la même règle que celle qu’applique la vérification de la géométrie, avec une marge de 2%. Il itère ensuite (jusqu’à 20 fois) en lançant un calcul de vérification complet et en ajustant $N_t$ du rapport $Q_\mathrm{req}/Q_\mathrm{calc}$ jusqu’à une convergence à 2% près. Si une contrainte de perte de charge maximale côté calandre est active, l’espacement des chicanes est augmenté de 20% à chaque itération où la contrainte est violée.

##### Rebouilleur Kettle {#sec:ahx:kettle}

L’échangeur peut fonctionner comme un rebouilleur Kettle (calandre TEMA K), le choix habituel pour le rebouilleur d’une colonne de distillation. L’option se trouve sur la page Côté calandre. Dans ce mode, le fluide de procédé en ébullition est le fluide froid et doit être côté calandre; le fluide chauffant (vapeur d’eau, huile thermique, courant de procédé chaud) circule dans les tubes.

###### Modèle thermique {#modèle-thermique}

Le côté calandre d’un Kettle est un bain de liquide à une seule température, sans chicanes et sans écoulement à travers le faisceau. L’intégration incrémentale de la section [Intégration incrémentale (mode vérification)](#sec:ahx:rating) est conservée pour le côté tubes, et le côté calandre est pris comme un bain bien mélangé à l’état de sortie du fluide de procédé: la température et la fraction vapeur du bain sont la température et la fraction vapeur de sortie, et elles sont établies par les itérations externes de la vérification. Le coefficient sur le faisceau est le coefficient d’ébullition nucléée de Mostinski  à la pression pseudo-critique du mélange (la moyenne en fraction molaire des pressions critiques), résolu en même temps que le flux thermique local, une fois que le bain est à son point de bulle; tant que le bain est encore sous-refroidi, le coefficient est celui de la convection naturelle sur un tube horizontal (Churchill et Chu). Les corrections de Bell–Delaware, la perte de charge côté calandre et les vérifications de vibration ne s’appliquent pas à un bain et ne sont pas calculées.

###### Calandre du Kettle

Le diamètre intérieur de calandre de la page de géométrie est celui de la partie qui contient le faisceau de tubes. La calandre Kettle qui l’entoure est dimensionnée d’après le service:

- le niveau de liquide est le diamètre du faisceau plus le jeu inférieur plus la hauteur que le déversoir maintient au-dessus de la rangée supérieure de tubes (75 mm par défaut), qui est la hauteur du déversoir;

- la vitesse de la vapeur à travers la surface libre du liquide (la corde de la calandre au niveau du liquide multipliée par la longueur des tubes) doit rester inférieure à la valeur admissible $u_\mathrm{v} = K \sqrt{(\rho_L - \rho_V)/\rho_V}$, avec $K = 0.2$ m/s par défaut ;

- le volume de vapeur au-dessus du liquide ne doit pas être inférieur au minimum donné (300 mm par défaut).

Si le diamètre de la calandre Kettle est laissé à zéro, on prend la plus grande des valeurs suivantes: 1.6 fois le diamètre du faisceau, le niveau de liquide plus l’espace de vapeur minimal, et le diamètre qui respecte la limite de vitesse, arrondie par excès à 10 mm. Si un diamètre est donné, les vérifications sont rapportées par rapport à lui. Les résultats indiquent le diamètre de la calandre Kettle et son rapport au faisceau, la hauteur du déversoir, l’espace de vapeur, la surface libre, la vitesse de la vapeur et sa valeur admissible, la vapeur générée et la fraction de l’alimentation vaporisée, la température du bain, et l’inventaire de liquide jusqu’au déversoir (le segment circulaire sous le niveau de liquide moins les tubes). Le volume côté calandre et les masses suivent la calandre Kettle.

###### Flux thermique

Le flux thermique de conception $q = Q/A$ est comparé au flux thermique critique du faisceau,


<a id="eq:ahx:kettlechf"></a>

\[
q_{c,b} = \phi_b \, q_{c,1}, \qquad
  q_{c,1} = 3.67 \times 10^{4}\, P_c\, P_r^{0.35}\,(1 - P_r)^{0.9}, \qquad
  \phi_b = \min\!\left(1,\; 3.1\,\frac{D_b}{N_t\, d_o}\right),\tag{136}
\]


où $q_{c,1}$ est le flux critique d’un tube seul selon Mostinski ($P_c$ en bar, résultat en W/m$^2$) et $\phi_b$ le facteur de faisceau de Palen et Small , le rapport de l’enveloppe du faisceau à la surface des tubes: les tubes intérieurs d’un gros faisceau sont recouverts par la vapeur des tubes situés en dessous et le faisceau atteint son flux maximal bien avant qu’un tube seul ne le ferait. Un avertissement est émis lorsque $q$ dépasse la fraction choisie de $q_{c,b}$ (70% par défaut), et un plafond absolu du flux peut être défini pour les pratiques d’entreprise qui le limitent (les 40 kW/m$^2$ de Kern pour les composés organiques, par exemple).

###### Dimensionnement d’un Kettle

En mode dimensionnement, la puissance peut être donnée comme la fraction molaire du liquide de fond qui doit être vaporisée, le nombre que fournit la colonne (la vapeur renvoyée à la colonne rapportée au liquide qui va au rebouilleur); la puissance en découle par un flash à pression et fraction vapeur du fluide côté calandre. La spécification de température de sortie chaude de la section [Mode dimensionnement](#sec:ahx:design) reste disponible. Une fois le nombre de tubes établi pour la puissance, le flux thermique est vérifié; s’il dépasse la limite, le nombre de tubes est augmenté jusqu’à ce que le flux soit dans la limite ($q \propto 1/N_t$ alors que $q_{c,b} \propto 1/\sqrt{N_t}$), et un avertissement indique que la surface est imposée par le flux et que le fluide chauffant doit être étranglé pour maintenir la vaporisation spécifiée.

###### Méthodologie

Pour le dimensionnement préliminaire du rebouilleur d’une colonne: prenez la puissance du rebouilleur, le liquide qui va au rebouilleur et la vapeur générée à partir de la colonne résolue; placez le liquide de fond côté calandre et le fluide chauffant dans les tubes d’un Échangeur de chaleur avancé (*Advanced Heat Exchanger*) avec l’option Kettle; lancez le mode dimensionnement avec la fraction vapeur de la colonne; lisez le nombre et la longueur des tubes, le diamètre du faisceau, le diamètre de la calandre Kettle, la hauteur du déversoir et l’inventaire de liquide pour la liste des équipements et la fiche technique. La calandre Kettle est une taille conceptuelle; la conception mécanique revient au fabricant.

##### Mode simulation {#sec:ahx:simulation}

En mode simulation, l’utilisateur fournit un coefficient global constant $U$. Un calcul de vérification complet est effectué pour obtenir la DTLM et le facteur $F$ dépendant de la géométrie, puis la puissance est recalculée par $Q = U\,A\,F\,\Delta T_\mathrm{lm}$, et les températures de sortie sont retrouvées par des flashs pression–enthalpie.

##### Mode facteur d’encrassement {#sec:ahx:fouling}

En mode facteur d’encrassement, les deux températures de sortie sont spécifiées. Le modèle calcule $Q$ à partir du bilan d’énergie côté chaud, puis le coefficient global “sale” $U_\mathrm{dirty} = Q/(A\,F\,\Delta T_\mathrm{lm})$. Un calcul de vérification est répété avec un encrassement nul pour obtenir $U_\mathrm{clean}$. La résistance d’encrassement globale est:


<a id="eq:ahx:Rf"></a>

\[
R_f = \frac{1}{U_\mathrm{dirty}} - \frac{1}{U_\mathrm{clean}}.\tag{137}
\]


##### Récapitulatif des paramètres

Le tableau [7](#tab:ahx:params) énumère les principaux paramètres configurables par l’utilisateur.



<a id="tab:ahx:params"></a>



<table>
<caption>Tableau 7: Principaux paramètres de l’Échangeur de chaleur avancé.</caption>
<thead>
<tr>
<th style="text-align: left;">Paramètre</th>
<th style="text-align: left;">Unités</th>
<th style="text-align: left;">Par défaut</th>
<th style="text-align: left;">Description</th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;">Paramètre</td>
<td style="text-align: left;">Unités</td>
<td style="text-align: left;">Par défaut</td>
<td style="text-align: left;">Description</td>
</tr>
<tr>
<td colspan="4" style="text-align: right;"><em>Suite page suivante</em></td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">Mode de calcul</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Vérification</td>
<td style="text-align: left;">Vérification, dimensionnement, simulation ou facteur d’encrassement</td>
</tr>
<tr>
<td style="text-align: left;">Sens d’écoulement</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">À contre-courant</td>
<td style="text-align: left;">À contre-courant ou à co-courant</td>
</tr>
<tr>
<td style="text-align: left;">Nombre d’incréments</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">20</td>
<td style="text-align: left;">Résolution de l’intégration</td>
</tr>
<tr>
<td style="text-align: left;">Itérations max</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">100</td>
<td style="text-align: left;">Limite de la boucle de convergence externe</td>
</tr>
<tr>
<td style="text-align: left;">Tolérance</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;"><span class="math inline">\(10^{-6}\)</span></td>
<td style="text-align: left;">Tolérance de convergence relative de la puissance</td>
</tr>
<tr>
<td style="text-align: left;">Coefficient global</td>
<td style="text-align: left;">W/m<span class="math inline">\(^2\)</span>K</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;"><span class="math inline">\(U\)</span> spécifié par l’utilisateur (mode simulation)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Calandre</em></td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(D_s\)</span> de la calandre</td>
<td style="text-align: left;">mm</td>
<td style="text-align: left;">500</td>
<td style="text-align: left;">Diamètre intérieur de la calandre</td>
</tr>
<tr>
<td style="text-align: left;">Passes côté calandre</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">1</td>
<td style="text-align: left;">Nombre de passes côté calandre</td>
</tr>
<tr>
<td style="text-align: left;">Calandres en série</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">1</td>
<td style="text-align: left;">Nombre de calandres en série</td>
</tr>
<tr>
<td style="text-align: left;">Type TEMA</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">AEL</td>
<td style="text-align: left;">Désignation TEMA</td>
</tr>
<tr>
<td style="text-align: left;">Type de chicane</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Segm. simple</td>
<td style="text-align: left;">Segmentée simple, segmentée double, NTIW</td>
</tr>
<tr>
<td style="text-align: left;">Coupe de chicane <span class="math inline">\(B_c\)</span></td>
<td style="text-align: left;">%</td>
<td style="text-align: left;">25</td>
<td style="text-align: left;">Pourcentage de coupe de chicane</td>
</tr>
<tr>
<td style="text-align: left;">Espacement des chicanes <span class="math inline">\(L_b\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">0.25</td>
<td style="text-align: left;">Espacement central des chicanes</td>
</tr>
<tr>
<td style="text-align: left;">Encrassement calandre</td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span>K/W</td>
<td style="text-align: left;">0.0002</td>
<td style="text-align: left;">Résistance d’encrassement côté calandre</td>
</tr>
<tr>
<td style="text-align: left;">Bandes d’étanchéité</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">1</td>
<td style="text-align: left;">Paires de bandes d’étanchéité</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Tubes</em></td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(d_o\)</span> des tubes</td>
<td style="text-align: left;">mm</td>
<td style="text-align: left;">25.4</td>
<td style="text-align: left;">Diamètre extérieur des tubes</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(d_i\)</span> des tubes</td>
<td style="text-align: left;">mm</td>
<td style="text-align: left;">21.2</td>
<td style="text-align: left;">Diamètre intérieur des tubes</td>
</tr>
<tr>
<td style="text-align: left;">Longueur des tubes <span class="math inline">\(L_t\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">4.88</td>
<td style="text-align: left;">Longueur des tubes</td>
</tr>
<tr>
<td style="text-align: left;">Nombre de tubes <span class="math inline">\(N_t\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">100</td>
<td style="text-align: left;">Tubes par calandre</td>
</tr>
<tr>
<td style="text-align: left;">Passes côté tubes <span class="math inline">\(N_{tp}\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">2</td>
<td style="text-align: left;">Passes côté tubes par calandre</td>
</tr>
<tr>
<td style="text-align: left;">Pas des tubes <span class="math inline">\(P_t\)</span></td>
<td style="text-align: left;">mm</td>
<td style="text-align: left;">31.75</td>
<td style="text-align: left;">Pas entre axes</td>
</tr>
<tr>
<td style="text-align: left;">Disposition des tubes</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">30° tri. </td>
<td style="text-align: left;">Disposition</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(k_w\)</span> des tubes</td>
<td style="text-align: left;">W/m K</td>
<td style="text-align: left;">50</td>
<td style="text-align: left;">Conductivité thermique de la paroi des tubes</td>
</tr>
<tr>
<td style="text-align: left;">Encrassement tubes</td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span>K/W</td>
<td style="text-align: left;">0.0002</td>
<td style="text-align: left;">Résistance d’encrassement côté tubes</td>
</tr>
</tbody>
</table>



##### Résultats

Après un calcul réussi, les résultats suivants sont disponibles:

- Puissance thermique $Q$, températures de sortie côté chaud et côté froid.

- Coefficients de transfert de chaleur côté calandre et côté tubes (locaux et moyens).

- Coefficient global $U$ (calculé ou spécifié).

- DTLM et facteur de correction $F$.

- Efficacité thermique $\varepsilon$.

- Pertes de charge côté calandre et côté tubes.

- Facteur d’encrassement global (mode facteur d’encrassement).

- Profils de température, de puissance et de fraction vapeur le long de l’échangeur.

- Avertissements de vibration (le cas échéant).

- Rebouilleur Kettle: diamètre de la calandre, hauteur du déversoir, espace de vapeur, surface libre, vitesse de la vapeur, vapeur générée, flux thermique par rapport au flux critique du faisceau, inventaire de liquide et vérifications du Kettle (section [Rebouilleur Kettle](#sec:ahx:kettle)).

#### Groupe froid à compression de vapeur {#sec:vcc}

##### Aperçu

Le **Groupe froid à compression de vapeur** (*Vapor Compression Chiller*) est une opération unitaire personnalisée qui simule un cycle complet de réfrigération mécanique à plusieurs étages. Il est conçu pour les applications de raffinage et de pétrochimie où des courants de procédé doivent être refroidis à une température inférieure à celle que l’eau de refroidissement ou l’air peuvent atteindre seuls, comme dans la récupération de GPL, le contrôle du point de rosée du gaz, le refroidissement de la charge d’alkylation et le refroidissement intermédiaire des unités d’amines.

Le modèle couvre le cycle thermodynamique complet (évaporation, compression, condensation et détente) ainsi que le dimensionnement préliminaire des principaux équipements: compresseurs et échangeurs de chaleur. Tous les calculs thermodynamiques sont effectués par le paquet de propriétés du schéma de procédé, de sorte que n’importe quelle équation d’état ou n’importe quel modèle de coefficient d’activité disponible dans DWSIM peut être utilisé pour le côté fluide frigorigène.

##### Topologie des courants

L’opération unitaire a les ports de connexion suivants :







| **Port** | **Sens** | **Type** | **Description** |
|:---|:---|:---|:---|
| Entrée procédé | Entrée | Matière | Fluide de procédé à refroidir (côté calandre de l’évaporateur) |
| Entrée fluide de refroidissement | Entrée | Matière | Fluide de refroidissement du condenseur (eau, glycol, air, etc.) |
| Entrée puissance à l’arbre | Entrée | Énergie | Puissance électrique/mécanique qui entraîne les compresseurs (facultatif) |
| Sortie procédé | Sortie | Matière | Fluide de procédé refroidi qui quitte l’évaporateur |
| Sortie fluide de refroidissement | Sortie | Matière | Fluide de refroidissement chauffé qui quitte le condenseur |



##### Configuration

###### Étages de compression

Un à trois étages de compression peuvent être spécifiés. Les pressions intermédiaires sont réparties de façon géométrique (même rapport de pression par étage):


<a id="eq:vcc:interstage"></a>

\[
r = \left(\frac{P_{\mathrm{cond}}}{P_{\mathrm{evap}}}\right)^{1/N},
  \qquad
  P_i = P_{\mathrm{evap}}\,r^{i}, \quad i = 0, 1, \ldots, N,\tag{138}
\]


où $N$ est le nombre d’étages, $P_{\mathrm{evap}}$ est la pression de l’évaporateur et $P_{\mathrm{cond}}$ est la pression du condenseur.

###### Économiseurs à détente

Un économiseur à détente en cycle ouvert peut être installé en option entre deux étages adjacents. Le fluide frigorigène liquide qui quitte le condenseur amont ou le collecteur de liquide intermédiaire est détendu à la pression intermédiaire. La vapeur obtenue est injectée à l’aspiration de l’étage suivant, ce qui réduit le débit de circulation du fluide frigorigène au niveau de l’évaporateur et améliore le coefficient de performance du cycle. La fraction vapeur aux conditions du flash est obtenue par un flash isenthalpique:


<a id="eq:vcc:econ_flash"></a>

\[
H_{\mathrm{in}} = H_{\mathrm{liq}}\,(1-\psi) + H_{\mathrm{vap}}\,\psi,\tag{139}
\]


où $\psi$ est la fraction vapeur molaire et $H_{\mathrm{in}}$ est l’enthalpie du liquide qui entre dans l’économiseur à enthalpie constante (vanne isenthalpique en amont).

###### Fluide frigorigène

La composition du fluide frigorigène est définie en sélectionnant des composés déjà présents dans le schéma de procédé et en spécifiant leurs fractions molaires. N’importe quel paquet de propriétés enregistré dans le schéma de procédé peut être affecté séparément au côté fluide frigorigène. L’équation d’état de Peng–Robinson est recommandée pour les hydrocarbures et les fluides frigorigènes HFC courants.

##### Modèle thermodynamique

###### Points d’état

Le cycle du fluide frigorigène est décrit par quatre points d’état canoniques par étage:

- **Point 1**: sortie de l’évaporateur: vapeur saturée (ou légèrement surchauffée) à $P_{\mathrm{evap}}$, obtenue par un flash au point de rosée.

- **Point 2s**: refoulement isentropique du compresseur: l’entropie est égale à celle du point 1, la pression est égale à la pression de refoulement de l’étage. Obtenu par un flash $P$–$S$.

- **Point 2**: refoulement réel du compresseur: enthalpie corrigée du rendement isentropique.

- **Point 3**: sortie du condenseur: liquide saturé à $P_{\mathrm{cond}}$, obtenu par un flash au point de bulle.

- **Point 4**: sortie du détendeur: flash isenthalpique à $P_{\mathrm{evap}}$.

###### Compresseur

Le travail spécifique réel et l’état de refoulement de chaque étage sont:


<a id="eq:vcc:w_is"></a><a id="eq:vcc:w_act"></a><a id="eq:vcc:h2"></a><a id="eq:vcc:shaft"></a>

\[
\begin{align}
  w_{\mathrm{is}} &= H_{2\mathrm{s}} - H_1, \tag{140} \\
  w_{\mathrm{act}} &= \frac{w_{\mathrm{is}}}{\eta_{\mathrm{is}}}, \tag{141} \\
  H_2 &= H_1 + w_{\mathrm{act}}, \tag{142} \\
  \dot{W}_{\mathrm{shaft},i} &= \dot{n}_{\mathrm{ref},i}\,\frac{w_{\mathrm{act}}}{\eta_{\mathrm{mech}}}, \tag{143}
\end{align}
\]


où $\eta_{\mathrm{is}}$ et $\eta_{\mathrm{mech}}$ sont les rendements isentropique et mécanique, respectivement, et $\dot{n}_{\mathrm{ref},i}$ est le débit molaire de fluide frigorigène à travers l’étage $i$.

###### Débit de circulation du fluide frigorigène

Le débit molaire au niveau de l’évaporateur est déterminé à partir du bilan thermique du courant de procédé:


<a id="eq:vcc:refflow"></a>

\[
\dot{n}_{\mathrm{ref}} = \frac{\dot{Q}_{\mathrm{evap}}}{H_1 - H_4},\tag{144}
\]


où $\dot{Q}_{\mathrm{evap}} = \dot{n}_{\mathrm{proc}}\,(H_{\mathrm{proc,in}} - H_{\mathrm{proc,out}})$ est la charge thermique côté procédé. En présence d’économiseurs, le débit à travers chaque étage suivant est augmenté de la vapeur de flash injectée.

###### Bilan d’énergie

Le bilan d’énergie global est:


<a id="eq:vcc:energy"></a>

\[
\dot{Q}_{\mathrm{cond}} = \dot{Q}_{\mathrm{evap}} + \sum_{i=1}^{N} \dot{W}_{\mathrm{shaft},i}.\tag{145}
\]


###### Coefficient de performance



<a id="eq:vcc:cop"></a>

\[
\mathrm{COP} = \frac{\dot{Q}_{\mathrm{evap}}}{\displaystyle\sum_{i=1}^{N} \dot{W}_{\mathrm{shaft},i}}.\tag{146}
\]


##### Spécifications de l’évaporateur et du condenseur

###### Évaporateur

L’utilisateur peut spécifier soit la température de l’évaporateur $T_{\mathrm{evap}}$ (dont on déduit $P_{\mathrm{evap}}$ par un calcul de point de rosée), soit directement la pression de l’évaporateur $P_{\mathrm{evap}}$.

###### Condenseur

Trois modes de spécification sont disponibles:

1.  Température du condenseur fixée $T_{\mathrm{cond}}$.

2.  Pression du condenseur fixée $P_{\mathrm{cond}}$.

3.  Écart de température d’approche: $T_{\mathrm{cond}} = T_{\mathrm{cool,in}} + \Delta T_{\mathrm{app}}$, où $T_{\mathrm{cool,in}}$ est la température d’entrée du courant de refroidissement.

##### Dimensionnement des équipements

###### Dimensionnement des compresseurs

Pour chaque étage, le débit volumique réel aux conditions d’aspiration est:


<a id="eq:vcc:vdot"></a>

\[
\dot{V}_{\mathrm{suc}} = \dot{n}_{\mathrm{ref},i}\,\hat{V}_{m,\mathrm{suc}},\tag{147}
\]


où $\hat{V}_{m,\mathrm{suc}}$ est le volume molaire aux conditions d’aspiration fourni par le paquet de propriétés.

L’indice polytropique $n$ est estimé à partir du rapport de températures isentropique et du rapport de températures réel:


<a id="eq:vcc:polytropic"></a>

\[
\gamma \approx 1 + \frac{\ln r}{\ln\!\left(T_{2\mathrm{s}}/T_1\right)},
  \qquad
  \eta_p = \frac{\gamma - 1}{\gamma}\,\frac{\ln r}{\ln\!\left(T_2/T_1\right)},
  \qquad
  \frac{n}{n-1} = \eta_p\,\frac{\gamma}{\gamma - 1},\tag{148}
\]


où $r = P_{\mathrm{dis}}/P_{\mathrm{suc}}$ est le rapport de pression de l’étage.

La hauteur polytropique (méthode de Schultz, simplifiée) est:


<a id="eq:vcc:polhead"></a>

\[
H_p = \frac{R\,T_{\mathrm{suc}}}{M_w}\,\frac{n}{n-1}
        \left[\left(\frac{P_{\mathrm{dis}}}{P_{\mathrm{suc}}}\right)^{(n-1)/n} - 1\right],\tag{149}
\]


en J/kg, où $M_w$ est la masse molaire du fluide frigorigène.

Pour les compresseurs *centrifuges*, la vitesse spécifique adimensionnelle est:


<a id="eq:vcc:ns"></a>

\[
N_s = \frac{n_{\mathrm{rev}}\,\sqrt{\dot{V}_{\mathrm{suc}}}}{H_p^{3/4}},\tag{150}
\]


avec $n_{\mathrm{rev}}$ en tr/s, $\dot{V}$ en m$^3$/s et $H_p$ en m.

Pour les compresseurs *alternatifs*, le rendement volumétrique est:


<a id="eq:vcc:etavol"></a>

\[
\eta_{\mathrm{vol}} = 1 + c - c\,r^{1/n},\tag{151}
\]


où $c$ est le taux d’espace mort (donnée de l’utilisateur). Le débit de balayage du piston requis est:


<a id="eq:vcc:disp"></a>

\[
\dot{V}_{\mathrm{disp}} = \frac{\dot{V}_{\mathrm{suc}}}{\eta_{\mathrm{vol}}}.\tag{152}
\]


###### Dimensionnement des échangeurs de chaleur

L’évaporateur et le condenseur sont tous deux dimensionnés par la méthode de la DTLM. Pour un écoulement à contre-courant:


<a id="eq:vcc:lmtd"></a>

\[
\Delta T_{\mathrm{lm}} = \frac{\Delta T_1 - \Delta T_2}{\ln(\Delta T_1/\Delta T_2)},\tag{153}
\]


où $\Delta T_1$ et $\Delta T_2$ sont les écarts de température aux deux extrémités de l’échangeur.

La surface d’échange requise est:


<a id="eq:vcc:area"></a>

\[
A = \frac{\dot{Q}}{U\,\Delta T_{\mathrm{lm}}},\tag{154}
\]


avec le coefficient global de transfert de chaleur:


<a id="eq:vcc:U"></a>

\[
\frac{1}{U} = \frac{1}{h_{\mathrm{ref}}} + \frac{1}{h_{\mathrm{fluid}}} + R_f,\tag{155}
\]


où $R_f$ est la résistance d’encrassement combinée (m$^2$ K/W).

###### Évaporateur: ébullition côté fluide frigorigène. {#évaporateur-ébullition-côté-fluide-frigorigène.}

Le coefficient de transfert de chaleur en ébullition est estimé par la corrélation d’ébullition en réservoir de Cooper en pression réduite :


<a id="eq:vcc:cooper"></a>

\[
h_{\mathrm{boil}} = 55\,P_r^{0.12}\,\bigl(-\log_{10} P_r\bigr)^{-0.55}
                      M_w^{-0.5}\,q^{0.67},\tag{156}
\]


en W/m$^2$ K, où $P_r = P/P_c$ est la pression réduite, $M_w$ est la masse molaire en g/mol et $q$ est le flux thermique en W/m$^2$. Comme $h = q/\Delta T_{\mathrm{lm}}$, en substituant $q = h\,\Delta T_{\mathrm{lm}}$ et en résolvant pour $h$, on obtient:


<a id="eq:vcc:cooper_solved"></a>

\[
h_{\mathrm{boil}}
    = \left[55\,P_r^{0.12}\,\bigl(-\log_{10} P_r\bigr)^{-0.55} M_w^{-0.5}
      \,\Delta T_{\mathrm{lm}}^{0.67}\right]^{1/0.33}.\tag{157}
\]


La pression critique d’un mélange de fluides frigorigènes est estimée par la règle de mélange de Kay: $P_{c,\mathrm{mix}} = \sum_i z_i\,P_{c,i}$.

###### Condenseur: condensation côté fluide frigorigène. {#condenseur-condensation-côté-fluide-frigorigène.}

Le coefficient de transfert de chaleur en condensation est estimé par la corrélation de Shah  évaluée à un titre en vapeur moyen de $x = 0.5$:


<a id="eq:vcc:shah"></a>

\[
h_{\mathrm{cond}} = h_L\left(0.55 + \frac{2.09}{P_r^{0.38}}\right),\tag{158}
\]


où $h_L$ est le coefficient de transfert de chaleur de la phase liquide en écoulement seul, approché à 800 W/m$^2$ K pour les fluides frigorigènes usuels aux conditions de condensation. Cette corrélation convient à une estimation préliminaire de la surface; un dimensionnement rigoureux exige des propriétés de transport propres au fluide.

###### Côtés fluide de procédé et fluide de refroidissement. {#côtés-fluide-de-procédé-et-fluide-de-refroidissement.}

Le coefficient de transfert de chaleur côté fluide de procédé (évaporateur) ou côté fluide de refroidissement (condenseur) peut être fourni directement par l’utilisateur ou laissé à une valeur par défaut prudente. Lorsque les valeurs par défaut sont utilisées, le modèle adopte 2000 W/m$^2$ K pour le côté procédé (liquide) et choisit entre 80 W/m$^2$ K (courant de gaz ou d’air, reconnu à sa faible masse volumique) et 4000 W/m$^2$ K (courant liquide) pour le côté refroidissement.

##### Récapitulatif des paramètres

Le tableau [8](#tab:vcc:params) énumère tous les paramètres configurables par l’utilisateur.



<a id="tab:vcc:params"></a>



<table>
<caption>Tableau 8: Paramètres du Groupe froid à compression de vapeur.</caption>
<thead>
<tr>
<th style="text-align: left;">Paramètre</th>
<th style="text-align: left;">Unités</th>
<th style="text-align: left;">Par défaut</th>
<th style="text-align: left;">Description</th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;">Paramètre</td>
<td style="text-align: left;">Unités</td>
<td style="text-align: left;">Par défaut</td>
<td style="text-align: left;">Description</td>
</tr>
<tr>
<td colspan="4" style="text-align: right;"><em>Suite page suivante</em></td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">Nombre d’étages</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">1</td>
<td style="text-align: left;">Entier de 1 à 3</td>
</tr>
<tr>
<td style="text-align: left;">Masque des économiseurs</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">0</td>
<td style="text-align: left;">Masque de bits: bit 0 = après l’étage 1, bit 1 = après l’étage 2</td>
</tr>
<tr>
<td style="text-align: left;">PP du fluide frigorigène</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Nom du paquet de propriétés du fluide frigorigène</td>
</tr>
<tr>
<td style="text-align: left;">Comp. du fluide frigorigène</td>
<td style="text-align: left;">mol/mol</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Fractions molaires des composés du schéma de procédé</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Évaporateur</em></td>
</tr>
<tr>
<td style="text-align: left;">Spéc. de l’évaporateur</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Température</td>
<td style="text-align: left;">Température ou pression</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(T\)</span> de l’évaporateur</td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">258.15</td>
<td style="text-align: left;">Température de l’évaporateur (si spéc. = T)</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(P\)</span> de l’évaporateur</td>
<td style="text-align: left;">Pa</td>
<td style="text-align: left;">2  10<span class="math inline">\(^5\)</span></td>
<td style="text-align: left;">Pression de l’évaporateur (si spéc. = P)</td>
</tr>
<tr>
<td style="text-align: left;">Type d’échangeur (évap.)</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Calandre&amp;tubes</td>
<td style="text-align: left;">À calandre et tubes ou à plaques</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(U\)</span> imposé (évap.)</td>
<td style="text-align: left;">W/m<span class="math inline">\(^2\)</span>K</td>
<td style="text-align: left;">0</td>
<td style="text-align: left;">0 = utiliser la corrélation</td>
</tr>
<tr>
<td style="text-align: left;">Encrassement (évap.)</td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span>K/W</td>
<td style="text-align: left;">2  10<span class="math inline">\(^{-4}\)</span></td>
<td style="text-align: left;">Résistance d’encrassement combinée</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(h\)</span> côté procédé</td>
<td style="text-align: left;">W/m<span class="math inline">\(^2\)</span>K</td>
<td style="text-align: left;">0</td>
<td style="text-align: left;">0 = utiliser la valeur par défaut (2000)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Condenseur</em></td>
</tr>
<tr>
<td style="text-align: left;">Spéc. du condenseur</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;"><span class="math inline">\(T\)</span> fixée</td>
<td style="text-align: left;">T fixée, P fixée ou approche <span class="math inline">\(\Delta T\)</span></td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(T\)</span> du condenseur</td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">318.15</td>
<td style="text-align: left;">(si spéc. = T fixée)</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(P\)</span> du condenseur</td>
<td style="text-align: left;">Pa</td>
<td style="text-align: left;">12  10<span class="math inline">\(^5\)</span></td>
<td style="text-align: left;">(si spéc. = P fixée)</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(\Delta T\)</span> d’approche</td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">5.0</td>
<td style="text-align: left;">(si spéc. = approche <span class="math inline">\(\Delta T\)</span>)</td>
</tr>
<tr>
<td style="text-align: left;">Type d’échangeur (cond.)</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Calandre&amp;tubes</td>
<td style="text-align: left;">À calandre et tubes ou à plaques</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(U\)</span> imposé (cond.)</td>
<td style="text-align: left;">W/m<span class="math inline">\(^2\)</span>K</td>
<td style="text-align: left;">0</td>
<td style="text-align: left;">0 = utiliser la corrélation</td>
</tr>
<tr>
<td style="text-align: left;">Encrassement (cond.)</td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span>K/W</td>
<td style="text-align: left;">2  10<span class="math inline">\(^{-4}\)</span></td>
<td style="text-align: left;">Résistance d’encrassement combinée</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(h\)</span> côté refroidissement</td>
<td style="text-align: left;">W/m<span class="math inline">\(^2\)</span>K</td>
<td style="text-align: left;">0</td>
<td style="text-align: left;">0 = détection automatique</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Compresseurs (par étage, <span class="math inline">\(i\)</span> = 1, 2, 3)</em></td>
</tr>
<tr>
<td style="text-align: left;">Type<span class="math inline">\(_i\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Centrifuge</td>
<td style="text-align: left;">Centrifuge ou alternatif</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(\eta_{\mathrm{is},i}\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">0.75</td>
<td style="text-align: left;">Rendement isentropique</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(\eta_{\mathrm{mech},i}\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">0.95</td>
<td style="text-align: left;">Rendement mécanique</td>
</tr>
<tr>
<td style="text-align: left;">Vitesse<span class="math inline">\(_i\)</span></td>
<td style="text-align: left;">tr/min</td>
<td style="text-align: left;">3000</td>
<td style="text-align: left;">Vitesse de rotation (centrifuge)</td>
</tr>
<tr>
<td style="text-align: left;">Espace mort<span class="math inline">\(_i\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">0.05</td>
<td style="text-align: left;">Taux d’espace mort (alternatif)</td>
</tr>
</tbody>
</table>



##### Résultats

Après un calcul réussi, les résultats suivants sont disponibles dans le rapport de l’opération unitaire et dans l’onglet Résultats (*Results*) de l’éditeur:

- Cycle: COP, puissance de l’évaporateur, puissance du condenseur, puissance totale à l’arbre, débit molaire de fluide frigorigène, pressions intermédiaires.

- Par étage: température, pression, enthalpie et entropie à l’aspiration et au refoulement; rapport de pression; puissance à l’arbre; indice et hauteur polytropiques; rendement polytropique; débit volumique à l’aspiration; résultat de dimensionnement propre au type de compresseur (vitesse spécifique ou rendement volumétrique et débit de balayage).

- Par économiseur: fraction vapeur du flash, vapeur injectée, entraînement de liquide.

- Évaporateur et condenseur: DTLM, $h$ côté fluide frigorigène, $h$ côté fluide, $U$ global, résistance d’encrassement, surface d’échange requise, températures aux extrémités.

#### Aéroréfrigérant 2 {#sec:aircooler2}

##### Présentation. {#présentation.}

L’**Aéroréfrigérant 2** (*Air Cooler 2*) modélise un échangeur de chaleur refroidi par air à tirage forcé dans lequel un fluide de procédé (côté chaud) circule dans des tubes horizontaux et l’air ambiant (côté froid) est soufflé par un ventilateur sur l’extérieur du faisceau de tubes. Le modèle est une simplification de la méthode de calcul TEMA des échangeurs à faisceau et calandre, adaptée au refroidissement par air.

##### Topologie des courants. {#topologie-des-courants.}







| **Port** | **Sens** | **Description** |
|:---|:---|:---|
| Entrée du fluide | Entrée (matière) | Fluide de procédé chaud |
| Entrée de puissance | Entrée (énergie) | Puissance à l’arbre du ventilateur (facultative) |
| Sortie du fluide | Sortie (matière) | Fluide de procédé refroidi |



Les courants côté air sont générés en interne par le modèle à partir des conditions ambiantes spécifiées par l’utilisateur et ne sont pas connectés directement au schéma de procédé.

##### Modèle du débit d’air du ventilateur. {#modèle-du-débit-dair-du-ventilateur.}

Le débit volumique d’air réel est proportionnel à la vitesse du ventilateur par rapport à une condition de référence:


<a id="eq:ac_fan"></a>

\[
\dot{V}_{\mathrm{air}} = \dot{V}_{\mathrm{ref}}
        \frac{N_{\mathrm{actual}}}{N_{\mathrm{ref}}}\tag{159}
\]


où $\dot{V}_{\mathrm{ref}}$ (m$^3$ s$^{-1}$) et $N_{\mathrm{ref}}$ (tr/min) sont des valeurs de référence spécifiées par l’utilisateur.

##### Modes de calcul. {#modes-de-calcul.}

Trois modes de calcul sont disponibles:

1.  **Spécifier la température de sortie** (*Specify Outlet Temperature*): l’utilisateur fixe la température de sortie du fluide chaud $T_{h,\mathrm{out}}$; le modèle calcule la charge thermique $Q$, la température de sortie de l’air $T_{c,\mathrm{out}}$ et le produit $UA$.

2.  **Spécifier la géométrie**: l’utilisateur fournit la géométrie du faisceau de tubes; le modèle itère pour trouver $T_{h,\mathrm{out}}$ et $T_{c,\mathrm{out}}$ avec la méthode simplifiée de Tinker  pour le calcul des échangeurs à faisceau et calandre.

3.  **Spécifier l’UA global** (*Specify Overall UA*): l’utilisateur fournit le produit $UA$ (W K$^{-1}$); le modèle applique la méthode $\varepsilon$-NTU pour trouver les températures de sortie et $Q$.

##### Bilan thermique global. {#bilan-thermique-global.}

Tous les modes utilisent les équations fondamentales des échangeurs de chaleur:


<a id="eq:ac_UAFLMTD"></a>

\[
Q = U A F \,\Delta T_{\mathrm{lm}}\tag{160}
\]




<a id="eq:ac_enthalpy"></a>

\[
Q = -\dot{m}_h \bigl(h_{h,\mathrm{out}} - h_{h,\mathrm{in}}\bigr)
      =  \dot{m}_c \bigl(h_{c,\mathrm{out}} - h_{c,\mathrm{in}}\bigr)\tag{161}
\]


où $U$ (W m$^{-2}$ K$^{-1}$) est le coefficient global de transfert de chaleur, $A$ (m$^2$) est la surface extérieure des tubes et $F$ est le facteur de correction de la différence de température moyenne logarithmique.

##### DTLM et facteur de correction. {#dtlm-et-facteur-de-correction.}

La différence de température moyenne logarithmique pour un écoulement à contre-courant est


<a id="eq:ac_lmtd"></a>

\[
\Delta T_{\mathrm{lm}} =
        \frac{(T_{h,\mathrm{in}}-T_{c,\mathrm{out}})
            - (T_{h,\mathrm{out}}-T_{c,\mathrm{in}})}
             {\ln\!\dfrac{T_{h,\mathrm{in}}-T_{c,\mathrm{out}}}
                         {T_{h,\mathrm{out}}-T_{c,\mathrm{in}}}}\tag{162}
\]


Le facteur de correction $F$ rend compte de la géométrie à plusieurs passes (1 passe côté calandre, 2 passes côté tubes) . En définissant


<a id="eq:ac_RP"></a>

\[
R = \frac{T_{h,\mathrm{in}}-T_{h,\mathrm{out}}}
             {T_{c,\mathrm{out}}-T_{c,\mathrm{in}}}, \qquad
    P = \frac{T_{c,\mathrm{out}}-T_{c,\mathrm{in}}}
             {T_{h,\mathrm{in}}-T_{c,\mathrm{in}}}\tag{163}
\]


et la variable auxiliaire $S = \dfrac{(1-RP)/(1-P)-1}{(1-RP)/(1-P)-R}$, le facteur de correction pour $R \neq 1$ est


<a id="eq:ac_F"></a>

\[
F = \frac{\sqrt{R^2+1}\ln\!\dfrac{1-S}{1-RS}}
             {(R-1)\ln\!\dfrac{2-S\!\left(R+1-\sqrt{R^2+1}\right)}
                              {2-S\!\left(R+1+\sqrt{R^2+1}\right)}}\tag{164}
\]


Lorsque $R = 1$, on applique la forme limite $F = \dfrac{S\sqrt{2}}{(1-S)\ln\!
\dfrac{2(1-S)+S\sqrt{2}}{2(1-S)-S\sqrt{2}}}$.

##### Transfert de chaleur côté tubes (Gnielinski / Petukhov). {#transfert-de-chaleur-côté-tubes-gnielinski-petukhov.}

Le coefficient de transfert de chaleur interne $h_i$ (W m$^{-2}$ K$^{-1}$) est évalué à partir de la corrélation de Gnielinski–Petukhov :


<a id="eq:ac_hi"></a>

\[
h_i = \frac{k_h}{D_i}\,
          \frac{(f/8)(Re_t - 1000)\,Pr_t}
               {1 + 12.7\sqrt{f/8}\,(Pr_t^{2/3}-1)}\tag{165}
\]


Le facteur de frottement de Darcy côté tubes $f$ est calculé par une approximation explicite ; en écoulement laminaire ($Re \le 3250$), $f = 64/Re$.

##### Perte de charge côté tubes. {#perte-de-charge-côté-tubes.}



<a id="eq:ac_dptube"></a>

\[
\Delta P_{\mathrm{tube}} = f\,\frac{L\,n_{\mathrm{pass}}}{D_i}
        \,\frac{\rho_h u_t^2}{2}\tag{166}
\]


où $u_t = \dot{m}_h / (\rho_h\,n_t\,\pi D_i^2/4)$ est la vitesse dans les tubes et $n_t = N_{\mathrm{tubes}} / n_{\mathrm{pass}}$ est le nombre de tubes par passe.

##### Transfert de chaleur côté air (Holman). {#transfert-de-chaleur-côté-air-holman.}

Le coefficient de transfert de chaleur externe (côté air) $h_e$ (W m$^{-2}$ K$^{-1}$) sur le faisceau de tubes est évalué à partir de la corrélation de Holman :


<a id="eq:ac_he"></a>

\[
\frac{h_e D_e}{k_c} = 0.287\,Re_e^{0.61}\,Pr_c^{1/3}\tag{167}
\]


où $Re_e = G_s D_e / \mu_c$ est le nombre de Reynolds côté calandre et $G_s = \dot{m}_c / S_{\mathrm{flow}}$ est le flux massique à travers la section libre minimale $S_{\mathrm{flow}}$.

##### Coefficient global de transfert de chaleur. {#coefficient-global-de-transfert-de-chaleur.}

Le coefficient global de transfert de chaleur rapporté à la surface extérieure est


<a id="eq:ac_U"></a>

\[
\frac{1}{U} = \frac{D_e}{h_i D_i}
                + r_f \frac{D_e}{D_i}
                + \frac{D_e}{2k_t}\ln\frac{D_e}{D_i}
                + \frac{1}{h_e}\tag{168}
\]


où $r_f$ (m$^2$ K W$^{-1}$) est la résistance d’encrassement côté tubes et $k_t$ (W m$^{-1}$ K$^{-1}$) est la conductivité thermique de la paroi des tubes.

##### Surface extérieure. {#surface-extérieure.}



<a id="eq:ac_area"></a>

\[
A = N_{\mathrm{tubes}}\,\pi D_e (L - 2D_e)\tag{169}
\]


##### Méthode $\varepsilon$-NTU (mode 3). {#méthode-varepsilon-ntu-mode-3.}

Lorsque $UA$ est spécifié, les températures de sortie sont déterminées à partir du nombre d’unités de transfert $NTU = UA / (W \cdot c_p)$ et du paramètre adimensionnel de variation de température $P$:


<a id="eq:ac_ntu"></a>

\[
P = \frac{1 - \exp[(R-1)\,NTU]}{1 - R\exp[(R-1)\,NTU]}\tag{170}
\]


où $R = W_c c_{p,c}/(W_h c_{p,h})$ est le rapport des débits de capacité calorifique. Les températures de sortie sont mises à jour par itération jusqu’à ce que la charge thermique $Q$ converge.

##### Paramètres du modèle. {#paramètres-du-modèle.}







| **Paramètre** | **Symbole** | **Unité** | **Par défaut** |
|:---|:---|:---|:---|
| Diamètre intérieur des tubes | $D_i$ | mm | 50 |
| Diamètre extérieur des tubes | $D_e$ | mm | 60 |
| Longueur des tubes | $L$ | m | 5 |
| Pas des tubes | $p_t$ | mm | 80 |
| Nombre de tubes par calandre | $N_{\mathrm{tubes}}$ | — | 160 |
| Passes par calandre | $n_{\mathrm{pass}}$ | — | 1 |
| Résistance d’encrassement des tubes | $r_f$ | m$^2$ K W$^{-1}$ | 0 |
| Rugosité de la paroi des tubes | $\varepsilon$ | mm | 0.045 |
| Conductivité thermique des tubes | $k_t$ | W m$^{-1}$ K$^{-1}$ | 70 |
| Température d’entrée de l’air | $T_{c,\mathrm{in}}$ | K | 298.15 |
| Pression de l’air | $P_c$ | Pa | 101 325 |
| Débit d’air de référence | $\dot{V}_{\mathrm{ref}}$ | m$^3$ s$^{-1}$ | 1 |
| Vitesse de référence du ventilateur | $N_{\mathrm{ref}}$ | tr/min | 100 |
| Vitesse réelle du ventilateur | $N_{\mathrm{actual}}$ | tr/min | 100 |
| Perte de charge côté chaud | $\Delta P_h$ | Pa | 0 |



##### Résultats fournis. {#résultats-fournis.}







| **Grandeur**                     | **Symbole**                | **Unité**    |
|:---------------------------------|:---------------------------|:-------------|
| Charge thermique                 | $Q$                      | kW           |
| UA global                        | $UA$                     | W K$^{-1}$ |
| Surface d’échange                | $A$                      | m$^2$      |
| DTLM                             | $\Delta T_{\mathrm{lm}}$ | K            |
| Facteur de correction de la DTLM | $F$                      | —            |
| Température de sortie de l’air   | $T_{c,\mathrm{out}}$     | K            |
| Échange thermique maximal        | $Q_{\max}$               | kW           |
| Efficacité de l’échangeur        | $Q/Q_{\max}$             | —            |



#### Évaporateur à film tombant {#sec:fffe}

##### Présentation. {#présentation.-1}

L’**Évaporateur à film tombant** (*Falling Film Evaporator*, FFE) modélise un évaporateur vertical à faisceau et calandre dans lequel le liquide d’alimentation est réparti en haut des tubes de chauffe et descend en film mince sous l’effet de la gravité et de l’écoulement de vapeur à co-courant. La chaleur apportée à l’extérieur des tubes évapore en partie le film; le mélange vapeur–liquide obtenu est séparé au bas de la calandre. Une procédure d’intégration pas à pas de l’enthalpie est utilisée, ce qui rend le modèle indépendant d’une corrélation de transfert de chaleur particulière et s’appuie en revanche sur le paquet de propriétés thermodynamiques pour les calculs d’équilibre de phases et d’enthalpie.

##### Topologie des courants. {#topologie-des-courants.-1}







| **Port** | **Sens** | **Description** |
|:---|:---|:---|
| Entrée de matière | Entrée (matière) | Alimentation liquide (ou partiellement vapeur) |
| Entrée d’énergie | Entrée (énergie) | Puissance de chauffe $Q$ (kW) |
| Sortie vapeur | Sortie (matière) | Produit vapeur évaporé |
| Liquide concentré | Sortie (matière) | Concentré liquide résiduel |



##### Modes de calcul. {#modes-de-calcul.-1}

1.  **Température de sortie**: l’utilisateur spécifie la température de sortie $T_{\mathrm{out}}$; le modèle intègre l’enthalpie en $N_{\mathrm{steps}}$ incréments de température égaux et fournit la puissance thermique totale.

2.  **Fraction vapeur de sortie**: l’utilisateur spécifie la fraction molaire de vapeur à la sortie $\psi_{\mathrm{out}}$; le modèle intègre en $N_{\mathrm{steps}}$ incréments de fraction vapeur égaux.

3.  **Courant d’énergie**: la puissance thermique est lue directement sur le courant d’énergie d’entrée connecté; le modèle avance par incréments d’enthalpie jusqu’à ce que la puissance spécifiée soit consommée.

##### Intégration pas à pas. {#intégration-pas-à-pas.}

Le chemin d’évaporation est divisé en $N_{\mathrm{steps}}$ intervalles. À chaque pas $i$, le courant est soumis à un flash aux conditions locales $(T_i, P_i)$ ou $(P_i, H_i)$ avec le paquet de propriétés du schéma de procédé. La chaleur ajoutée au pas $i$ est


<a id="eq:ffe_dQ"></a>

\[
\delta Q_i = \dot{m}\,(h_i - h_{i-1})\tag{171}
\]


et la puissance thermique totale est


<a id="eq:ffe_Q"></a>

\[
Q = \sum_{i=1}^{N_{\mathrm{steps}}} \delta Q_i
      = \dot{m}\,(h_{\mathrm{out}} - h_{\mathrm{in}})\tag{172}
\]


La pression diminue linéairement sur la longueur des tubes:


<a id="eq:ffe_P"></a>

\[
P_i = P_{\mathrm{in}} - \frac{\Delta P_{\mathrm{tube}}}{N_{\mathrm{steps}}}\,i\tag{173}
\]


##### Séparation des phases. {#séparation-des-phases.}

Après l’intégration, le courant de sortie est séparé à la fraction massique de vapeur de sortie $\psi_v$:


<a id="eq:ffe_vapour"></a><a id="eq:ffe_liquid"></a>

\[
\begin{align}
    \dot{m}_{\mathrm{vapour}} &= \dot{m}\,\psi_v
    \tag{174}\\
    \dot{m}_{\mathrm{liquid}} &= \dot{m}\,(1 - \psi_v)
    \tag{175}
\end{align}
\]


##### Profil d’évaporation. {#profil-dévaporation.}

À chaque pas d’intégration, le modèle enregistre un élément de profil qui contient: la température, la pression, la chaleur cumulée ajoutée, la chaleur de vaporisation ($\Delta h_{\mathrm{vap}} = h_{\mathrm{vapour}} - h_{\mathrm{liquid}}$), ainsi que les fractions de phases vapeur et liquide, les masses volumiques, les enthalpies, les capacités calorifiques et les conductivités thermiques. Ce profil peut être exporté ou utilisé pour des calculs détaillés de dimensionnement de l’échangeur.

##### Paramètres du modèle. {#paramètres-du-modèle.-1}







| **Paramètre** | **Symbole** | **Unité** | **Par défaut** |
|:---|:---|:---|:---|
| Mode de calcul | — | — | Fraction vapeur de sortie |
| Température de sortie | $T_{\mathrm{out}}$ | K | 300 |
| Fraction vapeur de sortie | $\psi_{\mathrm{out}}$ | — | 0.3 |
| Nombre de pas d’intégration | $N_{\mathrm{steps}}$ | — | 10 |
| Perte de charge dans les tubes | $\Delta P_{\mathrm{tube}}$ | Pa | 0 |



#### Mélangeur d’énergie {#sec:emixer}

##### Présentation. {#présentation.-2}

Le **Mélangeur d’énergie** (*Energy Mixer*) additionne jusqu’à six courants d’énergie d’entrée en un seul courant d’énergie de sortie. Le calcul est un simple bilan d’énergie, sans paramètre réglable par l’utilisateur.

##### Topologie des courants. {#topologie-des-courants.-2}

Jusqu’à 6 entrées d’énergie; 1 sortie d’énergie.

##### Équation de base. {#équation-de-base.}



<a id="eq:emix"></a>

\[
\dot{E}_{\mathrm{out}} = \sum_{i=1}^{N} \dot{E}_i\tag{176}
\]


où $N \le 6$ est le nombre de courants d’entrée connectés et $\dot{E}_i$ (kW) est le flux d’énergie de chaque courant.

#### Diviseur d’énergie {#sec:esplitter}

##### Présentation. {#présentation.-3}

Le **Diviseur d’énergie** répartit un courant d’énergie d’entrée en jusqu’à trois courants d’énergie de sortie.

##### Topologie des courants. {#topologie-des-courants.-3}

1 entrée d’énergie; 1 à 3 sorties d’énergie.

##### Modes de calcul. {#modes-de-calcul.-2}

1.  **Taux de répartition** (*Split Ratios*): l’utilisateur spécifie les fractions $r_1, r_2, r_3$ avec la contrainte $\sum r_i = 1$. Chaque sortie reçoit


<a id="eq:esplit_ratio"></a>

\[
\dot{E}_i = r_i\,\dot{E}_{\mathrm{in}}\tag{177}
\]


2.  **Spécification du flux d’énergie**: l’utilisateur spécifie les flux d’énergie du premier courant de sortie (et éventuellement du second); le courant restant est déterminé par le bilan d’énergie:


<a id="eq:esplit_spec"></a>

\[
\begin{align}
                  \dot{E}_1 &= \dot{E}_{1,\mathrm{spec}} \\
                  \dot{E}_2 &= \dot{E}_{2,\mathrm{spec}} \\
                  \dot{E}_3 &= \dot{E}_{\mathrm{in}}
                               - \dot{E}_{1,\mathrm{spec}}
                               - \dot{E}_{2,\mathrm{spec}}
                  \tag{178}
    \end{align}
\]


    Les valeurs spécifiées ne doivent pas dépasser le flux d’énergie d’entrée.

#### Commutateur de courant d’énergie {#sec:esswitch}

##### Présentation. {#présentation.-4}

Le **Commutateur de courant d’énergie** (*Energy Stream Switch*) dirige un courant d’énergie d’entrée vers l’une de deux sorties selon le résultat d’une expression booléenne définie par l’utilisateur.

##### Topologie des courants. {#topologie-des-courants.-4}

1 entrée d’énergie; 2 sorties d’énergie.

##### Logique d’aiguillage. {#logique-daiguillage.}

L’utilisateur fournit une chaîne d’expression qui est évaluée à l’exécution. La variable disponible est:







| **Variable** | **Signification**         | **Unité** |
|:-------------|:--------------------------|:----------|
| `HF`         | Flux d’énergie à l’entrée | kW        |



La règle d’aiguillage est:


<a id="eq:esswitch"></a>

\[
\dot{E}_{\mathrm{out\,1}} = \begin{cases}
        \dot{E}_{\mathrm{in}} & \text{if expression is TRUE} \\
        0 & \text{otherwise}
    \end{cases}
    \quad
    \dot{E}_{\mathrm{out\,2}} = \dot{E}_{\mathrm{in}} - \dot{E}_{\mathrm{out\,1}}\tag{179}
\]


Les opérateurs arithmétiques et de comparaison usuels (`+`, `-`, `*`, `/`, `>`, `<`, `=`, `AND`, `OR`, `NOT`) et toutes les fonctions de `System.Math` sont prises en charge dans l’expression.

#### Commutateur de courant de matière {#sec:msswitch}

##### Présentation. {#présentation.-5}

Le **Commutateur de courant de matière** (*Material Stream Switch*) dirige un courant de matière d’entrée vers l’un de deux courants de matière de sortie selon une expression booléenne définie par l’utilisateur et évaluée sur les propriétés du courant d’entrée.

##### Topologie des courants. {#topologie-des-courants.-5}

1 entrée de matière; 2 sorties de matière.

##### Variables disponibles. {#variables-disponibles.}







| **Variable** | **Signification**                    | **Unité SI**       |
|:-------------|:-------------------------------------|:-------------------|
| `T`          | Température                          | K                  |
| `P`          | Pression                             | Pa                 |
| `W`          | Débit massique                       | kg s$^{-1}$      |
| `M`          | Débit molaire                        | mol s$^{-1}$     |
| `Q`          | Débit volumique                      | m$^3$ s$^{-1}$ |
| `VF`         | Fraction molaire de la phase vapeur  | —                  |
| `LF`         | Fraction molaire de la phase liquide | —                  |
| `SF`         | Fraction molaire de la phase solide  | —                  |



##### Logique d’aiguillage. {#logique-daiguillage.-1}



<a id="eq:msswitch"></a>

\[
\text{Outlet 1} \leftarrow \begin{cases}
        \text{inlet stream} & \text{if expression is TRUE} \\
        \text{zero flow}    & \text{otherwise}
    \end{cases}
    \quad
    \text{Outlet 2} \leftarrow \begin{cases}
        \text{zero flow}    & \text{if expression is TRUE} \\
        \text{inlet stream} & \text{otherwise}
    \end{cases}\tag{180}
\]


Toutes les propriétés du courant (composition, température, pression, enthalpie) sont copiées vers la sortie active. La sortie inactive reçoit un débit massique nul, avec la même composition et les mêmes conditions que l’entrée.

##### Exemples d’expressions. {#exemples-dexpressions.}

- `T > 373.15`: diriger vers la sortie 1 si la température dépasse 100 $^\circ$C.

- `VF > 0.5 AND P < 500000`: diriger vers la sortie 1 si le courant est majoritairement vapeur à une pression inférieure à 5 bar.

- `W > 1.0`: diriger vers la sortie 1 si le débit massique dépasse 1 kg s$^{-1}$.

#### Mappeur de courants de matière {#sec:msmapper}

##### Présentation. {#présentation.-6}

Le **Mappeur de courants de matière** (*Material Stream Mapper*) copie un courant de matière d’entrée vers un courant de sortie et, en option, remplace certaines propriétés et certains débits par composé. Il est particulièrement utile pour:

- connecter des courants qui utilisent des listes de composés différentes (correspondance de composés);

- imposer en aval une température, une pression, un débit ou une spécification de flash particuliers sans modifier le courant amont;

- mettre à l’échelle les quantités de composés individuels par une fraction fixe ou une valeur absolue.

##### Topologie des courants. {#topologie-des-courants.-6}

1 entrée de matière (Courant source); 1 sortie de matière (Courant cible).

##### Procédure de calcul. {#procédure-de-calcul.}

1.  Copier toutes les propriétés de l’entrée vers la sortie: $\text{outlet} \leftarrow \text{inlet}$.

2.  Appliquer les remplacements de propriétés facultatifs dans l’ordre suivant:

    1.  Spécification du flash (T-P, P-H, etc.)

    2.  Remplacement de la température: $T_{\mathrm{out}} = T_{\mathrm{spec}}$

    3.  Remplacement de la pression: $P_{\mathrm{out}} = P_{\mathrm{spec}}$

    4.  Remplacement du débit total (massique, molaire ou volumique)

3.  Appliquer les remplacements de quantité par composé pour chaque composé $c$:


<a id="eq:msmap_comp"></a>

\[
\dot{m}_c^{\mathrm{out}} = \begin{cases}
                      \dot{m}_{c,\mathrm{spec}}  & \text{(Mass Flow mode)} \\
                      \dot{n}_{c,\mathrm{spec}} M_c & \text{(Molar Flow mode)} \\
                      \dot{m}_c^{\mathrm{in}} \times v_c/100 &
                                  \text{(Percentage of Source mode)}
                  \end{cases}\tag{181}
\]


    où $v_c$ est le pourcentage spécifié par l’utilisateur et $M_c$ est la masse molaire du composé $c$.

4.  Appliquer les correspondances de composés: transférer le débit massique du composé $c_1$ vers le composé $c_2$ et mettre $c_1$ à zéro:


<a id="eq:msmap_remap"></a>

\[
\dot{m}_{c_2}^{\mathrm{out}} \mathrel{+}=
                      \dot{m}_{c_1}^{\mathrm{in}},
                  \qquad
                  \dot{m}_{c_1}^{\mathrm{out}} = 0\tag{182}
\]


Une fois tous les remplacements appliqués, le courant de sortie est marqué pour recalcul afin que le paquet de propriétés thermodynamiques mette à jour l’état d’équilibre de façon cohérente.

##### Options de remplacement. {#options-de-remplacement.}







| **Remplacement** | **Description** |
|:---|:---|
| Spécification du flash | Changer le type de flash (par ex. T-P, P-H, P-VF) |
| Température | Fixer la température de sortie à une valeur spécifiée |
| Pression | Fixer la pression de sortie à une valeur spécifiée |
| Débit | Fixer le débit massique, molaire ou volumique total |
| Quantité de composé | Fixer le débit massique ou molaire par composé, ou le pourcentage du débit d’entrée |
| Correspondance de composé | Renommer ou réaffecter un composé par transfert de débit massique |



#### Éditeur de propriétés thermodynamiques {#sec:thermopropedit}

##### Présentation. {#présentation.-7}

L’**Éditeur de propriétés thermodynamiques** (*Thermo Property Editor*) est un bloc de transmission qui offre une interface graphique pour consulter et modifier les paramètres du paquet de propriétés thermodynamiques (coefficients d’interaction binaire, paramètres d’équation d’état, paramètres de modèles d’activité, etc.) associés à un courant de matière du schéma de procédé.

##### Topologie des courants. {#topologie-des-courants.-7}

1 entrée de matière; 1 sortie de matière.

##### Calcul. {#calcul.}

Le courant de sortie est une copie directe du courant d’entrée ($\text{outlet} \leftarrow \text{inlet}$); aucune transformation de matière n’est effectuée. Le seul but du bloc est d’exposer les paramètres du paquet de propriétés pour une modification interactive, sans que l’utilisateur ait à accéder à l’éditeur global de paquets de propriétés.

##### Cas d’utilisation typiques. {#cas-dutilisation-typiques.}

- Ajuster les paramètres d’interaction binaire ($k_{ij}$) pour une partie précise du schéma de procédé sans modifier le paquet de propriétés global.

- Inspecter les paramètres des corps purs (propriétés critiques, facteur acentrique, etc.) des composés d’un courant précis.

- Comparer les prédictions du paquet de propriétés à des données expérimentales à un endroit commode du schéma de procédé.

#### Hypothèses et limites (opérations unitaires supplémentaires)

1.  **Aéroréfrigérant 2, hypothèse d’air pur**: le fluide du côté froid est traité comme de l’air à 100 % avec le paquet de propriétés de Raoult. L’air humide ou d’autres fluides de refroidissement ne sont pas pris en charge.

2.  **Aéroréfrigérant 2, pas de modèle d’ailettes**: le modèle actuel calcule la surface extérieure des tubes nus (éq. [169](#eq:ac_area)) et ne tient pas compte des surfaces étendues (ailettes). Les utilisateurs de tubes à ailettes doivent appliquer à l’extérieur une correction équivalente d’efficacité d’ailette à $A$.

3.  **Aéroréfrigérant 2, correction d’écoulement croisé**: le facteur de correction $F$ est établi pour un arrangement à une calandre et deux passes côté tubes. Les autres configurations exigent un ajustement manuel de $F$.

4.  **Évaporateur à film tombant, pas de modèle de température de paroi**: le flux thermique est réparti uniformément sur la longueur des tubes (perte de charge linéaire); l’assèchement local et les effets de nucléation ne sont pas pris en compte.

5.  **Évaporateur à film tombant, flash d’équilibre à chaque pas**: le modèle suppose l’équilibre thermodynamique à chaque pas d’intégration, ce qui revient à supposer un temps de séjour infiniment long. Les limitations du transfert de matière ne sont pas modélisées.

6.  **Commutateurs de courants, évaluation instantanée**: l’expression booléenne est évaluée une fois par itération du solveur avec les propriétés actuelles du courant. Aucune logique d’hystérésis ni de bande morte n’est intégrée; les utilisateurs qui ont besoin d’une hystérésis doivent l’implémenter dans un script Python personnalisé.

7.  **Mappeur de courants de matière, pas de bilan d’énergie**: les remplacements de propriétés (température, pression, débit) sont appliqués directement, sans vérifier un bilan global d’énergie ou de matière autour du bloc. Il appartient à l’utilisateur de s’assurer que les valeurs remplacées sont physiquement cohérentes.

8.  **Exigence Premium**: toutes les opérations unitaires supplémentaires exigent un abonnement DWSIM Premium Supporter actif.

#### Réacteur de polymérisation radicalaire

##### Aperçu

Le **Réacteur de polymérisation** (*Polymerization Reactor*) modélise une polymérisation radicalaire homogène et isotherme d’un ou de deux monomères. Il résout les bilans de population en régime permanent ou transitoire par la *méthode des moments* et fournit la conversion du monomère, les masses molaires moyennes en nombre et en poids ($M_n$, $M_w$), l’indice de polydispersité (PDI) et, pour deux monomères, la composition du copolymère. Une même cuve peut être exploitée de quatre manières:

- **Réacteur agité continu (CSTR)**: un réacteur parfaitement mélangé résolu en régime permanent; la composition est fixée à la condition de sortie.

- **Écoulement piston / discontinu (PFR)**: les bilans sont intégrés le long du temps de séjour; la composition dérive à mesure que le monomère le plus réactif s’épuise.

- **Semi-continu**: une charge initiale plus une alimentation dosée; l’ajout du monomère réactif maintient constante la composition du copolymère.

- **Mode dynamique**: le réacteur est piloté par l’intégrateur dynamique de DWSIM comme une rétention bien mélangée, ce qui produit les trajectoires transitoires de conversion et de masse molaire.

Le modèle cinétique suit le schéma radicalaire standard : décomposition de l’amorceur, propagation, terminaison par combinaison et par dismutation, et transfert de chaîne au monomère et à un solvant ou à un agent de transfert de chaîne. Pour deux monomères, le *modèle terminal* est utilisé, les moyennes de masse molaire étant obtenues par la méthode des constantes de vitesse pseudo-cinétiques . L’effet d’auto-accélération (effet de gel) est disponible comme réduction facultative des constantes de vitesse en fonction de la conversion.

##### Topologie des courants {#topologie-des-courants-5}







| **Port** | **Sens** | **Description** |
|:---|:---|:---|
| Alimentation | Entrée (matière) | Monomère(s), amorceur, solvant / agent de transfert facultatif |
| Produit | Sortie (matière) | Alimentation n’ayant pas réagi plus le polymère |
| Énergie | Entrée (énergie) | Puissance thermique (modes isotherme / température de sortie) |



Le monomère, l’amorceur, le solvant facultatif et le polymère produit sont identifiés par des noms de composés configurables. Le polymère produit est un pseudo-composé non volatil déjà présent dans le schéma de procédé (par exemple un polymère PC-SAFT); sa masse molaire est fixée à la valeur calculée de $M_n$. Les corrélations de capacité calorifique d’un pseudo-composé sont stockées par kmol à sa masse molaire, de sorte que le réacteur les met à l’échelle du même facteur que la masse molaire: la capacité calorifique massique du polymère, et avec elle son enthalpie massique, reste celle de sa chimie quelle que soit la longueur de chaîne. Le choix d’un second monomère fait passer le réacteur au modèle de copolymérisation binaire.

##### Schéma cinétique {#sec:poly_kinetics}

Chaque constante de vitesse est de la forme d’Arrhenius $k = A\,\exp(-E/RT)$, avec le facteur pré-exponentiel $A$ en s$^{-1}$ (amorceur) ou en L mol$^{-1}$ s$^{-1}$ (bimoléculaire) et l’énergie d’activation $E$ en J mol$^{-1}$. Pour un seul monomère, les étapes élémentaires sont



<a id="eq:poly_init"></a><a id="eq:poly_prop"></a><a id="eq:poly_term"></a><a id="eq:poly_transfer"></a>

\[
\begin{align}
    \text{Initiation:}    &\quad \ce{I ->[k_d] 2R^{.}}, \qquad
                                  \ce{R^{.} + M ->[k_i] P_1^{.}} \tag{183}\\
    \text{Propagation:}   &\quad \ce{P_n^{.} + M ->[k_p] P_{n+1}^{.}} \tag{184}\\
    \text{Termination:}   &\quad \ce{P_n^{.} + P_m^{.} ->[k_{tc}] D_{n+m}}, \quad
                                  \ce{P_n^{.} + P_m^{.} ->[k_{td}] D_n + D_m} \tag{185}\\
    \text{Transfer:}      &\quad \ce{P_n^{.} + M ->[k_{trM}] D_n + P_1^{.}}, \quad
                                  \ce{P_n^{.} + S ->[k_{trS}] D_n + P_1^{.}} \tag{186}
\end{align}
\]


où $I$ est l’amorceur, $M$ le monomère, $S$ le solvant ou l’agent de transfert de chaîne, $P_n^{.}$ un radical vivant de longueur $n$ et $D_n$ une chaîne morte. La constante de terminaison totale est $k_t = k_{tc} + k_{td}$.

###### Population de radicaux

La concentration en radicaux vivants est obtenue par l’hypothèse de l’état quasi stationnaire (la durée de vie des radicaux est très inférieure au temps du réacteur), ce qui donne le résultat classique


<a id="eq:poly_mu0"></a>

\[
\mu_0 = \sqrt{\frac{f\,k_d\,[I]}{k_t}}\tag{187}
\]


où $f$ est l’efficacité de l’amorceur et $\mu_0$ est la concentration totale en radicaux vivants (le moment vivant d’ordre zéro).

##### CSTR en régime permanent {#sec:poly_cstr}

Dans un réacteur parfaitement mélangé de volume $V$ alimenté au débit volumique $Q$, le temps de séjour est $\theta = V/Q$. L’amorceur se décompose selon une cinétique d’ordre un, de sorte que sa concentration de sortie s’exprime sous forme explicite,


<a id="eq:poly_initiator"></a>

\[
[I] = \frac{[I]_{\mathrm{in}}}{1 + k_d\,\theta}\tag{188}
\]


et le monomère, consommé par la propagation et le transfert au monomère, obéit à


<a id="eq:poly_monomer"></a>

\[
[M] = \frac{[M]_{\mathrm{in}}}{1 + \theta\,(k_p + k_{trM})\,\mu_0},
    \qquad
    X = 1 - \frac{[M]}{[M]_{\mathrm{in}}},
    \qquad
    R_p = k_p\,\mu_0\,[M]\tag{189}
\]


où $X$ est la conversion et $R_p$ la vitesse de polymérisation.

###### Méthode des moments

Avec la fermeture la plus probable (exacte à la limite des chaînes longues), les moments vivants sont fixés par la probabilité de propagation


<a id="eq:poly_alpha"></a>

\[
\alpha = \frac{k_p\,[M]}{k_p\,[M] + \Psi},
    \qquad
    \Psi = k_t\,\mu_0 + k_{trM}\,[M] + k_{trS}\,[S]\tag{190}
\]


où $\Psi$ est la vitesse totale d’arrêt de chaîne. Les deux premiers moments vivants sont


<a id="eq:poly_livemoments"></a>

\[
\mu_1 = \frac{\mu_0}{1-\alpha},
    \qquad
    \mu_2 = \frac{\mu_0\,(1+\alpha)}{(1-\alpha)^2}\tag{191}
\]


Les chaînes mortes sont générées par la terminaison et le transfert. En écrivant la vitesse de transfert sous la forme $\tau = k_{trM}\,[M] + k_{trS}\,[S]$, les termes sources des moments sont


<a id="eq:poly_G0"></a><a id="eq:poly_G1"></a><a id="eq:poly_G2"></a>

\[
\begin{align}
    G_0 &= \tau\,\mu_0 + \left(k_{td} + \tfrac{1}{2}k_{tc}\right)\mu_0^2
    \tag{192}\\
    G_1 &= \tau\,\mu_1 + k_t\,\mu_0\,\mu_1
    \tag{193}\\
    G_2 &= \tau\,\mu_2 + k_t\,\mu_0\,\mu_2 + k_{tc}\,\mu_1^2
    \tag{194}
\end{align}
\]


Le facteur $\tfrac{1}{2}k_{tc}$ dans $G_0$ compte une chaîne morte par événement de combinaison, tandis que le terme $k_{tc}\,\mu_1^2$ dans $G_2$ est la convolution de deux chaînes qui se combinent. Dans un CSTR, les chaînes mortes sont seulement générées puis évacuées, de sorte que chaque moment mort est explicite,


<a id="eq:poly_deadmoments"></a>

\[
\lambda_k = \theta\,G_k\tag{195}
\]


et les moyennes de masse molaire en découlent directement:


<a id="eq:poly_mnmw"></a>

\[
M_n = M_0\,\frac{\lambda_1}{\lambda_0},
    \qquad
    M_w = M_0\,\frac{\lambda_2}{\lambda_1},
    \qquad
    \mathrm{PDI} = \frac{\lambda_0\,\lambda_2}{\lambda_1^2}\tag{196}
\]


où $M_0$ est la masse molaire du monomère. À la limite des chaînes longues, la polydispersité atteint les valeurs théoriques de $3/2$ pour une terminaison uniquement par combinaison et de $2$ pour une terminaison uniquement par dismutation ; le transfert de chaîne l’élargit vers $2$.

##### Copolymérisation binaire (modèle terminal) {#sec:poly_copolymer}

Avec un second monomère, le réacteur utilise le modèle terminal, dans lequel la réactivité d’une chaîne en croissance ne dépend que du motif terminal. La propagation est décrite par les deux constantes d’homopropagation $k_{p,11}$, $k_{p,22}$ et par les deux rapports de réactivité


<a id="eq:poly_ratios"></a>

\[
r_1 = \frac{k_{p,11}}{k_{p,12}},
    \qquad
    r_2 = \frac{k_{p,22}}{k_{p,21}}\tag{197}
\]


La fraction de radicaux qui se terminent par le monomère 1 découle de l’état stationnaire des types de radicaux,


<a id="eq:poly_phi"></a>

\[
\phi_1 = \frac{k_{p,21}\,[M_1]}{k_{p,21}\,[M_1] + k_{p,12}\,[M_2]}\tag{198}
\]


et la composition instantanée du copolymère est donnée par l’équation de Mayo-Lewis


<a id="eq:poly_mayolewis"></a>

\[
F_1 = \frac{r_1 f_1^2 + f_1 f_2}
               {r_1 f_1^2 + 2 f_1 f_2 + r_2 f_2^2}\tag{199}
\]


où $f_i = [M_i]/([M_1]+[M_2])$ est la fraction molaire du monomère et $F_1$ est la fraction molaire du monomère 1 dans le copolymère formé. Le réacteur retrouve $F_1$ directement à partir des vitesses de consommation des monomères, de sorte qu’il est identique à l’éq. [199](#eq:poly_mayolewis) par construction.

###### Masse molaire par la méthode pseudo-cinétique

Les moyennes de masse molaire sont obtenues en traitant la copolymérisation comme une homopolymérisation avec des constantes de vitesse pseudo-cinétiques (moyennées sur la fraction de radicaux) . La constante de pseudo-propagation est $\bar{k}_p = R_p/(\mu_0\,[M])$ avec $[M] = [M_1]+[M_2]$, la constante moyenne de transfert au monomère est $\bar{k}_{trM} = \phi_1 k_{trM,1} + \phi_2 k_{trM,2}$, et la masse moyenne du motif de répétition est


<a id="eq:poly_mbar"></a>

\[
\bar{M} = F_1\,M_{0,1} + (1 - F_1)\,M_{0,2}\tag{200}
\]


Les équations [190](#eq:poly_alpha)–[196](#eq:poly_mnmw) s’appliquent alors avec $k_p \to \bar{k}_p$, $M_0 \to \bar{M}$ et les termes de transfert construits à partir des constantes moyennées. Les rapports de réactivité ne sont modifiés ni par le transfert de chaîne ni par l’effet de gel, de sorte que la composition et la masse molaire sont découplées: la composition suit toujours l’éq. [199](#eq:poly_mayolewis), tandis que le transfert et l’effet de gel n’agissent que sur la longueur de chaîne.

##### Effet de gel (Trommsdorff) {#sec:poly_gel}

À conversion élevée, le milieu s’épaissit et la terminaison des chaînes devient contrôlée par la diffusion, ce qui provoque une auto-accélération . Cela est représenté par un facteur multiplicatif $g(X) \in (0,1]$ sur la constante de terminaison et, en option, sur la constante de propagation près de la vitrification (l’effet de verre), de la forme empirique exponentielle-polynomiale


<a id="eq:poly_gel"></a>

\[
g(X) = \exp\!\left[-\left(c_1 X + c_2 X^2 + c_3 X^3\right)\right]\tag{201}
\]


de sorte que $k_t(X) = k_{t,0}\,g_t(X)$ et $k_p(X) = k_{p,0}\,g_p(X)$. Comme les facteurs dépendent de la conversion, qui dépend d’eux, ils sont résolus par une itération de point fixe autour des bilans du réacteur; avec le modèle par défaut désactivé ($g \equiv 1$), la cinétique est inchangée. Une valeur plus faible de $k_t$ augmente à la fois la conversion et la masse molaire, ce qui reproduit l’auto-accélération observée.

##### Fonctionnement en écoulement piston et en discontinu {#sec:poly_pfr}

Un réacteur à écoulement piston (de façon équivalente un réacteur discontinu, le temps de séjour étant lu comme le temps de réaction) n’est pas parfaitement mélangé dans le sens de l’écoulement, de sorte que la composition *dérive* à mesure que la conversion progresse. Les bilans du monomère, de l’amorceur, des moments des chaînes mortes et du monomère incorporé sont intégrés le long du temps de séjour par une méthode de Runge-Kutta d’ordre quatre, la cinétique instantanée des sections [CSTR en régime permanent](#sec:poly_cstr) et [Copolymérisation binaire (modèle terminal)](#sec:poly_copolymer) étant évaluée ponctuellement. Le réacteur fournit à la fois la composition *instantanée* (la valeur de Mayo-Lewis au rapport local de monomères, qui évolue le long du réacteur) et la composition *cumulée* (la moyenne sur tout le polymère formé),


<a id="eq:poly_cumcomp"></a>

\[
F_1^{\mathrm{cum}} = \frac{\Psi_1}{\Psi_1 + \Psi_2}\tag{202}
\]


où $\Psi_i$ est le nombre total de moles du monomère $i$ incorporées dans les chaînes. Pour une alimentation non azéotropique, les deux divergent à mesure que le monomère le plus réactif s’épuise; à la composition azéotropique ($F_1 = f_1$), il n’y a pas de dérive. La polydispersité cumulée s’élargit au-delà de la limite de combinaison instantanée de $3/2$ à mesure que le réacteur discontinu accumule des chaînes formées dans des conditions changeantes.

##### Fonctionnement semi-continu et régulation de la composition {#sec:poly_semibatch}

Dans un réacteur semi-continu, la rétention augmente à mesure que l’alimentation est ajoutée, de sorte que les bilans sont écrits sur des quantités totales (moles, volume) plutôt que sur des concentrations et sont intégrés dans le temps. La politique d’alimentation est une charge initiale plus des débits d’alimentation molaire et volumique constants sur une fenêtre d’alimentation. Le dosage du monomère le plus réactif pendant l’opération maintient le rapport de monomères dans le réacteur, et donc la composition instantanée du copolymère, à peu près constant. C’est la voie industrielle vers un copolymère uniforme. À la limite où les monomères sont *affamés* (un flux de radicaux élevé et une alimentation lente), les monomères réagissent aussi vite qu’ils sont alimentés, de sorte que la composition du copolymère est égale à la composition de l’*alimentation* plutôt qu’à la valeur de Mayo-Lewis de ce rapport, et la dérive est supprimée.

##### Mode dynamique {#sec:poly_dynamic}

Lorsque le schéma de procédé est résolu en mode dynamique, l’intégrateur de DWSIM fait avancer le réacteur comme une rétention bien mélangée: à chaque pas d’intégration, l’alimentation d’entrée est ajoutée à la rétention, la réaction est intégrée sur le pas, et la conversion, les moyennes de masse molaire et la composition sont mises à jour à partir de l’état cumulé. Charger la cuve puis couper l’alimentation reproduit la trajectoire d’un réacteur discontinu; doser l’alimentation reproduit la trajectoire semi-continue. Le pas est sous-intégré en interne, de sorte qu’un pas d’intégration grossier reste précis. Le fonctionnement est isotherme.

##### Bilan d’énergie {#sec:poly_energy}

La chaleur dégagée par la polymérisation est proportionnelle au monomère converti,


<a id="eq:poly_qgen"></a>

\[
\dot{Q}_{\mathrm{gen}} = \dot{n}_{\mathrm{conv}}\,(-\Delta H_p)\tag{203}
\]


où $\dot{n}_{\mathrm{conv}}$ est la vitesse molaire d’ajout de monomère aux chaînes (les deux monomères en mode copolymère) et $\Delta H_p < 0$ est la chaleur de polymérisation par mole de monomère. En fonctionnement isotherme ou à température de sortie imposée, la puissance thermique maintient le réacteur à la température fixée, $\dot{Q} = \dot{m}\,c_p\,(T_r - T_{\mathrm{in}}) - \dot{Q}_{\mathrm{gen}}$ (négative lorsque la chaleur est évacuée, ce qui est le cas habituel d’une polymérisation exothermique). En fonctionnement adiabatique, aucune chaleur n’est évacuée et l’élévation de température et la conversion sont couplées par l’éq. [203](#eq:poly_qgen) et par les constantes d’Arrhenius; elles sont résolues ensemble jusqu’à un point fixe.

###### Bilan de matière

Le polymère formé porte la masse du monomère ayant réagi, prise à la masse molaire du composé monomère, plus la masse de l’amorceur consommé, dont les fragments deviennent des groupes terminaux de chaîne. Le polymère déjà présent dans l’alimentation conserve sa masse et sort sous forme de moles du même composé au nouveau $M_n$. Le débit massique du produit est donc égal au débit massique de l’alimentation, et le monomère n’ayant pas réagi dans le produit correspond à la conversion indiquée.

##### Émission de la distribution de masses molaires {#sec:poly_mwd}

Par défaut, le polymère quitte le réacteur sous la forme d’un seul composé regroupé dont la masse molaire est fixée à $M_n$. En option, le réacteur émet une véritable distribution de masses molaires: la distribution de Schulz-Zimm ou log-normale qui reproduit les $M_n$ et $M_w$ calculés est discrétisée en un ensemble de coupes de pseudo-composés qui partagent les paramètres du polymère de base, et la masse ayant réagi est répartie sur les coupes de sorte que la masse totale et la masse molaire moyenne en nombre soient conservées. Un ensemble de coupes non volatiles permet au paquet de propriétés en aval de traiter la dévolatilisation (entraînement du monomère résiduel pendant que le polymère reste dans le liquide). Chaque coupe est un clone du polymère de base à sa propre masse molaire, avec ses corrélations de capacité calorifique mises à l’échelle de la même façon, de sorte que toutes les coupes ont la même capacité calorifique massique que le polymère de base.

##### Paramètres du modèle {#sec:poly_parameters}

###### Configuration







| **Paramètre**                 | **Symbole**    | **Unité SI**   |
|:------------------------------|:---------------|:---------------|
| Volume du réacteur            | $V$          | m$^3$        |
| Température de fonctionnement | $T_r$        | K              |
| Chaleur de polymérisation     | $\Delta H_p$ | J mol$^{-1}$ |
| Efficacité de l’amorceur      | $f$          | –              |



###### Constantes de vitesse d’Arrhenius

Chaque constante est saisie sous la forme d’un facteur pré-exponentiel $A$ et d’une énergie d’activation $E$: décomposition de l’amorceur ($k_d$), propagation ($k_p$), terminaison par combinaison ($k_{tc}$) et par dismutation ($k_{td}$), transfert au monomère ($k_{trM}$) et transfert au solvant ($k_{trS}$). En mode copolymère, le second monomère ajoute sa constante de propagation $k_{p,22}$, sa constante de transfert au monomère, sa masse molaire et les deux rapports de réactivité $r_1$, $r_2$. Un préréglage styrène/AIBN (homopolymère) et un préréglage styrène/méthacrylate de méthyle (copolymère) sont fournis comme points de départ et doivent être remplacés par des données du système étudié.

###### Effet de gel et distribution

Le modèle de gel est désactivé par défaut. Lorsqu’il est activé, les coefficients de terminaison $c_1$, $c_2$, $c_3$ (et éventuellement les coefficients de propagation) de l’éq. [201](#eq:poly_gel) sont fournis par l’utilisateur. L’émission de la distribution est commandée par le nombre de coupes et la forme de la distribution.

##### Hypothèses et limites

1.  **Milieu homogène et isotherme**: le contenu du réacteur est une seule phase bien mélangée (CSTR, semi-continu, dynamique) ou un courant à écoulement piston (PFR), à température uniforme. Les polymérisations en émulsion, en suspension et par précipitation ne sont pas représentées.

2.  **Radicaux en état quasi stationnaire**: la population de radicaux vivants suit l’éq. [187](#eq:poly_mu0); on suppose que la durée de vie des radicaux est très inférieure au temps du réacteur ou du pas.

3.  **Fermeture des chaînes longues / la plus probable**: les moments des radicaux vivants sont fermés par la distribution la plus probable, exacte à la limite des chaînes longues.

4.  **Modèle terminal de copolymérisation**: la réactivité ne dépend que du motif terminal; les effets du motif pénultième ne sont pas inclus. La masse molaire utilise la moyenne pseudo-cinétique, et le transfert au monomère est pris indépendant du monomère dont l’atome est arraché.

5.  **Masse volumique constante**: le débit volumique (et, en semi-continu, le volume de la rétention) sont additifs dans l’alimentation; la variation de volume due à la réaction est négligée.

6.  **Effet de gel empirique**: les facteurs de gel et de verre sont une corrélation empirique en fonction de la conversion (éq. [201](#eq:poly_gel)); les coefficients sont propres à chaque système et doivent être ajustés sur des données.

##### Procédure de résolution numérique

1.  Lire les conditions de l’alimentation et les débits molaires de monomère, d’amorceur et de solvant facultatif; former les concentrations d’entrée et le temps de séjour $\theta = V/Q$.

2.  Déterminer la température de réaction $T_r$ à partir du mode de fonctionnement (isotherme, température de sortie ou adiabatique); en fonctionnement adiabatique, itérer $T_r$ et la conversion jusqu’à un point fixe par le bilan d’énergie.

3.  Résoudre la cinétique à $T_r$:

    1.  *CSTR:* les bilans sous forme explicite (éqs. [188](#eq:poly_initiator)–[195](#eq:poly_deadmoments)), avec un point fixe externe pour les facteurs de gel et, en mode copolymère, une itération interne pour les bilans couplés des monomères.

    2.  *PFR / discontinu:* intégrer les bilans le long du temps de séjour par Runge-Kutta.

    3.  *Semi-continu / dynamique:* intégrer dans le temps les bilans en quantités totales, en ajoutant l’alimentation à chaque pas.

4.  Former $M_n$, $M_w$, le PDI (éq. [196](#eq:poly_mnmw)) et, en mode copolymère, la composition (éq. [199](#eq:poly_mayolewis) ou [202](#eq:poly_cumcomp)).

5.  Appliquer le bilan d’énergie (éq. [203](#eq:poly_qgen)) et fixer la puissance thermique.

6.  Écrire la sortie: le ou les monomères n’ayant pas réagi et l’amorceur, plus le polymère (le monomère ayant réagi et l’amorceur consommé, ainsi que tout polymère de l’alimentation à sa propre masse) comme composé regroupé à $M_n$ ou comme distribution émise.

##### Déroulement typique d’utilisation

1.  Ajoutez au schéma de procédé le polymère produit comme composé non volatil (par exemple un polymère PC-SAFT), puis ajoutez le ou les monomères et l’amorceur.

2.  Déposez le bloc *Réacteur de polymérisation* (*Polymerization Reactor*) et connectez les courants d’alimentation, de produit et (pour un fonctionnement isotherme ou à température de sortie imposée) d’énergie.

3.  Dans l’éditeur, sélectionnez le modèle d’écoulement (CSTR, PFR/discontinu) et le mode de fonctionnement (isotherme, adiabatique, température de sortie). Affectez les composés monomère, amorceur, solvant facultatif et polymère produit; pour un copolymère, affectez aussi le second monomère et les rapports de réactivité.

4.  Chargez un préréglage ou saisissez les constantes d’Arrhenius, l’efficacité de l’amorceur, la chaleur de polymérisation et, en option, les coefficients de gel.

5.  Pour émettre une distribution de masses molaires, réglez le nombre de coupes et la forme, générez les coupes et activez l’émission de la distribution.

6.  Lancez la simulation et lisez la conversion, $M_n$, $M_w$, le PDI et la composition du copolymère dans l’onglet **Résultats** (*Results*). Pour une étude transitoire, configurez un programme dynamique et suivez la conversion et la masse molaire au cours du temps.

##### Exemple commenté

Une polymérisation du styrène en masse amorcée par l’AIBN à 60 °C dans un CSTR avec un temps de séjour d’une heure et 0.02 mol L$^{-1}$ d’amorceur donne quelques pour cent de conversion, une masse molaire moyenne en nombre de l’ordre de $10^5$ g mol$^{-1}$ et une polydispersité proche de la limite de combinaison de $1.5$, légèrement élargie par le transfert au monomère. Si l’on remplace le styrène par une alimentation styrène/méthacrylate de méthyle et que l’on affecte les rapports de réactivité $r_1 = 0.52$, $r_2 = 0.46$, on obtient un copolymère presque alterné (les deux rapports sont inférieurs à un): pour une alimentation équimolaire, la composition instantanée est proche de $0.5$, et la même alimentation utilisée en discontinu jusqu’à une conversion élevée montre la fraction de styrène qui dérive à la baisse à mesure que le monomère le plus rapide s’épuise, alors qu’une alimentation semi-continue en régime d’affamement au rapport cible maintient la composition constante.

#### Dépressurisation de récipients (décompression) {#sec:vessel_depressurization}

##### Aperçu

L’outil **Dépressurisation de récipients** (*Vessel Depressurization*, menu Dynamique, à la fois dans l’interface classique et dans l’interface multiplateforme) calcule l’historique de pression, de température, du débit rejeté et de la température de paroi d’un récipient qui est décomprimé à travers un diaphragme de restriction ou une vanne de décompression, ou qui est exposé à un feu de nappe pendant qu’il se décharge. Il répond aux questions que pose une étude de dépressurisation au sens de la norme API Standard 521 : combien de temps le récipient met pour atteindre une pression cible, quelles sont les températures minimales du fluide et du métal (la vérification de la température minimale de calcul du métal), quel débit de décharge un feu impose et à quelle température monte le métal non mouillé.

L’outil prend comme source un courant de matière du schéma de procédé, qui fournit la composition et le paquet de propriétés (dans l’interface classique, il peut aussi être rattaché à un courant par Utilitaires, Ajouter un utilitaire). Tout le reste est saisi dans l’utilitaire lui-même: pression et température initiales, niveau de liquide initial, orientation et dimensions du récipient, type de fonds, épaisseur et matériau de la paroi, hauteur de la tubulure de sortie, alésage du diaphragme et coefficient de décharge (ou un $C_v$ de vanne), contre-pression, temps d’ouverture de la vanne, cas thermique (adiabatique, feu ou isotherme), température ambiante, paramètres de feu de l’API 521, pas de temps et durée. Les résultats sont un récapitulatif (temps jusqu’à la pression d’arrêt, débit de pointe, masse rejetée, températures minimales du fluide et de la paroi, température maximale de la paroi sèche), trois courbes (pression, températures, débit rejeté) et la série temporelle complète, qui peut être exportée.

L’utilitaire exécute les mêmes modèles dynamiques de récipient et de vanne que ceux d’un schéma de procédé dynamique; il construit un schéma de procédé privé avec un récipient, une vanne de décompression et un puits, et l’intègre avec l’intégrateur standard. Les propriétés dynamiques décrites ci-dessous sont donc aussi disponibles sur un bloc Récipient d’une simulation dynamique.

##### Contenu du récipient

Le récipient est un volume rigide $V$ qui contient une masse $m$ de fluide à une température $T$ et une pression $P$ uniformes. Sur un pas de temps $\Delta t$, le contenu varie selon les débits d’entrée et de sortie,


\[
m_{1} = m_{0} + \sum_{\text{in}} \dot{m}_{i}\,\Delta t
              - \sum_{\text{out}} \dot{m}_{o}\,\Delta t ,
\]


et, avec la propriété **Rigorous Energy Balance (UV)** activée, l’énergie interne varie selon l’enthalpie entrante et sortante et selon la chaleur reçue par la paroi,


<a id="eq:blowdown_uv"></a>

\[
U_{1} = m_{0}\,h_{0} - P_{0}\,V
            + \sum_{\text{in}} \dot{m}_{i} h_{i}\,\Delta t
            - \sum_{\text{out}} \dot{m}_{o} h_{o}\,\Delta t
            + Q\,\Delta t .\tag{204}
\]


Le nouvel état est la solution d’un flash volume-énergie interne: la température et la pression auxquelles le mélange de masse $m_{1}$ occupe exactement $V$ avec l’énergie interne $U_{1}$. Le flash est résolu comme une recherche externe sur la température, fermée par un flash volume-température pour la pression, de sorte que le contenu se trouve toujours sur la surface pression-volume-température-énergie propre au paquet de propriétés. Un gaz qui se détend à travers le diaphragme se refroidit donc le long de l’isentrope corrigée de la chaleur qu’il reçoit, un liquide en ébullition se refroidit le long de sa courbe de bulle, et un feu chauffe le contenu et augmente sa pression. Avec le bilan d’énergie désactivé, le comportement historique est conservé: le contenu est soumis à un flash à température constante, ce qui correspond au cas isotherme.

Deux détails des flashs en volume comptent pour une décompression. Un composé pur (ou un mélange à plus de 99.9 % d’un seul composé, ce que devient un inventaire de CO$_2$ ou de vapeur d’eau épuisé) n’a pas de fenêtre de pression diphasique: à une température donnée, il est liquide au-dessus de sa pression de vapeur, vapeur en dessous, et toute répartition se fait exactement à cette pression. Le flash volume-température traite ce cas avec la pression de bulle du paquet et la règle du levier entre les volumes de liquide saturé et de vapeur saturée. Un liquide comprimé prend son volume saturé à la corrélation de masse volumique du liquide du paquet et sa compression à l’équation d’état, de sorte que la pression, le volume et l’énergie interne proviennent d’une même surface cohérente; la correction de pression des corrélations de masse volumique est beaucoup trop raide près du point critique, et utilisée seule elle fait perdre à un récipient plein de liquide l’essentiel de sa pression dès le premier pas. Au-dessus du lieu critique du mélange, où il n’existe pas de point de bulle, la phase dense prend son volume à l’équation d’état.

La propriété **Minimum Pressure** est un plancher: un récipient mis à l’atmosphère, ou équipé d’un casse-vide, reste à cette pression et conserve son niveau de liquide une fois la décompression terminée.

##### Sorties

Le niveau de liquide découle du volume de liquide du flash et de la géométrie du récipient (cylindre vertical ou horizontal avec les fonds choisis). La sortie de gaz évacue de la vapeur tant que le niveau est sous sa tubulure et du liquide dès que le niveau l’a atteinte, avec un mélange pondéré en masse sur une courte bande de transition afin que l’intégration ne voie jamais d’échelon. Avec la tubulure en haut (valeur par défaut), un récipient plein de liquide se décomprime sous forme de liquide jusqu’à ce qu’un espace gazeux se forme; avec la tubulure à mi-hauteur, une conduite décomprimée par un trou à son extrémité évacue du liquide jusqu’à ce que le niveau passe sous le trou; une tubulure située sous le haut est prise comme un trou qui couvre son propre diamètre, de sorte que la sortie évacue un mélange tant que le niveau se trouve dans ce diamètre. Avec l’option **Gas Outlet Homogeneous**, la sortie prend le contenu à son titre global tant que les deux phases existent, ce qui est l’écoulement diphasique homogène d’une conduite décomprimée par un trou à son extrémité, où l’écoulement balaie le liquide vers le trou. La sortie de liquide est l’image inverse: elle évacue du liquide tant que le niveau est au-dessus de sa tubulure et du gaz dès que le niveau est passé en dessous, ce qui est le cas de passage de gaz dont il faut vérifier les effets sur un système aval à basse pression. La fraction de gaz de la sortie de liquide et la fraction de liquide de la sortie de gaz sont indiquées comme propriétés en lecture seule.

##### Diaphragme de décompression

La vanne de décompression est un bloc Vanne en mode $K_v$ avec l’option **Use Orifice Flow**, définie par son alésage $d$ et son coefficient de décharge $C_d$. Le débit massique est celui d’une tuyère à équilibre homogène sur l’isentrope propre au paquet de propriétés. Le fluide se détend de l’état du récipient $(h_{0}, s_{0})$ jusqu’à une pression au col $P_{t}$ le long de l’isentrope, et le flux massique est


<a id="eq:blowdown_hem"></a>

\[
G(P_{t}) = \frac{\sqrt{2\,\left[h_{0} - h(P_{t}, s_{0})\right]}}
                    {v(P_{t}, s_{0})} ,
    \qquad
    \dot{m} = C_d\,\frac{\pi d^{2}}{4}\,\max_{P_{2} \le P_{t} \le P_{1}} G(P_{t}) ,\tag{205}
\]


où $v$ est le volume massique du mélange (éventuellement diphasique) au col. Le flux augmente à mesure que la pression au col diminue, jusqu’à ce que le mélange atteigne sa propre vitesse du son; l’écoulement est alors bloqué et ne réagit plus à la contre-pression. Pour un gaz parfait, cela se réduit à la formule classique de la tuyère avec le rapport de pression critique $(2/(k+1))^{k/(k-1)}$. Pour un fluide supercritique dense ou un liquide qui se vaporise brutalement, le point de blocage se situe bien au-dessus du rapport du gaz parfait, ce qui est le cas pour lequel une vanne de décompression ou une fuite sur une conduite à haute pression doit être dimensionnée . La pression au col est recherchée par une méthode de section dorée sur le logarithme de la pression, ou par une courte recherche de gradient à partir du col du pas de temps précédent, et elle est indiquée par la vanne. Quand le flash isentropique ne peut pas être suivi, les formes fermées sont utilisées en repli: la tuyère de gaz parfait pour un gaz et $C_d A \sqrt{2 \rho \Delta P}$ pour un liquide. L’ouverture de la vanne peut être progressive de façon linéaire sur un temps donné, ce qui met à l’échelle la section ouverte.

Une vanne définie par son coefficient de débit utilise à la place les formes de dimensionnement ISA/IEC 60534 du bloc Vanne, avec le blocage pour un gaz et la forme diphasique pour une entrée mixte.

##### Paroi et transfert de chaleur

Avec la propriété **Split Wall (Wetted/Dry)** activée, la paroi est formée de deux segments métalliques, celui mouillé par le liquide et celui en contact avec la vapeur, dont les surfaces suivent le niveau de liquide. Chaque segment est une dalle de conduction unidimensionnelle sur l’épaisseur de la paroi, discrétisée en trois à douze nœuds et intégrée implicitement (Euler rétrograde avec une résolution tridiagonale), de sorte que les parois minces n’exigent pas un pas de temps plus petit que celui du récipient lui-même. Le nœud intérieur échange de la chaleur avec le fluide par le coefficient de film de la phase qu’il touche, le nœud extérieur avec l’ambiance par le coefficient externe et reçoit tout flux solaire ou de feu. Les températures de la surface intérieure sont celles qui sont indiquées et suivies comme températures minimales de la paroi mouillée et de la paroi sèche, ce que regarde un thermocouple ou la vérification de la température minimale de calcul du métal; le nœud le plus chaud du segment sec est la température maximale de la paroi sèche dans le cas du feu.

Un récipient au repos n’a pas de convection forcée, de sorte que les coefficients de film sont ceux de la convection naturelle turbulente sur une paroi,


<a id="eq:blowdown_natconv"></a>

\[
\mathrm{Nu} = 0.13\,(\mathrm{Gr}\,\mathrm{Pr})^{1/3}
    \quad \Rightarrow \quad
    h = 0.13\,k\left(\frac{g\,\beta\,|T_{w} - T|\,\rho^{2}}{\mu^{2}}\,\mathrm{Pr}\right)^{1/3} ,\tag{206}
\]


où l’échelle de longueur disparaît . Les propriétés sont celles du liquide pour le segment mouillé et de la vapeur pour le segment sec, évaluées à la pression du récipient, de sorte que le coefficient côté gaz diminue avec la masse volumique à mesure que le récipient se vide. Des planchers de 50 et 5 W/(m$^2$K) empêchent l’échange de s’annuler. Le **Internal Heat Transfer Factor** multiplie les deux coefficients; c’est le réglage d’une étude de sensibilité, et la validation ci-dessous montre ce qu’un facteur de 0.5 à 0.7 fait à une décompression froide. Lorsque le profil thermique du récipient est réglé sur un coefficient global défini par l’utilisateur, cette valeur est utilisée pour les deux segments à la place.

Dans le cas du feu, la chaleur absorbée par le liquide suit l’API 521 ,


<a id="eq:blowdown_fire"></a>

\[
Q_{\text{fire}} = C\,F\,A_{w}^{0.82} ,\tag{207}
\]


avec $C = 43\,200$ W/m$^{1.64}$ lorsque le drainage est adéquat et que la lutte contre l’incendie est rapide, et $70\,900$ sinon, $F$ étant le facteur d’environnement et $A_{w}$ la surface mouillée à moins de 7.6 m du sol, comptée à partir de **Vessel Bottom Elevation**. Le métal mouillé reste à la température du liquide, comme l’API 521 le suppose pour une paroi doublée par un liquide en ébullition. La paroi sèche reçoit sur sa face externe la densité de flux thermique **Fire Dry Wall Heat Flux** donnée par l’utilisateur et cède de la chaleur à la vapeur à travers la dalle de conduction, de sorte que la vapeur se surchauffe et que la température du métal non mouillé est suivie.

##### Intégration

Le récipient est intégré avec un pas explicite du premier ordre de la longueur choisie; les flashs et la paroi sont résolus implicitement dans le pas. Un pas de 0.5 à 1 s convient à une décompression de gaz de quelques minutes; un récipient plein de liquide, dont la pression chute de plusieurs mégapascals par kilogramme rejeté, exige 0.1 à 0.2 s jusqu’à ce qu’un espace gazeux se forme. L’exécution s’arrête à la durée donnée ou lorsque la pression d’arrêt est atteinte, et un avertissement est émis si l’intégration s’arrête prématurément.

##### Validation

Le modèle a été vérifié par rapport à une solution analytique, à son propre paquet de propriétés et aux cas publiés ci-dessous. Toutes les exécutions utilisent le paquet de Peng-Robinson. Les tests font partie de la suite de tests du moteur (`DepressurizationValidationTests`), de sorte que les valeurs sont reproduites à chaque compilation.

###### Décompression d’un gaz parfait

La décompression adiabatique d’un gaz parfait à travers un diaphragme en écoulement bloqué a une solution analytique: avec $a = (C_d A/V)\,c_0\,\psi$, $\psi = (2/(k+1))^{(k+1)/(2(k-1))}$ et $c_0 = \sqrt{k R T_0/M}$,


\[
\frac{P}{P_0} = \left[1 + \tfrac{k-1}{2}\,a\,t\right]^{-2k/(k-1)},
    \qquad
    \frac{T}{T_0} = \left[1 + \tfrac{k-1}{2}\,a\,t\right]^{-2} .
\]


Le méthane à 10 bar et 300 K est à moins de 2 % du gaz parfait. Sur une décompression de 280 s jusqu’à 2 bar, le modèle suit la courbe de pression à 0.8 % près et la température à 5 K près (la solution analytique prend un $k$ constant; le $c_p$ du paquet varie avec la température).

###### Isentrope d’un gaz réel

Avec la paroi désactivée, le contenu d’une décompression doit rester sur l’isentrope du paquet de propriétés. Une décompression de 60 à 5 bar d’un gaz réel reste à moins de 1.4 K de la température qu’un flash pression-entropie donne à la même pression, ce qui est la dérive du pas explicite.

###### Décompression d’azote de Haque et al. {#décompression-dazote-de-haque-et-al.}

Haque, Richardson, Saville, Chamberlain et Shirvill ont décomprimé de l’azote de 150 bar et d’environ 20 $^{\circ}$C dans un récipient vertical de 0.273 m de diamètre intérieur $\times$ 1.524 m avec une paroi en acier au carbone de 25 mm à travers un diaphragme supérieur de 6.35 mm; l’enregistrement est retracé dans la revue de Shafiq et al. , fig. 5b, sous forme de variations par rapport à la température initiale. Le tableau [9](#tab:blowdown_haque) compare l’exécution à la figure. La paroi est reproduite, la pression est reproduite, et le minimum du gaz ressort 15 à 20 K plus chaud que le minimum mesuré avec le coefficient de convection naturelle estimé; un facteur de 0.6 à 0.7 sur le coefficient reproduit la courbe mesurée du gaz, ce qui explique que le facteur soit exposé. La limite adiabatique est donnée pour référence.



<a id="tab:blowdown_haque"></a>



| Grandeur | Mesuré | Modèle, facteur 1.0 | Modèle, facteur 0.5 | Adiabatique |
|:---|:--:|:--:|:--:|:--:|
| Baisse de température du gaz à son minimum | 108 K à $\approx$<!-- -->40 s | 90 K à 32 s | 115 K à 42 s | 230 K |
| Baisse de température du gaz à 100 s | 60 K | 43 K | 76 K | 214 K |
| Baisse de température de la paroi intérieure | 5.5 K | 4 K | 2.6 K | 0 |
| Temps pour atteindre la pression atmosphérique | $\approx$<!-- -->100 s | 2 bar à 82 s, 1 bar à 100 s | 2 bar à 84 s | 2 bar à 78 s |

Tableau 9: Décompression d’azote de Haque et al. : 150 bar, diaphragme de 6.35 mm, 0.0892 m$^3$, paroi de 25 mm.



###### Décompression de CO$_2$ de Fredenhagen et Eggers

Fredenhagen et Eggers ont décomprimé du CO$_2$ avec une impureté d’azote à partir d’un récipient de 0.05 m$^3$ plein de liquide et ventilé par le haut (0.242 m de diamètre intérieur), à 14 MPa et 298 K, à travers un diaphragme de 17 mm$^2$; les régimes transitoires de pression et de température sont retracés dans , fig. 10 et 11. La teneur en azote n’est pas donnée dans la revue et a été déduite du coude de l’enregistrement de pression à 8 MPa, la fin de la phase de remplissage liquide: 6 mol% donne une pression de bulle de 7.3 MPa à 286 K, et la courbe de bulle de Peng-Robinson se termine entre 7 et 8 % à cette température. Le récipient a été simulé avec une paroi en acier au carbone de 25 mm et $C_d = 0.8$. Le tableau [10](#tab:blowdown_co2) donne la comparaison pour le CO$_2$ pur et pour le mélange déduit. La phase diphasique, qui est celle qui nous intéresse, est reproduite à 0.5 MPa et 5 K près jusqu’à 100 s. La durée de la phase de remplissage liquide est correcte pour le CO$_2$ pur et trop courte pour le mélange, dont la phase dense est rendue par Peng-Robinson trop compressible près du lieu critique; à la fin de l’exécution, le mélange se refroidit trop vite à l’approche du point triple du CO$_2$, que le modèle ne représente pas.



<a id="tab:blowdown_co2"></a>



| Grandeur | Mesuré | CO$_2$ pur | CO$_2$ + 6 % N$_2$ |
|:---|:--:|:--:|:--:|
| Fin de la phase de remplissage liquide | $\approx$<!-- -->3 s, à 8 MPa | 3.5 s, à 4.8 MPa | $<$<!-- -->1 s, à 6.7 MPa |
| Pression à 20 / 40 / 80 s, MPa | 5.6 / 3.9 / 2.05 | 4.0 / 3.3 / 2.2 | 4.8 / 3.4 / 1.9 |
| Température à 20 / 40 / 80 s, K | 277 / 270 / 255 | 279 / 271 / 257 | 275 / 266 / 251 |
| Température à 150 s, K | 236 | 241 | 225 |

Tableau 10: Décompression de CO$_2$ de Fredenhagen et Eggers : 0.05 m$^3$, 14 MPa, 298 K, diaphragme de 17 mm$^2$, plein de liquide.



###### Écoulements d’éthylène par un trou de Saville, Richardson et Barker

Saville, Richardson et Barker ont calculé avec le programme BLOWDOWN le débit d’éthylène à 10 $^{\circ}$C depuis une conduite à travers des trous de 10 et 50 mm vers l’atmosphère, le fluide étant supercritique (90, 79, 69 et 59.6 bar) ou gazeux (44 et 28 bar), et ont trouvé le trou bloqué même pour la phase dense entièrement liquide, à une pression au col de 41 à 45 bar, bien au-dessus du rapport critique du gaz parfait. Ce sont des prédictions d’un modèle à équilibre homogène, et non des mesures, de sorte que la comparaison du tableau [11](#tab:blowdown_ethylene) se fait entre deux implémentations de la même physique. Le modèle de diaphragme de l’équation ([205](#eq:blowdown_hem)) avec $C_d = 1$ reproduit les débits à 8 % près pour la phase dense et à 3 % près pour le gaz, et le col de la phase dense à 4 bar près. Le modèle donne 3 à 8 % de plus dans la phase dense, ce qui est cohérent avec la masse volumique de Peng-Robinson à 90 bar (367 kg/m$^3$, environ 6 % sous la valeur réelle). Dans les cas du gaz, la courbe de flux est bimodale, avec un maximum côté gaz près de 27 bar et un maximum diphasique près de 15 bar de même hauteur; l’article indique celui qui est diphasique.



<a id="tab:blowdown_ethylene"></a>



| $P_0$ (bar) | Trou (mm) | État | $\dot{m}$ BLOWDOWN (kg/s) | $\dot{m}$ DWSIM (kg/s) | Écart | $P_t$ BLOWDOWN (bar) | $P_t$ DWSIM (bar) |
|:--:|:--:|:--:|:--:|:--:|:--:|:--:|:--:|
| 90 | 10 | dense | 4.40 | 4.75 | +7.9 % | 41.4 | 37.9 |
| 79 | 10 | dense | 3.80 | 4.05 | +6.5 % | 43.1 | 39.4 |
| 69 | 10 | dense | 3.20 | 3.31 | +3.4 % | 45.4 | 41.1 |
| 59.6 | 10 | dense | 2.30 | 2.45 | +6.4 % | n/d | 43.6 |
| 44 | 10 | gaz | 0.95 | 0.98 | +2.7 % | 15.5 | 27.3 |
| 28 | 10 | gaz | 0.55 | 0.56 | +2.6 % | n/d | 15.7 |
| 90 | 50 | dense | 114 | 118 | +3.6 % | 45.4 | 37.8 |
| 44 | 50 | gaz | 24 | 24.4 | +1.7 % | 17.7 | 27.4 |

Tableau 11: Éthylène à 283 K à travers un trou vers l’atmosphère, $C_d = 1$: prédictions de BLOWDOWN comparées au modèle de diaphragme. $\dot{m}$ est le débit massique et $P_t$ la pression au col.



###### Décompression d’une conduite de GPL de Richardson et Saville

Richardson et Saville ont comparé BLOWDOWN aux essais de l’Isle of Grain, dans lesquels des conduites de 100 m pleines de GPL (95 mol% de propane, 5 % de butane) étaient décomprimées à travers des diaphragmes à leur extrémité. L’essai P47 utilisait la conduite de 154 mm de diamètre intérieur (paroi de 7.3 mm, 1.86 m$^3$) à 21.3 bar et 14.6 $^{\circ}$C, ambiance 15.4 $^{\circ}$C, avec un diaphragme nominal de 50 mm pour lequel l’article adopte un diamètre équivalent de 70.4 mm et $C_d = 0.80$. Le diaphragme est petit par rapport à l’alésage, et l’article note que les pressions en bout ouvert et en bout fermé coïncident presque dans cet essai, de sorte que la conduite peut être traitée comme un récipient. BLOWDOWN prend l’écoulement le long de la conduite comme diphasique homogène, et le tableau [12](#tab:blowdown_lpg) compare l’enregistrement mesuré (fig. 4 de l’article, bout fermé) avec le modèle exécuté de la même façon, la sortie prenant le titre global, et avec l’exécution stratifiée dans laquelle le trou évacue la phase à son niveau. L’exécution homogène suit la mesure jusqu’à environ 60 s, à 0.6 bar, 3 K et 0.07 t près; elle vide ensuite la conduite, comme la prédiction de BLOWDOWN le faisait aussi, alors que l’inventaire mesuré conserve un résidu d’environ 0.1 t parce que le diaphragme agit comme un barrage, et que la pression et la température mesurées s’atténuent plus lentement. L’exécution stratifiée retient le liquide sous le trou et laisse la pression chuter trop vite, ce qui explique l’existence de l’option homogène.



<a id="tab:blowdown_lpg"></a>



<table>
<caption>Tableau 12: Essai P47 de l’Isle of Grain <span class="citation" data-cites="Richardson1996"></span>: GPL, 21.3 bar, 14.6 <span class="math inline">\(^{\circ}\)</span>C, diaphragme équivalent de 70.4 mm, <span class="math inline">\(C_d = 0.80\)</span>. Pression et température en bout fermé; inventaire en tonnes. La pression mesurée à 0 s est la valeur après la détente en moins d’une seconde du liquide comprimé.</caption>
<tbody>
<tr>
<td style="text-align: center;">Temps (s)</td>
<td colspan="3" style="text-align: center;">Mesuré</td>
<td colspan="3" style="text-align: center;">Modèle, sortie homogène</td>
</tr>
<tr>
<td style="text-align: center;"></td>
<td style="text-align: center;"><span class="math inline">\(P\)</span> (bar)</td>
<td style="text-align: center;"><span class="math inline">\(T\)</span> (<span class="math inline">\(^{\circ}\)</span>C)</td>
<td style="text-align: center;">Inventaire (t)</td>
<td style="text-align: center;"><span class="math inline">\(P\)</span> (bar)</td>
<td style="text-align: center;"><span class="math inline">\(T\)</span> (<span class="math inline">\(^{\circ}\)</span>C)</td>
<td style="text-align: center;">Inventaire (t)</td>
</tr>
<tr>
<td style="text-align: center;">0</td>
<td style="text-align: center;">7.4</td>
<td style="text-align: center;">14.6</td>
<td style="text-align: center;">0.95</td>
<td style="text-align: center;">21.3</td>
<td style="text-align: center;">14.6</td>
<td style="text-align: center;">0.97</td>
</tr>
<tr>
<td style="text-align: center;">20</td>
<td style="text-align: center;">7.0</td>
<td style="text-align: center;">11</td>
<td style="text-align: center;">0.60</td>
<td style="text-align: center;">6.4</td>
<td style="text-align: center;">11.7</td>
<td style="text-align: center;">0.64</td>
</tr>
<tr>
<td style="text-align: center;">40</td>
<td style="text-align: center;">6.3</td>
<td style="text-align: center;">5</td>
<td style="text-align: center;">0.37</td>
<td style="text-align: center;">5.8</td>
<td style="text-align: center;">8.1</td>
<td style="text-align: center;">0.36</td>
</tr>
<tr>
<td style="text-align: center;">60</td>
<td style="text-align: center;">5.0</td>
<td style="text-align: center;">–3</td>
<td style="text-align: center;">0.22</td>
<td style="text-align: center;">4.5</td>
<td style="text-align: center;">–0.5</td>
<td style="text-align: center;">0.15</td>
</tr>
<tr>
<td style="text-align: center;">80</td>
<td style="text-align: center;">3.3</td>
<td style="text-align: center;">–13</td>
<td style="text-align: center;">0.15</td>
<td style="text-align: center;">2.1</td>
<td style="text-align: center;">–23</td>
<td style="text-align: center;">0.03</td>
</tr>
<tr>
<td style="text-align: center;">100</td>
<td style="text-align: center;">2.0</td>
<td style="text-align: center;">–24</td>
<td style="text-align: center;">0.11</td>
<td style="text-align: center;">1.0</td>
<td style="text-align: center;">–40</td>
<td style="text-align: center;">0.01</td>
</tr>
<tr>
<td style="text-align: center;">Minimum</td>
<td style="text-align: center;"></td>
<td style="text-align: center;">–33</td>
<td style="text-align: center;"></td>
<td style="text-align: center;"></td>
<td style="text-align: center;">–40</td>
<td style="text-align: center;"></td>
</tr>
<tr>
<td colspan="7" style="text-align: center;">Sortie stratifiée, pour comparaison: 4.3 bar, –1.4 <span class="math inline">\(^{\circ}\)</span>C et 0.50 t à 40 s; 1.8 bar, –26 <span class="math inline">\(^{\circ}\)</span>C et 0.37 t à 80 s.</td>
</tr>
</tbody>
</table>



##### Limites

Le contenu est formé d’une zone gazeuse bien mélangée et d’une zone liquide bien mélangée à une température commune; le modèle ne comporte ni stratification thermique du gaz, ni vaporisation brutale hors équilibre (métastable) au diaphragme, ni formation de solide (neige carbonique, hydrates), ni zone d’eau libre, ni perte de charge le long d’une conduite. Une conduite n’est représentée comme un récipient que lorsque le trou est petit par rapport à l’alésage. La paroi est une dalle: les fonds prennent l’épaisseur de la virole, et il n’y a pas de conduction axiale. La corrélation de convection naturelle donne des valeurs trop chaudes pour le minimum du gaz d’une décompression froide, comme montré ci-dessus; une température minimale prudente du fluide s’obtient avec le facteur de transfert de chaleur à 0.5.

#### Internes de colonne (plateaux et garnissages) {#sec:column_internals}

##### Aperçu

L’outil **Internes de colonne** (*Column Internals*, menu Utilitaires, à la fois dans l’interface classique et dans l’interface multiplateforme) vérifie les internes d’une colonne rigoureuse étage par étage une fois la colonne résolue. Pour une section à plateaux, il fournit pour chaque plateau la fraction d’engorgement, la perte de charge, la marge de pleurage, l’entraînement fractionnaire, le niveau de liquide dans le déversoir et le temps de séjour dans le déversoir, ainsi que l’état des clapets d’un plateau à clapets et l’ouverture des fentes d’un plateau à calottes; pour une section garnie, il fournit la fraction d’engorgement, la perte de charge par mètre, la rétention de liquide, le taux de mouillage, la HETP et la hauteur de lit dont les étages de la section ont besoin. Une section dont le diamètre est laissé à zéro est dimensionnée de sorte que son étage le plus défavorable se trouve à une fraction d’engorgement cible; une section qui a un diamètre est vérifiée telle quelle.

L’outil existe aussi comme utilitaire rattaché à une colonne (Ajouter un utilitaire dans l’interface classique, onglet Utilitaires de l’éditeur de la colonne dans l’interface multiplateforme). L’utilitaire rattaché conserve le cas dans le fichier de simulation, publie la fraction d’engorgement la plus élevée, la perte de charge de la colonne, le diamètre requis et la hauteur des internes parmi les propriétés de la colonne, et vérifie de nouveau la colonne chaque fois que le schéma de procédé est résolu avec l’option de mise à jour activée.

L’outil lit tout ce dont il a besoin dans la dernière solution de la colonne: la vapeur qui monte dans chaque étage, le liquide qui en sort, ainsi que les masses volumiques, les viscosités et la tension superficielle des deux phases à la température, à la pression et aux compositions de l’étage, calculées par le paquet de propriétés de la colonne. La colonne est divisée en **sections**, des plages d’étages qui portent un seul type d’interne (plateau perforé, à clapets ou à calottes, garnissage en vrac ou structuré) avec une seule géométrie. L’étage 1 est l’étage de tête; sur une colonne de distillation, le condenseur et le rebouilleur sont les étages 1 et $N$ et sont normalement laissés en dehors des sections.

Les données d’entrée sont les cibles de conception (fraction d’engorgement pour dimensionner les plateaux et les garnissages, temps de séjour minimal dans le déversoir, rapport de réduction vérifié pour le pleurage), les paramètres de l’itération avec le solveur et, par section, la géométrie: pour chaque plateau, l’espacement des plateaux, la fraction de surface du déversoir, la hauteur du déversoir de sortie, le jeu sous le déversoir, l’épaisseur de plaque, la corrélation d’engorgement et un facteur de système (moussage); pour les plateaux perforés, le diamètre des trous et la fraction de surface des trous; pour les plateaux à clapets, les clapets par unité de surface active, le diamètre des trous du plancher, l’épaisseur du clapet, la masse volumique du matériau, les pattes et la forme de l’orifice; pour les plateaux à calottes, les diamètres de la calotte et de la cheminée, le pas, les fentes (nombre, largeur, hauteur), la garde hydraulique statique, le jeu de la jupe et, en option, le gradient de liquide; pour les garnissages, le garnissage du catalogue intégré ou un garnissage défini par l’utilisateur, la hauteur du lit, le modèle de capacité et de perte de charge, le modèle de HETP et les diffusivités du composé qui se transfère. Les cas sont enregistrés dans des fichiers `.dwint` et un fichier de cas qui porte le nom du schéma de procédé et se trouve à côté de lui est chargé lorsque l’outil s’ouvre.

##### Plateaux perforés

La vérification des plateaux suit la procédure de conception de Towler et Sinnott (également Coulson et Richardson, volume 6), avec les alternatives que Kister recommande . Toutes les hauteurs sont en millimètres de liquide clair, comme les ouvrages les tabulent.

###### Surfaces

Avec le diamètre de la colonne $D_c$, la surface totale $A_c$, la surface du déversoir $A_d = f_d A_c$ (un segment de cercle; la longueur du déversoir de sortie $l_w$ découle de la géométrie de la corde, $A_d/A_c = (\theta - \sin\theta)/2\pi$ avec $l_w/D_c = \sin(\theta/2)$), la surface nette $A_n = A_c - A_d$ disponible pour la vapeur au-dessus du plateau, la surface active $A_a = A_c - 2A_d$ et la surface des trous $A_h = f_h A_a$.

###### Engorgement par entraînement

Le paramètre d’écoulement est $F_{LV} = (L_w/V_w)\sqrt{\rho_V/\rho_L}$ sur les débits massiques. Avec la corrélation de Fair (1961) par défaut, la vitesse d’engorgement sur la surface nette est


\[
u_f = K_1 \left(\frac{\sigma}{0.02}\right)^{0.2}
          \sqrt{\frac{\rho_L - \rho_V}{\rho_V}} ,
\]


où $K_1(F_{LV}, l_t)$ est l’abaque de Fair (Towler, figure 11.29) sous la forme analytique de Lygeros et Magoulas ,


\[
K_1 = 0.0105 + 8.127\times10^{-4}\, l_t^{\,0.755}
          \exp\left(-1.463\,F_{LV}^{\,0.842}\right) ,
\]


avec $l_t$ l’espacement des plateaux en millimètres et $K_1$ en m/s. L’ajustement reproduit l’abaque à 3 % près sur $0.01 \le F_{LV} \le 1$. L’alternative est la corrélation de Kister et Haas , que Kister recommande pour les plateaux perforés et à clapets,


\[
C_{SB} = 0.144 \left(\frac{d_h^2 \sigma}{\rho_L}\right)^{0.125}
             \left(\frac{\rho_V}{\rho_L}\right)^{0.1}
             \left(\frac{S}{h_{ct}}\right)^{0.5} ,
\]


en ft/s avec $d_h$, $S$ et $h_{ct}$ en pouces, $\sigma$ en dyn/cm (plafonné à 25) et les masses volumiques en lb/ft$^3$; $h_{ct}$ est la hauteur de liquide clair à la transition mousse-jet d’après la corrélation de Jeronimo et Sawistowski avec la correction de propriétés de Kister et Haas (équations 6.68 à 6.70 de Kister). Pour les plateaux à clapets, la surface ouverte des clapets remplace la surface des trous. La fraction d’engorgement est $u_n/u_f$, $u_n$ étant la vitesse de la vapeur sur la surface nette, après le facteur de système.

###### Entraînement

L’entraînement fractionnaire $\psi$ (kg entraînés par kg de débit de liquide brut) est lu sur l’abaque de Fair (Towler, figure 11.31), numérisé sous forme de tableau en $F_{LV}$ et en pourcentage d’engorgement. Son effet sur le rendement du plateau est celui de Colburn $E_a = E_{mv}/[1 + E_{mv}\psi/(1-\psi)]$.

###### Pleurage

La lame déversante est donnée par la formule de Francis pour un déversoir segmentaire, $h_{ow} = 750\,[L_w/(\rho_L l_w)]^{2/3}$, et la vitesse dans les trous au point de pleurage est


\[
u_{h,\min} = \frac{K_2 - 0.90\,(25.4 - d_h)}{\sqrt{\rho_V}} ,
\]


avec $d_h$ en mm et $K_2$ la constante d’Eduljee lue sur la figure 11.32 de Towler à la hauteur de liquide clair $h_w + h_{ow}$ du débit réduit. L’ outil fournit le rapport de la vitesse réelle dans les trous au point de pleurage au débit de conception et au débit réduit.

###### Perte de charge {#perte-de-charge}

La perte de charge de la plaque sèche est la forme d’orifice $h_d = 51\,(u_h/C_0)^2\,\rho_V/\rho_L$ avec le coefficient de Liebson $C_0$ (Towler, figure 11.36) en fonction du rapport de l’épaisseur de plaque au diamètre des trous et de la fraction de surface des trous; la charge résiduelle est $h_r = 12500/\rho_L$; la charge totale est $h_t = h_d + h_w + h_{ow} + h_r$ et la perte de charge $9.81\times10^{-3}\,h_t\rho_L$ Pa.

###### Déversoir

La perte de charge sous le tablier est $h_{dc} = 166\,[L_w/(\rho_L A_m)]^2$, avec $A_m$ la plus petite des surfaces entre celle du déversoir et celle sous le tablier; le niveau de liquide dans le déversoir est $h_b = h_w + h_{ow} + h_t + h_{dc}$ et doit rester inférieur à la moitié de l’espacement des plateaux plus la hauteur du déversoir de sortie; le temps de séjour est $A_d h_b \rho_L/L_w$ et doit dépasser 3 s.

###### Rendement

Chaque plateau fournit aussi le rendement global d’O’Connell sous la forme d’Eduljee utilisée par Towler et Sinnott (équation 11.67), $E_o = 0.51 - 0.325\log_{10}(\mu_L \alpha)$, avec $\mu_L$ la viscosité du liquide en mPa$\cdot$s et $\alpha$ la volatilité relative des deux composés clés de l’étage (le composé qui se transfère le plus vers la vapeur et celui qui se transfère le plus vers le liquide).

###### Réécriture du résultat de la vérification dans la colonne

Deux boutons envoient le résultat de la vérification à la colonne. **Pressions vers la colonne** (*Pressures to column*) conserve la pression de l’étage de tête et ajoute la perte de charge calculée de chaque plateau (ou la part de chaque étage garni dans le lit) à l’étage en dessous, et désactive la perte de charge linéaire de la colonne de sorte que le solveur utilise les pressions des étages. **Efficacités vers la colonne** (*Efficiencies to column*) écrit la valeur d’O’Connell de chaque plateau vérifié dans l’efficacité de l’étage. La colonne doit ensuite être résolue de nouveau; une nouvelle vérification ferme la boucle, et une deuxième passe ne modifie généralement la perte de charge que de quelques pour cent.

###### Lits garnis et nombre d’étages

Une section garnie dont la hauteur de lit est donnée porte son propre nombre d’étages théoriques: la hauteur de lit divisée par la HETP moyenne de la section. **Étages vers la colonne** (*Stages to column*) le fixe dans la colonne, en insérant des étages théoriques de façon régulière dans la section ou en retirant des étages qui ne portent aucune alimentation, aucun soutirage ni aucune puissance, de sorte que chaque courant conserve l’étage auquel il est connecté; les plages d’étages des autres sections se déplacent en conséquence. La vérification écrit aussi le diamètre dimensionné, la hauteur des internes et la hauteur de chaque étage vérifié (l’espacement des plateaux, ou la HETP d’un étage garni) dans la colonne, où le calcul des coûts et les rétentions dynamiques les lisent, et fixe l’efficacité d’un étage garni à 1, puisque la HETP porte déjà l’efficacité du lit. Le cas lui-même (sections, géométrie, modèles) est conservé dans la colonne et enregistré avec la simulation; l’outil le recharge lorsque la colonne est choisie, avant de chercher un fichier de cas à côté du schéma de procédé.

###### Étages garnis dans la colonne dynamique

La vérification marque aussi chaque étage d’une section garnie comme garni et enregistre son garnissage (le nom du catalogue, ou les constantes d’un garnissage défini par l’utilisateur) et son modèle de capacité dans l’étage, et ces données sont enregistrées avec la colonne. En mode dynamique, un tel étage est une tranche de lit de hauteur égale à sa HETP: la vapeur qui la traverse vers le haut provient de la corrélation de perte de charge du lit de la section (Robbins, Billet et Schultes ou Rocha, Bravo et Fair, au débit de liquide du moment) inversée pour la différence de pression entre l’étage en dessous et l’étage, et le liquide qui s’en écoule provient de la corrélation de rétention du lit (Rocha, Bravo et Fair pour un garnissage structuré avec son côté d’ondulation, Billet et Schultes sinon) inversée pour le liquide que la tranche contient, à la place des équations d’orifice et de déversoir d’un plateau. Au démarrage de la dynamique, le contenu d’un étage garni est mis à l’échelle de sorte que son volume de liquide soit égal à la rétention du lit au débit de liquide en régime permanent. L’alarme d’engorgement (Flooding) de la colonne se déclenche lorsqu’un étage garni dépasse le point d’engorgement de sa corrélation de garnissage et l’alarme de pleurage (Weeping) lorsqu’il passe sous le débit minimal de mouillage du garnissage; les étages à plateaux conservent la vérification de Souders-Brown.

###### Itération avec le solveur

**Vérifier et itérer avec le solveur** (*Rate and iterate with the solver*) ferme cette boucle tout seul: il vérifie la colonne, redécoupe en étages les lits garnis qui ont une hauteur de lit (cela peut être désactivé), écrit les pressions et les efficacités (chacune peut être désactivée), résout le schéma de procédé, vérifie de nouveau et répète jusqu’à ce que la perte de charge de la colonne varie de moins que la tolérance (2 % par défaut), qu’aucune efficacité d’étage ne varie de plus de 0.01 et que le nombre d’étages cesse de changer, ou jusqu’à épuisement des passes (six par défaut). Le récapitulatif énumère chaque passe. Sur l’exemple de distillation extractive, le profil se stabilise après une seule passe.

##### Plateaux à clapets

Les plateaux à clapets partagent avec la procédure des plateaux perforés les surfaces, la lame déversante, le déversoir et l’entraînement, ainsi que les deux corrélations d’engorgement possibles: Fair, ou Kister et Haas sur la surface ouverte des clapets. La perte de charge sèche suit Klein , la procédure que Kister recommande (section 6.3.2 et tableau 6.9 de ), qui affine le modèle de Bolles (1976). La vitesse dans les trous $u_h$ est prise sur les trous du plancher, $A_h = n_v\,\pi d_v^2/4$ avec $n_v$ le nombre de clapets et $d_v$ le diamètre des trous du plancher (normalisé à 1.5 in). Deux points d’équilibre découlent du poids du clapet: au point d’équilibre fermé, la vapeur commence à soulever les clapets,


\[
u_{h,CBP} = \sqrt{t_v R_{vw}\,\frac{C_{vw}}{K_c}\,\frac{\rho_{vm}}{\rho_V}}
    \quad\text{(ft/s, $t_v$ in inches)},
\]


avec $t_v$ l’épaisseur du clapet, $R_{vw}$ le rapport du poids avec pattes au poids sans pattes (1.23, 1.34 et 1.00 pour des clapets plats à trois pattes, à quatre pattes et à cage; 1.29, 1.45 et 1.00 pour des clapets Venturi), $C_{vw} = 1.3$ le coefficient de perte par tourbillons, $K_c$ le coefficient de perte à l’état fermé (6.154 pour un clapet plat, 3.077 pour un Venturi) et $\rho_{vm}$ la masse volumique du métal du clapet; au point d’équilibre ouvert, tous les clapets sont ouverts, $u_{h,OBP} = u_{h,CBP}\sqrt{K_c/K_o}$ avec le coefficient de perte à l’état ouvert $K_o$ (0.448 pour les clapets Venturi; 0.821, 0.931 et 1.104 pour les clapets plats sur des planchers de 0.134, 0.104 et 0.074 in, mis à l’échelle avec $1/\sqrt{t}$ pour d’autres épaisseurs de plancher). La perte sèche est alors $h_d = K\,(\rho_V/\rho_L)\,u_h^2$ en pouces avec $K = K_c$ sous le point d’équilibre fermé, $K = K_o$ au-dessus du point d’équilibre ouvert et, entre les deux, la valeur constante du point d’équilibre fermé. Le liquide aéré est $h_L = \beta\,(h_w + h_{ow})$ avec le facteur d’aération $\beta = 0.5 + 0.48\exp(-1.4 F_{va})$, un ajustement de la courbe de Fair et Bolles (Kister, figure 6.22) passant par le point de plateau à clapets de l’exemple de Klein, $F_{va} = u_a\sqrt{\rho_V}$ en ft/s(lb/ft$^3$)$^{0.5}$ sur la surface active. Le pleurage est lu par rapport au point d’équilibre fermé: en dessous, les clapets reposent sur le plancher et le liquide trouve les interstices, de sorte que le plateau signale un avertissement lorsque $u_h$ au débit réduit passe sous $u_{h,CBP}$, et lorsque la référence unitaire $u_h/u_{h,OBP}$ au débit réduit passe sous 40 % (Kister demande 40, 60 et 80 % pour les plateaux à une, deux et quatre passes afin d’éviter la formation de chemins préférentiels de vapeur). Le tableau indique l’état des clapets et la référence unitaire de chaque plateau.

###### Procédure Glitsch

L’alternative pour les plateaux à clapets est la procédure du manuel Glitsch Ballast Tray Design Manual , dans les unités du manuel (charge de vapeur $V_{load} = CFS\sqrt{D_V/(D_L - D_V)}$ en ft$^3$/s, liquide en gpm, surfaces en ft$^2$, longueurs en pouces, hauteurs en pouces de liquide). Le facteur de capacité de vapeur à charge de liquide nulle, $CAF_0$, est lu sur la figure 5 du manuel selon l’espacement des plateaux et la masse volumique de la vapeur (les courbes de l’abaque pour 12 à 48 in, tabulées et interpolées; l’équation à basse masse volumique $CAF_0 = TS^{0.63} D_V^{1/6}/12$ sous 0.17 lb/ft$^3$; la ligne limite au-dessus de 4 lb/ft$^3$; la plus petite des trois), $CAF = CAF_0$ multiplié par le facteur de système, et le pourcentage d’engorgement à V/L constant est


\[
\frac{\%\,\text{flood}}{100} = \frac{V_{load} + GPM\,FPL/13000}{AA\,CAF} ,
\]


avec $AA$ la surface active et $FPL$ la longueur du chemin d’écoulement d’un plateau à une seule passe, $12 D_T$ moins deux fois la largeur du déversoir. Un déversoir de sortie plus haut que 15 % de l’espacement réduit de l’excédent l’espacement utilisé pour $CAF_0$. Le déversoir est vérifié par rapport à sa vitesse de conception, la plus petite de 250, $41\sqrt{D_L - D_V}$ et $7.5\sqrt{TS}\sqrt{D_L - D_V}$ gpm/ft$^2$ multipliée par le facteur de système. La perte de charge sèche est la plus grande de $1.35\,t_m D_m/D_L + K_1 V_H^2 D_V/D_L$ (clapets partiellement ouverts) et $K_2 V_H^2 D_V/D_L$ (clapets entièrement ouverts), avec la vitesse dans les trous $V_H$ sur $NU/78.5$ ft$^2$ de trous pour $NU$ clapets Ballast, $K_1 = 0.20$ et $K_2 = 1.18$, 0.95, 0.86, 0.67 et 0.61 sur des planchers de 0.074 à 0.250 in pour les clapets V-1 (orifice plat), $K_1 = 0.10$ et $K_2 = 0.68$ pour les clapets V-4 (Venturi); le total est $\Delta P = \Delta P_{dry} + 0.4\,(GPM/L_{wi})^{2/3}
+ 0.4 H_w$ et le niveau de liquide dans le déversoir $H_{dc} = H_w + 0.4\,(GPM/L_{wi})^{2/3} + (\Delta P + H_{ud})\,D_L/(D_L - D_V)$ avec $H_{ud} = 0.65 V_{ud}^2$ sous le déversoir, limité à 40, 50 ou 60 % de l’espacement selon que la masse volumique de la vapeur est supérieure à 3, comprise entre 1 et 3 ou inférieure à 1 lb/ft$^3$. Le point de fuite est le tableau du manuel de $V_H\sqrt{D_V/D_L}$ en fonction du niveau de liquide pour les clapets V-1 et V-4, et une perte sèche supérieure à 0.2 fois l’espacement est la limite de capacité du manuel par perte de charge.

##### Plateaux à calottes

Les plateaux à calottes suivent la méthode de Bolles (1956) telle que Ludwig la présente (chapitre 8, équations 8-225 à 8-245, figures 8-108, 8-113 et 8-114), dans les unités US de l’original: hauteurs en pouces de liquide, $V$ la charge de vapeur en ft$^3$/s, surfaces en ft$^2$. Les calottes sont disposées selon un pas triangulaire sur la surface active, $N_c$ calottes de diamètre intérieur $d_c$ avec des cheminées de diamètre intérieur $d_r$ (parois des calottes 2 mm, parois des cheminées 1 mm). La perte de charge de la cheminée, de l’inversion et de l’annulaire est


\[
h_{pc} = K_c\,\frac{\rho_V}{\rho_L - \rho_V}\left(\frac{V}{A_r}\right)^2 ,
\]


avec $A_r$ la surface totale des cheminées et $K_c$ lu sur l’abaque de Bolles en fonction du rapport de la surface annulaire à la surface de la cheminée (0.65 à 1.0, 0.515 à 1.2, 0.42 à 1.5); l’ouverture des fentes rectangulaires, $N_s$ par calotte, de largeur $w_s$ (en pouces) et de hauteur $H_s$,


\[
h_s = 32\left(\frac{\rho_V}{\rho_L - \rho_V}\right)^{1/3}
          \left(\frac{V}{N_c N_s w_s}\right)^{2/3} ,
\]


est comparée à la hauteur de fente (Bolles conçoit les fentes ouvertes à 50 à 60 %; une fente entièrement ouverte laisse passer la vapeur sous la jupe de la calotte, une ouverture inférieure à 0.5 in au débit réduit fait pulser le plateau) et la charge de vapeur à la capacité maximale des fentes $V_m = 0.79 A_s [H_s(\rho_L - \rho_V)/\rho_V]^{1/2}$. Les fentes trapézoïdales, avec la largeur supérieure égale à $R_s$ fois la largeur de base, prennent l’équation 8-227 de Bolles pour la capacité, $V_m = 2.36 A_s\,[\tfrac{2}{3}R_s/(1+R_s) + \tfrac{4}{15}(1-R_s)/(1+R_s)]
[H_s(\rho_L - \rho_V)/\rho_V]^{1/2}$ (0.63, 0.74 et 0.79 fois $A_s[\ldots]^{1/2}$ pour $R_s$ = 0, 0.5 et 1), et l’ouverture donnée par la corrélation généralisée de sa figure 8-107, qui découle de l’intégration du débit d’orifice sur la bande ouverte de la fente avec la profondeur de liquide sous le haut de la fente comme charge,


\[
\frac{V}{V_m} = \frac{\tfrac{2}{3}R_s\,x^{3/2} + \tfrac{4}{15}(1-R_s)\,x^{5/2}}
                        {\tfrac{2}{3}R_s + \tfrac{4}{15}(1-R_s)} , \qquad x = \frac{h_s}{H_s} ;
\]


pour $R_s = 1$ c’est $x = (V/V_m)^{2/3}$, l’équation de la fente rectangulaire ci-dessus, et pour une fente triangulaire $x = (V/V_m)^{0.4}$. La perte de charge totale du plateau est l’équation 8-239 de Bolles, $h_t = h_{pc} + h_s + h_{ss} + h_{ow} + \Delta/2$, avec $h_{ss}$ la garde hydraulique statique (haut du déversoir de sortie au-dessus du haut des fentes) et $\Delta$ le gradient de liquide sur le plateau; $h_{ss} + h_{ow} + \Delta/2$ est la garde dynamique que Bolles tabule selon la pression de fonctionnement.

Les relations de **Dauphine modifiées** (Bolles d’après Dauphine, Ludwig équations 8-232 à 8-237) sont l’alternative pour la perte de charge des calottes: la perte de charge dans la cheminée $h_r = 0.111\,(d_r/\rho_L)\,[\rho_V^{1/2} V/A_r]^{2.09}$ lorsque la surface d’inversion dépasse la surface de la cheminée (avec $(a_r/a_x)^{1/2}$ et l’exposant 2.1 sinon), la perte de charge d’inversion et annulaire $h_{ra} = 0.68/\rho_L\,[(2a_r^2/a_x a_c)\,\rho_V^{1/2} V/A_r]^{1.71}$ pour des cheminées de plus de 2.5 in, et la perte de charge sèche des fentes $h'_s = 0.163/\rho_L\,[(d_c\rho_V)^{1/2} V/A_s]^{1.73}$, avec $d_r$ et $d_c$ les diamètres intérieurs de la cheminée et de la calotte en pouces et $a_r$, $a_x$ et $a_c$ les surfaces par calotte de la cheminée, de l’inversion (le cylindre entre le haut de la cheminée et le plafond de la calotte, qui exige la hauteur de la cheminée et la hauteur intérieure de la calotte) et de l’intérieur de la calotte. La perte de charge sèche de la calotte $h'_c = h_r + h_{ra} + h'_s$ multipliée par la correction de calotte mouillée $C_w$ de l’abaque de Dauphine (Ludwig, figure 8-115, en fonction de $(V/A_s)\,[(\rho_V/\rho_L)(a_s/a_{an})]^{1/2}$) est la perte de charge de la calotte mouillée $h_c$, et la perte de charge du plateau est $h_c + h_{ss} + h_{ow} + \Delta/2$. La calotte ne doit pas dépasser $h_r + h_{ra}$ plus la hauteur de fente (et l’anneau de protection), sinon la vapeur passe sous l’anneau de protection; l’outil émet un avertissement. Le gradient est saisi par l’utilisateur ou estimé par l’équation de Davies comme Bolles la présente: le gradient par rangée de calottes $\Delta'_r$ résout


\[
\frac{Q/L_w}{C_d} = 25.8\,\frac{\gamma}{1+\gamma}\,\Delta_r'^{\,1/2}
    \left[1.6\Delta'_r + 3\left(h_l + \frac{0.3 s}{\gamma}\right)\right] ,
\]


le membre de gauche étant lu sur la figure 8-108 de Bolles en fonction de la charge de liquide par pied de largeur moyenne du plateau, $\gamma$ l’intervalle entre calottes rapporté au diamètre de la calotte, $h_l$ la profondeur de liquide clair et $s$ le jeu de la jupe en pouces; le gradient est la valeur par rangée multipliée par le nombre de rangées de calottes le long du chemin d’écoulement, multipliée par la correction de charge de vapeur de Davies (figure 8-113). Bolles maintient le rapport de distribution de la vapeur $\Delta/h_c$, avec $h_c = h_{pc} + h_s$ la perte de charge de la calotte, sous 0.5; au-dessus, les calottes d’entrée cessent de buller, et l’outil émet un avertissement. Le niveau de liquide dans le déversoir est l’équation 8-245 de Ludwig, $H_d = h_w + h_{ow} + \Delta + h_{dc} + h_t$. L’engorgement est donné par l’abaque de Fair, tracé pour les plateaux à calottes et les plateaux perforés; la garde positive des fentes supprime la vérification du pleurage.

##### Garnissages

###### Robbins et Kister-Gill

La voie de capacité par défaut n’exige que le facteur de garnissage. La perte de charge est la corrélation de Robbins sous les formes générales du Perry’s Handbook :


\[
\begin{align}
    \Delta P &= C_3 G_f^2 10^{C_4 L_f}
              + 0.4 \left(\frac{L_f}{20000}\right)^{0.1}
                \left[C_3 G_f^2 10^{C_4 L_f}\right]^4 , \\
    G_f &= 986\,F_s \left(\frac{F_{pd}}{20}\right)^{0.5} 10^{0.3\rho_G} ,
\end{align}
\]


avec $C_3 = 7.4\times10^{-8}$, $C_4 = 2.7\times10^{-5}$, le facteur de charge de liquide $L_f = L\,(62.4/\rho_L)(F_{pd}/20)^{0.5}\mu_L^{0.2}$ pour $F_{pd} > 200$ ou $L\,(62.4/\rho_L)(20/F_{pd})^{0.5}\mu_L^{0.1}$ en dessous, et les unités US de l’original ($\Delta P$ en pouces d’eau par pied, $F_s$ en ft/s(lb/ft$^3$)$^{0.5}$, $L$ en lb/h ft$^2$, $\mu_L$ en cP, $F_{pd}$ en 1/ft). Le point d’engorgement est la vitesse de la vapeur à laquelle cette perte de charge atteint la valeur de Kister et Gill , $\Delta P_{flood} = 0.115\,F_p^{0.7}$ pouces d’eau par pied avec $F_p$ en 1/ft.

###### Billet et Schultes

Lorsque le garnissage a les constantes de Billet et Schultes , leur modèle donne la rétention sous le point de charge,


\[
h_L = \left(12\,\frac{Fr_L}{Re_L}\right)^{1/3}
          \left(\frac{a_h}{a}\right)^{2/3} , \qquad
    \frac{a_h}{a} = C_h Re_L^{0.15} Fr_L^{0.1}\ (Re_L < 5),\quad
    0.85\,C_h Re_L^{0.25} Fr_L^{0.1}\ (Re_L \ge 5),
\]


la vitesse de charge (Seader et Henley , équations 6-105 à 6-108), la vitesse d’engorgement $u_{V,f} = u_{V,l}/0.7$, la perte de charge du lit sec $\Delta P_0/l = \Psi_0\,(a/\varepsilon^3)(u_V^2\rho_V/2)/K_W$ avec $\Psi_0 = C_p\,(64/Re_V + 1.8/Re_V^{0.08})$ et le facteur de paroi $K_W$, ainsi que la perte de charge du lit irrigué $\Delta P/\Delta P_0 = [\varepsilon/(\varepsilon - h_L)]^{1.5}
\exp(13300\,Fr_L^{0.5}/a^{1.5})$. Les hauteurs d’une unité de transfert sont leurs équations 6-132 et 6-133 avec les constantes $C_L$ et $C_V$ et le rapport des aires interfaciales des équations 6-136 à 6-140.

###### Rocha, Bravo et Fair

Les garnissages structurés (tôles ondulées) sont vérifiés avec le modèle de Rocha, Bravo et Fair , sous la forme que Kooijman et Taylor présentent . La géométrie est le côté d’ondulation $S$ (valeurs de catalogue de Fair et Bravo pour Flexipac 2, Gempak 2A, Intalox 2T, Montz B1-200, Mellapak 250Y et Sulzer BX; $4.5\varepsilon/a$ pour les autres, ce qui les reproduit à environ 15 % près), l’angle d’ondulation $\theta$ (45$^\circ$, 60$^\circ$ pour les types X), la fraction de vide et la surface spécifique. Le facteur de correction de rétention


\[
F_t = \frac{29.12\,(We_L Fr_L)^{0.15} S^{0.359}}
               {Re_L^{0.2}\,\varepsilon^{0.6}\,(\sin\theta)^{0.3}\,(1 - 0.93\cos\gamma)} ,
\]


avec $\cos\gamma = 0.9$ sous 0.0453 N/m et $5.211\times10^{-16.835\sigma}$ au-dessus, donne la rétention $h_t = (4F_t/S)^{2/3}[3\mu_L u_L/(\rho_L\sin\theta\,\varepsilon\,g_{eff})]^{1/3}$ à la gravité effective $g_{eff} = g\,[(\rho_L - \rho_V)/\rho_L]\,[1 - (\Delta P/\Delta z)/(\Delta P/\Delta z)_{flood}]$, et la perte de charge


\[
\frac{\Delta P}{\Delta z} = \left[\frac{0.177\rho_V}{S\varepsilon^2\sin^2\theta}\,u_V^2
        + \frac{88.774\mu_V}{S^2\varepsilon\sin\theta}\,u_V\right]
        \left(\frac{1}{1 - K_2 h_t}\right)^5 , \qquad K_2 = 0.614 + 71.35 S .
\]


La rétention et la perte de charge sont résolues ensemble; la perte de charge d’engorgement est la valeur de Kister et Gill du facteur de garnissage (1025 Pa/m, la valeur des auteurs, lorsque le garnissage n’a pas de facteur), et la vitesse d’engorgement est le débit de vapeur au-delà duquel le couple n’a pas de solution en dessous de lui. Pour la HETP, les vitesses effectives $u_{Le} = u_L/(\varepsilon h_t\sin\theta)$ et $u_{Ge} = u_V/[\varepsilon(1 - h_t)\sin\theta]$ donnent $k_G = 0.054\,(D_G/S)\,Re_G^{0.8}Sc_G^{0.33}$ avec $Re_G$ sur $u_{Ge} + u_{Le}$, $k_L = 2\sqrt{D_L C_E u_{Le}/(\pi S)}$ avec $C_E = 0.9$, et la surface effective $a_e = F_{SE}F_t a_p$ avec le facteur d’amélioration de surface $F_{SE} = 0.35$ de la tôle emboutie. Une section structurée prend ce modèle par défaut; un garnissage en vrac qui le demande se replie sur Robbins et Onda avec une note.

###### Onda

Pour les garnissages en vrac sans constantes de transfert de matière, la HETP provient des corrélations d’Onda, Takeuchi et Okumoto pour la surface mouillée, $k_L$ et $k_G$, avec $H_L = u_L/(k_L a_w)$, $H_G = u_V/(k_G a_w)$, $H_{OG} = H_G + \lambda H_L$ et $\text{HETP} = H_{OG}\ln\lambda/(\lambda - 1)$, où $\lambda = K V/L$ est le facteur d’épuisement du composé qui se transfère vers la vapeur dans l’étage.

###### Règles empiriques et mouillage

La HETP empirique est toujours indiquée à côté de la valeur du modèle, comme Kister le conseille : $1.5\,d_p$ pour les anneaux Pall et les garnissages en vrac semblables, $100/a + 4/12$ ft (avec $a$ en ft$^2$/ft$^3$) pour les garnissages structurés, et au moins le diamètre de la colonne sous 2 ft (Seader, équations 6-116 à 6-118). La vitesse du liquide est comparée aux débits minimaux de mouillage du matériau du garnissage (céramique 0.15, métal oxydé 0.3, métal brillant 0.9, plastique 1.2 mm/s). La hauteur de lit d’une section est la somme des HETP de ses étages, ou la hauteur donnée par l’utilisateur.

###### Catalogue

Le catalogue de garnissages contient les garnissages en vrac et structurés de Seader et Henley, tableau 6.8 (surface spécifique, fraction de vide, $F_p$ et les constantes de Billet et Schultes) et du Perry’s Handbook, tableaux 14-7a et 14-7b ($F_p$ de Kister et Gill et $F_{pd}$ de Robbins), chaque ligne avec sa source, ainsi que les côtés d’ondulation de Fair et Bravo pour les garnissages structurés qu’ils ont mesurés. Un garnissage défini par l’utilisateur prend les mêmes champs, avec le côté d’ondulation, l’angle et le facteur d’amélioration de surface pour un garnissage structuré.

##### Colonne à transfert de matière explicite (rate-based)

Avec **Rate-based** activé dans l’éditeur de la colonne, la colonne rigoureuse conserve ses solveurs à étages d’équilibre (Wang-Henke, Naphtali-Sandholm) mais prend l’efficacité de Murphree en phase vapeur de chaque composé sur chaque étage à partir du transfert de matière, et la laisse suivre la solution: la colonne est résolue, vérifie ses étages à partir des débits, des compositions et des propriétés qu’elle vient de trouver, est résolue de nouveau avec les nouvelles efficacités et recommence jusqu’à ce qu’aucune efficacité ne varie de plus que la tolérance (0.01 par défaut, huit passes au plus). Les solveurs portent les efficacités par composé dans leurs équations d’équilibre, $y_{ij} = E_{ij} K_{ij} x_{ij} + (1 - E_{ij})\,y_{i+1,j}$, y compris dans le jacobien de Naphtali-Sandholm. La géométrie des plateaux et les garnissages proviennent du cas d’internes de colonne enregistré dans la colonne; un étage hors du cas est un plateau perforé standard (déversoir de sortie de 50 mm, déversoir de 12 %) sur le diamètre estimé de la colonne.

###### Plateaux

L’efficacité ponctuelle est $E_{OG,j} = 1 - \exp(-N_{OG,j})$ avec $1/N_{OG,j} = 1/N_{G,j} + \lambda_j/N_{L,j}$ et $\lambda_j = K_j V/L$ le facteur d’épuisement du composé dans l’étage (Perry’s Handbook , équations 14-132 à 14-142). Les unités de transfert sont celles du AIChE Bubble-Tray Design Manual, $N_{G} = (0.776 + 4.57 h_w - 0.238 F_{va} + 104.8 Q_L/W_l)/\sqrt{Sc_G}$ et $N_L = 19700\sqrt{D_L}\,(0.4 F_{va} + 0.17)\,t_L$ (SI, avec $F_{va} = u_a\sqrt{\rho_V}$ sur la surface active et $t_L = h_L A_a/Q_L$), ou, pour la phase gazeuse des plateaux perforés, celles de Chan et Fair, $k_G a = 316\sqrt{D_G}\,(1030 f - 867 f^2)/\sqrt{h_L}$ avec $h_L$ en mm et $f$ la fraction d’engorgement issue de la vérification du plateau, $N_G = k_G a\,t_G$ avec $t_G = (1 - \phi_e) h_L A_a/(\phi_e Q_G)$. La hauteur de liquide clair est celle de Bennett, $h_L = \phi_e [h_w + C (Q_L/W_l\phi_e)^{0.67}]$ avec la masse volumique de la mousse $\phi_e = \exp(-12.55 K_s^{0.91})$ et $C = 0.5 + 0.438 e^{-137.8 h_w}$. L’efficacité de Murphree du plateau découle de l’efficacité ponctuelle avec la relation de mélange partiel de Gerster et al. (Seader et Henley , équations 6-34 à 6-36), avec le nombre de Péclet $Pe = Z_L^2/(D_E t_L)$ et la diffusivité turbulente de l’AIChE $D_E = (3.93\times10^{-3} + 0.0171 u_a + 3.67 Q_L/W_l + 0.18 h_w)^2$. Un long chemin d’écoulement avec peu de rétromélange donne une efficacité de Murphree supérieure à 1 (l’exemple de Seader atteint 1.25) et la colonne l’applique telle que calculée, maintenue entre 0.02 et 3. Pour un composé que l’étage strippe (sa valeur d’équilibre en vapeur inférieure à la vapeur qui arrive de l’étage du dessous), une efficacité supérieure à 1 dépasse cette valeur, et au-delà de $y_{n+1}/(y_{n+1} - y^*)$ la fraction de sortie deviendrait négative; les solveurs arrêtent le dépassement à la moitié de la valeur d’équilibre, de sorte que les composés à l’état de traces restent positifs. La hauteur de liquide clair, les unités de transfert, l’efficacité ponctuelle, le nombre de Péclet et l’efficacité de Murphree de chaque plateau figurent dans les notes d’étage du rapport de propriétés.

###### Étages garnis

Un étage garni est une tranche de lit de hauteur $H$ (sa hauteur d’étage, fixée par la vérification à la HETP). Pour chaque composé, le modèle de garnissage de la section (Onda, Billet et Schultes ou Rocha, Bravo et Fair) donne la HETP avec les diffusivités et le facteur d’épuisement de ce composé, la tranche contient $n_j = H/\text{HETP}_j$ étages théoriques de ce type, et l’efficacité de Murphree équivalente est la relation de Lewis inversée, $E_j = (\lambda_j^{n_j} - 1)/(\lambda_j - 1)$ (égale à $n_j$ à $\lambda_j = 1$), maintenue entre 0.02 et 1.

###### Diffusivités

Sauf si la section d’internes les fournit, les diffusivités des gaz proviennent de Fuller, Schettler et Giddings, $D_{AB} = 1.013\times10^{-2}\,T^{1.75}(1/M_A + 1/M_B)^{1/2}/[P (v_A^{1/3} + v_B^{1/3})^2]$, combinées en la diffusivité de chaque composé à travers le mélange par la règle de Wilke et Fairbanks, et les diffusivités des liquides de Wilke et Chang avec le mélange comme solvant (facteur d’association 2.6 lorsque l’eau représente plus de la moitié des moles). Les volumes molaires au point d’ébullition sont des estimations de Tyn et Calus à partir du volume critique, $V_b = 0.285 V_c^{1.048}$, et les volumes de diffusion de Fuller sont pris égaux à 0.8 de ceux-ci, de sorte que ce sont des valeurs d’ordre de grandeur; saisir des diffusivités mesurées dans la section est la façon de mieux faire. Les efficacités de chaque passe et les valeurs finales par composé figurent dans le rapport de propriétés de la colonne.

##### Validation

L’hydraulique des plateaux reproduit l’exemple 11.11 de Towler et Sinnott , le plateau du bas d’une colonne acétone-eau (tableau [13](#tab:internals_towler)). Les écarts proviennent des lectures d’abaques du livre et de ses arrondis des surfaces (le livre arrondit la surface nette à 0.44 m$^2$ et la surface des trous à 0.038 m$^2$).



<a id="tab:internals_towler"></a>



| Grandeur                                           | Livre    | DWSIM      |
|:---------------------------------------------------|:---------|:-----------|
| Paramètre d’écoulement $F_{LV}$                  | 0.14     | 0.137      |
| $K_1$ à 0.5 m d’espacement (abaque, ajustement)  | 0.075    | 0.078      |
| Vitesse d’engorgement, m/s                         | 3.38     | 3.49       |
| Lame déversante $h_{ow}$, mm                     | 27       | 27.6       |
| $K_2$ à 72 mm, vitesse au point de pleurage, m/s | 30.6, 14 | 30.6, 14.5 |
| Vitesse dans les trous, m/s                        | 29.7     | 30.3       |
| $C_0$, perte sèche $h_d$, mm                   | 0.84, 48 | 0.839, 50  |
| Charge totale $h_t$, mm                          | 138      | 141        |
| Niveau dans le déversoir $h_b$, mm               | 221      | 223        |
| Temps de séjour dans le déversoir, s               | 3.1      | 3.09       |
| Pourcentage d’engorgement                          | 76       | 75         |
| Entraînement $\psi$                              | 0.018    | 0.016      |
| Diamètre pour 85 % d’engorgement, m                | 0.77     | 0.74       |

Tableau 13: Plateau perforé de l’exemple 11.11 de Towler et Sinnott: diamètre 0.79 m, espacement 0.5 m, déversoir de 12 %, déversoir de sortie de 50 mm, trous de 5 mm à 10 % de la surface active; vapeur 0.81 kg/s à 0.72 kg/m$^3$, liquide 4.06 kg/s à 954 kg/m$^3$, $\sigma$ = 57 mN/m.



La hauteur de transition de Kister et Haas correspond au premier essai de l’exemple de dimensionnement de Kister (section 6.5 de ): avec des trous de 0.5 in, une surface de trous de 10 % et 6.45 gpm par pouce de déversoir de sortie, la valeur pour l’eau est de 0.937 in dans le livre et de 0.950 in ici.

L’implémentation de Billet et Schultes reproduit les exemples travaillés de Seader et Henley (tableau [14](#tab:internals_seader)). Dans l’exemple 6.15, le livre indique une rétention de 0.0128 pour les anneaux de type Pall de 1.5 in, alors que ses propres équations 6-97 et 6-101 avec les nombres indiqués donnent 0.0182; les unités de transfert du tableau ont été vérifiées avec la rétention du livre afin que les équations 6-132 et 6-133 soient comparées isolément.



<a id="tab:internals_seader"></a>



| Grandeur | Livre | DWSIM |
|:---|:---|:---|
| Ex. 6.12, rétention des anneaux Hiflow métalliques de 50 mm, m$^3$/m$^3$ | 0.0637 | 0.0637 |
| Ex. 6.12, rétention de Montz B1-200, m$^3$/m$^3$ | 0.0722 | 0.0721 |
| Ex. 6.14, anneaux Bialecki métalliques de 25 mm: vitesse de charge, m/s | 1.46 | 1.463 |
| Ex. 6.14, vitesse d’engorgement, m/s | 2.09 | 2.09 |
| Ex. 6.14, rétention au point de charge | 0.0440 | 0.0440 |
| Ex. 6.14, facteur de paroi $K_W$ | 0.944 | 0.945 |
| Ex. 6.14, perte de charge sèche et irriguée, Pa/m | 281, 331 | 282, 332 |
| Ex. 6.15, rapport des aires interfaciales $a_{Ph}/a$ | 0.242 | 0.242 |
| Ex. 6.15, $H_L$, $H_G$, m | 0.26, 1.03 | 0.260, 1.031 |
| Ex. 6.15, $H_{OG}$, HETP, ft | 3.96, 4.73 | 3.97, 4.75 |

Tableau 14: Exemples de Billet et Schultes de Seader et Henley.



Pour la voie de Robbins, l’exemple 6.13 du même livre vérifie des IMTP métalliques de 1 in à 70 % d’engorgement et $F_{LV}$ = 0.092: l’abaque GPDC donne 0.88 pouce d’eau par pied et les données du fabricant 0.63; Robbins donne 0.56, et le point d’engorgement de Kister et Gill place la vitesse d’engorgement à 2.58 m/s contre les 8.5 ft/s (2.59 m/s) que le livre lit sur l’abaque.

Les propriétés des étages sont prises dans la colonne exactement comme le profil de propriétés de la colonne les calcule; un test sur l’exemple de distillation extractive vérifie que chaque plateau entre le condenseur et le rebouilleur porte les deux phases avec des masses volumiques, des viscosités et une tension superficielle physiques, et qu’une section à plateaux perforés dimensionnée pour 80 % d’engorgement place son étage le plus défavorable à cette valeur.

Les points d’équilibre des plateaux à clapets reproduisent l’exemple travaillé de Klein (Ludwig, exemple 8-41): des clapets Venturi de calibre 16 à quatre pattes en acier au carbone, $\rho_V = 1.91$ et $\rho_L = 31.0$ lb/ft$^3$, donnent 3.06 ft/s au point d’équilibre fermé et 8.01 ft/s au point d’équilibre ouvert et une perte sèche de 1.77 in de liquide pendant l’ouverture des clapets, le facteur d’aération 0.61 à $F_{va} = 1.04$. La procédure Glitsch reproduit l’exemple de conception du manuel (un séparateur de C$_3$ sur un espacement de 20 in, vapeur à 2.75 et liquide à 29.33 lb/ft$^3$): $CAF_0$ 0.395 d’après l’abaque, une vitesse de conception du déversoir de 170 gpm/ft$^2$, 68.6 % d’engorgement, une perte sèche de 1.75 in à travers 534 clapets V-1, 3.88 in au total et un niveau dans le déversoir de 7.88 in. Le plateau à calottes reproduit le plateau supérieur de l’exemple 8-36 de Ludwig (la tour de finition sous vide de 6 ft avec 129 calottes de 3 7/8 in sur des entraxes de 5.5 in, 50 fentes de 1/8 sur 1.5 in, garde statique de 0.5 in): avec le nombre de calottes déterminé par l’outil (132), $h_{pc}$ 0.11 contre 0.118 in, $h_s$ 0.61 contre 0.626 in, $h_{ow}$ 0.10 contre 0.099 in, un gradient de 0.09 contre 0.12 in et un total de 1.37 contre 1.50 in; l’outil, comme le livre, trouve l’ouverture des fentes plutôt faible. Avec les relations de Dauphine modifiées, le même plateau donne $h_r$ 0.063, $h_{ra}$ 0.045 et $h'_s$ 0.031 in comme le livre, $C_w$ 0.18 contre 0.16, une perte de charge de calotte mouillée à moins de 0.1 in des 0.87 in du livre et un total à moins de 0.2 in de ses 1.53 in. Rocha, Bravo et Fair sur du Mellapak 250Y à reflux total avec des propriétés proches de celles du cyclohexane / n-heptane à 1 atm donne un facteur F d’engorgement de 2.5 Pa$^{0.5}$, 212 Pa/m et une rétention de 0.08 à $F = 2$, et une HETP de 0.41 m contre les 0.50 m de la règle empirique. Le transfert de matière des plateaux reproduit l’exemple 12 du Perry’s Handbook (plateau perforé éthylbenzène-styrène à 74 % d’engorgement): $N_G$ 1.51, $N_L$ 18.6 et une efficacité ponctuelle de 0.75 selon Chan et Fair. Sur l’exemple de distillation extractive, la colonne rate-based fixe ses efficacités en quelques passes à des valeurs du même ordre que celles d’O’Connell.

##### Modèle dynamique de la colonne

La géométrie des plateaux et des garnissages que la vérification écrit dans les étages est ce sur quoi le modèle dynamique de la colonne s’appuie. Chaque étage contient un contenu (un courant de matière soumis à un flash à sa propre pression et enthalpie), l’étage du condenseur fait aussi office de ballon de reflux (son volume est la section de la colonne multipliée par l’Espacement en fond (Bottom Spacing), son liquide sort par la relation de déversoir, de sorte qu’une courte longueur de descente (Downcomer Length) avec une hauteur de descente (Downcomer Height) égale à la hauteur morte du ballon donne une ligne de reflux dont le débit répond doucement au niveau du ballon) et, dans la formulation quasi stationnaire, l’étage du rebouilleur fait aussi office de fond de colonne (il conserve son liquide, son volume est la hauteur d’étage plus l’espacement en tête (Top Spacing), il reçoit la puissance du rebouilleur et fournit le produit de fond, comme le fait un rebouilleur Kettle ou à thermosiphon avec le fond de colonne). Les niveaux des étages, le niveau du fond, les températures des étages et les débits de vapeur et de liquide que chaque étage envoie vers le haut et vers le bas sont des propriétés de la colonne (`Stage_LiquidLevel_i`, `Sump_LiquidLevel`, `Stage_Temperature_i`, `Stage_VaporFlow_i`, `Stage_LiquidFlow_i`) qu’un intégrateur peut surveiller et qu’un régulateur peut lire.

###### Vapeur quasi stationnaire

Avec **Quasi-Steady Vapor** activé, les rétentions de liquide sont les états et la vapeur n’en est pas un: un étage conserve la vapeur que contient son volume libre à sa pression et envoie le reste vers le haut dans le sous-pas, en balayant du fond vers la tête, de sorte qu’une variation du débit de rebouillage atteint le condenseur immédiatement, comme dans une vraie colonne où le temps de transit de la vapeur est très inférieur à toute constante de temps du liquide. Le ballon du condenseur est le seul état de pression, à la pression de bulle de son liquide (à peine au-dessus), et chaque étage en dessous se trouve à la pression du ballon plus la perte sèche de la vapeur à travers le plateau du dessus et la hauteur de liquide sur ce plateau, de haut en bas, à partir des débits de vapeur du sous-pas précédent. La formulation explicite (l’option désactivée) intègre la rétention de vapeur de chaque plateau avec la loi de débit pilotée par la pression, qui a une constante de temps de quelques millisecondes sur une vraie colonne et ne peut pas être exécutée à un pas qu’un utilisateur choisirait. Le pas d’intégration est divisé en sous-pas (**Time step discretization**); des sous-pas d’une seconde suffisent lorsque la vapeur est quasi stationnaire, la constante de temps du liquide d’un plateau étant de l’ordre de dix secondes.

###### État initial

Le premier pas dynamique initialise les rétentions à partir du régime permanent: chaque étage à sa composition et à sa température du régime permanent, les plateaux au niveau qui fait passer le débit de liquide du régime permanent sur le déversoir de sortie, l’espace de vapeur plein à la pression de l’étage, le fond à moitié plein. Avec **Calibrate Tray Coefficients**, le coefficient de perte de charge sèche de chaque plateau est fixé de sorte que le débit de vapeur du régime permanent traverse ses trous à la perte de charge d’étage du régime permanent, et la colonne reste alors où elle est lorsque rien ne change, ce qui est la première chose à vérifier pour toute colonne dynamique.

###### Démarrage à partir d’une colonne vide

Avec **Start Empty**, le premier pas initialise plutôt une colonne vide: un film de liquide de la composition de l’alimentation sur chaque étage et dans le fond (ou le **Initial Sump Level**), à la **Initial Pressure** (le matelas inerte) et à la **Initial Temperature**, sans vapeur et sans débits. L’exécution est alors un démarrage piloté par le programme comme un opérateur le ferait: alimentation en marche, le liquide tombe par les trous des plateaux que la vapeur ne retient pas encore (**Tray Weeping**: le débit d’orifice de la hauteur de liquide clair à travers la surface des trous, mis à l’échelle selon l’écart de la perte de charge sèche de la vapeur par rapport à 0.4 de cette hauteur, le point de pleurage de Fair), la puissance du rebouilleur monte en rampe une fois son étage recouvert, la vapeur monte et remplit le ballon, le reflux démarre selon le niveau du ballon, la colonne se met en pression du matelas à la consigne du régulateur de pression, et les régulateurs de niveau passent de manuel à automatique par des événements (la propriété `ManualOverride` du régulateur PID; en manuel, le régulateur écrit sa sortie manuelle, zéro par défaut, vers la vanne). La **Minimum Pressure** est la pression sous laquelle le ballon ne peut pas descendre, un matelas inerte ou un évent à l’atmosphère; la **Coolant Temperature** empêche le condenseur d’évacuer de la chaleur d’une rétention déjà plus froide que son fluide de refroidissement, et un étage de puissance qui ne contient qu’un film de liquide se réchauffe ou se refroidit de 25 K au plus par sous-pas. Le démarrage et le pleurage exigent tous deux la vapeur quasi stationnaire. La colonne benzène-toluène de la bibliothèque de cas est démarrée ainsi à partir d’une colonne vide et froide jusqu’à son régime permanent de conception en deux heures de temps simulé.

##### Portée et limites

Les plateaux à clapets prennent la perte de charge sèche de Klein et l’extension de Bolles du point de pleurage par le point d’équilibre fermé, avec la vitesse d’engorgement de Fair ou de Kister et Haas sur la surface ouverte des clapets, ou la procédure Glitsch pour les plateaux Ballast V-1 et V-4 à une seule passe; la répartition Glitsch des surfaces de déversoir en plusieurs passes et son abaque d’efficacité de plateau ne sont pas incluses. Les plateaux à calottes prennent la méthode de Bolles avec des fentes rectangulaires ou trapézoïdales et, en alternative, les relations de Dauphine modifiées avec la correction de calotte mouillée; les abaques de gradient de Bolles selon l’espacement des calottes ne sont pas inclus, le gradient provenant de l’équation de Davies d’où ils ont été tracés (ou de l’utilisateur). Le modèle de Rocha, Bravo et Fair exige le côté d’ondulation, que le catalogue fournit pour six garnissages et estime pour les autres; les garnissages en toile prennent les mêmes équations avec le facteur d’amélioration de surface de la tôle. La colonne rate-based est un modèle hors équilibre par des efficacités par composé calculées à partir du transfert de matière à chaque étage, avec l’équilibre à l’interface impliqué par les valeurs K; elle ne résout pas les compositions à l’interface ni les équations de film d’un modèle de Maxwell-Stefan, de sorte que le couplage entre les flux d’un mélange multiconstituant n’est pas représenté. L’ itération avec le solveur écrit les efficacités d’O’Connell des plateaux et le profil de pression; elle ne redimensionne pas les sections entre les passes.

#### Blocs de formation des opérateurs {#sec:ots_blocks}

L’extension Formation des opérateurs (*Operator Training*) ajoute quatre blocs pour les installations dynamiques qu’un opérateur conduit depuis la salle de contrôle: l’échangeur à passage direct (Flow-Through Exchanger), la colonne quasi stationnaire (Quasi-Steady Column), le système de réfrigération (Refrigeration System) et l’analyseur de pression de vapeur (Vapor Pressure Analyzer). Ils sont fournis avec le simulateur de formation des opérateurs (OTS), qui fait partie de l’édition Patreon pour les membres Premium+, et ils fonctionnent dans tout schéma de procédé dynamique. Le système de réfrigération et l’analyseur de pression de vapeur se mettent à jour avant chaque pas d’une session OTS, de sorte que dans une exécution dynamique hors session ils conservent les valeurs du dernier calcul en régime permanent. Les blocs ouvrent le même éditeur, qui énumère leurs entrées et, en dessous, leurs résultats.

##### Échangeur à passage direct

L’échangeur à passage direct est un échangeur à faisceau et calandre ou Kettle sans rétention, caractérisé par son UA. Chaque côté fait passer directement son débit d’entrée, de sorte qu’une vanne en amont ou en aval fixe le débit, et l’échangeur renvoie à son entrée la pression de l’équipement en aval. Il a été conçu pour les trains de gaz, où les petites rétentions des échangeurs ordinaires entre des vannes faisaient osciller le débit.

###### Ports:

Entrée côté 1 et sortie côté 1, entrée côté 2 et sortie côté 2. Dans le service Two Streams, le côté 1 est le côté chaud et il cède de la chaleur au côté 2. Dans le service Utility, seul le côté 1 est connecté.

###### Deux courants:

la puissance suit la relation efficacité-NTU à contre-courant. Le débit de capacité calorifique de chaque côté est sa variation d’enthalpie entre les deux températures d’entrée rapportée à cet écart, de sorte qu’un gaz qui se condense ou un liquide qui bout est pris avec sa chaleur latente:


\[
C_h = \frac{w_h\,[h_h(T_h) - h_h(T_c)]}{T_h - T_c}, \qquad
C_c = \frac{w_c\,[h_c(T_h) - h_c(T_c)]}{T_h - T_c}, \qquad
Q = \varepsilon\, C_{\min} (T_h - T_c)
\]




\[
\varepsilon = \frac{1 - e^{-\mathrm{NTU}(1 - C_r)}}{1 - C_r\, e^{-\mathrm{NTU}(1 - C_r)}}, \qquad
\mathrm{NTU} = \frac{UA\,(1 - f)}{C_{\min}}, \qquad
C_r = \frac{C_{\min}}{C_{\max}}
\]


où $f$ est l’encrassement. Lorsque le côté 1 n’est pas plus chaud que le côté 2, la puissance est nulle.

###### Utilitaire:

le courant échange de la chaleur avec un utilitaire à une température fixe $T_u$, comme un fluide frigorigène en ébullition dans un Kettle ou un fluide de chauffage, et il ne peut pas dépasser cette température:


\[
Q_{\max} = w\,[h(T) - h(T_u)], \qquad
Q = Q_{\max}\left[1 - e^{-UA(1-f)(T - T_u)/Q_{\max}}\right] a
\]


où $a$ est la disponibilité de l’utilitaire. Un régulateur de température peut plafonner la puissance par Duty Demand, comme le fait la vanne de fluide frigorigène d’un refroidisseur. Tant que rien n’écrit Duty Demand, la puissance n’est pas plafonnée. Un système de réfrigération qui énumère l’échangeur parmi ses membres écrit sa température d’évaporation dans Utility Temperature à chaque pas.







| **Entrée** | **Par défaut** | **Description** |
|:---|:---|:---|
| Service | Two Streams | Two Streams ou Utility |
| UA | 50000 W/K | Coefficient global multiplié par la surface |
| Fouling | 0 | L’UA utilisé est UA (1 $-$ Fouling), de 0 à 0.95 |
| Perte de charge 1, 2 | 0 | De chaque côté |
| Utility Temperature | $-$<!-- -->34 $^\circ$C | Service Utility |
| Duty Demand | non plafonnée | Service Utility: la puissance maximale que l’utilitaire accepte |
| Availability | 1 | Service Utility: 1 normale, 0 perdue |



Les résultats sont la puissance (Duty, positive lorsque la chaleur quitte le côté 1) et l’efficacité (Effectiveness).

##### Colonne quasi stationnaire

La colonne quasi stationnaire est une colonne à plateaux pour une installation dynamique, un absorbeur ou un absorbeur avec rebouilleur, que DWSIM résout rigoureusement de temps en temps. Une copie privée de la colonne, avec le solveur de Napthali-Sandholm pour un absorbeur et le solveur Inside-Out avec un rebouilleur, est résolue de nouveau à partir des alimentations actuelles à chaque Refresh Interval de temps simulé, ou plus tôt lorsque l’alimentation totale, la pression de tête ou la puissance du rebouilleur varient de plus de 5 % (mais pas plus souvent que toutes les 5 s). La résolution s’exécute hors du fil d’intégration, de sorte que l’installation continue d’évoluer pendant que la colonne est résolue. Entre deux solutions, chaque pas répartit chaque composé des alimentations entre la vapeur de tête et le fond avec les fractions de la dernière solution, et les sorties suivent une nouvelle solution avec un retard du premier ordre, la constante de temps (Time Constant), qui représente l’inertie des plateaux.

###### Ports:

quatre entrées d’alimentation, chacune vers l’étage que Feed Stages indique pour elle (0 est le plateau de tête), la sortie de vapeur de tête et la sortie de fond.

###### Condenseur, ballon et fond:

le condenseur et le ballon de reflux ne sont pas dans la colonne. La vapeur de tête va au ballon propre de l’installation, et le reflux revient comme une alimentation de l’étage de tête. Si vous fixez une puissance thermique du condenseur (Condenser Duty), la colonne retire cette chaleur de la vapeur de tête avant qu’elle ne sorte, sans rétention, de sorte qu’une boucle de température sur le ballon peut la manipuler, et la Condenser Coolant Temperature empêche la vapeur de tête d’être refroidie sous la température du fluide de refroidissement. Si vous fixez un Sump Volume, le fond va dans un puisard sous les plateaux: la sortie de fond évacue ce que la vanne en aval soutire, à la pression de fond plus la hauteur de liquide, et le niveau du puisard monte et descend selon la différence.

###### Pression:

dans une exécution dynamique, la colonne prend sa pression de tête sur le courant de sortie de tête, que le ballon en aval écrit, et donne à chaque alimentation la pression de son étage.

###### Rebouilleur:

lorsque vous réglez Reboiler sur Yes, l’étage du bas devient un rebouilleur, et la colonne est résolue comme un absorbeur avec rebouillage. Le rebouilleur reçoit la puissance de sa vanne de chauffage, qui est le Maximum Duty multiplié par le Heating Valve Opening multiplié par la Heating Availability, de sorte qu’une boucle de température manipule l’ouverture, et la défaillance Heating medium loss abaisse la disponibilité. Lorsqu’un calcul en régime permanent s’exécute avec une Steady Bottom Temperature, la colonne atteint cette température et dimensionne la vanne de chauffage: si le Maximum Duty est nul, il devient le double de la puissance trouvée, et l’ouverture prend la valeur qui donne cette puissance. Lorsque vous activez ou désactivez le rebouilleur, la colonne abandonne sa dernière solution et résout de nouveau à partir de zéro.

###### Plateaux sans liquide:

si le reflux est perdu, les plateaux entre la tête et l’alimentation suivante en dessous s’assèchent, et un solveur rigoureux ne peut pas résoudre des plateaux sans liquide. La colonne résout alors seule la section en dessous, avec les plateaux secs à la température de la vapeur qui les traverse, et l’état indique quels étages sont secs. Avec un rebouilleur, si cette section échoue à la puissance actuelle, la colonne maintient la température de fond actuelle, que la boucle de température de fond déplace ensuite.







| **Entrée** | **Par défaut** | **Description** |
|:---|:---|:---|
| Stages | 10 | Plateaux, rebouilleur compris |
| Reboiler | No | Yes fait de l’étage du bas un rebouilleur |
| Feed Stages | 0,9 | Étage de chaque entrée, séparés par des virgules |
| Top Pressure, Perte de charge | 20 bar, 0.2 bar | Pour le calcul en régime permanent |
| Refresh Interval | 20 s | Temps simulé entre deux solutions |
| Constante de temps | 120 s | Retard des sorties après une solution |
| Steady Bottom Temperature | 0 (désactivée) | Température de fond du calcul en régime permanent |
| Maximum Duty | 0 | Puissance du rebouilleur avec la vanne entièrement ouverte |
| Heating Valve Opening | 50 % | Manipulée par la boucle de température de fond |
| Heating Availability | 1 | 1 normale, 0 perdue |
| Puissance thermique du condenseur | 0 (aucune) | Chaleur retirée de la vapeur de tête |
| Condenser Coolant Temperature | 0 (sans limite) | Température la plus basse de la vapeur de tête |
| Sump Volume, Height, Initial Level | 0, 1 m, 0.5 m | Le puisard sous les plateaux |
| Solver | automatique | Le solveur de la colonne privée |
| Paquet de propriétés | automatique | Le paquet de la première alimentation lorsqu’elle est vide |



Les résultats sont les températures de tête et de fond, la puissance du rebouilleur, les débits de vapeur de tête et de fond, la puissance du condenseur appliquée, le niveau du puisard, la température de chaque étage, l’instant de la dernière solution et l’état de la colonne. La colonne conserve sa dernière solution dans le fichier de simulation, de sorte qu’une installation que vous chargez démarre à partir de celle-ci.

##### Système de réfrigération

Le système de réfrigération est un groupe de réfrigération mécanique (compresseurs à vis, condenseur et accumulateur) tel que le procédé le voit. Les évaporateurs qu’il dessert prennent de la chaleur à la température d’évaporation, et tant que les compresseurs en marche peuvent assurer la charge, cette température reste à sa valeur de conception. Lorsque la charge dépasse ce qu’ils assurent, parce qu’un compresseur déclenche ou que le procédé apporte plus de chaleur, le fluide frigorigène des Kettles se réchauffe, et la température d’évaporation monte:


\[
\frac{dT_{\mathrm{evap}}}{dt} = \frac{Q_{\mathrm{load}} - n_{\mathrm{running}}\,Q_{\mathrm{compressor}}}{C_{\mathrm{inventory}}}
\]


de sorte que les évaporateurs perdent de la puissance jusqu’à ce que la charge et la capacité se rejoignent de nouveau. Lorsque un compresseur redémarre, la température baisse de la même façon. Elle reste entre la valeur de conception et 15 $^\circ$C.

Le bloc n’a pas de ports. Members énumère, séparées par des virgules, les étiquettes des unités qu’il dessert: des échangeurs à passage direct en service Utility et des colonnes quasi stationnaires avec condenseur. Avant chaque pas, le bloc additionne leurs puissances comme charge et écrit la température d’évaporation dans leur Utility Temperature ou Condenser Coolant Temperature.







| **Entrée** | **Par défaut** | **Description** |
|:---|:---|:---|
| Members |  | Étiquettes des unités desservies |
| Compressors Installed | 2 | De 1 à 6 |
| Compressor $i$ Running | 1, 0 | 1 fait marcher le compresseur, 0 l’arrête |
| Capacity per Compressor | 820 kW | À la température d’évaporation de conception |
| Design Evaporating Temperature | $-$<!-- -->34 $^\circ$C |  |
| Inventory Heat Capacity | 7.5 MJ/K | Fluide frigorigène dans les Kettles et la tuyauterie |



Les résultats sont la température d’évaporation, la charge de réfrigération et la capacité, et le nombre de compresseurs en marche. La face avant du bloc a des boutons de démarrage et d’arrêt pour chaque compresseur. La défaillance Refrigeration compressor trip arrête un compresseur, et l’apprenant ne peut le redémarrer qu’une fois que l’instructeur a acquitté le défaut.

##### Analyseur de pression de vapeur

L’analyseur de pression de vapeur (Vapor Pressure Analyzer) est un analyseur en ligne sur un courant de produit, comme celui qui surveille la pression de vapeur des C5+ ou du GPL d’une unité de traitement de gaz. Une fois par cycle, il prend la composition du courant, trouve sa pression de bulle à la température de référence et conserve le résultat jusqu’au cycle suivant, comme le fait un analyseur à échantillonnage ou un résultat de laboratoire. Le résultat est la vraie pression de vapeur à la température de référence, et ce n’est pas la pression de vapeur Reid de l’essai normalisé. Un transmetteur lit la propriété Pression de vapeur (Vapor Pressure) du bloc, de sorte que l’analyseur peut alimenter des alarmes, des tendances et les objectifs d’un exercice.

Le bloc n’a pas de ports: Sample Stream prend l’étiquette du courant qu’il échantillonne.







| **Entrée** | **Par défaut** | **Description** |
|:---|:---|:---|
| Sample Stream |  | Étiquette du courant échantillonné |
| Reference Temperature | 37.8 $^\circ$C | 100 $^\circ$F |
| Durée du cycle | 180 s | Le résultat change une fois par cycle |



