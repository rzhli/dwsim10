# CAPE-OPEN 子系统

#### 简介

CAPE-OPEN（Computer-Aided Process Engineering – Open）是一套用于过程建模软件组件之间互操作的国际接口标准。CAPE-OPEN 建立在 COM（以及历史上的 CORBA）中间件之上，使来自不同供应商的热力学物性包、单元操作模型和流程图监控对象能够组合在同一个模拟中。这些标准是开放的、与平台无关的，并且可以免费获取。

DWSIM 支持多项 CAPE-OPEN 功能，包括：

###### 物性包（Thermo Specs 1.0 和 1.1） {#物性包thermo-specs-1.0-和-1.1}

可以将外部 CAPE-OPEN 热力学平衡和性质计算器用作 DWSIM 中的物性包（*Property Packages*）。集成是透明的，只需将外部物性包的组分和相映射到 DWSIM 内部数据库中的组分和相即可。




![](images/screens64/Snap0038.png)



###### 单元操作

CAPE-OPEN 单元操作（*CAPE-OPEN Unit Operations*）可以添加到 DWSIM 流程图中，并像普通的 DWSIM 单元操作一样与能流和物流相连。DWSIM 还实现了 CAPE-OPEN Reaction 接口，因此可以将 CAPE-OPEN 反应器模型与 DWSIM 一起使用，并照常使用反应管理器（*Reactions Manager*）管理反应。




![](images/screens64/Snap0042.png)



###### 流程图监控对象

DWSIM 支持 CAPE-OPEN 流程图监控对象（FMO），例如 USEPA 的 William Barrett 开发的 WAR Add-in：




![](images/screens64/Snap0043.png)



CAPE-OPEN 物性包、CAPE-OPEN 单元操作、DWSIM 物性包和 DWSIM 单元操作可以以任意组合协同工作。例如，可以将 DWSIM 物性包用作 CAPE-OPEN 单元操作的热力学提供者，同样也可以将 CAPE-OPEN 物性包用作 DWSIM 单元操作的热力学提供者。

#### 使用外部组件

##### 物性包

要在 DWSIM 中使用外部 CAPE-OPEN 物性包（*Property Packages*），向流程图添加一个“CAPE-OPEN”类型的物性包：




![](images/screens64/Snap0051.png)



然后单击“配置（*Configure*）”来设置物性包。在出现的窗口中，根据所选的 CAPE 版本，选择一个 Thermo Server 或 Property Package Manager。选择服务器后，PP 组合框中应列出该服务器/提供者的可用物性包以供选择：




![](images/screens64/Snap0052.png)



选择物性包后，可以单击“编辑（*Edit*）”按钮对其进行编辑。如果刚刚选择了该物性包，或者修改了它的组分或相，则必须在“化合物/组分映射（*Compound/Component Mapping*）”和“相映射（*Phase Mapping*）”选项卡上将组分和相映射到 DWSIM 中的对应项：




![](images/screens64/Snap0053.png)






![](images/screens64/Snap0054.png)



**注意：**如果 PP 将“Overall”或“Mixture”列为一个相，则不应将其与任何 DWSIM 相关联。如果 PP 中不存在某个 DWSIM 相，则选择“Disable”作为其标签，切勿留空！即使其中一些组分并未被 DWSIM 或物性包使用，DWSIM 和 CAPE-OPEN PP 也应具有完全相同数量的组分。完成组分和相的映射步骤后，单击“OK”即可开始使用。

##### 单元操作

要向 DWSIM 流程图添加 CAPE-OPEN 单元操作（*CAPE-OPEN Unit Operations*），将“CAPEOPEN Unit Operation”图标拖放到流程图上。随后会出现一个选择窗口，在其中选择要添加的单元操作：




![](images/screens64/Snap0048.png)



添加该单元后，它的工作方式与 DWSIM 单元操作相同。可以编辑它与物流和能流的连接以及参数，并通过属性编辑器访问其“编辑”窗口。

**注意：**CAPE-OPEN 单元操作的“物性包”设置不起作用。它通过物流所关联的物性包进行计算。建议所有连接到 CAPE-OPEN 单元操作的物流都关联相同的物性包，以确保流程图计算后所得结果的一致性。

##### 流程图监控对象

可以通过“插件（*Plugins*）”菜单项访问 CAPE-OPEN 加载项：




![](images/screens64/Snap0050.png)



#### 其他功能

##### 将 DWSIM 用作 CAPE-OPEN 物性包管理器（Thermo 1.1） {#将-dwsim-用作-cape-open-物性包管理器thermo-1.1}

如果在安装过程中注册了 DWSIM 类型，DWSIM 将通过 Thermo 1.1 接口将其物性包公开给兼容 CAPE-OPEN 的模拟器（如果模拟器只兼容 Thermo 1.0，则无法选择 DWSIM Thermo Server）。在配置窗口中，可以添加/删除组分、配置闪蒸设置、设置图形界面语言，并编辑模型参数和二元交互参数（BIP）。可以在 SourceForge 上下载一个示例，其中 DWSIM 物性包在 COCO/COFE 中用作性质和平衡计算器。




![](images/screens64/Snap0045.png)



##### 在兼容 CAPE-OPEN 的模拟器中使用脚本单元操作

如果在安装过程中注册了 DWSIM 类型，自定义单元操作（*Custom Unit Operation*）将以“IronPython Script Unit Operation”的名称公开给兼容 CAPE-OPEN 的模拟器。可以在 SourceForge 上下载一个示例，其中在 COCO/COFE 中使用脚本单元操作模拟一个简单的膜分离过程。




![](images/screens64/Snap0056.png)






![](images/screens64/Snap0044.png)



