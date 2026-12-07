# Vue d’ensemble

Le menu CAO (*CAD Tools*) de la fenêtre du schéma de procédé transforme une simulation résolue en documents d’un projet d’installation : un modèle 3D de l’installation, construit dans SolidCraft, et les plans du procédé et de ses équipements, dessinés dans CADCraft. Les plans sont le schéma de procédé (PFD), le schéma de tuyauterie et d’instrumentation (P&ID), un plan d’ensemble de chaque équipement, un isométrique de chaque ligne, les fiches techniques et le plan d’implantation. Le menu et ses boîtes de dialogue sont les mêmes dans les interfaces classique et multiplateforme.

SolidCraft et CADCraft sont des programmes distincts que vous installez séparément ; CADCraft existe aussi dans la suite ArtCraft, à côté de SolidCraft. DWSIM pilote leurs programmes en ligne de commande, `solidcraft-cli` et `cadcraft-cli`, et ne lie rien d’eux, si bien qu’un outil ne s’exécute que là où son programme est installé. DWSIM cherche chaque programme dans le dossier choisi dans une boîte de dialogue du menu CAO, puis dans le dossier désigné par la variable d’environnement `SOLIDCRAFT_HOME` ou `CADCRAFT_HOME`, puis dans les dossiers d’installation habituels et dans le `PATH`.

|  |  |
|:---|:---|
| **Élément de menu** | **Fonction** |
| **Exporter le modèle 3D de l’installation** | Construit le modèle 3D du schéma de procédé et l’enregistre sous forme de conception SolidCraft, de fichier STEP, d’images, de liste des lignes, de métré des matériaux et de visionneuse web. |
| **Mettre à jour les données du modèle 3D de l’installation** | Envoie les données de fonctionnement du schéma de procédé résolu au modèle 3D sans le reconstruire. |
| **Réinitialiser l’implantation 3D de l’installation** | Oublie les positions des éléments déplacés dans SolidCraft, si bien que le modèle suivant suit de nouveau le dessin du schéma de procédé. |
| **Exporter le diagramme de flux de procédé** | Le PFD avec son tableau des courants. |
| **Exporter le P&ID** | Le P&ID avec les numéros de lignes, les boucles de régulation, les indicateurs, les soupapes de sûreté et une feuille de légende. |
| **Exporter les plans d’équipements** | Un plan d’ensemble de chaque ballon, colonne, réservoir, échangeur, pompe et compresseur. |
| **Exporter les isométriques de tuyauterie** | Un isométrique de chaque ligne du modèle 3D, avec ses données de ligne et sa nomenclature. |
| **Exporter les fiches techniques** | Une fiche technique pour chaque équipement, chaque boucle de régulation et chaque indicateur local. |
| **Exporter le plan d’implantation** | Le plan d’implantation du modèle 3D avec les coordonnées des équipements. |
| **Exporter tous les plans** | Tous les plans ci-dessus en une seule exécution, réunis dans un PDF formant un seul jeu de plans. |

#### La boîte de dialogue d’un outil

Chaque élément du menu ouvre une boîte de dialogue avant de s’exécuter. Les groupes qu’elle affiche dépendent de l’outil :

- **Programme** (*Program*) : le dossier de SolidCraft ou de CADCraft que DWSIM a trouvé, et la version de son programme en ligne de commande. Parcourir choisit un autre dossier. Une version plus ancienne que celles avec lesquelles les exports ont été conçus (SolidCraft 0.30, CADCraft 0.17) s’affiche en orange : l’outil s’exécute encore, mais certaines parties de l’export peuvent échouer.

- **Sortie** (*Output*) : le dossier de sortie, ou le fichier DXF d’un plan d’une seule feuille, et l’option d’ouvrir le résultat lorsque l’outil a terminé. Le choix est enregistré avec la simulation, relativement à son dossier lorsqu’il s’y trouve, si bien que l’export suivant de la même simulation va au même endroit.

- **Plan et Cartouche** (*Drawing* et *Title block*) : la norme de dessin, les fichiers enregistrés et les champs du cartouche, décrits avec les plans plus loin.

- **Éléments à dessiner** (*Items to draw*) : pour les outils qui dessinent une feuille par élément ou par ligne, la liste dans laquelle choisir.

- **Modèle 3D** (*3D model*) : pour les isométriques et le plan d’implantation, indique si le modèle 3D a changé dans SolidCraft depuis la dernière lecture par DWSIM.

- **Valeurs par défaut** (*Defaults*) : remet les options de la boîte de dialogue et sa sortie à leurs valeurs par défaut.




![La boîte de dialogue du schéma de procédé, avec le cartouche rempli.](images/screens_cad/dialog_pfd.png)

*La boîte de dialogue du schéma de procédé, avec le cartouche rempli.*



#### Fichiers d’un export précédent

Lorsqu’un export remplacerait les fichiers d’un export précédent, le premier clic sur Exporter les liste et transforme le bouton en Remplacer ; le second clic lance l’outil. Un plan modifié dans CADCraft ou dans un autre programme de CAO perd ces modifications lorsqu’il est remplacé, c’est pourquoi la boîte de dialogue propose de conserver les anciens fichiers : cochez *Conserver les anciens fichiers* et ils sont déplacés dans un dossier nommé Superseded, avec la date et l’heure, à côté des nouveaux. Le modèle 3D est exclu de cette vérification, parce que l’exporter de nouveau est la façon de le mettre à jour et que les éléments déplacés dans SolidCraft sont conservés.

#### Progression et annulation

Un outil s’exécute en arrière-plan, si bien que DWSIM reste disponible pendant que SolidCraft ou CADCraft travaille. Une petite fenêtre indique l’étape où en est l’outil (pour les outils qui dessinent beaucoup de feuilles, quelle feuille sur combien) et le temps écoulé. Annuler ferme SolidCraft ou CADCraft aussitôt et arrête l’outil ; ce qui était terminé reste dans le dossier de sortie. Lorsque l’outil a terminé, la fenêtre indique ce qui s’est passé et peut ouvrir le dossier de sortie, et les messages du schéma de procédé listent les fichiers enregistrés et tout ce qui a été laissé de côté. Fermer la fenêtre laisse l’outil s’exécuter.




![La fenêtre de progression pendant un rendu.](images/screens_cad/progress.png)

*La fenêtre de progression pendant un rendu.*



