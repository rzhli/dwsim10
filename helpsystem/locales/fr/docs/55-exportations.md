# Exportations

Modèle compositionnel :  
un fichier include avec les mots-clés du modèle d’équation d’état au format des simulateurs de type Eclipse : noms des composants, propriétés critiques, facteurs acentriques, masses molaires, translations de volume, paramètres d’interaction et composition. Avec le modèle de Lohrenz-Bray-Clark, les volumes critiques et les coefficients modifiés par un ajustement aux viscosités sont inclus (`VCRITVIS`, `LBCCOEF`).

Tables black-oil :  
un fichier include avec `PVTO`, `PVTG`, `PVTW` et `DENSITY`, obtenu à partir d’une déplétion du fluide avec la séparation en surface de l’étude. Les viscosités proviennent du modèle de viscosité du fluide, et les propriétés de l’eau des tables de vapeur d’eau.

Rapport :  
une page web avec le fluide, les variables ajustées, ainsi que les graphiques et les tableaux de chaque expérience comparés aux données mesurées.

Écarts :  
la comparaison de chaque valeur mesurée, au format CSV.

