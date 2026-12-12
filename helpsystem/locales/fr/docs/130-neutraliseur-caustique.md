# Neutraliseur caustique

L’huile et la lessive entrent dans le mélangeur de rétention, et un séparateur à disques évacue la pâte de neutralisation. Si l’eau de lavage est connectée, un second séparateur lave l’huile.

- **Réactions :** la lessive neutralise d’abord l’acide phosphorique puis les acides gras libres, jusqu’aux AGL résiduels indiqués (0.03 %).

- **Huile neutre dans la pâte de neutralisation :** le bloc la déduit de l’excès de lessive avec la table de Logan \[18\], ou l’utilisateur donne le facteur de raffinage. Une part de l’excès de lessive (67 % par défaut) saponifie l’huile neutre en savon et en glycérol, ce qui donne les facteurs de raffinage réels de la même table.

- **Séparateur et lavage :** après le séparateur, l’huile conserve 10 ppm de phosphore et 250 ppm de savon, et après le lavage 2 ppm et 40 ppm. L’huile neutre conserve 0.5 % d’humidité.

- **Énergie :** les enthalpies de courants de DWSIM omettent les enthalpies de formation, de sorte que le bloc ajoute les chaleurs de réaction : $-$<!-- -->55.84 kJ/mol par acide gras, $-$<!-- -->156.6 kJ/mol pour $\ce{H3PO4}$, et trois neutralisations par triglycéride saponifié.

Le bloc ne modifie pas le courant de lessive. Il rapporte l’excès de lessive et le débit de lessive qui donne l’excès cible, de sorte que l’utilisateur peut régler la lessive ou utiliser un ajustement. Il rapporte aussi la concentration de la lessive en % en masse, en degrés Baumé et en normalité, les facteurs de raffinage, la perte de raffinage, le rendement, le savon et le phosphore dans l’huile neutre, la pâte de neutralisation, la chaleur de réaction et les dimensions. Pour l’huile à 2.5 % d’AGL de Logan \[18\] à 5, 40 et 80 % d’excès, les facteurs de raffinage réels sont 1.85, 1.61 et 1.81, contre 1.86, 1.61 et 1.81.

