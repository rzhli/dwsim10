# Python 指令碼

DWSIM 的指令碼子系統使使用者能夠通過 Python 指令碼自動執行任務、擴充套件計算邏輯，並以程式設計方式與模擬互動。指令碼可以完全訪問所有流程圖物件、求解器和模擬環境。

典型用途包括：操作流程圖物件，在常規求解器順序之外進行物性包計算，從外部資料來源讀取資料，在兩次求解器呼叫之間改變性質以進行參數研究，以及對結果進行後處理。

指令碼塊可以與流程圖中的事件關聯，即可以在計算某個特定物件時或計算出錯時執行。指令碼也可以在模擬開啟、關閉和儲存時執行。




![Python 指令碼管理器（<em>Python Script Manager</em>）（經典介面）](images/screens67/pythonscripting.png)

*Python 指令碼管理器（<em>Python Script Manager</em>）（經典介面）*



#### Python 直譯器

DWSIM 使用兩種 Python 直譯器：**IronPython** 和 **Python.NET**。

IronPython 是 Python 語言的 .NET 實現，直接嵌入在 DWSIM 中。它附帶與 Python 2.7 相對應的標準庫，但指令碼也可以直接訪問完整的 .NET Framework 類庫（例如用於檔案操作的 System.IO），這通常是更好的選擇。

Python.NET 將 DWSIM 連接到計算機上安裝的 Python。它使用該外部 Python 環境執行指令碼。

除非需要特定的外部 Python 包（例如 NumPy、SciPy、TensorFlow、Matplotlib），而這正是 Python.NET 直譯器存在的主要原因，否則推薦使用 IronPython，因為它的執行速度明顯更快，並且與 DWSIM 的內部物件模型整合得更緊密。

#### IronPython 互動式控制台（經典介面）

IronPython 互動式控制台提供一個 REPL（讀取-求值-輸出循環），用於與流程圖進行即時互動。使用者可以修改物流或單元操作的參數、觸發求解器計算，並以互動方式檢查結果。該控制台在動態模擬中特別有用，因為它允許在積分器執行時修改變數，並立即觀察其對其他流程圖變數的影響。

IronPython 互動式控制台中提供 **[Intellisense](https://en.wikipedia.org/wiki/Intelligent_code_completion#Visual_Studio)**。




![IronPython 互動式控制台（經典介面）](images/screens67/interactiveconsole.png)

*IronPython 互動式控制台（經典介面）*



##### 可用函數







solve()



請求計算流程圖。







save()



將當前流程圖儲存到其當前關聯的檔案中。







apihelp()



在新的瀏覽器視窗中開啟 API 幫助（*API Help*）頁面。

##### 修改物件性質

從控制台訪問流程圖物件時，需去掉物件名稱中的空格和下劃線。例如，要修改名為 *’MSTR-01*’ 的物料物流（*Material Stream*）的溫度值，按如下操作：

    MSTR01.SetTemperature(400)

上述程式碼將 MSTR-01 的溫度設為 400 K。

也可以用指定的單位設定物流變數，例如：

    MSTR01.SetPressure('10 bar')

上述程式碼將 MSTR-01 的壓力設為 10 bar，即 1000000 Pa。

