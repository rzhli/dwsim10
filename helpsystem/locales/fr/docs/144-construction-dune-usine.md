# Construction d’une usine

Le cas *Corn-only dry-grind ethanol plant* de la Bibliothèque de cas (*Case Library*) broie 143 t/h de maïs (1.2 Mt par an), la taille d’une usine brésilienne à base de maïs seul qui brûle des copeaux d’eucalyptus :

- le maïs est mis en suspension avec de l’eau de cuisson et du backset à 32 % de solides, liquéfié jusqu’à un DE de 15 et fermenté en lots de 60 h ;

- la colonne à bière strippe la bière à la vapeur vive, et le rectificateur et le tamis moléculaire produisent l’éthanol anhydre ;

- des tamis à pales retirent la fibre de la vinasse entière, un décanteur sépare le reste en gâteau protéique et en vinasse claire \[9\], 30 % de la vinasse claire retourne comme backset, et le reste est évaporé en sirop, dont une centrifugeuse extrait l’huile de maïs ;

- un séchoir produit le DDG riche en protéines à partir du gâteau, et un autre sèche la fibre avec le sirop pour obtenir un produit fibreux.







| Grandeur | Cas | Référence |
|:---|:---|:---|
| Éthanol anhydre, L/t de maïs |  | à 445 (usines brésiliennes 420 à 440) |
| Éthanol de la bière, % v/v du liquide |  | \[13\] |
| Huile de maïs, kg/t de maïs |  | (formulaire RenovaCalc \[20\]) |
| DDG riche en protéines, kg/t et protéine brute telle que distribuée | , 42.9 % | \[20\], 42.9 % \[19\] |
| Produit fibreux, kg/t et protéine brute telle que distribuée | , 12.4 % | \[20\], 13.9 % \[19\] |
| Co-produits en base sèche, kg/t de maïs |  | \[20\] |
| Énergie thermique, MJ/L d’éthanol |  | pour une usine qui sèche tous ses DG \[18\] |
| Copeaux d’eucalyptus à 35 % d’humidité, kg/t de maïs |  | à 464 au Brésil |



Trois points demandent de l’attention lorsqu’une usine est construite :

- Les colonnes de DWSIM ne transportent pas de solides. Prélevez les solides non volatils autour de la colonne à bière avec un séparateur de composés, chauffez-les à la température du fond, et rejoignez-les au fond comme vinasse entière.

- Le rectificateur converge mieux avec ses alimentations liquides, de sorte qu’il faut condenser les flegmes et le courant de régénération du tamis moléculaire. L’énergie d’une usine doit alors exclure la vaporisation que le modèle répète : dans une usine, la vapeur du rectificateur va directement aux tamis.

- Si la régénération du tamis est bouclée par un recyclage alors que le rectificateur a une spécification de débit de fond, l’eau que la régénération ramène va au distillat, et la boucle dérive vers de l’éthanol hydraté humide. Le cas maintient la régénération comme une alimentation à sa valeur convergée.

