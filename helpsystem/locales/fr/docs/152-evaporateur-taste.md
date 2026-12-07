# Évaporateur TASTE

Le bloc est l’évaporateur à courte durée et accélération thermique d’une usine de jus : 2 à 7 effets à film tombant en série avec alimentation à co-courant. Le jus et la chaleur de vapeur (un courant d’énergie) entrent ; le concentré, le condensat du premier effet (le strip d’essence) et le condensat des autres effets sortent.

- **Effets** (*Effects*) **:** chaque effet travaille à la pression de saturation de la température de sa vapeur (par défaut 190, 175, 150, 130 et 110 °F du bilan DOE \[12\]). Le jus bout au-dessus de celle-ci de l’élévation du point d’ébullition du paquet, parce que chaque effet est un flash du jus à cette pression avec son enthalpie.

- **Préchauffeurs :** du dernier effet au deuxième, le préchauffeur de chaque effet prend la vapeur qui chauffe cet effet et amène le jus à la température de cette vapeur moins l’écart (10 °F).

- **Pasteurisation :** de la vapeur vive chauffe le jus jusqu’à la température de pasteurisation (96 °C par défaut ; 95 à 98 °C pendant 10 à 30 s \[11\]) avant le premier effet, où le jus subit un flash.

- **Chaleur de chaque effet :** le premier effet prend la vapeur vive ; chaque effet suivant prend la vapeur de l’effet précédent, moins ce que son préchauffeur prend et la perte de chaleur (2 % par défaut).

- **Flash des condensats :** le condensat de chaque calandre s’écoule vers la calandre suivante et subit un flash à sa pression plus basse, de sorte que sa chaleur sensible s’ajoute à la vapeur de chauffage, comme dans le bilan DOE.

- **Vapeur :** le bloc résout la vapeur du premier effet pour le Brix du concentré.

- **Surfaces** (*Areas*) **:** la surface de chaque effet est sa chaleur divisée par $U \Delta T$, avec $U = 3039 \exp(-0.0236\,\mathrm{Brix})$ W/(m$^2$ K) ajusté sur l’évaporateur pilote à film tombant de Prost et al. \[13\] jusqu’à 36 Brix, multiplié par un facteur U.

#### Résultats {#résultats-26-.unnumbered}

Le bloc rapporte la vapeur, l’économie de vapeur, la puissance du condenseur, la perte de chaleur, la chaleur du flash des condensats, la puissance des préchauffeurs, la part de l’éthanol de l’alimentation dans le strip d’essence et, pour chaque effet, la température du jus, le Brix, l’évaporation, la chaleur et la surface. Il avertit lorsque le premier effet bout au-dessus de la limite de 330 K des constantes de Henry, lorsque la pasteurisation est en dehors de 95 à 98 °C ou de 10 à 30 s, et lorsque U extrapole l’ajustement au-dessus de 36 Brix.

Sur le bilan à cinq effets du rapport DOE \[12\] (48,872 lb/h de jus de 11.74 Brix à 65 Brix, vapeur à 212 °F), sans perte de chaleur ni pasteurisation comme dans le bilan :







| Grandeur | Bloc | DOE \[12\] |
|:---|:---|:---|
| Eau évaporée, lb/h | ,975 | ,047 |
| Vapeur, lb/h |  |  |
| Économie de vapeur |  |  |
| Évaporation des effets 1 à 5, lb/h | , 8339, 7912, 7732, 7433 | , 8358, 7922, 7746, 7446 |
| Élévation du point d’ébullition du dernier effet | K | K à 60+ Brix |



Avec 6 et 7 effets, l’économie est de 5.20 et 6.01, contre les 5.3 et les 5.7 à 6 des usines.

