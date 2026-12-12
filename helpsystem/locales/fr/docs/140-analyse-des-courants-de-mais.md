# Analyse des courants de maïs

L’utilitaire se trouve dans le menu Utilitaires. Il travaille sur la composition globale d’un courant, de sorte qu’il n’a pas besoin que le courant soit calculé, et il rapporte :

- **Composition, % du courant :** humidité, éthanol, autres composés volatils, solides totaux (ce qui reste lorsque l’échantillon est séché), solides en suspension, solides dissous, huile, amidon et protéine brute.

- **Base sèche, % des solides totaux :** amidon, protéine brute, huile, fibre, cendres et cellules de levure. La protéine brute est l’azote des composés non volatils multiplié par 6.25, comme dans une analyse Kjeldahl, de sorte qu’elle compte la protéine du maïs et la levure.

- **Le liquide à 20 °C, comme échantillon HPLC centrifugé :** masse volumique, éthanol en g/L et en % en volume, DP1 (glucose), DP2 (maltose), DP3, DP4+ (les dextrines), glycérol et acides lactique, acétique et succinique, en g/L. Un courant avec moins de la moitié d’eau et d’éthanol, tel que le maïs ou les DDG, ne reçoit pas ces valeurs.

- **Glucides :** le DE des glucides dissous par la formule de Murthy ($100 \times 180.16/M$ pour chaque chaîne, pondéré en masse), son profil DP1 à DP4+, l’amidon et les sucres en glucose, et l’éthanol théorique à 0.511 kg par kg de glucose.

L’utilitaire écrit aussi un courant à partir des grandeurs du laboratoire de l’usine : l’ humidité ou les solides totaux, l’éthanol et l’acide acétique, ainsi que l’amidon, la protéine, l’huile, la fibre, les cendres, la levure, les sucres et les sous-produits en % des solides totaux. La fibre est écrite comme 42 % de cellulose et 58 % de xylane, et l’huile comme 51 % de trilinoléine et 49 % de trioléine. Dix valeurs prédéfinies proviennent d’un même bilan matière du maïs de conception, de sorte qu’elles sont cohérentes entre elles : maïs (14 % d’humidité ; 72 % d’amidon, 9.5 % de protéine, 4.0 % d’huile, 11.0 % de fibre, 1.5 % de cendres et 2.0 % de sucres en base sèche \[5, 6\]), moût, liquéfiat, bière, vinasse entière et claire, gâteau humide, sirop, un DDG riche en protéines \[8\] et un DDGS \[7\]. Remplacez-les par les données de l’usine.

Comme les autres outils d’analyse de courants, l’utilitaire copie le tableau du courant sélectionné, l’exporte vers un fichier CSV ou texte, et exporte un tableau avec une colonne pour chaque courant de matière.







| Vérification | Utilitaire | Référence |
|:---|:---|:---|
| Éthanol théorique du maïs de conception | L/t | L/t dans les usines brésiliennes (94.1 %) |
| Valeur prédéfinie de la bière, éthanol dans le liquide | % v/v | % à 32 % de solides \[13\] |
| Valeur prédéfinie du DDG riche en protéines, protéine brute et huile telles que distribuées | et 11.09 % | Embrapa \[8\] |
| Masse volumique du liquide de la vinasse claire à 20 °C | kg/m$^3$ | à 1030 kg/m$^3$ avec les solides \[21\] |



