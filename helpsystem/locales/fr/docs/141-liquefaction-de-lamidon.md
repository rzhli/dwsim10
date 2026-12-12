# Liquéfaction de l’amidon

Le bloc est le cuiseur à jet et la cuve de liquéfaction d’une usine de mouture à sec. Le moût et, lorsque c’est un courant du schéma de procédé, la vapeur du cuiseur à jet entrent ; le liquéfiat sort à la température de liquéfaction et à la plus basse pression d’entrée, et la puissance thermique boucle le bilan énergétique.

**Profil des chaînes :** l’alpha-amylase coupe l’amidon au hasard, de sorte que les unités de glucose finissent en chaînes de $n$ unités avec la distribution la plus probable, $w_n = n p^{n-1}(1-p)^2$ en masse. Le bloc place DP1, DP2 et DP3 dans le glucose, le maltose et le maltotriose, et toute chaîne de 4 unités ou plus dans les dextrines, et il résout $p$ de sorte que les quatre composés aient le DE demandé. Le plus petit DE qu’il puisse produire est 10.99, le DE du bloc de dextrines ; la cuisson à jet seule donne environ un DE de 7.

**Courbe de DE :** lorsque le temps de séjour et la dose d’enzyme sont donnés, le bloc prend le DE dans


\[
DE = DE_f - (DE_f - 7)\exp(-t/34.8\ \mathrm{min}),\qquad
DE_f = 15.65 + 3.70\ln(\mathrm{dose}/0.063),
\]


avec la dose en KNU(S) par g de matières sèches. Les constantes proviennent des points de la cuisson à jet et à 30 min de US 7,244,597 et des points à 90 min de US 8,216,817 à trois doses \[10\], à 80 à 85 °C.

**Bilans :** chaque chaîne produite prend une molécule d’eau au moût, et l’hydrolyse dégage 4.31 kJ/mol par liaison coupée \[1\]. La vapeur du jet est la vapeur qui chauffe le moût de sa température à la température du cuiseur à jet et se condense dans celui-ci (IAPWS-IF97).

#### Données d’entrée {#données-dentrée-4-.unnumbered}

- **Spécification :** le DE de l’hydrolysat d’amidon (15 par défaut), ou le temps de séjour et la dose d’alpha-amylase sur la courbe de DE. Les sucres et les dextrines de l’alimentation ne sont pas comptés dans le DE de l’hydrolysat.

- **Amidon non liquéfié**, % de l’amidon.

- **Température de liquéfaction** (85 °C), **température du cuiseur à jet** (105 °C), **temps de maintien du jet** (5 min) et **pression de vapeur**.

#### Résultats {#résultats-23-.unnumbered}

Le bloc rapporte le DE de l’alimentation, de l’hydrolysat et de tous les glucides dissous, le profil DP1 à DP4+, la longueur moyenne des chaînes, l’amidon alimenté et liquéfié, l’eau absorbée, le DE de la courbe et le temps dont la courbe a besoin pour le DE demandé, les solides totaux à l’entrée et à la sortie, la chaleur d’hydrolyse, la puissance thermique, la vapeur du jet, le débit d’enzyme, et les volumes de la cuve et du tube de maintien.

Sur les brevets, la courbe de DE donne 15.00, 16.37 et 17.37 après 90 min contre les 15.0, 16.3 et 17.4 mesurés aux trois doses. À un DE de 15, la scission aléatoire donne 1.9, 3.2, 4.0 et 90.9 % de DP1, DP2, DP3 et DP4+, à 2 points près d’un profil HPLC. La chaleur de 60 à 85 °C est à 5.6 % près de $m\,c_p\,\Delta T$ avec l’eau et les solides de Choi-Okos.

