# Modèles spécialisés / paquets de propriétés

#### Tables de vapeur IAPWS-IF97

L’eau est utilisée comme fluide de refroidissement ou fluide caloporteur et joue un rôle important pour la climatisation. Pour la conservation ou pour obtenir des propriétés voulues, l’eau doit être retirée des substances (séchage). Dans d’autres cas, l’eau doit être ajoutée (humidification). De plus, de nombreuses réactions chimiques ont lieu dans des solutions aqueuses. C’est pourquoi beaucoup de travail a été consacré à l’étude et à la mesure des propriétés de l’eau au fil des ans. Les propriétés thermodynamiques, de transport et autres de l’eau sont mieux connues que celles de toute autre substance. Des données précises sont particulièrement nécessaires pour la conception des équipements des centrales à vapeur (chaudières, turbines, condenseurs). Dans ce domaine, il est également important que toutes les parties concernées, par exemple les entreprises qui soumissionnent pour des équipements d’une nouvelle centrale à vapeur, fondent leurs calculs sur les mêmes valeurs de propriétés, parce que de petites différences peuvent produire des différences appréciables.

Une norme pour les propriétés thermodynamiques de l’eau sur une large plage de température et de pression a été élaborée dans les années 1960, la formulation IFC de 1967 pour usage industriel (IFC-67). Depuis 1967, IFC-67 a été utilisée pour des calculs « officiels » tels que les calculs de garantie de performance de cycles de puissance.

En 1997, IFC-67 a été remplacée par une nouvelle formulation, la formulation industrielle IAPWS 1997 pour les propriétés thermodynamiques de l’eau et de la vapeur, ou **IAPWS-IF97** en abrégé. IAPWS-IF97 a été élaborée dans le cadre d’un projet de recherche international coordonné par l’Association internationale pour les propriétés de l’eau et de la vapeur (IAPWS). La formulation est décrite dans un article de W. Wagner et al., « The IAPWS Industrial Formulation 1997 for the Thermodynamic Properties of Water and Steam », ASME J. Eng. Gas Turbines and Power, Vol. 122 (2000), pp. 150-182, et dans plusieurs ouvrages de tables de vapeur, notamment ASME Steam Tables et Properties of Water and Steam de W. Wagner, Springer 1998.

IAPWS-IF97 divise la surface thermodynamique en cinq régions :

- Région 1 pour l’état liquide des basses aux hautes pressions,

- Région 2 pour l’état vapeur et gaz parfait,

- Région 3 pour l’état thermodynamique autour du point critique,

- Région 4 pour la courbe de saturation (équilibre vapeur-liquide),

- Région 5 pour les hautes températures au-dessus de 1073.15 K (800 °C) et les pressions jusqu’à 10 MPa (100 bar).

Pour les régions 1, 2, 3 et 5, les auteurs d’IAPWS-IF97 ont élaboré des équations fondamentales d’une très grande précision. Les régions 1, 2 et 5 sont couvertes par des équations fondamentales pour l’énergie libre de Gibbs g(T,p), la région 3 par une équation fondamentale pour l’énergie libre de Helmholtz f(T,v). Toutes les propriétés thermodynamiques peuvent alors être calculées à partir de ces équations fondamentales en utilisant les relations thermodynamiques appropriées. Pour la région 4, une équation de la pression de saturation a été élaborée.

Dans les applications du génie chimique, ce sont principalement les régions 1, 2, 4 et, dans une certaine mesure, la région 3 qui présentent un intérêt. Le domaine de validité de ces régions, les équations de calcul des propriétés thermodynamiques et les références sont résumés dans l’Annexe 1. Les équations de la région 5 à haute température doivent être recherchées dans les références. Pour les régions 1 et 2, les propriétés thermodynamiques sont données en fonction de la température et de la pression, pour la région 3 en fonction de la température et de la masse volumique. Pour d’autres variables indépendantes, un calcul itératif est généralement nécessaire. IAPWS-IF97 fournit des équations dites inverses qui permettent le calcul direct des propriétés en fonction d’autres ensembles de variables (voir les références).

La précision des équations et la cohérence le long des frontières des régions sont plus que suffisantes pour les applications d’ingénierie.

Plus d’informations sur la formulation des Tables de vapeur IAPWS-IF97 (*IAPWS-IF97 Steam Tables*) se trouvent à l’adresse <http://www.thermo.ruhr-uni-bochum.de/en/prof-w-wagner/software/iapws-if97.html?id=172>.

#### Eau de mer IAPWS-08

Le paquet de propriétés Eau de mer IAPWS-08 (*IAPWS-08 Seawater*) repose sur la bibliothèque **Seawater-Ice-Air (SIA)**. La bibliothèque Seawater-Ice-Air (SIA) contient les sous-programmes **TEOS-10** qui permettent d’évaluer un large éventail de propriétés thermodynamiques de l’eau pure (avec IAPWS-95), de l’eau de mer (avec IAPWS-08 pour la partie saline), de la glace Ih (avec IAPWS-06) et de l’air humide (avec Feistel et al. (2010a), IAPWS (2010)).

**TEOS-10** repose sur une formulation par fonction de Gibbs à partir de laquelle toutes les propriétés thermodynamiques de l’eau de mer (masse volumique, enthalpie, entropie, vitesse du son, etc.) peuvent être déduites de façon thermodynamiquement cohérente. TEOS-10 a été adoptée par la Commission océanographique intergouvernementale lors de sa 25e Assemblée en juin 2009 pour remplacer EOS-80 comme description officielle des propriétés de l’eau de mer et de la glace en sciences marines.

Un changement important par rapport aux pratiques passées est que TEOS-10 utilise la salinité absolue SA (fraction massique de sel dans l’eau de mer) au lieu de la salinité pratique SP (qui est essentiellement une mesure de la conductivité de l’eau de mer) pour décrire la teneur en sel de l’eau de mer. Les salinités océaniques ont maintenant pour unité le g/kg.

La salinité absolue (g/kg) est une unité SI de concentration. Les propriétés thermodynamiques de l’eau de mer, telles que la masse volumique et l’enthalpie, sont maintenant correctement exprimées comme des fonctions de la salinité absolue et non plus comme des fonctions de la conductivité de l’eau de mer. Les variations spatiales de la composition de l’eau de mer font que la salinité absolue n’est pas simplement proportionnelle à la salinité pratique ; TEOS-10 contient des procédures pour corriger ces effets.

Plus d’informations sur la bibliothèque SIA se trouvent à l’adresse <http://www.teos-10.org/software.htm>.

#### Black-Oil

Lorsque des fluides s’écoulent d’un réservoir pétrolier vers la surface, la pression et la température diminuent. Cela affecte l’équilibre gaz/liquide et les propriétés des phases gaz et liquide. Le modèle black-oil permet d’estimer ces propriétés à partir d’un minimum de données d’entrée.

Le modèle black-oil utilise 2 pseudo-composants :

1.  L’huile, qui est généralement définie comme l’huile produite, dans les conditions du réservoir de stockage.

2.  Le gaz, qui est alors défini comme le gaz produit dans les conditions atmosphériques standard.

L’hypothèse de modélisation de base est que le gaz peut se dissoudre dans la phase d’hydrocarbure liquide, mais que l’huile ne se dissout pas dans la phase gazeuse. Cela implique que la composition de la phase gazeuse est supposée la même à toutes les pressions et températures.

L’hypothèse du modèle black-oil est raisonnable pour les mélanges de composants lourds et légers, comme beaucoup d’huiles de réservoir. L’hypothèse devient moins bonne pour les mélanges qui contiennent beaucoup de composants intermédiaires (propane, butane), et elle est directement trompeuse pour les mélanges de composants légers et intermédiaires que l’on trouve typiquement dans les réservoirs de condensats.

Dans DWSIM (*In DWSIM*), un ensemble de modèles calcule les propriétés d’un fluide black oil afin qu’il puisse être utilisé dans une simulation de procédé. Les fluides black-oil sont définis dans DWSIM par un ensemble minimal de propriétés :

- Densité relative de l’huile (SGo) dans les conditions standard

- Densité relative du gaz (SGg) dans les conditions standard

- Rapport gaz/huile (GOR) dans les conditions standard

- Sédiments de base et eau (%)

Les fluides black oil sont définis et créés à l’aide de l’outil **Créateur de composés** (*Compound Creator*). Si plusieurs fluides black-oil sont ajoutés à une simulation, un fluide unique est calculé (d’après des propriétés black-oil moyennées) et utilisé pour calculer les conditions d’équilibre des courants et les propriétés des phases.

Le paquet de propriétés Black-Oil est un paquet simplifié pour des calculs de procédé rapides faisant intervenir les fluides black-oil décrits ci-dessus. Toutes les propriétés dont les opérations unitaires ont besoin sont calculées à partir de l’ensemble des quatre propriétés de base (SGo, SGg, GOR et BSW), si bien que les résultats des calculs ne peuvent en aucun cas être considérés comme précis. Ils peuvent présenter des erreurs de plusieurs ordres de grandeur par rapport aux données du monde réel.

Pour des simulations de fluides pétroliers plus précises, utilisez les outils de caractérisation pétrolière disponibles dans DWSIM avec un modèle d’équation d’état comme Peng-Robinson ou Soave-Redlich-Kwong.

#### CoolProp

CoolProp est une bibliothèque C++ qui met en œuvre des équations d’état de fluides purs et pseudo-purs et des propriétés de transport pour 114 composants.

La bibliothèque CoolProp fournit actuellement des données thermophysiques pour 114 fluides de travail purs et pseudo-purs. Les sources bibliographiques des propriétés thermodynamiques et de transport de chaque fluide sont résumées dans un tableau des Informations complémentaires disponible dans la référence ci-dessus.

Pour le paquet de propriétés CoolProp, DWSIM met en œuvre des règles de mélange simples fondées sur des moyennes des fractions massiques afin de calculer l’enthalpie, l’entropie, les capacités calorifiques et la masse volumique du mélange (et, par conséquent, le facteur de compressibilité). Pour les calculs d’équilibre, DWSIM a besoin des valeurs des coefficients de fugacité à la température et à la pression du système. Dans le paquet de propriétés CoolProp, les phases vapeur et liquide sont considérées comme idéales.

Plus d’informations sur CoolProp se trouvent à l’adresse <http://www.coolprop.org>.

#### NRTL électrolytes (eNRTL) {#sec:enrtl}

##### Aperçu

Le modèle NRTL électrolytes (eNRTL, pour Electrolyte Non-Random Two-Liquid) calcule les coefficients d’activité de solutions aqueuses d’électrolytes en séparant l’énergie de Gibbs d’excès en deux contributions additives  :


<a id="eq:enrtl_split"></a>

\[
\ln\gamma_{i} = \ln\gamma_{i}^{\mathrm{LR}} + \ln\gamma_{i}^{\mathrm{SR}}\tag{1}
\]


où le terme à longue portée (LR) rend compte des interactions électrostatiques ion–ion par l’équation de Pitzer–Debye–Hückel, et le terme à courte portée (SR) capture les effets de composition locale par le formalisme NRTL.

##### Terme à longue portée : Pitzer–Debye–Hückel {#terme-à-longue-portée-pitzerdebyehückel}

La force ionique en base de fraction molaire est


\[
I_{x} = \tfrac{1}{2}\sum_{i} x_{i} z_{i}^{2}
\]


où $x_{i}$ est la fraction molaire et $z_{i}$ le nombre de charge de l’espèce $i$.

Pour un *ion* $i$, la contribution à longue portée est 


<a id="eq:pdh_ion"></a>

\[
\ln\gamma_{i}^{\mathrm{PDH}} = -A_{\varphi}\, z_{i}^{2}
    \left[
      \frac{\sqrt{I_{x}}}{1+\rho\sqrt{I_{x}}}
      + \frac{2}{\rho}\ln\!\left(1+\rho\sqrt{I_{x}}\right)
    \right]\tag{2}
\]


où $\rho = 14.9$ Å est le paramètre de plus courte distance d’approche (valeur par défaut).

Pour un *solvant* $s$ :


\[
\ln\gamma_{s}^{\mathrm{PDH}} =
    \frac{2\,A_{\varphi}\,M_{s}}{\rho^{3}}
    \left[
      1 + \rho\sqrt{I_{x}}
      - \frac{1}{1+\rho\sqrt{I_{x}}}
      - 2\ln\!\left(1+\rho\sqrt{I_{x}}\right)
    \right]
\]


avec $M_{s} = 0.018015$ kg/mol pour l’eau.

Le paramètre de Debye–Hückel $A_{\varphi}$ (mol$^{1/2}$ kg$^{-1/2}$) dépend de la température et des propriétés du solvant :


\[
A_{\varphi} = \frac{1}{3}
    \left(\frac{2\pi N_{\mathrm{A}}\rho_{s}}{1000}\right)^{\!1/2}
    \left(\frac{e^{2}}{\varepsilon\, k_{\mathrm{B}}\, T}\right)^{\!3/2}
\]


où $N_{\mathrm{A}}$ est le nombre d’Avogadro, $\rho_{s}$ la masse volumique du solvant (kg/m$^{3}$), $e$ la charge élémentaire, $\varepsilon$ la constante diélectrique, et $k_{\mathrm{B}}$ la constante de Boltzmann.

##### Terme à courte portée : NRTL à composition locale {#terme-à-courte-portée-nrtl-à-composition-locale}

La contribution à courte portée suit la théorie à deux liquides de Renon & Prausnitz , étendue aux électrolytes par Chen & Evans . Deux hypothèses principales sont posées : (1) l’électroneutralité locale autour de chaque espèce centrale, et (2) la répulsion entre ions de même signe (des ions de même charge ne sont pas des voisins immédiats).

L’élément $G$ de la matrice NRTL est


\[
G_{ij} = \exp\!\left(-\alpha\,\tau_{ij}\right)
\]


où $\alpha = 0.2$ (valeur par défaut pour les paires molécule–ion) est le paramètre de non-aléatoire et $\tau_{ij}$ est le paramètre d’énergie d’interaction binaire.

###### Paramètres eau–électrolyte

Pour un sel unique $\ce{C_{\nu+}A_{\nu-}}$ dissous dans l’eau, deux paramètres $\tau$ asymétriques sont nécessaires : $\tau_{w,ca}$ (l’eau autour de la paire cation–anion) et $\tau_{ca,w}$ (la paire d’ions autour de l’eau). La dépendance en température est exprimée par la forme de Gibbs–Helmholtz à trois paramètres de Hossain, Bhattacharia et Chen  :


<a id="eq:tau_T"></a>

\[
\tau_{ij}(T) = \Delta g_{ij}
                + \Delta h_{ij}\!\left(\frac{1}{T} - \frac{1}{T_\mathrm{ref}}\right)
                + \Delta c_{p,ij}\!\left(\frac{T_\mathrm{ref}-T}{T} + \ln\frac{T}{T_\mathrm{ref}}\right)\tag{3}
\]


avec $T_\mathrm{ref} = 298.15$ K. $\tau_{ij}$, $\Delta g_{ij}$ et $\Delta c_{p,ij}$ sont sans dimension ; $\Delta h_{ij}$ a pour unité le K. À $T = T_\mathrm{ref}$, l’ expression se réduit à $\tau_{ij} = \Delta g_{ij}$, de sorte que les coefficients $\Delta g$ sont numériquement identiques aux valeurs de référence à température $\tau_{w,ca}$ et $\tau_{ca,w}$.

###### Coefficient d’activité d’un solvant



\[
\ln\gamma_{m}^{\mathrm{SR}}
  = \sum_{c,a} \left(x_{c} + x_{a}\right)
    \left(
      \frac{x_{m}\,G_{m,c}\,\delta\tau_{m,c}}{D_{c}}
      +\frac{x_{m}\,G_{m,a}\,\delta\tau_{m,a}}{D_{a}}
    \right)
\]


où $\delta\tau_{m,c} = \tau_{m,c} - \sum_{j} x_{j} G_{j,c}\tau_{j,c} / D_{c}$, $D_{c} = x_{m} G_{m,c} + x_{a} G_{a,c}$, et de même pour l’anion.

###### Coefficient d’activité d’un cation



\[
\ln\gamma_{c}^{\mathrm{SR}}
  = \sum_{m,a} \frac{G_{m,c}}{D}
    \left(\tau_{m,c} - \frac{\sum_{j} x_{j} G_{j,c}\tau_{j,c}}{D}\right),
  \qquad
  D = \sum_{m} x_{m} G_{m,c} + \sum_{a'} x_{a'} G_{a',c}
\]


L’expression pour un anion est symétrique, les rôles des cations et des anions étant échangés.

##### Coefficient d’activité ionique moyen

Le coefficient d’activité ionique moyen du sel $\mathrm{C}_{\nu_{+}}\mathrm{A}_{\nu_{-}}$ est


\[
\ln\gamma_{\pm} =
    \frac{\nu_{+}\ln\gamma_{c} + \nu_{-}\ln\gamma_{a}}{\nu_{+} + \nu_{-}}
\]


##### Paramètres

| Symbole | Description | Valeur par défaut |
|:---|:---|:---|
| $\alpha$ | Paramètre de non-aléatoire (molécule–ion) | 0.2 |
| $\varepsilon$ | Constante diélectrique du solvant | 78.54 |
| $\rho_{s}$ | Masse volumique du solvant (kg/m$^{3}$) | 997.0 |
| $\rho$ | Paramètre de distance d’approche de Pitzer–DH (Å) | 14.9 |
| $\tau_{w,ca}$ | Paramètre d’énergie eau–électrolyte | ajusté |
| $\tau_{ca,w}$ | Paramètre d’énergie électrolyte–eau | ajusté |
| $\Delta g_{ij}$ | Coefficient d’énergie de Gibbs de $\tau_{ij}(T)$ | ajusté |
| $\Delta h_{ij}$ | Coefficient enthalpique de $\tau_{ij}(T)$ (K) | ajusté |
| $\Delta c_{p,ij}$ | Coefficient de capacité calorifique de $\tau_{ij}(T)$ | ajusté |
| $T_\mathrm{ref}$ | Température de référence pour $\tau_{ij}(T)$ | 298.15 K |

Paramètres du modèle eNRTL

##### Domaine de validité et validation {#sec:enrtl_validity}

| Propriété | Plage recommandée |
|:---|:---|
| Température | 273–473 K (0–200 $^{\circ}$C) pour le jeu de paramètres de base |
| Force ionique | 0–6 mol/kg pour les sels ajustés ; jusqu’à saturation lorsque c’est validé |
| Pression | 1–500 bar (pas de paramètres de pression explicites ; utilise la vapeur en gaz parfait) |
| Solvant | Eau uniquement (l’extension à plusieurs solvants n’est pas implémentée) |
| Équilibres acide–base | Traités par des réactions d’équilibre définies dans le schéma de procédé |

Domaine de fonctionnement recommandé pour eNRTL

###### Base de données de paramètres

L’implémentation eNRTL de DWSIM est livrée avec le fichier de paramètres JSON `enrtl_parameters.json` contenant **137 paires $\tau$ eau–électrolyte** : 45 issues de l’ajustement original de Chen & Evans  (NaCl, KCl, LiCl, HCl, NaBr, KBr, NaI, NaOH, KOH, NaNO$_3$, KNO$_3$, NH$_4$Cl, Na$_2$SO$_4$, K$_2$SO$_4$, CaCl$_2$, MgCl$_2$, BaCl$_2$, MgSO$_4$, CaSO$_4$, H$_2$SO$_4$, plus 25 paires supplémentaires 1–1, 1–2, 2–1, 3–1) et 92 entrées ajustées automatiquement à partir des paramètres de Pitzer de sels uniques de Kim & Frederick  (halogénures de métaux de transition, perchlorates, nitrates, sulfates et certains sels d’oxoanions 1–1). La dépendance en température est codée avec la forme à trois paramètres de l’Équation [3](#eq:tau_T) lorsque des données calorimétriques mesurées sont disponibles ; sinon les coefficients $\Delta h$ et $\Delta c_{p}$ valent zéro par défaut.

###### Domaines d’application

- **Chimie de l’eau de refroidissement et de l’eau de procédé :** solutions d’électrolytes mixtes diluées pour l’analyse du pH, de la conductivité et des précurseurs de corrosion.

- **Traitement des saumures et procédés géothermiques :** courants concentrés de chlorures et de sulfates de Na/K/Ca/Mg jusqu’à la limite de validité de $\sim$<!-- -->6 mol/kg.

- **Traitement des gaz acides avec des électrolytes forts :** eaux acides et systèmes ammoniac–carbonate où des réactions de dissociation sont ajoutées à l’ensemble des réactions du schéma de procédé.

- **Cristallisation de sels :** schémas de procédé de cristallisation fractionnée couplés au solveur d’équilibre, exposant des réactions de précipitation $\Delta G^{\circ}$.

###### Validation par rapport aux $\gamma_{\pm}$ expérimentaux

Pour les sels du jeu `water_electrolyte_pairs`, l’implémentation reproduit les corrélations publiées de Chen–Evans avec la précision numérique. Pour le sous-ensemble de Kim–Frederick ajusté automatiquement, les résidus par rapport aux données isopiestiques / de force électromotrice sous-jacentes de Robinson & Stokes  sont typiquement $\chi^{2} < 10^{-2}$ de $m = 0.05\,m_{\max}$ à $0.95\,m_{\max}$ ($m_{\max}$ étant la molalité de saturation documentée de chaque sel), les écarts les plus défavorables étant limités à la queue de $m$ élevé des systèmes fortement appariés en ions (notamment FeCl$_3$, ZnBr$_2$, ZnI$_2$).

###### Repli sur Pitzer pour les paires sans paramètres

Lorsqu’un sel rencontré à l’exécution n’a pas d’entrée $\tau$ dans `enrtl_parameters.json` mais qu’un jeu de paramètres de Pitzer pour sel unique est disponible dans le fichier associé `pitzer_parameters.json` (voir la Section [Base de données des paramètres de Pitzer de sels uniques (`pitzer_parameters.json`)](#sec:pitzer_database)), le paquet de propriétés émet un avertissement dans le journal du schéma de procédé, qui identifie la paire et indique les valeurs $\beta^{0}$, $\beta^{1}$, $C^{\varphi}$ de Pitzer disponibles. La paire inconnue contribue sinon $\tau = 0$ au terme à courte portée (contribution résiduelle idéale ; seul le terme à longue portée de Pitzer–Debye–Hückel est alors actif).

#### UNIQUAC étendu {#sec:exuniquac}

##### Aperçu

Le modèle UNIQUAC étendu de Thomsen et al.  calcule les coefficients d’activité de l’eau et des espèces ioniques dans des solutions aqueuses d’électrolytes. Il ajoute un terme électrostatique de Debye–Hückel étendu à l’expression UNIQUAC standard  :


<a id="eq:uniquac_split"></a>

\[
\ln\gamma_{i} =
    \ln\gamma_{i}^{\mathrm{comb}}
    + \ln\gamma_{i}^{\mathrm{res}}
    + \ln\gamma_{i}^{\mathrm{DH}}\tag{4}
\]


##### Terme combinatoire

Le terme combinatoire (entropique) a la forme UNIQUAC standard :


\[
\ln\gamma_{i}^{\mathrm{comb}}
  = \ln\frac{\Phi_{i}}{x_{i}}
    + 1 - \frac{\Phi_{i}}{x_{i}}
    - \frac{Z}{2}\,q_{i}
      \left[\ln\frac{\Theta_{i}}{\Phi_{i}} + 1 - \frac{\Theta_{i}}{\Phi_{i}}\right]
\]


où $Z = 10$ est le nombre de coordination du réseau,


\[
\Phi_{i} = \frac{r_{i}\,x_{i}}{\displaystyle\sum_{j} r_{j}\,x_{j}},
  \qquad
  \Theta_{i} = \frac{q_{i}\,x_{i}}{\displaystyle\sum_{j} q_{j}\,x_{j}}
\]


et $r_{i}$, $q_{i}$ sont respectivement les paramètres de volume et de surface UNIQUAC.

###### Correction de dilution infinie pour les ions

Les ions utilisent la convention de référence asymétrique (McInnes). Le terme combinatoire à dilution infinie est évalué à $x_{\mathrm{w}} = 1$ :


\[
\ln\gamma_{i}^{\mathrm{comb},\infty}
  = \ln\frac{r_{i}}{r_{\mathrm{w}}}
    + 1 - \frac{r_{i}}{r_{\mathrm{w}}}
    - \frac{Z}{2}\,q_{i}
      \left[
        \ln\frac{q_{i}/q_{\mathrm{w}}}{r_{i}/r_{\mathrm{w}}}
        + 1 - \frac{q_{i}/q_{\mathrm{w}}}{r_{i}/r_{\mathrm{w}}}
      \right]
\]


##### Terme résiduel

Le terme résiduel (enthalpique) est


\[
\ln\gamma_{i}^{\mathrm{res}} = q_{i}
    \left[
      1 - \ln\!\left(\sum_{j}\Theta_{j}\,\psi_{ji}\right)
        - \sum_{j}\frac{\Theta_{j}\,\psi_{ij}}{\sum_{k}\Theta_{k}\,\psi_{kj}}
    \right]
\]


où le paramètre d’interaction de segment UNIQUAC est


\[
\psi_{ji}(T) = \exp\!\left(-\frac{u_{ji}(T) - u_{ii}(T)}{T}\right)
\]


avec une dépendance linéaire en température des énergies d’interaction :


<a id="eq:uT"></a>

\[
u_{ij}(T) = u_{ij}^{0} + u_{ij}^{T}\,(T - 298.15)\tag{5}
\]


La même correction de dilution infinie est appliquée aux ions : $\ln\gamma_{i}^{\mathrm{res},*} =
 \ln\gamma_{i}^{\mathrm{res}} - \ln\gamma_{i}^{\mathrm{res},\infty}$.

##### Terme électrostatique de Debye–Hückel

Selon la formulation de Debye–Hückel étendue de Sander et al. , la contribution électrostatique est :

Pour un *ion* $i$ :


<a id="eq:dh_ion"></a>

\[
\ln\gamma_{i}^{\mathrm{DH}}
  = -\frac{A(T)\,z_{i}^{2}\,\sqrt{I_{x}}}{1 + b\sqrt{I_{x}}}\tag{6}
\]


Pour l’*eau* :


<a id="eq:dh_water"></a>

\[
\ln\gamma_{\mathrm{w}}^{\mathrm{DH}}
  = \frac{2\,A(T)\,M_{\mathrm{w}}}{b^{3}}
    \left[
      1 + b\sqrt{I_{x}}
      - \frac{1}{1+b\sqrt{I_{x}}}
      - 2\ln\!\left(1+b\sqrt{I_{x}}\right)
    \right]\tag{7}
\]


où $b = 1.5$ (kg/mol)$^{1/2}$ et $M_{\mathrm{w}} = 0.018015$ kg/mol.

Le paramètre de Debye–Hückel $A(T)$ est donné par l’ajustement polynomial valable de 240 K à 540 K  :


<a id="eq:A_T"></a>

\[
A(T) = 1.131 + 1.335\times10^{-3}(T-273.15) + 1.164\times10^{-5}(T-273.15)^{2}\tag{8}
\]


La force ionique en fraction molaire est


\[
I_{x} = \tfrac{1}{2}\sum_{i} x_{i}\,z_{i}^{2}
\]


##### Convention de référence pour les ions

Pour les espèces ioniques, le coefficient d’activité total utilise la normalisation asymétrique (à dilution infinie) :


\[
\ln\gamma_{i}^{*} =
    \bigl(\ln\gamma_{i}^{\mathrm{comb}} - \ln\gamma_{i}^{\mathrm{comb},\infty}\bigr)
    + \bigl(\ln\gamma_{i}^{\mathrm{res}} - \ln\gamma_{i}^{\mathrm{res},\infty}\bigr)
    + \ln\gamma_{i}^{\mathrm{DH}}
\]


L’eau utilise la convention symétrique (de Raoult) : $\ln\gamma_{\mathrm{w}} =
 \ln\gamma_{\mathrm{w}}^{\mathrm{comb}}
 + \ln\gamma_{\mathrm{w}}^{\mathrm{res}}
 + \ln\gamma_{\mathrm{w}}^{\mathrm{DH}}$.

##### Paramètres

| Symbole | Description | Valeur par défaut / source |
|:---|:---|:---|
| $Z$ | Nombre de coordination | 10 |
| $r_{i}$ | Paramètre de volume UNIQUAC | Thomsen (1997) |
| $q_{i}$ | Paramètre de surface UNIQUAC | Thomsen (1997) |
| $u_{ij}^{0}$ | Énergie d’interaction de base (K) | ajusté |
| $u_{ij}^{T}$ | Coefficient de température de $u_{ij}$ | ajusté |
| $b$ | Paramètre $b$ de Debye–Hückel (kg/mol)$^{1/2}$ | 1.5 |
| $A_{0},A_{1},A_{2}$ | Coefficients polynomiaux de $A(T)$ | Éq. [8](#eq:A_T) |

Paramètres du modèle UNIQUAC étendu

##### Domaine de validité et validation {#sec:exuniquac_validity}

| Propriété | Plage recommandée |
|:---|:---|
| Température | 273–473 K (0–200 $^{\circ}$C) pour le jeu de base de Thomsen 1997 |
|  | jusqu’à 523 K (250 $^{\circ}$C) pour les systèmes couverts par García 2005–2006 |
| Force ionique | 0–6 mol/kg pour le jeu de base de 12 ions |
|  | 0–3 mol/kg pour les métaux de transition (lorsqu’ils sont ajoutés d’après Hashemi 2017) |
| Pression | 1–1000 bar ($K_{sp}$ dépendant de la pression d’après García 2006 Tableau 5) |
| Solvants | eau + méthanol + éthanol + 1-/2-propanol + 1-/2-butanol |
|  | \+ i-/t-butanol + MEA + MDEA |

Domaine de fonctionnement recommandé pour UNIQUAC étendu

###### Étendue de la base de données de paramètres

Le fichier de paramètres JSON livré `ExtendedUNIQUAC_Parameters.json` contient :

- **31 espèces avec valeurs complètes de $r,q$ :** le jeu de base de 12 ions de Thomsen 1997 (H$_2$O, H$^{+}$, Na$^{+}$, K$^{+}$, NH$_4^{+}$, Cl$^{-}$, SO$_4^{2-}$, HSO$_4^{-}$, NO$_3^{-}$, OH$^{-}$, CO$_3^{2-}$, HCO$_3^{-}$, S$_2$O$_8^{2-}$) ; l’extension aux alcalino-terreux Ca$^{2+}$, Ba$^{2+}$, Sr$^{2+}$, Mg$^{2+}$ (García 2005, 2006) ; Cs$^{+}$ (Pereda 2000) ; les sept alcools méthanol, éthanol, 1-/2-propanol, 1-/2-/i-/t-butanol (Thomsen 2004B ) ; CO$_2$(aq) et H$_2$NCOO$^{-}$ (Faramarzi 2009 ) ; et les cinq espèces d’alcanolamines MEA, MEAH$^{+}$, MEA-carbamate, MDEA, MDEAH$^{+}$.

- **$\sim$<!-- -->120 paramètres d’interaction binaire** ($u_{ij}^{0},
          u_{ij}^{T}$) : termes cation–anion, cation–neutre, anion–neutre, ion–solvant et d’auto-interaction couvrant les combinaisons d’espèces effectivement ajustées dans les publications sources.

- **Paramètres de dépendance en pression** ($\alpha$, $\beta$ dans $\ln K_{sp}(P)/K_{sp}(P_{0}) = \alpha\,(P{-}P_{0}) +
          \beta\,(P{-}P_{0})^{2}$) pour BaSO$_4$, SrSO$_4$, CaSO$_4$, CaSO$_4{\cdot}2$H$_2$O, NaCl et CaCO$_3$ d’après García 2006 Tableau 5.

- **Données thermodynamiques à l’état standard** ($\Delta G_{f}^{\circ}$, $\Delta H_{f}^{\circ}$, $C_{p}^{\circ}(T)$) pour chaque espèce, cohérentes avec les tables NBS originales de Wagman .

###### Domaines d’application

- **Prévision de l’entartrage géothermique :** indices de saturation de CaSO$_4$, BaSO$_4$, SrSO$_4$, CaCO$_3$, MgCO$_3$ dans les eaux produites à $T,P$ du champ (García 2005, 2006).

- **Cristallisation industrielle :** cristallisation fractionnée de Na$_2$SO$_4{\cdot}10$H$_2$O, K$_2$SO$_4$, NaHCO$_3$ et d’autres hydrates de Thomsen 1997 avec un équilibre solide–liquide–vapeur rigoureux.

- **Procédés de sels en solvants mixtes :** systèmes méthanol-, éthanol- et butanol-eau-sel pour la cristallisation par déplacement de solvant (Iliuta 2000 , Thomsen 2004B ).

- **Captage de CO$_2$ en postcombustion :** modélisation d’absorbeur/régénérateur aqueux de MEA et de MDEA avec spéciation explicite du MEA-carbamate (Faramarzi 2009 ).

- **Traitement des gaz acides dans des amines mixtes :** mélanges MEA–MDEA pour l’élimination sélective de H$_2$S/CO$_2$.

###### Validation croisée par rapport aux sources primaires

Le jeu de paramètres livré a été vérifié ligne par ligne par rapport aux publications originales : les valeurs de $r,q$ du jeu de base de 12 ions correspondent mot pour mot au Tableau 1 de la thèse de Thomsen 1997 (par ex. $r_{\mathrm{Na^{+}}} = 1.4034$, $q_{\mathrm{Cl^{-}}} = 10.197$) ; les valeurs de $u_{ij}^{0}$ reproduisent les Tableaux 2 et 3 de la thèse avec toutes les décimales indiquées (par ex. $u^{0}(\mathrm{H_2O,Na^{+}}) = 733.286$, $u^{0}(\mathrm{Na^{+},Cl^{-}}) = 1443.23$) ; les extensions aux alcools et aux alcanolamines correspondent à Thomsen 2004B et à Faramarzi 2009 aux arrondis près.

###### Réserve sur la convention : métaux de transition {#réserve-sur-la-convention-métaux-de-transition}

Pour les cations Fe$^{2+/3+}$, Cu$^{2+}$, Zn$^{2+}$, Ni$^{2+}$, Co$^{2+}$, Mn$^{2+}$, Cd$^{2+}$, Pb$^{2+}$, Ag$^{+}$, Al$^{3+}$, Cr$^{3+}$ et les cations de métaux lourds similaires, le JSON ne contient **pas** de paramètres selon la convention de Thomsen (les seuls ajustements publiés d’UNIQUAC étendu pour ces espèces sont dans Hashemi 2017 , qui utilise une convention H$^{+}$ non standard, incompatible avec le reste du jeu de paramètres). À l’exécution, les valeurs $u_{ij}$ manquantes valent zéro par défaut, de sorte que les métaux de transition contribuent seulement par le terme à longue portée de Pitzer–Debye–Hückel et par le repli combinatoire $r{=}q{=}1$. Utilisez plutôt le modèle eNRTL pour ces ions, pour lesquels les valeurs de $\tau$ dérivées de Pitzer sont disponibles.

#### Eaux acides (modèle d’Edwards) {#sec:sourwater}

##### Aperçu

Le modèle d’eaux acides repose sur le cadre d’équilibre liquide–vapeur fondé sur la fugacité d’Edwards, Maurer, Newman et Prausnitz . Il vise les systèmes aqueux contenant $\ce{H2S}$, $\ce{NH3}$, $\ce{CO2}$ et $\ce{HCN}$ dissous dans l’eau. Les coefficients d’activité des espèces moléculaires dissoutes sont calculés par une expression simplifiée de Margules–Pitzer. Le paquet trouve les cinq composés par leur nom (`Water`, `Hydrogen sulfide`, `Ammonia`, `Carbon dioxide`, `Hydrogen cyanide`) ; un courant peut contenir n’importe quel sous-ensemble de ceux-ci, dans n’importe quel ordre, avec d’autres composés.

##### Équilibre liquide–vapeur

La relation d’équilibre liquide–vapeur de chaque espèce moléculaire volatile est


<a id="eq:sw_vle"></a>

\[
p_{i} = H_{i}(T)\,c_{i}\,\gamma_{i}\tag{9}
\]


où $H_{i}(T)$ est la constante de Henry (Pa$\cdot$m$^{3}$/mol), $c_{i}$ (mol/m$^{3}$) la concentration de la forme moléculaire (non dissociée) de l’espèce, et $\gamma_{i}$ le coefficient d’activité. La concentration totale est tirée des fractions molaires du liquide par $55\,500\,x_{i}/x_{w}$ mol/m$^{3}$ (solution diluée), et la forme moléculaire est la fraction $\alpha_{0}$ de celle-ci donnée par le modèle de spéciation ci-dessous. L’eau suit sa pression de vapeur.

##### Coefficients d’activité

Selon Edwards et al. , le coefficient d’activité de chaque espèce moléculaire dissoute dépend de la force ionique par une expression de Pitzer simplifiée :


<a id="eq:beta_I"></a>

\[
\ln\gamma_{i} = \beta_{i}\,I\tag{10}
\]


où $I$ (mol/kg) est la force ionique et $\beta_{i}$ est un paramètre empirique d’interaction molécule–ion. Les valeurs de Edwards et al.  figurent dans le Tableau [1](#tab:beta).



<a id="tab:beta"></a>



| Espèce       | $\beta_{i}$ |
|:-------------|:-------------:|
| $\ce{H2S}$ |  $-0.324$   |
| $\ce{NH3}$ |  $-0.190$   |
| $\ce{CO2}$ |  $-0.292$   |
| $\ce{HCN}$ |  $-0.160$   |

Tableau 1: Paramètres d’interaction molécule–ion $\beta_{i}$ (kg/mol)



##### Force ionique

La force ionique dans la phase liquide est


<a id="eq:ionic_strength"></a>

\[
I = \tfrac{1}{2}\sum_{i} c_{i}\,z_{i}^{2}\tag{11}
\]


où la somme porte sur toutes les espèces ioniques. Pour le système d’eaux acides ($\ce{HS-}$, $\ce{S^{2-}}$, $\ce{NH4+}$, $\ce{HCO3-}$, $\ce{CO3^{2-}}$, $\ce{CN-}$, $\ce{H+}$, $\ce{OH-}$) :


\[
I = \tfrac{1}{2}\!\left(
      c_{\ce{HS-}}
    + 4\,c_{\ce{S^{2-}}}
    + c_{\ce{NH4+}}
    + c_{\ce{HCO3-}}
    + 4\,c_{\ce{CO3^{2-}}}
    + c_{\ce{CN-}}
    + c_{\ce{H+}}
    + c_{\ce{OH-}}
  \right)
\]


##### Modèle de spéciation

Les concentrations ioniques sont calculées à partir des concentrations totales de gaz dissous et du pH de la solution par les fractions de dissociation. Avec $h = 10^{-\mathrm{pH}}$ mol/L :

###### Système $\ce{H2S}$ : {#système-ceh2s}



\[
\alpha_{0}^{\ce{H2S}} = \frac{1}{D_{\ce{H2S}}},
  \quad
  \alpha_{1}^{\ce{H2S}} = \frac{K_{a1}/h}{D_{\ce{H2S}}},
  \quad
  \alpha_{2}^{\ce{H2S}} = \frac{K_{a1}\,K_{a2}/h^{2}}{D_{\ce{H2S}}}
\]


avec $D_{\ce{H2S}} = 1 + K_{a1}/h + K_{a1}\,K_{a2}/h^{2}$. Des expressions analogues s’appliquent aux systèmes $\ce{CO2}$ et $\ce{HCN}$.

###### Système $\ce{NH3}$ : {#système-cenh3}



\[
\alpha_{\ce{NH3}} = \frac{1}{1 + h/K_{a}^{\ce{NH4+}}},
  \qquad
  \alpha_{\ce{NH4+}} = \frac{h/K_{a}^{\ce{NH4+}}}{1 + h/K_{a}^{\ce{NH4+}}}
\]


##### Dépendance en température des constantes d’équilibre

Toutes les constantes d’équilibre sont corrigées en fonction de la température par l’équation de van’t Hoff :


\[
K(T) = K_{25}\exp\!\left[
    -\frac{\Delta H_{\mathrm{rxn}}}{R}
    \left(\frac{1}{T} - \frac{1}{298.15}\right)
  \right]
\]


Le Tableau [2](#tab:sw_keq) énumère les constantes de référence, tirées de Edwards et al. , et les enthalpies de réaction avec leurs sources.



<a id="tab:sw_keq"></a>



| Réaction | $K_{25}$ | $\Delta H_{\mathrm{rxn}}$ (J/mol) | Source de $\Delta H_{\mathrm{rxn}}$ |
|:---|:---|:---|:---|
| $\ce{H2S <=> H+ + HS-}$ | $1.02\times10^{-7}$ | $+22{,}100$ |  |
| $\ce{HS- <=> H+ + S^{2-}}$ | $1.30\times10^{-14}$ | $+50{,}600$ |  |
| $\ce{NH3 + H2O <=> NH4+ + OH-}$ | $1.80\times10^{-5}$ | $+3{,}860$ |  |
| $\ce{CO2 + H2O <=> H+ + HCO3-}$ | $4.30\times10^{-7}$ | $+9{,}150$ |  |
| $\ce{HCO3- <=> H+ + CO3^{2-}}$ | $4.70\times10^{-11}$ | $+14{,}900$ |  |
| $\ce{HCN <=> H+ + CN-}$ | $6.20\times10^{-10}$ | $+43{,}500$ |  |
| $\ce{H2O <=> H+ + OH-}$ | $1.01\times10^{-14}$ | $+55{,}800$ |  |

Tableau 2: Constantes d’équilibre et enthalpies de réaction à 25 °C



L’enthalpie de $\ce{NH3}$ est $\Delta H(K_{w}) - \Delta H(\ce{NH4+ <=> NH3 + H+})
= 55.81 - 51.95$ kJ/mol : $K_{b}$ augmente d’un facteur d’environ 1.2 entre 25 et 100 °C.

Les constantes de Henry suivent $H_{i}(T) = H_{i,25}\exp\!\left[-C_{H,i}\left(1/T - 1/298.15\right)\right]$, avec les valeurs du Tableau [3](#tab:sw_henry). $H_{25}$ de $\ce{H2S}$ et de $\ce{CO2}$ provient de leurs solubilités à 25 °C et 1 atm (0.10 et 0.034 mol/L).



<a id="tab:sw_henry"></a>



| Espèce | $H_{25}$ (Pa$\cdot$m$^{3}$/mol) | $C_{H}$ (K) | Source |
|:---|:---|:---|:---|
| $\ce{H2S}$ | $1013$ | 2100 | solubilité ; $C_{H}$ |
| $\ce{NH3}$ | $1.76$ | 4100 |  ; $C_{H}$ |
| $\ce{CO2}$ | $2980$ | 2400 | solubilité ; $C_{H}$ |
| $\ce{HCN}$ | $8.4$ | 5000 |  ; $C_{H}$ |

Tableau 3: Constantes de Henry à 25 °C pour le modèle d’eaux acides



##### Calculs de flash

Les valeurs de $K$ dépendent de la composition du liquide par la spéciation, de sorte que les routines de flash du paquet tiennent compte de cette dépendance :

- **Flash PT :** substitution successive sur les valeurs de $K$ avec l’équation de Rachford–Rice. Les tests monophasiques utilisent le liquide avec lequel chaque phase serait en équilibre : l’alimentation elle-même au point de bulle, le liquide naissant $z/K$ au point de rosée.

- **Points de bulle et de rosée :** racines de $\sum_{i} z_{i}K_{i}(\boldsymbol{z}) = 1$ et $\sum_{i} z_{i}/K_{i}(\boldsymbol{x}_{\mathrm{dew}}) = 1$, où le liquide naissant $\boldsymbol{x}_{\mathrm{dew}}$ est trouvé par substitution successive. Les deux sommes sont monotones en $T$ et en $\ln P$ ; chaque racine est encadrée à partir de l’estimation initiale et trouvée par dichotomie.

- **Flashs PV et TV :** pour une fraction de vapeur comprise entre 0 et 1, la température (ou la pression) est recherchée par dichotomie entre les points de bulle et de rosée sur la fraction de vapeur des flashs PT.

Pour une alimentation de régénérateur contenant 0.6 mol/kg de $\ce{NH3}$ et 0.45 mol/kg de $\ce{H2S}$, la pression de bulle à 40 °C est de 0.22 bar et la température de bulle à 1 atm est de 72 °C.

#### Convention de fugacité en phase vapeur {#sec:vapor_fugacity_mode}

Chaque paquet de propriétés d’électrolytes hérite du paramètre `VaporPhaseFugacityCalculationMode` de la classe de base `PropertyPackage` du cœur de DWSIM. Deux modes sont disponibles :

| Mode | $\varphi_{i}^{V}(T,P,\boldsymbol{y})$ | Plage de pression recommandée |
|:---|:---|:---|
| `Ideal` (par défaut) | $1$ pour les non-ions, $10^{10}$ pour les ions/sels | $\lesssim 10$ bar |
| `PengRobinson` | évalué par l’équation d’état `ThermoPlugs.PR` | jusqu’à $\sim$<!-- -->200 bar |

Choix du coefficient de fugacité en phase vapeur

##### Comportement du mode selon le paquet

| Paquet de propriétés | Comportement de la fugacité de la vapeur |
|:---|:---|
| NRTL électrolytes | Bascule entre Ideal et PR par la fonction auxiliaire |
| UNIQUAC étendu | Bascule entre Ideal et PR par la fonction auxiliaire |
| Eaux acides (Edwards) | Bascule entre Ideal et PR par la fonction auxiliaire |
| H$_2$O–HCl (Pitzer) | Bascule entre Ideal et PR par la fonction auxiliaire |
|  | \+ correction de Poynting sur $p_{\mathrm{HCl}}$ quel que soit le mode |
| Glycol (TEG/MEG/DEG) | Hérite de la répartition de base `ActivityCoefficientPropertyPackage` (PR par défaut) |
| Captage du CO$_2$ | Équation d’état de Peng–Robinson (toujours en gaz réel) |
| Stockage du CO$_2$ | Équation d’état de Peng–Robinson avec $k_{ij}(\ce{CO2}\text{--}\ce{H2O}) = 0.193$ (toujours en gaz réel) |

Comment chaque paquet de propriétés d’électrolytes respecte le mode de fugacité de la vapeur

###### Quand changer de mode

Le mode `Ideal` par défaut convient à la grande majorité des applications aux électrolytes, où la phase vapeur contient de la vapeur d’eau et des traces de gaz acides dissous ($\ce{CO2}$, $\ce{H2S}$, $\ce{HCl}$, $\ce{NH3}$) à une pression totale proche de la pression atmosphérique. Il est recommandé de passer à `PengRobinson` lorsque :

- La pression totale dépasse $\sim$<!-- -->30 bar (traitement de gaz acides, chimie en tête de puits géothermique, injection en eau profonde).

- La vapeur contient une fraction molaire importante de CO$_2$, de N$_2$, de méthane ou d’autres gaz dont l’écart à l’idéalité n’est pas négligeable.

- La validation croisée avec des mesures de procédé à haute pression montre que l’hypothèse du gaz parfait sous-estime la répartition en phase gazeuse des gaz acides de plus de $\sim$<!-- -->5 %.

Le paramètre est exposé dans l’onglet standard des paramètres du paquet de propriétés (l’éditeur multiplateforme utilise `EditPP.PopulateCrossPlatformEditor`) ; il est enregistré dans le XML du schéma de procédé par le point d’accroche hérité `SaveData`, sous l’élément `<VaporPhaseFugacityCalculationMode>`.

###### Remarque d’implémentation

La fonction auxiliaire partagée `DWSIM.Extensions.PropertyPackages.Electrolytes.PropertyPackages.VaporFugacityHelper.Calculate` encapsule la répartition : lorsque le mode est `Ideal`, elle renvoie $\varphi = 1$ ; lorsque le mode est `PengRobinson`, elle instancie `DWSIM.Thermodynamics.PropertyPackages.ThermoPlugs.PR` et appelle sa routine `CalcLnFug` avec les tableaux $T_{c}$, $P_{c}$, $\omega$ et $k_{ij}$ du paquet de propriétés. Les ions et les sels reçoivent toujours une valeur sentinelle $10^{10}$ quel que soit le mode, ce qui suffit à les exclure de la phase vapeur dans tout algorithme de flash standard.

#### Enthalpie d’excès et capacité calorifique {#sec:gE_deriv}

Les trois modèles de coefficients d’activité (eNRTL, UNIQUAC étendu et le modèle d’Edwards) implémentent une interface commune et fournissent des propriétés d’excès dérivées par différentiation numérique.

L’enthalpie d’excès molaire est obtenue à partir de l’équation de Gibbs–Helmholtz :


\[
H^{\mathrm{E}} = -RT^{2} \sum_{i} x_{i}\,\frac{\partial\ln\gamma_{i}}{\partial T}
  \approx -RT^{2} \sum_{i} x_{i}\,
    \frac{\gamma_{i}(T+\varepsilon) - \gamma_{i}(T)}{\varepsilon}
\]


et la capacité calorifique d’excès molaire par une seconde différentiation numérique :


\[
C_{p}^{\mathrm{E}} = \frac{\partial H^{\mathrm{E}}}{\partial T}
  \approx \frac{H^{\mathrm{E}}(T+\varepsilon) - H^{\mathrm{E}}(T)}{\varepsilon}
\]


avec $\varepsilon = 0.001$ K dans les deux cas.

#### Propriétés de transport de la phase aqueuse {#sec:transport}

Les ions dissous modifient les propriétés de transport du solvant aqueux. Les corrélations additives en ions suivantes sont appliquées comme facteurs de correction multiplicatifs à la viscosité et à la conductivité thermique du solvant sans ions : les règles de mélange sous-jacentes (`AUX_LIQVISCm` et `AUX_CONDTL`) évaluées sur les composés qui ne sont ni des ions ni des sels (l’eau et les solutés moléculaires), avec leurs fractions renormalisées. Un liquide sans ions conserve les valeurs des règles de mélange.

##### Viscosité : équation de Jones–Dole {#sec:jones_dole}

L’équation de Jones–Dole , avec l’extension de Kaminsky , relie la viscosité d’une solution d’électrolyte à la valeur du solvant pur $\eta_{0}$ :


<a id="eq:jones_dole"></a>

\[
\frac{\eta}{\eta_{0}}
  = 1
    + A\sqrt{I}
    + \sum_{i} B_{i}(T)\,c_{i}
    + D\,c^{2}\tag{12}
\]


où $I$ (mol/L) est la force ionique, $c_{i}$ (mol/L) la concentration molaire de l’ion $i$, $c = \tfrac{1}{2}\sum_{i} c_{i}$ la concentration en électrolyte (la concentration en sel d’un électrolyte 1:1), $A$ le coefficient électrostatique de Falkenhagen, $B_{i}$ le *coefficient B* de Jones–Dole spécifique à l’ion, et $D$ le coefficient quadratique empirique de Kaminsky. Pour 1 mol/kg de NaCl à 25 °C, le paquet donne 0.979 mPa$\cdot$s, face à 0.974 mPa$\cdot$s mesuré.

###### Coefficient de Falkenhagen

Une expression approchée dépendant de la température est utilisée : $A \approx 0.005\sqrt{298.15/T}$. Pour des électrolytes 1:1 typiques à 25 °C, le terme $A\sqrt{I}$ contribue pour moins de 0.5% et n’est significatif qu’à de très faibles concentrations .

###### Coefficient de Kaminsky

Une moyenne globale $D = 0.007$ L$^{2}$/mol$^{2}$ est utilisée pour tous les électrolytes. Ce terme quadratique devient pertinent au-delà de $\sim\!1$ mol/L d’électrolyte.

###### Coefficients B

Le coefficient $B$ de Jones–Dole est spécifique à l’ion et indique si l’ion est un *structurant* ($B > 0$, augmente la viscosité) ou un *déstructurant* ($B < 0$, diminue la viscosité) vis-à-vis du réseau de liaisons hydrogène de l’eau. $B$ présente une légère dépendance linéaire en température  :


\[
B_{i}(T) = B_{i}^{25} + \frac{dB_{i}}{dT}\,(T - 298.15)
\]


Des valeurs représentatives tirées de Marcus  et de Jenkins & Marcus  figurent dans le Tableau [4](#tab:jones_dole_B).



<a id="tab:jones_dole_B"></a>



| Cation           | $B^{25}$ | Anion             | $B^{25}$ |
|:-----------------|-----------:|:------------------|-----------:|
| $\ce{H+}$      |  $0.068$ | $\ce{Cl-}$      | $-0.007$ |
| $\ce{Li+}$     |  $0.150$ | $\ce{OH-}$      |  $0.112$ |
| $\ce{Na+}$     |  $0.086$ | $\ce{F-}$       |  $0.107$ |
| $\ce{K+}$      | $-0.007$ | $\ce{Br-}$      | $-0.032$ |
| $\ce{NH4+}$    | $-0.007$ | $\ce{I-}$       | $-0.068$ |
| $\ce{Ca^{2+}}$ |  $0.285$ | $\ce{HCO3-}$    |  $0.032$ |
| $\ce{Mg^{2+}}$ |  $0.385$ | $\ce{CO3^{2-}}$ |  $0.294$ |
| $\ce{Ba^{2+}}$ |  $0.220$ | $\ce{SO4^{2-}}$ |  $0.208$ |
| $\ce{Fe^{2+}}$ |  $0.428$ | $\ce{HS-}$      |  $0.030$ |
| $\ce{Al^{3+}}$ |  $0.744$ | $\ce{NO3-}$     | $-0.046$ |
| $\ce{Fe^{3+}}$ |  $0.690$ | $\ce{CN-}$      |  $0.030$ |

Tableau 4: Coefficients $B$ de Jones–Dole à 25 °C (L/mol)



###### Implémentation

Pour les paquets de propriétés eNRTL et UNIQUAC étendu, qui portent des espèces ioniques explicites sur le courant de matière, le facteur de correction est calculé directement à partir de la composition de la phase. Pour le paquet d’eaux acides, qui intègre la spéciation dans des valeurs de $K$ modifiées, les concentrations ioniques sont d’abord obtenues à partir de son modèle de spéciation (Section [Eaux acides (modèle d’Edwards)](#sec:sourwater)) puis injectées dans l’Éq. [12](#eq:jones_dole).

La correction est limitée à l’intervalle $[0.5,\;5.0]$ afin de se protéger de l’extrapolation au-delà de la plage de concentration valide de la corrélation.

##### Conductivité thermique : équation de Riedel {#sec:riedel}

L’équation de Riedel  fournit une correction analogue, additive en ions, pour la conductivité thermique des solutions aqueuses d’électrolytes :


<a id="eq:riedel"></a>

\[
\frac{\lambda}{\lambda_{0}}
  = 1 - \sum_{i} \alpha_{i}\,c_{i}\tag{13}
\]


où $\lambda_{0}$ est la conductivité thermique du solvant sans ions et $\alpha_{i}$ (L/mol) est le coefficient de décrément de conductivité thermique spécifique à l’ion. Pour 1 mol/kg de NaCl à 25 °C, le paquet donne 0.604 W/(m$\cdot$K).

La plupart des ions *diminuent* la conductivité thermique ($\alpha > 0$) en perturbant le réseau de liaisons hydrogène qui fait de l’eau un conducteur thermique anormalement efficace. Les exceptions notables sont $\ce{H+}$ et $\ce{OH-}$ ($\alpha < 0$), qui *augmentent* $\lambda$ par le mécanisme de saut de protons de Grotthuss .

Des valeurs représentatives de $\alpha$ compilées d’après Horvath  figurent dans le Tableau [5](#tab:riedel_alpha).



<a id="tab:riedel_alpha"></a>



| Cation           | $\alpha$ | Anion             | $\alpha$ |
|:-----------------|-----------:|:------------------|-----------:|
| $\ce{H+}$      | $-0.030$ | $\ce{Cl-}$      | $0.0053$ |
| $\ce{Li+}$     |  $0.023$ | $\ce{OH-}$      | $-0.016$ |
| $\ce{Na+}$     | $0.0044$ | $\ce{F-}$       | $-0.002$ |
| $\ce{K+}$      | $-0.010$ | $\ce{Br-}$      |  $0.019$ |
| $\ce{NH4+}$    | $-0.007$ | $\ce{I-}$       |  $0.035$ |
| $\ce{Ca^{2+}}$ | $0.0045$ | $\ce{HCO3-}$    |  $0.010$ |
| $\ce{Mg^{2+}}$ |  $0.003$ | $\ce{CO3^{2-}}$ |  $0.005$ |
| $\ce{Ba^{2+}}$ |  $0.013$ | $\ce{SO4^{2-}}$ | $-0.003$ |
| $\ce{Fe^{2+}}$ |  $0.009$ | $\ce{HS-}$      |  $0.008$ |
| $\ce{Al^{3+}}$ |  $0.012$ | $\ce{NO3-}$     |  $0.011$ |

Tableau 5: Coefficients $\alpha$ de Riedel à 25 °C (L/mol)



L’implémentation suit la même stratégie à deux voies que la correction de viscosité. Le résultat est limité à $[0.5,\;1.5]$ (une plage plus étroite que pour la viscosité, ce qui reflète l’amplitude généralement plus faible de l’effet sur la conductivité thermique).

#### pH et force ionique de la phase aqueuse {#sec:ph_ionic}

Tous les paquets de propriétés d’électrolytes calculent et enregistrent les propriétés suivantes de la phase aqueuse sur le courant de matière après chaque calcul de flash :

##### pH

Pour les paquets eNRTL et UNIQUAC étendu, le pH est obtenu à partir du résultat de spéciation du solveur d’équilibre, qui tient compte de toutes les réactions de dissociation et d’association et des corrections des coefficients d’activité :


\[
\mathrm{pH} = -\log_{10}[\ce{H+}]
\]


L’ion hydrogène est le composé `Hydron` ($\ce{H+}$) ou `Hydronium` ($\ce{H3O+}$).

Pour le paquet d’eaux acides, le pH est calculé par le `PHSolver` du modèle d’Edwards, qui résout le bilan de charge couplé du système $\ce{H2S}$–$\ce{NH3}$–$\ce{CO2}$–$\ce{HCN}$–$\ce{H2O}$ (Section [Eaux acides (modèle d’Edwards)](#sec:sourwater)).

Pour le paquet de captage du CO$_2$ avec une amine, le pH provient de la spéciation du modèle d’amine (Section [Captage du carbone (eNRTL)](#sec:ccus_capture)) ; pour le paquet de stockage du CO$_2$, de sa spéciation des carbonates (Section [Stockage du CO$_2$ (Duan–Sun)](#sec:ccus_storage)).

Lorsqu’aucune résolution d’équilibre n’a été effectuée (par ex. pendant l’initialisation), un pH approché de repli est estimé à partir de la composition à l’aide du calculateur auxiliaire d’électrolytes.

##### Coefficient osmotique et point de congélation

Le coefficient osmotique et le point de congélation proviennent de l’activité de l’eau du modèle propre au paquet, $a_{w} = x_{w}\gamma_{w}$, avec $\gamma_{w}$ obtenu à partir du coefficient de fugacité du liquide pour l’eau. L’abaissement du point de congélation est


\[
\Delta T_{f} = -\frac{R\,T_{f}^{2}}{\Delta H_{\mathrm{fus}}}\,\ln a_{w},
  \qquad T_{f}' = T_{f} - \Delta T_{f}
\]


Pour 1 mol/kg de NaCl, le paquet NRTL électrolytes donne un coefficient osmotique de 0.933 (0.936 dans Robinson et Stokes ) et un point de congélation de $-3.48$ °C.

##### Force ionique

La force ionique de la phase aqueuse est calculée par


\[
I = \tfrac{1}{2}\sum_{i} c_{i}\,z_{i}^{2}
\]


Pour les paquets eNRTL et UNIQUAC étendu, la somme est prise sur toutes les espèces ioniques renvoyées par le solveur d’équilibre. Pour le paquet d’eaux acides, les concentrations ioniques proviennent de son modèle de spéciation, qui donne une force ionique cohérente avec le pH calculé.

#### H$_2$O–HCl (Pitzer) {#sec:hcl_pitzer}

##### Aperçu

Le paquet de propriétés H$_2$O–HCl implémente le modèle binaire d’interaction ionique de Pitzer avec l’ajustement des paramètres à haute température de Ruaya & Seward , validé expérimentalement jusqu’à 350 $^{\circ}$C et 3 mol/kg de HCl. HCl est traité comme un électrolyte fort 1–1 entièrement dissocié ($\ce{HCl(aq) -> H+ + Cl-}$) ; le modèle renvoie les coefficients d’activité ionique moyen et de chaque ion, l’activité de l’eau, le coefficient osmotique, le pH de la solution, la pression partielle de HCl, ainsi que la chaleur de dissolution intégrale et la capacité calorifique molaire apparente de HCl.

Le paquet fournit en outre :

- **Le suivi des phases d’hydrates cristallins** pour HCl$\cdot$H$_2$O, HCl$\cdot$<!-- -->2H$_2$O et HCl$\cdot$<!-- -->3H$_2$O à des températures négatives.

- **La correction de Poynting** pour la pression partielle de HCl à haute pression du système.

- **Les règles de mélange de Harvie–Møller–Weare 1984**  pour HCl dans des saumures d’électrolytes spectateurs (HCl + NaCl, KCl, Na$_2$SO$_4$).

##### Coefficient d’activité de Pitzer

Pour un électrolyte 1–1 de force ionique $I = m_{\mathrm{HCl}}$ sur l’échelle molale :


\[
\ln\gamma_{\pm} = f^{\gamma}(I,T) + m\,B^{\gamma}(I,T) + m^{2}\,C^{\gamma}(T)
\]


avec le noyau de Pitzer–Debye–Hückel


\[
f^{\gamma}(I,T) = -A_{\varphi}(T)\!\left[\frac{\sqrt{I}}{1+b\sqrt{I}}
                    + \frac{2}{b}\ln\!\left(1+b\sqrt{I}\right)\right]
\]


où $b = 1.2$ kg$^{1/2}$/mol$^{1/2}$ est la constante universelle de Pitzer et $A_{\varphi}(T)$ est la pente de Debye–Hückel (ajustement du Tableau B.1 de Pitzer 1991 reproduisant $A_{\varphi}(298.15) = 0.39150$).

Le deuxième coefficient du viriel suit la forme canonique de l’Éq. 32 de Pitzer  :


\[
B^{\gamma}(I,T) = 2\beta^{0}(T)
    + \frac{2\beta^{1}(T)}{\alpha_{1}^{2}I}
      \left[1 - \left(1 + \alpha_{1}\sqrt{I} - \tfrac{1}{2}\alpha_{1}^{2}I\right)e^{-\alpha_{1}\sqrt{I}}\right]
\]


avec $\alpha_{1} = 2.0$. Le troisième coefficient du viriel est $C^{\gamma}(T) = \tfrac{3}{2}C^{\varphi}(T)$.

###### Dépendance en température de Ruaya–Seward 1987

Les paramètres de Pitzer dépendant de la température $\beta^{0}(T)$ et $\beta^{1}(T)$ suivent l’Éq. 20 de Ruaya & Seward (paramètres ancrés à $T_{\mathrm{ref}} =
298.15$ K) :


\[
P(T) = q_{1} + q_{2}\left(\frac{1}{T} - \frac{1}{T_{\mathrm{ref}}}\right)
       + q_{3}\ln\!\left(\frac{T}{T_{\mathrm{ref}}}\right)
       + q_{4}\,(T - T_{\mathrm{ref}})
       + q_{5}\,(T^{2} - T_{\mathrm{ref}}^{2})
\]


avec les coefficients $q$ du Tableau 2 de Ruaya & Seward (reproduit dans le Tableau [6](#tab:hcl_pitzer_params)). $C^{\varphi}$ est volontairement fixé à zéro dans cet ajustement ; pour les systèmes exigeant une précision du troisième coefficient du viriel à $m > 3$ et $T < 100~^{\circ}$C, la valeur $C^{\varphi}(298) = 8.0\times10^{-4}$ de Pitzer & Mayorga 1973  est la référence standard.



<a id="tab:hcl_pitzer_params"></a>



| Paramètre | $q_{1}$ | $q_{2}$ | $q_{3}$ | $q_{4}$ | $q_{5}$ |
|:---|---:|---:|---:|---:|---:|
| $\beta^{0}$ | 0.17416 | $-773.62$ | $-4.5174$ | $8.1556\!\times\!10^{-3}$ | $-2.8525\!\times\!10^{-6}$ |
| $\beta^{1}$ | 0.28799 | $-374.50$ | $-4.1319$ | $1.0855\!\times\!10^{-2}$ | $-9.2990\!\times\!10^{-7}$ |

Tableau 6: Coefficients des paramètres de Pitzer pour HCl de Ruaya & Seward (1987)



##### Règles de mélange HMW pour les saumures spectatrices

Lorsque le courant contient des électrolytes supplémentaires (NaCl, KCl, Na$_2$SO$_4$, …), le $\gamma_{\pm}$ binaire est corrigé par les termes de mélange de Harvie–Møller–Weare 1984  :


\[
\begin{align}
  \Delta\ln\gamma_{\mathrm{H^{+}}} &= \sum_{M} m_{M}\!\left[2\,\theta_{\mathrm{H,M}}
                                     + \sum_{X} m_{X}\,\psi_{\mathrm{H,M,X}}\right]  \\
                                  &\quad + \sum_{X<X'} m_{X}m_{X'}\,\psi_{X,X',\mathrm{H}} \\
  \Delta\ln\gamma_{\mathrm{Cl^{-}}} &= \sum_{X} m_{X}\!\left[2\,\theta_{\mathrm{Cl,X}}
                                      + \sum_{M} m_{M}\,\psi_{M,\mathrm{Cl},X}\right]  \\
                                  &\quad + \sum_{M<M'} m_{M}m_{M'}\,\psi_{M,M',\mathrm{Cl}} \\
  \Delta\ln\gamma_{\pm}(\mathrm{HCl}) &= \tfrac{1}{2}\!\left(\Delta\ln\gamma_{\mathrm{H^{+}}} + \Delta\ln\gamma_{\mathrm{Cl^{-}}}\right)
\end{align}
\]


L’implémentation de DWSIM est livrée avec des valeurs de $\theta$ et de $\psi$ sélectionnées dans la littérature primaire ; les paires absentes de la base de données prennent par défaut $\theta = \psi = 0$, et l’implémentation se rabat sans heurt sur la prédiction binaire de Pitzer avec un écrantage à la force ionique totale.



<a id="tab:hmw_db"></a>



| Type | Paire / Triplet | Valeur | Source |
|:---|:---|:---|---:|
| $\theta$ (cation–cation) | H$^{+}$ $|$ Na$^{+}$ | $+0.03416$ | Pierrot 1997  |
| $\theta$ (cation–cation) | H$^{+}$ $|$ K$^{+}$ | $+0.005$ | Pitzer 1991  |
| $\theta$ (anion–anion) | HSO$_4^{-}$ $|$ SO$_4^{2-}$ | $+0.07$ | Clegg 1994  |
| $\psi$ (c–c–a) | H$^{+}$ $|$ Na$^{+}$ $|$ Cl$^{-}$ | $+0.0002$ | Pierrot 1997 |
| $\psi$ (c–c–a) | H$^{+}$ $|$ K$^{+}$ $|$ Cl$^{-}$ | $-0.011$ | Pitzer 1991 |
| $\psi$ (c–a–a) | H$^{+}$ $|$ Cl$^{-}$ $|$ SO$_4^{2-}$ | $-0.006$ | Harvie 1984  |
| $\psi$ (c–a–a) | Na$^{+}$ $|$ Cl$^{-}$ $|$ SO$_4^{2-}$ | $-0.009$ | Møller 1988  |

Tableau 7: Paramètres de mélange HMW dans le paquet de propriétés H$_2$O–HCl



##### Équilibre de phases des hydrates cristallins

Trois hydrates HCl$\cdot n$H$_2$O sont suivis lorsque les commutateurs correspondants sont activés dans l’éditeur du paquet de propriétés (par défaut : *désactivé*, puisque la plupart des courants industriels fonctionnent au-dessus de 0 $^{\circ}$C) :

| Hydrate | Péritectique ($^{\circ}$C) | $m_{\mathrm{sat}}$ au péritectique (mol/kg) | Stable en dessous de |
|:---|---:|---:|---:|
| HCl$\cdot$H$_2$O | $-15.4$ | $\sim$<!-- -->18.0 | 258 K |
| HCl$\cdot$<!-- -->2H$_2$O | $-17.7$ | $\sim$<!-- -->19.2 | 255 K |
| HCl$\cdot$<!-- -->3H$_2$O | $-24.4$ | $\sim$<!-- -->19.5 | 249 K |

Hydrates HCl$\cdot n$H$_2$O (Linke & Seidell 1965 )

Le produit de solubilité est calé sur le diagramme de phases expérimental au péritectique et extrapolé par van’t Hoff avec les valeurs de $\Delta H_{\mathrm{diss}}$ de la littérature :


\[
\ln K_{sp}(T) = \ln K_{sp}(T_{\mathrm{anchor}})
    - \frac{\Delta H_{\mathrm{diss}}}{R}\!\left(\frac{1}{T} - \frac{1}{T_{\mathrm{anchor}}}\right)
\]


avec $K_{sp} = (\gamma_{\pm}m)^{2}\,a_{w}^{n}$. Le flash du paquet est un flash liquide–vapeur : les hydrates n’y forment pas de phase solide, et leur saturation est indiquée par le rapport de saturation $(\gamma_{\pm}m)^{2}a_{w}^{n}/K_{sp}(T)$. Au-dessus du péritectique, $K_{sp} \to \infty$ et l’hydrate n’est jamais saturé.

##### Pression partielle de HCl

La pression partielle de HCl au-dessus de la solution est $p_{\mathrm{HCl}} = K_{H}(T)\,m^{2}\gamma_{\pm}^{2}$, où $K_{H}$ est l’inverse de la constante d’équilibre de $\ce{HCl(g) <=> H+(aq) + Cl-(aq)}$ sur l’échelle molale. Elle est intégrée à partir de 298.15 K avec une capacité calorifique de réaction constante :


\[
\ln\frac{1}{K_{H}} = \frac{\Delta_{r}G^{\circ}}{RT_{0}}
    + \frac{\Delta_{r}H^{\circ}}{R}\left(\frac{1}{T} - \frac{1}{T_{0}}\right)
    - \frac{\Delta_{r}C_{p}^{\circ}}{R}\left(\ln\frac{T}{T_{0}} + \frac{T_{0}}{T} - 1\right)
\]


avec $\Delta_{r}G^{\circ} = -35.929$ kJ/mol, $\Delta_{r}H^{\circ} =
-74.852$ kJ/mol et $\Delta_{r}C_{p}^{\circ} = -165.52$ J/(mol$\cdot$K) tirés des tables du NBS  ($K_{H}$ en bar$\cdot$kg$^{2}$/mol$^{2}$, multiplié par $10^{5}$ pour obtenir des Pa). $K_{H}(298.15~\mathrm{K}) =
0.0508$ Pa$\cdot$kg$^{2}$/mol$^{2}$. La capacité calorifique est prise constante, ce qui n’est pas vérifié au-delà d’environ 110 °C.

##### Correction de Poynting

À des pressions du système supérieures à la saturation de l’eau, la pression partielle de HCl comprend un terme de Poynting :


\[
p_{\mathrm{HCl}}(T,P) = K_{H}(T)\,m^{2}\,\gamma_{\pm}^{2}
    \cdot \exp\!\left[\frac{\bar{V}_{\mathrm{HCl}}(P-P_{\mathrm{sat}})}{RT}\right]
\]


avec le volume molaire partiel $\bar{V}_{\mathrm{HCl}} = 17.8\times10^{-6}$ m$^{3}$/mol (Söhnel & Novotný 1985 ). La correction est négligeable à 1 atm ($<0.01\,\%$), atteint $\sim$<!-- -->7 % à 100 bar et $\sim$<!-- -->2$\times$ à 1000 bar.

##### Masse volumique du liquide

Dans la masse volumique du liquide, HCl prend son volume molaire apparent dans l’eau, tandis que le reste du liquide conserve le volume du modèle d’électrolytes :


\[
\phi_{V} = 17.8164 + 0.021512\,\Delta T - 4.9124\times10^{-4}\,\Delta T^{2}
    + \left(0.8850 + 0.005858\,\Delta T\right)\sqrt{m} - 0.00842\,m
\]


en cm$^{3}$/mol, avec $\Delta T = T - 298.15$ K. La corrélation est un ajustement par moindres carrés aux masses volumiques du Tableau 2-57 de Perry  (1 à 30 % en masse, 0 à 100 °C, 112 points, à 0.28 % près).

##### Enthalpie du liquide

HCl dissous prend son enthalpie molaire apparente sur la référence de gaz parfait de la vapeur, de sorte que la chaleur d’absorption ressort du bilan d’enthalpie :


\[
H_{\mathrm{HCl}}^{\mathrm{app}}(m,T) = \Delta_{\mathrm{sol}}H^{\infty}
    + \phi_{L}(m) + \phi_{C_p}(m)\,(T - 298.15~\mathrm{K})
\]


avec $\Delta_{\mathrm{sol}}H^{\infty} = \Delta_{f}H^{\circ}(\ce{Cl-},\mathrm{aq})
- \Delta_{f}H^{\circ}(\ce{HCl},\mathrm{g}) = -74.852$ kJ/mol et l’enthalpie molaire apparente relative $\phi_{L}$ tirée des tables du NBS  ($\Delta_{f}H$ de HCl dans $n$ $\ce{H2O}$, $n$ = 1 à 50 000) et la capacité calorifique molaire apparente $\phi_{C_p}$ tirée de Parker  à 25 °C, toutes deux interpolées en $\sqrt{m}$. L’eau et les autres composés conservent l’enthalpie du modèle d’électrolytes ; la capacité calorifique du liquide ajoute $n_{\mathrm{HCl}}\,\phi_{C_p}(m)$. Au-dessus de 55.5 mol/kg (un HCl par eau), le terme se raccorde linéairement à HCl liquide pur.



<a id="tab:hcl_enthalpy"></a>



| Cas | Modèle | Référence |
|:---|---:|---:|
| Chaleur de dissolution intégrale, 5.55 mol/kg, 25 °C (kJ/mol) | $-69.011$ | $-69.011$ (NBS) |
| Chaleur de dissolution intégrale, 15 mol/kg, 25 °C (kJ/mol) | $-59.48$ | $-59.46$ (Parker) |
| HCl(g) + eau jusqu’à 1 mol/kg à partir de 25 °C, sortie (°C) | 43.07 | 42.96 |
| HCl(g) + eau jusqu’à 3 mol/kg à partir de 25 °C, sortie (°C) | 79.12 | 79.65 |
| Dilution de 15 à 4 mol/kg à 25 °C, sortie (°C) | 36.46 | 36.40 |
| Liquide $C_{p}$, 5.55 mol/kg, 25 °C (kJ/(kg$\cdot$K)) | 3.163 | 3.153 |

Tableau 8: H$_2$O–HCl (Pitzer) : chaleur de dissolution et mélange adiabatique à 1 atm



Les températures de référence des mélangeurs sont des calculs manuels à partir des tables du NBS et de Parker.

##### Calculs de flash

Les pressions partielles de l’eau et de HCl dépendent uniquement de la molalité en HCl du liquide, de sorte que les valeurs de $K$ varient fortement avec la composition du liquide ($K_{\mathrm{HCl}}$ passe de 0.57 à 0.98 entre $x_{\mathrm{HCl}} = 0.100$ et 0.111 à l’azéotrope). Le paquet possède donc son propre flash :

- **Flash PT :** l’inconnue est la fraction de HCl $s$ de l’eau plus HCl dans le liquide. Elle fixe la molalité, donc les fractions de vapeur $y_{w}(s)$ et $y_{\mathrm{HCl}}(s)$ ; les bilans de l’eau et de HCl donnent la fraction de vapeur sous forme analytique, et chaque autre composé se répartit selon sa propre valeur de $K$. Le résidu $\sum y - 1$ est encadré à partir de l’alimentation vers le côté éloigné de l’azéotrope où elle se trouve, et résolu par la méthode de Brent.

- **Points de bulle et de rosée :** racines des logarithmes de $\sum z_{i}K_{i}(\boldsymbol{z})$ et de la somme de rosée, en $T$ ou en $\ln P$ ; le liquide de rosée est celui dont la vapeur a le rapport HCl sur eau de l’alimentation.

- **Flashs PV, TV, PH et PS :** la spécification choisit la région (sous-refroidie, diphasique ou surchauffée) et la température ou la pression est résolue à l’intérieur de celle-ci.

- Les courants sans eau ou sans HCl utilisent le flash par défaut.

Le Tableau [9](#tab:hcl_txy) donne les points de bulle et de rosée à 1 atm. Les lignes de conjugaison des flashs PT tombent sur ces courbes à $5\times10^{-10}$ K près.



<a id="tab:hcl_txy"></a>



| % en masse de HCl | $T_{\mathrm{bubble}}$ modèle (°C) | $T_{\mathrm{dew}}$ modèle (°C) | $T_{\mathrm{bubble}}$ Perry (°C) |
|---:|---:|---:|---:|
| 6 | 101.87 | 106.62 | 101.65 |
| 10 | 103.69 | 107.31 | 103.12 |
| 14 | 105.91 | 107.64 | 104.98 |
| 18 | 107.67 | 107.75 | 107.50 |
| 20 | 107.51 | 107.74 | 108.19 |
| 22 | 105.72 | 107.71 | 108.10 |
| 26 | 94.13 | 107.54 | 103.34 |
| 30 | 71.73 | 107.28 | 90.33 |

Tableau 9: H$_2$O–HCl (Pitzer) : points de bulle et de rosée à 1 atm par rapport aux Tableaux 2-9 et 2-10 de Perry



Un absorbeur qui prend 10 mol/s de gaz HCl dans 1 kg/s d’eau à 25 °C et 1 atm bout à 103.95 °C avec une fraction de vapeur de 0.109, et son enthalpie de sortie est égale à celle des alimentations ; le refroidir de nouveau à 25 °C exige 646.07 kW (646.1 kW d’après les tables du NBS).

##### Domaine de validité et validation {#domaine-de-validité-et-validation}

| Propriété | Plage recommandée |
|:---|:---|
| Température | 273–623 K (0–350 $^{\circ}$C) pour le binaire HCl–H$_2$O |
|  | 273–373 K (0–100 $^{\circ}$C) lorsque $m > 3$ mol/kg |
| Molalité | 0–6 mol/kg (bien validé) |
|  | 6–16 mol/kg (validé à $\pm 5$ % par extrapolation ; avertissement émis au-dessus de 16) |
| Pression | 1–1000 bar avec correction de Poynting |
| Spectateurs | NaCl, KCl, Na$_2$SO$_4$ (HMW $\theta/\psi$ disponible) ; les autres ions se dégradent sans heurt |
| Hydrates | HCl$\cdot$H$_2$O, HCl$\cdot$<!-- -->2H$_2$O, HCl$\cdot$<!-- -->3H$_2$O à $T <$ leur péritectique respectif |

Domaine de fonctionnement recommandé pour H$_2$O–HCl (Pitzer)

###### Validation par rapport à Robinson & Stokes 1959 à 25 $^{\circ}$C {#validation-par-rapport-à-robinson-stokes-1959-à-25-circc}

| $m$ (mol/kg) | $\gamma_{\pm}$ (modèle) | $\gamma_{\pm}$ (R&S ) | Écart |
|---:|---:|---:|---:|
| 0.1 | 0.794 | 0.796 | $-0.3\,\%$ |
| 0.5 | 0.755 | 0.757 | $-0.3\,\%$ |
| 1.0 | 0.804 | 0.809 | $-0.6\,\%$ |
| 3.0 | 1.280 | 1.316 | $-2.7\,\%$ |
| 6.0 | 3.040 | 3.22 | $-5.6\,\%$ |
| 10.0 | 10.65 | 10.4 | $+2.4\,\%$ |

Coefficient d’activité ionique moyen de HCl, modèle et expérience

###### Validation par rapport aux tables de Perry

Le Tableau [10](#tab:hcl_perry) compare la pression partielle de HCl à 25 °C (Tableau 2-10 de Perry) et la masse volumique à 20 °C (Tableau 2-57) . À 1 atm, l’azéotrope à point d’ébullition maximal ressort à 18.9 % en masse de HCl et 107.75 °C, contre 20.22 % en masse et 108.58 °C mesurés.



<a id="tab:hcl_perry"></a>



| % en masse de HCl | $m$ (mol/kg) | $p_{\mathrm{HCl}}$ modèle (Pa) | $p_{\mathrm{HCl}}$ Perry (Pa) | $\rho$ modèle (kg/m$^{3}$) | $\rho$ Perry (kg/m$^{3}$) |
|---:|---:|---:|---:|---:|---:|
| 4 | 1.14 | 0.045 | 0.059 | 1017.5 | 1018.1 |
| 10 | 3.05 | 0.79 | 0.89 | 1047.4 | 1047.4 |
| 18 | 6.02 | 17.2 | 19.7 | 1087.6 | 1087.8 |
| 24 | 8.66 | 184 | 199 | 1118.0 | 1118.7 |
| 30 | 11.75 | 2472 | 2013 | 1148.6 | 1149.3 |

Tableau 10: H$_2$O–HCl (Pitzer) : pression partielle de HCl à 25 °C et masse volumique à 20 °C, modèle et Perry



###### Limites

- La pression partielle de HCl est inférieure d’environ 22 % aux valeurs tabulées à 6 % en masse et moins, et supérieure de 23 % à 30 % en masse.

- Au-dessus d’environ 22 % en masse, les points de bulle tombent sous les points mesurés (26 % en masse : 94.1 contre 103.3 °C à 1 atm ; Tableau [9](#tab:hcl_txy)).

- $\phi_{C_p}$ est maintenu à sa valeur à 25 °C ; les chaleurs de dissolution loin de 25 °C, et au-dessus d’environ 110 °C en particulier, sont des extrapolations.

- Au-dessus de 16 mol/kg, la molalité est plafonnée, et tout liquide plus concentré se comporte comme un acide à 36.8 % en masse.

- Un sel spectateur abaisse l’activité de l’eau uniquement par la force ionique. Avec du sel dans l’acide, la fraction de vapeur saute près du point où l’eau liquide s’évapore entièrement (20 % en masse de HCl avec 1 mol/kg de NaCl à 1 atm : de 0.234 à 0.969 en 0.006 K) ; une spécification située dans ce saut s’arrête avec une erreur.

- Une alimentation contenant un gaz permanent dissous n’a pas de point de bulle ; ses spécifications de point de bulle utilisent le flash par défaut.

###### Domaines d’application

- **Corrosion en tête de raffinerie :** pression partielle de HCl et pH des condensats dans les têtes de distillation du brut, où la condensation des chlorures au point de rosée provoque la corrosion des équipements.

- **Absorbeurs / régénérateurs de gaz HCl :** conception, fondée sur l’équilibre liquide–vapeur, de colonnes de récupération de HCl à partir de courants de gaz acides.

- **Stockage cryogénique de HCl :** équilibre de phases des hydrates pour l’analyse de sécurité des procédés à des températures négatives.

- **Concentration de l’acide chlorhydrique :** distillation azéotropique et concentration par variation de pression de HCl aqueux.

- **Acidification de saumures chlore-soude :** chimie d’électrolytes mixtes HCl + NaCl + Na$_2$SO$_4$ par les règles de mélange HMW.

#### Base de données de composés électrolytes (`electrolyte.xml`) {#sec:electrolyte_db}

Les paquets de propriétés d’électrolytes de DWSIM partagent une seule base de données XML de composés située à `Assets/Databases/electrolyte.xml`, qui contient 214 entrées classées par les quatre indicateurs booléens `<Ion>`, `<Salt>`, `<HydratedSalt>` et l’entier `<HydrationNumber>`. Chaque composé porte les données thermodynamiques standard ($\Delta G_{f}^{\circ}$, $\Delta H_{f}^{\circ}$, $C_{p}^{\circ}$, point de fusion $T_{f}$, enthalpie de fusion $\Delta H_{\mathrm{fus}}$, masse volumique du solide $\rho_{S}$) ainsi que la décomposition stœchiométrique en ions positifs et négatifs.

##### Catégories de composés

| Catégorie | Nombre | Exemples |
|:---|---:|:---|
| Cations | 38 | Na$^{+}$, K$^{+}$, NH$_4^{+}$, Ca$^{2+}$, Fe$^{3+}$, Al$^{3+}$, Cu$^{2+}$, Pb$^{2+}$ |
| Anions | 41 | Cl$^{-}$, SO$_4^{2-}$, HCO$_3^{-}$, PO$_4^{3-}$, F$^{-}$, CN$^{-}$, MnO$_4^{-}$ |
| Sels anhydres | 87 | NaCl, K$_2$SO$_4$, FeCl$_3$, ZnSO$_4$, BaSO$_4$, CaCO$_3$, AgNO$_3$ |
| Sels hydratés | 45 | Na$_2$SO$_4{\cdot}10$H$_2$O, MgCl$_2{\cdot}6$H$_2$O, K$_2$CO$_3{\cdot}1.5$H$_2$O |
| Hydrates cristallins de HCl | 3 | HCl$\cdot$H$_2$O, HCl$\cdot$<!-- -->2H$_2$O, HCl$\cdot$<!-- -->3H$_2$O |

Catégories dans `electrolyte.xml`

###### Extensions récentes (cycle de version 2026)

La base de données a été enrichie d’environ $\sim$<!-- -->110 nouvelles espèces ioniques afin de permettre l’hydrométallurgie et une analyse plus large de la corrosion et de l’entartrage :

- **Cations :** Ca$^{2+}$, Ba$^{2+}$, Sr$^{2+}$, Fe$^{2+}$, Fe$^{3+}$, Cu$^{+}$, Cu$^{2+}$, Zn$^{2+}$, Mn$^{2+}$, Ni$^{2+}$, Co$^{2+}$, Cd$^{2+}$, Hg$^{2+}$, Pb$^{2+}$, Ag$^{+}$, Al$^{3+}$, Cr$^{3+}$, Rb$^{+}$.

- **Anions :** F$^{-}$, PO$_4^{3-}$, HPO$_4^{2-}$, H$_2$PO$_4^{-}$, CN$^{-}$, SCN$^{-}$, ClO$_3^{-}$, BrO$_3^{-}$, IO$_3^{-}$, NO$_2^{-}$, SO$_3^{2-}$, HSO$_3^{-}$, S$_2$O$_3^{2-}$, MnO$_4^{-}$, CrO$_4^{2-}$, Cr$_2$O$_7^{2-}$, CH$_3$COO$^{-}$ (acétate), HCOO$^{-}$ (formiate), C$_2$O$_4^{2-}$ (oxalate).

- **Sels :** $\sim$<!-- -->75 nouvelles combinaisons (chlorures, sulfates, nitrates, perchlorates, fluorures, phosphates, cyanures, acétates, chromates de Ca/Ba/Sr/Fe/Cu/Zn/Mn/Al/Ni/Pb/Ag) plus les entrées complémentaires Na$_2$CO$_3$, NaHCO$_3$, K$_2$CO$_3$ et toute la série du rubidium.

##### Schéma XML

    <compound>
      <Name>Hydrogen Chloride Monohydrate</Name>
      <Formula>HCl.H2O</Formula>
      <MW>54.479</MW>
      <Ion>False</Ion>
      <Salt>True</Salt>
      <HydratedSalt>True</HydratedSalt>
      <PositiveIon>H+</PositiveIon>
      <NegativeIon>Cl-</NegativeIon>
      <HydrationNumber>1</HydrationNumber>
      <PositiveIonStoichCoeff>1</PositiveIonStoichCoeff>
      <NegativeIonStoichCoeff>1</NegativeIonStoichCoeff>
      <StoichSum>2</StoichSum>
      <Charge>0</Charge>
      <DelGF_kJ_mol>-403.30</DelGF_kJ_mol>
      <DelHf_kJ_mol>-481.60</DelHf_kJ_mol>
      <Cp_J_mol_K>97.0</Cp_J_mol_K>
      <Tf_C>-15.4</Tf_C>
      <Hfus_at_Tf_kJ_mol>14.6</Hfus_at_Tf_kJ_mol>
      <DenS_T_C>-25</DenS_T_C>
      <DenS_g_mL>1.49</DenS_g_mL>
    </compound>

#### Base de données des paramètres de Pitzer de sels uniques (`pitzer_parameters.json`) {#sec:pitzer_database}

Un fichier JSON complémentaire est livré avec `enrtl_parameters.json`, avec **107 jeux de paramètres de Pitzer d’électrolytes uniques** tirés de Kim & Frederick , Tableaux I–VI, valables à 25 $^{\circ}$C. Cette base de données a deux usages :

1.  **Calcul direct de $\gamma_{\pm}$** pour toute composition aqueuse de sel unique par les équations standard de Pitzer (Pitzer & Mayorga 1973 , forme de Harvie & Weare 1980 ).

2.  **Source pour l’ajustement par lots des paramètres $\tau$ d’eNRTL** par l’outil en ligne de commande `PitzerToENRTLBatch` fourni, qui génère $\gamma_{\pm}(m)$ à partir de Pitzer à plusieurs points de molalité et exécute le minimiseur de Nelder–Mead `FittingCoreENRTL` existant pour produire une paire $(\tau_{w,ca}, \tau_{ca,w})$ de type Chen–Evans (107 $\to$ 92 ajustements réussis fusionnés dans la base de données eNRTL).

##### Couverture

| Type de charge | Nombre | Sels notables |
|:---|---:|:---|
| 1–1 | 23 | NaSCN, KSCN, NaH$_2$PO$_4$, KCH$_3$COO, AgNO$_3$, RbCl, LiNO$_2$ |
| 2–1 | 53 | MgBr$_2$, CaBr$_2$, SrCl$_2$, BaCl$_2$, FeCl$_2$, MnCl$_2$, NiCl$_2$, CoCl$_2$, |
|  |  | CuCl$_2$, ZnCl$_2$, CdCl$_2$, PbCl$_2$, UO$_2$Cl$_2$, Mg(NO$_3$)$_2$, etc. |
| 1–2 | 12 | Na$_2$CO$_3$, Na$_2$SO$_3$, K$_2$CrO$_4$, Cs$_2$SO$_4$, (NH$_4$)$_2$HPO$_4$ |
| 2–2 | 11 | ZnSO$_4$, CdSO$_4$, NiSO$_4$, MnSO$_4$, CuSO$_4$, MgSO$_4$, BeSO$_4$ |
| 3–1 | 8 | AlCl$_3$, ScCl$_3$, CrCl$_3$, FeCl$_3$, Na$_3$PO$_4$, K$_3$PO$_4$, Cr(NO$_3$)$_3$ |

Familles de sels dans `pitzer_parameters.json`

##### Schéma JSON

    {
      "salts_2_1": [
        {
          "id": "ZnCl2",
          "cation": "Zn2+",
          "anion": "Cl-",
          "beta0": 0.08887,
          "beta1": 2.94869,
          "Cphi": 0.00095,
          "m_max": 10.0,
          "table": "III"
        }, ...
      ]
    }

Pour les électrolytes 2–2, un quatrième coefficient $\beta^{2}$ est inclus avec $\alpha_{1} = 1.4$ et $\alpha_{2} = 12.0$ selon Pitzer & Mayorga 1974.

#### Captage du carbone (eNRTL) {#sec:ccus_capture}

##### Aperçu

Le paquet de propriétés de captage du CO$_2$ décrit des solvants aqueux d’amines chargés en $\ce{CO2}$, tels qu’on en trouve dans les absorbeurs et les régénérateurs des unités de captage en postcombustion et de traitement du gaz. Il couvre cinq solvants : la monoéthanolamine (MEA), la diéthanolamine (DEA), la méthyldiéthanolamine (MDEA), la pipérazine (PZ) et le mélange de MDEA avec de la pipérazine.

Le flash travaille sur les composés apparents du courant de matière : l’eau, l’amine, $\ce{CO2}$ et les autres gaz éventuels. Chaque fois que le flash a besoin des fugacités d’un liquide, le paquet décompose ce liquide en ses espèces vraies (les molécules et les ions en équilibre chimique) et calcule leurs coefficients d’activité avec un modèle NRTL d’électrolytes généralisé. À l’ équilibre chimique, le potentiel chimique d’un composé apparent est égal à celui de sa forme moléculaire, de sorte que la fugacité de $\ce{CO2}$ apparent est la fugacité de $\ce{CO2(aq)}$ dans le liquide spéciaté, et il en va de même pour l’eau et l’amine. Les compositions des courants restent sur la base apparente, et l’équilibre de phases porte la chimie. Tous les paramètres sont compilés dans le paquet ; il ne lit aucun fichier de données.

##### Espèces vraies

Le Tableau [11](#tab:cap_species) énumère les espèces vraies de chaque solvant. La MDEA est une amine tertiaire et ne forme pas de carbamate. La pipérazine est une diamine : en plus du carbamate, elle forme le carbamate protoné $\mathrm{H^{+}PZCOO^{-}}$, un zwitterion que le modèle traite comme un soluté moléculaire, et le dicarbamate $\mathrm{PZ(COO^{-})_2}$. L’ion diprotoné $\mathrm{PZH_2^{2+}}$ est laissé de côté, comme dans les modèles de Hilliard  et de Frailie  ; en dessous de 0.5 mol de $\ce{CO2}$ par mole d’alcalinité, sa quantité est négligeable. Le mélange MDEA + PZ porte les espèces et les réactions des deux amines dans un seul liquide, avec un bilan matière pour chaque amine.



<a id="tab:cap_species"></a>



| Solvant | Espèces vraies |
|:---|:---|
| MEA | $\mathrm{H_2O}$, MEA, $\mathrm{CO_2(aq)}$, $\mathrm{MEAH^{+}}$, $\mathrm{MEACOO^{-}}$, $\mathrm{HCO_3^{-}}$, $\mathrm{CO_3^{2-}}$, $\mathrm{OH^{-}}$, $\mathrm{H^{+}}$ |
| DEA | $\mathrm{H_2O}$, DEA, $\mathrm{CO_2(aq)}$, $\mathrm{DEAH^{+}}$, $\mathrm{DEACOO^{-}}$, $\mathrm{HCO_3^{-}}$, $\mathrm{CO_3^{2-}}$, $\mathrm{OH^{-}}$, $\mathrm{H^{+}}$ |
| MDEA | $\mathrm{H_2O}$, MDEA, $\mathrm{CO_2(aq)}$, $\mathrm{MDEAH^{+}}$, $\mathrm{HCO_3^{-}}$, $\mathrm{CO_3^{2-}}$, $\mathrm{OH^{-}}$, $\mathrm{H^{+}}$ |
| PZ | $\mathrm{H_2O}$, PZ, $\mathrm{CO_2(aq)}$, $\mathrm{PZH^{+}}$, $\mathrm{PZCOO^{-}}$, $\mathrm{H^{+}PZCOO^{-}}$, $\mathrm{PZ(COO^{-})_2}$, $\mathrm{HCO_3^{-}}$, $\mathrm{CO_3^{2-}}$, $\mathrm{OH^{-}}$, $\mathrm{H^{+}}$ |
| MDEA + PZ | $\mathrm{H_2O}$, MDEA, PZ, $\mathrm{CO_2(aq)}$, $\mathrm{MDEAH^{+}}$, $\mathrm{PZH^{+}}$, $\mathrm{PZCOO^{-}}$, $\mathrm{H^{+}PZCOO^{-}}$, $\mathrm{PZ(COO^{-})_2}$, $\mathrm{HCO_3^{-}}$, $\mathrm{CO_3^{2-}}$, $\mathrm{OH^{-}}$, $\mathrm{H^{+}}$ |

Tableau 11: Espèces vraies du paquet de captage du CO$_2$



##### Équilibres chimiques

Le liquide contient les réactions suivantes, où Am désigne l’amine :


<a id="rxn:cap_r1"></a><a id="rxn:cap_r2"></a><a id="rxn:cap_r3"></a><a id="rxn:cap_r4"></a><a id="rxn:cap_r5"></a><a id="rxn:cap_r6"></a><a id="rxn:cap_r7"></a>

\[
\begin{alignat}
{2}
  \mathrm{H_2O}                     &\;\rightleftharpoons\; \mathrm{OH^{-} + H^{+}}
    &&\qquad \tag{14} \\
  \mathrm{CO_2(aq) + H_2O}          &\;\rightleftharpoons\; \mathrm{HCO_3^{-} + H^{+}}
    &&\qquad \tag{15} \\
  \mathrm{HCO_3^{-}}                &\;\rightleftharpoons\; \mathrm{CO_3^{2-} + H^{+}}
    &&\qquad \tag{16} \\
  \mathrm{AmH^{+}}                  &\;\rightleftharpoons\; \mathrm{Am + H^{+}}
    &&\qquad \text{(each amine)} \tag{17} \\
  \mathrm{AmCOO^{-} + H_2O}         &\;\rightleftharpoons\; \mathrm{Am + HCO_3^{-}}
    &&\qquad \text{(MEA, DEA, PZ)} \tag{18} \\
  \mathrm{H^{+}PZCOO^{-}}           &\;\rightleftharpoons\; \mathrm{PZCOO^{-} + H^{+}}
    &&\qquad \text{(PZ)} \tag{19} \\
  \mathrm{PZ(COO^{-})_2 + H_2O}     &\;\rightleftharpoons\; \mathrm{PZCOO^{-} + HCO_3^{-}}
    &&\qquad \text{(PZ)} \tag{20}
\end{alignat}
\]


Les constantes d’équilibre sont des constantes thermodynamiques sur l’échelle des fractions molaires :


<a id="eq:cap_keq"></a>

\[
\ln K_{x,r}(T) = \sum_{i} \nu_{i,r}\,\ln\!\left(x_{i}\,\gamma_{i}\right)\tag{21}
\]


où $\nu_{i,r}$ est le coefficient stœchiométrique de l’espèce vraie $i$ dans la réaction $r$. L’eau et l’amine sont rapportées au liquide pur ; $\ce{CO2(aq)}$, $\mathrm{H^{+}PZCOO^{-}}$ et les ions sont rapportés à la dilution infinie dans l’eau ($\gamma_{i}^{*} \to 1$ pour $x_{\ce{H2O}} \to 1$).

La plupart des constantes publiées sont sur l’échelle molale, avec chaque soluté à dilution infinie. Le paquet les convertit avec


<a id="eq:cap_kx_km"></a>

\[
\ln K_{x} = \ln K_{m} + \Delta\nu_{s}\,\ln M_{w}\tag{22}
\]


où $\Delta\nu_{s}$ est le nombre d’espèces de soluté formées moins le nombre d’espèces consommées (eau exclue) et $M_{w} = 0.018015$ kg/mol. Pour les constantes de protonation des amines, réaction [17](#rxn:cap_r4), l’ amine est ensuite ramenée à sa référence de liquide pur :


<a id="eq:cap_k4"></a>

\[
\ln K_{x,4} = \ln K_{m,4} + \ln M_{w} + \ln\gamma_{\mathrm{Am}}^{\infty}\tag{23}
\]


avec $\gamma_{\mathrm{Am}}^{\infty}$ le coefficient d’activité à dilution infinie de l’amine dans l’eau tiré de la paire NRTL eau–amine du modèle lui-même, de sorte que la constante et les paramètres binaires restent cohérents. Le Tableau [12](#tab:cap_constants) énumère les constantes et leurs sources.

Les trois constantes de carbamate de pipérazine proviennent des mesures de RMN du $^{1}$H de Ermatchkov, Pérez-Salado Kamps et Maurer  (283 à 333 K), telles que tabulées par Cullinane  sur l’échelle des fractions molaires avec chaque soluté à dilution infinie dans l’eau. Elles sont données à 313.15 K avec une dépendance en température de van ’t Hoff :


<a id="eq:cap_vanthoff"></a>

\[
\ln K(T) = \ln K(313.15\,\mathrm{K})
    - \frac{\Delta H}{R}\left(\frac{1}{T} - \frac{1}{313.15\,\mathrm{K}}\right)\tag{24}
\]


Les valeurs à 313.15 K sont celles de la source. Les enthalpies de réaction ont été décalées de petites quantités lors de l’ajustement des paramètres de paires aux pressions partielles et aux chaleurs de $\ce{CO2}$ jusqu’à 150 °C, puisque les données de RMN s’arrêtent à 333 K. Les réactions [18](#rxn:cap_r5) et [20](#rxn:cap_r7) pour PZ sont obtenues en combinant ces constantes avec la réaction [15](#rxn:cap_r2), et PZ est ramenée à sa référence de liquide pur avec $\ln\gamma_{\mathrm{PZ}}^{\infty}$ comme dans l’Éq. [23](#eq:cap_k4).



<a id="tab:cap_constants"></a>



| Réaction | Corrélation | Source |
|:---|:---|:---|
| [14](#rxn:cap_r1) | $\ln K_{m} = 140.932 - 13445.9/T - 22.4773\ln T$ | Edwards et al.  |
| [15](#rxn:cap_r2) | $\ln K_{m} = 235.482 - 12092.1/T - 36.7816\ln T$ | Edwards et al.  |
| [16](#rxn:cap_r3) | $\ln K_{m} = 220.067 - 12431.7/T - 35.4819\ln T$ | Edwards et al.  |
| [17](#rxn:cap_r4), MEA | $\mathrm{p}K_{m} = 2677.91/T + 0.3869 + 0.0004277\,T$ | Bates et Pinching , Éq. 10 |
| [17](#rxn:cap_r4), DEA | $\ln K_{m} = -26.5 - 4035/T + 3.44\ln T$ | Posey , Tableau 5.8 |
| [17](#rxn:cap_r4), MDEA | $\ln K_{m} = -59.55 - 1709/T + 8.01\ln T$ | Posey , Tableau 5.8 |
| [17](#rxn:cap_r4), PZ | $\mathrm{p}K_{m} = 9.86$ à 20 °C, enthalpie de dissociation 42.87 kJ/mol à 25 °C, $\Delta C_{p} = 75$ J/(mol K) | Hetzer, Robinson et Bates , d’après le résumé de Cullinane , Tableau 5.9 |
| [18](#rxn:cap_r5), MEA | $\ln K_{x} = 2.8898 - 3635.09/T$ | Austgen , Tableau 4.1 (25 à 120 °C) |
| [18](#rxn:cap_r5), DEA | $\ln K_{x} = 4.5146 - 3417.34/T$ | Austgen , Tableau 4.1 (25 à 120 °C) |
| $\mathrm{PZ + CO_2(aq)} \rightleftharpoons \mathrm{PZCOO^{-} + H^{+}}$ | $K_{x}(313.15\,\mathrm{K}) = 9.24\times10^{-6}$ ; $\Delta H = -26.64$ kJ/mol (source $-25.3$) | Ermatchkov et al. , via Cullinane , Tableau 5.12 |
| [19](#rxn:cap_r6) | $K_{x}(313.15\,\mathrm{K}) = 1.13\times10^{-11}$ ; $\Delta H = +33.72$ kJ/mol (source $+29.0$) | idem |
| $\mathrm{PZCOO^{-} + CO_2(aq)} \rightleftharpoons \mathrm{PZ(COO^{-})_2 + H^{+}}$ | $K_{x}(313.15\,\mathrm{K}) = 8.86\times10^{-7}$ ; $\Delta H = -7.12$ kJ/mol (source $-6.2$) | idem |

Tableau 12: Constantes d’équilibre du paquet de captage du CO$_2$ ($T$ en K). $K_{m}$ : échelle molale, convertie avec les Éqs. [22](#eq:cap_kx_km) et [23](#eq:cap_k4) ; $K_{x}$ : échelle des fractions molaires.



##### Coefficients d’activité

Les coefficients d’activité des espèces vraies proviennent du modèle NRTL d’électrolytes dans la forme généralisée de Chen et Song , écrite pour un solvant mixte. L’énergie de Gibbs d’excès est la somme d’un terme à longue portée et d’un terme à courte portée :


<a id="eq:cap_gex"></a>

\[
\frac{G^{\mathrm{ex}}}{RT} = \frac{G^{\mathrm{ex,PDH}}}{RT} + \frac{G^{\mathrm{ex,lc}}}{RT}\tag{25}
\]


###### Terme à longue portée

Le terme de Pitzer–Debye–Hückel est celui du paquet eNRTL (Section [NRTL électrolytes (eNRTL)](#sec:enrtl)), avec l’eau comme solvant :


<a id="eq:cap_pdh"></a>

\[
\frac{G^{\mathrm{ex,PDH}}}{RT} = -\Big(\sum_{k} n_{k}\Big)
    \left(\frac{1}{M_{w}}\right)^{1/2}
    \frac{4A_{\varphi}I_{x}}{\rho}\,\ln\!\left(1 + \rho I_{x}^{1/2}\right),
  \qquad
  I_{x} = \frac{1}{2}\sum_{i} x_{i} z_{i}^{2}\tag{26}
\]


avec le paramètre de plus courte distance d’approche $\rho = 14.9$ et le paramètre de Debye–Hückel $A_{\varphi}$ calculé à partir de la constante diélectrique et de la masse volumique de l’eau à la température du système. Le terme de Born pour la variation de permittivité entre l’eau et le solvant mixte n’est pas inclus.

###### Terme à courte portée

Le terme de composition locale a une cellule pour chaque espèce moléculaire $m$ (l’eau, l’amine, $\ce{CO2(aq)}$ et, pour PZ, $\mathrm{H^{+}PZCOO^{-}}$) et une pour chaque ion. Avec $X_{j} = x_{j}C_{j}$ ($C_{j} = |z_{j}|$ pour les ions et 1 pour les molécules), les cellules moléculaires contribuent


<a id="eq:cap_lc_mol"></a>

\[
\frac{G^{\mathrm{ex,lc}}_{\mathrm{mol}}}{RT} = \sum_{m} n_{m}\,
    \frac{\sum_{j} X_{j}G_{jm}\tau_{jm}}{\sum_{j} X_{j}G_{jm}}\tag{27}
\]


où $j$ parcourt toutes les espèces. Pour une paire molécule–molécule, $G_{jm} = \exp(-\alpha\tau_{jm})$. Pour un ion autour d’une molécule, les paramètres sont des moyennes sur les paires d’ions : $G_{cm} = \sum_{a} Y_{a}G_{ca,m}$ et $\tau_{cm} = -\ln(G_{cm})/\alpha$, avec $Y_{a}$ la fraction de charge de l’anion $a$ parmi les anions (et de même pour les anions avec les fractions de cations). Les cellules de cations et d’anions suivent Chen et Song  ; pour un cation $c$,


<a id="eq:cap_lc_cat"></a>

\[
\frac{G^{\mathrm{ex,lc}}_{c}}{RT} = z_{c}n_{c}\sum_{a'} Y_{a'}\,
    \frac{\sum_{m} X_{m}G_{m c,a'c}\tau_{m c,a'c}}
         {\sum_{m} X_{m}G_{m c,a'c} + \sum_{a} X_{a}},
  \qquad
  \tau_{m c,a'c} = \tau_{cm} - \tau_{ca',m} + \tau_{m,ca'}\tag{28}
\]


et les cellules d’anions s’écrivent de la même façon. Le facteur de non-aléatoire vaut $\alpha = 0.2$ pour chaque paire. Les ions, $\ce{CO2(aq)}$ et $\mathrm{H^{+}PZCOO^{-}}$ sont rapportés à la dilution infinie dans l’eau en retranchant de $G^{\mathrm{ex}}$ la partie linéaire en leurs quantités à dilution infinie dans l’eau pure. Les coefficients d’activité sont les dérivées $\ln\gamma_{i} = \partial(G^{\mathrm{ex}}/RT)/\partial n_{i}$, prises exactement en un seul passage sur les quantités vraies, de sorte qu’ils satisfont l’équation de Gibbs–Duhem.

Chaque paramètre de paire a la forme


<a id="eq:cap_tau"></a>

\[
\tau = a + b\left(\frac{1}{T} - \frac{1}{298.15\,\mathrm{K}}\right)\tag{29}
\]


sauf la paire eau–PZ, qui utilise $\tau = a + d\,T$ comme publié par Hilliard . Le Tableau [13](#tab:cap_tau) énumère les paramètres et les données sur lesquelles chaque jeu a été ajusté. Les paires eau–amine de MEA et de MDEA ont été ajustées sur l’équilibre liquide–vapeur amine + eau ; les paires eau–DEA et eau–PZ sont des valeurs publiées, utilisées telles quelles. Les paramètres des paires molécule–paire d’ions ont été ajustés ensemble sur les pressions partielles de $\ce{CO2}$ et les chaleurs d’absorption calorimétriques. Chaque paire non énumérée prend les valeurs par défaut de Chen et Evans  : $\tau_{m,ca} = 8$ et $\tau_{ca,m} = -4$ pour les paires molécule–ion, zéro pour les paires molécule–molécule (y compris eau–$\ce{CO2}$ et amine–$\ce{CO2}$).



<a id="tab:cap_tau"></a>



<table>
<caption>Tableau 13: Paramètres NRTL d’électrolytes du paquet de captage du CO<span class="math inline">\(_2\)</span>, <span class="math inline">\(\tau = a + b\,(1/T - 1/298.15\,\mathrm{K})\)</span>. “Eau, (MEAH<span class="math inline">\(^{+}\)</span>, MEACOO<span class="math inline">\(^{-}\)</span>)” est <span class="math inline">\(\tau_{m,ca}\)</span> de l’eau autour de la paire d’ions ; l’ordre inverse est <span class="math inline">\(\tau_{ca,m}\)</span>.</caption>
<thead>
<tr>
<th style="text-align: left;">Paire</th>
<th style="text-align: right;"><span class="math inline">\(a\)</span></th>
<th style="text-align: right;"><span class="math inline">\(b\)</span> (K)</th>
<th style="text-align: left;">Ajusté sur</th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;">Paire</td>
<td style="text-align: right;"><span class="math inline">\(a\)</span></td>
<td style="text-align: right;"><span class="math inline">\(b\)</span> (K)</td>
<td style="text-align: left;">Ajusté sur</td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: right;"></td>
<td style="text-align: right;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">eau, MEA (eau autour de MEA)</td>
<td style="text-align: right;"><span class="math inline">\(0.8270\)</span></td>
<td style="text-align: right;"><span class="math inline">\(1616.5\)</span></td>
<td style="text-align: left;">pression totale de MEA + eau, 283–363 K <span class="citation" data-cites="Belabbaci2009"></span> ; pression totale et MEA dans la vapeur, 313–373 K <span class="citation" data-cites="KimSvendsen2008"></span></td>
</tr>
<tr>
<td style="text-align: left;">MEA, eau</td>
<td style="text-align: right;"><span class="math inline">\(-1.6974\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-1422.8\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">eau, (MEAH<span class="math inline">\(^{+}\)</span>, MEACOO<span class="math inline">\(^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(8.6390\)</span></td>
<td style="text-align: right;"><span class="math inline">\(4330.6\)</span></td>
<td style="text-align: left;">pressions partielles de <span class="math inline">\(\ce{CO2}\)</span> <span class="citation" data-cites="Jou1995 Wagner2013"></span> ; chaleurs de dissolution intégrales <span class="citation" data-cites="Arcis2011"></span></td>
</tr>
<tr>
<td style="text-align: left;">(MEAH<span class="math inline">\(^{+}\)</span>, MEACOO<span class="math inline">\(^{-}\)</span>), eau</td>
<td style="text-align: right;"><span class="math inline">\(-4.3474\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-1619.4\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">eau, (MEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(6.6966\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-3457.6\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">(MEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>), eau</td>
<td style="text-align: right;"><span class="math inline">\(-3.2317\)</span></td>
<td style="text-align: right;"><span class="math inline">\(1691.2\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: right;"></td>
<td style="text-align: right;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">eau, DEA (eau autour de DEA)</td>
<td style="text-align: right;"><span class="math inline">\(4.7593\)</span></td>
<td style="text-align: right;"><span class="math inline">\(175.1\)</span></td>
<td style="text-align: left;">tiré de Posey <span class="citation" data-cites="Posey1996"></span>, Tableau 3.8 (<span class="math inline">\(\tau = 4.172 + 175.1/T\)</span>)</td>
</tr>
<tr>
<td style="text-align: left;">DEA, eau</td>
<td style="text-align: right;"><span class="math inline">\(-3.4116\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-546.4\)</span></td>
<td style="text-align: left;">tiré de Posey <span class="citation" data-cites="Posey1996"></span>, Tableau 3.8 (<span class="math inline">\(\tau = -1.579 - 546.4/T\)</span>)</td>
</tr>
<tr>
<td style="text-align: left;">eau, (DEAH<span class="math inline">\(^{+}\)</span>, DEACOO<span class="math inline">\(^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(11.5183\)</span></td>
<td style="text-align: right;"><span class="math inline">\(554.4\)</span></td>
<td style="text-align: left;">pressions partielles de <span class="math inline">\(\ce{CO2}\)</span> <span class="citation" data-cites="Ghalib2016 Suleman2016"></span> ; chaleurs de dissolution intégrales <span class="citation" data-cites="Arcis2012"></span></td>
</tr>
<tr>
<td style="text-align: left;">(DEAH<span class="math inline">\(^{+}\)</span>, DEACOO<span class="math inline">\(^{-}\)</span>), eau</td>
<td style="text-align: right;"><span class="math inline">\(-5.4626\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-458.2\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">eau, (DEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(8.2991\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-4494.8\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">(DEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>), eau</td>
<td style="text-align: right;"><span class="math inline">\(-4.0348\)</span></td>
<td style="text-align: right;"><span class="math inline">\(1674.2\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: right;"></td>
<td style="text-align: right;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">eau, MDEA (eau autour de MDEA)</td>
<td style="text-align: right;"><span class="math inline">\(-2.8375\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-2679.1\)</span></td>
<td style="text-align: left;">pression totale, 313–373 K <span class="citation" data-cites="KimSvendsen2008"></span> ; température de bulle et MDEA dans la vapeur, 5 à 40 kPa <span class="citation" data-cites="Soames2018"></span></td>
</tr>
<tr>
<td style="text-align: left;">MDEA, eau</td>
<td style="text-align: right;"><span class="math inline">\(2.5972\)</span></td>
<td style="text-align: right;"><span class="math inline">\(2415.3\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">eau, (MDEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(8.3416\)</span></td>
<td style="text-align: right;"><span class="math inline">\(3958.8\)</span></td>
<td style="text-align: left;">pressions partielles de <span class="math inline">\(\ce{CO2}\)</span> <span class="citation" data-cites="Dey2018 Najafloo2015 Xiao2018 Shokouhi2015"></span> ; chaleurs de dissolution intégrales <span class="citation" data-cites="Arcis2008 Arcis2009"></span></td>
</tr>
<tr>
<td style="text-align: left;">(MDEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>), eau</td>
<td style="text-align: right;"><span class="math inline">\(-4.0854\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-1532.9\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">MDEA, (MDEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(14.6616\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">(MDEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>), MDEA</td>
<td style="text-align: right;"><span class="math inline">\(3.9382\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: right;"></td>
<td style="text-align: right;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">eau, PZ (eau autour de PZ)</td>
<td colspan="2" style="text-align: left;"><span class="math inline">\(-7.68 + 0.0107\,T\)</span></td>
<td style="text-align: left;">tiré de Hilliard <span class="citation" data-cites="Hilliard2008"></span>, Tableau 9.3-4</td>
</tr>
<tr>
<td style="text-align: left;">PZ, eau</td>
<td colspan="2" style="text-align: left;"><span class="math inline">\(-6.42 + 0.0249\,T\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">eau, (PZH<span class="math inline">\(^{+}\)</span>, PZCOO<span class="math inline">\(^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(6.7270\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">pressions partielles de <span class="math inline">\(\ce{CO2}\)</span> <span class="citation" data-cites="Dugas2011 Ermatchkov2006 Xu2011"></span> ; chaleurs d’absorption différentielles mesurées par Kim (2007) et tabulées par Hilliard <span class="citation" data-cites="Hilliard2008"></span> ; ajustées ensemble avec les trois décalages d’enthalpie des carbamates</td>
</tr>
<tr>
<td style="text-align: left;">(PZH<span class="math inline">\(^{+}\)</span>, PZCOO<span class="math inline">\(^{-}\)</span>), eau</td>
<td style="text-align: right;"><span class="math inline">\(-3.8619\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">eau, (PZH<span class="math inline">\(^{+}\)</span>, PZ(COO<span class="math inline">\(^{-}\)</span>)<span class="math inline">\(_2\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(8.3952\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">(PZH<span class="math inline">\(^{+}\)</span>, PZ(COO<span class="math inline">\(^{-}\)</span>)<span class="math inline">\(_2\)</span>), eau</td>
<td style="text-align: right;"><span class="math inline">\(-5.0428\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: right;"></td>
<td style="text-align: right;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">MDEA, PZ (MDEA autour de PZ)</td>
<td style="text-align: right;"><span class="math inline">\(-0.0629\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">pressions partielles de <span class="math inline">\(\ce{CO2}\)</span> sur 7 m de MDEA/2 m de PZ et 5 m de MDEA/5 m de PZ <span class="citation" data-cites="ChenX2011"></span> ; pressions partielles de PZ et de MDEA sur les mêmes mélanges <span class="citation" data-cites="Nguyen2013"></span></td>
</tr>
<tr>
<td style="text-align: left;">PZ, MDEA</td>
<td style="text-align: right;"><span class="math inline">\(-5.7042\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">eau, (MDEAH<span class="math inline">\(^{+}\)</span>, PZCOO<span class="math inline">\(^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(7.0549\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">(MDEAH<span class="math inline">\(^{+}\)</span>, PZCOO<span class="math inline">\(^{-}\)</span>), eau</td>
<td style="text-align: right;"><span class="math inline">\(-4.6114\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">eau, (MDEAH<span class="math inline">\(^{+}\)</span>, PZ(COO<span class="math inline">\(^{-}\)</span>)<span class="math inline">\(_2\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(10.3464\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">(MDEAH<span class="math inline">\(^{+}\)</span>, PZ(COO<span class="math inline">\(^{-}\)</span>)<span class="math inline">\(_2\)</span>), eau</td>
<td style="text-align: right;"><span class="math inline">\(-5.3367\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
</tbody>
</table>



###### Remarques sur les paires binaires

La paire eau–PZ de Hilliard reproduit les pressions partielles de PZ sur de la PZ non chargée mesurées par Hilliard  (0.9 à 5 mol/kg, 33 à 63 °C) à 24 % près et celles de Nguyen  à 12 et 21 % près, dont aucune n’a été ajustée. Aucune donnée ouverte d’équilibre liquide–vapeur DEA + eau dans la plage du modèle n’était disponible : Austgen  et Posey  ont ajusté leurs paires eau–DEA principalement sur des pressions totales non publiées. La paire de Posey reproduit les enthalpies d’excès de DEA + eau mesurées par Li et al.  à 5.2 % en moyenne et donne un meilleur ajustement de $\ce{CO2}$ que la paire d’Austgen ; le paquet utilise donc celle de Posey.

##### Équilibre de phases et flash

Les fugacités du liquide des composés apparents sont celles de leurs espèces moléculaires dans le liquide spéciaté :


<a id="eq:cap_fw"></a><a id="eq:cap_fa"></a><a id="eq:cap_fc"></a>

\[
\begin{align}
  f_{\ce{H2O}}^{L} &= x_{\ce{H2O}}\,\gamma_{\ce{H2O}}\,P_{\ce{H2O}}^{\mathrm{sat}}(T)
    \tag{30} \\
  f_{\mathrm{Am}}^{L} &= x_{\mathrm{Am}}\,\gamma_{\mathrm{Am}}\,P_{\mathrm{Am}}^{\mathrm{sat}}(T)
    \tag{31} \\
  f_{\ce{CO2}}^{L} &= x_{\ce{CO2(aq)}}\,\gamma_{\ce{CO2(aq)}}^{*}\,H_{\ce{CO2}}(T)\,
    \exp\!\left[\frac{\bar{v}_{\ce{CO2}}^{\infty}\,(P - P_{\ce{H2O}}^{\mathrm{sat}})}{RT}\right]
    \tag{32}
\end{align}
\]


où $x_{i}$ et $\gamma_{i}$ sont la fraction molaire vraie et le coefficient d’activité. $P^{\mathrm{sat}}$ est la pression de vapeur du liquide pur ; pour les amines, c’est la pression de vapeur du liquide, y compris en dessous du point de fusion (la pipérazine fond à 106 °C, la DEA à 28 °C). La constante de Henry de $\ce{CO2}$ dans l’eau est celle de Carroll, Slupsky et Mather ,


<a id="eq:cap_henry"></a>

\[
\ln\frac{H_{\ce{CO2}}}{\mathrm{MPa}} = -6.8346 + \frac{1.2817\times10^{4}}{T}
    - \frac{3.7668\times10^{6}}{T^{2}} + \frac{2.997\times10^{8}}{T^{3}}\tag{33}
\]


et $\bar{v}_{\ce{CO2}}^{\infty} = 34$ cm$^{3}$/mol est le volume molaire partiel de $\ce{CO2}$ à dilution infinie dans l’eau. Le coefficient de fugacité que le flash utilise est $\varphi_{i}^{L} = f_{i}^{L}/(x_{i}^{\mathrm{app}}P)$, avec $x_{i}^{\mathrm{app}}$ la fraction molaire apparente. La phase vapeur suit l’équation d’état de Peng–Robinson .

La spéciation résout les équations d’équilibre [21](#eq:cap_keq) avec les bilans de chaque amine, du carbone et de l’oxygène et l’électroneutralité, par la méthode de Newton sur les logarithmes des quantités vraies (8 à 13 inconnues), avec les dérivées des coefficients d’activité dans la jacobienne et une recherche linéaire. Chaque spéciation démarre de la plus proche parmi les récentes. Les gaz autres que $\ce{CO2}$ ($\ce{N2}$, $\ce{O2}$, $\ce{H2S}$ et ainsi de suite) ne participent à aucune réaction : ils se dissolvent physiquement (loi de Henry pour $\ce{H2S}$ et les gaz supercritiques) et ne font que diluer les espèces vraies. Le paquet ne décrit donc pas le traitement de $\ce{H2S}$.

Le flash PT résout $\ln K_{i} = \ln\varphi_{i}^{L}(\boldsymbol{x})
- \ln\varphi_{i}^{V}(\boldsymbol{y})$ par la méthode de Newton sur $\ln K$ après quelques pas de substitution amortis. Près d’un taux de charge de 0.5 mol/mol, la pression partielle de $\ce{CO2}$ est multipliée par dix en quelques centièmes de taux de charge, et la simple substitution successive y oscille. L’équation de Rachford–Rice est résolue comme un flash négatif, de sorte que les flashs PV et TV localisent le point de bulle ou de rosée par encadrement sur une fraction de vapeur continue. Les flashs PH et PS appellent le flash PT ; pour MDEA + PZ, ils encadrent directement la température, car la courbe d’ébullition raide du mélange près de son point de bulle pourrait arrêter l’algorithme PH standard à une mauvaise température. Un liquide d’essai dans lequel $\ce{CO2}$ représente plus de la moitié de eau + amine + $\ce{CO2}$ sort du domaine du modèle et prend les fugacités moléculaires décrites plus bas pour les courants sans amine.

##### Enthalpie et entropie

L’enthalpie molaire partielle d’un composé par rapport à son gaz parfait découle de la dépendance en température de sa fugacité en phase liquide :


<a id="eq:cap_hbar"></a>

\[
\bar{H}_{i} - H_{i}^{\mathrm{ig}} = -RT^{2}
    \left(\frac{\partial\ln f_{i}^{L}}{\partial T}\right)_{P,\boldsymbol{x}^{\mathrm{app}}}\tag{34}
\]


Pour $\ce{CO2}$, maintenu sur sa référence de gaz parfait, ce terme contient la chaleur de dissolution physique, les enthalpies des réactions (par les pentes en température de leurs constantes) et l’enthalpie d’excès du modèle NRTL d’électrolytes, de sorte que la chaleur d’absorption ressort du bilan d’enthalpie de n’importe quelle opération unitaire. L’eau et l’amine conservent la chaleur de vaporisation du paquet pour la partie $\partial\ln P^{\mathrm{sat}}/\partial T$ et ajoutent $-RT^{2}\,\partial\ln(x\gamma)/\partial T$ de leurs espèces vraies. Les dérivées sont des différences centrales sur des spéciations à $T \pm 0.01$ K. L’entropie est cohérente avec l’enthalpie par $G^{R} = RT\sum_{i} x_{i}^{\mathrm{app}}\ln(f_{i}/f_{i}^{\mathrm{ref}})$ avec les mêmes fugacités de référence.

Un liquide sans amine prend l’enthalpie des paquets d’électrolytes (gaz parfait moins la chaleur de vaporisation), plus l’enthalpie d’excès de la saumure lorsque cette option est activée (Section [Stockage du CO$_2$ (Duan–Sun)](#sec:ccus_storage)). L’enthalpie et l’entropie de la vapeur sont les valeurs de gaz parfait plus le résidu de la racine vapeur de Peng–Robinson, avec les mêmes $k_{ij}$ que pour les fugacités de la vapeur : pour $\ce{CO2}$ à 40 °C et 30 bar, l’enthalpie résiduelle est $-28.9$ kJ/kg (CoolProp $-28.1$), et un compresseur de $\ce{CO2}$ de 1.5 à 30 bar à 75 % de rendement exige 1425.4 kW (CoolProp 1423.8 kW).

##### Masse volumique du liquide

La masse volumique du liquide provient d’un volume molaire sur les fractions molaires apparentes :


<a id="eq:cap_density"></a>

\[
V = x_{W}V_{W}(T) + x_{A}V_{A}(T) + x_{W}x_{A}(k_{0} + k_{1}\theta)
      + x_{C}(k_{2} + k_{3}\theta),
  \qquad \theta = T - 298.15\,\mathrm{K},
  \qquad \rho = M/V\tag{35}
\]


où W, A et C désignent l’eau, l’amine et $\ce{CO2}$, $V_{A} = A_{0} + A_{1}\theta$ et $V_{W}$ est un ajustement quadratique de la masse volumique IAPWS-95 de l’eau à 0.1 MPa . Le volume molaire apparent de $\ce{CO2}$ est proche de zéro (environ 0.4 cm$^{3}$/mol pour MEA) : le carbamate et le bicarbonate qu’il forme n’occupent presque aucune place, ce qui explique qu’un solvant chargé soit plus dense qu’un solvant pauvre. Les paramètres ont été ajustés sur Amundsen, Øi et Eimer  pour MEA, Han et al.  pour DEA et MDEA, et Freeman et Rochelle  avec Samanta et Bandyopadhyay  pour PZ. Pour la pipérazine, $V_{A}$ et $k_{0}$ sont des constantes ajustées de la solution aqueuse et ne représentent pas le volume de la pipérazine liquide. Le mélange MDEA + PZ prend les termes de chaque amine, le terme $\ce{CO2}$ pondéré par les fractions molaires des amines, et un terme croisé $x_{\mathrm{MDEA}}x_{\mathrm{PZ}}k_{MP}$ ajusté sur des mélanges pauvres . Tout autre composé dissous ajoute son propre volume molaire liquide.

##### pH et force ionique

Le pH et la force ionique d’un liquide proviennent de sa spéciation. Le pH est sur l’échelle molale,


<a id="eq:cap_ph"></a>

\[
\mathrm{pH} = -\log_{10}\!\left(\frac{x_{\ce{H+}}\,\gamma_{\ce{H+}}^{*}}{M_{w}}\right)\tag{36}
\]


avec le coefficient d’activité du modèle converti de l’échelle des fractions molaires à l’échelle molale.

##### Domaine d’application et limites

Le paquet détecte l’amine par son numéro CAS, puis par son nom (sans tenir compte de la casse, des espaces et de la ponctuation). Selon la liste des composés, il emprunte l’un de trois chemins :

- Eau avec MEA, DEA, MDEA, PZ, ou MDEA avec PZ (sans ions ni sels) : le modèle NRTL d’électrolytes avec équilibre chimique décrit ci-dessus.

- Eau et gaz sans amine : un flash moléculaire, avec la pression de vapeur pour l’eau, la loi de Henry pour $\ce{CO2}$ et $\ce{H2S}$ (également en dessous de leur température critique lorsque de l’eau est présente) et Peng–Robinson pour la vapeur.

- Eau avec des ions ou des sels et sans amine : la spéciation d’électrolytes du paquet d’électrolytes de base.

Le paquet refuse, avec un message dans le flash, AMP et tous les mélanges d’amines autres que MDEA + PZ, ainsi que toute amine accompagnée d’ions ou de sels (sels thermostables, $\ce{Na+}$, $\ce{Cl-}$ et ainsi de suite). Le modèle n’a pas de paramètres pour les autres ions, et la spéciation ionique du paquet de base ne contient pas de chimie des amines cohérente avec lui.

Les principales limites sont :

- **Plages ajustées :** MEA : 15 et 30 % en masse (2.8 à 7.3 mol/kg), 313 à 393 K. DEA : 2 et 4 M, 303 à 353 K. MDEA : 298 à 363 K, avec les chaleurs à 322.5 et 372.9 K ; au-dessus de 100 °C, la solubilité repose sur la constante de protonation de Posey (données jusqu’à 150 °C) et sur les chaleurs. PZ : 1 à 12 mol/kg, 313 à 423 K. MDEA + PZ : les paramètres croisés reposent sur deux compositions (7 m/2 m et 5 m/5 m) de 40 à 100 °C ; au-dessus de 100 °C, le mélange 7/2 ressort environ d’un facteur 2 en dessous de Xu . Pressions partielles de $\ce{CO2}$ jusqu’à 1.2 MPa (MEA jusqu’à 500 kPa). Au-dessus de 120 °C, les constantes de carbamate de MEA et de DEA d’Austgen sont extrapolées.

- **Pipérazine solide :** L’hexahydrate de PZ solide (et, dans des solutions très riches, l’hydrate de $\mathrm{H^{+}PZCOO^{-}}$) n’est pas modélisé. Freeman  trouve que 8 à 10 mol/kg de PZ sont insolubles en dessous d’environ 0.22 à 0.25 mol de $\ce{CO2}$ par mole d’alcalinité à 21 °C et en dessous d’environ 0.05 à 40 °C. Un flash dans ces régions renvoie un liquide qui précipiterait en réalité.

- **Chaleur d’absorption de PZ à 120 °C :** Les chaleurs différentielles à 393 K de Kim (2007) se situent 25 à 35 kJ/mol au-dessus du modèle, tandis que ses chaleurs à 313 et 353 K et la pente en température des données de solubilité placent la chaleur autour de 70 à 82 kJ/mol. La chaleur du modèle pour 8 mol/kg de PZ à 0.5 mol/mol est de 80, 73, 67 et 63 kJ/mol à 40, 80, 120 et 150 °C.

- **Cinétique de MDEA :** Le flash est un flash d’équilibre. La réaction lente de $\ce{CO2}$ avec MDEA dans un absorbeur réel n’est pas modélisée ; un modèle de colonne à transfert de matière doit la fournir.

- **Paire eau–DEA :** La paire provient de Posey, qui l’a ajustée sur des pressions totales non publiées ; la seule vérification ouverte est l’enthalpie d’excès de DEA + eau. Les pressions totales de Shin et Kim  à 393 K impliquent un coefficient d’activité de l’eau de 2.5 à $x_{\ce{H2O}} = 0.23$, alors que les deux paires eau–DEA publiées donnent 0.48 à 0.5 ; elles n’ont pas été utilisées.

- **Chaleurs de MEA :** La chaleur différentielle à 313 K ressort jusqu’à 13 kJ/mol plus exothermique que la calorimétrie de Mondal et al.  entre 0.2 et 0.45 mol/mol, alors que les chaleurs intégrales d’Arcis et al. à 322.5 K, que l’ajustement suit, se situent de $-88$ à $-97$ kJ/mol.

- **Volatilité des amines :** Aucune volatilité mesurée de MEA sur des solutions chargées n’était disponible ; MEA dans la vapeur découle des paramètres eau–MEA et de la spéciation (environ 1.9 Pa sur 30 % en masse de MEA à 0.4 mol/mol et 40 °C). MDEA dans la vapeur sur des mélanges riches en MDEA ressort environ 50 % au-dessus des données de Soames et al. (Tableau [16](#tab:capture_amine_volatility)).

- **Vitesse :** La spéciation de PZ, avec onze espèces vraies, prend environ deux fois le temps de MEA ; le mélange MDEA + PZ, avec treize, environ trois fois celui de MDEA seule.

##### Validation

Les Tableaux [14](#tab:capture_co2_solubility) à [17](#tab:capture_density) comparent le paquet aux données expérimentales. Ils ont été produits par le script `validate.py` du dossier d’ajustement du code source du paquet (`Capture/Fitting`), qui appelle le paquet livré sur chaque point de données : fugacités du liquide, enthalpies et masses volumiques à la composition apparente de chaque point, sans flash. Le même dossier contient les fichiers de données (un par source, avec la citation, le DOI et l’usage de chaque ligne), les scripts d’ajustement et les résultats point par point.

La colonne *Usage* indique comment chaque jeu de données est entré dans le paquet : *ajusté* signifie que les paramètres ont été régressés sur lui, *contrôle* signifie qu’il a seulement été comparé. La pression partielle de $\ce{CO2}$ mesurée est convertie en fugacité avec le deuxième coefficient du viriel de $\ce{CO2}$ et comparée à la fugacité de $\ce{CO2}$ du liquide ; pour les jeux de données qui indiquent la pression totale, la pression partielle de $\ce{CO2}$ est la pression totale moins la pression partielle de l’eau selon la loi de Raoult. La colonne du taux de charge donne la différence moyenne entre le taux de charge mesuré et le taux de charge auquel le paquet atteint la pression partielle mesurée. La chaleur de dissolution intégrale est l’enthalpie du liquide chargé moins celle du liquide pauvre et du gaz $\ce{CO2}$ à $T$ et $P$, par mole de $\ce{CO2}$ ; la chaleur différentielle est la même sur un pas de taux de charge de 0.02 mol/mol.

Certains points ont été écartés : les données de Wagner et al. au-dessus de 500 kPa de $\ce{CO2}$, les autres données de $\ce{CO2}$ au-dessus de 1.2 MPa, les données de PZ et de MDEA + PZ au-dessus de 150 °C, et les chaleurs d’Arcis et al. au-delà de la limite de solubilité de chaque essai (avec les essais de MEA près de 5 MPa à 372.9 K).

Plusieurs jeux de données sont en désaccord avec les autres, et l’ajustement suit la majorité :

- MDEA : les jeux de Dey et al., Zoghi et al. et Harris et al. se situent à un facteur de 2 à 8 des autres à la même concentration et à la même température. À 313 K et environ 0.47 mol/mol, Dey et al. donnent 8 kPa dans 30 % en masse de MDEA, là où Leontiadis et al. donnent 20 kPa dans 23.4 % en masse.

- PZ : les jeux de Bougie et Iliuta, Dash et al. et Suleman et al. diffèrent des données de l’Université du Texas et de Maurer d’un à trois ordres de grandeur pour la pression partielle de $\ce{CO2}$ au même taux de charge (pour 4.35 mol/kg de PZ à 0.77 mol/mol et 308 K, 1048 kPa contre environ 3 kPa pour le modèle, qui suit Dugas et Rochelle à cet endroit).

- DEA : Ghalib et al. et Suleman et al. sont en désaccord entre eux entre 0.5 et 0.8 mol/mol à 313 K ; le modèle se situe jusqu’à 70 % au-dessus du premier et jusqu’à 30 % en dessous du second. Les points de Han et Wee, lus en grammes de $\ce{CO2}$ par kg de solvant, se situent 0.1 à 0.15 mol/mol en dessous du modèle au-dessus de 20 % en masse de DEA.

- MEA : près de 0.5 mol/mol, Jou et al. et Wagner et al. sont en désaccord d’un facteur d’environ 2 à 313 K ; le modèle se situe entre eux.

Les noms courts des tableaux renvoient aux sources suivantes. Solubilité du $\ce{CO2}$ : Jou 1995 , Tong 2012 , Wagner 2013 , Dugas 2011 , Li 2015 , Bernhardsen 2019 , Ghalib 2016 , Suleman 2016 , Dash 2011 (DEA) , Han 2017 , Dey 2018 , Najafloo 2015 , Xiao 2018 , Shokouhi 2015 , Leontiadis 2019 , Zoghi 2012 , Shirazizadeh 2019 , Harris 2009 , Sairi 2015 , Arcis 2008, 2009 , Ermatchkov 2006 , Xu 2011 , Hilliard 2008 , Bougie 2011 , Dash 2011 (PZ) , Chen 2011 . Chaleurs : Arcis 2008 à 2012 , Mondal 2017 , Ojala 2014 , et Kim 2007, tabulé par Hilliard . Amine et eau : Belabbaci 2009 , Kim 2008 , Soames 2018 , Barreau 2007 , Li 2015 , Shin 2023 , Hilliard 2008 , Nguyen 2013 . Masse volumique : Amundsen 2009 , Han 2012 , Jayarathna 2012 , Freeman 2011 , Samanta 2006 , Muhammad 2009 , Derks 2005 , Derks 2008 , Speyer 2010 , Paul 2006 , Böttger 2009 , Kessler 2019 , Frailie 2014 .



<a id="tab:capture_co2_solubility"></a>



| Système | Source | Conditions | Usage | $n$ | $p_{\mathrm{CO_2}}$ AAD (%) | Biais (%) | $|\ln|$ | Taux de charge AAD (mol/mol) |
|:---|:---|:---|:--:|---:|---:|---:|---:|---:|
| MEA | Jou 1995 | mol/kg, 313-393 K | ajusté | $17$ | $41$ | $+34$ | $0.31$ | $0.013$ |
| MEA | Tong 2012 | mol/kg, 313-393 K | contrôle | $17$ | $35$ | $+7$ | $0.30$ | $0.019$ |
| MEA | Wagner 2013 | -7.3 mol/kg, 313-393 K | ajusté | $59$ | $14$ | $-8$ | $0.15$ | $0.008$ |
| MEA | Dugas 2011 | -13.0 mol/kg, 313-373 K | contrôle | $50$ | $18$ | $+3$ | $0.19$ | $0.009$ |
| MEA | Li 2015 | mol/kg, 313-393 K | contrôle | $31$ | $18$ | $-12$ | $0.21$ | $0.013$ |
| MEA | Bernhardsen 2019 | mol/kg, 313-393 K | contrôle | $50$ | $20$ | $+3$ | $0.18$ | $0.009$ |
| DEA | Ghalib 2016 | mol/kg, 313-353 K | ajusté | $15$ | $29$ | $+8$ | $0.29$ | $0.025$ |
| DEA | Suleman 2016 | -6.4 mol/kg, 303-343 K | ajusté | $18$ | $15$ | $-4$ | $0.15$ | $0.016$ |
| DEA | Dash 2011 | mol/kg, 323 K | contrôle | $11$ | $12$ | $-7$ | $0.13$ | $0.011$ |
| DEA | Han 2017 | -9.7 mol/kg, 298 K | contrôle | $5$ | $65$ | $-64$ | $1.69$ | $0.111$ |
| MDEA | Dey 2018 | mol/kg, 313 K | ajusté | $9$ | $97$ | $+97$ | $0.67$ | $0.102$ |
| MDEA | Najafloo 2015 | -5.4 mol/kg, 313-358 K | ajusté | $29$ | $12$ | $-7$ | $0.13$ | $0.019$ |
| MDEA | Najafloo 2015, pression totale | mol/kg, 298-348 K | contrôle | $25$ | $15$ | $-13$ | $0.18$ | $0.019$ |
| MDEA | Xiao 2018 | mol/kg, 298-313 K | ajusté | $20$ | $20$ | $-19$ | $0.24$ | $0.044$ |
| MDEA | Shokouhi 2015 | mol/kg, 303-363 K | ajusté | $23$ | $12$ | $-2$ | $0.14$ | $0.017$ |
| MDEA | Leontiadis 2019 | -2.6 mol/kg, 298-333 K | contrôle | $69$ | $14$ | $-13$ | $0.15$ | $0.019$ |
| MDEA | Suleman 2016 | -7.1 mol/kg, 303-343 K | contrôle | $18$ | $40$ | $-6$ | $0.44$ | $0.065$ |
| MDEA | Zoghi 2012 | -8.1 mol/kg, 313-343 K | contrôle | $17$ | $71$ | $-71$ | $1.40$ | $0.230$ |
| MDEA | Shirazizadeh 2019 | mol/kg, 313 K | contrôle | $5$ | $6$ | $-5$ | $0.07$ | $0.008$ |
| MDEA | Harris 2009 | mol/kg, 313 K | contrôle | $3$ | $83$ | $-83$ | $1.99$ | $0.285$ |
| MDEA | Sairi 2015 | mol/kg, 303 K | contrôle | $3$ | $18$ | $-11$ | $0.20$ | $0.038$ |
| MDEA | Arcis 2008, 2009, limites de solubilité | -3.6 mol/kg, 322-373 K | contrôle | $8$ | $17$ | $+7$ | $0.16$ | $0.026$ |
| PZ | Dugas 2011 | -12.0 mol/kg, 313-373 K | ajusté | $43$ | $32$ | $+26$ | $0.26$ | $0.028$ |
| PZ | Ermatchkov 2006 | -4.4 mol/kg, 313-393 K | ajusté | $52$ | $16$ | $-9$ | $0.20$ | $0.015$ |
| PZ | Xu 2011 | -9.9 mol/kg, 354-423 K | ajusté | $123$ | $28$ | $+6$ | $0.27$ | $0.034$ |
| PZ | Hilliard 2008 | -5.2 mol/kg, 313-333 K | contrôle | $62$ | $28$ | $+20$ | $0.25$ | $0.024$ |
| PZ | Bougie 2011 | -2.0 mol/kg, 287-313 K | contrôle | $56$ | $61$ | $-38$ | $1.59$ | $0.125$ |
| PZ | Suleman 2016 | -6.0 mol/kg, 303-343 K | contrôle | $15$ | $60$ | $-18$ | $0.78$ | $0.056$ |
| PZ | Dash 2011 | -7.2 mol/kg, 298-328 K | contrôle | $293$ | $55$ | $-52$ | $1.42$ | $0.113$ |
| MDEA + PZ | Chen 2011 | m MDEA/2 m PZ, 313-373 K | ajusté | $13$ | $19$ | $-16$ | $0.24$ | $0.011$ |
| MDEA + PZ | Chen 2011 | m MDEA/5 m PZ, 313-373 K | ajusté | $13$ | $20$ | $+17$ | $0.18$ | $0.017$ |
| MDEA + PZ | Xu 2011 | m MDEA/2 m PZ, 373-423 K | contrôle | $14$ | $51$ | $-51$ | $0.74$ | $0.111$ |
| MDEA + PZ | Xu 2011 | m MDEA/5 m PZ, 373-423 K | contrôle | $10$ | $23$ | $-23$ | $0.28$ | $0.055$ |

Tableau 14: Pression partielle de CO$_2$ sur des amines aqueuses chargées en CO$_2$ : le paquet de captage du CO$_2$ comparé aux données expérimentales. pCO$_2$ : 100 (calc/exp - 1) au taux de charge mesuré ; $|\ln|$ : moyenne de $|\ln(\mathrm{calc}/\mathrm{exp})|$ ; taux de charge : moyenne de \|calc - exp\| du taux de charge auquel le paquet atteint la pCO$_2$ mesurée. Taux de charge en mol de CO$_2$ par mol d’amine (MDEA + PZ : par mol de MDEA + PZ).



ajusté : les paramètres du paquet ont été régressés sur ces données ; contrôle : comparaison seulement. La pCO$_2$ des jeux à pression totale est la pression totale moins la pression partielle de l’eau (Raoult).



<a id="tab:capture_heat"></a>



| Système | Source | Chaleur | Conditions | Usage | $n$ | AAD (kJ/mol) | Biais (kJ/mol) | Max (kJ/mol) |
|:---|:---|:---|:---|:--:|---:|---:|---:|---:|
| MEA | Arcis 2011 | intégrale | 2.9-7.0 mol/kg, 322.5 K | ajusté | $46$ | $3.2$ | $+0.5$ | $11.2$ |
| MEA | Arcis 2011 | intégrale | 2.9-7.0 mol/kg, 372.9 K | ajusté | $90$ | $3.9$ | $-1.3$ | $13.0$ |
| MEA | Mondal 2017 | différentielle | 7.0 mol/kg, 313.1 K | contrôle | $10$ | $7.9$ | $-7.3$ | $12.4$ |
| MEA | Ojala 2014 | intégrale | 1.8-4.1 mol/kg, 298.0 K | contrôle | $8$ | $2.1$ | $+2.0$ | $3.7$ |
| DEA | Arcis 2012 | intégrale | 1.7-4.1 mol/kg, 322.5 K | ajusté | $75$ | $3.3$ | $-0.1$ | $8.4$ |
| DEA | Arcis 2012 | intégrale | 1.7-4.1 mol/kg, 372.9 K | ajusté | $52$ | $4.3$ | $-1.2$ | $11.2$ |
| MDEA | Arcis 2008 | intégrale | 1.5-3.6 mol/kg, 322.5 K | ajusté | $61$ | $3.2$ | $+2.8$ | $6.5$ |
| MDEA | Arcis 2009 | intégrale | 1.5-3.6 mol/kg, 372.9 K | ajusté | $70$ | $3.8$ | $-3.6$ | $13.4$ |
| PZ | Kim 2007 | différentielle | 2.4 mol/kg, 313.1 K | ajusté | $17$ | $6.0$ | $-5.1$ | $9.5$ |
| PZ | Kim 2007 | différentielle | 2.4 mol/kg, 353.1 K | ajusté | $16$ | $7.1$ | $+6.7$ | $13.2$ |
| PZ | Kim 2007 | différentielle | 2.4 mol/kg, 393.1 K | contrôle | $14$ | $32.8$ | $+32.8$ | $45.8$ |

Tableau 15: Chaleur d’absorption du CO$_2$ dans des amines aqueuses : le paquet de captage du CO$_2$ (enthalpie du liquide chargé moins celle du liquide pauvre et du gaz CO$_2$) comparé à des données calorimétriques, calc - exp en kJ/mol de CO$_2$.



Chaleur intégrale : de un taux de charge nul au taux de charge mesuré ; chaleur différentielle : enthalpie molaire partielle d’absorption au taux de charge mesuré.



<a id="tab:capture_amine_volatility"></a>



| Système | Grandeur | Source | Conditions | Usage | $n$ | AAD | Biais | Max | Unité |
|:---|:---|:---|:---|:---|:--:|---:|---:|---:|:---|
| MEA + eau | pression totale | Belabbaci 2009 | -363 K | ajusté | $72$ | $2.7$ | $-0.3$ | $6.4$ | % |
| MEA + eau | pression totale | Kim 2008 | -373 K | ajusté | $86$ | $1.2$ | $-0.5$ | $5.3$ | % |
| MEA + eau | fraction de MEA dans la vapeur | Kim 2008 | -373 K | ajusté | $56$ | $13.7$ | $+1.4$ | $59.6$ | % |
| MDEA + eau | pression totale | Kim 2008 | -373 K | ajusté | $58$ | $0.7$ | $+0.1$ | $3.0$ | % |
| MDEA + eau | température de bulle | Soames 2018 | -40 kPa | ajusté | $33$ | $0.8$ | $+0.2$ | $2.7$ | K |
| MDEA + eau | fraction de MDEA dans la vapeur | Soames 2018 | -40 kPa | ajusté | $25$ | $46.9$ | $+46.9$ | $105.1$ | % |
| MDEA + eau | température de bulle | Barreau 2007 | -90 kPa | contrôle | $9$ | $1.6$ | $-0.3$ | $4.2$ | K |
| DEA + eau | enthalpie d’excès | Li 2015 | K | contrôle | $8$ | $5.2$ | $-4.5$ | $7.2$ | % |
| DEA + eau | pression totale | Shin 2023 | K | non utilisé | $18$ | $35.4$ | $-35.4$ | $80.9$ | % |
| PZ | pression partielle de PZ | Hilliard 2008 | -5.0 mol/kg, 306-337 K | contrôle | $46$ | $23.8$ | $-22.5$ | $47.6$ | % |
| PZ | pression partielle de PZ | Nguyen 2013 | mol/kg, 313-343 K | contrôle | $7$ | $12.2$ | $+2.3$ | $24.6$ | % |
| PZ | pression partielle de PZ | Nguyen 2013, activité | -10.0 mol/kg, 333 K | contrôle | $4$ | $21.4$ | $-8.0$ | $34.4$ | % |
| MDEA + PZ | pression partielle de MDEA | Nguyen 2013 | m MDEA/2 m PZ, 5 m MDEA/5 m PZ, 313-343 K | ajusté | $28$ | $23.0$ | $+21.0$ | $55.5$ | % |
| MDEA + PZ | pression partielle de PZ | Nguyen 2013 | m MDEA/2 m PZ, 5 m MDEA/5 m PZ, 313-343 K | ajusté | $28$ | $43.1$ | $-43.1$ | $57.9$ | % |
| MDEA + PZ | pression partielle de CO$_2$ | Nguyen 2013 | m MDEA/2 m PZ, 5 m MDEA/5 m PZ, 313-343 K | contrôle | $14$ | $10.4$ | $+3.9$ | $24.1$ | % |

Tableau 16: Équilibre liquide–vapeur de l’amine et de l’eau : le paquet de captage du CO$_2$ comparé aux données expérimentales (amine + eau sans CO$_2$, et pressions partielles de l’amine sur des solvants non chargés et chargés).



DEA et PZ : les paires eau-amine sont prises telles que publiées (Posey 1996 ; Hilliard 2008). Shin 2023 est indiqué mais non utilisé (voir le README des données d’ajustement).



<a id="tab:capture_density"></a>



| Système | Source | Conditions | Usage | $n$ | AAD (kg/m$^3$) | Biais (kg/m$^3$) | Max (kg/m$^3$) |
|:---|:---|:---|:---|:--:|---:|---:|---:|
| MEA | Amundsen 2009 | pauvre et chargé, 298-353 K | ajusté | $103$ | $2.6$ | $+0.1$ | $7.2$ |
| DEA | Han 2012 | pauvre et chargé, 298-393 K | ajusté | $278$ | $1.2$ | $-0.2$ | $4.6$ |
| DEA | Jayarathna 2012 | pauvre et chargé, 293-423 K | contrôle | $304$ | $3.8$ | $+3.8$ | $10.8$ |
| MDEA | Han 2012 | pauvre et chargé, 298-393 K | ajusté | $271$ | $2.0$ | $-0.4$ | $8.2$ |
| MDEA | Jayarathna 2012 | pauvre et chargé, 293-423 K | contrôle | $247$ | $2.8$ | $+2.1$ | $11.5$ |
| PZ | Freeman 2011 | pauvre et chargé, 293-333 K | ajusté | $147$ | $3.7$ | $+0.1$ | $17.4$ |
| PZ | Samanta 2006 | pauvre, 298-333 K | ajusté | $32$ | $0.9$ | $-0.9$ | $2.5$ |
| PZ | Muhammad 2009 | pauvre, 298-338 K | contrôle | $27$ | $0.7$ | $-0.4$ | $1.0$ |
| PZ | Derks 2005 | pauvre, 293-323 K | contrôle | $19$ | $0.4$ | $-0.1$ | $0.7$ |
| PZ | Speyer 2010 | pauvre, 293 K | contrôle | $6$ | $0.2$ | $+0.2$ | $0.6$ |
| MDEA + PZ | Paul 2006 | pauvre, 288-333 K | ajusté | $40$ | $1.7$ | $-1.4$ | $3.3$ |
| MDEA + PZ | Muhammad 2009 | pauvre, 298-338 K | ajusté | $54$ | $2.4$ | $+1.7$ | $9.7$ |
| MDEA + PZ | Derks 2008 | pauvre, 293-323 K | ajusté | $78$ | $1.4$ | $-1.4$ | $2.9$ |
| MDEA + PZ | Böttger 2009 | pauvre, 289-303 K | ajusté | $24$ | $1.0$ | $-1.0$ | $2.1$ |
| MDEA + PZ | Kessler 2019 | pauvre, 293-353 K | ajusté | $7$ | $3.9$ | $-3.9$ | $4.6$ |
| MDEA + PZ | Speyer 2010 | pauvre, 293 K | ajusté | $37$ | $1.1$ | $-0.5$ | $3.1$ |
| MDEA + PZ | Frailie 2014 | pauvre et chargé, 293-333 K | contrôle | $16$ | $2.0$ | $-1.9$ | $4.9$ |

Tableau 17: Masse volumique des amines aqueuses, pauvres et chargées en CO$_2$ : le paquet de captage du CO$_2$ comparé aux données expérimentales, calc - exp en kg/m$^3$.



MDEA + PZ : les paramètres de chaque amine plus un terme MDEA-PZ ajusté sur les mélanges pauvres.

###### Domaines d’application

- **Captage de CO$_2$ en postcombustion :** conception d’absorbeurs et de régénérateurs avec MEA, PZ ou MDEA + PZ, y compris la charge thermique du rebouilleur par la chaleur d’absorption.

- **Élimination du CO$_2$ du gaz naturel et du gaz de synthèse :** solvants MDEA et MDEA + PZ (équilibre seulement ; $\ce{H2S}$ ne fait pas partie de la chimie).

- **Comparaison de solvants :** capacité en $\ce{CO2}$, courbes de pression partielle et chaleur de régénération des cinq solvants.

#### Transport du CO$_2$ (Span-Wagner / PR) {#sec:ccus_transport}

##### Aperçu

Le paquet de propriétés de transport du CO$_2$ fournit des propriétés thermodynamiques et de transport de haute précision pour les courants riches en CO$_2$ dans les applications de pipeline et de transport maritime. Deux régimes d’équation d’état sont utilisés selon la pureté du courant :

- **CO$_2$ pur** ($x_{\ce{CO2}} > 0.9999$) : équation d’état multiparamétrique de Span–Wagner , une formulation de l’énergie libre de Helmholtz à 42 termes qui est la référence standard IUPAC/NIST pour le CO$_2$.

- **CO$_2$ avec impuretés** ($x_{\ce{CO2}} \leq 0.9999$) : équation d’état de Peng–Robinson  avec des paramètres d’interaction binaire propres au transport ($k_{ij}$).

##### Équation d’état de Span–Wagner

L’énergie libre de Helmholtz adimensionnelle s’exprime par


<a id="eq:sw_helmholtz"></a>

\[
\frac{a(\rho,T)}{RT} = \alpha(\delta,\tau) = \alpha^{0}(\delta,\tau) + \alpha^{r}(\delta,\tau)\tag{37}
\]


où $\delta = \rho/\rho_{c}$ et $\tau = T_{c}/T$ sont la masse volumique réduite et l’inverse de la température réduite, avec les paramètres critiques $T_{c} = 304.1282$ K, $P_{c} = 73.773$ bar, $\rho_{c} = 467.6$ kg/m$^{3}$.

La partie résiduelle $\alpha^{r}$ contient 42 termes  : 7 polynomiaux, 27 exponentiels, 5 en cloche gaussienne et 3 termes non analytiques :


<a id="eq:sw_residual"></a>

\[
\begin{multline}
  \alpha^{r}(\delta,\tau) =
    \sum_{i=1}^{7} n_{i}\,\delta^{d_{i}}\,\tau^{t_{i}}
    + \sum_{i=8}^{34} n_{i}\,\delta^{d_{i}}\,\tau^{t_{i}}\,
      e^{-\delta^{c_{i}}} \\
    + \sum_{i=35}^{39} n_{i}\,\delta^{d_{i}}\,\tau^{t_{i}}\,
      e^{-\alpha_{i}(\delta-\varepsilon_{i})^{2} - \beta_{i}(\tau-\gamma_{i})^{2}}
    + \sum_{i=40}^{42} n_{i}\,\Delta^{b_{i}}\,\delta\,\psi
  \tag{38}
\end{multline}
\]


avec $\Delta = \theta^{2} + B_{i}[(\delta-1)^{2}]^{a_{i}}$, $\theta = (1-\tau) + A_{i}[(\delta-1)^{2}]^{1/(2\beta_{i})}$ et $\psi = e^{-C_{i}(\delta-1)^{2} - D_{i}(\tau-1)^{2}}$. Toutes les propriétés thermodynamiques (pression, enthalpie, entropie, capacité calorifique, vitesse du son, coefficient de fugacité) sont obtenues comme dérivées analytiques de $\alpha(\delta,\tau)$. La masse volumique est déterminée par résolution itérative de $P = \rho RT(1 + \delta\,\partial\alpha^{r}/\partial\delta)$.

Le paquet prend la masse volumique, l’enthalpie, l’entropie, la fugacité, les capacités calorifiques et la vitesse du son de Span–Wagner ($\ce{CO2}$ pur) ou de Peng–Robinson avec les $k_{ij}$ de transport (mélanges, $C_{p}$ et $C_{v}$ exacts de l’équation d’état). Pour $\ce{CO2}$ pur, les capacités calorifiques et la vitesse du son concordent avec l’implémentation de référence (CoolProp) à 0.00 % près en 12 points des régions gaz, liquide, dense et proche du point critique ; à 25 °C et 110 bar, le courant affiche $C_{p} = 2.694$ kJ/(kg$\cdot$K), $C_{v} = 0.937$ kJ/(kg$\cdot$K) et $w = 456.4$ m/s, les valeurs du NIST. Pour 95 % de $\ce{CO2}$ avec 5 % de $\ce{N2}$, $C_{p}$ de Peng–Robinson est à 1 à 9 %, $C_{v}$ à 5 à 10 % en dessous et la vitesse du son à 4 % près d’un modèle de mélange multiparamétrique.

##### Propriétés de transport

###### Viscosité

La corrélation de Fenghour–Vesovic–Wakeham  décompose la viscosité en contributions de gaz dilué, de masse volumique initiale et résiduelle :


<a id="eq:co2_visc"></a>

\[
\eta(\rho,T) = \eta_{0}(T) + \Delta\eta_{\mathrm{excess}}(\rho,T)\tag{39}
\]


Valable de 200 à 1500 K, de 0 à 300 MPa, avec une incertitude de $< 5$% sur la majeure partie de la plage.

###### Conductivité thermique

La corrélation de Vesovic et al.  suit une décomposition analogue :


<a id="eq:co2_cond"></a>

\[
\lambda(\rho,T) = \lambda_{0}(T) + \Delta\lambda_{\mathrm{excess}}(\rho,T) + \Delta\lambda_{\mathrm{crit}}(\rho,T)\tag{40}
\]


où $\Delta\lambda_{\mathrm{crit}}$ est l’augmentation critique. Le paquet omet ce terme, de sorte que près du point critique, où il est significatif, la conductivité calculée est trop basse. La viscosité est de même calculée sans augmentation critique.

##### Mode mélange : Peng–Robinson avec $k_{ij}$ de transport {#mode-mélange-pengrobinson-avec-k_ij-de-transport}

Pour les courants de CO$_2$ impurs, l’équation d’état de Peng–Robinson  est utilisée avec des paramètres d’interaction binaire tirés de la littérature pour les impuretés habituelles des pipelines ; l’éditeur du paquet indique la source de chaque paire. Le Tableau [18](#tab:transport_kij) énumère les valeurs de $k_{ij}$ livrées.



<a id="tab:transport_kij"></a>



| Paire                     |  $k_{ij}$ |
|:--------------------------|------------:|
| $\ce{CO2}$–$\ce{N2}$  |  $0.0070$ |
| $\ce{CO2}$–$\ce{O2}$  |  $0.1140$ |
| $\ce{CO2}$–$\ce{Ar}$  |  $0.1150$ |
| $\ce{CO2}$–$\ce{H2S}$ |  $0.0974$ |
| $\ce{CO2}$–$\ce{H2O}$ |  $0.1896$ |
| $\ce{CO2}$–$\ce{SO2}$ |  $0.0440$ |
| $\ce{CO2}$–$\ce{CH4}$ |  $0.0919$ |
| $\ce{CO2}$–$\ce{H2}$  |  $0.0920$ |
| $\ce{CO2}$–$\ce{CO}$  |  $0.0490$ |
| $\ce{CO2}$–$\ce{NO2}$ |  $0.0500$ |
| $\ce{N2}$–$\ce{O2}$   | $-0.0119$ |
| $\ce{N2}$–$\ce{Ar}$   | $-0.0060$ |
| $\ce{N2}$–$\ce{H2}$   | $-0.0200$ |

Tableau 18: Paramètres d’interaction binaire du transport du CO$_2$



##### Domaine de validité et validation {#domaine-de-validité-et-validation-1}

| Propriété | Plage recommandée |
|:---|:---|
| Température | 216–1100 K (plage de validité de Span–Wagner) |
| Pression | 0–800 MPa (Span–Wagner) |
| Pureté en CO$_2$ | $> 90$ % mol pour les applications de pipeline |
| Impuretés | N$_2$, O$_2$, Ar, H$_2$S, H$_2$O, SO$_2$, CH$_4$, H$_2$, CO, NO$_2$ |

Domaine de fonctionnement recommandé pour le paquet de transport du CO$_2$

###### Validation par rapport au NIST

La masse volumique du CO$_2$ pur de Span–Wagner concorde avec les données de référence du NIST WebBook à $< 0.01$% près sur tout le domaine fluide. Points d’essai spécifiques : 228.8 kg/m$^{3}$ à 350 K / 100 bar (supercritique, écart $+0.003$%) ; 938.2 kg/m$^{3}$ à 280 K / 100 bar (liquide, écart $+0.001$%).

###### Domaines d’application

- **Conception de pipelines de CO$_2$ :** calcul de l’enveloppe de phases, propriétés de transport en phase dense, détection diphasique pour l’analyse de sécurité.

- **Trains de compression de CO$_2$ :** calculs de compresseurs isentropiques et polytropiques avec fonctions d’écart de gaz réel.

- **Transport maritime :** propriétés du CO$_2$ liquéfié à basse température et pression moyenne.

- **Évaluation de l’effet des impuretés :** effet de N$_2$, O$_2$, H$_2$S sur le comportement de phases et les propriétés de transport.

#### Stockage du CO$_2$ (Duan–Sun) {#sec:ccus_storage}

##### Aperçu

Le paquet de propriétés de stockage du CO$_2$ décrit $\ce{CO2}$ avec l’eau et les saumures de chlorures aux conditions du stockage géologique : injection dans un aquifère salin, récupération assistée du pétrole par CO$_2$ et chimie des saumures qui mène au piégeage minéral. Les composés apparents sont l’eau, $\ce{CO2}$, les autres gaz, et les ions ou les sels de la saumure. Les ions et les sels sont non volatils et restent dans le liquide.

L’équilibre de phases combine quatre parties :

- $\ce{CO2}$ dans la phase aqueuse d’après le modèle de Duan et Sun , rapporté à une phase de $\ce{CO2}$ saturée en eau calculée avec Peng–Robinson ;

- l’eau d’après IAPWS-IF97 , avec la correction de Poynting et la loi de Raoult sur les particules dissoutes ;

- la phase riche en $\ce{CO2}$ d’après l’équation d’état de Peng–Robinson  avec un $k_{ij}$ $\ce{CO2}$–eau ajusté sur la teneur en eau du modèle de Spycher, Pruess et Ennis-King  ;

- $\ce{H2S}$ et les gaz supercritiques par la loi de Henry.

Le flash est l’algorithme liquide–vapeur standard de DWSIM pour un paquet moléculaire, exécuté sur ces coefficients de fugacité. Un résultat PT avec moins de $10^{-5}$ de vapeur dont l’alimentation se situe en dessous de son point de bulle est renvoyé comme entièrement liquide. Tous les paramètres sont compilés dans le paquet ; il ne lit aucun fichier de données.

##### CO$_2$ dans la phase aqueuse

Duan et Sun  écrivent la solubilité de $\ce{CO2}$ dans une saumure sous la forme


<a id="eq:duansun"></a>

\[
\ln m_{\ce{CO2}} = \ln\!\left(y_{\ce{CO2}}\,\varphi_{\ce{CO2}}\,P\right)
    - \frac{\mu_{\ce{CO2}}^{l(0)}}{RT} - \ln\gamma_{\ce{CO2}}\tag{41}
\]


où $m_{\ce{CO2}}$ est la molalité de $\ce{CO2}$ dissous (mol/kg $\ce{H2O}$), $P$ est en bar, $\mu^{l(0)}/RT$ est le potentiel chimique standard de $\ce{CO2}$ dissous (une fonction à 11 termes de $T$ et $P$ ajustée par Duan et Sun sur des données de solubilité), et $\gamma_{\ce{CO2}}$ est le coefficient d’activité de $\ce{CO2}$ dissous sur l’échelle molale, d’après leur Éq. 9 :


<a id="eq:duansun_gamma"></a>

\[
\ln\gamma_{\ce{CO2}} = 2\lambda\left(m_{\ce{Na+}} + m_{\ce{K+}}
      + 2m_{\ce{Ca^{2+}}} + 2m_{\ce{Mg^{2+}}}\right)
    + \zeta\,m_{\ce{Cl-}}\left(m_{\ce{Na+}} + m_{\ce{K+}}
      + m_{\ce{Ca^{2+}}} + m_{\ce{Mg^{2+}}}\right)
    - 0.07\,m_{\ce{SO4^{2-}}}\tag{42}
\]


avec $\lambda$ et $\zeta$ les paramètres d’interaction $\ce{CO2}$–$\ce{Na+}$ et $\ce{CO2}$–$\ce{Na+}$–$\ce{Cl-}$, fonctions de $T$ et $P$ de même forme. Les ions extérieurs à ces classes sont triés par charge : un cation monovalent compte comme $\ce{Na+}$, un cation divalent comme $\ce{Ca^{2+}}$, un cation de charge $z > 2$ comme $z$ $\ce{Na+}$, un anion divalent comme $\ce{SO4^{2-}}$ et tout autre anion comme $|z|$ $\ce{Cl-}$.

Duan et Sun ont ajusté $\mu^{l(0)}/RT$ avec la phase $\ce{CO2}$ prise comme $\ce{CO2}$ pur dilué par de l’eau à sa pression de vapeur, $y_{\ce{CO2}} =
(P - P_{w}^{\mathrm{sat}})/P$, et avec le coefficient de fugacité de $\ce{CO2}$ pur tiré de l’équation d’état de Duan, Møller et Weare . La teneur réelle en eau d’une phase de $\ce{CO2}$ aux conditions du réservoir vaut plusieurs fois $P_{w}^{\mathrm{sat}}/P$, et Peng–Robinson donne à $\ce{CO2}$ un coefficient de fugacité qui lui est propre. Le paquet écrit donc la fugacité du liquide de $\ce{CO2}$ comme


<a id="eq:storage_fco2"></a>

\[
f_{\ce{CO2}}^{L} = m_{\ce{CO2}}\,\gamma_{\ce{CO2}}\,
    \exp\!\left(\frac{\mu_{\ce{CO2}}^{l(0)}}{RT}\right) C(T,P),
  \qquad
  C(T,P) = \frac{f_{\ce{CO2}}^{\mathrm{PR}}(T,P)}
               {(P - P_{w}^{\mathrm{sat}})\,\varphi_{\ce{CO2}}^{\mathrm{Duan}}(T,P)}\tag{43}
\]


où $f_{\ce{CO2}}^{\mathrm{PR}}$ est la fugacité de $\ce{CO2}$ dans une phase de $\ce{CO2}$ saturée en eau, calculée avec la phase de Peng–Robinson propre au paquet sur de l’eau pure. Sous une phase de $\ce{CO2}$, le flash renvoie alors la solubilité de Duan–Sun (à 0.25 % près dans l’eau pure), et $C$ tend vers un à la limite du gaz parfait. Le coefficient de fugacité que le flash utilise est $\varphi_{\ce{CO2}}^{L} = f_{\ce{CO2}}^{L}/(x_{\ce{CO2}}P)$, avec $x_{\ce{CO2}}$ la fraction molaire apparente. Un liquide qui ne contient pas d’eau ($\ce{CO2}$ dense) prend la fugacité de $\ce{CO2}$ pur de l’équation d’état de Span–Wagner .

##### Eau

La fugacité de l’eau dans le liquide est


<a id="eq:storage_fw"></a>

\[
f_{\ce{H2O}}^{L} = a_{w}\,P_{w}^{\mathrm{sat}}\,\varphi_{w}^{\mathrm{sat}}
    \exp\!\left[\frac{V_{w}\,(P - P_{w}^{\mathrm{sat}})}{RT}\right],
  \qquad
  a_{w} = \frac{1}{1 + M_{w}\sum_{i} m_{i}}\tag{44}
\]


avec $P_{w}^{\mathrm{sat}}$ et le volume du liquide $V_{w}$ tirés de IAPWS-IF97 , $\varphi_{w}^{\mathrm{sat}}$ tiré de l’équation d’état de la vapeur à saturation, et la somme portant sur chaque particule dissoute (les ions d’un sel comptés séparément, $\ce{CO2}$ dissous et les autres solutés). Le coefficient de fugacité est $\varphi_{\ce{H2O}}^{L} =
f_{\ce{H2O}}^{L}/(x_{\ce{H2O}}P)$, de sorte que la dilution de l’eau par les solutés est comptée une seule fois. La loi de Raoult ne comporte pas de coefficient osmotique : la pression de vapeur de l’eau sur 3.6 mol/kg de NaCl ressort 2.2 % trop haute (Tableau [24](#tab:storage_brine_vapour_pressure)).

##### Phase riche en CO$_2$

La vapeur, ou la phase dense riche en $\ce{CO2}$, suit Peng–Robinson sur les composés moléculaires. Le paramètre binaire $k_{ij} = 0.193$ $\ce{CO2}$–eau a été ajusté sur la teneur en eau de la phase de $\ce{CO2}$ donnée par Spycher, Pruess et Ennis-King  de 288 à 373 K et de 75 à 500 bar (écart moyen de 2.6 %) ; avec $k_{ij} = 0$, la teneur en eau était trois à quatre fois trop élevée en dessous de 310 K. La racine d’énergie de Gibbs la plus basse est retenue, sauf pour une phase riche en eau, qui reste sur la racine vapeur : en dessous de la température critique de $\ce{CO2}$ et au-dessus de sa pression de vapeur, la phase riche en $\ce{CO2}$ est un liquide, et sa racine vapeur serait un état métastable avec une fugacité environ 50 % trop élevée. L’enthalpie et l’entropie résiduelles de cette phase proviennent des mêmes fugacités de Peng–Robinson.

##### Masse volumique du liquide

La masse volumique d’un liquide aqueux est calculée par kilogramme d’eau :


<a id="eq:storage_density"></a>

\[
V = \frac{1}{\rho_{w}(T,P)} + \sum_{s} m_{s}\,V_{\varphi,s}(T,P,m^{*})
      + m_{\ce{CO2}}\,V_{\varphi,\ce{CO2}}(T,P),
  \qquad
  \rho = \frac{1 + \sum_{s} m_{s}M_{s} + m_{\ce{CO2}}M_{\ce{CO2}}}{V}\tag{45}
\]


où $\rho_{w}$ est la masse volumique IAPWS-IF97 de l’eau. La saumure est prise comme les chlorures de ses cations (règle de Young), chaque volume molaire apparent $V_{\varphi,s}$ étant évalué à la force ionique de toute la saumure. Les volumes molaires apparents de NaCl, KCl, $\ce{CaCl2}$ et $\ce{MgCl2}$ sont des polynômes à 13 termes en $T$, $P$ et $\sqrt{m}$ ajustés sur les masses volumiques de Al Ghafri, Maitland et Trusler  (283 à 473 K, jusqu’à 68 MPa et 6 mol/kg). Le volume molaire apparent de $\ce{CO2}$ dissous est ajusté sur McBride-Wright, Maitland et Trusler  (274 à 449 K, jusqu’à 70 MPa). Les autres ions sont ramenés par leur charge : un cation monovalent autre que $\ce{Na+}$ et $\ce{K+}$ compte comme $\ce{Na+}$, un divalent comme $\ce{Ca^{2+}}$, un trivalent comme trois $\ce{Na+}$ ; un anion autre que $\ce{Cl-}$ est pris comme les chlorures de sa charge avec sa propre masse. Dans $V_{\varphi}$, la température, la pression et la molalité sont limitées aux plages ajustées. Les autres solutés moléculaires ajoutent leur propre volume molaire liquide.

##### Enthalpie et chaleur de dissolution

$\ce{CO2}$ dissous se place sur sa référence de gaz parfait, plus son enthalpie molaire partielle de dissolution tirée de la pente en température du potentiel chimique de Duan–Sun :


<a id="eq:storage_hsol"></a>

\[
\bar{H}_{\ce{CO2}} - H_{\ce{CO2}}^{\mathrm{ig}} = -RT^{2}
    \left[\frac{\partial}{\partial T}\left(\frac{\mu_{\ce{CO2}}^{l(0)}}{RT}
      + \ln\gamma_{\ce{CO2}}\right)\right]_{P,m}\tag{46}
\]


Le reste du liquide prend l’enthalpie des paquets d’électrolytes (gaz parfait moins la chaleur de vaporisation). L’enthalpie d’excès de la saumure est une option, désactivée par défaut : lorsqu’elle est activée, $H^{E} = -RT^{2}\sum_{i}x_{i}\,\partial\ln\gamma_{i}/\partial T$ provient du modèle NRTL d’électrolytes sur les espèces vraies (l’eau, les ions des sels et les gaz dissous), avec chaque paire cation–anion sur des paramètres de NaCl dont les termes d’enthalpie ont été ajustés sur l’enthalpie molaire apparente relative des solutions de NaCl de Pitzer, Peiper et Busey  (écart quadratique moyen de 119 J/mol à 25 °C, 151 à 60 °C et 169 à 100 °C). Seul NaCl est validé, et KCl est à 260 J/mol près des données de Parker  jusqu’à 2.5 mol/kg. Lorsque l’option est activée, la capacité calorifique de la saumure s’écarte de la valeur mesurée (5 mol/kg de NaCl à 20 °C : 3.550 contre 3.345 kJ/(kg$\cdot$K), 3.197 avec l’option désactivée), ce qui explique qu’elle reste désactivée. La vapeur est le gaz parfait plus l’enthalpie résiduelle de ses fugacités de Peng–Robinson. Un liquide sans eau ($\ce{CO2}$ dense qu’un flash qualifie de liquide) prend l’enthalpie de l’équation d’état de la vapeur, de sorte que son étiquette ne change pas son enthalpie.

##### pH et spéciation des carbonates

Le pH et la force ionique d’un liquide proviennent d’une spéciation des carbonates à son carbone dissous total. Les première et seconde constantes de dissociation de l’acide carbonique et le produit ionique de l’eau sont ceux d’Edwards et al.  ; le bilan de charge avec les ions forts de la saumure fixe $m_{\ce{H+}}$. Les ions prennent des coefficients d’activité de Davies ,


<a id="eq:storage_davies"></a>

\[
\log_{10}\gamma_{i} = -A\,z_{i}^{2}\left(\frac{\sqrt{I}}{1 + \sqrt{I}}
    - 0.3\,I\right),
  \qquad A = 0.51,\tag{47}
\]


$\ce{CO2}$ dissous prend le coefficient de Duan–Sun de l’Éq. [42](#eq:duansun_gamma), et l’activité de l’eau est celle de l’Éq. [44](#eq:storage_fw). Le pH est $-\log_{10}(\gamma_{\ce{H+}}
m_{\ce{H+}})$. L’équation de Davies perd en précision au-dessus d’une force ionique d’environ 0.5 mol/kg, de sorte que le pH des saumures concentrées est indicatif.

##### Piégeage minéral

Le paquet indique l’indice de saturation des minéraux carbonatés dans la saumure,


<a id="eq:storage_si"></a>

\[
\mathrm{SI} = \log_{10}\frac{\mathrm{IAP}}{K_{sp}(T)}\tag{48}
\]


où IAP est le produit d’activité ionique issu de la spéciation (coefficients de Davies). $\mathrm{SI} > 0$ signifie que la saumure est sursaturée et que le minéral peut précipiter ; $\mathrm{SI} < 0$ signifie qu’il peut se dissoudre. Les produits de solubilité sont écrits sur la base de $\ce{CO3^{2-}}$ :


\[
\begin{alignat}
{2}
  $\ce{CaCO3}$             &\;$\ce{<=>}$\; $\ce{Ca^{2+} + CO3^{2-}}$
    &&\qquad \text{calcite~[Plummer1982]} \\
  $\ce{MgCO3}$             &\;$\ce{<=>}$\; $\ce{Mg^{2+} + CO3^{2-}}$
    &&\qquad \text{magnesite~[Benezeth2011]} \\
  $\ce{FeCO3}$             &\;$\ce{<=>}$\; $\ce{Fe^{2+} + CO3^{2-}}$
    &&\qquad \text{siderite~[Benezeth2009]} \\
  $\ce{CaMg(CO3)2}$        &\;$\ce{<=>}$\; $\ce{Ca^{2+} + Mg^{2+} + 2 CO3^{2-}}$
    &&\qquad \text{dolomite~[Benezeth2018]} \\
  $\ce{NaAlCO3(OH)2}$      &\;$\ce{<=>}$\; $\ce{Na+ + Al^{3+} + CO3^{2-} + 2 OH-}$
    &&\qquad \text{dawsonite~[ParkhurstAppelo2013]}
\end{alignat}
\]


avec $\log_{10}K_{sp} = a + bT + c/T + d\log_{10}T + eT^{2} + f/T^{2}$. La calcite suit Plummer et Busenberg  (0 à 90 °C), la magnésite, la sidérite et la dolomite les mesures de Benezeth et al. (50 à 200, 25 à 250 et 50 à 253 °C), et la dawsonite la base de données `llnl.dat` de PHREEQC , ramenée à cette base avec la seconde constante de dissociation de l’acide carbonique de Plummer et Busenberg et le produit ionique de l’eau de `llnl.dat`. En dehors de ces plages, les corrélations sont extrapolées. Le paquet ne contient aucune espèce d’aluminium, de sorte que la dawsonite a un produit de solubilité mais pas d’indice de saturation. Le Tableau [25](#tab:storage_ksp) compare les corrélations à `llnl.dat`.

##### Domaine de validité et limites



<a id="tab:storage_envelope"></a>



| Propriété | Plage recommandée |
|:---|:---|
| Température | 273–533 K (Duan–Sun) ; masses volumiques ajustées sur 283–473 K |
| Pression | jusqu’à 2000 bar (Duan–Sun) ; masses volumiques ajustées jusqu’à 700 bar |
| Salinité | NaCl jusqu’à environ 6 mol/kg ; voir les limites pour KCl, $\ce{CaCl2}$, $\ce{MgCl2}$ |
| Teneur en CO$_2$ | de traces à la saturation |
| Minéraux | calcite, magnésite, sidérite, dolomite (dawsonite : $K_{sp}$ seulement) |

Tableau 19: Domaine de fonctionnement recommandé pour le paquet de stockage du CO$_2$



- Duan et Sun comptent $\ce{K+}$ comme $\ce{Na+}$ et $\ce{Mg^{2+}}$ comme $\ce{Ca^{2+}}$ (Éq. [42](#eq:duansun_gamma)). Dans les saumures de KCl, $\ce{CaCl2}$ et $\ce{MgCl2}$, le modèle relargue davantage de $\ce{CO2}$ que mesuré, surtout à haute molalité et à basse température : en moyenne 18 % de moins dans KCl, 11 % dans $\ce{CaCl2}$ et 10 % dans $\ce{MgCl2}$ (Tableau [20](#tab:storage_co2_solubility)), et jusqu’à 24 % à 6 mol/kg de $\ce{CaCl2}$ et 15 % à 5 mol/kg de $\ce{MgCl2}$.

- Le flash ne forme pas de phase de sel solide. À 473 K et 1 bar, une saumure peut s’assécher complètement, et le paquet ne fait pas précipiter le sel.

- La teneur en eau de la phase de $\ce{CO2}$ suit Spycher et Pruess et les points de rosée de Kim et al.  ; les données Raman de Wang et al.  se situent bien au-dessus des deux (Tableau [23](#tab:storage_water_in_co2)).

- Le pH et les indices de saturation utilisent des coefficients d’activité de Davies et sont indicatifs au-dessus d’une force ionique d’environ 0.5 mol/kg.

##### Validation

Les Tableaux [20](#tab:storage_co2_solubility) à [25](#tab:storage_ksp) comparent le paquet aux données expérimentales. Ils ont été produits par le script `validate.py` du dossier d’ajustement du code source du paquet (`Storage/Fitting`), qui exécute environ 3000 flashs du paquet livré, un ou plusieurs par point de données ; le même dossier contient les fichiers de données avec leurs citations et leurs DOI, les scripts d’ajustement et les résultats point par point. Dans la colonne *Usage*, *ajusté* signifie que les paramètres ont été régressés sur le jeu de données et *contrôle* signifie qu’il a seulement été comparé. Aucun paramètre n’a été ajusté sur les données de solubilité du $\ce{CO2}$ : les paramètres de Duan–Sun sont ceux qui ont été publiés. Les jeux de données de Song et al., Hebach et al., Kim et al. et Nasirzadeh et al. n’ont été utilisés dans aucun ajustement.

Le jeu de NaCl de Mohammadian et al. s’éloigne beaucoup des autres jeux de NaCl (24 % au-dessus du modèle en moyenne et jusqu’à 240 % sur des points isolés, contre 1.5 à 5 % pour les autres) et est écarté du total de NaCl. Sont également écartés : les points de McBride-Wright et al. à 100 MPa (l’ajustement s’arrête à 70 MPa), les points de Kamps et al. sans $\ce{CO2}$, les jeux de KI et de $\ce{AlCl3}$ d’Al Ghafri et al., et le jeu 5 de Song et al., qui répète les points sans $\ce{CO2}$ des jeux 1 à 4 et est utilisé une fois comme vérification de la saumure.

Les noms courts des tableaux renvoient aux sources suivantes. Solubilité du $\ce{CO2}$ : Messabeb 2016 , Koschel 2006 , Qin 2008 , Lucile 2012 , Tong 2013 , Messabeb 2017 , Wang 2019 , Mohammadian 2015 , Carvalho 2015 , Guo 2016 , Kamps 2007 . Masse volumique : Al Ghafri 2012 , Song 2013 , McBride-Wright 2015 , Hebach 2004 . Chaleur de dissolution : Koschel 2006 . Eau dans la phase de $\ce{CO2}$ : Kim 2012 , Wang 2018 . Pression de vapeur de la saumure : Nasirzadeh 2004 .



<a id="tab:storage_co2_solubility"></a>



| Système | Source | Usage | $n$ | AAD (%) | Biais (%) | Max (%) |
|:---|:---|:---|---:|---:|---:|---:|
| Eau | Messabeb 2016 | contrôle | $4$ | $1.6$ | $-1.6$ | $2.8$ |
| Eau | Koschel 2006 | contrôle | $8$ | $2.5$ | $+1.1$ | $5.4$ |
| Eau | Qin 2008 | contrôle | $7$ | $4.1$ | $-4.1$ | $8.4$ |
| Eau | Lucile 2012 | contrôle | $30$ | $3.0$ | $-0.8$ | $8.4$ |
| Eau | Tong 2013 | contrôle | $5$ | $0.1$ | $0.0$ | $0.2$ |
| Eau | Messabeb 2017 | contrôle | $8$ | $2.5$ | $-2.5$ | $3.8$ |
| Eau | Wang 2019 | contrôle | $198$ | $1.6$ | $-0.7$ | $5.4$ |
| Eau | Mohammadian 2015 | contrôle | $20$ | $1.0$ | $+0.7$ | $4.1$ |
| Eau | Carvalho 2015 | contrôle | $66$ | $6.3$ | $-2.5$ | $30.8$ |
| Eau | Tous les jeux | contrôle | $346$ | $2.6$ | $-1.0$ | $30.8$ |
| NaCl | Messabeb 2016 | contrôle | $36$ | $3.7$ | $-3.2$ | $10.2$ |
| NaCl | Koschel 2006 | contrôle | $14$ | $5.1$ | $-0.9$ | $13.7$ |
| NaCl | Wang 2019 | contrôle | $306$ | $1.5$ | $-0.4$ | $7.7$ |
| NaCl | Mohammadian 2015 (hors du total) | contrôle | $49$ | $24.2$ | $+24.2$ | $237.8$ |
| NaCl | Carvalho 2015 | contrôle | $44$ | $5.2$ | $-3.3$ | $13.8$ |
| NaCl | Guo 2016 | contrôle | $180$ | $3.3$ | $-1.4$ | $11.0$ |
| NaCl | Tous les jeux | contrôle | $580$ | $2.6$ | $-1.1$ | $13.8$ |
| KCl | Kamps 2007 | contrôle | $98$ | $17.6$ | $-17.6$ | $35.6$ |
| CaCl$_2$ | Tong 2013 | contrôle | $36$ | $8.3$ | $-7.9$ | $24.8$ |
| CaCl$_2$ | Messabeb 2017 | contrôle | $36$ | $14.0$ | $-13.9$ | $39.7$ |
| CaCl$_2$ | Tous les jeux | contrôle | $72$ | $11.1$ | $-10.9$ | $39.7$ |
| MgCl$_2$ | Tong 2013 | contrôle | $39$ | $10.2$ | $-9.3$ | $33.5$ |

Tableau 20: Solubilité du CO$_2$ dans l’eau et les saumures de chlorures : flash du paquet de stockage du CO$_2$ comparé aux données expérimentales (écart 100 (calc/exp - 1)). Aucun paramètre du paquet n’a été ajusté sur ces données.



Mohammadian 2015 (NaCl) s’éloigne beaucoup des autres jeux de NaCl et est écarté du total de NaCl. Duan et Sun comptent K+ comme Na+ et Mg2+ comme Ca2+ (leur Éq. 9) : le modèle relargue davantage de CO$_2$ que mesuré dans les saumures de KCl, CaCl$_2$ et MgCl$_2$, surtout à haute molalité et à basse température.



<a id="tab:storage_density"></a>



| Liquide | Source | Usage | $n$ | AAD (kg/m$^3$) | Biais (kg/m$^3$) | Max (kg/m$^3$) |
|:---|:---|:---|---:|---:|---:|---:|
| Saumure de NaCl | Al Ghafri 2012 | ajusté | $189$ | $0.39$ | $-0.01$ | $2.10$ |
| Saumure de KCl | Al Ghafri 2012 | ajusté | $189$ | $0.37$ | $0.00$ | $1.84$ |
| Saumure de CaCl$_2$ | Al Ghafri 2012 | ajusté | $197$ | $0.63$ | $-0.02$ | $3.10$ |
| Saumure de MgCl$_2$ | Al Ghafri 2012 | ajusté | $204$ | $0.65$ | $0.00$ | $3.30$ |
| Saumure de NaCl+KCl | Al Ghafri 2012 | contrôle | $260$ | $0.45$ | $-0.33$ | $2.44$ |
| Saumure de NaCl | Song 2013 | contrôle | $100$ | $1.36$ | $-0.39$ | $3.83$ |
| CO$_2$ + eau | McBride-Wright 2015 | ajusté | $74$ | $0.21$ | $-0.04$ | $0.66$ |
| CO$_2$ + saumure de NaCl | Song 2013 | contrôle | $300$ | $1.59$ | $-1.46$ | $4.61$ |
| Eau saturée en CO$_2$ | Hebach 2004 | contrôle | $205$ | $1.01$ | $-0.63$ | $2.14$ |

Tableau 21: Masse volumique du liquide des saumures et des solutions de CO$_2$ : paquet de stockage du CO$_2$ comparé aux données expérimentales (écart calc - exp).





<a id="tab:storage_heat_of_solution"></a>



| Solvant       | $T$   | Usage    |  $n$ | AAD (kJ/mol) | Biais (kJ/mol) | Max (kJ/mol) |
|:--------------|:--------|:---------|-------:|-------------:|---------------:|-------------:|
| Eau           | 323.1 K | contrôle |  $5$ |     $0.33$ |      $+0.05$ |     $0.54$ |
| NaCl 1 mol/kg | 323.1 K | contrôle |  $4$ |     $0.41$ |      $+0.41$ |     $1.23$ |
| NaCl 3 mol/kg | 323.1 K | contrôle |  $4$ |     $0.12$ |      $-0.10$ |     $0.22$ |
| Eau           | 373.1 K | contrôle |  $3$ |     $0.30$ |      $+0.30$ |     $0.49$ |
| NaCl 1 mol/kg | 373.1 K | contrôle |  $3$ |     $0.40$ |      $+0.40$ |     $0.57$ |
| NaCl 3 mol/kg | 373.1 K | contrôle |  $3$ |     $0.23$ |      $+0.23$ |     $0.33$ |
| Tous          |         | contrôle | $22$ |     $0.30$ |      $+0.20$ |     $1.23$ |

Tableau 22: Chaleur de dissolution du CO$_2$ dans l’eau et dans la saumure de NaCl à dilution infinie : paquet de stockage du CO$_2$ (mélangeur et réchauffeur ramenant à la température de l’alimentation) comparé à Koschel et al. (2006), pris comme la moyenne $H_{mix}/x$(CO$_2$) des trois points les plus dilués de chaque isotherme et de chaque isobare (écart calc - exp).





<a id="tab:storage_water_in_co2"></a>



| Source    | Usage    |  $n$ |  AAD (%) | Biais (%) |  Max (%) |
|:----------|:---------|-------:|---------:|----------:|---------:|
| Kim 2012  | contrôle | $25$ |  $7.3$ |  $-7.3$ | $12.1$ |
| Wang 2018 | contrôle | $45$ | $34.1$ | $-34.1$ | $48.0$ |

Tableau 23: Teneur en eau de la phase riche en CO$_2$ au-dessus de l’eau : flash du paquet de stockage du CO$_2$ comparé aux données expérimentales (écart 100 (calc/exp - 1)). Le kij CO$_2$–eau de 0.193 a été ajusté sur la corrélation de Spycher, Pruess et Ennis-King (2003), et non sur ces données.



Kim 2012 : températures de rosée à 8.1, 10.1 et 20.1 MPa, 283 à 312 K. Wang 2018 : Raman in situ, 313 à 473 K, 10 à 50 MPa.



<a id="tab:storage_brine_vapour_pressure"></a>



| Saumure            | Usage    |  $n$ | AAD (%) | Biais (%) | Max (%) |
|:-------------------|:---------|-------:|--------:|----------:|--------:|
| NaCl 1.0684 mol/kg | contrôle | $14$ | $0.1$ |   $0.0$ | $0.4$ |
| NaCl 2.195 mol/kg  | contrôle | $14$ | $0.4$ |  $+0.4$ | $0.6$ |
| NaCl 3.5714 mol/kg | contrôle | $14$ | $2.2$ |  $+2.2$ | $2.6$ |
| Tous               | contrôle | $42$ | $0.9$ |  $+0.9$ | $2.6$ |

Tableau 24: Pression de vapeur de l’eau sur une saumure de NaCl, 298 à 363 K : pression de bulle de la saumure avec le paquet de stockage du CO$_2$ comparée à Nasirzadeh et al. (2004) (écart 100 (calc/exp - 1)).



Le paquet applique la loi de Raoult aux ions dissous (sans coefficient osmotique).



<a id="tab:storage_ksp"></a>



| Minéral | Source | Plage ($^\circ$C) | 0 $^\circ$C | 25 $^\circ$C | 50 $^\circ$C | 100 $^\circ$C | 150 $^\circ$C |
|:---|:---|:---|---:|---:|---:|---:|---:|
| Calcite | Plummer et Busenberg 1982 | 0 à 90 | $-8.38$ | $-8.48$ | $-8.66$ | ($-9.27$) | ($-10.16$) |
|  | llnl.dat (PHREEQC) | 0 à 300 | $-8.37$ | $-8.53$ | $-8.73$ | $-9.28$ | $-10.06$ |
| Magnésite | Benezeth et al. 2011 | 50 à 200 | ($-7.40$) | ($-7.80$) | $-8.26$ | $-9.35$ | $-10.57$ |
|  | llnl.dat (PHREEQC) | 0 à 300 | $-7.62$ | $-8.08$ | $-8.53$ | $-9.46$ | $-10.51$ |
| Sidérite | Benezeth et al. 2009 | 25 à 250 | ($-10.73$) | $-10.90$ | $-11.18$ | $-11.93$ | $-12.81$ |
|  | llnl.dat (PHREEQC) | 0 à 300 | $-10.30$ | $-10.57$ | $-10.86$ | $-11.55$ | $-12.43$ |
| Dolomite | Benezeth et al. 2018 | 50 à 253 | ($-16.77$) | ($-17.19$) | $-17.82$ | $-19.52$ | $-21.63$ |
|  | llnl.dat (PHREEQC) | 0 à 300 | $-17.78$ | $-18.23$ | $-18.74$ | $-20.01$ | $-21.66$ |
| Dawsonite | llnl.dat, K2 de Plummer et Busenberg | 0 à 200 | $-34.91$ | $-34.02$ | $-33.42$ | $-32.91$ | $-33.10$ |
|  | llnl.dat (PHREEQC) | 0 à 200 | $-34.89$ | $-34.04$ | $-33.44$ | $-32.83$ | $-32.89$ |

Tableau 25: Produits de solubilité des minéraux carbonatés, $\log_{10} K_{sp}$ sur la base de CO$_3^{2-}$ (MineralTrapping.cs), avec la base de données LLNL de PHREEQC ramenée à la même base pour la comparaison. Les valeurs entre parenthèses se situent hors de la plage de température de la source.



La première ligne de chaque minéral est le paquet. Les valeurs de llnl.dat sont ramenées à la base de CO$_3^{2-}$ avec K2 et Kw de llnl.dat ; la dawsonite du paquet prend K2 de Plummer et Busenberg (1982). Dolomite comparée aux 14 constantes mesurées de Benezeth et al. (2018), Tableau 6 : écart moyen 0.35, biais -0.02, maximum 1.03 unité logarithmique.

###### Domaines d’application

- **Injection dans un aquifère salin :** solubilité de $\ce{CO2}$, masse volumique de la saumure et teneur en eau de la phase de $\ce{CO2}$ à la $T$, la $P$ et la salinité du réservoir.

- **Récupération assistée du pétrole par CO$_2$ et puits d’injection :** comportement de phases $\ce{CO2}$–saumure et chaleur de dissolution dans le bilan énergétique.

- **Stockage à long terme :** indices de saturation des minéraux carbonatés comme crible du piégeage minéral (équilibre seulement ; sans cinétique de précipitation).

- **Intégrité des puits :** pH et chimie des carbonates de la saumure près du puits.

#### PC-SAFT pour les polymères {#sec:pcsaft_polymers}

##### Aperçu

L’équation d’état SAFT à chaîne perturbée  écrit l’énergie de Helmholtz résiduelle d’un mélange comme la somme d’une référence de chaîne dure, d’une contribution de dispersion et, pour les espèces à liaison hydrogène, d’un terme d’association  :


<a id="eq:pcsaft_ares"></a>

\[
\tilde{a}^{\mathrm{res}} = \tilde{a}^{\mathrm{hc}} + \tilde{a}^{\mathrm{disp}}
    + \tilde{a}^{\mathrm{assoc}}\tag{49}
\]


où chaque molécule est une chaîne de $m$ sphères tangentes de diamètre $\sigma$ et d’énergie de dispersion $\varepsilon/k$. DWSIM étend le modèle aux polymères en faisant dépendre le nombre de segments de la masse molaire, en ajoutant des protections numériques qui maintiennent la solution stable aux très grands nombres de segments d’une macromolécule, en amorçant le flash liquide–liquide de sorte qu’une solution de polymère se démixe sans estimation manuelle, et en fournissant des propriétés de transport pour les phases contenant des polymères. Le traitement des polymères suit Tumakaka et al.  et les travaux sur les paramètres de Tihic et al.  et de Kontogeorgis et Folas .

##### Nombre de segments et paramètres des composés purs

Un polymère de masse molaire moyenne en nombre $M_n$ est une chaîne dont le nombre de segments croît linéairement avec la masse molaire. DWSIM enregistre un rapport spécifique à la masse molaire $(m/M)$ par unité de répétition et calcule


<a id="eq:pcsaft_msegment"></a>

\[
m = \left(\frac{m}{M}\right) M_n\tag{50}
\]


de sorte qu’une seule ligne de paramètres couvre toute longueur de chaîne ; les petites molécules conservent leur $m$ absolu tabulé. Seuls trois paramètres de composé pur sont nécessaires par polymère : le rapport $(m/M)$ et la taille de segment $\sigma$ et l’énergie $\varepsilon/k$, tous rapportés à l’unité de répétition. Le Tableau [26](#tab:pcsaft_polymers) énumère les polymères intégrés. Les constantes critiques du pseudo-composé injecté ne servent qu’à amorcer les estimations initiales ; la fugacité PC-SAFT utilise exclusivement $(m/M)$, $\sigma$ et $\varepsilon/k$.



<a id="tab:pcsaft_polymers"></a>



| Polymère | $m/M$ (mol/g) | $\sigma$ (Å) | $\varepsilon/k$ (K) | Association |
|:---|:--:|:--:|:--:|:---|
| Polyéthylène (HDPE) | 0.0263 | 4.0217 | 252.0 | aucune |
| Polyéthylène (LDPE) | 0.0263 | 4.0217 | 249.5 | aucune |
| Polypropylène | 0.02305 | 4.1000 | 217.0 | aucune |
| Polybutène | 0.0140 | 4.2000 | 230.0 | aucune |
| Polyisobutène | 0.02350 | 4.1000 | 265.5 | aucune |
| Polystyrène | 0.0190 | 4.1071 | 267.0 | aucune |
| Poly(acétate de vinyle) | 0.03211 | 3.3972 | 204.65 | aucune |
| Polydiméthylsiloxane | 0.0324 | 3.5310 | 204.9 | aucune |
| Poly(méthacrylate de n-butyle) | 0.0241 | 3.8840 | 264.7 | aucune |
| Polybutadiène | 0.0245 | 4.0970 | 288.84 | aucune |
| Poly($\alpha$-méthylstyrène) | 0.0204 | 4.2040 | 354.05 | aucune |
| Poly(méthacrylate de méthyle) | 0.0270 | 3.5530 | 264.60 | aucune |
| Poly(acrylate de méthyle) | 0.0292 | 3.5110 | 268.3 | aucune |
| Poly(éthylène glycol) | 0.0192 | 4.0890 | 322.2 | 4C/éther |

Tableau 26: Paramètres PC-SAFT des polymères intégrés (par unité de répétition)



Pour la plupart des polymères, $\sigma$ et $\varepsilon/k$ sont pris égaux aux valeurs asymptotiques de haute masse molaire, ce qui est exact dans le domaine macromoléculaire. Pour les glycols, $\sigma$ et $\varepsilon/k$ dépendent réellement de la masse molaire, de sorte que le domaine des oligomères exige des paramètres spécifiques à la masse molaire plutôt que la ligne unique livrée.

##### Association avec multiplicité des sites

Pour un polymère à liaison hydrogène, le terme d’association utilise le modèle de sites de Chapman et de Huang–Radosz . La force d’association entre le site $A$ de la molécule $i$ et le site $B$ de la molécule $j$ est


<a id="eq:pcsaft_delta"></a>

\[
\Delta^{A_i B_j} = d_{ij}^{3}\, g_{ij}^{\mathrm{hs}}\, \kappa^{A_i B_j}
    \left[ \exp\!\left(\frac{\varepsilon^{A_i B_j}}{kT}\right) - 1 \right]\tag{51}
\]


où $\kappa$ et $\varepsilon$ sont le volume et l’énergie d’association, et $g_{ij}^{\mathrm{hs}}$ la fonction de distribution radiale des sphères dures. Les associations croisées entre espèces différentes utilisent les règles de combinaison standard, $\varepsilon^{A_i B_j} = \tfrac{1}{2}(\varepsilon^{A_i}+\varepsilon^{B_j})$ et une moyenne géométrique $\kappa$ pondérée par les tailles de segments.

La fraction $X^{A_i}$ des sites de type $A$ de la molécule $i$ qui ne sont *pas* liés découle du bilan d’action de masse


<a id="eq:pcsaft_xa"></a>

\[
X^{A_i} = \left[ 1 + \sum_{j} \rho\, x_j \sum_{B_j}
    n_{B_j}\, X^{B_j}\, \Delta^{A_i B_j} \right]^{-1}\tag{52}
\]


où $\rho$ est la densité en nombre, $x_j$ la fraction molaire, et $n_{B_j}$ la *multiplicité* du type de site $B$, c’est-à-dire le nombre de sites identiques de ce type que porte chaque molécule. La contribution de l’association à l’énergie de Helmholtz est alors


<a id="eq:pcsaft_aassoc"></a>

\[
\tilde{a}^{\mathrm{assoc}} = \sum_i x_i \sum_{A_i} n_{A_i}
    \left[ \ln X^{A_i} - \frac{X^{A_i}}{2} + \frac{1}{2} \right] .\tag{53}
\]


La multiplicité $n$ permet à un seul type de site donneur et à un seul type de site accepteur de représenter de nombreux sites identiques, ce qui rend une longue chaîne associante traitable : sans elle, une molécule portant des centaines de sites de liaison exigerait un système de fractions de sites tout aussi grand. Trois schémas sont pris en charge : *2B* (un donneur et un accepteur), *4C* (deux donneurs et deux accepteurs), et *4C/éther*, le modèle du poly(éthylène glycol) de Kontogeorgis et Folas . Dans le schéma 4C/éther, les deux groupes hydroxyle terminaux donnent deux sites donneurs et deux sites accepteurs, et chaque oxygène d’éther le long de la chaîne principale ajoute un site accepteur, leur nombre croissant avec la masse molaire selon


<a id="eq:peg_ether"></a>

\[
N_{\mathrm{ether}} = 0.022\, M_n - 1.409 .\tag{54}
\]


Le poly(éthylène glycol) est donc représenté avec deux sites donneurs et $2 + N_{\mathrm{ether}}$ sites accepteurs, tous portant le même volume d’association $\kappa = 0.0235$ et la même énergie $\varepsilon/k = 2080$ K.

##### Traitement numérique aux grands nombres de segments

Trois protections maintiennent la stabilité du calcul lorsque $m$ est grand.

###### Fugacité logarithmique

Le coefficient de fugacité d’une macromolécule tombe à zéro par dépassement inférieur en double précision, parce que $\ln\varphi_i$ est de l’ordre du nombre de segments et peut atteindre plusieurs centaines à quelques milliers en valeur absolue. DWSIM porte donc le *logarithme* du coefficient de fugacité partout, et le rapport de partage des phases est obtenu par


<a id="eq:pcsaft_kvalue"></a>

\[
K_i = \exp\!\left( \ln\varphi_i^{\,L} - \ln\varphi_i^{\,V} \right)\tag{55}
\]


plutôt que comme un rapport $\varphi_i^{L}/\varphi_i^{V}$ de deux nombres qui s’arrondissent tous deux à zéro.

###### Racine de densité encadrée

La masse volumique réduite (fraction d’empilement $\eta$) est trouvée en encadrant les changements de signe de $P - P_{\mathrm{calc}}(\eta)$ sur le domaine physique $(0,\,0.7405)$ et en choisissant la racine liquide ($\eta$ la plus élevée) ou vapeur ($\eta$ la plus basse). Cela évite les fausses racines de basse densité et la singularité d’empilement compact dans lesquelles un minimiseur à objectif quadratique peut tomber pour une phase riche en polymère.

###### Résolution bornée des fractions de sites

Les fractions de sites de l’Équation [52](#eq:pcsaft_xa) sont résolues par substitution successive amortie, qui maintient par construction chaque fraction dans $(0,1]$. Un minimiseur sans contrainte peut renvoyer une fraction négative et transformer les termes $\ln X^{A_i}$ en non-nombre, surtout pour une chaîne associante à grand nombre de segments.

##### Équilibre liquide–liquide

Une solution de polymère se démixe à une dilution extrême en base molaire (la fraction molaire du polymère à la frontière de phases peut être de l’ordre de $10^{-5}$), que la recherche de stabilité ordinaire à partir d’estimations de composés purs n’atteint pas. DWSIM amorce la séparation à partir de la *spinodale* de l’équation d’état : la limite de stabilité intrinsèque est localisée à partir de la dérivée analytique, par rapport à la composition, du coefficient de fugacité logarithmique, et les deux estimations de liquide sont placées juste à l’extérieur de cette fenêtre. La séparation est ensuite convergée par descente directe de l’énergie de Gibbs diphasique, qui s’éloigne de la solution triviale (monophasique) sur laquelle un simple pas de substitution successive ou de Newton sur les résidus s’effondre. L’identité des phases est jugée sur une base *massique*, puisque les deux liquides d’un système polymère sont presque indiscernables par la fraction molaire mais bien séparés par la fraction massique. Avec cet amorçage, la lacune de miscibilité est atteinte automatiquement à la fois par le flash dédié Simple LLE et par le flash général Nested Loops (VLLE) utilisé par un courant de matière, sans estimation manuelle des phases.

##### Propriétés des phases contenant des polymères

La masse volumique d’une phase de polymère provient de l’équation d’état, $\rho = PM/(ZRT)$ avec la compressibilité $Z$ de PC-SAFT, et non d’une corrélation de faible masse molaire. Les propriétés de transport utilisent les données fournies par l’utilisateur pour chaque composé lorsqu’elles existent. Lorsqu’un polymère ne porte aucune donnée, une estimation propre à chaque polymère est utilisée à la place d’une corrélation d’états correspondants, puisque cette dernière repose sur les constantes critiques du polymère, qui ne sont que des valeurs de remplacement : conductivité thermique du liquide d’après une courbe réduite de Van Krevelen ancrée sur la valeur à 298 K, et tension superficielle d’après une valeur de référence à 293 K avec une pente linéaire en température. Les propriétés de transport des mélanges sont combinées sur la base des fractions massiques, de façon logarithmique (Arrhenius) pour la viscosité, dont les valeurs couvrent plusieurs ordres de grandeur, et de façon linéaire pour la conductivité thermique et la tension superficielle. Une moyenne en fractions molaires laisserait la très faible fraction molaire du polymère effacer la contribution du polymère.

##### Polydispersité

Un polymère réel est un mélange de longueurs de chaîne, et non une masse molaire unique. L’outil Caractérisation des polymères (*Polymer Characterization*, dans le menu Outils) discrétise une distribution de masses molaires en un petit nombre de pseudo-composés de même chimie et de masse molaire différente, de sorte qu’un échantillon polydispersé puisse être modélisé directement. Deux distributions sont fournies, Schulz-Zimm (une distribution Gamma) et log-normale ; toutes deux sont saisies par la masse molaire moyenne en nombre $M_n$ et l’indice de polydispersité $M_w/M_n$. Les masses molaires de coupure et les fractions molaires sont choisies de sorte que les masses molaires moyennes en nombre et en masse des coupures soient égales aux cibles. Les coupures partagent les paramètres du polymère de base, ne différant que par la masse molaire (donc par le nombre de segments), et le flash liquide–liquide les sépare en une phase diluée et une phase concentrée, en fractionnant les longueurs de chaîne entre les deux.

##### Copolymères

PC-SAFT modélise aussi les copolymères aléatoires et alternés, d’après Gross, Spuhl, Tumakaka et Sadowski . Un copolymère est traité au niveau de ses *segments* d’unité de répétition : les termes de chaîne dure et de dispersion sont sommés sur les types de segments plutôt que sur les molécules entières, de sorte qu’un copolymère d’unités de répétition R et S réutilise les paramètres de composé pur des deux homopolymères. Il est défini par les deux unités de répétition, la composition du copolymère (la fraction massique de chaque unité de répétition) et la masse molaire moyenne en nombre ; le nombre de segments de chaque type découle de $m_{iR} = w_{iR}\,M\,(m/M)_R$, et la fraction de liaisons entre segments semblables et dissemblables est fixée par la composition. Les interactions segment–segment dissemblables utilisent les mêmes règles de combinaison que les homopolymères, avec les paramètres d’interaction binaire segment–segment, y compris une correction interne d’unité de répétition, lus dans la table des paramètres d’interaction par les numéros CAS des segments (par exemple la correction éthylène–propylène $k_{ij} = -0.009$ du poly(éthylène-co-propylène)). Un copolymère se construit à partir de l’outil Caractérisation des polymères en choisissant les deux unités de répétition, la fraction massique et la séquence, puis il participe aux équilibres liquide–vapeur et liquide–liquide comme tout autre composé.

##### Validation

###### Solutions de polymères non associants (liquide–liquide)

Le Tableau [27](#tab:pcsaft_polymer_val) compare le modèle à des données de point de trouble de la littérature. Les pressions de trouble du polypropylène/$n$-pentane et du polyéthylène haute densité/éthylène reproduisent les mesures de Tumakaka et al.  à quelques bar et à quelques dizaines de bar près respectivement, et la température critique supérieure de solution du poly(méthacrylate de méthyle)/1-chlorobutane correspond au dôme de Kontogeorgis et Folas  à environ deux kelvins près.



<a id="tab:pcsaft_polymer_val"></a>



| Système | Grandeur | Expérience | Modèle |
|:---|:---|:---|:---|
| PP/$n$-pentane ($M_w$ 50.4 kg/mol) | point de trouble $P$, 5 % en masse, 177/187/197 °C | 47/59/73 bar | 48/62/72 bar |
| HDPE/éthylène ($M_w$ 118 kg/mol) | point de trouble $P$, 5 % en masse, 140/150/170 °C | 1850/1780/1650 bar | 1850/1750/1650 bar |
| PMMA/1-chlorobutane ($M_w$ 36.5 kg/mol) | UCST ($k_{ij} = -0.0032$) | $\approx 281$ K | $\approx 283$ K |

Tableau 27: Validation du ELL des polymères par PC-SAFT



###### Systèmes associants (association croisée)

Le terme d’association régit tout mélange dans lequel deux composants forment des liaisons hydrogène, y compris les solutions aqueuses de polymères, et il est validé séparément. Les sites dissemblables s’associent de façon croisée entre un donneur et un accepteur seulement, et le potentiel chimique d’association découle de l’énergie de Helmholtz d’association dès que deux composés ou plus s’associent, de sorte que le modèle satisfait la relation de Gibbs-Duhem. Le Tableau [28](#tab:pcsaft_assoc_val) compare les points de bulle de l’eau avec le méthanol et l’éthanol, calculés avec les $k_{ij}$ eau–alcool livrés dans la table de paramètres (méthanol $-0.06$, éthanol $-0.035$, 1-propanol $-0.04$), avec les données isobares de Yang et al.  et de Kamihama et al. . Les températures de bulle concordent à 0.7 K près et les compositions de vapeur à 0.03 près en fraction molaire. Avec ces $k_{ij}$, les trois alcools restent miscibles à l’eau sur tout le domaine de composition à 298 K, comme ils le sont. L’eau à deux sites de la table de paramètres ne peut pas reproduire à la fois l’équilibre liquide–vapeur et les coefficients d’activité à dilution infinie des alcools dans l’eau ; les $k_{ij}$ suivent les données liquide–vapeur. La même association croisée donne au poly(éthylène glycol) dans l’eau le bon *signe* de l’écart à la loi de Raoult : l’activité de l’eau est abaissée sous la valeur idéale à toute composition et à toute masse molaire, l’écart négatif qui rend le polymère soluble dans l’eau.



<a id="tab:pcsaft_assoc_val"></a>



| Système | $x_w$ | $T$ exp. (K) | $T$ modèle (K) | $y_w$ exp. | $y_w$ modèle |
|:---|---:|---:|---:|---:|---:|
| méthanol + eau, 37.5 kPa | 0.181 | 316.24 | 316.48 | 0.078 | 0.071 |
|  | 0.550 | 322.68 | 322.63 | 0.231 | 0.218 |
|  | 0.926 | 337.78 | 337.72 | 0.596 | 0.623 |
| éthanol + eau, 101.3 kPa | 0.099 | 351.26 | 350.56 | 0.100 | 0.083 |
|  | 0.430 | 352.39 | 352.75 | 0.312 | 0.312 |
|  | 0.910 | 359.70 | 360.01 | 0.559 | 0.589 |

Tableau 28: Validation de l’association croisée par PC-SAFT : points de bulle de l’eau + alcool (fraction molaire de l’eau dans le liquide $x_w$, fraction molaire de l’eau dans la vapeur $y_w$)



###### Copolymères

Le modèle de copolymère au niveau des segments reproduit les deux limites d’homopolymères et interpole entre elles. Une solution de poly(éthylène-co-propylène) dans le $n$-pentane se démixe en une phase riche en polymère dont la composition se situe entre celles des solutions de polyéthylène et de polypropylène à la même température et à la même pression, avec le paramètre interne éthylène–propylène livré et les paramètres homopolymère–solvant.

##### Domaine de validité et limites

Le modèle de polymères est exact pour les systèmes polymère–solvant non associants et à faible interaction, où un seul petit paramètre d’interaction binaire $k_{ij}$ décrit le mélange, et pour l’équilibre liquide–vapeur de tels systèmes. Quelques limites doivent être gardées à l’esprit. Les systèmes aqueux à fortes liaisons hydrogène ne sont reproduits que de façon semi-quantitative. L’association croisée est incluse et donne le bon signe de l’écart à l’idéalité, mais la règle de combinaison arithmétique fixe l’énergie d’association croisée à la moyenne des deux énergies d’auto-association, ce qui est plus faible que l’auto-association de l’eau ; ainsi, la branche liquide–vapeur riche en eau du poly(éthylène glycol) dans l’eau mesurée par Herskowitz et Gottlieb  exige encore un $k_{ij}$ ajusté pour un accord quantitatif, le comportement liquide–liquide expérimental en boucle fermée n’est pas reproduit, et l’équilibre liquide–vapeur eau–alcool exige le petit $k_{ij}$ livré pour les alcools courants. Les oligomères exigent des $\sigma$ et $\varepsilon/k$ spécifiques à la masse molaire plutôt que les valeurs asymptotiques livrées. Un polymère polydispersé est saisi sous forme de plusieurs pseudo-composés, que l’outil Caractérisation des polymères génère à partir d’une distribution de Schulz-Zimm ou log-normale, et le traitement des copolymères est limité à deux unités de répétition.

#### Liquides ioniques (PC-SAFT) {#sec:ionic_liquids}

##### Aperçu

Le paquet de propriétés Liquides ioniques (PC-SAFT) (*Ionic Liquids (PC-SAFT)*, DWSIM Patreon) décrit des liquides ioniques utilisés comme solvants physiques pour $\ce{CO2}$, $\ce{H2S}$, $\ce{CH4}$, $\ce{N2}$, $\ce{H2}$ et l’eau : l’élimination de $\ce{CO2}$ du gaz naturel, du gaz de synthèse ou du biogaz, où le gaz se dissout dans le liquide sans réagir et est libéré à nouveau par baisse de pression ou par chauffage modéré . C’est le paquet PC-SAFT de la Section [PC-SAFT pour les polymères](#sec:pcsaft_polymers) avec deux tables de paramètres qui lui sont propres et une règle de viscosité pour les phases qui contiennent un liquide ionique. L’équation d’état, le flash et les propriétés calorifiques sont ceux du paquet PC-SAFT.

Chaque liquide ionique est un composé neutre unique, la paire d’ions, avec deux sites d’association (schéma 2B : un donneur et un accepteur). Le paquet contient 29 liquides ioniques :

- tétrafluoroborates d’imidazolium \[emim\], \[bmim\], \[hmim\] et \[omim\]\[BF$_4$\] ;

- hexafluorophosphates \[bmim\], \[hmim\] et \[omim\]\[PF$_6$\] ;

- bis(trifluorométhylsulfonyl)imides \[emim\], \[bmim\], \[hmim\], \[omim\] et \[dmim\]\[Tf$_2$N\], \[bmpyrr\]\[Tf$_2$N\], \[N4111\]\[Tf$_2$N\] et \[P66614\]\[Tf$_2$N\] ;

- trifluorométhanesulfonates \[emim\], \[bmim\] et \[hmim\]\[OTf\] ;

- acétates \[emim\] et \[bmim\]\[Ac\] ;

- dicyanamides, thiocyanates et tricyanométhanides de \[emim\] et \[bmim\] (\[DCA\], \[SCN\], \[TCM\]) ;

- , \[bmim\]\[MeSO$_4$\] et \[P66614\]\[Cl\].

Les composés sont installés avec le paquet (un fichier de composé chacun, dans le dossier `addcomps`) et apparaissent dans la liste des composés comme n’importe quel autre. Le paquet fournit aussi des paramètres PC-SAFT pour $\ce{H2}$, que la table générale de PC-SAFT ne contient pas.

Les acétates absorbent $\ce{CO2}$ et $\ce{H2S}$ chimiquement, et le paquet ne représente pas cette réaction : leurs paires $\ce{CO2}$ et $\ce{H2S}$ ne portent aucun paramètre ajusté et les solubilités prévues de ces deux gaz dans les acétates sont très inférieures aux solubilités mesurées. Les acétates peuvent être utilisés avec les autres solutés.

##### Paramètres des composés purs

Le nombre de segments $m$, le diamètre de segment $\sigma$ et l’énergie de dispersion $\varepsilon/k$ de chaque liquide ionique ont été ajustés sur les masses volumiques du liquide de la base de données NIST ILThermo  en fonction de la température et de la pression (jusqu’à 400 points par liquide ionique, 250–480 K et jusqu’à 300 MPa) et, avec un faible poids, sur les enthalpies de vaporisation. L’énergie et le volume d’association sont les mêmes pour chaque liquide ionique, $\varepsilon^{AB}/k = 3134$ K et $\kappa^{AB} = 0.026$, les médianes des paramètres ajustés par Bülow et al. sur douze liquides ioniques \[C$_2$mim\] .

Pour les familles d’imidazolium (\[BF$_4$\], \[PF$_6$\], \[Tf$_2$N\], \[OTf\], \[Ac\], \[DCA\], \[SCN\], \[TCM\]), l’ajustement est conjoint : $m$, $m\sigma^3$ et $m\varepsilon/k$ sont linéaires en la masse molaire, avec les pentes par groupe $\ce{CH2}$ des $n$-alcanes de Gross et Sadowski , et seules les trois ordonnées à l’origine de chaque famille sont régressées. Les paramètres évoluent alors progressivement le long d’une série homologue. Les autres liquides ioniques ont été ajustés un par un ; \[emim\]\[EtSO$_4$\] et \[bmim\]\[MeSO$_4$\] ont été maintenus à $\varepsilon/k \le 400$ K, parce qu’une énergie de dispersion plus élevée donne à l’équation d’état une seconde racine de liquide dense, parasite. Le Tableau (tab.) énumère les paramètres et les écarts de masse volumique.

L’hydrogène est un segment unique ($m = 1$) avec $\sigma = 2.8183$ Å et $\varepsilon/k = 20.168$ K, ajustés sur les masses volumiques de l’hydrogène normal du NIST Chemistry WebBook (équation d’état de Leachman et al. ), 250–450 K et 1–30 MPa.

###### Fichiers de composés

Les corrélations en température des fichiers de composés (masse volumique du liquide, viscosité sous la forme de Vogel-Fulcher-Tammann, capacité calorifique, conductivité thermique et tension superficielle) ont été ajustées sur les données ILThermo à 0.1 MPa. Dans ce paquet, la masse volumique du liquide provient de l’équation d’état ; la corrélation de masse volumique sert à d’autres paquets de propriétés. Les constantes critiques, le facteur acentrique, le point d’ébullition normal et la pression de vapeur des fichiers sont ceux du fluide modèle PC-SAFT : les liquides ioniques se décomposent bien avant d’atteindre l’ébullition, et ces valeurs ne servent qu’aux estimations initiales du flash. La pression de vapeur du modèle est supérieure à la valeur mesurée (d’environ deux ordres de grandeur pour \[emim\]\[Tf$_2$N\] à 400 K ) et reste pourtant négligeable dans un procédé : le solvant ne part pas avec les gaz. La capacité calorifique de gaz parfait est la capacité calorifique mesurée du liquide moins la capacité calorifique résiduelle de PC-SAFT, de sorte que le paquet reproduit la capacité calorifique du liquide (Tableau (tab.)).

###### Viscosité du liquide

Une phase liquide qui contient un liquide ionique prend un mélange logarithmique des viscosités des composés pondéré par la fraction massique. Un mélange par fraction molaire laisserait quelques pour cent de gaz dissous, léger et abondant en base molaire, abaisser la viscosité du solvant bien plus que ce qui est mesuré. Les phases sans liquide ionique utilisent la règle du paquet PC-SAFT.

##### Paramètres d’interaction binaire

Le paramètre d’interaction binaire peut dépendre de la température,


<a id="eq:il_kij"></a>

\[
k_{ij}(T) = k_{ij} + k_{ij,T}\,(T - 298.15~\mathrm{K})\tag{56}
\]


et il a été ajusté pour chaque paire d’un liquide ionique avec $\ce{CO2}$, $\ce{CH4}$, $\ce{N2}$, $\ce{H2}$, $\ce{H2S}$ et l’eau sur les solubilités de gaz d’ILThermo (fraction molaire du liquide à $T$ et $P$), les constantes de Henry et les données liquide–vapeur de l’eau. La pente $k_{ij,T}$ a été ajustée lorsqu’une paire disposait de données sur au moins 30 K et 15 points ; sinon $k_{ij}$ est constant. Environ un quart des jeux de données de chaque paire (un point sur quatre pour une paire avec un seul jeu) ont été mis de côté de l’ajustement et utilisés seulement pour le vérifier. Les jeux qui s’écartaient du reste de plus d’un facteur 1.6 après un premier ajustement ont été écartés ; pour $\ce{H2}$, seules les pressions de 10 bar et plus ont été utilisées, parce que les constantes de Henry à basse pression de laboratoires différents diffèrent d’un facteur deux. L’eau s’associe au liquide ionique par la règle d’association croisée donneur-accepteur du paquet PC-SAFT .

Une paire de $\ce{CH4}$, $\ce{N2}$, $\ce{H2}$ ou $\ce{H2S}$ sans données prend la médiane des paires ajustées du même gaz (le paramètre générique). Les paires de $\ce{CO2}$ et d’eau sans données sont laissées à $k_{ij} = 0$. Le Tableau (tab.) résume les paires ; le paramètre de chaque paire, avec ses écarts, figure dans le dossier d’ajustement du code source du paquet.

##### Validation

Les Tableaux (tab.) à [29](#tab:il_co2_heat) comparent le paquet aux données expérimentales. Ils ont été produits par le script `validate.py` du dossier d’ajustement du code source du paquet (`Fitting`), qui appelle le paquet livré sur chaque point de données. Le même dossier contient les fichiers de données (jeux NIST ILThermo avec leur citation, leur DOI et l’usage de chaque ligne), les scripts d’ajustement, qui reproduisent les paramètres livrés, et les résultats point par point.

###### Liquides purs

Sur l’ensemble des liquides ioniques, la masse volumique du liquide est à 0.47 % des données sur lesquelles les paramètres ont été ajustés et à 0.52 % des données mises de côté ; l’écart médian est de 4.3 % pour la viscosité, de 1.1 % pour la capacité calorifique, de 1.7 % pour la conductivité thermique et de 1.5 % pour la tension superficielle. Les plus grands écarts de viscosité, \[P66614\]\[Cl\] (21 %) et les acétates, suivent la dispersion entre laboratoires et la teneur en eau des échantillons. Un jeu de capacité calorifique de \[bmim\]\[MeSO$_4$\] se situe environ 45 % sous les autres, et la corrélation de ce composé le suit en partie (écart de 10.7 %).

###### Gaz et eau

L’écart médian de la solubilité de $\ce{CO2}$ est de 9.5 % sur les données ajustées et de 16 % sur les données mises de côté ; une partie de la différence tient au désaccord entre laboratoires. $\ce{H2S}$ et $\ce{H2}$ sont reproduits à quelques pour cent près, $\ce{CH4}$ et $\ce{N2}$ à environ 6 à 14 % près. Pour l’eau, l’écart médian de la pression partielle est de 9.0 % sur les données ajustées et de 12.9 % sur les données mises de côté. L’écart global de l’eau sur les données mises de côté (47.6 %) provient de trois jeux en désaccord avec les jeux ajustés (\[bmim\]\[BF$_4$\] jusqu’à 448 K, \[emim\]\[Ac\] et \[emim\]\[EtSO$_4$\]).

La chaleur d’absorption de $\ce{CO2}$ découle de la dépendance en température de la constante de Henry du paquet (Tableau [29](#tab:il_co2_heat)) et concorde avec les données à 1 à 2 kJ/mol près pour la plupart des liquides ioniques. \[omim\]\[Tf$_2$N\] est l’exception : son $k_{ij,T}$ a été ajusté sur la solubilité seule et donne une dépendance en température trop faible.



<a id="tab:il_co2_heat"></a>



| Liquide ionique | Paquet | Données : jeux | Données : plage | Données : médiane |
|:---|---:|---:|---:|---:|
| \[emim\]\[BF$_4$\] | -11.2 | 1 | -13.3 | -13.3 |
| \[bmim\]\[BF$_4$\] | -14.5 | 4 | -14.9 à -9.7 | -14.1 |
| \[omim\]\[BF$_4$\] | -10.2 | 2 | -13.8 à -10.9 | -12.4 |
| \[bmim\]\[PF$_6$\] | -13.9 | 6 | -15.5 à -13.3 | -14.2 |
| \[emim\]\[Tf$_2$N\] | -13.9 | 5 | -16.7 à -13.1 | -14.1 |
| \[bmim\]\[Tf$_2$N\] | -13.0 | 4 | -14.5 à -11.3 | -12.5 |
| \[hmim\]\[Tf$_2$N\] | -12.2 | 1 | -12.0 | -12.0 |
| \[omim\]\[Tf$_2$N\] | -5.5 | 1 | -12.0 | -12.0 |
| \[emim\]\[EtSO$_4$\] | -13.6 | 1 | -13.0 | -13.0 |

Tableau 29: Chaleur d’absorption du CO$_2$ (kJ/mol) tirée de la dépendance en température de la constante de Henry : le paquet (293.15-323.15 K) comparé aux jeux de constantes de Henry NIST ILThermo du même liquide ionique (plage sur les jeux).



##### Domaine d’application et limites

- Absorption physique seulement. L’absorption chimique de $\ce{CO2}$ et de $\ce{H2S}$ par les acétates, et par d’autres anions basiques, n’est pas représentée.

- En dessous de la température critique de $\ce{CO2}$ et au-dessus de sa pression de vapeur, la phase riche en $\ce{CO2}$ est un liquide dense, et le flash liquide–vapeur la signale comme la vapeur ; la composition de la phase riche en liquide ionique n’en est pas affectée. Au-dessus d’environ 190 bar, le modèle peut donner une phase unique, sa propre région critique de mélange.

- L’équilibre liquide–liquide de l’eau avec les liquides ioniques hydrophobes n’est pas ajusté. Près d’une fraction molaire d’eau de 0.4 à haute température, le modèle peut prévoir deux phases liquides là où les données en montrent une.

- Les paramètres génériques des paires sans données sont des estimations. Une paire de $\ce{CO2}$ ou d’eau sans données a $k_{ij} = 0$.

- L’énergie et le volume d’association sont génériques, de sorte que les résultats pour l’eau reposent sur le $k_{ij}$ ajusté ; en dehors de la plage des données sur l’eau, les écarts augmentent.

- Les liquides ioniques se décomposent bien au-dessus des températures d’un procédé d’absorption physique, mais leur stabilité à long terme se situe 100 à 150 K en dessous du début de décomposition mesuré par thermogravimétrie . Maintenez la régénération en dessous d’environ 150 °C.

##### Ajout d’un liquide ionique

Un liquide ionique que le paquet ne contient pas peut être ajouté à une simulation. Ses paramètres sont saisis dans l’éditeur du paquet et enregistrés avec le schéma de procédé ; les tables de paramètres du paquet lui-même ne sont pas modifiées.

1.  **Créez le fichier de composé :** Le plus simple est de partir d’une copie d’un des fichiers de composés du paquet (dossier `addcomps` de l’installation de DWSIM, fichiers `IL_*.json`). Changez le nom et donnez au composé un numéro CAS qui lui est propre : le paquet trouve chaque paramètre par numéro CAS, qui ne doit donc pas répéter un numéro déjà utilisé. Conservez la balise `Ionic liquid`, qui donne aux phases liquides la règle de viscosité par fraction massique. Saisissez la masse molaire et, lorsque des données existent, les corrélations (masse volumique du liquide, viscosité, capacité calorifique, conductivité thermique, tension superficielle, capacité calorifique de gaz parfait). Le créateur de composés de l’interface classique peut aussi exporter un nouveau composé vers un fichier de ce type. Les champs PC-SAFT du fichier de composé ne sont pas lus par le paquet.

2.  **Amenez-le dans la simulation :** Dans les paramètres de la simulation, utilisez l’option d’importation d’un composé depuis un fichier JSON (interfaces classique et multiplateforme). Vous pouvez aussi placer le fichier dans le dossier `addcomps` de l’installation, ou (interface classique) l’ajouter à la liste des fichiers de composés dans les options générales, puis redémarrer DWSIM ; le composé apparaît alors dans la liste des composés.

3.  **Saisissez les paramètres PC-SAFT :** Ouvrez l’éditeur du paquet Liquides ioniques (PC-SAFT). Le nouveau composé a une ligne qui lui est propre, remplie de zéros. Saisissez $m$, $\sigma$ (Å) et $\varepsilon/k$ (K), ainsi que le volume et l’énergie d’association ; les valeurs des liquides ioniques livrés, $\kappa^{AB} = 0.026$ et $\varepsilon^{AB}/k = 3134$ K, sont un choix cohérent. Un composé laissé avec des paramètres nuls arrête le calcul avec un message sur des paramètres PC-SAFT manquants.

4.  **Saisissez les paramètres binaires :** Dans le même éditeur, saisissez $k_{ij}$ pour chaque paire du nouveau liquide ionique avec les autres composés, et $k_{ij,T}$ (1/K) lorsque le paramètre dépend de la température (Éq. [56](#eq:il_kij)). Les paires laissées vides ont $k_{ij} = 0$. Sans données, les paramètres génériques du paquet constituent un point de départ raisonnable : $k_{ij} = -0.0615$ et $k_{ij,T} = 8.90\times10^{-4}$ K$^{-1}$ avec $\ce{CH4}$, $-0.0275$ et 0 avec $\ce{N2}$, $-0.380$ et $1.21\times10^{-3}$ K$^{-1}$ avec $\ce{H2}$, $-0.0151$ et $5.67\times10^{-5}$ K$^{-1}$ avec $\ce{H2S}$. Pour $\ce{CO2}$ et l’eau, les valeurs ajustées varient trop d’un liquide ionique à l’autre pour qu’une valeur générique convienne ; prenez celles du liquide ionique livré le plus proche.

5.  **Enregistrez le schéma de procédé :** Les paramètres résident dans le fichier de simulation. Pour les réutiliser, conservez un schéma de procédé modèle avec le composé et ses paramètres.

Ajuster $m$, $\sigma$ et $\varepsilon/k$ sur des masses volumiques du liquide en fonction de la température et de la pression, comme pour les composés livrés, donne les meilleurs résultats ; les scripts d’ajustement du dossier `Fitting` du code source du paquet peuvent servir à cela. Avec l’association fixée aux valeurs ci-dessus, les trois paramètres d’un liquide ionique d’une famille livrée peuvent aussi être interpolés à partir des membres de la famille du Tableau (tab.), qui varient linéairement avec la masse molaire.

#### Asphaltènes (PC-SAFT) {#sec:asphaltenes_pcsaft}

##### Aperçu

Le paquet de propriétés Asphaltènes (PC-SAFT) (*Asphaltenes (PC-SAFT)*, DWSIM Patreon) prévoit quand et en quelle quantité l’asphaltène quitte un pétrole brut sous forme de phase séparée lorsque sa pression, sa température ou sa composition changent : la déplétion d’une huile vive au-dessus de son point de bulle, l’injection de $\ce{CO2}$, de $\ce{N2}$ ou d’un gaz d’hydrocarbures, et la dilution d’une huile morte par un solvant paraffinique. Il suit l’approche de Chapman et de ses collaborateurs . L’huile est décrite avec l’équation d’état PC-SAFT de la Section [PC-SAFT pour les polymères](#sec:pcsaft_polymers) sans le terme d’association. L’asphaltène est un seul pseudo-composé de molécules préagrégées, 1700 g/mol par défaut, et sa précipitation est une séparation liquide–liquide de l’huile en huile résiduelle et en phase dense riche en asphaltène. Dans cette représentation, la précipitation est réversible : la phase riche en asphaltène se forme en dessous de la pression de début supérieure, croît jusqu’au point de bulle, et se dissout à nouveau lorsque du gaz quitte l’huile, jusqu’à la pression de début inférieure.

Le paquet est le paquet PC-SAFT avec trois ajouts : une caractérisation de l’huile à partir de son analyse SARA, une table de paramètres d’interaction binaire pour les pseudo-composés, et un flash qui ajoute la phase riche en asphaltènes au résultat du flash PC-SAFT. La phase riche en asphaltènes est rapportée dans la phase solide du courant, de sorte que la quantité précipitée se lit comme le débit de solide du courant et qu’un filtre ou un séparateur de solides peut l’extraire du schéma de procédé.

##### Caractérisation de l’huile

Le fluide vivant est saisi sous la forme de ses gaz légers (composés de la base de données tels que $\ce{N2}$, $\ce{CO2}$, $\ce{H2S}$, le méthane, l’éthane et le propane), d’un groupe optionnel de gaz lourd C$_4$–C$_6$ avec sa masse molaire, et de l’huile de bac de stockage avec sa masse molaire $M_{\mathrm{oil}}$, sa masse volumique à 15 °C et son analyse SARA (saturés, aromatiques, résines et asphaltènes, en pourcentage massique). Un gaz de séparateur et une huile de bac de stockage peuvent aussi être recombinés à un rapport gaz–huile donné. L’huile de bac de stockage devient trois pseudo-composés selon Panuganti et al.  : les saturés (S), les aromatiques + résines (AR) et les asphaltènes (A).

###### Masses molaires

L’asphaltène prend la masse molaire $M_A$ fixée par l’utilisateur (1700 g/mol par défaut). Les masses molaires des saturés et des aromatiques + résines découlent de la masse molaire de l’huile et d’un rapport fixé $r = M_{AR}/M_S$ (1.4 par défaut) :


<a id="eq:asph_mw"></a>

\[
\frac{1}{M_{\mathrm{oil}}} = \frac{w_S}{M_S} + \frac{w_{AR}}{r\,M_S} + \frac{w_A}{M_A}\tag{57}
\]


où $w$ sont les fractions massiques de l’analyse SARA.

###### Paramètres PC-SAFT

Les saturés et le gaz lourd prennent les corrélations des $n$-alcanes, avec $M$ en g/mol, $\sigma$ en Å et $\varepsilon/k$ en K :


<a id="eq:asph_sat"></a>

\[
m = 0.0257\,M + 0.8444, \qquad
  \sigma = 4.047 - 4.8013\,\frac{\ln M}{M}, \qquad
  \ln\frac{\varepsilon}{k} = 5.5769 - \frac{9.523}{M}\tag{58}
\]


Les aromatiques + résines et l’asphaltène mélangent une corrélation de dérivés du benzène (BD) et une corrélation d’aromatiques polynucléaires (PNA) au moyen d’une aromaticité $\gamma$, chaque paramètre étant donné par $(1-\gamma)\,\theta_{BD} + \gamma\,\theta_{PNA}$ :


<a id="eq:asph_bd"></a><a id="eq:asph_pna"></a>

\[
\begin{align}
  m_{BD} &= 0.0223\,M + 0.751, & \sigma_{BD} &= 4.1377 - \frac{38.1483}{M}, &
  (\varepsilon/k)_{BD} &= 0.00436\,M + 283.93 \tag{59}\\
  m_{PNA} &= 0.0101\,M + 1.7296, & \sigma_{PNA} &= 4.6169 - \frac{93.98}{M}, &
  (\varepsilon/k)_{PNA} &= 508 - \frac{234100}{M^{1.5}} \tag{60}
\end{align}
\]


L’aromaticité des aromatiques + résines est ajustée, par bissection entre 0 et 1, jusqu’à ce que les trois pseudo-composés donnent la masse volumique mesurée de l’huile de bac de stockage à 15 °C et 1 atm ; si aucune masse volumique mesurée n’est disponible, elle prend la valeur saisie (0.35 par défaut). L’aromaticité de l’asphaltène (0.5 par défaut) est le paramètre qui fixe les pressions de seuil, et elle est destinée à être ajustée sur un seuil mesuré (Section [Outils](#sec:asph_tools)). Le $m$, le $\sigma$ et le $\varepsilon/k$ de l’asphaltène peuvent aussi être saisis directement.

###### Autres constantes

Pour les autres propriétés du paquet, les pseudo-composés ont besoin de constantes critiques, d’un point d’ébullition normal et d’une capacité calorifique de gaz parfait. Elles proviennent des corrélations pétrolières du créateur de composés (constantes critiques de Riazi–Daubert, facteur acentrique de Lee–Kesler) à une densité relative calculée à partir de la masse volumique PC-SAFT de chaque pseudo-composé. Le point d’ébullition inverse la corrélation de Riazi–Daubert de la masse molaire et il est plafonné à 1100 K pour l’asphaltène, qui se trouve bien en dehors du domaine de cette corrélation. Les paramètres PC-SAFT et la classe SARA sont stockés dans le composé lui-même, si bien qu’un schéma de procédé enregistré les conserve.

##### Paramètres d’interaction binaire

Les $k_{ij}$ par défaut sont ceux de Panuganti et al. , tels que tabulés par Arya , Tableau [30](#tab:asph_kij). Le paquet cherche d’abord une paire d’après les numéros CAS des deux composés, puis d’après la classe SARA de chaque pseudo-composé, de sorte qu’ils s’appliquent à toute huile caractérisée avec le paquet. Les composés de la base de données allant des butanes aux hexanes prennent la ligne du gaz lourd face aux pseudo-composés ; le $n$-heptane, utilisé comme précipitant de titrage, possède ses propres paires avec l’asphaltène et les aromatiques + résines, et suit les saturés pour le reste. Les paires gaz–gaz de la table remplacent celles du paquet PC-SAFT, afin que le côté gaz soit celui avec lequel la méthode a été développée. Toute paire peut être modifiée dans l’éditeur du paquet.



<a id="tab:asph_kij"></a>



|                       | Gaz lourd | Saturés | Aromatiques + résines | Asphaltènes |
|:----------------------|----------:|--------:|----------------------:|------------:|
| $\ce{N2}$           |     0.075 |    0.14 |                 0.158 |        0.16 |
| $\ce{CO2}$          |      0.12 |    0.13 |                  0.10 |       0.191 |
| $\ce{H2S}$          |      0.07 |    0.09 |                 0.015 |       0.015 |
| Méthane               |      0.03 |    0.03 |                 0.029 |        0.07 |
| Éthane                |      0.02 |   0.012 |                 0.025 |        0.06 |
| Propane               |     0.015 |    0.01 |                  0.01 |        0.01 |
| Gaz lourd             |           |   0.005 |                 0.012 |        0.01 |
| Saturés               |           |         |                 0.007 |  $-0.004$ |
| Aromatiques + résines |           |         |                       |           0 |
| $n$-Heptane         |           |         |                  0.01 |        0.01 |

Tableau 30: Paramètres d’interaction binaire $k_{ij}$ par défaut du paquet Asphaltènes (PC-SAFT) .



##### Calculs de flash

Chaque flash se déroule en trois étapes.

1.  Le flash PC-SAFT du paquet calcule les phases vapeur et liquide (et un liquide riche en eau lorsqu’il y en a un). L’huile est le liquide qui contient la plus grande part de l’asphaltène.

2.  Un test de stabilité  sur l’huile décide si une phase riche en asphaltènes se forme. Le test part de deux phases d’essai riches en asphaltènes (fractions molaires d’asphaltène de 0.3 et 0.05) et minimise la distance modifiée au plan tangent


<a id="eq:asph_tm"></a>

\[
tm^{*}(\mathbf{W}) = 1 + \sum_i W_i \left( \ln W_i + \ln\hat\varphi_i(\mathbf{W}) - d_i - 1 \right),
              \qquad d_i = \ln x_i + \ln\hat\varphi_i(\mathbf{x})\tag{61}
\]


    par substitutions successives, accélérées toutes les cinq itérations par la méthode générale de la valeur propre dominante . L’huile est instable lorsque $tm^{*} < -10^{-6}$ pour une phase d’essai plus riche en asphaltène que l’huile (plus du double de sa fraction molaire d’asphaltène) ; un essai qui retombe près de la composition de l’huile est écarté, si bien que le bruit de la résolution de la masse volumique ne scinde jamais une huile stable.

3.  Une huile instable est scindée en l’huile et la phase riche en asphaltènes par substitutions successives sur une équation de Rachford–Rice liquide–liquide, terminées par la méthode de Newton sur les quantités de matière de la phase riche en asphaltènes. Sous le point de bulle, la vapeur, l’huile et la phase riche en asphaltènes sont résolues ensemble, avec une équation de Rachford–Rice à deux inconnues puis la méthode de Newton, parce que retirer l’asphaltène de l’huile modifie la fraction de vapeur, et réciproquement. Lorsqu’il y a un liquide riche en eau, le précipité est retiré de l’huile et le reste du fluide est de nouveau soumis à un flash.

Les flashs pression–enthalpie et pression–entropie itèrent sur la température avec ce flash pression–température, en partant du résultat du flash PC-SAFT ; les flashs à volume spécifié ajoutent la phase riche en asphaltènes à la température et à la pression qu’ils trouvent.

###### Propriétés de la phase riche en asphaltènes

La phase riche en asphaltènes est un liquide du modèle. Sa masse volumique provient de l’équation d’état, et son enthalpie et son entropie sont celles d’un liquide de même composition, sans chaleur de fusion. Pour le fluide A du Tableau [31](#tab:asph_envelope), elle contient environ 52 % en masse d’asphaltène, le reste étant surtout constitué d’aromatiques + résines.

##### Outils {#sec:asph_tools}

Trois utilitaires (menu Utilitaires, interfaces classique et multiplateforme) fonctionnent avec le paquet :

- **Caractérisation des asphaltènes :** prend les données de la caractérisation de l’huile ci-dessus, affiche les pseudo-composés et leurs paramètres, et ajoute au schéma de procédé les composés, le paquet (lorsque le schéma n’en a pas) et un courant contenant le fluide vivant. Les données peuvent être enregistrées dans un fichier de cas (`.dwasph`) et chargées dans un autre schéma de procédé.

- **Enveloppe des asphaltènes :** pour un courant qui utilise le paquet, la ligne de point de bulle et les pressions de seuil supérieure et inférieure en fonction de la température, éventuellement pour plusieurs proportions d’un gaz injecté pris dans un autre courant ; la quantité précipitée le long d’une isotherme ; et le seuil d’un titrage de l’huile morte par un précipitant ($n$-heptane, $n$-pentane), en mL de précipitant par gramme d’huile. Les deux seuils sont recherchés à partir du point de bulle, le seuil supérieur vers le haut (jusqu’à 1500 bar) avec le test de stabilité et le seuil inférieur vers le bas avec le flash, par pas successifs jusqu’à ce que l’huile soit de nouveau stable, puis affinés par bissection.

- **Ajustement des asphaltènes :** ajuste l’aromaticité de l’asphaltène ou son énergie de dispersion $\varepsilon/k$ sur des pressions de seuil mesurées (supérieures ou inférieures, à une ou plusieurs températures, avec ou sans gaz injecté). Un point est reproduit par bissection à partir d’un encadrement autour de la valeur courante ; plusieurs points le sont par une recherche par section dorée sur la somme des carrés des écarts. Si un seuil supérieur mesuré se situe sous le point de bulle du modèle, il ne peut pas être atteint ; l’outil l’ajuste alors au point de bulle et le signale, car cela indique généralement une composition de gaz ou une caractérisation qui ne reproduit pas la pression de saturation du fluide. La valeur ajustée peut être écrite dans le composé asphaltène et dans le paquet.

Les réglages de la dernière étude d’enveloppe et les seuils du dernier ajustement sont enregistrés avec le schéma de procédé, dans le paquet, et reviennent lorsque les outils sont rouverts. Les points de l’enveloppe, les pressions de l’isotherme et le titrage s’exécutent en parallèle.

Les mêmes calculs sont disponibles à partir de scripts (`WithAsphalteneOil`, `AsphalteneEnvelope` et `TuneAsphaltene` du schéma de procédé FluentAPI). Le rapport d’assurance d’écoulement du réseau de conduites calcule la quantité précipitée le long d’une conduite dont le fluide utilise le paquet, à la place du criblage de Boer. L’exemple de schéma de procédé *Asphaltene Precipitation in a Choke* fait passer le fluide A de 300 à 200 bar à 400 K, où 28 % de son asphaltène précipite, puis à 170 bar, sous le seuil inférieur, où il se dissout de nouveau.

##### Validation

Le paquet a été vérifié par rapport à une implémentation indépendante du même modèle sur l’équation d’état PC-SAFT de ThermoPack , pour le fluide A de Jamaluddin  avec les paramètres de Panuganti et al. tels que donnés par Arya . Les scripts et les données de référence se trouvent dans le dossier d’ajustement des sources du paquet (`Fitting`). Le Tableau [31](#tab:asph_envelope) compare l’enveloppe et le Tableau [32](#tab:asph_amount) la quantité précipitée le long de l’isotherme à 400 K. Les deux implémentations concordent à 0.05 % près pour les pressions et à 0.01 point de pourcentage près pour les quantités. Avec 10 % molaires de $\ce{N2}$ injecté, le seuil supérieur à 419 K est de 431.3 bar dans les deux cas. L’ajustement du $\varepsilon/k$ de l’asphaltène sur le seuil mesuré à 361 K (373 bar) avec l’outil d’ajustement donne 413.4 K, contre 413.2 K publiés par Panuganti et al. pour le même fluide. Le titrage de l’huile morte par le $n$-heptane à 25 °C donne un seuil à 0.61 mL/g ; il n’existe pas de valeur mesurée pour cette huile.



<a id="tab:asph_envelope"></a>



<table>
<caption>Tableau 31: Fluide A : pressions de seuil inférieur (LOP), de point de bulle (<span class="math inline">\(P_b\)</span>) et de seuil supérieur (UOP) en bar, référence ThermoPack et DWSIM, avec les seuils supérieurs mesurés <span class="citation" data-cites="Jamaluddin2002Asph"></span>.</caption>
<thead>
<tr>
<th style="text-align: right;"></th>
<th colspan="2" style="text-align: center;">LOP</th>
<th colspan="2" style="text-align: center;"><span class="math inline">\(P_b\)</span></th>
<th colspan="3" style="text-align: center;">UOP</th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: right;"><span>2-3</span>(lr)<span>4-5</span>(lr)<span>6-8</span> <span class="math inline">\(T\)</span> (K)</td>
<td style="text-align: right;">ThermoPack</td>
<td style="text-align: right;">DWSIM</td>
<td style="text-align: right;">ThermoPack</td>
<td style="text-align: right;">DWSIM</td>
<td style="text-align: right;">ThermoPack</td>
<td style="text-align: right;">DWSIM</td>
<td style="text-align: right;">mesuré</td>
</tr>
<tr>
<td style="text-align: right;">383</td>
<td style="text-align: right;">159.8</td>
<td style="text-align: right;">159.8</td>
<td style="text-align: right;">189.5</td>
<td style="text-align: right;">189.5</td>
<td style="text-align: right;">274.3</td>
<td style="text-align: right;">274.2</td>
<td style="text-align: right;">280</td>
</tr>
<tr>
<td style="text-align: right;">400</td>
<td style="text-align: right;">175.9</td>
<td style="text-align: right;">175.9</td>
<td style="text-align: right;">197.6</td>
<td style="text-align: right;">197.6</td>
<td style="text-align: right;">248.8</td>
<td style="text-align: right;">248.8</td>
<td style="text-align: right;">251</td>
</tr>
</tbody>
</table>





<a id="tab:asph_amount"></a>



| $P$ (bar) | ThermoPack |  DWSIM |
|------------:|-----------:|-------:|
|         300 |          0 |      0 |
|         240 |      5.572 |  5.573 |
|         220 |     17.506 | 17.506 |
|         200 |     28.495 | 28.495 |
|         190 |     21.358 | 21.357 |
|         180 |      6.844 |  6.844 |
|         170 |          0 |      0 |

Tableau 32: Fluide A à 400 K : asphaltène précipité, en pourcentage de l’asphaltène de l’alimentation.



Par rapport aux mesures, les paramètres publiés reproduisent les seuils supérieurs de 361 à 400 K à 2 % près (366.1, 274.3 et 248.8 bar contre 373, 280 et 251 bar) et se situent 8 % en dessous à 422 K (240.2 contre 262 bar). Le point de bulle à 397 K est inférieur de 6 % aux 209.9 bar mesurés dans les deux implémentations ; il dépend des $k_{ij}$ du gaz de la méthode, qui ont été ajustés sur des seuils. Les seuils supérieurs avec 5 à 20 % molaires de $\ce{N2}$ sont de 13 à 19 % trop bas. Ces écarts relèvent de la caractérisation. L’usage prévu du paquet consiste à ajuster l’asphaltène sur un seuil mesuré et, lorsque le point de bulle est connu, à vérifier les paramètres du gaz par rapport à lui.

###### Injection de gaz

Le fluide 1 d’Arya , une huile légère étudiée par AlHammadi et al. , a été mesuré avec l’injection de 0 à 30 % molaires d’un gaz d’hydrocarbures (72 % molaires de méthane, 4 % molaires de $\ce{CO2}$). Les paramètres d’Arya pour cette huile ont été ajustés sur les seuils à 5 % molaires de gaz, de sorte que les autres niveaux sont des prédictions. DWSIM et ThermoPack concordent à 0.03 % près sur les dix points de bulle et les huit seuils du Tableau [33](#tab:asph_fluid1), et les deux ne trouvent pas de seuil à 0 % molaire et à 347 ou 394 K, où l’huile à son point de bulle est stable. Ces deux seuils mesurés se situent sous le point de bulle du modèle. Les prédictions avec plus de gaz sont trop hautes à 347 K et proches des données à 394 K.



<a id="tab:asph_fluid1"></a>



<table>
<caption>Tableau 33: Fluide 1 avec gaz injecté : pressions de seuil supérieur en bar, mesurées <span class="citation" data-cites="AlHammadi2015Asph Arya2017Asph"></span> et calculées (DWSIM, égales à ThermoPack à 0.03 % près), avec les paramètres d’Arya et avec l’huile caractérisée à partir de son analyse SARA et ajustée sur les seuils à 5 % molaires.</caption>
<thead>
<tr>
<th style="text-align: right;">Gaz (% mol)</th>
<th style="text-align: right;"><span class="math inline">\(T\)</span> (K)</th>
<th style="text-align: right;">mesuré</th>
<th style="text-align: right;">Paramètres d’Arya</th>
<th style="text-align: right;">SARA, ajusté</th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: right;">0</td>
<td style="text-align: right;">347</td>
<td style="text-align: right;">126</td>
<td style="text-align: right;">aucun<span class="math inline">\(^a\)</span></td>
<td style="text-align: right;"></td>
</tr>
<tr>
<td style="text-align: right;">0</td>
<td style="text-align: right;">394</td>
<td style="text-align: right;">152</td>
<td style="text-align: right;">aucun<span class="math inline">\(^a\)</span></td>
<td style="text-align: right;"></td>
</tr>
<tr>
<td style="text-align: right;">5</td>
<td style="text-align: right;">347</td>
<td style="text-align: right;">193</td>
<td style="text-align: right;">193.2</td>
<td style="text-align: right;">193.9<span class="math inline">\(^b\)</span></td>
</tr>
<tr>
<td style="text-align: right;">5</td>
<td style="text-align: right;">394</td>
<td style="text-align: right;">168</td>
<td style="text-align: right;">169.9</td>
<td style="text-align: right;">aucun<span class="math inline">\(^c\)</span></td>
</tr>
<tr>
<td style="text-align: right;">15</td>
<td style="text-align: right;">347</td>
<td style="text-align: right;">296</td>
<td style="text-align: right;">362.2</td>
<td style="text-align: right;">362.5</td>
</tr>
<tr>
<td style="text-align: right;">15</td>
<td style="text-align: right;">394</td>
<td style="text-align: right;">257</td>
<td style="text-align: right;">271.4</td>
<td style="text-align: right;">270.6</td>
</tr>
<tr>
<td style="text-align: right;">30</td>
<td style="text-align: right;">347</td>
<td style="text-align: right;">630</td>
<td style="text-align: right;">835.5</td>
<td style="text-align: right;">811.6</td>
</tr>
<tr>
<td style="text-align: right;">30</td>
<td style="text-align: right;">394</td>
<td style="text-align: right;">481</td>
<td style="text-align: right;">471.9</td>
<td style="text-align: right;">472.6</td>
</tr>
<tr>
<td colspan="5" style="text-align: left;"><span class="math inline">\(^a\)</span> l’huile est stable à son point de bulle (132.7 et 147.1 bar).</td>
</tr>
<tr>
<td colspan="5" style="text-align: left;"><span class="math inline">\(^b\)</span> point ajusté.</td>
</tr>
<tr>
<td colspan="5" style="text-align: left;"><span class="math inline">\(^c\)</span> le seuil mesuré se situe sous le point de bulle de cette caractérisation (178 bar).</td>
</tr>
</tbody>
</table>



###### Caractérisation à partir de l’analyse SARA et ajustement

L’usage prévu du paquet part de la seule analyse SARA. Pour le fluide A, la caractérisation du paquet, avec l’aromaticité de l’asphaltène ajustée sur le seuil à 361 K (aromaticité 0.64), prédit les seuils à 383, 400 et 422 K à 286.5, 262.6 et 254.9 bar (mesurés : 280, 251 et 262 bar, à 5 % près) et les seuils avec 5, 10 et 20 % molaires de $\ce{N2}$ à 419 K à 344.2, 446.4 et 703.8 bar (mesurés : 379, 532 et 804 bar, de 9 à 16 % trop bas, contre 13 à 19 % pour les paramètres publiés). Pour le fluide 1, la caractérisation à partir de l’analyse SARA (66.26, 25.59, 5.35 et 2.8 % en masse, huile de bac de stockage de 193 g/mol et 823 kg/m$^3$) donne un point de bulle de 177.7 bar à 394 K avec 5 % molaires de gaz, supérieur au seuil mesuré de 168 bar ; l’ajustement signale ce point, suit celui à 347 K (aromaticité 0.35), et les prédictions avec 15 et 30 % molaires de gaz concordent à 3 % près avec celles des paramètres d’Arya (Tableau [33](#tab:asph_fluid1)). Les cas de validation x30 à x34 de la suite de validation de DWSIM exécutent toutes ces comparaisons.

##### Domaine d’application et limites

- Équilibre thermodynamique uniquement. La vitesse d’agrégation, le dépôt du précipité sur une paroi et l’effet des inhibiteurs ou des dispersants ne sont pas représentés. La quantité rapportée est celle qui peut précipiter à l’équilibre.

- L’asphaltène est un seul pseudo-composé de masse molaire fixe. Les pressions de seuil sont bien décrites une fois le modèle ajusté ; les quantités précipitées sont moins certaines, car elles dépendent de la masse molaire de l’asphaltène et de sa polydispersité.

- Pas de terme d’association. L’interaction entre les résines et les asphaltènes est portée par l’énergie de dispersion et le $k_{ij}$, comme dans la méthode de Panuganti et al.

- Les corrélations et les $k_{ij}$ par défaut ont été développés sur des huiles légères et moyennes. Pour une autre huile, il faut ajuster l’asphaltène sur un seuil mesuré ; sans seuil mesuré, les pressions de seuil sont des estimations.

- Le précipité est un liquide du modèle, rapporté dans la phase solide. Son enthalpie ne comporte pas de chaleur de fusion, et ses propriétés de transport sont celles d’un liquide de même composition.

- Un titrage avec un précipitant autre que le $n$-heptane utilise les paramètres des saturés pour ses paires ; il faut les ajuster dans l’éditeur du paquet lorsque des données de titrage sont disponibles.

#### Équation d’état de Patel–Teja {#sec:pt}

##### Aperçu

L’équation d’état de Patel–Teja (PT)  est une équation cubique à trois paramètres qui généralise les formes de Peng–Robinson et de Soave–Redlich–Kwong en introduisant un paramètre supplémentaire de translation de volume $c$ :


<a id="eq:pt_eos"></a>

\[
P = \frac{RT}{v - b}
    - \frac{a(T)}{v(v+b) + c(v-b)}\tag{62}
\]


Ce degré de liberté supplémentaire améliore sensiblement les prédictions de masse volumique du liquide pour les fluides polaires et non polaires, sans sacrifier la précision de l’équilibre liquide–vapeur .

##### Dépendance en température du paramètre attractif

Le paramètre attractif dépendant de la température est


<a id="eq:pt_alpha"></a>

\[
a(T) = a(T_{\mathrm{c}})\,\alpha(T),
  \qquad
  \alpha(T) = \left[1 + F\!\left(1 - \sqrt{\frac{T}{T_{\mathrm{c}}}}\right)\right]^{2}\tag{63}
\]


où le paramètre propre à la substance $F$ est corrélé au facteur acentrique $\omega$ :


<a id="eq:pt_F"></a>

\[
F = 0.452413 + 1.30982\,\omega - 0.295937\,\omega^{2}\tag{64}
\]


##### Contraintes critiques

Les trois constantes $a(T_{\mathrm{c}})$, $b$ et $c$ sont obtenues à partir des conditions $(\partial P/\partial v)_{T_{\mathrm{c}}} = 0$ et $(\partial^{2} P/\partial v^{2})_{T_{\mathrm{c}}} = 0$, ce qui donne


<a id="eq:pt_abc"></a>

\[
a(T_{\mathrm{c}}) = \Omega_{a}\,\frac{R^{2}T_{\mathrm{c}}^{2}}{P_{\mathrm{c}}},
  \quad
  b = \Omega_{b}\,\frac{RT_{\mathrm{c}}}{P_{\mathrm{c}}},
  \quad
  c = \Omega_{c}\,\frac{RT_{\mathrm{c}}}{P_{\mathrm{c}}}\tag{65}
\]


Les paramètres sans dimension $\Omega_{b}$ et $\Omega_{a}$ satisfont :


<a id="eq:pt_omega"></a>

\[
\Omega_{b}^{3} - (2 - 3\zeta_{\mathrm{c}})\Omega_{b}^{2}
  + 3\zeta_{\mathrm{c}}^{2}\Omega_{b} - \zeta_{\mathrm{c}}^{3} = 0,
  \quad
  \Omega_{c} = 1 - 3\zeta_{\mathrm{c}},
  \quad
  \Omega_{a} = 3\zeta_{\mathrm{c}}^{2} + 3(1-2\zeta_{\mathrm{c}})\Omega_{b}
             + \Omega_{b}^{2} + \Omega_{c}\tag{66}
\]


où $\zeta_{\mathrm{c}} = P_{\mathrm{c}} v_{\mathrm{c}} / (RT_{\mathrm{c}})$ est le facteur de compressibilité critique. Si $\zeta_{\mathrm{c}}$ n’est pas connu, il est estimé à partir de la corrélation généralisée de Patel–Teja :


\[
\zeta_{\mathrm{c}} = 0.329032 - 0.076799\,\omega + 0.0211947\,\omega^{2}
\]


##### Règles de mélange

Pour les mélanges, les règles de mélange à un fluide de van der Waals sont appliquées :


\[
a = \sum_{i}\sum_{j} x_{i}\,x_{j}\,a_{ij},
  \quad a_{ij} = \sqrt{a_{i}\,a_{j}}\,(1 - k_{ij})
\]




\[
b = \sum_{i} x_{i}\,b_{i},
  \quad
  c = \sum_{i} x_{i}\,c_{i}
\]


où $k_{ij}$ est le paramètre d’interaction binaire.

##### Paramètres

| Symbole | Description | Source |
|:---|:---|:---|
| $T_{\mathrm{c}},\,P_{\mathrm{c}}$ | Température et pression critiques | Base de données |
| $\omega$ | Facteur acentrique | Base de données |
| $\zeta_{\mathrm{c}}$ | Facteur de compressibilité critique | Base de données ou Éq. (4) |
| $k_{ij}$ | Paramètre d’interaction binaire | Ajusté ou 0 |

Paramètres de l’équation d’état de Patel–Teja

#### Équation d’état de Schmidt–Wenzel {#sec:sw}

##### Aperçu

L’équation d’état de Schmidt–Wenzel (SW)  est une équation cubique à trois paramètres qui incorpore le facteur acentrique $\omega$ directement dans le terme de volume répulsif/attractif, ce qui donne une forme d’équation d’état unique dépendant du facteur acentrique :


<a id="eq:sw_eos"></a>

\[
P = \frac{RT}{v - b}
    - \frac{a(T)}{v^{2} + (1 + 3\omega)\,b\,v - 3\omega\,b^{2}}\tag{67}
\]


Lorsque $\omega = 1/3$, le dénominateur se réduit à $v(v+2b)$, ce qui redonne la forme de Peng–Robinson ; pour $\omega = 0$, il redonne le dénominateur de van der Waals .

##### Dépendance en température et paramètres critiques

La fonction $\alpha$ prend la forme de Soave :


\[
a(T) = a_{c}\,\alpha(T),
  \quad
  \alpha(T) = \left[1 + m\!\left(1 - \sqrt{\frac{T}{T_{\mathrm{c}}}}\right)\right]^{2}
\]


avec


\[
m = 0.465 + 1.347\,\omega - 0.528\,\omega^{2}
\]


Les constantes critiques sont :


\[
a_{c} = \Omega_{a}\,\frac{R^{2}T_{\mathrm{c}}^{2}}{P_{\mathrm{c}}},
  \quad
  b = \Omega_{b}\,\frac{RT_{\mathrm{c}}}{P_{\mathrm{c}}}
\]


où $\Omega_{a}$ et $\Omega_{b}$ sont des racines des conditions de criticité qui dépendent de $\omega$ .

##### Règles de mélange

Les mêmes règles de mélange à un fluide de van der Waals que dans les Éq. [65](#eq:pt_abc)–[66](#eq:pt_omega) sont utilisées, avec $\omega$ évalué au facteur acentrique moyen du mélange $\bar\omega = \sum_{i}x_{i}\omega_{i}$.

#### Équation d’état cubique plus association (CPA) {#sec:cpa}

##### Aperçu

L’équation d’état cubique plus association (CPA), proposée par Kontogeorgis et al. , combine une équation d’état cubique classique avec le terme d’association issu de la théorie des perturbations de premier ordre de Wertheim . Deux variantes sont disponibles selon la cubique sous-jacente :

- **SRK-CPA :** cubique de Soave–Redlich–Kwong 

- **PR-CPA :** cubique de Peng–Robinson 

L’expression de la pression est


<a id="eq:cpa_pressure"></a>

\[
P = P_{\mathrm{cubic}}(T,v) + P_{\mathrm{assoc}}(T,v,\mathbf{x})\tag{68}
\]


où $P_{\mathrm{cubic}}$ est l’équation SRK ou PR et $P_{\mathrm{assoc}}$ est la contribution d’association.

##### Contributions cubiques

Pour SRK-CPA :


\[
P_{\mathrm{cubic}}^{\mathrm{SRK}} = \frac{RT}{v-b} - \frac{a(T)}{v(v+b)}
\]


Pour PR-CPA :


\[
P_{\mathrm{cubic}}^{\mathrm{PR}} = \frac{RT}{v-b} - \frac{a(T)}{v(v+b)+b(v-b)}
\]


Le paramètre attractif dépendant de la température utilise la fonction $\alpha$ de Soave avec des paramètres propres à la substance $a_{0}$ et $b_{1}$ (qui remplacent les valeurs standard dérivées du point critique pour les composés associatifs) .

##### Contribution d’association

L’énergie de Helmholtz résiduelle due à l’association est  :


<a id="eq:cpa_assoc"></a>

\[
\frac{A^{\mathrm{assoc}}}{NkT}
  = \sum_{i} x_{i} \sum_{A_{i}}
    \left[\ln X^{A_{i}} - \frac{X^{A_{i}}}{2} + \frac{1}{2}\right]\tag{69}
\]


où $X^{A_{i}}$ est la fraction de monomères au site d’association $A$ de l’espèce $i$ (fraction des molécules $i$ *non* liées au site $A$), obtenue en résolvant l’équation d’action de masse :


<a id="eq:cpa_XA"></a>

\[
X^{A_{i}} = \frac{1}{1 + \rho\displaystyle\sum_{j}x_{j}
                        \sum_{B_{j}} X^{B_{j}}\,\Delta^{A_{i}B_{j}}}\tag{70}
\]


##### Force d’association

La force d’association entre les sites $A_{i}$ et $B_{j}$ est


<a id="eq:cpa_delta"></a>

\[
\Delta^{A_{i}B_{j}}
  = g^{\mathrm{hs}}(\bar{\sigma})\,b_{ij}\,\beta^{A_{i}B_{j}}
    \left[\exp\!\left(\frac{\varepsilon^{A_{i}B_{j}}}{kT}\right) - 1\right]\tag{71}
\]


où $g^{\mathrm{hs}}$ est la fonction de distribution radiale au contact pour les sphères dures (expression simplifiée de Carnahan–Starling ), $\varepsilon^{AB}$ est l’énergie d’association et $\beta^{AB}$ est le paramètre de volume d’association.

##### Schémas d’association

Les schémas d’association courants et leurs types de sites sont listés dans le Tableau [34](#tab:cpa_schemes).



<a id="tab:cpa_schemes"></a>



| Schéma | Sites positifs   | Sites négatifs     |
|:-------|:-----------------|:-------------------|
| 2B     | 1 (donneur de H) | 1 (accepteur de H) |
| 3B     | 1                | 2                  |
| 4C     | 2                | 2                  |
| 1A     | 1                | 0 (inerte)         |

Tableau 34: Schémas d’association standard utilisés dans CPA



##### Paramètres des composés purs

Chaque composé associatif nécessite cinq paramètres CPA : $a_{0}$ (J$\cdot$m$^{3}$/mol$^{2}$), $b$ (m$^{3}$/mol), $b_{1}$ (coefficient de température de $\alpha$), $\varepsilon^{AB}/k$ (K) et $\beta^{AB}$ (sans dimension), ajustés sur des données de pression de saturation et de masse volumique du liquide.

#### Théorie statistique des fluides associatifs à chaînes perturbées (PC-SAFT) {#sec:pcsaft}

##### Aperçu

L’équation d’état SAFT à chaînes perturbées (PC-SAFT) de Gross & Sadowski  modélise les molécules comme des chaînes de segments sphères dures avec des interactions dispersives (van der Waals) et associatives. L’énergie de Helmholtz résiduelle totale par mole est


<a id="eq:pcsaft_ares"></a>

\[
\tilde{a}^{\mathrm{res}} =
    \tilde{a}^{\mathrm{hc}} + \tilde{a}^{\mathrm{disp}} + \tilde{a}^{\mathrm{assoc}}\tag{49}
\]


La variante implémentée dans ThermoPack est PCP-SAFT , qui ajoute une contribution polaire pour les molécules dipolaires/quadrupolaires : $\tilde{a}^{\mathrm{res}} = \tilde{a}^{\mathrm{hc}} + \tilde{a}^{\mathrm{disp}}
+ \tilde{a}^{\mathrm{assoc}} + \tilde{a}^{\mathrm{polar}}$.

##### Terme de chaîne dure

La contribution de chaîne dure est  :


\[
\tilde{a}^{\mathrm{hc}} =
    \bar{m}\,\tilde{a}^{\mathrm{hs}} - \sum_{i} x_{i}(m_{i}-1)\ln g_{ii}^{\mathrm{hs}}
\]


où $\bar{m} = \sum_{i} x_{i}\,m_{i}$ est le nombre moyen de segments, $\tilde{a}^{\mathrm{hs}}$ est l’énergie de Helmholtz de sphères dures de Carnahan–Starling et $g_{ii}^{\mathrm{hs}}$ est la fonction de distribution radiale des sphères dures au contact. La fraction d’empilement est définie à partir du diamètre de segment dépendant de la température $d_{i}(T)$ :


\[
\eta = \frac{\pi}{6}\,\rho\sum_{i}x_{i}\,m_{i}\,d_{i}^{3}(T),
  \quad
  d_{i}(T) = \sigma_{i}\!\left[1 - 0.12\exp\!\left(-\frac{3\varepsilon_{i}}{kT}\right)\right]
\]


##### Terme de dispersion

Le développement de perturbation du second ordre de Barker–Henderson donne  :


\[
\tilde{a}^{\mathrm{disp}} =
    -2\pi\rho\,I_{1}(\eta,\bar{m})\,\overline{m^{2}\varepsilon\sigma^{3}}
    - \pi\rho\,\bar{m}\,C_{1}\,I_{2}(\eta,\bar{m})\,\overline{m^{2}\varepsilon^{2}\sigma^{3}}
\]


où $I_{1}$ et $I_{2}$ sont des séries de puissances en $\eta$ dont les coefficients dépendent de $\bar{m}$, $C_{1}$ est un facteur de compressibilité, et les intégrales de mélange sont :


\[
\overline{m^{2}\varepsilon^{n}\sigma^{3}} =
    \sum_{i}\sum_{j} x_{i}\,x_{j}\,m_{i}\,m_{j}
      \!\left(\frac{\varepsilon_{ij}}{kT}\right)^{\!n} \sigma_{ij}^{3}
\]


avec les règles de combinaison de Lorentz–Berthelot $\sigma_{ij} = (\sigma_{i}+\sigma_{j})/2$ et $\varepsilon_{ij} = \sqrt{\varepsilon_{i}\varepsilon_{j}}(1-k_{ij})$.

##### Terme d’association

Le terme d’association suit les Éq. [69](#eq:cpa_assoc)–[71](#eq:cpa_delta), la fonction de distribution radiale de chaîne dure $g^{\mathrm{hc}}$ remplaçant $g^{\mathrm{hs}}$, avec des règles de combinaison de type SAFT pour les paires à association croisée .

##### Paramètres des composés purs

Chaque molécule non associative nécessite trois paramètres de composé pur : $m$ (nombre de segments), $\sigma$ (diamètre de segment, Å) et $\varepsilon/k$ (énergie de dispersion, K). Les molécules associatives nécessitent en plus $\varepsilon^{AB}/k$ (K) et $\kappa^{AB}$ (volume d’association, sans dimension).

#### PC-SAFT simplifiée (SPC-SAFT) {#sec:spcsaft}

##### Aperçu

SPC-SAFT  conserve les termes de chaîne et d’association de PC-SAFT, mais remplace la dispersion complète à perturbation du second ordre par une expression simplifiée du premier ordre fondée sur une approximation de champ moyen. L’énergie de Helmholtz résiduelle est


\[
\tilde{a}^{\mathrm{res}} =
    \tilde{a}^{\mathrm{hc}} + \tilde{a}^{\mathrm{disp,simplified}} + \tilde{a}^{\mathrm{assoc}}
\]


##### Terme de dispersion simplifié

Le terme de dispersion simplifié utilise l’intégrale de champ moyen $J(\eta,\bar{m})$ avec un jeu de paramètres réduit  :


\[
\tilde{a}^{\mathrm{disp,simplified}}
  = -2\pi\rho\,\bar{m}^{2}\,\varepsilon_{m}\sigma_{m}^{3}\,J(\eta)
\]


Cette formulation réduit le coût de calcul tout en conservant la précision pour des calculs d’équilibre liquide–vapeur de qualité industrielle avec des jeux de paramètres plus petits que pour PC-SAFT complète. Les paramètres des composés purs ($m$, $\sigma$, $\varepsilon/k$ et éventuellement les paramètres d’association) sont directement transférables depuis PC-SAFT .

#### Équation d’état SAFT-VR Mie {#sec:saftvrmie}

##### Aperçu

L’équation d’état SAFT-VR Mie de Lafitte et al.  utilise le potentiel de paire de Mie généralisé à la place des potentiels de sphères dures/puits carré des variantes SAFT antérieures. Cela apporte un degré de liberté supplémentaire pour modéliser la “mollesse” du cœur répulsif et la portée du puits attractif.

##### Potentiel de Mie

Le potentiel d’interaction segment–segment est


<a id="eq:mie_potential"></a>

\[
u(r) = C\,\varepsilon
  \left[
    \left(\frac{\sigma}{r}\right)^{\!\lambda_{r}}
    - \left(\frac{\sigma}{r}\right)^{\!\lambda_{a}}
  \right],
  \quad
  C = \frac{\lambda_{r}}{\lambda_{r}-\lambda_{a}}
      \left(\frac{\lambda_{r}}{\lambda_{a}}\right)^{\!\lambda_{a}/(\lambda_{r}-\lambda_{a})}\tag{72}
\]


où $\lambda_{r}$ et $\lambda_{a}$ sont respectivement les exposants répulsif et attractif. Le potentiel de Lennard-Jones 12-6 est retrouvé pour $\lambda_{r}=12$, $\lambda_{a}=6$.

##### Énergie de Helmholtz résiduelle

L’énergie de Helmholtz résiduelle totale par mole est


<a id="eq:saftvrmie_ares"></a>

\[
\tilde{a}^{\mathrm{res}}
  = \tilde{a}^{\mathrm{mono}} + \tilde{a}^{\mathrm{chain}} + \tilde{a}^{\mathrm{assoc}}\tag{73}
\]


Le terme de monomère est évalué à l’aide d’un développement de perturbation de Barker–Henderson du troisième ordre appliqué à des fluides de référence de Mie  :


\[
\tilde{a}^{\mathrm{mono}} = \tilde{a}^{\mathrm{hs}} + \tilde{a}_{1} + \tilde{a}_{2} + \tilde{a}_{3}
\]


Le terme de perturbation du premier ordre :


\[
\tilde{a}_{1} = 2\pi\rho\sum_{i}\sum_{j}x_{i}x_{j}m_{i}m_{j}
    \int_{0}^{\infty} u_{ij}(r)\,g_{ij}^{\mathrm{hs}}(r)\,r^{2}\,\mathrm{d}r
\]


Les termes d’ordre supérieur $\tilde{a}_{2}$ et $\tilde{a}_{3}$ rendent compte des fluctuations de densité locale et sont évalués analytiquement à l’aide du théorème de la valeur moyenne et de l’approximation de compressibilité locale .

Le terme de chaîne :


\[
\tilde{a}^{\mathrm{chain}} = -\sum_{i} x_{i}(m_{i}-1)\ln\,y_{ii}^{\mathrm{Mie}}(\sigma_{ii})
\]


où $y_{ii}^{\mathrm{Mie}}$ est la fonction de corrélation de cavité.

##### Paramètres des composés purs

| Symbole                | Description                           | Unité |
|:-----------------------|:--------------------------------------|:------|
| $m$                  | Nombre de segments par chaîne         | –     |
| $\sigma$             | Diamètre de segment                   | Å     |
| $\varepsilon/k$      | Énergie de dispersion du segment      | K     |
| $\lambda_{r}$        | Exposant de Mie répulsif              | –     |
| $\lambda_{a}$        | Exposant de Mie attractif (souvent 6) | –     |
| $\varepsilon^{AB}/k$ | Énergie d’association (si associatif) | K     |
| $\kappa^{AB}$        | Volume d’association (si associatif)  | –     |

Paramètres de composé pur de SAFT-VR Mie

#### Équation d’état SAFT-VRQ Mie {#sec:saftvrqmie}

##### Aperçu

SAFT-VRQ Mie  étend SAFT-VR Mie aux effets de mécanique quantique pertinents pour les molécules légères telles que $\ce{H2}$, $\ce{D2}$, $\ce{He}$ et $\ce{Ne}$. Les corrections quantiques sont incorporées par l’approche de perturbation de Feynman–Hibbs (FH) .

##### Potentiel de paire corrigé quantiquement

Le potentiel de paire effectif au premier ordre en longueur d’onde thermique de de Broglie est  :


<a id="eq:fh1"></a>

\[
u^{\mathrm{FH1}}(r) = u^{\mathrm{Mie}}(r)
    + \frac{\hbar^{2}}{24\mu\,kT}\nabla^{2}u^{\mathrm{Mie}}(r)\tag{74}
\]


où $\mu = m_{1}m_{2}/(m_{1}+m_{2})$ est la masse réduite, et le laplacien du potentiel de Mie est :


\[
\nabla^{2}u^{\mathrm{Mie}}(r) = C\,\varepsilon\,\sigma^{2}
    \left[
      \frac{\lambda_{r}(\lambda_{r}+1)}{\sigma^{2}}
      \!\left(\frac{\sigma}{r}\right)^{\!\lambda_{r}+2}
      - \frac{\lambda_{a}(\lambda_{a}+1)}{\sigma^{2}}
      \!\left(\frac{\sigma}{r}\right)^{\!\lambda_{a}+2}
    \right]
\]


Une correction du second ordre $u^{\mathrm{FH2}}$ est disponible pour les espèces les plus légères ($\ce{H2}$, $\ce{He}$) . Le potentiel corrigé est ensuite utilisé à la place de $u^{\mathrm{Mie}}$ dans toutes les intégrales de perturbation de SAFT-VR Mie.

##### Paramètre quantique sans dimension

L’intensité de la correction quantique est caractérisée par le paramètre de de Broglie :


\[
Q^{2} = \frac{\hbar^{2}}{m\,\varepsilon\,\sigma^{2}\,k}
\]


Un $Q$ plus grand (masse plus faible, puits de potentiel moins profond) indique des effets quantiques plus marqués. Pour $\ce{H2}$ à 298 K, la correction du deuxième coefficient du viriel dépasse 20% .

#### Équation de Benedict–Webb–Rubin modifiée (MBWR) {#sec:mbwr}

##### Aperçu

L’équation de Benedict–Webb–Rubin modifiée (MBWR) est une équation d’état multiparamétrique de haute précision exprimée comme une série de puissances de la masse volumique molaire $\rho$. Deux variantes sont disponibles dans la bibliothèque ThermoPack :

- **MBWR19**  : forme à 19 termes, largement utilisée pour les fluides cryogéniques (N$_2$, O$_2$, Ar, CH$_4$, etc.)

- **MBWR32**  : extension à 32 termes offrant une précision supérieure sur de larges plages de température et de pression

##### Forme MBWR19

La pression est  :


<a id="eq:mbwr19"></a>

\[
P = \rho RT + \sum_{n=2}^{9} a_{n}(T)\,\rho^{n}
    + \exp\!\left(-\gamma\rho^{2}\right)
      \sum_{n=1}^{5} a_{n+9}(T)\,\rho^{2n-1}\tag{75}
\]


où $\gamma = 1/\rho_{\mathrm{c}}^{2}$ et les coefficients dépendant de la température ont la forme générale :


\[
a_{n}(T) = \sum_{k=1}^{K_{n}}
    \frac{c_{nk}}{T^{k-1}}
\]


avec des constantes empiriques $c_{nk}$ ajustées sur des données PVT, de saturation et calorifiques.

##### Forme MBWR32

L’équation MBWR32 de Younglove–Ely  utilise 32 termes :


<a id="eq:mbwr32"></a>

\[
P = \sum_{n=1}^{9} a_{n}(T)\,\rho^{n}
    + \exp\!\left(-\gamma\rho^{2}\right)
      \sum_{n=10}^{15} a_{n}(T)\,\rho^{2n-21}\tag{76}
\]


Les coefficients $a_{n}$ sont des fonctions polynomiales de $1/T$ comportant jusqu’à cinq termes chacune, ce qui donne 32 paramètres dépendant de la température au total. Les formes MBWR19 et MBWR32 donnent toutes deux des masses volumiques, des enthalpies, des entropies et des frontières de phase d’une précision quasi expérimentale pour les composés purs.

##### Propriétés dérivées

Toutes les propriétés thermodynamiques sont dérivées analytiquement des Éq. [75](#eq:mbwr19)–[76](#eq:mbwr32) au moyen des identités thermodynamiques usuelles. L’énergie de Helmholtz résiduelle est obtenue par intégration :


\[
\frac{A^{\mathrm{res}}}{RT}
  = \int_{\infty}^{\rho} \frac{P/(\rho RT) - 1}{\rho}\,\mathrm{d}\rho
\]


#### Équation d’état multiparamétrique du NIST (NIST-MEOS) {#sec:nistmeos}

##### Aperçu

Les équations d’état multiparamétriques du NIST, développées principalement par Span, Lemmon, Wagner et leurs collaborateurs , représentent l’état de l’art en précision thermodynamique des fluides purs. Elles sont formulées comme des fonctions explicites de l’énergie de Helmholtz réduite $\alpha(\delta,\tau)$ :


<a id="eq:meos_alpha"></a>

\[
\frac{A(\rho,T)}{RT} = \alpha(\delta,\tau)
    = \alpha^{\mathrm{o}}(\delta,\tau) + \alpha^{\mathrm{r}}(\delta,\tau)\tag{77}
\]


où $\delta = \rho/\rho_{\mathrm{c}}$ et $\tau = T_{\mathrm{c}}/T$ sont la masse volumique réduite et la température inverse réduite.

##### Partie gaz parfait

La contribution de Helmholtz du gaz parfait est  :


<a id="eq:meos_ideal"></a>

\[
\alpha^{\mathrm{o}}(\delta,\tau)
  = \ln\delta + a_{1} + a_{2}\tau + a_{3}\ln\tau
  + \sum_{k=4}^{K} a_{k}\ln\!\left[1 - \exp(-\vartheta_{k}\tau)\right]\tag{78}
\]


Les termes logarithmiques représentent des oscillateurs quantiques (d’Einstein) correspondant aux modes de vibration de la molécule.

##### Partie résiduelle

L’énergie de Helmholtz résiduelle est une fonctionnelle à plusieurs termes de la forme :


<a id="eq:meos_residual"></a>

\[
\alpha^{\mathrm{r}}(\delta,\tau)
  = \sum_{k=1}^{K_{1}} n_{k}\,\delta^{d_{k}}\,\tau^{t_{k}}
  + \sum_{k=K_{1}+1}^{K_{2}} n_{k}\,\delta^{d_{k}}\,\tau^{t_{k}}
    \exp(-\delta^{c_{k}})
  + \sum_{k=K_{2}+1}^{K_{3}} n_{k}\,\delta^{d_{k}}\,\tau^{t_{k}}
    \exp\!\left[-\eta_{k}(\delta-\varepsilon_{k})^{2}-\beta_{k}(\tau-\gamma_{k})^{2}\right]\tag{79}
\]


Le troisième groupe de termes gaussiens (termes “de banque”) sert à représenter la région proche du point critique .

##### Propriétés thermodynamiques à partir des dérivées de Helmholtz

Toutes les propriétés d’équilibre découlent des dérivées partielles de $\alpha$. Une sélection des relations principales est :


\[
Z = \frac{Pv}{RT} = 1 + \delta\,\alpha^{\mathrm{r}}_{\delta}
\]




\[
\frac{H - H^{\mathrm{ig}}}{RT}
  = \tau\!\left(\alpha^{\mathrm{o}}_{\tau} + \alpha^{\mathrm{r}}_{\tau}\right)
    + \delta\,\alpha^{\mathrm{r}}_{\delta} + 1
    - \frac{H^{\mathrm{ig}}}{RT}
  \quad\text{(simplified form)}
\]




\[
\frac{S - S^{\mathrm{ig}}}{R}
  = \tau\!\left(\alpha^{\mathrm{o}}_{\tau} + \alpha^{\mathrm{r}}_{\tau}\right)
    - \alpha^{\mathrm{o}} - \alpha^{\mathrm{r}}
  \quad\text{(simplified form)}
\]


où les indices désignent des dérivées partielles : $\alpha^{\mathrm{r}}_{\delta} = (\partial\alpha^{\mathrm{r}}/\partial\delta)_{\tau}$, etc.

##### Précision et couverture des composés

Les équations NIST-MEOS sont disponibles pour plus de 200 fluides dans la base de données de ThermoPack, y compris des frigorigènes, des hydrocarbures, des fluides cryogéniques et des gaz courants. Pour les fluides de référence tels que l’eau (IAPWS-IF97 ), le dioxyde de carbone  et l’azote , les équations sont valables sur tout le domaine fluide, du point triple à plusieurs fois la température critique, avec des incertitudes sur la masse volumique généralement inférieures à 0.1% et sur la vitesse du son inférieures à 0.02%.

#### Moteur ThermoPack et fonctionnalités de calcul communes {#sec:thermopack_backend}

Tous les paquets de propriétés de cette section utilisent la bibliothèque libre ThermoPack  comme moteur de calcul, accessible depuis DWSIM par la couche d’interopérabilité Python .NET. Les fonctionnalités communes comprennent :

- **Fugacité et équilibre de phases :** les coefficients de fugacité $\ln\hat\phi_{i}$ sont obtenus analytiquement à partir de la dérivée correspondante de l’énergie de Helmholtz ou de la dérivée explicite en pression.

- **Propriétés calorifiques :** les écarts d’enthalpie et d’entropie par rapport à la référence de gaz parfait sont calculés analytiquement à l’aide des identités thermodynamiques usuelles.

- **Correction de Poynting :** les volumes molaires partiels des phases condensées servent à appliquer une correction de pression de Poynting aux fugacités du liquide.

- **Capacités calorifiques :** $C_{p}$ et $C_{v}$ sont évaluées au moyen de dérivées résiduelles analytiques complétées par des corrélations polynomiales de gaz parfait ou NASA.

- **Propriétés de transport :** la viscosité, la conductivité thermique et la tension superficielle sont fournies par les corrélations de Lee–Kesler et d’autres corrélations intégrées au cadre standard des propriétés de transport de DWSIM.

