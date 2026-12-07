# Réacteur de déshydratation de l’éthanol

#### Réactions et vitesses

Sur alumine acide, l’éthanol se déshydrate en éthylène directement et par l’éther diéthylique, et de petites quantités d’acétaldéhyde, d’hydrogène, de butènes, d’éthane et de CO<sub>2</sub> se forment en chemin. Le bloc utilise les neuf vitesses en loi de puissance d’Ovchinnikova et al. \[1\], ajustées de 350 à 400 °C à 1.03 à 1.07 bar sur un catalyseur broyé :



\[
w_j = k_j \prod_i P_i^{n_{ij}}\,\beta_j,\qquad k_j = k_{0j}\exp\left(-\frac{E_j}{RT}\right)
\]


avec les pressions partielles en atm et $w_j$ en mol/(kg<sub>cat</sub> s).







|  | Réaction | Vitesse | $k_{0j}$ | $E_j$ (kJ/mol) |
|:---|:---|:---|:---|:---|
| R1 | $\ce{C2H5OH <=> C2H4 + H2O}$ | $k_1 P_E$ | 1.412e10 | 141.5 |
| R2 | $\ce{2 C2H5OH <=> (C2H5)2O + H2O}$ | $k_2 P_E^2$ | 7.434e9 | 125.1 |
| R3 | $\ce{(C2H5)2O -> 2 C2H4 + H2O}$ | $k_3 P_D$ | 1.587e4 | 52.1 |
| R4 | $\ce{C2H5OH -> CH3CHO + H2}$ | $k_4 P_E$ | 2.069e7 | 119.7 |
| R5 | $\ce{2 C2H4 -> C4H8}$ | $k_5 P_{C2}^2$ | 0.9027 | 63.6 |
| R6 | $\ce{(C2H5)2O -> C4H8 + H2O}$ | $k_6 P_D$ | 9.041e5 | 95.2 |
| R7 | $\ce{CH3CHO + 3 H2O -> 2 CO2 + 5 H2}$ | $k_7 P_A P_W^3$ | 0.0195 | 1.0 |
| R8 | $\ce{C2H4 + H2 -> C2H6}$ | $k_8 P_{C2} P_H$ | 0.2254 | 1.0 |
| R9 | $\ce{C3H7OH -> C3H6 + H2O}$ | $k_9 P_P$ | 1.331e9 | 120.0 |



Le facteur $\beta_j=(1+a_jP_P)/(1+b_jP_P)^2$, avec $a_j$ et $b_j$ de forme d’Arrhenius, décrit comment les propanols de l’huile de fusel inhibent chaque vitesse \[1\] ; il vaut 1 en leur absence. Le propylène se forme à partir du 1-propanol et de l’isopropanol avec les mêmes constantes. N’importe quel isomère du butène représente les butènes.

**Réversibilité :** R1 et R2 sont réversibles :


\[
w_1 = k_1\beta_1\left(P_E - \frac{P_{C2}P_W}{K_1}\right),\qquad
w_2 = k_2\beta_2\left(P_E^2 - \frac{P_DP_W}{K_2}\right)
\]


Les constantes d’équilibre proviennent des enthalpies de formation, des entropies et des capacités calorifiques de gaz parfait du NIST WebBook, ajustées de 450 à 900 K à 0.0007 près sur $\ln K$ (état standard à 1 bar) :


\[
\ln K_1 = 5.627532 - \frac{5195.3581}{T} + 1.604540\ln T - 1.444183\times10^{-3}\,T
\]




\[
\ln K_2 = -17.876046 + \frac{3362.6183}{T} + 2.284726\ln T - 1.255468\times10^{-3}\,T
\]


$K_1$ vaut 2869 à 450 °C, de sorte que la déshydratation en éthylène va jusqu’à son terme, tandis que $K_2$ vaut 2.5 et que l’éther reste près de son équilibre.

**Eau au-dessus de la plage d’ajustement :** R7 est d’ordre trois en eau, et les données ne vont que jusqu’à environ 0.6 atm d’eau. Au-dessus de cette pression, le bloc maintient le terme en eau à sa valeur à 0.6 atm. Si le cube était extrapolé, un lit dilué avec 3 kg de vapeur par kg d’éthanol à 8.6 bar transformerait la majeure partie de son éthylène en éthane par R7 et R8.

#### Facteur d’efficacité

Les vitesses sont intrinsèques, et un granulé commercial travaille sous contrôle de la diffusion interne. Chaque réactif $s$ reçoit un facteur d’efficacité issu d’un module de Thiele généralisé avec sa consommation totale, et toutes ses réactions le partagent, parce qu’elles voient toutes la même concentration appauvrie à l’intérieur du granulé :


\[
\phi_s = L_c\sqrt{\frac{n_s+1}{2}\,\frac{\rho_p\sum_j(-\nu_{sj})w_j}{D_{e,s}\,C_s}},\qquad
\eta_s = \frac{\tanh\phi_s}{\phi_s}
\]


$L_c$ est le volume du granulé rapporté à sa surface (sphère, cylindre ou anneau), $\rho_p$ la masse volumique du granulé, $C_s$ la concentration en surface et $n_s$ l’ordre pondéré par les vitesses. La diffusivité effective combine la diffusivité moléculaire de Fuller dans le mélange et la diffusivité de Knudsen dans des pores de diamètre $d_p$ :


\[
D_{e,s} = \frac{\varepsilon_p}{\tau}\left(\frac{1}{D_{m,s}} + \frac{1}{D_{K,s}}\right)^{-1},\qquad
D_{K,s} = \frac{d_p}{3}\sqrt{\frac{8RT}{\pi M_s}}
\]


Le facteur de perméabilité $\varepsilon_p/\tau$ vaut 0.2, comme dans le modèle de grains de \[1\]. Le diamètre de pore par défaut de 200 nm reproduit les conversions que \[1\] rapportent pour leur réacteur multitubulaire, et il représente les macropores entre les grains de l’alumine mise en forme. Avec un facteur par réaction au lieu d’un par réactif, la réaction lente de l’acétaldéhyde tournait à pleine vitesse alors que la diffusion limitait la déshydratation, et les sous-produits ressortaient dix fois trop élevés.

**Activité des sous-produits :** un facteur multiplie R4 à R8. Il vaut 1 pour la cinétique intrinsèque, et 0.45 par défaut, ce qui reproduit la sélectivité en éthylène de 98.1 % du réacteur multitubulaire de \[1\]. Les lits adiabatiques dilués à la vapeur à plusieurs bar demandent environ 0.1, ajusté sur l’exemple 13 de US 4,232,179 \[5\]. Un facteur d’activité du catalyseur multiplie toutes les vitesses, pour un lit plus avancé dans sa campagne.

#### Lit

Le bloc intègre un lit pseudo-homogène unidimensionnel sur sa longueur avec une méthode adaptative de Dormand-Prince :


\[
\frac{dF_i}{dz} = \rho_bA\sum_j\nu_{ij}\eta_jw_j,\qquad
\frac{dT}{dz} = \frac{\rho_bA\sum_j(-\Delta H_j)\eta_jw_j + q}{\sum_iF_iC_{p,i}}
\]


Les chaleurs de réaction proviennent des enthalpies de formation et des capacités calorifiques de gaz parfait du paquet de propriétés. La pression suit l’équation d’Ergun avec le diamètre d’une sphère de même rapport volume/surface. Dans les trois modes, $q$ est défini comme suit :

- **Lit adiabatique :** $q=0$.

- **Lit isotherme :** le lit reste à la température de l’alimentation, et le bloc rapporte la puissance.

- **Tubes chauffés :** $q = N_t U\pi d_t(T_m-T)$, avec le coefficient de paroi de Li et Finlayson (1977) côté lit ($h_wd_p/\lambda = 0.17Re^{0.79}$ pour les sphères, $0.16Re^{0.93}$ pour les cylindres et les anneaux) en série avec un coefficient côté calandre.

Le catalyseur est déterminé par sa masse, le WHSV (kg d’éthanol par kg de catalyseur et par heure) ou le LHSV (m<sup>3</sup> d’éthanol liquide à 20 °C par m<sup>3</sup> de lit et par heure), et le diamètre du lit donne la hauteur. Le lit intègre un gaz parfait, et la sortie est écrite avec un flash PH à $H_{out}=H_{in}+Q-\sum_i\Delta F_i\Delta_fH_i$, de sorte que le bilan énergétique du schéma de procédé du paquet boucle exactement.

Les résultats sont la conversion de l’éthanol, le rendement en éthylène, les sélectivités sur la base C<sub>2</sub>, la conversion des propanols, les températures de sortie, minimale et maximale, la puissance, le coefficient de paroi, la masse de catalyseur, le volume et la taille du lit, le WHSV et le LHSV, la perte de charge, le facteur d’efficacité de R1 à l’entrée et à la sortie, et l’écart à l’équilibre de l’éther. Une remarque avertit lorsque le lit fonctionne en dehors de 350 à 400 °C.

#### Vérifications







| Cas | Bloc | Référence |
|:---|:---|:---|
| PFR de laboratoire, 400 °C, 1.112 g : rendement en éthylène | 89.6 % | 88.5 % \[1\] |
| Idem, 0.3 % mol d’alcools en C3 : sélectivité en éthylène | 97.6 % | 97.6 % \[1\] |
| Réacteur multitubulaire, ligne 1 : conversion, rendement | 99.06, 97.20 % | 99.0, 97.2 % \[1\] |
| Réacteur multitubulaire, ligne 2 : conversion, rendement | 99.92, 97.87 % | 99.9, 98.0 % \[1\] |
| Tube pilote : conversion, sélectivité | 99.9, 98.1 % | 98.9, 98.6 % \[3, 4\] |
| US 4,232,179 exemple 13 : sortie | 357 °C | 360 °C \[5\] |
| US 4,232,179 exemple 16, réacteur 2 : sortie | 352 °C | 360 °C \[5\] |
| Train à quatre lits de 200 kt/an : conversion, rendement | 99.23, 98.26 % | 99.86, 98.49 % \[2\] |



Le tube pilote utilisait une autre alumine, qui réagit sur toute sa longueur, alors que l’alumine de \[1\] termine la réaction dans les premiers 0.2 m. Le bloc place donc le point froid au bon endroit (dans le premier cinquième du tube) mais le creuse de 28 K de plus. Chaque cas boucle ses bilans de matière, de carbone et d’énergie.

