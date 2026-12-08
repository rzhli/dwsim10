# Configuration d’une simulation

Pour exécuter une simulation/un schéma de procédé, vous devez ajouter des constituants, configurer un paquet de propriétés (*Property Package*), ajouter des objets au schéma de procédé et les connecter les uns aux autres en suivant le flux du procédé.

Les deux premières étapes se font à l’un de deux endroits. L’assistant **Nouvelle simulation** (*New Simulation*) les parcourt dans l’ordre lorsqu’une simulation est créée, et la fenêtre **Paramètres de la simulation** (*Simulation Settings*), ouverte avec Modifier \> Paramètres de la simulation (*Edit \> Simulation Settings*) ou avec Alt+M, contient en permanence les mêmes paramètres et sert à les modifier ensuite. L’assistant complète la simulation lorsque vous cliquez sur Terminer (*Finish*), et Annuler (*Cancel*) annule ce qu’il a fait. La fenêtre Paramètres de la simulation n’a pas de bouton OK: chaque modification qui y est faite est écrite dans la simulation dès qu’elle est faite.

Les étapes de l’assistant sont listées sur son côté gauche: Point de départ (*Starting Point*), Procédé (*Process*) (lorsque vous partez d’un procédé du catalogue), Constituants (*Compounds*), Réactions (lorsque DWSIM trouve des réactions entre les constituants), Paquet de propriétés (*Property Package*), et Unités et options (*Units and Options*). La fenêtre Paramètres de la simulation présente les mêmes éléments sous forme d’onglets: Constituants, Thermodynamique (*Thermodynamics*), Réactions, Bilans de matière et d’énergie (*Mass and Energy Balances*), Système d’unités (*System of Units*), Comportement (*Behavior*), Propriétés des objets (*Object Properties*) et Détails (*Details*).

#### Procédé {#sec:process-catalog}

L’étape **Procédé** (*Process*) permet à DWSIM de configurer la simulation pour un procédé type. Elle apparaît lorsque vous choisissez **Un procédé du catalogue** (*A Process of the Catalog*) à l’étape Point de départ (*Starting Point*). Avec **Simulation vierge** (*Blank Simulation*), vous choisissez vous-même les constituants, le paquet de propriétés et les réactions aux étapes suivantes.

Pour l’utiliser, choisissez une industrie dans la liste située au-dessus des procédés (ou gardez **Toutes les industries** (*All industries*)) et un procédé dans la liste. La zone de recherche trouve un procédé par son nom, sa description, ses constituants ou son industrie. Le panneau de droite décrit le procédé et liste ses constituants, son paquet de propriétés, ses réactions, son système d’unités et son schéma de procédé initial. Un procédé qui nécessite une opération unitaire ou un paquet de propriétés Patreon affiche le même badge de niveau (L1, L2 ou L3) que la palette d’objets.

Lorsque vous quittez l’étape, DWSIM ajoute à la simulation les constituants, le paquet de propriétés et les réactions du procédé, définit son système d’unités, et enregistre le type de procédé et les constituants clés dans les métadonnées de la simulation. Les étapes suivantes montrent ce qui a été ajouté, et vous pouvez tout modifier. Si vous revenez en arrière et choisissez un autre procédé, ce que le premier avait ajouté est retiré, et si vous cliquez sur Annuler, tout est retiré.

Sous la liste, **Lorsque vous cliquez sur Terminer** (*When you click Finish*) choisit ce qui se passe à la fin de l’assistant:

- **Laisser le schéma de procédé vide (*Leave the flowsheet empty*):** l’assistant n’ajoute pas d’objet au schéma de procédé. C’est l’option par défaut pour un procédé qui n’a pas de schéma de procédé initial.

- **Construire le schéma de procédé initial (*Build the starting flowsheet*):** l’assistant ajoute les courants d’alimentation, les principales opérations unitaires et leurs connexions, avec des spécifications qui permettent au schéma de procédé de se résoudre tel quel, puis les dispose. C’est l’option par défaut pour un procédé qui a un schéma de procédé initial. Les compositions des alimentations et les spécifications ne sont qu’un point de départ: vérifiez-les par rapport à votre propre procédé avant d’utiliser les résultats.

- **Le demander à l’assistant IA (*Ask the AI Assistant for it*):** l’assistant envoie le procédé à l’Assistant DWSIM (*DWSIM Assistant*), qui construit un schéma de procédé initial. Cette option apparaît lorsque l’Assistant DWSIM est installé.

Certains procédés, comme l’usine de pâte kraft ou la raffinerie d’alumine Bayer, ne sont proposés que sous forme de simulations prêtes à l’emploi. Le panneau d’un tel procédé l’indique, et ses simulations se trouvent sur la page Exemples et cas (*Examples and Cases*) de l’écran d’accueil.

Les procédés proviennent de fichiers de catalogue intégrés à DWSIM. Vous pouvez ajouter vos propres procédés, ou remplacer un procédé intégré portant le même identifiant, en plaçant des fichiers de catalogue (JSON) dans le dossier Process Catalog de DWSIM Application Data dans votre dossier Documents.



<a id="fig:newsim-process-cp"></a>
![<span id="fig:newsim-process-cp" data-label="fig:newsim-process-cp"></span>L’étape Procédé (<em>Process</em>) de l’assistant Nouvelle simulation (<em>New Simulation</em>).](images/screens111/newsim_process_cp.png)

*Figure 1: <span id="fig:newsim-process-cp" data-label="fig:newsim-process-cp"></span>L’étape Procédé (<em>Process</em>) de l’assistant Nouvelle simulation (<em>New Simulation</em>).*



#### Composants/constituants

DWSIM a besoin de deux informations essentielles pour démarrer correctement une simulation. La première concerne les composants (ou constituants) disponibles.

La liste des constituants correspond à l’étape **Constituants** (*Compounds*) de l’assistant et à l’onglet **Constituants** de la fenêtre Paramètres de la simulation (*Simulation Settings*). Pour ajouter un constituant à la simulation, trouvez-le avec la zone de recherche et cochez-le dans la liste. Pour retirer un constituant ajouté, décochez-le.

Les constituants qui ne figurent pas dans les bases de données livrées avec DWSIM peuvent être créés ou importés avec les outils du menu **Outils** (*Tools*), décrits plus loin dans cette partie.



<a id="fig:newsim-compounds-cp"></a>
![<span id="fig:newsim-compounds-cp" data-label="fig:newsim-compounds-cp"></span>L’étape Constituants (<em>Compounds</em>) de l’assistant Nouvelle simulation (<em>New Simulation</em>).](images/screens111/newsim_compounds_cp.png)

*Figure 2: <span id="fig:newsim-compounds-cp" data-label="fig:newsim-compounds-cp"></span>L’étape Constituants (<em>Compounds</em>) de l’assistant Nouvelle simulation (<em>New Simulation</em>).*



#### Paquets de propriétés

Le paquet de propriétés (*Property Package*) est un ensemble de méthodes et de modèles pour le calcul des propriétés physiques et chimiques des courants de matière de la simulation. Il se compose d’un modèle thermodynamique - une équation d’état ou un modèle hybride - et de méthodes de calcul des propriétés, comme la tension superficielle de la phase liquide.



<a id="fig:newsim-package-cp"></a>
![<span id="fig:newsim-package-cp" data-label="fig:newsim-package-cp"></span>L’étape Paquet de propriétés (<em>Property Package</em>) de l’assistant Nouvelle simulation (<em>New Simulation</em>).](images/screens111/newsim_package_cp.png)

*Figure 3: <span id="fig:newsim-package-cp" data-label="fig:newsim-package-cp"></span>L’étape Paquet de propriétés (<em>Property Package</em>) de l’assistant Nouvelle simulation (<em>New Simulation</em>).*



Les paquets de propriétés sont ajoutés à l’étape **Paquet de propriétés** (*Property Package*) de l’assistant et dans l’onglet **Thermodynamique** (*Thermodynamics*) de la fenêtre Paramètres de la simulation (*Simulation Settings*). Dans l’assistant, lorsque vous cliquez sur un paquet recommandé ou en choisissez un dans la liste, une copie de ce paquet est ajoutée à la simulation, et dans l’onglet Thermodynamique, lorsque vous choisissez un paquet dans la liste déroulante, le résultat est le même. Le même paquet peut être ajouté plusieurs fois, avec des paramètres différents à chaque fois.

Les paquets ajoutés sont listés en dessous dans une grille, où le nom peut être modifié et où chacun peut être inspecté, copié ou supprimé. **Configurer** (*Configure*) ouvre l’éditeur du paquet de propriétés, dont les onglets sont:

- **Paramètres d’interaction** (*Interaction Parameters*) - les paramètres binaires du modèle, affichés uniquement pour les paquets qui en utilisent. Les paires manquantes peuvent être estimées ou régressées à partir de données expérimentales.

- **Calculs d’équilibre** (*Equilibrium Calculations*) - la méthode numérique utilisée pour les calculs d’équilibre de phases (boucles imbriquées, Inside-Out ou minimisation de Gibbs), le type d’équilibre à forcer, la procédure de secours et les tolérances de convergence.

- **Calculs des propriétés** (*Property Calculations*) - la corrélation utilisée pour chaque propriété physique.

- **Paramètres des électrolytes** (*Electrolyte Settings*) - l’ensemble de réactions et les paramètres du solveur des paquets d’électrolytes, affichés uniquement pour ceux-ci.

- **Paramètres avancés** (*Advanced Settings*) - les constituants forcés dans la phase solide, et les remplacements de propriétés décrits dans le chapitre sur les scripts Python.



<a id="fig:Viewing-Property-Packages"></a>
![<span id="fig:Viewing-Property-Packages" data-label="fig:Viewing-Property-Packages"></span>Paquets de propriétés ajoutés dans l’onglet Thermodynamique de la fenêtre Paramètres de la simulation.](images/screens102/Captura de tela 2026-08-21 101745.png)

*Figure 4: <span id="fig:Viewing-Property-Packages" data-label="fig:Viewing-Property-Packages"></span>Paquets de propriétés ajoutés dans l’onglet Thermodynamique de la fenêtre Paramètres de la simulation.*






![L’éditeur du paquet de propriétés.](images/screens102/Captura de tela 2026-08-21 101759.png)

*L’éditeur du paquet de propriétés.*



###### Plusieurs paquets de propriétés (*Property Packages*)

DWSIM permet d’ajouter plusieurs paquets de propriétés à une même simulation (Figure [4](#fig:Viewing-Property-Packages)), qui peuvent être associés individuellement à chaque opération unitaire et à chaque courant de matière.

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



