# Neutraliseur AN

L’ammoniac, l’acide nitrique et l’éventuelle solution de recyclage ou l’eau se mélangent dans le neutraliseur, et $\ce{NH3 + HNO3 -> NH4NO3}$ convertit l’alimentation limitante jusqu’à la conversion réglée dans le bloc. La chaleur de réaction provient des enthalpies du paquet et des enthalpies de formation de DWSIM. En mode adiabatique, la solution bout à la pression du neutraliseur, et l’eau sort sous forme de vapeur avec le nitrate d’ammonium de la dissociation et l’ammoniac libre. Avec une température de sortie fixée, le courant d’énergie reçoit la chaleur.

Le bloc indique l’AN produit et son titre, la vapeur et la vapeur par t d’ AN, le NH<sub>3</sub>, le HNO<sub>3</sub> et l’AN de la vapeur, le NH<sub>3</sub> et l’azote perdus par t d’AN, l’acide ou l’ammoniac libre de la solution, son activité de l’eau, la température de cristallisation et la marge par rapport à celle-ci, la charge thermique et, avec un volume, le temps de séjour. Il avertit au-dessus de la limite de température (180 °C par défaut), lorsque la solution devient acide et lorsque la marge par rapport à la cristallisation est faible (10 K par défaut).

**Vérifications :** Les vérifications sont les cas de validation des sources :

- **Boucle US 4,645,656 :** 5.31 t/h de NH<sub>3</sub> et 36.46 t/h d’acide à 54 % à 65 °C avec 299.52 t/h de la solution à 59.86 % à 155 °C sortent à 177.7 °C (brevet 180 °C) et 59.85 %. Le brevet indique 4.6 bar pour la boucle, mais à 4.6 bar cette solution bouillirait (point de bulle 5.98 bar), si bien que la vérification est faite à 10 bar.

- **États du BREF :** À 4 bar avec un acide à 55 %, la sortie est à 176.3 °C et 74.9 % avec les alimentations à 25 °C, et à 182.6 °C et 79.5 % avec les alimentations à 65 °C. L’état du BREF de 180 °C et 76 % se situe entre les deux, parce que le BREF ne donne pas les températures d’alimentation. Un réacteur tubulaire avec un acide à 63 % à 60 °C donne 96.7 % à 1 atm (BREF 97 %).

- **Flashs de US 4,645,656, Tableau I :** Une solution à 180 °C flashée en un étage à 0.085 à 0.2 bar atteint 0.5 à 1.1 % de plus que les titres imprimés.

- **Usine BREF à 4 bar avec un acide à 60 % :** La vapeur du neutraliseur, moins le préchauffage des alimentations et un évaporateur à 0.3 bar jusqu’à 96 %, laisse 218 kg de vapeur à 5 bar par t d’AN, là où le BREF donne un net de 190 kg/t.

- **Pertes d’azote AP-42 :** Avec des alimentations stœchiométriques, seule la dissociation envoie du NH<sub>3</sub> dans la vapeur (277 mg/kg à 4 bar). Avec 0.5 % d’excès de NH<sub>3</sub>, le neutraliseur perd 1.0 kg de NH<sub>3</sub> par t, dans la plage de 0.43 à 18 kg/t d’AP-42 \[14\]. Un évaporateur à 0.3 bar de 76 à 98 % perd au plus 0.63 kg de NH<sub>3</sub> par t par la dissociation (AP-42 : 0.27 à 16.7 kg/t).

