# Formes solides

Un composé qui cristallise sous plus d’une forme (polymorphes) peut porter la liste de ses formes. La liste est saisie dans l’éditeur de composés, dans le groupe solide, dans le champ **Formes solides (polymorphes)** (*Solid forms (polymorphs)*). Chaque forme est écrite sous la forme de son nom, son point de fusion en K, son enthalpie de fusion en kJ/mol et, facultativement, la variation de capacité calorifique à la fusion en J/(mol.K) et la masse volumique en kg/m<sup>3</sup>, séparés par des points-virgules, avec une barre verticale entre les formes :

    Form I; 441.75; 28.1 | Form II; 429.55; 27.6

La liste en elle-même ne modifie aucun calcul. Le champ **Forme solide utilisée**, juste en dessous, prend le nom de l’une des formes et copie ses données dans le point de fusion, l’enthalpie de fusion et la variation de capacité calorifique du composé, que tous les calculs solide-liquide de la simulation utilisent ensuite : les flashs avec solides, le Cristalliseur et cet outil.

Chaque forme a son propre membre de droite dans l’équation [1 (Comment la solubilité est calculée)](61-comment-la-solubilite-est-calculee.md#eq:solscreen_sle). À une température donnée, la forme qui a la plus petite valeur est la forme stable, et c’est aussi celle qui est la moins soluble ; une forme métastable se dissout davantage. Deux formes sont monotropes lorsque la même est stable jusqu’à son point de fusion, et énantiotropes lorsque la forme stable change à une température de transition inférieure aux deux points de fusion.

Avec un nom dans **Forme solide du soluté** (*Solid form of the solute*), l’étude est calculée pour cette forme, quelle que soit la forme utilisée par le composé. Lorsque le soluté a des formes, l’onglet Messages affiche la forme stable à la température froide, de combien de fois les autres formes y sont plus solubles, et pour chaque couple s’il est monotrope ou énantiotrope, avec la température de transition. Le Cristalliseur présente le même choix dans son champ **Forme cristalline**.

La comparaison entre formes repose sur leurs seules données de fusion. De petites erreurs sur les enthalpies de fusion déplacent une température de transition de plusieurs dizaines de kelvins, de sorte qu’une transition calculée ici est une indication à confirmer par l’expérience. La forme utilisée ne change pas toute seule lorsque la température franchit une transition.

