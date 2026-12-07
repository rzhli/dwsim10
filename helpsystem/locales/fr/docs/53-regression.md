# Régression

#### Fonction objectif

L’ajustement minimise la somme des carrés des écarts pondérés,


\[
F=\sum_{k}\left[w_{k}\,\frac{y_{k}^{\mathrm{calc}}-y_{k}^{\mathrm{meas}}}{y_{\max}}\right]^{2},
\]


où $y_{\max}$ est la plus grande valeur mesurée de la colonne du point. La division par la plus grande valeur de la colonne évite que les points proches de zéro (le premier liquide sous un point de rosée, le dernier gaz en solution) dominent. Une valeur mesurée que la simulation ne peut pas produire compte comme un écart de 100 %. Un poids de zéro affiche la grandeur dans les résultats sans l’ajuster.

Une nouvelle expérience commence avec un poids de 5 sur la pression de saturation et de 3 sur les masses volumiques. Le rapport gaz-huile en solution, Bo et Bt d’une libération différentielle dépendent de l’huile résiduelle du dernier étage, que le laboratoire mesure avec la plus faible précision ; lorsque le rapport le permet, ajustez le volume d’huile et le gaz retiré, rapportés au point de bulle, et mettez ces trois poids à zéro.

#### Variables

Paramètres d’interaction du méthane (multiplicateur) :  
c’est ce qui déplace le plus la pression de saturation.

Translation de volume des fractions lourdes (multiplicateur) :  
déplace les masses volumiques du liquide sans modifier l’équilibre de phases.

Tc, pc et facteur acentrique des fractions lourdes (multiplicateurs) :  
modifient l’équilibre et les volumes ensemble.

Forme de la distribution de la fraction lourde :  
redistribue la fraction lourde entre fractions légères et lourdes. C’est souvent ce dont un gaz à condensat a besoin pour reproduire son dépôt de liquide.

Masse molaire de la fraction lourde (multiplicateur) :  
la masse molaire mesurée d’un C7+ peut être erronée de plusieurs pour cent, et les limites de cette variable devraient le refléter.

Viscosité (LBC) : volume critique des fractions lourdes (multiplicateur) :  
la variable habituelle pour reproduire les viscosités mesurées avec la corrélation de Lohrenz-Bray-Clark. Elle modifie la viscosité seule.

Viscosité (LBC) : coefficients 2 à 5 (multiplicateurs) :  
les coefficients du polynôme de la corrélation. Ils sont fortement corrélés entre eux et avec le volume critique : en utiliser un ou deux.

Viscosité (états correspondants) : coefficient et exposant de la masse molaire (multiplicateurs) :  
les deux paramètres de la masse molaire du mélange du modèle de Pedersen.

Les viscosités mesurées n’entrent dans la fonction objectif que lorsqu’une variable du modèle de viscosité est ajustée, afin qu’elles n’influencent pas le comportement de phases. Lorsque seules des variables de viscosité sont ajustées, rien d’autre n’entre dans la fonction objectif.

La minimisation utilise une méthode de Levenberg-Marquardt sur les variables mises à l’échelle par leurs limites. Les étapes suggérées ajustent la pression de saturation avec le multiplicateur d’interaction du méthane, puis les masses volumiques avec la translation de volume, puis toutes les grandeurs avec ces deux variables et Tc, et enfin les viscosités avec le volume critique des fractions lourdes (Lohrenz-Bray-Clark) ou le coefficient de masse molaire (états correspondants).

#### Ce que l’ajustement rapporte

Après un ajustement, l’onglet Récapitulatif liste la sensibilité des données à chaque variable et les alertes :

- une variable qui s’est terminée à l’une de ses limites ;

- une variable à laquelle les données ne répondent pas ;

- deux variables avec une corrélation supérieure à 0.95 en valeur absolue : les données fixent une combinaison des deux, et l’une d’elles doit rester hors de l’ajustement.

Ajustez aussi peu de variables que les données l’exigent. Lorsque la translation de volume et la pression critique sont toutes deux libres, par exemple, les données de masse volumique permettent rarement de séparer les deux.

