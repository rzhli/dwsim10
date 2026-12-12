# Plans avec CADCraft

#### Normes de dessin et cartouche

Chaque plan a une feuille avec un cadre, des zones de référence, un tableau des révisions et un cartouche selon l’une de trois normes :

- **ISO :** des feuilles de série A avec le cadre de l’ISO 5457 et le cartouche de l’ISO 7200.

- **ASME :** des feuilles ANSI en pouces d’après l’ASME Y14.1, avec des approbations et un bloc de révision.

- **Petrobras :** des feuilles de série A avec la légende de la N-381 et le code de document de la N-1710.

Les plans sont lettrés en osifont, la police libre ISO 3098 pour la CAO. Là où elle n’est pas installée, CADCraft les lettre avec sa propre police et DWSIM enregistre le fichier de la police dans le dossier de sortie, pour l’installer. Le cartouche prend les champs de la boîte de dialogue :

|  |  |
|:---|:---|
| **Champ** | **Dans le cartouche** |
| **Société** | Le propriétaire légal (le client). |
| **Numéro de projet** | Placé devant chaque numéro de document : P-1234-PFD-001. |
| **Révision et sa description** | Le champ de révision et la première ligne du tableau des révisions. |
| **Statut** | Préliminaire, pour revue, pour approbation, approuvé, pour construction, tel que construit, ou n’importe quel texte. |
| **Établi, vérifié et approuvé par** | Les personnes ; un champ Établi par vide laisse l’auteur de la simulation. |
| **Service et zone** | Là où la norme a ces champs. |
| **Logo** | Un dessin DXF ou DWG, ou une image PNG, JPEG ou BMP, mis à l’échelle dans le champ à côté du propriétaire (ISO, ASME) ou dans le champ de la marque (Petrobras). Une image figure aussi dans le cartouche du plan d’ensemble du modèle 3D. |

Chaque plan est enregistré comme un fichier DXF ; le DWG, le PDF et le PNG à côté peuvent chacun être omis. Les outils de dessin partagent ces choix, conservés dans les paramètres.




![Un cartouche ISO rempli à partir de la boîte de dialogue, avec un logo.](images/screens_cad/title_block.png)

*Un cartouche ISO rempli à partir de la boîte de dialogue, avec un logo.*



#### Cartouches des documents<span id="sec:document_forms" label="sec:document_forms"></span>

Le bouton Cartouche du document... (*Document form...*) de la boîte de dialogue ouvre les champs que les cartouches des documents ont en commun. Le même bouton se trouve dans les fenêtres des études HAZOP et LOPA, de la Gestion des modifications et de l’Analyse préliminaire des risques, afin que les dessins et les rapports des outils de Sécurité des procédés reprennent les mêmes données. DWSIM garde les champs avec les paramètres des outils de CAO.

- **Projet** (*Project*) : la société propriétaire du document, le numéro de projet, le client, le programme, la zone, le service, la demande de modification, la confidentialité, un champ libre et le logo. La liste de confidentialité contient les quatre niveaux de la N-381 (PÚBLICA, INTERNA, RESERVADA et CONFIDENCIAL), et vous pouvez en saisir un autre.

- **Révision et intervenants** (*Revision and people*) : la lettre ou le numéro de la révision actuelle, son statut et sa description, et qui l’a établie, vérifiée et approuvée.

- **Prestataire :** la société, le contrat, le responsable technique, l’immatriculation et le numéro du document chez le prestataire, qui remplissent le champ 18 de la N-381.

- **Révisions antérieures** (*Earlier revisions*) : les révisions antérieures à la révision actuelle, de la plus ancienne à la plus récente. La première feuille de la N-381 les liste dans son index des révisions, et les dessins les listent dans le tableau des révisions.

- **Pied de page de la N-381** (*Footer of N-381*) : le texte au bas de la première feuille et de la légende (point 4.3.3 de la norme). Si vous le laissez vide, les cartouches reprennent le texte de la norme.

Cartouche des rapports (*Form of the reports*) choisit le cartouche des fichiers Word, PDF et Excel que les outils de Sécurité des procédés écrivent :

- **Aucune** (*None*) : la mise en page de DWSIM, que les rapports avaient auparavant.

- **Petrobras N-381 :** les fichiers Word et PDF commencent par la première feuille de l’Annexe A (Figure A.1), avec l’index des révisions. Les pages suivantes portent l’en-tête de la Figure A.2 lorsqu’elles sont en portrait et la légende de la Figure A.3 lorsqu’elles sont en paysage. Les libellés du formulaire sont en portugais, comme la norme les écrit, et le texte est en Arial.

- **ISO 7200 :** la première page commence par l’en-tête de document de l’ISO 7200, et les pages suivantes portent une bande avec le propriétaire, le titre, le numéro, la révision et la page. Les libellés sont en anglais.

Lorsqu’un cartouche est choisi, les classeurs Excel portent le propriétaire, le titre, le numéro et la révision dans l’en-tête de page, et le numéro de page dans le pied de page. L’affiche de la carte des risques de la NR-5 porte la légende de la N-381 ou l’en-tête de l’ISO 7200 dans son coin inférieur droit. Les révisions d’une étude deviennent les révisions de son rapport : la première est l’émission originale (0), et les suivantes sont A, B, C dans la N-381 ou 1, 2, 3 dans l’ISO 7200. Le logo va dans le champ 1 de la N-381 et dans le champ à côté du propriétaire dans l’ISO 7200. DWSIM ne dessine pas la marque de Petrobras, donc la société y met son propre logo, et DWSIM laisse le champ 31 (le code QR) vide.

#### Schéma de procédé

Chaque opération unitaire est dessinée comme son symbole d’équipement là où se trouve son icône sur le schéma de procédé, et chaque courant le long d’un tracé de segments horizontaux et verticaux qui garde un dégagement par rapport aux éléments et aux autres lignes (le dégagement des lignes de la boîte de dialogue, en mm sur la feuille). Les courants sont numérotés, et un tableau des courants donne les conditions, les débits et les débits des composés de chaque courant dans les unités du schéma de procédé.




![Le schéma de procédé de l’exemple du biodiesel.](images/screens_cad/pfd.png)

*Le schéma de procédé de l’exemple du biodiesel.*



#### Schéma de tuyauterie et d’instrumentation

Le P&ID ajoute ce que le PFD laisse de côté : les numéros de ligne de la forme taille, service, numéro et isolation (2″-P-14-H), les piquages des éléments, les boucles de régulation avec leurs transmetteurs, leurs régulateurs et leurs vannes de régulation, les indicateurs locaux, les soupapes de sûreté et les raccordements aux utilités. Une feuille de légende montre les symboles que le schéma utilise ; elle est enregistrée comme son propre PDF et PNG, `name - PID legend`.




![Le P&amp;ID de l’exemple du biodiesel.](images/screens_cad/pid.png)

*Le P&amp;ID de l’exemple du biodiesel.*



#### Plans d’équipements

Chaque ballon, colonne, réservoir, échangeur, pompe et compresseur reçoit un plan d’ensemble établi à partir de la géométrie du modèle 3D : une vue de face et une vue de dessus à une échelle normalisée, les dimensions principales, les piquages repérés N1, N2 et ainsi de suite avec une liste des piquages, les données de l’élément issues de la simulation et ses conditions de calcul préliminaires. Celles-ci prennent la pression de calcul à 10 % au-dessus de la pression de service (au moins 1 bar), la température de calcul à 25 °C au-dessus de celle-ci, le matériau d’après la température et la classe de bride d’après les pressions nominales de l’ASME B16.5.




![Le plan d’ensemble d’un séparateur gaz-liquide.](images/screens_cad/ga_separator.png)

*Le plan d’ensemble d’un séparateur gaz-liquide.*



#### Isométriques de tuyauterie

Chaque ligne du modèle 3D reçoit un isométrique : son tracé de piquage à piquage, ou jusqu’à la limite de batterie, en projection isométrique et sans échelle, avec les coudes, les brides et les soudures (en atelier et sur site), les spools jusqu’à 12 m, la longueur réelle de chaque jambe, les élévations, les coordonnées des extrémités, le sens de l’écoulement et une flèche du nord. À côté du dessin viennent les données de la ligne (conditions de service et de calcul préliminaires, matériau, classe de bride, vitesse, perte de charge) et la nomenclature.




![L’isométrique de la ligne de produit du biodiesel.](images/screens_cad/isometric.png)

*L’isométrique de la ligne de produit du biodiesel.*



#### Fiches techniques

Il existe une fiche technique pour chaque équipement (ses conditions de service courant par courant, les données de procédé, les conditions de calcul et les matériaux préliminaires, les dimensions principales et les piquages), pour chaque boucle de régulation (transmetteur, régulateur et vanne de régulation, avec le coefficient de débit de la vanne) et pour chaque indicateur local, en unités d’ingénierie métriques.




![La fiche technique d’une pompe.](images/screens_cad/datasheet_pump.png)

*La fiche technique d’une pompe.*



#### Plan d’implantation

Le plan de masse montre chaque élément en plan à l’endroit où le modèle 3D le place, avec son repère et ses coordonnées, le pipe rack avec ses travées, la limite de batterie, une grille de coordonnées, les dimensions hors tout, une flèche du nord et le tableau d’emplacement des équipements, à une échelle normalisée. Il dessine aussi le site que vous avez construit dans DWSIM 3D: les bâtiments avec leurs noms et un repère (B-1, B-2, etc.) que le tableau d’emplacement énumère, les routes avec leurs axes, les zones revêtues, les clôtures et les murs, les arbres, et les courbes de niveau du terrain lorsque vous l’avez modelé. Tant que la fenêtre 3D dessine encore son propre site autour de l’unité, le plan de masse dessine aussi une route d’accès autour de l’unité; une fois que vous reprenez le site sous forme d’objets, le plan de masse ne dessine que vos routes.




![Le plan d’implantation de l’exemple du biodiesel.](images/screens_cad/plot_plan.png)

*Le plan d’implantation de l’exemple du biodiesel.*



#### Choisir ce qu’il faut dessiner

Les plans d’équipements, les isométriques et les fiches techniques listent leurs éléments, leurs lignes ou leurs feuilles dans la boîte de dialogue. Ceux qui sont sélectionnés sur le schéma de procédé sont cochés, ou tous le sont lorsque rien n’est sélectionné, si bien que sélectionner deux éléments et ouvrir Exporter les plans d’équipements (*Export Equipment Drawings*) dessine ces deux-là. Un export partiel ne remplace que les feuilles des éléments choisis.




![Deux éléments de la liste cochés, ceux qui sont sélectionnés sur le schéma de procédé.](images/screens_cad/dialog_items.png)

*Deux éléments de la liste cochés, ceux qui sont sélectionnés sur le schéma de procédé.*



#### Les isométriques, le plan d’implantation et le modèle 3D

Les isométriques et le plan d’implantation placent les éléments là où le modèle 3D les a, d’après les positions conservées avec la simulation. Lorsque la conception a été enregistrée dans SolidCraft après la dernière lecture par DWSIM, des éléments ont pu y être déplacés depuis : la boîte de dialogue l’indique en orange et propose de lire d’abord les positions, ce qui demande SolidCraft et prend quelques secondes. Exporter le modèle 3D les lit aussi.

Si vous déplacez ou redimensionnez des éléments dans DWSIM 3D, ou si vous modifiez le site, après l’exportation du modèle 3D, la conception dans SolidCraft a encore les anciens emplacements. Les dessins utilisent toujours les emplacements que DWSIM possède, ils sont donc à jour, et la boîte de dialogue indique que le modèle SolidCraft montrera les modifications après la prochaine exportation. Update 3D Plant Model Data avertit aussi de cela, parce qu’une mise à jour des données ne déplace rien.

#### Exporter tous les plans et le jeu de plans

Exporter tous les plans (*Export All Drawings*) produit les six types de plans en une seule exécution, dans un seul dossier. Un type qui ne peut pas être produit (un schéma de procédé sans lignes n’a pas d’isométriques) est signalé et les autres continuent. Avec *Jeu de plans* cochée, les PDF sont réunis en un seul fichier, `name - drawing set.pdf`, qui s’ouvre sur une liste des plans (chaque plan, l’élément ou la ligne qu’il montre, la page où il commence et son fichier) et qui a un signet pour chaque type de plan et chaque feuille. Le jeu de plans a besoin des fichiers PDF.




![Exporter tous les plans par-dessus un export précédent, avec le modèle 3D enregistré dans SolidCraft depuis la dernière lecture par DWSIM.](images/screens_cad/dialog_all.png)

*Exporter tous les plans par-dessus un export précédent, avec le modèle 3D enregistré dans SolidCraft depuis la dernière lecture par DWSIM.*






![La première page de la liste des plans de l’exemple du biodiesel.](images/screens_cad/drawing_list.png)

*La première page de la liste des plans de l’exemple du biodiesel.*



