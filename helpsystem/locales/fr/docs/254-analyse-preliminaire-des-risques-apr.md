# Analyse préliminaire des risques (APR)

#### Présentation {#présentation-2}

Une analyse préliminaire des risques (APR, PrHA en anglais) demande ce qui est stocké dans l’installation, comment cela peut s’échapper, et ce qu’il advient des personnes, des bâtiments et des équipements alentour lorsque cela se produit. Chaque ligne de son tableau est une hypothèse d’accident : une fuite d’une taille donnée à partir d’un équipement donné, avec ses causes, la façon dont les opérateurs la détectent, ses effets, sa fréquence, sa gravité et le risque que le couple donne. Les lignes directrices du CCPS \[1\] décrivent la méthode.

Une équipe d’APR renseigne habituellement les effets et les fréquences à partir de l’expérience. L’APR de DWSIM les calcule à partir du schéma de procédé. Elle prend l’inventaire et les conditions de chaque capacité et de chaque conduite dans la simulation, y ouvre les brèches standard, exécute les modèles de rejet et d’effet, et écrit le tableau à partir des résultats. Lorsque le schéma de procédé a un modèle d’installation 3D, DWSIM sait où se trouve chaque équipement, de sorte qu’il indique aussi quels bâtiments un effet atteint, quelles zones sont dangereuses, si l’eau d’incendie atteint chaque équipement, et si les personnes peuvent évacuer. La fenêtre 3D montre chacun de ces résultats sur l’installation. Tout ce que DWSIM propose est un brouillon : l’équipe lit le tableau, modifie ce avec quoi elle n’est pas d’accord et classe les recommandations.

L’APR fait partie de DWSIM Patreon, niveau 2 (Premium), dans l’interface Classic et dans l’interface multiplateforme. Une fois l’abonnement actif, le menu **Sécurité** (*Process Safety*) contient l’entrée **Analyse préliminaire des risques (APR)** (*Preliminary Hazard Analysis (PrHA)*). Un schéma de procédé contient une seule APR, qui est conservée dans le fichier de simulation. DWSIM conserve l’APR dans le schéma de procédé chaque fois que l’équipe la modifie, et **Enregistrer** (*Save*) en haut fait de même à la demande ; le fichier de simulation doit quand même être enregistré pour la conserver. La fenêtre et les textes que DWSIM écrit dans l’étude (les dangers, les causes, les effets et les recommandations) suivent la langue de l’interface.

#### La fenêtre

Les boutons du haut sont **Établir l’inventaire** (*Build the inventory*), **Enregistrer** (*Save*) et **Exporter vers Excel...** (*Export to Excel...*), et le bouton **Conseils** (*Hints*) à côté d’eux affiche et masque le panneau des conseils à droite des onglets (section [Conseils et revues](#sec:pha_hints)). La ligne grise au bas de la fenêtre indique où en est l’étude : les équipements, les hypothèses d’accident et combien d’entre elles tombent dans chaque catégorie de risque après les recommandations. Les onglets forment six groupes, dans l’ordre du travail (tableau [1](#tab:pha_tabs)). Lorsque cette section nomme un onglet, l’onglet se trouve dans son groupe.



<a id="tab:pha_tabs"></a>



| **Groupe** | **Onglets** | **Ce qu’ils contiennent** |
|:---|:---|:---|
| Unité | Inventaire, Zones, Données des composés | Ce que l’unité contient et où |
| Rejets et effets | Rejets, Effets, Bâtiments | Ce qui peut fuir, jusqu’où ses effets portent et quels bâtiments ils atteignent |
| Implantation | Plan d’implantation, Zones dangereuses, Implantation des bâtiments, Couverture incendie, Voies d’évacuation, Carte de risque | Les études qui dépendent de la position des équipements et des bâtiments, et la carte de risque de l’unité |
| Risque | Feuille de calcul PrHA, Matrice de risque, Contours de risque | Les hypothèses d’accident avec leur fréquence, leur gravité et leur risque, et le risque individuel et sociétal de l’unité |
| Santé au travail | Points et groupes de travail, Bruit, Produits chimiques, Chaleur, Vannes manuelles, Travail en hauteur, Inventaire des risques | L’exposition quotidienne des personnes qui travaillent dans l’unité |
| Paramètres |  | Les hypothèses de l’étude |

Tableau 1: Les groupes d’onglets de la fenêtre PrHA.



Lorsqu’un tableau de la fenêtre est plus large que la place dont il dispose, le tableau défile latéralement et garde les en-têtes de ses colonnes entiers. Sur un écran plus étroit que 1400 pixels, la fenêtre s’ouvre avec le panneau de conseils masqué, afin que les tableaux aient toute la largeur.

#### L’inventaire, les secteurs et les données des constituants

La fenêtre s’ouvre sur l’onglet **Inventaire** (*Inventory*). Lorsque l’étude est nouvelle, appuyez sur **Établir l’inventaire** (*Build the inventory*) : DWSIM lit le schéma de procédé, le découpe en équipements et exécute tous les modèles de l’étude. La ligne d’état en bas indique quand l’inventaire a été établi. Appuyez de nouveau sur le bouton chaque fois que le schéma de procédé ou le site 3D change, afin que l’APR suive les nouvelles conditions.

Le tableau a une ligne par équipement. Une capacité est un équipement, tout comme chaque conduite du modèle d’installation 3D qui en part. Pour chaque équipement, DWSIM donne son volume, le liquide et la vapeur qu’il contient, la part de ceux-ci qui est inflammable ou toxique, sa pression et sa température, l’énergie que la pression emmagasine et les dangers qu’il trouve. Si DWSIM doit estimer un volume (une conduite dont la longueur vient de l’implantation 3D, par exemple), il marque le volume d’un astérisque. Lorsque vous sélectionnez une ligne, le panneau en dessous explique chaque danger avec les chiffres de l’équipement, et le tableau à droite liste les composés de l’équipement et leur classe.



<a id="fig:pha_inventory"></a>
![L’onglet Inventaire de l’exemple : 12 équipements dans 2 secteurs contiennent 1945 kg, tous inflammables.](images/screens_pha/pha_00_inventory.png)

*Figure 1: L’onglet Inventaire de l’exemple : 12 équipements dans 2 secteurs contiennent 1945 kg, tous inflammables.*



L’onglet **Secteurs** (*Areas*) regroupe les équipements. Les secteurs sont les nœuds d’une étude HAZOP (section [§](255-etude-hazop.md#sec:hazop)) : si le schéma de procédé a une étude HAZOP, l’APR prend les nœuds de la première, et sinon elle prend les nœuds que DWSIM propose. La liste **Secteurs** de l’onglet Paramètres choisit une autre étude ou les nœuds proposés. Le tableau, le plan d’implantation et les voies d’évacuation utilisent les secteurs.

Les modèles d’effet ont besoin des limites d’inflammabilité, du point d’éclair et de la température d’auto-inflammation de chaque composé, et les modèles toxiques ont besoin des limites d’exposition et des constantes probit. L’onglet **Données des constituants** (*Compound data*) les montre avec leur source. Les valeurs proviennent de la table fournie avec DWSIM (NIOSH, EPA AEGL, DOE PAC et PubChem), et les probits proviennent du Green Book néerlandais \[2\]. La table laisse les ERPG de l’AIHA vides, parce que l’AIHA ne les met sous licence que pour un usage non commercial. Saisissez une valeur dans une cellule pour remplacer celle de la table pour ce schéma de procédé, et effacez la cellule pour retrouver la valeur de la table.

#### Rejets

L’onglet **Rejets** (*Releases*) ouvre les brèches standard dans chaque équipement : une petite fuite de 6.4 mm, une fuite moyenne de 25 mm, une grande fuite de 102 mm et la rupture (406 mm, ou le diamètre intérieur d’une conduite lorsqu’il est plus petit). Une capacité fuit par son ciel gazeux et par sa phase liquide, et une conduite fuit en un point. Pour chaque brèche, DWSIM donne la phase qui sort, le débit, la pression à la brèche lorsque l’écoulement est bloqué, l’inventaire qui peut s’échapper, la durée nécessaire, l’alimentation qui continue d’arriver et le type de rejet. Un gaz ou un fluide diphasique passe par la buse à équilibre homogène du paquet de propriétés, de sorte que le débit et le flash à la brèche proviennent de la même thermodynamique que le schéma de procédé. Un liquide suit Bernoulli avec sa charge statique, puis il se vaporise partiellement. Un rejet est instantané lorsqu’il libère 4536 kg en moins de 3 minutes (API RP 581 \[3\]).

La dernière colonne est la fréquence du rejet par an, tirée des tables du Purple Book néerlandais \[4\] : table 3.3 pour les capacités et table 3.7 pour les conduites. Le Purple Book ne donne pas de fréquence aux brèches moyennes et grandes d’une capacité, de sorte que ces lignes ont une fréquence de zéro. DWSIM calcule quand même leurs effets, mais ils ne comptent pas dans le risque et ne deviennent pas des lignes du tableau.

#### Effets

L’onglet **Effets** (*Effects*) suit chaque rejet dans chaque cas météorologique. Une inflammation immédiate donne un feu en jet (Chamberlain), un feu de nappe ou une boule de feu (Yellow Book \[5\]). Une inflammation différée brûle le nuage comme un feu éclair jusqu’à sa limite inférieure d’inflammabilité, et la partie du nuage comprise entre les limites explose (TNO multi-énergie). Si le fluide est toxique, le nuage atteint la limite toxique de son composé le plus dangereux. L’onglet Paramètres définit les cas météorologiques.

Pour chaque effet, le tableau donne le modèle, la taille de la flamme, de la nappe ou de la boule de feu, la masse qui y participe, les distances aux niveaux de l’ étude (37.5, 12.5 et 5 kW/m$^{2}$ pour la chaleur, 0.3, 0.1 et 0.03 bar pour la surpression, la LII et sa moitié pour le nuage), les distances à 1 % et 50 % de létalité, la gravité et la fréquence. La colonne **Notes** explique le résultat, par exemple pourquoi l’effet a sa gravité.



<a id="fig:pha_effects"></a>
![L’onglet Effets, avec la boule de feu de la grande fuite du ciel gazeux de V-100 sélectionnée.](images/screens_pha/pha_04b_effects_fireball.png)

*Figure 2: L’onglet Effets, avec la boule de feu de la grande fuite du ciel gazeux de V-100 sélectionnée.*



Choisissez une ligne et appuyez sur **Afficher en 3D** (*Show in 3D*), ou double-cliquez sur la ligne, pour voir l’ effet dans la fenêtre 3D. Si la fenêtre 3D n’est pas ouverte, DWSIM l’ouvre. La fenêtre dessine la flamme, la nappe, la boule de feu ou le nuage à l’équipement qui fuit, place des anneaux au sol aux niveaux de l’étude, et écrit le nom de l’effet au-dessus (figure [3](#fig:pha_3d_fireball)). L’effet reste dans la fenêtre jusqu’à ce que vous en affichiez un autre ou appuyiez sur **Effacer la vue 3D**. Un nuage dérive dans la direction que donne **Wind toward, in the 3D drawings** de l’onglet Paramètres, en degrés à partir de l’axe +X du modèle 3D et dans le sens antihoraire.



<a id="fig:pha_3d_fireball"></a>
![La boule de feu de la grande fuite de gaz de V-100 dans la fenêtre 3D, avec les anneaux de 37.5, 12.5 et 5 kW/m<span class="math inline">\(^{2}\)</span>.](images/screens_pha/pha_3d_fireball.jpg)

*Figure 3: La boule de feu de la grande fuite de gaz de V-100 dans la fenêtre 3D, avec les anneaux de 37.5, 12.5 et 5 kW/m<span class="math inline">\(^{2}\)</span>.*



#### Le site, les bâtiments et le plan d’implantation

L’APR place les effets dans l’installation avec le modèle d’installation 3D, que DWSIM construit à partir du schéma de procédé. Les bâtiments, les poteaux d’incendie, les points de rassemblement et la clôture proviennent du site de la fenêtre 3D, où la barre de construction les place. L’APR prend les effets à chaque bâtiment et son implantation, compte les lances de chaque Poteau d’incendie (*Fire Hydrant*), prend chaque Point de rassemblement (*Assembly Point*) comme point de rassemblement des voies d’évacuation, et prend la clôture comme limite du site et ses portails comme sorties. Une fois le site modifié, appuyez de nouveau sur **Établir l’inventaire** afin que l’étude le relise.

L’onglet **Bâtiments** (*Buildings*) liste, pour chaque bâtiment, chaque effet qui l’atteint, le pire en premier. Les colonnes donnent la fuite, l’effet, la météo, la distance entre la fuite et le bâtiment, l’effet au bâtiment (la chaleur, la surpression ou la concentration), la probabilité de décès des personnes à l’intérieur et à l’extérieur, et la probabilité de dommages importants au bâtiment lors d’une explosion.

L’onglet **Plan d’implantation** (*Plot plan*) dessine l’installation vue de dessus, avec les équipements et les conduites du modèle d’installation 3D ainsi que les bâtiments et la clôture du site. Les boutons en haut choisissent ce qu’il montre (tableau [2](#tab:pha_plot)), et **Enregistrer en PNG...** (*Save PNG...*) écrit l’image dans un fichier. Dans tous les modes, un bâtiment entouré de rouge est atteint avec 1 % de létalité ou de dommages importants.



<a id="tab:pha_plot"></a>



| **Bouton** | **Ce qu’il dessine** |
|:---|:---|
| Vue d’ensemble | La létalité de 1 % la plus éloignée de chaque équipement, sur toutes ses fuites qui ont une fréquence et tous les cas météorologiques |
| Effet choisi dans l’onglet Effets | Les niveaux et la létalité de 1 % de l’effet sélectionné dans l’onglet Effets |
| Zones ATEX | Les zones de la classification des zones dangereuses |
| Implantation des bâtiments | Les bâtiments colorés selon leur décision et la zone 1 d’API RP 753 |
| Couverture en eau d’incendie | La portée des poteaux d’incendie, des canons et des systèmes d’aspersion, et l’état de chaque équipement |
| Voies d’évacuation | Les itinéraires depuis chaque bâtiment et zone de procédé jusqu’au point de rassemblement |

Tableau 2: Les modes du plan d’implantation.





<a id="fig:pha_plot"></a>
![Le plan d’implantation d’un effet : la boule de feu de la grande fuite de gaz de V-100, avec les bâtiments et la clôture du site.](images/screens_pha/pha_06_plot_effect.png)

*Figure 4: Le plan d’implantation d’un effet : la boule de feu de la grande fuite de gaz de V-100, avec les bâtiments et la clôture du site.*



#### Zones ATEX

L’onglet **Zones ATEX** (*Hazardous areas*) classe l’installation selon IEC 60079-10-1 \[6\]. Les sources de rejet sont les brides, les raccords d’instruments, les tiges de vanne et les garnitures de chaque équipement, toutes de degré secondaire (une fuite qui ne se produit qu’en fonctionnement anormal). Pour chaque source, DWSIM prend la brèche de l’annexe B, calcule le débit de rejet du fluide aux conditions de l’équipement, puis le rejet caractéristique. La vitesse de ventilation de l’annexe C donne la dilution (élevée, moyenne ou faible), et la dilution et la disponibilité de la ventilation donnent la zone (annexe D). La courbe de la figure D.1 qui correspond au rejet (jet, diffusif ou gaz lourd) donne l’étendue de la zone. La colonne **Notes** explique les choix de la norme, et l’onglet Paramètres contient le coefficient de décharge, le coefficient de sécurité sur la LII, la disponibilité de la ventilation et si l’installation fait obstacle au vent.

**Afficher les zones en 3D** (*Show the zones in 3D*) dessine chaque zone 2 comme un volume jaune autour de sa source. La classification est une première proposition pour les plans de classification des zones. L’équipe vérifie encore la ventilation, le degré de chaque source et les zones qui se chevauchent, comme la norme le demande.

#### Implantation des bâtiments

L’onglet **Implantation des bâtiments** (*Building siting*) vérifie chaque bâtiment du site 3D par rapport à chaque scénario qui a une fréquence, comme l’exigent API RP 752 \[7\] (bâtiments permanents) et API RP 753 \[8\] (bâtiments portables). Pour chaque bâtiment, DWSIM détermine la pire surpression, la pire chaleur et la pire dose toxique, le risque individuel des personnes à l’intérieur par an, la perte potentielle de vies (PLL) du bâtiment, et une décision. La vulnérabilité au souffle provient des courbes d’API RP 752 (2003) et du CIA, comme AIGA 093/16 \[9\] les reproduit. Les critères sont ceux du HSE \[10\] : un risque individuel supérieur à $10^{-3}$ par an est intolérable, et inférieur à $10^{-6}$ par an il est largement acceptable. Entre les deux, le risque doit être réduit aussi bas que raisonnablement possible (ALARP).

Les premières colonnes décrivent chaque bâtiment, et vous pouvez les modifier : la construction (API B1, une remorque en bois, à API B5, un bâtiment résistant au souffle), si le bâtiment est portable, le nombre d’occupants, les heures par semaine d’occupation du bâtiment et les heures par semaine que chaque personne y passe. DWSIM propose des valeurs pour chaque type de bâtiment. La colonne **Motifs** (*Reasons*) explique chaque décision, et la colonne **Éloigner** (*Move away*) indique de combien le bâtiment devrait être plus éloigné de l’installation pour atteindre $10^{-6}$ par an.



<a id="fig:pha_siting"></a>
![L’onglet Implantation des bâtiments de l’exemple.](images/screens_pha/pha_08_siting.png)

*Figure 5: L’onglet Implantation des bâtiments de l’exemple.*



**Afficher les bâtiments en 3D** (*Show the buildings in 3D*) colore les bâtiments du site selon leur décision : vert lorsque le risque est acceptable, ambre pour ALARP, orange lorsque le bâtiment doit être renforcé, rouge lorsqu’il doit être déplacé, et gris lorsque le bâtiment n’est pas occupé. Chaque bâtiment porte une étiquette avec sa décision et son risque individuel.

#### Couverture en eau d’incendie

L’onglet **Couverture incendie** (*Fire coverage*) vérifie les poteaux d’incendie, les dévidoirs, les canons et les buses d’aspersion des réseaux d’eau d’incendie du schéma de procédé et les poteaux d’incendie de l’implantation 3D par rapport aux équipements et aux incendies de l’APR. Pour chaque équipement, DWSIM détermine la pire chaleur que les incendies des autres équipements et ses propres incendies lui apportent. Lorsque la chaleur dépasse le seuil de refroidissement, l’équipement a besoin d’eau de refroidissement sur sa surface. Lorsqu’elle dépasse 32 kW/m$^{2}$, les lances ne suffisent pas, et l’équipement a besoin d’un système fixe d’aspersion d’eau. DWSIM compte ensuite les lances des poteaux d’incendie et des canons qui atteignent l’équipement, selon le trajet réel du tuyau et avec la portée du jet.

Le tableau du milieu donne l’eau d’incendie de chaque incendie qui a une fréquence : le refroidissement de chaque équipement qu’il chauffe au-delà du seuil, plus les lances. Le plus grand est le besoin de conception de l’installation, et le tableau le met en évidence. Le dernier tableau liste les points de sortie que DWSIM suggère : un poteau d’incendie pour un équipement avec trop peu de lances, un canon là où les incendies sont trop chauds pour une équipe de lance, et un système d’aspersion pour un équipement qui a besoin d’un refroidissement fixe. **Afficher la couverture en 3D** (*Show the coverage in 3D*) dessine la portée de chaque poteau d’incendie comme un cercle bleu au sol et colore les équipements selon leur état.



<a id="fig:pha_coverage"></a>
![L’onglet Couverture incendie de l’exemple, avec l’eau d’incendie de chaque incendie et les points de sortie suggérés.](images/screens_pha/pha_09_coverage.png)

*Figure 6: L’onglet Couverture incendie de l’exemple, avec l’eau d’incendie de chaque incendie et les points de sortie suggérés.*



L’APR et le réseau d’eau d’incendie de l’installation, qui est un réseau de conduites de DWSIM, partagent leurs résultats par le schéma de procédé. **Envoyer au réseau incendie** (*Send to the fire network*) écrit dans le schéma de procédé les incendies de l’APR, les points de sortie que chaque incendie ouvre avec leurs débits, et les suggestions. Dans la fenêtre **Protection incendie** (*Fire Protection*) du réseau de conduites, **Plant from the 3D Model** dessine les secteurs de l’installation du modèle 3D dans le plan du réseau, **Add PrHA Suggestions** ajoute chaque point de sortie suggéré avec une nouvelle branche depuis le nœud le plus proche, et **Import PrHA Fires** transforme chaque incendie de l’APR en un scénario du réseau, avec les points de sortie de cet incendie ouverts aux débits dont il a besoin. Lorsque vous établissez de nouveau l’inventaire de l’APR après cela, la couverture compte les points de sortie du réseau et leurs débits résolus.

#### Cartographie feu et gaz

L’onglet **Feu et gaz** (*Fire and gas*) cartographie les détecteurs de gaz et de flamme de l’installation par rapport à ses rejets, d’après l’ISA TR84.00.07 \[35\]. **Démarrer la cartographie** (*Start the mapping*) attribue une zone graduée à chaque aire de l’inventaire qui contient un fluide inflammable ou toxique : le contour autour de ses équipements, 3 m au-delà, à la hauteur des rejets. Une zone reçoit le degré A lorsqu’une de ses conséquences est catastrophique, le degré B lorsqu’une conséquence est critique, et le degré C dans les autres cas, et une zone de degré A ou B a besoin de deux détecteurs pour agir (2ooN). Vous pouvez aussi donner à une zone le degré A\*, pour les aires dont le risque demande plus que le degré A ; le rapport technique demande alors aussi une analyse quantitative des risques. Le confinement d’une zone (élevé, modéré ou faible) fixe la taille de son nuage de gaz de conception, et il suit le degré tant que vous ne le fixez pas : les degrés A et A\* sont considérés comme fortement confinés, le degré B comme modérément confiné et le degré C comme ouvert. Lorsque vous modifiez le degré, le vote, la hauteur, le confinement ou le nuage toxique d’une zone, la zone reste telle que vous l’avez réglée, et **Revenir aux zones de DWSIM** (*Go back to DWSIM’s zones*) les propose de nouveau à partir des rejets.

Les détecteurs sont des détecteurs de gaz ponctuels pour un gaz inflammable ou toxique, des détecteurs de gaz à chemin ouvert et des détecteurs de flamme. Un détecteur ponctuel a une alarme basse et une alarme haute, en % LFL ou en ppm de son composé ; un détecteur à chemin ouvert les a en LFL$\cdot$m ; et un détecteur de flamme a son orientation, son cône de vision et la portée à laquelle il voit l’incendie de référence. Vous les ajoutez un par un, ou bien **Proposer des détecteurs** (*Propose detectors*) dispose des emplacements candidats dans chaque zone (une grille à la hauteur des rejets et du côté où va le gaz, des anneaux autour de chaque équipement, et des détecteurs de flamme aux coins et sur les côtés de la zone) et ajoute, un à la fois, le détecteur qui augmente le plus la couverture là où la zone est insuffisante. La proposition place les détecteurs de gaz ponctuels à au moins 1,5 m des équipements, parce qu’un détecteur placé sur une source de fuite a tendance à manquer le nuage qui s’en éloigne. Les propositions attendent en violet dans l’onglet **Détecteurs** (*Detectors*) jusqu’à ce que vous les acceptiez ou les rejetiez.

DWSIM donne deux couvertures pour chaque zone et chaque danger, avec le vote de la zone :

- **Couverture géographique :** la part du plan de la zone où un nuage de gaz du diamètre de conception de la zone ou un incendie de la taille de conception du degré de la zone serait vu. Le nuage de gaz de conception fait 5 m de large pour un confinement élevé, 7,5 m pour un confinement modéré et 10 m pour un confinement faible. Le nuage toxique de conception est aussi large que la distance entre le plus petit rejet toxique de la zone et la limite toxique, dans la météo la plus fréquente, à moins que vous ne saisissiez sa taille. Un détecteur ponctuel voit un nuage dont la sphère l’atteint. Un détecteur à chemin ouvert voit un nuage lorsque la corde du nuage le long de son faisceau atteint son alarme en LFL$\cdot$m, avec le nuage à sa LFL. Un détecteur de flamme voit un incendie dans son cône et dans sa portée, lorsque la ligne de vue est dégagée des équipements du modèle 3D de l’installation. Les incendies de conception sont des puissances rayonnées : 50 kW pour les degrés A\* et A, 100 kW pour le degré B et 250 kW pour le degré C. La portée d’un détecteur de flamme est sa portée nominale pour l’incendie d’essai de la FM 3260, un bac de n-heptane de 1 ft sur 1 ft qui rayonne environ 45 kW, et elle croît avec la racine carrée de la puissance rayonnée de l’incendie. Dans les degrés A\* et A, un détecteur doit aussi voir un incendie plus petit de 10 kW, qui déclenche l’alarme ; la colonne **Incendie d’alarme** (*Fire alarm*) donne cette couverture.

- **Couverture des scénarios :** la part de la fréquence des rejets de la zone que les détecteurs voient. DWSIM prend chaque rejet de l’inventaire avec chaque cas météorologique et chaque direction de la rose des vents. Un détecteur de gaz voit le rejet lorsque la concentration de son nuage au détecteur atteint l’alarme basse, et un détecteur à chemin ouvert le voit lorsque l’intégrale le long de son faisceau atteint cette alarme. Un détecteur de flamme voit un incendie en jet ou en nappe lorsqu’un point quelconque de sa flamme est en vue, dans la portée qui correspond à la puissance rayonnée de l’incendie.

- **Efficacité du FGS :** la couverture (la couverture des scénarios lorsque la zone a des rejets, sinon la couverture géographique) multipliée par la disponibilité de sécurité des fonctions FGS de la zone et par l’efficacité de leurs actions, que vous fixez pour chaque zone (99 % et 90 % par défaut). La colonne donne aussi la réduction du risque que cette efficacité permet, 1 / (1 $-$ efficacité). Si la couverture est inférieure à 90 %, la réduction du risque reste inférieure à 10, quelle que soit la disponibilité, et le résumé nomme ces zones.



<a id="fig:pha_firegas"></a>
![L’onglet Feu et gaz de l’exemple après l’acceptation des propositions : la couverture géographique et la couverture des scénarios de chaque zone.](images/screens_pha/pha_firegas_tab.png)

*Figure 7: L’onglet Feu et gaz de l’exemple après l’acceptation des propositions : la couverture géographique et la couverture des scénarios de chaque zone.*



L’onglet **Rejets non détectés** liste les rejets les plus fréquents que les détecteurs ne voient pas, avec la météo et le vent. **Afficher en 3D** dessine les zones, une carte du plan selon le nombre de détecteurs qui y voient un nuage de gaz, et chaque détecteur avec ce qu’il voit : la sphère du nuage de référence, le faisceau d’un détecteur à chemin ouvert ou le cône d’un détecteur de flamme. En mode édition (F3), vous faites glisser un détecteur dans la fenêtre 3D, et la PrHA le déplace et recalcule la couverture. La légende de la cartographie a aussi un bouton pour chaque type de détecteur : cliquez sur l’un d’eux, puis cliquez sur le sol à l’endroit où se trouve le détecteur. Les objectifs, les incendies de conception, les nuages de conception et les réglages de la cartographie se trouvent dans l’onglet **Objectifs et réglages**. Leurs valeurs par défaut viennent des exemples de l’ISA TR84.00.07 : les objectifs de l’annexe A.8, les incendies de conception du tableau 5 et les nuages de gaz du tableau 6. Le rapport technique laisse les valeurs finales au propriétaire de l’installation, donc définissez celles de votre entreprise. La fenêtre Rapport a une section **Cartographie feu et gaz**.



<a id="fig:pha_3d_firegas"></a>
![La cartographie feu et gaz dans la fenêtre 3D : les zones colorées selon la couverture gaz, les détecteurs de gaz avec leurs sphères et les détecteurs de flamme avec leurs cônes.](images/screens_pha/pha_3d_firegas.jpg)

*Figure 8: La cartographie feu et gaz dans la fenêtre 3D : les zones colorées selon la couverture gaz, les détecteurs de gaz avec leurs sphères et les détecteurs de flamme avec leurs cônes.*



Lorsque le panache d’une petite fuite est étroit, quelques détecteurs peuvent atteindre l’objectif géographique et ne voir qu’une petite part de ces fuites, parce que le nuage gaussien fait moins de 1 m de large à quelques mètres du rejet. La proposition s’arrête lorsqu’un détecteur de plus ajoute moins de 2 % à la couverture de la zone, et le message liste les zones qui restent sous leurs objectifs.

#### Voies d’évacuation

L’onglet **Voies d’évacuation** (*Escape routes*) fait marcher les personnes depuis chaque bâtiment occupé et chaque zone de procédé jusqu’aux points de rassemblement du site 3D. L’itinéraire contourne les équipements, les bâtiments et la clôture, et il quitte le site par les portails. DWSIM calcule l’itinéraire sans aucun danger, puis dans chaque zone de danger qui touche le poste ou son itinéraire : la chaleur d’un incendie supérieure à 4.73 kW/m$^{2}$ (la limite de la Norme API (*API Standard*) 521 \[11\] pour une personne qui évacue), une boule de feu, ou un nuage inflammable ou toxique dessiné avec le vent soufflant vers le poste. Les personnes marchent à 1.2 m/s après 60 s de temps de réaction. Chaque itinéraire se termine par un état (tableau [3](#tab:pha_escape)).



<a id="tab:pha_escape"></a>



| **État** | **Signification** |
|:---|:---|
| Dégagé | L’itinéraire ne touche aucune zone de danger |
| Détour | L’itinéraire contourne la zone, et la colonne Détour indique de combien il est plus long |
| Traverse la zone | Le seul itinéraire traverse la zone |
| Pas le temps de sortir | Les personnes commencent à l’intérieur de la zone et ont besoin de plus de temps pour la quitter que l’effet ne leur en laisse |
| Pas de point de rassemblement sûr | La zone couvre tous les points de rassemblement |
| Abri dans le bâtiment | Les personnes restent dans le bâtiment pendant qu’une boule de feu ou un nuage passe, et l’implantation des bâtiments compte leur risque |

Tableau 3: L’état d’une voie d’évacuation.



**Afficher les voies en 3D** (*Show the routes in 3D*) dessine les itinéraires sur le site : vert pour les itinéraires sans danger, orange pour les détours et rouge pour les itinéraires qui traversent une zone ou qui partent trop tard. Le bouton **Voies d’évacuation** (*Escape routes*) du plan d’implantation dessine les mêmes itinéraires vus de dessus (figure [9](#fig:pha_escape)).



<a id="fig:pha_escape"></a>
![Les voies d’évacuation de l’exemple sur le plan d’implantation.](images/screens_pha/pha_06_plot_escape.png)

*Figure 9: Les voies d’évacuation de l’exemple sur le plan d’implantation.*



#### Le tableau et la matrice de risque

L’onglet **Tableau de l’APR** (*PrHA worksheet*) a une ligne par hypothèse d’accident : chaque fuite de chaque équipement qui a une fréquence. DWSIM propose chaque colonne à partir des résultats des autres onglets (tableau [4](#tab:pha_columns)).



<a id="tab:pha_columns"></a>



| **Colonne** | **Ce que DWSIM y écrit** |
|:---|:---|
| Danger (hypothèse d’accident) | La brèche, le fluide, l’endroit d’où il fuit et le débit de rejet |
| Causes | Les causes typiques d’une brèche de cette taille, et la source de sa fréquence générique dans le Purple Book |
| Détection | Les instruments du schéma de procédé sur l’équipement qui verraient la fuite, l’opérateur de terrain, et les détecteurs de gaz là où ils sont installés |
| Effets | Les effets de la fuite avec leurs distances à 5 kW/m$^{2}$, à 1 % de létalité, à la moitié de la LII et à 0.03 bar |
| Fréquence, Gravité, Risque | La catégorie de fréquence de la fuite, la pire gravité de ses effets, et le risque que la matrice attribue au couple |
| Recommandations | Les mesures qui correspondent aux effets et aux bâtiments qu’ils atteignent |
| Fréquence après, Gravité après, Risque après | Le classement une fois les recommandations en place |

Tableau 4: Les colonnes du tableau de l’APR.





<a id="fig:pha_worksheet"></a>
![Le tableau de l’APR de l’exemple.](images/screens_pha/pha_11_worksheet.png)

*Figure 10: Le tableau de l’APR de l’exemple.*



Les propositions sont un brouillon. Saisissez du texte dans une cellule pour remplacer la proposition par le texte de l’équipe : les cellules qui contiennent encore une proposition l’affichent en bleu. Effacez une cellule pour retrouver la proposition. L’étude conserve ce que l’équipe écrit, et elle le conserve lorsque vous établissez de nouveau l’inventaire.

La matrice par défaut de l’étude a cinq catégories de fréquence et quatre catégories de gravité (tableau [5](#tab:pha_matrix)). Le risque est *Tolérable*, *Modéré* ou *Non tolérable*. Un risque tolérable conserve les barrières existantes, un risque modéré est réduit lorsque c’est faisable, et un risque non tolérable doit être réduit avant que l’installation ne fonctionne. Les bornes des catégories de fréquence se trouvent dans l’onglet Paramètres.



<a id="tab:pha_matrix"></a>



| **Fréquence** | **Par an** | **Gravité** | **Signification** |
|:---|:---|:---|:---|
| A, extrêmement rare | en dessous de $10^{-4}$ | I, négligeable | Il n’y a pas de blessures, et les dommages restent dans l’installation |
| B, rare | $10^{-4}$ à $10^{-3}$ | II, marginale | Blessures sans létalité (l’effet atteint des personnes en dessous de 1 % de létalité) |
| C, improbable | $10^{-3}$ à $10^{-2}$ | III, critique | Létalité de 1 % ou plus à l’intérieur du site |
| D, probable | $10^{-2}$ à $10^{-1}$ | IV, catastrophique | Létalité de 1 % ou plus au-delà de la limite du site ou dans un bâtiment occupé |
| E, fréquente | $10^{-1}$ ou plus |  |  |

Tableau 5: Les catégories de fréquence et de gravité de la matrice par défaut.



DWSIM ne peut pas savoir de combien chaque recommandation réduit la fréquence ou la gravité, de sorte que les colonnes *après* commencent avec les mêmes catégories que les colonnes d’avant. L’équipe les fixe une fois qu’elle accepte les recommandations. L’onglet **Matrice de risque** (*Risk matrix*) compte les hypothèses dans chaque cellule, avant et après les recommandations, et la légende en dessous donne les catégories.

#### Contours de risque et courbe F-N {#sec:pha_risk}

La feuille de travail classe chaque hypothèse d’accident séparément. L’onglet **Contours de risque** (*Risk contours*) du groupe **Risque** (*Risk*) additionne tous les scénarios, comme le fait une analyse quantitative des risques \[4, 12\]. Pour chaque lieu autour de l’installation, il somme la probabilité de décès d’une personne qui y reste en permanence sur toutes les fuites, toutes les issues et tous les cas météorologiques, ce qui donne le risque individuel par an. Un feu torche, un feu de nappe, une boule de feu et une explosion agissent autour de l’équipement. Un feu éclair et un nuage toxique se déplacent dans le sens du vent, donc leur risque en un lieu dépend de la fréquence à laquelle le vent souffle vers ce lieu, que donne la rose des vents des paramètres. DWSIM somme le risque sur une grille et trace les contours à chaque décade de $10^{-3}$ à $10^{-9}$ par an.

Le tableau à gauche de l’onglet donne le risque à la clôture et à chaque bâtiment : le risque du lieu d’une personne à l’extérieur, le risque de la personne pour les occupants d’un bâtiment tel que le compte l’implantation des bâtiments, le critère et la classe (non tolérable, réduire (ALARP) ou négligeable). Le tableau en dessous liste les personnes autour de l’installation : les bâtiments occupés du site, à l’intérieur, chaque zone de procédé, à l’extérieur, et les lieux que l’équipe ajoute, comme un village, une route ou un parking, avec leur position, leur rayon, leurs personnes, leur présence et l’indication qu’elles sont à l’intérieur ou non. Le graphique de droite est la courbe F-N, la fréquence par an d’un accident qui tue $N$ personnes ou plus, par rapport aux droites du risque sociétal non tolérable et négligeable, et le tableau en dessous liste les événements qui forment la courbe. DWSIM suit chaque effet jusqu’à une probabilité de décès d’un sur un million, donc un risque inférieur à la somme des fréquences multipliée par $10^{-6}$ ne peut pas être distingué de zéro, et les contours en dessous de cette résolution sont omis.



<a id="fig:pha_risk"></a>
![L’onglet Contours de risque de l’exemple : le risque à la clôture et aux bâtiments, les personnes autour de l’installation et la courbe F-N.](images/screens_pha/pha_15_risk.png)

*Figure 11: L’onglet Contours de risque de l’exemple : le risque à la clôture et aux bâtiments, les personnes autour de l’installation et la courbe F-N.*



**Afficher sur le plan d’implantation** (*Show on the plot plan*) trace les bandes de chaque décade avec les lignes de contour, la clôture et les lieux, et **Afficher les contours en 3D** (*Show the contours in 3D*) trace les mêmes bandes sur le sol de la fenêtre 3D (figure [12](#fig:pha_3d_risk)). Les paramètres du risque sont la rose des vents (la part du temps pendant laquelle le vent souffle de chacune des 8 directions), le nord du site 3D, la maille de la grille, le risque individuel pour le public ($10^{-5}$ non tolérable et $10^{-6}$ négligeable par an par défaut) et les droites F-N ($F = 10^{-3}/N^{2}$ et $F = 10^{-5}/N^{2}$ par défaut). Les valeurs par défaut des critères sont celles de la CETESB P4.261 \[12\] telles que les citent des sources secondaires, donc vérifiez-les par rapport à l’édition qui s’applique à l’installation.



<a id="fig:pha_3d_risk"></a>
![Les contours de risque individuel de l’exemple dans la fenêtre 3D.](images/screens_pha/pha_3d_risk.jpg)

*Figure 12: Les contours de risque individuel de l’exemple dans la fenêtre 3D.*



#### Intégrité et inspection {#sec:pha_integrity}

L’onglet **Intégrité** est une inspection basée sur le risque de l’installation, dans l’esprit de l’API RP 580 et de l’API RP 581. Il regroupe les lignes et les équipements en boucles de corrosion, place des points de mesure d’épaisseur sur eux, et calcule à partir des relevés la vitesse de corrosion, la durée de vie résiduelle, le risque sur une matrice 5x5 et la date de la prochaine inspection de chaque point. **Démarrer l’étude** propose les boucles et un point de mesure d’épaisseur sur chaque ligne du modèle 3D de l’installation et sur chaque virole d’une capacité, d’un réservoir, d’une colonne ou d’un échangeur.

- **Boucles de corrosion :** DWSIM examine dans chaque courant la présence d’eau libre, de CO2, d’H2S, d’oxygène et de chlorures, ainsi que sa plage de température (en dessous de 60 °C, de 60 à 260 °C, au-dessus de 260 °C). Une opération unitaire prend l’environnement de sa première entrée, et deux voisins partagent une boucle lorsque leurs environnements sont identiques. Une boucle reçoit de l’acier au carbone (de l’acier au carbone basse température en dessous de -29 °C, ou du 304L en dessous de -46 °C) et une surépaisseur de corrosion de 3 mm, ou de 1,5 mm lorsqu’elle est sèche ; l’équipe peut modifier les deux. **Proposer de nouveau les boucles** propose les boucles à partir des courants tels qu’ils sont maintenant, et vous pouvez les accepter ou les rejeter.

- **Mécanismes de dégradation :** la corrosion humide par le CO2, l’H2S et l’oxygène et la fissuration sous contrainte par les sulfures (NACE MR0175 / ISO 15156) pour les aciers au carbone et faiblement alliés, la corrosion sous contrainte par les chlorures des aciers inoxydables austénitiques au-dessus de 60 °C, la sulfuration à haute température au-dessus de 260 °C en présence d’H2S, la rupture fragile en dessous de la limite du matériau, une contrainte admissible réduite au-dessus de sa limite de température, et l’érosion au-dessus de la vitesse d’érosion de l’API RP 14E. La vitesse prédite de l’acier au carbone et de l’acier faiblement allié vient des modèles CO2, H2S et oxygène de l’extension Corrosion et entartrage, appliqués au courant le plus défavorable de la boucle, et l’équipe peut saisir sa propre vitesse pour la boucle.

- **Points de mesure d’épaisseur :** l’épaisseur nominale d’une ligne est sa paroi dans le modèle 3D, et celle d’une virole est la tôle immédiatement supérieure à l’épaisseur requise plus la surépaisseur de corrosion. L’épaisseur requise suit le calcul en pression de l’ASME B31.3 pour les tuyauteries et de l’ASME VIII UG-27 pour les viroles, à 1,1 fois la pression de service, avec un minimum structurel de 1,8 mm pour les tuyauteries et de 2,5 mm pour les viroles. Les relevés portent leur date, la personne qui les a faits et la méthode, et **Importer des relevés...** les lit dans un fichier texte qui contient un relevé par ligne (point ; date ; épaisseur en mm ; relevé par ; méthode).

- **Vitesses et durée de vie résiduelle :** la vitesse à long terme va du premier relevé (ou de l’épaisseur nominale et de la date de mise en service) jusqu’au dernier, et la vitesse à court terme va de l’avant-dernier relevé jusqu’au dernier (API 570). Un point prend la plus grande de ces vitesses et de la vitesse de sa boucle. Son épaisseur à la date de l’étude est le dernier relevé moins la vitesse multipliée par les années écoulées depuis, et sa durée de vie résiduelle est l’épaisseur au-dessus de l’épaisseur requise divisée par la vitesse.

- **Risque :** la catégorie de probabilité vient de la durée de vie résiduelle (catégorie 1 à partir de 20 ans, 2 à partir de 10, 3 à partir de 5, 4 à partir de 2, et 5 en dessous). Elle monte d’une catégorie lorsque le point n’a pas de relevés ou lorsque son dernier relevé est plus ancien que l’intervalle maximal, et elle est au moins de 3 lorsqu’il y a un mécanisme de fissuration. La catégorie de conséquence vient de l’aire où les rejets de l’équipement dans l’APR atteignent 1 % de létalité en extérieur, pondérée par leurs fréquences, de A (jusqu’à 100 ft$^2$, 9,3 m$^2$) à E (au-delà de 10000 ft$^2$, 929 m$^2$). La somme des deux catégories donne le niveau de risque : jusqu’à 4, il est faible, à 5 et 6 moyen, à 7 et 8 moyen-élevé, et à 9 et 10 élevé.

- **Plan d’inspection :** la prochaine inspection est la date du dernier relevé plus la plus petite valeur entre l’intervalle maximal du niveau de risque (10, 5, 3 et 1 ans) et la moitié de la durée de vie résiduelle (API 510, API 570). Un point sans relevés demande un relevé de référence, et un point qui est à son épaisseur requise ou en dessous demande une évaluation de l’aptitude au service (API 579-1) ou une réparation. La colonne **Méthode** propose la mesure d’épaisseur par ultrasons pour un amincissement général, le balayage par ultrasons ou la radiographie de profil pour un amincissement localisé, et le contrôle des soudures pour la fissuration.



<a id="fig:pha_integrity"></a>
![Les points de mesure d’épaisseur de l’exemple avec leurs vitesses, leurs durées de vie résiduelles, leur risque et leurs prochaines inspections, et les relevés de la virole de V-100.](images/screens_pha/integrity_points.png)

*Figure 13: Les points de mesure d’épaisseur de l’exemple avec leurs vitesses, leurs durées de vie résiduelles, leur risque et leurs prochaines inspections, et les relevés de la virole de V-100.*



**Afficher en 3D** dessine chaque boucle dans la couleur du risque de son point le plus défavorable, et chaque point de mesure d’épaisseur sous forme d’un repère que l’utilisateur peut faire glisser à sa place sur la tuyauterie. La fenêtre Rapport a la section **Intégrité et inspection**, l’assistant IA lit et modifie l’étude avec ses outils d’intégrité, et le tutoriel *Intégrité et inspection de l’installation* traite l’exemple pas à pas. Les bornes des catégories, les aires et les intervalles sont les valeurs par défaut de DWSIM, tirées de résumés publics de l’API 580/581, de l’API 510 et de l’API 570, et l’onglet **Paramètres** de l’étude permet à l’équipe d’indiquer les siennes ; la probabilité est une échelle semi-quantitative fondée sur la durée de vie résiduelle, et elle ne remplace pas les facteurs de dommage de l’API 581.

#### Santé au travail {#sec:pha_health}

Les accidents sont des événements rares. Les personnes qui conduisent l’installation rencontrent aussi ses agents tous les jours, à petites doses : le bruit des vannes et des machines, les vapeurs qui fuient des raccords, la chaleur des équipements chauds et l’effort de manœuvre des vannes manuelles. Le groupe **Santé au travail** (*Occupational health*) de la fenêtre estime ces expositions à partir du même schéma de procédé, du même modèle 3D de l’installation et du même site. Les résultats sont des estimations issues de modèles, qui servent à planifier les mesurages et les mesures de maîtrise, et ils ne remplacent pas les mesurages qu’exigent les normes.

##### Les normes de l’étude

Le paramètre **Santé au travail : normes appliquées et citées** (*Occupational health: standards applied and cited*) choisit les normes que les onglets appliquent et citent (tableau [6](#tab:pha_frames)). Une nouvelle étude prend le référentiel Brésil lorsque l’interface est en portugais du Brésil, et le référentiel International dans les autres langues. La physique du bruit, de la dispersion et de la chaleur ne change pas avec le référentiel, et seuls les critères, les noms et les citations changent.



<a id="tab:pha_frames"></a>



| **Référentiel** | **Bruit** | **Chaleur** | **Inventaire et carte** |
|:---|:---|:---|:---|
| Brésil | NR-15 Anexo 1 ($q=5$) et NHO-01 ($q=3$) \[15, 17\] | IBUTG de la NHO-06, NR-15 Anexo 3 et valeur d’action de la NR-09 \[15, 16, 18\] | Inventaire du PGR de la NR-1, carte des risques de la NR-5 \[24, 25\] |
| International | 85 dB(A), $q=3$ (TLV de l’ACGIH, ISO 9612) \[26\] | WBGT de l’ISO 7243, TLV de l’ACGIH \[19, 26\] | Inventaire des risques de l’ISO 45001 \[27\] |
| États-Unis | PEL de l’OSHA ($q=5$) et REL du NIOSH ($q=3$) | WBGT de l’ISO 7243, REL du NIOSH \[19\] | Inventaire des risques de l’ISO 45001 \[27\] |

Tableau 6: Les référentiels de normes de l’étude de santé au travail.



##### Postes de travail et groupes d’exposition

Un poste de travail est un lieu où des personnes passent du temps, et un groupe d’exposition homogène est un ensemble de travailleurs qui ont les mêmes tâches, donc la même exposition. Chaque groupe a une base, où il passe le temps que ses tâches laissent libre, et ses tâches : un séjour à un point ou une ronde sur plusieurs points, avec les minutes à chaque point, le nombre de fois par poste et le nombre de postes d’intervalle. Une tâche peut ouvrir le procédé (prélèvement, purge, changement de filtre, raclage, maintenance ou chargement) et a une activité, du repos au travail très lourd. **Proposer à partir de l’installation** (*Propose from the plant*), dans l’onglet **Postes de travail et groupes** (*Work points and groups*), ajoute un point dans chaque bâtiment occupé du site et à côté de chaque équipement qu’une personne visite, le groupe des opérateurs de la salle de contrôle et le groupe des opérateurs extérieurs, qui font le tour des équipements deux fois par poste. Si l’on clique de nouveau sur le bouton, DWSIM ajoute seulement ce qui manque, et les points que l’équipe a supprimés ou déplacés restent tels que l’équipe les a laissés.

L’onglet **Données des constituants** (*Compound data*) contient les valeurs limites d’exposition professionnelle qu’utilise l’exposition aux agents chimiques : la NR-15 Anexo 11, le REL du NIOSH et le PEL de l’OSHA. Les TLV de l’ACGIH sont protégées par le droit d’auteur de l’ACGIH, donc DWSIM ne les fournit pas, et l’équipe peut les saisir.

##### Bruit

L’onglet **Bruit** (*Noise*) calcule la puissance acoustique des vannes de régulation du schéma de procédé avec l’IEC 60534-8-3 pour le gaz et l’IEC 60534-8-4 pour le liquide \[13, 14\], des pompes, des compresseurs et des détendeurs selon leur puissance (Bies et Hansen), et des aéroréfrigérants selon la vitesse en bout de pale de leur ventilateur. Ensuite, il propage le son jusqu’au sol avec l’ISO 9613-2 \[20\], par octaves de 63 Hz à 8 kHz, en tenant compte de la distance, de l’absorption de l’air, du sol et de l’effet d’écran des grands équipements et des bâtiments. L’équipe peut saisir la puissance acoustique du fabricant, écarter une source, ou ajouter une source que DWSIM ne modélise pas, comme une torche ou un four. La dose journalière de chaque groupe suit son poste un jour où toutes les tâches ont lieu, par rapport aux critères du référentiel, et la valeur d’action est une dose de 50 %. Le plan d’implantation et la fenêtre 3D tracent la carte de bruit par bandes de 5 dB(A).



<a id="fig:pha_noise"></a>
![L’onglet Bruit de l’exemple : les sources, la dose journalière des groupes et le niveau aux postes de travail.](images/screens_pha/pha_17_noise.png)

*Figure 14: L’onglet Bruit de l’exemple : les sources, la dose journalière des groupes et le niveau aux postes de travail.*



##### Agents chimiques

L’onglet **Agents chimiques** (*Chemicals*) estime les émissions fugitives de chaque équipement à partir de ses raccords (vannes, garnitures de pompes et de compresseurs, soupapes de sûreté, raccords, lignes à extrémité ouverte et raccords de prélèvement), de leur service et des facteurs d’émission moyens de l’EPA-453/R-95-017 \[21\]. Il les disperse jusqu’aux postes de travail à l’extérieur avec un panache gaussien, dans la météo qui a le vent le plus faible et la pire direction pour chaque point, et à l’intérieur d’un bâtiment qui abrite des équipements avec un volume parfaitement mélangé. Une tâche qui ouvre le procédé ajoute son pic dans le champ proche du travailleur, selon le modèle à deux zones de l’AIHA. L’exposition d’un groupe est sa moyenne pondérée dans le temps sur le poste avec ses pics de 15 minutes, et lorsqu’un poste dure plus de 8 heures, la limite est abaissée selon Brief et Scala. Pour un mélange, DWSIM additionne le rapport de chaque constituant à sa limite. Le verdict compare l’exposition aux limites du référentiel : au-dessus de la limite, au-dessus de la valeur d’action (la moitié de la limite) ou en dessous de celle-ci.

##### Chaleur

L’onglet **Chaleur** (*Heat*) trouve les surfaces chaudes du modèle 3D de l’installation, à plus de 5 °C au-dessus de l’air, avec leur calorifuge, et calcule à chaque poste de travail la température de l’air, la température moyenne de rayonnement, la température de globe (ISO 7726) et la température humide naturelle (Liljegren et al.), et en déduit le WBGT \[19\]. Un point à l’extérieur reçoit le soleil si les paramètres donnent l’éclairement solaire, et un point dans un bâtiment qui abrite des équipements chauds prend son air plus chaud. Les limites se rapportent à l’heure la plus chaude du travail, donc DWSIM prend les 60 minutes du poste de chaque groupe qui sont les plus au-dessus de la limite de leur propre activité, et compare leur WBGT moyen et leur métabolisme $M$ (en W) à la limite, $56.7 - 11.5\log_{10}M$, et à la valeur d’action, $59.9 - 14.1\log_{10}M$. Ce sont les valeurs de la NR-15 Anexo 3 et de la NR-09, de la TLV et de la limite d’action de l’ACGIH, et du REL et du RAL du NIOSH, donc elles sont les mêmes dans les trois référentiels.



<a id="fig:pha_heat"></a>
![L’onglet Chaleur de l’exemple : la surface chaude, l’heure la plus chaude de chaque groupe et l’ambiance thermique aux postes de travail.](images/screens_pha/pha_19_heat.png)

*Figure 15: L’onglet Chaleur de l’exemple : la surface chaude, l’heure la plus chaude de chaque groupe et l’ambiance thermique aux postes de travail.*



##### Vannes manuelles

L’onglet **Vannes manuelles** (*Manual valves*) vérifie les vannes manuelles du modèle 3D de l’installation selon l’ABS Guide for Ergonomic Notations \[22\] et l’EN 12570 \[23\]. Pour chaque vanne, DWSIM trouve la surface sur laquelle se tient l’opérateur, le sol ou une plate-forme à moins de 600 mm de la vanne, et indique si l’opérateur doit l’atteindre par-dessus un garde-corps. Il compare la hauteur du volant ou du levier au-dessus de cette surface aux plages de la catégorie de la vanne, et l’effort à la jante à 450 N pour décoller la vanne et à l’effort de manœuvre de l’EN 12570. L’effort vient d’une estimation de criblage du couple à partir de la pression sur la vanne fermée, jusqu’à ce que l’équipe saisisse la valeur du fabricant. Le verdict est *à modifier* (*needs a change*), *à améliorer* (*should be improved*) ou *correcte* (*fine*), et les constats indiquent ce qui corrige la vanne.

Lorsque le drainage de l’unité est dessiné dans la fenêtre 3D, ses vannes de purge sont des vannes manuelles comme les autres. Une purge est ouverte rarement, pour la maintenance, si bien que ses vannes sont de catégorie 3. La première vanne de chaque purge indique aussi ce que la purge reçoit et où elle va. Un fluide qui brûle ou qui empoisonne envoyé à un entonnoir ouvert, et une purge dangereuse au-dessus de la pression du double bloc avec une seule vanne, nécessitent une modification, parce que la purge fermée et deux vannes en série sont la pratique habituelle. Une purge plus chaude que 60 °C doit être améliorée, parce que le fluide brûle la peau qu’il éclabousse (ISO 13732-1 \[32\]): l’opérateur a besoin de gants et d’un écran facial, ou la purge a besoin d’un refroidisseur.

Une purge plus froide que 0 °C devrait être améliorée, car la vanne et sa ligne givrent et le froid brûle la peau (ISO 13732-3 \[33\]) : l’opérateur a besoin de gants isolants et d’un écran facial. Une purge plus froide que $-29$ °C a besoin d’une modification, car l’acier au carbone d’un réseau de purge ordinaire devient fragile sous la limite que l’ASME B31.3 \[34\] fixe pour lui sans essais de résilience. Une telle purge a besoin d’un ballon de purge froide ou d’un vaporiseur, ou de réchauffer le récipient avant de le purger.

##### Travail en hauteur

L’onglet **Travail en hauteur** (*Work at height*) liste les plateformes, les échelles et les escaliers du modèle 3D de l’unité: les anneaux des grands récipients, les plateformes que DWSIM ajoute aux vannes situées à plus de 1.83 m, et les accès que l’utilisateur dessine, accepte à partir d’une proposition, ou trouve dans un modèle importé ou dans un nuage de points. La colonne Source indique d’où vient chaque endroit. Une plateforme où une chute dépasse 0.5 m a besoin d’un garde-corps à 1.1 m, d’une lisse intermédiaire et d’une plinthe (ISO 14122-3 \[29\]). Une échelle qui monte à plus de 3 m a besoin d’une crinoline ou d’un système antichute, et au-delà de 10 m elle monte en volées décalées de 6 m au plus (ISO 14122-4). Un escalier a une pente de 20 à 45 degrés et une largeur d’au moins 600 mm. Une vanne qui sert à réguler est manœuvrée souvent, si bien qu’elle est mieux atteinte par un escalier que par une échelle (ISO 14122-1). Le travail à un endroit situé à plus de 2 m est du travail en hauteur selon la NR-35 \[30\]. Le temps pour atteindre un endroit, et chaque vanne manuelle, est une valeur de dimensionnement préliminaire: une marche depuis la salle de contrôle le long d’un parcours plus long de 30 % que la ligne droite, 5 s pour prendre une échelle, et une montée de 0.25 m/s sur une échelle ou de 0.35 m/s sur un escalier.

Lorsque le système de décharge de l’unité est dessiné, la colonne Torche (*Flare*) donne le rayonnement de sa torche élevée en chaque endroit pendant qu’elle brûle la décharge maximale, par l’approche simple d’API 521 \[31\]: 20 % de la chaleur du gaz rayonne depuis un point situé au bout de la cheminée, sans vent et sans soleil. Les personnes peuvent rester là où le rayonnement atteint 1.58 kW/m$^2$, agir pendant 2 à 3 minutes jusqu’à 4.73 kW/m$^2$, et agir pendant 30 s au plus jusqu’à 6.31 kW/m$^2$, si bien qu’un endroit au-dessus de 4.73 kW/m$^2$ nécessite une modification et qu’un endroit au-dessus de 1.58 kW/m$^2$ doit être amélioré. Une torche au sol fermée garde sa flamme à l’intérieur de son enveloppe, si bien que l’étude ne compte pas son rayonnement. Un évent d’une soupape de décharge à l’atmosphère se termine 3 m au-dessus des plateformes situées à moins de 15 m, et une plateforme qui ne respecte pas cette règle nécessite une modification.

##### L’inventaire des risques

L’onglet **Inventaire des risques** (*Risk inventory*) (**Inventaire du PGR** dans le cadre brésilien) réunit les résultats des autres onglets dans un seul inventaire: pour chaque groupe, son bruit, sa chaleur, chaque composé qu’il respire, leur mélange, les vannes manuelles, le travail en hauteur, les purges et le rayonnement de la torche lorsque le groupe travaille dans l’unité, avec la source, le dommage possible et l’exposition par rapport à sa limite. DWSIM évalue la probabilité de 1 à 4 à partir du rapport de l’exposition à la limite, selon les catégories d’exposition de la stratégie de l’AIHA \[28\], et la gravité de 1 à 4 à partir du dommage de l’agent, selon les niveaux d’effet sur la santé de la même stratégie. Le niveau est leur produit: faible jusqu’à 3, modéré jusqu’à 6, élevé jusqu’à 9 et critique à partir de 12. L’équipe saisit ses propres évaluations là où celles de DWSIM ne s’appliquent pas, les mesures de maîtrise en place et l’action du plan, et l’étude ne conserve que ce que l’équipe a saisi, si bien que l’inventaire suit chaque modification des autres onglets.



<a id="fig:pha_pgr"></a>
![L’inventaire des risques de l’exemple, avec sa matrice de probabilité et de gravité.](images/screens_pha/pha_21_pgr.png)

*Figure 16: L’inventaire des risques de l’exemple, avec sa matrice de probabilité et de gravité.*



#### La carte des risques {#sec:pha_riskmap}

Une carte des risques est un dessin de l’installation avec un cercle à chaque endroit où des personnes rencontrent un risque, affiché à l’entrée de chaque zone. Ses couleurs viennent de la Portaria 25/1994 de la NR-5 \[25\] : vert pour les risques physiques, rouge pour les chimiques, marron pour les biologiques, jaune pour les ergonomiques et bleu pour les risques d’accident. Chaque cercle est petit, moyen ou grand selon la gravité du risque, et les risques d’un même endroit et d’une même taille partagent un cercle divisé en secteurs. L’onglet **Carte des risques** (*Risk map*) du groupe **Implantation** (*Layout*) (**Carte des risques (NR-5)** (*Risk map (NR-5)*) dans le référentiel Brésil) propose les risques à partir de ce que l’étude contient déjà : les sources de bruit, les surfaces chaudes et froides, les constituants toxiques et corrosifs des équipements, l’exposition aux postes de travail, les vannes manuelles, l’incendie et l’explosion de chaque équipement qui contient des matières inflammables, la pression de chaque ballon selon son équivalent TNT, les machines tournantes, les équipements de plus de 4 m de haut, et la salle de contrôle, l’entrepôt, l’atelier, la sous-station et l’entrée du site. Le comité de sécurité (la CIPA au Brésil) revoit la carte : il modifie la taille ou le texte d’un risque, met de côté ceux qui ne s’appliquent pas et ajoute les siens.



<a id="fig:pha_riskmap"></a>
![L’onglet Carte des risques de l’exemple : les 10 risques que DWSIM propose à 6 endroits.](images/screens_pha/pha_22_risk_map.png)

*Figure 17: L’onglet Carte des risques de l’exemple : les 10 risques que DWSIM propose à 6 endroits.*



**Afficher sur le plan d’implantation** (*Show on the plot plan*) trace les cercles sous chaque endroit, et **Afficher en 3D** (*Show in 3D*) trace un anneau sur le sol pour chaque risque dans la couleur de son groupe (figure [18](#fig:pha_3d_riskmap)). **Enregistrer l’affiche...** (*Save the poster...*) écrit la carte sur des pages A3 au format paysage, en PDF ou en PNG, avec le plan et le tableau des risques (figure [19](#fig:pha_poster)). **Cartouche du document...** (*Document form...*), à côté de **Exporter vers Excel...**, choisit le cartouche du classeur et de l’affiche, Petrobras N-381 ou ISO 7200, et en remplit les champs (section [Cartouches des documents](247-plans-avec-cadcraft.md#sec:document_forms)).



<a id="fig:pha_3d_riskmap"></a>
![La carte des risques de l’exemple dans la fenêtre 3D.](images/screens_pha/pha_3d_risk_map.jpg)

*Figure 18: La carte des risques de l’exemple dans la fenêtre 3D.*





<a id="fig:pha_poster"></a>
![L’affiche de la carte des risques de l’exemple, sur une page A3.](images/screens_pha/pha_22b_poster.png)

*Figure 19: L’affiche de la carte des risques de l’exemple, sur une page A3.*



#### Paramètres et export

L’onglet **Paramètres** (*Settings*) contient toutes les hypothèses de l’étude : les températures qui rendent une surface chaude ou froide, le critère toxique, les secteurs, les diamètres des brèches, les coefficients de décharge, les cas météorologiques, la température et l’humidité ambiantes, la hauteur du rejet, les niveaux de rayonnement thermique et de surpression, l’indice de violence de l’explosion, la profondeur d’une nappe sans cuvette de rétention, le rejet le plus long et l’exposition la plus longue, les renouvellements d’air d’un bâtiment, les limites du site, la direction du vent des dessins 3D, et les bornes des catégories de fréquence. Plus bas se trouvent les paramètres des zones ATEX, de l’implantation des bâtiments, de l’eau d’incendie, des voies d’évacuation, des contours de risque et de l’étude de santé au travail. Cliquez sur **Appliquer et recalculer** (*Apply and build again*) pour exécuter l’étude avec les nouvelles valeurs.

**Exporter vers Excel...** (*Export to Excel...*) écrit toute l’étude dans un classeur, avec une feuille pour chaque partie : l’inventaire, les secteurs, les constituants par équipement, les données des constituants, les rejets, les effets et leurs zones, les bâtiments, le tableau de l’APR, la matrice de risque, les zones ATEX, l’implantation des bâtiments et ses contributions, la couverture incendie, la demande en eau d’incendie, les voies d’évacuation et les sorties suggérées, le risque individuel, la population et la courbe F-N, les sources et les doses de bruit, les sources et l’exposition chimiques, les sources de chaleur et la contrainte thermique, les vannes manuelles, l’inventaire des risques et la carte des risques. Lorsque l’étude contient des éléments de l’assistant IA, le classeur les liste dans une feuille **Éléments assistés par l’AI** (*AI-assisted items*).

La fenêtre Rapport (*Report*) du menu Résultats (*Results*) contient une section pour chaque partie de l’étude qui a un résultat : **Risque quantitatif** (*Quantitative risk*), **Bruit au travail** (*Occupational noise*), **Exposition professionnelle aux agents chimiques** (*Occupational chemical exposure*), **Contrainte thermique professionnelle** (*Occupational heat stress*), **Ergonomie des vannes manuelles** (*Ergonomics of the manual valves*), **Inventaire des risques professionnels** (*Occupational risk inventory*) et **Carte des risques de l’installation** (*Risk map of the plant*), chacune avec son plan d’implantation, ses tableaux et sa méthode.

#### Conseils et revues {#sec:pha_hints}

La fenêtre de l’APR a le même panneau de **Conseils** (*Hints*) que la fenêtre HAZOP (section [Conseils et revues](255-etude-hazop.md#sec:hazop_hints)). Lorsqu’une ligne du tableau ou un bâtiment de l’implantation a des conseils ouverts, une ampoule apparaît dans l’en-tête de sa ligne : jaune pour une information, orange lorsque l’un des conseils est un avertissement. Le panneau montre les conseils de la ligne sélectionnée dans l’onglet Tableau de l’APR et du bâtiment sélectionné dans l’onglet Implantation des bâtiments, et dans les autres onglets il montre les conseils de toute l’étude. Le bouton **Conseils** en haut compte les conseils ouverts.

Les vérifications de DWSIM trouvent un bâtiment occupé que l’implantation demande de renforcer ou de déplacer alors que les recommandations du tableau ne le nomment pas, chaque point de rassemblement à l’intérieur de la zone de danger d’un scénario, un plus grand incendie qui a besoin de plus d’eau que les points de sortie d’incendie n’en donnent, des catégories après les recommandations qui sont pires qu’avant ou plus basses sans note, une ligne de la plus haute gravité sans recommandation qui isole l’inventaire, des catégories de l’équipe écartées de deux crans ou plus de celles de DWSIM, et des recommandations HAZOP pour un nœud que ses lignes d’APR ne mentionnent pas. **Mettre de côté** (*Set aside*) écarte un constat que l’équipe a pesé, et **Afficher la ligne** (*Show the row*) va à la ligne ou au bâtiment du conseil.

Les boutons sous le panneau envoient une demande à l’assistant IA de DWSIM sur ce qui est sélectionné : **Revoir cette hypothèse** (*Review this hypothesis*) (ou **Revoir ce bâtiment**, **Revoir l’étude** (*Review the study*)), **Que manque-t-il?** (*What’s missing?*) et **Contester les catégories** (*Challenge the categories*). L’assistant écrit ses points dans le panneau sous forme de conseils, chacun avec ses preuves. Un conseil de l’assistant sur une ligne peut porter une modification de celle-ci : du texte que DWSIM ajoute aux causes, à la détection, aux recommandations ou aux notes, et les catégories qu’il fixe. DWSIM écrit la modification dans la ligne uniquement lorsque l’équipe appuie sur **Accepter la modification**.



<a id="fig:pha_hints"></a>
![Le conseil de l’hypothèse 3 de l’exemple : une ligne de gravité IV sans recommandation qui isole l’inventaire.](images/screens_pha/pha_14_hints.png)

*Figure 20: Le conseil de l’hypothèse 3 de l’exemple : une ligne de gravité IV sans recommandation qui isole l’inventaire.*



#### Exemple : l’installation de séparation à deux étages {#exemple-linstallation-de-séparation-à-deux-étages}

L’exemple est l’installation de séparation à deux étages de l’étude HAZOP (section [§](255-etude-hazop.md#sec:hazop)) : l’alimentation à 30 bar va à V-100, et son liquide passe par LV-100 vers V-200 à 8 bar. Son site, construit dans la fenêtre 3D, a une salle de contrôle à 36 m à l’est de V-100, un bureau de l’installation dans une remorque à 45 m au nord, un entrepôt à 32 m à l’ouest, un bâtiment d’administration à 130 m au sud-est, deux poteaux d’incendie, un point de rassemblement à 90 m à l’ouest, et une clôture de 120 m par 120 m avec un portail sur son côté ouest.

L’inventaire compte 12 équipements dans 2 secteurs, qui contiennent 1945 kg, tous inflammables (figure [1](#fig:pha_inventory)). V-100 contient 1067 kg de liquide et 117 kg de vapeur à 29 bar g et 31.5 °C, et ses dangers sont *Inflammable*, *Au-dessus du point d’éclair*, *Vaporisation instantanée* et *Pression*. La petite fuite du ciel gazeux de V-100 laisse échapper 0.18 kg/s à $7.4\times10^{-5}$ par an, et la rupture laisse échapper 707 kg/s en 0.2 s à $3.5\times10^{-6}$ par an. Le tableau [7](#tab:pha_example_effects) donne quelques-uns des effets.



<a id="tab:pha_example_effects"></a>



| **Effet** | **Ce qu’il atteint** | **Gravité** |
|:---|:---|:---|
| Feu en jet, petite fuite du ciel gazeux de V-100, D 5 m/s | 5 kW/m$^{2}$ à 2.6 m (flamme de 6.5 m) | II Marginale |
| Feu de nappe, petite fuite de la phase liquide de V-100, D 5 m/s | 12.5 kW/m$^{2}$ à 9.7 m, 1 % de létalité à 10.5 m | III Critique |
| Boule de feu, grande fuite du ciel gazeux de V-100 | 12.5 kW/m$^{2}$ à 47.1 m, 5 kW/m$^{2}$ à 81 m | III Critique |
| Feu éclair, petite fuite du ciel gazeux de V-200, F 1.5 m/s | LII (3.31 %) à 11.7 m, moitié de la LII à 16.5 m | III Critique |
| Explosion, petite fuite du ciel gazeux de V-100, D 5 m/s | 0.1 bar à 8.7 m, 0.03 bar à 23.8 m | II Marginale |

Tableau 7: Quelques effets de l’exemple.



La classification des zones dangereuses trouve 35 sources de rejet : 22 d’entre elles font une zone 2 qui atteint jusqu’à 3.6 m, et 13 sont d’étendue négligeable. Dans l’implantation des bâtiments (figure [5](#fig:pha_siting)), la salle de contrôle a un risque individuel de $1.6\times10^{-5}$ par an et la décision *Réduire (ALARP)* ; les explosions représentent 99 % de son risque. Le bureau de l’installation est une remorque légère en bois à l’intérieur de la zone 1 d’API RP 753, et sa décision est *Déplacer*. L’entrepôt n’est pas occupé, et le bâtiment d’administration a $2.0\times10^{-6}$ par an et *Réduire (ALARP)*. La perte potentielle de vies de tous les bâtiments est de $4.7\times10^{-4}$ par an.

Les deux poteaux d’incendie atteignent V-100 et V-200, mais le feu de nappe de V-100 apporte 139.1 kW/m$^{2}$ sur V-100 et le feu en jet de V-200 apporte 149.5 kW/m$^{2}$ sur V-200, de sorte que les deux capacités ont besoin d’un refroidissement fixe, et DWSIM suggère un système d’aspersion sur chacune. L’incendie de dimensionnement est la boule de feu de la rupture du ciel gazeux de V-100, qui demande 223 L/min de refroidissement et 1900 L/min de lances, soit 255 m$^{3}$ d’eau pour les 120 minutes de l’incendie (figure [6](#fig:pha_coverage)). Les voies d’évacuation comptent 5 postes, 1 point de rassemblement et 24 zones de danger. Le feu éclair d’une rupture de la ligne 8 couvre le seul point de rassemblement dans la météo F, de sorte qu’un second point de rassemblement de l’autre côté de l’installation est la recommandation.

Le tableau compte 28 hypothèses d’accident (figure [10](#fig:pha_worksheet)) : 7 sont tolérables et 21 sont modérées, et la matrice n’a aucun risque non tolérable. Pour la rupture du ciel gazeux de V-100, de fréquence A et de gravité IV, DWSIM recommande des détecteurs de gaz inflammable avec alarme, une vanne d’arrêt télécommandée pour isoler l’inventaire de V-100, une protection passive contre l’incendie et le refroidissement des équipements voisins, une revue de l’implantation de la salle de contrôle, et une analyse quantitative du risque pour le public au-delà de la limite du site. Les vérifications du panneau de conseils trouvent que le bureau de l’installation doit être déplacé, que le feu éclair de la ligne 8 couvre le seul point de rassemblement, et que quatre lignes de gravité IV n’ont pas de vanne d’arrêt télécommandée parmi leurs recommandations.

Les contours de risque comptent 172 scénarios qui ont une fréquence (figure [11](#fig:pha_risk)). Le risque individuel le plus élevé est de $1.7\times10^{-4}$ par an, aux équipements, et la clôture atteint $6.9\times10^{-6}$ par an, ce qui se situe dans la zone ALARP du critère du public. La salle de contrôle a un risque du lieu de $2.2\times10^{-5}$ et un risque de la personne de $5.1\times10^{-6}$ par an. La courbe F-N monte jusqu’à 6 décès, à cause des explosions des ruptures des conduites dans la météo F, et reste dans la zone ALARP, et la perte potentielle de vies est de $1.9\times10^{-4}$ par an.

Lorsque DWSIM propose les postes de travail et les groupes, il ajoute 5 points et les deux groupes. Les cinq vannes de régulation sont les seules sources de bruit : PV-200 est la plus bruyante, avec 89.7 dB(A) de puissance acoustique, et le niveau le plus élevé de la carte est de 80.1 dB(A) près d’elle (figure [14](#fig:pha_noise)). Les 17 points d’émission fuient 0.632 kg/h au total, et les groupes respirent 0.076 et 0.078 ppm de n-hexane pour un REL du NIOSH de 50 ppm. V-100 est la seule surface chaude, à 31.5 °C, et l’heure la plus chaude des deux groupes a un WBGT de 22.5 °C pour des limites de 30.8 et 30.0 °C (figure [15](#fig:pha_heat)). La seule vanne manuelle, FV-100, a son volant à 2020 mm au-dessus du sol, ce qui est hors de portée, donc elle a besoin d’une plate-forme, d’une roue à chaîne ou d’une rallonge de tige. L’inventaire des risques contient 17 risques, tous faibles sauf les vannes manuelles des opérateurs extérieurs, dont le risque est élevé (figure [16](#fig:pha_pgr)). La carte des risques contient 10 risques à 6 endroits : 2 grands, 5 moyens et 3 petits (figure [17](#fig:pha_riskmap)).

#### Limites

- Les fréquences sont les fréquences génériques du Purple Book. Les brèches moyennes et grandes d’un récipient n’y ont pas de fréquence, donc elles ne deviennent pas des lignes de la feuille de travail.

- Les modèles d’effets sont des modèles de dépistage sur terrain plat. Les nuages suivent un panache gaussien, et les explosions suivent la méthode multi-énergie du TNO avec une seule intensité d’explosion pour toute l’installation.

- Les positions viennent du modèle 3D de l’installation et du site de la fenêtre 3D. Un volume ou une longueur que DWSIM estime à partir de l’implantation porte un astérisque.

- Le classement des zones à risque d’explosion est une première proposition, et l’équipe le vérifie avec la norme avant qu’il passe aux plans.

- DWSIM ne sait pas de combien une recommandation réduit la fréquence ou la gravité, donc l’équipe définit les catégories après les recommandations.

- La feuille de travail de la PrHA s’exporte vers un classeur Excel. La fenêtre Rapport a des sections pour le risque quantitatif, l’étude de santé au travail et la carte des risques, et elle n’en a pas pour la feuille de travail.

- Le risque individuel est calculé pour une personne à l’extérieur qui ne s’échappe pas, à partir des modèles de dépistage sur terrain plat, donc les contours sont une première estimation pour l’implantation et l’aménagement du territoire.

- Les expositions professionnelles sont des estimations issues de modèles pour une installation en fonctionnement normal. Les facteurs d’émission décrivent une installation sans programme de détection et de réparation des fuites, l’onglet de chaleur prend un seul jeu de conditions météorologiques, et le couple d’une vanne est une estimation de dépistage. L’équipe vérifie les risques élevés et critiques par des mesures avant d’agir.

- L’inventaire des risques et la carte des risques couvrent les agents que DWSIM peut trouver dans l’étude, le modèle 3D de l’installation et le site. Les vibrations, le rayonnement, les espaces confinés, le contact avec la peau et les risques des tâches n’y figurent pas, donc l’équipe les ajoute.

- La cartographie feu et gaz prend les nuages des modèles de dépistage à la hauteur de rejet des réglages, sans obstacles ni confinement, et la portée d’un détecteur de flamme à partir de la racine carrée du dégagement de chaleur. Ses objectifs et ses feux de conception sont des valeurs par défaut que l’équipe définit.

#### Références

Center for Chemical Process Safety, Guidelines for Hazard Evaluation Procedures, 3rd ed., Wiley/AIChE, New York, 2008.

Committee for the Prevention of Disasters, Methods for the Determination of Possible Damage (Green Book), CPR 16E, The Hague, 1992.

API Recommended Practice 581, Risk-Based Inspection Methodology, 3rd ed., American Petroleum Institute, Washington, 2016.

Committee for the Prevention of Disasters, Guidelines for Quantitative Risk Assessment (Purple Book), CPR 18E, The Hague, 1999.

Committee for the Prevention of Disasters, Methods for the Calculation of Physical Effects (Yellow Book), CPR 14E, 3rd ed., The Hague, 1997.

IEC 60079-10-1:2020, Explosive atmospheres, Part 10-1: Classification of areas, Explosive gas atmospheres, International Electrotechnical Commission, Geneva, 2020.

API Recommended Practice 752, Management of Hazards Associated with Location of Process Plant Permanent Buildings, American Petroleum Institute, Washington.

API Recommended Practice 753, Management of Hazards Associated with Location of Process Plant Portable Buildings, American Petroleum Institute, Washington.

AIGA 093/16, Guideline for the Location of Occupied Buildings in Industrial Gas Plants, Asia Industrial Gases Association, Singapore, 2016.

Health and Safety Executive, Reducing Risks, Protecting People (R2P2), HSE Books, Sudbury, 2001.

API Standard 521, Pressure-relieving and Depressuring Systems, 7th ed., American Petroleum Institute, Washington, 2020.

CETESB, Norma P4.261, Risco de Acidente de Origem Tecnológica: Método para Decisão e Termos de Referência, Companhia Ambiental do Estado de São Paulo, São Paulo.

IEC 60534-8-3, Industrial-process control valves, Part 8-3: Noise considerations, Control valve aerodynamic noise prediction method, International Electrotechnical Commission, Genève.

IEC 60534-8-4, Industrial-process control valves, Part 8-4: Noise considerations, Prediction of noise generated by hydrodynamic flow, International Electrotechnical Commission, Genève.

Ministério do Trabalho e Emprego, NR-15, Atividades e Operações Insalubres, Anexos 1, 3 e 11, Brasília.

Ministério do Trabalho e Emprego, NR-09, Avaliação e Controle das Exposições Ocupacionais a Agentes Físicos, Químicos e Biológicos, Anexo 3, Brasília.

FUNDACENTRO, NHO 01, Avaliação da Exposição Ocupacional ao Ruído, São Paulo, 2001.

FUNDACENTRO, NHO 06, Avaliação da Exposição Ocupacional ao Calor, 2e éd., São Paulo, 2017.

ISO 7243:2017, Ergonomics of the thermal environment, Assessment of heat stress using the WBGT index, International Organization for Standardization, Genève, 2017.

ISO 9613-2:1996, Acoustics, Attenuation of sound during propagation outdoors, Part 2: General method of calculation, International Organization for Standardization, Genève, 1996.

U.S. Environmental Protection Agency, Protocol for Equipment Leak Emission Estimates, EPA-453/R-95-017, Research Triangle Park, 1995.

American Bureau of Shipping, Guide for Ergonomic Notations, Houston, 2021.

EN 12570, Industrial valves, Method for sizing the operating element, European Committee for Standardization, Bruxelles.

Ministério do Trabalho e Emprego, NR-1, Disposições Gerais e Gerenciamento de Riscos Ocupacionais, Brasília.

Ministério do Trabalho e Emprego, NR-5, Comissão Interna de Prevenção de Acidentes, et Portaria 25 du 29 décembre 1994 (carte des risques), Brasília.

ACGIH, TLVs and BEIs, American Conference of Governmental Industrial Hygienists, Cincinnati.

ISO 45001:2018, Occupational health and safety management systems, Requirements with guidance for use, International Organization for Standardization, Genève, 2018.

Jahn, S. D., Bullock, W. H., Ignacio, J. S., A Strategy for Assessing and Managing Occupational Exposures, 4e éd., AIHA, Falls Church, 2015.

ISO 14122, Safety of machinery, Permanent means of access to machinery, Parts 1, 3 and 4, International Organization for Standardization, Geneva, 2016.

Ministério do Trabalho e Emprego, NR-35, Trabalho em Altura.

API Standard 521, Pressure-relieving and Depressuring Systems, 7th ed., American Petroleum Institute, Washington, 2020.

ISO 13732-1:2006, Ergonomics of the thermal environment, Methods for the assessment of human responses to contact with surfaces, Part 1: Hot surfaces, International Organization for Standardization, Geneva, 2006.

ISO 13732-3:2005, Ergonomics of the thermal environment, Methods for the assessment of human responses to contact with surfaces, Part 3: Cold surfaces, International Organization for Standardization, Geneva, 2005.

ASME B31.3-2022, Process Piping, The American Society of Mechanical Engineers, New York, 2022.

ISA-TR84.00.07-2026, Guidance on the Evaluation of Fire, Combustible Gas, and Toxic Gas System Effectiveness, International Society of Automation, Research Triangle Park, 2026.

