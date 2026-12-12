# 技術經濟分析（TEA）

#### 概述

**技術經濟分析**（*Techno-Economic Analysis*，TEA）擴充套件直接在 DWSIM 模擬環境中提供全廠經濟評價。它估算流程圖中所有單元操作的資本成本（CAPEX） 和運營成本（OPEX），然後進行現金流折現（DCF）分析， 計算主要的盈利能力指標：淨現值（NPV）、內部 收益率（IRR）、投資回收期和投資回報率（ROI）。

設備成本估算引擎實現了 Towler & Sinnott  基於關聯式的方法，並採用化學工程裝置成本指數 （CEPCI）進行換算 。關聯式資料庫包含 150 多個 條目，涵蓋壓縮機、換熱器、泵、容器、塔、 反應器和過濾器。

#### 設備成本關聯式 {#sec:tea_correlations}

每個單元操作都與一個已發表的成本關聯式相對應，其 形式為 ：


<a id="eq:tea_cost"></a>

\[
C_{\mathrm{p}}^{0} = a + b\,S^{n}\tag{1}
\]


其中 $C_{\mathrm{p}}^{0}$ 是設備購置成本（以某一基準 年計），$S$ 是能力或尺寸參數，$a$、$b$、$n$ 是 各關聯式特有的常數。

##### 能力參數的提取

能力參數 $S$ 自動從已收斂的 DWSIM 單元操作性質中提取：









對於沒有直接可用面積的加熱器和冷卻器，傳熱 面積由熱負荷估算：


\[
A = \frac{|\Delta Q|}{U \, \Delta T}
\]


其中採用預設的總傳熱係數 $U = 0.3$ kW/(m$^2$ K)。

##### 成本指數校正

設備成本使用 CEPCI  從關聯式的基準年換算到當前 年份：


<a id="eq:cepci"></a>

\[
C_{\mathrm{p}} = C_{\mathrm{p}}^{0} \times
    \frac{\mathrm{CEPCI}_{\mathrm{current}}}{\mathrm{CEPCI}_{\mathrm{base}}}\tag{2}
\]


預設的基準指數為 $\mathrm{CEPCI}_{2010} = 550.8$。地區係數 和材質校正係數可以以乘積形式 應用 。

##### 設備成本覆蓋

每個設備項目都支援一個可選的 *Override Price*（覆蓋價格）。設定後， 覆蓋價格將完全取代基於關聯式的成本：


<a id="eq:effective_price"></a>

\[
C_{\mathrm{effective}} =
  \begin{cases}
    C_{\mathrm{override}} & \text{if override is set,}\\
    C_{\mathrm{base}} \times f_{\mathrm{correction}} & \text{otherwise.}
  \end{cases}\tag{3}
\]


如果有特定設備的供應商報價或目錄價格， 這一功能會很有用。所有後續計算（CAPEX、現金流、NPV） 都使用有效價格。

##### 多項設備 {#sec:tea_multiitem}

某些單元操作包含多臺與成本相關的設備。 該擴充套件不是把它們合併為一個成本條目，而是將它們 分解為 Equipment Mapping 表格中的獨立行，每一行都有自己的 尺寸參數和關聯式。

###### 精餾塔和吸收塔

所有類型的塔（精餾塔、吸收塔、迴流吸收塔、再沸 吸收塔、簡捷塔）最多分解為三個設備項目：







| **項目** | **$S$ 參數** | **單位** | **關聯式** |
|:---------|:---------------|:---------|:-----------|
| 殼體     | 殼體重量       | kg       | 分離器     |
| 冷凝器   | 估算面積       | m$^2$  | 換熱器     |
| 再沸器   | 估算面積       | m$^2$  | 換熱器     |



冷凝器和再沸器的面積由已收斂的熱負荷，採用 典型的總傳熱係數估算 （冷凝器為 $U \cdot \Delta T \approx 15$ kW/m$^2$， 再沸器為 $\approx 10$ kW/m$^2$）。使用者應根據詳細設計計算， 在 Equipment Mapping 表格中修正這些值。熱負荷為零或可忽略的 項目會被自動省略。

###### 空冷器

空冷器分解為兩個項目：







| **項目** | **$S$ 參數** | **單位** | **關聯式** |
|:---------|:---------------|:---------|:-----------|
| 冷卻器   | 熱負荷         | kW       | 空冷器     |
| 風機     | 電功率         | kW       | 壓縮機     |



在 Equipment Mapping 表格中，多項設備的行以括號中的 字尾標識，例如「Distillation Column – DC-001 (Shell)」、 「Distillation Column – DC-001 (Condenser)」。

##### 煉油單元操作 {#sec:tea_refinery}

*Refining Unit Operations* 包中的 11 個簡捷煉油單元操作使用以下關聯式和尺寸 參數進行成本估算：

###### 催化固定床反應器

加氫脫硫裝置（HDS）、加氫裂化裝置（HCR）、催化重整裝置、 異構化裝置和烷基化裝置按*反應器*（*Reactor*） 關聯式估算成本，反應器體積由空速 估算 ：


<a id="eq:reactor_volume"></a>

\[
V_{\mathrm{reactor}} = \frac{\dot V_{\mathrm{feed}}}{\mathrm{LHSV}}\tag{4}
\]


其中 $\dot V_{\mathrm{feed}}$ 是入口體積流量（m$^3$/h）， LHSV 是液時空速（1/h），取自該單元的 配置。如果 $\dot V_{\mathrm{feed}}$ 或 LHSV 不可用，則使用預設值 1 m$^3$。

###### 按處理量換算的大型反應器

FCC 和延遲焦化裝置按*反應器*關聯式估算成本， 以進料質量處理量（kg/h）作為能力參數，這與 工業上對提升管和焦炭塔尺寸的換算方法一致。

###### 胺處理裝置和簡捷 CDU

這些塔類單元按*分離器*（*Separator*） 關聯式，使用估算的殼體重量 (kg) 估算成本。對於胺吸收塔， 塔的體積由入口體積流量按 2 分鐘 停留時間確定；然後殼體重量按 $\sim$<!-- -->2 % 體積分數的鋼計算（$\rho_{\mathrm{steel}} = 7850$ kg/m$^3$）。對於 簡捷 CDU（*Shortcut CDU*），殼體重量近似為 $W \approx 2 \times \dot m_{\mathrm{crude,kg/h}}$，這反映了典型的 工業 CDU 換算資料。

###### Claus 硫回收裝置

按*反應器*關聯式估算成本，以硫產量 （tonne/day）作為能力參數，這與 SRU 供應商報價 與單質硫處理量相關的情況一致。

###### 產品調和器

使用調和總質量處理量，按*儲罐*（*Tank*）關聯式（以*分離器*作為後備） 估算成本。調和器在煉油單元操作中資本密集度最低， 因為它只包含管道、閥門 和一個緩衝罐。

##### 生物單元操作 {#sec:tea_bio}

五個生物/生物技術單元操作（生物反應器、厭氧消化器（*Anaerobic Digester*）、 生物質預處理、細胞破碎（*Cell Lysis*）、沼氣提純裝置（*Biogas Upgrader*））按類 名識別，並分派給專門的生物成本處理程序。這繞過了 `ObjectType` 分支選擇，因為這些生物單元操作繼承自通用的 `Reactor` 或 `UnitOpBaseClass`，而沒有專門的 `ObjectType` 列舉值。

###### 生物反應器

在所有操作模式（Continuous CSTR、Batch、Fed-batch）下， 都按*反應器*關聯式，以*工作 體積*（m$^3$）作為能力參數估算成本。操作模式和動力學模型 （Monod、Contois、Moser、Haldane、UserScript、EnzymaticHydrolysis） 記錄在成本報告的註釋中，但不改變基礎 關聯式。對於 316L 或 符合製藥級 cGMP 的結構，需調整材質係數。

###### 厭氧消化器

按*反應器*關聯式，使用容器體積 （m$^3$）估算成本。模型類型（BlackBox、ADM1Lite、ADM1Full）記錄在 註釋中。其資本密集度通常低於好氧 生物反應器，因為它不需要攪拌槳、氣體分佈器、供氧或滅菌 系統；對於農業/廢水消化器的罐體，使用者可以採用 0.6–0.8 的校正係數。

###### 生物質預處理

按*反應器*關聯式，使用反應器體積 （m$^3$）估算成本。預處理技術（DiluteAcid、SteamExplosion、 Alkaline、Organosolv）記錄在註釋中。對於腐蝕性化學預處理中使用的 耐酸合金（Hastelloy、雙相不鏽鋼），使用者應調整 材質校正係數。

###### 細胞破碎

機械模式（HighPressureHomogenizer、BeadMill）按 *壓縮機*（*Compressor*）關聯式，使用進料質量處理量 （kg/h）估算成本；其他模式（Chemical、Enzymatic、Osmotic、Ultrasound）退回到 *儲罐*關聯式。使用者可以通過校正係數 改進與關聯式的匹配。

###### 沼氣提純裝置

按*分離器*關聯式（吸收/分離 撬裝設備），使用進料質量處理量（kg/h）估算成本。所選技術 （WaterScrubbing、Amine、PSA、MembraneSeparation）記錄在 註釋中；水溶劑系統與膜系統的 材質係數不同。

###### CFB快速熱解

提升管是一個立式圓筒形壓力容器；能力 參數是由使用者提供的直徑和高度計算的提升管內部容積（$V_\mathrm{riser} = \pi (D/2)^2 H$）， 並按*反應器*關聯式估算成本。當供砂模式為 `InternalCharCombustor` 時，有效體積乘以 係數 $1.3$，以涵蓋額外的焦炭燃燒器容器、旋風分離器 和下料管；在 `External` 模式下不進行換算，只對 提升管進行成本估算（外部加熱器/砂循環作為 LCI 中的 OPEX 加熱公用工程計入；參見 §[生物單元操作](19-lca.md#sec:lca_bio)）。

#### 容器尺寸計算 {#sec:tea_vessel}

對於容器、分離器和精餾塔，該擴充套件使用標準的兩相分離器設計 規則  確定 殼體尺寸：

###### 立式容器

允許的氣相速度為 ：


<a id="eq:souders_brown"></a>

\[
u_{\mathrm{v}} = K \sqrt{\frac{\rho_L - \rho_V}{\rho_V}}\tag{5}
\]


其中 $K$ 是 Souders–Brown 常數（立式容器的預設值為 $K = 0.0305$ m/s）。 最小容器直徑由氣相 體積流量得到：


\[
D = \sqrt{\frac{4\,Q_V}{\pi\,u_{\mathrm{v}}}}
\]


液體停留時間（預設 $t_h = 300$ s）決定液位高度：


\[
h_L = \frac{Q_L \times t_h}{\tfrac{1}{4}\pi D^2}
\]


容器總高度包括氣液分離空間和緩衝餘量。

###### 臥式容器

計算過程遵循 Arnold  的方法，液位高度 取直徑的 50 %。

###### 殼體重量

殼體重量由容器尺寸、壁厚（根據 ASME 壓力容器規範）和鋼的密度（$\rho_{\mathrm{steel}} = 7850$ kg/m$^3$）估算：


<a id="eq:shell_weight"></a>

\[
W = \rho_{\mathrm{steel}} \left[
    \pi\,D\,t\,L + 2 \times \tfrac{\pi}{4}D^2 \times t
  \right]\tag{6}
\]


其中 $t$ 是壁厚，$L$ 是切線間長度。

#### 資本成本估算 {#sec:tea_capex}

總資本投資（TCI）採用係數（Lang）法 ， 由設備購置成本逐項累加得到：

##### 直接資本







| **項目**        | **預設值（佔設備成本的 %）** |
|:----------------|:----------------------------:|
| 設備安裝        |             45 %             |
| 管道            |             70 %             |
| 儀表 & 控制     |             20 %             |
| 電氣            |             12 %             |
| 土建 / 結構     |             10 %             |
| 建築物 & 構築物 |             20 %             |
| 保溫 & 塗漆     |             5 %              |





<a id="eq:direct_capital"></a>

\[
C_{\mathrm{DC}} = C_{\mathrm{equip}} \left(1 + \sum_{i} f_{i}^{\mathrm{direct}}\right)\tag{7}
\]


##### 間接資本







| **項目**    | **預設值（佔直接資本的 %）** |
|:------------|:----------------------------:|
| 設計 & 工程 |             25 %             |
| 承包商費用  |             5 %              |
| 不可預見費  |             10 %             |





<a id="eq:tci"></a>

\[
\mathrm{TCI} = C_{\mathrm{DC}} \left(1 + \sum_{j} f_{j}^{\mathrm{indirect}}\right) + C_{\mathrm{WC}}\tag{8}
\]


其中 $C_{\mathrm{WC}}$ 是流動資金（預設為 TCI 的 15 %）。

所有 CAPEX 係數百分比以及絕對值/百分比模式都可以在 資本成本（*Capital cost*）選項卡上編輯。

#### 運營成本估算 {#sec:tea_opex}

年運營成本分為固定成本、可變成本和其他 成本 ：

###### 固定成本

人工、維修（預設為 CAPEX 的 6 %）、保險（1.5 %）、 工廠管理費以及資本費用（折舊 + 利息）。

###### 可變成本

原料成本（由進料物流的質量流量和使用者指定的價格計算）、 公用工程成本（電、蒸汽、冷卻水，由能流的熱負荷計算） 以及廢物處置成本。

###### 總運營成本



<a id="eq:opex"></a>

\[
C_{\mathrm{OPEX}} = C_{\mathrm{fixed}} + C_{\mathrm{variable}} + C_{\mathrm{misc}}\tag{9}
\]


#### 現金流分析 {#sec:tea_cashflow}

該擴充套件在整個裝置壽命期內逐年進行現金流折現 分析 。

##### 淨現值

運營第 $k$ 年的年淨現金流為：


<a id="eq:ncf"></a>

\[
\mathrm{NCF}_k = (R - C_{\mathrm{OPEX}} - D)(1 - t) + D\tag{10}
\]


其中 $R$ 是年收入，$D$ 是年折舊（直線法）， $t$ 是企業所得稅稅率。在建設期內，現金流為 TCI 的負的分攤部分。

NPV 為：


<a id="eq:npv"></a>

\[
\mathrm{NPV} = \sum_{k=0}^{N} \frac{\mathrm{NCF}_k}{(1 + r)^k}\tag{11}
\]


其中 $r$ 是折現率，$N$ 是包括建設期在內的專案 總壽命。

##### 內部收益率

IRR 是使 $\mathrm{NPV} = 0$ 成立的折現率 $r^{*}$：


<a id="eq:irr"></a>

\[
\mathrm{NPV}(r^{*}) = 0\tag{12}
\]


##### 投資回收期

投資回收期是累計未折現現金流 變為正值的最小年份 $k$：


<a id="eq:pbp"></a>

\[
\mathrm{PBP} = \min\left\{k : \sum_{i=0}^{k} \mathrm{NCF}_i \geq 0 \right\}\tag{13}
\]


##### 投資回報率



<a id="eq:roi"></a>

\[
\mathrm{ROI} = \frac{\overline{\mathrm{NCF}}}{\mathrm{TCI}}\tag{14}
\]


其中 $\overline{\mathrm{NCF}}$ 是運營期內的平均年淨現金流。

#### 生產成本

單位產品的生產成本為：


<a id="eq:prod_cost"></a>

\[
c_{\mathrm{prod}} = \frac{C_{\mathrm{OPEX}} + C_{\mathrm{capital\,charge}}}{m_{\mathrm{product}}}\tag{15}
\]


其中 $m_{\mathrm{product}}$ 是年產品質量（kg/year）， $C_{\mathrm{capital\,charge}}$ 包括年化的 CAPEX（資本回收 係數 $\times$ TCI）。

#### 盈虧平衡分析 {#sec:tea_breakeven}

盈虧平衡分析確定使 NPV = 0 的三個臨界閾值：

1.  **盈虧平衡售價**：使專案在裝置壽命期內達到盈虧平衡的 最低產品價格（\$/kg）。

2.  **盈虧平衡產量**：在當前售價下的最低年產量 （kg/year）。

3.  **盈虧平衡 CAPEX**：專案能夠承受並仍然達到 NPV $\geq$ 0 的 最大總資本投資（TCI）。

每個閾值都通過對 NPV 函數進行 100 次迭代的二分法求得。

#### 靈敏度分析 {#sec:tea_sensitivity}

單因素靈敏度分析將七個關鍵參數中的每一個 從其基準值按靈敏度範圍（預設為 $\pm 20\%$）變化，並記錄由此得到的 NPV。 分析的參數為：

- 總資本投資（TCI）

- 年收入

- 年 OPEX

- 折現率

- 稅率

- 裝置壽命（年）

- 每年執行小時數

結果按 NPV 變化幅度 （$|\text{NPV}_{\mathrm{high}} - \text{NPV}_{\mathrm{low}}|$）降序排列，並繪製成龍捲風 圖，變化幅度最大的位於最上方。

#### 蒙特卡洛不確定性分析 {#sec:tea_montecarlo}

蒙特卡羅（*Monte Carlo*）分析對 DCF 分析進行設定次數的隨機迭代 （預設 1000 次）。每次迭代都從對稱三角分佈中獨立抽取 TCI、年收入和 年 OPEX，分佈的上下限是基準值附近的蒙特卡羅 離散範圍（預設為 $\pm 15\%$；基準值為眾數）。 樣本數和離散範圍在視窗的左側面板中設定。輸出結果為：

- NPV 的平均值和標準差

- P10、P50（中位數）和 P90 百分位數

- NPV 為正的機率（%）

- 平均 IRR 和平均投資回收期

- NPV 頻率分佈直方圖（20 個區間）

#### 方案比較 {#sec:tea_scenarios}

使用者可以將當前分析結果儲存為一個命名方案。多個 方案顯示在一個比較表格中，其列包括設備成本、 CAPEX、TCI、OPEX、收入、NPV、IRR、投資回收期、ROI 和生產成本。 這便於快速比較不同的設計方案、參數 變化或工藝配置。

#### 生態效率指數 {#sec:tea_ecoeff}

如果 TEA 和 LCA 都已執行，生態效率指數將 經濟表現（每 kg 的生產成本）與環境影響 （每 kg 的 GWP）結合起來：


<a id="eq:ecoeff"></a>

\[
\text{EEI} = \frac{1}{c_{\mathrm{prod}} \times \text{GWP}_{\mathrm{per\,kg}}}
  \quad [\text{kg}/(\$ \cdot \text{kgCO}_2\text{eq})]\tag{16}
\]


數值越高，表示生態效率越好。該指標顯示在 TEA 視窗的結果摘要中，並要求事先執行 LCA。

#### 使用者介面 {#sec:tea_ui}

在經典介面中，從流程圖視窗的**流程圖分析**（*Flowsheet Analysis*）選單啟動全廠 TEA；在 跨平臺介面中，從**工具**（*Tools*）選單啟動，選單項為**技術經濟分析 $\rightarrow$ 全廠技術經濟分析**（*Techno-Economic Analysis* / *Plant-Wide Techno-Economic Analysis*）。該視窗在兩種 介面中的佈局相同，與 DWSIM 的其他研究工具（例如容器洩壓 工具）的佈局也相同（圖 [1](#fig:tea_window)）：

- **左側面板**：研究的輸入。頂部為**載入算例...**（*Load case...*）和 **儲存算例...**（*Save case...*）；然後是研究資料（名稱、說明、基準日期、 成本指數 CEPCI 或 IPC 及其當前值、貨幣和基準地區）、 經濟參數（折現率、稅率、裝置壽命、建設期和 折舊期、流動資金、殘值、執行小時數）、 產品（售價、年產量、碳稅），以及 靈敏度分析和蒙特卡羅分析的設定；底部為**執行**（*Run*）、**重置對映**（*Reset mapping*）和 **匯出 CSV...**（*Export CSV...*），其下方為狀態列。

- **右側面板**：頂部為結果摘要（資本投資、 資本成本和設備成本、運營成本、收入、NPV、IRR、投資回收期、ROI、 生產成本、三個盈虧平衡值、NPV 為正的機率， 以及在執行 LCA 之後的每 kg GWP 和生態效率指數），在 分隔條下方是下面列出的各個選項卡。

**執行**將流程圖對映並計算所有內容。第一次執行之後， 對右側面板中任一表格的編輯都會立即生效：資本成本和運營成本、 現金流、圖表、摘要和報告都會隨之更新。**執行**會保留在對映選項卡上輸入的價格、 覆蓋值、材質和公用工程選擇以及註釋，並 重新讀取流量和尺寸；**重置對映**會放棄這些編輯，並根據價格資料庫 重新對映流程圖。



<a id="fig:tea_window"></a>
![經典介面中的技術經濟分析（<em>Techno-Economic Analysis</em>）視窗，以甲醇合成示例為例：左側為輸入，右側為結果摘要和設備（<em>Equipment</em>）選項卡。](images/screens_tealca/tea_equipment.png)

*圖 1: 經典介面中的技術經濟分析（<em>Techno-Economic Analysis</em>）視窗，以甲醇合成示例為例：左側為輸入，右側為結果摘要和設備（<em>Equipment</em>）選項卡。*



右側面板的選項卡如下：

- **設備**（*Equipment*）：所有已匹配關聯式的單元操作。每一行 顯示設備類型、尺寸性質、可編輯的尺寸值、單位、 計算得到的基礎價格、可編輯的校正係數、校正後的價格、 可選的覆蓋價格（一個繞過關聯式的固定價格）以及 有效價格。**啟用**（*Active*）用於將某個單元排除在估算之外。多項 設備（塔、空冷器）為每個子項目生成單獨的行（參見 §[多項設備](#sec:tea_multiitem)）。

- **材料**（*Materials*）：進料物流和產品物流及其質量流量和年 成本。每一行包括材料類型（Raw Material 或 Product）、 從成本資料庫中選擇的材料、主要組分、每千克的單價 以及可編輯的校正係數。輸入的價格被視為當前 貨幣價值，因此不對其應用成本指數。

- **實用工具**（*Utilities*）：能流（按 kJ 計價）以及作為公用工程計費的 物流（按 kg 計價），包括公用工程類型、單價、年成本 和校正係數。物流行預設處於未啟用狀態。

- **資本成本**（*Capital cost*）和**運營成本**（*Operating cost*）： §[資本成本估算](#sec:tea_capex) 和 §[運營成本估算](#sec:tea_opex) 中的成本項目。每個係數可以是百分比，也可以是 絕對值（**基準**（*Basis*）列）；**佔比，基於**（*Percentage of*）列 給出其基數，並且合計值隨每次編輯而更新。

- **現金流**（*Cash flow*）：逐年的現金流折現表，以及一張圖表，顯示 每年的淨現金流、累計現金流和累計折現 現金流（圖 [3](#fig:tea_cashflow)）。

- **靈敏度**（*Sensitivity*）：§[靈敏度分析](#sec:tea_sensitivity) 的結果，以表格 和龍捲風圖的形式給出（圖 [4](#fig:tea_tornado)）。

- **蒙特卡羅**（*Monte Carlo*）：§[蒙特卡洛不確定性分析](#sec:tea_montecarlo) 的統計結果以及 NPV 直方圖，圖中標出了 NPV 為零的位置和中位數（圖 [5](#fig:tea_mc)）。

- **場景**（*Scenarios*）：**儲存當前結果**（*Save current results*）以一個名稱儲存主要結果， 以便並排比較不同的設計方案 （§[方案比較](#sec:tea_scenarios)）。

- **報告**（*Report*）：將整個分析彙總為一份文件（指標、設備 成本、材料、公用工程、CAPEX/OPEX 明細、現金流表、靈敏度、 蒙特卡羅摘要和場景），每次修改後都會重新生成。 **複製報告**（*Copy report*）將報告以 Markdown 格式複製到剪貼簿。



<a id="fig:tea_capital"></a>
![資本成本（<em>Capital cost</em>）選項卡：成本系數、其基數以及由此得到的成本。](images/screens_tealca/tea_capital_cost.png)

*圖 2: 資本成本（<em>Capital cost</em>）選項卡：成本系數、其基數以及由此得到的成本。*





<a id="fig:tea_cashflow"></a>
![現金流（<em>Cash flow</em>）選項卡。](images/screens_tealca/tea_cash_flow.png)

*圖 3: 現金流（<em>Cash flow</em>）選項卡。*





<a id="fig:tea_tornado"></a>
![靈敏度（<em>Sensitivity</em>）選項卡中的龍捲風圖。](images/screens_tealca/tea_sensitivity.png)

*圖 4: 靈敏度（<em>Sensitivity</em>）選項卡中的龍捲風圖。*





<a id="fig:tea_mc"></a>
![蒙特卡羅（<em>Monte Carlo</em>）選項卡中的 NPV 分佈。](images/screens_tealca/tea_monte_carlo.png)

*圖 5: 蒙特卡羅（<em>Monte Carlo</em>）選項卡中的 NPV 分佈。*



##### 算例檔案

研究（設定、經濟參數、成本系數以及在對映選項卡上所做的每一處編輯） 儲存在流程圖中，並隨流程圖一起儲存。如果在帶有研究的流程圖上開啟該視窗， 分析會自動執行。**儲存算例...**（*Save case...*） 和**載入算例...**（*Load case...*）將同一研究寫入或讀取為一個 `.dwtea` 檔案， 從而可以將其從一個流程圖帶到另一個流程圖。

##### AI 輔助分析

報告選項卡上的「用 AI 分析」（*Analyze with AI*）按鈕將完整的報告發送給 DWSIM AI 助手，由它針對經濟可行性、成本 驅動因素、靈敏度、最佳化機會、對標以及風險 評估提供專家見解。AI 的回覆即時流式輸出，並附加到 報告中。

##### CSV 匯出

「匯出 CSV...」（*Export CSV...*）按鈕將完整的分析匯出到一個以分號分隔的 檔案中：摘要、設備成本（包括覆蓋價格和有效價格）、原料 和產品、公用工程、資本成本和運營成本項目、現金流表、 靈敏度分析結果和蒙特卡羅（*Monte Carlo*）分析結果。

##### 模擬報告

如果流程圖帶有已儲存的技術經濟研究，並且訂閱級別為 Premium+，結果選單中的報告視窗會提供 **技術經濟分析**（*Techno-Economic Analysis*）一節。該節寫出經濟指標， 設備、材料和公用工程表，資本成本和運營成本， 現金流折現及其圖表，靈敏度分析以及淨現值的 蒙特卡羅（*Monte Carlo*）分佈。該節的選項可以省略 不需要的部分。該節根據已儲存的算例重新計算研究， 並且不會改變流程圖。

##### 跨平臺介面

跨平臺介面具有相同的視窗、輸入、選項卡和圖表 （圖 [6](#fig:tea_av)）。它的報告選項卡以 Markdown 文本顯示報告。



<a id="fig:tea_av"></a>
![跨平臺介面中的技術經濟分析（<em>Techno-Economic Analysis</em>）視窗。](images/screens_tealca/av_tea_capital_cost.png)

*圖 6: 跨平臺介面中的技術經濟分析（<em>Techno-Economic Analysis</em>）視窗。*



#### ExtraProperties 鍵

每臺設備的結果儲存在各單元操作的 `ExtraProperties` 中，使用以下鍵（其中 `{Tag}` 是 該單元操作的圖形標籤）：







| **鍵**                     | **說明**                       |
|:---------------------------|:-------------------------------|
| `TEA_{Tag}_Price_USD`      | 經 CEPCI 校正的購置成本（USD） |
| `TEA_{Tag}_BasePrice_USD`  | 基準年的購置成本（USD）        |
| `TEA_{Tag}_EquipmentType`  | 所匹配的關聯式名稱             |
| `TEA_{Tag}_CapacityParam`  | 提取的能力值                   |
| `TEA_{Tag}_CapacityUnit`   | 能力單位（kW、m$^2$、kg 等） |
| `TEA_{Tag}_MarkdownReport` | 單臺設備的成本明細（Markdown） |



###### 全廠結果

執行全廠分析或 API 時，以下鍵儲存在 *流程圖級別*的 `ExtraProperties` 中：









#### 程式設計 API {#sec:tea_api}

靜態類 `TEAApi` 提供一個程式設計介面，用於從程式碼 （例如 IronPython 指令碼、自動化工作流程或外部應用程式） 執行完整的技術經濟分析。

##### 基本用法

    using DWSIM.Extensions.TechnoEconomicAnalysis;

    // Run TEA with default settings
    TEAApiResult result = TEAApi.Analyze(flowsheet);

    // Access key indicators
    double npv = result.NPVUSD;
    double irr = result.IRR;
    double payback = result.PaybackPeriodYears;
    double roi = result.ROI;
    double costPerKg = result.ProductionCostPerKg;

    // Access CAPEX/OPEX
    double capex = result.TotalCapitalInvestmentUSD;
    double opex = result.AnnualOperatingCostsUSD;
    double revenue = result.AnnualRevenueUSD;

    // Get the full Markdown report
    string report = result.MarkdownReport;

##### 自定義設定

    var settings = new TEASettings
    {
        DiscountRate = 0.10,
        PlantLifeYears = 25,
        TaxRate = 0.25,
        OperatingHoursPerYear = 8000
    };
    TEAApiResult result = TEAApi.Analyze(flowsheet, settings);

##### 結果結構

`TEAApiResult` 類包含：

- **關鍵指標**：`NPVUSD`、`IRR`、 `PaybackPeriodYears`、`ROI`、`ProductionCostPerKg`、 `ProductionCostPerTonne`。

- **CAPEX 明細**：`TotalEquipmentCostUSD`、 `TotalDirectCapitalUSD`、`TotalIndirectCapitalUSD`、 `TotalCapitalCostUSD`、`WorkingCapitalUSD`、 `TotalCapitalInvestmentUSD`。

- **OPEX 明細**：`AnnualFixedCostsUSD`、 `AnnualVariableCostsUSD`、`AnnualMiscCostsUSD`、 `AnnualOperatingCostsUSD`、`AnnualRevenueUSD`。

- **詳細列表**：`Equipment`、`Materials`、 `Utilities`、`CashFlow`。

- **報告**：`MarkdownReport`，即 Markdown 格式的 完整分析。

API 會自動將所有結果儲存在流程圖的 `ExtraProperties` 中（見上表），使其可供 其他擴充套件、指令碼和 DWSIM AI 助手訪問。

