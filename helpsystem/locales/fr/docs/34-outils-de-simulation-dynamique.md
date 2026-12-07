# Outils de simulation dynamique

#### Mode panneau de commande

Le mode panneau de commande (*Control Panel*) rend le schéma de procédé en lecture seule et doit être utilisé lorsqu’une planification s’exécute en mode temps réel. Dans ce scénario, les valeurs des variables peuvent être modifiées par des zones de saisie. Vous pouvez aussi modifier certains paramètres des régulateurs PID en cliquant sur leurs icônes sur le schéma de procédé.




![Schéma de procédé exécuté en mode dynamique Panneau de commande (temps réel).](images/screens60/cpmode.png)

*Schéma de procédé exécuté en mode dynamique Panneau de commande (temps réel).*



#### Réglage des régulateurs PID

L’outil de réglage des régulateurs PID (*PID Controller Tuning*) peut servir à régler les paramètres (Kp, Ki et Kd) d’un ou de plusieurs régulateurs PID. Il utilise un optimiseur numérique (Simplex) pour obtenir les paramètres PID qui minimisent la somme des carrés des erreurs (PV - SP) sur toute l’exécution d’une planification.




![Outil de réglage des régulateurs PID](images/screens60/pidtuning.png)

*Outil de réglage des régulateurs PID*



