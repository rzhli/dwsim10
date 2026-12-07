# Séchoir rotatif DDG

Le bloc est un tambour rotatif à chauffage direct et à co-courant qui sèche le gâteau humide et le sirop pour en faire du DDG. L’alimentation et les gaz chauds d’un brûleur entrent ; le DDG et les gaz d’échappement sortent.

- **Produit :** le DDG conserve tous les solides et l’eau correspondant à l’humidité du produit, et il sort à la température du produit (95 °C par défaut ; 93 à 102 °C dans les usines \[15\]).

- **Échappement :** l’eau évaporée, les composés volatils de l’alimentation et les gaz chauds sortent à la température d’échappement. L’eau est comptée comme vapeur, parce qu’elle reste une vapeur à sa faible pression partielle même en dessous de 100 °C.

- **Perte de chaleur :** 5 % de la chaleur cédée par le gaz est perdue par l’enveloppe et les cyclones (une estimation).

- **Recyclage du produit :** le produit sec recyclé ne modifie pas le bilan. Il détermine l’humidité de l’alimentation mélangée dans le tambour et la charge du tambour.

- **Taille du tambour :** la vitesse en couche mince de Newton de Bhadra et al. \[16\], $k = 0.0351\exp(0.00898(T - 100))$ 1/min à la température moyenne du gaz, donne le temps pour atteindre l’humidité du produit, et la rétention rapportée à la masse volumique apparente et au taux de remplissage donne le volume du tambour (une estimation).

#### Données d’entrée {#données-dentrée-6-.unnumbered}

- **Humidité du produit** (10 % par défaut), **température du produit** et **recyclage du produit**.

- **Spécification :** la température d’échappement, pour laquelle le bloc résout le débit de gaz et l’écrit dans le courant de gaz chaud (qui doit alors être une alimentation du schéma de procédé), ou le débit du courant de gaz chaud, pour lequel il résout la température d’échappement.

- **Perte de chaleur**, **masse volumique apparente du produit** et **taux de remplissage du tambour**.

#### Résultats {#résultats-25-.unnumbered}

Le bloc rapporte le débit et l’humidité du produit, l’humidité de l’alimentation mélangée, le débit et les températures du gaz, l’eau et les composés volatils évaporés, le point de rosée de l’eau et l’humidité relative de l’échappement, la chaleur du gaz au-dessus de 25 °C (la puissance du brûleur sur le pouvoir calorifique inférieur), la chaleur par kg d’ eau, la perte de chaleur, la vitesse et la durée de séchage, et le volume du tambour. Il avertit lorsque le gaz entre au-dessus de 593 °C, la limite d’inflammation de Kingsly et al. \[15\], lorsque l’alimentation est plus humide que les 65 à 68 % auxquels le mélange colle aux releveurs, et lorsque l’échappement est à moins de 10 K de son point de rosée.

Pour l’exemple de US 10,605,528 \[17\], 51,429 et 77,143 lb/h d’alimentation à 65 % d’humidité séchées à 12 % avec le gaz à 700 °F et l’échappement à 190 °F, le bloc donne 3045 kJ par kg d’eau, soit 2.5 et 1.3 % de moins que les 3122 et 3085 kJ/kg du brevet, et les débits de produit à 0.2 % près.

