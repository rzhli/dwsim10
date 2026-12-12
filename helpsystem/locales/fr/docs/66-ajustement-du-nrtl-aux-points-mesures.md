# Ajustement du NRTL aux points mesurés

Un modèle prédictif donne rarement la solubilité d’une nouvelle molécule avec la précision dont la conception d’une cristallisation a besoin. Lorsque quelques solubilités ont été mesurées, le modèle NRTL peut être ajusté sur celles-ci puis utilisé dans le schéma de procédé.

Lorsqu’un paquet de propriétés NRTL est sélectionné et que les solubilités mesurées sont saisies, **Ajuster le NRTL aux points mesurés** ajuste les deux énergies d’interaction du soluté avec chaque solvant qui a des points mesurés. L’onglet Messages affiche, pour chaque couple, les énergies ajustées, celles que le paquet avait, l’écart avant et après, et la solubilité du modèle à chaque température mesurée à côté de la valeur mesurée. Un solvant avec un seul point reçoit une valeur unique pour les deux énergies. Le facteur de non-aléatoirité conserve la valeur que le couple a déjà, ou 0.3.

L’ajustement est effectué sur une copie privée du paquet, de sorte que rien ne change dans le schéma de procédé à ce stade. **Enregistrer dans le paquet** écrit les couples ajustés dans le paquet de propriétés du schéma de procédé, en remplaçant les paramètres que ces couples avaient. Appuyez ensuite sur **Exécuter** pour voir les nouvelles courbes, et enregistrez le schéma de procédé pour conserver les paramètres.

Quelques règles empiriques :

- Deux énergies ajustées sur deux ou trois points reproduisent ces points et en disent peu sur ce qui se trouve entre eux et au-delà. Cinq points ou plus sur la plage de températures du procédé donnent une courbe fiable à l’intérieur de cette plage.

- L’ajustement suit les températures mesurées. Au-dessus de la plus élevée, la courbe ajustée peut monter plus vite que la courbe réelle ; vérifiez-la avant d’utiliser le modèle pour dimensionner une étape de dissolution.

- L’ajustement prend les données de fusion du soluté, ou de la forme solide sélectionnée, comme données. Une erreur sur l’enthalpie de fusion est absorbée par les énergies d’interaction à l’intérieur de la plage ajustée et apparaît à l’extérieur.

- Seul le couple du soluté avec chaque solvant est ajusté. Les couples entre solvants conservent les paramètres du paquet.

