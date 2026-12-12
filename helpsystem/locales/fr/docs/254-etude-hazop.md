# Étude HAZOP

#### Présentation {#présentation-2}

Une étude de dangers et d’opérabilité (HAZOP) parcourt une installation une partie à la fois et demande, pour chaque variable de procédé, ce qui se passe si elle s’écarte de l’intention de conception : plus de pression, moins de débit, pas de niveau, débit inverse. Pour chaque déviation, l’équipe note les causes, les conséquences, les barrières qui la détectent ou l’arrêtent, le risque et les recommandations. La méthode est décrite dans IEC 61882 \[1\], et les lignes directrices du CCPS \[2\] et le guide HAZOP de Crawley et Tyler \[3\] décrivent comment une équipe la conduit.

Une équipe HAZOP passe une grande partie de son temps à recopier des informations qui se trouvent déjà dans la simulation : les conditions de fonctionnement de chaque conduite, les boucles, les limites d’alarme, les verrouillages et les soupapes de sûreté. L’étude HAZOP de DWSIM part de ces informations. DWSIM propose les nœuds, écrit les causes qu’il peut trouver dans le schéma de procédé avec leurs barrières, et donne à chaque cause ses chiffres à partir du modèle stationnaire et, lorsque le schéma de procédé a une configuration dynamique, à partir d’un calcul dynamique. L’équipe lit, corrige et complète le tableau, classe les risques et écrit les recommandations. Tout ce que le programme ou l’assistant IA propose reste un brouillon jusqu’à ce que l’équipe l’accepte.

L’étude HAZOP fait partie de DWSIM Patreon, niveau 2 (Premium), dans l’interface classique et dans l’interface multiplateforme. Une fois l’abonnement actif, un menu **Sécurité** (*Process Safety*) apparaît dans la barre de menus principale avec l’entrée **Étude HAZOP** (*HAZOP Study*). Les études sont conservées dans le fichier de simulation, de sorte qu’elles voyagent avec le schéma de procédé, et un schéma de procédé peut contenir plusieurs études. La ligne grise au bas de la fenêtre indique où en est l’étude : les nœuds, les déviations sans cause, les brouillons à revoir, les causes sans classement et les actions ouvertes.

#### L’étude et son modèle

L’onglet **Étude** (*Study*) contient le nom de l’étude, l’installation, le périmètre, la base (le cas de conception et sa révision), l’équipe et les séances. **Nouvelle étude** (*New study*) démarre une étude sur le modèle IEC 61882 en anglais, et la liste **Modèle** (*Template*) avec **Utiliser ce modèle** (*Use this template*) le change. Un modèle fixe la langue de l’ étude, ses paramètres de procédé, les mots-clés de chaque paramètre, les colonnes du tableau et la matrice de risque.

DWSIM fournit le modèle IEC 61882 en anglais et en portugais. Il contient les onze mots-clés d’IEC 61882:2016 (pas de, plus de, moins de, ainsi que, une partie de, inverse, autre que, tôt, tard, avant, après), dix paramètres (débit, pression, température, niveau, composition, réaction, phase, utilités, démarrage et arrêt, maintenance), les treize colonnes du tableau standard et une matrice de risque 5x5 avec les catégories Faible, Moyen, Élevé et Très élevé. Une entreprise peut copier le modèle, le modifier et l’exporter sous forme de fichier JSON que d’autres importent. Une fois qu’une étude a des nœuds, elle garde son modèle, parce que les déviations du tableau le suivent.



<a id="fig:hazop_study"></a>
![L’onglet Étude de l’étude de l’exemple : détails, modèle, équipe et séances.](images/screens_hazop/hazop_en_01_study.png)

*Figure 1: L’onglet Étude de l’étude de l’exemple : détails, modèle, équipe et séances.*



#### Nœuds

**Proposer des nœuds** (*Propose nodes*) divise le schéma de procédé en nœuds. Chaque nœud commence à un équipement principal (une capacité, un réservoir, une colonne, un échangeur, un réchauffeur ou un refroidisseur, un réacteur, une pompe, un compresseur ou un détendeur) et prend les conduites autour de lui jusqu’à une limite. Une limite est une vanne de régulation, une vanne dont la perte de charge est supérieure à une limite (3 bar par défaut), une soupape de sûreté ou un autre équipement principal. La vanne située à une limite va avec le nœud en amont, un mélangeur va avec le nœud qu’il alimente, et un diviseur va avec le nœud qui l’alimente. Les régulateurs et les instruments vont avec le nœud de ce qu’ils mesurent, et DWSIM écrit une intention de conception pour chaque nœud à partir de ses conditions de fonctionnement.

L’équipe façonne ensuite les nœuds. Elle peut fusionner des nœuds, faire un nouveau nœud avec certains objets d’un autre (**En faire un nœud** (*Make a node of these*)), les renommer, changer leur intention de conception et leur couleur, et ajouter ou retirer des objets. Les objets du schéma de procédé qui ne sont dans aucun nœud sont listés sous la grille des nœuds. Lorsqu’un nœud est sélectionné, il s’affiche dans sa couleur sur le schéma de procédé 2D, dans la fenêtre 3D (**Afficher en 3D** (*Show in 3D*)) et sur le P&ID (**P&ID du nœud**, que CADCraft dessine avec chaque nœud dans sa couleur et son numéro).

Sous les objets, l’onglet Nœuds contient les limites de conception des équipements du nœud. Tant que l’équipe n’a pas saisi les valeurs des fiches techniques, DWSIM les estime à 1.1 fois la pression de fonctionnement (au moins 1 bar au-dessus) et à la température de fonctionnement plus 25 °C, et les marque comme estimations. Sous les limites de conception, la grille d’isolement manuel donne les vannes où l’opérateur de terrain peut isoler le nœud et le trajet à pied jusqu’à chacune (section [Isolement manuel et fenêtre 3D](#sec:hazop_3d)).



<a id="fig:hazop_nodes"></a>
![L’onglet Nœuds avec la ligne de gaz de V-100, un nœud que l’équipe a fait à partir du nœud V-100.](images/screens_hazop/hazop_en_03_gas_node.png)

*Figure 2: L’onglet Nœuds avec la ligne de gaz de V-100, un nœud que l’équipe a fait à partir du nœud V-100.*



#### Déviations, causes et barrières

**Suggérer à partir du modèle** (*Suggest from the model*) dans l’onglet Feuille de travail remplit les déviations du nœud à partir du modèle et ajoute les causes que le modèle peut trouver par règle :

- une vanne de régulation qui se bloque en position fermée, en position ouverte, qui reste coincée ou qui fuit, sur la sortie de gaz ou de liquide d’une capacité ou sur son alimentation ;

- une vanne manuelle fermée par erreur ou ouverte trop largement ;

- une vanne du nœud en amont qui se bloque en position ouverte et laisse passer du gaz vers le nœud ;

- une pompe ou un compresseur qui s’arrête, ce qui amène aussi un retour de flux ;

- la perte de refroidissement ou de chauffage dans un refroidisseur ou un réchauffeur, et l’encrassement ou une fuite de tube dans un échangeur ;

- un capteur de boucle qui lit trop bas ou trop haut, ce qui fait que le régulateur déplace sa vanne dans le mauvais sens ;

- un changement de l’alimentation, la défaillance de l’air d’instrument ou de l’alimentation électrique, et un feu de nappe sous chaque capacité.

Chaque cause vient avec les barrières que le schéma de procédé contient pour sa déviation : les alarmes H, HH, L et LL des indicateurs, les régulateurs, les verrouillages du Simulateur de formation des opérateurs (*Operator Training Simulator*) et les soupapes de sûreté. Une barrière qui dépend de l’objet défaillant est écartée. Les indicateurs qui surveillent un nœud sont les siens et tout indicateur qui mesure l’un de ses objets ou un objet qui leur est connecté, de sorte qu’un transmetteur de pression d’une capacité protège encore la capacité lorsque l’équipe le place dans le nœud de la ligne de gaz de la capacité. Par exemple, un verrouillage qui ferme la vanne même qui s’est bloquée en position ouverte ne compte pas, et un régulateur ne protège pas contre la défaillance de sa propre vanne ou de son propre capteur.

Les causes du modèle arrivent comme brouillons, en italique, avec la source “modèle”. L’équipe les accepte une à une (**Accepter**) ou toutes à la fois (**Accepter tous les brouillons**), retire celles qui ne s’appliquent pas, modifie leur texte et ajoute ses propres causes, que les règles ne peuvent pas voir : erreur humaine, maintenance, corrosion, événements externes, dangers des substances. Une déviation qui ne s’applique pas au nœud peut être marquée comme telle, et le tableau la masque.

Les boutons au-dessus du tableau se répartissent en quatre groupes : **Modèle** pour ce que DWSIM calcule (**Suggérer à partir du modèle**, **Quantifier avec le modèle** et **Calcul dynamique...**), **Causes** pour ce que l’équipe fait sur les lignes (**Ajouter une cause**, **Supprimer la cause** et **Sans objet**), **Brouillons** pour les causes que les règles ont écrites, et **Assistant** pour les propositions de l’assistant IA.

#### Quantification en régime permanent

**Quantifier avec le modèle** (*Quantify with the model*) donne à chaque cause du nœud ses chiffres à partir du modèle stationnaire. Les résultats vont dans la colonne Résultat du modèle et dans le rapport.

Sortie bloquée :  
la capacité peut atteindre la pression la plus élevée en amont d’elle (la pression d’équilibre), que l’étude compare à sa pression de conception. Lorsque la pression dépasse la pression de conception, la charge de décharge est le débit de la conduite bloquée, et DWSIM dimensionne l’orifice avec API 520 Partie I \[4\] pour la pression de décharge à 10 % de surpression. Sur une sortie de liquide, l’étude donne aussi le temps que le niveau met pour atteindre le haut de la capacité.

Vanne grande ouverte :  
le débit provient du Kv propre de la vanne avec les équations d’IEC 60534-2-1 \[6\]. Sur la sortie de liquide d’une capacité, le gaz passe dans la capacité en aval, et l’étude donne le débit de gaz, combien de fois il représente le débit de gaz normal de cette capacité, et la charge de décharge lorsque la pression en amont dépasse sa pression de conception.

Perte de refroidissement ou de chauffage :  
DWSIM résout de nouveau le schéma de procédé avec la charge thermique à zéro, indique la température de sortie avant et après, et remet le schéma de procédé tel qu’il était.

Feu de nappe :  
l’apport de chaleur sur la surface mouillée de la capacité et la charge de décharge suivent API 521 \[5\].

#### Calculs dynamiques

Lorsque le schéma de procédé a un programme de dynamique avec un intégrateur, **Calculer dans le modèle dynamique** (*Run in the dynamic model*) exécute chaque cause du nœud dans le modèle dynamique, via la session du Simulateur de formation des opérateurs (*Operator Training Simulator*), alors que l’opérateur n’intervient pas. **Calcul dynamique...** (*Dynamic run...*), dans le groupe Modèle au-dessus du tableau, affiche les paramètres des exécutions. Ils choisissent le programme, l’état enregistré à partir duquel les exécutions démarrent, la durée de chaque exécution (30 min par défaut), le moment où la défaillance démarre (1 min par défaut) et le temps dont l’opérateur a besoin pour répondre à une alarme (10 min par défaut). Chaque défaillance s’exécute une fois, même lorsque plusieurs déviations la partagent, et l’installation retrouve son état après chaque exécution.

L’exécution enregistre les alarmes et les déclenchements avec leurs instants. Le temps de sécurité du procédé d’une déviation va de sa première alarme (H ou L) à sa limite, qui est l’alarme HH ou LL ou un déclenchement dont la condition surveille la même variable. Le tableau marque en rouge les causes pour lesquelles ce temps est plus court que le temps de réponse de l’opérateur, et les causes dont la limite arrive sans alarme auparavant. Pour la vanne de niveau LV-100 bloquée de l’installation de séparation à deux étages, le niveau atteint H à 17:05 et HH à 27:00 de l’exécution : l’opérateur dispose de 9.9 minutes, moins que les 10 minutes du temps de réponse.



<a id="fig:hazop_dynamic"></a>
![Le tableau du nœud V-100 avec le résultat d’un calcul dynamique.](images/screens_hazop/hazop_en_05_worksheet_dynamic.png)

*Figure 3: Le tableau du nœud V-100 avec le résultat d’un calcul dynamique.*



#### Isolement manuel et fenêtre 3D {#sec:hazop_3d}

La grille d’isolement manuel de l’onglet Nœuds liste les vannes où l’opérateur de terrain peut isoler le nœud : ses vannes manuelles, le poste de dérivation de chaque vanne de régulation, et les vannes qui n’existent que dans le terrain 3D. Pour chacune, elle donne le trajet à pied depuis la salle de contrôle. Une fois que la fenêtre 3D a été ouverte pour le schéma de procédé, elle indique les portes de ses salles de contrôle, et DWSIM estime le trajet comme le plus court chemin selon les axes de l’installation à partir de la porte la plus proche, à 1.2 m/s. Lorsque quelqu’un marche de la porte à une vanne dans le mode opérateur de terrain de la fenêtre 3D et la tourne, la fenêtre chronomètre le trajet, et ce temps remplace l’estimation.

Une fois le trajet connu, chaque cause du modèle reçoit une barrière “Manual isolation” qui indique ce que fait l’opérateur de terrain (ouvrir la dérivation d’une vanne bloquée, fermer les vannes d’isolement d’une vanne qui s’est bloquée en position ouverte, fermer ou ouvrir une vanne manuelle) et la durée du trajet. Le calcul dynamique compare le trajet plus une minute de préparation au temps que le procédé laisse : le temps de sécurité du procédé, ou le temps de la défaillance à la limite lorsqu’une alarme ne vient pas avant.

Lorsqu’une ligne du tableau est sélectionnée, la fenêtre 3D place des repères sur l’endroit de la conséquence (la capacité dont le niveau ou la pression atteint sa limite), le point de décharge, l’objet qui tombe en panne et la vanne de l’isolement manuel avec son trajet.



<a id="fig:hazop_3d"></a>
![La fenêtre 3D avec le nœud V-100 dans sa couleur et les repères de LV-100 bloquée : la limite de niveau de V-100, et la cause avec le trajet jusqu’à la dérivation de LV-100.](images/screens_hazop/hazop_3d_pins.jpg)

*Figure 4: La fenêtre 3D avec le nœud V-100 dans sa couleur et les repères de LV-100 bloquée : la limite de niveau de V-100, et la cause avec le trajet jusqu’à la dérivation de LV-100.*



#### Classements, recommandations et actions

Chaque cause a une gravité et une probabilité avant les recommandations et de nouveau après celles-ci, et la matrice du modèle donne la catégorie de risque de chaque couple. Le tableau colore les cellules de risque par catégorie. Chaque ligne de la colonne Recommandations devient une action avec un numéro, un responsable, une échéance, un état (ouverte, en cours, clôturée) et une réponse. L’onglet **Actions** (*Actions*) les liste avec des filtres par nœud, risque et état, et l’onglet **Matrice de risque** (*Risk matrix*) compte les causes dans chaque cellule de la matrice, avant et après les recommandations.



<a id="fig:hazop_actions"></a>
![La liste d’actions de l’étude de l’exemple.](images/screens_hazop/hazop_en_06_actions.png)

*Figure 5: La liste d’actions de l’étude de l’exemple.*





<a id="fig:hazop_matrix"></a>
![La matrice de risque de l’étude de l’exemple, avant et après les recommandations.](images/screens_hazop/hazop_en_07_matrix.png)

*Figure 6: La matrice de risque de l’étude de l’exemple, avant et après les recommandations.*



#### Rapports

**Exporter le rapport** (*Export report*) écrit, dans un dossier, le rapport en Word et en PDF, le classeur Excel avec l’étude, une feuille par nœud et la liste d’actions, la liste d’actions seule, et les P&ID avec les nœuds dans leurs couleurs (un avec tous les nœuds, et un par nœud). Le rapport contient les détails de l’étude, l’ équipe et les séances, le modèle, une image du schéma de procédé avec les nœuds, un tableau par nœud avec les chiffres du modèle, les scénarios des calculs dynamiques regroupés par défaillance avec leurs tendances, la matrice de risque et la liste d’actions. Lorsque l’assistant IA a apporté des éléments à l’étude, le rapport se termine par eux et par la réponse de l’équipe à chacun (section [Conseils et revues](#sec:hazop_hints)). **Cartouche du document...** (*Document form...*) choisit le cartouche du rapport, Petrobras N-381 ou ISO 7200, et en remplit les champs (section [Cartouches des documents](247-plans-avec-cadcraft.md#sec:document_forms)).

Les études HAZOP vont aussi dans le rapport de simulation. Lorsque le schéma de procédé a une étude HAZOP et que l’abonnement est Premium, la fenêtre Rapport du menu Résultats propose la section **Étude HAZOP** (*HAZOP Study*), dans laquelle vous cochez les études que le rapport reprend. La section est écrite avec les autres sections du rapport, en PDF, Word, Excel ou HTML.

#### L’assistant IA

L’assistant IA de DWSIM a des outils pour l’étude HAZOP. Il lit l’étude, les nœuds et les chiffres du modèle, et il rédige ce que les règles ne peuvent pas voir. Une cause que l’assistant ajoute arrive comme brouillon avec la source “assistant”. Pour une cause que le tableau a déjà, ce que l’assistant propose (conséquences, barrières, recommandations et classements) attend dans cette cause jusqu’à ce que l’équipe clique sur **Accepter la proposition** (*Accept proposal*) ou **Rejeter la proposition**.

#### Conseils et revues {#sec:hazop_hints}

La fenêtre HAZOP a un panneau de **Conseils** (*Hints*) à côté de ses onglets. Lorsqu’une ligne du tableau ou de la liste des nœuds a des conseils ouverts, une ampoule apparaît dans son en-tête : jaune pour une information, orange lorsque l’un des conseils est un avertissement. Le panneau montre les conseils de la ligne sélectionnée (la cause, sa déviation et son nœud), ou de toute l’étude dans les onglets sans sélection. Le bouton **Conseils** en haut compte les conseils ouverts et masque ou affiche le panneau, et la liste au-dessus des conseils les montre tous, seulement les avertissements, ou seulement ceux de l’assistant. Lorsque l’équipe sélectionne un conseil, le panneau montre son texte, ses preuves et sa provenance, et trois boutons y répondent : **Accepter** (ou **Accepter la proposition**, qui écrit la proposition du conseil dans la cause), **Mettre de côté** et **Afficher la ligne**.

##### Les vérifications de DWSIM

DWSIM vérifie l’étude de lui-même chaque fois qu’elle change, sans l’assistant IA et sans coût. Les vérifications trouvent :

- une barrière qui a besoin de l’objet défaillant, ou une alarme ou un déclenchement qui lit le même transmetteur que la boucle de régulation défaillante ;

- une alarme qui laisse à l’opérateur moins de temps que le temps de réponse de l’opérateur de l’étude avant le déclenchement, la décharge ou la limite de conception ;

- une pression de pointe supérieure à la pression de conception sans dispositif de décharge ;

- des causes acceptées sans classement, des risques élevés sans recommandation, et des classements après les recommandations qui sont pires qu’avant ;

- des déviations sans causes, et des nœuds avec seulement des causes d’équipement ;

- des limites de conception qui sont encore des estimations ;

- des actions sans responsable ou sans échéance, en retard, ou formulées de façon vague.

Un constat ne peut pas être accepté. Il disparaît lorsque l’équipe modifie l’étude, ou lorsque l’équipe le met de côté parce qu’elle n’est pas d’accord avec lui.

##### Les revues par l’assistant

Les boutons **Revoir ce nœud** (*Review this node*), **Que manque-t-il?** (*What’s missing?*) et **Contester ce classement** (*Challenge this ranking*) envoient une demande sur le nœud ou la cause sélectionnés à l’assistant IA, qui s’ouvre sur le schéma de procédé avec la demande comme question de l’utilisateur. L’assistant lit les constats de DWSIM et le tableau, et il écrit ses points sous forme de conseils dans le panneau, chacun avec ses preuves et, pour une cause, une proposition facultative. Ses conseils n’entrent dans l’étude que lorsque l’équipe les accepte.

La profondeur de la revue suit le modèle d’IA. Un modèle sur l’ordinateur de l’utilisateur avec moins de 30 milliards de paramètres fait une revue de profondeur de base : il explique les constats de DWSIM dans le chat et écrit au plus deux conseils, sans propositions. Un modèle local plus grand ou un modèle hébergé (Claude, GPT, Gemini) fait une revue de profondeur complète : il lit aussi les alarmes et les résultats du modèle du nœud, cherche dans sa base de connaissances la liste de contrôle de l’équipement, les critères des couches de protection indépendantes et les causes d’erreur humaine et de maintenance, et écrit des conseils avec des propositions. La page de paramètres de l’assistant a l’option **Safety review depth** pour fixer la profondeur.

Pour la cause “LV-100 se bloque en position fermée” de l’exemple, une revue complète par claude-opus-5-5 a écrit quatre conseils (figure [7](#fig:hazop_hints)). Le premier dit que la dérivation manuelle de LV-100 ne peut pas compter comme couche de protection indépendante, parce qu’une alarme n’appelle pas l’opérateur vers elle dans le calcul dynamique. Le deuxième dit que les conséquences omettent les 37.1 bar g du calcul. Le troisième propose les classements 4D avant et 4B après un déclenchement de niveau très haut et une soupape de sûreté. Le quatrième dit que LIC-100 et les alarmes de niveau lisent le même transmetteur.



<a id="fig:hazop_hints"></a>
![Les conseils de la cause “LV-100 se bloque en position fermée” : les constats de DWSIM (jaune et orange) et la revue de l’assistant IA (bleu).](images/screens_hazop/hazop_en_08_hints.png)

*Figure 7: Les conseils de la cause “LV-100 se bloque en position fermée” : les constats de DWSIM (jaune et orange) et la revue de l’assistant IA (bleu).*



##### L’analyse préliminaire des risques

La fenêtre de l’analyse préliminaire des risques (APR, PrHA en anglais) a le même panneau, avec les ampoules sur les lignes de son tableau et sur les bâtiments de son implantation. Ses vérifications trouvent un bâtiment occupé que l’implantation demande de renforcer ou de déplacer alors que les recommandations du tableau ne le nomment pas, chaque point de rassemblement à l’intérieur de la zone de danger d’un scénario, un plus grand incendie qui a besoin de plus d’eau que les points de sortie d’incendie n’en donnent, des catégories après les recommandations qui sont pires qu’avant ou plus basses sans note, une ligne de la plus haute gravité sans recommandation qui isole l’ inventaire, des catégories de l’équipe écartées de deux crans ou plus de celles de DWSIM, et des recommandations HAZOP pour un nœud que ses lignes d’APR ne mentionnent pas. Un conseil de l’assistant sur une ligne peut porter une modification de celle-ci, que DWSIM écrit dans la ligne lorsque l’équipe l’accepte.

##### La trace dans le rapport

Lorsque l’étude contient des éléments de l’assistant, le rapport se termine par une section **Éléments assistés par l’AI** (*Items assisted by the AI*). Elle liste chaque cause que l’assistant a rédigée, chaque proposition et chaque conseil qu’il a écrits, avec le modèle, la date et la réponse de l’équipe (accepté, mis de côté, ou en attente de l’équipe), et les constats des vérifications de DWSIM que l’équipe a mis de côté. Le classeur HAZOP et le classeur APR ont la même liste dans une feuille, et dans les tableaux, les causes que l’assistant a rédigées portent la marque (AI).

#### Exemple : l’installation de séparation à deux étages {#exemple-linstallation-de-séparation-à-deux-étages-1}

Les tutoriels de DWSIM contiennent une étude d’exemple de l’installation de séparation à deux étages du cours de formation des opérateurs (*Operator Training*), dans le fichier `hazop_two_stage_separation.dwxmz`, qui contient la même étude en anglais et en portugais. Une alimentation de 10800 kg/h entre dans le séparateur V-100 à 30 bar par la vanne manuelle FV-100. PIC-100 maintient la pression de V-100 avec PV-100 sur la sortie de gaz, et LIC-100 maintient son niveau avec LV-100, qui laisse le liquide se vaporiser partiellement dans le séparateur V-200 à 8 bar.

DWSIM a proposé deux nœuds, V-100 et V-200, et l’équipe en a fait un troisième à partir du nœud V-100 pour la ligne de gaz (courants 3 et 4, PV-100 et sa boucle). Le modèle a trouvé 55 causes dans les trois nœuds, et l’équipe en a ajouté deux : un bouchon d’hydrate dans la ligne de gaz par temps froid, et la vidange de V-100 laissée ouverte après la maintenance. Une porte de la salle de contrôle a été placée à 25 m et 20 m du coin de l’installation, et un trajet à pied jusqu’à la dérivation de LV-100 a été chronométré sur le terrain à 96 s. Le tableau [1](#tab:hazop_example) donne quelques-uns des chiffres de l’étude.



<a id="tab:hazop_example"></a>



| **Cause** | **Ce que donne le modèle** |
|:---|:---|
| PV-100 se bloque en position fermée | V-100 peut atteindre 44 bar g, au-dessus de sa pression de conception de 31.9 bar g (estimée) ; une charge de décharge de 1.13 t/h demande 0.07 in$^2$ (API 520, orifice D). PIT-100 atteint H à 02:25 et HH à 03:40 de l’exécution, et le déclenchement de haute pression agit à 03:45 : 1.3 min pour l’opérateur. |
| LV-100 se bloque en position ouverte | 2.62 t/h de gaz passent dans V-200, soit 3.9 fois son débit de gaz normal ; V-200 aurait besoin de 0.596 in$^2$ (orifice H) à 8 bar g. LIT-100 atteint L à 04:45 et LL à 06:55, et le déclenchement de bas niveau agit à 07:00. |
| LV-100 coincée | LIT-100 atteint H à 17:05 et HH à 27:00 : 9.9 min, moins que les 10 min de réponse de l’opérateur. L’opérateur de terrain ouvre la dérivation de LV-100 en environ 2.6 min (le trajet chronométré plus 1 min). |
| LV-100 se bloque en position fermée | Le niveau de V-100 atteint le haut en environ 15 min (4.2 m$^3$ libres à 16.3 m$^3$/h). |
| Feu de nappe sous V-100 | 8.3 m$^2$ mouillés prennent 245 kW ; une charge de décharge de 2.8 t/h demande 0.158 in$^2$ (API 521 et API 520, orifice E). |

Tableau 1: Chiffres de l’étude de l’exemple issus du modèle stationnaire et du modèle dynamique.



L’équipe a classé huit causes. Avant les recommandations, six d’entre elles étaient Élevées et deux Moyennes ; avec les recommandations en place, les huit sont Moyennes. Le rapport de l’étude de l’exemple (60 pages) est publié avec les tutoriels, avec le classeur Excel.

#### Limites

- Les règles ne trouvent que les causes que le schéma de procédé peut montrer (équipements, vannes, instruments et utilités). L’erreur humaine, la maintenance, la corrosion, les événements externes et les dangers des substances sont laissés à l’équipe et à l’assistant IA.

- Les chiffres stationnaires d’une sortie bloquée sont des estimations d’étude de décharge : la pression la plus élevée en amont de la capacité et le débit de la conduite bloquée. Les calculs dynamiques donnent les temps, et ils ont besoin d’un programme de dynamique avec un intégrateur.

- Les limites de conception sont des estimations tant que l’équipe n’a pas saisi les valeurs des fiches techniques.

- Les conseils de l’assistant IA valent ce que vaut le modèle qui les écrit. Un petit modèle local explique les constats de DWSIM, et l’équipe pèse un conseil comme toute autre contribution à l’étude.

- L’estimation du trajet à pied suit les axes de l’installation et ne connaît pas les obstacles entre la porte et la vanne ; un trajet chronométré sur le terrain est le meilleur chiffre.

#### Références

IEC 61882:2016, Hazard and operability studies (HAZOP studies), Application guide, International Electrotechnical Commission, Geneva, 2016.

Center for Chemical Process Safety, Guidelines for Hazard Evaluation Procedures, 3rd ed., Wiley/AIChE, New York, 2008.

F. Crawley, B. Tyler, HAZOP: Guide to Best Practice, 3rd ed., Elsevier, Amsterdam, 2015.

API Standard 520, Sizing, Selection, and Installation of Pressure-relieving Devices, Part I, Sizing and Selection, 10th ed., American Petroleum Institute, Washington, 2020.

API Standard 521, Pressure-relieving and Depressuring Systems, 7th ed., American Petroleum Institute, Washington, 2020.

IEC 60534-2-1:2011, Industrial-process control valves, Part 2-1, Flow capacity, Sizing equations for fluid flow under installed conditions, International Electrotechnical Commission, Geneva, 2011.

