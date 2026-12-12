# La fenêtre

Les entrées sont à gauche et les résultats à droite. **Charger un cas** (*Load case*) et **Enregistrer le cas** (*Save case*) lisent et écrivent dans un fichier tout ce que contient la fenêtre, avec l’extension `.dwrsc`. Un fichier de cas portant le nom du schéma de procédé, enregistré à côté de celui-ci, est chargé à l’ouverture de la fenêtre.

#### Simulateur de réservoir

**Vérification** (*Check*) recherche l’interpréteur de commandes Linux, Python et les paquets OPM dans l’environnement Python dont le chemin est indiqué, et signale ce qui manque. **Installer** (*Install*) crée l’environnement et télécharge OPM Flow. Le chemin se trouve dans l’environnement Linux (`~/dwsim-opm/venv` par défaut) et accepte des lettres, des chiffres et les caractères `/ . _ - ~`.

#### Modèle de réservoir

Le modèle de réservoir est indiqué par son chemin Windows, ou par un chemin dans WSL lorsqu’il commence par `/` ou `~`. Le dossier de sortie du simulateur de réservoir est `rc_out`, à côté du modèle de réservoir, sauf si un autre est indiqué. **Lire le modèle de réservoir** (*Read the reservoir model*) démarre le simulateur, liste les unités du modèle de réservoir, ses pas de rapport, ses puits et ses groupes, puis l’arrête.

L’outil exécute une copie du modèle de réservoir (avec `_RC` dans son nom) qui demande les vecteurs de résumé que le couplage lit. Le fichier d’origine n’est pas modifié.

#### Schéma de procédé

Réseau de conduites des puits :  
le réseau dont les blocs Source représentent les producteurs.

Composition de l’huile de bac de stockage issue de, Composition du gaz de séparateur issue de :  
deux courants de matière du schéma de procédé. Seules leurs compositions sont utilisées. Les débits d’huile et de gaz du réservoir sont des volumes en surface ; ils deviennent des moles de ces deux mélanges, et d’eau lorsque le puits en produit.

Composé eau :  
le composé qui reçoit l’eau produite.

Masse volumique de l’huile de bac de stockage :  
convertit le volume d’huile en masse. Elle doit être celle qu’utilise le modèle de réservoir (mot-clé `DENSITY`). Avec la valeur zéro, elle est prise dans le paquet de propriétés du schéma de procédé.

#### Puits

Chaque producteur du modèle de réservoir est associé à un bloc Source du réseau. **Associer les puits aux sources par nom** (*Map the wells to the sources by name*) remplit le tableau pour les sources dont l’étiquette contient le nom du puits. Pendant l’exécution, la source est réglée sur le débit massique du puits, et la pression que le réseau trouve à cet endroit est ce qui est renvoyé au réservoir.

#### Couplage

Relaxation de la limite THP :  
la fraction de l’écart entre la limite actuelle et la pression du réseau dont la limite se déplace à chaque pas. Une valeur de 0.5 est un bon point de départ ; 1 prend la pression du réseau telle quelle.

Plus grande variation de la limite THP par pas :  
dans l’unité de pression du modèle de réservoir. Une limite qui saute au-dessus de ce qu’un puits peut délivrer conduit le simulateur de réservoir à fermer le puits, et le puits reste fermé lorsque la limite redescend. Une borne de quelques bar par pas permet au débit de suivre la limite. Avec zéro, la variation n’est pas bornée.

Réutiliser la solution du schéma de procédé :  
saute la résolution du schéma de procédé à un pas où les débits de chaque puits ont varié de moins que cette fraction depuis la dernière solution.

Limite de temps d’une résolution du schéma de procédé :  
un pas dont le schéma de procédé ne converge pas dans ce délai est compté comme échoué.

Pas de rapport à exécuter :  
zéro exécute le modèle de réservoir jusqu’à sa fin.

Exécuter le réservoir seul :  
conserve les limites THP du modèle de réservoir et exclut le schéma de procédé. C’est la référence à laquelle comparer une exécution couplée.

#### Retours du schéma de procédé vers le réservoir

Un retour lit une valeur du schéma de procédé après chaque pas et la définit dans le réservoir pour le pas suivant.







| **Retour** | **Ce qu’il définit** |
|:---|:---|
| Gas injection, Water injection | Le débit d’injection d’un groupe (`GCONINJE` ; les injecteurs du groupe passent en contrôle de groupe) ou d’un injecteur (`WCONINJE`). |
| Oil, Gas, Water or Liquid production limit | La limite d’un groupe (`GCONPROD`). Le simulateur de réservoir répartit la réduction entre les puits selon les règles de groupe du modèle de réservoir. |
| Lift gas supply | Le débit de gaz de lift de chaque producteur d’un groupe (`WELTARG ... LIFT`), réparti également ou selon les poids indiqués. Les tables de lift des puits nécessitent l’axe du gaz de lift. |



La valeur provient d’un courant de matière lu comme gaz, comme eau ou comme huile de bac de stockage (volume standard), d’une propriété d’un objet quelconque, ou d’une constante. Elle est multipliée par le facteur, maintenue entre le minimum et le maximum, et peut être sous-relaxée. Les constantes et les bornes sont dans les unités du modèle de réservoir ; un maximum de zéro signifie qu’il n’y a pas de borne. La cible est un groupe du modèle de réservoir, ou un injecteur pour les retours d’injection.

#### Tables pour le modèle de réservoir

Deux tables peuvent être générées à partir du fluide du schéma de procédé, afin que le réservoir et la surface travaillent avec le même fluide.

PVT black-oil :  
les mots-clés `DENSITY`, `PVTO`, `PVDG` et `PVTW`, obtenus par recombinaison de l’huile de bac de stockage avec le gaz de séparateur à chaque rapport gaz-huile, amenée au point de bulle à la température du réservoir avec le paquet de propriétés du schéma de procédé. La masse volumique de l’huile de bac de stockage de la table est copiée dans la fenêtre.

Table de lift :  
une table `VFPPROD` pour un tubing défini par sa longueur, sa montée verticale et son diamètre, calculée avec l’opération unitaire Conduite pour les débits d’huile, pressions en tête de tubing, fractions d’eau, rapports gaz-huile et débits de gaz de lift listés. Les points où le puits ne peut pas produire sont extrapolés et comptés dans la ligne d’état.

Chaque table est enregistrée sous forme de fichier include. La table PVT va dans la section `PROPS` du modèle de réservoir, à la place des mots-clés qu’elle remplace ; la table de lift va dans la section `SCHEDULE`, avant les contrôles de puits qui l’utilisent.

#### Exécution et résultats

**Exécuter** (*Run*) enregistre une copie privée du schéma de procédé et travaille sur celle-ci, de sorte que le schéma de procédé ouvert reste tel quel et reste utilisable pendant l’exécution. **Arrêter** (*Stop*) termine l’exécution après le pas en cours et conserve ce qui a été calculé. Les résultats suivent l’exécution :

Récapitulatif :  
l’huile cumulée, le débit et la pression finaux, les résolutions du schéma de procédé qui ont réussi et celles qui ont échoué, ainsi que les remarques de l’exécution.

Terrain :  
l’huile, le gaz et l’eau des puits couplés en fonction du temps, avec l’injection et la pression moyenne du réservoir.

Puits :  
le débit d’huile et la limite THP de chaque puits en fonction du temps, et un tableau avec le rapport gaz-huile, la fraction d’eau, la pression de fond, la limite THP et la pression du réseau par pas.

Retours :  
la valeur que chaque retour avait en vigueur et la valeur lue dans le schéma de procédé, pas à pas.

Journal :  
les messages de l’exécution.

**Exporter en CSV** (*Export CSV*) écrit les trois tableaux dans un fichier.

#### Remarques d’une exécution

Les remarques de l’onglet Récapitulatif signalent ce qui mérite un examen :

Le schéma de procédé n’a pas convergé à certains pas :  
à ces pas, les limites THP et les retours ont conservé les valeurs du dernier bon pas. La copie du schéma de procédé est rechargée avant le pas suivant. Un Réseau de conduites converge mal à très bas débit ; les puits que le modèle de réservoir réduit à un petit débit peuvent perdre de la production tandis que la limite reste à la valeur du dernier bon pas.

Le réservoir a injecté moins que la cible :  
l’injecteur est fermé ou à sa limite de pression.

La limite n’a jamais agi :  
le groupe est resté sous la limite pendant toute l’exécution.

Des puits ont cessé de produire :  
avec le pas auquel chacun s’est arrêté.

