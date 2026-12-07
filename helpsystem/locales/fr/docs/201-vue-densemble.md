# Vue d’ensemble

Les outils pour les eaux usées modélisent les stations d’épuration municipales et industrielles : la caractérisation de l’affluent, le procédé à boues activées avec élimination de l’azote et du phosphore, les clarificateurs, la ligne de boues avec le digesteur anaérobie, les réacteurs UASB et leur post-traitement que la plupart des stations d’épuration brésiliennes utilisent, le prétraitement physico-chimique des effluents industriels, ainsi que l’affinage et la désinfection de l’effluent. Ils font partie de l’édition Patreon, pour les membres Premium, dans les interfaces classique et multiplateforme :

- soixante-trois **composés des eaux usées** : les fractions des modèles de l’IWA, les espèces azotées du modèle N2O ainsi que les ions et les solides de la physico-chimie de l’ensemble de l’usine ;

- l’utilitaire **Analyse des courants d’eaux usées** (*Wastewater Stream Analysis*) ;

- trente opérations unitaires : **Affluent d’eaux usées** (*Wastewater Influent*), **Bioréacteur à boues activées** (*Activated Sludge Bioreactor*), **Clarificateur secondaire** (*Secondary Clarifier*), **Décanteur primaire** (*Primary Clarifier*), **Épaississeur de boues** (*Sludge Thickener*), **Déshydratation des boues** (*Sludge Dewatering*), **Digesteur de boues (ADM1)** (*Sludge Digester (ADM1)*), **Réacteur UASB** (*UASB Reactor*), **Lit bactérien** (*Trickling Filter*), **Bassin de lagunage** (*Stabilization Pond*), **Séparateur huile-eau API** (*API Oil-Water Separator*), **Flottation à air dissous** (*Dissolved Air Flotation*), **Dosage de réactifs** (*Chemical Dosing*), **Neutralisation du pH** (*pH Neutralization*), **Bassin d’égalisation** (*Equalization Tank*), **Filtre tertiaire** (*Tertiary Filter*), **Contact au chlore** (*Chlorine Contact*), **Désinfection UV** (*UV Disinfection*), **Réacteur à biofilm à lit mobile** (*Moving Bed Biofilm Reactor*), **Réacteur à biofilm aéré par membrane** (*Membrane Aerated Biofilm Reactor*), **Réacteur biologique séquentiel** (*Sequencing Batch Reactor*), **Réacteur de désammonification** (*Deammonification Reactor*), **Réacteur de précipitation chimique** (*Chemical Precipitation Reactor*), **Capteur d’eaux usées** (*Wastewater Sensor*), **Suivi de la qualité de l’effluent** (*Effluent Quality Monitor*), **Gazomètre de biogaz** (*Biogas Holder*), **Moteur de cogénération au biogaz** (*Biogas CHP Engine*), **Chaudière au biogaz** (*Biogas Boiler*), **Torchère de biogaz** (*Biogas Flare*) et le **Dimensionnement des boues activées** (*Activated Sludge Designer*) ;

- l’utilitaire **Incertitude et étalonnage** (*Uncertainty and Calibration*) ;

- les lignes eaux usées de l’Analyse technico-économique (*Techno-Economic Analysis*) et de l’Analyse du cycle de vie (*Life Cycle Assessment*) ;

- dix-sept stations d’épuration dans la Bibliothèque de cas (*Case Library*) et quatre procédés dans l’assistant de simulation.

Les blocs se trouvent sous *Eau et électrolytes* (*Water and Electrolytes*) et *Bioprocédés* (*Bioprocess*) dans la palette. Chaque bloc fonctionne aussi dans le mode dynamique de DWSIM (Section [§](214-mode-dynamique.md#sec:ww-dynamic)).

#### Composés et courants

Les composés des eaux usées sont fournis dans le dossier des composés supplémentaires avec l’étiquette *Wastewater*. Chacun est une fraction des modèles de boues activées de l’IWA (ASM1, ASM2d), des interfaces du digesteur BSM2 ou de la désinfection, et sa masse suit la base qu’un laboratoire rapporte, de sorte qu’un courant se lit directement en mg/L :







| Fractions | Base | Type |
|:---|:---|:---|
| Inertes solubles, substrat fermentescible, acides gras volatils | g DCO | solutés |
| Inertes particulaires, substrat lentement biodégradable, hétérotrophes, autotrophes, organismes accumulateurs de phosphore, PHA, produits de décès | g DCO | toujours solides |
| Ammonium, nitrate, $\ce{N2}$ dissous, N organique soluble et particulaire | g N | solutés ou solide |
| Orthophosphate, polyphosphate | g P | soluté, solide |
| Alcalinité | g $\ce{HCO3-}$ | soluté |
| Carbone inorganique | g C | soluté |
| Oxygène dissous, méthane dissous | g $\ce{O2}$, g DCO | solutés |
| Sulfate, sulfure | g S | solutés |
| Hydroxyde métallique et phosphate métallique (ASM2d), solides inorganiques | masse physique | toujours solides |
| Coliformes fécaux | $10^{12}$ organismes par g | soluté |
| Nitrite, NO et $\ce{N2O}$ dissous, hydroxylamine | g N | solutés |
| Bactéries oxydant l’ammonium et le nitrite, bactéries anammox | g DCO | toujours solides |
| Calcium, magnésium, potassium, sodium, chlorure, fer, aluminium | g de l’élément | solutés |
| Treize minéraux, oxydes ferriques hydratés, soufre élémentaire | g de minéral, g Fe, g S | toujours solides |



Les solutés ont une pression de vapeur négligeable, si bien qu’ils restent dans l’eau. Les cas utilisent NRTL ou la loi de Raoult pour l’eau et les gaz : Peng-Robinson ajouterait environ 1.6 % à la chaleur d’un courant par l’intermédiaire de son enthalpie de liquide. Les blocs lisent la concentration d’une fraction comme son débit massique divisé par le débit volumique du courant, $C = \dot m/Q$.

#### Analyse des courants d’eaux usées

*Utilitaires \> Outils eaux usées \> Analyse des courants d’eaux usées* (*Utilities \> Wastewater Tools \> Wastewater Stream Analysis*) donne les grandeurs d’une station d’épuration pour n’importe quel courant : DCO et DCO soluble, DBO$_5$ (par les formules BSM pour l’affluent et l’effluent, ou comme une part de la DCO biodégradable), NTK, azote total, ammoniac et nitrate, phosphore total et phosphate, MES et MVS, alcalinité en mg $\ce{CaCO3}$/L, le pH des carbonates et les coliformes fécaux. Il vérifie le courant par rapport aux articles 16 et 21 de CONAMA 430/2011 et aux limites d’effluent de BSM1.

