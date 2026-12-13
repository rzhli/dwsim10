# 預先危險性分析 (PrHA)

#### 概述

預先危險性分析（PrHA，在巴西稱為 APR）要回答以下問題：裝置中儲存了什麼， 它如何洩漏出來，以及洩漏發生時周圍的人員、 建築物和設備會受到什麼影響。其工作表的每一行都是一個事故假設：某一設備項 發生給定尺寸的洩漏，並列出其原因、操作人員如何發現、其後果、 頻率、嚴重度以及二者組合得到的風險。CCPS 導則 \[1\] 介紹了該方法。

PrHA 小組通常憑經驗填寫後果和頻率。 DWSIM 的 PrHA 則根據流程圖計算它們。它從模擬中獲取每個容器和管線的存量和 操作條件，在其上開設標準孔徑，執行洩放模型和影響模型，並根據 結果編寫工作表。當流程圖帶有 3D 裝置模型時， DWSIM 知道每個設備項的位置，因此還能指出某一影響會波及哪些建築物、 哪些區域屬於危險區域、消防水能否到達每個設備項， 以及人員能否步行撤離。3D 視窗會在裝置上顯示上述每一項 結果。DWSIM 提出的所有內容都只是草稿：小組要審閱 工作表，修改不同意的內容，並對建議進行排序。

PrHA 是 DWSIM Patreon 2 級（Premium）的一部分，在經典介面和跨平臺介面中 都可以使用。訂閱生效後，**過程安全**（*Process Safety*）選單中會出現 **預先危險性分析 (PrHA)**（*Preliminary Hazard Analysis (PrHA)*）條目。一個流程圖包含一個 PrHA，它儲存在 模擬檔案中。每當團隊修改 PrHA 時，DWSIM 都會將其儲存在流程圖中，頂部的 **儲存**（*Save*）則可以按需執行同樣的操作；但仍然必須儲存模擬 檔案才能保留它。視窗以及 DWSIM 在研究中寫入的文字（危險、原因、影響和 建議）都跟隨介面的語言。

#### 視窗

頂部的按鈕有 **建立物料清單**（*Build the inventory*）、**儲存**（*Save*）和 **匯出到 Excel...**（*Export to Excel...*），旁邊的 **提示**（*Hints*）按鈕用於顯示 和隱藏選項卡右側的提示面板 （見第 [提示與審查](#sec:pha_hints) 節）。視窗底部的灰色行說明研究的進展：設備項、事故假設，以及採納建議之後 每個風險類別中有多少事故假設。選項卡按照工作順序分為六組 （表 [1](#tab:pha_tabs)）。當本節提到某個選項卡時，該選項卡 位於其所屬的組中。



<a id="tab:pha_tabs"></a>



| **組** | **選項卡** | **內容** |
|:---|:---|:---|
| 裝置 | 清單、區域、化合物資料 | 裝置中有什麼以及在哪裡 |
| 洩放與影響 | 洩放、影響、建築物 | 什麼可能洩漏、其影響能到達多遠以及會到達哪些建築物 |
| 佈局 | 總平面佈置圖、危險區域、建築物選址、消防覆蓋、逃生路線、風險圖 | 取決於設備和建築物位置的各項研究，以及裝置的風險圖 |
| 風險 | PrHA 工作表、風險矩陣、風險等值線 | 帶有頻率、嚴重度和風險的事故假設，以及裝置的個人風險和社會風險 |
| 職業健康 | 工作點和組、噪聲、化學品、熱、手動閥門、高處作業、風險清單 | 在裝置中工作的人員的每日暴露 |
| 設定 |  | 研究的假設條件 |

表 1: PrHA 視窗的選項卡分組。



當視窗中某個表格的寬度超過可用空間時，該表格會橫向 滾動，並保持其列標題完整顯示。如果螢幕寬度小於 1400 畫素，視窗開啟時會隱藏提示面板，以便 表格佔用全部寬度。

#### 清單、區域和化合物資料

視窗開啟時顯示 **清單**（*Inventory*）選項卡。如果是新建的研究，單擊 **建立物料清單**（*Build the inventory*）：DWSIM 讀取流程圖，將其拆分為設備項， 並執行研究的所有模型。底部的狀態行顯示 清單的建立時間。每當流程圖或 3D 場地發生變化時，都要再次單擊該按鈕，以便 PrHA 採用新的條件。

表格中每個設備項佔一行。一個容器是一個設備項， 3D 裝置模型中從該容器引出的每條管線也各是一個設備項。DWSIM 給出每個設備項的容積、 其所含的液體和氣體、其中有多少是易燃或有毒的、其 壓力和溫度、壓力所儲存的能量，以及發現的 危險。如果 DWSIM 必須估算容積（例如長度 取自 3D 佈局的管線），它會用星號標記該容積。 選擇一行後，下方的面板會結合該設備項的數值解釋每項危險， 右側的表格則列出該設備項中的化合物及 其類別。



<a id="fig:pha_inventory"></a>
![示例的「清單」（Inventory）選項卡：2 個區域中的 12 個設備項共存有 1945 kg 物料，全部為易燃物。](images/screens_pha/pha_00_inventory.png)

*圖 1: 示例的「清單」（Inventory）選項卡：2 個區域中的 12 個設備項共存有 1945 kg 物料，全部為易燃物。*



**區域**（*Areas*）選項卡對設備項進行分組。這些區域就是 HAZOP 研究（第 [§](255-hazop.md#sec:hazop) 節）的節點：如果流程圖帶有 HAZOP 研究，PrHA 採用第一個研究的節點，否則採用 DWSIM 提出的節點。「設定」選項卡中的 **區域** 列表可以選擇另一個研究或 所提出的節點。工作表、總平面佈置圖和逃生路線都會用到 這些區域。

影響模型需要每種化合物的燃燒極限、閃點和 自燃溫度，毒性模型需要 接觸限值和機率單位 (probit) 常數。**化合物資料**（*Compound data*）選項卡 顯示這些資料及其來源。這些值來自隨 DWSIM 提供的表格（NIOSH、EPA AEGL、DOE PAC 和 PubChem），機率單位常數則來自 荷蘭綠皮書 \[2\]。該表格中的 AIHA ERPG 為空，因為 AIHA 僅允許將其用於非商業用途。在單元格中輸入一個值即可在此流程圖中替換 表格中的值，清空該單元格即可恢復 表格中的值。

#### 洩放

**洩放**（*Releases*）選項卡在每個設備項上開設標準孔徑：6.4 mm 的小洩漏、 25 mm 的中洩漏、102 mm 的大洩漏以及破裂 （406 mm，如果管線內徑更小則取管線內徑）。容器從其 氣相空間和液相空間洩漏，管線從一個點洩漏。對於 每個孔，DWSIM 給出洩出的相態、洩放速率、流動阻塞時孔處的 壓力、可洩出的存量、洩放 持續時間、持續進入的進料，以及洩放類型。氣體或 氣液兩相流體通過物性包的均相平衡噴嘴 模型計算，因此孔處的洩放速率和閃蒸與流程圖採用相同的 熱力學。液體按包含靜壓頭的 Bernoulli 方程計算， 然後進行閃蒸。如果一次洩放在 3 分鐘內釋放 4536 kg，則該洩放為瞬時洩放 (API RP 581 \[3\])。

最後一列是洩放的年頻率，取自荷蘭紫皮書 \[4\] 的 表格：容器採用表 3.3，管線採用 表 3.7。紫皮書沒有給出容器中孔和大孔的頻率， 因此這些行的頻率為零。DWSIM 仍會計算 它們的影響，但它們不計入風險，也不會成為 工作表中的行。

#### 影響

**影響**（*Effects*）選項卡在每種氣象條件下跟蹤每次洩放。立即 點火會產生噴射火 (Chamberlain)、池火或火球 （黃皮書 \[5\]）。延遲點火時，雲團以閃火形式燃燒至 其燃燒下限，而云團中處於上下限之間的部分會 爆炸（TNO 多能法）。如果流體有毒，雲團會擴充套件到其最毒化合物的 毒性限值。「設定」選項卡定義各種氣象 條件。

對於每種影響，表格給出所用模型、火焰、液池 或火球的尺寸、參與的質量、到研究所設各水平的距離 （熱輻射為 37.5、12.5 和 5 kW/m$^{2}$，超壓為 0.3、0.1 和 0.03 bar， 雲團為 LFL 及其一半）、到 1 % 和 50 % 致死率的距離、嚴重度和頻率。**備註**（*Notes*） 列對結果進行解釋，例如說明該影響為何具有該嚴重度。



<a id="fig:pha_effects"></a>
![「影響」（Effects）選項卡，選中了 V-100 氣相空間大洩漏產生的火球。](images/screens_pha/pha_04b_effects_fireball.png)

*圖 2: 「影響」（Effects）選項卡，選中了 V-100 氣相空間大洩漏產生的火球。*



選擇一行並單擊 **在 3D 中顯示**（*Show in 3D*），或雙擊該行，即可在 3D 視窗中檢視該影響。如果 3D 視窗未開啟，DWSIM 會將其開啟。該 視窗在洩漏的設備項處繪製火焰、液池、火球或雲團， 在地面上按研究所設的各水平繪製圓環，並在其上方標註 影響的名稱（圖 [3](#fig:pha_3d_fireball)）。該影響 會一直顯示在視窗中，直到顯示另一個影響或單擊 **清除 3D 檢視**（*Clear the 3D view*）。雲團沿「設定」選項卡中 **風向，3D 圖中**（*Wind toward, in the 3D drawings*）給出的方向漂移，該方向以自 3D 模型 +X 軸起、逆時針計的角度表示。



<a id="fig:pha_3d_fireball"></a>
![3D 視窗中 V-100 大氣體洩漏產生的火球，以及 37.5、12.5 和 5 kW/m<span class="math inline">\(^{2}\)</span> 的圓環。](images/screens_pha/pha_3d_fireball.jpg)

*圖 3: 3D 視窗中 V-100 大氣體洩漏產生的火球，以及 37.5、12.5 和 5 kW/m<span class="math inline">\(^{2}\)</span> 的圓環。*



#### 場地、建築物和總平面佈置圖

PrHA 藉助 DWSIM 根據流程圖建立的 3D 裝置模型，將各種影響 定位到裝置中。建築物、消火栓、集合點和 圍欄來自 3D 視窗的場地，由建造欄放置。 PrHA 獲取每座建築物處的影響及其選址，統計每個 消火栓（*Fire Hydrant*）的水槍水流數，將每個緊急集合點（*Assembly Point*）作為逃生路線的 集合點，並將圍欄作為場地邊界、將其 大門作為出口。場地發生變化後，要再次單擊 **建立物料清單**（*Build the inventory*），以便研究讀取新的場地。

**建築物**（*Buildings*）選項卡針對每座建築物列出波及它的每個影響， 最嚴重的排在最前。各列給出洩漏、影響、 氣象條件、洩漏點到建築物的距離、建築物處的 影響值（熱輻射、超壓或濃度）、建築物內外人員的 死亡機率，以及爆炸中建築物遭受嚴重破壞的 機率。

**總平面佈置圖**（*Plot plan*）選項卡從上方繪製裝置，包括 3D 裝置模型中的設備和 管線，以及場地的建築物和圍欄。 頂部的按鈕選擇顯示內容（表 [2](#tab:pha_plot)）， **儲存 PNG...**（*Save PNG...*）將圖片寫入檔案。在所有模式下， 紅色輪廓的建築物表示其受到 1 % 致死率或嚴重破壞的影響。



<a id="tab:pha_plot"></a>



| **按鈕** | **繪製內容** |
|:---|:---|
| 概覽（*Overview*） | 每個設備項在其所有具有頻率的洩漏和所有氣象條件下最遠的 1 % 致死率距離 |
| 在「影響」選項卡中選擇的影響（*Effect picked in the Effects tab*） | 在「影響」選項卡中選中的影響的各水平及 1 % 致死率範圍 |
| 危險區域（*Hazardous areas*） | 危險區域劃分的各個分割槽 |
| 建築物選址（*Building siting*） | 按決策著色的建築物以及 API RP 753 的 1 區 |
| 消防水覆蓋（*Fire water coverage*） | 消火栓、消防水炮和噴淋系統的覆蓋範圍，以及每個設備項的狀態 |
| 逃生路線（*Escape routes*） | 從每座建築物和每個工藝區域到集合點的路線 |

表 2: 總平面佈置圖的顯示模式。





<a id="fig:pha_plot"></a>
![單個影響的總平面佈置圖：V-100 大氣體洩漏產生的火球，以及場地的建築物和圍欄。](images/screens_pha/pha_06_plot_effect.png)

*圖 4: 單個影響的總平面佈置圖：V-100 大氣體洩漏產生的火球，以及場地的建築物和圍欄。*



#### 危險區域

**危險區域**（*Hazardous areas*）選項卡按 IEC 60079-10-1 \[6\] 對裝置進行區域劃分。 釋放源為每個設備項的法蘭、儀表接頭、閥杆 和密封，均為二級釋放源（只在 非正常操作時才會發生的洩漏）。對於每個釋放源，DWSIM 取 附錄 B 的孔徑，在設備項的條件下計算流體的釋放速率， 然後計算特徵釋放量。附錄 C 的通風速度 給出稀釋程度（高、中或低），稀釋程度和 通風的有效性給出分割槽（附錄 D）。圖 D.1 中與該釋放（射流、擴散或重氣）相符的曲線給出 分割槽的範圍。**備註**（*Notes*）列解釋按標準所做的選擇， 「設定」選項卡中儲存流量係數、LFL 的 安全係數、通風的有效性，以及裝置是否阻擋 風。

**在 3D 中顯示分割槽**（*Show the zones in 3D*）將每個 2 區繪製為其釋放源周圍的 黃色體積。該劃分是危險區域劃分 圖紙的初步方案。小組仍需按照標準的要求，檢查通風、每個釋放源的等級 以及相互重疊的分割槽。

#### 建築物選址

**建築物選址**（*Building siting*）選項卡按照 API RP 752 \[7\]（永久性建築物） 和 API RP 753 \[8\]（移動式建築物）的要求，將 3D 場地的每座建築物與 每個具有頻率的情景進行核查。對於每座建築物，DWSIM 求出 最嚴重的超壓、熱輻射和毒性劑量、建築物內人員每年的個人風險、 建築物的潛在生命損失 (PLL)，以及 一個決策。爆炸易損性取自 API RP 752 (2003) 和 CIA 的曲線，即 AIGA 093/16 \[9\] 所轉載的曲線。判據 採用 HSE \[10\] 的規定：個人風險高於每年 $10^{-3}$ 時 不可容忍，低於每年 $10^{-6}$ 時可廣泛接受。在 兩者之間，必須將風險降低到合理可行的最低水平 (ALARP)。

前幾列描述每座建築物，並且可以編輯： 結構形式（從 API B1 木製拖車到 API B5 抗爆建築物）、 建築物是否為移動式、人員數量、建築物每週 有人的小時數，以及每人每週在其中停留的小時數。 DWSIM 會為每類建築物提出建議值。**原因**（*Reasons*）列 解釋每個決策，**遷離**（*Move away*）列說明該建築物需要離裝置 再遠多少，才能使風險達到每年 $10^{-6}$。



<a id="fig:pha_siting"></a>
![示例的「建築物選址」（Building siting）選項卡。](images/screens_pha/pha_08_siting.png)

*圖 5: 示例的「建築物選址」（Building siting）選項卡。*



**在 3D 中顯示建築物**（*Show the buildings in 3D*）按決策為場地中的建築物著色： 風險可接受時為綠色，ALARP 為琥珀色， 建築物需要加固時為橙色，需要遷移時為紅色，建築物 無人時為灰色。每座建築物都帶有一個標籤，顯示其決策和 個人風險。

#### 消防水覆蓋

**消防覆蓋**（*Fire coverage*）選項卡將流程圖中消防水管網的消火栓、軟管卷盤、消防水炮和 噴淋噴頭以及 3D 場地中的消火栓 與 PrHA 的設備項和火災進行核查。對於每個設備項，DWSIM 求出其他設備項的火災和其自身的火災對其造成的最嚴重熱輻射。 當熱輻射超過冷卻閾值時，該設備項表面需要 冷卻水。當熱輻射超過 32 kW/m$^{2}$ 時，水槍水流不再 足夠，該設備項需要固定水噴淋系統。然後 DWSIM 沿軟管的實際路徑 並考慮水射流的射程，統計能到達該設備項的 消火栓和消防水炮的水流數。

中間的表格給出每個具有頻率的火災所需的消防水量： 該火災使其溫度超過閾值的每個設備項的冷卻水量，加上 水槍水流量。其中最大者為裝置的設計需水量，表格會 突出顯示該值。最後一個表格列出 DWSIM 建議增設的出水口：為水流數不足的 設備項增設消火栓，在火災熱輻射太強、水槍人員無法靠近之處增設消防水炮， 為需要固定冷卻的設備項增設噴淋系統。 **在 3D 中顯示覆蓋範圍**（*Show the coverage in 3D*）將每個消火栓的覆蓋範圍繪製為地面上的藍色 圓圈，並按狀態為設備項著色。



<a id="fig:pha_coverage"></a>
![示例的「消防覆蓋」（Fire coverage）選項卡，顯示每個火災所需的消防水量和建議增設的出水口。](images/screens_pha/pha_09_coverage.png)

*圖 6: 示例的「消防覆蓋」（Fire coverage）選項卡，顯示每個火災所需的消防水量和建議增設的出水口。*



PrHA 與裝置的消防水管網（DWSIM 中的一個管網） 通過流程圖共享結果。**傳送到消防管網**（*Send to the fire network*）將 PrHA 的火災、每個火災開啟的出水口及其 流量以及各項建議寫入流程圖。在管網的 **消防**（*Fire Protection*）視窗中，**Plant from the 3D Model** 在管網平面圖中繪製 3D 模型的裝置區域， **Add PrHA Suggestions** 從最近的節點引出新支路，新增每個建議的出水口， **Import PrHA Fires** 將 PrHA 的每個火災轉換為管網的一個情景， 該火災的出水口按其所需流量 開啟。此後再次建立 PrHA 的物料清單時， 覆蓋範圍計算會統計管網的出水口及其求解得到的流量。

#### 逃生路線

**逃生路線**（*Escape routes*）選項卡讓人員從每座有人的建築物 和每個工藝區域步行到 3D 場地的集合點。路線 繞開設備、建築物和圍欄，並經由大門 離開場地。DWSIM 先計算不受任何危險影響的路線，然後針對 觸及崗位或其路線的每個危險區域重新計算：火災熱輻射超過 4.73 kW/m$^{2}$ 的區域（API Standard 521 \[11\] 對 逃生人員規定的限值）、火球，或在風吹向崗位時繪製的易燃或有毒 雲團。人員在 60 s 的反應時間後以 1.2 m/s 的速度步行。每條 路線最後都給出一個狀態（表 [3](#tab:pha_escape)）。



<a id="tab:pha_escape"></a>



| **狀態** | **含義** |
|:---|:---|
| 暢通（*Clear*） | 路線不觸及任何危險區 |
| 繞行（*Detour*） | 路線繞開危險區，「繞行」列給出路線增加的長度 |
| 穿越危險區（*Crosses the zone*） | 唯一的路線穿越該危險區 |
| 來不及撤離（*No time to leave*） | 人員起始位置在危險區內，離開危險區所需的時間超過該影響所允許的時間 |
| 無安全集合點（*No safe muster point*） | 危險區覆蓋了所有集合點 |
| 在建築物內避難（*Shelter in the building*） | 火球或雲團經過時人員留在建築物內，建築物選址計入其風險 |

表 3: 逃生路線的狀態。



**在 3D 中顯示路線**（*Show the routes in 3D*）在場地上繪製路線：不受危險影響的 路線為綠色，繞行路線為橙色，穿越危險區或 撤離太晚的路線為紅色。總平面佈置圖的 **逃生路線**（*Escape routes*）按鈕 從上方繪製同樣的路線（圖 [7](#fig:pha_escape)）。



<a id="fig:pha_escape"></a>
![總平面佈置圖上示例的逃生路線。](images/screens_pha/pha_06_plot_escape.png)

*圖 7: 總平面佈置圖上示例的逃生路線。*



#### 工作表和風險矩陣

**PrHA 工作表**（*PrHA worksheet*）選項卡中每個事故假設佔一行：即每個 設備項的每個具有頻率的洩漏。DWSIM 根據其他選項卡的結果 提出每一列的內容（表 [4](#tab:pha_columns)）。



<a id="tab:pha_columns"></a>



| **列** | **DWSIM 填寫的內容** |
|:---|:---|
| 危險（事故假設）（*Hazard (accident hypothesis)*） | 孔徑、流體、洩漏位置和洩放速率 |
| 原因（*Causes*） | 該尺寸孔的典型原因，以及紫皮書中其通用頻率的出處 |
| 檢測（*Detection*） | 流程圖中該設備項上能發現洩漏的儀表、現場操作員，以及已安裝的氣體探測器 |
| 影響（*Effects*） | 洩漏的各種影響及其到 5 kW/m$^{2}$、1 % 致死率、LFL 的一半和 0.03 bar 的距離 |
| 頻率、嚴重程度、風險（*Frequency, Severity, Risk*） | 洩漏的頻率等級、其影響的最嚴重等級，以及風險矩陣對這一組合給出的風險 |
| 推薦（*Recommendations*） | 適合這些影響及其所波及建築物的措施 |
| 之後的頻率、之後的嚴重程度、之後的風險（*Frequency after, Severity after, Risk after*） | 採取建議措施後的等級 |

表 4: PrHA 工作表的各列。





<a id="fig:pha_worksheet"></a>
![示例的 PrHA 工作表。](images/screens_pha/pha_11_worksheet.png)

*圖 8: 示例的 PrHA 工作表。*



這些建議內容只是草稿。在單元格中輸入內容即可用小組的文本替換建議內容： 仍保留建議內容的單元格以藍色顯示。清空 單元格即可恢復建議內容。研究會保留小組填寫的內容， 再次建立物料清單時也會保留。

研究的預設風險矩陣有五個頻率等級和四個 嚴重程度等級（表 [5](#tab:pha_matrix)）。風險分為 *可容許*（*Tolerable*）、*中等*（*Moderate*）和*不可容許*（*Not tolerable*）。對於可容許的風險， 保留現有的安全措施；對於中等風險，在可行時 予以降低；對於不可容許的風險，必須在裝置投運之前 予以降低。頻率等級的界限值在「設定」 選項卡中。



<a id="tab:pha_matrix"></a>



| **頻率** | **每年** | **嚴重程度** | **含義** |
|:---|:---|:---|:---|
| A，極不可能 | 低於 $10^{-4}$ | I，可忽略 | 不會造成人員傷害，損壞侷限於裝置內 |
| B，很少 | $10^{-4}$ 至 $10^{-3}$ | II，輕微 | 有人員傷害但無死亡（影響波及人員處的致死率低於 1 %） |
| C，不太可能 | $10^{-3}$ 至 $10^{-2}$ | III，嚴重 | 場地內致死率達到 1 % 或以上 |
| D，可能 | $10^{-2}$ 至 $10^{-1}$ | IV，災難性 | 場地邊界以外或有人建築物內致死率達到 1 % 或以上 |
| E，頻繁 | $10^{-1}$ 或以上 |  |  |

表 5: 預設風險矩陣的頻率等級和嚴重程度等級。



DWSIM 無法知道每項建議能使頻率或嚴重程度降低多少， 因此「之後」（*after*）各列開始時與之前各列的等級 相同。小組在接受建議後再設定這些等級。**風險 矩陣**（*Risk matrix*）選項卡統計每個單元格中的事故假設數量（採取建議措施之前和之後）， 其下方的圖例給出各等級。

#### 風險等值線和 F-N 曲線 {#sec:pha_risk}

工作表對每個事故假設單獨評級。**風險**（*Risk*）組的 **風險等值線**（*Risk contours*）選項卡則像定量風險分析那樣將所有情景累加起來 \[4, 12\]。對於裝置周圍的每個地點， 它將一個始終待在那裡的人的死亡機率對每次洩漏、每種後果和每種氣象條件 求和，從而得到每年的個人風險。噴射火、池火、火球和爆炸作用於設備項 周圍。閃火和有毒氣雲順風飄移，所以它們在某一地點造成的風險取決於 風吹向該地點的頻率，而這一頻率由設定中的風玫瑰圖給出。DWSIM 在網格上對風險求和， 並在每年 $10^{-3}$ 到 $10^{-9}$ 之間的每個數量級上繪製等值線。

選項卡左側的表格給出圍欄處和每棟建築物處的風險：戶外人員的位置風險、 按建築物選址的方式計算的建築物內人員的人員風險、準則以及 分類（不可容許、降低（ALARP）或可忽略）。其下方的表格 列出裝置周圍的人員：場地中有人佔用的建築物（按室內計算）、每個工藝區域（按戶外計算）， 以及團隊新增的地點，例如村莊、道路或停車場，並給出其位置、半徑、人數、 在場時間以及他們是否在室內。右側的圖表是 F-N 曲線，即導致 $N$ 人或更多人死亡的事故每年的頻率， 並與社會風險的不可容許線和可忽略線進行比較；其下方的表格列出構成該曲線的事件。DWSIM 跟蹤每種 影響，直到死亡機率降到百萬分之一，所以如果風險低於各頻率之和乘以 $10^{-6}$， 就無法與零區分開來，低於該解析度的 等值線會被省略。



<a id="fig:pha_risk"></a>
![示例的風險等值線（<em>Risk contours</em>）選項卡：圍欄處和建築物處的風險、裝置周圍的人員以及 F-N 曲線。](images/screens_pha/pha_15_risk.png)

*圖 9: 示例的風險等值線（<em>Risk contours</em>）選項卡：圍欄處和建築物處的風險、裝置周圍的人員以及 F-N 曲線。*



**在總平面佈置圖上顯示**（*Show on the plot plan*）會繪製每個數量級的色帶以及 等值線、圍欄和地點，**在 3D 中顯示等值線**（*Show the contours in 3D*） 會在 3D 視窗的地面上繪製相同的色帶 （圖 [10](#fig:pha_3d_risk)）。風險的設定包括風玫瑰圖 （風從 8 個方向中每個方向吹來的時間比例）、 3D 場地的北向、網格單元、公眾個人風險 （預設每年 $10^{-5}$ 為不可容許，$10^{-6}$ 為可忽略）以及 F-N 線（預設為 $F = 10^{-3}/N^{2}$ 和 $F = 10^{-5}/N^{2}$）。準則的 預設值是二手資料所引用的 CETESB P4.261 \[12\] 中的數值， 所以請對照適用於該裝置的版本核對這些數值。



<a id="fig:pha_3d_risk"></a>
![3D 視窗中示例的個人風險等值線。](images/screens_pha/pha_3d_risk.jpg)

*圖 10: 3D 視窗中示例的個人風險等值線。*



#### 職業健康 {#sec:pha_health}

事故是罕見事件。執行裝置的人員每天也會以小劑量接觸裝置中的 有害因素：閥門和機器的噪聲、從管件洩漏出來的蒸氣、高溫設備的熱量， 以及操作手動閥門所需的用力。視窗的 **職業健康**（*Occupational health*） 組利用同一個流程圖、同一個 3D 裝置模型和同一個場地來估算這些暴露。這些結果是基於模型的估算， 用於規劃測量和控制措施，並不能代替 標準所要求的測量。

##### 研究的標準

**職業健康：採用和引用的標準**（*Occupational health: standards applied and cited*）設定用於選擇 各選項卡所採用和引用的標準（表 [6](#tab:pha_frames)）。如果 介面使用巴西葡萄牙語，新研究會採用巴西標準體系， 而在其他語言中會採用國際標準體系。噪聲、擴散和熱量的物理計算 不會隨標準體系改變， 只有準則、名稱和引用會改變。



<a id="tab:pha_frames"></a>



| **標準體系** | **噪聲** | **熱量** | **清單和風險圖** |
|:---|:---|:---|:---|
| 巴西 | NR-15 Anexo 1（$q=5$）和 NHO-01（$q=3$）\[15, 17\] | NHO-06 的 IBUTG、NR-15 Anexo 3 以及 NR-09 的行動水平 \[15, 16, 18\] | NR-1 的 PGR 清單，NR-5 的風險圖 \[24, 25\] |
| 國際 | 85 dB(A)，$q=3$（ACGIH TLV，ISO 9612）\[26\] | ISO 7243 的 WBGT，ACGIH TLV \[19, 26\] | ISO 45001 的風險清單 \[27\] |
| 美國 | OSHA PEL（$q=5$）和 NIOSH REL（$q=3$） | ISO 7243 的 WBGT，NIOSH REL \[19\] | ISO 45001 的風險清單 \[27\] |

表 6: 職業健康研究的標準體系。



##### 工作點和暴露組

工作點是人員停留的地點，而相似暴露組是一組任務相同、 因此暴露也相同的工作人員。每個組都有一個基地，在任務以外的時間留在那裡， 還有自己的任務：在一個點的停留，或者經過多個點的巡檢，並給出在每個點的分鐘數、 每個班次的次數以及每隔多少個班次進行一次。任務可以 開啟工藝系統（取樣、排液、更換過濾器、清管、維修或 裝車），並且有一種活動，從休息到極重體力勞動。 **工作點和組**（*Work points and groups*）選項卡中的 **根據裝置提出**（*Propose from the plant*） 會在場地中每棟有人佔用的建築物內以及人員會前往的每個設備項旁邊新增一個點， 並新增控制室操作員組和 現場操作員組，後者每個班次對各設備項巡檢兩次。如果再次按下 該按鈕，DWSIM 只會新增缺少的內容，團隊 刪除或移動過的點會保持團隊留下的狀態。

**化合物資料**（*Compound data*）選項卡包含化學品暴露所使用的 職業接觸限值：NR-15 Anexo 11、NIOSH REL 和 OSHA PEL。 ACGIH TLV 的版權歸 ACGIH 所有，所以 DWSIM 不提供這些數值，團隊 可以自行輸入。

##### 噪聲

**噪聲**（*Noise*）選項卡計算流程圖中調節閥的聲功率（氣體按 IEC 60534-8-3，液體按 IEC 60534-8-4 \[13, 14\]）， 按功率計算泵、壓縮機和膨脹機的聲功率（Bies and Hansen）， 並按風機葉尖速度計算空冷器的聲功率。然後它按 ISO 9613-2 \[20\] 將聲音傳播到 地面，按 63 Hz 到 8 kHz 的倍頻程計算，並考慮 距離、空氣吸收、地面以及大型設備和建築物的 屏障作用。團隊可以輸入製造商給出的聲功率、 將某個聲源排除在外，或者新增一個 DWSIM 不建模的聲源，例如 火炬或加熱爐。每個組的每日劑量按其在每項任務都會進行的那一天的班次計算， 並與標準體系的準則進行比較，行動 水平為 50 % 的劑量。總平面佈置圖和 3D 視窗以 5 dB(A) 為間隔的色帶 繪製噪聲地圖。



<a id="fig:pha_noise"></a>
![示例的噪聲（<em>Noise</em>）選項卡：聲源、各組的每日劑量以及工作點處的聲級。](images/screens_pha/pha_17_noise.png)

*圖 11: 示例的噪聲（<em>Noise</em>）選項卡：聲源、各組的每日劑量以及工作點處的聲級。*



##### 化學品

**化學品**（*Chemicals*）選項卡根據每個設備項的管件（閥門、泵和壓縮機的密封、 安全閥、連接件、開口管線和取樣介面）、管件的介質以及 EPA-453/R-95-017 \[21\] 的平均排放係數估算其無組織排放。對於戶外的工作點， 它採用高斯煙羽模型將排放擴散過去，氣象條件取風速最低的那一種，風向取對每個點 最不利的方向；對於裝有設備的建築物內的工作點，則採用充分混合的箱式模型。開啟工藝系統的任務 會按 AIHA 的雙區模型在工作人員的近場疊加其峰值。 組的暴露是其班次內的時間加權平均值以及 15 分鐘峰值， 如果班次超過 8 小時，限值會按 Brief and Scala 模型降低。對於 混合物，將每種組分與其限值之比相加。判定結果將 暴露與標準體系的限值進行比較：超過限值、超過行動 水平（限值的一半）或低於行動水平。

##### 熱量

**熱量**（*Heat*）選項卡找出 3D 裝置模型中溫度比空氣高 5 °C 以上的熱表面及其保溫層，並在每個 工作點計算空氣溫度、平均輻射溫度、黑球 溫度（ISO 7726）和自然溼球溫度（Liljegren et al.），並由此得到 WBGT \[19\]。如果設定中給出了太陽輻照度，戶外的點會受到日照； 而裝有熱設備的建築物內的點會採用 建築物內較熱的空氣溫度。限值針對的是工作中最熱的一小時，所以 DWSIM 選取每個組班次中超出其自身活動對應限值最多的 60 分鐘， 並將這些分鐘的平均 WBGT 和 代謝率 $M$（單位為 W）與限值 $56.7 - 11.5\log_{10}M$ 以及 行動水平 $59.9 - 14.1\log_{10}M$ 進行比較。這些數值也是 NR-15 Anexo 3 和 NR-09、ACGIH TLV 和行動限值以及 NIOSH REL 和 RAL 的數值，所以 它們在三個標準體系中相同。



<a id="fig:pha_heat"></a>
![示例的熱量（<em>Heat</em>）選項卡：熱表面、各組最熱的一小時以及工作點處的熱環境。](images/screens_pha/pha_19_heat.png)

*圖 12: 示例的熱量（<em>Heat</em>）選項卡：熱表面、各組最熱的一小時以及工作點處的熱環境。*



##### 手動閥門

**手動閥門**（*Manual valves*）選項卡按 ABS Guide for Ergonomic Notations \[22\] 和 EN 12570 \[23\] 檢查 3D 裝置模型中的手動閥門。對於每個閥門， DWSIM 找出操作員站立的表面（地面，或距閥門 600 mm 以內的 平臺），並判斷操作員是否必須越過 欄杆去操作。它將手輪或手柄在該表面以上的高度 與該閥門類別對應的高度區間進行比較，並將輪緣處的力 與起始開啟閥門的 450 N 以及 EN 12570 的操作力進行比較。 該力來自根據關閉閥門上的壓力對扭矩進行的篩選估算， 直到團隊輸入製造商給出的數值為止。判定結果為 *需要更改*（*Needs a change*）、*應改進*（*Should be improved*）或 *良好*（*Fine*）， 檢查結果會說明如何解決閥門的問題。

當裝置的排液系統繪製在 3D 視窗中時，其排液閥與其他閥門一樣是手動閥門。排液很少開啟，只用於維護， 因此其閥門屬於 3 類。每個排液點的第一個閥門還說明 排液點排放什麼以及去向何處。如果會燃燒或有毒的流體被送到 開口漏斗，或者高於雙截斷壓力的危險排液只設一個閥門， 就需要整改，因為通常的做法是採用密閉排液和兩個 串聯的閥門。熱於 60 °C 的排液應予改進， 因為流體會灼傷濺到的皮膚（ISO 13732-1 \[32\]）： 操作員需要手套和麵罩，或者排液點需要冷卻器。

低於 0 °C 的排放應予改進，因為閥門及其 管線會結冰，低溫會凍傷皮膚（ISO 13732-3 \[33\]）：操作員 需要隔熱手套和麵罩。低於 $-29$ °C 的排放需要更改，因為普通排放系統的碳鋼 在低於 ASME B31.3 \[34\] 對未做衝擊試驗的碳鋼所規定的限值時會變脆。 這樣的排放需要低溫排放罐或汽化器，或者 在排放前先讓容器升溫。

##### 高處作業

**高處作業**（*Work at height*）選項卡列出了 3D 裝置模型的平臺、直梯和 斜梯：高大容器的各圈平臺、 DWSIM 在高於 1.83 m 的閥門處增設的平臺，以及使用者 繪製、從建議中接受，或在匯入的模型或點雲中 找到的登高設施。「來源」列說明每個位置的出處。墜落高度大於 0.5 m 的 平臺需要 1.1 m 高的扶手、中間欄杆和踢腳板 （ISO 14122-3 \[29\]）。攀爬高度大於 3 m 的直梯需要護籠或 防墜落系統；高於 10 m 時，直梯分為錯開的梯段，每段不超過 6 m（ISO 14122-4）。斜梯的坡度為 20 到 45 度， 寬度至少為 600 mm。節流閥門的操作很頻繁， 因此用斜梯到達比用直梯更好（ISO 14122-1）。根據 NR-35 \[30\]，高於 2 m 的位置屬於高處 作業。到達某個位置以及每個手動閥門所需的時間是篩選數值： 從控制室出發，沿比直線長 30 % 的路線步行，上梯需要 5 s， 直梯的攀爬速度為 0.25 m/s，斜梯為 0.35 m/s。

當繪製了裝置的洩放系統時，火炬列（*Flare*）會按 API 521 \[31\] 的簡單方法，給出高架火炬在燃燒峰值洩放時各位置的 輻射：氣體熱量的 20 % 從煙囪頂端的一點輻射出來， 不考慮風和日照。人員可以停留的位置，輻射不超過 1.58 kW/m$^2$； 可以作業 2 到 3 分鐘的位置，輻射不超過 4.73 kW/m$^2$；可以作業最多 30 s 的位置，輻射不超過 6.31 kW/m$^2$，因此輻射高於 4.73 kW/m$^2$ 的位置需要整改，輻射高於 1.58 kW/m$^2$ 的位置應予 改進。封閉式地面火炬的火焰保持在其殼體內，因此 研究不計算它的輻射。排向大氣的洩放閥放空管 末端比 15 m 範圍內的平臺高 3 m，不滿足這一要求的平臺需要整改。

##### 風險清單

**風險清單**（*Risk inventory*）選項卡（巴西框架中為 **PGR 清單**（*PGR inventory*）） 把其他選項卡的結果彙總為一份清單：對於每個組，當該組在裝置中工作時，清單包括其 噪聲、熱、其吸入的每種化合物及其混合物、手動閥門、 高處作業、排液和火炬輻射，並給出來源、可能的危害 以及暴露與限值的對比。DWSIM 根據暴露超出限值的程度，按 AIHA 策略 \[28\] 的暴露等級把可能性評為 1 到 4，並根據因子的危害，按同一策略的 健康影響等級把嚴重度評為 1 到 4。風險等級為二者的乘積： 不超過 3 為低，不超過 6 為中，不超過 9 為高，從 12 起為嚴重。當 DWSIM 的評級不適用時，團隊 自行輸入評級、現有的控制措施 和計劃中的行動，研究只保留團隊輸入的內容，因此 清單會隨其他選項卡的每次更改而更新。



<a id="fig:pha_pgr"></a>
![示例的風險清單及其機率和嚴重度矩陣。](images/screens_pha/pha_21_pgr.png)

*圖 13: 示例的風險清單及其機率和嚴重度矩陣。*



#### 風險圖 {#sec:pha_riskmap}

風險圖是一張裝置圖紙，在人員會接觸風險的每個地點畫有一個圓圈， 並張貼在每個區域的入口處。其顏色來自 NR-5 的 Portaria 25/1994 \[25\]：綠色表示物理風險，紅色表示化學風險，棕色 表示生物風險，黃色表示人機工效風險，藍色表示事故風險。每個圓圈 按風險的嚴重度分為小、中或大，同一 地點、同一大小的風險共用一個分成扇區的圓圈。**佈局**（*Layout*）組的 **風險圖**（*Risk map*）選項卡（在巴西標準體系中為 **風險圖（NR-5）**（*Risk map (NR-5)*））根據研究中已有的內容 提出各項風險：噪聲源、熱表面和 冷表面、設備項中的有毒和腐蝕性組分、工作點處的暴露、 手動閥門、每個含有可燃物料的設備項的火災和爆炸、 按 TNT 當量計的每個容器的壓力、旋轉機械、高於 4 m 的設備，以及場地的控制室、 倉庫、維修車間、變電站和大門。 安全委員會（在巴西為 CIPA）審查風險圖：它會修改某項風險的大小或 文字，將不適用的風險擱置，並新增自己的風險。



<a id="fig:pha_riskmap"></a>
![示例的風險圖（<em>Risk map</em>）選項卡：DWSIM 在 6 個地點提出的 10 項風險。](images/screens_pha/pha_22_risk_map.png)

*圖 14: 示例的風險圖（<em>Risk map</em>）選項卡：DWSIM 在 6 個地點提出的 10 項風險。*



**在總平面佈置圖上顯示**（*Show on the plot plan*）會在每個地點下方繪製圓圈， **在 3D 中顯示**（*Show in 3D*）會為每項風險在地面上繪製一個圓環，顏色為 其所屬組的顏色（圖 [15](#fig:pha_3d_riskmap)）。**儲存海報...**（*Save the poster...*）會將 風險圖寫到 A3 橫向頁面上，格式為 PDF 或 PNG，其中包含平面圖和 風險表（圖 [16](#fig:pha_poster)）。**文件格式...** (*Document form...*) 位於 **匯出到 Excel...** 旁邊，用於選擇工作簿和海報的格式（Petrobras N-381 或 ISO 7200），並填寫其欄位（第 [文件格式](247-cadcraft.md#sec:document_forms) 節）。



<a id="fig:pha_3d_riskmap"></a>
![3D 視窗中示例的風險圖。](images/screens_pha/pha_3d_risk_map.jpg)

*圖 15: 3D 視窗中示例的風險圖。*





<a id="fig:pha_poster"></a>
![A3 頁面上示例的風險圖海報。](images/screens_pha/pha_22b_poster.png)

*圖 16: A3 頁面上示例的風險圖海報。*



#### 設定與匯出

**設定**（*Settings*）選項卡包含研究的每一項假設： 使表面被視為熱表面或冷表面的溫度、毒性準則、區域、 孔徑、流量係數、氣象條件、 環境溫度和溼度、洩放高度、熱輻射和 超壓等級、爆炸強度、無圍堰液池的深度、 最長洩放時間和最長暴露時間、建築物的換氣次數、 場地邊界、3D 圖中的風向，以及 頻率類別的界限。再往下是危險 區域、建築物選址、消防水、逃生路線、風險 等值線和職業健康研究的設定。按 **應用並重新建立**（*Apply and build again*）即可用新的數值執行研究。

**匯出到 Excel...**（*Export to Excel...*）將整個研究寫入一個工作簿，每個部分一個 工作表：物料清單、區域、各設備項的組分、 化合物資料、洩放、影響及其區域、建築物、 PrHA 工作表、風險矩陣、危險區域、建築物選址 及其貢獻、消防覆蓋、消防水需求、逃生 路線和建議的出口、個人風險、人口和 F-N 曲線、噪聲源和噪聲劑量、化學品源和化學品暴露、 熱源和熱應激、手動閥門、風險清單以及 風險圖。如果研究中有來自 AI 助手的條目，工作簿會將 它們列在 **AI輔助項目**（*AI-assisted items*）工作表中。

結果（*Results*）選單中的報告（*Report*）視窗為研究中每個有結果的部分 提供一個章節：**定量風險**（*Quantitative risk*）、**職業噪聲**（*Occupational noise*）、**職業化學品暴露**（*Occupational chemical exposure*）、**職業熱應激**（*Occupational heat stress*）、**手動閥門的人機工效**（*Ergonomics of the manual valves*）、**職業風險清單**（*Occupational risk inventory*）和 **裝置風險圖**（*Risk map of the plant*），每個章節都包含其總平面佈置圖、 表格和方法。

#### 提示與審查 {#sec:pha_hints}

PrHA 視窗具有與 HAZOP 視窗相同的 **提示**（*Hints*）面板 （見第 [提示與審查](255-hazop.md#sec:hazop_hints) 節）。當工作表的某一行或選址中的某座建築物 有未處理的提示時，其行標題中會顯示一個燈泡：黃色表示 資訊，如果其中一條提示是警告則為橙色。面板在「PrHA 工作表」選項卡中顯示 所選行的提示，在「建築物選址」選項卡中顯示所選 建築物的提示，在其他選項卡中則顯示整個研究的 提示。頂部的 **提示** 按鈕統計未處理提示的數量。

DWSIM 的檢查能發現以下問題：選址要求加固或遷移、但工作表的建議 中未提及的有人建築物；位於某一情景危險區內的每個集合點； 所需水量超過消防出水口供水量的最大火災；採取建議措施後比之前更差、 或者更低但沒有說明的等級；最高嚴重程度的行 沒有隔離存量的建議；小組給出的等級 與 DWSIM 的等級相差兩級或以上；以及某個節點的 HAZOP 建議 未在其 PrHA 行中提及。**擱置**（*Set aside*）用於去除小組已經 權衡過的發現，**顯示該行**（*Show the row*）則轉到提示所對應的行或 建築物。

面板下方的按鈕會就所選內容向 DWSIM AI 助手傳送請求： **審查此假設**（*Review this hypothesis*）（或 **審查此 建築物**（*Review this building*）、**審查研究**（*Review the study*））、**缺少什麼？**（*What’s missing?*）和 **質疑各類別**（*Challenge the categories*）。助手將其意見作為提示寫入 面板，每條都附有依據。助手關於某一行的提示 可以附帶對該行的修改：DWSIM 新增到原因、檢測、 建議或備註中的文本，以及它設定的等級。只有當小組單擊 **接受 更改**（*Accept the change*）時，DWSIM 才會將修改寫入該行。



<a id="fig:pha_hints"></a>
![示例中事故假設 3 的提示：一個嚴重程度為 IV 的行沒有隔離存量的建議。](images/screens_pha/pha_14_hints.png)

*圖 17: 示例中事故假設 3 的提示：一個嚴重程度為 IV 的行沒有隔離存量的建議。*



#### 示例：兩級分離裝置

示例是 HAZOP 研究中的兩級分離裝置 （第 [§](255-hazop.md#sec:hazop) 節）：30 bar 的進料進入 V-100，其液體 經 LV-100 進入 8 bar 的 V-200。其場地在 3D 視窗中建立，包括 V-100 以東 36 m 處的控制室、以北 45 m 處位於拖車內的裝置辦公室、 以西 32 m 處的倉庫、東南方向 130 m 外的行政樓、 兩個消火栓、以西 90 m 處的集合點，以及一道 120 m × 120 m、 西側設有大門的圍欄。

清單中 2 個區域共有 12 個設備項，存有 1945 kg 物料，全部為 易燃物（圖 [1](#fig:pha_inventory)）。V-100 在 29 bar g 和 31.5 °C 下存有 1067 kg 液體和 117 kg 氣體，其危險為 *易燃*（*Flammable*）、*高於閃點*（*Above flash point*）、*閃蒸液體*（*Flashing liquid*）和 *壓力*（*Pressure*）。V-100 氣相空間的小洩漏以 0.18 kg/s 的速率洩放， 頻率為每年 $7.4\times10^{-5}$；破裂時在 0.2 s 內以 707 kg/s 的速率洩放， 頻率為每年 $3.5\times10^{-6}$。表 [7](#tab:pha_example_effects) 列出了部分 影響。



<a id="tab:pha_example_effects"></a>



| **影響** | **影響範圍** | **嚴重程度** |
|:---|:---|:---|
| 噴射火，V-100 氣相空間小洩漏，D 5 m/s | 2.6 m 處為 5 kW/m$^{2}$（火焰長 6.5 m） | II 輕微 |
| 池火，V-100 液相空間小洩漏，D 5 m/s | 9.7 m 處為 12.5 kW/m$^{2}$，10.5 m 處致死率為 1 % | III 嚴重 |
| 火球，V-100 氣相空間大洩漏 | 47.1 m 處為 12.5 kW/m$^{2}$，81 m 處為 5 kW/m$^{2}$ | III 嚴重 |
| 閃火，V-200 氣相空間小洩漏，F 1.5 m/s | 11.7 m 處達到 LFL (3.31 %)，16.5 m 處達到 LFL 的一半 | III 嚴重 |
| 爆炸，V-100 氣相空間小洩漏，D 5 m/s | 8.7 m 處為 0.1 bar，23.8 m 處為 0.03 bar | II 輕微 |

表 7: 示例的部分影響。



危險區域劃分找到 35 個釋放源：其中 22 個 形成最遠達 3.6 m 的 2 區，13 個的範圍可以忽略。在 建築物選址中（圖 [5](#fig:pha_siting)），控制室的 個人風險為每年 $1.6\times10^{-5}$，決策為 *降低（ALARP）*（*Reduce (ALARP)*）；爆炸佔其風險的 99 %。裝置辦公室是位於 API RP 753 的 1 區內的輕型 木製拖車，其決策為 *遷移*（*Relocate*）。倉庫無人，行政 樓的個人風險為每年 $2.0\times10^{-6}$，決策為 *降低（ALARP）*。所有建築物的 潛在生命損失為每年 $4.7\times10^{-4}$。

兩個消火栓都能到達 V-100 和 V-200，但 V-100 的池火對 V-100 造成 139.1 kW/m$^{2}$ 的熱輻射，V-200 的噴射火對 V-200 造成 149.5 kW/m$^{2}$ 的熱輻射， 因此兩個容器都需要固定冷卻，DWSIM 建議在每個容器上設定 噴淋系統。設計火災是 V-100 氣相空間破裂產生的火球， 它需要 223 L/min 的冷卻水和 1900 L/min 的水槍水流，即在火災持續的 120 分鐘內需要 255 m$^{3}$ 的水 （圖 [6](#fig:pha_coverage)）。逃生路線涉及 5 個崗位、1 個集合 點和 24 個危險區。在 F 類氣象條件下，管線 8 破裂產生的閃火會覆蓋 唯一的集合點，因此建議在裝置的另一側增設 第二個緊急集合點。

工作表中有 28 個事故假設（圖 [8](#fig:pha_worksheet)）：7 個 為可容許，21 個為中等，矩陣中沒有 不可容許的風險。對於頻率為 A、嚴重程度為 IV 的 V-100 氣相空間破裂， DWSIM 建議設定帶報警的可燃氣體探測器、用於隔離 V-100 存量的 遠端操作切斷閥、被動 防火保護和鄰近設備的冷卻、對控制室 選址的複核，以及對場地邊界以外公眾風險的 定量風險分析。提示面板的檢查發現： 裝置辦公室必須遷移，管線 8 的閃火覆蓋了 唯一的集合點，並且四個嚴重程度為 IV 的行的建議中沒有遠端 操作切斷閥。

風險等值線統計了 172 個具有頻率的情景 （圖 [9](#fig:pha_risk)）。最高的個人風險為每年 $1.7\times10^{-4}$，出現在設備項處，圍欄處達到每年 $6.9\times10^{-6}$，處於公眾準則的 ALARP 區間內。控制室的位置風險為每年 $2.2\times10^{-5}$， 人員風險為每年 $5.1\times10^{-6}$。F-N 曲線最高到 6 人死亡，這來自 F 類氣象條件下管線破裂引起的爆炸， 並且曲線始終處於 ALARP 區間內，潛在生命損失為每年 $1.9\times10^{-4}$。

當 DWSIM 提出工作點和組時，它添加了 5 個點和兩個 組。五個調節閥是僅有的噪聲源：PV-200 是 最響的，聲功率為 89.7 dB(A)，地圖上的最高聲級為 80.1 dB(A)，位於其旁邊（圖 [11](#fig:pha_noise)）。17 個排放點 總共洩漏 0.632 kg/h，兩個組吸入的正己烷分別為 0.076 和 0.078 ppm， 而 NIOSH REL 為 50 ppm。V-100 是唯一的熱表面，溫度為 31.5 °C，兩個組最熱的一小時的 WBGT 都為 22.5 °C，而限值分別為 30.8 和 30.0 °C （圖 [12](#fig:pha_heat)）。唯一的手動閥門 FV-100 的手輪位於 地面以上 2020 mm，這個高度夠不著，所以它需要一個平臺、一個 鏈輪或一根加長閥杆。風險清單有 17 項風險， 除了現場操作員的手動閥門風險為高以外，其餘都為低 （圖 [13](#fig:pha_pgr)）。風險圖在 6 個地點有 10 項風險：2 項為大， 5 項為中，3 項為小（圖 [14](#fig:pha_riskmap)）。

#### 限制

- 頻率採用 Purple Book 的通用頻率。該書中沒有容器的中孔和 大孔的頻率，所以它們不會成為 工作表中的行。

- 影響模型是平坦地面上的篩選模型。氣雲 採用高斯煙羽模型，爆炸採用 TNO 多能法， 整個裝置使用一個爆炸強度。

- 位置來自 3D 裝置模型和 3D 視窗中的場地。如果體積或長度是 DWSIM 根據佈局估算的，就會帶有一個 星號。

- 危險區域劃分是初步提議，團隊 在將其用於圖紙之前要對照標準進行核對。

- DWSIM 不知道一項建議會使頻率或 嚴重度降低多少，所以由團隊設定採納建議之後的類別。

- PrHA 的工作表可以匯出到 Excel 工作簿。報告視窗 有定量風險、職業健康研究和 風險圖的章節，但沒有工作表的章節。

- 個人風險是針對一個不撤離的戶外人員， 利用平坦地面上的篩選模型計算的，所以這些等值線是 用於選址和土地使用規劃的初步估算。

- 職業暴露是基於模型、針對正常執行的裝置 得出的估算。排放係數描述的是沒有洩漏 檢測與修復計劃的裝置，熱量選項卡只採用一組氣象 條件，而閥門的扭矩是篩選估算值。團隊 在針對高等級和嚴重等級的風險採取行動之前，要用測量加以核實。

- 風險清單和風險圖涵蓋 DWSIM 能夠 在研究、3D 裝置模型和場地中找到的有害因素。振動、輻射、 受限空間、皮膚接觸和任務風險都不在其中，所以 由團隊新增它們。

#### 參考文獻

Center for Chemical Process Safety, Guidelines for Hazard Evaluation Procedures, 3rd ed., Wiley/AIChE, New York, 2008.

Committee for the Prevention of Disasters, Methods for the Determination of Possible Damage (Green Book), CPR 16E, The Hague, 1992.

API Recommended Practice 581, Risk-Based Inspection Methodology, 3rd ed., American Petroleum Institute, Washington, 2016.

Committee for the Prevention of Disasters, Guidelines for Quantitative Risk Assessment (Purple Book), CPR 18E, The Hague, 1999.

Committee for the Prevention of Disasters, Methods for the Calculation of Physical Effects (Yellow Book), CPR 14E, 3rd ed., The Hague, 1997.

IEC 60079-10-1:2020, Explosive atmospheres, Part 10-1: Classification of areas, Explosive gas atmospheres, International Electrotechnical Commission, Geneva, 2020.

API Recommended Practice 752, Management of Hazards Associated with Location of Process Plant Permanent Buildings, American Petroleum Institute, Washington.

API Recommended Practice 753, Management of Hazards Associated with Location of Process Plant Portable Buildings, American Petroleum Institute, Washington.

AIGA 093/16, Guideline for the Location of Occupied Buildings in Industrial Gas Plants, Asia Industrial Gases Association, Singapore, 2016.

Health and Safety Executive, Reducing Risks, Protecting People (R2P2), HSE Books, Sudbury, 2001.

API Standard 521, Pressure-relieving and Depressuring Systems, 7th ed., American Petroleum Institute, Washington, 2020.

CETESB, Norma P4.261, Risco de Acidente de Origem Tecnológica: Método para Decisão e Termos de Referência, Companhia Ambiental do Estado de São Paulo, São Paulo.

IEC 60534-8-3, Industrial-process control valves, Part 8-3: Noise considerations, Control valve aerodynamic noise prediction method, International Electrotechnical Commission, Geneva.

IEC 60534-8-4, Industrial-process control valves, Part 8-4: Noise considerations, Prediction of noise generated by hydrodynamic flow, International Electrotechnical Commission, Geneva.

Ministério do Trabalho e Emprego, NR-15, Atividades e Operações Insalubres, Anexos 1, 3 e 11, Brasília.

Ministério do Trabalho e Emprego, NR-09, Avaliação e Controle das Exposições Ocupacionais a Agentes Físicos, Químicos e Biológicos, Anexo 3, Brasília.

FUNDACENTRO, NHO 01, Avaliação da Exposição Ocupacional ao Ruído, São Paulo, 2001.

FUNDACENTRO, NHO 06, Avaliação da Exposição Ocupacional ao Calor, 2nd ed., São Paulo, 2017.

ISO 7243:2017, Ergonomics of the thermal environment, Assessment of heat stress using the WBGT index, International Organization for Standardization, Geneva, 2017.

ISO 9613-2:1996, Acoustics, Attenuation of sound during propagation outdoors, Part 2: General method of calculation, International Organization for Standardization, Geneva, 1996.

U.S. Environmental Protection Agency, Protocol for Equipment Leak Emission Estimates, EPA-453/R-95-017, Research Triangle Park, 1995.

American Bureau of Shipping, Guide for Ergonomic Notations, Houston, 2021.

EN 12570, Industrial valves, Method for sizing the operating element, European Committee for Standardization, Brussels.

Ministério do Trabalho e Emprego, NR-1, Disposições Gerais e Gerenciamento de Riscos Ocupacionais, Brasília.

Ministério do Trabalho e Emprego, NR-5, Comissão Interna de Prevenção de Acidentes, and Portaria 25 of 29 December 1994 (risk map), Brasília.

ACGIH, TLVs and BEIs, American Conference of Governmental Industrial Hygienists, Cincinnati.

ISO 45001:2018, Occupational health and safety management systems, Requirements with guidance for use, International Organization for Standardization, Geneva, 2018.

Jahn, S. D., Bullock, W. H., Ignacio, J. S., A Strategy for Assessing and Managing Occupational Exposures, 4th ed., AIHA, Falls Church, 2015.

ISO 14122, Safety of machinery, Permanent means of access to machinery, Parts 1, 3 and 4, International Organization for Standardization, Geneva, 2016.

Ministério do Trabalho e Emprego, NR-35, Trabalho em Altura.

API Standard 521, Pressure-relieving and Depressuring Systems, 7th ed., American Petroleum Institute, Washington, 2020.

ISO 13732-1:2006, Ergonomics of the thermal environment, Methods for the assessment of human responses to contact with surfaces, Part 1: Hot surfaces, International Organization for Standardization, Geneva, 2006.

ISO 13732-3:2005, Ergonomics of the thermal environment, Methods for the assessment of human responses to contact with surfaces, Part 3: Cold surfaces, International Organization for Standardization, Geneva, 2005.

ASME B31.3-2022, Process Piping, The American Society of Mechanical Engineers, New York, 2022.

