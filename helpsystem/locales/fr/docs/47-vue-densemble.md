# Vue d’ensemble

L’outil Analyse PVT (*PVT Analysis*) amène un fluide de réservoir de son rapport PVT de laboratoire à un modèle d’équation d’état que le schéma de procédé et un simulateur de réservoir peuvent utiliser. Il fait quatre choses :

1.  Il caractérise le fluide : la fraction lourde de la composition rapportée (C7+ ou une fraction ultérieure) est divisée en fractions à nombre d’atomes de carbone unique, chacune reçoit des propriétés critiques, et les fractions sont regroupées en quelques pseudo-constituants.

2.  Il simule les expériences du rapport PVT avec une équation d’état cubique : pression de saturation, expansion à composition constante, libération différentielle, déplétion à volume constant, test de séparateur et test de gonflement, avec les viscosités de l’huile et du gaz.

3.  Il ajuste des propriétés des fractions lourdes aux données mesurées par régression, et indique dans quelle mesure les données déterminent chaque variable ajustée.

4.  Il calcule la pression minimale de miscibilité du fluide avec un gaz d’injection.

5.  Il envoie le fluide au schéma de procédé (composés, paquet de propriétés et un courant) et l’écrit pour un simulateur de réservoir, sous forme de modèle compositionnel ou de tables black-oil.

L’outil fait partie de l’édition Patreon, pour les membres Premium et Premium+. Il s’agit de l’élément **Analyse PVT** (*PVT Analysis*) du menu **Outils** (*Tools*) du schéma de procédé, dans les interfaces Classique et Multiplateforme. La fenêtre s’ouvre pour tout le monde ; **Exécuter**, **Ajuster**, **Envoyer au schéma de procédé** et **Exporter** demandent l’abonnement.

L’outil dispose de ses propres calculs d’équilibre de phases. Ils ne dépendent pas de l’algorithme de flash sélectionné dans le schéma de procédé, et l’outil ne le modifie pas.

