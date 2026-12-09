# Le modèle 3D de l’installation

#### Ce qu’il construit

Dans les noms de fichiers ci-dessous, *nom* représente le nom du fichier de simulation. Exporter le modèle 3D de l’installation (*Export 3D Plant Model*) transforme chaque opération unitaire en un équipement, dimensionné à partir de ses propres données ou, lorsqu’elle n’en a pas, estimé à partir de ses courants, et le place là où se trouve son icône sur le schéma de procédé, mis à l’échelle de sorte que les éléments voisins gardent le plus petit écart fixé dans la boîte de dialogue. Chaque courant de matière devient une conduite entre les piquages des éléments qu’il relie, acheminée en tronçons droits et en coudes le long d’un pont de tuyauterie, et dimensionnée comme la conduite normalisée pour une vitesse typique de sa phase : environ 2 m/s pour un liquide, 10 m/s pour un courant diphasique et 20 m/s pour une vapeur.

Si le profil hydraulique d’un Segment de conduite (*Pipe Segment*) porte un tracé en plan (un azimut sur l’un de ses tronçons, ou un point de départ, comme l’écrivent la vue 2.5D, l’import d’isométriques et le Réseau de conduites (*Pipe Network*)), le modèle dessine le segment de conduite le long de ce tracé sous la forme d’une ligne qui lui est propre. Ses tronçons ont leurs vraies longueurs, leurs montées et leurs caps, ses vannes ont leurs corps, leurs tiges et leurs brides, des poteaux soutiennent les tronçons qui passent au-dessus du sol, et les lignes d’entrée et de sortie le rejoignent aux deux extrémités du tracé. Le tracé ne tourne que par quarts de tour, de sorte que son entrée reste à gauche et sa sortie à droite, comme sur le schéma de procédé. Lorsque le profil ne porte pas de tracé en plan, ou lorsque le tracé dépasse 250 m, le segment de conduite garde le court tronçon que les versions précédentes dessinaient. DWSIM 3D dessine le segment de conduite de la même façon, et sa fenêtre ne peut pas redimensionner un segment de conduite tracé, parce que sa taille vient du profil.

|  |  |
|:---|:---|
| **Fichier** | **Ce qu’il contient** |
| **`name.sc`** | La conception SolidCraft : un corps par élément et par ligne, avec les données de fonctionnement de chacun et, pour une ligne, la composition de son courant en % molaire (les dix composés les plus abondants à partir de 0.1 %, le reste additionné sous la forme d’autres composés). |
| **`name.step`** | La géométrie, pour d’autres programmes de CAO. |
| **`name.png`** | Une image du modèle en vue isométrique. |
| **`name - render.png`** | L’image photoréaliste, lorsqu’elle a été demandée. |
| **`name - line list.csv`** | Les lignes avec leur taille, leur phase, leurs extrémités, leurs données de fonctionnement et leur composition, au format régional de l’ordinateur. |
| **`name - material take-off.csv`** | Les longueurs de conduites et les raccords par taille, et l’acier du pont de tuyauterie par profilé normalisé. |
| **`name - 3D viewer.html`** | Le modèle dans une seule page web qui s’ouvre dans n’importe quel navigateur : tournez autour du modèle, pointez un élément ou une ligne pour lire ses données, et regardez l’écoulement se déplacer le long des lignes. Il n’a pas besoin de SolidCraft. |
| **`name - general arrangement.pdf`** | Le plan d’ensemble : le plan de dessus et les élévations de face et de droite du modèle sur une feuille A1, avec les repères des éléments et le cartouche. SolidCraft le dessine, et un DXF du plan est aussi enregistré lorsque SolidCraft peut en écrire un. |
| **`name.glb`** | Le modèle en glTF binaire, pour Blender, les moteurs de jeu et d’autres visionneuses 3D, lorsque cette option est choisie dans la boîte de dialogue. |
| **`name - clashes.csv`** | Les endroits où une ligne traverse un élément, où deux lignes se rencontrent ou où deux éléments se chevauchent, lorsque la vérification en trouve. |
| **`name - flow.gif`** | L’animation de l’écoulement, lorsqu’elle a été demandée. |

Les options de la boîte de dialogue :

- **Étiquettes au-dessus des éléments** (*Labels over the items*) : le repère et les principales données de fonctionnement de chaque élément, au-dessus de lui.

- **Animation de l’écoulement** (*Flow animation*) : des bandes qui glissent le long des lignes, plus vite là où la vitesse est plus élevée. Dans SolidCraft, lancez l’étude de mouvement nommée Flow.

- **Isolation** (*Insulation*) : une enveloppe sur les lignes qui sont chaudes ou froides.

- **Plateformes et échelles** (*Platforms and ladders*) : sur les ballons et les colonnes qui en ont besoin.

- **Instruments :** un transmetteur là où chaque régulateur prend sa mesure, un indicateur local pour chaque manomètre, et des vannes de régulation sur les vannes qu’un régulateur déplace.

- **Relecture de la dernière simulation dynamique** (*Replay of the last dynamic run*) : les variables surveillées de la dernière simulation dynamique déplacent des repères sur des indicateurs du modèle (un niveau monte et descend sur la face avant de son ballon). Lancez l’étude de mouvement nommée Dynamic Replay ; un GIF est aussi enregistré. Les données d’une simulation restent en mémoire, c’est pourquoi vous devez exécuter le calendrier avant d’exporter.

- **Plan d’ensemble (*General arrangement drawing*):** le plan de masse et les élévations de face et de droite sur une feuille A1, dessinés par SolidCraft à partir du modèle avant que les étiquettes et les repères d’écoulement ne s’y ajoutent. Les repères des éléments sont écrits sous ceux-ci dans le plan et sous la ligne du sol dans l’élévation, et le cartouche reprend le numéro de projet, la révision, l’état, les personnes et le propriétaire des paramètres du dessin, avec le logo lorsque c’est une image. Si un objet du site se trouve à plus de 15 m de l’unité, le dessin l’omet, afin qu’une route ou un bâtiment éloigné ne réduise pas l’unité sur la feuille. Cela ajoute environ 40 s à l’exportation.

- **Modèle glTF (.glb, volumineux)** (*glTF model (.glb, large)*) : le modèle en glTF binaire. SolidCraft maille finement les faces courbes, si bien que le fichier atteint environ 100 Mo pour une petite installation, et l’option est désactivée tant que vous ne l’activez pas.

- **Site de la fenêtre 3D (bâtiments, murs, routes et revêtements):** le site que vous avez construit autour de l’unité dans DWSIM 3D entre dans le modèle sous forme de solides simples, dans un composant nommé Site. Chaque bâtiment et chaque grand utilitaire devient un bloc de son emprise et de sa hauteur, chaque mur une bande de sa largeur, chaque route et chaque chemin piéton une dalle sous la ligne du sol, et chaque zone revêtue une dalle mince. Les arbres, les véhicules et les petits objets restent hors du modèle. Lorsque la simulation n’a pas de site, le modèle est identique à celui d’avant.

- **Haut du pont de tuyauterie** et **Plus petit écart entre les éléments :** dans les unités de longueur du schéma de procédé.

Deux contrôles s’exécutent pendant l’exportation et rapportent leurs résultats dans les messages du flowsheet. Le contrôle des conflits détecte les lignes qui traversent des éléments, les lignes qui se rejoignent et les éléments qui se chevauchent. Lorsque la simulation a un site, il détecte aussi les éléments qui se trouvent sur une route ou un chemin piéton, les éléments qui heurtent un bâtiment ou un mur, et les lignes qui traversent un bâtiment ou un mur; les lignes franchissent les routes en hauteur, elles ne sont donc pas signalées à cet endroit. Le criblage hydraulique des lignes estime la perte de charge le long de chaque ligne tracée (Darcy-Weisbach avec le facteur de frottement de Churchill, les coudes en longueurs équivalentes, la charge statique, une ligne diphasique prise comme homogène) et nomme les lignes où elle compte: la simulation donne une seule pression à chaque flux, ce sont donc les lignes qui demandent un vrai calcul hydraulique.




![Le modèle 3D de l’exemple du biodiesel dans SolidCraft, avec des étiquettes au-dessus des éléments et le pont de tuyauterie.](images/screens_cad/model_snapshot.png)

*Le modèle 3D de l’exemple du biodiesel dans SolidCraft, avec des étiquettes au-dessus des éléments et le pont de tuyauterie.*



#### Déplacer des éléments dans SolidCraft

Les éléments peuvent être déplacés et tournés dans SolidCraft. L’export suivant lit où chaque élément est allé à partir de la dernière conception enregistrée et conserve ces positions avec la simulation (enregistrez la simulation pour les conserver), si bien qu’un nouvel export ne perd jamais un arrangement fait à la main. Seuls les quarts de tour autour de la verticale sont conservés ; une inclinaison est abandonnée, et les deux sont signalés. Réinitialiser l’implantation 3D de l’installation oublie les positions, si bien que le modèle suivant suit de nouveau le dessin du schéma de procédé ; la dernière conception est mise de côté sous le nom `name - before layout reset.sc`.

#### Mise à jour des données

Mettre à jour les données du modèle 3D de l’installation envoie les données de fonctionnement du schéma de procédé résolu au modèle sans le reconstruire : à la fenêtre SolidCraft lorsque le modèle y est ouvert, sinon dans la conception enregistrée. Les étiquettes au-dessus des éléments et le long des lignes affichent les nouvelles températures et pressions, et la liste des lignes et le métré des matériaux sont écrits de nouveau. Si le modèle a été exporté avec une version de DWSIM antérieure à 11.0, ses étiquettes gardent les valeurs de l’export jusqu’à ce que le modèle soit exporté de nouveau. Lorsque le débit actuel demande une autre taille pour une ligne, la ligne garde la taille avec laquelle elle a été dessinée, son étiquette affiche cette taille, la nouvelle va dans sa propriété Size for the current flow, et un message liste les lignes qui demandent un nouvel export pour être redessinées.

#### L’image photoréaliste

Avec *Effectuer le rendu d’une image photoréaliste du modèle* cochée, SolidCraft effectue le rendu du modèle par lancer de chemins sur la carte graphique, sous un ciel qui l’éclaire et que les métaux reflètent. La boîte de dialogue règle l’image :

- **Résolution :** l’un des préréglages, ou une taille saisie sous la forme largeur x hauteur, de 320 x 200 jusqu’à 7680 x 4320 pixels.

- **Échantillons par pixel** (*Samples per pixel*) : plus d’échantillons donnent moins de bruit et prennent plus de temps. 64 est la valeur propre à SolidCraft ; 16 donne un brouillon et 4096 une image finale.

- **Vue** (*View*) : quatre vues isométriques (avant droite, avant gauche, arrière gauche, arrière droite), les élévations de face et de côté, et le plan de dessus.

La boîte de dialogue estime le temps de rendu pour la taille et les échantillons choisis : environ 25 s pour charger la scène et 0.03 s par million d’échantillons de pixels sur une carte graphique récente, si bien qu’une image Full HD à 256 échantillons prend moins d’une minute et une image 4K à 4096 échantillons environ 17 minutes. L’estimation devient orange au-delà de 10 minutes ; une carte plus lente prend plus de temps. *Prévisualiser la vue* effectue le rendu de la vue choisie à partir du dernier modèle 3D enregistré, à 800 x 500 avec 16 échantillons, en une demi-minute environ, et ouvre l’image.




![La boîte de dialogue du modèle 3D de l’installation.](images/screens_cad/dialog_plant_model.png)

*La boîte de dialogue du modèle 3D de l’installation.*






![L’image photoréaliste de l’exemple du biodiesel, vue isométrique avant droite.](images/screens_cad/model_render.png)

*L’image photoréaliste de l’exemple du biodiesel, vue isométrique avant droite.*



