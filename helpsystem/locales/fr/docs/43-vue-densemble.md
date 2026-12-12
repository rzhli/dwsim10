# Vue d’ensemble

L’outil Couplage avec le réservoir (*Reservoir Coupling*) exécute une simulation de réservoir avec le réseau de collecte et l’installation de procédé d’un schéma de procédé DWSIM. Le réservoir est résolu par OPM Flow, le simulateur black-oil open source de l’initiative Open Porous Media, à partir d’un fichier de modèle de réservoir ordinaire, que les ingénieurs réservoir appellent un deck (fichier `.DATA`). La surface est le schéma de procédé ouvert : un Réseau de conduites (*Pipe Network*) qui collecte les puits, suivi des équipements que contient la simulation.

Les deux modèles échangent des informations une fois par pas de rapport du modèle de réservoir :

1.  Le réservoir exécute un pas de rapport avec une limite de pression en tête de tubing (THP) sur chaque producteur et renvoie les débits d’huile, de gaz et d’eau de chaque puits.

2.  Les débits deviennent un courant compositionnel à chaque tête de puits, le schéma de procédé est résolu, et le Réseau de conduites renvoie la pression dont chaque tête de puits a besoin pour livrer sa production.

3.  Cette pression, sous-relaxée, devient la limite THP du puits au pas de rapport suivant.

4.  Des valeurs lues dans le schéma de procédé résolu peuvent aussi être envoyées au réservoir pour le pas suivant : un débit d’injection, une limite de production d’un groupe, ou le gaz de lift disponible pour les puits.

L’échange est explicite : chaque côté voit l’autre avec un retard d’un pas de rapport. Des pas de rapport courts et le facteur de relaxation maintiennent la cohérence des deux.

L’outil fait partie de l’édition Patreon, pour les membres Premium+. Il s’agit de l’élément **Couplage avec le réservoir (OPM Flow)** (*Reservoir Coupling (OPM Flow)*) du menu **Outils** (*Tools*) du schéma de procédé, dans les interfaces Classique et Multiplateforme.

#### Ce dont vous avez besoin

Un environnement Linux pour OPM Flow :  
sous Windows, le simulateur de réservoir s’exécute dans le sous-système Windows pour Linux (WSL), qui doit être installé avec une distribution telle qu’Ubuntu. Sous Linux, il s’exécute directement. OPM Flow n’a pas de paquet pour macOS.

Python 3 dans cet environnement :  
avec le module `venv` (`sudo apt install python3 python3-venv` sous Ubuntu).

OPM Flow :  
installé par l’outil lui-même, à partir du Python Package Index, dans un environnement Python dédié (environ 300 Mo). OPM Flow est un logiciel libre sous licence GPL et n’est pas distribué avec DWSIM.

Un modèle de réservoir :  
dans lequel chaque producteur à coupler a une limite THP et une table de lift (`VFPPROD`) affectée dans `WCONPROD`.

Un schéma de procédé :  
avec un Réseau de conduites qui contient un bloc Source pour chaque producteur, chacun rattaché à un courant de matière, et deux courants de matière qui donnent la composition de l’huile de bac de stockage et du gaz de séparateur.

