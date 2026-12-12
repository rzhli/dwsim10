Les modèles de procédé dynamiques diffèrent des modèles en régime permanent par leur capacité à saisir le comportement dépendant du temps. La distinction va au-delà de l’ajout d’une dimension temporelle : les modèles dynamiques incorporent des termes d’accumulation de matière et d’énergie, la dynamique des boucles de régulation et la rétention des équipements, ce qui donne une représentation plus réaliste du fonctionnement réel d’une installation.

Alors que l’analyse en régime permanent sert principalement à la conception de schémas de procédé, en général pour déterminer les bilans de matière et d’énergie et les dimensions approximatives des équipements, ou peut-être les propriétés des courants, la capacité des modèles dynamiques à représenter le comportement transitoire ouvre tout un nouveau monde d’applications. Les applications typiques des modèles dynamiques sont les suivantes :

- analyse du comportement transitoire, y compris les performances lors du démarrage, de l’arrêt et des changements de charge ;

- analyse et conception de schémas de régulation (c’est-à-dire PID) ;

- conception de procédures de fonctionnement optimales, par exemple pour optimiser la transition entre les qualités de produit ;

- conception de procédés discontinus ;

- conception de procédés continus intrinsèquement dynamiques ;

- ajustement de données issues d’un fonctionnement hors régime permanent, par exemple des expériences dynamiques, qui contiennent beaucoup plus d’information que les expériences en régime permanent, ou estimation de paramètres de procédé à partir de données transitoires d’installation ;

- analyse de sécurité ;

- comptabilité des inventaires et réconciliation des données d’installation ;

- réestimation en ligne ou hors ligne de paramètres pour déterminer les principaux paramètres de fonctionnement ;

- capteurs logiciels en ligne ;

- formation des opérateurs.

La simulation dynamique est plus exigeante en calcul et mathématiquement plus complexe que l’analyse en régime permanent. Conceptuellement, elle peut être vue comme une suite d’évaluations quasi stationnaires à des pas de temps discrets, avec des variables d’état mises à jour à chaque pas selon les variations cumulées de matière et d’énergie.

Le modèle dynamique partage les mêmes paquets de propriétés physiques que le modèle en régime permanent et simule le comportement du système chimique de façon similaire. En revanche, le modèle dynamique utilise un autre jeu d’équations de conservation qui tiennent compte des variations au cours du temps.

Les équations de bilan de matière, d’énergie et de composition comprennent un terme d’accumulation (volume) supplémentaire, différencié par rapport au temps. L’intégration numérique sert à déterminer le comportement du procédé à des pas de temps successifs. Plus le pas est petit, plus la solution calculée se rapproche de la solution analytique. Toutefois, ce gain de rigueur est compensé par le temps de calcul supplémentaire nécessaire pour simuler la même durée de temps réel écoulé. Un compromis raisonnable consiste à utiliser le plus grand pas possible, tout en conservant un degré de précision acceptable sans devenir instable.

Dans DWSIM, la modélisation dynamique est gérée par le **Gestionnaire de dynamique** (*Dynamics Manager*). Les composants de la modélisation dynamique comprennent les **Événements** (*Events*) et les **Jeux d’événements** (*Event Sets*), les **Matrices de cause à effet** (*Cause-and-Effect Matrices*), les **Intégrateurs** (*Integrators*), les **Variables surveillées** (*Monitored Variables*) et les **Planifications** (*Schedules*).

