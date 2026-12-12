# 生命周期评价（LCA）

#### 概述

**生命周期评价**（*Life Cycle Assessment*，LCA）扩展按照 ISO 14040/14044 框架  对化工过程进行环境 影响评价。它根据已收敛的 DWSIM 流程图自动建立生命 周期清单（LCI），应用 CML 2001 基线中点特征化方法 ，并 将结果归一化到用户定义的功能单位。

#### LCA 方法 {#sec:lca_method}

ISO 14040 的四阶段框架按如下方式实现：

##### 阶段 1：目标与范围的确定

在 LCA 窗口的左侧面板中配置：

- **功能单位**：用户选择一个产品物流和数量 （默认：最大产品物流的 1 kg）。

- **系统边界**（*System boundary*）：从摇篮到大门（包括上游原料 生产）或从大门到大门（仅限厂内过程）。

- **分配**（*Allocation*）：对于多产品系统，可按质量、经济价值或 能量进行分配。

- **电网结构**（*Electricity grid mix*）：可从 20 个国家/地区 的配置中选择。

##### 阶段 2：生命周期清单（LCI）

清单根据流程图的拓扑结构自动建立。识别以下 流量类型：









没有能量负荷的单元操作（阀门、混合器、分流器、固体/组分 分离器、孔板、产品调和器等）会被自动跳过。

###### 组分匹配

每个进料物流中的组分都与内置的排放因子数据库 （约 50 种常见的过程化学品）进行匹配，以 CAS 号作为主 键，以组分名称作为后备。排放因子表示每生产一千克物质 从摇篮到大门的影响，数据来源于 ecoinvent 3.9  和 GREET 2023 。

###### 公用工程排放

根据 IEA 数据 ，提供了 20 个国家/地区电网结构的电力排放因子。 加热排放假定采用热效率为 85 % 的天然气 工业锅炉 （$0.217$ kg CO$_2$-eq/kWh$_{\mathrm{th}}$，包括上游影响）。 冷却排放由机械通风冷却塔的耗电量 推算（$\sim$<!-- -->0.02 kWh$_e$/kWh$_{\mathrm{th}}$）。

###### 炼油单元操作 {#sec:lca_refinery}

*Refining Unit Operations* 包中的 11 个简捷炼油单元操作会排放或消耗公用工程， 这些在建立清单时被自动计入：

- **氢气消耗单元**：HDS 和加氢裂化装置 通过 `Results.H2Consumption­KgPerS` 报告氢气消耗量。 该消耗量作为 CAS 号为 1333-74-0 的*原料*清单项目加入，从而 可以将工业 H$_2$ 生产从摇篮到大门的环境负荷 归入这些单元。

- **带加热炉的吸热反应器**：催化 重整装置、异构化装置和延迟焦化装置通过 `Results.HeaterDuty` 报告进料加热炉的 热负荷。该热负荷作为*加热* 清单项目加入，并使用天然气锅炉排放因子。

- **FCC 再生器的直接排放**：流化催化 裂化装置在再生催化剂上烧焦。CO$_2$ 排放 由 $m_{\mathrm{coke}} \times 0.85 \times (44/12)$ 计算（假定 焦炭的碳含量为 $\sim$<!-- -->85 wt %），SO$_2$ 排放由 $m_{\mathrm{coke}} \times w_{\mathrm{S,coke}} \times (64/32)$ 计算。二者 都标记为 *DirectEmission* 项目。

- **Claus SRU 尾气**：假定进料中未回收部分的 H$_2$S 送火炬燃烧，生成 SO$_2$。尾气中的 SO$_2$ 按 $m_{\mathrm{H_2S}}(1 - \eta_{\mathrm{rec}}) \times (64/34)$ 计算。

- **烷基化装置和加氢裂化装置的冷却**：放热 反应的热负荷被视为冷却公用工程需求（采用机械通风 冷却塔排放因子）。

- **胺液循环泵**：电力需求按 `Results.AmineCirculationLPerS` 报告的胺液流量估算， 每 L/s 约 $\sim$<!-- -->2 kW。

- **简捷 CDU 原油加热炉**：加热炉热负荷 近似取每 kg 原油进料 $\sim$<!-- -->300 kJ（典型的常压 蒸馏热需求），并作为加热公用工程项目处理。

- **无源单元**：产品调和器不贡献能量或 排放，因此被跳过。

###### 考虑 PNA 的清单灵敏度

上述氢气、焦炭和加热炉清单项目由 炼油模块的结果计算，因此会继承 PNA 对基础收率的 任何调节（参见炼油单元操作一章中的 *PNA-Aware Yield Modulation* 小节）。具体而言，在处理量相同时，与石蜡基进料相比，富含芳烃的 加氢裂化或 HDS 进料会增大 `H2ConsumptionKgPerS`，从而增大 原料 H$_2$ 负荷；富含芳烃的焦化或 FCC 进料会提高焦炭收率以及 相应的再生器或焦炭处理排放。不需要任何额外的 配置：每次运行时，LCA 清单都会根据每个模块当前的 `Results` 重新建立。

###### 生物单元操作 {#sec:lca_bio}

六个生物/生物技术单元操作按类名识别 （与 `ObjectType` 无关，因为它们继承自通用的反应器 / 单元操作基类），并分派给专门的生物处理程序。它们的 排放和公用工程需求按如下方式计入：

- **生物反应器**（*BioReactor*）：净热负荷 `Result_Q_duty_kW`（由代谢热平衡 和热模式计算）根据其符号作为*加热*或*冷却*（*Cooling*） 项目加入。对于好氧发酵，这通常是 冷却，因为代谢氧化是放热的 （$\sim$<!-- -->450 kJ/mol O$_2$）。搅拌/通气电力按 每 m$^3$ 工作体积 $\sim$<!-- -->1 kW 估算（标准搅拌罐生物反应器的 设计基准）。

- **厌氧消化器**（*Anaerobic Digester*）：维持 中温（$\sim$<!-- -->35 °C）或高温（$\sim$<!-- -->55 °C） 操作温度所需的加热热负荷取自 `Result_Q_duty_kW`。 生物源 CO$_2$ 输出（`Result_CO2_kgs`）标记为 CAS 号为 124-38-9 的 *DirectEmission*；按照 ISO 14067，生物源特征化 因子通常为零，但为了透明起见，仍列出该流。 搅拌电力按 $\sim$<!-- -->0.2 kW/m$^3$ 估算。

- **生物质预处理**：加热热负荷通过与技术有关的比能 随进料质量流量变化（DiluteAcid 500 kJ/kg，SteamExplosion 1500 kJ/kg，Alkaline 300 kJ/kg，Organosolv 800 kJ/kg）。化学品消耗作为*原料* 输入加入，并采用其上游从摇篮到大门的排放因子：DiluteAcid 为 1 wt % H$_2$SO$_4$（CAS 7664-93-9），Alkaline 为 2 wt % NaOH （CAS 1310-73-2），Organosolv 为 0.5 kg/kg 乙醇的 5 % 补充量（CAS 64-17-5）。

- **细胞破碎**（*Cell Lysis*）：电力取决于技术： 高压均质机使用 $0.0005 \times\mathrm{passes}\times
      p_{\mathrm{MPa}}$ kWh/kg（在 2 次通过 和 80 MPa 下约为 $\sim$<!-- -->0.08 kWh/kg）；珠磨机为 $\sim$<!-- -->0.1 kWh/kg；超声波使用 按流量直接换算的 `Ultrasound_PowerDensity_WmL`； 化学/酶解/渗透模式的直接能耗可以忽略。

- **沼气提纯装置**（*Biogas Upgrader*）：电力和 热量取决于技术（每 kg 原料沼气）：

  - *WaterScrubbing*：0.25 kWh$_e$/kg，不需要热量。

  - *Amine*：0.15 kWh$_e$/kg + 0.6 kWh$_{\mathrm{th}}$/kg （再生器）。

  - *PSA*：0.30 kWh$_e$/kg。

  - *MembraneSeparation*：0.20 kWh$_e$/kg。

  CH$_4$ 逃逸（取自 `CH4LossFraction`）作为 CAS 号为 74-82-8 的 *DirectEmission* 加入，以计入其 GWP$_{100}$ = 28 的 影响，这是沼气提纯 LCA 中的关键热点。

- **CFB快速热解**（*CFB Fast Pyrolysis*）：LCI 按供砂 模式（`SandMode`）划分：

  - *External*（外部）模式：净热解热负荷 `Result_PyrolysisDuty_kW` 由外部 热源（天然气锅炉或高温公用工程 砂）提供，并作为*加热*项目加入。

  - *InternalCharCombustor* 模式：反应器 自热运行：焦炭在原位燃烧，使热砂再生。 不消耗外部热量，但燃烧会产生 生物源 CO$_2$ 直接排放，估算为 $m_{\mathrm{CO_2}} = 3.12 \, m_{\mathrm{char}}$（由 $m_{\mathrm{char}} = m_{\mathrm{biomass}} \times
            w_{\mathrm{char,yield}}$ 得到，假定焦炭中碳含量为 $\sim$<!-- -->85 %， 并完全转化为 CO$_2$）。按照 ISO 14067，生物源 CO$_2$ 的 特征化因子为 0，但为了透明起见，仍将其列出。

  两种模式共有的项目包括：用于 流化 N$_2$ 物流的载气鼓风机电力（每 kg 生物质进料 $\sim$<!-- -->0.05 kWh），以及 气力提砂电力（每 kg 循环砂 $\sim$<!-- -->0.02 kWh， 使用 `Result_SandCirculation_kgps`）。该 反应器也受防止重复计算措施的保护。

为了防止重复计算，清单构建器中的反应器出口排放扫描程序 会跳过类名与生物单元 操作相匹配的任何对象；它们的排放已在上面明确计入。

##### 阶段 3：生命周期影响评价（LCIA）

LCIA 采用 CML 2001 基线中点方法 。 对于每个影响类别 $j$，总影响按下式计算：


<a id="eq:lcia"></a>

\[
I_j = \sum_{i} m_i \times \mathrm{CF}_{i,j}\tag{1}
\]


其中 $m_i$ 是物质 $i$ 的年质量（kg/year）， $\mathrm{CF}_{i,j}$ 是物质 $i$ 在影响类别 $j$ 中的 特征化因子。

七个影响类别为：







| **类别** | **缩写** | **单位** | **参考物质** |
|:---|:---|:---|:---|
| 全球变暖潜势 | GWP$_{100}$ | kg CO$_2$-eq | CO$_2$（$\mathrm{CF}=1$） |
| 酸化潜势 | AP | kg SO$_2$-eq | SO$_2$（$\mathrm{CF}=1$） |
| 富营养化潜势 | EP | kg PO$_4$-eq | PO$_4^{3-}$ |
| 臭氧消耗潜势 | ODP | kg CFC-11-eq | CFC-11（$\mathrm{CF}=1$） |
| 光化学臭氧生成 | POCP | kg C$_2$H$_4$-eq | 乙烯（$\mathrm{CF}=1$） |
| 人体毒性潜势 | HTP | kg DCB-eq | 1,4-二氯苯 |
| 非生物资源消耗（化石燃料） | ADP$_{\mathrm{fossil}}$ | MJ | 化石燃料能量 |



###### 全球变暖潜势

GWP$_{100}$ 值采用 IPCC AR5  的数据： CO$_2 = 1$，CH$_4 = 28$，N$_2$O $= 265$，CFC-11 $= 4660$，CFC-12 $= 10200$， HCFC-22 $= 1760$，CO $= 1.57$。

###### 归一化到功能单位

年总影响按下式归一化到功能单位：


<a id="eq:norm"></a>

\[
I_j^{\mathrm{FU}} = I_j \times \frac{m_{\mathrm{FU}}}{m_{\mathrm{product,annual}}}\tag{2}
\]


其中 $m_{\mathrm{FU}}$ 是功能单位的质量（例如 1 kg）， $m_{\mathrm{product,annual}}$ 是年总产量。

##### 阶段 4：解释

全厂评价窗口提供：

- **贡献分析**：按单元操作对所有 影响类别（GWP、AP、EP、ADP）进行分解，给出贡献百分比，并 识别主导类别。

- **热点识别**：针对*每个*影响类别，自动突出显示贡献最大的 前 3 个单元。

- **对电网结构的灵敏度**：用户可以更改电网 区域并重新运行，以评估其对结果的影响。

- **AI 辅助解释**：由 LLM 生成对结果的专家分析， 并给出改进建议。

#### 归一化与加权 {#sec:lca_normweight}

特征化后的影响可以归一化，并汇总为单一得分。

###### 归一化

归一化影响按下式计算：


<a id="eq:lca_norm"></a>

\[
I_j^{\mathrm{norm}} = \frac{I_j^{\mathrm{FU}}}{R_j}\tag{3}
\]


其中 $R_j$ 是影响类别 $j$ 的 CML 2001 世界参考值 （世界总量，2000 年）：







| **类别** | **参考值**              | **单位**               |
|:---------|:------------------------|:-----------------------|
| GWP      | $4.22 \times 10^{13}$ | kgCO$_2$-eq/yr       |
| AP       | $2.39 \times 10^{11}$ | kgSO$_2$-eq/yr       |
| EP       | $1.58 \times 10^{11}$ | kgPO$_4$-eq/yr       |
| ODP      | $2.27 \times 10^{8}$  | kgCFC-11-eq/yr         |
| POCP     | $3.68 \times 10^{10}$ | kgC$_2$H$_4$-eq/yr |
| HTP      | $2.58 \times 10^{12}$ | kgDCB-eq/yr            |
| ADP      | $3.80 \times 10^{14}$ | MJ/yr                  |



###### 加权

加权单一得分为：


<a id="eq:lca_single"></a>

\[
S = \sum_j I_j^{\mathrm{norm}} \times \frac{w_j}{100}\tag{4}
\]


其中 $w_j$ 是用户为类别 $j$ 指定的权重（%）。默认 权重为：GWP = 30，HTP = 20，AP/EP/ODP/POCP/ADP = 各 10。 权重可以在归一化与加权（*Normalization and weighting*）选项卡上编辑，并随 研究一起保存，**默认权重**（*Default weights*）可以恢复默认值。

#### 系统边界 {#sec:lca_boundary}

有两种边界选项可用 ：

###### 从摇篮到大门

包括生产所有原料的环境负荷（来自排放因子数据库的上游 影响）以及厂内过程的影响 （公用工程、直接排放）。

###### 从大门到大门

只包括厂内过程的影响。上游原料的影响 不计入；原料流仍列在清单中，用于质量平衡， 但其环境负荷为零。

#### 特征化因子数据库

内置的特征化因子数据库包含 15 种常见直接排放物质（排放到空气 介质）的 CML 2001 基线 中点因子。主要条目包括：







| **物质** | **GWP** | **AP** | **EP** | **ODP** | **POCP** |
|:---------|:-------:|:------:|:------:|:-------:|:--------:|
| CO$_2$ |   1.0   |   —    |   —    |    —    |  0.006   |
| CH$_4$ |   28    |   —    |   —    |    —    |  0.006   |
| N$_2$O |   265   |   —    |   —    |  0.017  |    —     |
| SO$_2$ |    —    |  1.0   |   —    |    —    |  0.048   |
| NO$_x$ |    —    |  0.7   |  0.13  |    —    |  0.028   |
| NH$_3$ |    —    |  1.88  |  0.35  |    —    |    —     |



#### 电网电力结构数据库

根据 IEA 和各国电网数据 ，提供了 20 个区域的碳强度值（kg CO$_2$-eq/kWh）：







| **区域** | **kg CO$_2$/kWh** | **区域** | **kg CO$_2$/kWh** |
|:---------|:-------------------:|:---------|:-------------------:|
| 世界平均 |        0.475        | 法国     |        0.052        |
| 美国     |        0.386        | 英国     |        0.193        |
| 欧盟     |        0.231        | 挪威     |        0.017        |
| 中国     |        0.555        | 瑞典     |        0.013        |
| 印度     |        0.708        | 巴西     |        0.074        |



#### 用户界面 {#sec:lca_ui}

在经典界面中，从流程图窗口的**流程图分析**（*Flowsheet Analysis*）菜单启动全厂 LCA；在 跨平台界面中，从**工具**（*Tools*）菜单启动，菜单项为**生命周期评价 $\rightarrow$ 全厂生命周期评价**（*Life Cycle Assessment* / *Plant-Wide Life Cycle Assessment*）。该窗口采用与 TEA 窗口相同的布局 （§[用户界面](18-tea.md#sec:tea_ui)）：

- **左侧面板**：顶部为**加载算例...**（*Load case...*）和**保存算例...**（*Save case...*）； 然后是研究名称和说明、产品物流（或自动检测到的主产品）、 功能单位数量、系统边界（从摇篮到大门或从大门到大门）、 分配方法、电网结构区域、每年运行小时数、 碳税税率以及计入开关（上游、直接、公用工程排放）； 底部为**运行**（*Run*）和**导出 CSV...**（*Export CSV...*），其下方的状态栏 显示功能单位和年产量。

- **右侧面板**：顶部为按功能单位和按年计的七个影响类别 以及单一得分；在分隔条下方是下面列出的各个选项卡。

<!-- -->

- **清单**（*Inventory*）：穿过边界的所有物流和能流， 包括流量、年用量、来源单元操作以及是否匹配到排放 因子，并给出每类流的数量。

- **贡献**（*Contribution*）：各单元操作在全部七个类别中的影响， 包括在图表上方所选类别中的份额以及主导 类别。图表显示贡献最大的十二个单元，并将其余部分合并为 一个条形（图 [1](#fig:lca_contribution)）。

- **关键热点**（*Hotspots*）：每个影响类别中贡献最大的前 3 个单元。

- **归一化与加权**（*Normalization and weighting*）：使用 CML 2001 世界 参考值得到的归一化得分，每个类别的权重均可编辑，并给出汇总的单一得分 （参见 §[归一化与加权](#sec:lca_normweight)）。编辑权重后得分会立即更新； **默认权重**（*Default weights*）恢复默认值。

- **报告**（*Report*）：将整个评价汇总为一份文档（影响结果、 贡献分析、各类别的热点、完整的生命周期清单以及 归一化/加权结果）。**复制报告**（*Copy report*）将报告以 Markdown 格式 复制到剪贴板。



<a id="fig:lca_contribution"></a>
![经典界面中的生命周期评价（<em>Life Cycle Assessment</em>）窗口：上方为每功能单位的影响，下方为贡献（<em>Contribution</em>）选项卡。](images/screens_tealca/lca_contribution.png)

*图 1: 经典界面中的生命周期评价（<em>Life Cycle Assessment</em>）窗口：上方为每功能单位的影响，下方为贡献（<em>Contribution</em>）选项卡。*





<a id="fig:lca_norm"></a>
![归一化与加权（<em>Normalization and weighting</em>）选项卡。](images/screens_tealca/lca_normalization_and_weighting.png)

*图 2: 归一化与加权（<em>Normalization and weighting</em>）选项卡。*



##### 算例文件

研究（名称、说明、设置和权重）存储在流程图中，并随流程图 一起保存；如果在带有研究的流程图上打开该窗口， 评价会自动运行。**保存算例...**（*Save case...*）和**加载算例...**（*Load case...*）将同一研究写入或 读取为一个 `.dwlca` 文件。

##### AI 辅助分析

报告选项卡上的“用 AI 分析”（*Analyze with AI*）按钮将完整的报告发送给 DWSIM AI 助手，由它针对主要的环境热点、 改进机会、与典型值的对标、数据质量 评估以及按优先级排列的建议提供专家见解。AI 的回复实时 流式输出，并附加到报告中。

##### CSV 导出

“导出 CSV...”（*Export CSV...*）按钮将完整的分析导出到一个以分号分隔的 文件中，其中包含影响结果、生命周期清单、单元操作 分解以及归一化与加权表。

##### 模拟报告

如果流程图带有已保存的生命周期评价，并且订阅级别为 Premium+，结果菜单中的报告窗口会提供 **生命周期评价**（*Life Cycle Assessment*）一节。该节写出按功能 单位和按年计的影响类别、各单元操作对所选类别的 贡献及其图表、热点、生命周期清单以及 归一化与加权结果。该节的选项可以省略不需要的 部分。该节根据已保存的算例重新计算评价， 并且不会改变流程图。

##### 跨平台界面

跨平台界面具有相同的窗口、输入、选项卡和图表 （图 [3](#fig:lca_av)）。它的报告选项卡以 Markdown 文本显示报告。



<a id="fig:lca_av"></a>
![跨平台界面中的生命周期评价（<em>Life Cycle Assessment</em>）窗口。](images/screens_tealca/av_lca_contribution.png)

*图 3: 跨平台界面中的生命周期评价（<em>Life Cycle Assessment</em>）窗口。*



#### ExtraProperties 键

每台设备的 LCA 结果存储在各单元操作的 `ExtraProperties` 中，使用以下键：







| **键**                       | **说明**                                  |
|:-----------------------------|:------------------------------------------|
| `LCA_{Tag}_GWP_kgCO2eq`      | 全球变暖潜势（kg CO$_2$-eq/yr）         |
| `LCA_{Tag}_AP_kgSO2eq`       | 酸化潜势（kg SO$_2$-eq/yr）             |
| `LCA_{Tag}_EP_kgPO4eq`       | 富营养化潜势（kg PO$_4$-eq/yr）         |
| `LCA_{Tag}_ODP_kgCFC11eq`    | 臭氧消耗潜势（kg CFC-11-eq/yr）           |
| `LCA_{Tag}_POCP_kgC2H4eq`    | 光化学臭氧生成（kg C$_2$H$_4$-eq/yr） |
| `LCA_{Tag}_HTP_kgDCBeq`      | 人体毒性潜势（kg DCB-eq/yr）              |
| `LCA_{Tag}_ADP_MJ`           | 非生物资源消耗，化石（MJ/yr）             |
| `LCA_{Tag}_DominantCategory` | 主导影响类别的名称                        |
| `LCA_{Tag}_MarkdownReport`   | 单台设备的影响报告（Markdown）            |



###### 全厂结果

运行全厂分析或 API 时，以下键存储在 *流程图级别*的 `ExtraProperties` 中：









#### 编程 API {#sec:lca_api}

静态类 `LCAApi` 提供一个编程接口，用于从代码 运行完整的生命周期评价。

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

##### 自定义设置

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

##### 结果结构

`LCAApiResult` 类包含：

- **范围**：`FunctionalUnit`（说明字符串）、 `AnnualProductionFU`（以功能单位计的年产量）。

- **每功能单位的影响**：`GWP`、`AP`、`EP`、 `ODP`、`POCP`、`HTP`、`ADP`。

- **年影响**：`GWP_Annual`、`AP_Annual`、 `EP_Annual`、`ODP_Annual`、`POCP_Annual`、 `HTP_Annual`、`ADP_Annual`。

- **详细分解**：`Impacts`、`Contributions`、 `Hotspots`（贡献最大的前 3 个单元的名称）。

- **清单**：`InventorySummary`（按流类型统计的数量） 和 `Inventory`（清单项目的完整列表）。

- **报告**：`MarkdownReport`，即 Markdown 格式的 完整分析。

API 会自动将所有结果存储在流程图的 `ExtraProperties` 中（见上表），使其可供 其他扩展、脚本和 DWSIM AI 助手访问。

