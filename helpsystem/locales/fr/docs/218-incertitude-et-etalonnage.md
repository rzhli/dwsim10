# Incertitude et étalonnage

*Utilitaires \> Outils eaux usées \> Incertitude et étalonnage* (*Utilities \> Wastewater Tools \> Uncertainty and Calibration*) fonctionne sur n’importe quel schéma de procédé, parce qu’il lit et écrit les propriétés des objets par leur nom :

- l’**analyse d’incertitude** tire les entrées choisies selon des distributions uniformes, triangulaires, normales ou log-normales par échantillonnage par hypercube latin, résout le schéma de procédé pour chaque échantillon, et donne les statistiques des sorties, un histogramme, et les coefficients de régression standardisés avec le $R^{2}$ du modèle linéaire (Sin et al. 2011) ;

- l’**estimation de paramètres** ajuste des propriétés modifiables à des cas en régime permanent ou à une série temporelle d’une exécution dynamique par moindres carrés pondérés (Levenberg-Marquardt), et donne les erreurs standard, les intervalles à 95 %, la corrélation et l’indice de colinéarité de Brun et al. (2001).

La configuration et les données sont enregistrées dans un fichier `.dwcal`, qui s’ouvre de lui-même lorsqu’il se trouve à côté du schéma de procédé avec le même nom. Lorsque deux paramètres sont fortement corrélés (comme le sont les vitesses de croissance et de décès autotrophes à partir de données d’effluent), leurs intervalles à un seul paramètre sous-estiment l’incertitude, et l’indice de colinéarité le signale.

