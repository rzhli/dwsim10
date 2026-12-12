# Paquets de propriétés pour l’urée

Les deux paquets prennent l’ammoniac, le dioxyde de carbone, l’eau, l’urée et le biuret comme composés apparents et font la spéciation du liquide en interne en $\ce{NH4+}$, $\ce{NH2COO-}$, $\ce{HCO3-}$ et en molécules libres, de sorte qu’un courant n’a jamais besoin d’un composé ionique ou de carbamate :


\[
\ce{2NH3 + CO2 <=> NH4+ + NH2COO-}\qquad
\ce{NH3 + CO2 + H2O <=> NH4+ + HCO3-}
\]


La formation du carbamate et l’équilibre du bicarbonate sont rapides et restent à l’équilibre dans chaque flash. La déshydratation du carbamate en urée est lente, si bien que seuls le Réacteur d’urée et le Stripper d’urée modifient la quantité d’urée. Les autres gaz (N<sub>2</sub>, O<sub>2</sub>, H<sub>2</sub>, Ar, CH<sub>4</sub>) suivent la loi de Henry ou leur pression de vapeur, et la vapeur est SRK sans paramètres binaires.

Un seul modèle de liquide ne peut pas couvrir les deux domaines de pression d’une usine d’urée. Réajusté sur les seules données de 5 à 30 bar, le modèle de synthèse gardait 22 % d’écart quadratique moyen sur la pression, si bien que chaque domaine a son propre paquet sur la même référence d’enthalpie de gaz parfait. Les courants des deux paquets se mélangent donc sans saut d’enthalpie.

#### Urée (boucle de synthèse)

Le liquide est l’UNIQUAC électrolytique d’Isla et Irazoqui \[1\], tel que transcrit par Santos \[2\], avec les constantes d’équilibre d’Anderson, la fugacité standard de NH<sub>3</sub> et la constante de Henry du CO<sub>2</sub>. Tel que transcrit, le modèle donne des pressions de bulle de 82 à 93 bar là où Ramasamy \[3\] donne 136 à 160 bar. Cinq décalages de constantes ont donc été ajustés : $\ln K$ de formation du carbamate +1.000, $\ln K$ de déshydratation du carbamate -0.426, $\ln K$ de formation du bicarbonate +2.508, $\ln f^0$ de NH<sub>3</sub> +0.501 et $\ln H$ du CO<sub>2</sub> -0.513. Les cibles étaient la conversion et la pression de bulle des cinq points optimaux de la Table 6.2 de Ramasamy, la corrélation d’Inoue et un liquide de condenseur à bain (pool condenser) (N/C 2.95, H/C 0.4, conversion de 36 %) qui bout près de 140 bar à 170 °C. Les décalages ne dépendent pas de la température, de sorte que les enthalpies de réaction restent celles des constantes d’Anderson.







| Point de la Table 6.2 \[3\] | Conversion | Table  | P de bulle (bar) | Table |
|:----------------------------|:-----------|:-------|:-----------------|:------|
| W 0.0, L 2.91, 194.2 °C     | 74.4 %     | 77.3 % | 147.6            | 160.0 |
| W 0.2, L 3.04, 192.9 °C     | 71.3 %     | 72.6 % | 145.5            | 154.5 |
| W 0.4, L 3.06, 191.6 °C     | 67.4 %     | 67.8 % | 141.5            | 148.2 |
| W 0.6, L 3.08, 190.5 °C     | 63.8 %     | 63.5 % | 137.6            | 142.8 |
| W 0.8, L 3.10, 188.9 °C     | 60.4 %     | 59.6 % | 132.2            | 135.9 |



Les conversions sur la grille d’Inoue se situent à moins de 1.8 point. Si 2 NH<sub>3</sub>(g) et CO<sub>2</sub>(g) forment de l’urée(l) et de l’eau(l) à 185 °C, le paquet donne -112.5 kJ/mol contre -110.5 kJ/mol d’après les données NIST et JANAF.

#### Urée (recirculation et finition)

Le liquide est l’UNIQUAC étendu (*Extended UNIQUAC*) de Darde \[4\] tel que publié, avec l’eau symétrique, les solutés rationnels asymétriques et le terme de Debye-Hückel. Les constantes d’équilibre de l’eau, de l’ammonium, du CO<sub>2</sub> et du bicarbonate proviennent de la base de données USGS PHREEQC, la constante du carbamate des données de formation de Darde de $\ce{NH2COO-}$ avec NBS 1982, et les constantes de Henry de NH<sub>3</sub> et de CO<sub>2</sub> de Rumpf et Maurer telles que Darde les cite. L’urée et le biuret prennent le liquide pur comme référence, ainsi que les paires de l’eau avec NH<sub>3</sub>, CO<sub>2</sub> et les ions. La paire urée-eau a été ajustée sur la solubilité IUPAC de 0 à 100 °C et sur le fondu de l’évaporateur final de US 5,273,623 (99.75 % à 138 °C et 0.03 bar).

Face aux 45 liquides de la Table 4.1 de Ramasamy (5.41 à 30 bar), que Darde n’a pas ajustés, l’erreur moyenne de pression est de -2 % avec 38 % d’écart quadratique moyen. Les liquides avec CO<sub>2</sub>/NH<sub>3</sub> jusqu’à 0.45 sont 16 % trop bas, et les plus riches sont plus dispersés. Dans les évaporateurs, le liquide est surtout de l’urée et de l’eau avec quelques pour cent de NH<sub>3</sub> et de CO<sub>2</sub>, plus proche du domaine dilué des données propres de Darde.

#### Ce qu’apportent les deux paquets

**Enthalpie :** L’enthalpie du liquide est la somme des enthalpies d’état standard des espèces vraies plus l’enthalpie d’excès du modèle d’activité. L’urée et le biuret proviennent de leurs cristaux NIST avec les données de fusion. Le paquet soustrait ensuite l’enthalpie de formation que DWSIM contient pour chaque composé.

**Pression de vapeur de l’urée :** L’urée de DWSIM bout à 465 K, ce qui enverrait le fondu dans la vapeur. Les paquets utilisent Clausius-Clapeyron avec les enthalpies de sublimation et de fusion du NIST, ancrées à 34 Pa à 138 °C d’après l’urée qui sort de l’évaporateur de US 5,273,623. Cette vapeur inclut l’entraînement, de sorte que l’ancrage est une limite supérieure.

**Cristallisation :** Le flash fait précipiter l’urée et le biuret jusqu’à ce que le liquide soit saturé, avec l’enthalpie de fusion NIST (13.9 kJ/mol à 405.8 K). Une solution à 80 % refroidie à 50 °C laisse un liquide à 66.96 % contre 67.03 % (IUPAC).

**Flash :** Les paquets ont leur propre flash : substitution successive avec amortissement adaptatif et partage de Rachford-Rice, un test du plan tangent de l’alimentation comme vapeur et comme liquide, le candidat à l’énergie de Gibbs la plus basse, puis la cristallisation. Les flashs PH, PS, PV et TV cherchent la température ou la pression autour de cette solution.

**Masse volumique :** Le liquide utilise un mélange idéal de volumes molaires estimés, parce que les sources ouvertes ne donnent pas les masses volumiques des solutions d’urée ; la vapeur utilise la compressibilité SRK.

