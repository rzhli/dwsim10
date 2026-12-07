# Analyse technico-économique (TEA)

#### Aperçu

L’extension **Analyse technico-économique** (*Techno-Economic Analysis*, TEA) fournit une évaluation économique de l’ensemble de l’usine directement dans l’environnement de simulation de DWSIM. Elle estime les coûts d’investissement (CAPEX) et d’exploitation (OPEX) de toutes les opérations unitaires d’un schéma de procédé, puis effectue une analyse des flux de trésorerie actualisés (DCF) pour calculer les principaux indicateurs de rentabilité : valeur actuelle nette (NPV), taux de rentabilité interne (IRR), délai de récupération et retour sur investissement (ROI).

Le moteur de chiffrage des équipements met en œuvre la méthodologie à base de corrélations de Towler & Sinnott  avec une mise à l’échelle par l’indice de coût des usines de génie chimique (CEPCI) . La base de corrélations contient plus de 150 entrées couvrant compresseurs, échangeurs de chaleur, pompes, récipients, colonnes, réacteurs et filtres.

#### Corrélations de coût des équipements {#sec:tea_correlations}

Chaque opération unitaire est associée à une corrélation de coût publiée de la forme  :


<a id="eq:tea_cost"></a>

\[
C_{\mathrm{p}}^{0} = a + b\,S^{n}\tag{1}
\]


où $C_{\mathrm{p}}^{0}$ est le coût d’achat de l’équipement (pour une année de référence), $S$ est le paramètre de capacité ou de taille, et $a$, $b$, $n$ sont des constantes propres à la corrélation.

##### Extraction du paramètre de capacité

Le paramètre de capacité $S$ est extrait automatiquement des propriétés convergées de l’opération unitaire de DWSIM :









Pour les réchauffeurs et refroidisseurs dont la surface n’est pas directement disponible, la surface d’échange thermique est estimée à partir de la puissance :


\[
A = \frac{|\Delta Q|}{U \, \Delta T}
\]


en utilisant un coefficient global d’échange thermique par défaut $U = 0.3$ kW/(m$^2$ K).

##### Correction par l’indice de coût

Les coûts des équipements sont actualisés de l’année de base de la corrélation à l’année en cours avec le CEPCI  :


<a id="eq:cepci"></a>

\[
C_{\mathrm{p}} = C_{\mathrm{p}}^{0} \times
    \frac{\mathrm{CEPCI}_{\mathrm{current}}}{\mathrm{CEPCI}_{\mathrm{base}}}\tag{2}
\]


L’indice de base par défaut est $\mathrm{CEPCI}_{2010} = 550.8$. Des facteurs de localisation et des facteurs de correction pour le matériau de construction peuvent être appliqués de façon multiplicative .

##### Remplacement du coût d’un équipement

Chaque équipement accepte un *prix manuel* facultatif. Lorsqu’il est défini, il remplace entièrement le coût issu de la corrélation :


<a id="eq:effective_price"></a>

\[
C_{\mathrm{effective}} =
  \begin{cases}
    C_{\mathrm{override}} & \text{if override is set,}\\
    C_{\mathrm{base}} \times f_{\mathrm{correction}} & \text{otherwise.}
  \end{cases}\tag{3}
\]


Cela est utile lorsque des devis de fournisseurs ou des prix de catalogue sont disponibles pour des équipements précis. Tous les calculs en aval (CAPEX, flux de trésorerie, NPV) utilisent le prix effectif.

##### Équipements multi-éléments {#sec:tea_multiitem}

Certaines opérations unitaires contiennent plusieurs équipements qui influencent le coût. Plutôt que de les regrouper en une seule entrée de coût, l’extension les décompose en lignes distinctes dans la grille Equipment Mapping, chacune avec son propre paramètre de dimensionnement et sa propre corrélation.

###### Colonnes de distillation et d’absorption

Tous les types de colonnes (distillation, absorption, absorbeur avec reflux, absorbeur avec rebouilleur, colonne simplifiée) sont répartis en trois équipements au plus :







| **Élément** | **Paramètre $S$**  | **Unité** | **Corrélation**      |
|:------------|:---------------------|:----------|:---------------------|
| Enveloppe   | Poids de l’enveloppe | kg        | Séparateur           |
| Condenseur  | Surface estimée      | m$^2$   | Échangeur de chaleur |
| Rebouilleur | Surface estimée      | m$^2$   | Échangeur de chaleur |



Les surfaces du condenseur et du rebouilleur sont estimées à partir de la puissance convergée, avec des coefficients globaux d’échange thermique typiques ($U \cdot \Delta T \approx 15$ kW/m$^2$ pour les condenseurs, $\approx 10$ kW/m$^2$ pour les rebouilleurs). L’utilisateur devrait affiner ces valeurs dans la grille Equipment Mapping à partir de calculs de conception détaillés. Les éléments dont la puissance est nulle ou négligeable sont omis automatiquement.

###### Aéroréfrigérant

L’aéroréfrigérant est réparti en deux éléments :







| **Élément**   | **Paramètre $S$**  | **Unité** | **Corrélation** |
|:--------------|:---------------------|:----------|:----------------|
| Refroidisseur | Charge thermique     | kW        | Aéroréfrigérant |
| Ventilateur   | Puissance électrique | kW        | Compresseur     |



Dans la grille Equipment Mapping, les lignes des équipements multi-éléments portent un suffixe entre parenthèses, par exemple “Colonne de distillation – DC-001 (Enveloppe)”, “Colonne de distillation – DC-001 (Condenseur)”.

##### Opérations de raffinage {#sec:tea_refinery}

Les 11 opérations unitaires simplifiées de raffinage du paquet *Refining Unit Operations* sont chiffrées avec les corrélations et les paramètres de taille suivants :

###### Réacteurs catalytiques à lit fixe

L’hydrodésulfuration (HDS), l’hydrocraqueur (HCR), le reformeur catalytique, l’isomérisation et l’alkylation sont chiffrés avec la corrélation *Réacteur*, le volume du réacteur étant estimé à partir de la vitesse spatiale  :


<a id="eq:reactor_volume"></a>

\[
V_{\mathrm{reactor}} = \frac{\dot V_{\mathrm{feed}}}{\mathrm{LHSV}}\tag{4}
\]


où $\dot V_{\mathrm{feed}}$ est le débit volumique d’entrée (m$^3$/h) et LHSV est la vitesse spatiale horaire liquide (1/h) prise dans la configuration de l’unité. Une valeur par défaut de 1 m$^3$ est utilisée si $\dot V_{\mathrm{feed}}$ ou LHSV ne sont pas disponibles.

###### Grands réacteurs dimensionnés sur le débit

Le FCC et l’unité de cokéfaction retardée sont chiffrés avec la corrélation *Réacteur*, en prenant le débit massique d’alimentation (kg/h) comme paramètre de capacité, conformément à la mise à l’échelle industrielle pour le dimensionnement des risers et des tambours.

###### Unité de traitement aux amines et CDU simplifiée

Ces unités de type colonne sont chiffrées avec la corrélation *Séparateur*, à partir d’un poids d’enveloppe estimé (kg). Pour l’absorbeur aux amines, le volume de la colonne est dimensionné à partir du débit volumique d’entrée avec un temps de séjour de 2 minutes ; le poids de l’enveloppe est ensuite calculé comme $\sim$<!-- -->2 % d’acier en volume ($\rho_{\mathrm{steel}} = 7850$ kg/m$^3$). Pour la CDU simplifiée, le poids de l’enveloppe est approché par $W \approx 2 \times \dot m_{\mathrm{crude,kg/h}}$, ce qui reflète des données industrielles typiques de mise à l’échelle des CDU.

###### Unité de récupération du soufre Claus

Chiffrée avec la corrélation *Réacteur*, avec le taux de production de soufre (tonne/jour) comme paramètre de capacité, conformément aux devis de fournisseurs de SRU qui sont corrélés au débit de soufre élémentaire.

###### Mélangeur de produits

Chiffré avec la corrélation *Réservoir* (avec repli sur *Séparateur*), à partir du débit massique total mélangé. Le mélangeur a la plus faible intensité capitalistique des opérations de raffinage, car il ne contient que de la tuyauterie, des vannes et un réservoir tampon.

##### Opérations de biotechnologie {#sec:tea_bio}

Les cinq opérations unitaires de biotechnologie (BioReactor, Anaerobic Digester, Biomass Pretreatment, Cell Lysis, Biogas Upgrader) sont détectées par le nom de leur classe et dirigées vers un gestionnaire de coûts dédié. Cela contourne l’instruction `ObjectType` parce que ces opérations héritent de la classe générique `Reactor` ou `UnitOpBaseClass` sans valeur d’énumération `ObjectType` dédiée.

###### Bioréacteur

Chiffré avec la corrélation *Réacteur*, avec le *volume utile* (m$^3$) comme paramètre de capacité pour tous les modes de fonctionnement (CSTR continu, discontinu, semi-continu). Le mode de fonctionnement et le modèle cinétique (Monod, Contois, Moser, Haldane, UserScript, EnzymaticHydrolysis) sont consignés dans les commentaires du rapport de coûts mais ne modifient pas la corrélation de base. Ajustez le facteur du matériau de construction pour une construction en 316L ou de qualité pharmaceutique cGMP.

###### Digesteur anaérobie

Chiffré avec la corrélation *Réacteur*, avec le volume de la cuve (m$^3$). Le type de modèle (BlackBox, ADM1Lite, ADM1Full) est consigné dans les commentaires. L’intensité capitalistique est généralement plus faible que celle d’un bioréacteur aérobie, car il n’est pas nécessaire d’avoir un diffuseur d’agitateur, une alimentation en oxygène ni un système de stérilisation ; les utilisateurs peuvent appliquer un facteur de correction de 0.6–0.8 pour les cuves de digesteurs agricoles ou d’eaux usées.

###### Prétraitement de la biomasse

Chiffré avec la corrélation *Réacteur*, avec le volume du réacteur (m$^3$). La technologie de prétraitement (DiluteAcid, SteamExplosion, Alkaline, Organosolv) est consignée dans les commentaires. Les utilisateurs devraient ajuster le facteur de correction du matériau pour les alliages résistants aux acides (Hastelloy, inox duplex) utilisés dans les prétraitements chimiques agressifs.

###### Lyse cellulaire

Les modes mécaniques (HighPressureHomogenizer, BeadMill) sont chiffrés avec la corrélation *Compresseur*, à partir du débit massique d’alimentation (kg/h) ; les autres modes (Chemical, Enzymatic, Osmotic, Ultrasound) reviennent à la corrélation *Réservoir*. Les utilisateurs peuvent affiner le choix de la corrélation au moyen du facteur de correction.

###### Épurateur de biogaz

Chiffré avec la corrélation *Séparateur* (skid d’absorption/séparation), à partir du débit massique d’alimentation (kg/h). Le choix de la technologie (WaterScrubbing, Amine, PSA, MembraneSeparation) est consigné dans les commentaires ; les facteurs de matériau de construction diffèrent entre les systèmes à solvant aqueux et les systèmes à membranes.

###### Pyrolyse rapide CFB

Le riser est un récipient sous pression cylindrique vertical ; le paramètre de capacité est le volume interne du riser calculé à partir du diamètre et de la hauteur fournis par l’utilisateur ($V_\mathrm{riser} = \pi (D/2)^2 H$), associé à la corrélation *Réacteur*. Lorsque le mode d’alimentation en sable est `InternalCharCombustor`, le volume effectif est multiplié par un facteur $1.3$ pour couvrir le récipient supplémentaire du combusteur de charbon, le cyclone et la descente ; en mode `External`, aucune mise à l’échelle n’est appliquée et seul le riser est chiffré (la boucle externe de réchauffeur et de sable est comptabilisée comme utilité de chauffage dans l’OPEX de l’inventaire du cycle de vie ; voir §[Opérations de biotechnologie](19-analyse-du-cycle-de-vie-acv.md#sec:lca_bio)).

#### Dimensionnement des récipients {#sec:tea_vessel}

Pour les récipients, les séparateurs et les colonnes de distillation, l’extension dimensionne l’enveloppe avec les règles standard de conception des séparateurs diphasiques  :

###### Récipient vertical

La vitesse admissible de la vapeur est  :


<a id="eq:souders_brown"></a>

\[
u_{\mathrm{v}} = K \sqrt{\frac{\rho_L - \rho_V}{\rho_V}}\tag{5}
\]


où $K$ est la constante de Souders–Brown ($K = 0.0305$ m/s par défaut pour les récipients verticaux). Le diamètre minimal du récipient découle du débit volumique de vapeur :


\[
D = \sqrt{\frac{4\,Q_V}{\pi\,u_{\mathrm{v}}}}
\]


Le temps de rétention du liquide ($t_h = 300$ s par défaut) fixe la hauteur de liquide :


\[
h_L = \frac{Q_L \times t_h}{\tfrac{1}{4}\pi D^2}
\]


La hauteur totale du récipient comprend les marges de désengagement de la vapeur et de tampon.

###### Récipient horizontal

La procédure suit Arnold  avec un niveau de liquide de 50 % du diamètre.

###### Poids de l’enveloppe

Le poids de l’enveloppe est estimé à partir des dimensions du récipient, de l’épaisseur de paroi (selon les règles ASME pour les appareils à pression) et de la masse volumique de l’acier ($\rho_{\mathrm{steel}} = 7850$ kg/m$^3$) :


<a id="eq:shell_weight"></a>

\[
W = \rho_{\mathrm{steel}} \left[
    \pi\,D\,t\,L + 2 \times \tfrac{\pi}{4}D^2 \times t
  \right]\tag{6}
\]


où $t$ est l’épaisseur de paroi et $L$ la longueur entre lignes de tangence.

#### Estimation du coût d’investissement {#sec:tea_capex}

L’investissement total en capital (TCI) est établi à partir du coût d’achat des équipements par la méthode factorielle (de Lang)  :

##### Investissement direct







| **Élément**                  | **% par défaut du coût des équipements** |
|:-----------------------------|:----------------------------------------:|
| Montage des équipements      |                   45 %                   |
| Tuyauterie                   |                   70 %                   |
| Instrumentation & régulation |                   20 %                   |
| Électricité                  |                   12 %                   |
| Génie civil / structures     |                   10 %                   |
| Bâtiments & structures       |                   20 %                   |
| Calorifugeage & peinture     |                   5 %                    |





<a id="eq:direct_capital"></a>

\[
C_{\mathrm{DC}} = C_{\mathrm{equip}} \left(1 + \sum_{i} f_{i}^{\mathrm{direct}}\right)\tag{7}
\]


##### Investissement indirect







| **Élément**                  | **% par défaut de l’investissement direct** |
|:-----------------------------|:-------------------------------------------:|
| Conception & ingénierie      |                    25 %                     |
| Honoraires de l’entrepreneur |                     5 %                     |
| Aléas                        |                    10 %                     |





<a id="eq:tci"></a>

\[
\mathrm{TCI} = C_{\mathrm{DC}} \left(1 + \sum_{j} f_{j}^{\mathrm{indirect}}\right) + C_{\mathrm{WC}}\tag{8}
\]


où $C_{\mathrm{WC}}$ est le fonds de roulement (15 % du TCI par défaut).

Tous les pourcentages des facteurs du CAPEX et les modes absolu/pourcentage sont modifiables dans l’onglet Coût d’investissement (*Capital cost*).

#### Estimation du coût d’exploitation {#sec:tea_opex}

Les coûts d’exploitation annuels sont répartis en catégories fixes, variables et diverses  :

###### Coûts fixes

Main-d’œuvre, maintenance (6 % du CAPEX par défaut), assurance (1.5 %), frais généraux de l’usine et charges de capital (amortissement + intérêts).

###### Coûts variables

Coûts des matières premières (à partir des débits massiques des courants d’alimentation et des prix indiqués par l’utilisateur), coûts des utilités (électricité, vapeur, eau de refroidissement, à partir des puissances des courants d’énergie) et élimination des déchets.

###### Coût d’exploitation total



<a id="eq:opex"></a>

\[
C_{\mathrm{OPEX}} = C_{\mathrm{fixed}} + C_{\mathrm{variable}} + C_{\mathrm{misc}}\tag{9}
\]


#### Analyse des flux de trésorerie {#sec:tea_cashflow}

L’extension effectue une analyse des flux de trésorerie actualisés année par année sur la durée de vie de l’usine .

##### Valeur actuelle nette

Le flux de trésorerie net annuel de l’année d’exploitation $k$ est :


<a id="eq:ncf"></a>

\[
\mathrm{NCF}_k = (R - C_{\mathrm{OPEX}} - D)(1 - t) + D\tag{10}
\]


où $R$ est le chiffre d’affaires annuel, $D$ est l’amortissement annuel (linéaire) et $t$ est le taux d’imposition des sociétés. Pendant la période de construction, les flux de trésorerie sont des fractions négatives du TCI.

La NPV est :


<a id="eq:npv"></a>

\[
\mathrm{NPV} = \sum_{k=0}^{N} \frac{\mathrm{NCF}_k}{(1 + r)^k}\tag{11}
\]


où $r$ est le taux d’actualisation et $N$ est la durée totale du projet, construction comprise.

##### Taux de rentabilité interne

L’IRR est le taux d’actualisation $r^{*}$ pour lequel $\mathrm{NPV} = 0$ :


<a id="eq:irr"></a>

\[
\mathrm{NPV}(r^{*}) = 0\tag{12}
\]


##### Délai de récupération

Le délai de récupération est la plus petite année $k$ pour laquelle le flux de trésorerie cumulé non actualisé devient positif :


<a id="eq:pbp"></a>

\[
\mathrm{PBP} = \min\left\{k : \sum_{i=0}^{k} \mathrm{NCF}_i \geq 0 \right\}\tag{13}
\]


##### Retour sur investissement



<a id="eq:roi"></a>

\[
\mathrm{ROI} = \frac{\overline{\mathrm{NCF}}}{\mathrm{TCI}}\tag{14}
\]


où $\overline{\mathrm{NCF}}$ est le flux de trésorerie net annuel moyen pendant la période d’exploitation.

#### Coût de production

Le coût de production par unité de produit est :


<a id="eq:prod_cost"></a>

\[
c_{\mathrm{prod}} = \frac{C_{\mathrm{OPEX}} + C_{\mathrm{capital\,charge}}}{m_{\mathrm{product}}}\tag{15}
\]


où $m_{\mathrm{product}}$ est la masse annuelle produite (kg/an) et $C_{\mathrm{capital\,charge}}$ comprend le CAPEX annualisé (facteur de récupération du capital $\times$ TCI).

#### Analyse du seuil de rentabilité {#sec:tea_breakeven}

L’analyse du seuil de rentabilité détermine trois seuils critiques pour lesquels NPV = 0 :

1.  **Prix de vente d’équilibre** : prix minimal du produit (\$/kg) pour que le projet atteigne l’équilibre sur la durée de vie de l’usine.

2.  **Taux de production d’équilibre** : production annuelle minimale (kg/an) au prix de vente actuel.

3.  **CAPEX d’équilibre** : investissement total en capital (TCI) maximal que le projet peut supporter tout en atteignant NPV $\geq$ 0.

Chaque seuil est trouvé par bissection sur la fonction NPV avec 100 itérations.

#### Analyse de sensibilité {#sec:tea_sensitivity}

L’analyse de sensibilité à un paramètre à la fois fait varier chacun de sept paramètres clés de la plage de sensibilité ($\pm 20\%$ par défaut) autour de sa valeur de base et enregistre la NPV obtenue. Les paramètres analysés sont :

- Investissement total en capital (TCI)

- Chiffre d’affaires annuel

- OPEX annuel

- Taux d’actualisation

- Taux d’imposition

- Durée de vie de l’usine (années)

- Heures de fonctionnement par an

Les résultats sont triés par ordre décroissant de variation de la NPV ($|\text{NPV}_{\mathrm{high}} - \text{NPV}_{\mathrm{low}}|$) et tracés sous forme de diagramme en tornade, la plus grande variation en haut.

#### Analyse d’incertitude de Monte-Carlo {#sec:tea_montecarlo}

L’analyse de Monte-Carlo effectue un nombre fixé d’itérations stochastiques de l’analyse DCF (1000 par défaut). À chaque itération, le TCI, le chiffre d’affaires annuel et l’OPEX annuel sont échantillonnés indépendamment selon des distributions triangulaires symétriques dont les bornes correspondent à la dispersion de Monte-Carlo autour de la valeur du cas de base ($\pm 15\%$ par défaut ; le cas de base est le mode). Le nombre d’échantillons et la dispersion se règlent dans le panneau de gauche de la fenêtre. Les sorties sont :

- Moyenne et écart-type de la NPV

- Percentiles P10, P50 (médiane) et P90

- Probabilité d’une NPV positive (%)

- IRR moyen et délai de récupération moyen

- Histogramme de la distribution de fréquence de la NPV (20 classes)

#### Comparaison de scénarios {#sec:tea_scenarios}

Les utilisateurs peuvent enregistrer le résultat de l’analyse en cours sous la forme d’un scénario nommé. Plusieurs scénarios sont affichés dans une grille de comparaison avec des colonnes pour le coût des équipements, le CAPEX, le TCI, l’OPEX, le chiffre d’affaires, la NPV, l’IRR, le délai de récupération, le ROI et le coût de production. Cela facilite la comparaison rapide d’alternatives de conception, de variations de paramètres ou de configurations de procédé.

#### Indice d’éco-efficacité {#sec:tea_ecoeff}

Lorsque la TEA et l’ACV ont toutes deux été exécutées, l’indice d’éco-efficacité combine la performance économique (coût de production par kg) et l’impact environnemental (GWP par kg) :


<a id="eq:ecoeff"></a>

\[
\text{EEI} = \frac{1}{c_{\mathrm{prod}} \times \text{GWP}_{\mathrm{per\,kg}}}
  \quad [\text{kg}/(\$ \cdot \text{kgCO}_2\text{eq})]\tag{16}
\]


Plus la valeur est élevée, meilleure est l’éco-efficacité. Cet indicateur est affiché dans le résumé des résultats de la fenêtre TEA et exige que l’ACV ait été exécutée auparavant.

#### Interface utilisateur {#sec:tea_ui}

La TEA de l’ensemble de l’usine se lance depuis le menu **Analyse du schéma** (*Flowsheet Analysis*) de la fenêtre du schéma de procédé dans l’interface classique, et depuis le menu **Outils** (*Tools*) dans l’interface multiplateforme, sous **Analyse technico-économique $\rightarrow$ Analyse technico-économique de l’usine entière**. La fenêtre a la même disposition dans les deux interfaces et dans les autres outils d’étude de DWSIM, comme l’outil de dépressurisation de récipient (Figure [1](#fig:tea_window)) :

- **Panneau de gauche** : les données d’entrée de l’étude. **Charger un cas...** et **Enregistrer le cas...** en haut ; puis les données de l’étude (nom, description, date de base, indice de coût CEPCI ou IPC et sa valeur actuelle, devise et lieu de base), les paramètres économiques (taux d’actualisation, taux d’imposition, durée de vie de l’usine, périodes de construction et d’amortissement, fonds de roulement, valeur de récupération, heures de fonctionnement), le produit (prix de vente, production annuelle, taxe carbone) et les réglages des analyses de sensibilité et de Monte-Carlo ; **Exécuter**, **Réinitialiser l’association** et **Exporter en CSV...** en bas, au-dessus d’une ligne d’état.

- **Panneau de droite** : le résumé des résultats en haut (investissement en capital, coût d’investissement et coût des équipements, coût d’exploitation, chiffre d’affaires, NPV, IRR, délai de récupération, ROI, coût de production, les trois valeurs du seuil de rentabilité, la probabilité d’une NPV positive et, après une ACV, le GWP par kg et l’indice d’éco-efficacité) et, sous un séparateur, les onglets listés ci-dessous.

**Exécuter** associe les équipements du schéma de procédé et calcule tout. Après la première exécution, une modification dans n’importe quel tableau du panneau de droite est appliquée immédiatement : les coûts d’investissement et d’exploitation, les flux de trésorerie, les graphiques, le résumé et le rapport la suivent. **Exécuter** conserve les prix, les prix manuels, les choix de matériaux et d’utilités et les commentaires saisis dans les onglets d’association, et relit les débits et les tailles ; **Réinitialiser l’association** abandonne ces modifications et associe de nouveau le schéma de procédé à partir des bases de prix.



<a id="fig:tea_window"></a>
![La fenêtre Analyse technico-économique de l’interface classique, sur l’exemple de synthèse du méthanol : données d’entrée à gauche, résumé des résultats et onglet Équipement à droite.](images/screens_tealca/tea_equipment.png)

*Figure 1: La fenêtre Analyse technico-économique de l’interface classique, sur l’exemple de synthèse du méthanol : données d’entrée à gauche, résumé des résultats et onglet Équipement à droite.*



Les onglets du panneau de droite sont :

- **Équipement** : toutes les opérations unitaires avec leurs corrélations associées. Chaque ligne indique le type d’équipement, la propriété de dimensionnement, une valeur de dimensionnement modifiable, les unités, le prix de base calculé, un facteur de correction modifiable, le prix corrigé, un prix manuel facultatif (un prix fixe qui contourne la corrélation) et le prix effectif. **Actif** retire une unité de l’estimation. Les équipements multi-éléments (colonnes, aéroréfrigérants) produisent des lignes distinctes pour chaque sous-élément (voir §[Équipements multi-éléments](#sec:tea_multiitem)).

- **Matériaux** : courants d’alimentation et de produits avec leurs débits massiques et leurs coûts annuels. Chaque ligne comprend le type de matériau (matière première ou produit), le matériau sélectionné dans la base de coûts, le composé principal, le prix unitaire par kilogramme et un facteur de correction modifiable. Un prix saisi est considéré comme une valeur monétaire actuelle, de sorte que l’indice de coût ne lui est pas appliqué.

- **Utilitaires** : courants d’énergie (prix par kJ) et courants de matière facturés comme utilités (prix par kg), avec le type d’utilité, le prix unitaire, le coût annuel et le facteur de correction. Les lignes de matière sont inactives par défaut.

- **Coût d’investissement** et **Coût d’exploitation** : les éléments de coût de §[Estimation du coût d’investissement](#sec:tea_capex) et §[Estimation du coût d’exploitation](#sec:tea_opex). Chaque facteur est un pourcentage ou une valeur absolue (colonne **Base**) ; la colonne **Pourcentage de** nomme sa base, et les totaux suivent chaque modification.

- **Flux de trésorerie** : tableau des flux de trésorerie actualisés année par année et graphique du flux de trésorerie net de chaque année avec le flux cumulé et le flux actualisé cumulé (Figure [3](#fig:tea_cashflow)).

- **Sensibilité** : les résultats de §[Analyse de sensibilité](#sec:tea_sensitivity) sous forme de tableau et de diagramme en tornade (Figure [4](#fig:tea_tornado)).

- **Monte-Carlo** : les statistiques de §[Analyse d’incertitude de Monte-Carlo](#sec:tea_montecarlo) et l’histogramme de la NPV, avec la NPV nulle et la médiane marquées (Figure [5](#fig:tea_mc)).

- **Scénarios** : **Enregistrer les résultats actuels** conserve les principaux résultats sous un nom, pour comparer côte à côte des alternatives de conception (§[Comparaison de scénarios](#sec:tea_scenarios)).

- **Rapport** : toute l’analyse en un seul document (indicateurs, coûts des équipements, matériaux, utilités, détail du CAPEX/OPEX, tableau des flux de trésorerie, sensibilité, résumé de Monte-Carlo et scénarios), régénéré après chaque modification. **Copier le rapport** le place dans le presse-papiers au format Markdown.



<a id="fig:tea_capital"></a>
![L’onglet Coût d’investissement : facteurs de coût, leurs bases et les coûts qui en résultent.](images/screens_tealca/tea_capital_cost.png)

*Figure 2: L’onglet Coût d’investissement : facteurs de coût, leurs bases et les coûts qui en résultent.*





<a id="fig:tea_cashflow"></a>
![L’onglet Flux de trésorerie.](images/screens_tealca/tea_cash_flow.png)

*Figure 3: L’onglet Flux de trésorerie.*





<a id="fig:tea_tornado"></a>
![Le diagramme en tornade de l’onglet Sensibilité.](images/screens_tealca/tea_sensitivity.png)

*Figure 4: Le diagramme en tornade de l’onglet Sensibilité.*





<a id="fig:tea_mc"></a>
![La distribution de la NPV dans l’onglet Monte-Carlo.](images/screens_tealca/tea_monte_carlo.png)

*Figure 5: La distribution de la NPV dans l’onglet Monte-Carlo.*



##### Fichiers de cas

L’étude (configuration, paramètres économiques, facteurs de coût et chaque modification dans les onglets d’association) est stockée dans le schéma de procédé et enregistrée avec lui. Lorsque la fenêtre est ouverte sur un schéma de procédé qui contient une étude, l’analyse s’exécute d’elle-même. **Enregistrer le cas...** et **Charger un cas...** écrivent et lisent la même étude sous la forme d’un fichier `.dwtea`, ce qui la transporte d’un schéma de procédé à un autre.

##### Analyse assistée par l’IA

Le bouton « Analyser avec l’AI » (*Analyze with AI*) de l’onglet Rapport envoie le rapport complet à l’assistant IA de DWSIM, qui fournit des analyses d’expert sur la viabilité économique, les facteurs de coût, la sensibilité, les possibilités d’optimisation, la comparaison avec des références et l’évaluation des risques. La réponse de l’IA est diffusée en temps réel et ajoutée au rapport.

##### Export CSV

Le bouton « Exporter en CSV... » exporte l’analyse complète dans un fichier à séparateur point-virgule : résumé, coûts des équipements (y compris les prix manuels et effectifs), matières premières et produits, utilités, éléments de coût d’investissement et d’exploitation, tableau des flux de trésorerie, résultats de sensibilité et de Monte-Carlo.

##### Rapport de simulation

Lorsque le schéma de procédé contient une étude technico-économique enregistrée et que l’abonnement est Premium+, la fenêtre Rapport du menu Résultats propose la section **Analyse technico-économique**. Elle écrit les indicateurs économiques, les tableaux des équipements, des matériaux et des utilités, les coûts d’investissement et d’exploitation, les flux de trésorerie actualisés avec leur graphique, l’analyse de sensibilité et la distribution de Monte-Carlo de la valeur actuelle nette. Les options de la section permettent d’omettre les parties dont vous n’avez pas besoin. La section recalcule l’étude à partir du cas enregistré et laisse le schéma de procédé tel qu’il était.

##### Interface multiplateforme

L’interface multiplateforme a la même fenêtre, les mêmes données d’entrée, les mêmes onglets et les mêmes graphiques (Figure [6](#fig:tea_av)). Son onglet Rapport affiche le rapport sous forme de texte Markdown.



<a id="fig:tea_av"></a>
![La fenêtre Analyse technico-économique de l’interface multiplateforme.](images/screens_tealca/av_tea_capital_cost.png)

*Figure 6: La fenêtre Analyse technico-économique de l’interface multiplateforme.*



#### Clés ExtraProperties

Les résultats par équipement sont stockés dans les `ExtraProperties` de chaque opération unitaire avec les clés suivantes (où `{Tag}` est l’étiquette graphique de l’opération unitaire) :







| **Clé**                    | **Description**                           |
|:---------------------------|:------------------------------------------|
| `TEA_{Tag}_Price_USD`      | Coût d’achat corrigé par le CEPCI (USD)   |
| `TEA_{Tag}_BasePrice_USD`  | Coût d’achat de l’année de base (USD)     |
| `TEA_{Tag}_EquipmentType`  | Nom de la corrélation associée            |
| `TEA_{Tag}_CapacityParam`  | Valeur de capacité extraite               |
| `TEA_{Tag}_CapacityUnit`   | Unité de capacité (kW, m$^2$, kg, etc.) |
| `TEA_{Tag}_MarkdownReport` | Détail du coût par équipement (Markdown)  |



###### Résultats de l’ensemble de l’usine

Lorsque l’analyse de l’ensemble de l’usine ou l’API est exécutée, les clés suivantes sont stockées dans les `ExtraProperties` *au niveau du schéma de procédé* :









#### API programmatique {#sec:tea_api}

La classe statique `TEAApi` fournit une interface programmatique pour exécuter une analyse technico-économique complète depuis du code (par exemple des scripts IronPython, des flux de travail d’automatisation ou des applications externes).

##### Utilisation de base

    using DWSIM.Extensions.TechnoEconomicAnalysis;

    // Run TEA with default settings
    TEAApiResult result = TEAApi.Analyze(flowsheet);

    // Access key indicators
    double npv = result.NPVUSD;
    double irr = result.IRR;
    double payback = result.PaybackPeriodYears;
    double roi = result.ROI;
    double costPerKg = result.ProductionCostPerKg;

    // Access CAPEX/OPEX
    double capex = result.TotalCapitalInvestmentUSD;
    double opex = result.AnnualOperatingCostsUSD;
    double revenue = result.AnnualRevenueUSD;

    // Get the full Markdown report
    string report = result.MarkdownReport;

##### Paramètres personnalisés

    var settings = new TEASettings
    {
        DiscountRate = 0.10,
        PlantLifeYears = 25,
        TaxRate = 0.25,
        OperatingHoursPerYear = 8000
    };
    TEAApiResult result = TEAApi.Analyze(flowsheet, settings);

##### Structure du résultat

La classe `TEAApiResult` contient :

- **Indicateurs clés** : `NPVUSD`, `IRR`, `PaybackPeriodYears`, `ROI`, `ProductionCostPerKg`, `ProductionCostPerTonne`.

- **Détail du CAPEX** : `TotalEquipmentCostUSD`, `TotalDirectCapitalUSD`, `TotalIndirectCapitalUSD`, `TotalCapitalCostUSD`, `WorkingCapitalUSD`, `TotalCapitalInvestmentUSD`.

- **Détail de l’OPEX** : `AnnualFixedCostsUSD`, `AnnualVariableCostsUSD`, `AnnualMiscCostsUSD`, `AnnualOperatingCostsUSD`, `AnnualRevenueUSD`.

- **Listes détaillées** : `Equipment`, `Materials`, `Utilities`, `CashFlow`.

- **Rapport** : `MarkdownReport`, l’analyse complète au format Markdown.

L’API stocke automatiquement tous les résultats dans les `ExtraProperties` du schéma de procédé (voir le tableau ci-dessus), ce qui les rend accessibles à d’autres extensions, à des scripts et à l’assistant IA de DWSIM.

