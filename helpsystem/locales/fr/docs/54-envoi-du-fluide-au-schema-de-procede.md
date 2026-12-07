# Envoi du fluide au schéma de procédé

**Envoyer au schéma de procédé** (*Send to flowsheet*) écrit le fluide de la dernière exécution ou du dernier ajustement dans le schéma de procédé ouvert :

- les composants définis deviennent des composés de la base de données, et les pseudo-constituants deviennent des pseudo-composés pétroliers, tous avec les propriétés critiques, les facteurs acentriques et les masses molaires du fluide ;

- un paquet de propriétés de l’équation d’état de l’étude, étiqueté `PVT Analysis`, reçoit tous les paramètres d’interaction et les translations de volume ;

- un courant de matière étiqueté `PVT fluid` reçoit la composition, à la température du réservoir et à la pression de saturation.

Un nouvel envoi met à jour les mêmes composés, le même paquet et le même courant. L’algorithme de flash du schéma de procédé n’est pas modifié. Très près du point critique du fluide, le flash du schéma de procédé peut différer de celui de l’outil.

