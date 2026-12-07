# Vue d’ensemble

Les outils alumine modélisent une raffinerie Bayer pour la bauxite gibbsitique avec digestion à basse température, de la bauxite à l’alumine calcinée et autour de la boucle de liqueur. Ils font partie de l’édition Patreon, pour les membres Premium et Premium+, dans les interfaces Classique et Multiplateforme :

- **Bayer Liquors**, un paquet de propriétés pour les liqueurs caustiques d’aluminate, les minéraux de bauxite, la boue rouge, l’hydrate et l’alumine ;

- l’utilitaire **Analyse des courants Bayer** (*Bayer Stream Analysis*), qui lit un courant dans les grandeurs d’une raffinerie et écrit un courant à partir de celles-ci ;

- huit opérations unitaires : **Digesteur de bauxite** (*Bauxite Digester*), **Décanteur de boues** (*Mud Settler*), **Batterie de laveurs de boues** (*Mud Washer Train*), **Batterie de précipiteurs** (*Precipitator Train*), **Calcinateur d’hydrate** (*Hydrate Calciner*), **Évaporateur de liqueur** (*Liquor Evaporator*), **Caustificateur Bayer** (*Bayer Causticizer*) et **Élimination de l’oxalate** (*Oxalate Removal*), qui s’appuient sur la base des opérations unitaires pâtes et papiers ;

- le cas *Gibbsitic bauxite alumina refinery* de la Bibliothèque de cas (*Case Library*), qui les réunit.

Les outils couvrent la bauxite gibbsitique et une digestion à environ 140 à 150 °C. La digestion à haute température de la bauxite boehmitique et diasporique, la distribution granulométrique de l’hydrate, le broyage et la classification ne sont pas modélisés.

#### Conventions des liqueurs {#conventions-des-liqueurs-.unnumbered}

Les grandeurs des liqueurs suivent la convention nord-américaine, toutes à 25 °C :

- **C (caustique) :** NaOH et aluminate de sodium, en g/L de $\ce{Na2CO3}$ ;

- **A (alumine) :** l’alumine dissoute, en g/L de $\ce{Al2O3}$ ;

- **S (soude totale) :** C plus le carbonate de sodium, en g/L de $\ce{Na2CO3}$ ;

- **A/C** et **C/S**, et le rapport molaire $\alpha_{c}=0.96197/(A/C)$.

