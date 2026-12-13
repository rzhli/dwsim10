# Steuerung des Fließbilds mit Python-Skripten

#### Einführung

Wir untersuchen den Einfluss des Drucks auf das Temperaturprofil der Acetonkolonne aus dem vorigen Tutorial. Dazu verwenden wir die in DWSIM verfügbaren Funktionen **IronPython-Skripte** (*IronPython Scripting*), **Tabellenblatt** (*Spreadsheet*) und **Diagramme** (*Charts*), um die Ergebnisse zu erzeugen, zu ordnen und zu analysieren.

#### DWSIM-Modell (klassische Oberfläche)

1.  Speichern Sie die vorherige Simulation unter einem anderen Dateinamen und entfernen Sie alles aus dem Fließbild außer den Objekten, die auf dem folgenden Bild zu sehen sind:

    


![Prozessfließbild](images/screens58/tut3/tut3-3.png)

*Prozessfließbild*



2.  Öffnen Sie die **Skript-Verwaltung** (*Script Manager*), klicken Sie in deren Symbolleiste auf „New“, um ein Skript zu erstellen (belassen Sie den Interpreter bei IronPython), und geben Sie das folgende Skript ein:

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

3.  Führen Sie das Skript asynchron aus, und zwar mit der Schaltfläche Skript ausführen (asynchron) (*Run Script (Async)*) oder mit F5. So bleibt DWSIM bedienbar, während die Kolonne bei den fünf Drücken gelöst wird, was einige Minuten dauert. Das Skript schreibt jede Temperaturspalte in das Tabellenblatt, sobald die zugehörige Lösung beendet ist:

    


![Python-Skript ausführen (asynchron)](images/screens58/tut3/tut3-4.png)

*Python-Skript ausführen (asynchron)*



4.  Öffnen Sie das **Tabellenblatt** (*Spreadsheet*), markieren Sie den Datenbereich A1:F62 (die Nummern der Stufen und die fünf Temperaturspalten mit ihren Überschriften), klicken Sie mit der rechten Maustaste und wählen Sie **2D-XY-Diagramm aus der Auswahl erstellen** (*Create 2D XY Chart from Selection*).

    


![Neues Diagramm aus dem ausgewählten Datenbereich des Tabellenblatts erstellen](images/screens58/tut3/tut3-2.png)

*Neues Diagramm aus dem ausgewählten Datenbereich des Tabellenblatts erstellen*



5.  Öffnen Sie das neue Diagramm auf der Registerkarte „Charts“ und stellen Sie in dessen Eigenschaftsraster den Titel (*Title*, 3. Plot) auf Acetone Column Pressure Sensitivity und den Titel der Y-Achse (*Y Axis Title*, 6. Y Axis) auf Temperature (K) ein. Der Titel der X-Achse (Stage) und die Namen der Reihen stammen aus den Überschriften des Tabellenblatts. Das Diagramm sollte wie auf dem folgenden Bild aussehen:

    


![Abhängigkeit der Temperatur vom Druck in der Acetonkolonne](images/screens58/tut3/tut3-6.png)

*Abhängigkeit der Temperatur vom Druck in der Acetonkolonne*



6.  Analysieren Sie die erhaltenen Ergebnisse und diskutieren Sie sie mit Ihren Kollegen.

Die Temperaturen sind in K angegeben. Bei 8 bar reicht das Profil von etwa 397 K am Kopf (Stufe 1, der Kondensator) bis 404 K am Verdampfer (Stufe 61), und jedes zusätzliche bar hebt das gesamte Profil um 4 bis 6 K an, bis auf 414 K und 425 K bei 12 bar. Oberhalb der Zulaufstufe ist das Profil fast flach, weil der obere Abschnitt das Hochdruck-Azeotrop enthält. Unterhalb davon steigt die Temperatur schnell in Richtung des Siedepunkts von reinem Aceton beim Kolonnendruck an.

