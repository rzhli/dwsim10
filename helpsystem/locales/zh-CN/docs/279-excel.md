# 用于热力学计算的 Excel 加载项

#### 简介

DWSIM Excel 加载项将部分内部热力学性质计算例程公开给 Microsoft Excel，包括：

- 单一化合物性质（例如沸点、热容、黏度……）

- 单相混合物性质（例如焓、熵、摩尔质量、热导率、黏度……）

- 压力-温度、压力-焓、压力-熵、压力-汽化分率和温度-汽化分率闪蒸计算器，可使用自选的算法

- 其他辅助函数

性质和平衡计算功能现在可以像其他任何加载项函数一样在 Excel 中使用。

#### 安装

Excel 加载项是 DWSIM Simulator for Windows Desktop 的一部分，必须先安装 DWSIM。

记住 DWSIM 的安装位置，因为需要在该位置找到加载项的 XLL 文件。

安装 DWSIM 后，打开 Excel，依次进入 File \> Options \> Add-Ins \> Manage (Excel Add-Ins) \> Go \> Browse。更多信息：Add or remove add-ins in Excel

如果运行的是 32 位版本的 Excel，在 DWSIM 的安装目录中查找 **DWSIM.xll**；如果运行的是 64 位版本，则查找 **DWSIM_64.xll**。

#### 用法

该加载项公开的函数归入名为 DWSIM 的类别中：




![](images/screens64/Excel03.png)



性质和平衡计算函数所需的参数必须是 **GetPropPackList**、**GetCompoundList**、**GetPropList**、**GetCompoundPropList** 和 **GetPhaseList** 返回的一个或多个值。这些函数的含义一目了然，它们返回的值列在单独一列中，因此可能需要在一列中选择若干单元格，并使用 Ctrl+Shift+Enter 调用这些函数：




![](images/screens64/Excel04.png)



例如，**PTFlash** 函数需要所用物性包（*Property Package*）的名称、组分名称和摩尔分数、以 K 为单位的温度、以 Pa 为单位的压力，还可以选择提供新的交互参数，以覆盖 DWSIM 内部使用的参数。计算结果以 (n+2) x (4) 矩阵的形式返回，其中 n 为组分数。第一行包含相的名称（依次为 Vapor、Liquid、Liquid2 和 Solid），第二行包含各相的摩尔分数，其余各行包含各组分在相应相中的摩尔分数：




![](images/screens64/Excel05.png)



对于 PH、PS、TVF 和 PVF 闪蒸计算函数，会多返回一行，其第一列包含以 K 为单位的温度或以 Pa 为单位的压力。

#### 覆盖交互参数

从 Excel 调用计算时，可以提供包含参数值的 n x n 矩阵（n 为组分数），直接覆盖物性包（*Property Packages*）所用的交互参数。该功能是可选的，只有在完全清楚自己在做什么时才应使用。

下表列出了每个物性包中可由用户定义的交互参数：




![](images/screens64/excel1.png)



