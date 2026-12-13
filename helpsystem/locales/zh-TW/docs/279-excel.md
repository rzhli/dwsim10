# 用於熱力學計算的 Excel 載入項

#### 簡介

DWSIM Excel 載入項將部分內部熱力學性質計算例程公開給 Microsoft Excel，包括：

- 單一化合物性質（例如沸點、熱容、黏度……）

- 單相混合物性質（例如焓、熵、摩爾質量、熱導率、黏度……）

- 壓力-溫度、壓力-焓、壓力-熵、壓力-汽化分率和溫度-汽化分率閃蒸計算器，可使用自選的演算法

- 其他輔助函數

性質和平衡計算功能現在可以像其他任何載入項函數一樣在 Excel 中使用。

#### 安裝

Excel 載入項是 DWSIM Simulator for Windows Desktop 的一部分，必須先安裝 DWSIM。

記住 DWSIM 的安裝位置，因為需要在該位置找到載入項的 XLL 檔案。

安裝 DWSIM 後，開啟 Excel，依次進入 File \> Options \> Add-Ins \> Manage (Excel Add-Ins) \> Go \> Browse。更多資訊：Add or remove add-ins in Excel

如果執行的是 32 位版本的 Excel，在 DWSIM 的安裝目錄中查詢 **DWSIM.xll**；如果執行的是 64 位版本，則查詢 **DWSIM_64.xll**。

#### 用法

該載入項公開的函數歸入名為 DWSIM 的類別中：




![](images/screens64/Excel03.png)



性質和平衡計算函數所需的參數必須是 **GetPropPackList**、**GetCompoundList**、**GetPropList**、**GetCompoundPropList** 和 **GetPhaseList** 返回的一個或多個值。這些函數的含義一目瞭然，它們返回的值列在單獨一列中，因此可能需要在一列中選擇若干單元格，並使用 Ctrl+Shift+Enter 呼叫這些函數：




![](images/screens64/Excel04.png)



例如，**PTFlash** 函數需要所用物性包（*Property Package*）的名稱、組分名稱和摩爾分數、以 K 為單位的溫度、以 Pa 為單位的壓力，還可以選擇提供新的交互參數，以覆蓋 DWSIM 內部使用的參數。計算結果以 (n+2) x (4) 矩陣的形式返回，其中 n 為組分數。第一行包含相的名稱（依次為 Vapor、Liquid、Liquid2 和 Solid），第二行包含各相的摩爾分數，其餘各行包含各組分在相應相中的摩爾分數：




![](images/screens64/Excel05.png)



對於 PH、PS、TVF 和 PVF 閃蒸計算函數，會多返回一行，其第一列包含以 K 為單位的溫度或以 Pa 為單位的壓力。

#### 覆蓋交互參數

從 Excel 呼叫計算時，可以提供包含參數值的 n x n 矩陣（n 為組分數），直接覆蓋物性包（*Property Packages*）所用的交互參數。該功能是可選的，只有在完全清楚自己在做什麼時才應使用。

下表列出了每個物性包中可由使用者定義的交互參數：




![](images/screens64/excel1.png)



