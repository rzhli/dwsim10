# Ce qui est converti

#### Opérations unitaires

Les tableaux listent les unités de chaque simulateur qui ont un équivalent défini. Toute autre unité devient un espace réservé.

###### Aspen Plus







| **Bloc Aspen Plus** | **Objet DWSIM** |
|:---|:---|
| Mixer, FSplit | Mélangeur, Diviseur |
| Heater | Réchauffeur ou Refroidisseur. Deux réchauffeurs reliés par un courant de chaleur deviennent un seul Échangeur de chaleur. |
| Flash2, Flash3 | Ballon séparateur |
| Valve, Pump, Compr | Vanne, Pompe, Compresseur ou Détendeur |
| HeatX | Échangeur de chaleur |
| RadFrac | Colonne de distillation ou Colonne d’absorption |
| RStoic | Réacteur de conversion |
| RYield | Réacteur de conversion, avec des réactions à écrire à la main : le bloc donne des rendements et pas de stœchiométrie |
| REquil | Réacteur d’équilibre |
| RGibbs | Réacteur de Gibbs |
| RPlug, RCSTR | PFR, CSTR, avec une cinétique de type loi de puissance |
| Sep | Séparateur de composés |



###### Aspen HYSYS







| **Opération HYSYS** | **Objet DWSIM** |
|:---|:---|
| Mixer, Tee | Mélangeur, Diviseur |
| Valve, Pump, Compressor, Expander | le même objet |
| Cooler, Heater, Heat Exchanger | Refroidisseur, Réchauffeur, Échangeur de chaleur |
| Separator, 3-Phase Separator, Tank | Ballon séparateur |
| Conversion, Equilibrium and Gibbs Reactor | le même réacteur, avec les réactions de son jeu |
| Plug Flow Reactor, CSTR | PFR, CSTR, avec leur taille |
| Component Splitter | Séparateur de composés |
| Distillation, Absorber, Reboiled and Refluxed Absorber | Colonne de distillation ou Colonne d’absorption |
| Recycle | un bloc Recyclage de DWSIM, sur le même courant |
| Sub-flowsheet (template) | ses unités, remontées au schéma de procédé principal |



###### AVEVA Process Simulation







| **Modèle AVEVA** | **Objet DWSIM** |
|:---|:---|
| Source, Sink | les courants d’alimentation et de produit eux-mêmes |
| Mix, Split, Header | Mélangeur, Diviseur |
| Valve, Pump, Compressor, Expander, Turbine, Pipe | Vanne, Pompe, Compresseur, Détendeur |
| HX, HXU, HXTR | Réchauffeur, Refroidisseur ou Échangeur de chaleur |
| Drum, Separator | Ballon séparateur |
| CompSplit | Séparateur de composés |
| Column | Colonne de distillation ou Colonne d’absorption |
| CNVR, EQR, GMR | Réacteur de conversion, d’équilibre et de Gibbs |
| PFR, CSTR | PFR, CSTR, avec leur taille |



###### COCO







| **Unité COCO** | **Objet DWSIM** |
|:---|:---|
| Mixer, Splitter, Heater/Cooler, Flash, Valve, Pump, Compressor, Expander, Heat Exchanger, Compound Splitter | le même objet |
| Fixed Conversion Reactor, Gibbs Reactor, PFR, CSTR | le même réacteur |
| Colonne ChemSep | Colonne de distillation ou Colonne d’absorption |
| Flowsheet unit operation | ses unités, remontées au schéma de procédé principal |



###### CHEMCAD







| **Unité CHEMCAD** | **Objet DWSIM** |
|:---|:---|
| Mixer (MIXE), Divider (DIVI) | Mélangeur, Diviseur |
| Flash (FLAS) | Ballon séparateur |
| Valve (VALV), Pump (PUMP) | le même objet |
| Compressor (COMP), Expander (EXPN) | Compresseur ou Détendeur |
| Heat Exchanger (HTXR) | Réchauffeur, Refroidisseur ou Échangeur de chaleur |
| Fired Heater (FIRE) | Four |
| Colonnes SCDS et Tower (TOWR) | Colonne de distillation ou Colonne d’absorption |
| Equilibrium Reactor (EREA) | Réacteur de conversion ou Réacteur d’équilibre |
| Gibbs Reactor (GIBS) | Réacteur de Gibbs |



Une simulation CHEMCAD est enregistrée avec ses résultats, de sorte que les courants du schéma de procédé importé sont comparés à ceux-ci. Les régulateurs et les références de courants sont listés comme non convertis.

###### PRO/II







| **Unité PRO/II** | **Objet DWSIM** |
|:---|:---|
| Mixer, Splitter | Mélangeur, Diviseur |
| Flash | Ballon séparateur |
| Valve, Pump, Compressor, Expander | le même objet |
| HX | Réchauffeur, Refroidisseur ou Échangeur de chaleur |
| Column | Colonne de distillation ou Colonne d’absorption |



#### Paquets de propriétés

La méthode de propriétés de la source est traduite vers le paquet DWSIM qui lui correspond. Peng-Robinson, Soave-Redlich-Kwong, NRTL, UNIQUAC, Wilson, UNIFAC, Chao-Seader, Grayson-Streed et les tables de vapeur d’eau vont vers le paquet de même nom. Une variante d’une méthode (une fonction alpha modifiée, une règle de mélange propre, un autre modèle de phase vapeur) va vers le paquet standard et est signalée comme approximative. Les paquets d’amines et de gaz acides vont vers le paquet CO2 Capture, les méthodes d’eaux acides vers Eaux acides (*Sour Water*), les paquets de glycols vers Glycol (NRTL) et les méthodes d’électrolytes vers NRTL électrolytes (*Electrolyte NRTL*). Ces paquets nécessitent le niveau d’abonnement qui les inclut.

Les paramètres d’interaction sont exclus : DWSIM utilise les valeurs de ses propres bases de données, et la page Construction indique combien de paramètres le fichier source contenait. Après l’importation, vérifiez les paramètres binaires des couples qui comptent pour le procédé.

#### Opérations logiques

Les spécifications de conception, les calculateurs, les feuilles de calcul, les opérations set et adjust et les régulateurs sont listés dans la page Unités comme non convertis, avec ce que chacun fait dans la source. La valeur trouvée par une telle opération se trouve généralement déjà dans le fichier, comme spécification de l’unité sur laquelle elle agit, de sorte que le schéma de procédé importé converge au même point. Pour que DWSIM suive une modification comme le fait la source, ajoutez après l’importation un Ajustement, un bloc Spécification ou un script.

