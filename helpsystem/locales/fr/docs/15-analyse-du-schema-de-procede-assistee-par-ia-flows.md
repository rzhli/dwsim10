# Analyse du schéma de procédé assistée par IA (*Flowsheet Analysis*)

DWSIM intègre l’assistant AI directement dans le flux de travail de simulation à plusieurs moments clés. Pendant l’assistant Nouvelle simulation (*New Simulation Wizard*), l’assistant recommande automatiquement le paquet de propriétés thermodynamiques le plus adapté en fonction des constituants modélisés.




![Recommandations d’IA pour le paquet de propriétés.](images/screens100/a2.png)

*Recommandations d’IA pour le paquet de propriétés.*



Sur n’importe quel schéma de procédé ouvert, les boutons **Obtenir des analyses** (*Get Insights*) et **Dépanner** (*Troubleshoot*) de la barre d’outils soumettent l’état complet du schéma de procédé à l’assistant et affichent une analyse structurée dans une visionneuse Markdown, le premier se concentrant sur les possibilités d’optimisation, le second sur le diagnostic des problèmes de convergence ou de configuration.




![Analyses d’IA pour le schéma de procédé actuel.](images/screens100/a4.png)

*Analyses d’IA pour le schéma de procédé actuel.*



Les deux actions sont aussi disponibles par un clic droit sur le canevas du PFD pour des opérations unitaires individuelles. De plus, faire un clic droit sur un objet précis et choisir **Obtenir des analyses** produit une analyse ciblée sur cette opération unitaire ou ce courant. Toutes ces fonctions nécessitent que le serveur de l’assistant DWSIM (*DWSIM Assistant*) soit en cours d’exécution et qu’au moins un backend de LLM soit configuré.




![Analyses d’IA pour l’opération unitaire actuelle.](images/screens100/14.png)

*Analyses d’IA pour l’opération unitaire actuelle.*



