# Vérification

Les calculs ont été vérifiés par rapport à des données publiées et à un autre programme PVT, sur l’huile et le gaz à condensat des exemples de rapports PVT de la monographie de Whitson et Brulé :

- le flash de l’outil concorde avec une implémentation indépendante de l’équation de Peng-Robinson sur 60 mélanges d’une huile avec un solvant d’injection, y compris des points près du point critique ;

- la division de la fraction lourde et les propriétés de Kesler-Lee reproduisent les tableaux de la monographie ;

- avec les mêmes composants et paramètres, le point de bulle, la libération différentielle et les tests de séparateur concordent avec l’autre programme à 0.02 % près, et la déplétion à volume constant à 0.006 % près ;

- l’huile, avec la fraction lourde en cinq pseudo-constituants et trois variables ajustées, a son point de bulle inférieur de 0.8 %, la masse volumique de l’huile de la libération différentielle à 0.8 % près, le volume d’huile à 1.5 % près et le rapport gaz-huile total des tests de séparateur à 3 % près ;

- le gaz à condensat, avec quatre variables ajustées, a son point de rosée à 0.1 % près, le facteur Z du gaz à 0.9 % près et le dépôt de liquide à 7 % près de la plus grande valeur mesurée ;

- un schéma de procédé avec l’huile ajustée et les séparateurs propres de DWSIM donne les rapports gaz-huile que l’outil calcule pour le même test de séparateur ;

- la viscosité du méthane reproduit les tableaux de Hanley, Haynes et McCarty à 1 % près pour le gaz, le fluide dense et le liquide ;

- la viscosité mesurée de la même huile (18 points de 1 à 345 bar) est reproduite à 3.1 % près de la plus grande valeur par la corrélation de Lohrenz-Bray-Clark sans ajustement, à 2.4 % avec le volume critique ajusté et à 1.5 % avec en plus deux coefficients ; le modèle des états correspondants donne 1.6 % sans ajustement et 1.5 % avec son coefficient ajusté ;

- la pression minimale de miscibilité concorde à 2.6 % près avec sept valeurs publiées pour des systèmes ternaires à treize composants avec du dioxyde de carbone, du méthane et des gaz mixtes, et à 4.7 % près avec une huitième ; un neuvième cas, dont la source n’indique pas trois paramètres d’interaction, n’a pas été reproduit (13 % trop haut).

