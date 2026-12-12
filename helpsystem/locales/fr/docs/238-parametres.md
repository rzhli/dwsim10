# Paramètres

| Groupe | Paramètres |
|:---|:---|
| Type | lit (agité ou au repos), solvants |
| Dryer and Batch | surface chauffée en contact avec le lit, solide sec par lot, durée de chargement et de déchargement |
| Fonctionnement | température de la paroi, pression de la chambre, solvant cible dans le produit, limite de température du produit |
| Lit | masse volumique apparente et conductivité thermique du lit sec, capacité calorifique du solide, diamètre des particules |
| Agitation | vitesse de l’agitateur, nombre de mélange (donné ou issu d’une corrélation), diamètre du sécheur |
| Contact | coefficient de contact (zéro pour le faire calculer), taux de recouvrement de la surface, coefficient d’accommodation, conductivité thermique et capacité calorifique de la vapeur |

Le nombre de mélange appartient à un sécheur et à son agitateur. Il peut être donné, lorsqu’il a été ajusté sur une courbe de séchage de l’équipement, ou tiré des lois de puissance de l’ouvrage original \[1\], qui le corrèlent au nombre de Froude de l’agitateur :



\[
N_{mix}=C\,\mathrm{Fr}^{x}\qquad\mathrm{Fr}=\frac{\left(2\pi n\right)^{2}D}{2g}
\]


où $D$ est le diamètre du disque ou du tambour.

| Sécheur                    | $C$ | $x$ |
|:---------------------------|:-----:|:-----:|
| Sécheurs à disques         |  25   | 0.20  |
| Sécheurs à tambour rotatif |  16   | 0.20  |
| Sécheurs à pales           |   9   | 0.05  |

Les valeurs trouvées dans cet ouvrage vont de 2 à 25. Une valeur constante de 7 décrit ses courbes de vitesse de séchage à 50 % près environ, de sorte que le nombre de mélange compte moins que le coefficient de contact et la teneur en solvant. La valeur par défaut du bloc est une valeur donnée de 10.

