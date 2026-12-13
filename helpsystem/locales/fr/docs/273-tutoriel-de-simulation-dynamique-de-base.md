# Tutoriel de simulation dynamique de base

#### Introduction

Dans ce tutoriel, nous allons apprendre à réaliser la simulation dynamique d’un réservoir d’eau, en ajoutant un régulateur PID (*PID Controller*) pour maintenir le niveau de liquide dans le réservoir autour d’une valeur souhaitée.

#### Modèle DWSIM (interface classique)

Créez et configurez une nouvelle simulation. Ajoutez l’eau comme seul composé et utilisez le paquet de propriétés Steam Tables.

##### Construction du modèle

1.  Construisez votre modèle comme sur l’image suivante :

    


![Modèle du réservoir d’eau](images/screens60/dynmodel1.png)

*Modèle du réservoir d’eau*



2.  Activez le **Mode dynamique** (*Dynamic Mode*).

3.  Réglez la pression du courant d’entrée sur 130000 Pa et le débit massique (*Mass Flow*) sur 10 kg/s. Dans son onglet Conditions du courant (*Stream Conditions*), réglez Dynamic P/F Spec sur Flow.

    


![Propriétés du courant d’entrée.](images/screens60/dynmodel2.png)

*Propriétés du courant d’entrée.*



4.  Réglez le type de calcul (*Calculation Type*) de V-01 sur Liquid Service Kv/Cv (Deprecated), Kv\[Cv\](max) (IEC 60534) sur 100, avec Kv sélectionné, laissez la case Use Opening (%) versus Kv\[Cv\]/Kv\[Cv\]max (%) relationship décochée et réglez Valve Opening (%) sur 50. Le débit d’entrée est fixé, donc V-01 ne fait que définir la pression de ms02 ; avec la case cochée, elle laisse passer la moitié de son Kv et le régime permanent place ms02 en dessous de la pression atmosphérique (0.78 bar).

5.  Réglez le volume de T-01 sur 2 m3 et, dans son panneau Propriétés du mode dynamique (*Dynamic Mode Properties*), Height sur 2 m. Laissez Reset Content décoché : chaque exécution de ce tutoriel part de l’état mémorisé NewState1, pris alors que le réservoir est vide, de sorte que le réservoir démarre vide à chaque fois.

6.  Réglez le type de calcul (*Calculation Type*) de V-02 sur Liquid Service Kv/Cv (Deprecated), Kv\[Cv\](max) (IEC 60534) sur 400, avec Kv sélectionné, cochez Use Opening (%) versus Kv\[Cv\]/Kv\[Cv\]max (%) relationship avec Opening/Kv\[Cv\] rel. type sur Linear, et réglez Valve Opening (%) sur 50.

7.  Réglez la pression du courant de sortie sur 101325 Pa. Réglez son Dynamic P/F Spec sur Pressure.

Avec les réglages ci-dessus, le débit d’eau entrant dans le réservoir sera fixé à 10 kg/s. Le modèle dynamique du réservoir prend en compte la contribution de la hauteur de liquide (pression statique) pour la pression du courant de sortie du réservoir. Comme la pression du courant de sortie de V-02 est fixée, le débit de sortie réel sera calculé par la vanne à partir de l’ouverture actuelle et des pressions des courants connectés. Par conséquent, le niveau de liquide dans le réservoir variera selon la différence entre les débits d’entrée et de sortie.

##### Simulation dynamique

1.  Ajoutez un indicateur de niveau (*Level Gauge*) et associez-le à la propriété Liquid Level du réservoir. Réglez sa valeur maximale sur 3 m.

2.  Cliquez sur Mémoriser l’état actuel (*Store Current*) (groupe États du schéma de procédé (*Flowsheet States*) de la barre d’outils du schéma de procédé) et enregistrez l’état actuel du schéma de procédé sous le nom **NewState1**.

3.  Allez dans le **Gestionnaire de dynamique** (*Dynamics Manager*) et créez un nouvel intégrateur (Int1) avec un pas d’intégration (*Integration Step*) (ms) égal à 5000 et une durée (Duration) égale à 10 minutes. Ajoutez d’abord le niveau de liquide du réservoir, puis les ouvertures des deux vannes, comme variables surveillées (*Monitored Variables*) de cet intégrateur.

4.  Créez un nouveau planning (Sch1), sélectionnez Int1 comme intégrateur associé (*Associated Integrator*), laissez Utiliser l’état actuel (*Use Current State*) décoché et sélectionnez NewState1 comme état initial du schéma de procédé (*Initial Flowsheet State*).

5.  Ouvrez le panneau Commandes de l’intégrateur (*Integrator Controls*), sélectionnez Sch1 dans la zone Schedule et cliquez sur Exécuter le planning (*Run Schedule*). Le niveau de liquide dans le réservoir monte d’abord rapidement (0.23 m après 1 minute) et se stabilise à 0.33 mètre après environ 7 minutes, lorsque la charge de liquide pousse exactement 10 kg/s à travers V-02.

6.  Dans le panneau Commandes de l’intégrateur (*Integrator Controls*), cliquez sur le bouton **Afficher les résultats** (*View Results*). Dans la feuille de calcul créée, sélectionnez les colonnes A et B (temps et niveau de liquide), faites un clic droit et sélectionnez Créer un graphique XY 2D à partir de la sélection. Affichez le graphique généré.

    


![Niveau de liquide en fonction du temps.](images/screens60/dynmodel3.png)

*Niveau de liquide en fonction du temps.*



##### Ajout d’un régulateur PID

1.  Ajoutez un régulateur PID (*PID Controller*) au schéma de procédé et définissez l’ouverture de V-02 comme variable manipulée et le niveau de liquide du réservoir comme variable régulée. La consigne doit être égale à 1 (m). Réglez Kp sur 100, Ki et Kd sur 0 (un nouveau régulateur démarre avec Kp 10, Ki 2 et Kd 2) et cochez Action inverse (*Reverse Acting*). Laissez la plage de la variable manipulée (*Manipulated Variable Span*) de l’onglet Advanced à 0 : le régulateur met alors sa sortie à l’échelle de la consigne, de sorte qu’avec une consigne de 1 m, l’ouverture de la vanne vaut 1 % plus Kp % par mètre d’écart de niveau (Kp 100 ouvre V-02 de 100 % par mètre).

2.  Ajoutez un nouveau graphique au schéma de procédé et associez-le à l’élément History du PID.

3.  Ouvrez le panneau Commandes de l’intégrateur (*Integrator Controls*) et exécutez de nouveau Sch1. V-02 reste fermée pendant que le réservoir se remplit, et le niveau de liquide se stabilise autour de 1.25 mètre après 3 minutes, avec V-02 ouverte à environ 26 %. Avec une action proportionnelle seule, le régulateur a besoin d’un écart permanent pour maintenir la vanne ouverte : c’est l’erreur statique de la régulation proportionnelle.

4.  Réglez maintenant Ki du régulateur sur 10 et exécutez de nouveau Sch1. L’action intégrale supprime l’erreur statique : le niveau de liquide monte jusqu’à environ 1.6 mètre, oscille autour de la consigne pendant que V-02 passe de fermée à complètement ouverte, et se stabilise à 1.0 mètre après environ 8 minutes, avec V-02 ouverte à environ 29 %.

    


![Niveau de liquide en fonction du temps avec le régulateur engagé.](images/screens60/dynmodel4.png)

*Niveau de liquide en fonction du temps avec le régulateur engagé.*



##### Réglage des régulateurs PID

1.  Ouvrez l’outil de réglage des régulateurs PID (*PID Controller Tuning Tool*) (Réglage des régulateurs PID dans le menu Dynamique), sélectionnez Sch1 dans Schedule, cochez le régulateur ajouté à la simulation sous Controllers, laissez Itérations max (*Max Iterations*) à 30 et cliquez sur Lancer le réglage (*Start Tuning*). L’outil restaure l’état initial du planning et exécute le planning une fois par itération, en cherchant Kp, Ki et Kd qui donnent l’erreur totale la plus faible, puis il écrit les meilleurs gains dans le régulateur. En partant de Kp 100, Ki 10 et Kd 0, il aboutit près de Kp 159, Ki 5.6 et Kd 15.8, et l’erreur totale passe de 21.4 à 15.5. La recherche n’a pas de partie aléatoire : les mêmes gains de départ donnent le même résultat, et d’autres gains de départ donnent un résultat différent, mais similaire.

    


![Outil de réglage des régulateurs PID (<em>PID Controller Tuning Tool</em>).](images/screens60/dynmodel5.png)

*Outil de réglage des régulateurs PID (<em>PID Controller Tuning Tool</em>).*



2.  Ouvrez le panneau Commandes de l’intégrateur (*Integrator Controls*) et exécutez la simulation dynamique. Le niveau de liquide atteint un pic près de 1.5 mètre environ 2.5 minutes après le début de l’exécution et se stabilise à 1 mètre après 4 à 5 minutes. Remarquez qu’il y a encore un très fort dépassement du niveau de liquide, même après le réglage du PID. La cause est le terme intégral : avec les limites de sortie par défaut (-1000 et 1000), le régulateur ne voit jamais V-02 saturer, de sorte que, pendant que le réservoir se remplit, l’intégrale descend jusqu’à sa limite Protection anti-emballement (*Wind-Up Guard*) et maintient V-02 fermée jusqu’à ce que le niveau soit bien au-dessus de la consigne. Vous pouvez peut-être essayer de le régler de nouveau avec d’autres valeurs initiales de Kp, Ki et Kd et/ou augmenter le nombre d’exécutions de l’optimiseur. Régler Min. Ouput (Absolute) et Max Output (Absolute) sur 0 et 100, la plage de l’ouverture de la vanne, arrête l’emballement : avec les mêmes gains réglés, le niveau atteint alors un pic d’environ 1.14 mètre et se stabilise après 3 minutes.

    


![Niveau de liquide en fonction du temps avec le régulateur engagé.](images/screens60/dynmodel6.png)

*Niveau de liquide en fonction du temps avec le régulateur engagé.*



#### Mode temps réel

1.  Passez le schéma de procédé en **Mode panneau de commande** (*Control Panel Mode*). Il devrait devenir sombre et en lecture seule, c’est-à-dire que vous ne pouvez pas faire glisser ni ajouter de nouveaux objets.

2.  Exécutez la simulation dynamique en mode temps réel en cliquant sur le bouton Temps réel (horloge) du panneau Commandes de l’intégrateur (*Integrator Controls*). Une exécution en temps réel part de l’état initial du planning, de sorte que le réservoir se remplit de nouveau à partir de vide, et avance d’une seconde de temps de procédé par seconde.

3.  Après un certain temps, cliquez sur le régulateur PID (*PID Controller*) et réglez la valeur SP sur 1.7 (m). Observez comment le système réagit à ce changement : V-02 se ferme, le niveau dépasse environ 2.1 mètres, au-dessus de la hauteur de 2 m du réservoir (le réservoir écrit un avertissement dans le journal, car ce modèle n’a pas de débordement), et se stabilise à 1.7 mètre environ 3 minutes après le changement, avec V-02 ouverte à environ 22 %.

    


![Mode panneau de commande avec des modifications des paramètres du PID.](images/screens60/dynmodel7.png)

*Mode panneau de commande avec des modifications des paramètres du PID.*



4.  N’oubliez pas qu’après chaque exécution de l’intégrateur, vous pouvez cliquer sur **Afficher les résultats** (*View Results*) et inspecter les valeurs des variables surveillées lors de cette exécution.

