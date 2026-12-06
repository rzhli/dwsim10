# TEA/LCA 整合

#### 概述

**TEA/LCA 整合**（*TEA/LCA Integration*）擴充套件為 TEA 和 LCA 擴充套件提供統一的設定介面以及求解後的自動執行。 啟用後，每次求解流程圖後都會自動 呼叫 TEA 和/或 LCA 分析，從而無需人工干預即可使所有結果 保持最新。

該整合功能可以從流程圖視窗的**編輯**（*Edit*）選單訪問，選單項為 **TEA/LCA 整合 $\rightarrow$ TEA/LCA 整合設定**（*TEA/LCA Integration* / *TEA/LCA Integration Settings*）。

#### 設定

設定對話方塊分為四個部分：

- **流程圖求解後自動執行**（*Auto-Run After Flowsheet Solve*）：各自獨立的核取方塊，用於 啟用或停用在每次流程圖計算完成後 自動執行 TEA 和 LCA。

- **通用參數**（*Common Parameters*）：TEA 和 LCA 共用的設定： 產品物流選擇、每年執行小時數和碳稅稅率。

- **TEA 參數**（*TEA Parameters*）：折現率、裝置壽命、稅率、 建設期、流動資金比例、折舊年限、殘值、 產品售價和年產量（kg/year）。

- **LCA 參數**（*LCA Parameters*）：功能單位數量、系統邊界、 分配方法、電網結構區域以及排放計入 開關（上游、直接、公用工程）。

所有設定都隨流程圖檔案一起儲存，並在重新開啟流程圖時 自動恢復。

#### 用於最佳化和靈敏度分析的 ExtraProperties {#sec:tealca_extraprops}

啟用自動執行後，每次求解流程圖都會自動更新流程圖 `ExtraProperties` 中所有 TEA 和 LCA 關鍵績效指標（KPI）。這使它們可以在 DWSIM 內建的最佳化和靈敏度分析 工具中用作目標函數 或約束。

###### 寫入 ExtraProperties 的 TEA KPI

啟用 TEA 自動執行後，每次求解後都會更新以下鍵 （完整列表參見 §[程式設計 API](18-tea.md#sec:tea_api)）：







| **鍵**                           | **典型用途**       |
|:---------------------------------|:-------------------|
| `TEA_NPV_USD`                    | 目標函數（最大化） |
| `TEA_IRR`                        | 目標函數（最大化） |
| `TEA_PaybackPeriod_Years`        | 約束（最小化）     |
| `TEA_ROI`                        | 目標函數（最大化） |
| `TEA_ProductionCost_PerKg`       | 目標函數（最小化） |
| `TEA_TotalCapitalInvestment_USD` | 約束（預算限額）   |
| `TEA_AnnualOperatingCosts_USD`   | 約束或靈敏度變數   |
| `TEA_AnnualRevenue_USD`          | 靈敏度變數         |



###### 寫入 ExtraProperties 的 LCA KPI

啟用 LCA 自動執行後，每次求解後都會更新以下鍵 （完整列表參見 §[程式設計 API](19-lca.md#sec:lca_api)）：







| **鍵**           | **典型用途**             |
|:-----------------|:-------------------------|
| `LCA_GWP_PerFU`  | 目標函數（最小化）或約束 |
| `LCA_GWP_Annual` | 約束（排放上限）         |
| `LCA_AP_PerFU`   | 多目標最佳化             |
| `LCA_EP_PerFU`   | 多目標最佳化             |
| `LCA_ADP_PerFU`  | 能效指標                 |



###### 在 DWSIM 最佳化中的用法

在 DWSIM 的靈敏度分析（*Sensitivity Analysis*）或最佳化工具中，可以將這些 `ExtraProperties` 鍵作為目標變數引用。 例如，要在改變反應器溫度的同時使生產成本最小：

1.  在整合設定中啟用 TEA 自動執行。

2.  在 DWSIM 最佳化工具中，將目標設為使 `TEA_ProductionCost_PerKg` 最小。

3.  新增決策變數（例如反應器溫度、壓力）。

4.  每次最佳化迭代都會求解流程圖，從而觸發 TEA 自動執行，在最佳化器讀取 KPI 之前更新它們。

多目標研究可以將 TEA 和 LCA 的 KPI 結合起來：同時使 `TEA_ProductionCost_PerKg` 和 `LCA_GWP_PerFU` 最小，以找到 Pareto 最優設計。

#### TEA–LCA 互操作 {#sec:tea_lca_interop}

當兩個擴充套件都處於活動狀態時，它們會自動互操作：

- TEA 擴充套件從 LCA 結果中讀取 GWP 值，使用使用者指定的 碳價（\$/tonne CO$_2$-eq），在 OPEX 明細中計算一行 「Carbon Tax」。

- TEA 結果摘要中的生態效率指數將 TEA 的 生產成本與 LCA 的全球變暖潛勢結合起來 （參見 §[生態效率指數](18-tea.md#sec:tea_ecoeff)）。

兩個擴充套件都可以獨立工作；只有當兩者都已執行時， 互操作功能才可用。

