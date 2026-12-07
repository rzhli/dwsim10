# Configuration d’une simulation

Pour exécuter une simulation/un schéma de procédé, vous devez ajouter des constituants, configurer un paquet de propriétés (*Property Package*), ajouter des objets au schéma de procédé et les connecter les uns aux autres en suivant le flux du procédé.

Les deux premières étapes se font à l’un de deux endroits. L’**assistant de configuration de la simulation** (*Simulation Setup Wizard*) les parcourt dans l’ordre et apparaît de lui-même lorsqu’une simulation est créée; la fenêtre **Paramètres de la simulation** (*Simulation Settings*), ouverte avec Modifier \> Paramètres de la simulation ou avec Alt+M, contient en permanence les mêmes paramètres et sert à les modifier ensuite. Aucune des deux n’a de bouton OK: chaque modification est écrite dans la simulation dès qu’elle est faite, si bien qu’un assistant fermé à mi-chemin conserve tout ce qui a déjà été saisi.

L’assistant comporte neuf étapes, listées sur son côté gauche: Introduction, Type de procédé (*Process Type*), Constituants, Réactions, Paquets de propriétés (*Property Packages*), Système d’unités (*System of Units*), Comportement, Annuler/Rétablir et Détails. La fenêtre Paramètres de la simulation présente les mêmes éléments sous forme d’onglets: Constituants, Thermodynamique, Réactions, Bilans de matière et d’énergie (*Mass and Energy Balances*), Système d’unités, Comportement, Propriétés des objets (*Object Properties*) et Détails.

#### Type de procédé

L’étape **Type de procédé** permet à DWSIM de configurer la simulation pour un procédé type. Tout y est facultatif: **Simulation vierge** (*Blank Simulation*) est sélectionnée à l’ouverture de l’étape, et avec elle l’assistant continue comme il l’a toujours fait, avec les constituants, le paquet de propriétés et les réactions choisis à la main aux étapes suivantes.

Pour l’utiliser, choisissez un secteur d’activité à gauche (ou gardez **Toutes les industries** (*All industries*)) et un procédé dans la liste du milieu. La zone de recherche située au-dessus de la liste trouve un procédé par son nom, sa description, ses constituants ou son secteur d’activité, et Entrée sélectionne le premier trouvé. Le panneau de droite décrit le procédé et liste ses constituants, son paquet de propriétés, ses réactions et son système d’unités. Un procédé qui nécessite une opération unitaire ou un paquet de propriétés Patreon affiche le même badge de niveau (L1, L2 ou L3) que la palette d’objets, avec un cadenas lorsque l’adhésion actuelle n’inclut pas ce niveau.

Lorsque vous quittez l’étape, DWSIM ajoute à la simulation les constituants, le paquet de propriétés et les réactions du procédé, définit son système d’unités, et enregistre le type de procédé et les constituants clés dans les métadonnées de la simulation. Les étapes suivantes montrent ce qui a été ajouté, et vous pouvez tout modifier. Si vous revenez en arrière et choisissez un autre procédé, ce que le premier avait ajouté est retiré.

En bas du panneau, **Lorsque vous cliquez sur Terminer** (*When you click Finish*) choisit ce qui se passe à la fin de l’assistant:

- **Commencer avec un schéma de procédé vide** (*Start with an empty flowsheet*) (par défaut) laisse le schéma de procédé vide.

- **Construire le schéma de procédé initial de ce procédé** (*Build the starting flowsheet of this process*) ajoute les courants d’alimentation, les principales opérations unitaires et leurs connexions, avec des spécifications qui permettent au schéma de procédé de se résoudre tel quel, puis les dispose. Les compositions des alimentations et les spécifications ne sont qu’un point de départ: vérifiez-les par rapport à votre propre procédé avant d’utiliser les résultats.

- **Demander un schéma de procédé initial à l’assistant AI** (*Ask the AI Assistant for a starting flowsheet*) envoie le procédé à l’assistant DWSIM (*DWSIM Assistant*), qui en construit un. Cette option est affichée lorsque l’assistant est installé.

**Ou ouvrez une simulation prête à l’emploi** (*Or open a ready-made simulation*) liste les simulations du procédé qui se trouvent dans le dossier des exemples et dans la bibliothèque de cas (*Case Library*). **Ouvrir** (*Open*) ouvre la simulation sélectionnée à la place de la nouvelle simulation (un cas de la bibliothèque de cas est d’abord téléchargé), et la nouvelle simulation vide est fermée sans demander de l’enregistrer. Certains procédés, comme l’usine de pâte kraft ou la raffinerie d’alumine Bayer, ne sont proposés que de cette façon.

Les procédés proviennent de fichiers de catalogue intégrés à DWSIM. Vous pouvez ajouter vos propres procédés, ou remplacer un procédé intégré portant le même identifiant, en plaçant des fichiers de catalogue (JSON) dans le dossier Process Catalog de DWSIM Application Data dans votre dossier Documents.




![L’étape Type de procédé de l’assistant de configuration de la simulation.](images/screens103/process_type.png)

*L’étape Type de procédé de l’assistant de configuration de la simulation.*



#### Composants/constituants

DWSIM a besoin de deux informations essentielles pour démarrer correctement une simulation. La première concerne les composants (ou constituants) disponibles.

La liste des constituants correspond à l’étape **Constituants** (*Compounds*) de l’assistant et à l’onglet **Constituants** de la fenêtre Paramètres de la simulation (*Simulation Settings*). Pour ajouter un constituant à la simulation, trouvez-le avec la zone de recherche et sélectionnez-le dans la liste. Pour retirer un constituant ajouté, désélectionnez-le simplement.

Les constituants qui ne figurent pas dans les bases de données livrées avec DWSIM peuvent être créés ou importés avec les outils du menu **Outils** (*Tools*), décrits plus loin dans cette partie.




![Sélection d’un constituant avec l’assistant de configuration de la simulation.](images/screens102/Captura de tela 2026-08-21 101638.png)

*Sélection d’un constituant avec l’assistant de configuration de la simulation.*



#### Paquets de propriétés

Le paquet de propriétés (*Property Package*) est un ensemble de méthodes et de modèles pour le calcul des propriétés physiques et chimiques des courants de matière de la simulation. Il se compose d’un modèle thermodynamique - une équation d’état ou un modèle hybride - et de méthodes de calcul des propriétés, comme la tension superficielle de la phase liquide.




![Sélection d’un paquet de propriétés avec l’assistant de configuration de la simulation.](images/screens102/Captura de tela 2026-08-21 101720.png)

*Sélection d’un paquet de propriétés avec l’assistant de configuration de la simulation.*



Les paquets de propriétés sont ajoutés à l’étape **Paquets de propriétés** (*Property Packages*) de l’assistant et dans l’onglet **Thermodynamique** (*Thermodynamics*) de la fenêtre Paramètres de la simulation (*Simulation Settings*). Choisir un paquet dans la liste déroulante en ajoute une copie à la simulation; le même paquet peut être ajouté plusieurs fois, avec des paramètres différents à chaque fois.

Les paquets ajoutés sont listés en dessous dans une grille, où le nom peut être modifié et où chacun peut être inspecté, copié ou supprimé. **Configurer** (*Configure*) ouvre l’éditeur du paquet de propriétés, dont les onglets sont:

- **Paramètres d’interaction** (*Interaction Parameters*) - les paramètres binaires du modèle, affichés uniquement pour les paquets qui en utilisent. Les paires manquantes peuvent être estimées ou régressées à partir de données expérimentales.

- **Calculs d’équilibre** (*Equilibrium Calculations*) - la méthode numérique utilisée pour les calculs d’équilibre de phases (boucles imbriquées, Inside-Out ou minimisation de Gibbs), le type d’équilibre à forcer, la procédure de secours et les tolérances de convergence.

- **Calculs des propriétés** (*Property Calculations*) - la corrélation utilisée pour chaque propriété physique.

- **Paramètres des électrolytes** (*Electrolyte Settings*) - l’ensemble de réactions et les paramètres du solveur des paquets d’électrolytes, affichés uniquement pour ceux-ci.

- **Paramètres avancés** (*Advanced Settings*) - les constituants forcés dans la phase solide, et les remplacements de propriétés décrits dans le chapitre sur les scripts Python.



<a id="fig:Viewing-Property-Packages"></a>
![<span id="fig:Viewing-Property-Packages" data-label="fig:Viewing-Property-Packages"></span>Paquets de propriétés ajoutés dans l’onglet Thermodynamique de la fenêtre Paramètres de la simulation.](images/screens102/Captura de tela 2026-08-21 101745.png)

*Figure 1: <span id="fig:Viewing-Property-Packages" data-label="fig:Viewing-Property-Packages"></span>Paquets de propriétés ajoutés dans l’onglet Thermodynamique de la fenêtre Paramètres de la simulation.*






![L’éditeur du paquet de propriétés.](images/screens102/Captura de tela 2026-08-21 101759.png)

*L’éditeur du paquet de propriétés.*



###### Plusieurs paquets de propriétés (*Property Packages*)

DWSIM permet d’ajouter plusieurs paquets de propriétés à une même simulation (Figure [1](#fig:Viewing-Property-Packages)), qui peuvent être associés individuellement à chaque opération unitaire et à chaque courant de matière.

###### Ignorer le calcul d’équilibre dans les courants bien définis

Indique au solveur du schéma de procédé d’éviter les calculs répétés et d’ignorer les calculs d’équilibre dans les courants de matière (*Material Streams*) connectés à des ports spécifiques, comme les sorties d’un ballon séparateur (*Separator Vessel*) et d’une colonne de distillation (*Distillation Column*).

###### Forcer la phase du courant de matière

Vous pouvez remplacer la phase d’équilibre de **tous** les courants de matière du schéma de procédé en donnant à cette propriété la valeur souhaitée (*Vapeur*, *Liquide* ou *Solide*). La valeur par défaut est *Ne pas forcer*.

Lorsque cette propriété est définie sur l’un des noms de phase (*Vapeur*, *Liquide* ou *Solide*), le calcul d’équilibre est ignoré pour tous les courants de matière et tous les constituants sont placés dans la phase sélectionnée, avec la même composition que le mélange.

#### Systèmes d’unités

DWSIM comporte trois systèmes d’unités de base: le **système SI** (*SI System*) (sélectionné par défaut), le **système CGS** (*CGS System*) et le **système anglais (impérial)**. Le système d’unités utilisé est sélectionné dans l’onglet **Système d’unités** (*System of Units*) de la fenêtre Paramètres de la simulation (*Simulation Settings*), qui liste aussi l’unité choisie pour chaque grandeur.




![L’onglet Système d’unités de la fenêtre Paramètres de la simulation.](images/screens102/Captura de tela 2026-08-21 101814.png)

*L’onglet Système d’unités de la fenêtre Paramètres de la simulation.*



Vous pouvez aussi créer un système d’unités personnalisé, avec **Outils \> Systèmes d’unités** (*Tools \> Systems of Units*). Un nouveau jeu commence comme une copie d’un jeu existant, puis chaque grandeur reçoit l’unité que vous voulez. Il faut rappeler que le système d’unités peut être modifié à tout moment pendant la simulation - chaque valeur affichée à l’écran est convertie immédiatement.




![Création d’un nouveau système d’unités.](images/screens102/Captura de tela 2026-08-21 101826.png)

*Création d’un nouveau système d’unités.*



