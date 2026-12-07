# Управление технологической схемой с помощью скриптов Python

#### Введение

Изучим влияние давления на профиль температур ацетоновой колонны, созданной в предыдущем учебном примере. Для получения, упорядочения и анализа результатов мы воспользуемся средствами DWSIM **IronPython Scripting**, **Электронная таблица** (*Spreadsheet*) и **Графики** (*Charts*).

#### Модель DWSIM (классический интерфейс)

1.  Сохраните предыдущую модель под другим именем и удалите из технологической схемы все объекты, кроме показанных на следующем рисунке:

    


![Схема технологического процесса](images/screens58/tut3/tut3-3.png)

*Схема технологического процесса*



2.  Перейдите в **Менеджер скриптов** (*Script Manager*), нажмите «Создать» на его панели инструментов, чтобы создать скрипт (оставьте для него интерпретатор IronPython), и введите следующий скрипт:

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

3.  Запустите скрипт асинхронно кнопкой «Выполнить скрипт (асинхронно)» (*Run Script (Async)*) или клавишей F5 (так DWSIM остается отзывчивым, пока колонна рассчитывается при пяти значениях давления, что занимает несколько минут; скрипт записывает каждый столбец температур в электронную таблицу сразу после завершения соответствующего расчета):

    


![Асинхронное выполнение скрипта Python](images/screens58/tut3/tut3-4.png)

*Асинхронное выполнение скрипта Python*



4.  Перейдите в **Электронную таблицу** (*Spreadsheet*), выделите диапазон данных A1:F62 (номера ступеней и пять столбцов температур вместе с их заголовками), щелкните правой кнопкой мыши и выберите **Создать 2D-график XY из выделения** (*Create 2D XY Chart from Selection*).

    


![Создание нового графика из выделенного диапазона данных электронной таблицы](images/screens58/tut3/tut3-2.png)

*Создание нового графика из выделенного диапазона данных электронной таблицы*



5.  Откройте новый график на вкладке «Графики» и в его таблице свойств задайте Title (3. Plot) равным Acetone Column Pressure Sensitivity, а Y Axis Title (6. Y Axis) равным Temperature (K). Заголовок оси X (Stage) и названия рядов берутся из заголовков электронной таблицы. График должен выглядеть так, как показано на следующем рисунке:

    


![Зависимость температуры от давления в ацетоновой колонне](images/screens58/tut3/tut3-6.png)

*Зависимость температуры от давления в ацетоновой колонне*



6.  Проанализируйте полученные результаты и обсудите их с коллегами.

Температуры приведены в K. При 8 бар профиль идет примерно от 397 K в верхней части (ступень 1, конденсатор) до 404 K в ребойлере (ступень 61), и каждый дополнительный бар поднимает весь профиль на 4–6 K, вплоть до 414 K и 425 K при 12 бар. Выше ступени питания профиль почти плоский, потому что верхняя секция содержит азеотроп высокого давления; ниже нее температура быстро растет в сторону температуры кипения чистого ацетона при давлении колонны.

