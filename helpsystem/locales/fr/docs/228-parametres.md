# Paramètres

| Groupe | Paramètres |
|:---|:---|
| Vials and Batch | diamètres extérieur et intérieur du flacon, volume de remplissage, flacons par lot, durée de chargement et de déchargement |
| Formulation | masse volumique des solutés, températures de congélation et de nucléation, température d’effondrement, eau liée après le séchage primaire, humidité cible et d’équilibre |
| Freezing | température du plateau, vitesse de rampe, durée de maintien, coefficient de transfert thermique |
| Primary Drying | température du plateau, vitesse de rampe, pression de la chambre, maintien après la disparition de la glace, $K_{C}$, $K_{P}$, $K_{D}$, $R_{0}$, $A_{1}$, $A_{2}$, conductivité thermique de la glace, capacité de l’équipement |
| Secondary Drying | température du plateau, vitesse de rampe, pression de la chambre, constante de vitesse de désorption avec sa température de référence, énergie d’activation et chaleur de désorption |

Les paramètres de transfert thermique du flacon appartiennent à un flacon dans un lyophilisateur donné, et les paramètres de résistance à une formulation à une concentration donnée. Les deux sont mesurés, et des valeurs publiées existent pour les flacons et les excipients courants. Les valeurs par défaut sont celles d’un flacon 6R et d’une solution à 5 % de mannitol \[1\]. Les valeurs par défaut des étapes de congélation et de séchage secondaire sont des valeurs typiques et doivent être remplacées par des données du produit.

La capacité de l’équipement est la plus grande vitesse de sublimation que la chambre et le condenseur peuvent traiter, sous la forme d’une droite de la pression de la chambre. Le bloc avertit lorsque la vitesse de pointe du lot la dépasse. Si les deux coefficients sont nuls, la vérification est ignorée.

