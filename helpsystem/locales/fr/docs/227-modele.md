# Modèle

#### Congélation

Le produit d’un flacon est pris comme un bloc unique qui échange de la chaleur avec le plateau, avec le coefficient de transfert thermique de congélation et la surface extérieure du flacon. Le plateau passe de la température d’alimentation à la température de plateau de congélation à la vitesse de rampe et s’y maintient pendant la durée de maintien. Le produit se refroidit à l’état liquide jusqu’à la température de nucléation, où la surfusion est libérée sous forme de glace. Il congèle ensuite à la température de congélation et se refroidit à l’état solide. Le bloc avertit lorsque le produit n’est pas complètement congelé à la fin de l’étape.

#### Séchage primaire

La glace se sublime au niveau d’un front qui se déplace du haut du gâteau vers le fond du flacon. À chaque instant, la chaleur qui atteint le front est égale à la chaleur emportée par la vapeur qui le quitte \[1\] :



\[
\frac{T_{sh}-T_{sub}}{\dfrac{1}{K_{v}A_{v}}+\dfrac{L_{f}}{k_{ice}A_{p}}}=\Delta H_{s}\,\frac{A_{p}\left(P_{ice}\left(T_{sub}\right)-P_{ch}\right)}{R_{p}}
\]


où $T_{sh}$ est la température du plateau, $T_{sub}$ la température du front, $A_{v}$ et $A_{p}$ les surfaces extérieure et intérieure du flacon, $L_{f}$ l’ épaisseur de la couche congelée encore présente dans le flacon, $k_{ice}$ la conductivité thermique de la glace, $\Delta H_{s}$ la chaleur de sublimation, $P_{ice}$ la pression de vapeur de la glace et $P_{ch}$ la pression de la chambre. Le coefficient de transfert thermique du flacon dépend de la pression de la chambre et la résistance de la couche séchée de son épaisseur $L_{d}$ :



\[
K_{v}=K_{C}+\frac{K_{P}\,P_{ch}}{1+K_{D}\,P_{ch}}\qquad R_{p}=R_{0}+\frac{A_{1}\,L_{d}}{1+A_{2}\,L_{d}}
\]


L’équation est résolue pour $T_{sub}$ et le front avance avec la vitesse de sublimation jusqu’à ce que la glace ait disparu. La température au fond du flacon, le point le plus chaud du produit, est comparée à la température d’effondrement de la formulation. La pression de vapeur et la chaleur de sublimation de la glace proviennent des corrélations de Murphy et Koop \[2\].

L’épaisseur de la couche congelée se déduit des volumes de la glace et des solutés dans le flacon, avec la masse volumique de l’alimentation tirée du paquet de propriétés.

#### Séchage secondaire

L’eau qui reste liée au solide après le séchage primaire part par désorption. Le produit suit la température du plateau, et l’humidité $w$, en kg d’eau par kg de solide sec, diminue à une vitesse proportionnelle à son écart par rapport à l’humidité d’équilibre :



\[
\frac{dw}{dt}=-k\left(T\right)\left(w-w_{eq}\right)\qquad k\left(T\right)=k_{ref}\exp\left[-\frac{E_{a}}{R}\left(\frac{1}{T}-\frac{1}{T_{ref}}\right)\right]
\]


L’étape se termine lorsque l’humidité atteint la cible.

