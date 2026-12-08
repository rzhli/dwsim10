# Simulation

#### Interface utilisateur

Lorsque vous créez une simulation, avec la carte Nouvelle simulation (*New Simulation*) de l’écran d’accueil ou avec le menu Fichier, DWSIM ouvre par-dessus l’assistant **Nouvelle simulation** (Section [Assistant Nouvelle simulation](#sec:new-simulation-wizard)). Les paramètres que l’assistant écrit restent dans la **fenêtre de configuration** (Figure [3](#fig:figura-config)), où vous pouvez les modifier à tout moment. La fenêtre de configuration comporte les onglets suivants:

- ***Constituants* -** Ajoutez des constituants à la simulation ou retirez-en, et utilisez les utilitaires de fractions pétrolières (pseudo-constituants).

- ***Base* -** Configuration du paquet de propriétés (*Property Package*), choix de l’algorithme de flash d’équilibre de phases et autres paramètres avancés du modèle thermodynamique.

- ***Système* **d’unités** -** Gestion des systèmes d’unités.

- ***Comportement*** - Options pour contrôler certains comportements de l’environnement de construction du schéma de procédé.

- ***Propriétés des objets*** - Définition des propriétés des objets à afficher dans les tableaux flottants du schéma de procédé.

- ***Informations* -** Informations sur la simulation (titre, auteur et description), format des nombres et paramètres de mot de passe.

#### Assistant Nouvelle simulation {#sec:new-simulation-wizard}

L’assistant Nouvelle simulation (*New Simulation*) configure une nouvelle simulation en quelques étapes, qui sont listées sur son côté gauche (Figure [1](#fig:newsim-start)). Précédent (*Back*) et Suivant (*Next*) permettent de passer d’une étape à l’autre, et vous pouvez cliquer sur une étape que vous avez déjà visitée pour y revenir. Lorsque vous cliquez sur **Terminer** (*Finish*), l’assistant complète la simulation. Si vous cliquez sur **Annuler** (*Cancel*), l’assistant annule ce qu’il a fait, et la simulation reste telle qu’elle était avant l’ouverture de l’assistant. Les interfaces classique et multiplateforme affichent le même assistant, avec les mêmes étapes.



<a id="fig:newsim-start"></a>
![<span id="fig:newsim-start" data-label="fig:newsim-start"></span>L’étape Point de départ (<em>Starting Point</em>) de l’assistant Nouvelle simulation (<em>New Simulation</em>).](images/screens111/newsim_start.png)

*Figure 1: <span id="fig:newsim-start" data-label="fig:newsim-start"></span>L’étape Point de départ (<em>Starting Point</em>) de l’assistant Nouvelle simulation (<em>New Simulation</em>).*



Les étapes sont les suivantes:

- **Point de départ (*Starting Point*):** vous partez d’une simulation vierge, d’un procédé du catalogue ou d’un exemple prêt à l’emploi. Si vous choisissez un exemple, l’assistant ferme la nouvelle simulation et l’écran d’accueil affiche sa page Exemples et cas (*Examples and Cases*). Cette option apparaît lorsque la nouvelle simulation est la seule ouverte. Lorsque l’assistant IA est installé, vous pouvez aussi lui décrire le procédé, et l’assistant IA construit la simulation à partir de votre description.

- **Procédé (*Process*):** cette étape apparaît lorsque vous partez d’un procédé du catalogue. Vous choisissez une industrie et un procédé, ou vous trouvez le procédé avec la zone de recherche, et le panneau de droite le décrit et liste ses constituants, son paquet de propriétés, ses réactions, son système d’unités et son schéma de procédé initial. Sous la liste, **Lorsque vous cliquez sur Terminer** (*When you click Finish*) choisit si l’assistant laisse le schéma de procédé vide, construit le schéma de procédé initial du procédé ou demande à l’assistant IA de le construire. La sous-section Procédé de Configuration d’une simulation, dans la partie multiplateforme, décrit cette étape en détail (Section [Procédé](12-configuration-dune-simulation.md#sec:process-catalog)).

- **Constituants (*Compounds*):** vous cochez les constituants de la simulation. La zone de recherche trouve un constituant par son nom, sa formule ou son numéro CAS, et Entrée coche le premier résultat. **Afficher les propriétés** (*Show the Properties*) affiche les données du constituant sélectionné. **Ajouter depuis d’autres sources** (*Add From Other Sources*) ajoute des constituants depuis les bibliothèques Thermo et Chemicals, depuis des sources en ligne, depuis un fichier JSON ou depuis l’index local ThermoData, crée des fractions pétrolières et crée un constituant à partir de groupes UNIFAC. Lorsque vous partez d’un procédé, ses constituants sont déjà cochés.

- **Réactions (*Reactions*):** cette étape n’apparaît que lorsque DWSIM trouve des réactions entre les constituants choisis dans sa bibliothèque de réactions de combustion, cinétiques, catalytiques, acide-base et de précipitation. Vous cochez les réactions dont la simulation a besoin, et lorsque vous cliquez sur Terminer, l’assistant les ajoute au jeu de réactions par défaut.

- **Paquet de propriétés (*Property Package*):** l’assistant recommande jusqu’à trois paquets de propriétés pour les constituants choisis, chacun avec la raison du choix (Figure [2](#fig:newsim-package)), et la liste en dessous contient tous les autres paquets. Si vous cliquez sur une recommandation ou choisissez un paquet dans la liste, l’assistant l’ajoute au tableau des paquets de propriétés de la simulation, où vous pouvez le renommer, le configurer ou le retirer. **Phases dans le flash** (*Phases in the flash*) définit les phases que le flash calcule.

- **Unités et options (*Units and Options*):** vous choisissez le système d’unités, et vous pouvez le modifier ou en créer un nouveau. L’étape définit aussi le comportement de DWSIM pendant que vous construisez le schéma de procédé (modification d’un objet par un double clic, résolution intelligente, flash de secours, annuler et rétablir), le nom de la simulation et les formats des nombres.



<a id="fig:newsim-package"></a>
![<span id="fig:newsim-package" data-label="fig:newsim-package"></span>L’étape Paquet de propriétés (<em>Property Package</em>) de l’assistant Nouvelle simulation (<em>New Simulation</em>).](images/screens111/newsim_package.png)

*Figure 2: <span id="fig:newsim-package" data-label="fig:newsim-package"></span>L’étape Paquet de propriétés (<em>Property Package</em>) de l’assistant Nouvelle simulation (<em>New Simulation</em>).*



La recommandation suit des règles simples sur les constituants. Par exemple, l’eau seule reçoit les tables de vapeur d’eau, des sels ou des ions dans l’eau reçoivent un paquet pour électrolytes, des hydrocarbures avec des gaz légers reçoivent une équation d’état cubique, et des constituants polaires reçoivent un modèle de coefficients d’activité. Si un paquet recommandé n’est pas installé, l’assistant l’ignore.

Lorsque vous cliquez sur **Terminer**, l’assistant ajoute à la simulation les constituants, les paquets de propriétés et les réactions, définit les unités et les options, et construit le schéma de procédé initial si vous l’avez demandé. Vous pouvez ensuite modifier tout ce que l’assistant définit, dans la fenêtre de configuration.

#### Configuration



<a id="fig:figura-config"></a>
![<span id="fig:figura-config" data-label="fig:figura-config"></span>Fenêtre de configuration de la simulation.](images/screens84/1.png)

*Figure 3: <span id="fig:figura-config" data-label="fig:figura-config"></span>Fenêtre de configuration de la simulation.*



La fenêtre de configuration de la simulation (Figure [3](#fig:figura-config)) est l’interface où se trouvent toutes les fonctions de configuration et de personnalisation d’une simulation dans DWSIM. Dans cette fenêtre, l’utilisateur peut gérer les constituants de la simulation et le paquet de propriétés (modèle thermodynamique), configurer l’environnement des réactions, le système d’unités et le format des nombres, entre autres options.

> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">Vous pouvez accéder à la fenêtre de configuration de la simulation à tout moment lorsqu’une simulation est ouverte dans DWSIM. Les modifications effectuées par son intermédiaire ont un effet immédiat sur la simulation.</span> |
> |:---|:--:|

##### Composants/constituants

DWSIM a besoin de deux informations essentielles pour démarrer correctement une simulation. La première concerne les ***composants*** (ou ***constituants***) disponibles. DWSIM est fourni avec six bases de données de constituants par défaut (DWSIM, ChemSep, Biodiesel, CoolProp, ChEDL et Electrolytes), pour un total de plus de 1500 constituants disponibles pour votre simulation.

Pour ajouter un constituant à la simulation, sélectionnez-le dans la liste de gauche et cliquez sur **Ajouter \>** (*Add \>*). Pour retirer un constituant ajouté, sélectionnez-le dans la liste de droite et cliquez sur **\< Retirer**. Pour afficher les données d’un constituant d’une liste, cliquez sur le bouton **Afficher les données** correspondant.

DWSIM permet aussi d’importer toutes les données d’un constituant à partir de **sources en ligne** (*Online Sources*) ou de **fichiers JSON**, avec le menu Ajouter depuis d’autres sources (*Add From Other Sources*) de l’assistant Nouvelle simulation (*New Simulation*) ou avec les boutons du panneau Paramètres de la simulation (*Simulation Settings*). Si vous trouvez dans ces sources un constituant disposant d’un ensemble minimal de données, vous pouvez l’ajouter directement à la simulation sans autre action.

Les **fichiers** **JSON** sont exportés à partir de l’utilitaire Créateur de composés (*Compound Creator*) ou de l’outil de visualisation des propriétés des corps purs.

##### Base

###### Paquets de propriétés

Le paquet de propriétés est un ensemble de méthodes et de modèles pour le calcul des propriétés physiques et chimiques des courants de matière de la simulation. Il se compose d’un modèle thermodynamique - une équation d’état ou un modèle hybride - et de méthodes de calcul des propriétés, comme la tension superficielle de la phase liquide. La figure [4](#fig:figura-PP) montre l’interface de configuration du paquet de propriétés.

DWSIM permet d’ajouter plusieurs paquets de propriétés à une même simulation. Les paquets de propriétés peuvent être associés individuellement à n’importe quelle opération unitaire et à n’importe quel courant de matière. Chaque paquet de propriétés a ses propres paramètres, même si deux paquets ou plus sont du même type.



<a id="fig:figura-PP"></a>
![<span id="fig:figura-PP" data-label="fig:figura-PP"></span>Interface de configuration du paquet de propriétés.](images/screens100/16.png)

*Figure 4: <span id="fig:figura-PP" data-label="fig:figura-PP"></span>Interface de configuration du paquet de propriétés.*



Si le paquet de propriétés sélectionné a une propriété modifiable, le bouton « Configurer » (*Configure*) devient cliquable et l’utilisateur peut cliquer dessus pour afficher la fenêtre de configuration du paquet de propriétés.



<a id="fig:figura-PP3"></a>
![<span id="fig:figura-PP3" data-label="fig:figura-PP3"></span>Fenêtre de configuration du paquet de propriétés (1).](images/screens64/ppconfig_new1.png)

*Figure 5: <span id="fig:figura-PP3" data-label="fig:figura-PP3"></span>Fenêtre de configuration du paquet de propriétés (1).*



###### Options de configuration du paquet de propriétés

Certains paquets de propriétés disposent d’options de configuration supplémentaires qui permettent à l’utilisateur de contrôler plus finement les calculs thermodynamiques. Ce sont:

- *Utiliser la correction de translation de volume de Péneloux (EOS PR/SRK uniquement)*

Cette option est disponible pour les paquets de propriétés PR et SRK. Elle active la correction des masses volumiques calculées par l’équation d’état grâce à un facteur de correction appelé *coefficient de translation de volume*. Cette option n’est effective que si l’équation d’état est sélectionnée comme méthode de calcul de la masse volumique du liquide (*Liquid Density*).

- *Ignorer la limite maximale de salinité (paquet de propriétés Eau de mer IAPWS-08 uniquement)*

Ignore la valeur maximale de salinité prise en charge (0.12 kg/kg) pour les calculs et n’affiche aucun avertissement. Utilisez 0 pour désactiver cette option et 1 pour l’activer. Si l’option est activée, la salinité calculée est transmise directement aux routines de calcul des propriétés, sans autre vérification. Si elle est désactivée, la valeur maximale de 0.12 est utilisée lorsque la salinité calculée est plus élevée, et un message d’avertissement s’affiche dans la fenêtre du journal du schéma de procédé.

- *Calculer les points de bulle et de rosée aux conditions du courant*

Cochez cette case si vous voulez que DWSIM calcule les points de bulle et de rosée aux conditions spécifiées sur chaque courant de matière. Les valeurs calculées ne sont affichées que si le courant est à l’équilibre liquide-vapeur. Les calculs ne sont pas très rapides, utilisez donc cette option avec prudence et seulement si nécessaire.

###### Paramètres de calcul de flash (équilibre) du paquet de propriétés



<a id="fig:figura-PP3-1"></a>
![<span id="fig:figura-PP3-1" data-label="fig:figura-PP3-1"></span>Paramètres de calcul d’équilibre du paquet de propriétés.](images/screens84/3.png)

*Figure 6: <span id="fig:figura-PP3-1" data-label="fig:figura-PP3-1"></span>Paramètres de calcul d’équilibre du paquet de propriétés.*



- ***Type de calcul d’équilibre de phases***

Le type de calcul par défaut considère une phase vapeur et deux phases liquides. Cochez la case « Gérer les solides » (*Handle Solids*) pour inclure la phase solide dans le mode de calcul d’équilibre par défaut.

Choisissez une autre valeur pour ce paramètre si la valeur par défaut provoque des erreurs de convergence dans la simulation.

- ***Méthode numérique***

Vous pouvez choisir parmi trois approches différentes pour calculer les équilibres de phases: boucles imbriquées (par défaut), Inside-Out et minimisation de Gibbs. Si un optimiseur externe est disponible, vous pouvez en sélectionner un dans la liste déroulante Solveur externe (*External Solver*) pour l’utiliser en mode de minimisation de Gibbs.

- ***Procédure de secours***

Sélectionnez un mode de calcul de secours si le calcul principal des équilibres de phases échoue. Vous pouvez choisir l’une des options suivantes:

1.  Équilibre liquide-vapeur rigoureux: effectue un calcul d’équilibre liquide-vapeur avec le paquet de propriétés actuellement sélectionné.

2.  Équilibre liquide-vapeur idéal: effectue un calcul d’équilibre liquide-vapeur avec le paquet de propriétés Loi de Raoult.

3.  Ne pas calculer l’équilibre: n’effectue aucun calcul d’équilibre.

4.  Lever une erreur/exception: c’était le comportement par défaut des anciennes versions de DWSIM.

- ***Forcer les calculs de flash pression-enthalpie (PH)***

Si cette option est activée, toutes les demandes de flash pression-température émises par les opérations unitaires sont remplacées par des flashs pression-enthalpie.

- ***Valider les résultats du flash d’équilibre***

Si cette option est activée, DWSIM vérifie l’énergie de Gibbs du mélange avant et après le calcul de flash d’équilibre. Si l’énergie de Gibbs *augmente* après le calcul (elle devrait toujours *diminuer* lorsqu’il y a une séparation de phases), un message d’erreur est affiché et le calcul du schéma de procédé est interrompu.

- ***Appliquer un algorithme d’identification des phases après les calculs d’équilibre***

Cochez cette case pour appliquer un algorithme d’identification à chaque phase une fois le calcul d’équilibre terminé. Cela peut être utile pour les constituants supercritiques qui se comportent comme un liquide à haute pression et à haute température, ou pour des mélanges particuliers qui présentent un comportement d’équilibre liquide-liquide à basse température et que les algorithmes de flash identifient à tort comme liquide-vapeur.

Consultez le wiki de DWSIM pour plus d’informations sur l’algorithme d’identification des phases.

###### Solides forcés

Utilisez l’option Solides forcés (*Forced Solids*) pour définir les constituants qui seront toujours dans la phase solide (*Solid Phase*).

###### Remplacements de propriétés

Depuis la version 5.1 de DWSIM, vous pouvez remplacer les propriétés de phase calculées par des scripts Python. Cela peut être utile si la propriété calculée est très éloignée de la valeur attendue, ou si vous avez besoin d’inclure des règles de mélange avancées pour calculer les propriétés d’une phase mélangée.

Pour plus d’informations, consultez la page [Overriding Calculated Properties](https://dwsim.inforside.com.br/wiki/index.php?title=Overriding_Calculated_Properties) du wiki.

###### Guide de sélection du paquet de propriétés

La plupart des modèles thermodynamiques ont des paramètres d’interaction binaire ajustés pour reproduire des données expérimentales. Vérifiez toujours que le modèle thermodynamique sélectionné dispose, si nécessaire, de paramètres d’interaction pour les constituants de la simulation. Pour afficher la liste des paramètres d’interaction, ouvrez la fenêtre de configuration du paquet de propriétés et allez à l’onglet Paramètres d’interaction (*Interaction Parameters*).

Chaque fois que c’est possible, il faut soit utiliser des données expérimentales pour vérifier les propriétés prédites, soit utiliser ces données pour ajuster des modèles thermodynamiques adaptés. DWSIM dispose d’un outil pour régresser des données expérimentales et calculer des paramètres d’interaction binaire pour divers modèles thermodynamiques.

###### Gaz non polaires à basse pression (\< 10 atm) {#gaz-non-polaires-à-basse-pression-10-atm}

Utilisez le paquet de propriétés Loi de Raoult. Il suppose que les deux phases (gaz et liquide) sont idéales.

###### Gaz non polaires à haute pression (\> 10 atm) {#gaz-non-polaires-à-haute-pression-10-atm}

Utilisez l’un des modèles d’équation d’état, comme Peng-Robinson, Soave-Redlich-Kwong et PRSV2.

###### Gaz polaires à haute pression (\> 10 atm) {#gaz-polaires-à-haute-pression-10-atm}

Utilisez le paquet de propriétés PRSV2. Vérifiez qu’il dispose des paramètres nécessaires pour votre système, car DWSIM manque de nombreux paramètres pour ce modèle. S’il n’en dispose pas, revenez à un modèle d’équation d’état comme PR ou SRK.

###### Systèmes à forte teneur en hydrogène

Vous pouvez utiliser le modèle de Chao-Seader, de Grayson-Streed ou de Lee-Kesler-Plöcker. Le modèle LKP est très lent, mais il peut être plus fiable selon le système. Le modèle LKP est très sensible aux valeurs des paramètres d’interaction utilisées. LKP attribue à l’hydrogène les constantes critiques effectives de Gunn, Chueh et Prausnitz, avec lesquelles les paramètres d’interaction de l’hydrogène de sa table ont été ajustés, et il estime le paramètre d’une paire absente de la table lorsque l’un des constituants est un hydrocarbure ou une fraction pétrolière et que l’autre est l’hydrogène, un hydrocarbure plus léger, l’azote, le monoxyde de carbone, le dioxyde de carbone ou le sulfure d’hydrogène. Les hydrocarbures dont les températures critiques sont dans un rapport de 1.3, ainsi que toutes les autres paires, prennent la valeur 1. L’éditeur de paramètres affiche les estimations; les valeurs de la table et celles saisies par l’utilisateur sont conservées.

###### Séparation de l’air / systèmes de réfrigération {#séparation-de-lair-systèmes-de-réfrigération}

Utilisez le paquet de propriétés CoolProp.

###### Simulations vapeur/eau

Utilisez le paquet de propriétés Tables de vapeur.

###### Produits chimiques polaires

Utilisez l’un des modèles de coefficient d’activité, comme NRTL ou UNIQUAC. Si aucun paramètre d’interaction n’est disponible pour votre système, vous pouvez vous rabattre sur l’un des modèles de type UNIFAC. UNIFAC modifié (NIST) est recommandé.

###### Systèmes sel/eau

Utilisez le paquet de propriétés Eau de mer.

##### Systèmes d’unités

DWSIM comporte trois systèmes d’unités de base: le ***système SI*** (sélectionné par défaut), le ***système CGS*** et le ***système anglais (impérial)***. Le système d’unités de la simulation peut être consulté et modifié dans la section « Système d’unités » de l’onglet « Options » de la fenêtre de configuration de la simulation (Figure [7](#fig:figura-SU)).



<a id="fig:figura-SU"></a>
![<span id="fig:figura-SU" data-label="fig:figura-SU"></span>Interface de configuration du système d’unités.](images/screens84/7.png)

*Figure 7: <span id="fig:figura-SU" data-label="fig:figura-SU"></span>Interface de configuration du système d’unités.*



Des boutons sont disponibles dans cette interface pour créer des systèmes d’unités personnalisés et les enregistrer ou les charger. Il faut rappeler que les systèmes d’unités peuvent aussi être modifiés à tout moment pendant la simulation - les changements sont appliqués immédiatement.

##### Comportement

###### Options de comportement des objets du schéma de procédé

- ***Ignorer le calcul d’équilibre dans les courants bien définis***

Indique au solveur du schéma de procédé d’éviter un travail inutile et d’ignorer les calculs d’équilibre dans les courants de matière connectés à des ports spécifiques, comme les sorties d’un ballon séparateur et d’une colonne de distillation.

- ***Forcer la phase du courant de matière***

Vous pouvez remplacer la phase d’équilibre de **tous** les courants de matière du schéma de procédé en donnant à cette propriété la valeur souhaitée (*Vapeur*, *Liquide* ou *Solide*). La valeur par défaut est *Ne pas forcer*.

Lorsque cette propriété est définie sur l’un des noms de phase (*Vapeur*, *Liquide* ou *Solide*), le calcul d’équilibre est ignoré pour tous les courants de matière et tous les constituants sont placés dans la phase sélectionnée, avec la même composition que le mélange.

- ***Forcer le calcul des objets même lorsque les paramètres d’entrée ne changent pas***

C’est la fonction principale du solveur d’objets intelligent (Smart Object Solver) ajouté dans la version 8.4. Vous pouvez la désactiver en décochant la case correspondante.

- ***Mode de calcul des blocs de spécification***

Vous pouvez définir comment et quand les blocs de spécification sont calculés dans le schéma de procédé.

###### Format des nombres

- ***Schéma de formatage des valeurs numériques:*** sélectionne le format des nombres en général.

- ***Schéma de formatage de la composition des courants:*** sélectionne le format des compositions des courants.

###### Général

- ***Activer Annuler/Rétablir:*** permet au schéma de procédé de revenir rapidement à un état antérieur.

- ***Inclure les messages du schéma de procédé lors de l’enregistrement du fichier:*** à des fins de débogage, les messages du journal sont ajoutés par défaut au fichier du schéma de procédé.



<a id="fig:figura-NF-2"></a>
![<span id="fig:figura-NF-2" data-label="fig:figura-NF-2"></span>Interface des paramètres de comportement.](images/screens86/behavior_86.png)

*Figure 8: <span id="fig:figura-NF-2" data-label="fig:figura-NF-2"></span>Interface des paramètres de comportement.*



##### Informations

Dans le groupe « Description », il est possible de modifier certaines informations sur la simulation active (titre, auteur et description). Vous pouvez aussi définir un mot de passe pour empêcher n’importe qui d’ouvrir la simulation, mais cette fonction ne marche qu’avec le format de fichier de simulation XML compressé (\*.dwxmz).



<a id="fig:figura-NF"></a>
![<span id="fig:figura-NF" data-label="fig:figura-NF"></span>Interface des paramètres d’informations.](images/screens100/04.png)

*Figure 9: <span id="fig:figura-NF" data-label="fig:figura-NF"></span>Interface des paramètres d’informations.*



##### Tableaux de propriétés

Dans la section « Tableaux de propriétés », vous pouvez définir les propriétés qui seront affichées pour chaque type d’objet lorsque vous passez la souris sur les objets du schéma de procédé. La liste des propriétés est enregistrée simulation par simulation.



<a id="fig:figura-NF-1"></a>
![<span id="fig:figura-NF-1" data-label="fig:figura-NF-1"></span>Interface des paramètres des tableaux de propriétés.](images/screens84/8.png)

*Figure 10: <span id="fig:figura-NF-1" data-label="fig:figura-NF-1"></span>Interface des paramètres des tableaux de propriétés.*





<a id="fig:figura-NF-1-1"></a>
![<span id="fig:figura-NF-1-1" data-label="fig:figura-NF-1-1"></span>Les propriétés sélectionnées dans l’image précédente sont affichées sur le schéma de procédé pour les courants de matière.](images/screens84/9.png)

*Figure 11: <span id="fig:figura-NF-1-1" data-label="fig:figura-NF-1-1"></span>Les propriétés sélectionnées dans l’image précédente sont affichées sur le schéma de procédé pour les courants de matière.*



#### Modélisation du procédé (construction du schéma de procédé)

Après la configuration de la simulation, l’utilisateur arrive dans la fenêtre principale de la simulation (Figure [12](#fig:figura-JanelaSImulacao)). Dans cette fenêtre, nous pouvons souligner les zones suivantes:



<a id="fig:figura-JanelaSImulacao"></a>
![<span id="fig:figura-JanelaSImulacao" data-label="fig:figura-JanelaSImulacao"></span>Fenêtre de simulation de DWSIM.](images/screens88/Captura de tela 2024-07-09 141013.png)

*Figure 12: <span id="fig:figura-JanelaSImulacao" data-label="fig:figura-JanelaSImulacao"></span>Fenêtre de simulation de DWSIM.*



- ***Barre de menus***: gestion des fichiers, disposition des fenêtres, aide, paramètres de la simulation, commandes du solveur, boutons annuler/rétablir.

- Fenêtre ***Objets du schéma de procédé*** (*Flowsheet Objects*), avec la palette: elle présente les objets qui peuvent être ajoutés au PFD en les faisant glisser;

- Fenêtre ***Liste des objets du schéma de procédé***: elle contient une liste consultable des objets du schéma de procédé, avec des raccourcis pour modifier, renommer et supprimer des éléments;

- Fenêtre ***Courants de matière*** (*Material Streams*): elle liste les courants de matière du schéma de procédé et leurs propriétés calculées;

- Fenêtre ***Schéma de procédé*** (*Flowsheet*): zone de construction et de modification du schéma de procédé;

- Fenêtre ***Informations*** (*Information*): informations générales sur la simulation active;

- Fenêtre ***Feuille de calcul*** (*Spreadsheet*): elle affiche la feuille de calcul, un utilitaire pour effectuer des opérations mathématiques avec les données fournies par les objets de la simulation en cours;

- Fenêtre ***Graphiques*** (*Charts*): elle sert à créer et à afficher des graphiques à partir d’objets du schéma de procédé ou de données de la feuille de calcul;

- Fenêtre ***Gestionnaire de scripts*** (*Script Manager*): elle affiche le gestionnaire de scripts, qui peut servir à écrire des scripts Python pour automatiser certaines tâches de simulation.

Lorsque DWSIM fonctionne sous Windows, les fenêtres de simulation peuvent être repositionnées librement, et l’information sur leur disposition est enregistrée avec le reste des données de la simulation. Pour repositionner une fenêtre, l’utilisateur doit cliquer avec le bouton gauche de la souris sur la barre supérieure de la fenêtre et la faire glisser jusqu’à l’endroit souhaité. Un aperçu de la position de la fenêtre est affiché en bleu (Figure [13](#fig:figura-posicaojanelas)).



<a id="fig:figura-posicaojanelas"></a>
![<span id="fig:figura-posicaojanelas" data-label="fig:figura-posicaojanelas"></span>Repositionnement d’une fenêtre.](images/screens40/000036.png)

*Figure 13: <span id="fig:figura-posicaojanelas" data-label="fig:figura-posicaojanelas"></span>Repositionnement d’une fenêtre.*



##### Insertion d’objets du schéma de procédé

Pour ajouter un objet au schéma de procédé, vous pouvez:

- Utiliser l’élément de menu **Insérer \> Objet du schéma de procédé** (*Insert \> Flowsheet Object*) (raccourci clavier: Ctrl+A):




![Insertion d’un objet dans le schéma de procédé.](images/screens40/000021.png)

*Insertion d’un objet dans le schéma de procédé.*



- Faire glisser un élément de la fenêtre **Palette d’objets** située en bas du panneau du schéma de procédé:




![Insertion d’un objet dans le schéma de procédé en le faisant glisser depuis la fenêtre Palette d’objets.](images/screens88/Captura de tela 2024-07-09 141219.png)

*Insertion d’un objet dans le schéma de procédé en le faisant glisser depuis la fenêtre Palette d’objets.*



Les éléments d’une simulation (objets) qui peuvent être ajoutés au schéma de procédé sont:

- ***Courant de matière*** (*Material Stream*): sert à représenter la matière qui entre dans les limites de la simulation, en sort et traverse les opérations unitaires. L’utilisateur doit définir leurs conditions et leur composition pour que DWSIM calcule leurs propriétés en conséquence;

- ***Courant d’énergie*** (*Energy Stream*): sert à représenter l’énergie qui entre dans les limites de la simulation, en sort et traverse les opérations unitaires;

- ***Mélangeur*** (*Mixer*): sert à mélanger jusqu’à trois courants de matière en un seul, en exécutant tous les bilans de matière et d’énergie;

- ***Mélangeur d’énergie*** (*Energy Mixer*)***:*** mélange jusqu’à trois courants d’énergie en un seul;

- ***Diviseur*** (*Splitter*): opération unitaire de bilan de matière - divise un courant de matière en deux ou trois autres courants;

- ***Soupape*** (*Valve*): agit comme une perte de charge fixe pour le procédé, les propriétés du courant de matière de sortie étant calculées à partir du principe que la détente est un processus isenthalpique;

- ***Conduite*** (*Pipe*): simule un écoulement de fluide (monophasique ou diphasique). L’implémentation de la conduite dans DWSIM offre à l’utilisateur diverses options de configuration, notamment le transfert de chaleur vers l’environnement, ou même vers le sol dans le cas de conduites enterrées. Deux corrélations de calcul de la perte de charge sont disponibles: Beggs & Brill et Lockhart & Martinelli. Toutes deux se réduisent à l’équation de Darcy dans le cas d’un écoulement monophasique;

- ***Pompe*** (*Pump*): sert à fournir de l’énergie à un courant liquide sous forme de pression. Le processus est isenthalpique, et les non-idéalités sont prises en compte selon le rendement de la pompe, défini par l’utilisateur;

- ***Réservoir*** (*Tank*): dans la version actuelle de DWSIM, le réservoir agit comme une perte de charge fixe pour le procédé;

- ***Ballon séparateur*** (*Separator Vessel*): sert à séparer les phases vapeur et liquide d’un courant en deux autres courants distincts;

- ***Compresseur*** (*Compressor*): sert à fournir de l’énergie à un courant de vapeur sous forme de pression. Le processus idéal est isentropique (entropie constante) et les non-idéalités sont prises en compte selon le rendement du compresseur, défini par l’utilisateur;

- ***Détendeur*** (*Expander*): le détendeur sert à extraire de l’énergie d’un courant de vapeur à haute pression. Le processus idéal est isentropique (entropie constante) et les non-idéalités sont prises en compte selon le rendement du détendeur, défini par l’utilisateur;

- ***Réchauffeur*** (*Heater*): simule le chauffage d’un courant;

- ***Refroidisseur*** (*Cooler*): simule le refroidissement d’un courant;

- ***Réacteur de conversion*** (*Conversion Reactor*): simule un réacteur où ont lieu des réactions de conversion;

- ***Réacteur d’équilibre*** (*Equilibrium Reactor*): simule un réacteur où ont lieu des réactions d’équilibre;

- ***PFR***: simule un réacteur à écoulement piston (PFR);

- ***CSTR***: simule un réacteur parfaitement agité continu (CSTR);

- ***Colonne shortcut*** (*Shortcut Column*): simule une colonne de distillation simple avec des résultats approchés, obtenus par des calculs simplifiés;

- ***Colonne de distillation*** (*Distillation Column*): simule une colonne de distillation avec des modèles thermodynamiques rigoureux;

- ***Colonne d’absorption*** (*Absorption Column*): simule une colonne d’absorption avec des modèles thermodynamiques rigoureux;

- ***Absorbeur avec reflux*** (*Refluxed Absorber*): simule une colonne d’absorption avec reflux avec des modèles thermodynamiques rigoureux;

- ***Plaque à orifice*** (*Orifice Plate*)***:*** modèle pour simuler une plaque à orifice, utilisée pour la mesure du débit;

- ***Séparateur de constituants*** (*Component Separator*)***:*** modèle pour simuler un procédé générique de séparation de constituants;

- ***Opération unitaire personnalisée*** (*Custom Unit Operation*)***:*** un modèle défini par l’utilisateur à partir de scripts Python;

- ***Opération unitaire CAPE-OPEN*** (*CAPE-OPEN Unit Operation*)***:*** connecteur externe d’opération unitaire CAPE-OPEN pour ajouter des opérations unitaires CO dans DWSIM;

- ***Opération unitaire de feuille de calcul*** (*Spreadsheet Unit Operation*)***:*** opération unitaire dont le modèle est défini et calculé dans des fichiers de feuille de calcul (XLS/XLSX/ODS);

- ***Séparateur de solides*** (*Solids Separator*)***:*** modèle pour simuler un procédé générique de séparation de constituants solides;

- ***Filtre à gâteau continu*** (*Continuous Cake Filter*)***:*** modèle de filtre à gâteau continu pour la séparation de solides;

- ***Aéroréfrigérant 2*** (*Air Cooler 2*)***:*** opération unitaire qui sert à refroidir un courant de matière avec de l’air;

- ***Électrolyseur d’eau*** (*Water Electrolyzer*)***:*** modèle d’électrolyse pour produire de l’H2 à partir de l’eau;

- ***Pile à combustible PEM**:*** modèle de pile à combustible à membrane échangeuse de protons pour produire de l’énergie à partir d’H2 et d’O2;

- ***Turbine hydroélectrique*** (*Hydroelectric Turbine*)***:*** produit de l’énergie à partir d’un courant d’eau;

- ***Éolienne*** (*Wind Turbine*)***:*** produit de l’énergie à partir du vent;

- ***Panneau solaire*** (*Solar Panel*)***:*** produit de l’énergie à partir de l’énergie solaire;

- ***Réacteur de Gibbs (Reaktoro)**:*** réacteur chimique généraliste basé sur Reaktoro.

En outre, les opérations logiques suivantes sont disponibles dans DWSIM:

- ***Régulateur**:*** sert à rendre une variable égale à une valeur définie par l’utilisateur en modifiant la valeur d’une autre variable (indépendante);

- ***Spécification*** (*Specification*): sert à rendre une variable égale à une valeur qui est fonction d’une autre variable, d’un autre courant;

- ***Recyclage*** (*Recycle*): sert à mélanger de la matière aval avec de la matière amont dans un schéma de procédé,

- ***Recyclage d’énergie*** (*Energy Recycle*): sert à mélanger de l’énergie aval avec de l’énergie amont dans un schéma de procédé.

- ***Zone de saisie*** (*Input Box*)***:*** sert à modifier rapidement une propriété d’un objet;

- ***Commutateur*** (*Switch*)***:*** sert à faire passer la valeur d’une propriété d’un objet entre deux valeurs;

La figure [14](#fig:figura-matno-fluxog) montre un courant de matière ajouté au schéma de procédé par l’une des méthodes décrites ci-dessus. On peut observer que le courant est sélectionné et que son éditeur de propriétés est affiché sous forme de panneau dans la partie gauche de la fenêtre principale.



<a id="fig:figura-matno-fluxog"></a>
![<span id="fig:figura-matno-fluxog" data-label="fig:figura-matno-fluxog"></span>Un courant de matière dans le schéma de procédé.](images/screens58/cui_msonfs.png)

*Figure 14: <span id="fig:figura-matno-fluxog" data-label="fig:figura-matno-fluxog"></span>Un courant de matière dans le schéma de procédé.*



###### *Connexion des objets* {#connexion-des-objets-.unnumbered}

Les courants de matière représentent de la matière circulant entre les opérations unitaires. Il existe deux façons de connecter un courant de matière à une opération unitaire (ou *vice-versa*):

- Avec le menu contextuel activé par un clic droit sur l’objet (Figure [15](#fig:figura-contextmenu));



<a id="fig:figura-contextmenu"></a>
![<span id="fig:figura-contextmenu" data-label="fig:figura-contextmenu"></span>Menu contextuel de l’objet sélectionné.](images/screens58/cui_connect.png)

*Figure 15: <span id="fig:figura-contextmenu" data-label="fig:figura-contextmenu"></span>Menu contextuel de l’objet sélectionné.*



- Avec la fenêtre de l’éditeur de propriétés - section Connexions.



<a id="fig:figura-contextmenu2"></a>
![<span id="fig:figura-contextmenu2" data-label="fig:figura-contextmenu2"></span>Menu de sélection des connexions.](images/screens40/000039.png)

*Figure 16: <span id="fig:figura-contextmenu2" data-label="fig:figura-contextmenu2"></span>Menu de sélection des connexions.*



- Avec les boutons « Créer et connecter » (*Create and Connect*) des éditeurs d’objets. Lorsque vous cliquez sur ces boutons, DWSIM crée et connecte automatiquement des courants aux ports associés de l’objet sélectionné.



<a id="fig:figura-contextmenu2-1"></a>
![<span id="fig:figura-contextmenu2-1" data-label="fig:figura-contextmenu2-1"></span>Outil Créer et connecter.](images/screens40/000040.png)

*Figure 17: <span id="fig:figura-contextmenu2-1" data-label="fig:figura-contextmenu2-1"></span>Outil Créer et connecter.*



Un système avec détendeur et ses connexions est présenté sur la figure [18](#fig:figura-conexaorapida3).



<a id="fig:figura-conexaorapida3"></a>
![<span id="fig:figura-conexaorapida3" data-label="fig:figura-conexaorapida3"></span>Détendeur avec toutes les connexions correctement configurées.](images/screens58/cui_xpcon.png)

*Figure 18: <span id="fig:figura-conexaorapida3" data-label="fig:figura-conexaorapida3"></span>Détendeur avec toutes les connexions correctement configurées.*



###### *Déconnexion des objets* {#déconnexion-des-objets-.unnumbered}

Les outils pour déconnecter des objets les uns des autres se trouvent aux mêmes endroits que ceux de connexion.

###### *Suppression d’objets du schéma de procédé* {#suppression-dobjets-du-schéma-de-procédé-.unnumbered}

L’objet sélectionné peut être supprimé du schéma de procédé en appuyant sur la touche SUPPR du clavier ou avec le menu contextuel - élément « Supprimer » (*Delete*) (Figure [15](#fig:figura-contextmenu)).

###### Connexion automatique des objets ajoutés (*Auto-Connect Added Objects*)

C’est une nouvelle fonction de DWSIM v7.4.0. Elle active la connexion automatique entre les objets ajoutés et les objets proches.

Ce paramètre propose trois options différentes:

- **Non**: Aucune connexion automatique n’est effectuée lorsque vous ajoutez un objet au schéma de procédé.

- **Oui**: Lorsque vous ajoutez une nouvelle opération unitaire, des courants sont automatiquement ajoutés au schéma de procédé et connectés à ses ports.

- **Intelligent** (*Smart*): Lorsque vous ajoutez une nouvelle opération unitaire, les courants proches y sont connectés, et de nouveaux courants sont créés pour se connecter aux ports restants.

##### Gestion des données du procédé

###### Saisie des données du procédé {#saisie-des-données-du-procédé-.unnumbered}

Les données de procédé des objets (température, pression, débit, composition et/ou autres paramètres) peuvent être saisies dans la fenêtre de l’éditeur de propriétés (Figure [19](#fig:figura-visual1)). Les propriétés qui ne peuvent pas être modifiées (lecture seule) sont grisées.



<a id="fig:figura-visual1"></a>
![<span id="fig:figura-visual1" data-label="fig:figura-visual1"></span>Affichage des propriétés d’un objet dans la fenêtre de l’éditeur.](images/screens58/cui_edit1.png)

*Figure 19: <span id="fig:figura-visual1" data-label="fig:figura-visual1"></span>Affichage des propriétés d’un objet dans la fenêtre de l’éditeur.*



La plupart des propriétés peuvent être modifiées directement en saisissant une valeur dans la zone de texte et en appuyant sur ENTRÉE. DWSIM valide alors la nouvelle valeur de la propriété et déclenche le solveur du schéma de procédé.



<a id="fig:figura-editando1"></a>
![<span id="fig:figura-editando1" data-label="fig:figura-editando1"></span>Modification directe d’une propriété.](images/screens40/000042.png)

*Figure 20: <span id="fig:figura-editando1" data-label="fig:figura-editando1"></span>Modification directe d’une propriété.*



Vous pouvez aussi utiliser le convertisseur d’unités intégré pour convertir la valeur d’une propriété depuis les unités souhaitées vers les unités actuellement sélectionnées. Saisissez la valeur de la propriété dans la zone de texte et sélectionnez l’unité d’origine dans la liste déroulante située à droite. DWSIM convertit alors la valeur des unités sélectionnées dans la liste vers les unités réelles du système d’unités de la simulation.



<a id="fig:figura-editando2"></a>
![<span id="fig:figura-editando2" data-label="fig:figura-editando2"></span>Conversion de 50 C vers les unités de température actuelles (K).](images/screens40/000017.png)

*Figure 21: <span id="fig:figura-editando2" data-label="fig:figura-editando2"></span>Conversion de 50 C vers les unités de température actuelles (K).*





<a id="fig:figura-editando3"></a>
![<span id="fig:figura-editando3" data-label="fig:figura-editando3"></span>Valeur de température convertie (323.15 K).](images/screens40/000018.png)

*Figure 22: <span id="fig:figura-editando3" data-label="fig:figura-editando3"></span>Valeur de température convertie (323.15 K).*



Si toutes les propriétés de l’objet ont été correctement définies, DWSIM le calcule et sa représentation dans le schéma de procédé a une bordure bleue au lieu d’une rouge, ce qui indique que l’objet a été calculé avec succès (Figure [23](#fig:figura-objcalc)).



<a id="fig:figura-objcalc"></a>
![<span id="fig:figura-objcalc" data-label="fig:figura-objcalc"></span>Objets calculés.](images/screens58/cui_calcobj.png)

*Figure 23: <span id="fig:figura-objcalc" data-label="fig:figura-objcalc"></span>Objets calculés.*



##### Couper/copier/coller des objets

DWSIM prend aussi en charge la coupe, la copie et le collage d’objets du schéma de procédé à l’intérieur d’un schéma de procédé ou entre des schémas de procédé différents. Lorsque vous copiez des objets entre des schémas de procédé, DWSIM peut aussi copier des constituants et des paquets de propriétés d’un schéma de procédé vers un autre. Le comportement de couper/copier/coller est un paramètre de l’application et peut être défini dans le menu Paramètres généraux (*General Settings*) (Section [Autres](09-parametres-generaux.md#subsec:Other)).

##### Simulation

DWSIM est un simulateur de procédés séquentiel modulaire, c’est-à-dire que tous les calculs sont effectués module par module, selon les connexions entre les objets. Le calculateur vérifie si toutes les propriétés d’un objet sont définies et, si c’est le cas, transmet les données à l’objet aval et le calcule, en répétant ce processus en boucle jusqu’à ce qu’il atteigne un objet dont aucune connexion aval n’est reliée à un objet. Ainsi, tout le schéma de procédé peut être calculé autant de fois que nécessaire sans avoir à « dire » à DWSIM quel objet doit être calculé. En fait, cela se fait indirectement si l’utilisateur définit toutes les propriétés et effectue correctement toutes les connexions entre les objets.

**Le calcul de DWSIM démarre lorsque l’utilisateur modifie une propriété qui définit un objet.** Par exemple, modifier le débit massique d’un courant alors que sa température, sa pression et sa composition sont déjà bien définies active le calculateur de DWSIM.

Il est possible de contrôler le calculateur de DWSIM avec sa barre de boutons (Figure [24](#fig:figura-calculador)). Un clic sur le bouton <span class="image placeholder" original-image-src="screens58/cui_enablesolver.png" original-image-title="">image</span> active ou désactive le calculateur. Le bouton <span class="image placeholder" original-image-src="screens58/cui_solvebtn.png" original-image-title="">image</span> effectue un recalcul complet du schéma de procédé. Le calculateur de DWSIM est activé par défaut - s’il est désactivé, la modification d’une propriété est acceptée, mais elle **ne** recalcule **pas** l’objet ni ceux qui sont en aval dans le schéma de procédé. Le bouton <span class="image placeholder" original-image-src="screens58/cui_abortsolver.png" original-image-title="">image</span> arrête tout calcul en cours.



<a id="fig:figura-calculador"></a>
![<span id="fig:figura-calculador" data-label="fig:figura-calculador"></span>Barre de contrôle du calculateur de DWSIM.](images/screens58/cui_solverpanel.png)

*Figure 24: <span id="fig:figura-calculador" data-label="fig:figura-calculador"></span>Barre de contrôle du calculateur de DWSIM.*



Pendant que le calculateur de DWSIM travaille, des messages sont ajoutés à la fenêtre « Informations » (*Information*). Ces messages indiquent notamment à l’utilisateur si l’objet a été calculé avec succès ou si une erreur s’est produite pendant son calcul (Figure [25](#fig:figura-mensagem)).



<a id="fig:figura-mensagem"></a>
![<span id="fig:figura-mensagem" data-label="fig:figura-mensagem"></span>Un message du calculateur de DWSIM.](images/screens84/10.png)

*Figure 25: <span id="fig:figura-mensagem" data-label="fig:figura-mensagem"></span>Un message du calculateur de DWSIM.*



##### Résultats

Les résultats d’une simulation vont dans un rapport que vous construisez dans la fenêtre Rapport, que le menu Résultats (*Results*) ouvre dans les deux interfaces (Figure [26](#fig:figura-relat)). Un rapport est une liste de sections, et chaque section écrit une partie du document:

- **Schéma de procédé (*Process Flow Diagram*):** l’image de tout le schéma de procédé, ajustée à la page. Lorsqu’un schéma de procédé large tient mieux dans la page une fois pivoté, le rapport le fait pivoter de 90 degrés vers la gauche.

- **Base de simulation (*Simulation Basis*):** l’identification de la simulation, ses constituants, ses paquets de propriétés et ses réactions.

- **Tableau des courants:** les courants de matière en colonnes et leurs propriétés en lignes, suivis des courants d’énergie.

- **Récapitulatif des équipements:** les résultats de chaque opération unitaire.

- **Bilan de matière et d’énergie:** les alimentations, les produits et l’écart entre eux, pour le schéma de procédé et pour chaque opération unitaire.

- **Profils et courbes:** les graphiques des objets, comme les étages d’une colonne, la longueur d’une conduite ou d’un réacteur à écoulement piston et les courbes d’une pompe ou d’un compresseur.

- **Utilitaires:** les résultats des utilitaires attachés aux objets, comme les enveloppes de phases.

- **Analyse de sensibilité (*Sensitivity Analysis*) et optimisation:** les résultats de la dernière exécution de chaque étude, sous forme de tableaux et de graphiques. Le fichier de simulation conserve ces résultats, de sorte que le rapport les affiche une fois le fichier rouvert.

- **Simulation dynamique:** les variables suivies pendant l’exécution et les événements des programmes.

- **Diagnostics:** ce que la vérification du schéma de procédé (*Flowsheet Check*) trouve dans le schéma de procédé.

Une section apparaît dans la liste lorsque le schéma de procédé contient ce qu’elle rapporte, si bien qu’un schéma de procédé sans étude de sensibilité ne propose pas la section Analyse de sensibilité (*Sensitivity Analysis*). Dans l’édition Patreon, les études HAZOP, LOPA et Gestion des modifications (*Management of Change*) du schéma de procédé sont aussi des sections avec un abonnement Premium, et son Analyse technico-économique (*Techno-Economic Analysis*) et son Analyse du cycle de vie sont des sections avec un abonnement Premium+.

Pour chaque section, vous choisissez son titre, l’orientation de ses pages, si elle commence sur une nouvelle page, les objets et les propriétés qu’elle rapporte, ainsi que ses propres options. Lorsqu’aucun objet n’est coché, la section les couvre tous.

L’onglet Document définit le titre, le format de page, la couverture, la table des matières, le système d’unités et les formats de nombres du rapport, ainsi que son identité visuelle: entreprise, projet, numéro de document, révision, auteur, logo, couleur des titres et des en-têtes de tableaux, police du texte et note de pied de page de chaque page. La liste Police contient les polices de l’ordinateur, et le rapport utilise Calibri lorsque vous la laissez sur Par défaut. Le PDF est dessiné avec la police choisie, alors que les fichiers Word, Excel et HTML en portent le nom, si bien que l’ordinateur qui les ouvre doit disposer de cette police. Utiliser cette identité visuelle dans les nouveaux rapports conserve l’entreprise, l’auteur, la couleur, la police, la note de pied de page et le logo comme point de départ de chaque nouveau rapport.

Le bouton Nouveau démarre un rapport à partir d’un modèle: Rapport complet, Synthèse des courants (*Stream Summary*), Bilan thermique et matière, Rapport d’équipements ou Dépannage. Enregistrer le modèle (*Save Template*) enregistre le rapport actuel comme modèle personnel, et il apparaît ensuite dans la même liste pour toutes les simulations. Lorsqu’un modèle provient d’une autre simulation, DWSIM omet les sections et les objets que la simulation actuelle ne contient pas. Une simulation conserve autant de rapports que vous en créez, et ils sont enregistrés dans le fichier de simulation.

Actualiser l’aperçu (*Update Preview*) affiche les pages du rapport (Figure [27](#fig:figura-relat2)), et Exporter l’écrit au format PDF, Word (DOCX), Excel (XLSX), HTML, CSV ou texte brut. Le fichier Excel contient une feuille de calcul par tableau, avec les nombres sous forme de nombres. Un script écrit le même rapport avec la méthode GenerateReport de la FluentAPI, et un assistant IA l’écrit avec les outils de rapport du serveur MCP.



<a id="fig:figura-relat"></a>
![<span id="fig:figura-relat" data-label="fig:figura-relat"></span>La fenêtre Rapport, avec les sections du rapport et l’aperçu d’une page.](images/screens_report/report-window.png)

*Figure 26: <span id="fig:figura-relat" data-label="fig:figura-relat"></span>La fenêtre Rapport, avec les sections du rapport et l’aperçu d’une page.*





<a id="fig:figura-relat2"></a>
![<span id="fig:figura-relat2" data-label="fig:figura-relat2"></span>Une page du rapport.](images/screens_report/report-page.png)

*Figure 27: <span id="fig:figura-relat2" data-label="fig:figura-relat2"></span>Une page du rapport.*



#### Étude de sensibilité

L’utilitaire d’étude de sensibilité effectue des balayages paramétriques sur au plus deux variables indépendantes pour évaluer leur effet sur une ou plusieurs variables dépendantes du schéma de procédé. Chaque variable indépendante est balayée sur une plage définie par l’utilisateur, en points équidistants. Par exemple, balayer la température de 200 à 400 K en 9 points et la pression de 100 à 1000 kPa en 5 points produit une grille de 9 x 5 = 45 points, avec une résolution complète du schéma de procédé en chaque point de la grille. Le temps de calcul total augmente linéairement avec le nombre de points de la grille, si bien que les grandes grilles doivent être utilisées avec discernement.



<a id="fig:figura-SA1"></a>
![<span id="fig:figura-SA1" data-label="fig:figura-SA1"></span>Utilitaire d’analyse de sensibilité (1).](images/screens30/image0020.png)

*Figure 28: <span id="fig:figura-SA1" data-label="fig:figura-SA1"></span>Utilitaire d’analyse de sensibilité (1).*



L’utilitaire d’analyse de sensibilité repose sur des études de cas. Dans une même simulation, on peut définir plusieurs cas, chacun avec ses propres variables, plages et résultats. Ces cas sont enregistrés avec la simulation et ne peuvent pas être exportés vers d’autres simulations. Les résultats sont affichés dans un tableau, de sorte que les données peuvent être copiées et collées dans un autre logiciel spécialisé d’analyse de données ou envoyées directement au plugin de régression de données.

#### Optimisation du schéma de procédé

L’optimiseur multivariable (*Multivariate Optimizer*) de DWSIM traite les problèmes d’optimisation à une ou plusieurs variables, avec ou sans contraintes de bornes. La fonction objectif peut être soit une variable du schéma de procédé, soit une expression fonction d’autant de variables que nécessaire.

L’interface est très semblable à celle de l’analyse de sensibilité (*Sensitivity Analysis*). On peut définir plusieurs cas, chacun avec ses propres variables, plages et résultats. Ces cas sont enregistrés avec la simulation en cours et ne peuvent pas être exportés vers d’autres simulations.



<a id="fig:figura-MO-1"></a>
![<span id="fig:figura-MO-1" data-label="fig:figura-MO-1"></span>Utilitaire d’optimisation multivariable (1).](images/imagens16/0009.png)

*Figure 29: <span id="fig:figura-MO-1" data-label="fig:figura-MO-1"></span>Utilitaire d’optimisation multivariable (1).*



L’optimiseur permet de minimiser ou de maximiser une fonction objectif, qui peut être soit une seule variable du schéma de procédé, soit une expression définie par l’utilisateur qui fait intervenir plusieurs variables du schéma de procédé. Les variables indépendantes peuvent être bornées (contraintes de bornes). La convergence est contrôlée par un nombre maximal d’itérations et par une tolérance sur la variation de la valeur de la fonction objectif entre deux itérations successives. Une option permet de rétablir le schéma de procédé dans son état d’origine après l’optimisation, de sorte que les résultats optimisés sont rapportés uniquement dans la fenêtre de l’optimiseur, sans modifier durablement le schéma de procédé.

Pour définir les variables à utiliser dans le processus d’optimisation, on peut ajouter une variable en cliquant sur le bouton « + ». Une fois la ligne de variable ajoutée à la liste, on choisit un objet, puis la propriété souhaitée et le type de variable (IND pour indépendante, AUX pour auxiliaire ou DEP pour dépendante). Si nécessaire, on peut définir une limite inférieure et/ou supérieure pour les variables IND, dans le système d’unités actuel. Le nom de la variable est celui qui sera utilisé dans l’expression.

DWSIM ne prend en compte les bornes que pour les variables indépendantes. De plus, si la fonction objectif est une variable DEP et que vous avez défini plusieurs variables DEP, seule la première sera utilisée. Les variables AUX sont utilisées par une expression lorsque la fonction objectif est réglée pour évaluer l’expression. Pour supprimer une variable, il faut sélectionner une ligne en cliquant sur son en-tête avant d’appuyer sur le bouton « - ».



<a id="fig:figura-MO-2"></a>
![<span id="fig:figura-MO-2" data-label="fig:figura-MO-2"></span>Utilitaire d’optimisation multivariable (2).](images/imagens16/0010.png)

*Figure 30: <span id="fig:figura-MO-2" data-label="fig:figura-MO-2"></span>Utilitaire d’optimisation multivariable (2).*



Une fois toutes les variables définies et le cas configuré, l’optimisation peut être lancée en cliquant sur le bouton approprié - le bouton est alors désactivé. Après un certain temps, si l’optimisation converge, le bouton redevient actif, ce qui indique que le processus d’optimisation est terminé.



<a id="fig:figura-MO-3"></a>
![<span id="fig:figura-MO-3" data-label="fig:figura-MO-3"></span>Utilitaire d’optimisation multivariable (3).](images/imagens16/0011.png)

*Figure 31: <span id="fig:figura-MO-3" data-label="fig:figura-MO-3"></span>Utilitaire d’optimisation multivariable (3).*



#### Synthèse des bilans matière et énergie

Vous trouverez l’**outil Synthèse des bilans matière et énergie** (*Mass and Energy Balance Summary*) dans le menu Analyse du schéma (*Flowsheet Analysis*):



<a id="fig:figura-MO-3-1"></a>
![<span id="fig:figura-MO-3-1" data-label="fig:figura-MO-3-1"></span>Emplacement de l’outil Synthèse des bilans matière et énergie.](images/screens75/mebs1.png)

*Figure 32: <span id="fig:figura-MO-3-1" data-label="fig:figura-MO-3-1"></span>Emplacement de l’outil Synthèse des bilans matière et énergie.*



Cet outil vous donne une vue d’ensemble des équipements et de leur consommation/production d’énergie, ainsi que des rendements définis ou calculés, le cas échéant. Il comporte aussi une liste de tous les courants de matière et de leurs flux d’énergie associés (en SI, flux d’énergie = enthalpie x débit massique = kJ/kg x kg/s = kJ/s = kW).

En bas de la fenêtre de l’outil, vous trouverez le résidu du bilan de matière global du schéma de procédé et la consommation/production d’énergie totale du schéma de procédé.



<a id="fig:figura-MO-3-2"></a>
![<span id="fig:figura-MO-3-2" data-label="fig:figura-MO-3-2"></span>Outil Synthèse des bilans matière et énergie.](images/screens75/mebs2.png)

*Figure 33: <span id="fig:figura-MO-3-2" data-label="fig:figura-MO-3-2"></span>Outil Synthèse des bilans matière et énergie.*



#### Utilitaires

DWSIM comprend quelques utilitaires qui fournissent à l’utilisateur davantage d’informations sur le procédé simulé.

Les utilitaires (*Utilities*) peuvent être ajoutés aux objets du schéma de procédé et attachés à ceux-ci (élément de menu **Utilitaires \> Ajouter un utilitaire** (*Utilities \> Add Utility*)). Une fois attachés, ils sont enregistrés avec les données de la simulation et restaurés à la réouverture. Certaines données des utilitaires attachés peuvent être affichées dans les tableaux de propriétés et utilisées dans les études d’analyse de sensibilité et d’optimisation.




![Attachement d’utilitaires avec la fenêtre « Ajouter un utilitaire ».](images/screens40/000044.png)

*Attachement d’utilitaires avec la fenêtre « Ajouter un utilitaire ».*






![Attachement d’utilitaires avec les éditeurs d’objets.](images/screens40/000019.png)

*Attachement d’utilitaires avec les éditeurs d’objets.*



Les utilitaires ajoutés/attachés (*Attached Utilities*) sont visibles dans le menu contextuel situé dans les éditeurs d’objets, à droite de la zone de texte du nom de l’objet.



<a id="fig:figura-utPCV-1-2"></a>
![<span id="fig:figura-utPCV-1-2" data-label="fig:figura-utPCV-1-2"></span>Accès aux utilitaires attachés.](images/screens40/000045.png)

*Figure 34: <span id="fig:figura-utPCV-1-2" data-label="fig:figura-utPCV-1-2"></span>Accès aux utilitaires attachés.*



- ***Point critique vrai*** (*True Critical Point*) - utilitaire pour calculer le point critique vrai d’un mélange (Figure [35](#fig:figura-utPCV)).



<a id="fig:figura-utPCV"></a>
![<span id="fig:figura-utPCV" data-label="fig:figura-utPCV"></span>Utilitaires - Point critique vrai.](images/screens/snap0020.png)

*Figure 35: <span id="fig:figura-utPCV" data-label="fig:figura-utPCV"></span>Utilitaires - Point critique vrai.*



- ***Enveloppe de phases*** (*Phase Envelope*) - calcul de l’enveloppe d’équilibre de phases d’un courant de matière (Figure [36](#fig:figura-utDF));



<a id="fig:figura-utDF"></a>
![<span id="fig:figura-utDF" data-label="fig:figura-utDF"></span>Utilitaires - Enveloppe de phases.](images/screens34/0004.png)

*Figure 36: <span id="fig:figura-utDF" data-label="fig:figura-utDF"></span>Utilitaires - Enveloppe de phases.*



- ***Enveloppe binaire*** (*Binary Envelope*) - enveloppes spéciales pour les mélanges binaires (Figure [37](#fig:figura-utDB)).



<a id="fig:figura-utDB"></a>
![<span id="fig:figura-utDB" data-label="fig:figura-utDB"></span>Utilitaires - Enveloppe binaire.](images/screens36/snap019_.png)

*Figure 37: <span id="fig:figura-utDB" data-label="fig:figura-utDB"></span>Utilitaires - Enveloppe binaire.*



- ***Courbes de distillation*** (*Distillation Curves*) - les courbes TBP, ASTM D86, D1160, D2887 et EFV d’un courant, avec les propriétés d’un produit pétrolier (point d’éclair, masses volumiques, viscosités, points d’écoulement à froid et indice de cétane). Voir la Section [Courbes de distillation et propriétés des produits pétroliers](266-autres-proprietes.md#sec:distillation-curves).

- ***Propriétés à froid des produits pétroliers*** (*Petroleum Cold Flow Properties*) - propriétés spéciales des fractions pétrolières, comme l’indice de cétane, le point d’éclair, l’indice de réfraction, etc. (Figure [38](#fig:figura-utDB-1)).



<a id="fig:figura-utDB-1"></a>
![<span id="fig:figura-utDB-1" data-label="fig:figura-utDB-1"></span>Utilitaires - Propriétés à froid des produits pétroliers.](images/snaps/pic0011.png)

*Figure 38: <span id="fig:figura-utDB-1" data-label="fig:figura-utDB-1"></span>Utilitaires - Propriétés à froid des produits pétroliers.*



Les utilitaires calculent leurs propriétés pour un seul objet, qui est sélectionné dans leur propre fenêtre. Dans la majorité des cas, cet objet doit avoir été calculé pour pouvoir être sélectionné dans la fenêtre de l’utilitaire.

> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Veuillez consulter le manuel technique de DWSIM pour plus de détails sur les modèles et les méthodes utilisés par les utilitaires.*</span> |
> |:---|:--:|

#### Réactions chimiques

DWSIM classe les réactions chimiques en trois types: Conversion, où la conversion d’un réactif peut être spécifiée en fonction de la température; Équilibre, où la réaction est caractérisée par une constante d’équilibre K; et Cinétique/Catalytique hétérogène (*Heterogeneous Catalytic*), où la réaction est gouvernée par une expression de vitesse qui est fonction de la concentration des réactifs et/ou des produits et/ou d’un catalyseur.

> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Veuillez consulter le manuel technique de DWSIM et le guide des équipements et des utilitaires pour plus de détails sur les réactions chimiques et sur les réacteurs, respectivement.*</span> |
> |:---|:--:|

Les réactions chimiques de DWSIM sont gérées avec le **Gestionnaire de réactions chimiques** (*Chemical Reactions Manager*) (panneau **Paramètres de la simulation \> Réactions** (*Simulation Settings \> Reactions*)) (Figure [39](#fig:Chemical-Reactions-Manager.)):



<a id="fig:Chemical-Reactions-Manager."></a>
![<span id="fig:Chemical-Reactions-Manager." data-label="fig:Chemical-Reactions-Manager."></span>Gestionnaire de réactions chimiques.](images/screens58/cui_rm.png)

*Figure 39: <span id="fig:Chemical-Reactions-Manager." data-label="fig:Chemical-Reactions-Manager."></span>Gestionnaire de réactions chimiques.*



L’utilisateur peut définir diverses réactions, regroupées en *ensembles de réactions* (*Reaction Sets*). Ces ensembles de réactions listent toutes les réactions chimiques, et l’utilisateur doit activer uniquement celles qu’il veut rendre disponibles pour un ou plusieurs réacteurs, puisque le paramètre du réacteur est l’**ensemble de réactions** et non les réactions chimiques elles-mêmes. Dans la fenêtre de configuration de l’ensemble de réactions, il est aussi possible de définir l’ordre des réactions. Des indices égaux définissent des réactions parallèles (Figure [40](#fig:Reaction-Set-editor.)):



<a id="fig:Reaction-Set-editor."></a>
![<span id="fig:Reaction-Set-editor." data-label="fig:Reaction-Set-editor."></span>Éditeur d’ensemble de réactions.](images/snaps/pic0015.png)

*Figure 40: <span id="fig:Reaction-Set-editor." data-label="fig:Reaction-Set-editor."></span>Éditeur d’ensemble de réactions.*



Lorsque les réactions et leurs ensembles de réactions respectifs sont correctement définis, les ensembles sont disponibles pour la sélection dans la fenêtre de propriétés d’un réacteur de la simulation. Lorsqu’un calcul est demandé, le réacteur cherche alors les réactions actives dans l’ensemble sélectionné.

#### <span id="subsec:Componentes-hipotéticos-e" label="subsec:Componentes-hipotéticos-e"></span>Caractérisation des fractions pétrolières

DWSIM fournit trois outils de caractérisation des fractions pétrolières. L’un d’eux caractérise les fractions C7+ à partir de propriétés globales (Figure [41](#fig:figura-ps1)). Un autre caractérise le pétrole à partir d’une courbe de distillation ASTM ou TBP (Figure [42](#fig:Characterizing-petroleum-from)). Il existe aussi un outil pour créer des pseudo-constituants à partir de données tabulées.

###### ***- Caractérisation à partir des propriétés globales*** {#caractérisation-à-partir-des-propriétés-globales-.unnumbered}

La méthode elle-même exige un minimum d’informations pour générer les pseudo-constituants, mais plus l’utilisateur fournit de données, meilleurs sont les résultats (Figure [41](#fig:figura-ps1)). Il est recommandé que l’utilisateur fournisse au moins la densité de la fraction C7+. Les données de viscosité sont aussi très importantes.

L’outil ne fractionne que la fraction plus, et les fractions qu’il produit sont des fractions de cette fraction plus. Le reste du fluide, qu’une analyse de réservoir ou de gaz rapporte constituant par constituant, c’est-à-dire les inertes et les hydrocarbures légers, va dans la liste Composition définie (*Defined Composition*) située à côté: une ligne par constituant, avec son pourcentage du fluide total, sur une base molaire, massique ou de volume liquide. Les pseudo-constituants sont ensuite ramenés à ce que cette composition leur laisse, dans les proportions que la distribution leur a données, et les constituants définis sont sélectionnés dans la simulation et écrits dans le courant. Si vous laissez la liste vide, l’outil caractérise la fraction plus seule.

Ce qui peut y être déclaré se mesure par rapport à la fraction plus plutôt que par rapport à un point d’ébullition fixe, parce que la limite se déplace avec le fluide: les heptanes appartiennent à la composition définie d’un fluide C10+ et se trouvent à l’intérieur des pseudo-constituants d’un fluide C7+. La masse molaire du constituant le plus léger de la fraction plus, que l’outil demande déjà, sépare les deux, et la liste de constituants proposée dans chaque ligne en tient compte.



<a id="fig:figura-ps1"></a>
![<span id="fig:figura-ps1" data-label="fig:figura-ps1"></span>Utilitaire de caractérisation de la fraction pétrolière C7+.](images/snaps/pic0009.png)

*Figure 41: <span id="fig:figura-ps1" data-label="fig:figura-ps1"></span>Utilitaire de caractérisation de la fraction pétrolière C7+.*



###### ***- Caractérisation à partir des courbes de distillation*** {#caractérisation-à-partir-des-courbes-de-distillation-.unnumbered}

Cet outil prend les données d’une courbe de distillation ASTM ou TBP pour générer des pseudo-constituants. Il est aussi possible d’inclure des courbes de viscosité, de masse molaire et de densité pour améliorer la caractérisation.

L’interface a la forme d’un assistant, avec diverses options de personnalisation (Figure [42](#fig:Characterizing-petroleum-from)):



<a id="fig:Characterizing-petroleum-from"></a>
![<span id="fig:Characterizing-petroleum-from" data-label="fig:Characterizing-petroleum-from"></span>Caractérisation d’un pétrole à partir de courbes de distillation.](images/snaps/pf5.jpg)

*Figure 42: <span id="fig:Characterizing-petroleum-from" data-label="fig:Characterizing-petroleum-from"></span>Caractérisation d’un pétrole à partir de courbes de distillation.*



Une fois les pseudo-constituants créés, un courant de matière de composition définie est aussi créé, qui représente la fraction pétrolière caractérisée.

> 
>
> | *<span class="image placeholder" original-image-src="dialog-warning.png" original-image-title="">image</span>* | <span class="sans-serif">*Les hypo-constituants et les pseudo-constituants ne sont disponibles que dans la simulation où ils ont été générés, même si plusieurs simulations sont ouvertes dans DWSIM. Néanmoins, l’utilisateur peut exporter ces constituants dans un fichier et les importer dans une autre simulation.*</span> |
> |:---|:--:|

###### ***- Création en masse/par lots de pseudo-constituants*** {#création-en-massepar-lots-de-pseudo-constituants-.unnumbered}

L’outil Créer des pseudo-composés en masse (*Bulk Create Pseudocompounds*) peut servir à créer des pseudo-constituants par lots lorsque vous disposez des données nécessaires sous forme de tableau, ou d’une partie seulement de ces données. Si certaines données manquent, DWSIM peut les estimer avant d’exporter les constituants au format XML ou JSON ou de les ajouter au schéma de procédé (Figure [43](#fig:figura-ps1-1)).



<a id="fig:figura-ps1-1"></a>
![<span id="fig:figura-ps1-1" data-label="fig:figura-ps1-1"></span>Création en masse de pseudo-constituants.](images/screens82/bulkcreatepseudos.png)

*Figure 43: <span id="fig:figura-ps1-1" data-label="fig:figura-ps1-1"></span>Création en masse de pseudo-constituants.*



###### ***- Fractions légères*** {#fractions-légères-.unnumbered}

Une analyse de pétrole brut rapporte ses fractions légères à part de la courbe de distillation. La courbe est mesurée sur ce qui reste après leur retrait, et les fractions légères se présentent sous la forme d’une courte liste de constituants réels, du méthane aux pentanes, avec à côté de chacun une fraction du brut total. Elles ne représentent que quelques pour cent, mais elles déterminent le début du flash: un brut caractérisé à partir de la seule courbe ne produira pas le gaz que produit le brut réel, et rien dans les nombres ne l’indique, parce que les coupes totalisent toujours un.

La section Fractions légères (*Light Ends*) de l’outil de caractérisation les prend en charge. Chaque ligne est un constituant choisi dans la base de données et son pourcentage du brut total; un constituant qui n’est pas encore dans la simulation y est sélectionné lorsque la caractérisation s’exécute. Les pourcentages sont lus sur la base choisie à côté de la liste, qui peut être molaire, massique ou de volume liquide, et cela importe plus qu’il n’y paraît: les deux moitiés d’une analyse sont rarement rapportées sur la même base. Cinq pour cent en masse de propane dans un brut de 200 kg/kmol en moyenne font dix-neuf pour cent en moles, et l’outil convertit entre les deux au lieu de laisser le calcul à l’utilisateur.

Ce qui se passe ensuite dépend de la façon dont la courbe a été mesurée, et c’est à cela que sert la case à cocher située à côté de la liste. Pour une analyse ordinaire, où la courbe ne couvre que la matière restante après le retrait des fractions légères, les pseudo-constituants sont ramenés à la part que les fractions légères leur laissent, dans les proportions que la courbe leur a données, et les fractions légères sont écrites dans le courant sous la forme des constituants réels qu’elles sont. Lorsque la courbe a été mesurée sur le brut entier et couvre déjà les fractions légères, cocher la case fait commencer les coupes au-dessus de celles-ci au lieu du pied de la courbe, afin que la même matière ne soit pas comptée deux fois; les deux moitiés doivent alors être données sur la même base, et l’outil le signale lorsque ce n’est pas le cas.

Seul un constituant qui peut être une fraction légère est accepté. Un constituant qui bout au-dessus de la plage du n-heptane est de la matière que la courbe de distillation porte déjà, et il est refusé, de même qu’un pseudo-constituant ou un constituant nommé deux fois. Un constituant situé entre les pentanes et cette limite est accepté avec un avertissement, parce que certaines analyses rapportent les hexanes avec les fractions légères. Le contrôle de qualité liste ce qui a été saisi, et lorsqu’une courbe commence en dessous du point d’ébullition du n-pentane sans fractions légères déclarées, il le signale: soit la courbe les couvre déjà, soit elles ont été omises.

Les fractions légères appartiennent à l’analyse, elles sont donc conservées avec la simulation et peuvent être relues dans le Gestionnaire d’analyses pétrolières (*Petroleum Assay Manager*), avec la courbe et les contaminants.

###### ***- Composition en contaminants et en PNA des pseudo-constituants*** {#composition-en-contaminants-et-en-pna-des-pseudo-constituants-.unnumbered}

À partir de DWSIM 8.9, chaque pseudo-constituant généré peut porter un *vecteur de contaminants* (soufre total et soufre mercaptan, azote, Ni/V/Fe/Na, carbone Conradson, asphaltènes, TAN) et un *triplet paraffines/naphtènes/aromatiques (PNA).* Ces propriétés facultatives sont stockées dans les constantes du constituant, avec la masse molaire, la densité et le NBP, et elles sont propagées dans le schéma de procédé par toutes les opérations unitaires (*Unit Operations*) de raffinage (voir le chapitre Opérations unitaires de raffinage).

- **Propriétés globales (C7+)**: l’outil correspondant ( *FormPCBulk*propose trois champs facultatifs pour les fractions massiques globales de paraffines, de naphtènes et d’aromatiques. Lorsqu’ils sont fournis, chaque pseudo-constituant généré reçoit le même triplet PNA, renormalisé à l’unité.

- **Courbes de distillation**: l’assistant de caractérisation par courbe de distillation (*Distillation Curve Characterization*) ajoute trois colonnes facultatives ( *xP* *xN* *xA* dans la grille d’analyse. Lorsqu’au moins deux points indexés en température sont saisis, la composition PNA est interpolée au point d’ébullition moyen de chaque pseudo-constituant avec le même schéma barycentrique (Floater-Hormann) déjà utilisé pour les courbes de masse molaire et de densité.

- **Création en masse**: la grille Créer des pseudo-composés en masse (*Bulk Create Pseudocompounds*) accepte des colonnes PNA par ligne et un bloc facultatif de contaminants; les valeurs manquantes sont laissées vides (et simplement ignorées par les opérations en aval).

Les blocs de raffinage sensibles à la composition PNA (reformeur, isomérisation, FCC, HCR, HDS, cokeur) agrègent la composition PNA de l’alimentation sous la forme d’une moyenne pondérée par la masse sur les constituants de type fraction pétrolière dont le triplet est défini, et ils s’en servent pour moduler les rendements et la consommation d’hydrogène/de coke. Si aucun pseudo-constituant de l’alimentation ne porte de données PNA, la correction PNA est contournée et les profils de rendement de base (indépendants du PNA) sont utilisés, de sorte que l’amélioration est strictement additive par rapport au comportement antérieur à la version 8.9.

