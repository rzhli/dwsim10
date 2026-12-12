# Vue d’ensemble

Les outils pour le ciment et la chaux modélisent une ligne de four de cimenterie par voie sèche et les fours à chaux qui cuisent le calcaire et la dolomie. Ils font partie de l’édition Patreon, pour les membres Premium, dans les interfaces classique et multiplateforme :

- les opérations unitaires **Préchauffeur à cyclones** (*Cyclone Preheater*), **Calcinateur** (*Calciner*), **Four rotatif** (*Rotary Kiln*) et **Refroidisseur à grille** (*Grate Cooler*) ;

- le **Four à chaux** (*Lime Kiln*) des outils pour la pâte et le papier, étendu au calcaire et à la dolomie ;

- dix composés supplémentaires, et de nouvelles capacités calorifiques de l’oxyde de calcium, du quartz et de l’hématite jusqu’à 1800 K ;

- une modification du flash de DWSIM, qui garde désormais les composés toujours solides dans la phase solide d’un mélange ;

- le cas *Dry-process cement clinker plant* de la Bibliothèque de cas (*Case Library*) et le tutoriel avancé sur une ligne de four de cimenterie.

Les quatre blocs de la ligne de four se trouvent sous *Alumine et minéraux* dans la palette, et ils fonctionnent avec n’importe quel paquet de propriétés (les cas utilisent Peng-Robinson), parce que les minéraux sont des composés toujours solides. Les blocs prennent toute chaleur de réaction dans les enthalpies de formation que DWSIM contient : l’enthalpie d’un état est l’enthalpie solide des solides et l’enthalpie de gaz parfait des gaz à partir de 25 °C, plus l’enthalpie de formation de chaque composé. Un combustible est n’importe quel composé avec C, H, O, N et S, comme le Petroleum Coke, avec son humidité sous forme d’eau et ses cendres sous forme d’oxydes ; son PCI provient aussi des enthalpies de formation.

#### Composés

Dix composés portant l’étiquette *Cement* sont fournis dans le dossier des composés supplémentaires. Les capacités calorifiques des minéraux ont été ajustées sur l’enthalpie tabulée $H(T)-H(298.15)$ de Robie et Hemingway (1995), de sorte que les chaleurs des transitions (quartz à 844 K, hématite à 950 K, polymorphes de la bélite) sont comprises dans l’enthalpie ; C3A et C4AF prennent la capacité calorifique de Hanein et al. (2020).







| Composé | Formule | $\Delta_f H$ (kJ/mol) | Erreur maximale sur $H(T)$ |
|:---|:---|:---|:---|
| Carbonate de calcium (calcaire) | $\ce{CaCO3}$ | -1207.4 | 0.41 % jusqu’à 1200 K |
| Carbonate de magnésium (magnésite) | $\ce{MgCO3}$ | -1113.3 | 0.34 % jusqu’à 1000 K |
| Carbonate de calcium et de magnésium (dolomie) | $\ce{CaMg(CO3)2}$ | -2324.5 | 0.22 % jusqu’à 1100 K |
| Oxyde de magnésium (périclase) | $\ce{MgO}$ | -601.6 | 0.77 % jusqu’à 1800 K |
| Silicate tricalcique (alite) | $\ce{Ca3SiO5}$ | -2933.1 | 0.53 % jusqu’à 1800 K |
| Silicate dicalcique (bélite) | $\ce{Ca2SiO4}$ | -2306.7 | 0.45 % jusqu’à 1700 K |
| Ferrite dicalcique | $\ce{Ca2Fe2O5}$ | -2138.3 | 1.00 % jusqu’à 1700 K |
| Aluminate tricalcique | $\ce{Ca3Al2O6}$ | -3587.8 | exact (Hanein) |
| Aluminoferrite tétracalcique | $\ce{Ca4Al2Fe2O10}$ | -5076.0 | exact (Hanein) |
| Petroleum Coke | C, H, S, O, N | +10.31 | d’après le PCI |



Le composé calcaire est distinct du *Calcium Carbonate (Calcite)* de la base de données d’électrolytes, qui contient une capacité calorifique constante. Le Petroleum Coke est la partie sèche sans cendres d’un coke vert de qualité four (Paula et al. 2010) ; son enthalpie de formation donne le PCI publié de 33974 kJ/kg tel que reçu. L’oxyde de calcium, le dioxyde de silicium (quartz) et l’oxyde de fer(III) (hématite) ont reçu des capacités calorifiques ajustées sur Robie et Hemingway jusqu’à 1800 K ; en dessous de 520 K, où les cas Bayer les utilisent, leurs enthalpies varient de moins de 0.5 %.

**Composés toujours solides dans un mélange :** avant cette version, un composé marqué comme toujours solide ne passait en phase solide que lorsqu’il était seul dans un courant. Dans un mélange avec des gaz, le flash le plaçait dans la phase liquide avec l’enthalpie du liquide, si bien qu’un courant de calcite, de C3S et d’azote chauffé à 1000 K sortait 3 % trop bas avec Peng-Robinson, 69 % trop bas avec la loi de Raoult et 60 % trop haut avec NRTL. Le flash traite désormais chaque composé toujours solide qu’un courant contient comme un solide forcé, et le même courant s’échauffe à 0.01 % près de la somme de ses composés dans les trois paquets. Les 162 exemples et les cas de la Bibliothèque de cas ont donné des résultats identiques avant et après la modification.







| Réaction ou grandeur à 25 °C | DWSIM | Référence |
|:---|:---|:---|
| $\ce{CaCO3 -> CaO + CO2}$ | 178.80 kJ/mol | 3.2 GJ/t CaO (BREF) |
| $\ce{CaMg(CO3)2 -> CaO + MgO + 2 CO2}$ | 300.79 kJ/mol | 300.8 (Robie et Hemingway) |
| $\ce{3 CaO + SiO2 -> C3S}$, $\ce{2 CaO + SiO2 -> C2S}$ | -117.13, -125.82 | -117.1, -125.8 |
| chaleur théorique du clinker CEMCAP, farine crue d’oxydes | 1782 kJ/kg | 1650 à 1800 (ECRA) |
| la même avec l’alumine issue de la kaolinite | 1859 kJ/kg |  |
| Petroleum Coke, PCI tel que reçu | 33974 kJ/kg | 33974 (Paula et al.) |



