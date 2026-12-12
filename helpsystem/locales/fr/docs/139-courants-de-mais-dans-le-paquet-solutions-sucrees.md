# Courants de maïs dans le paquet Solutions sucrées

Le moût de maïs n’a pas besoin de paquet propre. Le paquet Solutions sucrées reconnaît les composés du maïs par leurs rôles :







| Rôle | Composés | Traitement |
|:---|:---|:---|
| Maltose, maltotriose, dextrines | Maltose, Maltotriose (DP3), Corn Dextrins (DP10) | solides dissous, terme de Margules avec l’eau |
| Solides insolubles | tout composé marqué comme solide (amidon, protéine, cendres, cellulose, xylane) et les cellules de levure | toujours solides, en dehors du modèle liquide |



Le glucose, l’eau et l’éthanol conservent leurs rôles, et le glycérol et les acides organiques restent dans la partie NRTL. Les oligosaccharides comptent comme solides dissous pour la masse volumique, la capacité calorifique, la viscosité, la conductivité thermique et la tension superficielle de la solution, comme le font les impuretés de la canne, et ils ne cristallisent jamais.

**Activité de l’eau :** écrits sous forme de glucanes dans les groupes de S-UNIFAC, les oligosaccharides sortaient trop idéaux, et une chaîne DP10 plaçait l’activité de l’eau au-dessus de 1. Chacun prend donc un terme de Margules avec l’eau, $g/RT = x_w x_s (A_{21} x_w + A_{12} x_s)$, avec une constante unique $A_{12} = A_{21} = -4.4679$ ajustée sur les 25 points du maltose de Jamehbozorg et Sadeghi \[4\] (298 à 308 K, jusqu’à 1.8 mol/kg). Le maltotriose et les dextrines prennent 1.5 et 5 fois la constante du maltose, parce que l’hydratation d’une chaîne croît avec sa longueur. Les sources ouvertes ne donnent pas d’activités de l’eau pour ces deux composés, de sorte qu’elles sont à vérifier.

**Levure :** les composés de biomasse de levure (numéros CAS qui commencent par *BIO-*) sont des solides insolubles, de sorte que la levure d’un vin ou d’une bière reste dans la phase solide. Les cas de canne des versions précédentes donnent le même éthanol avec ce changement.







| Vérification | Paquet | Référence |
|:---|:---|:---|
| Activité de l’eau du maltose, écart moyen et maximal | et 0.0013 | Jamehbozorg et Sadeghi \[4\] |
| Point d’ébullition d’une bière à 14 % d’éthanol et 4.3 % de solides dissous | K au-dessus de l’eau et de l’éthanol |  |
| Masse volumique de solutions de dextrine à 7 et 26 % à 25 °C | à 3 % près | vinasse claire et sirop \[21\] |



Lorsqu’un courant contient des composés du maïs, le paquet écrit les propriétés de courant *Corn: ...* après chaque calcul (solides totaux et en suspension, humidité, amidon, protéine brute et huile en base sèche, éthanol en g/L et en % en volume, glucose, glycérol et équivalent dextrose), de sorte que les ajustements, les spécifications et le tableur peuvent les lire. Un schéma de procédé de canne ne les reçoit pas.

