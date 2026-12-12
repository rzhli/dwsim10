# Structure et configuration de la simulation dynamique

#### Configuration du modèle dynamique

Un modèle dynamique dans DWSIM peut être configuré à partir d’un schéma de procédé résolu en régime permanent. En outre, chaque courant de matière frontière doit avoir une spécification de pression ou de débit. En mode dynamique, une opération unitaire vanne connectée à ces courants détermine les relations pression-débit pour le reste du schéma de procédé, à mesure que les autres blocs d’opérations unitaires sont résolus à chaque pas de temps (Figure [1](#fig:dyn1)). L’Assistant de dynamique (*Dynamics Wizard*) (Section [Assistant de dynamique](#sec:dynamics-wizard)) vérifie ces exigences et prépare le schéma de procédé pour le mode dynamique.



<a id="fig:dyn1"></a>
![<span id="fig:dyn1" data-label="fig:dyn1"></span>Exemple de schéma de procédé valide pour le mode dynamique. Les deux courants frontières sont connectés à des vannes. Le courant d’entrée a une spécification de débit tandis que le courant de sortie a une spécification de pression.](images/screens60/dyn1.png)

*Figure 1: <span id="fig:dyn1" data-label="fig:dyn1"></span>Exemple de schéma de procédé valide pour le mode dynamique. Les deux courants frontières sont connectés à des vannes. Le courant d’entrée a une spécification de débit tandis que le courant de sortie a une spécification de pression.*



#### Assistant de dynamique {#sec:dynamics-wizard}

L’**Assistant de dynamique** (*Dynamics Wizard*) prépare une simulation convergée en régime permanent pour le mode dynamique. Il lit la simulation, trouve ce dont le modèle dynamique a besoin, propose une modification pour chaque constat et applique les modifications que vous laissez cochées. Il s’ouvre avec Dynamique \> Assistant de dynamique (*Dynamics \> Dynamics Wizard*) et avec la carte Nouvelle simulation dynamique (*New Dynamic Simulation*) de l’écran d’accueil, et les interfaces classique et multiplateforme affichent le même assistant. Résolvez la simulation en régime permanent avant de l’ouvrir, parce que l’assistant tire les tailles et les coefficients de débit suggérés du point de fonctionnement convergé.

Les étapes sont les suivantes. Si une étape n’a pas de constat, l’assistant la masque.

- **Vérification (*Check*):** l’assistant résume les constats et affiche les valeurs à partir desquelles il calcule ses suggestions: le temps de séjour cible d’un ballon, l’ouverture de conception d’une vanne, le pas d’intégration et la durée de la simulation (Figure [2](#fig:dynwiz-check)). Si vous modifiez une valeur, les étapes suivantes suggèrent de nouveaux nombres, et **Analyser à nouveau** (*Scan Again*) relit la simulation.

- **Séparateurs (*Separators*):** chaque ballon et chaque réservoir reçoit une taille, un niveau normal et les boucles qui maintiennent sa pression et son niveau (Figure [3](#fig:dynwiz-separators)). L’assistant dimensionne l’espace gazeux d’un ballon selon la limite de Souders-Brown et l’espace liquide selon le temps de séjour cible au niveau normal. Si vous modifiez l’orientation, le diamètre, la longueur ou le niveau, le tableau recalcule le temps de séjour et la charge gazeuse. La boucle de pression agit sur la vanne de la sortie gaz, et la boucle de niveau agit sur la vanne de la sortie liquide. Si un ballon a une troisième sortie, pour le liquide lourd, il reçoit aussi une boucle qui maintient le niveau de l’interface.

- **Vannes (*Valves*):** en mode dynamique, une vanne calcule son débit à partir des pressions de ses deux côtés, si bien que chaque vanne a besoin d’une perte de charge, d’un coefficient de débit et d’une caractéristique (Figure [4](#fig:dynwiz-valves)). Lorsque la perte de charge en régime permanent est trop faible pour donner à la vanne une autorité sur le débit, l’assistant propose une perte de charge de conception. Pour un liquide, la perte de charge de conception est la plus grande valeur entre 0.7 bar et 25 % de la pression relative d’entrée, et pour un gaz, c’est la plus grande valeur entre 0.5 bar et 10 % de la pression d’entrée, tandis que la pression de sortie reste égale ou supérieure à la moitié de la pression d’entrée. L’assistant dimensionne ensuite le coefficient de débit (Kv) afin que la vanne laisse passer le débit du régime permanent à l’ouverture de conception, passe la vanne en mode Kv et active sa caractéristique: linéaire sur une sortie liquide qu’une boucle de niveau commande, et égal pourcentage sur les autres vannes. Lorsqu’une sortie d’un séparateur ou d’un réservoir va directement à un produit, l’assistant y insère une vanne. Si vous modifiez une pression, l’ouverture ou le Kv, le tableau recalcule le reste.

- **Courants (*Streams*):** en mode dynamique, chaque courant maintient soit sa pression, soit son débit, et le réseau calcule l’autre grandeur. Une alimentation maintient son débit, et l’unité dans laquelle elle entre calcule sa pression. Un produit maintient sa pression, et l’unité dont il sort calcule son débit. Le tableau liste les alimentations, les produits et les courants intermédiaires qui maintiennent leur débit, avec la spécification que chacun doit maintenir.

- **Holdup, Hydraulique, Régulation et Intégrateur (*Holdup, Hydraulics, Control and Integrator*):** ces étapes listent les autres constats, un par ligne, avec le paramètre et la valeur que l’assistant propose. L’étape Holdup compare les volumes des réacteurs, des réchauffeurs, des refroidisseurs, des échangeurs, des machines et des ballons de colonne aux débits qui les traversent. L’étape Hydraulique attribue une conductance d’écoulement aux réchauffeurs, aux échangeurs, aux pompes et aux compresseurs. L’étape Régulation liste les problèmes des boucles de régulation que la simulation contient déjà, et l’étape Intégrateur définit le pas d’intégration, la durée et les variables que la simulation enregistre.

- **Récapitulatif (*Summary*):** l’assistant liste les modifications qu’il va appliquer. Si l’option **Lancer un court essai après avoir appliqué les modifications** (*Run a short test after applying the changes*) est cochée, l’assistant exécute quelques pas d’intégration après les avoir appliquées.



<a id="fig:dynwiz-check"></a>
![<span id="fig:dynwiz-check" data-label="fig:dynwiz-check"></span>L’étape Vérification (<em>Check</em>) de l’Assistant de dynamique (<em>Dynamics Wizard</em>).](images/screens111/dynwiz_check.png)

*Figure 2: <span id="fig:dynwiz-check" data-label="fig:dynwiz-check"></span>L’étape Vérification (<em>Check</em>) de l’Assistant de dynamique (<em>Dynamics Wizard</em>).*





<a id="fig:dynwiz-separators"></a>
![<span id="fig:dynwiz-separators" data-label="fig:dynwiz-separators"></span>L’étape Séparateurs (<em>Separators</em>) de l’Assistant de dynamique (<em>Dynamics Wizard</em>).](images/screens111/dynwiz_separators.png)

*Figure 3: <span id="fig:dynwiz-separators" data-label="fig:dynwiz-separators"></span>L’étape Séparateurs (<em>Separators</em>) de l’Assistant de dynamique (<em>Dynamics Wizard</em>).*





<a id="fig:dynwiz-valves"></a>
![<span id="fig:dynwiz-valves" data-label="fig:dynwiz-valves"></span>L’étape Vannes (<em>Valves</em>) de l’Assistant de dynamique (<em>Dynamics Wizard</em>).](images/screens111/dynwiz_valves.png)

*Figure 4: <span id="fig:dynwiz-valves" data-label="fig:dynwiz-valves"></span>L’étape Vannes (<em>Valves</em>) de l’Assistant de dynamique (<em>Dynamics Wizard</em>).*



Lorsque vous cliquez sur **Terminer** (*Finish*), l’assistant applique les modifications cochées dans l’ordre des étapes, résout à nouveau la simulation en régime permanent afin que la simulation dynamique parte du nouveau point de fonctionnement, puis lance l’essai. L’étape **Résultat** (*Result*) liste ensuite les modifications qui ont été appliquées, le résultat de la solution en régime permanent et le résultat de l’essai (Figure [5](#fig:dynwiz-result)). Si une modification échoue ou si l’essai s’arrête sur une erreur, l’étape l’indique.

Les vannes que l’assistant dimensionne ont l’option **Mode dynamique : résoudre les débits spécifiés avec l’équation complète de la vanne** (*Dynamic mode: solve flow specs with the full valve equation*) activée, afin que la simulation dynamique atteigne les mêmes pressions que le régime permanent (Section [Vanne](33-proprietes-dynamiques-des-operations-unitaires.md#sec:valve-dynamics)).



<a id="fig:dynwiz-result"></a>
![<span id="fig:dynwiz-result" data-label="fig:dynwiz-result"></span>L’étape Résultat (<em>Result</em>) de l’Assistant de dynamique (<em>Dynamics Wizard</em>).](images/screens111/dynwiz_result.png)

*Figure 5: <span id="fig:dynwiz-result" data-label="fig:dynwiz-result"></span>L’étape Résultat (<em>Result</em>) de l’Assistant de dynamique (<em>Dynamics Wizard</em>).*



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

