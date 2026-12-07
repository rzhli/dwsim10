# Autres propriétés

#### Point critique vrai

Les critères de Gibbs pour le point critique vrai d’un mélange de $n$ composants peuvent s’exprimer sous diverses formes, mais la plus commode lorsqu’on utilise une équation d’état cubique explicite en pression est



<a id="eq:PC1"></a>

\[
L=\left|\begin{array}{cccc}
A_{11} & A_{12} & \ldots & A_{1n}\\
A_{21} & A_{22}\\
\vdots\\
A_{n1} & \ldots & \ldots & A_{nn}
\end{array}\right|=0\tag{1}
\]




<a id="eq:PC2"></a>

\[
M=\left|\begin{array}{cccc}
A_{11} & A_{12} & \ldots & A_{1n}\\
A_{21} & A_{22}\\
\vdots\\
A_{n-1,1} & \ldots & \ldots & A_{n-1,n}\\
\frac{\partial L}{\partial n_{1}} & \ldots & \ldots & \frac{\partial L}{\partial n_{n}}
\end{array}\right|=0,\tag{2}
\]


où



\[
A_{12}=\left(\frac{\partial^{2}A}{\partial n_{1}\partial n_{2}}\right)_{T,V}
\]


Tous les termes $A$ des équations [1](#eq:PC1) et [2](#eq:PC2) sont les dérivées secondes de l’énergie de Helmholtz totale $\underline{A}$ par rapport aux moles, à $T$ et $V$ constants. Les déterminants exprimés par [1](#eq:PC1) et [2](#eq:PC2) sont résolus simultanément pour le volume et la température critiques. La pression critique est ensuite obtenue à l’aide de l’EOS d’origine.

DWSIM utilise la méthode décrite par Heidemann et Khalil pour le calcul du point critique vrai avec les équations d’état de *Peng-Robinson* et de *Soave-Redlich-Kwong*.

#### Table de consultation de l’enveloppe de phases

DWSIM peut éventuellement précalculer l’enveloppe de phases (*Phase Envelope*) d’un courant de matière et la conserver sous la forme d’une table de consultation. Cette table sert à deux usages : l’identification rapide de la région de phases et l’estimation de la température initiale pour les calculs de flash fondés sur l’enthalpie et l’entropie.

###### Identification de la région de phases

Pour un point de requête $(T,P)$ , la table de consultation détermine la région de phases par l’algorithme suivant :

1.  Si des données d’équilibre solide-liquide (*Solid-Liquid Equilibrium*) sont disponibles, interpolez la température du solidus $T_{\mathrm{sol}}(P)$ à partir de la courbe SLE. Si $T<T_{\mathrm{sol}}$ , le point est dans la région Solide. Si une courbe de liquidus est aussi présente et que $T_{\mathrm{sol}}\leq T\leq T_{\mathrm{liq}}$ , il est Solide+Liquide.

2.  Un polygone fermé est formé en concaténant la courbe de bulle (triée par pression croissante) avec la courbe de rosée (inversée). Un test de point dans un polygone par lancer de rayon détermine si $(T,P)$ se trouve à l’intérieur de la région d’équilibre vapeur-liquide.

3.  Pour les pressions supérieures à la pression critique $P_{c}$ , la ligne de Widom moyenne est interpolée à la pression de requête. Si $T\leq T_{\mathrm{Widom}}(P)$ , le fluide est classé comme de type liquide ; sinon comme de type vapeur.

4.  En dehors de l’enveloppe VLE à des pressions sous-critiques : si $T\leq T_{c}$ , la phase est Liquide ; sinon Vapeur.

###### Estimations initiales du flash

La table de consultation conserve les valeurs de l’enthalpie $H$ et de l’entropie $S$ le long des courbes de bulle et de rosée. Pour les calculs de flash pression-enthalpie (PH) et pression-entropie (PS), DWSIM interpole le long de ces courbes pour fournir une estimation initiale de la température $T_{0}$ qui remplace la valeur par défaut transmise au solveur itératif.

Pour un flash PH à $(P,H)$ donné :

- Les courbes de bulle et de rosée sont parcourues à la recherche de segments où l’enthalpie spécifiée est encadrée à la pression donnée.

- Si le point se trouve entre l’enthalpie de bulle $H_{\mathrm{bub}}(P)$ et l’enthalpie de rosée $H_{\mathrm{dew}}(P)$ , la température est estimée par interpolation linéaire :



\[
T_{0}=T_{\mathrm{bub}}+\frac{H-H_{\mathrm{bub}}}{H_{\mathrm{dew}}-H_{\mathrm{bub}}}\left(T_{\mathrm{dew}}-T_{\mathrm{bub}}\right)
\]


- Si le point est en dehors de la région diphasique, la température de la frontière la plus proche (bulle ou rosée) est utilisée comme estimation initiale.

La même procédure s’applique aux flashs PS avec les valeurs de l’entropie. Ces estimations améliorent sensiblement la convergence dans les régions supercritique et proche du point critique, où les estimations initiales par défaut sont souvent éloignées de la solution.

###### Configuration

La table de consultation est pilotée par deux propriétés du courant de matière :

- **GeneratePhaseEnvelopeLookup** (booléen, False par défaut) - active ou désactive la génération de la table de consultation. Lorsqu’elle est activée, la table est construite de façon synchrone avant chaque calcul d’équilibre.

- **PhaseEnvelopeLookupMode** - choisit entre*WidomOnly* (courbes de bulle, de rosée et de Widom) et*FullEnvelope* (qui inclut en plus les courbes d’équilibre solide-liquide).

La table est conservée avec le courant de matière lorsque la simulation est enregistrée, ce qui évite un nouveau calcul au rechargement. Une vérification de la composition garantit qu’une table conservée n’est réutilisée que si la composition du courant n’a pas changé.

#### Propriétés à froid des produits pétroliers

##### Indice de réfraction

###### Procédure API 2B5.1 {#procédure-api-2b5.1-.unnumbered}



\[
\begin{eqnarray}
I & = & 0.02266\exp(0.0003905\times(1.8MeABP)+2.468SG-0.0005704(1.8MeABP)\times SG)\times \\
 &  & \times(1.8MeABP)^{0.0572}SG^{-0.72}
\end{eqnarray}
\]




\[
r=\left(\frac{1+2I}{1-I}\right)^{1/2}
\]


\
où







$r$ Indice de réfraction

$SG$ Densité relative

$MeABP$ Point d’ébullition moyen pondéré (K)



##### Point d’éclair

###### Procédure API 2B7.1 {#procédure-api-2b7.1-.unnumbered}



\[
PF=\left\{ \left[0.69\times((t_{10ASTM}-273.15)\times9/5+32)-118.2\right]-32\right\} \times5/9+273.15
\]


\
où







$PF$ Point d’éclair (K)

$t_{10ASTM}$ Température de vaporisation à 10 % selon ASTM D93 (K)



##### Point d’écoulement

###### Procédure API 2B8.1 {#procédure-api-2b8.1-.unnumbered}



\[
PFL=\left[753+136(1-\exp(-0.15v_{100}))-572SG+0.0512v_{100}+0.139(1.8MeABP)\right]/1.8
\]


\
où







$PFL$ Point d’écoulement (K)

$v_{100}$ Viscosité à 100 °F (cSt)



##### Point de congélation

###### Procédure API 2B11.1 {#procédure-api-2b11.1-.unnumbered}



\[
PC=-2390.42+1826SG+122.49K-0.135\times1.8\times MeABP
\]


où







$PC$ Point de congélation (K)

$K$ Facteur de caractérisation API (API)



##### Point de trouble

###### Procédure API 2B12.1 {#procédure-api-2b12.1-.unnumbered}



\[
PN=\left[10^{(-7.41+5.49\log(1.8MeABP)-0.712\times(1.8MeABP)^{0.315}-0.133SG)}\right]/1.8
\]


où







$PN$ Point de trouble (K)



##### Indice de cétane

###### Procédure API 2B13.1 {#procédure-api-2b13.1-.unnumbered}



\[
\begin{eqnarray}
IC & = & 415.26-7.673API+0.186\times(1.8MeABP-458.67)+3.503API\times \\
 &  & \times\log(1.8MeABP-458.67)-193.816\times\log(1.8MeABP-458.67)
\end{eqnarray}
\]


où







$IC$ Indice de cétane

$API$ Degré API de l’huile



#### Courbes de distillation et propriétés des produits pétroliers {#sec:distillation-curves}

L’utilitaire Courbes de distillation (*Distillation Curves*) donne les courbes de distillation de n’importe quel courant de matière (composés réels, pseudo-composés ou les deux), ainsi que les propriétés de produit dont un contrôle de pool a besoin : point d’éclair, masses volumiques, viscosités, points d’écoulement à froid et indice de cétane. Il est destiné aux produits des tours de distillation atmosphérique et sous vide, où chaque coupe doit être contrôlée par rapport au pool vers lequel elle va (naphta, carburéacteur, gazole, gazole lourd).

###### Où le trouver

Dans l’interface Windows, ouvrez-le par **Utilitaires \> Courbes de distillation** ou rattachez-le à un courant par **Utilitaires \> Ajouter un utilitaire** (Courant de matière, Courbes de distillation). Dans l’interface multiplateforme, utilisez **Utilitaires \> Courbes de distillation...** ou l’onglet Utilitaires de l’éditeur du courant. La fenêtre présente les données d’entrée à gauche, et les courbes (graphique et tableau) et les propriétés des produits à droite ; **Copier les données** place les tableaux dans le presse-papiers.

###### Réglages

- **Phase liquide uniquement :** calcule les courbes de la phase liquide du courant au lieu de celles du courant entier.

- **Base TBP :** pourcentage de distillation en volume liquide (par défaut), en masse ou en moles pour la courbe TBP. Les courbes D86, D1160 et EFV sont toujours en volume liquide et la courbe D2887 en masse, comme le définissent leurs méthodes d’essai.

- **Pourcentages distillés :** les points à rapporter, séparés par des virgules, de 0 (point initial) à 100 (point final). Par défaut : 0, 5, 10, 30, 50, 70, 90, 95 et 100.

- **Pression D1160 :** la pression de la courbe D1160 (10 mmHg par défaut).

- **Pression et méthode EFV :** la pression de la courbe de vaporisation flash à l’équilibre, et si elle provient de calculs de flash ou de la corrélation de Riazi-Daubert.

##### Courbe TBP à partir de la composition du courant

La courbe de point d’ébullition vrai est construite à partir des composés eux-mêmes. Les composés sont triés par point d’ébullition normal $T_{b,i}$ ; chacun occupe sa part du courant sur la base choisie, et bout à son point d’ébullition normal au milieu de cette part. Sur une base de volume liquide, la part du composé $i$ est


\[
v_{i}=\frac{x_{i}M_{i}/\rho_{i}^{60}}{\sum_{k}x_{k}M_{k}/\rho_{k}^{60}}
\]


où $\rho_{i}^{60}$ est la masse volumique liquide standard du composé à 60°F (calculée à partir de sa densité relative pour un pseudo-composé). Avec la fraction cumulée $V_{i}=\sum_{k\le i}v_{k}$, le composé $i$ donne le point $\left(100\,(V_{i}-v_{i}/2),\;T_{b,i}\right)$, et la courbe passe par ces points par interpolation cubique monotone (Fritsch-Carlson), extrapolée linéairement à 0 et à 100 %. Les traces de composés qui tombent sur le même pourcentage sont fusionnées en un seul point. Un composé dont la part est très inférieure à celle de son voisin fixerait à lui seul l’extrémité de la courbe : la courbe irait du point du voisin au point d’ébullition de la trace à travers la moitié de la part du voisin, et un composé lourd à une fraction molaire de $10^{-15}$ déplacerait le point à 95 % de plusieurs degrés. En partant du composé de plus grande part et en allant vers l’extérieur, un point dont la demi-part $h_{i}$ est inférieure au dixième de la demi-part $h_{a}$ de son voisin intérieur est ramené vers la température $T_{ref}$ de la droite passant par les deux points qui le précèdent vers l’intérieur,


\[
T_{i}=T_{ref}+\left(\frac{h_{i}}{0.1\,h_{a}}\right)^{2}\left(T_{b,i}-T_{ref}\right)
\]


de sorte qu’une trace quitte la courbe à mesure qu’elle disparaît du courant, et qu’un point de la courbe utilisé comme spécification secondaire d’une colonne varie de façon continue avec les variables de la colonne. Un courant issu d’un essai avec plusieurs pseudo-composés restitue la courbe TBP de l’essai ; un courant avec peu de composés donne une courbe grossière.

##### ASTM D86

La courbe D86 se déduit de la courbe TBP par la procédure API 3A1.1 appliquée en sens inverse. Les points à 50 % sont reliés par


\[
T_{50}^{TBP}=0.87180\,\left(T_{50}^{D86}\right)^{1.0258}
\]


(températures en °F), et chaque segment de la courbe par $\Delta T^{TBP}=A\,\left(\Delta T^{D86}\right)^{B}$, avec les coefficients du Tableau [1](#tab:d86-tbp). L’inversion de la loi de puissance donne les segments D86. La procédure s’arrête à 95 % : son dernier segment est 90–95 %, elle est donc appliquée au point à 95 % de la TBP, et la courbe D86 au-delà de 95 % est extrapolée avec la pente de ce segment. La corrélation EFV de Riazi-Daubert, qui travaille sur les points D86 jusqu’à 100 %, prend le point final extrapolé. Un segment D86 n’est jamais plus large que son segment TBP : au-delà, la loi de puissance inversée diverge (quelques composés légers dans un soutirage latéral placent le point initial de la TBP bien en dessous de son point à 10 %), de sorte que chaque segment D86 est limité au segment TBP dont il provient.



<a id="tab:d86-tbp"></a>



| Segment (% vol) |  $A$  |  $B$  |
|:----------------|:-------:|:-------:|
| 95–90           | 0.11798 | 1.6606  |
| 90–70           | 3.0419  | 0.75497 |
| 70–50           | 2.5282  | 0.82002 |
| 50–30           | 3.0305  | 0.80076 |
| 30–10           | 4.9004  | 0.71644 |
| 10–0            | 7.4012  | 0.60244 |

Tableau 1: Coefficients de la procédure API 3A1.1



##### ASTM D2887 (distillation simulée)

La courbe D2887 (pourcentage massique) se déduit de la courbe TBP par la procédure API 3A3.1 appliquée en sens inverse : les points à 50 % sont égaux, et chaque segment suit $\Delta T^{TBP}=C\,\left(\Delta T^{SD}\right)^{D}$ avec les coefficients du Tableau [2](#tab:sd-tbp).



<a id="tab:sd-tbp"></a>



| Segment (%) |  $C$   | $D$  |
|:------------|:--------:|:------:|
| 100–95      | 0.02172  | 1.9733 |
| 95–90       | 0.97476  | 0.8723 |
| 90–70       | 0.31531  | 1.2938 |
| 70–50       | 0.19861  | 1.3975 |
| 50–30       | 0.05342  | 1.6988 |
| 30–10       | 0.011903 | 2.0253 |
| 10–5        | 0.15779  | 1.4296 |

Tableau 2: Coefficients de la procédure API 3A3.1



##### ASTM D1160

La courbe D1160 est une distillation sous vide. La courbe TBP est d’abord ramenée à 10 mmHg avec la relation de pression de vapeur de Maxwell-Bonnell (procédure API 5A1.19), et la courbe D1160 à 10 mmHg découle de la relation d’Edmister-Okamoto de la figure API 3A2.1 : les points à 50 % sont égaux, les segments au-dessus de 50 % sont égaux, et les segments en dessous de 50 % suivent les courbes numérisées de la figure. Une pression autre que 10 mmHg est atteinte à nouveau par Maxwell-Bonnell.

##### Vaporisation flash à l’équilibre (EFV)

Deux méthodes sont proposées :

- **Flash :** chaque point EFV est la température à laquelle la vapeur contient la part donnée du volume liquide standard du courant, à la pression EFV. La température est trouvée entre les points de bulle et de rosée par la méthode d’Illinois, avec un calcul de flash du paquet de propriétés à chaque pas.

- **Corrélation de Riazi-Daubert :** chaque point EFV provient du point D86 au même pourcentage et de la densité relative ,


\[
T^{EFV}=a\,\left(T^{D86}\right)^{b}SG^{c}
\]


  avec les températures en K et les coefficients de l’équation 3.16 de Riazi pour chaque pourcentage.

##### Propriétés des produits

###### Densité relative, densité API et K de Watson

La densité relative est la masse du courant rapportée à son volume liquide standard à 60°F, par rapport à l’eau. Le point d’ébullition moyen moyen (MeABP) est la moyenne des points d’ébullition moyens molaire et cubique, et le facteur de caractérisation de Watson est $K_{W}=(1.8\,\mathrm{MeABP})^{1/3}/SG$.

###### Masses volumiques et viscosités cinématiques

La masse volumique à 15°C est ancrée sur la masse volumique liquide standard des composés (leur densité relative, ce qu’a mesuré l’essai) ; le paquet de propriétés ne donne que la variation de la masse volumique avec la température. Pour toute température $T$,


\[
\rho(T)=SG\,\rho_{w}^{60}\,\frac{\rho_{PP}(T)}{\rho_{PP}(60\,\text{\textdegree F})}
\]


Cela conserve des masses volumiques correctes pour les coupes lourdes, là où la masse volumique liquide d’une équation d’état cubique est très éloignée de la réalité. Les masses volumiques à 15 et 20°C et les viscosités cinématiques à 40 et 100°C (la viscosité dynamique du paquet de propriétés divisée par cette masse volumique) sont rapportées.

###### Point d’éclair

Procédure API 2B7.1, à partir du point à 10 % de la D86 (°F) : coupelle fermée $FP=0.69\,T_{10}^{D86}-118.2$, coupelle ouverte $FP=0.68\,T_{10}^{D86}-109.6$.

###### Indice de cétane

Deux valeurs sont données : l’indice de la procédure API 2B13.1 à partir de la densité API et du MeABP, et l’indice de cétane calculé de l’ASTM D4737 (procédure A) à partir des points à 10, 50 et 90 % de la D86 (°C) et de la masse volumique à 15°C (g/mL) :


\[
\begin{eqnarray}
CCI & = & 45.2+0.0892\,T_{10N}+(0.131+0.901B)\,T_{50N}+(0.0523-0.420B)\,T_{90N}\\
 &  & +0.00049\,(T_{10N}^{2}-T_{90N}^{2})+107B+60B^{2}
\end{eqnarray}
\]


avec $T_{10N}=T_{10}-215$, $T_{50N}=T_{50}-260$, $T_{90N}=T_{90}-310$, $B=\exp(-3.5\,(\rho_{15}-0.85))-1$.

###### Autres propriétés

Le point d’aniline (API 2B9.1), le point de fumée (API 2B10.1), l’indice de réfraction, les points d’écoulement, de trouble et de congélation et la tension de vapeur Reid utilisent les corrélations de l’utilitaire Propriétés à froid des produits pétroliers, alimentées par la courbe D86 et la densité relative calculée ici. Le point d’écoulement reste vide lorsque la viscosité cinématique à 100°F se situe en dehors du domaine sur lequel la corrélation a été ajustée (jusqu’à environ 1000 cSt). La teneur en soufre est le soufre des composés qui en contiennent, pondéré par la masse.

##### Utilisation des résultats

Chaque point de courbe et chaque propriété d’un utilitaire rattaché devient une propriété de son courant, nommée comme dans le tableau de l’utilitaire : par exemple `D86 95%`, `TBP 10%`, `EFV 50%` ou `Flash Point (Closed Cup)`. Elles peuvent être lues depuis la feuille de calcul, balayées dans une étude de sensibilité, utilisées par un Ajusteur, et utilisées comme spécifications secondaires de la colonne de distillation rigoureuse (Section [Spécifications secondaires (*Secondary Specifications*)](23-operations-unitaires-unit-operations.md#sec:column-secondary-specs)). L’utilitaire se recalcule chaque fois que son courant change, et ses réglages sont enregistrés avec la simulation.

##### Validation

Les conversions reproduisent les exemples traités de l’API Technical Data Book : la procédure 3A1.1 (des points D86 à 10/30/50/70/90 % de 350, 380, 404, 433 et 469°F donnent une TBP de 316.6, 372.6, 411.2, 451.2 et 496.7°F, et réciproquement), 3A2.1 (D1160 vers TBP à 10 mmHg) et 3A3.1 (distillation simulée vers TBP) ; la corrélation EFV de Riazi-Daubert reproduit l’exemple 3.2 de Riazi, et les corrélations de produits reproduisent les exemples des procédures 2B7.1, 2B9.1, 2B10.1 et 2B13.1. Un courant construit à partir de pseudo-composés découpés dans une courbe TBP connue restitue cette courbe.

##### Limites

- Les courbes proviennent des composés et de leurs points d’ébullition normaux : un courant avec peu de composés donne une courbe grossière.

- Les conversions D86, D1160 et D2887 sont celles de l’API Technical Data Book, avec sa précision (quelques °F sur des courbes régulières). Les points situés en dehors du domaine d’une méthode d’essai, comme les points D86 lourds d’un résidu atmosphérique, sont des extrapolations.

- Les corrélations de propriétés des produits ont été ajustées sur des fractions pétrolières ; pour des courants de composés réels éloignés de cette classe, elles ne sont qu’indicatives.

#### Paramètres de Chao-Seader

Les paramètres de Chao-Seader nécessaires aux modèles CS/GS sont le facteur acentrique modifié, le paramètre de solubilité et le volume molaire du liquide. En leur absence, le facteur acentrique modifié est pris égal au facteur acentrique normal, lu dans les bases de données ou calculé par les méthodes décrites plus haut dans ce document. Le paramètre de solubilité est donné par



\[
\delta=\left(\frac{\Delta H_{v}-RT}{V_{L}}\right)^{1/2}
\]


où







$\Delta H_{v}$ Chaleur molaire de vaporisation

$V_{L}$ Volume molaire du liquide à 20 °C



