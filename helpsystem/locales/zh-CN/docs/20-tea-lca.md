# TEA/LCA 集成

#### 概述

**TEA/LCA 集成**（*TEA/LCA Integration*）扩展为 TEA 和 LCA 扩展提供统一的设置界面以及求解后的自动执行。 启用后，每次求解流程图后都会自动 调用 TEA 和/或 LCA 分析，从而无需人工干预即可使所有结果 保持最新。

该集成功能可以从流程图窗口的**编辑**（*Edit*）菜单访问，菜单项为 **TEA/LCA 集成 $\rightarrow$ TEA/LCA 集成设置**（*TEA/LCA Integration* / *TEA/LCA Integration Settings*）。

#### 设置

设置对话框分为四个部分：

- **流程图求解后自动运行**（*Auto-Run After Flowsheet Solve*）：各自独立的复选框，用于 启用或禁用在每次流程图计算完成后 自动执行 TEA 和 LCA。

- **通用参数**（*Common Parameters*）：TEA 和 LCA 共用的设置： 产品物流选择、每年运行小时数和碳税税率。

- **TEA 参数**（*TEA Parameters*）：折现率、装置寿命、税率、 建设期、流动资金比例、折旧年限、残值、 产品售价和年产量（kg/year）。

- **LCA 参数**（*LCA Parameters*）：功能单位数量、系统边界、 分配方法、电网结构区域以及排放计入 开关（上游、直接、公用工程）。

所有设置都随流程图文件一起保存，并在重新打开流程图时 自动恢复。

#### 用于优化和灵敏度分析的 ExtraProperties {#sec:tealca_extraprops}

启用自动运行后，每次求解流程图都会自动更新流程图 `ExtraProperties` 中所有 TEA 和 LCA 关键绩效指标（KPI）。这使它们可以在 DWSIM 内置的优化和灵敏度分析 工具中用作目标函数 或约束。

###### 写入 ExtraProperties 的 TEA KPI

启用 TEA 自动运行后，每次求解后都会更新以下键 （完整列表参见 §[编程 API](18-tea.md#sec:tea_api)）：







| **键**                           | **典型用途**       |
|:---------------------------------|:-------------------|
| `TEA_NPV_USD`                    | 目标函数（最大化） |
| `TEA_IRR`                        | 目标函数（最大化） |
| `TEA_PaybackPeriod_Years`        | 约束（最小化）     |
| `TEA_ROI`                        | 目标函数（最大化） |
| `TEA_ProductionCost_PerKg`       | 目标函数（最小化） |
| `TEA_TotalCapitalInvestment_USD` | 约束（预算限额）   |
| `TEA_AnnualOperatingCosts_USD`   | 约束或灵敏度变量   |
| `TEA_AnnualRevenue_USD`          | 灵敏度变量         |



###### 写入 ExtraProperties 的 LCA KPI

启用 LCA 自动运行后，每次求解后都会更新以下键 （完整列表参见 §[编程 API](19-lca.md#sec:lca_api)）：







| **键**           | **典型用途**             |
|:-----------------|:-------------------------|
| `LCA_GWP_PerFU`  | 目标函数（最小化）或约束 |
| `LCA_GWP_Annual` | 约束（排放上限）         |
| `LCA_AP_PerFU`   | 多目标优化               |
| `LCA_EP_PerFU`   | 多目标优化               |
| `LCA_ADP_PerFU`  | 能效指标                 |



###### 在 DWSIM 优化中的用法

在 DWSIM 的灵敏度分析（*Sensitivity Analysis*）或优化工具中，可以将这些 `ExtraProperties` 键作为目标变量引用。 例如，要在改变反应器温度的同时使生产成本最小：

1.  在集成设置中启用 TEA 自动运行。

2.  在 DWSIM 优化工具中，将目标设为使 `TEA_ProductionCost_PerKg` 最小。

3.  添加决策变量（例如反应器温度、压力）。

4.  每次优化迭代都会求解流程图，从而触发 TEA 自动运行，在优化器读取 KPI 之前更新它们。

多目标研究可以将 TEA 和 LCA 的 KPI 结合起来：同时使 `TEA_ProductionCost_PerKg` 和 `LCA_GWP_PerFU` 最小，以找到 Pareto 最优设计。

#### TEA–LCA 互操作 {#sec:tea_lca_interop}

当两个扩展都处于活动状态时，它们会自动互操作：

- TEA 扩展从 LCA 结果中读取 GWP 值，使用用户指定的 碳价（\$/tonne CO$_2$-eq），在 OPEX 明细中计算一行 “Carbon Tax”。

- TEA 结果摘要中的生态效率指数将 TEA 的 生产成本与 LCA 的全球变暖潜势结合起来 （参见 §[生态效率指数](18-tea.md#sec:tea_ecoeff)）。

两个扩展都可以独立工作；只有当两者都已运行时， 互操作功能才可用。

