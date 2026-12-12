# Limites

- Le modèle de réservoir est de type black-oil. La composition du courant de puits en surface découle des débits d’huile, de gaz et d’eau et des deux compositions fixes.

- Le couplage est explicite, avec un retard d’un pas de rapport.

- Les producteurs en contrôle THP avec une table de lift sont couplés. L’optimisation du gas lift du simulateur de réservoir ne peut pas être pilotée depuis le schéma de procédé ; le retour du gaz de lift utilise des parts fixes.

- Une exécution résout le schéma de procédé une fois par pas de rapport, de sorte que la durée d’une exécution est déterminée par la taille du réseau : quelques secondes par pas pour quelques puits, des minutes pour des dizaines de puits.

