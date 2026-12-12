# Paquet de propriétés Acide sulfurique (H2O-H2SO4-SO3)

#### Composés et modèle {#composés-et-modèle-.unnumbered}

Le schéma de procédé contient trois composés apparents : l’eau, l’acide sulfurique et le trioxyde de soufre. Un liquide peut être écrit sous la forme de $\ce{H2SO4}$ et d’eau ou d’eau et de $\ce{SO3}$, car le paquet ne lit que ses unités $\ce{H2O}$ et $\ce{SO3}$. À l’intérieur du liquide, un modèle NRTL chimique répartit l’acide en huit espèces réelles : $\ce{H2O}$, $\ce{H2SO4}$, $\ce{H3O+}$, $\ce{HSO4-}$, $\ce{SO4^2-}$, $\ce{H5O2+}$, $\ce{SO3}$ et $\ce{H2S2O7}$, cette dernière pour l’oléum. Les constantes d’équilibre et les paramètres NRTL ont été régressés sur des données ouvertes : les activités de Zeleznik \[1\], les pressions partielles de Gmitro et Vermeulen \[2\], les points d’ébullition de Li et al. \[3\], les chaleurs de dilution du NBS \[4\] et les pressions de vapeur de l’oléum d’un bulletin de produit \[5\]. En dessous de 5 mol/kg (environ 33 % en masse), l’énergie de Gibbs de mélange se fond progressivement dans le modèle de Pitzer de Sippola \[6\], qui porte le terme électrostatique à longue portée dont l’acide dilué a besoin.

#### Vapeur {#vapeur-.unnumbered}

La vapeur est un gaz parfait dans lequel $\ce{H2SO4 <=> H2O + SO3}$ est à l’équilibre, avec la constante de Gmitro et Vermeulen \[2\]. Ainsi, un courant d’eau et de $\ce{H2SO4}$ seuls met du $\ce{SO3}$ dans sa vapeur, comme le fait l’acide fort. Le paquet a son propre flash, qui cherche la concentration du liquide et boucle les bilans des unités $\ce{H2O}$ et $\ce{SO3}$. Il écrit ensuite la vapeur avec les composés de l’alimentation, de sorte que chaque composé est équilibré.

#### Enthalpie {#enthalpie-.unnumbered}

L’enthalpie du liquide est celle de ses liquides purs (eau et acide à 100 % d’après JANAF \[7\], $\ce{SO3}$ liquide d’après le NBS \[4\]) plus l’enthalpie de mélange du modèle. L’enthalpie de la vapeur est l’enthalpie de formation du gaz ayant réagi plus sa chaleur de gaz parfait. Les deux sont ensuite ramenées à la référence de gaz parfait de DWSIM, de sorte que les chaleurs d’absorption et de dilution apparaissent dans tous les blocs qui utilisent le paquet. Par exemple, $\ce{SO3(g) + H2O(l) -> H2SO4(l)}$ dégage 132.39 kJ/mol, comme le donnent le NBS et JANAF.

#### Autres propriétés {#autres-propriétés-.unnumbered}

- **Masse volumique :** les tables de Domke pour l’acide et de Knietsch pour l’oléum.

- **Capacité calorifique :** la dérivée de l’enthalpie.

- **Viscosité et conductivité thermique :** les méthodes de base de DWSIM, qui ne sont pas ajustées sur des données d’acide.

- **Autres composés :** $\ce{N2}$, $\ce{O2}$, $\ce{SO2}$ et les autres suivent le gaz parfait dans la vapeur, et la loi de Henry ou leur pression de vapeur dans le liquide.

#### À quoi s’attendre {#à-quoi-sattendre-4-.unnumbered}







| Vérification | Paquet | Référence |
|:---|:--:|:--:|
| Azéotrope à 1 atm | 98.5 % en masse, 322 °C | Gmitro et Vermeulen \[2\] |
| Points d’ébullition, 8.9 et 28.2 % en masse | à 0.4 K près | Li et al. \[3\] |
| Chaleur de dissolution à 25 °C, n = 1, 10, 1000 | $-$<!-- -->29.2, $-$<!-- -->66.9, $-$<!-- -->77.8 kJ/mol | $-$<!-- -->27.8, $-$<!-- -->66.5, $-$<!-- -->78.4 \[4\] |
| $\ce{SO3(g) + H2O(l)}$ à 25 °C | $-$<!-- -->132.39 kJ/mol | $-$<!-- -->132.4 \[4, 7\] |
| Capacité calorifique de l’acide à 96 % à 60 °C | 1.544 J/(g K) | 1.523 (Savarizky) |
| Air avec 3 % d’eau sur de l’acide à 96 % à 40 °C | 1.9 mg $\ce{H2O}$/Nm<sup>3</sup> | moins de 50 \[8\] |
| Oléum à 65 % à 30 °C | 199 mm Hg | 186.5 (Miles et al.) \[5\] |
| Oléum à 20 % à 1 atm | bout à 144 °C | 142 °C \[5\] |



Entre 88 et 96 % en masse et en dessous de 75 °C, la pression de l’eau se situe 1.1 à 1.5 fois au-dessus de celle de Zeleznik, parce que les sources divergent à cet endroit et que le modèle suit le côté de l’azéotrope. Les données de l’oléum ont été lues sur des graphiques, de sorte que les pressions de l’oléum sont bonnes à environ 20 % près.

