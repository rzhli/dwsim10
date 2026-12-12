# 技术经济分析（TEA）

#### 概述

**技术经济分析**（*Techno-Economic Analysis*，TEA）扩展直接在 DWSIM 模拟环境中提供全厂经济评价。它估算流程图中所有单元操作的资本成本（CAPEX） 和运营成本（OPEX），然后进行现金流折现（DCF）分析， 计算主要的盈利能力指标：净现值（NPV）、内部 收益率（IRR）、投资回收期和投资回报率（ROI）。

设备成本估算引擎实现了 Towler & Sinnott  基于关联式的方法，并采用化学工程装置成本指数 （CEPCI）进行换算 。关联式数据库包含 150 多个 条目，涵盖压缩机、换热器、泵、容器、塔、 反应器和过滤器。

#### 设备成本关联式 {#sec:tea_correlations}

每个单元操作都与一个已发表的成本关联式相对应，其 形式为 ：


<a id="eq:tea_cost"></a>

\[
C_{\mathrm{p}}^{0} = a + b\,S^{n}\tag{1}
\]


其中 $C_{\mathrm{p}}^{0}$ 是设备购置成本（以某一基准 年计），$S$ 是能力或尺寸参数，$a$、$b$、$n$ 是 各关联式特有的常数。

##### 能力参数的提取

能力参数 $S$ 自动从已收敛的 DWSIM 单元操作性质中提取：









对于没有直接可用面积的加热器和冷却器，传热 面积由热负荷估算：


\[
A = \frac{|\Delta Q|}{U \, \Delta T}
\]


其中采用默认的总传热系数 $U = 0.3$ kW/(m$^2$ K)。

##### 成本指数校正

设备成本使用 CEPCI  从关联式的基准年换算到当前 年份：


<a id="eq:cepci"></a>

\[
C_{\mathrm{p}} = C_{\mathrm{p}}^{0} \times
    \frac{\mathrm{CEPCI}_{\mathrm{current}}}{\mathrm{CEPCI}_{\mathrm{base}}}\tag{2}
\]


默认的基准指数为 $\mathrm{CEPCI}_{2010} = 550.8$。地区系数 和材质校正系数可以以乘积形式 应用 。

##### 设备成本覆盖

每个设备项目都支持一个可选的 *Override Price*（覆盖价格）。设置后， 覆盖价格将完全取代基于关联式的成本：


<a id="eq:effective_price"></a>

\[
C_{\mathrm{effective}} =
  \begin{cases}
    C_{\mathrm{override}} & \text{if override is set,}\\
    C_{\mathrm{base}} \times f_{\mathrm{correction}} & \text{otherwise.}
  \end{cases}\tag{3}
\]


如果有特定设备的供应商报价或目录价格， 这一功能会很有用。所有后续计算（CAPEX、现金流、NPV） 都使用有效价格。

##### 多项设备 {#sec:tea_multiitem}

某些单元操作包含多台与成本相关的设备。 该扩展不是把它们合并为一个成本条目，而是将它们 分解为 Equipment Mapping 表格中的独立行，每一行都有自己的 尺寸参数和关联式。

###### 精馏塔和吸收塔

所有类型的塔（精馏塔、吸收塔、回流吸收塔、再沸 吸收塔、简捷塔）最多分解为三个设备项目：







| **项目** | **$S$ 参数** | **单位** | **关联式** |
|:---------|:---------------|:---------|:-----------|
| 壳体     | 壳体重量       | kg       | 分离器     |
| 冷凝器   | 估算面积       | m$^2$  | 换热器     |
| 再沸器   | 估算面积       | m$^2$  | 换热器     |



冷凝器和再沸器的面积由已收敛的热负荷，采用 典型的总传热系数估算 （冷凝器为 $U \cdot \Delta T \approx 15$ kW/m$^2$， 再沸器为 $\approx 10$ kW/m$^2$）。用户应根据详细设计计算， 在 Equipment Mapping 表格中修正这些值。热负荷为零或可忽略的 项目会被自动省略。

###### 空冷器

空冷器分解为两个项目：







| **项目** | **$S$ 参数** | **单位** | **关联式** |
|:---------|:---------------|:---------|:-----------|
| 冷却器   | 热负荷         | kW       | 空冷器     |
| 风机     | 电功率         | kW       | 压缩机     |



在 Equipment Mapping 表格中，多项设备的行以括号中的 后缀标识，例如“Distillation Column – DC-001 (Shell)”、 “Distillation Column – DC-001 (Condenser)”。

##### 炼油单元操作 {#sec:tea_refinery}

*Refining Unit Operations* 包中的 11 个简捷炼油单元操作使用以下关联式和尺寸 参数进行成本估算：

###### 催化固定床反应器

加氢脱硫装置（HDS）、加氢裂化装置（HCR）、催化重整装置、 异构化装置和烷基化装置按*反应器*（*Reactor*） 关联式估算成本，反应器体积由空速 估算 ：


<a id="eq:reactor_volume"></a>

\[
V_{\mathrm{reactor}} = \frac{\dot V_{\mathrm{feed}}}{\mathrm{LHSV}}\tag{4}
\]


其中 $\dot V_{\mathrm{feed}}$ 是入口体积流量（m$^3$/h）， LHSV 是液时空速（1/h），取自该单元的 配置。如果 $\dot V_{\mathrm{feed}}$ 或 LHSV 不可用，则使用默认值 1 m$^3$。

###### 按处理量换算的大型反应器

FCC 和延迟焦化装置按*反应器*关联式估算成本， 以进料质量处理量（kg/h）作为能力参数，这与 工业上对提升管和焦炭塔尺寸的换算方法一致。

###### 胺处理装置和简捷 CDU

这些塔类单元按*分离器*（*Separator*） 关联式，使用估算的壳体重量 (kg) 估算成本。对于胺吸收塔， 塔的体积由入口体积流量按 2 分钟 停留时间确定；然后壳体重量按 $\sim$<!-- -->2 % 体积分数的钢计算（$\rho_{\mathrm{steel}} = 7850$ kg/m$^3$）。对于 简捷 CDU（*Shortcut CDU*），壳体重量近似为 $W \approx 2 \times \dot m_{\mathrm{crude,kg/h}}$，这反映了典型的 工业 CDU 换算数据。

###### Claus 硫回收装置

按*反应器*关联式估算成本，以硫产量 （tonne/day）作为能力参数，这与 SRU 供应商报价 与单质硫处理量相关的情况一致。

###### 产品调和器

使用调和总质量处理量，按*储罐*（*Tank*）关联式（以*分离器*作为后备） 估算成本。调和器在炼油单元操作中资本密集度最低， 因为它只包含管道、阀门 和一个缓冲罐。

##### 生物单元操作 {#sec:tea_bio}

五个生物/生物技术单元操作（生物反应器、厌氧消化器（*Anaerobic Digester*）、 生物质预处理、细胞破碎（*Cell Lysis*）、沼气提纯装置（*Biogas Upgrader*））按类 名识别，并分派给专门的生物成本处理程序。这绕过了 `ObjectType` 分支选择，因为这些生物单元操作继承自通用的 `Reactor` 或 `UnitOpBaseClass`，而没有专门的 `ObjectType` 枚举值。

###### 生物反应器

在所有操作模式（Continuous CSTR、Batch、Fed-batch）下， 都按*反应器*关联式，以*工作 体积*（m$^3$）作为能力参数估算成本。操作模式和动力学模型 （Monod、Contois、Moser、Haldane、UserScript、EnzymaticHydrolysis） 记录在成本报告的注释中，但不改变基础 关联式。对于 316L 或 符合制药级 cGMP 的结构，需调整材质系数。

###### 厌氧消化器

按*反应器*关联式，使用容器体积 （m$^3$）估算成本。模型类型（BlackBox、ADM1Lite、ADM1Full）记录在 注释中。其资本密集度通常低于好氧 生物反应器，因为它不需要搅拌桨、气体分布器、供氧或灭菌 系统；对于农业/废水消化器的罐体，用户可以采用 0.6–0.8 的校正系数。

###### 生物质预处理

按*反应器*关联式，使用反应器体积 （m$^3$）估算成本。预处理技术（DiluteAcid、SteamExplosion、 Alkaline、Organosolv）记录在注释中。对于腐蚀性化学预处理中使用的 耐酸合金（Hastelloy、双相不锈钢），用户应调整 材质校正系数。

###### 细胞破碎

机械模式（HighPressureHomogenizer、BeadMill）按 *压缩机*（*Compressor*）关联式，使用进料质量处理量 （kg/h）估算成本；其他模式（Chemical、Enzymatic、Osmotic、Ultrasound）退回到 *储罐*关联式。用户可以通过校正系数 改进与关联式的匹配。

###### 沼气提纯装置

按*分离器*关联式（吸收/分离 撬装设备），使用进料质量处理量（kg/h）估算成本。所选技术 （WaterScrubbing、Amine、PSA、MembraneSeparation）记录在 注释中；水溶剂系统与膜系统的 材质系数不同。

###### CFB快速热解

提升管是一个立式圆筒形压力容器；能力 参数是由用户提供的直径和高度计算的提升管内部容积（$V_\mathrm{riser} = \pi (D/2)^2 H$）， 并按*反应器*关联式估算成本。当供砂模式为 `InternalCharCombustor` 时，有效体积乘以 系数 $1.3$，以涵盖额外的焦炭燃烧器容器、旋风分离器 和下料管；在 `External` 模式下不进行换算，只对 提升管进行成本估算（外部加热器/砂循环作为 LCI 中的 OPEX 加热公用工程计入；参见 §[生物单元操作](19-lca.md#sec:lca_bio)）。

#### 容器尺寸计算 {#sec:tea_vessel}

对于容器、分离器和精馏塔，该扩展使用标准的两相分离器设计 规则  确定 壳体尺寸：

###### 立式容器

允许的气相速度为 ：


<a id="eq:souders_brown"></a>

\[
u_{\mathrm{v}} = K \sqrt{\frac{\rho_L - \rho_V}{\rho_V}}\tag{5}
\]


其中 $K$ 是 Souders–Brown 常数（立式容器的默认值为 $K = 0.0305$ m/s）。 最小容器直径由气相 体积流量得到：


\[
D = \sqrt{\frac{4\,Q_V}{\pi\,u_{\mathrm{v}}}}
\]


液体停留时间（默认 $t_h = 300$ s）决定液位高度：


\[
h_L = \frac{Q_L \times t_h}{\tfrac{1}{4}\pi D^2}
\]


容器总高度包括气液分离空间和缓冲余量。

###### 卧式容器

计算过程遵循 Arnold  的方法，液位高度 取直径的 50 %。

###### 壳体重量

壳体重量由容器尺寸、壁厚（根据 ASME 压力容器规范）和钢的密度（$\rho_{\mathrm{steel}} = 7850$ kg/m$^3$）估算：


<a id="eq:shell_weight"></a>

\[
W = \rho_{\mathrm{steel}} \left[
    \pi\,D\,t\,L + 2 \times \tfrac{\pi}{4}D^2 \times t
  \right]\tag{6}
\]


其中 $t$ 是壁厚，$L$ 是切线间长度。

#### 资本成本估算 {#sec:tea_capex}

总资本投资（TCI）采用系数（Lang）法 ， 由设备购置成本逐项累加得到：

##### 直接资本







| **项目**        | **默认值（占设备成本的 %）** |
|:----------------|:----------------------------:|
| 设备安装        |             45 %             |
| 管道            |             70 %             |
| 仪表 & 控制     |             20 %             |
| 电气            |             12 %             |
| 土建 / 结构     |             10 %             |
| 建筑物 & 构筑物 |             20 %             |
| 保温 & 涂漆     |             5 %              |





<a id="eq:direct_capital"></a>

\[
C_{\mathrm{DC}} = C_{\mathrm{equip}} \left(1 + \sum_{i} f_{i}^{\mathrm{direct}}\right)\tag{7}
\]


##### 间接资本







| **项目**    | **默认值（占直接资本的 %）** |
|:------------|:----------------------------:|
| 设计 & 工程 |             25 %             |
| 承包商费用  |             5 %              |
| 不可预见费  |             10 %             |





<a id="eq:tci"></a>

\[
\mathrm{TCI} = C_{\mathrm{DC}} \left(1 + \sum_{j} f_{j}^{\mathrm{indirect}}\right) + C_{\mathrm{WC}}\tag{8}
\]


其中 $C_{\mathrm{WC}}$ 是流动资金（默认为 TCI 的 15 %）。

所有 CAPEX 系数百分比以及绝对值/百分比模式都可以在 资本成本（*Capital cost*）选项卡上编辑。

#### 运营成本估算 {#sec:tea_opex}

年运营成本分为固定成本、可变成本和其他 成本 ：

###### 固定成本

人工、维修（默认为 CAPEX 的 6 %）、保险（1.5 %）、 工厂管理费以及资本费用（折旧 + 利息）。

###### 可变成本

原料成本（由进料物流的质量流量和用户指定的价格计算）、 公用工程成本（电、蒸汽、冷却水，由能流的热负荷计算） 以及废物处置成本。

###### 总运营成本



<a id="eq:opex"></a>

\[
C_{\mathrm{OPEX}} = C_{\mathrm{fixed}} + C_{\mathrm{variable}} + C_{\mathrm{misc}}\tag{9}
\]


#### 现金流分析 {#sec:tea_cashflow}

该扩展在整个装置寿命期内逐年进行现金流折现 分析 。

##### 净现值

运营第 $k$ 年的年净现金流为：


<a id="eq:ncf"></a>

\[
\mathrm{NCF}_k = (R - C_{\mathrm{OPEX}} - D)(1 - t) + D\tag{10}
\]


其中 $R$ 是年收入，$D$ 是年折旧（直线法）， $t$ 是企业所得税税率。在建设期内，现金流为 TCI 的负的分摊部分。

NPV 为：


<a id="eq:npv"></a>

\[
\mathrm{NPV} = \sum_{k=0}^{N} \frac{\mathrm{NCF}_k}{(1 + r)^k}\tag{11}
\]


其中 $r$ 是折现率，$N$ 是包括建设期在内的项目 总寿命。

##### 内部收益率

IRR 是使 $\mathrm{NPV} = 0$ 成立的折现率 $r^{*}$：


<a id="eq:irr"></a>

\[
\mathrm{NPV}(r^{*}) = 0\tag{12}
\]


##### 投资回收期

投资回收期是累计未折现现金流 变为正值的最小年份 $k$：


<a id="eq:pbp"></a>

\[
\mathrm{PBP} = \min\left\{k : \sum_{i=0}^{k} \mathrm{NCF}_i \geq 0 \right\}\tag{13}
\]


##### 投资回报率



<a id="eq:roi"></a>

\[
\mathrm{ROI} = \frac{\overline{\mathrm{NCF}}}{\mathrm{TCI}}\tag{14}
\]


其中 $\overline{\mathrm{NCF}}$ 是运营期内的平均年净现金流。

#### 生产成本

单位产品的生产成本为：


<a id="eq:prod_cost"></a>

\[
c_{\mathrm{prod}} = \frac{C_{\mathrm{OPEX}} + C_{\mathrm{capital\,charge}}}{m_{\mathrm{product}}}\tag{15}
\]


其中 $m_{\mathrm{product}}$ 是年产品质量（kg/year）， $C_{\mathrm{capital\,charge}}$ 包括年化的 CAPEX（资本回收 系数 $\times$ TCI）。

#### 盈亏平衡分析 {#sec:tea_breakeven}

盈亏平衡分析确定使 NPV = 0 的三个临界阈值：

1.  **盈亏平衡售价**：使项目在装置寿命期内达到盈亏平衡的 最低产品价格（\$/kg）。

2.  **盈亏平衡产量**：在当前售价下的最低年产量 （kg/year）。

3.  **盈亏平衡 CAPEX**：项目能够承受并仍然达到 NPV $\geq$ 0 的 最大总资本投资（TCI）。

每个阈值都通过对 NPV 函数进行 100 次迭代的二分法求得。

#### 灵敏度分析 {#sec:tea_sensitivity}

单因素灵敏度分析将七个关键参数中的每一个 从其基准值按灵敏度范围（默认为 $\pm 20\%$）变化，并记录由此得到的 NPV。 分析的参数为：

- 总资本投资（TCI）

- 年收入

- 年 OPEX

- 折现率

- 税率

- 装置寿命（年）

- 每年运行小时数

结果按 NPV 变化幅度 （$|\text{NPV}_{\mathrm{high}} - \text{NPV}_{\mathrm{low}}|$）降序排列，并绘制成龙卷风 图，变化幅度最大的位于最上方。

#### 蒙特卡洛不确定性分析 {#sec:tea_montecarlo}

蒙特卡罗（*Monte Carlo*）分析对 DCF 分析进行设定次数的随机迭代 （默认 1000 次）。每次迭代都从对称三角分布中独立抽取 TCI、年收入和 年 OPEX，分布的上下限是基准值附近的蒙特卡罗 离散范围（默认为 $\pm 15\%$；基准值为众数）。 样本数和离散范围在窗口的左侧面板中设置。输出结果为：

- NPV 的平均值和标准差

- P10、P50（中位数）和 P90 百分位数

- NPV 为正的概率（%）

- 平均 IRR 和平均投资回收期

- NPV 频率分布直方图（20 个区间）

#### 方案比较 {#sec:tea_scenarios}

用户可以将当前分析结果保存为一个命名方案。多个 方案显示在一个比较表格中，其列包括设备成本、 CAPEX、TCI、OPEX、收入、NPV、IRR、投资回收期、ROI 和生产成本。 这便于快速比较不同的设计方案、参数 变化或工艺配置。

#### 生态效率指数 {#sec:tea_ecoeff}

如果 TEA 和 LCA 都已运行，生态效率指数将 经济表现（每 kg 的生产成本）与环境影响 （每 kg 的 GWP）结合起来：


<a id="eq:ecoeff"></a>

\[
\text{EEI} = \frac{1}{c_{\mathrm{prod}} \times \text{GWP}_{\mathrm{per\,kg}}}
  \quad [\text{kg}/(\$ \cdot \text{kgCO}_2\text{eq})]\tag{16}
\]


数值越高，表示生态效率越好。该指标显示在 TEA 窗口的结果摘要中，并要求事先运行 LCA。

#### 用户界面 {#sec:tea_ui}

在经典界面中，从流程图窗口的**流程图分析**（*Flowsheet Analysis*）菜单启动全厂 TEA；在 跨平台界面中，从**工具**（*Tools*）菜单启动，菜单项为**技术经济分析 $\rightarrow$ 全厂技术经济分析**（*Techno-Economic Analysis* / *Plant-Wide Techno-Economic Analysis*）。该窗口在两种 界面中的布局相同，与 DWSIM 的其他研究工具（例如容器泄压 工具）的布局也相同（图 [1](#fig:tea_window)）：

- **左侧面板**：研究的输入。顶部为**加载算例...**（*Load case...*）和 **保存算例...**（*Save case...*）；然后是研究数据（名称、说明、基准日期、 成本指数 CEPCI 或 IPC 及其当前值、货币和基准地区）、 经济参数（折现率、税率、装置寿命、建设期和 折旧期、流动资金、残值、运行小时数）、 产品（售价、年产量、碳税），以及 灵敏度分析和蒙特卡罗分析的设置；底部为**运行**（*Run*）、**重置映射**（*Reset mapping*）和 **导出 CSV...**（*Export CSV...*），其下方为状态栏。

- **右侧面板**：顶部为结果摘要（资本投资、 资本成本和设备成本、运营成本、收入、NPV、IRR、投资回收期、ROI、 生产成本、三个盈亏平衡值、NPV 为正的概率， 以及在运行 LCA 之后的每 kg GWP 和生态效率指数），在 分隔条下方是下面列出的各个选项卡。

**运行**将流程图映射并计算所有内容。第一次运行之后， 对右侧面板中任一表格的编辑都会立即生效：资本成本和运营成本、 现金流、图表、摘要和报告都会随之更新。**运行**会保留在映射选项卡上输入的价格、 覆盖值、材质和公用工程选择以及注释，并 重新读取流量和尺寸；**重置映射**会放弃这些编辑，并根据价格数据库 重新映射流程图。



<a id="fig:tea_window"></a>
![经典界面中的技术经济分析（<em>Techno-Economic Analysis</em>）窗口，以甲醇合成示例为例：左侧为输入，右侧为结果摘要和设备（<em>Equipment</em>）选项卡。](images/screens_tealca/tea_equipment.png)

*图 1: 经典界面中的技术经济分析（<em>Techno-Economic Analysis</em>）窗口，以甲醇合成示例为例：左侧为输入，右侧为结果摘要和设备（<em>Equipment</em>）选项卡。*



右侧面板的选项卡如下：

- **设备**（*Equipment*）：所有已匹配关联式的单元操作。每一行 显示设备类型、尺寸性质、可编辑的尺寸值、单位、 计算得到的基础价格、可编辑的校正系数、校正后的价格、 可选的覆盖价格（一个绕过关联式的固定价格）以及 有效价格。**启用**（*Active*）用于将某个单元排除在估算之外。多项 设备（塔、空冷器）为每个子项目生成单独的行（参见 §[多项设备](#sec:tea_multiitem)）。

- **材料**（*Materials*）：进料物流和产品物流及其质量流量和年 成本。每一行包括材料类型（Raw Material 或 Product）、 从成本数据库中选择的材料、主要组分、每千克的单价 以及可编辑的校正系数。输入的价格被视为当前 货币价值，因此不对其应用成本指数。

- **实用工具**（*Utilities*）：能流（按 kJ 计价）以及作为公用工程计费的 物流（按 kg 计价），包括公用工程类型、单价、年成本 和校正系数。物流行默认处于未启用状态。

- **资本成本**（*Capital cost*）和**运营成本**（*Operating cost*）： §[资本成本估算](#sec:tea_capex) 和 §[运营成本估算](#sec:tea_opex) 中的成本项目。每个系数可以是百分比，也可以是 绝对值（**基准**（*Basis*）列）；**占比，基于**（*Percentage of*）列 给出其基数，并且合计值随每次编辑而更新。

- **现金流**（*Cash flow*）：逐年的现金流折现表，以及一张图表，显示 每年的净现金流、累计现金流和累计折现 现金流（图 [3](#fig:tea_cashflow)）。

- **灵敏度**（*Sensitivity*）：§[灵敏度分析](#sec:tea_sensitivity) 的结果，以表格 和龙卷风图的形式给出（图 [4](#fig:tea_tornado)）。

- **蒙特卡罗**（*Monte Carlo*）：§[蒙特卡洛不确定性分析](#sec:tea_montecarlo) 的统计结果以及 NPV 直方图，图中标出了 NPV 为零的位置和中位数（图 [5](#fig:tea_mc)）。

- **场景**（*Scenarios*）：**保存当前结果**（*Save current results*）以一个名称保存主要结果， 以便并排比较不同的设计方案 （§[方案比较](#sec:tea_scenarios)）。

- **报告**（*Report*）：将整个分析汇总为一份文档（指标、设备 成本、材料、公用工程、CAPEX/OPEX 明细、现金流表、灵敏度、 蒙特卡罗摘要和场景），每次修改后都会重新生成。 **复制报告**（*Copy report*）将报告以 Markdown 格式复制到剪贴板。



<a id="fig:tea_capital"></a>
![资本成本（<em>Capital cost</em>）选项卡：成本系数、其基数以及由此得到的成本。](images/screens_tealca/tea_capital_cost.png)

*图 2: 资本成本（<em>Capital cost</em>）选项卡：成本系数、其基数以及由此得到的成本。*





<a id="fig:tea_cashflow"></a>
![现金流（<em>Cash flow</em>）选项卡。](images/screens_tealca/tea_cash_flow.png)

*图 3: 现金流（<em>Cash flow</em>）选项卡。*





<a id="fig:tea_tornado"></a>
![灵敏度（<em>Sensitivity</em>）选项卡中的龙卷风图。](images/screens_tealca/tea_sensitivity.png)

*图 4: 灵敏度（<em>Sensitivity</em>）选项卡中的龙卷风图。*





<a id="fig:tea_mc"></a>
![蒙特卡罗（<em>Monte Carlo</em>）选项卡中的 NPV 分布。](images/screens_tealca/tea_monte_carlo.png)

*图 5: 蒙特卡罗（<em>Monte Carlo</em>）选项卡中的 NPV 分布。*



##### 算例文件

研究（设置、经济参数、成本系数以及在映射选项卡上所做的每一处编辑） 存储在流程图中，并随流程图一起保存。如果在带有研究的流程图上打开该窗口， 分析会自动运行。**保存算例...**（*Save case...*） 和**加载算例...**（*Load case...*）将同一研究写入或读取为一个 `.dwtea` 文件， 从而可以将其从一个流程图带到另一个流程图。

##### AI 辅助分析

报告选项卡上的“用 AI 分析”（*Analyze with AI*）按钮将完整的报告发送给 DWSIM AI 助手，由它针对经济可行性、成本 驱动因素、灵敏度、优化机会、对标以及风险 评估提供专家见解。AI 的回复实时流式输出，并附加到 报告中。

##### CSV 导出

“导出 CSV...”（*Export CSV...*）按钮将完整的分析导出到一个以分号分隔的 文件中：摘要、设备成本（包括覆盖价格和有效价格）、原料 和产品、公用工程、资本成本和运营成本项目、现金流表、 灵敏度分析结果和蒙特卡罗（*Monte Carlo*）分析结果。

##### 模拟报告

如果流程图带有已保存的技术经济研究，并且订阅级别为 Premium+，结果菜单中的报告窗口会提供 **技术经济分析**（*Techno-Economic Analysis*）一节。该节写出经济指标， 设备、材料和公用工程表，资本成本和运营成本， 现金流折现及其图表，灵敏度分析以及净现值的 蒙特卡罗（*Monte Carlo*）分布。该节的选项可以省略 不需要的部分。该节根据已保存的算例重新计算研究， 并且不会改变流程图。

##### 跨平台界面

跨平台界面具有相同的窗口、输入、选项卡和图表 （图 [6](#fig:tea_av)）。它的报告选项卡以 Markdown 文本显示报告。



<a id="fig:tea_av"></a>
![跨平台界面中的技术经济分析（<em>Techno-Economic Analysis</em>）窗口。](images/screens_tealca/av_tea_capital_cost.png)

*图 6: 跨平台界面中的技术经济分析（<em>Techno-Economic Analysis</em>）窗口。*



#### ExtraProperties 键

每台设备的结果存储在各单元操作的 `ExtraProperties` 中，使用以下键（其中 `{Tag}` 是 该单元操作的图形标签）：







| **键**                     | **说明**                       |
|:---------------------------|:-------------------------------|
| `TEA_{Tag}_Price_USD`      | 经 CEPCI 校正的购置成本（USD） |
| `TEA_{Tag}_BasePrice_USD`  | 基准年的购置成本（USD）        |
| `TEA_{Tag}_EquipmentType`  | 所匹配的关联式名称             |
| `TEA_{Tag}_CapacityParam`  | 提取的能力值                   |
| `TEA_{Tag}_CapacityUnit`   | 能力单位（kW、m$^2$、kg 等） |
| `TEA_{Tag}_MarkdownReport` | 单台设备的成本明细（Markdown） |



###### 全厂结果

运行全厂分析或 API 时，以下键存储在 *流程图级别*的 `ExtraProperties` 中：









#### 编程 API {#sec:tea_api}

静态类 `TEAApi` 提供一个编程接口，用于从代码 （例如 IronPython 脚本、自动化工作流程或外部应用程序） 运行完整的技术经济分析。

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

##### 自定义设置

    var settings = new TEASettings
    {
        DiscountRate = 0.10,
        PlantLifeYears = 25,
        TaxRate = 0.25,
        OperatingHoursPerYear = 8000
    };
    TEAApiResult result = TEAApi.Analyze(flowsheet, settings);

##### 结果结构

`TEAApiResult` 类包含：

- **关键指标**：`NPVUSD`、`IRR`、 `PaybackPeriodYears`、`ROI`、`ProductionCostPerKg`、 `ProductionCostPerTonne`。

- **CAPEX 明细**：`TotalEquipmentCostUSD`、 `TotalDirectCapitalUSD`、`TotalIndirectCapitalUSD`、 `TotalCapitalCostUSD`、`WorkingCapitalUSD`、 `TotalCapitalInvestmentUSD`。

- **OPEX 明细**：`AnnualFixedCostsUSD`、 `AnnualVariableCostsUSD`、`AnnualMiscCostsUSD`、 `AnnualOperatingCostsUSD`、`AnnualRevenueUSD`。

- **详细列表**：`Equipment`、`Materials`、 `Utilities`、`CashFlow`。

- **报告**：`MarkdownReport`，即 Markdown 格式的 完整分析。

API 会自动将所有结果存储在流程图的 `ExtraProperties` 中（见上表），使其可供 其他扩展、脚本和 DWSIM AI 助手访问。

