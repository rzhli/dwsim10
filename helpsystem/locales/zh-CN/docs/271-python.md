# 使用 Python 脚本控制流程图

#### 简介

下面研究压力对上一个教程中创建的 Acetone Column 温度剖面的影响。将使用 DWSIM 中提供的 **IronPython 脚本**、**电子表格**（*Spreadsheet*）和**图表**（*Charts*）功能来生成、整理和分析结果。

#### DWSIM 模型（经典界面）

1.  以不同的文件名保存上一个模拟，并从流程图中删除除下图所示对象以外的所有内容：

    


![工艺流程图](images/screens58/tut3/tut3-3.png)

*工艺流程图*



2.  转到**脚本管理器**（*Script Manager*），单击其工具栏上的新建（*New*）创建一个脚本（将其解释器保留为 IronPython），然后输入以下脚本：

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

3.  使用运行脚本（异步）（*Run Script (Async)*）按钮或 F5 异步运行脚本（这样，当塔在五个压力下求解时，DWSIM 仍能保持响应，求解需要几分钟；每次求解结束后，脚本会立即将相应的温度列写入电子表格）：

    


![运行 Python 脚本（异步）](images/screens58/tut3/tut3-4.png)

*运行 Python 脚本（异步）*



4.  转到**电子表格**（*Spreadsheet*），选择数据区域 A1:F62（塔板编号和五个温度列，包括其标题），单击鼠标右键，然后选择**由所选内容创建二维 XY 图表**（*Create 2D XY Chart from Selection*）。

    


![根据所选电子表格数据区域创建新图表](images/screens58/tut3/tut3-2.png)

*根据所选电子表格数据区域创建新图表*



5.  在图表（*Charts*）选项卡上打开新图表，在其属性网格中将 Title (3. Plot) 设为 Acetone Column Pressure Sensitivity，将 Y Axis Title (6. Y Axis) 设为 Temperature (K)。X 轴标题（Stage）和系列名称取自电子表格的标题。图表应如下图所示：

    


![Acetone Column 的压力-温度关系](images/screens58/tut3/tut3-6.png)

*Acetone Column 的压力-温度关系*



6.  分析所得结果，并与同事讨论。

温度的单位为 K。在 8 bar 下，温度分布从塔顶（第 1 级，即冷凝器）的约 397 K 变化到再沸器（第 61 级）的 404 K；压力每升高 1 bar，整个温度分布就升高 4 至 6 K，在 12 bar 下达到 414 K 和 425 K。在进料级以上，温度分布几乎是平的，因为上段保持着高压共沸物；在进料级以下，温度迅速升高，趋向塔压下纯丙酮的沸点。

