# Composés

L’usine prend le glucose et le maltose dans FoodProp, l’eau, l’éthanol, le $\ce{CO2}$, le glycérol et l’acide acétique dans ChemSep, l’acide L-lactique dans FoodProp, la fibre sous la forme des composés supplémentaires *Cellulose* et *Xylan*, la levure sous la forme de *Biomass_Yeast*, et l’huile de maïs sous la forme de trilinoléine et de trioléine. Les composés que les bases de données n’ont pas se trouvent dans le dossier des composés supplémentaires, avec l’étiquette *Corn* :







| Composé | Formule | Type | Enthalpie de formation |
|:---|:---|:---|:---|
| Corn Starch | $\ce{C6H10O5}$ (unité anhydroglucose) | solide | ancrée sur le glucose \[1\] |
| Corn Protein | pour 100 g, 16.0 % de N | solide | combustion du gluten \[2\] |
| Corn Ash | $\ce{K2O}$ | solide | NBS 1982 |
| Corn Dextrins (DP10) | $\ce{C60H102O51}$ | dissous | ancrée sur le glucose \[1\] |
| Maltotriose (DP3) | $\ce{C18H32O16}$ | dissous | ancrée sur le glucose \[1\] |
| Succinic acid | $\ce{C4H6O4}$ | dissous | NIST WebBook |



- **Enthalpies des glucides :** les enthalpies de formation de l’amidon, des dextrines et du maltotriose sont ancrées sur le glucose cristallin ($-$<!-- -->1271.1 kJ/mol) et sur les chaleurs calorimétriques d’hydrolyse de Goldberg et Tewari \[1\], $-$<!-- -->4.31 kJ/mol par liaison glucosidique. Si l’enthalpie de l’amidon provenait de sa chaleur de combustion, l’hydrolyse dégagerait $-$<!-- -->43.8 kJ/mol, dix fois la chaleur mesurée. L’amidon ancré brûle quand même avec 17.33 kJ/g, soit 1.4 % de moins que la valeur de Domalski \[2\].

- **Sucres des bases de données :** le glucose et le maltose des bases de données portent des enthalpies de formation qui ne sont pas celles des solides ($-$<!-- -->1035.0 kJ/mol pour le glucose), de sorte que les blocs du maïs calculent leurs chaleurs de réaction à partir des valeurs ancrées à 25 °C et des avancements de réaction.

- **Dextrines :** les dextrines regroupées sont une chaîne linéaire de 10 unités de glucose avec un DE de 10.99. Avec 1 % de glucose, 4 % de maltose et 6 % de maltotriose, elles donnent un liquéfiat de DE 15.

- **Maltotriose :** l’enregistrement FoodProp nommé Maltotriose est un maltotriose perméthylé ($\ce{C29H54O16}$), de sorte que le composé du maïs prend son propre nom, Maltotriose (DP3).

- **Solides** (*Solids*) **:** l’amidon, la protéine et les cendres prennent la capacité calorifique et la masse volumique des composants glucides, protéines et cendres de Choi et Okos \[3\]. L’amidon natif et l’amidon gélatinisé ne sont pas distingués, parce que les sources ouvertes ne donnent pas de chaleur de gélatinisation.

