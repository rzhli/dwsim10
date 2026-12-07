# Importer des documents avec l’assistant AI

Trois outils du menu CAO (*CAD Tools*) vont dans l’autre sens : ils lisent les documents d’une installation pour les faire entrer dans la simulation. Importer un schéma de procédé depuis un plan (PFD, P&ID) construit un schéma de procédé à partir d’un diagramme de flux de procédé ou d’un P&ID, Importer un segment de conduite depuis un isométrique de tuyauterie crée le profil hydraulique d’un Segment de conduite (*Pipe Segment*) à partir d’un isométrique, et Paramétrer un équipement depuis une fiche technique paramètre une pompe, un compresseur, un détendeur, un échangeur à calandre et tubes, un ballon ou une vanne de régulation à partir de sa fiche technique. Chacun s’exécute comme un assistant présenté comme l’Assistant de simulation (*Simulation Wizard*), avec les étapes listées à gauche, le même dans les interfaces classique et multiplateforme, et peut être parcouru en avant et en arrière pendant que la lecture est corrigée.

L’assistant AI (*The AI Assistant*) lit le document : une image, un PDF, ou un plan DXF ou DWG, que CADCraft trace d’abord et dont DWSIM lit les textes dans le fichier pour vérifier les repères que le modèle indique. La page est envoyée au modèle en entier et en tuiles à pleine résolution ; pour une fiche technique en PDF, le texte de la page l’accompagne, si bien que les nombres sont lus tels qu’ils sont écrits. Le modèle ne fait que lire. DWSIM vérifie la lecture, l’affiche pour correction et construit à partir d’elle, et la lecture peut être enregistrée dans un fichier et rouverte plus tard, sans lire le document une seconde fois.

La lecture demande un modèle qui lit les images (un modèle de vision, tel que Claude, GPT-4o ou Gemini), choisi dans les paramètres de l’assistant AI. La première page de chaque assistant le dit, affiche le modèle avec lequel l’assistant AI lit, et comporte un bouton qui ouvre ces paramètres : la fenêtre des paramètres dans l’interface classique, la page des paramètres dans le navigateur web dans l’interface multiplateforme. L’assistant AI conserve d’une exécution à l’autre le modèle et les clés d’API choisis là (sous Windows, les clés sont chiffrées pour l’utilisateur), si bien que le choix tient même lorsque le panneau de discussion n’est pas ouvert. Lorsqu’il est réglé sur un modèle qui s’exécute sur l’ordinateur (Ollama, LM Studio ou llama.cpp), un tel modèle lit rarement bien un document : le premier clic sur le bouton de lecture s’arrête avec une note, et le bouton devient Lire avec le modèle local, pour lire quand même avec lui.

Pendant que l’assistant AI lit, une barre mobile à côté des boutons, l’étape en cours et le temps écoulé jusque-là montrent qu’il travaille ; une lecture prend une à trois minutes, et Annuler l’arrête à tout moment. Lorsqu’elle est terminée, l’état indique quel modèle a lu le document et combien de temps cela a pris. Si la lecture échoue, l’état en donne la raison et le journal du schéma de procédé en donne les détails.

#### Schéma de procédé à partir d’un PFD ou d’un P&ID

L’assistant comporte cinq pages :

- **Plan** (*Drawing*) : le fichier et son type (détection, PFD ou P&ID), la lecture, et le plan tel que le modèle l’a vu.

- **Équipement** (*Equipment*) : les éléments lus, avec leurs repères, la catégorie dessinée et l’objet DWSIM que chacun devient, qui peut être changé ; un point marque chaque élément sur le plan. Décochez un élément pour l’écarter.

- **Lignes** (*Lines*) : chaque ligne avec son origine et sa destination (un élément ou la limite de batterie) et les valeurs du tableau des courants, dessinées comme des flèches sur le plan.

- **Procédé** (*Process*) : le type de procédé que le modèle déduit du texte du plan (services des équipements, noms des courants, utilités, notes), qui choisit le paquet de propriétés dans une table de procédés et de paquets (le traitement du gaz naturel prend Peng-Robinson, par exemple), les composés et les unités du plan. Chaque choix peut être changé ici ou dans l’Assistant de simulation, que la page ouvre.

- **Vérifier et construire** (*Check and build*) : les vérifications de la lecture et la construction. Les vérifications nomment les lignes qui ne mènent nulle part, les éléments qui ont plus de lignes que leur objet n’a de piquages, les éléments où rien n’entre ni ne sort, un tableau des courants qui n’est pas équilibré autour d’un élément et, pour un plan de CAO, les repères qui n’y sont pas écrits.

La construction place chaque élément là où le plan l’a, crée un courant pour chaque ligne sur le piquage que le plan montre (le haut ou le bas d’un ballon ou d’une colonne, le côté d’un échangeur, la sortie vapeur ou liquide d’après la fraction vapeur ou la température du tableau), ajoute les courants d’énergie dont les éléments ont besoin et un recyclage sur chaque boucle. Avec Paramétrer les éléments à partir du tableau des courants cochée, les alimentations prennent leur température, leur pression, leur débit et leur composition dans le tableau, et les éléments leurs températures et pressions de sortie, leurs rapports de division et les clés d’une colonne simplifiée. Une colonne qui a une alimentation et deux produits devient une colonne simplifiée ; avec plus d’alimentations, des soutirages latéraux ou plus de produits, une colonne de distillation, ou une colonne d’absorption lorsque des lignes arrivent à son sommet ou à son fond depuis l’extérieur (reflux, rebouillage, solvant ou gaz), avec chaque alimentation sur l’étage que désigne son piquage et autant d’étages que de plateaux écrits sur le plan. Le schéma de procédé est ensuite résolu et comparé au tableau des courants, et le nom de la simulation, les commentaires et les métadonnées du schéma de procédé (le type de procédé, sa description et les composés clés, les réactifs et les produits) sont remplis d’après le plan.

Un P&ID est dessiné comme il est construit, et l’assistant le remet en ordre avant les vérifications : les soupapes de sûreté et les raccordements de torche, de purge et d’évent sont écartés (ils ne transportent aucun débit en fonctionnement normal), le gaz combustible, le gaz pilote, l’air de combustion et l’air d’instrument d’un four sont écartés afin qu’il garde son serpentin de procédé, un élément qui ne fait que brûler ce qu’il reçoit (une turbine à gaz) termine ses lignes, et les jonctions où des lignes se rencontrent deviennent des mélangeurs et des diviseurs. Chacune de ces opérations est listée parmi les vérifications, et tout ce qui a été écarté peut être coché pour être construit.

Un modèle DEXPI peut être choisi à la place d’un plan : un fichier .xml, ou plusieurs sélectionnés ensemble, est lu par le programme dwsim-dexpi, sans l’assistant AI, et passe par les mêmes pages. La section Modèles DEXPI décrit ce qu’un modèle apporte.

La dernière page comporte, en plus de la construction, les options qui s’appliquent à la lecture en cours. Mettre à jour les éléments de mêmes repères, n’ajouter rien s’affiche lorsque le schéma de procédé a déjà des éléments portant les repères de la lecture : elle met à jour ces éléments et leurs courants et laisse le reste tel quel, pour une nouvelle révision d’un plan déjà importé. Segments de conduite pour les lignes dimensionnées s’affiche lorsque les lignes donnent leur taille dans le numéro de ligne (DN80-..., 6″-P-1234) : elle crée un Segment de conduite pour chacune, un tronçon droit de 10 m avec les diamètres de sa taille. Une soupape de sûreté cochée sur la page Équipement est construite comme un objet Soupape de sûreté ; une vanne simple peut toujours y être choisie.




![La page des lignes de l’import du schéma de procédé, avec la lecture du problème de Cavett dessinée sur le plan.](images/screens_cad/import_lines.png)

*La page des lignes de l’import du schéma de procédé, avec la lecture du problème de Cavett dessinée sur le plan.*



#### Ajustement au tableau des courants (édition Patreon)

Un plan donne rarement les rendements de ses machines ou le taux de reflux de ses colonnes. Dans l’édition Patreon, la dernière page de l’import du schéma de procédé liste ce qu’elle peut ajuster au tableau des courants une fois le schéma de procédé construit et résolu : le rendement adiabatique de chaque compresseur et détendeur dont la température de sortie figure dans le tableau, le rendement de chaque pompe (proposé décoché, puisqu’une pompe réchauffe à peine ce qu’elle déplace) et le taux de reflux de chaque colonne rigoureuse qui fonctionne à reflux imposé. Ajuster au tableau lance la réconciliation des données sur les températures, les pressions et les débits du tableau, et sur les compositions de ce qui sort d’une colonne ajustée, avec le schéma de procédé résolu par le solveur simultané à chaque point. Les valeurs ajustées restent sur les éléments, le schéma de procédé est résolu une fois de plus, et la page rend compte de chaque valeur, de celle qu’elle a remplacée et de son écart-type.




![L’ajustement du tutoriel du cycle de réfrigération : le rendement du compresseur revient à 80 %, la valeur du schéma de procédé d’origine, et les quatre courants concordent avec le tableau.](images/screens_cad/import_fit.png)

*L’ajustement du tutoriel du cycle de réfrigération : le rendement du compresseur revient à 80 %, la valeur du schéma de procédé d’origine, et les quatre courants concordent avec le tableau.*



#### Segment de conduite à partir d’un isométrique de tuyauterie

Le modèle suit la ligne de son début à sa fin et rend compte de chaque jambe droite avec sa direction (nord, sud, est, ouest, haut ou bas), sa longueur et sa dénivellation, des raccords et des vannes le long d’elle, ainsi que du numéro de ligne, de la taille, du diamètre extérieur et de la paroi, de la série, du matériau, des élévations de début et de fin et de la nomenclature. La page Tracé affiche les jambes pour correction à côté d’un croquis isométrique qui redessine le tracé à mesure qu’elles changent. La page Segment de conduite vérifie le tracé par rapport à la nomenclature (la longueur de conduite et le nombre de coudes) et par rapport aux élévations de début et de fin, liste les sections que le profil reçoit, et les place dans le Segment de conduite (*Pipe Segment*) choisi ou dans un nouveau nommé d’après la ligne :

- **Sections droites :** une pour chaque jambe, avec sa longueur, sa dénivellation et son azimut (le cap de sa direction sur la feuille), en autant d’incréments que de mètres (au moins cinq).

- **Raccords :** coudes, courbes, tés, réducteurs et vannes à opercule, à soupape, à boisseau sphérique, papillon, clapets antiretour et vannes d’angle, le même raccord en série comptant comme une section de cette quantité. Les brides, les soudures, les supports et les instruments sont écartés.

- **Diamètres :** d’après le diamètre extérieur et la paroi lorsque l’isométrique les écrit, sinon d’après la taille nominale et la série dans la table des conduites du Segment de conduite.

- **Matériau** (*Material*) : acier au carbone, acier inoxydable, PVC, cuivre ou fonte d’après le matériau ou la classe de tuyauterie, qui fixe la rugosité.

Lorsqu’une ligne s’étend sur plusieurs feuilles, l’utilisateur les choisit toutes sur la première page, ou un PDF avec une page par feuille, et l’assistant lit chaque feuille et les réunit en une seule ligne. Les feuilles vont dans l’ordre des numéros de feuille que leurs cartouches écrivent, ou dans l’ordre donné lorsque les feuilles ne les écrivent pas, et les vérifications avertissent lorsque les feuilles portent des numéros de ligne ou des tailles différents, lorsqu’une feuille ne commence pas là où la précédente se termine, et lorsqu’une feuille de la ligne manque. Le Profil hydraulique (*Hydraulic Profile*) de l’éditeur du Segment de conduite ouvre le même assistant avec Importer depuis un isométrique, dans les deux interfaces, et le profil qu’il écrit apparaît dans l’éditeur dès que l’assistant se ferme. Lorsque la feuille écrit les coordonnées du début de la ligne, le profil commence là, si bien que Dessiner en 2.5D dans l’éditeur de profil et le modèle 3D dessinent la ligne là où la feuille la place.




![Le tracé d’une ligne du tutoriel des boucles de recyclage, lu à partir de son isométrique.](images/screens_cad/import_isometric.png)

*Le tracé d’une ligne du tutoriel des boucles de recyclage, lu à partir de son isométrique.*



#### Équipement à partir d’une fiche technique

Le modèle rend compte de chaque valeur de la fiche avec son libellé, son unité et la clé normalisée qu’elle représente, du cas de fonctionnement auquel elle appartient lorsque la fiche a plusieurs colonnes, du côté d’un échangeur et du courant d’une valeur donnée courant par courant. La page Valeurs les affiche pour correction. La page Équipement choisit l’élément dans lequel la fiche va (celui qui porte le repère de la fiche est choisi en premier) et le cas de fonctionnement, et liste les modifications, chacune avec la valeur qu’elle remplace, à cocher une à une :

- **Pompe** (*Pump*) : le rendement et l’élévation de pression (ou la hauteur manométrique avec la masse volumique) ; avec des courbes de performance sur la fiche, les courbes de hauteur, de rendement, de puissance et de NPSH avec la vitesse et le diamètre de la roue, et la pompe sur ses courbes.

- **Compresseur et détendeur :** les rendements adiabatique et polytropique, la pression de sortie (ou le rapport de pression) et la vitesse.

- **Échangeur à calandre et tubes :** le dimensionnement de la calandre et des tubes avec le type TEMA, le diamètre de la calandre, les tubes, leurs passes, leur pas et leur disposition, les chicanes, l’encrassement et le côté où circule le fluide chaud ; sans la géométrie, ou comme alternative décochée, la surface et le coefficient global.

- **Récipient** (*Vessel*) : le diamètre intérieur, la longueur entre tangentes, les fonds et l’orientation, avec le volume et la hauteur de liquide qui en sont tirés en mode dynamique.

- **Vanne de régulation :** le Kv ou le Cv nominal, la caractéristique et l’ouverture : telle que la fiche l’écrit, sinon celle pour laquelle la vanne elle-même, résolue avec son entrée, amène sa sortie à la pression de la fiche. Un liquide qui flashe à travers la vanne la fait caler sur son coefficient de débit, si bien qu’une telle vanne conserve sa spécification de pression et que les changements de coefficient sont proposés décochés.

Les vérifications comparent la fiche avec elle-même (l’élévation de pression avec la hauteur manométrique et la masse volumique, la puissance à l’arbre avec la puissance hydraulique et le rendement, la surface avec les tubes, la charge thermique avec U, la surface et la LMTD, le Kv nominal avec celui qui est nécessaire) et avec le point de fonctionnement de la simulation. Une fois les modifications faites, le schéma de procédé est résolu et la sortie est comparée à la fiche. Avec le choix du nouvel équipement, un nouvel élément est créé avec ses courants d’entrée et de sortie nommés comme sur la fiche et les entrées réglées à la température, à la pression et au débit du cas de fonctionnement ; leur composition est réglée à la main, sauf si le fluide porte le nom de l’un des composés.




![La fiche technique d’un compresseur de l’exemple de traitement du gaz naturel appliquée à son compresseur : la sortie concorde avec la fiche.](images/screens_cad/import_datasheet.png)

*La fiche technique d’un compresseur de l’exemple de traitement du gaz naturel appliquée à son compresseur : la sortie concorde avec la fiche.*



#### Limites

- Un plan sans données de courants construit la topologie, et les compositions et les spécifications sont réglées à la main.

- Les réacteurs sont construits sans réactions ; ajoutez les réactions et les spécifications de chaque réacteur après la construction.

- Un échangeur placé en dimensionnement à calandre et tubes peut ne pas se résoudre lorsque sa solution précédente avait la sortie chaude à la température de l’entrée froide, ou lorsque son côté chaud condense.

