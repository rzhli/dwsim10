# Jumeau numérique

Un jumeau numérique est un modèle dynamique qui fonctionne en parallèle de l’unité qu’il décrit. Le Jumeau numérique (*Digital Twin*) de DWSIM (DWSIM Patreon, niveau 3, dans les interfaces classique et multiplateforme) relie un schéma de procédé dynamique à une unité en fonctionnement par OPC UA. Le modèle lit ce que l’unité lit, au rythme de l’horloge de l’unité, et calcule ce que l’unité devrait faire. Lorsque les deux concordent, le modèle vous apprend des choses que l’unité ne peut pas mesurer ; lorsqu’ils s’écartent l’un de l’autre, cet écart vous indique que quelque chose a changé dans l’équipement. La fenêtre s’ouvre depuis **Jumeau numérique \> Connexion à l’usine et tags** (*Digital Twin \> Plant Connection and Tags*) dans la fenêtre du schéma de procédé.

Le jumeau a besoin d’un schéma de procédé qui se résout en mode dynamique, avec un intégrateur et un calendrier. Tout ce qu’il sait (la connexion, la table des tags, les paramètres, la prévision, les réglages de réconciliation et d’optimisation, les règles d’écriture vers l’usine et les réglages du service) est enregistré dans le fichier du schéma de procédé. Les mots de passe sont conservés à part, dans le magasin protégé de l’utilisateur, si bien qu’un collègue qui ouvre le fichier obtient le jumeau sans les mots de passe. Le site des tutoriels propose un cours de huit pages sur le jumeau, avec l’exemple du refroidisseur final et une usine virtuelle.

La fenêtre comporte le panneau **Données de l’usine** (*Plant data*) à gauche, avec **Appliquer** (*Apply*), **Rétablir** (*Revert*), **Exporter...** (*Export...*) et **Importer...** (*Import...*) en bas, et les onglets à droite. Le bouton en forme de flèche à gauche des en-têtes d’onglets masque le panneau afin que les onglets occupent toute la fenêtre, et le même bouton affiche de nouveau le panneau.

#### La connexion à l’usine et la table des tags

**L’usine virtuelle :** **Usine virtuelle...** (*Virtual plant...*) démarre un second DWSIM avec une copie de la simulation enregistrée. La copie s’exécute comme une session de Formation des opérateurs (*Operator Training*), fournit ses tags par OPC UA sur le même ordinateur et ouvre son Poste instructeur (*Instructor Station*), où vous pouvez modifier des consignes et injecter des défauts, tels que du bruit de capteur, une dérive et un gel, des vannes coincées et une perte cachée de puissance dans un réchauffeur ou un refroidisseur. Le jumeau fait confiance au certificat de ce serveur, associe les tags et se connecte, si bien que l’ensemble du jumeau peut être essayé sans usine.

**La connexion :** avec une usine réelle, le panneau **Données de l’usine** (*Plant data*) reçoit l’URL du serveur, la sécurité (la plus sécurisée que le serveur propose, ou Aucune sur les réseaux d’essai fermés uniquement), un nom d’utilisateur et un mot de passe si le serveur les demande, les intervalles de publication et d’échantillonnage, et le délai après lequel un tag silencieux est considéré comme périmé. Le jumeau s’abonne aux tags, conserve l’horodatage et la qualité de chaque valeur, et se reconnecte de lui-même. La première fois qu’il rencontre un serveur, le jumeau s’arrête et affiche **Faire confiance au certificat du serveur...** (*Trust server certificate...*) avec le sujet, l’empreinte et l’expiration du certificat ; une personne vérifie l’empreinte auprès du propriétaire du serveur avant de l’accepter. Le jumeau ne fait jamais confiance à un certificat de sa propre initiative, sauf à celui de l’usine virtuelle qu’il a lui-même démarrée.

**La table des tags :** **Parcourir les tags de l’usine...** (*Browse plant tags...*) ouvre l’espace d’adressage du serveur, et **Associer automatiquement** (*Map automatically*) fait correspondre les noms des tags de l’usine aux objets et aux points du modèle au moyen de motifs de noms tels que `{tag}.{point}`. Chaque tag a un rôle. Une entrée pilote le modèle : une alimentation, une consigne, une sortie de régulateur ou une ouverture de vanne. Une mesure est également calculée par le modèle, de sorte que les deux valeurs sont comparées. Une sortie est calculée par le modèle puis publiée : un capteur logiciel ou une consigne recommandée. Chaque tag a aussi ses unités d’usine, un facteur d’échelle et un décalage, un filtre du premier ordre, une limite de pic (un échantillon qui s’écarte trop de la dernière bonne valeur est rejeté), un délai après lequel une valeur qui ne change pas est signalée comme gelée, une valeur de repli facultative, le bruit de mesure (sigma) et une constante de temps pour la correction d’état. Le tableau affiche toujours les unités d’usine, et il affiche les colonnes allant de l’échelle au temps de correction seulement lorsque **Colonnes avancées** (*Advanced columns*), au-dessus du tableau, est cochée.

**Qualité des données :** chaque tag est Good, Held (le dernier échantillon est arrivé avec un mauvais statut), Spike, Frozen, Stale ou Failsafe. Le modèle conserve la dernière bonne valeur d’un tag qui n’est pas bon. Le jumeau exclut les tags gelés et périmés des résidus, et il n’ajuste ses paramètres que sur de bonnes données.




![La table des tags de l’exemple du refroidisseur final après l’association automatique avec l’usine virtuelle.](images/screens_twin/tags.png)

*La table des tags de l’exemple du refroidisseur final après l’association automatique avec l’usine virtuelle.*



#### Suivi de l’usine

**Commencer le suivi** (*Start following*) exécute le modèle comme une session de Formation des opérateurs (*Operator Training*) dont l’horloge est ancrée sur l’horloge murale : lorsqu’un pas dure plus longtemps qu’il ne devrait, le pas suivant démarre aussitôt, et lorsque le modèle n’arrive pas à rattraper son retard, la ligne d’état indique de combien il est en retard. Avant chaque pas, le jumeau écrit les entrées de l’usine dans le modèle. Avec **Les régulateurs reprennent la sortie de l’usine** (*Controllers take the plant’s output*), chaque régulateur dont la sortie est associée fonctionne en manuel tant que le jumeau suit l’usine et reprend sa sortie du régulateur de l’usine, si bien que le modèle voit les mêmes ouvertures de vannes et les mêmes puissances que l’usine. Avec **Les ballons démarrent aux niveaux de l’usine** (*Vessels start at the plant’s levels*), le premier pas reconstruit la rétention de chaque ballon dont le niveau diffère de celui de l’usine de plus de 5 %. **Vitesse du modèle** (*Model speed*) reste à 1 pour une usine réelle.

Après chaque pas, le jumeau calcule le résidu de chaque tag mesuré (la valeur de l’usine moins la valeur du modèle), en unités, en pourcentage de la valeur de l’usine et en sigmas, ainsi que son RMS. L’onglet **Valeurs en direct** (*Live values*) les liste avec la qualité et l’horodatage de chaque tag. Un résidu qui est grand dès le départ vient généralement de la table des tags (une entrée manquante, une unité erronée) ; un résidu qui croît lentement signifie que l’usine a changé ; un saut sur un seul tag vient généralement de l’instrument.




![L’onglet Valeurs en direct pendant que le jumeau suit l’usine virtuelle : les résidus restent inférieurs à 0.1 %.](images/screens_twin/live.png)

*L’onglet Valeurs en direct pendant que le jumeau suit l’usine virtuelle : les résidus restent inférieurs à 0.1 %.*



Dans la fenêtre DWSIM 3D, chaque objet qui a des tags mesurés affiche une étiquette avec ses valeurs d’usine et de modèle et le résidu, ainsi qu’un halo de la couleur de son plus mauvais tag : vert en dessous de 2 %, ambre à partir de 2 %, rouge à partir de 5 %, et gris lorsque les données ne sont pas bonnes. Un clic sur un objet ouvre la tendance de ses tags, avec l’usine, le modèle et la dernière prévision. Les voyants de niveau des ballons, les barres d’ouverture des vannes, les rotors des pompes et la lueur des brûleurs des fours suivent l’usine, et la touche H masque et affiche tout cela.




![Le jumeau dans la fenêtre DWSIM 3D : valeurs de l’usine et du modèle sur les équipements.](images/screens_twin/following_3d.png)

*Le jumeau dans la fenêtre DWSIM 3D : valeurs de l’usine et du modèle sur les équipements.*



#### Santé des équipements et capteurs logiciels

**Correction d’état :** une rétention qui s’écarte de l’usine reste décalée indéfiniment, parce que le modèle ne connaît pas le niveau de l’usine. Pour chaque tag mesuré dont le temps de correction est supérieur à zéro, le jumeau tire l’état du modèle vers la mesure avant chaque pas : le niveau d’un ballon corrige sa masse de liquide, sa pression la masse de sa vapeur, et sa température l’énergie de la rétention par un flash à la température mesurée. L’association automatique applique 30 s au niveau, à la pression et à la température de chaque ballon.

**Paramètres suivis :** un paramètre suivi est un nombre que le jumeau ajuste lentement afin que le résidu d’un tag mesuré tende vers zéro. Un gain d’entrée multiplie une entrée avant qu’elle atteigne le modèle (la puissance d’un réchauffeur ou d’un refroidisseur, l’ouverture d’une vanne) ; une propriété est écrite dans un objet du modèle (l’UA d’un échangeur, le Kv d’une vanne, le rendement d’une pompe). Chaque paramètre a une direction, une valeur nominale, une plage, une constante de temps et la durée pendant laquelle l’usine doit rester calme avant que le paramètre bouge. Le jumeau ne le déplace que lorsque l’usine est calme et que les données sont bonnes, et il réduit son pas de moitié chaque fois que le résidu change de signe, afin qu’il se stabilise. La valeur en pourcentage de la valeur nominale est la santé de l’équipement.

Dans l’exemple du refroidisseur final, un paramètre multiplie la sortie de TIC-101 (la puissance du refroidisseur) et il est piloté par la température de sortie de E-101. Lorsque 30 % de la puissance du refroidisseur sont retirés dans l’usine virtuelle, le régulateur de l’usine demande plus de puissance et maintient la sortie à sa consigne, de sorte que les instruments de l’usine indiquent une valeur normale. Le modèle, qui fournit toute la puissance accrue, fonctionne plus froid, et le jumeau abaisse l’efficacité jusqu’à ce qu’elle se stabilise à 0.70, ce qui apparaît comme un 70 % de la valeur nominale en rouge sur le refroidisseur dans la fenêtre 3D.




![L’efficacité de puissance de E-101 s’est stabilisée à 70 % de la valeur nominale après une perte cachée de 30 % de puissance dans l’usine virtuelle.](images/screens_twin/params.png)

*L’efficacité de puissance de E-101 s’est stabilisée à 70 % de la valeur nominale après une perte cachée de 30 % de puissance dans l’usine virtuelle.*






![Le jumeau pendant qu’il apprend la perte de puissance : les tags du refroidisseur et son efficacité en rouge.](images/screens_twin/health_3d.png)

*Le jumeau pendant qu’il apprend la perte de puissance : les tags du refroidisseur et son efficacité en rouge.*



**Capteurs logiciels :** un tag de rôle sortie est une valeur que le modèle calcule et que l’usine ne mesure pas, comme le gaz envoyé à la torche. Le jumeau l’affiche dans l’onglet Valeurs en direct, le signale comme une valeur de modèle dans la fenêtre 3D et la publie sur son propre serveur OPC UA.

#### Historique et rejeu

Tant qu’il est connecté, le jumeau enregistre l’usine : la valeur brute et la qualité de chaque tag de l’usine. Tant qu’il suit l’usine, il enregistre aussi les valeurs de l’usine et du modèle de chaque tag associé et la valeur de chaque paramètre, après chaque pas. L’enregistrement va dans un fichier CSV compressé par heure, avec un index, dans un dossier sous les données locales de l’application de l’utilisateur ou dans un dossier de votre choix, et les fichiers plus anciens que la durée de conservation que vous avez fixée sont supprimés. L’onglet **Historique** (*History*) trace n’importe quelle période, avec l’usine et le modèle de chaque tag dans une bande distincte, et l’exporte dans un fichier CSV.




![L’onglet Historique : la puissance du refroidisseur monte d’un échelon, la température de sortie du modèle baisse puis remonte à mesure que l’efficacité se stabilise à 0.70.](images/screens_twin/history.png)

*L’onglet Historique : la puissance du refroidisseur monte d’un échelon, la température de sortie du modèle baisse puis remonte à mesure que l’efficacité se stabilise à 0.70.*



Le jumeau peut aussi s’exécuter sur une période enregistrée comme si l’usine était en direct, à partir d’un fichier CSV (une colonne de temps et une colonne par tag), de son propre historien ou de l’historique du serveur OPC UA (Historical Access), avec une vitesse de rejeu qui multiplie la vitesse du modèle. Un rejeu n’est jamais enregistré. Une heure d’usine virtuelle enregistrée à cinq fois le temps réel et rejouée à dix fois est restée à moins de 0.4 % RMS de l’exécution en direct, aussi bien à partir de l’historien qu’à partir du serveur.

#### Prévision et scénarios hypothétiques

Entre deux pas, le jumeau enregistre l’état du modèle et le transmet à un second DWSIM sans fenêtres, qui remet les régulateurs dans les modes des régulateurs de l’usine et s’exécute jusqu’à l’horizon aussi vite qu’il peut. Une demi-heure de l’usine d’exemple prend environ une minute. L’onglet **Prévision** (*Forecast*) lance une prévision toutes les quelques minutes (toutes les 5 minutes, 30 minutes à l’avance par défaut) ou à la demande, et un scénario hypothétique lance la même prévision avec des changements d’entrées à des instants donnés. Le processus de calcul applique les limites d’alarme de l’usine, et la ligne d’état liste les alarmes qu’il prévoit, avec les minutes d’avance. Après un échelon de consigne, la prévision à 30 minutes s’est rapprochée 5 à 20 fois plus de ce que l’usine virtuelle a fait que le maintien des valeurs actuelles. Un gain d’entrée suivi sur la sortie d’un régulateur n’est pas repris dans la prévision, parce que le régulateur de la prévision déplace lui-même cette sortie ; une propriété suivie, en revanche, l’est.




![Un scénario hypothétique : la consigne de sortie du refroidisseur final passe de 45 à 42 °C dans une minute, et le jumeau ne prévoit aucune alarme.](images/screens_twin/forecast.png)

*Un scénario hypothétique : la consigne de sortie du refroidisseur final passe de 45 à 42 °C dans une minute, et le jumeau ne prévoit aucune alarme.*



#### Écriture vers l’usine

Le jumeau n’écrit que les tags listés dans ses règles. Chaque règle a un minimum et un maximum (une valeur en dehors de ces bornes est refusée), une vitesse maximale (le jumeau rampe vers la valeur sur l’horloge de l’usine) et une bande morte. Une recommandation est saisie dans l’onglet **Écriture vers l’usine** (*Write-back*) sous la forme d’un tag et d’une valeur suivis de **Recommander** (*Recommend*), reprise du dernier scénario hypothétique avec **Recommander le dernier scénario hypothétique** (*Recommend the last what-if*), ou déposée par l’assistant AI. En mode consultatif, qui est le mode par défaut, une personne sélectionne chaque recommandation et soit l’applique avec **Appliquer** (*Apply*), soit la refuse avec **Refuser** (*Turn down*). Le mode armé les applique à l’échéance, dans les limites des règles ; l’armement demande un mot de passe, dont le schéma de procédé ne conserve qu’un hachage salé, et l’état armé n’est jamais enregistré. **Arrêter l’écriture** (*Stop writing*) désarme le jumeau, termine toutes les rampes et refuse ce qui est en attente. Avant chaque écriture, le jumeau vérifie qu’il est connecté à une source en direct, qu’il suit l’usine, que son résidu RMS et sa part de bonnes données sont dans les limites que vous avez fixées, et que la qualité du tag est bonne.

Un tag de battement de cœur indique à la logique de l’usine que le jumeau est vivant : le jumeau y écrit un compteur toutes les quelques secondes, et le chien de garde de l’usine réagit lorsque le compteur s’arrête. Le serveur OPC UA d’une session de Formation des opérateurs (*Operator Training*), et donc l’usine virtuelle, comporte un dossier Watchdog à cet effet. Chaque écriture, refus, mise en attente, armement et désarmement va dans la liste Écritures, dans le journal et dans le journal de la session. Le jumeau peut aussi publier ses valeurs sur un serveur OPC UA qui lui est propre, dans l’espace de noms `urn:dwsim:twin` : la valeur de l’usine et du modèle, le résidu, la qualité et la prévision de chaque tag, sa santé, ses paramètres et l’état de l’écriture vers l’usine, afin qu’un DCS ou un historien puisse les lire.




![L’onglet Écriture vers l’usine : 47 °C appliqués avec une rampe de 6 °C/min, et 60 °C refusés par la règle.](images/screens_twin/writeback.png)

*L’onglet Écriture vers l’usine : 47 °C appliqués avec une rampe de 6 °C/min, et 60 °C refusés par la règle.*



#### Réconciliation des données

Les résidus comparent chaque mesure avec le modèle un tag à la fois, de sorte qu’un résidu croissant ne dit pas si c’est l’usine ou l’instrument qui a changé. La réconciliation des données examine toutes les mesures ensemble. Lorsque l’usine est stable, le jumeau moyenne ses entrées et ses tags mesurés sur la fenêtre de régime permanent et transmet les moyennes à un second DWSIM sans fenêtres, où le modèle s’exécute en régime permanent. La réconciliation ajuste ensuite quelques valeurs du modèle afin que le modèle concorde avec les mesures moyennées, chacune pondérée par son sigma : les paramètres suivis, les pressions des alimentations lorsque **Ajuster les pressions des alimentations** (*Adjust the feed pressures*) est cochée, et les propriétés d’objets listées sous **Entrées supplémentaires à ajuster** (*Extra inputs to adjust*), chacune dans sa plage. Lorsqu’un tag n’a pas de sigma dans la table des tags, le jumeau utilise sa dispersion sur la fenêtre, avec au moins 0.2 °C pour une température et 1 % de la valeur pour toute autre grandeur. Sur l’usine d’exemple, une réconciliation prend de 5 à 10 secondes, et le modèle qui suit l’usine continue de s’exécuter pendant ce temps.

Le jumeau vérifie en permanence si l’usine est stable, sur une fenêtre des 10 dernières minutes de temps de procédé (l’horloge de l’usine multipliée par la vitesse du modèle). Chaque tag mesuré doit rester dans une dispersion donnée et ne doit pas dériver : un tag qui a un sigma est limité à 8 sigmas de dispersion et à 3 sigmas de dérive, et un tag qui n’en a pas est limité à 2 % et à 1 % de sa moyenne. Un niveau de ballon ne doit pas non plus déplacer plus de masse que 1 % du liquide qui traverse le ballon sur la fenêtre. Le résultat est la deuxième ligne de l’état de la connexion, par exemple `Plant steady since 03:45 (31 tags over 10 min)`. Ces limites sont enregistrées avec les réglages du jumeau, dans la section `SteadyState` du fichier que **Exporter...** (*Export...*) écrit et que **Importer...** (*Import...*) lit.

L’onglet **Réconciliation** (*Reconciliation*) lance la réconciliation toutes les quelques minutes tant que l’usine est stable (**Réconcilier toutes les** (*Reconcile every*), 30 minutes par défaut) ou à la demande (**Réconcilier maintenant** (*Reconcile now*)), avec le solveur choisi dans **Méthode** (*Method*). **Tags mesurés** (*Measured tags*) liste chaque mesure avec sa moyenne, son sigma, la valeur réconciliée, l’ajustement et le résidu normalisé, qui est l’ajustement divisé par son propre écart-type. **Estimations** (*Estimates*) liste ce que la réconciliation a ajusté, avec sa valeur initiale, l’estimation et son sigma. La somme des ajustements normalisés au carré est comparée à la limite du khi-deux à la confiance que vous avez fixée (95 % par défaut) pour la redondance des mesures. Lorsque la somme est inférieure à la limite, le test global est réussi, et les mesures concordent avec le modèle dans la limite de leurs sigmas. Lorsqu’elle est supérieure, au moins une mesure est fausse ou le modèle ne décrit pas une partie du procédé, et le jumeau désigne comme suspect le tag dont le résidu normalisé est le plus grand, dans cet onglet et dans l’onglet **Valeurs en direct** (*Live values*). La réconciliation ne modifie pas le modèle qui suit l’usine : **Utiliser les estimations dans le miroir** (*Use the estimates in the mirror*) copie ses estimations des paramètres suivis dans le jumeau, dans leurs plages.

Dans l’usine virtuelle, un biais de capteur a fait lire 3 °C de trop à TT-101, le transmetteur du régulateur de température du refroidisseur final. Comme TIC-101 maintenait TT-101 à sa consigne de 45 °C, le gaz sortait du refroidisseur final à 42 °C alors que les écrans de l’usine affichaient 45 °C. La réconciliation a échoué à son test global avec une somme de 176.57 pour une limite de 18.31 avec 10 degrés de liberté, et elle a désigné TT-101 comme suspect, avec un résidu normalisé de 13.2 et une température réconciliée de 42.56 °C. Une fois le biais supprimé, le test a été réussi avec 1.59.




![L’onglet Réconciliation avec un transmetteur qui lit 3 °C de trop : le test global échoue et TT-101 est le suspect.](images/screens_twin/reconciliation.png)

*L’onglet Réconciliation avec un transmetteur qui lit 3 °C de trop : le test global échoue et TT-101 est le suspect.*



#### Optimisation en temps réel

Juste après une réconciliation qui réussit le test global, le second DWSIM part de l’état stationnaire réconcilié et déplace les tags de décision vers la meilleure valeur de l’objectif dans les contraintes. L’onglet **Optimisation** (*Optimization*) sert à le configurer. **Optimiser après chaque réconciliation** (*Optimize after each reconciliation*) l’active, et **Objectif** (*Objective*) choisit s’il faut minimiser ou maximiser. Chaque terme de l’objectif a une cible, un nom, les unités dans lesquelles sa valeur est lue et un poids. Une cible est un tag de la table, un point de l’usine tel que `E-101.Duty`, ou l’identifiant de propriété d’un objet tel que `E-101.PROP_CL_3`. Sans **Expression de l’objectif** (*Objective expression*), l’objectif est la somme pondérée des termes ; avec une expression, les termes y entrent par leur nom, dans le langage d’expressions du bloc Spec. Chaque contrainte maintient une cible entre un minimum et un maximum, et **Maintenir les transmetteurs dans leurs limites d’alarme** (*Keep the transmitters within their alarm limits*) ajoute comme contraintes les limites d’alarme basse et haute de chaque transmetteur.

Un tag de décision est un tag qui a une règle dans l’onglet **Écriture vers l’usine** (*Write-back*), et le minimum et le maximum de la règle forment la plage que l’optimiseur peut utiliser. Pour la consigne d’un régulateur, l’optimiseur déplace ce que le régulateur maintient dans le modèle (la puissance du refroidisseur pour la consigne de température du refroidisseur final), et une contrainte maintient la variable régulée dans la plage de la règle. Pour toute autre entrée, comme l’ouverture d’une vanne, l’optimiseur déplace l’entrée elle-même. **Tags de décision à l’optimum** (*Decision tags at the optimum*) donne la valeur recommandée de chaque tag de décision, et **Objectif et contraintes** (*Objective and constraints*) donne chaque terme et chaque contrainte au point réconcilié et à l’optimum, les contraintes qui arrêtent l’optimum étant marquées comme étant à leur limite.

Lorsque l’optimum améliore l’objectif d’au moins le pourcentage que vous avez fixé (0.5 % par défaut), le jumeau le place dans l’onglet Écriture vers l’usine sous forme de recommandations issues de `optimization of HH:mm`, avec une note qui indique le gain ; **Recommander l’optimum** (*Recommend the optimum*) fait la même chose à la main. Un optimum plus récent remplace les recommandations de l’optimum plus ancien qui sont encore en attente. Les recommandations suivent l’écriture vers l’usine comme toutes les autres : en mode consultatif, une personne applique chacune d’elles, et le jumeau fait rejoindre la valeur à l’usine par une rampe dans les limites de la règle. **Optimiser maintenant** (*Optimize now*) lance une réconciliation puis l’optimisation. Le jumeau enregistre aussi l’optimum dans l’historien, dans des colonnes qui commencent par `opt:`, et un jumeau qui s’exécute comme un service l’écrit dans son fichier d’état.

Sur l’usine d’exemple, l’objectif était de minimiser la puissance du refroidisseur final, avec la température du ballon à 48 °C au plus et la consigne de température du refroidisseur final comme tag de décision, dans une règle de 40 à 55 °C. L’optimiseur a relevé la consigne de 45 à 48.89 °C, et la puissance est passée de 475.32 à 451.35 kW, soit 5.04 % de moins, en trois itérations et environ 3 secondes. La température du ballon, à 48 °C, était la contrainte qui a arrêté la consigne. Lorsqu’un optimum de ce type a été appliqué à l’usine virtuelle, la puissance de l’usine s’est stabilisée à 443.67 kW contre les 444.77 kW que l’optimiseur avait prévus.




![L’onglet Optimisation : la consigne du refroidisseur final passe de 45 à 48.89 °C, et la limite de température du ballon l’arrête.](images/screens_twin/optimization.png)

*L’onglet Optimisation : la consigne du refroidisseur final passe de 45 à 48.89 °C, et la limite de température du ballon l’arrête.*



#### Exécution comme service

L’onglet **Service** enregistre un lanceur (un fichier .cmd sous Windows, un fichier .sh sous Linux et macOS) qui exécute la simulation enregistrée comme un jumeau sans fenêtres, sous un superviseur qui le redémarre chaque fois qu’il s’arrête, après un délai qui augmente tant que le jumeau continue d’échouer. Le service se connecte, suit l’usine, enregistre, prévoit et écrit comme l’indiquent les réglages de la simulation. Son dossier contient un journal tournant, le journal du superviseur, un fichier status.json que le service met à jour toutes les cinq secondes, et le fichier d’arrêt : lorsqu’un fichier nommé stop apparaît dans ce dossier, le service s’arrête.

Le service peut fournir des écrans 3D en lecture seule pour la salle de contrôle et un poste de terrain, chacun sur son propre port et avec son propre mot de passe. L’onglet regroupe ses réglages dans trois cadres : **Exécution du service** (*Running the service*) (si le service se connecte et suit l’usine dès son démarrage, le dossier des journaux, la taille et le nombre de fichiers journaux, et le délai avant un redémarrage), **Écrans de la salle de contrôle** (*Screens of the control room*) et **Poste de terrain** (*Field station*). Chacun des deux derniers a son propre bouton **Mot de passe...** (*Password...*), et le texte à côté du bouton indique si un mot de passe est défini. Un écran est la fenêtre DWSIM 3D sur un autre ordinateur, démarrée avec `DWSIM3D.exe -- --view` : il affiche l’usine que le jumeau suit, avec ses étiquettes, ses halos et ses tendances, et il permet de regarder, de sélectionner, d’ouvrir des tendances et de voler autour de l’usine, mais il ne permet de rien modifier. La liaison avec les écrans et avec le poste de terrain peut être chiffrée par TLS, avec un certificat que DWSIM crée lui-même ; un écran démarré avec `--tls-cert=link.crt` vérifie aussi ce certificat. Un DWSIM installé sur un poste de bureau peut fournir des écrans sans le service, à partir de la ligne Écrans du panneau Paramètres de la fenêtre 3D.




![L’onglet Service.](images/screens_twin/service.png)

*L’onglet Service.*



#### Le jumeau dans la fenêtre 3D

DWSIM 3D (**CAO \> Concepteur/visionneuse 3D** (*CAD Tools \> 3D Designer/Viewer*)) affiche l’usine que le jumeau suit. Outre les indicateurs en direct, les étiquettes avec les valeurs de l’usine et du modèle et les halos, la fenêtre montre ce que le jumeau conclut, envoie l’opérateur de terrain là où une lecture est nécessaire, se déplace le long de l’horloge de l’usine, et garde la maintenance et les alarmes en vue. Une bannière d’une ligne en haut de la fenêtre donne la source, l’horloge de l’usine et l’écart entre le modèle et l’usine. La flèche à son extrémité droite ouvre les lignes qui indiquent ce que fait le jumeau, avec la réconciliation et l’optimum, et elle devient rouge lorsque la réconciliation soupçonne un transmetteur.

**Diagnostic :** lorsque la réconciliation échoue à son test global, la bannière l’indique en rouge et nomme le tag suspect, et l’étiquette et le halo du suspect deviennent rouges dans l’usine. **Go to** amène la vue sur l’instrument. Lorsque la réconciliation réussit et que l’optimisation trouve de meilleures consignes, la bannière donne le gain et l’étiquette de chaque tag de décision indique où il irait (par exemple `TIC-101.SP 45.0 to 48.9 C at the optimum`). L’étiquette d’une contrainte qui retient l’optimum indique qu’elle est **à sa limite** (*at its limit*).

**Tournées de terrain :** lorsque la réconciliation soupçonne un transmetteur, le jumeau propose une tournée : le presse-papiers de la barre du bas devient orange, et son panneau indique quel indicateur local lire, au même point que le suspect, et pourquoi. **Montrer** (*Show me*) amène la vue sur l’indicateur, où se dresse une balise, et un chemin en pointillés y conduit depuis l’opérateur de terrain. Lorsque l’opérateur appuie sur **J’y vais** (*I’m going*), le jumeau marque la tournée comme prise en charge ; l’opérateur se rend à l’indicateur, lit le cadran, saisit la valeur et appuie sur **Envoyer** (*Send*). Si l’usine est stable, le jumeau réconcilie aussitôt, et la lecture entre dans la réconciliation comme une mesure de plus, avec le sigma d’un indicateur local. Le panneau donne alors le verdict : dans l’usine d’exemple, avec TT-101 qui lit 3 °C de trop, la lecture locale de 42.6 °C concorde avec la valeur réconciliée de 42.56 °C, et le jumeau indique que TT-101 lit 2.4 °C de trop et qu’il faut le réétalonner ou le remplacer. La liste **Lectures de terrain** (*Field readings*) sous les tags mesurés de l’onglet Réconciliation, dans les deux interfaces, montre chaque lecture, qui l’a faite et la réconciliation qui l’a utilisée. La réconciliation utilise une lecture pendant 30 minutes après qu’elle a été faite ; ce délai et les sigmas se trouvent dans la section `Field` du fichier de réglages du jumeau.




![La tournée issue du jumeau dans la fenêtre 3D, avec le verdict sur TT-101.](images/screens_twin/twin3d_round.png)

*La tournée issue du jumeau dans la fenêtre 3D, avec le verdict sur TT-101.*



**Barre de temps :** la barre de temps, à côté de la barre du bas, déplace la vue le long de l’horloge de l’usine. À gauche de l’instant présent, les étiquettes montrent les valeurs que l’usine et le modèle avaient à ce moment-là, à partir de la mémoire du miroir ou de l’historien, et la bannière indique quel instant est affiché. À droite, les étiquettes montrent la dernière prévision sous forme de fantôme : chaque valeur qui va varier de plus de 1 % est dessinée en violet avec sa valeur future et la valeur actuelle. **Scénario hypothétique** (*What-if*) montre de la même façon la fin du dernier scénario hypothétique, et **Optimum** (*Optimum*) montre l’optimum de la dernière optimisation, avec les contraintes qui le limitent. **Actuel** (*Now*) revient à l’usine en direct.




![La prévision sous forme de fantôme : la température du ballon dans 20 minutes.](images/screens_twin/twin3d_time_ahead.png)

*La prévision sous forme de fantôme : la température du ballon dans 20 minutes.*



**Notes de maintenance :** pour chaque paramètre suivi, le jumeau trace une droite à travers sa santé (en pourcentage de la valeur nominale) sur les derniers jours dans l’historien, et calcule quand la droite franchit la limite de nettoyage, 70 % de la valeur nominale par défaut. Lorsque la limite est proche, l’équipement reçoit un ordre de travail suspendu au-dessus de lui dans l’usine, avec le rythme, la date et une petite courbe de sa santé. **Notes de maintenance** (*Maintenance notes*) dans la bannière (**Ordres de travail** (*Work orders*) lorsqu’il y en a) liste chaque paramètre en plaçant les ordres de travail en premier, et un clic amène la vue sur l’équipement. Lorsque l’historien ne contient pas encore assez d’historique, la note l’indique. L’équipe de maintenance de la fenêtre 3D prend un ordre de travail du jumeau avant les tâches aléatoires.




![Un ordre de travail du jumeau sur le refroidisseur final.](images/screens_twin/twin3d_maint.png)

*Un ordre de travail du jumeau sur le refroidisseur final.*



**Alarmes :** lorsqu’une alarme très haute ou très basse arrive, la bannière clignote, la plus récente de ces alarmes reste dans la bannière et, avec **Suivre les alarmes HH/LL** (*Follow HH/LL alarms*) cochée, la vue se déplace jusqu’à l’instrument et le sélectionne. L’option est activée par défaut sur les écrans en lecture seule de la salle de contrôle et désactivée dans la fenêtre du schéma de procédé. Les alarmes qui étaient déjà actives à l’ouverture de la fenêtre ne déplacent pas la vue.

**Torche en direct :** lorsque le schéma de procédé comporte un réseau de conduites avec un Nez de torche (*Flare Tip*), le jumeau dessine la flamme du nez qui brûle le plus, telle que la dernière résolution du réseau l’a laissée, avec son rayonnement, et la dessine de nouveau lorsque le dégagement de chaleur varie de plus de 10 %, au plus toutes les 30 secondes. En dessous de 0.5 MW, le nez ne brûle que le gaz de purge et la fenêtre ne dessine pas de flamme. La bannière donne le dégagement de chaleur et la cible la plus exposée avec son rayonnement.




![La torche en direct de l’exemple de réseau de torche.](images/screens_twin/twin3d_flare.png)

*La torche en direct de l’exemple de réseau de torche.*



Un écran de la salle de contrôle peut démarrer sur un équipement précis avec `DWSIM3D.exe -- --view --focus=E-101` : la vue cadre cet objet dès que la scène arrive, ce qui convient pour un écran placé à côté de l’équipement ou pour un lien depuis un ordre de travail.

#### Exercices à partir de l’historique de l’usine

Tant que le modèle suit l’usine, le jumeau conserve une copie du modèle toutes les 15 minutes de temps d’usine, dans le dossier `snapshots` de l’historien, pendant 7 jours. **Exercice de formation...** (*Training exercise...*) dans l’onglet Historique transforme la période affichée en un exercice de la Formation des opérateurs (*Operator Training*) : il prend la copie qui précède immédiatement la période, remet les régulateurs dans les modes qu’ils avaient dans l’usine, et ajoute un scénario qui part de cet état. Le scénario rejoue les entrées de l’usine (alimentations, vannes et autres tags d’entrée) et les paramètres suivis tels qu’ils ont été enregistrés, de sorte que le défaut caché se développe dans l’exercice comme il l’a fait dans l’usine, et les alarmes de la période deviennent des objectifs à éviter. Les consignes, les modes et les sorties des régulateurs restent au stagiaire : les changements que les opérateurs ont faits dans l’usine vont à la place dans la réponse attendue du scénario, et la description, que l’instructeur lit, nomme le défaut caché. Un second DWSIM sans fenêtres construit le fichier, comme pour la prévision.

Lorsque la période commence avant la première copie, l’exercice commence à la première copie. Les réglages des copies se trouvent dans la section `Training` du fichier de réglages du jumeau (**Exporter...** et **Importer...** dans le premier onglet) : `SnapshotMinutes`, `RetentionDays` et `Enabled`.

Dans l’usine d’exemple, la puissance du refroidisseur final est tombée à 68 % de la valeur nominale dans l’usine virtuelle. Le jumeau a produit un exercice de 19 minutes qui part d’une copie prise 2 minutes avant le défaut et, comme l’usine n’est entrée dans aucune alarme pendant cette période, le scénario n’a pas d’objectifs à éviter. Lorsque l’exercice s’est exécuté sans que personne touche aux régulateurs, ses températures sont restées à moins de 3.2 % (RMS) de l’enregistrement de l’usine, et les débits, les niveaux et les pressions à moins de 2.5 %.

#### L’assistant AI et le jumeau

L’assistant AI lit le jumeau pendant qu’il s’exécute. Il liste les plus grands résidus et la qualité des données, explique la santé des équipements, lit l’historique, lance des prévisions et des scénarios hypothétiques, réconcilie les données de l’usine et nomme l’instrument à vérifier lorsque le test global échoue, lit le dernier optimum, lit les valeurs à un instant du passé ou de la prévision, liste les notes de maintenance et crée un exercice de formation à partir d’un intervalle de l’historique. Lorsque les règles d’écriture vers l’usine autorisent un tag, il dépose une recommandation avec sa raison pour qu’une personne l’applique, ou il place l’optimum dans l’onglet Écriture vers l’usine. Il ne fait jamais confiance à un certificat de serveur, n’arme jamais l’écriture vers l’usine et n’applique jamais une écriture.

