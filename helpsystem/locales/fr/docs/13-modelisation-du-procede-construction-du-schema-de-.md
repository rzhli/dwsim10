# Modélisation du procédé (construction du schéma de procédé)

#### Insertion d’objets du schéma de procédé (*Flowsheet Objects*)

Un objet est ajouté au schéma de procédé de l’une des trois façons suivantes:

- Faites glisser son icône depuis la palette **Objets** (*Objects*) sur le diagramme.

- Double-cliquez sur son icône dans la palette, ce qui dépose l’objet au centre de la vue actuelle.

- Faites un clic droit sur une zone vide du diagramme et choisissez-le dans **Ajouter un nouvel objet** (*Add New Object*).

Les courants de matière et d’énergie, les tableaux de propriétés, les graphiques et les blocs de texte se trouvent aussi dans le menu **Insérer** (*Insert*), qui les place au centre de la vue. La palette regroupe les objets par catégorie; la catégorie se choisit en haut du panneau.

Les éléments d’une simulation (objets) qui peuvent être ajoutés au schéma de procédé sont:

- **Courant de matière (*Material Stream*):** sert à représenter la matière qui entre dans les limites de la simulation, en sort et traverse les opérations unitaires. L’utilisateur doit définir leurs conditions et leur composition pour que DWSIM calcule leurs propriétés en conséquence;

- **Courant d’énergie (*Energy Stream*):** sert à représenter l’énergie qui entre dans les limites de la simulation, en sort et traverse les opérations unitaires;

- **Mélangeur (*Mixer*):** sert à mélanger jusqu’à trois courants de matière en un seul, en exécutant tous les bilans de matière et d’énergie;

- **Diviseur (*Splitter*):** opération unitaire de bilan de matière - divise un courant de matière en deux ou trois autres courants;

- **Soupape (*Valve*):** agit comme une perte de charge fixe pour le procédé, les propriétés du courant de matière de sortie étant calculées à partir du principe que la détente est un processus isenthalpique;

- **Conduite (*Pipe*):** simule un écoulement de fluide (monophasique ou diphasique). L’implémentation de la conduite dans DWSIM offre à l’utilisateur diverses options de configuration, notamment le transfert de chaleur vers l’environnement, ou même vers le sol dans le cas de conduites enterrées. Deux corrélations de calcul de la perte de charge sont disponibles: Beggs et Brill et Lockhart et Martinelli. Toutes deux se réduisent à l’équation de Darcy dans le cas d’un écoulement monophasique;

- **Pompe (*Pump*):** sert à fournir de l’énergie à un courant liquide sous forme de pression. Le processus est isenthalpique, et les non-idéalités sont prises en compte selon le rendement de la pompe, défini par l’utilisateur;

- **Ballon séparateur (*Separator Vessel*):** sert à séparer les phases vapeur et liquide d’un courant en deux autres courants distincts;

- **Compresseur (*Compressor*):** sert à fournir de l’énergie à un courant de vapeur sous forme de pression. Le processus idéal est isentropique (entropie constante) et les non-idéalités sont prises en compte selon le rendement du compresseur, défini par l’utilisateur;

- **Détendeur (*Expander*):** le détendeur sert à extraire de l’énergie d’un courant de vapeur à haute pression. Le processus idéal est isentropique (entropie constante) et les non-idéalités sont prises en compte selon le rendement du détendeur, défini par l’utilisateur;

- **Réchauffeur (*Heater*):** simule le chauffage d’un courant;

- **Refroidisseur (*Cooler*):** simule le refroidissement d’un courant;

- **Réacteur de conversion (*Conversion Reactor*):** simule un réacteur où ont lieu des réactions de conversion;

- **Réacteur d’équilibre (*Equilibrium Reactor*):** simule un réacteur où ont lieu des réactions d’équilibre;

- **PFR:** simule un réacteur à écoulement piston (PFR);

- **CSTR:** simule un réacteur parfaitement agité continu (CSTR);

- **Colonne shortcut (*Shortcut Column*):** simule une colonne de distillation simple avec des résultats approchés, obtenus par des calculs simplifiés;

- **Colonne de distillation (*Distillation Column*):** simule une colonne de distillation avec des modèles thermodynamiques rigoureux;

- **Colonne d’absorption (*Absorption Column*):** simule une colonne d’absorption avec des modèles thermodynamiques rigoureux;

- **Échangeur de chaleur (*Heat Exchanger*):** simule un échangeur de chaleur à contre-courant avec des modèles thermodynamiques rigoureux.

- **Séparateur de constituants (*Component Separator*):** modèle pour simuler un procédé générique de séparation de constituants.

- **Séparateur de solides (*Solids Separator*):** modèle pour simuler un procédé générique de séparation de constituants solides.

En outre, les opérations logiques suivantes sont disponibles dans DWSIM:

- **Ajustement (*Adjust*):** sert à rendre une variable égale à une valeur définie par l’utilisateur en modifiant la valeur d’une autre variable (indépendante);

- **Recyclage (*Recycle*):** sert à mélanger de la matière aval avec de la matière amont dans un schéma de procédé.

#### Connexion/déconnexion des objets

Les courants de matière et d’énergie représentent la matière et l’énergie qui circulent entre les opérations unitaires. Il existe deux façons de les attacher:

- Sélectionnez l’objet et utilisez les listes déroulantes de l’onglet **Connexions** (*Connections*) du panneau Editor. Il y a une liste déroulante par port d’entrée et de sortie, qui liste les courants pouvant y être attachés; choisir l’entrée vide déconnecte le port.

- Cliquez sur **Connecter les objets** dans la barre d’outils, puis cliquez tour à tour sur l’objet source et sur l’objet cible. Le mode reste actif jusqu’à ce que le bouton soit cliqué de nouveau ou que la touche Échap soit pressée.

Maintenir Maj enfoncée en double-cliquant sur un objet ouvre directement son onglet Connexions. **Tout déconnecter** (*Disconnect All*), dans le menu Modifier et dans le menu contextuel du schéma de procédé, supprime d’un coup toutes les connexions de l’objet sélectionné.




![L’onglet Connexions du panneau Editor.](images/screens102/Captura de tela 2026-08-21 101928.png)

*L’onglet Connexions du panneau Editor.*



#### Gestion des données du procédé

##### Saisie des données du procédé

Les données de procédé d’un objet - température, pression, débit, composition et tout autre paramètre - sont saisies dans le panneau **Editor**, ancré à gauche de la fenêtre. Un clic sur un objet du diagramme fait apparaître son éditeur; un double-clic aussi, ainsi que **Modifier/afficher** (*Edit/View*) dans le menu contextuel de l’objet. Les courants et les opérations unitaires ouvrent un éditeur organisé comme celui de l’interface classique (*Classic UI*): une opération unitaire présente ses connexions, ses paramètres de calcul et ses résultats comme des sections d’une même page, et un éditeur de courant comporte les onglets Données d’entrée (*Input Data*), Résultats, Annotations, Tables flottantes (*Floating Tables*) et Utilitaires. Les autres objets utilisent un éditeur générique divisé en onglets:

- **Connexions** (*Connections*) - les ports d’entrée et de sortie.

- **Propriétés** (*Properties*) - le mode de calcul et les données d’entrée qu’il exige, ainsi que le paquet de propriétés affecté à l’objet.

- **Propriétés personnalisées** (*Custom Properties*) - les propriétés ajoutées par une extension attachée à l’objet.

- **Dynamique** (*Dynamics*) - les paramètres utilisés uniquement en mode dynamique.

- **Résultats** (*Results*) - les valeurs calculées, disponibles une fois l’objet résolu.

- **Apparence** (*Appearance*) - la taille, la rotation, les couleurs et l’étiquette du dessin sur le diagramme.

Seuls les onglets applicables à l’objet sélectionné sont affichés. **Vue \> Fermer tous les éditeurs ouverts** (*View \> Close All Opened Editors*) vide le panneau.




![Le panneau Editor.](images/screens102/Captura de tela 2026-08-21 101949.png)

*Le panneau Editor.*



#### Exécution d’une simulation

DWSIM est un simulateur de procédés séquentiel modulaire, c’est-à-dire que tous les calculs sont effectués module par module, selon les connexions entre les objets. Le calculateur vérifie si toutes les propriétés d’un objet sont définies et, si c’est le cas, transmet les données à l’objet aval et le calcule, en répétant ce processus en boucle jusqu’à ce qu’il atteigne un objet dont aucune connexion aval n’est reliée à un objet. Ainsi, tout le schéma de procédé peut être calculé autant de fois que nécessaire sans avoir à « dire » à DWSIM quel objet doit être calculé. En fait, cela se fait indirectement si l’utilisateur définit toutes les propriétés et effectue correctement toutes les connexions entre les objets.

Pour résoudre le schéma de procédé, appuyez sur F5, cliquez sur **Résoudre** (*Solve*) dans la barre d’outils ou utilisez **Solveur \> Résoudre** (*Solver \> Solve*). Pendant que le solveur de DWSIM travaille, des messages sont affichés dans le panneau Journal. Ces messages indiquent à l’utilisateur si l’objet a été calculé avec succès ou si une erreur s’est produite pendant son calcul, et un objet en échec est marqué en rouge sur le diagramme.

Trois autres commandes se trouvent à côté:

- **Abandonner** (*Abort*) arrête une exécution en cours.

- **Forcer le calcul** (*Force Solve*) recalcule tous les objets, y compris ceux que le solveur considère comme à jour.

- **Calculateur du schéma actif** (*Flowsheet Calculator Active*) (F6) suspend le recalcul automatique. Désactivez-le pendant une série de modifications, puis réactivez-le et résolvez une seule fois.

Si le calcul se termine sans erreur, vous pouvez passer à l’affichage des résultats.




![Le solveur du schéma de procédé au travail.](images/screens58/cpui_solving.png)

*Le solveur du schéma de procédé au travail.*



#### Affichage des résultats

Les résultats peuvent être lus à quatre endroits:

- Le panneau **Résultats** (*Results*): choisissez un objet dans la liste du haut et lisez ses propriétés calculées, soit sous forme de grille de propriété, valeur et unités, soit sous forme de rapport texte.

- Le panneau **Courants de matière** (*Material Streams*): tous les courants de matière côte à côte, une colonne chacun, avec une ligne par propriété. Les propriétés spécifiées des courants d’alimentation peuvent aussi y être modifiées.

- L’onglet **Résultats** du panneau Editor, pour l’objet actuellement sélectionné.

- **Résultats \> Visionneuse de rapports Markdown** (*Results \> Markdown Report Viewer*), qui construit un rapport sur les objets et les propriétés que vous choisissez.

Le diagramme lui-même peut être écrit sous forme d’image PNG, de dessin SVG ou de fichier PDF avec **Fichier \> Exporter le schéma de procédé** (*File \> Export Flowsheet*).




![Le panneau Résultats.](images/screens58/cpui_results.png)

*Le panneau Résultats.*






![L’onglet Résultats du panneau Editor.](images/screens58/cpui_objresults.png)

*L’onglet Résultats du panneau Editor.*



#### États du schéma de procédé (*Flowsheet States*)

Le groupe **États du schéma de procédé** de la barre d’outils conserve des instantanés nommés du schéma de procédé résolu. **Mémoriser l’état actuel** (*Store Current*) enregistre la solution présente sous un nom, **Restaurer la sélection** (*Restore Selected*) la remet en place, et **Supprimer la sélection** (*Remove Selected*) l’écarte. C’est un moyen rapide de comparer des cas de fonctionnement sans conserver plusieurs fichiers.

#### La feuille de calcul

Le panneau **Feuille de calcul** (*Spreadsheet*) est une feuille de calcul ordinaire dont les cellules peuvent aussi lire le schéma de procédé et y écrire. Six fonctions établissent le lien:

- **GETOBJID** et **GETOBJNAME** - l’identifiant et le nom d’un objet.

- **GETNAME** - le nom de l’objet ayant un identifiant donné.

- **GETPROPVAL** et **GETPROPUNITS** - la valeur d’une propriété d’un objet, et l’unité dans laquelle elle est exprimée.

- **SETPROPVAL** - écrit une valeur dans une propriété d’un objet.

Les valeurs lues et écrites avec ces fonctions sont converties depuis et vers le système d’unités de la simulation, si bien qu’une feuille de calcul continue de fonctionner lorsque les unités changent.

La barre d’outils située au-dessus de la feuille ajoute, renomme et supprime des feuilles, les recalcule, importe et exporte des données avec le schéma de procédé, construit un graphique à partir de la plage sélectionnée, ouvre et enregistre la feuille comme fichier séparé, et règle l’alignement, le nombre de décimales et la fusion des cellules. Le contenu est enregistré dans le fichier de simulation.

#### Scripts

Les scripts appartiennent à la simulation et sont enregistrés avec elle. Ils s’écrivent et s’exécutent dans **Outils \> Gestionnaire de scripts** (*Tools \> Script Manager*), en Python, C# ou Visual Basic, avec coloration syntaxique, une liste d’extraits modifiable et un lien vers la documentation de l’API de script. Les scripts Python s’exécutent soit avec l’interpréteur IronPython livré avec DWSIM, soit avec l’installation CPython configurée dans la fenêtre Préférences.

Un script s’exécute avec **Exécuter** (*Run*), ou avec **Exécuter en asynchrone**, qui garde l’interface réactive pendant qu’un long script travaille. Il peut aussi être attaché à un événement du schéma de procédé - la case à cocher **Exécuter sur un événement** (*Run on event*) et les sélecteurs d’objet et d’événement situés à côté - de sorte qu’il s’exécute de lui-même lorsque cet événement se produit.

#### Analyse du schéma de procédé (*Flowsheet Analysis*)

Le menu **Analyse du schéma** contient les études qui pilotent le solveur de façon répétée:

- **Analyse de sensibilité** (*Sensitivity Analysis*) - fait varier une variable indépendante entre deux limites sur un certain nombre de points, en résolvant le schéma de procédé à chacun et en enregistrant les variables choisies pour l’observation.

- **Optimiseur multivariable** (*Multivariate Optimizer*) - minimise ou maximise une fonction objectif en ajustant un ensemble de variables de décision dans leurs bornes.

- **Synthèse des bilans matière et énergie** (*Mass and Energy Balance Summary*) - ce qui entre dans la frontière du schéma de procédé et ce qui en sort, et le déséquilibre qui en résulte.

- **Graphique de propriétés** (*Property Chart*) - un graphique d’une propriété pour tous les objets d’un type donné.

Les cas de sensibilité et d’optimisation sont stockés dans le fichier de simulation, si bien qu’une étude configurée une fois est toujours là à la prochaine ouverture du fichier.

#### L’inspecteur

L’**inspecteur** enregistre ce qui s’est passé à l’intérieur de chaque calcul: quelle routine a été appelée, avec quels arguments, et les valeurs intermédiaires qu’elle a produites. Il s’active avec le bouton en forme de loupe de la barre d’outils et se lit dans **Outils \> Rapports de l’inspecteur** (*Tools \> Inspector Reports*), qui montre le rapport de l’objet sélectionné à gauche. Comme il conserve une trace complète de chaque appel, il ralentit le solveur et doit être désactivé de nouveau dès que la question pour laquelle il a été ouvert a reçu sa réponse.

#### Utilitaires du schéma de procédé

DWSIM comprend plusieurs utilitaires qui donnent à l’utilisateur davantage d’informations sur le procédé simulé. Ils sont regroupés dans le menu **Utilitaires** (*Utilities*):

- **Enveloppe de phases** (*Phase Envelope*) - l’enveloppe d’équilibre de phases d’un courant de matière, dans l’un des douze couples de propriétés.

- **Enveloppe binaire** (*Binary Envelope*) - diagrammes Txy, Pxy et xy pour un mélange binaire.

- **Enveloppe ternaire (LLE)** (*Ternary Envelope (LLE)*) - l’enveloppe liquide-liquide d’un mélange ternaire à température et pression fixes.

- **Point critique vrai** (*True Critical Point*) - le point critique vrai d’un mélange (Peng-Robinson et Soave-Redlich-Kwong uniquement).

- **Hydrates de gaz naturel** (*Natural Gas Hydrates*) - les conditions de formation d’hydrates d’un courant.

- **Propriétés à froid des produits pétroliers** (*Petroleum Cold Flow Properties*) - les propriétés à froid d’un courant pétrolier.

- **Courbes de distillation** (*Distillation Curves*) - les courbes de distillation d’un courant et les propriétés d’un produit pétrolier. Chaque point de courbe et chaque propriété devient une propriété du courant.

- **Dimensionnement des soupapes de sûreté** (*Pressure Safety Valve Sizing*) - la section d’orifice nécessaire à une soupape de décharge.

- **Dimensionnement des séparateurs gaz-liquide** (*Gas-Liquid Separator Sizing*) - dimensions des séparateurs verticaux et horizontaux.

- **Dépressurisation de récipients** (*Vessel Depressurization*) - l’historique de la pression, de la température, du débit libéré et de la température de paroi d’un récipient mis à la décompression par un orifice ou une vanne, ou en décharge sous un feu de nappe; il se trouve dans le menu Dynamique (voir la Section[Dépressurisation de récipients (décompression)](23-operations-unitaires-unit-operations.md#sec:vessel_depressurization)).

- **Internes de colonne** (*Column Internals*) - la fraction d’engorgement, la perte de charge, le pleurage, l’entraînement et la remontée du déversoir des plateaux, ou la perte de charge, la rétention, la HETP et la hauteur de lit des garnissages d’une colonne rigoureuse résolue, étage par étage, avec un dimensionnement pour une fraction d’engorgement cible (voir la Section[Internes de colonne (plateaux et garnissages)](23-operations-unitaires-unit-operations.md#sec:column_internals)).

**Propriétés des composés purs** (*Pure Compound Properties*), qui n’a besoin d’aucun courant, se trouve dans le menu **Outils** avec les outils de création de constituants et de caractérisation pétrolière.

Les utilitaires calculent leurs propriétés pour un seul courant. Dans la majorité des cas, cet objet doit avoir été calculé pour pouvoir être sélectionné dans la fenêtre de l’utilitaire.

##### Propriétés des composants purs

L’utilitaire Propriétés des composants purs sert à afficher et à modifier les constantes des composants purs, à afficher les propriétés moléculaires et les propriétés générales dépendantes de la température, comme le Cp de gaz parfait, la pression de vapeur, la viscosité du liquide et l’enthalpie de vaporisation.




![Visionneuse des propriétés des corps purs.](images/screens58/cpui_pcpv.png)

*Visionneuse des propriétés des corps purs.*



##### Enveloppe de phases (*Phase Envelope*)

L’utilitaire Enveloppe de phases permet de visualiser les relations existantes entre les propriétés thermodynamiques d’un mélange de composants dans un courant de matière. Les enveloppes de phases suivantes peuvent être générées dans DWSIM: pression-température, pression-enthalpie, pression-entropie, pression-volume, température-pression, température-enthalpie, température-entropie, température-volume, volume-pression, volume-température, volume-enthalpie et volume-entropie.

###### Options de l’enveloppe

Pour le type d’enveloppe pression-température, les courbes et superpositions supplémentaires suivantes peuvent être activées dans l’onglet Options de l’enveloppe:

- **Ligne de qualité** (*Quality Line*) - ajoute une ligne d’iso-qualité (fraction de vapeur constante) à l’intérieur de la région diphasique. La valeur de la fraction molaire de vapeur est configurable entre 0 et 1.

- **Courbe de stabilité** (*Stability Curve*) - trace la limite d’instabilité de l’équilibre liquide-liquide (ELL). Fonctionne avec les paquets de propriétés Peng-Robinson (PR) et Soave-Redlich-Kwong (SRK).

- **Courbe d’identification des phases** (*Phase Identification Curve*) - sépare le comportement monophasique de type liquide de celui de type vapeur avec l’équation d’état de Peng-Robinson. La région située au-dessus de la courbe correspond à une phase de type liquide.

- **Point de fonctionnement** (*Operating Point*) - marque la température et la pression actuelles du courant de matière sur le diagramme.

- **Équilibre solide-liquide** (*Solid-Liquid Equilibrium*) - trace les courbes de solidus et de liquidus qui montrent où les phases solides commencent à se former et où la solidification complète se produit. Nécessite des constituants dotés de données de fusion (température de fusion et enthalpie de fusion).

- **Ligne de Widom** (*Widom Line*) - trace les lieux des maxima de la capacité calorifique (Cp) et de la compressibilité isotherme dans la région supercritique, à partir du point critique. Une courbe moyenne des deux est aussi affichée. Ces lignes divisent la région supercritique en zones de type liquide et de type vapeur.

###### Remplissage des régions de phases

Le diagramme pression-température affiche des régions colorées semi-transparentes avec des étiquettes qui identifient l’état thermodynamique: Solide (S), Solide+Liquide (S+L), Liquide (L), Vapeur+Liquide (V+L), Vapeur (V) et Solide+Vapeur+Liquide (S+V+L). Lorsque la ligne de Widom est activée, la région supercritique est en outre divisée en zones de type liquide (L-like) et de type vapeur (V-like).

###### Initialisation personnalisée (*Custom Initialization*)

Les onglets Initialisation BP et Initialisation DP permettent de définir des paramètres de départ personnalisés (température initiale, pression, pas et nombre maximal de points) pour les algorithmes de tracé des courbes de point de bulle et de point de rosée. Utilisez ces options lorsque l’initialisation automatique par défaut produit des courbes incomplètes ou invalides.




![Utilitaire Enveloppe de phases.](images/screens58/cpui_penv.png)

*Utilitaire Enveloppe de phases.*



##### Enveloppe binaire (*Binary Envelope*)

L’utilitaire Enveloppe binaire est un générateur d’enveloppes de phases spécialisé pour afficher des diagrammes spécifiques à deux constituants (T-x-y, P-x-y, etc.). Pour le type de diagramme T-x-y, différentes lignes d’équilibre peuvent être calculées, selon les choix de paquet de propriétés (*Property Package*) et d’algorithme de flash.




![Utilitaire Enveloppe binaire.](images/screens58/cpui_benv.png)

*Utilitaire Enveloppe binaire.*



#### Utilitaires d’électrolytes

DWSIM est livré avec trois utilitaires de niveau schéma de procédé dédiés aux systèmes d’électrolytes aqueux. Ils sont ajoutés au menu **Utilitaires** (*Utilities*) dès que le paquet d’extension Electrolytes est installé. Les utilitaires sont indépendants du paquet de propriétés actuellement affecté au schéma de procédé: ils fonctionnent avec leurs propres bases de données de paramètres annexes, de sorte que les fichiers JSON canoniques livrés avec DWSIM ne sont jamais modifiés.

- Diagramme de phases des électrolytes: génère des diagrammes de solubilité des sels et de phases pour des systèmes d’électrolytes aqueux binaires et ternaires, avec le modèle eNRTL ou le modèle UNIQUAC étendu (*Extended UNIQUAC*).

- Ajustement des paramètres UNIQUAC étendu: régresse les paramètres de volume/surface UNIQUAC (r, q) et les énergies d’interaction binaire (u<sup>0</sup>, u<sup>T</sup>) sur des données de coefficient d’activité ionique moyen, de coefficient osmotique et de solubilité.

- Ajustement des paramètres eNRTL: régresse les paramètres d’interaction eau–électrolyte ( $\tau_{w,ca}$ , $\tau_{ca,w}$ ) et, éventuellement, le paramètre de non-aléatoire $\alpha$ sur les mêmes types de données.

##### Diagramme de phases des électrolytes (*Phase Diagram*)

L’utilitaire Diagramme de phases des électrolytes trace des courbes de solubilité des sels et des diagrammes d’équilibre de la phase liquide à des températures indiquées par l’utilisateur, pour des systèmes binaires sel/eau et certains systèmes ternaires. Les modèles eNRTL et UNIQUAC étendu (*Extended UNIQUAC*) peuvent tous deux être choisis comme moteur de coefficient d’activité; dans les deux cas, l’utilitaire lit les valeurs des paramètres directement dans les bases de données JSON de l’extension Electrolytes. Les diagrammes sont rendus avec OxyPlot et peuvent être exportés sous forme d’images PNG ou de données tabulaires séparées par des virgules, pour être utilisées dans des outils externes.

Déroulement typique:

1.  Sélectionnez le modèle de coefficient d’activité (eNRTL ou UNIQUAC étendu).

2.  Choisissez le sel (ou la paire de sels) voulu dans la base de données intégrée.

3.  Choisissez le type de diagramme (solubilité en fonction de la température, ternaire isotherme, coefficient d’activité moyen en fonction de la molalité, coefficient osmotique en fonction de la molalité).

4.  Définissez la température (ou la plage de températures) et la plage de molalité.

5.  Cliquez sur **Générer** pour construire le diagramme.

##### Ajustement des paramètres UNIQUAC étendu (*Extended UNIQUAC*)

L’outil d’ajustement UNIQUAC étendu (*Extended UNIQUAC*) régresse les paramètres du modèle UNIQUAC étendu sur des données expérimentales pour un seul système binaire sel/eau à une seule température. Toute combinaison des types de données suivants peut être utilisée simultanément:

- Coefficient d’activité ionique moyen $\gamma_{\pm}$ en fonction de la molalité.

- Coefficient osmotique $\phi$ en fonction de la molalité.

- Produit de solubilité $K_{\mathrm{sp}}$ à saturation (résidu en espace logarithmique).

L’utilisateur saisit la stœchiométrie du sel (noms des espèces, charges, coefficients stœchiométriques), les paramètres UNIQUAC $r$ et $q$ des ions, un jeu de paramètres d’interaction de référence, et la liste des paires d’interaction à régresser (énergie de base $u_{ij}^{0}$ et/ou coefficient de température $u_{ij}^{T}$ , voir l’Éq. $u_{ij}(T)=u_{ij}^{0}+u_{ij}^{T}(T-298.15)$ ). Les points expérimentaux sont saisis dans une grille tabulaire, avec des poids par point et des indicateurs précisant lesquels des paramètres $\gamma_{\pm}$ , $\phi$ et $K_{\mathrm{sp}}$ s’appliquent.

L’optimisation est effectuée par un simplexe de Nelder–Mead borné qui minimise la somme des carrés des résidus relatifs sur tous les types de données activés. La progression est indiquée dans un journal en continu, et les courbes $\gamma_{\pm}$ et $\phi$ expérimentales et calculées sont tracées côte à côte avec les points expérimentaux. La commande **Enregistrer le fichier annexe…** (*Save sidecar…*) écrit les paramètres ajustés dans un fichier JSON choisi par l’utilisateur (fichier annexe), de sorte que la base de données canonique `ExtendedUNIQUAC_Parameters.json` livrée avec DWSIM n’est jamais écrasée. Les fichiers annexes peuvent être chargés à l’exécution par le paquet de propriétés UNIQUAC étendu (*Extended UNIQUAC*) comme remplacements.

##### Ajustement des paramètres eNRTL

L’outil d’ajustement eNRTL est le pendant, pour le modèle NRTL d’électrolytes, de l’outil UNIQUAC étendu (*Extended UNIQUAC*), et il partage la même interface utilisateur, le même solveur, les mêmes conventions de tracé et de persistance des fichiers annexes. Les paramètres ajustables sont les deux énergies d’interaction asymétriques eau–électrolyte $\tau_{w,ca}$ (eau autour de la paire cation–anion) et $\tau_{ca,w}$ (paire d’ions autour de l’eau) et, éventuellement, le paramètre de non-aléatoire $\alpha$ . Les valeurs de référence peuvent être chargées depuis la base de données intégrée `ENRTL_Parameters.json` avec le bouton **Remplir**; les estimations initiales, les bornes inférieure et supérieure et un indicateur précisant si le paramètre est actif dans la régression sont tous modifiables par l’utilisateur.

Comme pour l’outil UNIQUAC étendu, la fonction objectif est la somme des carrés des résidus relatifs sur les données $\gamma_{\pm}$ , $\phi$ et $K_{\mathrm{sp}}$ activées dans la grille de données expérimentales, minimisée par un simplexe de Nelder–Mead borné. Les paramètres ajustés sont écrits dans un fichier annexe JSON que le paquet de propriétés eNRTL peut prendre en compte à l’exécution.

