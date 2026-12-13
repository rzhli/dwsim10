# Systèmes de l’usine et systèmes auxiliaires

#### Présentation {#présentation-1}

Une usine de procédé ne se limite pas à son procédé principal. Autour de lui se trouvent le système de décharge et de torche, les drainages, le traitement des effluents et les utilités: eau de refroidissement, vapeur, gaz combustible, azote, air instrument et eau d’incendie. Chacun de ces systèmes a ses propres schémas de circulation, listes de lignes et fiches techniques, et les ingénieurs qui le conçoivent y travaillent généralement séparément du procédé.

DWSIM conserve ces systèmes dans le même schéma de procédé que le procédé principal. Chaque objet et chaque courant enregistre le système de l’usine auquel il appartient, et il peut aussi enregistrer une zone ou une unité de l’usine. Si un objet n’a pas de système, il appartient au procédé principal, de sorte qu’un schéma de procédé enregistré avec une version antérieure s’ouvre avec tous ses objets dans le procédé principal. Lorsque les systèmes sont en place, le schéma de procédé, l’usine 3D, les dessins de CAO et les rapports peuvent montrer un seul système à la fois, et DWSIM peut créer les documents de chaque système dans un dossier qui lui est propre.

Les systèmes de l’usine, les vues et les documents d’un système font partie de la version open source de DWSIM, dans les deux interfaces. L’assistant Systèmes auxiliaires (*Auxiliary Systems*), qui ajoute des systèmes entiers à l’usine, fait partie de DWSIM Patreon, et chaque système qu’il ajoute exige le niveau des blocs qu’il utilise (Section [L’assistant Systèmes auxiliaires](#sec:aux-wizard)).

#### Les systèmes de l’usine

Un schéma de procédé comporte toujours le procédé principal. Les autres systèmes appartiennent aux types suivants, chacun avec un nom par défaut, un code pour les numéros de plan et une couleur:

- décharge et torche (REL);

- drainage fermé (CDR), eaux huileuses et eaux pluviales (ODR, SDR);

- traitement des effluents (ETP);

- eau de refroidissement (CWS), vapeur et condensats (STM), gaz combustible (FGS), azote (NIT), air instrument (IAS) et eau d’incendie (FWS).

Vous pouvez renommer un système et changer son code et sa couleur. Si vous supprimez un système, ses objets retournent au procédé principal, et le procédé principal lui-même ne peut pas être supprimé.

##### Affectation des objets

Ouvrez **Affichage \> Systèmes de l’usine \> Gestionnaire des systèmes de l’usine...** (*View \> Plant Systems \> Plant Systems Manager...*) dans la fenêtre du schéma de procédé. La fenêtre liste en haut les systèmes de l’usine, avec leur nom, leur code, leur type et leur couleur, et en dessous les objets, filtrés par le système sélectionné dans la liste. La liste des objets indique le système et la zone de chaque objet, et vous pouvez modifier les deux à cet endroit. Les boutons **Ajouter un système** (*Add System*) et **Supprimer le système** (*Remove System*) gèrent la liste des systèmes.

Vous pouvez aussi sélectionner des objets sur le schéma de procédé et utiliser l’entrée **Système de l’usine** (*Plant System*) du menu contextuel (clic droit) pour les placer dans un système. Dans l’interface multiplateforme, la section Informations générales (*General Info*) de chaque éditeur contient les lignes **Système de l’usine** et **Zone ou unité** (*Area or unit*).

##### Propositions

DWSIM reconnaît certains objets et leur propose un système. Lorsque vous cliquez sur **Proposer des systèmes** (*Propose Systems*), la fenêtre liste chaque proposition avec sa raison et une case à cocher, et **Appliquer les propositions cochées** (*Apply the Checked Proposals*) applique celles que vous conservez. DWSIM propose les systèmes suivants:

- les réseaux de torche (RELIEF-NET et FLARE) et les torches vont au système décharge et torche, et le réseau d’eau d’incendie (FW-NET) va au système eau d’incendie;

- le courant de sortie d’une soupape de sûreté va au système décharge et torche, tandis que la soupape elle-même reste avec l’équipement qu’elle protège, comme sur un P&ID;

- les blocs d’eaux usées vont au système traitement des effluents, mais seulement si le schéma de procédé comporte aussi d’autres opérations unitaires, parce que dans une station d’épuration ils sont le procédé principal;

- un courant de vapeur d’eau pure va au système vapeur, et un courant d’azote pur va au système azote;

- un courant entre deux objets du même système auxiliaire va avec eux, de même qu’un courant qui a un objet auxiliaire à une extrémité et rien à l’autre.

##### Vues

Le menu **Affichage \> Systèmes de l’usine** (*View \> Plant Systems*) offre trois vues du schéma de procédé:

- **Colorer par système** (*Colour by system*) dessine un halo de la couleur de son système autour de chaque objet d’un système auxiliaire, avec une légende en bas à droite;

- **Afficher un système** (*Show one system*) dessine entièrement le système choisi et estompe le reste de l’usine;

- **Masquer les systèmes** (*Hide the systems*) revient au schéma de procédé simple.

La fenêtre 3D suit la vue: les éléments de chaque système prennent sa couleur, ou ils s’estompent lorsqu’un autre système est affiché. Lorsque vous modifiez un système ou la vue, la scène 3D est reconstruite.

#### Les documents d’un système

Les boîtes de dialogue CAO (*CAD Tools*) (voir la section Dessins avec CADCraft) comportent une ligne **Système de l’usine** (*Plant system*) lorsque l’usine a des systèmes auxiliaires. La ligne fonctionne ainsi:

- pour le PFD et le P&ID, DWSIM dessine uniquement le système choisi. Une ligne qui traverse la limite du système se termine sur un renvoi de page qui nomme l’équipement de l’autre côté, par exemple “FROM PRO E-101”, et le numéro du plan porte le code du système, par exemple PFD-CWS-001;

- pour les plans d’équipement, les isométriques et les fiches techniques, DWSIM coche uniquement les éléments du système choisi;

- pour le plan d’implantation, DWSIM dessine toute l’usine et donne aux équipements du système choisi des contours plus épais dans sa couleur, avec une note qui nomme le système.

Les fenêtres de rapport des deux interfaces ont un champ **Système de l’usine**, avec **Usine entière** (*Whole plant*) par défaut. Si vous choisissez un système, les sections qui listent tous les objets ne listent que les objets de ce système, l’image du schéma de procédé montre le système avec le reste estompé, et le sous-titre nomme le système. Les sections où vous avez choisi vous-même les objets conservent votre choix.

La fenêtre Systèmes de l’usine (*Plant Systems*) a deux autres boutons pour le système sélectionné:

- **Créer les documents** (*Make the Documents*) crée le PFD, le P&ID, le plan d’implantation, les fiches techniques et les plans d’équipement du système, avec sa liste d’équipements et sa liste de lignes en fichiers CSV et un fichier de simulation du système, dans un dossier qui lui est propre (par exemple “CWS - Eau de refroidissement”) à côté des autres plans, puis ouvre le dossier. Les plans nécessitent CADCraft;

- **Enregistrer comme simulation...** (*Save as Simulation...*) écrit le système dans un fichier de simulation qui lui est propre. Le fichier contient les objets du système et les courants qui traversent sa limite, avec leurs conditions, de sorte qu’il s’ouvre avec ses propres alimentations et produits.

#### L’assistant Systèmes auxiliaires {#sec:aux-wizard}

L’assistant Systèmes auxiliaires (*Auxiliary Systems*) ajoute des systèmes entiers à l’usine. Ouvrez-le depuis **Affichage \> Systèmes de l’usine \> Ajouter des systèmes auxiliaires...** (*View \> Plant Systems \> Add Auxiliary Systems...*) dans la fenêtre du schéma de procédé, ou depuis le bouton **Ajouter des systèmes auxiliaires...** de la fenêtre Systèmes de l’usine (*Plant Systems*). Résolvez le schéma de procédé avant d’ouvrir l’assistant, parce que les systèmes sont dimensionnés à partir des résultats du procédé.

L’assistant comporte les étapes suivantes:

1.  **Procédé principal** (*Main Process*) propose d’appliquer d’abord les propositions de DWSIM, afin que les objets qu’il reconnaît quittent le procédé principal;

2.  **Systèmes** (*Systems*) liste les systèmes que l’assistant peut ajouter, avec une courte description pour chacun. Si un système ne peut pas être ajouté à ce schéma de procédé, il apparaît comme indisponible avec la raison, et si un système exige un niveau supérieur de DWSIM Patreon, il affiche ce niveau et reste verrouillé;

3.  une étape pour chaque système choisi, avec sa base de dimensionnement et un aperçu de ce qu’il va ajouter;

4.  **Revoir** (*Review*) résume les systèmes avant que DWSIM ne les construise.

Lorsque vous cliquez sur Terminer (*Finish*), DWSIM ajoute les objets de chaque système sous le dessin, dans une zone qui leur est propre, les connecte entre eux et aux courants de l’usine, et les place dans leur système. Les objets qui étaient sur le schéma de procédé restent où ils sont. Si un repère est déjà utilisé, le nouvel objet reçoit un suffixe, par exemple E-1-2. L’ensemble de l’assistant correspond à une seule étape d’annulation.

##### Décharge et torche

L’étape demande la contre-pression aux sorties des soupapes de sûreté qui rejettent vers la torche (1.5 bar par défaut) et si l’usine draine le liquide du collecteur de torche. L’aperçu donne le nombre de soupapes de sûreté, la plus grande charge vers la torche, le type de torche et la taille du collecteur. DWSIM active le système de décharge de l’usine 3D (voir la section DWSIM 3D: le schéma de procédé comme usine 3D) avec cette base. Au niveau 3 de DWSIM Patreon, l’assistant peut aussi placer le réseau de torche RELIEF-NET sur le schéma de procédé, avec ses courants, dans le système de décharge.

##### Drainage fermé

Les purges des fluides inflammables ou toxiques s’écoulent vers un ballon de drainage fermé, et sa pompe le vide en une heure dans le bac à slops. L’étape demande la pression au-dessus de laquelle une purge dangereuse reçoit deux vannes en série (10 bar relatifs par défaut). Sur le schéma de procédé, l’alimentation du ballon est le liquide de la plus grande rétention dangereuse, au débit de la pompe. Les objets sont le ballon V-CDR, la pompe P-CDR, le mélangeur MIX-SLOP et le bac à slops TK-SLOP.

##### Eaux huileuses et eaux pluviales

Les entonnoirs des purges d’eau et de fluides inertes et la pluie de l’aire de procédé revêtue s’écoulent vers un séparateur eau-huile (API 421). L’étape demande la pluie de projet de la courbe IDF locale (120 mm/h par défaut), le coefficient de ruissellement (0.9) et la teneur en huile des eaux huileuses (1 %). Le débit de pluie est Q = C i A sur la surface revêtue. Le séparateur OWS envoie son huile au bac à slops, lorsque le drainage fermé est ajouté dans la même exécution, et son eau OWS-WATER vers le traitement des effluents. Ce système exige que l’eau figure parmi les composés.

##### Traitement des effluents

L’étape **Sources d’effluents** (*Effluent Sources*) liste les produits aqueux de l’usine, c’est-à-dire les courants de produit qui contiennent au moins 90 % d’eau, et vous pouvez en choisir jusqu’à six. L’eau du séparateur eau-huile figure dans la liste lorsque le drainage des eaux huileuses est ajouté dans la même exécution.

L’étape **Qualité de l’effluent** (*Effluent Quality*) donne la DCO que DWSIM estime à partir de la demande théorique en oxygène des matières organiques dissoutes des sources, et l’huile qu’il estime à partir des hydrocarbures lourds. Corrigez la DCO et saisissez les matières en suspension totales, l’azote total Kjeldahl, l’ammoniac, l’alcalinité et le pH à partir des données de l’usine.

L’étape **Filière de traitement** (*Treatment Train*) propose les étapes à partir de cette qualité, et vous pouvez les modifier:

- flottation à l’air dissous lorsqu’il y a de l’huile;

- neutralisation du pH lorsque le pH est en dehors de l’intervalle de 6 à 9;

- boues activées, ou un réacteur UASB avant les boues activées lorsque la DCO dépasse 2 000 mg/L;

- un filtre tertiaire optionnel avec désinfection UV.

La filière commence par la caractérisation de l’influent des blocs d’eaux usées (voir la section sur la caractérisation de l’influent des blocs d’eaux usées) et se termine par le courant ETP-EFFLUENT. L’assistant ajoute à la simulation les composés des blocs d’eaux usées (et les gaz du biogaz lorsque le réacteur UASB est choisi), et la filière reçoit un paquet de propriétés NRTL qui lui est propre, de sorte que le paquet de propriétés du procédé ne change pas. Les boues activées utilisent le clarificateur idéal intégré au bloc. Le traitement des effluents exige le niveau 2 de DWSIM Patreon.

##### Eau de refroidissement

Chaque refroidisseur et chaque condenseur du procédé dont la sortie est au moins 5 K au-dessus de la température d’alimentation reçoit un consommateur d’eau de refroidissement. L’étape demande les températures d’alimentation et de retour (30 et 40 °C par défaut), et l’aperçu donne le débit d’eau de refroidissement, l’évaporation de la tour de refroidissement et son appoint avec la purge de déconcentration à 5 cycles de concentration. Si la sortie d’un refroidisseur est trop froide pour l’eau de refroidissement, l’aperçu l’indique et le refroidisseur est laissé de côté.

Chaque consommateur est un réchauffeur qui lit sa puissance dans le courant d’énergie de son refroidisseur, de sorte que l’eau de refroidissement suit le procédé lorsque ses puissances changent. Les retours se rejoignent et passent par la tour de refroidissement, qui refroidit l’eau jusqu’à la température d’alimentation, et la pompe P-CW et un recyclage ferment la boucle.

##### Vapeur

Chaque réchauffeur et rebouilleur jusqu’à 240 °C prend de la vapeur au niveau le plus bas qui atteint sa sortie: basse pression (5 bar) jusqu’à 130 °C, moyenne pression (12 bar) jusqu’à 170 °C et haute pression (42 bar) jusqu’à 240 °C. Une pompe d’eau alimentaire et la chaudière B-STM produisent la vapeur au niveau le plus élevé nécessaire, et des vannes de détente alimentent les niveaux inférieurs. Chaque consommateur reçoit un condenseur de vapeur, et le condensat est collecté. L’étape demande la température de l’eau alimentaire (105 °C par défaut). Les débits de vapeur proviennent des puissances du schéma de procédé résolu, de sorte qu’ils ne suivent pas le procédé s’il change ensuite.

##### Gaz combustible

Les réchauffeurs au-dessus de 240 °C sont des fours. Le gaz naturel passe par le ballon séparateur V-FG et la vanne de régulation de pression PCV-FG vers les brûleurs des fours et de la chaudière à vapeur, lorsque la vapeur est ajoutée dans la même exécution. Le combustible de chaque brûleur est sa puissance divisée par le rendement (85 % par défaut) et par le pouvoir calorifique du gaz naturel. L’assistant ajoute du méthane à la simulation lorsqu’il est absent.

##### Azote

Un compresseur d’air, un refroidisseur final et un générateur PSA produisent de l’azote à environ 99.5 %, qui va vers les consommateurs par un réservoir tampon. Chaque bac reçoit l’azote qui remplace le liquide qu’il pompe, chaque ballon et chaque colonne reçoit une purge (2 Nm<sup>3</sup>/h par défaut), et vous pouvez ajouter d’autres consommateurs. L’assistant ajoute de l’azote et de l’oxygène à la simulation lorsqu’ils sont absents.

##### Air instrument

Un compresseur, un refroidisseur final et un réservoir tampon alimentent les vannes de régulation de l’usine. DWSIM compte une boucle de régulation pour chaque vanne, ballon, bac, réchauffeur, refroidisseur, échangeur de chaleur, pompe et compresseur du procédé, et trois pour chaque colonne, et chaque vanne de régulation consomme 1.5 Nm<sup>3</sup>/h par défaut. Vous pouvez ajouter d’autres consommateurs, par exemple les analyseurs et l’air de service.

##### Eau d’incendie

L’assistant Réseau d’eau incendie (*Fire Water System*) construit le réseau FW-NET sur l’usine avec ses valeurs par défaut: des poteaux d’incendie sur une boucle et la norme la plus récente du lieu. L’étape demande le type de système et le lieu, et la fenêtre de protection incendie modifie ensuite le réseau. L’eau d’incendie exige le niveau 3 de DWSIM Patreon.

#### Depuis les scripts

La FluentAPI donne accès aux systèmes par `flowsheet.Systems`: elle ajoute, modifie et supprime des systèmes, affecte des objets et des zones, liste les membres d’un système, et propose et applique les systèmes que DWSIM reconnaît. `flowsheet.Systems.SaveSystem(id, path)` enregistre un système comme simulation, et `CadExport.ExportSystemPFD` et `CadExport.ExportSystemDocuments` créent ses dessins et ses documents.

#### Remarques et limitations

- Les systèmes auxiliaires sont dimensionnés à partir des résultats du procédé au moment où l’assistant s’exécute. Seule l’eau de refroidissement lit les puissances du procédé; les autres systèmes conservent les débits de ce moment, donc exécutez à nouveau l’assistant sur une copie de l’usine après un changement important.

- Le réacteur à biofilm à lit mobile n’est pas proposé dans le traitement des effluents, parce que son régime permanent ne converge pas avec un clarificateur séparé lors du premier dimensionnement.

- L’air instrument et l’azote sont des estimations fondées sur des règles empiriques et sur le nombre d’équipements du schéma de procédé; remplacez-les par les données du projet lorsque vous les avez.

- Les éditeurs d’objets classiques n’ont pas les lignes de système et de zone. Utilisez plutôt le menu contextuel et la fenêtre Systèmes de l’usine (*Plant Systems*).

