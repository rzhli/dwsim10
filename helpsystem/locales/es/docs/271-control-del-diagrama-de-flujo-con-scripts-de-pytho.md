# Control del diagrama de flujo con scripts de Python

#### Introducción

Estudiemos el efecto de la presión sobre el perfil de temperatura de la Acetone Column creada en el tutorial anterior. Usaremos las funciones **Scripts de IronPython** (*IronPython Scripting*), **Hoja de cálculo** (*Spreadsheet*) y **Gráficos** (*Charts*) disponibles en DWSIM para generar, organizar y analizar los resultados.

#### Modelo de DWSIM (interfaz clásica)

1.  Guarde la simulación anterior con otro nombre de archivo y elimine del diagrama de flujo todo excepto los objetos que se muestran en la siguiente imagen:

    


![Diagrama de flujo del proceso](images/screens58/tut3/tut3-3.png)

*Diagrama de flujo del proceso*



2.  Vaya al **Administrador de scripts** (*Script Manager*), haga clic en Nuevo (*New*) en su barra de herramientas para crear un script (deje su intérprete en IronPython) e introduzca el siguiente script:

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

3.  Ejecute el script de forma asíncrona con el botón Ejecutar script (asíncrono) (*Run Script (Async)*), o con F5 (así DWSIM sigue respondiendo mientras la columna se resuelve a las cinco presiones, lo que tarda unos minutos; el script escribe cada columna de temperaturas en la Hoja de cálculo en cuanto termina esa resolución):

    


![Ejecutar script de Python (asíncrono)](images/screens58/tut3/tut3-4.png)

*Ejecutar script de Python (asíncrono)*



4.  Vaya a la **Hoja de cálculo** (*Spreadsheet*), seleccione el rango de datos A1:F62 (los números de etapa y las cinco columnas de temperatura, con sus encabezados), haga clic con el botón derecho y seleccione **Crear gráfico XY 2D a partir de la selección** (*Create 2D XY Chart from Selection*).

    


![Creación de un gráfico nuevo a partir del rango de datos seleccionado en la hoja de cálculo](images/screens58/tut3/tut3-2.png)

*Creación de un gráfico nuevo a partir del rango de datos seleccionado en la hoja de cálculo*



5.  Abra el gráfico nuevo en la pestaña Gráficos y, en su tabla de propiedades, ajuste Title (3. Plot) en Acetone Column Pressure Sensitivity y Y Axis Title (6. Y Axis) en Temperature (K). El título del eje X (Stage) y los nombres de las series vienen de los encabezados de la hoja de cálculo. El gráfico debería verse como la siguiente imagen:

    


![Dependencia presión-temperatura de la columna de acetona](images/screens58/tut3/tut3-6.png)

*Dependencia presión-temperatura de la columna de acetona*



6.  Analice los resultados obtenidos y discútalos con sus colegas.

Las temperaturas están en K. A 8 bar, el perfil va desde unos 397 K en el tope (etapa 1, el condensador) hasta 404 K en el rehervidor (etapa 61), y cada bar adicional eleva todo el perfil entre 4 y 6 K, hasta 414 K y 425 K a 12 bar. Por encima de la etapa de alimentación el perfil es casi plano, porque la sección superior contiene el azeótropo de alta presión; por debajo de ella, la temperatura sube rápidamente hacia el punto de ebullición de la acetona pura a la presión de la columna.

