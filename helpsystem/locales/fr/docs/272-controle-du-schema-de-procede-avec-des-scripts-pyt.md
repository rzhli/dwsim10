# Contrôle du schéma de procédé avec des scripts Python

#### Introduction

Étudions l’effet de la pression sur le profil de température de la colonne d’acétone créée dans le tutoriel précédent. Nous utiliserons les fonctions **Scripts IronPython** (*IronPython Scripting*), **Feuille de calcul** (*Spreadsheet*) et **Graphiques** (*Charts*) disponibles dans DWSIM pour générer, organiser et analyser les résultats.

#### Modèle DWSIM (interface classique)

1.  Enregistrez la simulation précédente sous un autre nom de fichier et supprimez tout du schéma de procédé, sauf les objets représentés sur l’image suivante :

    


![Diagramme du schéma de procédé](images/screens58/tut3/tut3-3.png)

*Diagramme du schéma de procédé*



2.  Allez dans le **Gestionnaire de scripts** (*Script Manager*), cliquez sur Nouveau dans sa barre d’outils pour créer un script (laissez son interpréteur sur IronPython) et saisissez le script suivant :

        # Get Acetone Column object reference from the Flowsheet
        column = Flowsheet.GetFlowsheetSimulationObject("Acetone Column")

        # define the list of column pressures in bar
        Plevels = [8, 9, 10, 11, 12]

        # setup spreadsheet table headers
        Spreadsheet.Worksheets[0].Cells["A1"].Data = "Stage"
        Spreadsheet.Worksheets[0].Cells["B1"].Data = "P = 8 bar"
        Spreadsheet.Worksheets[0].Cells["C1"].Data = "P = 9 bar"
        Spreadsheet.Worksheets[0].Cells["D1"].Data = "P = 10 bar"
        Spreadsheet.Worksheets[0].Cells["E1"].Data = "P = 11 bar"
        Spreadsheet.Worksheets[0].Cells["F1"].Data = "P = 12 bar"

        # add column of stage numbers
        j = 1
        for stage in column.Stages:
            Spreadsheet.Worksheets[0].Cells[j, 0].Data = j
            j += 1

        # loop through the pressure values, set them and run the simulation, collecting the results
        i = 1
        for Pnew in Plevels:
            for stage in column.Stages:
                stage.P = Pnew * 100000 # set new stage pressures in Pa
            Flowsheet.SolveFlowsheet2() # request a flowsheet calculation
            j = 1
            for t in column.Tf: # column.Tf is the vector of final stage temperatures in K
                Spreadsheet.Worksheets[0].Cells[j, i].Data = t # write the temperature values in the corresponding column
                j += 1
            i += 1

3.  Exécutez le script de façon asynchrone avec le bouton Exécuter le script (asynchrone) (*Run Script (Async)*) ou avec F5 (cela garde DWSIM réactif pendant que la colonne est résolue aux cinq pressions, ce qui prend quelques minutes ; le script écrit chaque colonne de températures dans la feuille de calcul dès que la résolution correspondante est terminée) :

    


![Exécuter le script Python (asynchrone)](images/screens58/tut3/tut3-4.png)

*Exécuter le script Python (asynchrone)*



4.  Allez dans la **Feuille de calcul**, sélectionnez la plage de données A1:F62 (les numéros d’étage et les cinq colonnes de températures, avec leurs en-têtes), faites un clic droit et sélectionnez **Créer un graphique XY 2D à partir de la sélection** (*Create 2D XY Chart from Selection*).

    


![Création d’un nouveau graphique à partir de la plage de données sélectionnée de la feuille de calcul](images/screens58/tut3/tut3-2.png)

*Création d’un nouveau graphique à partir de la plage de données sélectionnée de la feuille de calcul*



5.  Ouvrez le nouveau graphique dans l’onglet Graphiques et, dans sa grille de propriétés, définissez Titre (3. Plot) sur Acetone Column Pressure Sensitivity et Titre de l’axe Y (6. Y Axis) sur Temperature (K). Le titre de l’axe X (Stage) et les noms des séries proviennent des en-têtes de la feuille de calcul. Le graphique devrait ressembler à l’image suivante :

    


![Dépendance de la température à la pression pour la colonne d’acétone](images/screens58/tut3/tut3-6.png)

*Dépendance de la température à la pression pour la colonne d’acétone*



6.  Analysez les résultats obtenus et discutez-en avec vos collègues.

Les températures sont en K. À 8 bar, le profil va d’environ 397 K en tête (étage 1, le condenseur) à 404 K au rebouilleur (étage 61), et chaque bar supplémentaire relève l’ensemble du profil de 4 à 6 K, jusqu’à 414 K et 425 K à 12 bar. Au-dessus de l’étage d’alimentation, le profil est presque plat, parce que la section supérieure contient l’azéotrope à haute pression ; en dessous, la température monte rapidement vers le point d’ébullition de l’acétone pur à la pression de la colonne.

