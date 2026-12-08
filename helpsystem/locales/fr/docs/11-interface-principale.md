# Interface principale

#### Écran d’accueil {#écran-daccueil}

DWSIM s’ouvre sur un écran d’accueil, qui se trouve dans la même fenêtre que les simulations. Lorsque vous créez ou ouvrez la première simulation, elle prend la place de l’écran d’accueil, et l’écran d’accueil revient lorsque vous fermez la dernière.

C’est le même écran d’accueil que celui de l’interface classique (*Classic UI*) (Section [§](05-ecran-daccueil.md#sec:welcome-screen)), avec les mêmes pages, les mêmes cartes et les mêmes assistants (Figure [1](#fig:welcome-crossplatform)). La page de démarrage de l’interface multiplateforme (*Cross-Platform UI*) n’a pas le bouton de fermeture de l’interface classique, parce que la première simulation que vous ouvrez prend la place de l’écran.

Dans l’édition open source de DWSIM, la barre de gauche n’affiche que le nom DWSIM, et les cartes qui nécessitent l’édition Patreon portent l’étiquette « Édition Patreon ». Lorsque vous cliquez sur l’une de ces cartes, DWSIM ouvre la page de l’édition Patreon.



<a id="fig:welcome-crossplatform"></a>
![L’écran d’accueil de l’interface multiplateforme.](images/screens110/welcome_crossplatform.png)

*Figure 1: L’écran d’accueil de l’interface multiplateforme.*



#### La fenêtre de simulation

Les simulations s’ouvrent comme des onglets d’une seule fenêtre, et non comme des fenêtres séparées. L’onglet au premier plan fournit la barre de menus, les barres d’outils et les panneaux, et le titre de la fenêtre affiche son nom. Vous pouvez faire glisser un onglet hors de la fenêtre lorsque vous voulez deux simulations côte à côte, puis le replacer ensuite. La fermeture d’un onglet demande une confirmation, parce que les modifications non enregistrées sont perdues.

Lorsque vous créez une simulation, l’assistant **Nouvelle simulation** (*New Simulation*) s’ouvre par-dessus (Figure [2](#fig:newsim-start-cp)). C’est le même assistant que celui de l’interface classique (*Classic UI*), avec les mêmes étapes (Section [Assistant Nouvelle simulation](06-simulation.md#sec:new-simulation-wizard)).



<a id="fig:newsim-start-cp"></a>
![<span id="fig:newsim-start-cp" data-label="fig:newsim-start-cp"></span>L’assistant Nouvelle simulation (<em>New Simulation</em>) dans l’interface multiplateforme (<em>Cross-Platform UI</em>).](images/screens111/newsim_start_cp.png)

*Figure 2: <span id="fig:newsim-start-cp" data-label="fig:newsim-start-cp"></span>L’assistant Nouvelle simulation (<em>New Simulation</em>) dans l’interface multiplateforme (<em>Cross-Platform UI</em>).*



#### Panneaux

La fenêtre de simulation est un ensemble de panneaux ancrables. Chacun d’eux peut être redimensionné, déplacé vers un autre bord, empilé comme onglet à côté d’un autre panneau, ou épinglé pour qu’il se réduise à une bande lorsqu’il n’est pas utilisé. La disposition par défaut est la suivante:

- **Editor (*Editor*)** (à gauche) - l’éditeur de propriétés de l’objet sélectionné sur le schéma de procédé. Les courants et les opérations unitaires ouvrent un éditeur organisé comme celui de l’interface classique (*Classic UI*); les autres objets utilisent un éditeur générique avec des onglets Connexions, Propriétés, Propriétés personnalisées, Dynamique, Résultats et Apparence, qui n’affiche que les onglets applicables.

- **Schéma de procédé (*Flowsheet*)** (au centre) - le diagramme de flux du procédé.

- **Résultats (*Results*)** (au centre) - la liste des objets du schéma de procédé, avec une grille de propriétés et un rapport texte pour l’objet sélectionné.

- **Courants de matière (*Material Streams*)** (au centre) - une colonne par courant de matière et une ligne par propriété. Les propriétés spécifiées des courants d’alimentation peuvent être modifiées directement dans cette grille.

- **Feuille de calcul (*Spreadsheet*)** (au centre) - une feuille de calcul dont les cellules peuvent lire le schéma de procédé et y écrire.

- **Gestionnaire de dynamique (*Dynamics Manager*)** (au centre) - ensembles d’événements, matrices cause-effet, intégrateurs et programmes.

- **Objets (*Objects*)** (à droite) - la palette d’objets, regroupés par catégorie. Les objets sont ajoutés en les faisant glisser sur le diagramme ou en double-cliquant dessus.

- **Journal (*Log*)** (en bas) - messages du solveur et de l’application, les plus récents en premier.

- **Commandes de l’intégrateur (*Integrator Controls*)** (en bas) - exécute un programme de simulation dynamique.

Les panneaux sont affichés et masqués depuis le menu **Vue** (*View*). Leur disposition est enregistrée dans le fichier de simulation, si bien qu’un schéma de procédé se rouvre avec la disposition avec laquelle il a été enregistré. L’interface classique (*Classic UI*) conserve sa propre disposition dans le même fichier, et aucune des deux interfaces ne perturbe celle de l’autre.

#### Menus et barres d’outils

La barre de menus appartient à la simulation qui est au premier plan:

- **Fichier (*File*)** - nouveau, ouvrir et fichiers récents, enregistrer et enregistrer sous, exporter le schéma de procédé sous forme d’image PNG, de dessin SVG ou de fichier PDF, et fermer.

- **Modifier (*Edit*)** - annuler et rétablir, les commandes de presse-papiers et de sélection, cloner et déconnecter, ainsi que les deux fenêtres de configuration: Paramètres de la simulation (*Simulation Settings*) (Alt+M) et Paramètres généraux (*General Settings*) (Alt+G).

- **Solveur (*Solver*)** - Résoudre (F5), Forcer le calcul (*Force Solve*) et Abandonner, ainsi que les commutateurs Calculateur du schéma actif (*Flowsheet Calculator Active*) (F6) et Solveur d’ajustement simultané (*Simultaneous Adjust Solver*) (F7).

- **Insérer (*Insert*)** - courants de matière et d’énergie, tableaux de propriétés, tableaux de propriétés maîtres, tableaux de feuille de calcul, graphiques et blocs de texte.

- **Outils (*Tools*)** - le gestionnaire d’extensions d’opérations unitaires, les outils de création de constituants et de caractérisation pétrolière, le gestionnaire de réactions, la régression de données, le gestionnaire de scripts, l’éditeur de systèmes d’unités, les rapports de l’inspecteur et les outils d’IA.

- **Dynamique (*Dynamics*)** - le commutateur du mode dynamique, le gestionnaire de dynamique, les commandes de l’intégrateur et l’outil de réglage des régulateurs PID.

- **Utilitaires (*Utilities*)** - les calculs autonomes décrits plus loin dans cette partie.

- **Analyse du schéma (*Flowsheet Analysis*)** - analyse de sensibilité, optimiseur multivariable, synthèse des bilans matière et énergie et graphique de propriétés.

- **Résultats (*Results*)** - la visionneuse de rapports Markdown.

- **Plugins** - les plugins trouvés dans le dossier des plugins situé à côté de l’application.

- **Vue (*View*)** - afficher ou masquer le panneau Editor, la palette d’objets, le panneau Journal et la barre d’outils secondaire, fermer tous les éditeurs ouverts, et les commandes de zoom.

- **Aide (*Help*)** - le guide de l’utilisateur, l’assistance, le signalement de bogues et la fenêtre À propos.

Les extensions installées ajoutent leurs propres entrées aux menus Fichier, Modifier, Vue, Outils, Utilitaires, Dynamique, Résultats et Aide, selon la catégorie que chacune déclare.

La barre d’outils principale située sous le menu est divisée en groupes: enregistrement et paramètres de la simulation; le solveur en régime permanent, avec le commutateur du calculateur, Forcer le calcul (*Force Solve*), Résoudre et Abandonner; annuler et rétablir; le solveur dynamique; les **états du schéma de procédé**, où la solution actuelle peut être stockée sous un nom, restaurée plus tard ou supprimée; et les commandes de zoom, de connexion, de suppression et d’inspecteur.

Une deuxième barre d’outils, masquée par défaut et activée avec Vue \> Afficher la barre d’outils secondaire (*View \> Show Sub-Toolbar*), comporte les commutateurs Grille, Magnétisme et Sélection multiple, les huit commandes d’alignement et d’espacement, et une zone qui trouve un objet par son nom et l’amène dans la vue.

La barre d’état située au bas de la fenêtre indique la dernière action à gauche et le niveau de zoom actuel à droite.

#### Apparence

L’aspect de l’application se règle dans l’onglet **Interface** de la fenêtre Préférences:

- **Thème (*Theme*)** - Clair, Sombre ou Défaut du système. Les thèmes Clair et Sombre sont mémorisés d’une session à l’autre et sont appliqués dès l’écran de démarrage.

- **Facteur d’échelle (*Scaling Factor*)** - entre 0.2 et 3.0, pour les écrans à haute densité. Il prend effet au prochain démarrage de DWSIM.

- **Culture** - anglais, portugais (Brésil), allemand, espagnol, russe, français et chinois simplifié.

Les tailles de police utilisées par les éditeurs d’objets et par les rapports texte se trouvent dans l’onglet **Schéma de procédé** (*Flowsheet*) de la même fenêtre.

