# Électrolyseur à membrane

L’Électrolyseur à membrane (*Membrane Electrolyzer*) est la salle de cellules d’une usine chlore-alcali à membrane. La saumure alimente les compartiments anodiques et la soude caustique diluée (ou l’eau) les compartiments cathodiques de toutes les cellules ; le bloc renvoie le chlore, l’hydrogène, la saumure appauvrie et la soude caustique, et écrit la puissance en courant continu dans un courant d’énergie et la chaleur à apporter dans un autre.

**Courant :** Le flux d’électrons est le nombre d’électrolyseurs multiplié par le nombre de cellules par électrolyseur, par la surface de la membrane et par la densité de courant, divisé par la constante de Faraday. Lorsque la production de chlore est la charge, le bloc détermine le courant.

**Bilan matière :** À la cathode, l’eau donne de l’hydrogène et de l’hydroxyde. Le rendement en courant de la soude caustique est la part du courant que Na$^+$ transporte à travers la membrane, avec le nombre de transport d’eau en eau par Na$^+$. L’hydroxyde qui retraverse vers l’anolyte est neutralisé par le HCl de la saumure et par l’acide de la réaction secondaire anodique d’oxygène (2 $\ce{H2O}$ = $\ce{O2}$ + 4 $\ce{H+}$ + 4 e$^-$, une part du courant réglée par l’utilisateur) ; ce qui reste forme du chlorate jusqu’à la vitesse réglée puis de l’oxygène. L’oxygène dans le chlore est donc un résultat : 1.7 % vol sans acide et 0.76 % vol avec une saumure acidifiée à 96.5 % de rendement en courant, dans les plages du BREF de 1.5 à 2.0 et de 0.5 à 1.0 % vol.

**Tension :** Le mode par défaut est la droite du facteur k $V = U_0 + K j$, avec $U_0$ à 90 °C, 32 % de NaOH et 210 g/L de NaCl, corrigée par la variation de la tension réversible aux autres conditions. Le mode détaillé ajoute la tension réversible, les surtensions de Tafel des deux électrodes et les chutes ohmiques de la membrane et de la structure. La tension réversible utilise la tension standard CODATA (2.1883 V à 25 °C) et les activités du paquet, et elle inclut le sodium transporté à travers la membrane, qu’un brevet appelle le potentiel de membrane.

**Énergie :** Les deux compartiments sortent à une même température. En mode adiabatique, le bloc détermine la température à laquelle les sorties portent l’enthalpie d’entrée plus la puissance en courant continu ; avec une température fixée, il indique la chaleur à apporter. Il indique la tension thermoneutre (gaz secs et eau liquide), la chaleur de Joule et la chaleur emportée par la vapeur d’eau des gaz humides, l’énergie par tonne de chlore et de NaOH, en courant continu et alternatif.







| Salle de cellules bipolaires du BREF, Table 2.2, 6 kA/m<sup>2</sup>, 90 °C | Bloc | Référence |
|:---|:---|:---|
| tension de cellule | 3.19 V | 3.2 V |
| énergie en courant continu | 2500 kWh/t | 2600 kWh/t |
| énergie en courant alternatif (redresseur à 97 %) | 2577 kWh/t | 2279 à 3000, médiane 2573 |
| tension thermoneutre, gaz secs | 2.36 V | 2.31 V à 25 °C |
| tension détaillée à 3 kA/m<sup>2</sup> | 2.77 V | 2.70 à 2.77 V (US 8,535,509) |
| soude caustique, saumure appauvrie | 32.8 %, 198 g/L | 32 $\pm$ 1 %, 200 à 210 g/L |



