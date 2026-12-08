# Créateur de composés

#### Introduction

Le nouvel utilitaire Créateur de composés (*Compound Creator*) remplace à lui seul les utilitaires Composé utilisateur et Créateur d’hypothétiques de DWSIM. Il permet d’utiliser des données expérimentales ainsi que l’information de structure UNIFAC pour calculer et/ou estimer toutes les propriétés constantes et dépendantes de la température d’un constituant qui n’est disponible dans aucune des bases de données par défaut (DWSIM et ChemSep).




![](images/screens64/Img_v43_030.png)



Pour ouvrir l’utilitaire, vous pouvez utiliser la carte Constituants et données (*Compounds and Data*) de l’écran d’accueil ou aller à Fichier \> Nouveau \> Étude du créateur de composés (*File \> New \> Compound Creator Study*).

#### Saisie des propriétés constantes (*Constant Properties*)

Saisissez un identifiant unique pour le constituant. Ce peut être n’importe quel nombre entier (un entier aléatoire de 5 chiffres convient). Saisissez un nom pour le constituant.

DWSIM facilite le calcul de la plupart des propriétés si vous saisissez des informations de structure UNIFAC. Avec ces informations, DWSIM calcule toutes les propriétés dont la case à cocher adjacente est cochée. Rien ne vous empêche de saisir votre propre valeur dans ces zones de texte, mais si la case est cochée et que vous modifiez les informations de structure UNIFAC, DWSIM met à jour la valeur avec son propre calcul.




![](images/screens64/Compcreator0005.png)






![](images/screens64/Compcreator0016.png)



Les zones de texte de propriétés qui ont un fond bleu ne sont pas essentielles, mais elles sont requises si vous prévoyez d’utiliser votre constituant dans une simulation avec les modèles PC-SAFT, Chao-Seader et/ou Grayson-Streed, par exemple.

#### Propriétés dépendantes de la température

Par défaut, les propriétés dépendantes de la température sont calculées par les routines internes de DWSIM, mais si vous disposez de données tabulées, vous pouvez les utiliser pour que DWSIM génère des coefficients et les utilise à la place.

Par exemple, supposons que vous disposiez de données de masse volumique du liquide (*Liquid Density*). Vous pouvez les saisir dans le tableau Masse volumique du liquide (en vous assurant que les unités actuelles sont les mêmes que les vôtres) et cliquer sur « Régression » (*Regress*). DWSIM vous signalera si un problème est survenu pendant la régression dans la zone de texte située sous les boutons.




![](images/screens64/Compcreator0006.png)






![](images/screens64/Compcreator0007.png)



Pour afficher les données régressées, cliquez sur « Afficher la régression ». Vous devriez voir vos points et une courbe représentant l’équation ajustée que DWSIM utilisera dans vos simulations.




![](images/screens64/Compcreator0008.png)



#### Importation de données depuis des sources en ligne

Vous pouvez importer des données de constituants depuis certaines sources en ligne, comme la base de données Cheméo. Allez à Constituant \> Importer des données depuis des sources en ligne et explorez les options disponibles.

Une fois l’importation des données depuis les sources en ligne terminée, toutes les données précédemment saisies dans les zones de texte seront écrasées pour les propriétés que vous avez sélectionnées.




![](images/screens64/Img_v43_030.png)



#### Importation de données de corps purs depuis NIST ThermoML

DWSIM est livré avec un cache hors ligne de données expérimentales de corps purs extraites de l’archive NIST ThermoML. Il vous donne un constituant entièrement renseigné (propriétés critiques, points d’ébullition et de fusion normaux, enthalpie de fusion, capacité calorifique de gaz parfait et corrélations de pression de vapeur) sans avoir besoin d’une connexion Internet ni d’un compte Cheméo.

L’importateur se lance à partir de deux endroits: l’élément **Index local ThermoData...** (*Local ThermoData Index...*) du menu **Ajouter depuis d’autres sources** (*Add From Other Sources*), à l’étape Constituants (*Compounds*) de l’assistant Nouvelle simulation (*New Simulation*), et **Paramètres \> Paramètres généraux \> Constituants** (*Settings \> General Settings \> Compounds*) sur une simulation déjà chargée.

Saisissez un nom, un numéro CAS ou une InChIKey dans la zone de recherche et choisissez un constituant dans la liste de résultats. L’importateur effectue alors les opérations suivantes:

1.  Il rassemble tous les enregistrements ThermoML du constituant sélectionné à partir du cache LiteDB local, pour toutes les sources, et choisit le meilleur enregistrement pour chaque propriété (en préférant d’abord les ajustements fournis par la source, puis le plus grand nombre de points, puis la publication la plus récente).

2.  Pour les propriétés présentes uniquement sous forme d’ensembles de points (T, valeur), il ajuste une équation DIPPR-101 pour la pression de vapeur lorsqu’il y a assez de points.

3.  Si l’enregistrement ne comporte pas de chaîne SMILES (cas fréquent avec ThermoML), il en obtient une depuis PubChem avec l’InChIKey, le numéro CAS ou le nom du constituant.

4.  Il fragmente automatiquement la chaîne SMILES en groupes Joback, UNIFAC et UNIFAC modifié (Dortmund).

5.  Il comble les lacunes restantes avec une chaîne d’estimateurs: Joback pour les propriétés critiques, les points d’ébullition et de fusion, l’énergétique de formation, la chaleur de fusion et le Cp de gaz parfait; Lee-Kesler pour le facteur acentrique; Rackett pour la masse volumique du liquide. Lorsque la pression de vapeur n’est ni fournie ni ajustée, elle revient à l’exécution à la corrélation Pvp de Lee-Kesler intégrée à DWSIM.

Les valeurs expérimentales de ThermoML sont toujours prioritaires sur les valeurs estimées. Le champ **Commentaires** (*Comments*) du constituant obtenu est rempli avec un bloc de provenance qui indique, pour chaque propriété, si la valeur provient d’une source (avec la citation DOI), d’un ajustement de courbe local ou de quel estimateur l’a produite. Cela vous permet de vérifier l’origine de chaque nombre une fois le constituant ajouté à votre simulation.

Le lot hors ligne est téléchargé automatiquement depuis un miroir public la première fois que l’importateur est utilisé et il est stocké sous` %LOCALAPPDATA%/DWSIM/PureCompound` (ou l’équivalent XDG sous Linux/macOS). Les recherches suivantes n’interrogent que la base de données locale.

#### Création du constituant




![](images/screens64/Img_v43_031.png)



Si tout est correct, vous pouvez enregistrer les données de votre constituant dans un fichier de base de données XML. Allez à Constituant \> Exporter les données vers une base de données XML (*Export Data to XML Database*). La base de données XML a l’avantage de gérer plusieurs constituants dans un seul fichier.

Vous pouvez aussi exporter votre constituant dans un seul fichier JSON. Le format de fichier JSON est très facile à modifier si vous en avez besoin:




![](images/screens64/Img_v43_032.png)



Vous pouvez aussi enregistrer les données de votre créateur de composés dans un fichier si vous pensez devoir les modifier plus tard, ou les utiliser comme point de départ pour un autre constituant (Fichier \> Enregistrer sous (*File \> Save As*)):




![](images/screens64/Compcreator0016.png)



#### Ajout du constituant à une simulation

##### Chargement de constituants depuis des bases de données XML

Pour charger votre constituant dans une simulation, allez à Paramètres \> Paramètres généraux (*General Settings*) \> Jeux de données utilisateur et cliquez sur Ajouter un jeu de données utilisateur (*Add User Dataset*). Sélectionnez votre fichier de base de données XML et cliquez sur Ouvrir. Créez une nouvelle simulation et vérifiez que votre constituant figure dans la liste (il devrait être le dernier):




![](images/screens64/Img_v43_034.png)



##### Chargement de constituants depuis des fichiers JSON

Vous pouvez charger un constituant depuis un fichier JSON directement avec le menu Ajouter depuis d’autres sources (*Add From Other Sources*) de l’étape Constituants (*Compounds*) de l’assistant Nouvelle simulation (*New Simulation*) et avec le panneau Paramètres de la simulation (*Simulation Settings*).




![](images/screens64/Img_v43_001.png)



##### Remarques

Lorsque vous ajoutez votre constituant à la simulation, vous pouvez utiliser l’utilitaire de propriétés des corps purs pour modifier les données, mais ces modifications ne seront faites que pour la simulation en cours. Si vous avez besoin de modifications permanentes, vous devrez utiliser l’utilitaire Créateur de composés (*Compound Creator*) pour enregistrer votre constituant, ou modifier directement le fichier XML ou JSON et le recharger.

Si vous saisissez des données tabulées de masse volumique du liquide (*Liquid Density*) pour créer une courbe expérimentale, n’oubliez pas d’activer l’option « Utiliser les données expérimentales de masse volumique du liquide » dans la fenêtre de configuration du paquet de propriétés (*Property Package*), sinon DWSIM utilisera la corrélation de Rackett pour estimer la masse volumique du liquide.




![](images/screens64/Compcreator0020.png)



