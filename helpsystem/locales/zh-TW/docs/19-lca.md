# 生命週期評價（LCA）

#### 概述

**生命週期評價**（*Life Cycle Assessment*，LCA）擴充套件按照 ISO 14040/14044 框架  對化工過程進行環境 影響評價。它根據已收斂的 DWSIM 流程圖自動建立生命 週期清單（LCI），應用 CML 2001 基線中點特徵化方法 ，並 將結果歸一化到使用者定義的功能單位。

#### LCA 方法 {#sec:lca_method}

ISO 14040 的四階段框架按如下方式實現：

##### 階段 1：目標與範圍的確定

在 LCA 視窗的左側面板中配置：

- **功能單位**：使用者選擇一個產品物流和數量 （預設：最大產品物流的 1 kg）。

- **系統邊界**（*System boundary*）：從搖籃到大門（包括上游原料 生產）或從大門到大門（僅限廠內過程）。

- **分配**（*Allocation*）：對於多產品系統，可按質量、經濟價值或 能量進行分配。

- **電網結構**（*Electricity grid mix*）：可從 20 個國家/地區 的配置中選擇。

##### 階段 2：生命週期清單（LCI）

清單根據流程圖的拓撲結構自動建立。識別以下 流量類型：









沒有能量負荷的單元操作（閥門、混合器、分流器、固體/組分 分離器、孔板、產品調和器等）會被自動跳過。

###### 組分匹配

每個進料物流中的組分都與內建的排放因子資料庫 （約 50 種常見的過程化學品）進行匹配，以 CAS 號作為主 鍵，以組分名稱作為後備。排放因子表示每生產一千克物質 從搖籃到大門的影響，資料來源於 ecoinvent 3.9  和 GREET 2023 。

###### 公用工程排放

根據 IEA 資料 ，提供了 20 個國家/地區電網結構的電力排放因子。 加熱排放假定採用熱效率為 85 % 的天然氣 工業鍋爐 （$0.217$ kg CO$_2$-eq/kWh$_{\mathrm{th}}$，包括上游影響）。 冷卻排放由機械通風冷卻塔的耗電量 推算（$\sim$<!-- -->0.02 kWh$_e$/kWh$_{\mathrm{th}}$）。

###### 煉油單元操作 {#sec:lca_refinery}

*Refining Unit Operations* 包中的 11 個簡捷煉油單元操作會排放或消耗公用工程， 這些在建立清單時被自動計入：

- **氫氣消耗單元**：HDS 和加氫裂化裝置 通過 `Results.H2Consumption­KgPerS` 報告氫氣消耗量。 該消耗量作為 CAS 號為 1333-74-0 的*原料*清單項目加入，從而 可以將工業 H$_2$ 生產從搖籃到大門的環境負荷 歸入這些單元。

- **帶加熱爐的吸熱反應器**：催化 重整裝置、異構化裝置和延遲焦化裝置通過 `Results.HeaterDuty` 報告進料加熱爐的 熱負荷。該熱負荷作為*加熱* 清單項目加入，並使用天然氣鍋爐排放因子。

- **FCC 再生器的直接排放**：流化催化 裂化裝置在再生催化劑上燒焦。CO$_2$ 排放 由 $m_{\mathrm{coke}} \times 0.85 \times (44/12)$ 計算（假定 焦炭的碳含量為 $\sim$<!-- -->85 wt %），SO$_2$ 排放由 $m_{\mathrm{coke}} \times w_{\mathrm{S,coke}} \times (64/32)$ 計算。二者 都標記為 *DirectEmission* 項目。

- **Claus SRU 尾氣**：假定進料中未回收部分的 H$_2$S 送火炬燃燒，生成 SO$_2$。尾氣中的 SO$_2$ 按 $m_{\mathrm{H_2S}}(1 - \eta_{\mathrm{rec}}) \times (64/34)$ 計算。

- **烷基化裝置和加氫裂化裝置的冷卻**：放熱 反應的熱負荷被視為冷卻公用工程需求（採用機械通風 冷卻塔排放因子）。

- **胺液循環泵**：電力需求按 `Results.AmineCirculationLPerS` 報告的胺液流量估算， 每 L/s 約 $\sim$<!-- -->2 kW。

- **簡捷 CDU 原油加熱爐**：加熱爐熱負荷 近似取每 kg 原油進料 $\sim$<!-- -->300 kJ（典型的常壓 蒸餾熱需求），並作為加熱公用工程項目處理。

- **無源單元**：產品調和器不貢獻能量或 排放，因此被跳過。

###### 考慮 PNA 的清單靈敏度

上述氫氣、焦炭和加熱爐清單項目由 煉油模組的結果計算，因此會繼承 PNA 對基礎收率的 任何調節（參見煉油單元操作一章中的 *PNA-Aware Yield Modulation* 小節）。具體而言，在處理量相同時，與石蠟基進料相比，富含芳烴的 加氫裂化或 HDS 進料會增大 `H2ConsumptionKgPerS`，從而增大 原料 H$_2$ 負荷；富含芳烴的焦化或 FCC 進料會提高焦炭收率以及 相應的再生器或焦炭處理排放。不需要任何額外的 配置：每次執行時，LCA 清單都會根據每個模組當前的 `Results` 重新建立。

###### 生物單元操作 {#sec:lca_bio}

六個生物/生物技術單元操作按類名識別 （與 `ObjectType` 無關，因為它們繼承自通用的反應器 / 單元操作基類），並分派給專門的生物處理程序。它們的 排放和公用工程需求按如下方式計入：

- **生物反應器**（*BioReactor*）：淨熱負荷 `Result_Q_duty_kW`（由代謝熱平衡 和熱模式計算）根據其符號作為*加熱*或*冷卻*（*Cooling*） 項目加入。對於好氧發酵，這通常是 冷卻，因為代謝氧化是放熱的 （$\sim$<!-- -->450 kJ/mol O$_2$）。攪拌/通氣電力按 每 m$^3$ 工作體積 $\sim$<!-- -->1 kW 估算（標準攪拌罐生物反應器的 設計基準）。

- **厭氧消化器**（*Anaerobic Digester*）：維持 中溫（$\sim$<!-- -->35 °C）或高溫（$\sim$<!-- -->55 °C） 操作溫度所需的加熱熱負荷取自 `Result_Q_duty_kW`。 生物源 CO$_2$ 輸出（`Result_CO2_kgs`）標記為 CAS 號為 124-38-9 的 *DirectEmission*；按照 ISO 14067，生物源特徵化 因子通常為零，但為了透明起見，仍列出該流。 攪拌電力按 $\sim$<!-- -->0.2 kW/m$^3$ 估算。

- **生物質預處理**：加熱熱負荷通過與技術有關的比能 隨進料質量流量變化（DiluteAcid 500 kJ/kg，SteamExplosion 1500 kJ/kg，Alkaline 300 kJ/kg，Organosolv 800 kJ/kg）。化學品消耗作為*原料* 輸入加入，並採用其上游從搖籃到大門的排放因子：DiluteAcid 為 1 wt % H$_2$SO$_4$（CAS 7664-93-9），Alkaline 為 2 wt % NaOH （CAS 1310-73-2），Organosolv 為 0.5 kg/kg 乙醇的 5 % 補充量（CAS 64-17-5）。

- **細胞破碎**（*Cell Lysis*）：電力取決於技術： 高壓均質機使用 $0.0005 \times\mathrm{passes}\times
      p_{\mathrm{MPa}}$ kWh/kg（在 2 次通過 和 80 MPa 下約為 $\sim$<!-- -->0.08 kWh/kg）；珠磨機為 $\sim$<!-- -->0.1 kWh/kg；超音波使用 按流量直接換算的 `Ultrasound_PowerDensity_WmL`； 化學/酶解/滲透模式的直接能耗可以忽略。

- **沼氣提純裝置**（*Biogas Upgrader*）：電力和 熱量取決於技術（每 kg 原料沼氣）：

  - *WaterScrubbing*：0.25 kWh$_e$/kg，不需要熱量。

  - *Amine*：0.15 kWh$_e$/kg + 0.6 kWh$_{\mathrm{th}}$/kg （再生器）。

  - *PSA*：0.30 kWh$_e$/kg。

  - *MembraneSeparation*：0.20 kWh$_e$/kg。

  CH$_4$ 逃逸（取自 `CH4LossFraction`）作為 CAS 號為 74-82-8 的 *DirectEmission* 加入，以計入其 GWP$_{100}$ = 28 的 影響，這是沼氣提純 LCA 中的關鍵熱點。

- **CFB快速熱解**（*CFB Fast Pyrolysis*）：LCI 按供砂 模式（`SandMode`）劃分：

  - *External*（外部）模式：淨熱解熱負荷 `Result_PyrolysisDuty_kW` 由外部 熱源（天然氣鍋爐或高溫公用工程 砂）提供，並作為*加熱*項目加入。

  - *InternalCharCombustor* 模式：反應器 自熱執行：焦炭在原位燃燒，使熱砂再生。 不消耗外部熱量，但燃燒會產生 生物源 CO$_2$ 直接排放，估算為 $m_{\mathrm{CO_2}} = 3.12 \, m_{\mathrm{char}}$（由 $m_{\mathrm{char}} = m_{\mathrm{biomass}} \times
            w_{\mathrm{char,yield}}$ 得到，假定焦炭中碳含量為 $\sim$<!-- -->85 %， 並完全轉化為 CO$_2$）。按照 ISO 14067，生物源 CO$_2$ 的 特徵化因子為 0，但為了透明起見，仍將其列出。

  兩種模式共有的項目包括：用於 流化 N$_2$ 物流的載氣鼓風機電力（每 kg 生物質進料 $\sim$<!-- -->0.05 kWh），以及 氣力提砂電力（每 kg 循環砂 $\sim$<!-- -->0.02 kWh， 使用 `Result_SandCirculation_kgps`）。該 反應器也受防止重複計算措施的保護。

為了防止重複計算，清單構建器中的反應器出口排放掃描程式 會跳過類名與生物單元 操作相匹配的任何物件；它們的排放已在上面明確計入。

##### 階段 3：生命週期影響評價（LCIA）

LCIA 採用 CML 2001 基線中點方法 。 對於每個影響類別 $j$，總影響按下式計算：


<a id="eq:lcia"></a>

\[
I_j = \sum_{i} m_i \times \mathrm{CF}_{i,j}\tag{1}
\]


其中 $m_i$ 是物質 $i$ 的年質量（kg/year）， $\mathrm{CF}_{i,j}$ 是物質 $i$ 在影響類別 $j$ 中的 特徵化因子。

七個影響類別為：







| **類別** | **縮寫** | **單位** | **參考物質** |
|:---|:---|:---|:---|
| 全球變暖潛勢 | GWP$_{100}$ | kg CO$_2$-eq | CO$_2$（$\mathrm{CF}=1$） |
| 酸化潛勢 | AP | kg SO$_2$-eq | SO$_2$（$\mathrm{CF}=1$） |
| 富營養化潛勢 | EP | kg PO$_4$-eq | PO$_4^{3-}$ |
| 臭氧消耗潛勢 | ODP | kg CFC-11-eq | CFC-11（$\mathrm{CF}=1$） |
| 光化學臭氧生成 | POCP | kg C$_2$H$_4$-eq | 乙烯（$\mathrm{CF}=1$） |
| 人體毒性潛勢 | HTP | kg DCB-eq | 1,4-二氯苯 |
| 非生物資源消耗（化石燃料） | ADP$_{\mathrm{fossil}}$ | MJ | 化石燃料能量 |



###### 全球變暖潛勢

GWP$_{100}$ 值採用 IPCC AR5  的資料： CO$_2 = 1$，CH$_4 = 28$，N$_2$O $= 265$，CFC-11 $= 4660$，CFC-12 $= 10200$， HCFC-22 $= 1760$，CO $= 1.57$。

###### 歸一化到功能單位

年總影響按下式歸一化到功能單位：


<a id="eq:norm"></a>

\[
I_j^{\mathrm{FU}} = I_j \times \frac{m_{\mathrm{FU}}}{m_{\mathrm{product,annual}}}\tag{2}
\]


其中 $m_{\mathrm{FU}}$ 是功能單位的質量（例如 1 kg）， $m_{\mathrm{product,annual}}$ 是年總產量。

##### 階段 4：解釋

全廠評價視窗提供：

- **貢獻分析**：按單元操作對所有 影響類別（GWP、AP、EP、ADP）進行分解，給出貢獻百分比，並 識別主導類別。

- **熱點識別**：針對*每個*影響類別，自動突出顯示貢獻最大的 前 3 個單元。

- **對電網結構的靈敏度**：使用者可以更改電網 區域並重新執行，以評估其對結果的影響。

- **AI 輔助解釋**：由 LLM 生成對結果的專家分析， 並給出改進建議。

#### 歸一化與加權 {#sec:lca_normweight}

特徵化後的影響可以歸一化，並彙總為單一得分。

###### 歸一化

歸一化影響按下式計算：


<a id="eq:lca_norm"></a>

\[
I_j^{\mathrm{norm}} = \frac{I_j^{\mathrm{FU}}}{R_j}\tag{3}
\]


其中 $R_j$ 是影響類別 $j$ 的 CML 2001 世界參考值 （世界總量，2000 年）：







| **類別** | **參考值**              | **單位**               |
|:---------|:------------------------|:-----------------------|
| GWP      | $4.22 \times 10^{13}$ | kgCO$_2$-eq/yr       |
| AP       | $2.39 \times 10^{11}$ | kgSO$_2$-eq/yr       |
| EP       | $1.58 \times 10^{11}$ | kgPO$_4$-eq/yr       |
| ODP      | $2.27 \times 10^{8}$  | kgCFC-11-eq/yr         |
| POCP     | $3.68 \times 10^{10}$ | kgC$_2$H$_4$-eq/yr |
| HTP      | $2.58 \times 10^{12}$ | kgDCB-eq/yr            |
| ADP      | $3.80 \times 10^{14}$ | MJ/yr                  |



###### 加權

加權單一得分為：


<a id="eq:lca_single"></a>

\[
S = \sum_j I_j^{\mathrm{norm}} \times \frac{w_j}{100}\tag{4}
\]


其中 $w_j$ 是使用者為類別 $j$ 指定的權重（%）。預設 權重為：GWP = 30，HTP = 20，AP/EP/ODP/POCP/ADP = 各 10。 權重可以在歸一化與加權（*Normalization and weighting*）選項卡上編輯，並隨 研究一起儲存，**預設權重**（*Default weights*）可以恢復預設值。

#### 系統邊界 {#sec:lca_boundary}

有兩種邊界選項可用 ：

###### 從搖籃到大門

包括生產所有原料的環境負荷（來自排放因子資料庫的上游 影響）以及廠內過程的影響 （公用工程、直接排放）。

###### 從大門到大門

只包括廠內過程的影響。上游原料的影響 不計入；原料流仍列在清單中，用於質量平衡， 但其環境負荷為零。

#### 特徵化因子資料庫

內建的特徵化因子資料庫包含 15 種常見直接排放物質（排放到空氣 介質）的 CML 2001 基線 中點因子。主要條目包括：







| **物質** | **GWP** | **AP** | **EP** | **ODP** | **POCP** |
|:---------|:-------:|:------:|:------:|:-------:|:--------:|
| CO$_2$ |   1.0   |   —    |   —    |    —    |  0.006   |
| CH$_4$ |   28    |   —    |   —    |    —    |  0.006   |
| N$_2$O |   265   |   —    |   —    |  0.017  |    —     |
| SO$_2$ |    —    |  1.0   |   —    |    —    |  0.048   |
| NO$_x$ |    —    |  0.7   |  0.13  |    —    |  0.028   |
| NH$_3$ |    —    |  1.88  |  0.35  |    —    |    —     |



#### 電網電力結構資料庫

根據 IEA 和各國電網資料 ，提供了 20 個區域的碳強度值（kg CO$_2$-eq/kWh）：







| **區域** | **kg CO$_2$/kWh** | **區域** | **kg CO$_2$/kWh** |
|:---------|:-------------------:|:---------|:-------------------:|
| 世界平均 |        0.475        | 法國     |        0.052        |
| 美國     |        0.386        | 英國     |        0.193        |
| 歐盟     |        0.231        | 挪威     |        0.017        |
| 中國     |        0.555        | 瑞典     |        0.013        |
| 印度     |        0.708        | 巴西     |        0.074        |



#### 使用者介面 {#sec:lca_ui}

在經典介面中，從流程圖視窗的**流程圖分析**（*Flowsheet Analysis*）選單啟動全廠 LCA；在 跨平臺介面中，從**工具**（*Tools*）選單啟動，選單項為**生命週期評價 $\rightarrow$ 全廠生命週期評價**（*Life Cycle Assessment* / *Plant-Wide Life Cycle Assessment*）。該視窗採用與 TEA 視窗相同的佈局 （§[使用者介面](18-tea.md#sec:tea_ui)）：

- **左側面板**：頂部為**載入算例...**（*Load case...*）和**儲存算例...**（*Save case...*）； 然後是研究名稱和說明、產品物流（或自動檢測到的主產品）、 功能單位數量、系統邊界（從搖籃到大門或從大門到大門）、 分配方法、電網結構區域、每年執行小時數、 碳稅稅率以及計入開關（上游、直接、公用工程排放）； 底部為**執行**（*Run*）和**匯出 CSV...**（*Export CSV...*），其下方的狀態列 顯示功能單位和年產量。

- **右側面板**：頂部為按功能單位和按年計的七個影響類別 以及單一得分；在分隔條下方是下面列出的各個選項卡。

<!-- -->

- **清單**（*Inventory*）：穿過邊界的所有物流和能流， 包括流量、年用量、來源單元操作以及是否匹配到排放 因子，並給出每類流的數量。

- **貢獻**（*Contribution*）：各單元操作在全部七個類別中的影響， 包括在圖表上方所選類別中的份額以及主導 類別。圖表顯示貢獻最大的十二個單元，並將其餘部分合併為 一個條形（圖 [1](#fig:lca_contribution)）。

- **關鍵熱點**（*Hotspots*）：每個影響類別中貢獻最大的前 3 個單元。

- **歸一化與加權**（*Normalization and weighting*）：使用 CML 2001 世界 參考值得到的歸一化得分，每個類別的權重均可編輯，並給出彙總的單一得分 （參見 §[歸一化與加權](#sec:lca_normweight)）。編輯權重後得分會立即更新； **預設權重**（*Default weights*）恢復預設值。

- **報告**（*Report*）：將整個評價彙總為一份文件（影響結果、 貢獻分析、各類別的熱點、完整的生命週期清單以及 歸一化/加權結果）。**複製報告**（*Copy report*）將報告以 Markdown 格式 複製到剪貼簿。



<a id="fig:lca_contribution"></a>
![經典介面中的生命週期評價（<em>Life Cycle Assessment</em>）視窗：上方為每功能單位的影響，下方為貢獻（<em>Contribution</em>）選項卡。](images/screens_tealca/lca_contribution.png)

*圖 1: 經典介面中的生命週期評價（<em>Life Cycle Assessment</em>）視窗：上方為每功能單位的影響，下方為貢獻（<em>Contribution</em>）選項卡。*





<a id="fig:lca_norm"></a>
![歸一化與加權（<em>Normalization and weighting</em>）選項卡。](images/screens_tealca/lca_normalization_and_weighting.png)

*圖 2: 歸一化與加權（<em>Normalization and weighting</em>）選項卡。*



##### 算例檔案

研究（名稱、說明、設定和權重）儲存在流程圖中，並隨流程圖 一起儲存；如果在帶有研究的流程圖上開啟該視窗， 評價會自動執行。**儲存算例...**（*Save case...*）和**載入算例...**（*Load case...*）將同一研究寫入或 讀取為一個 `.dwlca` 檔案。

##### AI 輔助分析

報告選項卡上的「用 AI 分析」（*Analyze with AI*）按鈕將完整的報告發送給 DWSIM AI 助手，由它針對主要的環境熱點、 改進機會、與典型值的對標、資料質量 評估以及按優先順序排列的建議提供專家見解。AI 的回覆即時 流式輸出，並附加到報告中。

##### CSV 匯出

「匯出 CSV...」（*Export CSV...*）按鈕將完整的分析匯出到一個以分號分隔的 檔案中，其中包含影響結果、生命週期清單、單元操作 分解以及歸一化與加權表。

##### 模擬報告

如果流程圖帶有已儲存的生命週期評價，並且訂閱級別為 Premium+，結果選單中的報告視窗會提供 **生命週期評價**（*Life Cycle Assessment*）一節。該節寫出按功能 單位和按年計的影響類別、各單元操作對所選類別的 貢獻及其圖表、熱點、生命週期清單以及 歸一化與加權結果。該節的選項可以省略不需要的 部分。該節根據已儲存的算例重新計算評價， 並且不會改變流程圖。

##### 跨平臺介面

跨平臺介面具有相同的視窗、輸入、選項卡和圖表 （圖 [3](#fig:lca_av)）。它的報告選項卡以 Markdown 文本顯示報告。



<a id="fig:lca_av"></a>
![跨平臺介面中的生命週期評價（<em>Life Cycle Assessment</em>）視窗。](images/screens_tealca/av_lca_contribution.png)

*圖 3: 跨平臺介面中的生命週期評價（<em>Life Cycle Assessment</em>）視窗。*



#### ExtraProperties 鍵

每臺設備的 LCA 結果儲存在各單元操作的 `ExtraProperties` 中，使用以下鍵：







| **鍵**                       | **說明**                                  |
|:-----------------------------|:------------------------------------------|
| `LCA_{Tag}_GWP_kgCO2eq`      | 全球變暖潛勢（kg CO$_2$-eq/yr）         |
| `LCA_{Tag}_AP_kgSO2eq`       | 酸化潛勢（kg SO$_2$-eq/yr）             |
| `LCA_{Tag}_EP_kgPO4eq`       | 富營養化潛勢（kg PO$_4$-eq/yr）         |
| `LCA_{Tag}_ODP_kgCFC11eq`    | 臭氧消耗潛勢（kg CFC-11-eq/yr）           |
| `LCA_{Tag}_POCP_kgC2H4eq`    | 光化學臭氧生成（kg C$_2$H$_4$-eq/yr） |
| `LCA_{Tag}_HTP_kgDCBeq`      | 人體毒性潛勢（kg DCB-eq/yr）              |
| `LCA_{Tag}_ADP_MJ`           | 非生物資源消耗，化石（MJ/yr）             |
| `LCA_{Tag}_DominantCategory` | 主導影響類別的名稱                        |
| `LCA_{Tag}_MarkdownReport`   | 單臺設備的影響報告（Markdown）            |



###### 全廠結果

執行全廠分析或 API 時，以下鍵儲存在 *流程圖級別*的 `ExtraProperties` 中：









#### 程式設計 API {#sec:lca_api}

靜態類 `LCAApi` 提供一個程式設計介面，用於從程式碼 執行完整的生命週期評價。

##### 基本用法

    using DWSIM.Extensions.LifeCycleAssessment;

    // Run LCA with default settings
    LCAApiResult result = LCAApi.Analyze(flowsheet);

    // Access key impacts (per functional unit)
    double gwp = result.GWP;   // kg CO2-eq per FU
    double ap  = result.AP;    // kg SO2-eq per FU
    double ep  = result.EP;    // kg PO4-eq per FU

    // Access annual totals
    double gwpAnnual = result.GWP_Annual;

    // Identify hotspots
    foreach (string hotspot in result.Hotspots)
        Console.WriteLine($"Hotspot: {hotspot}");

    // Get the full Markdown report
    string report = result.MarkdownReport;

##### 自定義設定

    var settings = new LCASettings
    {
        SystemBoundary = SystemBoundaryType.CradleToGate,
        ElectricityGridRegion = "European Union",
        OperatingHoursPerYear = 8000,
        IncludeUpstreamEmissions = true,
        IncludeDirectEmissions = true,
        IncludeUtilityEmissions = true
    };
    LCAApiResult result = LCAApi.Analyze(flowsheet, settings);

##### 結果結構

`LCAApiResult` 類包含：

- **範圍**：`FunctionalUnit`（說明字串）、 `AnnualProductionFU`（以功能單位計的年產量）。

- **每功能單位的影響**：`GWP`、`AP`、`EP`、 `ODP`、`POCP`、`HTP`、`ADP`。

- **年影響**：`GWP_Annual`、`AP_Annual`、 `EP_Annual`、`ODP_Annual`、`POCP_Annual`、 `HTP_Annual`、`ADP_Annual`。

- **詳細分解**：`Impacts`、`Contributions`、 `Hotspots`（貢獻最大的前 3 個單元的名稱）。

- **清單**：`InventorySummary`（按流類型統計的數量） 和 `Inventory`（清單項目的完整列表）。

- **報告**：`MarkdownReport`，即 Markdown 格式的 完整分析。

API 會自動將所有結果儲存在流程圖的 `ExtraProperties` 中（見上表），使其可供 其他擴充套件、指令碼和 DWSIM AI 助手訪問。

