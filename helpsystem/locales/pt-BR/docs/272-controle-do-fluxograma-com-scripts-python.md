# Controle do fluxograma com scripts Python

#### Introdução

Vamos estudar o efeito da pressão sobre o perfil de temperatura da Acetone Column criada no tutorial anterior. Usaremos os recursos de **Scripts IronPython** (*IronPython Scripting*), **Planilha** (*Spreadsheet*) e **Gráficos** (*Charts*) disponíveis no DWSIM para gerar, organizar e analisar os resultados.

#### Modelo no DWSIM (Interface Clássica)

1.  Salve a simulação anterior com outro nome de arquivo e remova tudo do fluxograma, exceto os objetos mostrados na figura a seguir:

    


![Diagrama do fluxograma do processo](images/screens58/tut3/tut3-3.png)

*Diagrama do fluxograma do processo*



2.  Vá até o **Gerenciador de Scripts** (*Script Manager*), clique em Novo (*New*) na sua barra de ferramentas para criar um script (deixe o interpretador como IronPython) e digite o seguinte script:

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

3.  Execute o script de forma assíncrona com o botão Executar Script (Assíncrono) (*Run Script (Async)*), ou com F5 (isso mantém o DWSIM responsivo enquanto a coluna é resolvida nas cinco pressões, o que leva alguns minutos; o script grava cada coluna de temperaturas na Planilha (*Spreadsheet*) assim que a resolução correspondente termina):

    


![Execução do script Python (assíncrono)](images/screens58/tut3/tut3-4.png)

*Execução do script Python (assíncrono)*



4.  Vá até a **Planilha** (*Spreadsheet*), selecione o intervalo de dados A1:F62 (os números dos estágios e as cinco colunas de temperatura, com os seus cabeçalhos), clique com o botão direito do mouse e selecione **Criar um Gráfico XY 2D a partir da Seleção** (*Create 2D XY Chart from Selection*).

    


![Criação de um novo gráfico a partir do intervalo de dados selecionado na planilha](images/screens58/tut3/tut3-2.png)

*Criação de um novo gráfico a partir do intervalo de dados selecionado na planilha*



5.  Abra o novo gráfico na aba Gráficos (*Charts*) e, na sua grade de propriedades, defina Título (*Title*) (3. Plot) como Acetone Column Pressure Sensitivity e Y Axis Title (6. Y Axis) como Temperature (K). O título do eixo X (Stage) e os nomes das séries vêm dos cabeçalhos da planilha. O gráfico deve ficar como a figura a seguir:

    


![Dependência pressão-temperatura da coluna de acetona](images/screens58/tut3/tut3-6.png)

*Dependência pressão-temperatura da coluna de acetona*



6.  Analise os resultados obtidos e discuta-os com os seus colegas.

As temperaturas estão em K. A 8 bar, o perfil vai de cerca de 397 K no topo (estágio 1, o condensador) a 404 K no refervedor (estágio 61), e cada bar a mais eleva todo o perfil em 4 a 6 K, até 414 K e 425 K a 12 bar. Acima do estágio de alimentação o perfil é quase plano, porque a seção superior contém o azeótropo de alta pressão; abaixo dele, a temperatura sobe rapidamente em direção ao ponto de ebulição da acetona pura na pressão da coluna.

