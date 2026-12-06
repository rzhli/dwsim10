# CAPE-OPEN 子系統

#### 簡介

CAPE-OPEN（Computer-Aided Process Engineering – Open）是一套用於過程建模軟體元件之間互操作的國際介面標準。CAPE-OPEN 建立在 COM（以及歷史上的 CORBA）中介軟體之上，使來自不同供應商的熱力學物性包、單元操作模型和流程圖監控物件能夠組合在同一個模擬中。這些標準是開放的、與平臺無關的，並且可以免費獲取。

DWSIM 支援多項 CAPE-OPEN 功能，包括：

###### 物性包（Thermo Specs 1.0 和 1.1） {#物性包thermo-specs-1.0-和-1.1}

可以將外部 CAPE-OPEN 熱力學平衡和性質計算器用作 DWSIM 中的物性包（*Property Packages*）。整合是透明的，只需將外部物性包的組分和相對映到 DWSIM 內部資料庫中的組分和相即可。




![](images/screens64/Snap0038.png)



###### 單元操作

CAPE-OPEN 單元操作（*CAPE-OPEN Unit Operations*）可以新增到 DWSIM 流程圖中，並像普通的 DWSIM 單元操作一樣與能流和物流相連。DWSIM 還實現了 CAPE-OPEN Reaction 介面，因此可以將 CAPE-OPEN 反應器模型與 DWSIM 一起使用，並照常使用反應管理器（*Reactions Manager*）管理反應。




![](images/screens64/Snap0042.png)



###### 流程圖監控物件

DWSIM 支援 CAPE-OPEN 流程圖監控物件（FMO），例如 USEPA 的 William Barrett 開發的 WAR Add-in：




![](images/screens64/Snap0043.png)



CAPE-OPEN 物性包、CAPE-OPEN 單元操作、DWSIM 物性包和 DWSIM 單元操作可以以任意組合協同工作。例如，可以將 DWSIM 物性包用作 CAPE-OPEN 單元操作的熱力學提供者，同樣也可以將 CAPE-OPEN 物性包用作 DWSIM 單元操作的熱力學提供者。

#### 使用外部元件

##### 物性包

要在 DWSIM 中使用外部 CAPE-OPEN 物性包（*Property Packages*），向流程圖新增一個「CAPE-OPEN」類型的物性包：




![](images/screens64/Snap0051.png)



然後單擊「配置（*Configure*）」來設定物性包。在出現的視窗中，根據所選的 CAPE 版本，選擇一個 Thermo Server 或 Property Package Manager。選擇伺服器後，PP 組合框中應列出該伺服器/提供者的可用物性包以供選擇：




![](images/screens64/Snap0052.png)



選擇物性包後，可以單擊「編輯（*Edit*）」按鈕對其進行編輯。如果剛剛選擇了該物性包，或者修改了它的組分或相，則必須在「化合物/組分對映（*Compound/Component Mapping*）」和「相對映（*Phase Mapping*）」選項卡上將組分和相對映到 DWSIM 中的對應項：




![](images/screens64/Snap0053.png)






![](images/screens64/Snap0054.png)



**注意：**如果 PP 將「Overall」或「Mixture」列為一個相，則不應將其與任何 DWSIM 相關聯。如果 PP 中不存在某個 DWSIM 相，則選擇「Disable」作為其標籤，切勿留空！即使其中一些組分並未被 DWSIM 或物性包使用，DWSIM 和 CAPE-OPEN PP 也應具有完全相同數量的組分。完成組分和相的對映步驟後，單擊「OK」即可開始使用。

##### 單元操作

要向 DWSIM 流程圖新增 CAPE-OPEN 單元操作（*CAPE-OPEN Unit Operations*），將「CAPEOPEN Unit Operation」圖示拖放到流程圖上。隨後會出現一個選擇視窗，在其中選擇要新增的單元操作：




![](images/screens64/Snap0048.png)



新增該單元后，它的工作方式與 DWSIM 單元操作相同。可以編輯它與物流和能流的連接以及參數，並通過屬性編輯器訪問其「編輯」視窗。

**注意：**CAPE-OPEN 單元操作的「物性包」設定不起作用。它通過物流所關聯的物性包進行計算。建議所有連接到 CAPE-OPEN 單元操作的物流都關聯相同的物性包，以確保流程圖計算後所得結果的一致性。

##### 流程圖監控物件

可以通過「外掛（*Plugins*）」選單項訪問 CAPE-OPEN 載入項：




![](images/screens64/Snap0050.png)



#### 其他功能

##### 將 DWSIM 用作 CAPE-OPEN 物性包管理器（Thermo 1.1） {#將-dwsim-用作-cape-open-物性包管理器thermo-1.1}

如果在安裝過程中註冊了 DWSIM 類型，DWSIM 將通過 Thermo 1.1 介面將其物性包公開給相容 CAPE-OPEN 的模擬器（如果模擬器只相容 Thermo 1.0，則無法選擇 DWSIM Thermo Server）。在配置視窗中，可以新增/刪除組分、配置閃蒸設定、設定圖形介面語言，並編輯模型參數和二元交互參數（BIP）。可以在 SourceForge 上下載一個示例，其中 DWSIM 物性包在 COCO/COFE 中用作性質和平衡計算器。




![](images/screens64/Snap0045.png)



##### 在相容 CAPE-OPEN 的模擬器中使用指令碼單元操作

如果在安裝過程中註冊了 DWSIM 類型，自定義單元操作（*Custom Unit Operation*）將以「IronPython Script Unit Operation」的名稱公開給相容 CAPE-OPEN 的模擬器。可以在 SourceForge 上下載一個示例，其中在 COCO/COFE 中使用指令碼單元操作模擬一個簡單的膜分離過程。




![](images/screens64/Snap0056.png)






![](images/screens64/Snap0044.png)



