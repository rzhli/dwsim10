# Écran d’accueil

Lorsque DWSIM démarre, il affiche l’écran d’accueil (Figure [1](#fig:figura-boasvindas)). L’écran remplit la fenêtre principale jusqu’à ce que vous créiez ou ouvriez une simulation. Vous pouvez le fermer avec le bouton situé dans son coin supérieur droit, et Vue \> Écran d’accueil (*View \> Home Screen*) l’affiche de nouveau.



<a id="fig:figura-boasvindas"></a>
![La page de démarrage de l’écran d’accueil de DWSIM.](images/screens110/welcome_classic.png)

*Figure 1: La page de démarrage de l’écran d’accueil de DWSIM.*



La barre de gauche indique le nom et la version de DWSIM ainsi que les quatre pages de l’écran. En bas de la barre, DWSIM affiche votre niveau d’adhésion et un lien qui compare les niveaux. Les quatre pages sont les suivantes:

- **Page d’accueil (*Start Page*):** Cette page affiche, sur une seule ligne, les simulations que vous avez ouvertes en dernier, ainsi que les cartes qui lancent les tâches principales. Les cartes sont réparties en cinq groupes: Simuler, Sécurité et décharge (*Safety and Relief*), Écoulement et production (*Flow and Production*), Exploitation de l’unité (*Plant Operation*) et Données.

- **Fichiers récents (*Recent Files*):** Cette page liste toutes les simulations que vous avez ouvertes récemment. Lorsque vous cliquez sur l’une d’elles, le panneau de droite affiche son paquet de propriétés, ses constituants et un résumé du schéma de procédé, et un double-clic l’ouvre.

- **Exemples et cas (*Examples and Cases*):** Cette page liste les exemples installés avec DWSIM et les cas de la bibliothèque de cas (*Case Library*) en ligne (Figure [2](#fig:welcome-examples)). Vous pouvez les filtrer par secteur d’activité, par type d’étude et par source. Les liens situés à côté du filtre de source ouvrent le dépôt de la bibliothèque de cas et la page où vous pouvez proposer un cas.

- **Apprendre (*Learn*):** Cette page renvoie vers ce guide de l’utilisateur en PDF et en HTML, vers les tutoriels en ligne, la documentation de l’API, la littérature sur DWSIM et la page où vous pouvez soutenir le projet.



<a id="fig:welcome-examples"></a>
![La page Exemples et cas de l’écran d’accueil.](images/screens110/welcome_examples_classic.png)

*Figure 2: La page Exemples et cas de l’écran d’accueil.*



Lorsque vous cliquez sur une carte, DWSIM ouvre un court assistant. L’assistant demande les quelques informations dont la tâche a besoin, construit le schéma de procédé, puis ouvre l’outil. Les cartes sont les suivantes:

- **Nouvelle simulation (*New Simulation*):** Vous choisissez les constituants, le paquet de propriétés et un procédé type, et DWSIM part d’un schéma de procédé prêt à l’emploi.

- **Nouvelle simulation dynamique (*New Dynamic Simulation*):** L’assistant transforme un schéma de procédé en régime permanent convergé en un modèle dynamique avec des régulateurs, des événements et un intégrateur.

- **À partir d’un plan ou d’un autre simulateur (*From a Drawing or Another Simulator*):** DWSIM construit le schéma de procédé à partir d’un PFD ou d’un P&ID, ou il importe une simulation réalisée dans un autre simulateur. La carte apparaît lorsque l’import de plans ou l’import de simulations est installé.

- **Décrivez-le à l’assistant IA (*Describe It to the AI Assistant*):** Vous décrivez le procédé avec vos propres mots, et l’assistant construit le schéma de procédé. La carte apparaît lorsque l’assistant IA est installé.

- **Étude de dépressurisation (*Depressurization Study*):** L’étude suit la pression et la température d’un récipient pendant la décompression, avec ou sans incendie.

- **Réseau de torche (*Flare Network*):** Vous évaluez un réseau de torche existant, ou vous en concevez un nouveau à partir des charges de décharge. Cette carte nécessite le niveau 3.

- **Réseau d’eau incendie (*Fire Water System*):** Vous concevez ou vérifiez un système de bouches d’incendie, d’extinction par sprinklers, par déluge ou par mousse selon la norme du site. Cette carte nécessite le niveau 3.

- **Étude de sécurité des procédés (*Process Safety Study*):** Vous réalisez une HAZOP, une analyse préliminaire des risques, une LOPA ou une gestion des modifications sur un schéma de procédé. Cette carte nécessite le niveau 2.

- **Production intégrée (*Integrated Production*):** DWSIM couple le réservoir, les puits et le réseau de collecte jusqu’à l’entrée de l’usine. Cette carte nécessite le niveau 3.

- **Jumeau numérique (*Digital Twin*):** Vous connectez un schéma de procédé aux données de l’usine et vous suivez le procédé pendant son fonctionnement. Cette carte nécessite le niveau 3.

- **Formation des opérateurs (*Operator Training*):** Vous construisez un simulateur de formation des opérateurs à partir d’un schéma de procédé dynamique, avec une IHM et des exercices guidés. Cette carte nécessite le niveau 3.

- **Constituants et données (*Compounds and Data*):** Vous créez des constituants et des solides, vous régressez des paramètres d’interaction et vous gérez les bases de données de constituants.

Si une carte nécessite un niveau d’adhésion, elle l’indique par un badge (L2 ou L3). Lorsque votre niveau est inférieur à celui qu’exige la carte, celle-ci affiche aussi un cadenas, et un clic sur celui-ci ouvre la comparaison des niveaux.

Les éléments suivants sont affichés dans la fenêtre principale de DWSIM:

- ***Barre de menus***, avec des boutons pour ouvrir/enregistrer/créer des simulations, des cas du créateur de composés et de régression de données, configurer la simulation active, régler les préférences générales, lancer des outils, configurer le mode d’affichage des fenêtres filles, etc.;

- ***Barre de boutons,*** pour ouvrir, enregistrer et créer de nouvelles simulations en régime permanent, des cas du créateur de composés et de régression de données.

Il existe plusieurs façons d’accéder aux opérations les plus courantes sur les fichiers de simulation et sur les cas du créateur de composés et de régression de données - ouvrir, enregistrer et créer. Dans les sections suivantes, vous serez guidé à travers les étapes nécessaires pour créer et configurer une simulation en régime permanent, un créateur de composés et/ou un cas de régression de données.

