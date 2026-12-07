# Paquet de propriétés Bayer Liquors

Le paquet est construit sur la base de coefficients d’activité de DWSIM. Il considère la liqueur comme de l’eau et des sels dissous (NaOH, aluminate de sodium, $\ce{Na2CO3}$, $\ce{Na2SO4}$, NaCl, oxalate de sodium et les sels organiques), et les minéraux, l’hydrate et l’alumine comme des solides.

#### Propriétés {#propriétés-.unnumbered}

- **Masse volumique :** l’eau plus les volumes molaires apparents de NaOH et de l’aluminate de sodium (règle de Young), ajustés sur les données de Königsberger et al. \[5\] et de Hnědkovský et al. \[6\]. Les autres sels de sodium prennent le volume de NaOH par mole de sodium.

- **Capacité calorifique :** la corrélation de Langa \[3\], d’après SysCAD.

- **Chaleurs de dissolution :** la table de NaOH du NBS \[4\] en fonction du rapport eau/sel, et les chaleurs de dissolution des autres sels. La chaleur de dissolution de $\ce{NaAlO2}$ dans NaOH dilué concorde avec Coulier et Tremaine \[7\] à 3 kJ/mol près.

- **Élévation du point d’ébullition et activité de l’eau :** Dewey \[3\], d’après SysCAD, sur la molalité des sels par kg d’eau libre. Une liqueur à T bout sous la pression de saturation de l’eau à T moins l’élévation du point d’ébullition.

- **Solubilité de la gibbsite :** l’alumine d’équilibre $A^{*}$ de Rosenberg et Healy \[8\], avec l’effet du carbonate, du chlorure, du sulfate et du carbone organique. Misra \[9\] est disponible comme vérification.

- **Solubilité de l’oxalate :** Beckham et Grocott \[10\], d’après SysCAD.

- **Viscosité :** la corrélation EMA avec le rapport d’Alexandrov pour la molalité caustique, et un facteur utilisateur.

#### À quoi s’attendre {#à-quoi-sattendre-3-.unnumbered}







| Vérification | Résultat | Source |
|:---|:--:|:--:|
| Masse volumique, 124 points | 2.4 kg/m<sup>3</sup> (écart quadratique) | \[5\] |
| Masse volumique jusqu’à 573 K | 4.7 kg/m<sup>3</sup> (écart quadratique) | \[6\] |
| Capacité calorifique, cinq liqueurs | à 0.001 kJ/(kg K) près | \[3\] |
| Solubilité de la gibbsite, colonne du modèle du Tableau 6 | à 0.4 g/L près | \[8\] |
| Solubilité de la gibbsite, 13 liqueurs mesurées | 1.0 g/L (écart quadratique ; article : 1.2) | \[8\] |
| Élévation du point d’ébullition du flash, 0.2 à 5 bar | à 0.02 K près de Dewey | \[3\] |



