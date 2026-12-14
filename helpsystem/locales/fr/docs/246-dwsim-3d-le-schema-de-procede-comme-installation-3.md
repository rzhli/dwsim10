# DWSIM 3D : le schéma de procédé comme installation 3D

DWSIM 3D affiche le schéma de procédé comme une installation 3D dans une fenêtre qui lui est propre, et la fenêtre reste synchronisée avec le schéma de procédé pendant que vous travaillez. Il fait partie de DWSIM dans les deux interfaces et sous Windows, Linux et macOS, et il n’a pas besoin de SolidCraft : DWSIM dimensionne les équipements à partir de la simulation, comme il le fait pour le modèle 3D de l’installation, et la fenêtre les dessine avec un moteur de jeu (Godot), avec des lumières, des ombres, de la météo et du son. En plus de regarder l’installation, vous pouvez agencer les équipements, construire le schéma de procédé en 3D, enregistrer une vidéo qui survole l’installation et construire le site autour de l’installation, dont les coûts et les matériaux peuvent entrer dans l’Analyse technico-économique (*Techno-Economic Analysis*) et dans l’Analyse du cycle de vie.

#### Ouverture de la fenêtre

CAO \> Concepteur/visionneuse 3D (*CAD Tools \> 3D Designer/Viewer*) ouvre la fenêtre pour le schéma de procédé que vous avez devant vous. DWSIM démarre la fenêtre comme un programme distinct et lui parle par une connexion locale, si bien que si la fenêtre se ferme ou échoue, DWSIM continue de fonctionner et le menu la rouvre. La fenêtre se ferme lorsque vous fermez le schéma de procédé. La fenêtre utilise Vulkan (et Metal sur les Mac à processeur Apple Silicon) ; si l’ordinateur n’a pas Vulkan, comme dans certaines machines virtuelles, elle utilise OpenGL avec moins d’effets.




![La fenêtre 3D avec l’exemple de l’unité de traitement du gaz naturel en mode édition. La barre de gauche et la barre du bas se rejoignent dans le coin inférieur gauche, la carte du compresseur sélectionné est en haut à droite, le panneau Place pour les coordonnées exactes est en bas à droite, et le panneau Paramètres, replié sur son titre, est au-dessus de la barre du bas.](images/screens_3d/window.png)

*La fenêtre 3D avec l’exemple de l’unité de traitement du gaz naturel en mode édition. La barre de gauche et la barre du bas se rejoignent dans le coin inférieur gauche, la carte du compresseur sélectionné est en haut à droite, le panneau Place pour les coordonnées exactes est en bas à droite, et le panneau Paramètres, replié sur son titre, est au-dessus de la barre du bas.*



DWSIM dimensionne chaque élément à partir de la simulation : les ballons et les colonnes à partir de leurs diamètres et de leurs hauteurs, les échangeurs de chaleur à partir de leur surface, les pompes, les compresseurs et les détendeurs à partir de leur puissance, et les réacteurs à partir de leur volume. Les courants de matière deviennent des conduites qui passent sur un pont de tuyauterie, un courant d’énergie est un éclair doré qui tourne avec des liens en pointillés vers les piquages qu’il relie, un bloc logique (ajustement, spécification, recyclage) est une sphère à deux anneaux sur un mât, et un régulateur est une vieille armoire d’ordinateur avec des voyants clignotants. Une colonne CAPE-OPEN, telle qu’une colonne ChemSep, est dessinée comme une colonne avec son condenseur, son rebouilleur et ses plateformes, avec un diamètre estimé à partir de son alimentation. Les opérations unitaires des extensions sont des blocs de leur taille, à moins qu’elles se dessinent elles-mêmes (voir Opérations unitaires qui se dessinent elles-mêmes, plus loin).

#### Les barres, les menus et la recherche

La fenêtre garde ses outils dans deux barres d’icônes, à la manière de Stellarium et des jeux de construction de villes : une barre longe le bord gauche et l’autre le bas, et elles se rejoignent dans le coin inférieur gauche. Le bouton du coin masque les deux barres et les affiche de nouveau. Lorsque vous laissez la souris sur une icône, une info-bulle donne son nom et sa touche. Une icône exécute soit aussitôt sa tâche, soit ouvre un menu à côté de la barre. Un seul menu reste ouvert à la fois, et Échap ou un clic à l’extérieur le ferme. Un bandeau en haut à gauche donne le nom du schéma de procédé, le nombre d’éléments et de lignes qu’il contient, les avertissements, le mode de la fenêtre et un bouton pour l’Assistant DWSIM (*DWSIM Assistant*).

- **La barre de gauche :** elle contient ce que vous placez dans la scène ou ce que vous y affichez. **Équipement** (*Equipment*) (P) liste les groupes de la palette DWSIM, **Site** (U) liste les catégories d’objets du site, **Calques** (*Layers*) active et désactive les étiquettes, les valeurs, les indicateurs en direct, l’isolation, le pont de tuyauterie, la grille et l’animation, et **Environs** (*Surroundings*) bascule entre midi et la nuit, parcourt la météo et active et désactive le son.

- **La barre du bas :** elle contient ce que vous faites maintenant. Le cadenas active et désactive le mode édition (F3). **Sélection** (*Selection*) ouvre l’éditeur de l’élément sélectionné, le cadre, interroge l’Assistant DWSIM à son sujet, le tourne, le monte ou le descend, et **Vue** (*View*) propose les vues isométriques, le plan de dessus, la face, le côté, les rotations de 90 degrés et le zoom. Les icônes suivantes vous permettent de parcourir l’installation comme opérateur de terrain (F2), de lancer le survol (B), de suivre une personne (J) et de discuter avec l’Assistant DWSIM (F12). Les dernières icônes replient les panneaux sur leurs titres, ouvrent la recherche (Ctrl+K) et ouvrent la liste des touches et de la souris (F1).

- **Les menus avec vignettes :** dans les menus Équipement et Site, lorsque la souris passe sur un groupe, un panneau de vignettes s’ouvre à côté du menu, avec une image et le nom de chaque objet, et dans le menu Site son coût aussi. Lorsque vous cliquez sur une vignette, les menus se ferment, l’objet vient à la souris, et un bandeau en bas de la fenêtre indique ce que fait l’outil en main. Échap ou le bouton droit repose l’outil.

- **Le panneau Paramètres :** le panneau au-dessus de la barre du bas contient les réglages qui demandent une valeur : l’heure, le cycle du jour, la météo, la qualité de l’image, les étiquettes, l’affichage HDR, le son, l’écoulement sur les conduites, l’arrêt du survol, et les lignes du modèle d’installation, du nuage de points et du poste de terrain. Un clic sur son titre le replie et le déplie.




![Le menu Équipement avec le groupe Échangeurs ouvert. La zone en haut du menu recherche dans la palette par nom ou par fonction.](images/screens_3d/equipment_menu.png)

*Le menu Équipement avec le groupe Échangeurs ouvert. La zone en haut du menu recherche dans la palette par nom ou par fonction.*



**La recherche :** Ctrl+K, ou la loupe de la barre du bas, ouvre une zone en haut de la fenêtre. Pendant que vous tapez, la zone liste les commandes de tous les menus, avec le menu qui contient chacune et sa touche, les groupes et les objets de la palette, et les objets de l’installation par leurs repères. Les touches fléchées parcourent la liste, et Entrée ou un clic exécute la ligne en surbrillance. Une commande s’exécute, un groupe ouvre le menu Équipement sur lui, un objet de la palette vient à la souris pour être placé, et un repère sélectionne son objet et centre la vue sur lui. Lorsque l’implantation est verrouillée, les commandes qui la modifieraient sont marquées (edit mode), et elles se contentent de vous dire comment déverrouiller l’implantation. Échap vide d’abord la zone puis la ferme.




![La recherche de exch : les échangeurs de la palette, chacun avec son groupe, marqués (edit mode) parce que l’implantation est verrouillée.](images/screens_3d/search.png)

*La recherche de exch : les échangeurs de la palette, chacun avec son groupe, marqués (edit mode) parce que l’implantation est verrouillée.*



**Mode simulation et mode édition :** la fenêtre s’ouvre en mode simulation, avec l’implantation verrouillée, si bien qu’un clic ou un glissement ne peut pas déplacer les équipements par accident. Dans ce mode, vous regardez autour de vous, sélectionnez des éléments, ouvrez leurs éditeurs, parcourez l’installation et utilisez tous les outils qui ne la modifient pas. F3, le cadenas de la barre du bas ou le bouton de mode du bandeau du haut passent en mode édition, où vous déplacez, ajoutez, connectez et supprimez des équipements et construisez le site. Le bandeau du haut indique quel mode est actif, et si vous essayez de modifier l’installation en mode simulation, la fenêtre vous dit comment la déverrouiller. Un poste de terrain et un écran de la salle de contrôle restent toujours en mode simulation.

**Langue** (*Language*) : la fenêtre suit la langue de DWSIM. Lorsque DWSIM s’exécute en portugais, les menus, les panneaux, l’aide et les messages de la fenêtre sont en portugais. Les noms des équipements et de leurs propriétés viennent de DWSIM tels quels, de même que les textes que DWSIM écrit lui-même pour la fenêtre, tels que l’état du jumeau numérique, les instructions d’une tournée, la légende d’une étude de torche et les avertissements du terrain. Ces textes restent en anglais.

#### Le plan d’implantation

Lorsque DWSIM place les équipements pour la première fois, il conserve les colonnes et les lignes du dessin du schéma de procédé et les rapproche, si bien que l’installation ressemble au plan d’implantation d’une installation réelle. L’implantation laisse de la place aux personnes et aux véhicules qui doivent atteindre les équipements :

- **Passages :** il y a au moins 3 m d’espace libre entre deux éléments, de sorte que les personnes et un chariot élévateur peuvent atteindre chaque élément.

- **Voies d’accès :** si l’installation fait plus de 25 m de long dans une direction, DWSIM ouvre à travers elle des voies d’accès de 6 m de large, une tous les 40 m d’installation, de sorte qu’un camion de pompiers ou une grue mobile puisse entrer.

- **Conduites en hauteur :** lorsqu’une conduite passerait bas au-dessus d’un passage ou d’une voie, DWSIM la relève de sorte qu’elle laisse 2.5 m de hauteur libre au-dessus des passages et 5 m au-dessus des voies. Les tronçons qui descendent dans les piquages restent où ils sont.

- **Supports de conduites :** les conduites qui ne passent pas sur le pont de tuyauterie reposent sur des supports en acier placés sur une grille de 6 m, et lorsque plusieurs conduites passent côte à côte, elles partagent un même portique avec une traverse. Les supports ne se placent pas sur les éléments, sur le pont ou dans les voies.

Cet agencement n’est qu’un point de départ. Lorsque vous déplacez un élément, DWSIM conserve la position que vous lui avez donnée, et il trace de nouveau les conduites et replace les supports autour de lui.




![L’unité de traitement du gaz naturel avec turbo-détente, exemple dans la fenêtre 3D : les passages entre les éléments, les conduites relevées au-dessus d’eux, et les supports qui portent les conduites qui quittent le pont.](images/screens_3d/layout.jpg)

*L’unité de traitement du gaz naturel avec turbo-détente, exemple dans la fenêtre 3D : les passages entre les éléments, les conduites relevées au-dessus d’eux, et les supports qui portent les conduites qui quittent le pont.*



#### Opérations unitaires qui se dessinent elles-mêmes

Une opération unitaire d’une extension peut apporter son propre modèle 3D, et la fenêtre dessine alors ce modèle à la place du bloc de l’opération. Le Réseau de conduites (*Pipe Network*) de DWSIM Plus (Patreon) le fait lorsque ses nœuds ont des positions dans l’installation : ses conduites, ses bouches d’incendie, ses lances, ses pompes, ses réservoirs, ses réservoirs protégés et ses bâtiments apparaissent là où son concepteur les a placés, centrés sur le bloc. Si les nœuds d’un réseau n’ont pas de positions dans l’installation, le réseau reste un bloc.

La fenêtre affiche ce modèle en lecture seule. Lorsque vous cliquez sur n’importe quelle partie de celui-ci, la fenêtre sélectionne toute l’opération, si bien qu’un glissement la déplace et que T la tourne d’un seul bloc. Un double clic ouvre l’éditeur de l’opération, où vous modifiez ses conduites, ses nœuds et ses équipements, et la vue 3D suit les changements que vous y faites.




![L’exemple Réseau de conduites - Réseau d’eau d’incendie dans la fenêtre 3D : le réseau est dessiné à l’intérieur de son bloc et sélectionné comme un seul élément.](images/screens_3d/network.jpg)

*L’exemple Réseau de conduites - Réseau d’eau d’incendie dans la fenêtre 3D : le réseau est dessiné à l’intérieur de son bloc et sélectionné comme un seul élément.*



#### Vues et touches

La caméra reste sur des vues fixes, comme dans un dessin technique, si bien que l’installation se lit toujours de la même façon. Lorsque la souris est sur un élément ou une ligne, la fenêtre en trace le contour et affiche son repère et sa taille.

- **Vues :** les touches 1 à 4 donnent les quatre vues isométriques, 5 le plan de dessus, et 6 et 7 la face et le côté droit. Q et E tournent la vue de 90 degrés, et F cadre toute l’installation.

- **Souris :** un clic gauche sélectionne un élément (Ctrl l’ajoute à la sélection), et un double clic ouvre son éditeur. Le bouton droit tourne la vue, le bouton du milieu (ou Maj et le bouton droit) la déplace, et la molette zoome. Lorsque vous faites glisser le sol avec le bouton gauche, la vue se déplace, et avec Maj ou Alt elle tourne. Maj+F cadre la sélection. Seuls les éléments sélectionnés affichent leurs repères, afin que les repères n’encombrent pas l’installation, et L, ou Toutes les étiquettes dans le menu Calques, affiche les repères de chaque élément.

- **Calques :** le menu Calques (*Layers*) de la barre de gauche, et ses touches, affichent ou masquent les repères de chaque élément (L), les valeurs sur l’installation (V), les indicateurs en direct et les étiquettes du jumeau (H), l’isolation (I), le pont de tuyauterie (R), la grille (G) et l’animation (A). O affiche ou masque le site autour de l’installation, et F1 ouvre la liste des touches et de la souris, regroupées selon ce qu’elles font.

**Des étiquettes qui font de la place :** lorsque les repères ou les valeurs encombrent l’installation, la fenêtre écarte les étiquettes les unes des autres, afin qu’elles ne se recouvrent pas entre elles ni ne recouvrent les panneaux, et elle masque les étiquettes qui ne trouvent pas de place. Dans ce cas, un bouton indiquant le nombre d’étiquettes masquées apparaît dans la barre du bas. Son menu les liste, et lorsque vous cliquez sur une ligne, la fenêtre sélectionne l’objet et centre la vue sur lui, ou rapproche la vue de l’emplacement de l’étiquette.




![Les valeurs sur l’installation (V) avec la vue éloignée. Le bouton avec le nombre dans la barre du bas liste les étiquettes qui n’ont pas trouvé de place.](images/screens_3d/hidden_labels.png)

*Les valeurs sur l’installation (V) avec la vue éloignée. Le bouton avec le nombre dans la barre du bas liste les étiquettes qui n’ont pas trouvé de place.*



#### Comment la fenêtre suit le schéma de procédé

Les objets et leurs connexions sont les mêmes dans le dessin 2D et dans la fenêtre 3D. Lorsque vous ajoutez, connectez, renommez ou supprimez un objet dans le dessin, l’installation 3D change un instant plus tard, et lorsque vous faites la même chose dans la fenêtre 3D, le dessin change aussi. Une sélection dans l’un sélectionne le même objet dans l’autre, et les nouveaux résultats mettent l’installation à jour après chaque calcul. Les positions sont indépendantes : lorsque vous déplacez une icône dans le dessin, l’équipement reste où il est en 3D, et inversement. Lorsqu’un objet n’a pas encore de place en 3D, DWSIM le place d’après le dessin, près des objets auxquels il est connecté.

La disposition des équipements est enregistrée dans le fichier de simulation, et c’est la même disposition que celle qu’utilise Export 3D Plant Model, de sorte que l’unité que vous disposez dans la fenêtre 3D est celle que SolidCraft construit. Le site que vous construisez autour d’elle entre dans le plan de masse, et ses bâtiments, ses murs, ses routes et ses revêtements entrent dans le modèle SolidCraft sous forme de solides simples.

#### Agencer les équipements et construire le schéma de procédé

Les outils de cette section modifient l’installation, c’est pourquoi ils fonctionnent en mode édition (F3). La plupart d’entre eux sont aussi des lignes des menus Équipement et Sélection.

- **Déplacer :** faites glisser un élément pour le déplacer sur le sol selon une grille de 0.5 m (Alt le déplace librement). Les touches fléchées poussent la sélection de 0.5 m (avec Maj, 0.1 m), Page précédente et Page suivante la montent et la descendent, et T et Maj+T la tournent d’un quart de tour. Le panneau Place accepte des coordonnées exactes et aligne plusieurs éléments.

- **Ajouter :** P ouvre le menu Équipement. Choisissez l’objet sur les vignettes de son groupe, ou tapez une partie de son nom ou de sa fonction dans la zone en haut du menu (lorsque la recherche laisse un seul objet, Entrée le prend), puis cliquez sur le sol. Les groupes sont ceux de la palette DWSIM, avec les équipements intégrés et les blocs logiques, et les opérations unitaires des extensions que DWSIM a chargées sont dans le groupe de leur classe, comme dans la palette 2D. Le nouvel objet apparaît aussi dans le dessin 2D à côté des autres.

- **Connexion** (*Connecting*) : C affiche les piquages de chaque élément, en vert pour les sorties, en bleu pour les entrées, en orange pour l’énergie et en gris pour ceux qui sont utilisés. Si vous cliquez sur un piquage puis sur un piquage d’un autre élément, DWSIM les relie par un nouveau courant ; si vous cliquez sur le sol à la place, il crée une alimentation (à partir d’une entrée) ou un produit (à partir d’une sortie).

- **Supprimer et renommer :** Suppr retire la sélection du schéma de procédé, et le champ Repère du panneau Place renomme un élément.

- **Éditeurs :** un double clic (ou Entrée) ouvre l’éditeur de l’élément dans une fenêtre flottante qui reste au-dessus de la vue 3D, le même éditeur que celui qu’affiche la fenêtre du schéma de procédé.

- **Annuler** (*Undo*) : Ctrl+Z et Ctrl+Y annulent et rétablissent ce que vous avez fait dans la fenêtre 3D, pas à pas.

#### Environnement

Le panneau Paramètres règle l’heure de la journée (ou laisse passer un jour en 4 minutes), la météo, la qualité de l’image et le son, et la fenêtre conserve ces réglages d’une exécution à l’autre. Dans le menu Environs de la barre de gauche, N bascule entre midi et la nuit, W parcourt la météo et M désactive et active le son.

- **Jour et nuit :** le soleil suit l’heure, et la lune et les étoiles éclairent la nuit. La nuit, les lampadaires s’allument, les fenêtres des bâtiments s’éclairent, et un feu d’avertissement rouge clignote au sommet de chaque élément de plus de 15 m de haut.

- **Météo** (*Weather*) : dégagé, nuageux, pluie, orage avec éclairs, neige et brouillard. La pluie assombrit et mouille le sol, la neige le blanchit, et le vent incline la pluie et la neige. Les sons d’ambiance suivent l’heure et la météo.

- **Qualité** (*Quality*) : Basse, Moyenne et Haute échangent le détail contre la vitesse. Moyenne et Haute ajoutent l’occlusion ambiante et l’effet de halo lumineux, et Haute ajoute l’anticrénelage, la lumière indirecte et des ombres plus grandes.

- **Halo lumineux et HDR :** les lampes, les fenêtres éclairées, les flammes, l’arc de soudage et les alarmes sont plus brillants que le sol éclairé par le soleil, si bien qu’ils rayonnent. Si l’écran et le système ont le HDR activé, l’option d’affichage HDR envoie l’image en grande plage dynamique, de sorte que ces lumières peuvent être plus brillantes que le blanc ; sinon l’option est grisée.

- **Logo de l’entreprise :** Choisir, dans la ligne Logo de l’entreprise, prend une image du logo de votre entreprise (PNG, JPEG ou WebP, de préférence à fond transparent). Les personnes réalistes le portent alors dans le dos et sur la poche de poitrine de leur combinaison, et chaque réservoir le montre sur le côté de sa robe qui donne vers l’extérieur de l’unité. Les cases Combinaisons et Réservoirs désactivent chaque emplacement, Supprimer retire le logo, et la fenêtre garde une copie de l’image d’une session à l’autre.




![La même installation et son site à 21:00, avec les lampadaires, les fenêtres éclairées et les feux d’avertissement qui rayonnent.](images/screens_3d/night.jpg)

*La même installation et son site à 21:00, avec les lampadaires, les fenêtres éclairées et les feux d’avertissement qui rayonnent.*



#### Une installation vivante

- **Débit** (*Flow*) : des tirets courent le long de chaque conduite dans le sens de l’écoulement, à un rythme qui suit la vitesse du courant.

- **Simulations dynamiques :** tant qu’une simulation dynamique s’exécute, les valeurs sur l’installation (V) et la carte de l’élément sélectionné suivent la simulation.

- **Alarmes et erreurs :** lorsqu’un indicateur passe en alarme, il clignote en rouge avec l’objet qu’il mesure, et un objet en erreur devient orange.

- **Feu et vapeur :** un four fume par sa cheminée et rougeoie à ses brûleurs, une torche brûle avec une flamme et de la fumée, et une tour de refroidissement dégage un panache de vapeur.

- **Son** (*Sound*) : les pompes ronronnent, les compresseurs et les détendeurs sifflent, et les brûleurs et les torches rugissent. Vous entendez les équipements proches du milieu de la vue.

#### Colorer l’installation selon une variable de procédé

Shift+V, ou Colorer l’installation selon une variable de procédé (Colour the plant by a process variable) dans le menu Calques (Layers), colore chaque ligne selon une valeur du courant qu’elle transporte : température, pression, fraction vaporisée, débit massique, vitesse, masse volumique, ou la fraction molaire ou massique d’un composé que vous choisissez. Lorsque l’installation est colorée selon la température ou la pression, les équipements prennent la couleur de leurs conditions de service, que DWSIM lit dans leur premier courant de sortie. Avec les autres variables, les équipements s’estompent derrière les lignes, et une ligne qui ne transporte pas de courant devient grise.




![L’installation colorée selon la température : les lignes et les équipements chauds sont rouges, les froids sont bleus, et le panneau en bas à gauche montre l’échelle.](images/screens_3d/colour_temperature.jpg)

*L’installation colorée selon la température : les lignes et les équipements chauds sont rouges, les froids sont bleus, et le panneau en bas à gauche montre l’échelle.*



- **L’échelle :** la température et la pression vont du bleu au rouge en passant par le gris, avec le gris à 25 °C et 1 atm, de sorte que vous distinguez d’un coup d’œil les lignes chaudes des froides et la pression du vide. Les autres variables vont d’un bleu clair à un bleu foncé. Le débit massique commence sur une échelle logarithmique, car les débits d’une installation couvrent souvent plusieurs ordres de grandeur, et la case Log active ou désactive cette échelle pour les autres variables qui ne peuvent pas être négatives.

- **La plage :** l’échelle va de la plus petite à la plus grande valeur de l’installation. Si vous tapez un bas ou un haut dans le panneau, dans les unités du schéma, l’échelle les garde, et Auto la ramène à la plage de l’installation.

- **Lire une valeur :** lorsque vous survolez une ligne ou un élément, la carte sous le pointeur ajoute sa valeur. Le calorifuge se masque tant que le mode est actif, afin que vous voyiez la couleur des lignes.

- **Simulations dynamiques :** pendant qu’une simulation dynamique tourne, les couleurs suivent les nouvelles valeurs, et la vitesse est celle dans le tuyau que la fenêtre dessine.

- **Enregistrement et scripts :** DWSIM enregistre le mode avec la simulation, et la fenêtre le reprend à son ouverture, y compris lorsqu’elle enregistre un survol (flyby). Dans un script, Plant3D.Of(fs).Colour fixe le mode (By, ByFraction, Range, Log et Off) et lit la valeur qui colore chaque ligne (Values).




![Les lignes colorées selon la fraction molaire d’éthanol, avec les équipements estompés derrière elles.](images/screens_3d/colour_fraction.jpg)

*Les lignes colorées selon la fraction molaire d’éthanol, avec les équipements estompés derrière elles.*



#### Distances entre les équipements

X, ou Vérification des distances entre les équipements dans le menu Calques, vérifie les distances minimales entre les équipements, et entre les équipements et le site. DWSIM attribue à chaque équipement une classe d’après son opération unitaire et sa taille (four, compresseur, pompe, réacteur, colonne, capacité, échangeur de chaleur, aéroréfrigérant, réservoir, stockage sous pression, torche, tour de refroidissement et rack de tuyauteries), et il attribue aussi une classe à chaque objet du site (bâtiment occupé, autre bâtiment, route et clôture). Une table de distances typiques entre les classes, tirée des pratiques publiques, indique à quelle distance ils doivent se trouver les uns des autres, mesurée de bord à bord sur le plan. Lorsque deux d’entre eux sont plus proches que cela, une ligne rouge relie leurs points les plus proches et affiche la distance réelle et celle que demande la table.




![La vérification des distances pendant qu’on déplace une pompe: les lignes ambrées montrent les paires qui seraient trop proches, et le panneau liste les paires et permet de modifier la table.](images/screens_3d/spacing.jpg)

*La vérification des distances pendant qu’on déplace une pompe: les lignes ambrées montrent les paires qui seraient trop proches, et le panneau liste les paires et permet de modifier la table.*



- **Pendant le déplacement:** en mode édition, la fenêtre mesure à chaque image la distance entre les équipements que vous déplacez et leurs voisins, et elle trace en ambre les paires qui seraient trop proches. Lorsque vous les déposez, DWSIM vérifie à nouveau l’installation, et c’est son résultat qui fait foi.

- **La table:** le panneau en bas à gauche liste les paires (un clic les cadre), fixe la distance d’une paire de classes ou lui rend sa valeur par défaut, et change la classe de l’équipement sélectionné ou l’exclut de la vérification. Les distances typiques sont un point de départ: remplacez-les par les distances de votre entreprise ou de la norme du projet. Dans un script, Plant3D.Of(fs).Spacing fixe les distances et les classes, vérifie l’installation, et exporte et importe la table au format CSV.

- **Vérification du schéma de procédé:** une fois que l’installation a été disposée dans la fenêtre 3D, la Vérification du schéma de procédé liste elle aussi les paires trop proches.

#### Enveloppes de maintenance, aires de dépose et aires de grue

Shift+X, ou Enveloppes de maintenance et aires de grue dans le menu Calques, montre l’espace dont la maintenance de l’installation a besoin. DWSIM réserve une enveloppe pour chaque intervention, d’après le modèle et la taille de l’équipement: le faisceau tubulaire d’un échangeur à tubes et calandre sort du côté de la boîte de distribution, les tubes d’un aéroréfrigérant sortent dans le sens de sa longueur, le rotor et le moteur d’une pompe ou d’un compresseur sortent du côté de l’entraînement, et les internes d’une colonne et le catalyseur d’un réacteur descendent jusqu’à une zone de dépose au sol. Les filtres reçoivent l’espace nécessaire pour retirer leurs éléments, et les vannes des lignes à partir de 8 in reçoivent l’espace nécessaire pour les lever. Une enveloppe est verte lorsqu’elle est dégagée, et elle est rouge lorsqu’un équipement, une ligne ou un bâtiment du site s’y trouve; son étiquette indique alors ce qui gêne. Les lignes de l’équipement lui-même ne comptent pas, parce qu’elles se raccordent à ses piquages.




![Le calque de maintenance: les enveloppes de la pompe et de l’échangeur, les aires de dépose en ambre, et l’aire de grue pour le faisceau tubulaire, avec le trajet du crochet entre l’aire et le levage.](images/screens_3d/maintenance.jpg)

*Le calque de maintenance: les enveloppes de la pompe et de l’échangeur, les aires de dépose en ambre, et l’aire de grue pour le faisceau tubulaire, avec le trajet du crochet entre l’aire et le levage.*



- **Aires de dépose:** DWSIM propose une aire de dépose à côté de chaque groupe d’équipements, sur le premier côté dégagé, et elle est assez longue pour que la plus grande pièce du groupe puisse sortir. En mode édition, vous pouvez faire glisser une aire de dépose vers un autre endroit, et DWSIM la garde à cet endroit.

- **Accès:** un véhicule de 3 m de large doit pouvoir atteindre chaque zone de dépose, chaque faisceau et chaque aire de dépose depuis une route du site, sans traverser d’équipements, de bâtiments, de clôtures ou de murs. Lorsqu’une route traverse une clôture, ce point est le portail de la clôture. Si le site n’a pas de routes, le véhicule arrive depuis le bord de l’installation. Les endroits qu’un véhicule n’atteint pas deviennent rouges.

- **Aires de grue:** chaque levage lourd (un faisceau tubulaire, un rotor de compresseur, les internes d’une colonne ou le catalyseur d’un réacteur) reçoit une aire de grue de 8 m sur 8 m sur un terrain libre, dans le rayon de travail de la grue (20 m par défaut) et accessible depuis une route. La ligne bleue montre le trajet du crochet: il monte depuis l’aire, passe à la hauteur de l’élément le plus haut entre l’aire et le levage, plus une marge de 3 m, puis descend jusqu’au levage. Un levage devient rouge lorsque quelque chose se trouve au-dessus de lui, lorsque ce passage est plus haut que le crochet le plus haut de la grue (40 m par défaut), ou lorsque l’aire se trouve au-delà du rayon de travail. Vous pouvez faire glisser une aire vers un autre endroit en mode édition. DWSIM ne vérifie pas la capacité de la grue, parce qu’il ne connaît pas les poids des équipements.

- **Le panneau:** le panneau en bas à gauche liste en premier les endroits qui ont besoin d’espace ou d’accès. Lorsque vous choisissez une enveloppe, Autre côté la tourne de l’autre côté de son équipement, et Laisser de côté la retire de l’installation lorsque l’équipe fait cette intervention autrement. La liste à côté de ces boutons rétablit une enveloppe que vous avez laissée de côté, et vous réglez en dessous le rayon de travail et le crochet le plus haut de la grue.

- **Scripts et assistant:** Plant3D.Of(fs).Maintenance liste les enveloppes, les aires de dépose, l’accès et les aires de grue, et il permet de les tourner, de les laisser de côté et de les placer. L’assistant IA lit et modifie les mêmes éléments avec ses outils spacing, maintenance et maintenance_edit.

- **Le site propre de la fenêtre :** tant que la fenêtre dessine un site à elle (la clôture, la route, la salle de contrôle et les véhicules) parce que vous n’en avez pas adopté, DWSIM tient compte de ce site pour les aires de dépose, l’accès et les aires de grue, comme d’un site que vous avez adopté.

#### Mesures et boîte de coupe

Shift+M, ou Mesurer entre deux points de l’installation dans le menu Calques, effectue des mesures sur l’installation. Cliquez à l’endroit où la mesure commence et à l’endroit où elle se termine : chaque clic place un point sur la surface située sous le pointeur (un équipement, une ligne, une structure ou un bâtiment du site, ou le sol lorsqu’il n’y a rien d’autre). La fenêtre trace la distance avec ses composantes horizontale et verticale, et le panneau en bas à gauche donne les deux points dans le repère de l’installation, la distance, sa partie horizontale avec ses composantes est et nord, et la différence de hauteur. Un troisième clic commence une nouvelle mesure, et Esc ou un clic droit termine les mesures.




![Une mesure entre une plateforme de vanne et un régulateur de niveau : la distance, ses composantes horizontale et verticale, et les deux points dans le panneau.](images/screens_3d/measure.jpg)

*Une mesure entre une plateforme de vanne et un régulateur de niveau : la distance, ses composantes horizontale et verticale, et les deux points dans le panneau.*



Shift+S, ou Boîte de coupe dans le menu Calques, coupe l’installation avec une boîte, de sorte que vous pouvez voir l’intérieur d’une unité, un niveau d’une structure ou les tuyauteries derrière une capacité. La boîte entoure d’abord toute l’installation, et le panneau déplace chacune de ses six faces. Ajuster à la sélection la place autour des équipements sélectionnés, 2 m au-delà, et Installation entière la remet autour de l’installation. La fenêtre coupe les pièces sur la carte graphique et peint leur intérieur en orange, si bien qu’une capacité ou une tuyauterie coupée se lit comme un solide. Les étiquettes et les pièces qui ont leurs propres matériaux, comme le verre et les personnes, ne s’affichent que tant qu’elles se trouvent à l’intérieur de la boîte, et les nuages de points prennent la même boîte comme coupe. Tant que la boîte est active, une mesure ne se pose que sur ce que la boîte montre, et la boîte suit les modifications de l’installation jusqu’à ce que vous la désactiviez.




![L’installation coupée à 2,5 m par la boîte de coupe : les capacités et les tuyauteries montrent leur intérieur en orange.](images/screens_3d/section.jpg)

*L’installation coupée à 2,5 m par la boîte de coupe : les capacités et les tuyauteries montrent leur intérieur en orange.*



#### Exporter l’installation

Exporter l’installation, dans la barre du bas, écrit l’installation dans un fichier pour d’autres programmes, ou pour des personnes qui n’ont pas DWSIM. Par défaut, le fichier est enregistré à côté de la simulation, et vous choisissez l’un des trois formats suivants :

- **Modèle 3D (glTF, .glb) :** l’installation telle qu’elle est dessinée, avec ses équipements, ses lignes, son rack de tuyauteries, son calorifuge, son modèle d’installation, ses structures et son site. Chaque équipement et chaque ligne est un nœud nommé d’après son repère, et il porte son type et les valeurs de sa fiche sous forme d’extras glTF. Blender, les visionneuses web, les moteurs de jeu et PowerPoint le lisent.

- **Modèle IFC 4 (.ifc) :** chaque équipement et chaque ligne devient un élément IFC de son type (une pompe, un compresseur, un échangeur de chaleur, un réservoir, une vanne ou un segment de tuyauterie, sinon un proxy), avec ses triangles en mètres dans le repère de l’installation, ses couleurs, et un jeu de propriétés nommé DWSIM qui contient son repère, son type et les valeurs de sa fiche. Le rack de tuyauteries, les structures et les bâtiments du site sont exportés comme des proxys. Navisworks, Revit, BIMcollab et les autres visionneuses IFC l’ouvrent.

- **Page web pour tout navigateur (.html) :** un seul fichier qui contient l’installation et sa propre petite visionneuse, et qui s’ouvre dans n’importe quel navigateur sans DWSIM et sans réseau. Faites glisser pour tourner l’installation, faites glisser avec le bouton droit pour la déplacer, et utilisez la molette pour zoomer. Un clic sur un équipement affiche sa fiche.




![La page web exportée dans un navigateur : un clic sur V-200 affiche sa fiche.](images/screens_3d/web_page.jpg)

*La page web exportée dans un navigateur : un clic sur V-200 affiche sa fiche.*



Dans un script, Plant3D.Of(fs).Export(path) écrit les mêmes fichiers sans ouvrir la fenêtre, d’après l’extension du chemin, et l’assistant IA le fait avec son outil dwsim_3d_export.

Les arbres, les véhicules et les personnes autour de l’installation restent hors du GLB et de la page web, car ils rendent les fichiers plusieurs fois plus gros. Si vous les voulez, cochez **Inclure les arbres, les véhicules et les personnes autour de l’installation** dans la boîte de dialogue d’enregistrement. Le menu CAO du schéma de procédé propose le même export sous **Exporter l’installation 3D (GLB, IFC, page web)**, et sa boîte de dialogue d’enregistrement offre chaque format avec ou sans les environs. DWSIM écrit le fichier en arrière-plan et indique dans le journal quand il est prêt.

#### Séquence de construction (4D)

Shift+C, ou **Séquence de construction (4D)** dans le menu Calques, montre l’installation à une date de sa construction. DWSIM propose la séquence en six étapes sur la durée de la construction : la durée de l’analyse technico-économique (TEA) lorsque le schéma de procédé en a une, sinon 24 mois.

- **Préparation du site et fondations :** du début jusqu’à 20 % de la durée, pour le site, ses bâtiments et ses éléments de décor.

- **Charpente métallique et racks de tuyauterie :** de 12 % à 40 %, pour les racks de tuyauterie et les structures d’accès.

- **Pose des équipements :** de 30 % à 62 %, pour les équipements, l’un après l’autre, en commençant par les plus grands.

- **Tuyauterie et instruments :** de 45 % à 82 %, pour les lignes, après les équipements qu’elles relient, puis les vannes de régulation et les instruments.

- **Calorifugeage et peinture :** de 72 % à 92 %, pour le calorifuge.

- **Mise en service :** de 90 % jusqu’à la fin.

Le curseur du panneau choisit le jour, et **Lecture** le fait avancer à une semaine, un mois ou trois mois par seconde. Un équipement ou une ligne terminé s’affiche normalement, un équipement en construction est entouré d’une boîte orange translucide, une ligne en construction est orange, et un élément qui n’a pas commencé est masqué. Le panneau affiche la date, l’étape, la part des équipements et des lignes terminés et, lorsque le schéma de procédé a une analyse TEA, le coût à date. Le coût répartit le prix d’achat de chaque équipement sur ses jours, et le reste de l’investissement sur les autres étapes selon leur durée. La table du panneau modifie l’étape, le début et la durée d’un élément, et **Revenir aux dates de DWSIM** et **Réinitialiser la séquence** rendent un élément ou toute la séquence à DWSIM ; chaque modification peut être annulée séparément. Le début et la durée de la construction se trouvent en haut du panneau.




![L’installation de séparation à deux étages le premier jour de sa deuxième année de construction : V-200 est en cours de pose et trois lignes sont en cours de montage.](images/screens_3d/construction.jpg)

*L’installation de séparation à deux étages le premier jour de sa deuxième année de construction : V-200 est en cours de pose et trois lignes sont en cours de montage.*



Dans un script, Plant3D.Of(fs).Construction donne le planning avec ses dates et son coût, et modifie le début, la durée, une étape ou un élément ; l’assistant IA fait de même avec ses outils de construction.

#### Réalité virtuelle

Vous pouvez parcourir l’installation en tant qu’opérateur extérieur avec un casque de RV pour PC, par exemple un Meta Quest avec Link ou Air Link, un Valve Index, un HTC Vive ou un casque Windows Mixed Reality. Démarrez d’abord le runtime OpenXR du casque (SteamVR ou l’application Meta Quest Link) et définissez-le comme runtime actif. Choisissez ensuite **CAO \> Parcourir l’installation en RV (DWSIM 3D)** dans DWSIM. Si la fenêtre 3D est déjà ouverte pour le schéma de procédé, DWSIM la ferme et la rouvre en RV, parce que le casque démarre en même temps que la fenêtre. Vous commencez à la porte de la salle de contrôle, comme l’opérateur extérieur le fait à l’écran, et le kit d’équipement de protection s’ouvre sur la tablette. Les manettes remplacent les touches :

- **Stick gauche :** vous fait marcher dans la direction où vous regardez, et vous fait courir lorsque vous l’enfoncez.

- **Stick droit :** vous fait pivoter de 30 degrés vers la gauche ou vers la droite. Lorsque vous le poussez vers l’avant, il vise avec un arc de téléportation, et vous sautez à l’extrémité de l’arc lorsque vous le relâchez.

- **Gâchette droite :** pointe un équipement et affiche sa fiche au-dessus de votre poignet gauche.

- **A :** utilise ce qui est proche : il prend une vanne, lit un cadran, et prend ou quitte une échelle.

- **B :** lâche une vanne ou ferme le panneau ouvert.

- **X :** ouvre la radio.

- **Y ou le bouton de menu :** affiche ou masque la tablette dans votre main gauche.

Pendant que vous tenez une vanne, le stick droit l’ouvre et la ferme. Lorsque vous lisez un cadran, un pavé numérique s’affiche sur la tablette, et vous saisissez la valeur lue avec le pointeur droit et la gâchette. La tablette porte les panneaux de la fenêtre, si bien que la radio, le kit et les menus fonctionnent en RV de la même façon qu’à l’écran. En RV, la fenêtre utilise au plus la qualité moyenne, pour que le casque garde sa fréquence d’images. Si le casque ne démarre pas, la fenêtre indique pourquoi et reste à l’écran.




![L’opérateur extérieur en RV à côté de V-200, avec la fiche de la capacité au-dessus du poignet gauche.](images/screens_3d/vr.jpg)

*L’opérateur extérieur en RV à côté de V-200, avec la fiche de la capacité au-dessus du poignet gauche.*



#### Salle de contrôle, tournées et maintenance

Vous pouvez construire une salle de contrôle à partir de la catégorie Bâtiments du menu Site (voir Construire le site, plus loin). De temps en temps, un opérateur ou un ingénieur en sort, visite de deux à quatre unités (celles en alarme d’abord), s’arrête devant chacune pour écrire une note sur son alarme, son erreur ou ses principales valeurs, puis revient. Des équipes de maintenance sortent aussi, posent des cônes et des rubans autour d’une unité, et y soudent, meulent, martèlent ou serrent des boulons pendant un moment, avec des étincelles et des sons, et une seconde personne assure la surveillance incendie pendant que le soudeur travaille. K, ou la dernière ligne du menu Site, affiche le panneau avec les dernières notes et les derniers travaux.

Les personnes ont toutes les couleurs de peau, et elles portent les équipements de protection que leur travail exige : tout le monde porte un casque (blanc pour les ingénieurs), des lunettes de sécurité, des gants et un gilet haute visibilité, le soudeur ajoute un masque de soudage et un tablier de cuir, celui qui meule ajoute un écran facial, et celui qui meule ou martèle ajoute un casque antibruit.

Les personnes des rondes forment l’équipe de l’unité, que DWSIM enregistre avec le schéma de procédé. Un schéma de procédé commence avec quatre personnes, Carlos Lima, Ana Ribeiro, Daniel Wagner et Nicolas Spogis, une pour chaque personnage réaliste, et le panneau des rondes (K) les liste. Vous pouvez y renommer une personne, changer sa fonction (opérateur, mécanicien ou ingénieur), son personnage et la couleur de sa combinaison, ajouter une personne ou la retirer. Une personne qui est dehors ne ressort pas avant d’être revenue.

La ligne Inspection du panneau envoie une personne inspecter tous les équipements ou ceux qui sont sélectionnés. La personne les visite dans l’ordre du chemin, écrit une note à chacun et, une fois rentrée, envoie le rapport à DWSIM : la note, l’état et les valeurs de chaque équipement, le temps et la distance parcourue. DWSIM garde les 50 derniers rapports avec le schéma de procédé. La FluentAPI fait de même avec Plant3D.Of(flowsheet).Crew : Inspect fait parcourir l’inspection dans la fenêtre ouverte et attend le rapport, ou la calcule tout de suite quand la fenêtre n’est pas ouverte, et Reports lit les rapports. Le DWSIM Assistant a les outils dwsim_3d_crew, dwsim_3d_crew_edit, dwsim_3d_crew_inspect et dwsim_3d_crew_inspections.

#### À l’intérieur de la salle de contrôle

La salle de contrôle du site a un intérieur dans lequel vous pouvez entrer et depuis lequel vous pouvez travailler. Son bâtiment comprend la salle principale, un local technique avec les baies de serveurs et les armoires d’automates, une kitchenette, deux sanitaires et un couloir qui les relie. La salle principale a les pupitres des opérateurs le long de trois murs et garde son centre libre, comme les salles de contrôle des installations à plusieurs unités. Le quatrième mur porte la porte, l’horloge et les écrans des caméras de surveillance, et une bande de fenêtres hautes donne sur l’installation au-dessus des pupitres.




![La salle de contrôle du site, avec l’installation à côté.](images/screens_3d/room_building.jpg)

*La salle de contrôle du site, avec l’installation à côté.*



**Entrer et s’asseoir :** Entrer dans la salle de contrôle (*Go into the control room*) et S’asseoir à votre poste (*Sit at your desk*), dans le menu Salle de contrôle (*Control room*) de la barre du bas, amènent le personnage du mode marche à l’entrée du bâtiment ou au pupitre libre. Lorsque vous entrez, la porte s’ouvre, la caméra ne voit que l’intérieur, et la salle a son propre éclairage. Au pupitre libre, E vous assoit et la vue passe aux yeux de l’opérateur. Le bouton droit de la souris tourne la tête, et E ou Échap vous relève.

**Les moniteurs :** chaque pupitre répond d’une zone de l’installation. DWSIM découpe les opérations unitaires, dans l’ordre où la matière les traverse, en autant de zones qu’il y a de pupitres, et les pupitres au-delà du nombre d’unités surveillent tout le schéma de procédé. Sur un pupitre de quatre moniteurs, deux affichent la zone du pupitre, un le schéma de procédé complet et un les tendances de la zone, tels que DWSIM les dessine. Un clic sur un moniteur le rapproche : alors un clic sélectionne l’objet sous le pointeur, un double-clic ouvre son éditeur dans DWSIM, un glissement déplace la vue, la molette zoome, Origine cadre à nouveau l’écran, et Échap revient au pupitre. La fenêtre ne demande à DWSIM que les moniteurs que la caméra voit, à la taille qu’ils occupent à l’écran.




![La salle principale de la salle de contrôle, avec les opérateurs à leurs pupitres et le chef d’équipe.](images/screens_3d/room_main.jpg)

*La salle principale de la salle de contrôle, avec les opérateurs à leurs pupitres et le chef d’équipe.*



**Les caméras de surveillance :** les écrans du mur du fond affichent les objets Caméra de surveillance (*Security Camera*) du site (une caméra sur un mât de 6 m, dans la catégorie Sécurité (*Safety*) du menu Site). Lorsque le site n’en a aucun, la fenêtre place une caméra à côté de chaque zone des pupitres, tournée vers elle. Lorsqu’il y a plus de caméras que d’écrans, le dernier écran en montre quatre à la fois, et le nom de chaque caméra et l’heure s’affichent sur son image.




![Les écrans des caméras de surveillance sur le mur du fond de la salle principale.](images/screens_3d/room_cameras.jpg)

*Les écrans des caméras de surveillance sur le mur du fond de la salle principale.*



**La disposition :** Disposition de la salle de contrôle (*Arrangement of the control room*), dans le menu Salle de contrôle, définit le nombre de pupitres (1 à 12), l’unité sur la plaque de chaque pupitre, le nombre de moniteurs de chaque pupitre (2 à 4) et la grille des écrans de caméras. Appliquer (*Apply*) enregistre la disposition dans le schéma de procédé, et le bâtiment change de taille en conséquence.




![La disposition de la salle de contrôle, depuis le menu Salle de contrôle.](images/screens_3d/room_arrangement.jpg)

*La disposition de la salle de contrôle, depuis le menu Salle de contrôle.*



**Dimensions et personnes :** les dimensions suivent des valeurs de référence ergonomiques. La salle principale compte au moins 9 m² par pupitre, les pupitres font 0.74 m de haut, et les moniteurs se trouvent à environ 0.88 m des yeux d’une personne assise. Dans un empilement de 2 x 2, la rangée du haut est inclinée vers les yeux, et un pupitre de deux ou trois moniteurs les garde tous sous la ligne de visée. Les opérateurs sont assis aux pupitres, quelqu’un se tient près de la machine à café, et le chef d’équipe marche derrière les pupitres. À l’intérieur de la salle de contrôle, les personnes sont toujours les personnages réalistes, quel que soit le style de la fenêtre. La nuit, l’éclairage des salles baisse un peu.

#### Parcourir l’installation

F2, ou le marcheur de la barre du bas, place une personne dans l’installation, vue de dos : W, A, S et D (ou les flèches) la font marcher, Maj la fait courir, le bouton droit de la souris tourne la vue, la molette rapproche la caméra, et Échap quitte ce mode. Les équipements, les objets du site au niveau du sol et les clôtures font obstacle, alors que les conduites du pont de tuyauterie passent au-dessus. La personne sort par la porte de la salle de contrôle, et lorsqu’un mur se trouve derrière elle, la caméra se rapproche.

Le mode de marche est l’opérateur de terrain du simulateur de formation des opérateurs : avec lui, un stagiaire tourne les vannes et lit les cadrans de l’installation, parle au tableau par radio et porte des équipements de protection. La ligne Poste de terrain (*Field station*) du panneau Paramètres permet à la fenêtre 3D d’un opérateur de terrain, sur un autre ordinateur, de se connecter à la simulation. La section sur le simulateur de Formation des opérateurs (*Operator Training*) décrit tout cela.

#### Vidéos de survol

B, ou le drone de la barre du bas, démarre un survol : la caméra s’ouvre sur toute l’installation, vole jusqu’à chaque unité dans l’ordre où la matière les traverse (des alimentations aux produits), tourne autour d’elle pendant qu’une carte affiche son repère, son type et ses principales valeurs, et termine de nouveau sur toute l’installation. B ou Échap l’arrête. Arrêt du survol (*Flyby stop*), dans le panneau Paramètres, fixe le nombre de secondes pendant lesquelles la caméra reste sur chaque unité, afin que les cartes puissent être lues.

CAO \> Enregistrer la vidéo de survol 3D (*CAD Tools \> Record 3D Flyby Video*) enregistre le survol en 1920 x 1080 et l’enregistre à côté de la simulation. Si ffmpeg est installé et se trouve dans le chemin de recherche, la vidéo est un fichier MP4 ; sinon c’est un fichier AVI.

#### Construire le site

U, ou l’icône Site de la barre de gauche, ouvre le menu Site, à la manière d’un jeu de construction de villes, pour le site autour de l’installation, et le site se construit en mode édition. Les catégories sont Bâtiments, Voirie et revêtements, Clôtures et barrières, Nature, Véhicules, Sécurité et Utilitaires, avec 60 types d’objets en tout, d’une salle de contrôle, d’un entrepôt et d’un poste électrique jusqu’aux routes, aux parkings, aux clôtures, aux arbres, aux rochers, aux bouches d’incendie, aux douches de sécurité, aux lampadaires, aux réservoirs et à une éolienne. Deux autres catégories contiennent vos propres objets et les pinceaux de terrain. Lorsque la souris passe sur une catégorie, ses vignettes s’ouvrent à côté du menu, chacune avec une image de l’objet, son nom et son coût estimé.

- **Placer :** lorsque vous cliquez sur une vignette, un fantôme de l’objet suit la souris sur une grille de 1 m. Le fantôme est vert là où l’objet tient et rouge là où il se trouverait sur un équipement ou sur un autre objet. R le tourne, V affiche son aspect suivant (les arbres, les rochers et beaucoup de bâtiments existent en plusieurs aspects), et un clic le construit.

- **Lignes** (*Lines*) : les routes, les sentiers, les clôtures, les murs, les haies et les rangées d’arbres se dessinent en faisant glisser la souris, ou en cliquant sur leurs points et en terminant par un double clic ou Entrée. Maj maintient la ligne à des pas de 45 degrés.

- **Secteurs** (*Areas*) : les revêtements, le gravier, les pelouses, les bois, les parkings et les cuvettes de rétention des réservoirs se dessinent comme un rectangle en faisant glisser la souris, ou comme un contour en cliquant sur leurs coins.

- **Modifier :** faites glisser un objet construit pour le déplacer, T le tourne, Suppr le démolit et Ctrl+Z annule chaque étape. Démolir, dans le menu Site, est un bulldozer qui retire ce que vous cliquez, ou tout ce qu’un rectangle tracé touche, et il laisse les équipements tranquilles.

- **Le site automatique :** tant que vous n’avez pas ouvert une catégorie du menu Site pour la première fois, la fenêtre dessine d’elle-même une clôture, une route, des voitures et des bois autour de l’installation. Lorsque vous en ouvrez une, ceux-ci deviennent des objets que vous pouvez déplacer ou démolir comme tout ce que vous construisez.

- **Les exemples :** les exemples fournis avec DWSIM, et de nombreux cas de la Bibliothèque de cas (*Case Library*), ont déjà un site construit autour de l’installation, avec une salle de contrôle, un bâtiment d’administration, un atelier, un poste électrique, une loge de gardien, un parking et des bois, si bien qu’ils s’ouvrent dans la fenêtre 3D comme une installation complète.

Les objets sortent du sol dans un nuage de poussière lorsqu’ils sont construits et s’enfoncent lorsqu’ils sont démolis, avec des sons qui suivent le réglage du son. Le site est enregistré dans le fichier de simulation.




![Le menu Site avec la catégorie Bâtiments ouverte. La ligne Budget du site donne le coût du site jusqu’ici.](images/screens_3d/site_menu.png)

*Le menu Site avec la catégorie Bâtiments ouverte. La ligne Budget du site donne le coût du site jusqu’ici.*



#### Terrain

Terrain, la dernière catégorie du menu Site, façonne le sol avec des pinceaux en trois tailles : Rehausser, Abaisser, Niveler (à la hauteur où vous appuyez), Lisser, Bassin (qui creuse une cuvette et la remplit d’eau) et Assécher. Maintenez le bouton gauche et déplacez-vous sur le sol. La plateforme de l’installation (les équipements, la dalle de béton et le gravier qui l’entoure) reste plane, et l’anneau du pinceau devient rouge au-dessus d’elle. Le sol passe de l’herbe à la terre nue sur les fortes pentes, et les bâtiments, les arbres, les routes et les clôtures suivent le sol là où ils se trouvent.




![Un site construit autour de l’installation : une salle de contrôle, un bâtiment d’administration, une route d’accès, un parking, un bassin et des bois.](images/screens_3d/site.jpg)

*Un site construit autour de l’installation : une salle de contrôle, un bâtiment d’administration, une route d’accès, un parking, un bassin et des bois.*



#### Vos propres objets

La catégorie Mes objets (*My objects*) du menu Site contient les modèles 3D que vous apportez vous-même, tels que des arbres, des véhicules ou des bâtiments achetés dans une boutique de modèles. Sa vignette Importer... lit un fichier dans les mêmes formats que le modèle d’installation : glTF, GLB, FBX, OBJ, STL, PLY, 3D DWF et IFC, et STEP, IGES, Rhino et FreeCAD par l’intermédiaire de SolidCraft. DWSIM pose le modèle sur sa base, devine son unité d’après sa taille lorsque le fichier n’en donne pas, et le conserve dans une bibliothèque du dossier de données de l’utilisateur, avec une image pour sa vignette. Le nom du fichier donne à l’objet son nom et une catégorie : un arbre est de la nature, un camion est un véhicule, et tout le reste est un utilitaire.

Une fois qu’un objet est dans la bibliothèque, vous le placez, le tournez, le déplacez et le démolissez comme les autres, et il apparaît aussi parmi les objets de sa catégorie. Un clic droit sur sa vignette ouvre un panneau où vous changez son nom, sa catégorie, son coût et sa hauteur, ou le retirez de la bibliothèque ; le modèle est mis à l’échelle de la nouvelle hauteur de la même façon dans toutes les directions. La catégorie décide de la ligne du budget, et de l’Analyse technico-économique (*Techno-Economic Analysis*), à laquelle le coût va, et le coût reste à zéro tant que vous n’en donnez pas un.

La simulation ne conserve que le nom, la taille, le coût et une empreinte de chaque objet qu’elle utilise, et jamais le modèle, parce que la licence d’un modèle acheté permet rarement de le transmettre. Lorsque la simulation s’ouvre sur un ordinateur dont la bibliothèque n’a pas l’objet, la fenêtre dessine une boîte transparente de sa taille avec un point d’interrogation, et le budget le compte toujours.

Un modèle détaillé peut avoir des millions de triangles. Lorsqu’un objet est petit à l’écran, la fenêtre dessine son image à sa place, si bien qu’un bois de tels arbres coûte peu vu de loin. Vu de près, de nombreuses copies d’un modèle lourd ralentissent encore la fenêtre, et le message de l’import le dit lorsqu’un modèle a plus de 300 000 triangles.




![La catégorie Mes objets du menu Site, avec la vignette Importer... et un arbre importé.](images/screens_3d/site_my_objects.png)

*La catégorie Mes objets du menu Site, avec la vignette Importer... et un arbre importé.*



#### Budget du site, TEA et LCA

Chaque type d’objet a un coût estimé (à l’unité, au mètre ou au mètre carré) en dollars américains de 2026, affiché sur sa vignette avant que vous le construisiez. La ligne Budget du site (*Site budget*) du menu Site indique le coût de l’ensemble du site, et un clic dessus ouvre un panneau avec le nombre et le coût de chaque catégorie, les terrassements (le volume de terre que les pinceaux de terrain ont déplacé), et le CO2 incorporé dans le béton, l’acier et l’asphalte du site et dans le gazole des terrassements. Ce sont des estimations approximatives pour la planification, et elles ne remplacent pas un devis.

DWSIM conserve un résumé du site dans la simulation, et deux outils de DWSIM Plus (Patreon) peuvent l’utiliser :

- **Analyse technico-économique** (*Techno-Economic Analysis*) : une option de l’onglet Coût d’investissement prend les Bâtiments auxiliaires (les bâtiments du site), la Préparation du site (routes, revêtements, clôtures, nature et terrassements) et un poste Installations du site (sécurité, utilitaires et véhicules) dans le site, ramenés à la date, au lieu et à la monnaie du cas, au lieu de pourcentages du coût des équipements achetés. La colonne Pourcentage de affiche 3D site sur ces lignes, et désactiver l’option rétablit les pourcentages.

- **Analyse du cycle de vie** (*Life Cycle Assessment*) : une option ajoute la construction du site à l’inventaire sous la forme du béton, de l’acier, de l’asphalte et du gazole de terrassement qu’elle demande, répartis sur une durée de vie du site que vous fixez (20 ans par défaut).

Les deux options sont désactivées par défaut, et elles ne sont disponibles que lorsque la simulation a un site construit dans la fenêtre 3D.




![L’onglet Coût d’investissement de l’Analyse technico-économique avec l’option activée : la Préparation du site, les Bâtiments auxiliaires et les Installations du site viennent du site construit dans la fenêtre 3D.](images/screens_3d/tea_site.png)

*L’onglet Coût d’investissement de l’Analyse technico-économique avec l’option activée : la Préparation du site, les Bâtiments auxiliaires et les Installations du site viennent du site construit dans la fenêtre 3D.*



#### Plateformes, échelles et escaliers

DWSIM dessine les accès que les opérateurs utilisent pour atteindre l’unité. Un récipient vertical de plus de 8 m de haut reçoit un anneau de plateforme tous les 6 m, avec un garde-corps, une lisse intermédiaire et une plinthe, ainsi qu’une échelle à crinoline depuis le niveau du sol. Lorsque le volant d’une vanne manuelle se trouve à plus de 1.83 m au-dessus du niveau du sol et qu’aucune plateforme ne l’atteint, DWSIM ajoute une plateforme sous le volant, le volant étant à 300 mm à l’intérieur de son bord. Le chemin d’accès est un escalier lorsque la vanne sert à réguler (une vanne à globe ou une vanne d’angle), parce qu’elle est manœuvrée souvent, et une échelle pour les autres vannes, avec une crinoline au-dessus de 3 m (ISO 14122).

Lorsque le volant ou le levier se trouve au-dessus du fond d’un réservoir qui a des plateformes annulaires, la plateforme repose sur le réservoir et s’avance au-dessus de son anneau le plus haut, où commence une échelle courte. L’opérateur monte l’échelle à crinoline du réservoir jusqu’à cet anneau, puis l’échelle courte, de sorte qu’une seule volée ne monte pas à plus de 10 m (ISO 14122-4).




![L’opérateur du mode marche montant l’échelle à crinoline d’une colonne, avec les anneaux de plateforme au-dessus.](images/screens_3d/access_climb.jpg)

*L’opérateur du mode marche montant l’échelle à crinoline d’une colonne, avec les anneaux de plateforme au-dessus.*



**Montée:** en mode marche, E au pied d’une échelle ou sur une plateforme permet de prendre l’échelle. W fait monter à 0.45 m/s et S fait descendre, la montée s’arrête à chaque plateforme, et E permet de descendre de l’échelle à cet endroit ou au pied. L’opérateur monte et descend les escaliers et marche sur les anneaux et les plateformes, et le garde-corps retient l’opérateur sauf là où arrive une échelle ou un escalier. Une vanne ou un manomètre est à portée entre 0.6 m sous les pieds et 2.4 m au-dessus.

**Dessiner vos propres accès:** lorsque vous importez un modèle d’unité ou que vous en construisez un, la catégorie Accès (*Access*) du menu Site (*Site*) contient les outils pour ses plateformes. Plateforme (*Platform*) dessine une plateforme sous forme de contour: cliquez sur ses coins et terminez par un double clic ou Entrée. PgUp et PgDn modifient sa hauteur, un clic sur le modèle prend la hauteur du point sur lequel vous cliquez, et un clic sur un volant place la plateforme à la hauteur qui permet de l’atteindre. Échelle (*Ladder*) place une échelle sur le bord d’une plateforme, jusqu’au sol en dessous, avec une crinoline au-dessus de 3 m. Escalier (*Stairway*) place un escalier sur un bord, et \[ et \] modifient sa pente de 30 à 45 degrés. Modifier (*Edit*) change le garde-corps, le nom, la hauteur ou la crinoline d’un élément, ou le supprime. Sur un modèle importé, les plateformes ne sont que des données superposées à sa charpente: elles fournissent le sol, la montée et l’étude, et un contour les montre pendant que vous modifiez.




![Une plateforme dessinée sous forme de contour avec l’outil Plateforme de la catégorie Accès.](images/screens_3d/access_platform.jpg)

*Une plateforme dessinée sous forme de contour avec l’outil Plateforme de la catégorie Accès.*



**Propositions et reconnaissance:** lorsque le schéma de procédé contient un modèle importé ou des accès de l’utilisateur, DWSIM n’ajoute pas de plateformes de lui-même. Propositions (*Proposals*) liste les vannes qu’aucun accès n’atteint encore, avec une plateforme pour chacune, et vous acceptez ou rejetez chaque proposition. Rechercher dans le modèle (*Find in the model*) lit le modèle importé et les plans des nuages de points et trouve les plateformes (plaques planes situées à plus de 0.5 m de hauteur et de plus de 1 m²), les échelles (paires de montants avec des barreaux, et leurs crinolines) et les escaliers (limons avec des marches). Vous conservez ou rejetez ce qu’il trouve. Les classes d’un fichier IFC et les noms d’une arborescence E3D aident là où la forme seule ne permet pas de décider.




![Les plateformes que DWSIM propose aux vannes qu’aucun accès n’atteint.](images/screens_3d/access_proposals.jpg)

*Les plateformes que DWSIM propose aux vannes qu’aucun accès n’atteint.*



**Enregistrés avec le schéma de procédé:** les accès de l’utilisateur sont enregistrés dans le schéma de procédé avec l’origine de chaque élément: dessiné par l’utilisateur, accepté à partir d’une proposition, trouvé dans le modèle importé ou trouvé dans un nuage de points. L’étude du travail en hauteur de la PrHA lit tout cela, ainsi que les accès que DWSIM dessine.

#### Le système de décharge

La catégorie Décharge (*Relief*) du menu Site dessine le système de décharge dont l’unité a besoin, à partir d’un dimensionnement préliminaire selon API 520 et API 521. Chaque récipient, ballon, colonne et réservoir sous pression reçoit une soupape de décharge tarée à sa pression de calcul, qui est la plus grande des deux valeurs suivantes: la pression de service plus 10 % ou plus 1.7 bar (relatif), sauf si vous en saisissez une. Sa charge est la plus grande entre le feu, à partir de la surface mouillée jusqu’à 7.6 m au-dessus du niveau du sol, et la sortie bloquée de la vapeur, et son orifice est la lettre API 526 que demande API 520. Un fluide qui brûle ou qui empoisonne va à la torche, et l’eau, l’azote, l’oxygène, l’argon, le dioxyde de carbone, l’hélium et l’air vont à l’atmosphère. Un réservoir atmosphérique respire par des soupapes de pression et de vide (API 2000), si bien qu’il ne reçoit pas de soupape de décharge.

**Le panneau:** Système de décharge (*Relief system*) ouvre le panneau. Il contient l’interrupteur qui dessine le système dans l’unité, une phrase avec la torche, les plages du type de torche, et une ligne pour chaque soupape avec son équipement, sa pression de tarage (saisissez la vôtre à cet endroit), sa charge, le cas qui détermine, son orifice et l’endroit où elle décharge. Une soupape peut être écartée.




![Le panneau du système de décharge, avec les soupapes de l’unité et la torche dont elles ont besoin.](images/screens_3d/relief_panel.png)

*Le panneau du système de décharge, avec les soupapes de l’unité et la torche dont elles ont besoin.*



**Dans l’unité:** chaque soupape se dresse sur une colonne montante au sommet de son équipement, avec son levier de soulèvement, de sorte que l’accès de l’unité l’atteint. Les branchements descendent de 1 pour 100 vers le collecteur, et le collecteur court au-dessus du pipe rack et descend de 1 pour 500 vers le ballon séparateur, à 15 m avant la torche. Une torche au sol fermée reçoit jusqu’à 50 t/h, une torche élevée jusqu’à 500 t/h, et au-delà une torche élevée avec un ballon séparateur plus grand et un ballon de garde hydraulique. Vous pouvez modifier ces plages dans le panneau. DWSIM place la torche du côté de l’unité opposé à la salle de contrôle, à la distance qui maintient 1.58 kW/m² sur l’équipement le plus proche, et Déplacer la torche (*Move the flare*) la place là où vous cliquez. Une soupape qui décharge à l’atmosphère reçoit un évent qui se termine 3 m au-dessus des plateformes situées à moins de 15 m.




![Les soupapes de décharge sur les séparateurs, le collecteur vers le ballon séparateur et la torche élevée.](images/screens_3d/relief_plant.jpg)

*Les soupapes de décharge sur les séparateurs, le collecteur vers le ballon séparateur et la torche élevée.*



**Le réseau de torche:** avec le réseau de conduites (*Pipe Network*) de DWSIM Premium+, Construire le réseau de torche dans le schéma transforme le système en un réseau que le schéma de procédé calcule (RELIEF-NET). Le réseau comprend un dispositif de décharge pour chaque soupape, les branchements et le collecteur avec les longueurs et les dénivelés de leurs tracés dans l’unité, le ballon séparateur, la ligne vers la torche, la cheminée et le bout de torche. Chaque soupape décharge sa charge déterminante en même temps, si bien que le réseau vérifie de façon prudente les contre-pressions du collecteur, et ses scénarios de décharge (*Relief Scenarios*) répartissent les charges par contingence. Pour le construire de nouveau, supprimez d’abord le réseau. Sans Premium+, le panneau n’affiche que le dimensionnement préliminaire.

#### Le drainage

La catégorie Drainage (*Drainage*) du menu Site dessine le drainage de l’unité. Une vanne de purge manuelle est placée au fond de chaque récipient, colonne et réservoir, sur le corps de chaque pompe et aux points bas des lignes de liquide. Lorsqu’une purge reçoit un fluide qui brûle ou qui empoisonne, elle va à la purge fermée: un collecteur enterré vers le ballon de purges fermées, dont la pompe envoie le liquide au bac à slops. Lorsqu’elle reçoit de l’eau ou un fluide inerte, elle va à un entonnoir de la purge d’eaux huileuses, qui aboutit au séparateur eau-huile. Une purge dangereuse au-dessus de 10 barg reçoit deux vannes en série.

**Eaux pluviales:** la zone de procédé pavée, sur 3 m autour des équipements, a une bordure, et sa pluie s’écoule par un puisard pour chaque 400 m² vers le séparateur. Le débit suit la méthode rationnelle, Q = C i A, avec 120 mm/h et C = 0.9 sauf si vous les modifiez, et la conduite vers le séparateur est dimensionnée selon Manning, à pleine section. Le séparateur suit API 421: des gouttelettes d’huile de 150 µm montent à 1.8 mm/s, sa surface horizontale est de 1.6 Q / Vt, et sa longueur est égale à cinq fois sa largeur. Il envoie son huile au bac à slops et son eau au traitement des effluents, qui rejette à l’exutoire.




![Le drainage à côté de l’unité: le ballon de purges fermées dans sa fosse avec sa pompe, le séparateur eau-huile, le bac à slops dans sa cuvette de rétention et le traitement des effluents.](images/screens_3d/drainage_plant.jpg)

*Le drainage à côté de l’unité: le ballon de purges fermées dans sa fosse avec sa pompe, le séparateur eau-huile, le bac à slops dans sa cuvette de rétention et le traitement des effluents.*



**Le panneau:** Drainage ouvre le panneau. Il contient l’interrupteur, trois phrases avec le ballon et sa pompe, les eaux pluviales et le séparateur, les champs de la pluie, du ruissellement et de la pression du double bloc, et une ligne pour chaque point de purge avec son type, son fluide, sa température et sa pression, la purge vers laquelle il va et ses vannes. Vous pouvez envoyer une purge vers l’autre purge ou l’écarter, et deux outils déplacent le séparateur et le bac à slops. Les lignes enterrées restent sous terre, et la fenêtre garde le sol au niveau du sol au-dessus d’elles.




![Le panneau du drainage, avec les points de purge de l’unité.](images/screens_3d/drainage_panel.png)

*Le panneau du drainage, avec les points de purge de l’unité.*



**Dans l’étude:** les vannes de purge sont des vannes manuelles de l’unité, si bien que l’accès et l’ergonomie de la PrHA les trouvent. La PrHA vérifie aussi ce que reçoit chaque purge, où elle va et par combien de vannes.

#### Importer un modèle 3D de l’installation

Lorsque l’installation a déjà un modèle 3D, tel que le modèle d’un programme de conception d’installations, un fichier IFC ou STEP des concepteurs ou un scan d’une installation en service, la fenêtre 3D peut afficher ce modèle à la place des équipements que DWSIM dessine. La fenêtre découpe le modèle en équipements, tuyauterie, structure et génie civil, propose l’objet du schéma de procédé que chaque équipement représente, et vous laisse vérifier et corriger les propositions dans une revue. Le fichier du modèle reste où il est : la simulation conserve son chemin, tel quel et relatif au fichier de simulation, et DWSIM conserve une copie préparée du modèle dans votre dossier de données utilisateur.

##### Formats

- **glTF, GLB, OBJ, STL et PLY :** DWSIM les lit, avec les noms et les couleurs des objets lorsque le fichier en contient.

- **FBX :** la fenêtre 3D le convertit.

- **3D DWF et DWFX :** les fichiers que Navisworks et les programmes de conception d’installations publient. DWSIM lit l’arborescence du modèle (zones, équipements, lignes) et le nom de chaque objet.

- **IFC (IFC2x3 et IFC4) :** DWSIM lit le repère et le nom de chaque élément, les assemblages qui le contiennent, sa couleur et sa classe. La classe indique si l’élément est un équipement (un réservoir, une pompe), une conduite ou une partie de la structure.

- **STEP, IGES, Rhino (.3dm) et FreeCAD (.fcstd) :** SolidCraft les convertit, c’est pourquoi il doit être installé. Les produits du fichier conservent leurs noms.

Lorsqu’un fichier ne donne pas son unité ou son axe vertical, DWSIM les devine d’après la taille du modèle. Le premier import déplace le modèle de sorte que le milieu de son plan soit à l’origine et que son point le plus bas soit sur le sol.

##### Importer le modèle

Importer... sur la ligne Modèle de l’installation du panneau Paramètres ouvre la boîte de dialogue de fichier. DWSIM lit le modèle en arrière-plan, et la ligne d’état indique comment se passe l’import ; un modèle de quelques millions de triangles prend de quelques secondes à une minute. Le modèle apparaît ensuite dans l’installation, et la ligne Afficher active et désactive le modèle et les équipements que DWSIM dessine. Supprimer retire le modèle de la simulation, et Ctrl+Z le rétablit.

Lorsque vous ouvrez la simulation sur un autre ordinateur, DWSIM cherche le fichier du modèle à son chemin et à côté du fichier de simulation, et il prépare de nouveau le modèle dès qu’il trouve le fichier. Si DWSIM ne trouve pas le fichier, la fenêtre dessine les équipements comme elle le fait sans modèle.

Lorsque les concepteurs enregistrent une nouvelle révision du fichier du modèle par-dessus l’ancienne, DWSIM s’en aperçoit tant que la fenêtre 3D est ouverte et relit le modèle là où se trouvait l’ancien. Les groupes que vous avez faits conservent leurs îlots, chaque objet du schéma de procédé conserve le groupe qui contient la plupart de ses anciens îlots, et les coupes sont refaites là où elles étaient. La ligne d’état indique ce qui a été conservé, et ce qui n’a pas été retrouvé apparaît dans la revue. Ctrl+Z revient à la révision précédente jusqu’à ce que vous rouvriez la fenêtre.

##### Équipements, tuyauterie et structure

DWSIM découpe le modèle en groupes, et chaque groupe est un équipement, de la tuyauterie, une structure ou du génie civil. Lorsque le fichier conserve une arborescence d’objets, les groupes viennent de l’arborescence : les mots des noms disent ce que contient une branche (EQUIPMENT, PIPING, STRUCTURE, CIVIL et leurs formes portugaises), et un objet dont le nom porte un repère, tel que V-100 ou P-250A, est un équipement. Lorsque le modèle est un seul maillage, les groupes viennent des formes. Un corps rond de la taille d’un ballon est un ballon ou une colonne, et il prend les piquages, les fonds, les jupes et les plateformes qui le touchent ; les conduites et les raccords qui se touchent forment des lignes ; une boîte compacte de la taille d’une machine est une machine ; et le reste est de la structure. Lorsqu’une ligne touche deux équipements, elle les relie, comme le fait une conduite de l’installation.

DWSIM propose ensuite, pour chaque équipement, l’objet du schéma de procédé qu’il représente. Le repère pèse le plus : lorsque l’équipement et l’objet ont le même repère, ou lorsque le nom de l’équipement est le repère de l’objet, la proposition est quasi certaine. Lorsque les équipements ne portent pas de repères, DWSIM compare le type d’équipement, sa taille, sa place dans l’installation et les lignes qui le relient aux autres, et il ne propose que les cas clairs. Associer (*Match*) propose de nouveau après que vous avez modifié le schéma de procédé, et il conserve les choix que vous avez déjà faits.

##### La revue

Revoir (*Review*) affiche le modèle avec ses groupes en couleurs : vert pour les équipements qui représentent un objet du schéma de procédé, jaune pour une proposition, gris pour les équipements sans objet, bleu pour la tuyauterie, et sable et brun pour la structure et le génie civil. Le panneau liste les équipements avec les propositions, et pour le groupe sélectionné il affiche la taille, le nombre d’îlots et les raisons de la proposition.

- **Sélectionner :** un clic sélectionne un groupe, Ctrl+clic ajoute des groupes à la sélection, Alt+clic choisit des îlots isolés d’un groupe, et un double clic cadre le groupe.

- **Choisir l’objet :** Accepter prend la proposition, Effacer abandonne l’objet, et Affecter choisit un autre objet dans la liste. Ajouter fait représenter un objet de plus par le groupe, comme lorsque le schéma de procédé dessine un échangeur de chaleur sous la forme de deux réchauffeurs. Créer dans le schéma de procédé ajoute un objet du schéma de procédé du type du groupe, là où se trouve le groupe.

- **Corriger les groupes :** Définir le rôle change ce que sont les groupes sélectionnés (équipement, tuyauterie, structure, génie civil ou masqué), Fusionner fait des groupes sélectionnés un seul groupe, et Séparer fait des îlots choisis avec Alt+clic un groupe à part.

- **Connexions manquantes :** la liste affiche les paires d’objets qu’une ligne du modèle relie alors qu’un courant du schéma de procédé ne le fait pas. Connecter -\> et Connecter \<- ajoutent le courant dans le sens que vous choisissez.

Chaque modification est une étape de Ctrl+Z dans la fenêtre, et DWSIM conserve les groupes et les choix dans la simulation.




![La revue d’un modèle exporté à partir de l’exemple de l’unité de traitement du gaz naturel. Chaque élément porte le repère de son objet du schéma de procédé, si bien que les dix éléments sont proposés (jaune), et les lignes sont bleues.](images/screens_3d/model_review.png)

*La revue d’un modèle exporté à partir de l’exemple de l’unité de traitement du gaz naturel. Chaque élément porte le repère de son objet du schéma de procédé, si bien que les dix éléments sont proposés (jaune), et les lignes sont bleues.*



Une fois qu’un groupe représente un objet du schéma de procédé, la fenêtre dessine le groupe du modèle à la place de l’équipement que DWSIM construit, et l’objet prend sa place dans l’implantation 3D d’après le groupe, si bien que vous ne pouvez pas l’y déplacer à la main. Là où le modèle a sa propre tuyauterie entre deux de ses éléments, les lignes que DWSIM trace entre eux lui cèdent la place.




![La même installation après l’acceptation des propositions : le modèle remplace les équipements, et les lignes que DWSIM trace cèdent la place à la tuyauterie du modèle.](images/screens_3d/model_in_place.png)

*La même installation après l’acceptation des propositions : le modèle remplace les équipements, et les lignes que DWSIM trace cèdent la place à la tuyauterie du modèle.*



##### Scans et maillages fusionnés

Une photogrammétrie ou un scan laser donne toute l’installation sous la forme d’une seule surface continue, et il en va de même d’un programme qui fusionne et remaille un modèle. Dans ce cas, DWSIM retire d’abord le sol, le plan sur lequel repose la plus grande partie de la surface tournée vers le haut, puis découpe le reste là où la surface se plie en un pli concave, comme là où une conduite entre dans un ballon ou où un ballon repose sur un skid. Une région en forme de tronçon de conduite compte comme une ligne, même là où elle se plie. Les régions passent ensuite par le même regroupement et la même association que les objets d’un fichier de CAO.

Lorsqu’une région contient encore deux choses, comme un ballon avec ses berceaux dans un scan bruité, la ligne Couper (*Cut*) de la revue la sépare. Sélectionnez les îlots ou le groupe, choisissez Horizontal, Transversal à X (*Across X*) ou Transversal à Y (*Across Y*), déplacez le plan avec le curseur, et cliquez sur Couper : les faces au-delà du plan deviennent de nouveaux îlots. DWSIM conserve la coupe avec le modèle et la refait chaque fois qu’il prépare le modèle.




![Une installation maillée comme une surface continue : le sol, les deux ballons, la ligne et le skid de la pompe ressortent comme des groupes distincts, et le plan de la ligne Couper traverse le ballon sélectionné.](images/screens_3d/model_scan_cut.png)

*Une installation maillée comme une surface continue : le sol, les deux ballons, la ligne et le skid de la pompe ressortent comme des groupes distincts, et le plan de la ligne Couper traverse le ballon sélectionné.*



#### Nuages de points : un scan laser de l’installation {#nuages-de-points-un-scan-laser-de-linstallation}

Un scan laser d’une installation déjà construite peut être affiché dans la fenêtre 3D, par-dessus l’installation du schéma de procédé. Vous pouvez y mesurer, laisser DWSIM y trouver les lignes et les ballons, reporter les tracés des lignes scannées dans les Segments de conduite de la simulation, et vérifier les nouveaux équipements par rapport à ce qui s’y trouve. La simulation ne change que lorsque vous acceptez une valeur.

##### Importer un nuage

Importer... sur la ligne Nuage de points (*Point cloud*) du panneau Paramètres accepte un fichier E57, LAS, PTS, PTX, XYZ (ainsi que TXT, ASC et CSV) ou PLY. Les programmes de scanner conservent des formats qui leur sont propres (RCP, LGS, LFD, FLS), c’est pourquoi vous devez en exporter du E57. Les scans du fichier doivent déjà être recalés, c’est-à-dire qu’ils doivent partager un même système de coordonnées.

DWSIM indexe le fichier une fois, et la ligne d’état indique où il en est. Un scan de quelques gigaoctets prend quelques minutes, et ensuite le nuage s’ouvre aussitôt. Le fichier de simulation conserve le chemin du fichier du nuage et l’endroit où le nuage se trouve dans l’installation, mais il ne conserve pas les points. L’index est conservé dans un cache sur votre ordinateur. Lorsque vous ouvrez la simulation sur un autre ordinateur, DWSIM cherche le fichier du nuage à son chemin et à côté du fichier de simulation, et il refait l’index lorsqu’il trouve le fichier.

Un nouveau nuage est placé avec le milieu de sa base à l’origine de l’installation, parce que les coordonnées d’un site peuvent en être éloignées de plusieurs kilomètres. Les lignes en bas du panneau Mesurer déplacent et tournent le nuage, et Mettre cette hauteur à zéro, après que vous avez mesuré un point du sol, ramène le sol du scan au sol de l’installation.

Les lignes sous Nuage de points choisissent ce qui colore les points (la couleur du scan, l’intensité, la hauteur, la classe ou l’écart), la taille d’un point, une coupe sous et au-dessus d’une hauteur, et une boîte de découpe autour des éléments sélectionnés, afin que vous voyiez seul un étage ou une seule unité. La fenêtre dessine autant de points que la qualité de l’image le permet (2 millions en Basse, 5 millions en Moyenne et 10 millions en Haute) et prend plus de détail là où la vue est proche.

##### Mesurer

Mesurer (*Measure*) ouvre un panneau en haut à droite, et à partir de là un clic sur le nuage mesure. Échap efface ce qui a été mesuré.

- **Point, distance et angle :** un point donne sa position et son élévation, deux points donnent la distance, la distance en plan et la différence de hauteur, et trois points donnent l’angle au deuxième.

- **Tube ou virole** (*Pipe or shell*) : un clic sur le côté d’une conduite ou d’un ballon ajuste un cylindre aux points qui l’entourent. Le panneau affiche le diamètre extérieur, la longueur, l’inclinaison et l’erreur de l’ajustement.

- **Suivre la ligne** (*Follow line*) : le même clic, puis DWSIM suit la conduite à travers ses coudes jusqu’à ce que les points s’arrêtent. Le panneau affiche la longueur le long de l’axe et le nombre de coudes.

- **Plan et sphère :** un sol, un mur ou une plaque, et un réservoir sphérique ou un fond.

Lorsque le diamètre est à 3 mm ou 2 % d’une taille nominale, le panneau affiche cette taille. Lorsqu’il tombe entre deux tailles, la ligne est probablement calorifugée, et le panneau liste les paires de taille et d’épaisseur d’isolation usuelle qui l’expliquent. Un scanner posé sur le sol ne voit pas le dessus d’une ligne, c’est pourquoi vous devez cliquer sur son côté.

Créer (*Create*) fait une opération unitaire à partir d’un cylindre ou d’une sphère ajusté, là où le scan en contient une : un ballon prend le diamètre et la longueur de la virole et est couché lorsque la virole l’est. Appliquer à l’objet sélectionné donne la position et la taille à un objet que le schéma de procédé a déjà.

##### Trouver l’installation

Trouver l’installation (*Find plant*) cherche toute l’installation dans le nuage sans clic. Il s’exécute en arrière-plan, et le même bouton l’annule. DWSIM trouve le sol, les murs et les plateformes, ajuste les conduites et les relie en lignes avec leurs coudes et leurs piquages en T, et prend les plus grands cylindres et sphères comme ballons, colonnes et réservoirs sphériques. Ce qui reste près d’une virole en fait partie, ce qui reste sur une ligne est un raccord, et ce qui se tient seul est un corps.

Le résultat s’ouvre dans la revue du modèle d’installation, décrite plus haut, où chaque équipement est associé à un objet du schéma de procédé d’après son type, sa taille, sa place et ses lignes, et où vous acceptez, affectez, fusionnez, séparez ou créez des objets. Avec Couleur du nuage \> Classe, le sol apparaît en brun, les murs et les plateformes en gris, les conduites en vert, les viroles en bleu, les sphères en violet, les corps en orange et les raccords en jaune. Les points que l’extraction n’a pas utilisés apparaissent en gris foncé, et c’est là qu’il faut chercher ce qu’elle a manqué.

##### Du terrain à la simulation

Vers la simulation... sur la ligne Données de terrain (*Field data*) affiche ce que Trouver l’installation a trouvé à côté de ce que contient le schéma de procédé.

- **Lignes** (*Lines*) : chaque ligne du terrain devient le profil hydraulique d’un Segment de conduite (*Pipe Segment*) : un tronçon droit pour chaque jambe, avec sa longueur et sa dénivellation, un coude à chaque changement de direction, et les tés et les réducteurs de la ligne. Un scan ne voit que l’extérieur d’une conduite, c’est pourquoi DWSIM lit la taille nominale d’après le diamètre mesuré et prend la paroi dans la série que vous choisissez. Appliquer écrit le profil dans un Segment de conduite, ou place un nouveau Segment de conduite à la place d’un courant.

- **Équipement** (*Equipment*) : pour chaque objet qu’un équipement du scan représente, un tableau affiche le diamètre, la longueur, l’orientation et l’élévation de la simulation et du terrain, et la valeur du terrain est rouge lorsque les deux diffèrent de plus de 2 % ou 2 cm. Écrire donne les valeurs cochées à l’objet. Un ballon séparateur prend le diamètre, la longueur et l’orientation, et un réservoir prend le volume qu’ils donnent.

L’extraction ne distingue pas les vannes, les brides et les supports, si bien qu’ils ne figurent pas dans le profil : le panneau indique combien de raccords la ligne a, et vous ajoutez les vannes dans l’éditeur du Segment de conduite. Résolvez le schéma de procédé après un Appliquer pour voir la perte de charge.

##### Vérifier une installation existante

Installation existante... sur la ligne Données de terrain contient les vérifications d’une modernisation par rapport au scan de l’installation.

- **Volumes masqués :** placez la boîte de découpe autour d’une partie du nuage qui a été démolie ou qui gêne, puis appuyez sur Masquer la boîte de découpe. Ses points sont écartés du dessin, des clics, de la liste des collisions et de la carte des écarts, et Restaurer les affiche de nouveau.

- **Interférences** (*Clashes*) : Vérifier les collisions teste les nouveaux objets du schéma de procédé par rapport au nuage. Un objet est nouveau lorsque le scan ne l’a pas vu, c’est-à-dire lorsqu’il n’a pas pris une partie de l’extraction, une forme ajustée ou une ligne du terrain, et une ligne est nouvelle lorsqu’elle commence ou finit à un nouvel équipement. La liste contient les objets dont des points du nuage se trouvent plus profondément que la tolérance sous leur surface, et un clic sur une ligne y amène la vue.

- **Carte des écarts :** Comparer mesure la distance de chaque point du nuage aux équipements et aux lignes du schéma de procédé, ou à un modèle d’installation importé. Avec Couleur du nuage \> Écart, le nuage est bleu sur la référence, rouge dans la plage que vous avez donnée et gris au-delà, et le panneau indique combien de points sont dans la plage et à quelle distance ils sont en moyenne.

- **Positions du scanner :** lorsque le fichier indique où se trouvait le scanner (un E57 avec la pose de chaque scan, ou un PTX), Aller amène la vue à cet endroit et Marcher démarre l’opérateur de terrain à partir de là.

##### L’assistant, les scripts et l’exemple

L’Assistant AI (*The AI Assistant*) liste les nuages, importe un fichier dont vous donnez le chemin, mesure une conduite, une virole ou un niveau à un endroit, trouve l’installation, liste ce que le terrain a par rapport à la simulation, liste les collisions et écrit la carte des écarts. Il lit les nuages et n’écrit pas dans le schéma de procédé. Les scripts accèdent aux mêmes outils par la partie Nuages de l’installation 3D de la Fluent API, qui peut aussi écrire un scan synthétique de l’installation d’un schéma de procédé pour essayer les outils.

L’exemple DWSIM 3D - Installation existante par rapport à un nuage de points est fourni avec un petit scan synthétique à côté. Son ballon V-201 est nouveau, si bien que le scan ne le contient pas, et il se trouve en travers d’une ligne scannée.

L’extraction a été testée sur des scans synthétiques, dessinés à partir de schémas de procédé avec le bruit et les ombres d’un instrument réel, où elle trouve de 96 à 100 % de la longueur de conduite ainsi que tous les ballons et toutes les colonnes. Elle n’a pas encore été exécutée sur un scan réel. Attendez-vous à ce qu’elle manque les conduites plus fines que trois espacements de points, les conduites cachées derrière d’autres et les équipements qui ne sont pas ronds, tels que les pompes, les compresseurs et les aéroréfrigérants, et retirez dans la revue les garde-corps et les poteaux qui ressortent comme des lignes.

#### Notes et limites

- **Modèles** (*Models*) : la fenêtre dessine des modèles simples à faible nombre de polygones. Les équipements viennent de leurs tailles simulées, si bien qu’ils ressemblent à l’installation par les proportions mais pas dans tous les détails, et les personnes et les véhicules sont stylisés.

- **Positions :** le dessin 2D et la fenêtre 3D conservent des positions séparées, si bien que l’agencement de l’un ne réagence pas l’autre.

- **Langue** (*Language*) : la fenêtre suit la langue de DWSIM, mais les noms des équipements et de leurs propriétés, et les textes que DWSIM écrit pour la fenêtre (l’état du jumeau, les instructions d’une tournée, la légende d’une étude de torche, les avertissements du terrain), restent en anglais.

- **Simulation :** le site, les personnes et les effets ne participent pas à la simulation.

- **Modèles d’installation :** la fenêtre affiche un modèle importé tel quel et ne modifie pas sa géométrie. Les ouvertures des murs et des dalles IFC ne sont pas découpées, et un bord IFC courbe est dessiné à travers ses points de contrôle. Un scan sans repères demande la revue, parce que ses formes indiquent le type de chaque équipement et laissent ouvert de quel objet du schéma de procédé il s’agit.

- **Nuages de points :** les scans d’un fichier doivent déjà être recalés, puisque DWSIM n’aligne pas un scan sur un autre. Un poste de terrain et un écran de la salle de contrôle ne dessinent pas le nuage, parce que son index se trouve sur l’ordinateur qui exécute DWSIM. L’écart n’a pas de signe, si bien qu’un point à l’intérieur d’un solide affiche la même couleur qu’un point aussi loin à l’extérieur.

