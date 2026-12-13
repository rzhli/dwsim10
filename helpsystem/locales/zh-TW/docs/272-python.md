# 使用 Python 指令碼控制流程圖

#### 簡介

下面研究壓力對上一個教程中建立的 Acetone Column 溫度剖面的影響。將使用 DWSIM 中提供的 **IronPython 指令碼**、**電子表格**（*Spreadsheet*）和**圖表**（*Charts*）功能來生成、整理和分析結果。

#### DWSIM 模型（經典介面）

1.  以不同的檔名儲存上一個模擬，並從流程圖中刪除除下圖所示物件以外的所有內容：

    


![工藝流程圖](images/screens58/tut3/tut3-3.png)

*工藝流程圖*



2.  轉到**指令碼管理器**（*Script Manager*），單擊其工具欄上的新建（*New*）建立一個指令碼（將其直譯器保留為 IronPython），然後輸入以下指令碼：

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

3.  使用執行指令碼（非同步）（*Run Script (Async)*）按鈕或 F5 非同步執行指令碼（這樣，當塔在五個壓力下求解時，DWSIM 仍能保持響應，求解需要幾分鐘；每次求解結束後，指令碼會立即將相應的溫度列寫入電子表格）：

    


![執行 Python 指令碼（非同步）](images/screens58/tut3/tut3-4.png)

*執行 Python 指令碼（非同步）*



4.  轉到**電子表格**（*Spreadsheet*），選擇資料區域 A1:F62（塔板編號和五個溫度列，包括其標題），單擊滑鼠右鍵，然後選擇**由所選內容建立二維 XY 圖表**（*Create 2D XY Chart from Selection*）。

    


![根據所選電子表格資料區域建立新圖表](images/screens58/tut3/tut3-2.png)

*根據所選電子表格資料區域建立新圖表*



5.  在圖表（*Charts*）選項卡上開啟新圖表，在其屬性網格中將 Title (3. Plot) 設為 Acetone Column Pressure Sensitivity，將 Y Axis Title (6. Y Axis) 設為 Temperature (K)。X 軸標題（Stage）和系列名稱取自電子表格的標題。圖表應如下圖所示：

    


![Acetone Column 的壓力-溫度關係](images/screens58/tut3/tut3-6.png)

*Acetone Column 的壓力-溫度關係*



6.  分析所得結果，並與同事討論。

溫度的單位為 K。在 8 bar 下，溫度分佈從塔頂（第 1 級，即冷凝器）的約 397 K 變化到再沸器（第 61 級）的 404 K；壓力每升高 1 bar，整個溫度分佈就升高 4 至 6 K，在 12 bar 下達到 414 K 和 425 K。在進料級以上，溫度分佈幾乎是平的，因為上段保持著高壓共沸物；在進料級以下，溫度迅速升高，趨向塔壓下純丙酮的沸點。

