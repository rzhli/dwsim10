# Batterie de précipiteurs

La liqueur riche et la suspension d’ensemencement traversent des cuves agitées en série. Dans chaque cuve, la gibbsite se dépose sur le germe à la vitesse de croissance de White et Bateman \[16\], telle que SysCAD l’implémente :



\[
G=k_{G}\exp(-E/RT)\,C^{-0.5}\left(\frac{A-A^{*}}{C}\right)^{2}\quad\mu\text{m/h}
\]


avec $k_{G}=2.5\times10^{12}$ (la valeur par défaut d’usine de SysCAD) et $E/R=8500$ K. L’ hydrate se dépose à $\rho G$ par m<sup>2</sup> de surface de germe ($\rho=2420$ kg/m<sup>3</sup>), et la surface est la surface spécifique multipliée par l’hydrate retenu dans la cuve. La surface spécifique reste soit à la valeur du germe, soit suit le nombre de particules de sphères égales, qui diminue par agglomération avec le noyau $K\,G/(D_{i}+D_{j})$ de Livk et Ilievski. Les cuves suivent un profil de température, avec la puissance de refroidissement sur le port de chaleur, ou fonctionnent en adiabatique. La distribution granulométrique et la nucléation ne sont pas modélisées.







| Vérification | Modèle | Publié |
|:---|:--:|:--:|
| Discontinu avec germe fin, 74 °C (US 4305913) : A/C à 8 / 16 h | 0.500 / 0.459 | environ 0.475 |
| BayeX, 18 cuves à 65 °C \[18\] : écart quadratique du profil A/C | 0.013 | (un $k_{G}$ ajusté) |
| BayeX : productivité, g/L | 81.1 | 78.1 \[18\] |
| BayeX : gain de 24 $\times$ 4000 par rapport à 12 $\times$ 8000 m<sup>3</sup>, g/L | 0.76 | 0.8 \[18\] |



La constante de croissance de l’usine reproduit le discontinu, alors que le modèle BayeX demande une constante 2.5 fois plus élevée : la constante de croissance est un paramètre d’ajustement de chaque raffinerie.

