# Composés

L’usine prend le saccharose, le glucose et le fructose dans FoodProp, et l’eau, l’éthanol, le méthanol, l’acétaldéhyde, l’acétate d’éthyle, l’hexanal, l’octanal et le décanal dans ChemSep. Les composés que les bases de données n’ont pas se trouvent dans le dossier des composés supplémentaires, avec l’étiquette *Orange* :







| Composé | Formule | Type | Pression de vapeur |
|:---|:---|:---|:---|
| d-Limonene | $\ce{C10H16}$ | liquide | Stejfa et al. et Clara et al. \[1, 2\] |
| alpha-Pinene | $\ce{C10H16}$ | liquide | Antoine du NIST WebBook |
| Myrcene | $\ce{C10H16}$ | liquide | Antoine du NIST WebBook |
| Valencene | $\ce{C15H24}$ | liquide | à vérifier (point d’ébullition de Joback) |
| Linalool (aroma) | $\ce{C10H18O}$ | liquide | Zaitsau et al. et Clara et al. \[2, 3\] |
| Ethyl butyrate | $\ce{C6H12O2}$ | liquide | Antoine du NIST WebBook |
| Citric acid (juice) | $\ce{C6H8O7}$ | dissous | non volatil |
| Orange Juice Non-Sugars | pour 100 g | dissous | non volatil |
| Orange Pulp Solids | $\ce{C6H10O5}$ | solide | non volatil |



- **Liquides d’huile et d’arôme :** chacun est un enregistrement ChemSep d’un composé similaire (p-cymène pour les terpènes, 1-décanol pour le linalol, acétate de n-butyle pour le butyrate d’éthyle) dont l’identité, la pression de vapeur, les constantes critiques, la chaleur de vaporisation, la masse volumique et l’enthalpie de formation sont remplacées. La pression de vapeur est l’équation 101 du DIPPR ajustée sur les données de chaque source, à 3 % près (écart quadratique). FoodProp contient déjà Limonene, Linalool et Beta-myrcene sans constantes de pression de vapeur, de sorte que ces composés prennent d’autres noms.

- **Acide citrique :** l’enthalpie de formation du solide ($-$<!-- -->1543.8 kJ/mol), sa capacité calorifique (226.51 J/(mol K) à 300 K) et sa masse volumique (1665 kg/m$^3$) proviennent du NIST WebBook et du CRC Handbook.

- **Non-sucres du jus :** les solides solubles qui ne sont ni des sucres ni de l’acide citrique, les acides aminés et les minéraux, regroupés pour 100 g dans la proportion de la protéine et des cendres du jus d’orange brut (USDA).

- **Solides de pulpe :** les parois cellulaires de la pulpe, des déchets et de l’écorce, sous forme d’unités anhydroglucose avec les propriétés de fibre de Choi et Okos \[4\]. Ils sont toujours solides et ne comptent pas dans le Brix.

