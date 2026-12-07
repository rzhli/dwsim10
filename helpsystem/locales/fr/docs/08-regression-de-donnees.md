# Régression de données

![](images/screens64/Regression01.png)



L’utilitaire de régression de données (*Data Regression*) permet de régresser des données binaires expérimentales pour déterminer les paramètres d’interaction des modèles suivants:

- PC-SAFT

- Peng-Robinson

- Peng-Robinson-Stryjek-Vera 2

- Soave-Redlich-Kwong

- UNIQUAC

- NRTL

- Lee-Kesler-Plöcker

La plage par défaut du paramètre de Lee-Kesler-Plöcker va de 0.5 à 4, ce qui couvre l’hydrogène et les gaz légers avec des hydrocarbures lourds; partez de la valeur que l’éditeur de paramètres affiche.

Les jeux de données suivants sont pris en charge:

- ELV: température et fractions molaires (Txy)

- ELV: pression et fractions molaires (Pxy)

- ELV: température, pression et fractions molaires (TPxy)

- ELL: température et fractions molaires (Txx)

- ELL: pression et fractions molaires (Pxx)

- ELL: température, pression et fractions molaires (TPxx)

L’utilitaire de régression de données (*Data Regression*) offre aussi quelques fonctions supplémentaires pratiques, comme:

- Calcul des valeurs initiales des binaires à partir des informations de structure UNIFAC/MODFAC

- Calcul des données expérimentales manquantes avec des modèles/binaires connus pour déterminer les paramètres d’autres modèles

- Choix de la méthode d’optimisation

- Choix de la fonction objectif (*Objective Function*) (moindres carrés sur la température/pression plus les fractions de vapeur)

L’utilitaire de régression de données permet aussi de charger et d’enregistrer une étude/un cas de régression pour un usage ultérieur. Actuellement, il n’existe aucun moyen d’exporter les binaires générés vers une simulation ou une base de données - vous devrez le faire manuellement.

#### Régression de données - mode d’emploi

Dans cet exemple, nous allons régresser des données expérimentales Txy pour déterminer les paramètres d’interaction UNIQUAC du binaire 1-propanol/eau.

###### Titre et description

Saisissez un titre et une description pour votre cas de régression.




![](images/screens64/Regression002.png)



###### Sélection des constituants

Sélectionnez les constituants 1-propanol et eau dans les listes déroulantes correspondantes.




![](images/screens64/Regression003.png)



###### Choix du modèle (*Model Selection*)

Sélectionnez UNIQUAC dans la liste déroulante Modèle thermodynamique. Dans le tableau situé en dessous, vous pouvez saisir vos propres estimations initiales pour les binaires, afin d’aider l’optimiseur à trouver les valeurs qui minimisent l’écart entre les valeurs calculées et expérimentales. Vous pouvez aussi utiliser les informations de structure UNIFAC pour estimer des valeurs initiales avec les modèles UNIFAC et/ou UNIFAC modifié.

Si l’option ***Utiliser le modèle de phase vapeur idéale*** (*Use Ideal Vapor Phase Model*) est cochée, DWSIM calcule les fugacités de la phase vapeur avec le modèle idéal ( $\phi=1$ ), sinon il les calcule avec l’équation d’état de Peng-Robinson.




![](images/screens64/Regression004.png)



###### Saisie des données expérimentales (*Experimental Data*)

Dans la section « Données expérimentales » (*Experimental Data*), sélectionnez votre type de données (Txy) et les unités de la température et de la pression. x1, x2 et y1 seront toujours en fractions molaires.

Saisissez vos données expérimentales dans le tableau situé en dessous. Si vous avez sélectionné le type de données Txy, la pression ne doit être renseignée que dans la première cellule de la colonne correspondante. Il en va de même pour les données Pxy: vous saisirez toutes les pressions, et la température ne doit être renseignée que dans la première cellule.




![](images/screens64/Regression005.png)



###### Effacement de cellules et de lignes

DWSIM n’accepte que la dernière ligne comme ligne vide. Si vous voulez supprimer des données du tableau, appuyez sur la touche « Suppr » après avoir sélectionné les cellules à effacer. Pour supprimer une ligne entière, sélectionnez toutes les cellules de la ligne et appuyez sur « Maj+Suppr ».

###### Calcul des données manquantes

DWSIM peut « compléter » votre jeu de données expérimentales avec des modèles dont les paramètres d’interaction sont connus. Supposons, par exemple, que vous voulez ajouter quelques paires de données mais que vous n’avez que la fraction molaire de la phase liquide et la pression. Dans ce cas, vous pouvez utiliser DWSIM pour estimer la fraction molaire de la phase vapeur et la température qui manquent.




![](images/screens64/Regression009.png)



Pour estimer les données manquantes, sélectionnez simplement les cellules correspondantes et cliquez avec le bouton droit de la souris, puis choisissez le modèle que vous voulez utiliser pour calculer les valeurs. DWSIM remplira alors les cellules sélectionnées avec les données calculées.




![](images/screens64/Regression008.png)



###### Régression des données

Dans la section « Paramètres de régression » (*Regression Parameters*), sélectionnez la méthode d’optimisation dans la liste « Méthode » et la fonction objectif dans la liste correspondante. Actuellement, seule la fonction objectif des moindres carrés est disponible. Vous aurez ici les options suivantes:

- Moindres carrés (min T/P): minimise UNIQUEMENT l’écart entre les pressions/températures calculées et expérimentales

- Moindres carrés (min y): minimise UNIQUEMENT l’écart entre les fractions molaires de la phase vapeur calculées et expérimentales

- Moindres carrés (min T/P+y): minimise l’écart entre les pressions/températures calculées et expérimentales, plus celui des fractions molaires de la phase vapeur

  


![](images/screens64/Regression006.png)



Cliquez maintenant sur « Lancer la régression » (*Run Regression*). DWSIM exécutera alors l’optimiseur pour trouver les valeurs optimales des binaires avec les données que vous avez fournies. DWSIM vous indiquera quand l’opération est terminée, et vous pourrez ensuite enregistrer votre cas de régression pour un usage ultérieur.

IMPORTANT: les paramètres d’interaction calculés ne sont pas copiés dans les bases de données de paramètres d’interaction binaire - leurs valeurs sont seulement « affichées » dans la zone de texte des résultats. Vous devrez les saisir manuellement dans votre simulation.




![](images/screens64/Regression009.png)



Les fichiers de régression de données de DWSIM ont l’extension de fichier « .dwrsd ».




![](images/screens64/Regression010.png)



#### Recherche de données d’équilibre de phases binaires

L’utilitaire de régression de données comprend une recherche intégrée de jeux de données expérimentales d’équilibre de phases binaires, adossée à un cache hors ligne de données de mélanges NIST ThermoML. Ouvrez-le depuis la fenêtre de régression de données avec **Rechercher en ligne \> Rechercher dans l’archive ThermoML**.

Vous pouvez interroger avec un ou deux identifiants de constituants (nom, numéro CAS ou InChIKey), et filtrer éventuellement par type de données (ELV / ELL / ESL), méthode de mesure (cellule statique, ébullioscope, CPG en espace de tête, DSC, etc.) et plage de température ou de pression. Les résultats sont classés par nombre de points expérimentaux, de sorte que les jeux de données les plus informatifs apparaissent en premier.

Chaque résultat affiche la paire de constituants, le type d’équilibre de phases, le nombre de points, les plages de T/P, la méthode de mesure et la citation bibliographique complète enrichie par Crossref (auteurs, revue, année, DOI). Un double-clic sur un résultat charge l’ensemble complet des points expérimentaux directement dans la grille de régression: température, pression, fractions molaires de la phase liquide (x) et, pour les jeux de données ELV, fractions molaires de la phase vapeur (y). La grille est alors prête pour l’ajustement des paramètres avec n’importe lequel des modèles thermodynamiques pris en charge (PC-SAFT, Peng-Robinson, PRSV2, SRK, UNIQUAC, NRTL, Lee-Kesler-Plöcker).

Comme pour l’importateur de corps purs, l’archive LiteDB sous-jacente est mise en cache localement sous` %LOCALAPPDATA%/DWSIM/PhaseEquilibrium` et téléchargée à la première utilisation. Les recherches se font ensuite entièrement hors ligne.

