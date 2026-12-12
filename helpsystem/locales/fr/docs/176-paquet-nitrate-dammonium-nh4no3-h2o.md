# Paquet Nitrate d’ammonium (NH4NO3-H2O)

#### Liquide

L’eau et le nitrate d’ammonium (AN) forment un seul liquide, de la solution diluée jusqu’au fondu sec, avec les liquides purs comme références ; en dessous de son point de fusion, le fondu est surfondu. Un NRTL moléculaire manquait les activités de l’eau de 5 à 10 %, parce que la solution diluée abaisse l’activité de l’eau comme un sel qui donne deux ions, alors que le fondu se comporte comme un liquide moléculaire. Le paquet fait donc la spéciation du sel en ions libres et paires d’ions,


\[
\ce{NH4+ + NO3- <=> NH4NO3}^{\circ},\qquad
K = \frac{x_{pair}}{x_+x_-} = \exp\left(K_A + \frac{K_B}{T}\right)
\]


avec $K_A = 1.8867$ et $K_B = -0.13247$ K. Pour $n$ mol d’AN dans $n_w$ mol d’eau, la fraction dissociée $\alpha$ résout


\[
(K+1)\,n\,\alpha^2 + n_w\alpha - (n_w + n) = 0
\]


Les ions libres, les paires et l’eau se mélangent idéalement, et le fondu pur avec son propre appariement est la référence de l’AN, de sorte que $\ln a_{AN} = 2\ln(x_{ion}/x_{ion}^0)$. Une série de Redlich-Kister à quatre termes sur les fractions molaires de formule ajoute l’excès :


\[
\frac{g^E}{RT} = x_1x_2\sum_{k=0}^{3}\left(A_k + \frac{B_k}{T}\right)(x_1-x_2)^k
\]


Son enthalpie d’excès ne dépend pas de la température, si bien que la capacité calorifique des solutions est celle du cas idéal. Un NRTL avec des termes de température donnait aux solutions à 60 à 90 % 4 J/(g K) à 150 °C, ce qui explique la forme choisie pour l’excès.

#### Cristal et fondu

Le cristal est le cristal NBS 1982 ($-365.56$ kJ/mol, 151.08 J/(mol K), $c_p$ 139.3 J/(mol K)) avec les transitions de Kiiski \[13\] au chauffage, chacune étalée sur 1 K afin qu’un flash PH puisse s’arrêter à l’intérieur d’une transition :







| Transition   | T (°C) | Chaleur (J/mol) |
|:-------------|:-------|:----------------|
| IV vers III  | 32.3   | 1473            |
| III vers II  | 84.2   | 1241            |
| II vers I    | 125.2  | 4210            |
| I vers fondu | 169.6  | 5899            |



La capacité calorifique du fondu, 146.7 J/(mol K), provient de l’ajustement. Le liquide est saturé lorsque $\ln a_{AN} = -(G_l - G_s)/RT$, et le flash cristallise alors l’AN jusqu’à ce que le liquide soit saturé. Le calcaire et les autres composés solides restent solides, de sorte qu’un mélange de nitrate de calcium et d’ammonium garde sa charge.

#### Vapeur

**Nitrate d’ammonium :** NH<sub>4</sub>NO<sub>3</sub> quitte le liquide par sa dissociation, $\ce{NH4NO3(l) <=> NH3(g) + HNO3(g)}$, avec $K$ tiré des gaz NBS 1982 et du fondu. La vapeur porte la paire sous forme du composé AN. L’ammoniac libre dans le liquide abaisse la pression de HNO<sub>3</sub>, puisque $p_{HNO3}(p_{HNO3} + p_{NH3}) = K a_{AN}$.

**Ammoniac :** Le NH<sub>3</sub> libre suit la loi de Henry (Sander, 2015) lorsqu’il est dilué et sa pression de vapeur lorsqu’il est pur, avec


\[
\ln\gamma_{NH3} = \ln\frac{H}{P^{sat}}\,(1-x_{NH3})^2
\]


entre les deux, de sorte qu’une alimentation d’ammoniac reste gaz ou liquide comme l’ammoniac pur. Avec la seule loi de Henry, l’alimentation en ammoniac gazeux d’un neutraliseur sortait liquide et la boucle de US 4,645,656 fonctionnait 12 K trop froide.

**Acide nitrique :** HNO<sub>3</sub> ne se vaporise pas dans ce paquet. Il dilue le liquide de façon idéale et porte la chaleur de dilution NBS 1982 de HNO<sub>3</sub> dans $n$ H<sub>2</sub>O.

#### Régression et vérifications







| Données | Points | Écart |
|:---|:---|:---|
| activités de l’eau isopiestiques à 25 °C | 53 | rms 0.5 % |
| Campbell et al. (1956), 40, 60, 70 et 80 % | 29 | à moins de 1.8 % |
| Campbell et al. (1956), 90 % | 7 | 9 à 10 % trop bas |
| Othmer et Frohlich (1960) | 35 | rms 2.5 % |
| États d’ébullition US 4,645,656, 76.9 à 98 % | 4 | à moins de 1.5 K |
| Solubilité de Linke (1965), 0 à 160 °C | 32 | à moins de 0.7 % jusqu’à 70 °C, 1.0 à 1.4 % trop soluble de 80 à 130 °C |
| Chaleurs de dissolution NBS 1982, 3 à 20 H<sub>2</sub>O | 12 | à moins de 0.42 kJ/mol |



La série Campbell à 90 % et l’état du brevet de 94.1 % à 121 °C ne concordent pas entre eux, et l’ajustement retient les états du brevet, qui proviennent d’une usine.

- **États d’ébullition :** Le neutraliseur du BREF à 76 % et 180 °C bout à 4.22 bar (BREF 4 bar), et 73.5 % à 169.5 °C à 3.55 bar (BREF 3.5 bar).

- **Chaleurs de réaction :** NH<sub>3</sub>(g) et HNO<sub>3</sub>(l) vers le cristal donnent -145.56 kJ/mol (NBS -145.35), et avec l’acide à 54 % vers la solution -104.52 kJ/mol (US 4,645,656 : environ 104 MJ/kmol).

- **Cristallisation :** Les températures de cristallisation sont 117.7, 133.2, 157.2 et 167.1 °C pour 95, 97, 99 et 99.8 % d’AN, contre 126, 141, 157 et 168 °C d’après Linke et Kiiski.

- **Du fondu aux prills :** D’un fondu à 175 °C à un solide à 30 °C, l’AN dégage 408 kJ/kg (environ 420 kJ/kg estimés à partir de la capacité calorifique du solide).

- **Dissociation :** Le fondu pur contient 99, 161 et 402 Pa de chaque gaz à 170, 180 et 200 °C. Au-dessus de 97 % d’AN à 160 °C, la vapeur contient 1284 ppm (molaire) d’AN, et 0.1 % de NH<sub>3</sub> libre ramène cette valeur à 9 ppm.

