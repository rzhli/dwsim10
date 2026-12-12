# Fermenteur SSF

Le bloc fait fermenter un liquéfiat par saccharification et fermentation simultanées, comme un seul lot pour la durée de fermentation ou comme une cascade de cuves agitées. Le liquéfiat et, lorsque c’est un courant du schéma de procédé, la levure et les nutriments entrent ; la bière et l’évent de $\ce{CO2}$ sortent, et la puissance thermique (négative pour le refroidissement) boucle le bilan énergétique.

**Cinétique** (*Kinetics*) **:** les concentrations sont en g/L de liquide à 20 °C, avec les glucides exprimés en glucose.

- L’hydrolyse par la glucoamylase est d’ordre un en chaque groupe de chaînes, avec inhibition compétitive par le glucose, $h = \mathrm{dose}/(1 + G/K_i)$. L’amidon et les dextrines vont vers le glucose, et une part $\phi$ des dextrines passe par le maltose.

- La levure produit de l’éthanol à $q_p = q_{p,\max}\,G/(K_s + G)\,f(E)$ par g de cellules. La fenêtre d’éthanol de Murthy \[11\] donne $f = 1$ en dessous de 95 g/L, diminuant linéairement jusqu’à 0 à 150 g/L, et le $\ce{CO2}$ est stœchiométrique.

- Le glycérol, les acides succinique et lactique sont des rendements fixes sur l’éthanol.

- Le lot démarre avec un ensemencement de 1 g/L de cellules. Lorsque l’alimentation en apporte moins, le bloc fait croître la différence sur le glucose du moût.

Les constantes de vitesse proviennent d’un ajustement sur les sucres de Kumar et Singh \[12\] sur 72 h à 30 % de solides et 32 °C :







| Constante | Valeur |
|:---|:--:|
| Hydrolyse des dextrines, du maltotriose et du maltose | 0.522, 0.345 et 0.235 1/h |
| Dextrines passant par le maltose, $\phi$ | 53.4 % |
| Inhibition par le glucose, $K_i$ | 197 g/L |
| Production d’éthanol, $q_{p,\max}$ (ensemencement 1 g/L) | 4.47 g/(g h) |
| Rendement en glycérol | 0.0992 g/g d’éthanol |



Les données ne fixent que $q_{p,\max}$ multiplié par la masse de levure, de sorte que la vitesse de croissance est nulle par défaut et que l’ensemencement est une hypothèse.

**Chaleur** (*Heat*) **:** les chaleurs de réaction à 25 °C proviennent des avancements de réaction sur les enthalpies ancrées : 4.31 kJ/mol par liaison hydrolysée, 67.9 kJ par mole de glucose fermenté en éthanol et $\ce{CO2}$ (737 kJ par kg d’éthanol), et 65.9, 101.3 et 163.7 kJ par mole de glucose vers le glycérol, l’acide lactique et l’acide succinique. L’eau boucle le bilan matière des rendements regroupés.

#### Données d’entrée {#données-dentrée-5-.unnumbered}

- **Fonctionnement** (*Operation*) **:** discontinu, avec la durée de fermentation (60 h par défaut) et le temps de rotation, ou cascade continue, avec le nombre de cuves et le temps de séjour.

- **Température de fermentation** (32 °C), **ensemencement de levure** et **taux de remplissage**.

- **Cinétique :** le facteur de dose de glucoamylase, relatif à la dose de Kumar et Singh, et chaque constante ajustée, la vitesse de croissance et la fenêtre d’éthanol.

- **Rendements** en glycérol, en acide succinique et en acide lactique.

#### Résultats {#résultats-24-.unnumbered}

Le bloc rapporte l’éthanol de la bière en g/L et en % v/v, le glucose, les dextrines et le glycérol restants, l’amidon restant, l’éthanol et le $\ce{CO2}$ produits, l’éthanol perdu avec l’évent, l’efficacité par rapport à la théorie, le pic de glucose et le temps jusqu’à 1 g/L de glucose, la chaleur de réaction et sa valeur par kg d’ éthanol, la puissance thermique et le volume du fermenteur. Les notes donnent les sucres et l’éthanol toutes les 12 h du lot.







| Vérification | Bloc | Référence |
|:---|:---|:---|
| Éthanol et glycérol à 72 h | et 13.8 g/L | tels que mesurés \[12\] |
| Glucose, écart moyen et maximal | et 7.6 g/L | Kumar et Singh \[12\] |
| Démarrage d’usine de Dai et Hahn, éthanol à 60 h | g/L | environ 135 g/L \[14\] |
| Liquéfiat à 32 % de solides, 72 h | % v/v, 93.9 % de la théorie | % v/v, 92 % \[13\] |
| Chaleur retirée par kg d’éthanol | kJ | kJ pour la fermentation seule |



