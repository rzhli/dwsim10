# Analyse préliminaire des risques (APR)

#### Présentation {#présentation-1}

Une analyse préliminaire des risques (APR, PHA en anglais) demande ce qui est stocké dans l’installation, comment cela peut s’échapper, et ce qu’il advient des personnes, des bâtiments et des équipements alentour lorsque cela se produit. Chaque ligne de son tableau est une hypothèse d’accident : une fuite d’une taille donnée à partir d’un équipement donné, avec ses causes, la façon dont les opérateurs la détectent, ses effets, sa fréquence, sa gravité et le risque que le couple donne. Les lignes directrices du CCPS \[1\] décrivent la méthode.

Une équipe d’APR renseigne habituellement les effets et les fréquences à partir de l’expérience. L’APR de DWSIM les calcule à partir du schéma de procédé. Elle prend l’inventaire et les conditions de chaque capacité et de chaque conduite dans la simulation, y ouvre les brèches standard, exécute les modèles de rejet et d’effet, et écrit le tableau à partir des résultats. Lorsque le schéma de procédé a un modèle d’installation 3D, DWSIM sait où se trouve chaque équipement, de sorte qu’il indique aussi quels bâtiments un effet atteint, quelles zones sont dangereuses, si l’eau d’incendie atteint chaque équipement, et si les personnes peuvent évacuer. La fenêtre 3D montre chacun de ces résultats sur l’installation. Tout ce que DWSIM propose est un brouillon : l’équipe lit le tableau, modifie ce avec quoi elle n’est pas d’accord et classe les recommandations.

L’APR fait partie de DWSIM Patreon, niveau 3 (Premium+), dans l’interface classique et dans l’interface multiplateforme. Une fois l’abonnement actif, le menu **Sécurité** (*Process Safety*) contient l’entrée **Analyse préliminaire des risques (APR)** (*Preliminary Hazard Analysis (PHA)*). Un schéma de procédé contient une APR, qui est conservée dans le fichier de simulation. DWSIM conserve l’APR dans le schéma de procédé chaque fois que l’équipe la modifie, et **Enregistrer** (*Save*) en haut fait de même sur demande ; le fichier de simulation doit encore être enregistré pour la conserver. Les libellés de la fenêtre sont en anglais, et la liste **Langue** (*Language*) en haut écrit les textes générés (les dangers, les causes, les effets et les recommandations) en anglais ou en portugais.

#### La fenêtre

Les boutons en haut sont **Établir l’inventaire** (*Build the inventory*), **Enregistrer** (*Save*) et **Exporter vers Excel...** (*Export to Excel...*), et le bouton **Conseils** (*Hints*) à côté d’eux affiche et masque le panneau de conseils à droite des onglets (section [Conseils et revues](#sec:pha_hints)). La ligne grise au bas de la fenêtre indique où en est l’étude : les équipements, les hypothèses d’accident et combien d’entre elles se trouvent dans chaque catégorie de risque après les recommandations. Les onglets sont répartis en cinq groupes, dans l’ordre du travail (tableau [1](#tab:pha_tabs)). Lorsque cette section nomme un onglet, l’onglet se trouve dans son groupe.



<a id="tab:pha_tabs"></a>



| **Groupe** | **Onglets** | **Ce qu’ils contiennent** |
|:---|:---|:---|
| Installation | Inventaire, Secteurs, Données des constituants | Ce que l’installation contient et où |
| Rejets et effets | Rejets, Effets, Bâtiments | Ce qui peut fuir, jusqu’où ses effets portent et quels bâtiments ils atteignent |
| Implantation | Plan d’implantation, Zones ATEX, Implantation des bâtiments, Couverture incendie, Voies d’évacuation | Les études qui dépendent de la position des équipements et des bâtiments |
| Risque | Tableau de l’APR, Matrice de risque | Les hypothèses d’accident avec leur fréquence, leur gravité et leur risque |
| Paramètres |  | Les hypothèses de l’étude |

Tableau 1: Les groupes d’onglets de la fenêtre de l’APR.



Lorsqu’un tableau de la fenêtre est plus large que la place dont il dispose, le tableau défile latéralement et garde les en-têtes de ses colonnes entiers. Sur un écran plus étroit que 1400 pixels, la fenêtre s’ouvre avec le panneau de conseils masqué, afin que les tableaux aient toute la largeur.

#### L’inventaire, les secteurs et les données des constituants

La fenêtre s’ouvre sur l’onglet **Inventaire** (*Inventory*). Lorsque l’étude est nouvelle, appuyez sur **Établir l’inventaire** (*Build the inventory*) : DWSIM lit le schéma de procédé, le découpe en équipements et exécute tous les modèles de l’étude. La ligne d’état en bas indique quand l’inventaire a été établi. Appuyez de nouveau sur le bouton chaque fois que le schéma de procédé ou le site 3D change, afin que l’APR suive les nouvelles conditions.

Le tableau a une ligne par équipement. Une capacité est un équipement, tout comme chaque conduite du modèle d’installation 3D qui en part. Pour chaque équipement, DWSIM donne son volume, le liquide et la vapeur qu’il contient, la part de ceux-ci qui est inflammable ou toxique, sa pression et sa température, l’énergie que la pression emmagasine et les dangers qu’il trouve. Si DWSIM doit estimer un volume (une conduite dont la longueur vient de l’implantation 3D, par exemple), il marque le volume d’un astérisque. Lorsque vous sélectionnez une ligne, le panneau en dessous explique chaque danger avec les chiffres de l’équipement, et le tableau à droite liste les composés de l’équipement et leur classe.



<a id="fig:pha_inventory"></a>
![L’onglet Inventaire de l’exemple : 12 équipements dans 2 secteurs contiennent 1945 kg, tous inflammables.](images/screens_pha/pha_00_inventory.png)

*Figure 1: L’onglet Inventaire de l’exemple : 12 équipements dans 2 secteurs contiennent 1945 kg, tous inflammables.*



L’onglet **Secteurs** (*Areas*) regroupe les équipements. Les secteurs sont les nœuds d’une étude HAZOP (section [§](254-etude-hazop.md#sec:hazop)) : si le schéma de procédé a une étude HAZOP, l’APR prend les nœuds de la première, et sinon elle prend les nœuds que DWSIM propose. La liste **Secteurs** de l’onglet Paramètres choisit une autre étude ou les nœuds proposés. Le tableau, le plan d’implantation et les voies d’évacuation utilisent les secteurs.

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



L’APR et le réseau d’eau d’incendie de l’installation, qui est un réseau de conduites de DWSIM, partagent leurs résultats par le schéma de procédé. **Envoyer au réseau incendie** (*Send to the fire network*) écrit dans le schéma de procédé les incendies de l’APR, les points de sortie que chaque incendie ouvre avec leurs débits, et les suggestions. Dans la fenêtre **Protection incendie** (*Fire Protection*) du réseau de conduites, **Plant from the 3D Model** dessine les secteurs de l’installation du modèle 3D dans le plan du réseau, **Add PHA Suggestions** ajoute chaque point de sortie suggéré avec une nouvelle branche depuis le nœud le plus proche, et **Import PHA Fires** transforme chaque incendie de l’APR en un scénario du réseau, avec les points de sortie de cet incendie ouverts aux débits dont il a besoin. Lorsque vous établissez de nouveau l’inventaire de l’APR après cela, la couverture compte les points de sortie du réseau et leurs débits résolus.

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



**Afficher les voies en 3D** (*Show the routes in 3D*) dessine les itinéraires sur le site : vert pour les itinéraires sans danger, orange pour les détours et rouge pour les itinéraires qui traversent une zone ou qui partent trop tard. Le bouton **Voies d’évacuation** (*Escape routes*) du plan d’implantation dessine les mêmes itinéraires vus de dessus (figure [7](#fig:pha_escape)).



<a id="fig:pha_escape"></a>
![Les voies d’évacuation de l’exemple sur le plan d’implantation.](images/screens_pha/pha_06_plot_escape.png)

*Figure 7: Les voies d’évacuation de l’exemple sur le plan d’implantation.*



#### Le tableau et la matrice de risque

L’onglet **Tableau de l’APR** (*PHA worksheet*) a une ligne par hypothèse d’accident : chaque fuite de chaque équipement qui a une fréquence. DWSIM propose chaque colonne à partir des résultats des autres onglets (tableau [4](#tab:pha_columns)).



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

*Figure 8: Le tableau de l’APR de l’exemple.*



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

#### Paramètres et export

L’onglet **Paramètres** (*Settings*) contient toutes les hypothèses de l’étude : les températures qui rendent une surface chaude ou froide, le critère toxique, les secteurs, les diamètres de brèche, les coefficients de décharge, les cas météorologiques, la température et l’humidité ambiantes, la hauteur du rejet, les niveaux de chaleur et de surpression, l’intensité de l’explosion, la profondeur d’une nappe sans cuvette de rétention, le rejet le plus long et l’exposition la plus longue, les renouvellements d’air d’un bâtiment, la limite du site, la direction du vent des dessins 3D, et les bornes des catégories de fréquence. Plus bas se trouvent les paramètres des zones ATEX, de l’implantation des bâtiments, de l’eau d’incendie et des voies d’évacuation. Appuyez sur **Appliquer et recalculer** (*Apply and build again*) pour exécuter l’étude avec les nouvelles valeurs.

**Exporter vers Excel...** (*Export to Excel...*) écrit toute l’étude dans un classeur, avec une feuille pour chaque partie : l’inventaire, les secteurs, les composés par équipement, les données des constituants, les rejets, les effets et leurs zones, les bâtiments, le tableau de l’APR, la matrice de risque, les zones ATEX, l’implantation des bâtiments et ses contributions, la couverture incendie, le besoin en eau d’incendie, les voies d’évacuation et les points de sortie suggérés. Lorsque l’étude contient des éléments de l’assistant IA, le classeur les liste dans une feuille **Éléments assistés par l’AI** (*AI-assisted items*).

#### Conseils et revues {#sec:pha_hints}

La fenêtre de l’APR a le même panneau de **Conseils** (*Hints*) que la fenêtre HAZOP (section [Conseils et revues](254-etude-hazop.md#sec:hazop_hints)). Lorsqu’une ligne du tableau ou un bâtiment de l’implantation a des conseils ouverts, une ampoule apparaît dans l’en-tête de sa ligne : jaune pour une information, orange lorsque l’un des conseils est un avertissement. Le panneau montre les conseils de la ligne sélectionnée dans l’onglet Tableau de l’APR et du bâtiment sélectionné dans l’onglet Implantation des bâtiments, et dans les autres onglets il montre les conseils de toute l’étude. Le bouton **Conseils** en haut compte les conseils ouverts.

Les vérifications de DWSIM trouvent un bâtiment occupé que l’implantation demande de renforcer ou de déplacer alors que les recommandations du tableau ne le nomment pas, chaque point de rassemblement à l’intérieur de la zone de danger d’un scénario, un plus grand incendie qui a besoin de plus d’eau que les points de sortie d’incendie n’en donnent, des catégories après les recommandations qui sont pires qu’avant ou plus basses sans note, une ligne de la plus haute gravité sans recommandation qui isole l’inventaire, des catégories de l’équipe écartées de deux crans ou plus de celles de DWSIM, et des recommandations HAZOP pour un nœud que ses lignes d’APR ne mentionnent pas. **Mettre de côté** (*Set aside*) écarte un constat que l’équipe a pesé, et **Afficher la ligne** (*Show the row*) va à la ligne ou au bâtiment du conseil.

Les boutons sous le panneau envoient une demande à l’assistant IA de DWSIM sur ce qui est sélectionné : **Revoir cette hypothèse** (*Review this hypothesis*) (ou **Revoir ce bâtiment**, **Revoir l’étude** (*Review the study*)), **Que manque-t-il?** (*What’s missing?*) et **Contester les catégories** (*Challenge the categories*). L’assistant écrit ses points dans le panneau sous forme de conseils, chacun avec ses preuves. Un conseil de l’assistant sur une ligne peut porter une modification de celle-ci : du texte que DWSIM ajoute aux causes, à la détection, aux recommandations ou aux notes, et les catégories qu’il fixe. DWSIM écrit la modification dans la ligne uniquement lorsque l’équipe appuie sur **Accepter la modification**.



<a id="fig:pha_hints"></a>
![Le conseil de l’hypothèse 3 de l’exemple : une ligne de gravité IV sans recommandation qui isole l’inventaire.](images/screens_pha/pha_14_hints.png)

*Figure 9: Le conseil de l’hypothèse 3 de l’exemple : une ligne de gravité IV sans recommandation qui isole l’inventaire.*



#### Exemple : l’installation de séparation à deux étages {#exemple-linstallation-de-séparation-à-deux-étages}

L’exemple est l’installation de séparation à deux étages de l’étude HAZOP (section [§](254-etude-hazop.md#sec:hazop)) : l’alimentation à 30 bar va à V-100, et son liquide passe par LV-100 vers V-200 à 8 bar. Son site, construit dans la fenêtre 3D, a une salle de contrôle à 36 m à l’est de V-100, un bureau de l’installation dans une remorque à 45 m au nord, un entrepôt à 32 m à l’ouest, un bâtiment d’administration à 130 m au sud-est, deux poteaux d’incendie, un point de rassemblement à 90 m à l’ouest, et une clôture de 120 m par 120 m avec un portail sur son côté ouest.

L’inventaire compte 12 équipements dans 2 secteurs, qui contiennent 1945 kg, tous inflammables (figure [1](#fig:pha_inventory)). V-100 contient 1067 kg de liquide et 117 kg de vapeur à 29 bar g et 31.5 °C, et ses dangers sont *Inflammable*, *Au-dessus du point d’éclair*, *Vaporisation instantanée* et *Pression*. La petite fuite du ciel gazeux de V-100 laisse échapper 0.18 kg/s à $7.4\times10^{-5}$ par an, et la rupture laisse échapper 707 kg/s en 0.2 s à $3.5\times10^{-6}$ par an. Le tableau [6](#tab:pha_example_effects) donne quelques-uns des effets.



<a id="tab:pha_example_effects"></a>



| **Effet** | **Ce qu’il atteint** | **Gravité** |
|:---|:---|:---|
| Feu en jet, petite fuite du ciel gazeux de V-100, D 5 m/s | 5 kW/m$^{2}$ à 2.6 m (flamme de 6.5 m) | II Marginale |
| Feu de nappe, petite fuite de la phase liquide de V-100, D 5 m/s | 12.5 kW/m$^{2}$ à 9.7 m, 1 % de létalité à 10.5 m | III Critique |
| Boule de feu, grande fuite du ciel gazeux de V-100 | 12.5 kW/m$^{2}$ à 47.1 m, 5 kW/m$^{2}$ à 81 m | III Critique |
| Feu éclair, petite fuite du ciel gazeux de V-200, F 1.5 m/s | LII (3.31 %) à 11.7 m, moitié de la LII à 16.5 m | III Critique |
| Explosion, petite fuite du ciel gazeux de V-100, D 5 m/s | 0.1 bar à 8.7 m, 0.03 bar à 23.8 m | II Marginale |

Tableau 6: Quelques effets de l’exemple.



La classification des zones dangereuses trouve 35 sources de rejet : 22 d’entre elles font une zone 2 qui atteint jusqu’à 3.6 m, et 13 sont d’étendue négligeable. Dans l’implantation des bâtiments (figure [5](#fig:pha_siting)), la salle de contrôle a un risque individuel de $1.6\times10^{-5}$ par an et la décision *Réduire (ALARP)* ; les explosions représentent 99 % de son risque. Le bureau de l’installation est une remorque légère en bois à l’intérieur de la zone 1 d’API RP 753, et sa décision est *Déplacer*. L’entrepôt n’est pas occupé, et le bâtiment d’administration a $2.0\times10^{-6}$ par an et *Réduire (ALARP)*. La perte potentielle de vies de tous les bâtiments est de $4.7\times10^{-4}$ par an.

Les deux poteaux d’incendie atteignent V-100 et V-200, mais le feu de nappe de V-100 apporte 139.1 kW/m$^{2}$ sur V-100 et le feu en jet de V-200 apporte 149.5 kW/m$^{2}$ sur V-200, de sorte que les deux capacités ont besoin d’un refroidissement fixe, et DWSIM suggère un système d’aspersion sur chacune. L’incendie de dimensionnement est la boule de feu de la rupture du ciel gazeux de V-100, qui demande 223 L/min de refroidissement et 1900 L/min de lances, soit 255 m$^{3}$ d’eau pour les 120 minutes de l’incendie (figure [6](#fig:pha_coverage)). Les voies d’évacuation comptent 5 postes, 1 point de rassemblement et 24 zones de danger. Le feu éclair d’une rupture de la ligne 8 couvre le seul point de rassemblement dans la météo F, de sorte qu’un second point de rassemblement de l’autre côté de l’installation est la recommandation.

Le tableau compte 28 hypothèses d’accident (figure [8](#fig:pha_worksheet)) : 7 sont tolérables et 21 sont modérées, et la matrice n’a aucun risque non tolérable. Pour la rupture du ciel gazeux de V-100, de fréquence A et de gravité IV, DWSIM recommande des détecteurs de gaz inflammable avec alarme, une vanne d’arrêt télécommandée pour isoler l’inventaire de V-100, une protection passive contre l’incendie et le refroidissement des équipements voisins, une revue de l’implantation de la salle de contrôle, et une analyse quantitative du risque pour le public au-delà de la limite du site. Les vérifications du panneau de conseils trouvent que le bureau de l’installation doit être déplacé, que le feu éclair de la ligne 8 couvre le seul point de rassemblement, et que quatre lignes de gravité IV n’ont pas de vanne d’arrêt télécommandée parmi leurs recommandations.

#### Limites

- Les fréquences sont les fréquences génériques du Purple Book. Les brèches moyennes et grandes d’une capacité n’y ont pas de fréquence, de sorte qu’elles ne deviennent pas des lignes du tableau.

- Les modèles d’effet sont des modèles de dégrossissage sur terrain plat. Les nuages suivent un panache gaussien, et les explosions suivent la méthode TNO multi-énergie avec une seule intensité d’explosion pour toute l’installation.

- Les positions proviennent du modèle d’installation 3D et du site de la fenêtre 3D. Un volume ou une longueur que DWSIM estime à partir de l’implantation porte un astérisque.

- La classification des zones dangereuses est une première proposition, et l’équipe la vérifie par rapport à la norme avant qu’elle n’aille aux plans.

- DWSIM ne sait pas de combien une recommandation réduit la fréquence ou la gravité, de sorte que l’équipe fixe les catégories après les recommandations.

- L’APR s’exporte vers un classeur Excel ; elle n’a pas de rapport Word ou PDF.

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

