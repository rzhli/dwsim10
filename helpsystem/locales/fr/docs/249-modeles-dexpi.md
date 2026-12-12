# Modèles DEXPI

DEXPI est le format d’échange ouvert de l’industrie de procédé pour les P&ID et les diagrammes de flux de procédé : un fichier qui porte les équipements, la tuyauterie, l’instrumentation et les données de procédé sous forme d’objets, avec le plan à côté, de sorte qu’un outil d’ingénierie lise ce qu’un autre a écrit. Un fichier DEXPI contient l’un de deux modèles. Un modèle de procédé décrit le procédé comme le fait un simulateur : étapes de procédé, courants avec leurs conditions et leurs compositions, flux d’énergie et régulation. Un modèle d’installation est le contenu d’un P&ID : équipements avec piquages, tuyauterie avec ses vannes et ses raccords, instruments et boucles de régulation.

DWSIM travaille avec les deux, dans les deux sens, à partir du menu CAO (*CAD Tools*) :

- **Exporter le modèle de procédé DEXPI** (*Export DEXPI Process Model*) : écrit le schéma de procédé sous forme de modèle de procédé.

- **Exporter le modèle P&ID DEXPI :** écrit le P&ID du schéma de procédé sous forme de modèle d’installation.

- **Importer un schéma de procédé depuis un plan (PFD, P&ID) :** construit un schéma de procédé à partir d’un fichier DEXPI ou de plusieurs, et met à jour un schéma de procédé existant avec une nouvelle révision de son modèle.

Les deux exports font partie de DWSIM et n’ont pas besoin de SolidCraft, de CADCraft ni de l’assistant AI. L’import lit les fichiers avec dwsim-dexpi, un petit programme installé une seule fois, décrit ci-après.

#### Le programme dwsim-dexpi

Les fichiers DEXPI sont lus par dwsim-dexpi, un programme gratuit distribué séparément. Il est construit sur la bibliothèque pyDEXPI et est publié, comme cette bibliothèque, sous la licence GNU Affero General Public License ; DWSIM se contente de l’exécuter et de lire le fichier qu’il écrit. Il lit les fichiers DEXPI 2.0 et 2.0.1 et les fichiers XML Proteus de DEXPI 1.3, et n’a pas besoin que Python ni autre chose soit installé. Pour l’installer :

1.  Téléchargez le paquet correspondant à votre système (Windows, Linux ou macOS) depuis https://github.com/DanWBR/dwsim-dexpi/releases/latest.

2.  Décompressez-le dans le dossier `extenders/dexpi` sous le dossier où DWSIM est installé. Le programme peut aussi rester dans n’importe quel dossier désigné par la variable d’environnement `DWSIM_DEXPI_HOME`, ou dans un dossier du `PATH`.

3.  Relisez le fichier DEXPI.

Lorsque le programme est absent, l’import l’indique, avec la page de téléchargement et le dossier où le décompresser, et propose d’ouvrir la page. Chaque lecture prend quelques secondes, dont la plupart servent au démarrage du programme.

#### Exporter le schéma de procédé comme modèle de procédé DEXPI

CAO \> Exporter le modèle de procédé DEXPI (*CAD Tools \> Export DEXPI Process Model*) demande un nom de fichier et écrit le schéma de procédé comme un modèle de procédé DEXPI 2.0.1 (un fichier .xml). Le journal du schéma de procédé indique combien d’étapes de procédé, de courants, de flux d’énergie et de boucles de régulation ont été écrits, et ce qui a été écarté. Résolvez d’abord le schéma de procédé : les valeurs écrites sont celles qu’il contient à ce moment-là. Le fichier contient :

- **Étapes de procédé :** chaque opération unitaire comme l’étape de procédé DEXPI de son type (une pompe comme pompage, un compresseur comme compression, un réchauffeur, un refroidisseur et un échangeur de chaleur comme leurs étapes de transfert de chaleur, une colonne comme distillation ou absorption, un réacteur comme réaction de composés chimiques, un ballon séparateur comme séparation par flash, une vanne comme régulation du débit, les mélangeurs et les diviseurs, les réservoirs, les filtres et les conduites), nommée par son repère.

- **Ports :** un pour chaque courant de matière connecté, avec son rôle lorsque le modèle en a un : les sorties vapeur et liquide d’un ballon, les produits de tête et de fond d’une colonne, les alimentations.

- **Alimentations et produits :** les courants qui entrent dans le schéma de procédé et en sortent commencent à une source et finissent à un puits.

- **Courants** (*Streams*) : la température, la pression et le débit massique, chacun marqué comme spécifié (une alimentation) ou calculé, et la composition sous forme de fractions molaires et de débit massique de chaque composé. Ils sont donnés pour le courant dans son ensemble et pour chaque phase présente (vapeur, liquide, second liquide et solide), avec le débit, la masse volumique, la viscosité, le débit volumique et l’enthalpie massique de la phase.

- **Composés** (*Compounds*) : listés une seule fois, chacun avec son numéro CAS et, pour les composés des bases de données de DWSIM qui en ont, le nom IUPAC et l’identifiant ChEBI, les deux identifiants par lesquels la norme désigne un composé pur. Un composé ajouté par l’utilisateur, sans numéro CAS, est écrit sous son seul nom.

- **Données d’équipement :** ce que le schéma de procédé résolu contient pour chaque élément : l’élévation de pression et la hauteur manométrique d’une pompe, la puissance et le rendement d’un compresseur ou d’un détendeur, la charge thermique d’un réchauffeur ou d’un refroidisseur, la charge thermique et la surface d’un échangeur de chaleur, la perte de charge d’une vanne, d’une conduite ou d’un orifice, le volume d’un CSTR ou d’un PFR.

- **Colonnes rigoureuses :** les plateaux entre le condenseur et le rebouilleur, chaque alimentation et chaque soutirage latéral sur le plateau où il se trouve, le taux de reflux et les charges thermiques du condenseur et du rebouilleur. Une alimentation sur l’étage du condenseur ou du rebouilleur est écrite comme un reflux ou comme un rebouillage.

- **Courants d’énergie :** chacun comme un flux d’énergie avec sa valeur, thermique pour les charges thermiques et mécanique pour la puissance à l’arbre des pompes, des compresseurs et des détendeurs.

- **Régulation :** chaque régulateur PID comme un système d’instrumentation : une activité qui mesure la pression, la température, le débit ou le niveau d’un courant ou d’un élément, une activité qui le régule, avec la consigne, et la vanne sur laquelle elle agit. Un indicateur est écrit comme une activité de mesure.

- **Diagramme** (*Diagram*) : un bloc avec le repère pour chaque élément là où le schéma de procédé le place, et les courants dessinés entre leurs ports, si bien que la disposition accompagne le modèle.

Les ajustements, les spécifications, les régulateurs Python et MPC et les autres blocs sans courants de matière sont écartés, et le journal les liste.

#### Exporter le P&ID comme modèle d’installation DEXPI

CAO \> Exporter le modèle P&ID DEXPI (*CAD Tools \> Export DEXPI P&ID Model*) écrit le P&ID du schéma de procédé comme un modèle d’installation DEXPI 2.0.1, la forme sous laquelle les outils de P&ID échangent leurs plans. Il dit ce que dit le plan P&ID du menu CAO, avec les mêmes repères, numéros de ligne, repères de piquages et numéros de boucle. Le fichier contient :

- **Équipement** (*Equipment*) : chaque opération unitaire comme la classe d’équipement de son type, avec son repère et un piquage pour chaque courant connecté.

- **Pièces dans les lignes :** les vannes, les mélangeurs et les diviseurs sous forme de tés, les soupapes de sûreté et les diaphragmes à orifice.

- **Lignes** (*Lines*) : chaque courant de matière comme une ligne avec son numéro, son code de fluide et sa taille nominale, du piquage ou de la pièce qu’il quitte à celui ou celle qu’il rejoint. Les alimentations et les produits se terminent par des connecteurs hors page.

- **Instruments :** chaque régulateur et chaque indicateur comme un instrument avec ses lettres et son numéro de boucle, le point qu’il mesure (un piquage d’équipement ou une ligne) et, pour un régulateur qui déplace une vanne, l’actionneur et la vanne.

- **Données de conception :** la hauteur manométrique, la puissance et le débit d’une pompe, la puissance d’un compresseur ou d’une turbine, la charge thermique et la surface d’un réchauffeur ou d’un échangeur et le volume d’un réservoir ou d’un ballon, tirés du schéma de procédé résolu.

- **Diagramme** (*Diagram*) : chaque élément là où le schéma de procédé le place, dessiné comme un simple contour avec son repère, les lignes avec leurs numéros et les bulles d’instruments avec leurs lignes de signal.

Un courant nommé d’après un numéro de ligne, comme l’import d’un P&ID le nomme (DN80-MNb-47121-75HB13), conserve ce numéro, avec sa taille, son code de fluide et sa classe de tuyauterie, dans ce modèle, dans le plan P&ID et dans la liste des lignes. Un schéma de procédé construit à partir d’un P&ID ressort donc avec les numéros de ligne qu’il avait à l’entrée. Les courants d’énergie, les ajustements et les autres blocs logiques sont écartés, et les notes du journal du schéma de procédé l’indiquent. Les symboles du diagramme sont de simples contours, plus simples que ceux du plan P&ID.

#### Importer un modèle DEXPI

Un fichier DEXPI s’ouvre avec CAO \> Importer un schéma de procédé depuis un plan (PFD, P&ID) (*CAD Tools \> Import Flowsheet from Drawing (PFD, P&ID)*), l’assistant de la section précédente : choisissez le fichier .xml sur la page Plan et cliquez sur Lire le plan. Le fichier est lu tel quel, si bien que l’assistant AI n’est pas nécessaire et que le même fichier donne toujours la même lecture. La page affiche ensuite le diagramme du modèle, lorsque le fichier en a un, avec un point sur chaque élément, et les quatre autres pages fonctionnent comme pour un plan : les équipements et les lignes peuvent être corrigés, les composés et le paquet de propriétés sont choisis sur la page Procédé, et la dernière page vérifie, construit, résout et compare.

##### À partir d’un modèle de procédé

- **Équipement :** chaque étape de procédé comme l’objet DWSIM de son type, avec le repère de l’étape. Les sources et les puits deviennent les extrémités ouvertes des alimentations et des produits. Les vannes d’arrêt et les clapets antiretour et les simples étapes de transport sont traversés, et les étapes de mélange et de division deviennent des mélangeurs et des diviseurs.

- **Courants :** la température, la pression et le débit massique, et la composition, donnée comme le débit massique de chaque composé, comme des fractions massiques ou comme des fractions molaires. Les fractions molaires sont converties en débits massiques avec les masses molaires des composés une fois ceux-ci choisis sur la page Procédé. Lorsque le modèle donne les phases d’un courant, la part de la vapeur l’accompagne et permet de distinguer les sorties vapeur des sorties liquide.

- **Sorties :** le rôle de chaque port (produit de tête ou de fond, vapeur, liquide) place le courant sur la sortie correspondante d’un ballon ou d’une colonne.

- **Colonnes :** une colonne dont le modèle donne les plateaux devient une colonne rigoureuse avec ce nombre d’étages entre le condenseur et le rebouilleur et avec le taux de reflux du modèle. Une alimentation ou un soutirage latéral dont le port appartient à un plateau va sur ce plateau ; celui que le modèle laisse sur la colonne elle-même va sur l’étage du milieu, pour être déplacé dans l’éditeur de la colonne.

- **Données d’équipement :** la charge thermique, la température, la pression, le rendement, le rapport de pression, la surface, le coefficient global et le volume qu’une étape donne pour elle-même. Elles sont utilisées là où les courants laissent l’élément ouvert : un réchauffeur ou un refroidisseur sans température de sortie prend sa charge thermique, un échangeur de chaleur sans températures de sortie prend sa charge thermique ou sa surface et son coefficient global, un compresseur sans pression de sortie prend son rapport de pression. La page Vérifier et construire liste chaque valeur tirée du modèle.

- **Boucles de régulation :** chaque système d’instrumentation qui mesure une variable et la régule devient un régulateur PID qui lit le courant ou l’élément mesuré et déplace la vanne sur laquelle agit l’activité de régulation.

- **Composés :** par leurs noms. Un composé dont la base de données n’a pas le nom est recherché d’après les autres noms que le modèle donne pour lui : son identifiant, son nom IUPAC, son identifiant ChEBI, ou un numéro CAS dans sa description. Ainsi, un modèle qui nomme l’eau seulement oxidane ou CHEBI:15377 trouve quand même Water. La page Vérifier et construire indique quels composés ont été trouvés de cette façon.

##### À partir d’un modèle d’installation (un P&ID)

- **Équipement :** les équipements repérés, par leur classe : pompes, compresseurs, échangeurs de chaleur, ballons, réservoirs, colonnes, filtres et autres.

- **Vannes :** les vannes qu’un actionneur déplace deviennent des vannes de régulation, avec le repère de leur boucle, et les soupapes de sécurité deviennent des soupapes de sûreté, chacune avec sa pression de tarage. Les vannes d’isolement, les clapets antiretour, les réducteurs et les brides sont traversés.

- **Tuyauterie :** les lignes entre les éléments, chacune avec son numéro de ligne (taille, code de fluide, numéro et classe de tuyauterie). Les branches en cul-de-sac, telles que les purges et les raccordements d’instruments, sont écartées, et un té avec plus de deux lignes devient un mélangeur ou un diviseur. Les connecteurs hors page sont les extrémités ouvertes des alimentations et des produits.

- **Piquages** (*Nozzles*) : la hauteur de chaque piquage sur son équipement, qui distingue le haut du bas d’un ballon, d’un réservoir ou d’une colonne.

- **Données de conception :** la charge thermique et la surface de conception d’un échangeur de chaleur, la hauteur manométrique de conception d’une pompe et la capacité d’un réservoir, utilisées comme spécification de l’élément. Une pompe prend l’élévation de pression de sa hauteur manométrique sur l’eau (1000 kg/m3), à corriger pour le fluide. La pression et la température de conception de chaque élément sont conservées pour la vérification décrite plus loin.

- **Boucles de régulation :** chaque boucle qui régule la pression, la température, le débit ou le niveau devient un régulateur PID qui lit la ligne, le piquage ou l’élément que son transmetteur mesure et déplace sa vanne.

Un P&ID ne porte ni températures, ni pressions, ni débits, ni compositions, si bien que le schéma de procédé qu’il donne est constitué des équipements et de leurs connexions : saisissez les alimentations et les spécifications avant de résoudre, ou lisez-le avec un modèle de procédé, comme décrit ensuite. L’assistant le traite comme un plan P&ID et écarte les soupapes de sûreté et les raccordements de torche, de purge et d’évent.

##### Plusieurs fichiers comme une seule installation

Plusieurs fichiers DEXPI peuvent être lus comme une seule installation : sélectionnez-les ensemble dans la boîte de dialogue de fichier, et ils apparaissent dans la zone séparés par des points-virgules. Deux combinaisons sont comprises :

- **Les feuilles d’un P&ID :** sont réunies là où une ligne quitte une feuille à un connecteur hors page et entre sur une autre. Les connecteurs sont appariés par la référence que l’un fait au numéro de l’autre, par un numéro qu’ils partagent, ou par le numéro de ligne des lignes qu’ils terminent, et seulement lorsqu’une seule paire convient. L’image montre les feuilles côte à côte.

- **Un P&ID et un modèle de procédé de la même installation :** le modèle de procédé donne les conditions, les débits et les compositions de ses courants et les données de ses équipements aux lignes et aux éléments du P&ID portant les mêmes repères, si bien que le schéma de procédé a le détail du P&ID (vannes de régulation, boucles de régulation, numéros de ligne) et les données du modèle de procédé. Un courant va à la ligne qui relie les deux mêmes éléments, à travers les pièces que seul le P&ID contient. Les jonctions, qui n’ont pas de repères sur un P&ID, sont appariées par les éléments qu’elles relient. Les notes de la dernière page indiquent combien d’éléments et de courants ont été appariés.

##### Ce que la dernière page ajoute pour un modèle

- **Boucles de régulation :** les régulateurs PID sont construits inactifs. Une fois le schéma de procédé résolu, une boucle de pression, de température ou de débit prend la valeur résolue de ce qu’elle mesure comme consigne, et chaque régulateur prend l’ouverture de sa vanne comme sortie de départ. Réglez l’accord, et la consigne d’une boucle de niveau, avant une exécution dynamique.

- **Limites de conception :** lorsqu’un P&ID donne la pression et la température de conception de ses équipements, le schéma de procédé résolu est vérifié par rapport à elles : les résultats listent chaque courant d’un élément qui dépasse sa pression ou sa température de conception, ou qui est en dessous de ses plus basses. Un échangeur est vérifié par rapport aux limites les plus larges de ses deux côtés.

- **Soupapes de sûreté** (*Relief valves*) : une soupape de sûreté vient avec sa pression de tarage, indiquée dans la note qui la laisse de côté. Cochée sur la page Équipement, elle est construite comme un objet Soupape de sûreté avec cette pression de tarage, complètement ouverte à 10 % au-dessus.

- **Segments de conduite :** lorsque les lignes donnent leur taille dans le numéro de ligne, Segments de conduite pour les lignes dimensionnées crée un Segment de conduite (*Pipe Segment*) pour chacune, nommé d’après la ligne, un tronçon droit de 10 m avec les diamètres de sa taille, auquel il faut donner son vrai tracé à la main ou avec Importer un segment de conduite depuis un isométrique de tuyauterie.

#### Mettre à jour un schéma de procédé à partir d’une nouvelle révision

Un schéma de procédé construit à partir d’un plan ou d’un modèle DEXPI peut être mis à jour lorsqu’une nouvelle révision arrive. Ouvrez le schéma de procédé, importez la nouvelle révision avec CAO \> Importer un schéma de procédé depuis un plan (PFD, P&ID) (*CAD Tools \> Import Flowsheet from Drawing (PFD, P&ID)*) et, sur la page Vérifier et construire, cochez Mettre à jour les éléments de mêmes repères, n’ajouter rien. L’option s’affiche lorsque le schéma de procédé a déjà des éléments portant les repères de la lecture, et le bouton indique alors Mettre à jour le schéma de procédé.

La mise à jour trouve chaque élément par son repère, et chaque courant par son repère ou par les deux éléments qu’il relie. Les alimentations prennent la température, la pression, le débit et la composition de la nouvelle révision, les éléments prennent ses spécifications (températures et pressions de sortie, rapports de division et données des équipements), et avec Résoudre et comparer au tableau cochée, le schéma de procédé est résolu et comparé aux données des courants. Les résultats listent combien d’éléments et de lignes ont été trouvés, les éléments et les lignes de la révision que le schéma de procédé n’a pas, et les éléments du schéma de procédé qui sont absents de la révision. Ceux-là sont laissés tels quels : une mise à jour n’ajoute, ne retire ni ne reconnecte rien, si bien qu’un changement dans les équipements ou dans la tuyauterie se fait à la main ou avec un nouvel import.

#### Vérifications avec les exemples

Les exports et l’import ont été vérifiés l’un par rapport à l’autre avec les exemples fournis avec DWSIM et avec le P&ID de référence de la spécification DEXPI :

- **Problème de Cavett, modèle de procédé :** exporté puis réimporté, il redonne les mêmes ballons, vannes, compresseurs et mélangeurs avec les mêmes courants, les trois recyclages sont retrouvés comme boucles, et les courants résolus concordent avec les valeurs exportées. Les blocs de recyclage sont écrits comme de simples étapes de transport.

- **Problème de Cavett, P&ID et modèle de procédé ensemble :** les deux fichiers exportés, lus comme une seule installation, redonnent ses 12 éléments et ses 17 courants avec leurs données, et le schéma de procédé reconstruit se résout aux valeurs exportées.

- **Mise à jour** (*Update*) : avec l’alimentation augmentée de 10 % dans le modèle exporté, la mise à jour a trouvé les 12 éléments et les 17 courants, n’a rien ajouté, et après la résolution chaque débit de courant était supérieur de 10 %.

- **Colonnes :** les deux colonnes de l’exemple de distillation extractive reviennent comme des colonnes rigoureuses avec leurs 18 et 38 plateaux, leurs taux de reflux et leurs alimentations sur les étages qu’elles avaient. Le schéma de procédé reconstruit a encore besoin des estimations de son recyclage pour se résoudre, ce qu’un modèle ne porte pas.

- **Régulation :** les deux régulateurs de l’exemple de régulation de la pression et du niveau d’un séparateur reviennent sur leurs vannes, la boucle de pression avec la pression résolue comme consigne.

- **P&ID de référence :** importé puis exporté de nouveau, il a conservé les numéros de ligne de toutes les lignes construites, et ses deux boucles de régulation sont devenues des régulateurs sur leurs vannes.

#### Fichiers DEXPI et assistant AI

L’assistant AI (*AI Assistant*) peut travailler sur un fichier DEXPI à côté de la simulation par l’intermédiaire du serveur fourni avec pyDEXPI (le Model Context Protocol) : il charge le fichier, recherche les éléments par repère, suit la tuyauterie et liste les équipements, les lignes et les instruments, si bien qu’une question comme quelles lignes arrivent à un réservoir, ou comment les pressions de conception d’un P&ID se comparent aux pressions du schéma de procédé, peut être posée dans la discussion. pyDEXPI s’installe séparément (`pip install pydexpi[mcp]`, avec Python 3.12 ou plus récent) et est ajouté au fichier `mcp_servers.json` de l’assistant comme un serveur dont la commande est `pydexpi-mcp`.

#### À partir de scripts

Les mêmes outils s’exécutent à partir de scripts, avec le schéma de procédé de l’API d’automatisation ou le schéma de procédé `Inner` de la FluentAPI :

- **CadExport.ExportDexpi(flowsheet, file) :** écrit le modèle de procédé.

- **CadExport.ExportDexpiPid(flowsheet, file) :** écrit le modèle P&ID.

- **ImportFromDrawing(flowsheet, file, ...) :** parmi les imports de CAO, accepte un fichier .xml DEXPI là où il accepte un plan ou une lecture enregistrée ; plusieurs fichiers se donnent dans un seul texte, séparés par des points-virgules, et `pipeSegments: true` crée les segments de conduite.

- **UpdateFromDrawing(flowsheet, file, ...) :** met à jour le schéma de procédé à partir d’une nouvelle révision.

Le programme dwsim-dexpi s’exécute aussi seul : `dwsim-dexpi model.xml -o model.reading.json` écrit la lecture dans un fichier JSON, que l’assistant ouvre avec Ouvrir une lecture enregistrée, et plusieurs fichiers peuvent être donnés à la fois. Lorsqu’un modèle donne ses valeurs pour plusieurs cas (un cas de conception, un cas d’été et un cas d’hiver), la valeur sans cas est lue, sinon la première ; `--case NAME` lit les valeurs de ce cas, et les notes de la lecture listent les cas que le modèle contient.

#### Limites

- **Paquet de propriétés et réactions :** un modèle DEXPI n’a ni l’un ni l’autre. L’import demande les composés et le paquet de propriétés sur la page Procédé, et les réacteurs sont construits sans réactions.

- **Noms des composés :** un modèle qui nomme ses composés avec des lettres ou des codes internes, et qui ne donne pas de numéro CAS ni d’autre identifiant, demande que les composés soient choisis à la main.

- **Modèles incomplets :** beaucoup de modèles de procédé DEXPI ne portent des conditions que pour certains des courants. Les vérifications listent les alimentations qui n’ont pas de température, de pression ou de débit.

- **Recyclages et estimations :** un modèle ne porte pas les estimations dont part un recyclage ou une colonne, si bien qu’un schéma de procédé avec des recyclages entre des colonnes peut demander qu’on les saisisse avant qu’il se résolve.

- **Pompes :** la hauteur manométrique d’une pompe devient une élévation de pression avec la masse volumique de l’eau.

- **Boucles de régulation :** une boucle est lue avec une mesure et une vanne et arrive inactive ; une boucle de niveau garde la consigne par défaut, puisqu’un régime permanent ne retient pas de liquide dans un ballon. Les régulateurs autres que PID sont écartés de l’export.

- **Soupapes de sûreté :** une soupape de sûreté est construite seule ; elle n’est pas connectée à un réseau de torche.

- **Échangeurs de chaleur :** les deux côtés sont écrits comme de simples entrées et sorties, et retrouvés à l’import d’après leurs températures.

- **Cas :** l’assistant d’import lit un seul cas ; un autre cas est lu avec le programme dwsim-dexpi et ouvert comme une lecture enregistrée.

- **Export P&ID :** les symboles sont de simples contours, et la marque d’isolation d’un numéro de ligne est écrite comme le type d’isolation de la ligne.

