# Solubilités mesurées

Les solubilités mesurées sont saisies à raison d’une par ligne, sous la forme du solvant, de la température dans l’unité du schéma de procédé et de la fraction molaire du soluté dans la solution saturée, séparés par des points-virgules :

    Ethanol; 25; 0.024
    Ethanol; 40; 0.050
    Toluene; 25; 0.29

Le séparateur décimal est celui du système d’exploitation. Le solvant doit être un composé de la simulation, avec son nom tel que le schéma de procédé l’affiche. Les points apparaissent sous forme de marqueurs sur le graphique des courbes de solubilité, dans la couleur de la courbe de leur solvant, et dans l’onglet Mesuré.

Le coefficient d’activité d’un point mesuré est celui que les données de fusion impliquent pour ce point, soit le membre de droite de l’équation [1 (Comment la solubilité est calculée)](61-comment-la-solubilite-est-calculee.md#eq:solscreen_sle) divisé par la fraction molaire mesurée. Le comparer à celui du modèle montre si un écart provient des paramètres d’interaction. Lorsque les deux concordent et que les solubilités diffèrent encore d’autres sources, ce sont les données de fusion qu’il faut examiner.

