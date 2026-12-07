# Structure et configuration de la simulation dynamique

#### Configuration du modèle dynamique

Un modèle dynamique dans DWSIM peut être configuré à partir d’un schéma de procédé résolu en régime permanent. En outre, chaque courant de matière frontière doit avoir une spécification de pression ou de débit. En mode dynamique, une opération unitaire vanne connectée à ces courants détermine les relations pression-débit pour le reste du schéma de procédé, à mesure que les autres blocs d’opérations unitaires sont résolus à chaque pas de temps (Figure [1](#fig:dyn1)).



<a id="fig:dyn1"></a>
![<span id="fig:dyn1" data-label="fig:dyn1"></span>Exemple de schéma de procédé valide pour le mode dynamique. Les deux courants frontières sont connectés à des vannes. Le courant d’entrée a une spécification de débit tandis que le courant de sortie a une spécification de pression.](images/screens60/dyn1.png)

*Figure 1: <span id="fig:dyn1" data-label="fig:dyn1"></span>Exemple de schéma de procédé valide pour le mode dynamique. Les deux courants frontières sont connectés à des vannes. Le courant d’entrée a une spécification de débit tandis que le courant de sortie a une spécification de pression.*



#### Jeux d’événements

Les événements dynamiques sont des modifications de propriétés qui se produisent à un pas de temps défini. Un groupe d’événements dynamiques s’appelle un jeu d’événements.

Les événements de modification de propriété peuvent passer d’un état précédent de façon « soudaine » (échelon), linéaire, log-linéaire, log-linéaire inverse ou aléatoire entre les deux états (l’état de référence et celui que définit l’événement lui-même).

#### Matrices de cause à effet

Les matrices de cause à effet sont constituées d’un ensemble de modifications de propriétés qui se produisent après l’activation d’une alarme pendant la simulation dynamique. Chaque activation d’alarme déclenche une modification de propriété définie par l’utilisateur.

#### Intégrateurs

Les intégrateurs sont les composants chargés d’exécuter le schéma de procédé séquentiellement dans une simulation dynamique. Ils peuvent être configurés pour s’exécuter pendant une durée spécifiée à intervalles fixes, en déclenchant les solveurs de bilan de matière et d’énergie selon la préférence de l’utilisateur.

##### Variables surveillées

Chaque intégrateur peut avoir un ensemble de variables surveillées, c’est-à-dire un ensemble de propriétés d’objets dont les valeurs seront stockées après chaque pas d’intégration. Les valeurs des variables surveillées peuvent être exportées pour une visualisation ultérieure dans le tableur.

#### Planifications

La planification est un ensemble de définitions qui, ensemble, peuvent être considérées comme une *étude de cas* dans le contexte d’une simulation dynamique. Une planification doit avoir les éléments suivants définis pour pouvoir s’exécuter :

- Intégrateur associé (obligatoire)

- Jeu d’événements (facultatif)

- Matrice de cause à effet (facultative)

- État initial du schéma de procédé (facultatif)

Une planification peut être exécutée depuis la fenêtre **Commandes de l’intégrateur** (*Integrator Controls*). Après l’exécution d’une planification, les résultats (valeurs des variables surveillées à chaque pas) peuvent être copiés dans un nouveau tableur.

