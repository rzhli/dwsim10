# Gestion des modifications

#### Présentation {#présentation-4}

Une installation change après ses études de dangers : une consigne monte, une alarme se déplace, une vanne est remplacée, un composé arrive. OSHA 29 CFR 1910.119(l) \[1\] et les lignes directrices du CCPS \[2, 3\] demandent à l’entreprise d’examiner chaque modification avant sa mise en service, de former les opérateurs et de contrôler l’installation avant le démarrage (la revue de sécurité avant démarrage de 1910.119(i)). Pour cet examen, il faut savoir ce que la modification touche.

La gestion des modifications (MOC) de DWSIM compare le schéma de procédé ouvert, qui est l’installation après la modification, avec l’installation d’avant. Elle évalue chaque condition de fonctionnement par rapport à ses limites, et trouve ce que la modification atteint dans l’étude HAZOP (Section [§](254-etude-hazop.md#sec:hazop)), l’APR, l’étude LOPA (Section [§](255-etude-lopa.md#sec:lopa)) et la formation des opérateurs. Elle exécute à nouveau les causes atteintes sur la nouvelle installation, et elle conserve le dossier de la modification jusqu’à sa clôture. Tout ce que l’assistant IA propose attend la décision de l’équipe.

La gestion des modifications fait partie de DWSIM Patreon, niveau 2 (Premium), dans l’interface classique et dans l’interface multiplateforme. Lorsque l’abonnement est actif, le menu **Sécurité** (*Process Safety*) contient l’entrée **Gestion des modifications** (*Management of Change*). La fenêtre comporte les onglets **Références** (*Baselines*), **Modifications** (*Changes*), **Comparaison** (*Comparison*), **Impact**, **Requantification**, **Documents** et **Registre** (*Record*), dans l’ordre du travail, et les boutons **Nouvelle modification** (*New change*), **Supprimer** (*Delete*), **Enregistrer** (*Save*) et **Exporter le rapport...** (*Export report...*) en haut. Le bouton **Conseils** (*Hints*), à côté d’eux, affiche et masque le panneau des conseils à droite des onglets. La fenêtre s’ouvre sur l’onglet Références tant que le schéma de procédé n’a pas de modification, et sur l’onglet Modifications dès qu’il en a une. La ligne grise au bas de la fenêtre indique où en est la modification sélectionnée : si elle a été comparée, les lignes d’impact et les documents encore en attente, et les points du registre encore ouverts. Les libellés de la fenêtre sont en anglais, et chaque modification a sa propre langue (anglais ou portugais) pour le rapport et pour les réponses de DWSIM. Les modifications et les références sont conservées dans le fichier de simulation.

#### Références

Une référence est une copie du schéma de procédé conservée dans le fichier de simulation : les objets et leurs connexions, les composés, les paquets de propriétés, les réactions, ainsi que les verrouillages et les scénarios de la formation des opérateurs. Les études n’en font pas partie, parce que les nombres des études représentent déjà l’installation avant la modification. L’équipe crée une référence dans l’onglet Références lorsque le schéma de procédé est l’installation qu’elle a étudiée, et coche les études dont la référence est l’installation. Dans l’exemple de cette section, l’installation de séparation à deux étages des sections HAZOP et LOPA, la référence conserve 31 objets en 137 ko. Lorsqu’une modification est clôturée, une nouvelle référence de l’installation après la modification devient la plus récente.

#### Modifications et installation avant celles-ci

**Nouvelle modification** numérote la modification (MOC-001, MOC-002, ...) et la compare avec la dernière référence. L’onglet Modifications contient le titre, la description, le demandeur, le type (permanente, temporaire, urgente ou remplacement à l’identique), la date à laquelle une modification temporaire prend fin, l’état (brouillon, présélection, examen, approuvée, mise en œuvre, clôturée) et la langue. À la place d’une référence, l’installation avant la modification peut être un autre fichier de simulation, que DWSIM lit en XML sans l’ouvrir. Le schéma de procédé ouvert est toujours l’installation après la modification.



<a id="fig:moc_changes"></a>
![L’onglet Modifications avec la modification de l’exemple, MOC-001, en anglais, et la même modification en portugais, MOC-002.](images/screens_moc/moc_01_changes.png)

*Figure 1: L’onglet Modifications avec la modification de l’exemple, MOC-001, en anglais, et la même modification en portugais, MOC-002.*



Dans l’exemple, l’exploitation veut envoyer plus de gaz vers le collecteur de gaz combustible, et elle demande donc de faire passer de 8 à 9 bar la consigne de PIC-200, qui régule la pression de V-200. La modification fait aussi passer l’alarme H de PIT-200 de 10.5 à 11 bar, afin qu’elle ne retentisse pas en fonctionnement normal. L’alarme HH à 12 bar et l’arrêt sur pression haute de V-200 restent tels quels.

#### La comparaison

L’onglet Comparaison reconstruit les objets de l’installation avant la modification à partir de leur XML, avec les types du schéma de procédé ouvert, de sorte que les deux installations lisent leurs valeurs par les mêmes propriétés, noms et unités. Le Tableau [1](#tab:moc_kinds) énumère ce que la comparaison examine.



<a id="tab:moc_kinds"></a>



| **Type** | **Ce qui est comparé** |
|:---|:---|
| Objets | Les objets ajoutés, supprimés et renommés ; les connexions, par identifiant d’objet |
| Entrées | Les propriétés modifiables des opérations unitaires et des courants d’alimentation ; la consigne, les gains, le mode et la plage de sortie des régulateurs ; la pression de tarage et l’orifice des soupapes de sécurité |
| Alarmes | Les alarmes H, HH, L et LL des instruments et la variable qu’elles mesurent |
| Verrouillages | Les verrouillages de la formation des opérateurs, champ par champ |
| Modèles | Composés, paquets de propriétés et réactions |
| Conditions de fonctionnement | Évaluées par rapport à leurs limites |

Tableau 1: Ce que la comparaison examine.



Une condition de fonctionnement est retenue lorsqu’une limite la surveille et que la modification franchit la limite, ou supprime plus de 25 % de la marge par rapport à elle. Les limites sont les alarmes des instruments, la pression de tarage d’une soupape de sécurité par rapport à la pression de son entrée, et les limites de conception des études HAZOP par rapport à la pression et à la température les plus élevées des courants de l’équipement. La condition avant la modification est évaluée par rapport à la limite d’avant, et la condition après par rapport à la limite d’après, de sorte qu’un tarage de soupape qui baisse apparaît même lorsque la pression reste la même. Un courant qu’aucune limite ne surveille est retenu lorsque sa pression varie de plus de 5 %, sa température de plus de 10 K, son débit massique de plus de 10 % ou une fraction molaire de plus de 0.02. Chaque différence est *au-delà d’une limite*, demande de *l’attention* (une marge qui a diminué, une protection qui a changé), ou est *modifiée*. Dans l’exemple, la comparaison trouve les deux modifications, qui demandent toutes deux de l’attention.



<a id="fig:moc_comparison"></a>
![La comparaison de MOC-001 : l’alarme H de PIT-200 et la consigne de PIC-200.](images/screens_moc/moc_03_comparison.png)

*Figure 2: La comparaison de MOC-001 : l’alarme H de PIT-200 et la consigne de PIC-200.*



#### Ce que la modification atteint

L’onglet Impact énumère les parties des études, de la formation des opérateurs ou d’une présélection que la modification atteint, chacune avec sa raison. Un nœud HAZOP est atteint lorsqu’un de ses objets a changé, une cause lorsque son objet ou l’une de ses protections a changé, et une déviation lorsqu’une condition du nœud s’est rapprochée d’une limite dans son sens. L’APR énumère les fuites de chaque ligne ou équipement dont l’inventaire ou les conditions ont changé. La LOPA énumère les scénarios dont les objets ou les couches ont changé, et les SIF dont le verrouillage, les capteurs ou les éléments finaux ont changé. La formation énumère les opérateurs des alarmes, des verrouillages et des régulateurs modifiés, et les scénarios OTS qui utilisent les objets modifiés. La modification d’une alarme n’atteint que ce qui dépend de ce niveau d’alarme : une protection par alarme qui énumère ce niveau, et un verrouillage ou une SIF qui le lit. Lorsque le schéma de procédé n’a pas d’étude, une présélection sur le modèle prend leur place, et elle recommande une étude HAZOP lorsqu’elle trouve quelque chose de grave.

L’équipe marque chaque élément comme revalidé ou sans objet, avec une note, et une nouvelle comparaison conserve les réponses. Les listes **Étude** (*Study*) et **État** (*Status*) en haut affichent les lignes d’une étude ou celles encore en attente, et les boutons à côté de **Marquer les lignes sélectionnées** (*Mark the selected lines*) répondent à plusieurs lignes sélectionnées à la fois. Dans l’exemple, la modification atteint 20 éléments : le nœud 3 V-200 et six de ses causes dans chaque étude HAZOP, le scénario 6 (PV-200 se ferme en défaut) dans chaque étude LOPA par sa couche d’alarme PIT-200, et quatre éléments de formation.



<a id="fig:moc_impact"></a>
![L’impact de MOC-001.](images/screens_moc/moc_04_impact.png)

*Figure 3: L’impact de MOC-001.*



#### Les nombres avant et après

L’onglet Requantification exécute à nouveau, sur le schéma de procédé ouvert, la quantification en régime permanent et, sur demande, les exécutions dynamiques des causes HAZOP atteintes, et il vérifie à nouveau les couches des scénarios LOPA qui les suivent. Il travaille sur des copies des études, de sorte que les études conservent les nombres que l’équipe a approuvés, et ce sont les nombres d’avant la modification. Une étude HAZOP démarre ses exécutions dynamiques à partir d’un état enregistré, ce qui annulerait la modification. Les exécutions démarrent donc d’une copie temporaire de l’état, avec les champs que la modification a changés par-dessus, et DWSIM supprime la copie après les exécutions. Le Tableau [2](#tab:moc_example) donne les nombres de l’exemple pour la cause dans laquelle PV-200 se ferme en défaut.



<a id="tab:moc_example"></a>



| **Nombre**                        | **Avant** | **Après** |
|:----------------------------------|:----------|:----------|
| Première alarme (H de PIT-200)    | 02:15     | 02:25     |
| Limite (HH et arrêt à 12 bar)     | 03:00     | 02:55     |
| Temps de sécurité du procédé      | 00:45     | 00:30     |
| Arrêt sur pression haute de V-200 | 03:05     | 03:00     |

Tableau 2: PV-200 se ferme en défaut, avant et après MOC-001 (exécution dynamique, défaut à 01:00).



Avec V-200 à 9 bar, l’alarme H arrive plus tard et la limite plus tôt, de sorte que l’opérateur dispose de 30 s au lieu de 45 s. L’arrêt agit toujours avant que la limite HH ne soit atteinte, et la vérification de la SIF dans l’étude LOPA est donc toujours satisfaite. Une limite qui arrive plus tard est lue comme modifiée, et non comme meilleure, parce que la modification peut avoir déplacé l’alarme ou l’arrêt qui fixe la limite.



<a id="fig:moc_before_after"></a>
![L’onglet Requantification de MOC-001 : 12 causes, 8 exécutions dynamiques et 2 scénarios LOPA.](images/screens_moc/moc_05_before_after.png)

*Figure 4: L’onglet Requantification de MOC-001 : 12 causes, 8 exécutions dynamiques et 2 scénarios LOPA.*



#### Les documents

L’onglet Documents énumère les documents que la modification demande à l’équipe de réviser, chacun avec sa raison. DWSIM construit la liste à partir de trois sources :

- **Les différences :** si un objet est ajouté, supprimé ou connecté autrement, la liste retient le schéma de procédé (PFD), le P&ID, la liste des lignes, des équipements ou des instruments, les isométriques, le plan d’implantation ou la configuration du système de conduite, ainsi que la fiche technique d’un nouvel équipement. Une alarme modifiée demande la liste des alarmes et consignes, un verrouillage modifié la matrice des causes et effets, la pression de tarage ou l’orifice d’une soupape de sécurité les calculs et fiches techniques des dispositifs de décharge, une condition d’un courant le bilan thermique et matière, et une entrée d’un équipement sa fiche technique.

- **Les études :** le rapport de chaque étude HAZOP, APR et LOPA ayant des éléments dans l’onglet Impact, et le matériel de formation des opérateurs lorsque la modification atteint des scénarios de formation.

- **La présélection :** les documents de chaque question du questionnaire dont la réponse est Oui, comme les fiches de données de sécurité pour un nouveau composé, la spécification des exigences de sécurité pour une SIF, et les procédures.

Sur chaque ligne, l’équipe saisit le numéro du document, la révision qui porte la modification, le responsable et une note, et fixe l’état à En attente, Révisé ou Sans objet. **Révisé** (*Revised*), **Sans objet** (*Not applicable*) et **En attente** (*Pending*) marquent toutes les lignes sélectionnées, et la liste **État** (*Status*) filtre le tableau. **Ajouter un document** (*Add document*) ajoute un document que seule l’équipe connaît, et **Supprimer le document** (*Remove document*) le retire. Si une ligne que DWSIM a énumérée n’exige pas de révision, marquez-la Sans objet avec une note. La liste suit la modification tant qu’elle est ouverte : lorsque l’équipe compare à nouveau ou répond à la présélection, les lignes conservent leurs réponses, de nouvelles lignes arrivent et une ligne dont la raison a disparu s’en va. Une fois la modification clôturée, la liste reste telle qu’elle était.

**Écrire les brouillons...** (*Write drafts...*) écrit, à partir du schéma de procédé ouvert, les documents que DWSIM peut générer, dans un dossier que vous choisissez. Si plusieurs lignes sont sélectionnées, il écrit ces lignes ; sinon il écrit toutes les lignes qu’il peut. La colonne Brouillon indique ce que DWSIM peut écrire pour chaque ligne et, une fois qu’il les a écrits, les fichiers et la date. Les brouillons sont :

- le PFD avec le tableau des courants, le P&ID avec les objets modifiés et ajoutés marqués, la fiche technique d’un équipement, le plan d’implantation et les isométriques de tuyauterie, tous dessinés par CADCraft (si CADCraft n’est pas installé, le PFD est l’image du schéma de procédé avec la modification marquée) ;

- le bilan thermique et matière du générateur de rapports, en PDF et Excel ;

- la liste des équipements, la liste des instruments, la liste des alarmes et consignes et la matrice des causes et effets, sous forme de classeurs Excel écrits à partir du modèle, dans lesquels les lignes des objets que la modification a touchés sont remplies et indiquent ce qui a changé ;

- la liste des lignes, sous forme de fichier CSV ;

- le brouillon de la spécification des exigences de sécurité de chaque SIF de l’étude LOPA, sous forme de classeur Excel ;

- le rapport de chaque étude HAZOP et LOPA, et le classeur d’inventaire d’une APR.

DWSIM n’a pas de générateur pour la configuration du système de conduite, les calculs des dispositifs de décharge, les fiches de données de sécurité, le matériel de formation, les procédures et le plan d’urgence, ni pour les documents que l’équipe a ajoutés. Un brouillon est le point de départ de la révision, et l’état de la ligne reste donc à l’équipe.



<a id="fig:moc_documents"></a>
![L’onglet Documents de MOC-001 : huit documents de DWSIM et un que l’équipe a ajouté.](images/screens_moc/moc_07_documents.png)

*Figure 5: L’onglet Documents de MOC-001 : huit documents de DWSIM et un que l’équipe a ajouté.*



#### Le registre et la clôture

L’onglet Registre contient la présélection (douze questions, auxquelles DWSIM répond à partir de la comparaison et de l’impact lorsqu’il le peut, et que l’équipe complète ou modifie), les actions, les approbations et la revue de sécurité avant démarrage (huit points). Une ligne au-dessus de ces parties énumère ce qui sépare encore la modification de sa clôture, y compris les documents encore en attente. **Clôturer la modification...** (*Close the change...*) la clôture, avec les points encore ouverts écrits dans la note de clôture. Chaque étude HAZOP, APR et LOPA que la modification a atteinte reçoit une révision portant le numéro de la modification et ses éléments, que les rapports de ces études affichent. Une nouvelle référence de l’installation après la modification devient la plus récente.



<a id="fig:moc_record"></a>
![La présélection de MOC-001, avec les réponses de DWSIM et celles de l’équipe.](images/screens_moc/moc_06_record.png)

*Figure 6: La présélection de MOC-001, avec les réponses de DWSIM et celles de l’équipe.*



La présélection et la revue avant démarrage posent les questions d’un questionnaire, et la ligne au-dessus du tableau de présélection le nomme. Une entreprise qui a son propre questionnaire de gestion des modifications peut le charger à la place de celui de DWSIM. **Exporter le questionnaire...** (*Export questionnaire...*) écrit le questionnaire actuel dans un fichier JSON, qui est le point de départ du questionnaire propre à l’entreprise, et **Importer le questionnaire...** charge un fichier. Le fichier contient un champ `Name`, une liste `Screening` et une liste `Pssr`. Chaque question a une `Key`, son `Text` en anglais et son `TextPt` en portugais, une `Rule` et une liste `Documents`. La règle est la clé de la question de DWSIM dont la réponse automatique est reprise par la question (`chemistry`, `limits`, `safeguards`, `equipment`, `studies`, `sif`, `training`, `documents`, `temporary`, `people` ou `newstudy` dans la présélection) ; si elle est vide, seule l’équipe répond. La liste `Documents` contient ce qui va dans l’onglet Documents lorsque la réponse est Oui : un type que DWSIM connaît (`pfd`, `pid`, `balance`, `equipment`, `lines`, `instruments`, `alarms`, `cause-effect`, `control`, `relief`, `layout`, `isometrics`, `sds`, `srs`, `training`, `procedures`, `emergency`) ou le nom d’un document de l’entreprise. La modification en cours prend le questionnaire importé tant qu’elle est ouverte, et les nouvelles modifications du schéma de procédé aussi ; les réponses aux questions qui gardent leur clé sont conservées. Chaque modification conserve sa propre copie, de sorte qu’un questionnaire chargé plus tard ne réécrit pas le registre d’une modification clôturée. **Utiliser celui de DWSIM** (*Use DWSIM’s*) revient au questionnaire de DWSIM.

#### Marques, rapport et assistant IA

**Marquer sur le schéma de procédé et en 3D** (*Mark on the flowsheet and in 3D*) place un halo sur les objets modifiés (orange) et ajoutés (vert) du schéma de procédé, et les met en évidence et les étiquette dans la fenêtre 3D. **Exporter le rapport...**, en haut de la fenêtre, écrit le rapport en Word et PDF, le classeur et le P&ID avec la modification marquée. Le rapport comporte une section sur les documents et nomme le questionnaire de la présélection. Sur le P&ID, les lignes, équipements et instruments marqués prennent la couleur de leur marque. Le panneau Conseils énumère les constats des vérifications de DWSIM sur la modification : une comparaison manquante, une condition au-delà d’une limite, une soupape de sécurité ou un verrouillage avec des éléments en attente, des nombres qui se dégradent sans action, un objectif SIL qui a augmenté, une modification temporaire au-delà de sa date, une formation en attente une fois la modification approuvée, des documents en attente une fois la modification mise en œuvre, et une modification en service sans sa revue avant démarrage. L’assistant IA lit la modification par ses outils, écrit des conseils, et peut laisser une proposition (une description, des réponses de présélection et des actions), qui n’entre dans la modification que lorsque l’équipe l’accepte. Seule l’équipe approuve, met en œuvre ou clôture une modification, répond aux éléments d’impact, marque les documents et signe les approbations. **Cartouche du document...** (*Document form...*) choisit le cartouche du rapport, Petrobras N-381 ou ISO 7200, et en remplit les champs (section [Cartouches des documents](247-plans-avec-cadcraft.md#sec:document_forms)).

Les modifications vont aussi dans le rapport de simulation. Lorsque le schéma de procédé a une modification et que l’abonnement est Premium, la fenêtre Rapport du menu Résultats propose la section **Gestion des modifications** (*Management of Change*), dans laquelle vous cochez les modifications que le rapport reprend. La section est écrite avec les autres sections du rapport, en PDF, Word, Excel ou HTML.

#### Limites

- La comparaison lit ce que contient le schéma de procédé. Une modification hors du modèle, comme une nouvelle procédure, un nouveau matériau de construction ou un changement d’effectif, exige les réponses de l’équipe dans la présélection.

- Le modèle en régime permanent prend les conditions du schéma de procédé ouvert telles quelles. Si la modification déplace le point de fonctionnement, le schéma de procédé doit être résolu au nouveau point avant la comparaison.

- La requantification exécute les causes que la modification atteint. Une cause que la modification affecte par un autre chemin, que les liens de l’étude ne montrent pas, exige l’examen de l’équipe ou une requantification de toute l’étude dans la fenêtre HAZOP.

- DWSIM conserve des noms et des dates comme approbations ; il n’a ni utilisateurs, ni signatures, ni notifications. Une entreprise qui en a besoin conserve aussi la modification dans son système de flux de travail et joint le rapport.

#### Références

OSHA 29 CFR 1910.119, Process Safety Management of Highly Hazardous Chemicals, paragraphs (i) Pre-startup safety review and (l) Management of change, U.S. Department of Labor.

Center for Chemical Process Safety, Guidelines for the Management of Change for Process Safety, Wiley/AIChE, Hoboken, 2008.

Center for Chemical Process Safety, Guidelines for Risk Based Process Safety, Wiley/AIChE, Hoboken, 2007.

