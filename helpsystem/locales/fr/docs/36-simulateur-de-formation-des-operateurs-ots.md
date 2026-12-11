# Simulateur de formation des opérateurs (OTS)

#### De quoi il s’agit

Un simulateur de procédé répond à la question *que ferait l’installation ?* Un simulateur de formation des opérateurs en pose une autre : *que ferait l’opérateur ?* Le simulateur de formation des opérateurs (OTS) (*Operator Training Simulator*) transforme un schéma de procédé dynamique de DWSIM en banc de formation. Un instructeur fait tourner l’installation à la vitesse choisie, la fige pendant qu’il parle, injecte des défauts et note le stagiaire. Le stagiaire conduit l’installation depuis un écran de salle de commande avec des faces avant, des alarmes, des tendances et des verrouillages, et ne voit jamais le schéma de procédé. Les simulateurs de formation de ce type sont une pratique courante dans les industries de procédé, et les raisons de les utiliser (démarrages plus sûrs, moins de déclenchements, opérateurs qui ont déjà vu la situation anormale avant qu’elle ne se produise) sont bien documentées .

L’OTS fait partie de DWSIM Patreon, niveau 3 (Premium+), dans les deux interfaces : l’interface classique sous Windows et l’interface multiplateforme sous Windows, Linux et macOS. Une fois l’abonnement actif, un menu **Formation des opérateurs** (*Operator Training*) apparaît dans la barre de menus principale avec cinq entrées : **Poste instructeur** (*Instructor Station*), **Panneau opérateur** (*Operator Panel*), **Écrans opérateur** (*Operator Screens*), **Éditeur des écrans opérateur** (*Operator Screens Designer*) et **Poste opérateur (distant)** (*Operator Station (Remote)*). Les fichiers, les scénarios et les écrans sont identiques dans les deux interfaces, de sorte qu’un instructeur sur l’une peut remettre un cas à un stagiaire sur l’autre.

Le système comprend six parties, toutes construites sur le schéma de procédé dynamique décrit plus haut dans ce chapitre :

- **La session de formation**, qui possède l’horloge : une intégration cadencée avec un facteur de vitesse, gel et pas unique, instantanés et retour en arrière, et un journal de tout ce qui se passe.

- **Le poste instructeur**, la fenêtre où l’instructeur pilote la session : scénarios, dysfonctionnements, instantanés, journal et score.

- **Le côté opérateur** : un panneau opérateur généré avec une tuile par régulateur, vanne et équipement, et des écrans opérateur conçus qui ressemblent au P&ID de l’installation, tous deux avec des faces avant, un bandeau d’alarmes et des tendances.

- **Alarmes et verrouillages** : un récapitulatif des alarmes avec acquittement, et un système de sécurité avec logique de déclenchement, verrouillage, contournement, réarmement et première cause.

- **Les sorties de la session** : un serveur OPC UA pour les IHM externes et les bancs d’essai d’automates, et des postes opérateur distants qui répliquent la session sur d’autres PC.

- **Un solveur de réseau pression-débit** qui équilibre à chaque pas les débits à travers les vannes en série et autour des mélangeurs.

Les scénarios, les écrans opérateur et la logique de verrouillage sont stockés dans le fichier du schéma de procédé (.dwxmz). Enregistrez le schéma de procédé après avoir modifié l’un d’eux, et un collègue qui ouvre le même fichier obtient les mêmes exercices, écrans et déclenchements.

Les sections ci-dessous suivent l’ordre dans lequel vous mettriez en place un cours : préparer l’installation, apprendre les commandes de l’instructeur, ajouter des défauts, les regrouper en scénarios notés, construire ce que voit le stagiaire, et enfin exécuter une session. Un cours pratique complet avec une installation d’exemple est disponible sur le site DWSIM Tutorials, dans la section Formation des opérateurs.

#### Préparation du modèle d’installation

Un simulateur de formation vaut ce que vaut l’installation qui le sous-tend. En mode dynamique, deux sortes d’objets se partagent le travail : les **rétentions** (séparateurs, réservoirs, pompes, réchauffeurs, refroidisseurs, échangeurs de chaleur, réacteurs) accumulent la matière et l’énergie et fixent la pression des courants qui les entourent ; les **vannes** transforment une différence de pression en un débit par l’équation de Kv. Un courant situé entre une rétention et une vanne a donc une pression donnée par la rétention et un débit donné par la vanne. Les courants d’alimentation et de produit qui ne touchent rien d’un côté conservent la spécification que vous leur donnez : une pression fixe (un collecteur) ou un débit fixe.

Avant qu’un schéma de procédé puisse être utilisé par l’OTS, passez cette liste en revue une fois :

1.  Résolvez-le d’abord en régime permanent. Une exécution dynamique a besoin d’un point de départ cohérent.

2.  Donnez à chaque rétention un volume et une hauteur (onglet Dynamics de l’éditeur de l’objet). Les cuves ont par défaut un volume nul, ce qui produit des pics de pression immédiats.

3.  Mettez chaque vanne de régulation dans un mode Kv (Kv général, liquide, gaz ou vapeur) et saisissez un Kv réaliste ; l’outil de dimensionnement en régime permanent de la vanne vous en donne un. Définissez la relation ouverture/Kv et, si vous voulez un actionneur réaliste, une constante de temps et un retard.

4.  Donnez aux pompes une conductance d’écoulement, un volume, une vitesse nominale et une vitesse cible, afin qu’un déclenchement puisse les arrêter ; ajoutez de l’inertie et un couple moteur si vous voulez une décélération libre.

5.  Définissez les spécifications des courants : Débit sur les alimentations fixes, Pression partout ailleurs.

6.  Ajoutez un indicateur (analogique, numérique ou de niveau) pour chaque variable que le stagiaire doit voir, avec ses limites d’alarme LL, L, H et HH.

7.  Créez une planification avec un intégrateur et un pas (5 s est un bon début), exécutez-la pendant quelques minutes de temps simulé et enregistrez l’état obtenu comme état initial du schéma de procédé de la planification. L’OTS restaure cet état chaque fois qu’une session démarre à neuf ; sans lui, chaque exécution démarre là où la précédente s’est terminée.

8.  Enregistrez le fichier.




![L’installation d’exemple du cours tutoriel en mode dynamique : un séparateur gaz-liquide avec une boucle de pression, une boucle de niveau, trois vannes Kv et cinq indicateurs.](images/screens_ots/01_01_flowsheet.png)

*L’installation d’exemple du cours tutoriel en mode dynamique : un séparateur gaz-liquide avec une boucle de pression, une boucle de niveau, trois vannes Kv et cinq indicateurs.*



#### Le poste instructeur

Le poste instructeur (*Instructor Station*) possède la session de formation. Ouvrez-le depuis le menu Formation des opérateurs ; la fenêtre peut rester ouverte à côté du schéma de procédé, et les fenêtres du stagiaire sont distinctes.




![Le poste instructeur : barre d’outils, ligne d’état et onglet Scenarios.](images/screens_ots/02_01_instructor.png)

*Le poste instructeur : barre d’outils, ligne d’état et onglet Scenarios.*



##### La barre d’outils

|  |  |
|:---|:---|
| **Commande** | **Fonction** |
| **Start** | Démarre une session à neuf : restaure l’état initial de la planification, réinitialise les alarmes, les tendances et le score, puis exécute. Après un Freeze, le même bouton reprend l’exécution. |
| **Freeze** | S’arrête à la fin du pas courant et conserve tout. Utilisez-le pour expliquer quelque chose, pour prendre un instantané, ou avant d’en restaurer un. |
| **Step** | Résout exactement un pas. À partir de l’état inactif, il démarre aussi une session à neuf. |
| **Stop** | Termine la session. Le Start suivant repart de l’état initial. |
| **Speed (x)** | Secondes simulées par seconde d’horloge, de 0.1 à 20. Avec un pas de 5 s, 1x signifie un pas toutes les 5 s de votre temps et 10x un pas toutes les 0.5 s. Elle peut être modifiée pendant l’exécution. |
| **Schedule** | La planification dynamique que la session exécute (son intégrateur, son état initial et sa liste d’événements). |
| **Flowsheet in control panel mode** | Fait passer la fenêtre du schéma de procédé en mode panneau de commande, où le stagiaire peut manipuler les régulateurs et les vannes sur le dessin. Les fenêtres opérateur décrites plus bas conviennent mieux au stagiaire ; cette case à cocher sert aux démonstrations rapides. |
| **Operator panel..., Interlocks..., OPC UA..., Stations...** | Ouvrent le panneau opérateur, l’éditeur de verrouillages, le serveur OPC UA et la fenêtre des postes distants. |
| **P-F network** | Active (par défaut) ou désactive le solveur de réseau pression-débit. |

##### La ligne d’état

Pendant l’exécution de la session, la ligne d’état affiche quelque chose comme *RUNNING, Time 00:02:35, Step 31, 180 ms/step, Overruns 0, Failed steps 0, Alarms 1, Network: no junctions*. Time est le temps simulé depuis Start. Les millisecondes par pas indiquent combien de temps le dernier pas a pris à l’horloge ; la session attend pendant le reste du budget du pas, qui est le pas divisé par le facteur de vitesse. **Overruns** compte les pas qui ont dépassé leur budget. Quelques-uns sont sans conséquence ; un flot continu signifie que le facteur de vitesse est supérieur à ce que le PC peut fournir, il faut donc le réduire ou augmenter le pas d’intégration dans le Gestionnaire de dynamique (*Dynamics Manager*). **Failed steps** compte les pas que le solveur n’a pas pu terminer.

##### Instantanés et retour en arrière

L’onglet **Instantanés** (*Snapshots*) enregistre et restaure l’état complet de l’installation. **Enregistrer l’instantané** (*Save snapshot*) (avec un nom) ne fonctionne que lorsque la session est figée. **Restaurer** (*Restore*) ramène l’installation à un instantané et laisse la session figée afin que vous puissiez reprendre à partir de là. **Revenir en arrière** (*Backtrack*) rembobine l’installation d’un nombre de secondes simulées à l’aide de l’historien, ce qui nécessite **Enable historian** dans le Gestionnaire de dynamique. Les instantanés sont des états de schéma de procédé stockés ordinaires, ils sont donc enregistrés avec le fichier et peuvent servir d’état initial d’un scénario.

Une bonne utilisation du retour en arrière : lorsque le stagiaire vient de faire une mauvaise manœuvre, figez, revenez en arrière de 60 secondes, expliquez et reprenez. Le journal conserve les deux tentatives.

##### Le journal

L’onglet **Journal** liste tout ce qui s’est passé, avec son heure simulée et son heure d’horloge, dans des catégories que vous pouvez filtrer : Session (démarrée, arrêtée, reprise, scénario chargé, connexion des postes), Instructor (gel, pas, instantanés, retour en arrière, dysfonctionnements activés à la main), Operator (consigne modifiée, régulateur passé en manuel, vanne ouverte, pompe démarrée, alarme acquittée), Alarm (active ou effacée, avec la valeur), Trip (verrouillage déclenché, réarmé, contourné, première cause), Malfunction (armé, activé, effacé) et Solver (pas échoués et pourquoi, remarques sur le réseau). **Exporter en CSV** (*Export CSV*) écrit toute la liste pour le débriefing.

Les actions de l’opérateur sont détectées de deux façons. Tout ce qui est fait par les fenêtres de l’OTS est journalisé directement avec la formulation du stagiaire, par exemple *PID-012 set point -\> 2.5 bar*. Les modifications faites sur le schéma de procédé en mode panneau de commande sont repérées en comparant les régulateurs, les vannes et les interrupteurs entre les pas.

##### Lorsqu’un pas échoue

Les résolutions dynamiques échouent de temps en temps : un flash ne converge pas, une cuve se vide. L’intégrateur standard s’arrête. La session OTS, elle, restaure l’état d’avant le pas, écrit *Step failed to solve, plant held at the last good state* avec la raison dans la catégorie Solver, le compte dans Failed steps et essaie le pas suivant. Après dix échecs consécutifs, elle se fige elle-même et en indique la raison, afin qu’une installation défaillante ne s’emballe pas pendant que vous parlez au stagiaire. Les causes habituelles sont une vanne entièrement fermée sur une alimentation à débit fixe ou une rétention qui s’est vidée.

#### Dysfonctionnements

Une session de formation sert à s’exercer quand les choses tournent mal. L’instructeur injecte des dysfonctionnements dans l’installation en cours d’exécution depuis l’onglet **Dysfonctionnements** (*Malfunctions*) : une vanne qui reste bloquée, une pompe qui se déclenche, un capteur qui ment. Choisissez l’objet du schéma de procédé (la liste des dysfonctionnements n’affiche alors que les types qui s’y appliquent ; les deux défauts qui concernent toute l’installation apparaissent lorsqu’aucun objet n’est sélectionné), réglez une **gravité** de 0 à 1 et une **rampe** en secondes simulées pendant laquelle le défaut s’installe (zéro signifie un changement en échelon), puis appuyez sur **Activer** (*Activate*). **Désactiver** (*Deactivate*) efface le défaut et l’installation se rétablit autant que la physique le permet.

Les dysfonctionnements peuvent être activés pendant l’exécution ou lorsque la session est figée. Ils sont appliqués au début de chaque pas, avant que les régulateurs n’agissent, de sorte qu’un régulateur ne peut pas les annuler.




![L’onglet Malfunctions avec une vanne de niveau bloquée active.](images/screens_ots/03_01_malfunctions_tab.png)

*L’onglet Malfunctions avec une vanne de niveau bloquée active.*



|  |  |  |
|:---|:---|:---|
| **Dysfonctionnement** | **S’applique à** | **Ce qui se passe** |
| Vanne bloquée (*Valve stuck*) | Vanne | La tige s’arrête là où elle est. La vanne rejette ce que le régulateur écrit, de sorte que l’ouverture affichée est l’ouverture réelle. |
| Vanne défaillante fermée, défaillante ouverte (*Valve fails closed, fails open*) | Vanne | La tige se déplace jusqu’à 0 % ou 100 % pendant la rampe et ignore entre-temps le régulateur. |
| Vanne qui fuit (*Valve passing*) | Vanne | La vanne ne ferme plus de façon étanche : l’ouverture ne peut pas descendre sous la gravité multipliée par 100 %. |
| Déclenchement de pompe (*Pump trip*) | Pompe | La vitesse cible passe à zéro et la pompe ralentit à la vitesse que permet son inertie ; l’élévation de pression suit le carré de la vitesse. L’effacement du défaut redémarre le moteur. |
| Encrassement de l’échangeur (*Exchanger fouling*) | Échangeur de chaleur | La résistance d’encrassement croît à une vitesse proportionnelle à la gravité. |
| Perte d’utilité (*Utility loss*) | Réchauffeur, refroidisseur en mode à puissance fixe | La puissance chute à (1 - gravité) de sa valeur initiale, pendant la rampe. |
| Capteur figé, dérive, biais, pleine échelle, zéro (*Sensor frozen, drift, bias, full scale, zero*) | Transmetteur | La mesure cesse de se mettre à jour, dérive, est décalée ou reste bloquée en haut ou en bas de la plage. |
| Panne d’alimentation électrique (*Power failure*) | Toute l’installation | Toutes les pompes se déclenchent et tous les réchauffeurs et refroidisseurs perdent leur puissance. |
| Panne d’air instrument (*Instrument air failure*) | Toute l’installation | Toutes les vannes de régulation passent à leur position de sécurité (fermée, sauf si elle est indiquée comme ouverte en sécurité). |

#### Le bloc transmetteur

Dans DWSIM, les régulateurs et les indicateurs lisent la vraie valeur du procédé. Les instruments réels ont du retard, des délais, du bruit et des défaillances. Le **Transmetteur** (*Transmitter*) est une opération unitaire que l’OTS ajoute à la palette d’objets (son repère commence par XT-) : il se place entre une variable de procédé et celui qui la lit. Dans son éditeur, **Variable de procédé et alarmes...** (*Process value and alarms*) ouvre le même éditeur que celui d’un indicateur, où vous choisissez l’objet et la propriété à mesurer, les unités et les limites d’alarme. La **plage** (basse et haute, en unités d’affichage), une **constante de temps** du premier ordre, un **temps mort** et un écart-type de **bruit** complètent l’instrument. Pendant l’exécution de la session, l’éditeur affiche côte à côte la valeur vraie et la valeur mesurée.




![L’éditeur du transmetteur.](images/screens_ots/03_02_transmitter.png)

*L’éditeur du transmetteur.*



Pour qu’un régulateur lise l’instrument, ouvrez le régulateur et remplacez sa variable contrôlée par la Monitored Value du transmetteur. À partir de là, chaque dysfonctionnement de capteur devient une leçon. Avec un transmetteur de pression figé, le régulateur pense que rien ne change, la vraie pression dérive, et un indicateur qui lit encore la vraie valeur n’est pas d’accord avec la face avant ; le stagiaire doit remarquer ce désaccord et passer en manuel. Avec un transmetteur qui dérive, le régulateur éloigne lentement la vraie pression de la consigne alors que son propre affichage paraît parfait. Les alarmes d’un transmetteur sont calculées sur la valeur mesurée, comme dans un vrai système de conduite.

#### Scénarios, objectifs et notation

Un **scénario** est un exercice enregistré : où l’installation démarre, à quelle vitesse tourne l’horloge, quels défauts surviennent et quand, et ce que le stagiaire doit accomplir pour réussir. Les scénarios sont stockés dans le fichier du schéma de procédé, de sorte que le même exercice peut être exécuté par n’importe quel instructeur disposant du fichier. L’onglet **Scénarios** (*Scenarios*) les liste ; **Nouveau** (*New*) en ajoute un, **Tout enregistrer** (*Save all*) les écrit dans le schéma de procédé, et **Charger** (*Load*) fait du scénario sélectionné le scénario actif, en restaurant son état initial, en armant ses défauts et en réinitialisant ses objectifs.

Un scénario a un nom et une description, une planification, un état initial (n’importe quel état de schéma de procédé enregistré, y compris des instantanés), un facteur de vitesse de départ, une liste de **dysfonctionnements planifiés** (dysfonctionnement, cible, gravité, rampe et temps simulé auquel il se déclenche après Start) et une liste d’**objectifs**.

Chaque objectif a un type, une condition (une repère cible, une propriété, un opérateur de comparaison et une valeur ; ou un niveau d’alarme sur un indicateur ; ou le nom d’un verrouillage), des points en cas de réussite et, pour deux des types, une pénalité. Les échéances et les durées de maintien sont des secondes simulées après Start ; les valeurs sont dans les unités d’affichage du schéma de procédé.

|  |  |  |
|:---|:---|:---|
| **Type** | **Réussi lorsque** | **Notation** |
| **Reach** | La condition devient vraie avant l’échéance et le reste pendant la durée de maintien. | Tous les points en cas de réussite ; zéro si l’échéance est dépassée. |
| **Avoid** | La condition ne devient jamais vraie. | Chaque occurrence coûte la pénalité ; avec une pénalité de zéro, une seule occurrence fait échouer l’objectif. |
| **KeepInRange** | La propriété reste entre Min et Max pendant au moins la fraction requise de l’exercice (90 % par défaut). | Chaque seconde passée hors de la plage coûte la pénalité ; la fraction décide de la réussite ou de l’échec. |
| **OperatorAction** | Le stagiaire fait quelque chose dont le texte du journal contient le texte de l’action, avant l’échéance. | Tous les points en cas de réussite. |

Le texte que recherche un objectif OperatorAction est le texte que le journal enregistre. Faites l’action une fois sur le panneau opérateur, lisez sa ligne dans l’onglet Journal et copiez la partie qui l’identifie : *PID-012 set point* correspond à tout changement de consigne sur ce régulateur ; *PID-012 mode -\> MANUAL* correspond au passage en manuel. Les pénalités ne font jamais passer un objectif sous zéro.

Pendant l’exécution de l’exercice, l’onglet **Exercice** (*Exercise*) affiche chaque objectif avec son état (Pending, Passed, Failed), les points obtenus jusqu’ici et un détail tel que *outside for 42 s* ou *met at 00:03:10*. **Terminer l’exercice et noter** (*End exercise and score*) fige la session et décide des objectifs en attente d’après ce qui s’est passé jusqu’ici : un Reach qui n’a pas eu lieu échoue, un Avoid qui ne s’est jamais déclenché réussit. **Rapport...** (*Report*) ouvre le rapport d’exercice, un document Markdown avec le score, le résultat de chaque objectif, des décomptes (actions de l’opérateur, alarmes déclenchées, déclenchements de verrouillages, défauts injectés, pas échoués) et la chronologie complète, prêt à être enregistré et remis au stagiaire.




![L’onglet Exercise pendant un scénario.](images/screens_ots/04_02_exercise_tab.png)

*L’onglet Exercise pendant un scénario.*



Quelques règles font de bons scénarios. Un seul défaut par scénario au début ; ne combinez des défauts qu’une fois que le stagiaire maîtrise chacun séparément. Laissez au stagiaire une minute tranquille avant le premier défaut. Utilisez des rampes : un changement en échelon est un casse-tête, une rampe est une installation. Notez ce qui compte : un Avoid sur l’alarme HH, un KeepInRange sur la spécification du produit, un OperatorAction pour l’étape de procédure que vous enseignez. Gardez l’échéance généreuse la première fois et resserrez-la dans le scénario suivant.

#### Le panneau opérateur et les faces avant

Le stagiaire n’a jamais besoin de voir le schéma de procédé. Le **Panneau opérateur** (*Operator Panel*) est une fenêtre de salle de commande construite automatiquement à partir de l’installation : une tuile par régulateur, vanne, interrupteur, bloc d’entrée et équipement, un bandeau d’alarmes et une horloge. Ouvrez-le depuis le menu Formation des opérateurs ou avec **Panneau opérateur...** (*Operator panel*) sur le poste instructeur (*Instructor Station*). Sur un seul PC, placez-le sur un deuxième écran ; la section sur les postes distants explique comment l’exécuter sur le PC du stagiaire. L’horloge affiche le temps simulé et passe à l’ambre avec FROZEN ou STOPPED lorsque l’instructeur fige l’installation.




![Le panneau opérateur pendant une excursion de pression, avec un déclenchement.](images/screens_ots/05_01_operator_panel.png)

*Le panneau opérateur pendant une excursion de pression, avec un déclenchement.*



Une tuile de régulateur affiche PV, SP (saisissez une valeur et appuyez sur Entrée), OUT, la sortie manuelle (modifiable lorsque le régulateur est en manuel) et le mode, avec un bouton pour basculer entre AUTO et MANUAL ; le passage en manuel se fait sans à-coup. Une tuile de vanne affiche l’ouverture (avec *stuck* en rouge lorsqu’un dysfonctionnement a bloqué la tige), le débit qui la traverse, et soit une entrée Set pour une vanne manuelle, soit une note indiquant qu’un régulateur la pilote. Les tuiles d’interrupteur et d’entrée font ce que font les blocs du schéma de procédé. Les tuiles d’équipement sont des valeurs en lecture seule avec une ou deux actions : une pompe a une vitesse cible et des boutons Start/Stop, un réchauffeur ou un refroidisseur en mode à puissance fixe a une entrée Set duty, les cuves affichent la pression, la température et le niveau, et les colonnes affichent leurs conditions et leurs puissances de tête et de pied. Les indicateurs affichent leur valeur surveillée dans leurs propres unités, avec le niveau d’alarme en rouge lorsqu’ils sont en alarme. La disposition suit les recommandations habituelles pour les IHM de procédé : des gris calmes, la valeur de procédé en texte vif, la couleur réservée aux alarmes.

Chaque saisie, bouton et bascule passe par la session comme une **action de l’opérateur** : elle est appliquée au début du pas suivant et écrite dans le journal avec la formulation du stagiaire, de sorte que les objectifs peuvent s’y référer.

Sur les écrans opérateur décrits ensuite, un clic sur un symbole d’équipement, une bulle d’instrument ou un bouton configuré à cet effet ouvre une **face avant** : une petite fenêtre avec la même tuile que le panneau afficherait pour cet objet. Les faces avant sont la façon habituelle de conduire depuis un écran de type P&ID, le panneau étant gardé pour la vue d’ensemble.




![Une face avant de régulateur ouverte depuis sa bulle d’instrument sur un écran opérateur.](images/screens_ots/05_02_faceplate.png)

*Une face avant de régulateur ouverte depuis sa bulle d’instrument sur un écran opérateur.*



#### Écrans opérateur

Le panneau est généré ; les **Écrans opérateur** (*Operator Screens*) sont conçus. Ce sont des pages de type P&ID avec des symboles d’équipement, des conduites qui changent de couleur selon le courant, des bulles d’instrument dessinées selon ISA-5.1 , des valeurs en direct, des boutons, des tendances et des drapeaux qui permettent de passer d’un écran à l’autre. Ouvrez l’**Éditeur des écrans opérateur** (*Operator Screens Designer*) depuis le menu Formation des opérateurs.




![L’éditeur des écrans opérateur avec un widget de tendance sélectionné.](images/screens_ots/06_01_designer.png)

*L’éditeur des écrans opérateur avec un widget de tendance sélectionné.*



L’éditeur comporte une liste d’écrans (l’un d’eux marqué comme Home), une palette de widgets, une liste des objets du schéma de procédé, le canevas (glisser pour déplacer, poignées pour redimensionner, molette pour zoomer, bouton du milieu pour faire défiler) et une grille de propriétés pour le widget sélectionné. **Importer la disposition du schéma de procédé** (*Import layout from flowsheet*) construit un premier écran à partir de ce qui figure sur le dessin : un symbole d’équipement pour chaque opération unitaire à sa position dans le schéma de procédé, et une conduite pour chaque courant de matière, déjà liée au courant et colorée selon la phase. À partir de là, supprimez ce dont l’opérateur n’a pas besoin et ajoutez ce qu’une salle de commande affiche. **Enregistrer les écrans** (*Save screens*) les stocke dans le fichier du schéma de procédé.

|  |  |
|:---|:---|
| **Widget** | **Ce qu’il affiche ou fait** |
| Symbole d’équipement | Le dessin de l’objet dans le schéma de procédé, avec jusqu’à trois valeurs en direct en dessous ; un clic dessus dans la vue opérateur ouvre sa face avant. |
| Zone de valeur | Une propriété d’un objet, avec ses unités. |
| Étiquette de texte, cadre | Du texte statique ; un rectangle pour regrouper des éléments. |
| Conduite | Une polyligne avec une pointe de flèche. Liée à un courant de matière, elle est colorée selon la phase, la température, la pression, la fraction vapeur ou le débit massique, avec les mêmes échelles que celles du schéma de procédé ; un courant sans débit est dessiné estompé, de sorte qu’une vanne fermée apparaît comme une ligne morte. Styles de ligne pour les lignes de procédé, les signaux électriques (en tirets), les signaux pneumatiques et les liaisons logicielles, comme sur un P&ID. |
| Drapeau de navigation | Un bouton en forme d’étiquette qui ouvre un autre écran. |
| Bouton | Une action sur un objet : ouvrir la face avant, démarrer ou arrêter une pompe, ouvrir ou fermer une vanne, ou régler une propriété à une valeur. |
| Indicateur à barre | Une barre verticale entre un minimum et un maximum pour une propriété. |
| Bulle d’instrument ISA | Un cercle (instrument de terrain), un cercle dans un carré (affichage partagé), un hexagone (ordinateur) ou un losange dans un carré (automate), avec la marque d’emplacement et le texte du repère ; liée à un indicateur ou à un transmetteur, elle affiche la valeur en direct et le niveau d’alarme. Les bulles peuvent aussi rester non liées, comme un dessin, de sorte que l’écran puisse montrer l’instrumentation telle que l’installation la documente. |
| Tendance | Un enregistreur à bande d’un maximum de quatre plumes sur une fenêtre de temps. |

**Ouvrir la vue opérateur** (*Open operator view*) dans l’éditeur, ou **Écrans opérateur** dans le menu, ouvre le côté stagiaire : l’écran d’accueil avec les boutons Home et Back, un sélecteur d’écran, l’horloge, la ligne d’alarmes, et des boutons pour le panneau des faces avant et l’état des verrouillages. Un clic sur un symbole ouvre sa face avant, un clic sur un drapeau change d’écran, un clic sur un bouton exécute son action et la journalise avec le texte du bouton.




![Un écran de vue d’ensemble dans la vue opérateur, avec des bulles d’instrument, des lignes de signal et une tendance.](images/screens_ots/06_02_operator_view.png)

*Un écran de vue d’ensemble dans la vue opérateur, avec des bulles d’instrument, des lignes de signal et une tendance.*



#### Alarmes

Les alarmes sont la façon dont l’installation parle à l’opérateur. Dans l’OTS, elles proviennent des limites d’alarme des indicateurs et des transmetteurs (LL, L, H et HH, chacune avec sa propre case d’activation dans l’éditeur de l’objet), sont annoncées sur le panneau et sur les écrans, et se trouvent dans un **récapitulatif des alarmes** avec la discipline d’acquittement d’une salle de commande, dans l’esprit d’ISA-18.2 et d’EEMUA 191 .

L’indicateur calcule ses drapeaux à chaque pas ; la session surveille les drapeaux et transforme chaque changement en un enregistrement d’alarme et une ligne de journal, par exemple *PIT-001 H alarm ACTIVE (value 752.3 kPa)* puis *PIT-001 H alarm cleared*. HH et LL ont une priorité haute, H et L une priorité basse. Une alarme ne quitte le récapitulatif que lorsqu’elle est à la fois revenue à la normale et acquittée. Une alarme qui revient à la normale avant que personne ne l’ait acquittée reste listée comme *normal, unacked*, de sorte qu’une excursion fugace reste visible lorsque le stagiaire revient.

Le bandeau du panneau opérateur et la ligne d’alarmes des écrans affichent l’alarme non acquittée la plus récente et clignotent en rouge jusqu’à ce que tout soit acquitté. **Acquitter** (*Acknowledge*) sur le panneau acquitte tout en une fois. **Récapitulatif...** (*Summary*) ouvre le récapitulatif des alarmes, avec l’heure de déclenchement, le repère, le niveau, la priorité, la valeur au déclenchement, l’état, l’heure d’effacement et l’heure d’acquittement ; **Acquitter la sélection** (*Acknowledge selected*) et **Tout acquitter** (*Acknowledge all*) font ce que leur nom dit. Chaque acquittement est une action de l’opérateur dans le journal.




![Le récapitulatif des alarmes avec H et HH actives sur deux instruments.](images/screens_ots/07_01_alarm_summary.png)

*Le récapitulatif des alarmes avec H et HH actives sur deux instruments.*



#### Verrouillages

Un système instrumenté de sécurité déclenche l’arrêt de l’installation lorsque l’opérateur et les régulateurs n’ont pas réussi à la maintenir dans ses limites . L’OTS comporte un moteur de verrouillages : une logique de déclenchement avec des conditions, un délai, un maintien, des actions qui prennent le pas sur tout tant que le déclenchement dure, un contournement, un réarmement et un enregistrement de la première cause. **Verrouillages...** (*Interlocks*) sur le poste instructeur ouvre l’éditeur ; le même bouton sur le panneau opérateur et sur les écrans l’ouvre en mode opérateur (état uniquement, sans réarmement forcé).




![Un verrouillage dans l’onglet Configuration : une condition, deux actions.](images/screens_ots/08_01_interlocks_config.png)

*Un verrouillage dans l’onglet Configuration : une condition, deux actions.*



Chaque verrouillage a un nom, un indicateur d’activation, un indicateur de maintien (un déclenchement maintenu reste déclenché jusqu’à son réarmement ; un déclenchement non maintenu s’efface lorsque ses conditions disparaissent), une règle All/Any sur ses conditions, et un délai : les conditions doivent persister pendant ce nombre de secondes simulées avant le déclenchement. Les conditions sont de trois types : **Comparer** (*Compare*) (une propriété d’un repère comparée à une valeur), **Alarm active** (un niveau d’un indicateur) et **Interlock tripped** (un autre verrouillage, pour des déclenchements en cascade). Les actions sont **CloseValve** et **OpenValve** (la vanne est amenée à 0 % ou à 100 % et sa tige est verrouillée, de sorte que les régulateurs et l’opérateur ne peuvent pas la déplacer), **StopPump** (la vitesse cible est maintenue à zéro), **ControllerToManual** (avec une sortie donnée) et **SetProperty** (une propriété écrite à chaque pas). Les actions sont réappliquées au début de chaque pas, après les régulateurs et l’opérateur, de sorte que rien ne les annule tant que le déclenchement n’est pas levé.

L’onglet **État** (*Status*) liste chaque verrouillage avec son état (normal ; conditions remplies, temporisation ; TRIPPED ; bypassed), l’heure du déclenchement, la condition de **première cause** (*first-out*) (celle qui a complété le déclenchement, avec sa valeur) et les actions. **Réinitialiser** (*Reset*) lève un déclenchement maintenu et est refusé tant que les conditions persistent, le refus étant journalisé avec la première cause. **Force reset** le lève malgré tout et n’est proposé qu’à l’instructeur. **Bypass** laisse la logique s’évaluer et journaliser ce qu’elle aurait fait, sans agir, pour des scénarios de maintenance. **Trip now** déclenche à la main pour les essais.

#### Tendances

La session enregistre chaque plume que demande un widget de tendance de n’importe quel écran, un échantillon par pas, à partir du démarrage de la session (les 7200 derniers échantillons par plume : dix heures avec un pas de 5 s). Un écran ouvert plus tard affiche l’historique déjà enregistré. Un widget de tendance trace jusqu’à quatre plumes, chacune mise à l’échelle de sa propre plage, de sorte qu’une pression en kPa et un niveau en mètres partagent un graphique sans que l’un écrase l’autre ; la largeur de l’axe des temps est une propriété du widget, et le graphique se remplit depuis la gauche, puis défile. Les tendances sont le meilleur outil dont dispose le stagiaire pour repérer un dysfonctionnement lent (une défaillance de vanne en rampe, un capteur qui dérive) avant l’alarme. Mettez-en une sur l’écran d’accueil.




![Une tendance de la pression et du niveau du séparateur sur quinze minutes.](images/screens_ots/09_01_trend.png)

*Une tendance de la pression et du niveau du séparateur sur quinze minutes.*



#### Le serveur OPC UA

La session peut se publier elle-même comme un serveur OPC UA . Utilisez-le pour piloter une IHM tierce, pour consigner l’exercice dans un historien, pour connecter un émulateur d’automate exécutant une vraie logique de verrouillage, ou simplement pour observer l’installation depuis un client tel qu’UaExpert. **OPC UA...** sur le poste instructeur ouvre la fenêtre : choisissez un port (4840 est la valeur par défaut d’OPC UA), les politiques de sécurité à proposer (non sécurisée, ou signature et chiffrement avec Basic256Sha256, ou les deux) et appuyez sur **Démarrer le serveur** (*Start server*). Le premier démarrage crée un certificat auto-signé dans le dossier DWSIM des données d’application locales ; les démarrages suivants le réutilisent. La fenêtre affiche le point d’accès, le nombre de repères et les sessions client connectées. Le serveur continue de fonctionner lorsque la fenêtre est fermée et s’arrête avec DWSIM.




![La fenêtre du serveur OPC UA avec une session client.](images/screens_ots/09_02_opc_server.png)

*La fenêtre du serveur OPC UA avec une session client.*



L’espace d’adressage, sous *Objects / DWSIM OTS*, comporte trois dossiers. **Séance** (*Session*) publie le temps simulé, l’état, le pas, le facteur de vitesse (en écriture), le nombre d’alarmes actives et non acquittées, un nœud d’acquittement global, les verrouillages déclenchés et le score de l’exercice. **Verrouillages** (*Interlocks*) comporte un dossier par verrouillage avec les nœuds tripped, bypassed (en écriture), reset et first-out. **Installation** (*Plant*) comporte un dossier par repère : PV, SP, OUT, manual et active pour un régulateur (SP, OUT, manual et active en écriture), la valeur et les quatre drapeaux d’alarme pour un indicateur ou un transmetteur, l’ouverture et le drapeau de verrouillage pour une vanne (ouverture en écriture lorsqu’aucun régulateur ne la pilote), l’état d’un interrupteur, la vitesse et la vitesse cible d’une pompe, la puissance d’un réchauffeur ou d’un refroidisseur, la pression, le niveau et la température d’une cuve. Les valeurs sont dans les unités d’affichage du schéma de procédé et sont rafraîchies deux fois par seconde. Chaque écriture est mise en file comme une action de l’opérateur, appliquée au pas suivant et journalisée comme *OPC UA write*, de sorte que les objectifs et le rapport voient les clients OPC comme ils voient le stagiaire.

#### Instructeur et opérateur sur des PC séparés

Sur un seul PC, l’instructeur et le stagiaire partagent l’écran et la souris. Un banc de formation les sépare : le DWSIM de l’instructeur exécute l’installation, et un ou plusieurs **postes opérateur**, chacun étant un DWSIM à part entière sur n’importe quel PC du réseau, reflètent la session et renvoient les actions du stagiaire. Rien d’autre n’est nécessaire : pas de base de données partagée, pas de droits d’administrateur, seulement un port TCP ouvert du poste vers le PC de l’instructeur (4850 par défaut). Les deux DWSIM nécessitent l’abonnement de niveau 3.

**Postes...** (*Stations*) sur le poste instructeur ouvre la fenêtre du serveur : choisissez le port, appuyez sur **Démarrer** (*Start*), et la fenêtre liste les adresses auxquelles les postes peuvent se connecter et, à mesure qu’ils arrivent, chaque poste avec son nom, son adresse, les trames envoyées et les commandes reçues. **Lancer un poste opérateur sur ce PC** (*Launch an operator station on this PC*) démarre un second DWSIM avec le même fichier, chargé de se reconnecter automatiquement : utile pour un deuxième écran, ou pour tester la configuration avant l’arrivée du second PC.




![La fenêtre Stations avec un poste connecté.](images/screens_ots/10_01_stations.png)

*La fenêtre Stations avec un poste connecté.*



Sur le PC du stagiaire, ouvrez le même fichier de schéma de procédé (un dossier partagé ou une copie ; les objets doivent être les mêmes, les écrans et les verrouillages viennent de l’instructeur), choisissez **Poste opérateur (distant)** (*Operator Station (Remote)*) dans le menu Formation des opérateurs, saisissez l’adresse du PC de l’instructeur, le port et un nom de poste, puis appuyez sur **Se connecter** (*Connect*). Le panneau opérateur s’ouvre, ainsi que les écrans si le fichier en comporte. La fenêtre reste comme moniteur de la liaison, avec les trames reçues et l’âge de la dernière trame.




![Le côté poste de la liaison.](images/screens_ots/10_02_station.png)

*Le côté poste de la liaison.*



Un poste conserve une copie locale de l’installation synchronisée avec celle de l’instructeur : chaque trame transporte tout l’état du procédé, compressé, et le poste le charge dans ses propres objets, de sorte que son panneau, ses écrans, ses faces avant, son récapitulatif des alarmes, l’état de ses verrouillages et ses tendances fonctionnent exactement comme sur le PC de l’instructeur. Tout ce que fait le stagiaire repart sous forme de commande, est appliqué par la session de l’instructeur et journalisé avec le nom du poste. Start, Freeze et Stop, les dysfonctionnements, les scénarios, les instantanés, l’éditeur d’écrans, la configuration des verrouillages et le réarmement forcé restent à l’instructeur. Les trames sont limitées de sorte que la sérialisation de l’installation coûte à l’instructeur au plus un cinquième du temps de pas ; un poste affiche l’installation avec un retard d’une trame, et les commandes sont appliquées au pas suivant de l’instructeur.

#### Le solveur de réseau pression-débit

Le mode dynamique de DWSIM décide des débits vanne par vanne. Cela fonctionne tant que chaque vanne se trouve entre deux éléments qui connaissent leur pression. Lorsque deux vannes se rejoignent sans rien entre elles, ou lorsque des vannes alimentent un mélangeur ou vidangent un diviseur, la pression intermédiaire n’a pas de propriétaire : chaque vanne calcule son débit à partir d’une hypothèse différente et la matière n’est pas conservée entre elles. Physiquement, la pression intermédiaire est celle qui rend les débits égaux, ce qui est un petit problème algébrique : une pression inconnue par jonction, un bilan de matière par jonction. C’est la même idée que la formulation nodale utilisée pour les réseaux de conduites , appliquée à une poignée de courants.

Avant chaque pas, une fois que les dysfonctionnements et les verrouillages ont fixé les ouvertures des vannes, l’OTS trouve les jonctions (les courants autour de chaque mélangeur et diviseur, et chaque courant entre deux vannes Kv, regroupés en ensembles qui partagent une même pression ; une jonction qui touche une rétention ou une frontière à pression spécifiée prend cette pression), écrit le bilan de matière de chaque jonction inconnue avec les équations de débit des vannes elles-mêmes , et résout les pressions par des itérations de Newton avec un balayage par bissection comme solution de repli. Les pressions des rétentions aux extrémités fixes sont extrapolées à partir du pas précédent, et les courants de jonction sont de nouveau soumis à un flash à la pression résolue, la résolution étant répétée une fois, car le débit d’une vanne dépend de la séparation des phases à son entrée. Les pressions sont ensuite écrites dans les courants de jonction et le pas s’exécute comme d’habitude.

La case à cocher **Réseau P-F** (*P-F network*) sur le poste instructeur active (par défaut) ou désactive le solveur. La ligne d’état affiche le nombre de jonctions, les itérations et la durée de la dernière résolution, et *NOT CONVERGED* en cas d’échec ; au Start, le journal liste ce qui a été trouvé et les jonctions qui n’ont pas pu être résolues (alimentées par rien à travers une vanne, ou avec deux ancrages), qui restent telles que spécifiées. Seules les vannes en mode Kv sont des éléments d’écoulement ; les conduites, les diaphragmes et les soupapes de décharge gardent leurs propres modèles dynamiques et sont traités comme des éléments qui imposent la pression. Il n’y a pas d’écoulement inverse, et une jonction alimentée directement par une rétention sans vanne n’a pas d’équation pour ce débit : mettez donc une vanne sur chaque sortie de rétention. Sur une installation où chaque vanne se trouve entre une rétention et un collecteur, il n’y a pas de jonction et le solveur ne fait rien.




![Une jonction résolue à chaque pas, indiquée dans la ligne d’état et dans le journal.](images/screens_ots/11_01_network_status.png)

*Une jonction résolue à chaque pas, indiquée dans la ligne d’état et dans le journal.*



#### L’opérateur de terrain

Une salle de commande travaille avec des personnes sur le terrain. Lorsqu’une vanne reste bloquée, quelqu’un sort, ouvre son contournement à la main et lit l’indicateur local. L’OTS forme les deux personnes à la fois : l’opérateur de salle travaille dans le panneau opérateur (*Operator Panel*), et un opérateur de terrain parcourt l’installation dans la fenêtre DWSIM 3D, tourne des vannes manuelles, lit des cadrans analogiques et parle à la salle sur une radio textuelle. L’ordinateur de l’opérateur de terrain n’exécute que la fenêtre DWSIM 3D, qui se connecte au DWSIM de la salle par le réseau avec un port et un mot de passe. Tout ce que fait l’opérateur de terrain va à la session du DWSIM de la salle, et le journal l’enregistre avec le nom de l’opérateur de terrain.

**Démarrage du poste de terrain :** sur l’ordinateur de la salle, ouvrez la fenêtre DWSIM 3D (CAO (*CAD Tools*) \> 3D Designer/Viewer). Sous Field station dans son panneau Settings, gardez le port 4851 ou saisissez-en un libre, gardez le mot de passe proposé ou saisissez le vôtre, puis appuyez sur Start. La ligne sous le bouton affiche les adresses de l’ordinateur. Sur l’ordinateur de l’opérateur de terrain, lancez `DWSIM3D.exe -- --field` depuis le dossier `viewer3d` de l’installation de DWSIM, et saisissez l’adresse, le port, votre nom et le mot de passe dans son panneau. La ligne de commande peut aussi se connecter directement, comme dans `DWSIM3D.exe -- --connect=192.168.0.10:4851 --password=valve-42 --station-name=Ana`. La fenêtre télécharge une fois la scène, le modèle de l’installation et les objets 3D du site et les conserve, de sorte que la connexion suivante est rapide. Le poste de terrain n’affiche pas le menu Equipment et garde la disposition verrouillée, car la construction de l’installation est le travail de la salle. La fenêtre 3D de la salle propose le même mode de déplacement, et F2 permet d’y entrer et d’en sortir.

**L’horloge :** tant qu’un opérateur de terrain est connecté, l’horloge de la session tourne en temps réel, quelle que soit la vitesse demandée par le scénario. Marcher jusqu’à une vanne prend le temps qu’il prend, et le journal enregistre quand l’opérateur de terrain arrive et quand il repart. La salle ne peut plus régler le contournement d’une vanne de régulation depuis sa face avant tant qu’un opérateur de terrain est connecté ; elle le demande donc par radio.




![L’opérateur de terrain sort de la salle de commande avec ses équipements de protection.](images/screens_ots/field_walk.png)

*L’opérateur de terrain sort de la salle de commande avec ses équipements de protection.*



**Équipements de protection :** la première fois que l’opérateur de terrain sort de la salle de commande, le kit s’ouvre à la porte, avec le casque, les lunettes de sécurité et le gilet haute visibilité cochés. L’opérateur de terrain ajoute des gants, un détecteur de gaz H2S ou une protection auditive lorsque le travail l’exige, et P rouvre le kit près de la porte seulement. Deux choses comptent comme des fautes de sécurité, que le journal enregistre dans la catégorie Safety. Si l’opérateur de terrain entre dans une zone d’EPI (une zone H2S ou une zone de bruit dessinée au sol avec un panneau) sans ce qu’elle exige, la session enregistre une faute. Si l’opérateur de terrain heurte un équipement à plus de 60 °C sans gants, la session enregistre aussi une faute ; DWSIM prend la température du courant le plus chaud de l’équipement. La fenêtre avertit l’opérateur de terrain dans les deux cas.




![Les équipements de protection à la porte de la salle de commande.](images/screens_ots/field_kit.png)

*Les équipements de protection à la porte de la salle de commande.*



**Vannes :** l’opérateur de terrain manœuvre les vannes manuelles du schéma de procédé (les vannes qu’aucun régulateur ne déplace), le contournement à côté de chaque vanne de régulation, et les vannes qui n’existent que sur le terrain. Près d’une vanne, E saisit son volant rouge ; W l’ouvre et S la ferme à une vitesse fixée par sa taille, car une course complète prend 6 s plus 0.12 s par millimètre. L’ouverture est envoyée à DWSIM lorsque les mains s’arrêtent, et toutes les 3 s tant qu’elles continuent de tourner, de sorte que le journal obtient une ligne par mouvement.




![Manœuvre d’une vanne manuelle : l’étiquette au-dessus du volant indique l’ouverture.](images/screens_ots/field_valve.png)

*Manœuvre d’une vanne manuelle : l’étiquette au-dessus du volant indique l’ouverture.*



**Cadrans et relevé de ronde :** chaque indicateur local du schéma de procédé, et chaque indicateur qui n’existe que sur le terrain, a un cadran analogique avec son échelle et ses unités, et l’aiguille tremble un peu avec le procédé. Près d’un cadran, E rapproche la caméra et ouvre une zone pour la valeur. La valeur va dans le relevé de ronde et à DWSIM, et le journal l’enregistre à côté de ce que le cadran indiquait.




![Un cadran, la zone de lecture et le relevé de ronde.](images/screens_ots/field_dial.png)

*Un cadran, la zone de lecture et le relevé de ronde.*



**La radio :** sur le terrain, T ouvre la radio, avec des phrases toutes faites et une zone pour un message personnel ; les messages de la salle s’affichent en bas à droite et clignotent à leur arrivée. En salle, Radio... dans le bandeau du panneau opérateur (*Operator Panel*) ouvre la fenêtre de la radio, et le poste instructeur (*Instructor Station*) a la même fenêtre, dont les messages partent sous le nom Instructor. Chaque message va dans le journal, catégorie Radio.




![La fenêtre de la radio de la salle.](images/screens_ots/field_radio_board.png)

*La fenêtre de la radio de la salle.*



**Éléments de terrain :** Éléments de terrain... (*Field items*) sur le poste instructeur ouvre l’éditeur de ce qui n’existe que sur le terrain. Une vanne de terrain se trouve près d’un objet (ou à un endroit) et déplace une propriété d’un objet entre sa valeur fermée et sa valeur pleinement ouverte, de façon linéaire avec l’ouverture. Un indicateur de terrain lit une propriété d’un objet dans ses unités, sur une échelle avec son nombre de divisions. Une zone d’EPI a un type (h2s, noise ou other), entoure un objet ou un endroit avec son rayon, et exige une liste d’équipements (h2s, ears, gloves). Les éléments sont enregistrés avec le schéma de procédé et figurent parmi les cibles des objectifs.




![L’éditeur des éléments de terrain : vannes, indicateurs et zones d’EPI qui n’existent que sur le terrain.](images/screens_ots/field_items.png)

*L’éditeur des éléments de terrain : vannes, indicateurs et zones d’EPI qui n’existent que sur le terrain.*



**Objectifs de terrain :** quatre types d’objectifs jugent l’opérateur de terrain. FieldAction demande une vanne tournée à une ouverture comprise entre Min et Max avant l’échéance. FieldReading demande un cadran lu avec la tolérance de Value, ou à une demi-division de son échelle lorsque Value est zéro, et chaque mauvaise lecture coûte la pénalité. FieldArrive demande à l’opérateur de terrain de venir à moins de Value mètres d’un objet ou d’un élément de terrain (3 m lorsque Value est zéro). FieldSafety coûte la pénalité pour chaque faute de sécurité, et échoue à la première lorsque la pénalité est zéro. Le rapport présente séparément le score de l’opérateur de salle et celui de l’opérateur de terrain.

**L’exemple :** le scénario 8 de l’installation de séparation à deux étages forme les deux postes. LV-100 se bloque à 01:00 et l’alimentation augmente à 01:30. La salle passe LIC-100 en manuel et appelle le terrain, et l’opérateur de terrain se rend à LV-100, ouvre son contournement, lit l’indicateur local PI-150 et reste à l’écart de la zone de bruit de PV-100 sans protection auditive. Le site Tutorials décrit l’exercice complet, avec le journal d’une exécution.

#### La salle de contrôle dans DWSIM 3D

Pendant une session de formation, les pupitres de la salle de contrôle de DWSIM 3D deviennent des postes d’opérateur. La section sur DWSIM 3D décrit la salle elle-même (ses pupitres, ses zones et sa disposition) ; ici, les moniteurs affichent les écrans de la session, les pupitres ont leur balise lumineuse d’alarme et leurs boutons, et les stagiaires d’autres ordinateurs peuvent s’asseoir aux pupitres comme consoles.

**Les moniteurs :** un pupitre de quatre moniteurs affiche l’écran opérateur de sa zone (l’écran dont les widgets nomment la plupart des unités du pupitre), l’écran d’accueil du Panneau opérateur (*Operator Panel*), la synthèse des alarmes de sa zone et le dessin de la zone. Un clic sur un widget navigue ou ouvre sa face avant à côté du moniteur, avec ses champs, ses boutons et ses voyants. Chaque commande va dans le journal avec le nom du pupitre, tel que l’indique la plaque (`Console 1` ou son unité), et le journal signale une commande sur un objet situé en dehors de la zone du pupitre.




![Un pupitre pendant une session : les écrans opérateur, la synthèse des alarmes de la zone, la balise lumineuse et la radio.](images/screens_ots/room_desk.jpg)

*Un pupitre pendant une session : les écrans opérateur, la synthèse des alarmes de la zone, la balise lumineuse et la radio.*






![Une face avant ouverte depuis un moniteur, vue de près.](images/screens_ots/room_faceplate.png)

*Une face avant ouverte depuis un moniteur, vue de près.*



**Alarmes et boutons :** chaque alarme appartient à la zone de l’objet que lit sa jauge. La balise lumineuse d’un pupitre clignote en rouge pour une alarme haute non acquittée de sa zone, clignote en orange pour une alarme basse, et reste orange fixe tant que des alarmes acquittées sont encore actives, et le klaxon retentit dans la salle tant qu’une alarme attend. Le bouton jaune du pupitre acquitte les alarmes de sa zone. Le bouton rouge sous son capot transparent demande deux clics, le premier soulève le capot, et il déclenche les verrouillages pour lesquels l’option Le bouton d’arrêt d’urgence de la salle de contrôle le déclenche (*Emergency button of the control room trips it*) est cochée dans la fenêtre Verrouillages (*Interlocks*).

**Zones et scores :** la colonne Pupitre (*Desk*) des objectifs du Poste instructeur (*Instructor Station*) nomme le pupitre concerné par un objectif, tel que l’indique sa plaque. Le rapport de l’exercice donne le score de chaque pupitre à côté du total.

**Consoles :** les stagiaires d’autres ordinateurs s’asseyent aux pupitres comme consoles. Sur l’ordinateur de l’instructeur, démarrez les consoles sous Consoles dans le panneau Paramètres (*Settings*) de la fenêtre 3D (port 4853, un mot de passe, TLS si vous le souhaitez). Chaque stagiaire démarre la fenêtre avec `DWSIM3D.exe -- --console` et saisit l’adresse, le port, le nom et le mot de passe, ou se connecte depuis la ligne de commande, comme dans `DWSIM3D.exe -- --console --connect=192.168.0.10:4853 --password=room-12 --station-name=Ana --desk=3`. Une console prend le pupitre qu’elle demande, ou le premier libre, et deux consoles ne partagent jamais un pupitre. Elle commande uniquement les moniteurs, les faces avant et les boutons de son propre pupitre, et le journal la nomme comme le pupitre avec le nom du stagiaire, comme dans `Console 3 (Ana)`. Chaque fenêtre montre les stagiaires à leurs pupitres avec leur nom au-dessus de la tête, et Renvoyer (*Send away*), à côté de chaque nom dans la ligne Consoles, renvoie une console. Lorsque plusieurs fenêtres voient le même écran à la même taille, DWSIM le dessine une seule fois.




![Les lignes Poste de terrain (<em>Field station</em>), Écrans (<em>Screens</em>) et Consoles du panneau Paramètres, avec deux consoles connectées.](images/screens_ots/room_stations.png)

*Les lignes Poste de terrain (<em>Field station</em>), Écrans (<em>Screens</em>) et Consoles du panneau Paramètres, avec deux consoles connectées.*



**Le terrain et la radio :** lorsqu’un poste de terrain est connecté, l’opérateur terrain se déplace dans l’unité de chaque autre fenêtre, avec son nom au-dessus de la tête, afin que les fenêtres et les caméras de surveillance montrent où il se trouve. Le panneau Radio d’un pupitre conserve les messages entre la salle et le terrain. T, un message saisi ou une phrase prête à l’emploi s’adresse au terrain, et le journal conserve le message avec le nom du pupitre, comme le fait la radio de la salle. Lorsque le terrain appelle, la caméra la plus proche de l’opérateur terrain se tourne vers lui pendant une minute, sur le premier écran du mur.




![L’opérateur terrain vu dans l’unité depuis la fenêtre de l’instructeur.](images/screens_ots/room_field.jpg)

*L’opérateur terrain vu dans l’unité depuis la fenêtre de l’instructeur.*



#### Conduite d’un cours de formation

Tout ce qui précède concerne l’équipement. Une formation est une suite de séances de 45 à 60 minutes chacune : environ dix minutes de briefing, vingt-cinq minutes d’exercice à deux à cinq fois le temps réel et quinze minutes de débriefing à partir du journal et du rapport. Commencez par une ou deux séances sans aucun défaut, afin que le stagiaire apprenne à quoi ressemble le fonctionnement normal : un stagiaire qui n’a jamais vu l’unité se comporter normalement ne peut pas reconnaître un comportement anormal. Ensuite, prévoyez un défaut par séance, classés par difficulté (une vanne qui se coince, un instrument qui ment, une perturbation de l’alimentation, un déclenchement), et enfin une évaluation notée, sans préavis.

Avant l’arrivée du stagiaire, ouvrez le fichier et le Poste instructeur (*Instructor Station*), chargez le scénario, démarrez le serveur de postes et connectez le poste du stagiaire. Pendant le briefing, dites au stagiaire ce qu’est l’unité, à quoi ressemble le fonctionnement normal, quelles sont les limites d’alarme et ce que fait le déclenchement ; ne lui dites pas quel est le défaut. Pendant l’exercice, parlez peu et surveillez l’onglet Exercice et le journal ; gelez la simulation pour demander au stagiaire ce qu’il voit, revenez en arrière pour annuler une erreur qui mérite une discussion, et ajoutez des défauts à la main s’il est en avance sur le plan. Pendant le débriefing, terminez l’exercice et notez-le, ouvrez le rapport et parcourez ensemble la chronologie : chaque alarme, chaque action et le temps qui les sépare. Les temps simulés du journal transforment *vous avez eu quatre-vingt-dix secondes entre l’alarme H et l’alarme HH* en un fait mesuré.

Lorsque vous concevez des exercices pour votre propre unité, procédez ainsi : modélisez d’abord l’unité et faites-la tourner pendant une heure de temps simulé sans défaut ; instrumentez-la avec un indicateur pour chaque variable que l’opérateur surveille et des transmetteurs sur celles qui tombent en panne dans la réalité ; construisez un écran de vue d’ensemble et un écran de détail par unité, chacun avec une tendance ; transcrivez la matrice cause-effet de l’unité en verrouillages et testez chacun avec Déclencher maintenant (*Trip now*) ; écrivez un scénario par défaut, en notant à la fois le résultat (Avoid, KeepInRange) et la procédure (OperatorAction) ; et jouez vous-même chaque scénario sur un poste avant qu’un stagiaire le voie. Un défaut qui fait déclencher l’unité avant que le stagiaire puisse réagir n’enseigne rien.

