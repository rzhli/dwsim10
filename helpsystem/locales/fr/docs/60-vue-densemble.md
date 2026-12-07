# Vue d’ensemble

L’outil Solubilité et criblage de solvants (*Solubility and Solvent Screening*) calcule la quantité d’un composé solide qui se dissout dans les autres composés d’un schéma de procédé, avec le paquet de propriétés de la simulation. Il répond aux questions qui se posent lorsqu’une cristallisation est conçue : quel solvant dissout le mieux le produit à chaud et le moins bien à froid, comment la solubilité varie avec la température, et combien de produit un antisolvant fait sortir de la solution.

L’outil n’a pas besoin de courants ni d’opérations unitaires. Il travaille sur les composés et sur un paquet de propriétés du schéma de procédé ouvert, et il ne modifie pas la simulation.

L’outil fait partie de l’édition Patreon, pour les membres Premium+. Il s’agit de l’élément **Solubilité et criblage de solvants** du menu **Utilitaires** (*Utilities*) du schéma de procédé, dans les interfaces Classique et Multiplateforme.

#### Ce dont vous avez besoin

Un soluté avec des données de fusion :  
le composé doit avoir un point de fusion et une enthalpie de fusion. La liste des solutés n’affiche que les composés qui ont les deux, avec le point de fusion le plus élevé en premier.

Les solvants en tant que composés de la simulation :  
l’outil fait le criblage des composés qui sont déjà dans le schéma de procédé. Ajoutez les solvants candidats à la simulation avant de l’ouvrir.

Un paquet de propriétés qui décrit le liquide :  
un modèle de coefficient d’activité (NRTL, UNIQUAC, UNIFAC et similaires) ou une équation d’état. Avec NRTL et UNIQUAC, le résultat dépend des paramètres d’interaction de chaque couple soluté-solvant.

