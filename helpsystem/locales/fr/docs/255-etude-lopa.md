# Étude LOPA

#### Présentation {#présentation-3}

Une analyse des couches de protection (LOPA) prend les scénarios d’une étude de dangers avec les pires conséquences et leur attribue des chiffres. Pour chaque scénario, elle part de la fréquence de l’événement initiateur, la multiplie par les conditions habilitantes et les modificateurs conditionnels, puis par la probabilité de défaillance à la sollicitation (PFD) de chaque couche de protection indépendante. Le résultat est la fréquence atténuée, que l’étude compare à la fréquence tolérable de la gravité de la conséquence. Lorsque la fréquence atténuée est supérieure à la fréquence tolérable, l’écart donne la réduction de risque qu’une fonction instrumentée de sécurité (SIF) doit apporter, et donc son niveau d’intégrité de sécurité (SIL). La méthode est décrite dans les livres du CCPS sur la LOPA \[1, 2, 3\], et IEC 61511-1 \[4\] fixe les exigences des SIF.

L’étude LOPA de DWSIM fait suite à une étude HAZOP du même schéma de procédé (Section [§](254-etude-hazop.md#sec:hazop)). Elle prend ses scénarios dans les causes acceptées de l’étude HAZOP et ses couches candidates dans leurs barrières, et elle prend ses chiffres dans un catalogue dont chaque entrée porte sa source. Avant que l’étude ne retienne une couche, DWSIM la vérifie par rapport au schéma de procédé et aux calculs dynamiques de l’étude HAZOP. Tout ce que l’assistant IA propose attend l’équipe.

L’étude LOPA fait partie de DWSIM Patreon, niveau 2 (Premium), dans l’interface classique et dans l’interface multiplateforme. Une fois l’abonnement actif, le menu **Sécurité** (*Process Safety*) contient l’entrée **Étude LOPA** (*LOPA Study*). La fenêtre a les onglets **Étude** (*Study*), **Critère** (*Criterion*), **Catalogue** (*Catalog*), **Scénarios** (*Scenarios*) et **Résultats** (*Results*), dans l’ordre du travail, et les boutons **Nouvelle étude** (*New study*), **Supprimer** (*Delete*), **Enregistrer** (*Save*) et **Exporter le rapport...** (*Export report...*) en haut. Le bouton **Conseils** (*Hints*), à côté d’eux, affiche et masque le panneau de conseils à droite des onglets. La ligne grise au bas de la fenêtre indique où en est l’étude : les scénarios, ceux sans la fréquence de leur événement initiateur, et les événements dangereux au-dessus du critère. Les libellés de la fenêtre sont en anglais dans les deux langues. Les études sont conservées dans le fichier de simulation, de sorte qu’elles voyagent avec le schéma de procédé.

#### L’étude

**Nouvelle étude** démarre une étude qui fait suite à la première étude HAZOP du schéma de procédé. La nouvelle étude prend la langue de cette étude HAZOP et les niveaux de sa matrice de risque. Lorsque le schéma de procédé a plus d’une étude HAZOP, la liste **Étude HAZOP** (*HAZOP study*) de l’onglet Étude choisit celle à suivre, et la ligne en dessous résume cette étude. Une fois que l’étude LOPA a des scénarios, elle garde son étude HAZOP, de sorte que l’équipe démarre une nouvelle étude pour en suivre une autre. L’onglet Étude contient aussi le nom, l’installation, le périmètre, la description, l’équipe et les séances.



<a id="fig:lopa_study"></a>
![L’onglet Étude de l’étude de l’exemple, qui fait suite à l’étude HAZOP “Unit 100 HAZOP”.](images/screens_lopa/lopa_01_study.png)

*Figure 1: L’onglet Étude de l’étude de l’exemple, qui fait suite à l’étude HAZOP “Unit 100 HAZOP”.*



#### Le critère

L’onglet **Critère** (*Criterion*) donne la fréquence tolérable de chaque niveau de gravité et la fréquence la plus élevée de chaque niveau de probabilité. Les niveaux sont ceux de la matrice de risque de l’étude HAZOP. Lorsque la matrice ne donne pas les chiffres, DWSIM propose $10^{-2}$ par an pour la gravité la plus basse et dix fois moins pour chaque niveau supérieur, et 1 par an pour la probabilité la plus haute et dix fois moins pour chaque niveau inférieur. Le tableau [1](#tab:lopa_criterion) donne les valeurs par défaut pour le modèle IEC 61882 de l’étude HAZOP. Une entreprise écrit son propre critère de risque dans les cellules.



<a id="tab:lopa_criterion"></a>



| **Gravité** | **Fréquence tolérable** | **Probabilité** | **Fréquence la plus élevée** |
|:---|:---|:---|:---|
| 1 Négligeable | $10^{-2}$ | A Très rare | $10^{-4}$ |
| 2 Mineure | $10^{-3}$ | B Improbable | $10^{-3}$ |
| 3 Modérée | $10^{-4}$ | C Possible | $10^{-2}$ |
| 4 Majeure | $10^{-5}$ | D Probable | $10^{-1}$ |
| 5 Catastrophique | $10^{-6}$ | E Fréquente | 1 |

Tableau 1: Le critère par défaut pour le modèle IEC 61882, par an.



Les fréquences tolérables décident si un événement dangereux respecte le critère. Les fréquences les plus élevées des niveaux de probabilité transforment la fréquence atténuée d’un scénario en un niveau de probabilité, que l’étude peut proposer au tableau HAZOP. Sous les tableaux, l’équipe fixe la gravité à partir de laquelle les scénarios vont à la LOPA. Par défaut, c’est le deuxième niveau le plus élevé, de sorte que les scénarios des deux niveaux les plus élevés vont à la LOPA. Lorsque l’ option **Les scénarios d’un même événement dangereux s’additionnent par rapport à sa fréquence tolérable** est activée, les scénarios qui mènent au même événement dangereux additionnent leurs fréquences, et la somme doit respecter la plus basse fréquence tolérable parmi eux.



<a id="fig:lopa_criterion"></a>
![L’onglet Critère avec les niveaux du modèle IEC 61882.](images/screens_lopa/lopa_07_criterion.png)

*Figure 2: L’onglet Critère avec les niveaux du modèle IEC 61882.*



#### Le catalogue

L’onglet **Catalogue** (*Catalog*) montre le catalogue qui donne à l’étude ses chiffres. DWSIM fournit le catalogue “Open sources (DWSIM)”, avec 18 événements initiateurs et 16 couches de protection. Ses valeurs proviennent de documents que chacun peut lire gratuitement, et chaque valeur porte sa source : la plupart proviennent de la ligne directrice LOPA EGPC-PSM-GL-015 \[5\], qui reproduit les tableaux du CCPS \[2\], et les autres de l’édition gratuite du Kenexis SIS Engineering Handbook \[6\]. Chaque événement initiateur liste les dysfonctionnements du modèle HAZOP qui y mènent, et chaque couche de protection donne le type de barrière qui la prend par défaut. Parmi les entrées figurent la défaillance de la boucle de régulation du BPCS (qui inclut son transmetteur et sa vanne de régulation) à 0.1 par an, la défaillance d’une pompe, d’un compresseur, d’un ventilateur ou d’une soufflante, la perte d’une utilité et la perte d’électricité à 0.1 par an, l’échec de l’opérateur à effectuer une tâche de routine à 0.01 par occasion, la réponse de l’opérateur à une alarme avec 10 min ou plus à une PFD de 0.1, une soupape de sûreté à ressort à 0.01, et une SIF de SIL 1, 2 et 3 à 0.1, 0.01 et 0.001.

Le catalogue de DWSIM reste tel quel. L’équipe le copie pour y mettre les chiffres de l’entreprise, exporte un catalogue sous forme de fichier JSON que d’autres importent, et place un catalogue sur l’étude, comme elle le fait avec les modèles de l’étude HAZOP.



<a id="fig:lopa_catalog"></a>
![L’onglet Catalogue avec le catalogue de DWSIM des événements initiateurs et des couches de protection.](images/screens_lopa/lopa_08_catalog.png)

*Figure 3: L’onglet Catalogue avec le catalogue de DWSIM des événements initiateurs et des couches de protection.*



#### Scénarios

**Reprendre les scénarios de l’étude HAZOP** (*Take the scenarios from the HAZOP study*) dans l’onglet Scénarios prend chaque cause acceptée dont la gravité avant les recommandations est égale ou supérieure à celle du critère. Les causes que l’équipe n’a pas classées restent de côté jusqu’à ce que l’équipe les classe, et le même bouton les prend plus tard sans toucher aux scénarios existants. Lorsque la cause est un dysfonctionnement du modèle, DWSIM donne au scénario son événement initiateur à partir du catalogue : une vanne de régulation qui tombe en panne ou un capteur de boucle qui lit mal prend la défaillance de la boucle de régulation du BPCS, une pompe ou un compresseur qui s’arrête prend la défaillance d’une pompe ou d’un compresseur, et la perte d’une utilité ou de l’électricité prend sa propre entrée. Pour les causes que l’équipe a écrites, l’équipe choisit une entrée du catalogue ou écrit sa propre fréquence. Une erreur d’opérateur se produit une fois sur tant de tâches, de sorte que son entrée est une probabilité par sollicitation, et la fréquence est cette probabilité multipliée par les sollicitations par an.

Chaque scénario a sa description (le nœud, la déviation et la cause), la conséquence, l’événement dangereux, la gravité, l’événement initiateur dans les mots du catalogue et de l’équipe, la fréquence, les sollicitations par an, la source de la fréquence et les notes. Il garde aussi une empreinte de sa cause : le texte, les conséquences, la gravité, le dysfonctionnement et l’objet. Lorsque l’équipe modifie la cause dans l’étude HAZOP, le scénario affiche “Modifié dans le HAZOP”, et lorsque la cause quitte l’étude HAZOP ou tombe en dessous du critère, il affiche “Absent du HAZOP”. **Take the change from the HAZOP** reprend le nouveau texte, la nouvelle conséquence et la nouvelle gravité dans le scénario et garde son événement initiateur et ses facteurs.

L’onglet Scénarios affiche la liste des scénarios en haut et les parties du scénario sélectionné dans quatre sous-onglets en dessous : **Scénario** (*Scenario*) (ses champs et la proposition de l’assistant), **Facteurs** (*Factors*), **Couches de protection** (*Protection layers*) et **Hypothèses de l’APR** (*PrHA hypotheses*). Chaque partie tient sur un écran d’ordinateur portable, de sorte que la liste et la partie sur laquelle l’équipe travaille restent visibles ensemble.



<a id="fig:lopa_scenarios"></a>
![Les six scénarios de l’étude de l’exemple, avec le scénario de PV-200 bloquée en position fermée sélectionné.](images/screens_lopa/lopa_02_scenarios.png)

*Figure 4: Les six scénarios de l’étude de l’exemple, avec le scénario de PV-200 bloquée en position fermée sélectionné.*



L’APR du schéma de procédé peut aussi fournir des scénarios. **Lire l’APR** (*Read the PrHA*) liste ses lignes, et **Ajouter les lignes sélectionnées comme scénarios** (*Add the selected lines as scenarios*) fait un scénario de chaque ligne sélectionnée, avec la fréquence de fuite comme événement initiateur et l’inflammation de la fuite comme facteur. L’équipe donne la gravité, parce que l’APR classe avec sa propre matrice 5x4.

#### Conditions habilitantes et modificateurs conditionnels

Chaque scénario a une liste de facteurs, chacun avec un type (habilitant, inflammation, présence, létalité ou autre), un texte, une probabilité et une source \[3\]. Une condition habilitante est un état dans lequel l’installation doit se trouver pour que l’événement initiateur mène au danger, et un modificateur conditionnel est la probabilité que le danger blesse quelqu’un : le rejet s’enflamme, une personne est dans la zone, ou l’exposition est mortelle. La fréquence avant les couches est l’événement initiateur multiplié par tous les facteurs.

Lorsque l’APR a été lue, l’étude propose l’inflammation des fuites des objets du scénario comme facteurs. Pour chaque fuite, il y en a deux : l’inflammation totale, immédiate et différée, qui vaut 1 avec le réglage par défaut d’inflammation différée de l’APR (méthode B du Purple Book \[7\], dans laquelle chaque nuage qui ne s’enflamme pas aussitôt s’enflamme plus tard), et l’inflammation immédiate seule.



<a id="fig:lopa_factors"></a>
![Le scénario de la vidange de V-100 laissée ouverte après la maintenance, avec son événement initiateur par sollicitation et ses trois facteurs.](images/screens_lopa/lopa_04_factors.png)

*Figure 5: Le scénario de la vidange de V-100 laissée ouverte après la maintenance, avec son événement initiateur par sollicitation et ses trois facteurs.*



#### Couches de protection et vérifications de DWSIM

Les couches candidates d’un scénario sont les barrières de sa cause, et chacune prend l’entrée du catalogue de son type : une alarme prend la réponse de l’opérateur à une alarme, un régulateur la boucle de régulation du BPCS, un verrouillage le verrouillage du BPCS et une soupape de sûreté la soupape de sûreté à ressort. L’équipe ajoute des couches, change leur entrée du catalogue ou leur PFD, et retient ou écarte chacune. Lorsqu’un verrouillage est une SIF, l’équipe lui donne l’une des entrées SIF du catalogue, et l’étude le traite comme une SIF.

DWSIM vérifie chaque couche avant que l’étude ne la retienne, et la colonne Vérification indique si la couche a réussi, a été refusée ou n’a pas été vérifiée, avec la raison dans la colonne Pourquoi.

Indépendance par rapport à l’événement initiateur :  
une couche ne peut pas avoir besoin de l’objet qui tombe en panne, ni d’une partie de la boucle de régulation de cet objet, parce que la défaillance de la boucle du BPCS du catalogue couvre le transmetteur, le régulateur et la vanne de la boucle.

Indépendance par rapport aux autres couches :  
lorsque deux couches partagent un capteur ou un élément final, elles ne comptent qu’une fois. DWSIM en garde une dans cet ordre : dispositif de décharge, SIF, déclenchement du BPCS, alarme, clapet anti-retour, régulateur.

Le BPCS :  
selon IEC 61511-1:2016, clause 9.3.4 \[4\], un scénario retient au plus une couche BPCS lorsque le BPCS est l’événement initiateur, et deux lorsqu’il ne l’est pas. Les alarmes avec la réponse de l’opérateur et les déclenchements qui ne sont pas des SIF comptent comme des couches BPCS.

Procédures et isolement manuel :  
une procédure n’est pas une couche de protection à elle seule \[1\]. Un isolement manuel a besoin d’une alarme pour alerter l’opérateur, et lorsque le scénario en a une, l’isolement manuel est la réponse à cette alarme et compte une fois avec elle.

Le calcul dynamique :  
lorsque l’étude HAZOP a exécuté la cause dans le modèle dynamique, une alarme doit laisser à l’opérateur le temps de réponse de l’étude HAZOP (10 min par défaut) avant la limite, y compris le trajet à pied de l’opérateur de terrain jusqu’à la vanne, et un déclenchement doit se produire dans le calcul.

La soupape de sûreté :  
l’orifice installé de la PSV doit couvrir la section API 520 \[8\] de la charge de décharge que le modèle stationnaire de l’étude HAZOP a calculée pour la cause.

DWSIM retire le crédit d’une couche refusée. L’équipe peut tout de même la retenir une fois qu’elle a écrit sa raison, et la vérification suivante conserve cette décision.



<a id="fig:lopa_layers"></a>
![Les couches de protection du scénario de PV-200 bloquée en position fermée : DWSIM a refusé l’alarme PIT-200, qui partage son transmetteur avec le déclenchement, et l’isolement manuel, et le déclenchement a réussi.](images/screens_lopa/lopa_03_layers.png)

*Figure 6: Les couches de protection du scénario de PV-200 bloquée en position fermée : DWSIM a refusé l’alarme PIT-200, qui partage son transmetteur avec le déclenchement, et l’isolement manuel, et le déclenchement a réussi.*



#### Résultats et SIL cibles

**Calculer** (*Compute*) dans l’onglet Résultats multiplie la fréquence de chaque scénario avant les couches par la PFD de chaque couche retenue, ce qui donne la fréquence atténuée du scénario et son niveau de probabilité. Les scénarios d’un événement dangereux s’additionnent, et le rapport de la somme à la plus basse fréquence tolérable parmi eux indique si l’événement respecte le critère. La fréquence sans les SIF ne compte que les couches retenues qui ne sont pas des SIF, et la réduction de risque qu’une SIF doit apporter est cette fréquence divisée par la fréquence tolérable. Sa tranche donne le SIL cible de l’événement (tableau [2](#tab:lopa_sil)), et la fenêtre écrit une recommandation pour chaque événement au-dessus du critère.



<a id="tab:lopa_sil"></a>



| **Réduction de risque pour une SIF** | **SIL cible** |
|:---|:---|
| Jusqu’à 10 | Une SIF n’est pas nécessaire ; lorsque l’événement est au-dessus du critère, une autre couche peut combler l’écart |
| Au-dessus de 10, jusqu’à 100 | SIL 1 |
| Au-dessus de 100, jusqu’à 1000 | SIL 2 |
| Au-dessus de 1000, jusqu’à 10000 | SIL 3 |
| Au-dessus de 10000 | Au-delà de SIL 3 : changer la conception |

Tableau 2: Le SIL cible d’après la réduction de risque qu’une SIF doit apporter (IEC 61511-1, mode à faible sollicitation).





<a id="fig:lopa_results"></a>
![L’onglet Résultats de l’étude de l’exemple : les événements dangereux, les scénarios et les SIF.](images/screens_lopa/lopa_05_results.png)

*Figure 7: L’onglet Résultats de l’étude de l’exemple : les événements dangereux, les scénarios et les SIF.*



#### Fonctions instrumentées de sécurité

Chaque couche retenue dont l’entrée du catalogue est une SIF appartient à la SIF de son nom, et le SIL cible d’une SIF est la cible la plus élevée parmi les événements qu’elle protège. La grille des SIF donne le SIL que les couches retiennent, la cible et l’état (suffisant, passer à un SIL supérieur, ou changer la conception). DWSIM rédige le cahier des charges de sécurité (SRS) de chaque SIF : les capteurs, la logique, les éléments finaux et l’état de sécurité proviennent du verrouillage du même nom dans le Simulateur de formation des opérateurs (*Operator Training Simulator*), et le temps du déclenchement après la défaillance provient des calculs dynamiques de l’étude HAZOP. L’équipe écrit l’ état de sécurité, le temps de sécurité du procédé, le temps de réponse requis et l’intervalle d’essai de validation, pour lequel DWSIM propose 12 mois. Le brouillon est un point de départ que l’équipe complète et vérifie par rapport à la clause 10 d’IEC 61511-1 \[4\].

#### Propositions à l’étude HAZOP

**Proposer les résultats à l’étude HAZOP** (*Propose the results to the HAZOP study*) envoie, pour chaque scénario complet issu d’une cause, le classement après les couches (la gravité et le niveau de probabilité de la fréquence atténuée) et la recommandation de son événement à cette cause sous forme de proposition marquée LOPA. L’équipe l’accepte ou la rejette dans le tableau HAZOP. La LOPA n’est pas l’assistant IA, de sorte que ces propositions restent en dehors des éléments assistés par l’AI.

#### Conseils

Le panneau de **Conseils** (*Hints*), à droite des onglets, liste les vérifications de DWSIM sur l’ étude à côté des conseils de l’assistant IA. Le bouton **Conseils** en haut montre combien de conseils sont ouverts, et il affiche et masque le panneau. Chaque conseil a une ampoule : orange pour un avertissement des vérifications de DWSIM, jaune pour une information et bleue pour un conseil de l’assistant. Lorsque l’équipe sélectionne un conseil, la zone sous la liste affiche son texte entier, et les boutons **Accepter**, **Mettre de côté**, **Afficher le scénario** et **Demander une revue à l’assistant** y répondent. Les vérifications de DWSIM s’exécutent chaque fois qu’un onglet s’ouvre. Elles trouvent les scénarios auxquels il manque un chiffre, les scénarios dont la cause a changé dans l’étude HAZOP ou l’a quittée, les propres fréquences de l’équipe pour un événement initiateur, les facteurs qui réduisent ensemble la fréquence de plus de 100 fois, les couches refusées que l’équipe retient, les événements dangereux au-dessus du critère, et les SIF au-delà de SIL 3, en dessous de leur cible, sans temps de sécurité du procédé ou avec une réponse plus lente que la moitié de celui-ci.



<a id="fig:lopa_hints"></a>
![Le panneau Conseils de l’étude de l’exemple, à côté de l’onglet Résultats, avec les cinq constats des vérifications de DWSIM.](images/screens_lopa/lopa_06_hints.png)

*Figure 8: Le panneau Conseils de l’étude de l’exemple, à côté de l’onglet Résultats, avec les cinq constats des vérifications de DWSIM.*



#### Rapports

**Exporter le rapport** (*Export report*) écrit, dans un dossier, le rapport en Word et en PDF, le classeur Excel avec les feuilles Étude, Scénarios, Couches, Événements, SIF et Catalogue, et le P&ID que CADCraft dessine avec les capteurs et les éléments finaux de chaque SIF marqués (pour l’instant ses bulles d’instruments restent noires). Le rapport contient l’étude et l’équipe, le critère, les résultats par événement, chaque scénario avec ses facteurs, ses couches, les vérifications de DWSIM et la tendance du calcul dynamique HAZOP qui les vérifie, les SIF avec le brouillon de leur SRS, les recommandations, les scénarios encore à compléter, les éléments assistés par l’ AI, et les entrées du catalogue que l’étude utilise avec leurs sources. **Cartouche du document...** (*Document form...*) choisit le cartouche du rapport, Petrobras N-381 ou ISO 7200, et en remplit les champs (section [Cartouches des documents](247-plans-avec-cadcraft.md#sec:document_forms)).

Les études LOPA vont aussi dans le rapport de simulation. Lorsque le schéma de procédé a une étude LOPA et que l’abonnement est Premium, la fenêtre Rapport du menu Résultats propose la section **Étude LOPA** (*LOPA Study*), dans laquelle vous cochez les études que le rapport reprend. La section est écrite avec les autres sections du rapport, en PDF, Word, Excel ou HTML.

#### L’assistant IA

L’assistant IA de DWSIM a neuf outils pour l’étude LOPA. Leurs noms commencent par `dwsim_lopa_` et se terminent par inspect, study, import, scenario, results, draft, tips, tip et export. Avec eux, il lit les études et le catalogue, démarre une étude, prend les scénarios, lit un scénario avec ses vérifications, lit les résultats, propose un événement initiateur, des facteurs, des couches ou une recommandation pour un scénario, écrit des conseils et exporte le rapport. Tout ce qu’il écrit attend l’équipe : une proposition attend dans son scénario avec **Accepter la proposition** (*Accept proposal*) et **Rejeter la proposition**, et un conseil attend dans le panneau Conseils. **Demander à l’assistant de revoir ce scénario** (*Ask the assistant to review this scenario*) dans l’onglet Scénarios envoie le scénario sélectionné à l’assistant.

#### Exemple : l’installation de séparation à deux étages {#exemple-linstallation-de-séparation-à-deux-étages-2}

Le fichier `hazop_two_stage_separation.dwxmz` des tutoriels contient, à côté des études HAZOP de l’installation de séparation à deux étages, une étude LOPA dans chaque langue (“Unit 100 LOPA” et “LOPA da Unidade 100”). L’étude prend les 6 causes de gravité 4 et 5. Deux causes de gravité 3 restent en dessous du critère, et 49 causes acceptées restent de côté parce qu’elles ne sont pas encore classées. Le tableau [3](#tab:lopa_example) donne les quatre événements dangereux.



<a id="tab:lopa_example"></a>



|  |  |  |  |  |  |
|:---|:---|:---|:---|:---|:---|
| **Événement dangereux** | **Tolérable** |  |  |  |  |
| **SIF** | **Atténué** |  |  |  |  |
| **de risque** |  |  |  |  |  |
| **cible** |  |  |  |  |  |
| Surpression de V-200 par passage de gaz | $10^{-5}$ | $10^{-3}$ | $10^{-3}$ | 100 | SIL 1 |
| Perte de confinement de V-100 à la vidange | $10^{-6}$ | $2\times10^{-3}$ | $2\times10^{-3}$ | 2000 | SIL 3 |
| Surpression de V-100 | $10^{-6}$ | $3\times10^{-1}$ | $3\times10^{-3}$ | 300000 | au-delà de SIL 3 |
| Surpression de V-200 | $10^{-5}$ | $3\times10^{-3}$ | $9\times10^{-6}$ | 300 | SIL 2 |

Tableau 3: Les événements dangereux de l’étude de l’exemple, par an.



Surpression de V-200 par passage de gaz :  
lorsque LV-100 se bloque en position ouverte, une défaillance de la boucle du BPCS à 0.1 par an, 2.62 t/h de gaz passent dans V-200. DWSIM a refusé l’isolement manuel de LV-100, parce qu’une alarme n’alerte pas l’opérateur dans ce scénario. L’équipe a ajouté une PSV-200 prévue, dimensionnée pour le passage de gaz (orifice H), avec une PFD de 0.01, ce qui ramène l’événement à $10^{-3}$ par an. L’événement nécessite encore une SIF de SIL 1 avec une réduction de risque de 100.

Perte de confinement de V-100 à la vidange :  
l’opérateur laisse la vidange de V-100 ouverte après la maintenance, avec une probabilité de 0.01 par tâche et 4 tâches par an. Les facteurs sont la maintenance avec l’unité en fonctionnement (0.5), l’inflammation immédiate de la petite fuite de la phase liquide de V-100 que l’APR calcule (0.4), et un technicien près de la vidange (0.25). DWSIM a refusé la liste de contrôle de retour de maintenance parce que c’est une procédure, de sorte que l’événement vient à $2\times10^{-3}$ par an et nécessite SIL 3. Lorsque l’événement initiateur est une erreur d’opérateur, les corrections inhérentes viennent d’abord : un scellé ou un verrou sur la vanne de vidange, ou une seconde vanne d’isolement, réduisent la fréquence de l’erreur elle-même.

Surpression de V-100 :  
trois scénarios y mènent : un bouchon d’hydrate dans la ligne 3 (les propres 0.1 par an de l’équipe, deux bouchons en 20 ans), PV-100 bloquée en position fermée, et la mesure de PIC-100 qui lit trop bas. Le déclenchement de haute pression de V-100 (PIT-100 HH, qui ferme FV-100) est retenu dans chacun comme une SIF de SIL 2. Dans les scénarios de PV-100 et de PIC-100, DWSIM a refusé l’alarme PIT-100 parce qu’elle partage PIT-100 avec le déclenchement. Dans le scénario de PV-100 bloquée en position fermée, le déclenchement a réussi parce qu’il arrive à 03:45 dans le calcul dynamique, avec la défaillance à 01:00. Les trois scénarios s’additionnent pour donner $3\times10^{-3}$ par an contre $10^{-6}$, la plus basse fréquence tolérable des trois. L’événement nécessite une réduction de risque de 300000, au-delà de SIL 3, de sorte que la conception doit changer. Le modèle stationnaire de l’étude HAZOP montre que V-100 peut atteindre 44 bar g contre sa pression de conception estimée de 31.9 bar g, si bien qu’une soupape de sûreté dimensionnée pour la sortie bloquée (1.13 t/h, orifice D) ou une pression de conception supérieure à 44 bar g est ce que l’équipe regarde en premier.

Surpression de V-200 :  
lorsque PV-200 se bloque en position fermée, la défaillance de la boucle du BPCS à 0.1 par an est multipliée par la présence de quelqu’un dans la zone (0.1, parce que les rondes durent 2.4 h par jour) et par l’inflammation du rejet (0.3). Le déclenchement de haute pression de V-200 (PIT-200 HH, qui ferme LV-100 et met PIC-200 en manuel) est retenu comme une SIF de SIL 2 avec une PFD de $3\times10^{-3}$, et DWSIM a refusé l’alarme PIT-200 parce qu’elle partage le transmetteur. L’événement vient à $9\times10^{-6}$ par an, à moins de $10^{-5}$, et le SIL 2 retenu suffit. Son brouillon de SRS donne au déclenchement 02:05 après la défaillance, un temps de sécurité du procédé de 600 s, un temps de réponse de 60 s et un intervalle d’essai de validation de 12 mois.

Au total, un événement dangereux est dans le critère et trois le dépassent. Les conseils de DWSIM reprennent les trois événements au-dessus du critère, l’arrêt sur pression haute de V-100, qui devrait aller au-delà de SIL 3, et la fréquence propre à l’équipe pour le scénario d’hydrate. Le rapport de l’étude d’exemple (14 pages) est publié avec les tutoriels, ainsi que le classeur Excel.

#### Limites

- Les nombres du catalogue sont des valeurs typiques tirées de sources ouvertes. Une entreprise qui a ses propres données, ou son propre critère de risque, les place dans une copie du catalogue et dans l’onglet Critère.

- DWSIM vérifie une couche par rapport au modèle seulement lorsque l’étude HAZOP a exécuté sa cause : les arrêts et les alarmes exigent une exécution dynamique, et les soupapes de sécurité exigent le dimensionnement en régime permanent de la cause. Une couche que le schéma de procédé n’a pas, comme une soupape de sécurité prévue, reste non vérifiée.

- Les facteurs et les PFD que l’équipe saisit sont de la responsabilité de l’équipe. Une SIF créditée en dessous du PFD du catalogue pour son SIL exige la vérification du SIL de sa conception.

- Le SRS est un brouillon. L’équipe le complète et le vérifie par rapport à IEC 61511-1 avant la conception de la SIF.

#### Références

Center for Chemical Process Safety, Layer of Protection Analysis: Simplified Process Risk Assessment, AIChE, New York, 2001.

Center for Chemical Process Safety, Guidelines for Initiating Events and Independent Protection Layers in Layer of Protection Analysis, Wiley/AIChE, Hoboken, 2015.

Center for Chemical Process Safety, Guidelines for Enabling Conditions and Conditional Modifiers in Layer of Protection Analysis, Wiley/AIChE, Hoboken, 2013.

IEC 61511-1:2016, Functional safety, Safety instrumented systems for the process industry sector, Part 1: Framework, definitions, system, hardware and application programming requirements, International Electrotechnical Commission, Geneva, 2016.

EGPC-PSM-GL-015, Layer of Protection Analysis (LOPA) Guideline, EGPC PSM committee.

Kenexis, SIS Engineering Handbook, free edition.

Committee for the Prevention of Disasters, Guidelines for Quantitative Risk Assessment (Purple Book), CPR 18E, The Hague, 1999.

API Standard 520, Sizing, Selection, and Installation of Pressure-relieving Devices, Part I, Sizing and Selection, 10th ed., American Petroleum Institute, Washington, 2020.

