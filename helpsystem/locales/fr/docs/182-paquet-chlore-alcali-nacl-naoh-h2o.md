# Paquet Chlore-alcali (NaCl-NaOH-H2O)

#### Liquide

L’eau, l’hydroxyde de sodium et le chlorure de sodium forment le liquide. L’activité de l’eau et la solubilité de la halite proviennent du modèle de Pitzer de Lach et al. (2015), qui inclut la paire d’ions $\ce{NaOH^0}$ et vaut de 0 à 250 °C pour NaOH et jusqu’à 150 °C pour les mélanges NaOH-NaCl. Les coefficients d’activité et l’activité de l’eau sont des dérivées d’une même énergie de Gibbs d’excès, de sorte qu’ils concordent entre eux. Le chlorure de sodium au-dessus de la saturation passe en phase solide sous forme de halite : le flash déplace la quantité de halite qui laisse le liquide saturé.

Les autres sels et solutés (chlorate, sulfate, carbonate, sulfite, hypochlorite, acide hypochloreux, HCl, les chlorures de calcium et de magnésium) restent dissous et ne se vaporisent pas. La calcite, la barytine, la withérite, le gypse, l’anhydrite, la fluorine et l’hydroxyde de magnésium restent solides. Le chlore se dissout selon la loi de Henry avec la constante de NBS 1982 (6.08 $\times$ 10<sup>-4</sup> mol/(m<sup>3</sup> Pa) à 25 °C et -23.4 kJ/mol), et les autres gaz suivent les constantes de Henry de DWSIM ou leur pression de vapeur.

Le paquet UNIQUAC étendu (*Extended UNIQUAC*) existant a d’abord été testé. Il reproduit la saumure de NaCl, mais pas la soude caustique concentrée : le NaOH à 50 % bout 5.6 K trop froid, sa chaleur de dilution sort 60 % trop basse, et le coefficient d’activité moyen à 20 mol/kg sort 46 % trop bas. C’est pourquoi le nouveau paquet utilise le modèle de Lach.

#### Enthalpie

Lach et al. n’ont ajusté que des activités de l’eau, et les capacités calorifiques de leur modèle à 40 à 50 % de NaOH sont erratiques. Le paquet construit donc l’enthalpie du liquide à partir de données : l’enthalpie de formation de NaOH et de NaCl dissous dans $n$ mol d’eau à 25 °C (NBS 1982), plus la chaleur sensible à composition constante, d’après les chaleurs massiques d’un manuel de la soude caustique (0 à 50 % de NaOH, 16 à 149 °C) et les enthalpies massiques des solutions de NaCl de Pitzer, Peiper et Busey (1984, 0 à 6 mol/kg, 0 à 170 °C). Il soustrait l’enthalpie de formation que DWSIM contient pour chaque composé, comme le font les paquets pour l’acide sulfurique et phosphorique, de sorte que les chaleurs de dissolution, de dilution et de vaporisation ressortent, et qu’un réacteur ou l’électrolyseur qui ajoute la chaleur de réaction à partir de ces enthalpies de formation obtient la vraie chaleur. La halite prend son enthalpie de cristal dans NBS 1982.

#### Vérifications







| Grandeur | Paquet | Référence |
|:---|:---|:---|
| NaCl, 1 à 6.1 mol/kg, 25 °C : $\gamma_\pm$ | à moins de 0.2 % | Hamer et Wu (1972) |
| NaOH, 0.1 à 29 mol/kg, 25 °C : $\gamma_\pm$ | à moins de 2.5 % | Hamer et Wu (1972) |
| NaCl, 3 à 6 mol/kg, 25 à 100 °C : $\phi$ | à moins de 0.006 | PPB (1984) |
| 10, 20, 30 % de NaOH, ébullition à 1 atm | -1.2, -0.4, +0.7 K | manuel de la soude caustique |
| 40, 50 % de NaOH, ébullition à 1 atm | +3.4, +3.2 K | manuel de la soude caustique |
| saumure à 210 g/L bouillant à 49 et 60 kPa | 84.9 et 90.1 °C | 85 et 90 °C |
| solubilité de NaCl à 25, 60, 90 °C | à moins de 0.11 % massique | Potter et al. (1977) |
| NaOH à 50 % à 120 °F dilué à 20 % avec de l’eau à 80 °F | 143.1 °F | 143 °F (abaque du manuel) |
| NaOH à 32 % et saumure à 300 g/L chauffés de 25 à 90 °C | à moins de 0.06 % | manuel, PPB |
| chaleur de dissolution de NaCl dans 555 H<sub>2</sub>O | 4.25 kJ/mol | 4.22 (NBS 1982) |
| eau dans le chlore refroidi à 15 et 20 °C à 1 atm | 1.68, 2.31 % vol | 1.7 à 2.3 (BREF) |



