# Modèle

#### Lit agité

Le lit agité suit le modèle de pénétration de Schlünder et Mollekopf \[1\], sous la forme donnée dans \[2\]. La chaleur traverse deux résistances en série : le contact entre la paroi et la première couche de particules, avec le coefficient $h_{ws}$, et la pénétration dans le lit. L’agitateur mélange le lit après un nombre de tours $N_{mix}$, le nombre de mélange, de sorte que le lit reste en contact avec la paroi pendant des périodes de



\[
t_{R}=\frac{N_{mix}}{n}
\]


où $n$ est la vitesse de l’agitateur. À chaque période, un front de séchage entre dans le lit depuis la paroi. La position réduite du front, $\xi$, provient de



\[
\xi\sqrt{\pi}\,\exp\left(\xi^{2}\right)\left[1+\left(\frac{h_{ws}}{h_{dry}}-1\right)\mathrm{erf}\left(\xi\right)\right]=\left(\frac{h_{ws}}{h_{dry}}-1\right)\frac{c_{p,s}\left(T_{w}-T_{b}\right)}{X\,\lambda}
\]


où $X$ est la teneur en solvant du lit, en kg par kg de solide sec, $\lambda$ la chaleur de vaporisation, $c_{p,s}$ la capacité calorifique du solide, $T_{w}$ la température de la paroi et $T_{b}$ la température du lit. Les coefficients sont



\[
h_{sb,dry}=\frac{2}{\sqrt{\pi}}\sqrt{\frac{k\,\rho\,c_{p,s}}{t_{R}}}\qquad\frac{1}{h_{dry}}=\frac{1}{h_{ws}}+\frac{1}{h_{sb,dry}}\qquad\frac{1}{h_{wet}}=\frac{1}{h_{ws}}+\frac{\mathrm{erf}\left(\xi\right)}{h_{sb,dry}}
\]


avec $k$ la conductivité thermique et $\rho$ la masse volumique apparente du lit sec. La vitesse de séchage par unité de surface chauffée est



\[
N_{v}=\frac{h_{wet}\left(T_{w}-T_{b}\right)\exp\left(-\xi^{2}\right)}{\lambda}
\]


À la fin de la période, le lit est mélangé : sa teneur en solvant diminue de la quantité évaporée, et sa température augmente avec la part de la chaleur qui est restée dans les particules séchées. Tant que le lit contient beaucoup de liquide, presque toute la chaleur évapore du solvant et le lit reste près de la température d’ébullition. À mesure qu’il sèche, le lit se réchauffe vers la température de la paroi et la vitesse diminue. Le modèle donne la vitesse décroissante sans teneur en humidité critique.

Avant que le liquide ne bouille, le lit humide est chauffé de la température d’alimentation à la température d’ébullition avec les deux mêmes résistances.

#### Lit au repos

Dans un sécheur à plateaux, le lit n’est pas mélangé. Un front de séchage se déplace de la plaque chauffée vers l’intérieur du lit, et la chaleur traverse la résistance de contact et la couche sèche derrière le front :



\[
N_{v}=\frac{T_{w}-T_{s}}{\lambda\left(\dfrac{1}{h_{ws}}+\dfrac{a}{k}\right)}
\]


où $T_{s}$ est la température d’ébullition et $a$ l’épaisseur de la couche sèche. Le front avance jusqu’à ce que le solvant restant dans le lit atteigne la cible. La profondeur du lit se déduit du solide sec du lot, de la masse volumique apparente et de la surface chauffée. Dans ce mode, la vapeur a la composition du liquide du gâteau.

#### Contact entre la paroi et les particules

Le coefficient de contact suit Schlünder \[3\]. Il dépend du diamètre des particules, de la conductivité thermique de la vapeur et de la pression, par l’intermédiaire du libre parcours moyen des molécules de vapeur, et il diminue à mesure que le vide se creuse. Une valeur peut être donnée à sa place.

