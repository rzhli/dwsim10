# Paramètres généraux

Vous pouvez accéder aux paramètres de l’application avec l’élément de menu **Modifier \> Paramètres généraux** (*Edit \> General Settings*) (Figure [1](#fig:generalconfig1)):



<a id="fig:generalconfig1"></a>
![<span id="fig:generalconfig1" data-label="fig:generalconfig1"></span>Section Paramètres généraux.](images/screens58/cui_gensettings.png)

*Figure 1: <span id="fig:generalconfig1" data-label="fig:generalconfig1"></span>Section Paramètres généraux.*



#### Solveur

L’onglet de configuration du solveur affiche un groupe de paramètres pour contrôler le comportement du solveur de DWSIM. Consultez l’article du wiki[Solver Configuration](http://dwsim.inforside.com.br/wiki/index.php?title=Solver_Configuration)pour plus de détails.

#### Schéma de procédé

##### Couper/copier/coller des objets du schéma de procédé (*Flowsheet Objects*)

- **Constituants** (*Compounds*): contrôle la façon dont les constituants sont traités pendant les opérations de couper/copier/coller.

- **Paquets de propriétés** (*Property Packages*): contrôle la façon dont les paquets de propriétés sont traités pendant les opérations de couper/copier/coller.

##### Annuler/rétablir

- **Recalculer le schéma de procédé**: définit si le schéma de procédé doit être recalculé après les opérations d’annulation/de rétablissement.

##### Éditeurs d’objets

- **Autoriser plusieurs éditeurs** (*Enable multiple editors*): permet d’afficher plusieurs éditeurs d’objets à la fois.

- **Fermer les éditeurs à la désélection** (*Close editors on deselecting*): ferme les éditeurs dès que l’objet modifié est désélectionné.

- **Position initiale par défaut** (*Default initial placement*): emplacement par défaut d’affichage des éditeurs d’objets.

#### Jeux de données utilisateur

Dans l’onglet de la base de données, vous avez des options pour supprimer, ajouter et modifier les jeux de données de constituants et de paramètres d’interaction définis par l’utilisateur.

#### Constituants de l’utilisateur

Ajoutez des références à des fichiers JSON contenant des données de corps purs, afin qu’elles soient disponibles au démarrage pour tous les schémas de procédé existants et nouveaux:




![](images/screens88/Captura de tela 2024-07-09 141433.png)



#### Sauvegarde

L’onglet Sauvegarde propose des options pour contrôler la fréquence d’enregistrement du fichier de sauvegarde. Vous pouvez aussi configurer l’option qui enregistre un fichier existant sous un autre nom au lieu de l’écraser.

#### <span id="subsec:Other" label="subsec:Other"></span>Autres

##### Messages

- **Afficher les conseils**: affiche des conseils contextuels dans la fenêtre d’informations (journal) du schéma de procédé.

- **Afficher ”Nouveautés”**: affiche une fenêtre contenant des informations sur les nouveautés de la version en cours d’exécution.

##### Mode débogage

- **Niveau de débogage**: contrôle la quantité d’informations écrites dans la fenêtre d’informations (journal) du schéma de procédé lors de la résolution de la simulation.

- **Rediriger la sortie de la console**: redirige la sortie de la console vers la fenêtre de console intégrée à DWSIM.

##### Langue de l’interface

- **Langue** (*Language*): définit la langue de l’interface. Nécessite un redémarrage.

##### CAPE-OPEN

- **Supprimer les phases solides...**: ceci sert à la compatibilité avec ChemSep. Si cette option est activée, DWSIM masque la phase solide des courants de matière (*Material Streams*) aux opérations unitaires CAPE-OPEN (*CAPE-OPEN Unit Operations*).

##### Propriétés constantes des constituants (*Compound Constant Properties*)

- **Ignorer les propriétés constantes des constituants...**: si cette option est activée, DWSIM n’utilise pas les données constantes des constituants issues des fichiers de simulation chargés, mais celles des bases de données de constituants elles-mêmes.

##### Paramètres du pont DWSIM/Python

- **Chemin des binaires Python**: définit le chemin où se trouvent les binaires de GNU Octave. Ce n’est nécessaire que si vous exécutez DWSIM sous Windows.

- **Délai d’expiration du processus Python**: définit le délai d’expiration des processus Octave, en minutes.

