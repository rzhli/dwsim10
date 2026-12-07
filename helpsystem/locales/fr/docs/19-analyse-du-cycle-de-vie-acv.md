# Analyse du cycle de vie (ACV)

#### Aperçu

L’extension **Analyse du cycle de vie** (ACV) (*Life Cycle Assessment*) effectue l’évaluation de l’impact environnemental des procédés chimiques selon le cadre ISO 14040/14044 . Elle automatise la construction d’un inventaire du cycle de vie (ICV) à partir du schéma de procédé DWSIM convergé, applique la méthode de caractérisation intermédiaire CML 2001 baseline , et normalise les résultats par rapport à une unité fonctionnelle définie par l’utilisateur.

#### Méthodologie de l’ACV {#sec:lca_method}

Le cadre ISO 14040 en quatre phases est mis en œuvre comme suit :

##### Phase 1 : définition de l’objectif et du champ de l’étude {#phase-1-définition-de-lobjectif-et-du-champ-de-létude}

Configurée dans le panneau de gauche de la fenêtre ACV :

- **Unité fonctionnelle** : l’utilisateur sélectionne un courant de produit et une quantité (par défaut : 1 kg du plus grand courant de produit).

- **Frontière du système** (*System boundary*) : du berceau à la porte (inclut la production en amont des matières premières) ou de la porte à la porte (procédé sur site uniquement).

- **Allocation** : massique, économique ou énergétique pour les systèmes multi-produits.

- **Mix électrique du réseau** (*Electricity grid mix*) : sélectionnable parmi 20 profils de pays ou de régions.

##### Phase 2 : inventaire du cycle de vie (ICV) {#phase-2-inventaire-du-cycle-de-vie-icv}

L’inventaire est construit automatiquement à partir du graphe du schéma de procédé. Les types de flux suivants sont identifiés :









Les opérations unitaires sans puissance énergétique (vannes, mélangeurs, diviseurs, séparateurs de solides ou de constituants, plaques à orifice, mélangeur de produits, etc.) sont ignorées automatiquement.

###### Association des composés

Chaque composé d’un courant d’alimentation est associé à la base de données intégrée de facteurs d’émission (environ 50 produits chimiques de procédé courants), avec le numéro CAS comme clé principale et le nom du composé en secours. Les facteurs d’émission représentent les impacts du berceau à la porte par kilogramme de substance produite et proviennent d’ecoinvent 3.9  et de GREET 2023 .

###### Émissions des utilités

Les facteurs d’émission de l’électricité sont fournis pour 20 mix électriques de pays ou de régions d’après les données de l’AIE . Les émissions de chauffage supposent une chaudière industrielle au gaz naturel d’un rendement thermique de 85 % ($0.217$ kg CO$_2$-eq/kWh$_{\mathrm{th}}$, impacts amont compris). Les émissions de refroidissement sont dérivées de la consommation d’électricité des tours de refroidissement à tirage mécanique ($\sim$<!-- -->0.02 kWh$_e$/kWh$_{\mathrm{th}}$).

###### Opérations de raffinage {#sec:lca_refinery}

Les 11 opérations unitaires simplifiées de raffinage du paquet *Refining Unit Operations* émettent ou consomment des utilités qui sont saisies automatiquement lors de la construction de l’inventaire :

- **Consommateurs d’hydrogène** : les unités HDS et hydrocraqueur signalent leur consommation d’hydrogène par `Results.H2Consumption­KgPerS`. Elle est ajoutée comme élément d’inventaire de *matière première* avec le CAS 1333-74-0, ce qui permet d’imputer à ces unités la charge environnementale, du berceau à la porte, de la production industrielle de H$_2$.

- **Réacteurs endothermiques avec fours** : le reformeur catalytique, l’isomérisation et l’unité de cokéfaction retardée signalent une puissance du four de charge par `Results.HeaterDuty`. Elle est ajoutée comme élément d’inventaire de *chauffage* et utilise le facteur d’émission de la chaudière au gaz naturel.

- **Émissions directes du régénérateur du FCC** : le craqueur catalytique fluide brûle le coke du catalyseur à régénérer. Les émissions de CO$_2$ sont calculées à partir de $m_{\mathrm{coke}} \times 0.85 \times (44/12)$ (en supposant que le coke contient $\sim$<!-- -->85 % en masse de carbone) et celles de SO$_2$ à partir de $m_{\mathrm{coke}} \times w_{\mathrm{S,coke}} \times (64/32)$. Les deux sont signalées comme éléments *DirectEmission*.

- **Gaz de queue de la SRU Claus** : la fraction non récupérée du H$_2$S alimenté est supposée envoyée à la torche, ce qui produit du SO$_2$. Le SO$_2$ des gaz de queue est calculé comme $m_{\mathrm{H_2S}}(1 - \eta_{\mathrm{rec}}) \times (64/34)$.

- **Refroidissement de l’alkylation et de l’hydrocraqueur** : la puissance de la réaction exothermique est traitée comme une demande d’utilité de refroidissement (facteur d’émission d’une tour de refroidissement à tirage mécanique).

- **Pompe de circulation d’amine** : la demande d’électricité est estimée à $\sim$<!-- -->2 kW/(L/s) du débit d’amine indiqué par `Results.AmineCirculationLPerS`.

- **Four de brut de la CDU simplifiée** : la puissance du four est approchée par $\sim$<!-- -->300 kJ/kg de charge de brut (une demande thermique typique de distillation atmosphérique) et traitée comme un élément d’utilité de chauffage.

- **Unités passives** : le mélangeur de produits n’a aucune contribution énergétique ou d’émission et est ignoré.

###### Sensibilité de l’inventaire à la PNA

Les éléments d’inventaire d’hydrogène, de coke et de four ci-dessus sont calculés à partir des résultats des blocs de raffinage et héritent donc de toute modulation des rendements sous-jacents due à la PNA (voir la sous-section *PNA-Aware Yield Modulation* du chapitre Refining Unit Operations). En particulier, une charge riche en aromatiques pour l’hydrocraqueur ou l’HDS augmente `H2ConsumptionKgPerS`, et avec elle la charge de H$_2$ en matière première, par rapport à une charge paraffinique au même débit ; une charge riche en aromatiques pour l’unité de cokéfaction ou le FCC augmente le rendement en coke et les émissions associées du régénérateur ou de la manutention du coke. Aucune configuration supplémentaire n’est nécessaire : l’inventaire ACV est reconstruit à chaque exécution à partir des `Results` actuels de chaque bloc.

###### Opérations de biotechnologie {#sec:lca_bio}

Les six opérations unitaires de biotechnologie sont détectées par le nom de leur classe (indépendamment de `ObjectType`, parce qu’elles héritent de classes de base génériques de réacteur ou d’opération unitaire) et dirigées vers un gestionnaire de biotechnologie dédié. Leurs émissions et leurs besoins en utilités sont saisis comme suit :

- **Bioréacteur** (*BioReactor*) : la puissance thermique nette `Result_Q_duty_kW` (calculée à partir du bilan thermique métabolique et du mode thermique) est ajoutée comme élément de *chauffage* ou de *refroidissement* selon son signe. Pour une fermentation aérobie, il s’agit généralement de refroidissement, parce que l’oxydation métabolique est exothermique ($\sim$<!-- -->450 kJ/mol O$_2$). L’électricité d’agitation et d’aération est estimée à $\sim$<!-- -->1 kW/m$^3$ de volume utile (base de conception standard d’un bioréacteur à cuve agitée).

- **Digesteur anaérobie** (*Anaerobic Digester*) : la puissance de chauffage pour maintenir la température de fonctionnement mésophile ($\sim$<!-- -->35 °C) ou thermophile ($\sim$<!-- -->55 °C) est prise de `Result_Q_duty_kW`. La sortie de CO$_2$ biogénique (`Result_CO2_kgs`) est signalée comme *DirectEmission* avec le CAS 124-38-9 ; le facteur de caractérisation biogénique est conventionnellement nul selon ISO 14067, mais le flux est listé par souci de transparence. L’électricité de mélange est estimée à $\sim$<!-- -->0.2 kW/m$^3$.

- **Prétraitement de la biomasse** : la puissance de chauffage varie avec le débit massique d’alimentation selon une énergie spécifique propre à chaque technologie (DiluteAcid 500 kJ/kg, SteamExplosion 1500 kJ/kg, Alkaline 300 kJ/kg, Organosolv 800 kJ/kg). La consommation de produits chimiques est ajoutée comme entrée de *matière première* avec son facteur d’émission amont du berceau à la porte : 1 % en masse de H$_2$SO$_4$ pour DiluteAcid (CAS 7664-93-9), 2 % en masse de NaOH pour Alkaline (CAS 1310-73-2), ou 5 % de 0.5 kg/kg d’appoint d’éthanol pour Organosolv (CAS 64-17-5).

- **Lyse cellulaire** (*Cell Lysis*) : l’électricité dépend de la technologie : l’homogénéisateur à haute pression utilise $0.0005 \times\mathrm{passes}\times
      p_{\mathrm{MPa}}$ kWh/kg (ce qui donne $\sim$<!-- -->0.08 kWh/kg à 2 passes et 80 MPa) ; le broyeur à billes $\sim$<!-- -->0.1 kWh/kg ; les ultrasons utilisent `Ultrasound_PowerDensity_WmL` directement proportionnel au débit ; les modes chimique, enzymatique et osmotique ont une énergie directe négligeable.

- **Épurateur de biogaz** (*Biogas Upgrader*) : électricité et chaleur dépendant de la technologie (par kg de biogaz brut) :

  - *WaterScrubbing* : 0.25 kWh$_e$/kg, sans chaleur.

  - *Amine* : 0.15 kWh$_e$/kg + 0.6 kWh$_{\mathrm{th}}$/kg (régénérateur).

  - *PSA* : 0.30 kWh$_e$/kg.

  - *MembraneSeparation* : 0.20 kWh$_e$/kg.

  La fuite de CH$_4$ (à partir de `CH4LossFraction`) est ajoutée comme *DirectEmission* avec le CAS 74-82-8 pour saisir son impact GWP$_{100}$ = 28, qui est le point critique d’une ACV de valorisation du biogaz.

- **Pyrolyse rapide CFB** (*CFB Fast Pyrolysis*) : l’ICV est réparti selon le mode d’alimentation en sable (`SandMode`) :

  - Mode *External* : la puissance nette de pyrolyse `Result_PyrolysisDuty_kW` est fournie par une source de chaleur externe (chaudière au gaz naturel ou sable d’utilité à haute température) et est ajoutée comme élément de *chauffage*.

  - Mode *InternalCharCombustor* : le réacteur est autotherme : le charbon est brûlé sur place pour régénérer le sable chaud. Aucune chaleur externe n’est consommée, mais la combustion génère une émission directe de CO$_2$ biogénique estimée à $m_{\mathrm{CO_2}} = 3.12 \, m_{\mathrm{char}}$ (à partir de $m_{\mathrm{char}} = m_{\mathrm{biomass}} \times
            w_{\mathrm{char,yield}}$, en supposant $\sim$<!-- -->85 % de carbone dans le charbon et une conversion complète en CO$_2$). Le CO$_2$ biogénique a un facteur de caractérisation de 0 selon ISO 14067, mais il est listé par souci de transparence.

  Les deux modes ont en commun : l’électricité du souffleur de gaz porteur pour le courant de N$_2$ de fluidisation ($\sim$<!-- -->0.05 kWh par kg d’alimentation en biomasse) et l’électricité de l’élévation pneumatique du sable ($\sim$<!-- -->0.02 kWh par kg de sable en circulation, avec `Result_SandCirculation_kgps`). Le réacteur est aussi couvert par la protection contre le double comptage.

Pour éviter un double comptage, le détecteur d’émissions en sortie de réacteur du constructeur d’inventaire ignore tout objet dont le nom de classe correspond à une opération unitaire de biotechnologie ; leurs émissions sont déjà saisies explicitement ci-dessus.

##### Phase 3 : évaluation de l’impact du cycle de vie (EICV) {#phase-3-évaluation-de-limpact-du-cycle-de-vie-eicv}

L’EICV applique la méthode intermédiaire CML 2001 baseline . Pour chaque catégorie d’impact $j$, l’impact total est calculé comme :


<a id="eq:lcia"></a>

\[
I_j = \sum_{i} m_i \times \mathrm{CF}_{i,j}\tag{1}
\]


où $m_i$ est la masse annuelle de la substance $i$ (kg/an) et $\mathrm{CF}_{i,j}$ est le facteur de caractérisation de la substance $i$ dans la catégorie d’impact $j$.

Les sept catégories d’impact sont :







| **Catégorie** | **Abréviation** | **Unité** | **Substance de référence** |
|:---|:---|:---|:---|
| Potentiel de réchauffement climatique | GWP$_{100}$ | kg CO$_2$-eq | CO$_2$ ($\mathrm{CF}=1$) |
| Potentiel d’acidification | AP | kg SO$_2$-eq | SO$_2$ ($\mathrm{CF}=1$) |
| Potentiel d’eutrophisation | EP | kg PO$_4$-eq | PO$_4^{3-}$ |
| Potentiel d’appauvrissement de la couche d’ozone | ODP | kg CFC-11-eq | CFC-11 ($\mathrm{CF}=1$) |
| Création d’ozone photochimique | POCP | kg C$_2$H$_4$-eq | Éthylène ($\mathrm{CF}=1$) |
| Potentiel de toxicité humaine | HTP | kg DCB-eq | 1,4-Dichlorobenzène |
| Épuisement abiotique (combustibles fossiles) | ADP$_{\mathrm{fossil}}$ | MJ | Énergie des combustibles fossiles |



###### Potentiel de réchauffement climatique

Les valeurs de GWP$_{100}$ suivent le rapport AR5 du GIEC  : CO$_2 = 1$, CH$_4 = 28$, N$_2$O $= 265$, CFC-11 $= 4660$, CFC-12 $= 10200$, HCFC-22 $= 1760$, CO $= 1.57$.

###### Normalisation par rapport à l’unité fonctionnelle

Les impacts annuels totaux sont normalisés par rapport à l’unité fonctionnelle :


<a id="eq:norm"></a>

\[
I_j^{\mathrm{FU}} = I_j \times \frac{m_{\mathrm{FU}}}{m_{\mathrm{product,annual}}}\tag{2}
\]


où $m_{\mathrm{FU}}$ est la masse de l’unité fonctionnelle (par exemple, 1 kg) et $m_{\mathrm{product,annual}}$ est la production annuelle totale.

##### Phase 4 : interprétation {#phase-4-interprétation}

La forme pour l’ensemble de l’usine fournit :

- **Analyse des contributions** : détail par opération unitaire de toutes les catégories d’impact (GWP, AP, EP, ADP), avec les pourcentages de contribution et l’identification de la catégorie dominante.

- **Identification des points critiques** : mise en évidence automatique des 3 principaux contributeurs pour *chaque* catégorie d’impact.

- **Sensibilité au mix électrique** : les utilisateurs peuvent changer la région du réseau électrique et relancer pour évaluer l’effet sur les résultats.

- **Interprétation assistée par l’IA** : analyse experte des résultats, générée par un LLM, avec des recommandations d’amélioration.

#### Normalisation et pondération {#sec:lca_normweight}

Les impacts caractérisés peuvent être normalisés et agrégés en un score unique.

###### Normalisation

Les impacts normalisés sont calculés comme :


<a id="eq:lca_norm"></a>

\[
I_j^{\mathrm{norm}} = \frac{I_j^{\mathrm{FU}}}{R_j}\tag{3}
\]


où $R_j$ est la valeur de référence mondiale CML 2001 pour la catégorie d’impact $j$ (total mondial, année 2000) :







| **Catégorie** | **Valeur de référence** | **Unité**              |
|:--------------|:------------------------|:-----------------------|
| GWP           | $4.22 \times 10^{13}$ | kgCO$_2$-eq/an       |
| AP            | $2.39 \times 10^{11}$ | kgSO$_2$-eq/an       |
| EP            | $1.58 \times 10^{11}$ | kgPO$_4$-eq/an       |
| ODP           | $2.27 \times 10^{8}$  | kgCFC-11-eq/an         |
| POCP          | $3.68 \times 10^{10}$ | kgC$_2$H$_4$-eq/an |
| HTP           | $2.58 \times 10^{12}$ | kgDCB-eq/an            |
| ADP           | $3.80 \times 10^{14}$ | MJ/an                  |



###### Pondération

Le score unique pondéré est :


<a id="eq:lca_single"></a>

\[
S = \sum_j I_j^{\mathrm{norm}} \times \frac{w_j}{100}\tag{4}
\]


où $w_j$ est le poids (%) attribué par l’utilisateur à la catégorie $j$. Les poids par défaut sont : GWP = 30, HTP = 20, AP/EP/ODP/POCP/ADP = 10 chacun. Les poids sont modifiables dans l’onglet Normalisation et pondération, sont enregistrés avec l’étude, et **Poids par défaut** (*Default weights*) les restaure.

#### Frontière du système {#sec:lca_boundary}

Deux options de frontière sont disponibles  :

###### Du berceau à la porte

Inclut la charge environnementale de la production de toutes les matières premières (impacts amont issus de la base de données de facteurs d’émission) plus les impacts du procédé sur site (utilités, émissions directes).

###### De la porte à la porte

Inclut uniquement les impacts du procédé sur site. Les impacts amont des matières premières sont exclus ; les flux de matières premières sont toujours listés dans l’inventaire pour le bilan matière, mais n’ont aucune charge environnementale.

#### Base de données des facteurs de caractérisation

La base de données intégrée de facteurs de caractérisation contient les facteurs intermédiaires CML 2001 baseline pour 15 substances courantes à émission directe (vers le compartiment air). Les entrées principales comprennent :







| **Substance** | **GWP** | **AP** | **EP** | **ODP** | **POCP** |
|:--------------|:-------:|:------:|:------:|:-------:|:--------:|
| CO$_2$      |   1.0   |   —    |   —    |    —    |  0.006   |
| CH$_4$      |   28    |   —    |   —    |    —    |  0.006   |
| N$_2$O      |   265   |   —    |   —    |  0.017  |    —     |
| SO$_2$      |    —    |  1.0   |   —    |    —    |  0.048   |
| NO$_x$      |    —    |  0.7   |  0.13  |    —    |  0.028   |
| NH$_3$      |    —    |  1.88  |  0.35  |    —    |    —     |



#### Base de données des mix électriques du réseau

Les valeurs d’intensité carbone (kg CO$_2$-eq/kWh) sont fournies pour 20 régions d’après les données de l’AIE et des réseaux nationaux  :







| **Région**       | **kg CO$_2$/kWh** | **Région**  | **kg CO$_2$/kWh** |
|:-----------------|:-------------------:|:------------|:-------------------:|
| Moyenne mondiale |        0.475        | France      |        0.052        |
| États-Unis       |        0.386        | Royaume-Uni |        0.193        |
| Union européenne |        0.231        | Norvège     |        0.017        |
| Chine            |        0.555        | Suède       |        0.013        |
| Inde             |        0.708        | Brésil      |        0.074        |



#### Interface utilisateur {#sec:lca_ui}

L’ACV de l’ensemble de l’usine se lance depuis le menu **Analyse du schéma** de la fenêtre du schéma de procédé dans l’interface classique, et depuis le menu **Outils** dans l’interface multiplateforme, sous **Analyse du cycle de vie $\rightarrow$ Analyse du cycle de vie de toute l’usine**. La fenêtre suit la disposition de la fenêtre TEA (§[Interface utilisateur](18-analyse-technico-economique-tea.md#sec:tea_ui)) :

- **Panneau de gauche** : **Charger un cas...** et **Enregistrer le cas...** en haut ; nom et description de l’étude, courant de produit (ou le produit principal, détecté), quantité de l’unité fonctionnelle, frontière du système (du berceau à la porte ou de la porte à la porte), méthode d’allocation, région du mix électrique du réseau, heures de fonctionnement par an, taux de taxe carbone et cases d’inclusion (émissions amont, directes, des utilités) ; **Exécuter** et **Exporter en CSV...** en bas, au-dessus d’une ligne d’état qui indique l’unité fonctionnelle et la production annuelle.

- **Panneau de droite** : les sept catégories d’impact par unité fonctionnelle et par an, et le score unique, en haut ; sous un séparateur, les onglets listés ci-dessous.

<!-- -->

- **Inventaire** : tous les flux de matière et d’énergie qui traversent la frontière, avec les débits, les quantités annuelles, les opérations unitaires sources et l’indication qu’un facteur d’émission a été associé ou non, ainsi que le nombre de flux de chaque type.

- **Contribution** : impacts par opération unitaire dans les sept catégories, avec la part de la catégorie choisie au-dessus du graphique et la catégorie dominante. Le graphique montre les douze plus grands contributeurs et regroupe les autres dans une seule barre (Figure [1](#fig:lca_contribution)).

- **Points critiques** : les 3 principaux contributeurs par catégorie d’impact.

- **Normalisation et pondération** : scores normalisés avec les références mondiales CML 2001, avec des poids modifiables par catégorie et le score unique agrégé (voir §[Normalisation et pondération](#sec:lca_normweight)). Une modification d’un poids met à jour le score immédiatement ; **Poids par défaut** restaure les valeurs par défaut.

- **Rapport** : toute l’évaluation en un seul document (résultats d’impact, analyse des contributions, points critiques par catégorie, inventaire complet du cycle de vie et résultats de normalisation et de pondération). **Copier le rapport** le place dans le presse-papiers au format Markdown.



<a id="fig:lca_contribution"></a>
![La fenêtre Analyse du cycle de vie de l’interface classique : impacts par unité fonctionnelle en haut et onglet Contribution en dessous.](images/screens_tealca/lca_contribution.png)

*Figure 1: La fenêtre Analyse du cycle de vie de l’interface classique : impacts par unité fonctionnelle en haut et onglet Contribution en dessous.*





<a id="fig:lca_norm"></a>
![L’onglet Normalisation et pondération.](images/screens_tealca/lca_normalization_and_weighting.png)

*Figure 2: L’onglet Normalisation et pondération.*



##### Fichiers de cas

L’étude (nom, description, réglages et poids) est stockée dans le schéma de procédé et enregistrée avec lui ; lorsque la fenêtre est ouverte sur un schéma de procédé qui contient une étude, l’évaluation s’exécute d’elle-même. **Enregistrer le cas...** et **Charger un cas...** écrivent et lisent la même étude sous la forme d’un fichier `.dwlca`.

##### Analyse assistée par l’IA

Le bouton « Analyser avec l’AI » de l’onglet Rapport envoie le rapport complet à l’assistant IA de DWSIM, qui fournit des analyses d’expert sur les principaux points critiques environnementaux, les possibilités d’amélioration, la comparaison avec des valeurs typiques, l’évaluation de la qualité des données et des recommandations hiérarchisées. La réponse de l’IA est diffusée en temps réel et ajoutée au rapport.

##### Export CSV

Le bouton « Exporter en CSV... » exporte l’analyse complète dans un fichier à séparateur point-virgule contenant les résultats d’impact, l’inventaire du cycle de vie, le détail par opération unitaire et le tableau de normalisation et de pondération.

##### Rapport de simulation

Lorsque le schéma de procédé contient une analyse du cycle de vie enregistrée et que l’abonnement est Premium+, la fenêtre Rapport du menu Résultats propose la section **Analyse du cycle de vie**. Elle écrit les catégories d’impact par unité fonctionnelle et par an, la contribution de chaque opération unitaire à une catégorie que vous choisissez, avec son graphique, les points critiques, l’inventaire du cycle de vie et la normalisation et la pondération. Les options de la section permettent d’omettre les parties dont vous n’avez pas besoin. La section recalcule l’évaluation à partir du cas enregistré et laisse le schéma de procédé tel qu’il était.

##### Interface multiplateforme

L’interface multiplateforme a la même fenêtre, les mêmes données d’entrée, les mêmes onglets et le même graphique (Figure [3](#fig:lca_av)). Son onglet Rapport affiche le rapport sous forme de texte Markdown.



<a id="fig:lca_av"></a>
![La fenêtre Analyse du cycle de vie de l’interface multiplateforme.](images/screens_tealca/av_lca_contribution.png)

*Figure 3: La fenêtre Analyse du cycle de vie de l’interface multiplateforme.*



#### Clés ExtraProperties

Les résultats d’ACV par équipement sont stockés dans les `ExtraProperties` de chaque opération unitaire avec les clés suivantes :







| **Clé** | **Description** |
|:---|:---|
| `LCA_{Tag}_GWP_kgCO2eq` | Potentiel de réchauffement climatique (kg CO$_2$-eq/an) |
| `LCA_{Tag}_AP_kgSO2eq` | Potentiel d’acidification (kg SO$_2$-eq/an) |
| `LCA_{Tag}_EP_kgPO4eq` | Potentiel d’eutrophisation (kg PO$_4$-eq/an) |
| `LCA_{Tag}_ODP_kgCFC11eq` | Potentiel d’appauvrissement de la couche d’ozone (kg CFC-11-eq/an) |
| `LCA_{Tag}_POCP_kgC2H4eq` | Création d’ozone photochimique (kg C$_2$H$_4$-eq/an) |
| `LCA_{Tag}_HTP_kgDCBeq` | Potentiel de toxicité humaine (kg DCB-eq/an) |
| `LCA_{Tag}_ADP_MJ` | Épuisement abiotique, fossile (MJ/an) |
| `LCA_{Tag}_DominantCategory` | Nom de la catégorie d’impact dominante |
| `LCA_{Tag}_MarkdownReport` | Rapport d’impact par équipement (Markdown) |



###### Résultats de l’ensemble de l’usine

Lorsque l’analyse de l’ensemble de l’usine ou l’API est exécutée, les clés suivantes sont stockées dans les `ExtraProperties` *au niveau du schéma de procédé* :









#### API programmatique {#sec:lca_api}

La classe statique `LCAApi` fournit une interface programmatique pour exécuter une analyse du cycle de vie complète depuis du code.

##### Utilisation de base

    using DWSIM.Extensions.LifeCycleAssessment;

    // Run LCA with default settings
    LCAApiResult result = LCAApi.Analyze(flowsheet);

    // Access key impacts (per functional unit)
    double gwp = result.GWP;   // kg CO2-eq per FU
    double ap  = result.AP;    // kg SO2-eq per FU
    double ep  = result.EP;    // kg PO4-eq per FU

    // Access annual totals
    double gwpAnnual = result.GWP_Annual;

    // Identify hotspots
    foreach (string hotspot in result.Hotspots)
        Console.WriteLine($"Hotspot: {hotspot}");

    // Get the full Markdown report
    string report = result.MarkdownReport;

##### Paramètres personnalisés

    var settings = new LCASettings
    {
        SystemBoundary = SystemBoundaryType.CradleToGate,
        ElectricityGridRegion = "European Union",
        OperatingHoursPerYear = 8000,
        IncludeUpstreamEmissions = true,
        IncludeDirectEmissions = true,
        IncludeUtilityEmissions = true
    };
    LCAApiResult result = LCAApi.Analyze(flowsheet, settings);

##### Structure du résultat

La classe `LCAApiResult` contient :

- **Périmètre** : `FunctionalUnit` (chaîne de description), `AnnualProductionFU` (production annuelle en unités fonctionnelles).

- **Impacts par UF** : `GWP`, `AP`, `EP`, `ODP`, `POCP`, `HTP`, `ADP`.

- **Impacts annuels** : `GWP_Annual`, `AP_Annual`, `EP_Annual`, `ODP_Annual`, `POCP_Annual`, `HTP_Annual`, `ADP_Annual`.

- **Détail** : `Impacts`, `Contributions`, `Hotspots` (noms des 3 principaux contributeurs).

- **Inventaire** : `InventorySummary` (nombres par type de flux) et `Inventory` (liste complète des éléments d’inventaire).

- **Rapport** : `MarkdownReport`, l’analyse complète au format Markdown.

L’API stocke automatiquement tous les résultats dans les `ExtraProperties` du schéma de procédé (voir le tableau ci-dessus), ce qui les rend accessibles à d’autres extensions, à des scripts et à l’assistant IA de DWSIM.

