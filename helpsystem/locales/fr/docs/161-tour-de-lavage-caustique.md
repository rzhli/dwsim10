# Tour de lavage caustique

#### Modèle

Le gaz entre sous l’étage du bas et la soude au-dessus de l’étage du haut. À chaque étage $j$, le CO<sub>2</sub> du gaz évolue vers la pression de CO<sub>2</sub> au-dessus du liquide de cet étage selon l’efficacité de Murphree $E$, sur le rapport molaire du CO<sub>2</sub> au gaz inerte :


\[
Y_j = Y_{j+1} + E\left(Y^*_j - Y_{j+1}\right)
\]


Les inconnues sont le carbone du liquide qui quitte chaque étage. Le bloc exécute quelques substitutions amorties puis Newton avec un jacobien par différences finies. La substitution seule oscille une fois la soude épuisée.

**Spéciation :** $Y^*_j$ provient de la spéciation de Na<sup>+</sup>, H<sup>+</sup>, OH<sup>-</sup>, $\ce{CO3^{2-}}$, $\ce{HCO3^-}$ et du CO<sub>2</sub> dissous dans l’eau de l’étage. Le bilan de charge


\[
m_{Na} + m_H = m_{OH} + m_{HCO3} + 2m_{CO3}
\]


est résolu en $\log a_H$, avec le bilan du carbone et les équilibres


\[
K_w = \frac{a_Ha_{OH}}{a_w},\quad K_1 = \frac{a_Ha_{HCO3}}{a_{CO2}a_w},\quad
K_2 = \frac{a_Ha_{CO3}}{a_{HCO3}},\quad K_H = \frac{m_{CO2}}{P_{CO2}}
\]


Les constantes sont les expressions analytiques de la base de données USGS PHREEQC (phreeqc.dat), qui sont celles de Plummer et Busenberg \[6\] pour le système des carbonates. À 25 °C, elles donnent $\log K_w=-14.00$, $\log K_1=-6.352$, $\log K_2=-10.329$ et $\log K_H=-1.468$. Les coefficients d’activité des ions et l’activité de l’eau proviennent du modèle UNIQUAC étendu (*Extended UNIQUAC*) du paquet électrolytique Plus, avec les paramètres de Thomsen \[7\] de sa base de données. Le CO<sub>2</sub> dissous prend un coefficient d’activité de 1.

**Courants :** Les courants transportent les composés apparents hydroxyde de sodium, carbonate de sodium et bicarbonate de sodium, avec du CO<sub>2</sub> dissous et de l’eau ; Peng-Robinson maintient les sels dans le liquide. S’il n’y a pas de composé bicarbonate de sodium, le bloc écrit chaque 2 mol de bicarbonate comme 1 mol de carbonate avec du CO<sub>2</sub> et de l’eau. Le gaz lavé sort saturé par l’étage de tête. Les autres composés du gaz ne se dissolvent pas. Les deux sorties sortent à une même température, issue du bilan d’énergie avec la chaleur de réaction, et les étages fonctionnent à cette température.

**Résultats :** Le bloc indique le CO<sub>2</sub> à l’entrée et à la sortie (ppm molaire et massique), le NaOH alimenté et consommé, le NaOH en excès par rapport aux 2 mol stœchiométriques par mol de CO<sub>2</sub>, le NaOH libre, le carbonate et le bicarbonate de la soude usée, le pH des étages de tête et de fond, le CO<sub>2</sub> en équilibre avec l’étage de tête, la chaleur de réaction, l’eau que le gaz entraîne, ainsi que le diamètre (facteur de capacité) et la hauteur de la tour.

#### Pourquoi un bloc

Le paquet UNIQUAC étendu (*Extended UNIQUAC*) Plus ne peut pas faire passer le gaz d’une usine d’éthylène vert par une colonne d’absorption de DWSIM, pour deux raisons. Sa table de Henry n’inclut pas l’éthylène, si bien que le paquet traiterait l’éthylène comme une espèce neutre dissoute. Lorsque l’éthylène est enregistré, le flash de l’éthylène brut (99.8 % d’éthylène, 30 kg/h d’eau, 21.8 bar) ne converge pas. Le bloc garde le gaz sur le paquet du schéma de procédé et utilise le modèle électrolytique uniquement pour le liquide.

#### Vérifications

- Les quatre constantes d’équilibre concordent avec les valeurs log_k de phreeqc.dat à 25 °C à 0.006 près, et $K_2$ concorde avec l’expression de \[6\] à 10, 40 et 80 °C.

- Une solution de NaHCO<sub>3</sub> à 0.01 mol/kg a un pH de 8.25, contre $(pK_1+pK_2)/2=8.34$.

- La tour caustique de Maia \[2\] (756 ppm de CO<sub>2</sub> à 21.8 bar, 5 étages, 0.10 t/h de NaOH) donne 1.84 ppm contre 2.05 ppm, avec le rendement d’étage de 70 % ajusté sur ce cas. Le NaOH représente 3 fois la quantité stœchiométrique, et un tiers réagit.

- Avec moins de sodium que de CO<sub>2</sub>, la soude est consommée en bicarbonate et le CO<sub>2</sub> passe au travers (233 ppm molaire).

- Le sodium, le carbone, la masse et l’énergie se bouclent dans tous les cas.

