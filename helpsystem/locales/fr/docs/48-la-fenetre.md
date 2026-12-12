# La fenêtre

Les entrées sont à gauche et les résultats à droite. **Nouvelle étude** (*New study*), **Charger une étude** (*Load study*) et **Enregistrer l’étude** (*Save study*) sont en haut. Une étude contient tout ce que la fenêtre affiche (composition, caractérisation, expériences avec leurs tableaux mesurés, poids et fluide ajusté) dans un fichier avec l’extension `.dwpvt`. Une étude portant le nom du schéma de procédé, enregistrée à côté de celui-ci, est chargée à l’ouverture de la fenêtre.

Les températures, les pressions et les masses volumiques sont affichées dans le système d’unités du schéma de procédé. Les autres grandeurs ont leur unité indiquée dans leur libellé.

#### Fluide et caractérisation

Équation d’état :  
Peng-Robinson, Peng-Robinson 1978 ou Soave-Redlich-Kwong, toujours avec translation de volume.

Température du réservoir :  
la température des expériences qui n’indiquent pas la leur.

Fraction lourde :  
le nom, la quantité, la masse molaire et la densité relative de la dernière fraction du rapport. La quantité est exprimée dans la base de la composition.

Forme de la distribution et plus petite masse molaire :  
les deux paramètres de la distribution gamma de masse molaire qui divise la fraction lourde. Une forme de 1 correspond à la distribution exponentielle, le choix habituel lorsque le rapport n’a pas d’analyse étendue. La plus petite masse molaire par défaut est 90 g/mol pour un C7+.

Dernier nombre d’atomes de carbone de la division :  
les fractions vont du premier nombre d’atomes de carbone de la fraction lourde jusqu’à celui-ci, et la dernière fraction contient ce qui reste.

Pseudo-constituants de la fraction lourde :  
le nombre de groupes dans lesquels les fractions sont regroupées. Zéro conserve chaque fraction. Cinq est un choix courant pour les études de procédé et de réservoir.

Propriétés critiques des fractions :  
Kesler-Lee, Twu ou Riazi-Daubert.

Constante d’interaction du méthane :  
la constante de la règle qui donne le paramètre d’interaction du méthane avec chaque fraction lourde. La valeur recommandée est 0.18, et zéro laisse ces couples sans paramètres d’interaction.

Modèle de viscosité :  
Lohrenz-Bray-Clark, la corrélation des simulateurs de réservoir compositionnels, ou le modèle des états correspondants de Pedersen.

#### Composition

Une ligne par composant, avec sa quantité dans une base quelconque (pourcentage molaire ou fraction molaire). Les noms des composants usuels d’un rapport PVT sont reconnus : N2, CO2, H2S, C1, C2, C3, i-C4, n-C4, i-C5, n-C5 et C6. Une ligne avec masse molaire et densité relative est une fraction pétrolière que le rapport donne séparément (un C7, C8 ou C9 d’une analyse étendue, par exemple). Les lignes peuvent être collées depuis un tableur.

#### Expériences et données mesurées

La liste à gauche du groupe sélectionne une expérience, **Supprimer** (*Remove*) la supprime, et **Ajouter** (*Add*) en crée une du type choisi dans la deuxième liste. Chaque expérience a un nom, une température (vide pour la température du réservoir), ses valeurs mesurées isolées et un tableau avec une ligne par pression. Les cellules vides sont des valeurs qui n’ont pas été mesurées. Les lignes peuvent être collées depuis un tableur, avec Ctrl+V dans l’interface Classique et avec le bouton **Coller** (*Paste*) dans l’interface Multiplateforme.

Dans les expériences qui commencent au point de saturation, la première ligne du tableau est ce point : sa pression est la pression de saturation mesurée.

Pression de saturation :  
le point de bulle ou le point de rosée à la température de l’expérience, et la masse volumique du fluide en ce point.

Expansion à composition constante :  
le fluide est détendu dans une cellule fermée. Colonnes : volume relatif (volume total rapporté au volume à la saturation), la fonction Y d’une huile sous son point de bulle, la masse volumique, le facteur Z et la compressibilité de la phase unique au-dessus de la saturation, et le volume de liquide en fraction du volume à la saturation pour un gaz à condensat.

Libération différentielle :  
l’huile est appauvrie par étapes à la température du réservoir et le gaz de chaque étape est retiré. Colonnes : le volume d’huile et le gaz cumulé retiré, tous deux rapportés au volume d’huile au point de bulle, la masse volumique de l’huile, le facteur Z, le facteur volumétrique et la densité relative du gaz, les Rs, Bo et Bt habituels, qui sont rapportés à l’huile résiduelle aux conditions standard, et les viscosités de l’huile et du gaz. Les pressions supérieures au point de bulle donnent des lignes d’huile sous-saturée, ce qui est la façon dont la viscosité de l’huile d’un rapport est généralement tabulée. Les lignes sont en ordre décroissant de pression.

Déplétion à volume constant :  
la cellule est appauvrie par étapes et du gaz est retiré jusqu’à ce que le volume revienne au volume à la pression de saturation. Colonnes : le volume de liquide en fraction de la cellule, les moles cumulées produites en fraction des moles initiales, le facteur Z du gaz, le facteur Z diphasique et la composition du gaz produit.

Test de séparateur :  
un ou plusieurs étages en série se terminant au bac de stockage. Le tableau a une ligne par étage, avec sa pression et sa température. Valeurs : le rapport gaz-huile de chaque étage et le rapport total, le facteur volumétrique de formation au point de bulle, la masse volumique de l’huile de bac de stockage et la densité relative du gaz.

Test de gonflement :  
un gaz d’injection, écrit sous la forme `component=amount, ...`, est ajouté à l’huile par étapes. Colonnes : la fraction molaire de gaz dans le mélange, la pression de saturation, le facteur de gonflement (volume saturé rapporté au volume saturé de l’huile d’origine) et la masse volumique à la saturation.

Pression minimale de miscibilité :  
la pression la plus basse à laquelle le gaz d’injection, écrit comme dans le test de gonflement, devient miscible à l’huile après des contacts répétés. L’expérience prend la première pression de la recherche, qui doit être inférieure à la réponse, et une valeur mesurée lorsqu’il y en a une (issue d’un test en slim tube). Le résultat est dans l’onglet Récapitulatif, avec le type de déplacement, et l’onglet Expériences affiche la plus courte ligne de conjugaison en fonction de la pression. La recherche prend de quelques secondes à environ une demi-minute, et un ajustement ne la répète pas.

L’expansion à composition constante a aussi une colonne de viscosité pour la phase unique, et la déplétion à volume constant en a une pour le gaz.

#### Ajustement aux données mesurées

La première liste contient les variables qu’un ajustement peut déplacer, avec une case à cocher et les limites de chacune. La deuxième liste contient le poids de chaque grandeur mesurée. **Étapes suggérées** exécute l’ajustement dans un ordre par étapes, et **Points de départ** le répète à partir de plusieurs valeurs de départ et conserve le meilleur résultat.

#### Actions et résultats

**Exécuter** (*Run*) caractérise le fluide et simule chaque expérience. **Ajuster** (*Fit*) exécute la régression et conserve le fluide ajusté dans l’étude ; **Abandonner l’ajustement** (*Discard fit*) revient à la caractérisation. **Envoyer au schéma de procédé** et **Exporter** (*Export*) sont décrits plus bas.

Récapitulatif :  
une ligne par grandeur mesurée de chaque expérience, avec le nombre de points, l’écart absolu moyen et le plus grand écart, et les remarques de l’ajustement.

Fluide :  
les composants du modèle avec leurs fractions molaires, masses molaires, propriétés critiques, facteurs acentriques et translations de volume.

Expériences :  
le tableau simulé de l’expérience sélectionnée à côté des valeurs mesurées, et un graphique de la grandeur sélectionnée en fonction de la pression.

Journal :  
les messages de la session.

