# Limitations

- Un schéma de procédé qui converge dans la source peut demander du travail pour converger dans DWSIM. Les deux programmes diffèrent par leurs algorithmes de colonnes, par la façon dont ils font converger les recyclages et par les paramètres de leurs paquets de propriétés. Lisez d’abord les erreurs de la page Construction et les remarques de la page Unités.

- Les résultats diffèrent là où les modèles de propriétés diffèrent. La comparaison de la page Construction indique l’ampleur de l’écart.

- Un fichier de mots-clés PRO/II contient les données d’entrée du cas et aucun résultat, de sorte qu’il n’y a rien avec quoi comparer la solution, et qu’une unité laissée comme espace réservé n’a aucune valeur à transmettre en aval.

- Les composés hypothétiques et pétroliers sont créés à partir des propriétés du fichier lorsque la masse molaire, le point d’ébullition et la masse volumique y figurent tous. Sinon, ils doivent être créés à la main.

- La cinétique est convertie pour les réactions en loi de puissance. Les autres expressions de vitesse sont conservées sous forme de texte dans la conversion pour que vous les saisissiez dans DWSIM.

- Les colonnes avec soutirages latéraux, reflux circulants ou strippers latéraux sont laissées comme espaces réservés.

- Les données dynamiques, le chiffrage, le dimensionnement des équipements et les études de la source (sensibilité, optimisation, études de cas) sont exclus.

- Les positions des unités sur le dessin sont conservées lorsque le fichier les contient. Lorsqu’il ne les contient pas, l’option de réparation de la page Construction dispose le schéma de procédé.

