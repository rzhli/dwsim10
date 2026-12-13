# 预先危险性分析 (PrHA)

#### 概述

预先危险性分析（PrHA，在巴西称为 APR）要回答以下问题：装置中储存了什么， 它如何泄漏出来，以及泄漏发生时周围的人员、 建筑物和设备会受到什么影响。其工作表的每一行都是一个事故假设：某一设备项 发生给定尺寸的泄漏，并列出其原因、操作人员如何发现、其后果、 频率、严重度以及二者组合得到的风险。CCPS 导则 \[1\] 介绍了该方法。

PrHA 小组通常凭经验填写后果和频率。 DWSIM 的 PrHA 则根据流程图计算它们。它从模拟中获取每个容器和管线的存量和 操作条件，在其上开设标准孔径，运行泄放模型和影响模型，并根据 结果编写工作表。当流程图带有 3D 装置模型时， DWSIM 知道每个设备项的位置，因此还能指出某一影响会波及哪些建筑物、 哪些区域属于危险区域、消防水能否到达每个设备项， 以及人员能否步行撤离。3D 窗口会在装置上显示上述每一项 结果。DWSIM 提出的所有内容都只是草稿：小组要审阅 工作表，修改不同意的内容，并对建议进行排序。

PrHA 是 DWSIM Patreon 2 级（Premium）的一部分，在经典界面和跨平台界面中 都可以使用。订阅生效后，**过程安全**（*Process Safety*）菜单中会出现 **预先危险性分析 (PrHA)**（*Preliminary Hazard Analysis (PrHA)*）条目。一个流程图包含一个 PrHA，它保存在 模拟文件中。每当团队修改 PrHA 时，DWSIM 都会将其保存在流程图中，顶部的 **保存**（*Save*）则可以按需执行同样的操作；但仍然必须保存模拟 文件才能保留它。窗口以及 DWSIM 在研究中写入的文字（危险、原因、影响和 建议）都跟随界面的语言。

#### 窗口

顶部的按钮有 **建立物料清单**（*Build the inventory*）、**保存**（*Save*）和 **导出到 Excel...**（*Export to Excel...*），旁边的 **提示**（*Hints*）按钮用于显示 和隐藏选项卡右侧的提示面板 （见第 [提示与审查](#sec:pha_hints) 节）。窗口底部的灰色行说明研究的进展：设备项、事故假设，以及采纳建议之后 每个风险类别中有多少事故假设。选项卡按照工作顺序分为六组 （表 [1](#tab:pha_tabs)）。当本节提到某个选项卡时，该选项卡 位于其所属的组中。



<a id="tab:pha_tabs"></a>



| **组** | **选项卡** | **内容** |
|:---|:---|:---|
| 装置 | 清单、区域、化合物数据 | 装置中有什么以及在哪里 |
| 泄放与影响 | 泄放、影响、建筑物 | 什么可能泄漏、其影响能到达多远以及会到达哪些建筑物 |
| 布局 | 总平面布置图、危险区域、建筑物选址、消防覆盖、逃生路线、风险图 | 取决于设备和建筑物位置的各项研究，以及装置的风险图 |
| 风险 | PrHA 工作表、风险矩阵、风险等值线 | 带有频率、严重度和风险的事故假设，以及装置的个人风险和社会风险 |
| 职业健康 | 工作点和组、噪声、化学品、热、手动阀门、高处作业、风险清单 | 在装置中工作的人员的每日暴露 |
| 设置 |  | 研究的假设条件 |

表 1: PrHA 窗口的选项卡分组。



当窗口中某个表格的宽度超过可用空间时，该表格会横向 滚动，并保持其列标题完整显示。如果屏幕宽度小于 1400 像素，窗口打开时会隐藏提示面板，以便 表格占用全部宽度。

#### 清单、区域和化合物数据

窗口打开时显示 **清单**（*Inventory*）选项卡。如果是新建的研究，单击 **建立物料清单**（*Build the inventory*）：DWSIM 读取流程图，将其拆分为设备项， 并运行研究的所有模型。底部的状态行显示 清单的建立时间。每当流程图或 3D 场地发生变化时，都要再次单击该按钮，以便 PrHA 采用新的条件。

表格中每个设备项占一行。一个容器是一个设备项， 3D 装置模型中从该容器引出的每条管线也各是一个设备项。DWSIM 给出每个设备项的容积、 其所含的液体和气体、其中有多少是易燃或有毒的、其 压力和温度、压力所储存的能量，以及发现的 危险。如果 DWSIM 必须估算容积（例如长度 取自 3D 布局的管线），它会用星号标记该容积。 选择一行后，下方的面板会结合该设备项的数值解释每项危险， 右侧的表格则列出该设备项中的化合物及 其类别。



<a id="fig:pha_inventory"></a>
![示例的“清单”（Inventory）选项卡：2 个区域中的 12 个设备项共存有 1945 kg 物料，全部为易燃物。](images/screens_pha/pha_00_inventory.png)

*图 1: 示例的“清单”（Inventory）选项卡：2 个区域中的 12 个设备项共存有 1945 kg 物料，全部为易燃物。*



**区域**（*Areas*）选项卡对设备项进行分组。这些区域就是 HAZOP 研究（第 [§](254-hazop.md#sec:hazop) 节）的节点：如果流程图带有 HAZOP 研究，PrHA 采用第一个研究的节点，否则采用 DWSIM 提出的节点。“设置”选项卡中的 **区域** 列表可以选择另一个研究或 所提出的节点。工作表、总平面布置图和逃生路线都会用到 这些区域。

影响模型需要每种化合物的燃烧极限、闪点和 自燃温度，毒性模型需要 接触限值和概率单位 (probit) 常数。**化合物数据**（*Compound data*）选项卡 显示这些数据及其来源。这些值来自随 DWSIM 提供的表格（NIOSH、EPA AEGL、DOE PAC 和 PubChem），概率单位常数则来自 荷兰绿皮书 \[2\]。该表格中的 AIHA ERPG 为空，因为 AIHA 仅允许将其用于非商业用途。在单元格中输入一个值即可在此流程图中替换 表格中的值，清空该单元格即可恢复 表格中的值。

#### 泄放

**泄放**（*Releases*）选项卡在每个设备项上开设标准孔径：6.4 mm 的小泄漏、 25 mm 的中泄漏、102 mm 的大泄漏以及破裂 （406 mm，如果管线内径更小则取管线内径）。容器从其 气相空间和液相空间泄漏，管线从一个点泄漏。对于 每个孔，DWSIM 给出泄出的相态、泄放速率、流动阻塞时孔处的 压力、可泄出的存量、泄放 持续时间、持续进入的进料，以及泄放类型。气体或 气液两相流体通过物性包的均相平衡喷嘴 模型计算，因此孔处的泄放速率和闪蒸与流程图采用相同的 热力学。液体按包含静压头的 Bernoulli 方程计算， 然后进行闪蒸。如果一次泄放在 3 分钟内释放 4536 kg，则该泄放为瞬时泄放 (API RP 581 \[3\])。

最后一列是泄放的年频率，取自荷兰紫皮书 \[4\] 的 表格：容器采用表 3.3，管线采用 表 3.7。紫皮书没有给出容器中孔和大孔的频率， 因此这些行的频率为零。DWSIM 仍会计算 它们的影响，但它们不计入风险，也不会成为 工作表中的行。

#### 影响

**影响**（*Effects*）选项卡在每种气象条件下跟踪每次泄放。立即 点火会产生喷射火 (Chamberlain)、池火或火球 （黄皮书 \[5\]）。延迟点火时，云团以闪火形式燃烧至 其燃烧下限，而云团中处于上下限之间的部分会 爆炸（TNO 多能法）。如果流体有毒，云团会扩展到其最毒化合物的 毒性限值。“设置”选项卡定义各种气象 条件。

对于每种影响，表格给出所用模型、火焰、液池 或火球的尺寸、参与的质量、到研究所设各水平的距离 （热辐射为 37.5、12.5 和 5 kW/m$^{2}$，超压为 0.3、0.1 和 0.03 bar， 云团为 LFL 及其一半）、到 1 % 和 50 % 致死率的距离、严重度和频率。**备注**（*Notes*） 列对结果进行解释，例如说明该影响为何具有该严重度。



<a id="fig:pha_effects"></a>
![“影响”（Effects）选项卡，选中了 V-100 气相空间大泄漏产生的火球。](images/screens_pha/pha_04b_effects_fireball.png)

*图 2: “影响”（Effects）选项卡，选中了 V-100 气相空间大泄漏产生的火球。*



选择一行并单击 **在 3D 中显示**（*Show in 3D*），或双击该行，即可在 3D 窗口中查看该影响。如果 3D 窗口未打开，DWSIM 会将其打开。该 窗口在泄漏的设备项处绘制火焰、液池、火球或云团， 在地面上按研究所设的各水平绘制圆环，并在其上方标注 影响的名称（图 [3](#fig:pha_3d_fireball)）。该影响 会一直显示在窗口中，直到显示另一个影响或单击 **清除 3D 视图**（*Clear the 3D view*）。云团沿“设置”选项卡中 **风向，3D 图中**（*Wind toward, in the 3D drawings*）给出的方向漂移，该方向以自 3D 模型 +X 轴起、逆时针计的角度表示。



<a id="fig:pha_3d_fireball"></a>
![3D 窗口中 V-100 大气体泄漏产生的火球，以及 37.5、12.5 和 5 kW/m<span class="math inline">\(^{2}\)</span> 的圆环。](images/screens_pha/pha_3d_fireball.jpg)

*图 3: 3D 窗口中 V-100 大气体泄漏产生的火球，以及 37.5、12.5 和 5 kW/m<span class="math inline">\(^{2}\)</span> 的圆环。*



#### 场地、建筑物和总平面布置图

PrHA 借助 DWSIM 根据流程图建立的 3D 装置模型，将各种影响 定位到装置中。建筑物、消火栓、集合点和 围栏来自 3D 窗口的场地，由建造栏放置。 PrHA 获取每座建筑物处的影响及其选址，统计每个 消火栓（*Fire Hydrant*）的水枪水流数，将每个紧急集合点（*Assembly Point*）作为逃生路线的 集合点，并将围栏作为场地边界、将其 大门作为出口。场地发生变化后，要再次单击 **建立物料清单**（*Build the inventory*），以便研究读取新的场地。

**建筑物**（*Buildings*）选项卡针对每座建筑物列出波及它的每个影响， 最严重的排在最前。各列给出泄漏、影响、 气象条件、泄漏点到建筑物的距离、建筑物处的 影响值（热辐射、超压或浓度）、建筑物内外人员的 死亡概率，以及爆炸中建筑物遭受严重破坏的 概率。

**总平面布置图**（*Plot plan*）选项卡从上方绘制装置，包括 3D 装置模型中的设备和 管线，以及场地的建筑物和围栏。 顶部的按钮选择显示内容（表 [2](#tab:pha_plot)）， **保存 PNG...**（*Save PNG...*）将图片写入文件。在所有模式下， 红色轮廓的建筑物表示其受到 1 % 致死率或严重破坏的影响。



<a id="tab:pha_plot"></a>



| **按钮** | **绘制内容** |
|:---|:---|
| 概览（*Overview*） | 每个设备项在其所有具有频率的泄漏和所有气象条件下最远的 1 % 致死率距离 |
| 在“影响”选项卡中选择的影响（*Effect picked in the Effects tab*） | 在“影响”选项卡中选中的影响的各水平及 1 % 致死率范围 |
| 危险区域（*Hazardous areas*） | 危险区域划分的各个分区 |
| 建筑物选址（*Building siting*） | 按决策着色的建筑物以及 API RP 753 的 1 区 |
| 消防水覆盖（*Fire water coverage*） | 消火栓、消防水炮和喷淋系统的覆盖范围，以及每个设备项的状态 |
| 逃生路线（*Escape routes*） | 从每座建筑物和每个工艺区域到集合点的路线 |

表 2: 总平面布置图的显示模式。





<a id="fig:pha_plot"></a>
![单个影响的总平面布置图：V-100 大气体泄漏产生的火球，以及场地的建筑物和围栏。](images/screens_pha/pha_06_plot_effect.png)

*图 4: 单个影响的总平面布置图：V-100 大气体泄漏产生的火球，以及场地的建筑物和围栏。*



#### 危险区域

**危险区域**（*Hazardous areas*）选项卡按 IEC 60079-10-1 \[6\] 对装置进行区域划分。 释放源为每个设备项的法兰、仪表接头、阀杆 和密封，均为二级释放源（只在 非正常操作时才会发生的泄漏）。对于每个释放源，DWSIM 取 附录 B 的孔径，在设备项的条件下计算流体的释放速率， 然后计算特征释放量。附录 C 的通风速度 给出稀释程度（高、中或低），稀释程度和 通风的有效性给出分区（附录 D）。图 D.1 中与该释放（射流、扩散或重气）相符的曲线给出 分区的范围。**备注**（*Notes*）列解释按标准所做的选择， “设置”选项卡中保存流量系数、LFL 的 安全系数、通风的有效性，以及装置是否阻挡 风。

**在 3D 中显示分区**（*Show the zones in 3D*）将每个 2 区绘制为其释放源周围的 黄色体积。该划分是危险区域划分 图纸的初步方案。小组仍需按照标准的要求，检查通风、每个释放源的等级 以及相互重叠的分区。

#### 建筑物选址

**建筑物选址**（*Building siting*）选项卡按照 API RP 752 \[7\]（永久性建筑物） 和 API RP 753 \[8\]（移动式建筑物）的要求，将 3D 场地的每座建筑物与 每个具有频率的情景进行核查。对于每座建筑物，DWSIM 求出 最严重的超压、热辐射和毒性剂量、建筑物内人员每年的个人风险、 建筑物的潜在生命损失 (PLL)，以及 一个决策。爆炸易损性取自 API RP 752 (2003) 和 CIA 的曲线，即 AIGA 093/16 \[9\] 所转载的曲线。判据 采用 HSE \[10\] 的规定：个人风险高于每年 $10^{-3}$ 时 不可容忍，低于每年 $10^{-6}$ 时可广泛接受。在 两者之间，必须将风险降低到合理可行的最低水平 (ALARP)。

前几列描述每座建筑物，并且可以编辑： 结构形式（从 API B1 木制拖车到 API B5 抗爆建筑物）、 建筑物是否为移动式、人员数量、建筑物每周 有人的小时数，以及每人每周在其中停留的小时数。 DWSIM 会为每类建筑物提出建议值。**原因**（*Reasons*）列 解释每个决策，**迁离**（*Move away*）列说明该建筑物需要离装置 再远多少，才能使风险达到每年 $10^{-6}$。



<a id="fig:pha_siting"></a>
![示例的“建筑物选址”（Building siting）选项卡。](images/screens_pha/pha_08_siting.png)

*图 5: 示例的“建筑物选址”（Building siting）选项卡。*



**在 3D 中显示建筑物**（*Show the buildings in 3D*）按决策为场地中的建筑物着色： 风险可接受时为绿色，ALARP 为琥珀色， 建筑物需要加固时为橙色，需要迁移时为红色，建筑物 无人时为灰色。每座建筑物都带有一个标签，显示其决策和 个人风险。

#### 消防水覆盖

**消防覆盖**（*Fire coverage*）选项卡将流程图中消防水管网的消火栓、软管卷盘、消防水炮和 喷淋喷头以及 3D 场地中的消火栓 与 PrHA 的设备项和火灾进行核查。对于每个设备项，DWSIM 求出其他设备项的火灾和其自身的火灾对其造成的最严重热辐射。 当热辐射超过冷却阈值时，该设备项表面需要 冷却水。当热辐射超过 32 kW/m$^{2}$ 时，水枪水流不再 足够，该设备项需要固定水喷淋系统。然后 DWSIM 沿软管的实际路径 并考虑水射流的射程，统计能到达该设备项的 消火栓和消防水炮的水流数。

中间的表格给出每个具有频率的火灾所需的消防水量： 该火灾使其温度超过阈值的每个设备项的冷却水量，加上 水枪水流量。其中最大者为装置的设计需水量，表格会 突出显示该值。最后一个表格列出 DWSIM 建议增设的出水口：为水流数不足的 设备项增设消火栓，在火灾热辐射太强、水枪人员无法靠近之处增设消防水炮， 为需要固定冷却的设备项增设喷淋系统。 **在 3D 中显示覆盖范围**（*Show the coverage in 3D*）将每个消火栓的覆盖范围绘制为地面上的蓝色 圆圈，并按状态为设备项着色。



<a id="fig:pha_coverage"></a>
![示例的“消防覆盖”（Fire coverage）选项卡，显示每个火灾所需的消防水量和建议增设的出水口。](images/screens_pha/pha_09_coverage.png)

*图 6: 示例的“消防覆盖”（Fire coverage）选项卡，显示每个火灾所需的消防水量和建议增设的出水口。*



PrHA 与装置的消防水管网（DWSIM 中的一个管网） 通过流程图共享结果。**发送到消防管网**（*Send to the fire network*）将 PrHA 的火灾、每个火灾开启的出水口及其 流量以及各项建议写入流程图。在管网的 **消防**（*Fire Protection*）窗口中，**Plant from the 3D Model** 在管网平面图中绘制 3D 模型的装置区域， **Add PrHA Suggestions** 从最近的节点引出新支路，添加每个建议的出水口， **Import PrHA Fires** 将 PrHA 的每个火灾转换为管网的一个情景， 该火灾的出水口按其所需流量 开启。此后再次建立 PrHA 的物料清单时， 覆盖范围计算会统计管网的出水口及其求解得到的流量。

#### 逃生路线

**逃生路线**（*Escape routes*）选项卡让人员从每座有人的建筑物 和每个工艺区域步行到 3D 场地的集合点。路线 绕开设备、建筑物和围栏，并经由大门 离开场地。DWSIM 先计算不受任何危险影响的路线，然后针对 触及岗位或其路线的每个危险区域重新计算：火灾热辐射超过 4.73 kW/m$^{2}$ 的区域（API Standard 521 \[11\] 对 逃生人员规定的限值）、火球，或在风吹向岗位时绘制的易燃或有毒 云团。人员在 60 s 的反应时间后以 1.2 m/s 的速度步行。每条 路线最后都给出一个状态（表 [3](#tab:pha_escape)）。



<a id="tab:pha_escape"></a>



| **状态** | **含义** |
|:---|:---|
| 畅通（*Clear*） | 路线不触及任何危险区 |
| 绕行（*Detour*） | 路线绕开危险区，“绕行”列给出路线增加的长度 |
| 穿越危险区（*Crosses the zone*） | 唯一的路线穿越该危险区 |
| 来不及撤离（*No time to leave*） | 人员起始位置在危险区内，离开危险区所需的时间超过该影响所允许的时间 |
| 无安全集合点（*No safe muster point*） | 危险区覆盖了所有集合点 |
| 在建筑物内避难（*Shelter in the building*） | 火球或云团经过时人员留在建筑物内，建筑物选址计入其风险 |

表 3: 逃生路线的状态。



**在 3D 中显示路线**（*Show the routes in 3D*）在场地上绘制路线：不受危险影响的 路线为绿色，绕行路线为橙色，穿越危险区或 撤离太晚的路线为红色。总平面布置图的 **逃生路线**（*Escape routes*）按钮 从上方绘制同样的路线（图 [7](#fig:pha_escape)）。



<a id="fig:pha_escape"></a>
![总平面布置图上示例的逃生路线。](images/screens_pha/pha_06_plot_escape.png)

*图 7: 总平面布置图上示例的逃生路线。*



#### 工作表和风险矩阵

**PrHA 工作表**（*PrHA worksheet*）选项卡中每个事故假设占一行：即每个 设备项的每个具有频率的泄漏。DWSIM 根据其他选项卡的结果 提出每一列的内容（表 [4](#tab:pha_columns)）。



<a id="tab:pha_columns"></a>



| **列** | **DWSIM 填写的内容** |
|:---|:---|
| 危险（事故假设）（*Hazard (accident hypothesis)*） | 孔径、流体、泄漏位置和泄放速率 |
| 原因（*Causes*） | 该尺寸孔的典型原因，以及紫皮书中其通用频率的出处 |
| 检测（*Detection*） | 流程图中该设备项上能发现泄漏的仪表、现场操作员，以及已安装的气体探测器 |
| 影响（*Effects*） | 泄漏的各种影响及其到 5 kW/m$^{2}$、1 % 致死率、LFL 的一半和 0.03 bar 的距离 |
| 频率、严重程度、风险（*Frequency, Severity, Risk*） | 泄漏的频率等级、其影响的最严重等级，以及风险矩阵对这一组合给出的风险 |
| 推荐（*Recommendations*） | 适合这些影响及其所波及建筑物的措施 |
| 之后的频率、之后的严重程度、之后的风险（*Frequency after, Severity after, Risk after*） | 采取建议措施后的等级 |

表 4: PrHA 工作表的各列。





<a id="fig:pha_worksheet"></a>
![示例的 PrHA 工作表。](images/screens_pha/pha_11_worksheet.png)

*图 8: 示例的 PrHA 工作表。*



这些建议内容只是草稿。在单元格中输入内容即可用小组的文本替换建议内容： 仍保留建议内容的单元格以蓝色显示。清空 单元格即可恢复建议内容。研究会保留小组填写的内容， 再次建立物料清单时也会保留。

研究的默认风险矩阵有五个频率等级和四个 严重程度等级（表 [5](#tab:pha_matrix)）。风险分为 *可容许*（*Tolerable*）、*中等*（*Moderate*）和*不可容许*（*Not tolerable*）。对于可容许的风险， 保留现有的安全措施；对于中等风险，在可行时 予以降低；对于不可容许的风险，必须在装置投运之前 予以降低。频率等级的界限值在“设置” 选项卡中。



<a id="tab:pha_matrix"></a>



| **频率** | **每年** | **严重程度** | **含义** |
|:---|:---|:---|:---|
| A，极不可能 | 低于 $10^{-4}$ | I，可忽略 | 不会造成人员伤害，损坏局限于装置内 |
| B，很少 | $10^{-4}$ 至 $10^{-3}$ | II，轻微 | 有人员伤害但无死亡（影响波及人员处的致死率低于 1 %） |
| C，不太可能 | $10^{-3}$ 至 $10^{-2}$ | III，严重 | 场地内致死率达到 1 % 或以上 |
| D，可能 | $10^{-2}$ 至 $10^{-1}$ | IV，灾难性 | 场地边界以外或有人建筑物内致死率达到 1 % 或以上 |
| E，频繁 | $10^{-1}$ 或以上 |  |  |

表 5: 默认风险矩阵的频率等级和严重程度等级。



DWSIM 无法知道每项建议能使频率或严重程度降低多少， 因此“之后”（*after*）各列开始时与之前各列的等级 相同。小组在接受建议后再设定这些等级。**风险 矩阵**（*Risk matrix*）选项卡统计每个单元格中的事故假设数量（采取建议措施之前和之后）， 其下方的图例给出各等级。

#### 风险等值线和 F-N 曲线 {#sec:pha_risk}

工作表对每个事故假设单独评级。**风险**（*Risk*）组的 **风险等值线**（*Risk contours*）选项卡则像定量风险分析那样将所有情景累加起来 \[4, 12\]。对于装置周围的每个地点， 它将一个始终待在那里的人的死亡概率对每次泄漏、每种后果和每种气象条件 求和，从而得到每年的个人风险。喷射火、池火、火球和爆炸作用于设备项 周围。闪火和有毒气云顺风飘移，所以它们在某一地点造成的风险取决于 风吹向该地点的频率，而这一频率由设置中的风玫瑰图给出。DWSIM 在网格上对风险求和， 并在每年 $10^{-3}$ 到 $10^{-9}$ 之间的每个数量级上绘制等值线。

选项卡左侧的表格给出围栏处和每栋建筑物处的风险：户外人员的位置风险、 按建筑物选址的方式计算的建筑物内人员的人员风险、准则以及 分类（不可容许、降低（ALARP）或可忽略）。其下方的表格 列出装置周围的人员：场地中有人占用的建筑物（按室内计算）、每个工艺区域（按户外计算）， 以及团队添加的地点，例如村庄、道路或停车场，并给出其位置、半径、人数、 在场时间以及他们是否在室内。右侧的图表是 F-N 曲线，即导致 $N$ 人或更多人死亡的事故每年的频率， 并与社会风险的不可容许线和可忽略线进行比较；其下方的表格列出构成该曲线的事件。DWSIM 跟踪每种 影响，直到死亡概率降到百万分之一，所以如果风险低于各频率之和乘以 $10^{-6}$， 就无法与零区分开来，低于该分辨率的 等值线会被省略。



<a id="fig:pha_risk"></a>
![示例的风险等值线（<em>Risk contours</em>）选项卡：围栏处和建筑物处的风险、装置周围的人员以及 F-N 曲线。](images/screens_pha/pha_15_risk.png)

*图 9: 示例的风险等值线（<em>Risk contours</em>）选项卡：围栏处和建筑物处的风险、装置周围的人员以及 F-N 曲线。*



**在总平面布置图上显示**（*Show on the plot plan*）会绘制每个数量级的色带以及 等值线、围栏和地点，**在 3D 中显示等值线**（*Show the contours in 3D*） 会在 3D 窗口的地面上绘制相同的色带 （图 [10](#fig:pha_3d_risk)）。风险的设置包括风玫瑰图 （风从 8 个方向中每个方向吹来的时间比例）、 3D 场地的北向、网格单元、公众个人风险 （默认每年 $10^{-5}$ 为不可容许，$10^{-6}$ 为可忽略）以及 F-N 线（默认为 $F = 10^{-3}/N^{2}$ 和 $F = 10^{-5}/N^{2}$）。准则的 默认值是二手资料所引用的 CETESB P4.261 \[12\] 中的数值， 所以请对照适用于该装置的版本核对这些数值。



<a id="fig:pha_3d_risk"></a>
![3D 窗口中示例的个人风险等值线。](images/screens_pha/pha_3d_risk.jpg)

*图 10: 3D 窗口中示例的个人风险等值线。*



#### 职业健康 {#sec:pha_health}

事故是罕见事件。运行装置的人员每天也会以小剂量接触装置中的 有害因素：阀门和机器的噪声、从管件泄漏出来的蒸气、高温设备的热量， 以及操作手动阀门所需的用力。窗口的 **职业健康**（*Occupational health*） 组利用同一个流程图、同一个 3D 装置模型和同一个场地来估算这些暴露。这些结果是基于模型的估算， 用于规划测量和控制措施，并不能代替 标准所要求的测量。

##### 研究的标准

**职业健康：采用和引用的标准**（*Occupational health: standards applied and cited*）设置用于选择 各选项卡所采用和引用的标准（表 [6](#tab:pha_frames)）。如果 界面使用巴西葡萄牙语，新研究会采用巴西标准体系， 而在其他语言中会采用国际标准体系。噪声、扩散和热量的物理计算 不会随标准体系改变， 只有准则、名称和引用会改变。



<a id="tab:pha_frames"></a>



| **标准体系** | **噪声** | **热量** | **清单和风险图** |
|:---|:---|:---|:---|
| 巴西 | NR-15 Anexo 1（$q=5$）和 NHO-01（$q=3$）\[15, 17\] | NHO-06 的 IBUTG、NR-15 Anexo 3 以及 NR-09 的行动水平 \[15, 16, 18\] | NR-1 的 PGR 清单，NR-5 的风险图 \[24, 25\] |
| 国际 | 85 dB(A)，$q=3$（ACGIH TLV，ISO 9612）\[26\] | ISO 7243 的 WBGT，ACGIH TLV \[19, 26\] | ISO 45001 的风险清单 \[27\] |
| 美国 | OSHA PEL（$q=5$）和 NIOSH REL（$q=3$） | ISO 7243 的 WBGT，NIOSH REL \[19\] | ISO 45001 的风险清单 \[27\] |

表 6: 职业健康研究的标准体系。



##### 工作点和暴露组

工作点是人员停留的地点，而相似暴露组是一组任务相同、 因此暴露也相同的工作人员。每个组都有一个基地，在任务以外的时间留在那里， 还有自己的任务：在一个点的停留，或者经过多个点的巡检，并给出在每个点的分钟数、 每个班次的次数以及每隔多少个班次进行一次。任务可以 打开工艺系统（取样、排液、更换过滤器、清管、维修或 装车），并且有一种活动，从休息到极重体力劳动。 **工作点和组**（*Work points and groups*）选项卡中的 **根据装置提出**（*Propose from the plant*） 会在场地中每栋有人占用的建筑物内以及人员会前往的每个设备项旁边添加一个点， 并添加控制室操作员组和 现场操作员组，后者每个班次对各设备项巡检两次。如果再次按下 该按钮，DWSIM 只会添加缺少的内容，团队 删除或移动过的点会保持团队留下的状态。

**化合物数据**（*Compound data*）选项卡包含化学品暴露所使用的 职业接触限值：NR-15 Anexo 11、NIOSH REL 和 OSHA PEL。 ACGIH TLV 的版权归 ACGIH 所有，所以 DWSIM 不提供这些数值，团队 可以自行输入。

##### 噪声

**噪声**（*Noise*）选项卡计算流程图中调节阀的声功率（气体按 IEC 60534-8-3，液体按 IEC 60534-8-4 \[13, 14\]）， 按功率计算泵、压缩机和膨胀机的声功率（Bies and Hansen）， 并按风机叶尖速度计算空冷器的声功率。然后它按 ISO 9613-2 \[20\] 将声音传播到 地面，按 63 Hz 到 8 kHz 的倍频程计算，并考虑 距离、空气吸收、地面以及大型设备和建筑物的 屏障作用。团队可以输入制造商给出的声功率、 将某个声源排除在外，或者添加一个 DWSIM 不建模的声源，例如 火炬或加热炉。每个组的每日剂量按其在每项任务都会进行的那一天的班次计算， 并与标准体系的准则进行比较，行动 水平为 50 % 的剂量。总平面布置图和 3D 窗口以 5 dB(A) 为间隔的色带 绘制噪声地图。



<a id="fig:pha_noise"></a>
![示例的噪声（<em>Noise</em>）选项卡：声源、各组的每日剂量以及工作点处的声级。](images/screens_pha/pha_17_noise.png)

*图 11: 示例的噪声（<em>Noise</em>）选项卡：声源、各组的每日剂量以及工作点处的声级。*



##### 化学品

**化学品**（*Chemicals*）选项卡根据每个设备项的管件（阀门、泵和压缩机的密封、 安全阀、连接件、开口管线和取样接口）、管件的介质以及 EPA-453/R-95-017 \[21\] 的平均排放系数估算其无组织排放。对于户外的工作点， 它采用高斯烟羽模型将排放扩散过去，气象条件取风速最低的那一种，风向取对每个点 最不利的方向；对于装有设备的建筑物内的工作点，则采用充分混合的箱式模型。打开工艺系统的任务 会按 AIHA 的双区模型在工作人员的近场叠加其峰值。 组的暴露是其班次内的时间加权平均值以及 15 分钟峰值， 如果班次超过 8 小时，限值会按 Brief and Scala 模型降低。对于 混合物，将每种组分与其限值之比相加。判定结果将 暴露与标准体系的限值进行比较：超过限值、超过行动 水平（限值的一半）或低于行动水平。

##### 热量

**热量**（*Heat*）选项卡找出 3D 装置模型中温度比空气高 5 °C 以上的热表面及其保温层，并在每个 工作点计算空气温度、平均辐射温度、黑球 温度（ISO 7726）和自然湿球温度（Liljegren et al.），并由此得到 WBGT \[19\]。如果设置中给出了太阳辐照度，户外的点会受到日照； 而装有热设备的建筑物内的点会采用 建筑物内较热的空气温度。限值针对的是工作中最热的一小时，所以 DWSIM 选取每个组班次中超出其自身活动对应限值最多的 60 分钟， 并将这些分钟的平均 WBGT 和 代谢率 $M$（单位为 W）与限值 $56.7 - 11.5\log_{10}M$ 以及 行动水平 $59.9 - 14.1\log_{10}M$ 进行比较。这些数值也是 NR-15 Anexo 3 和 NR-09、ACGIH TLV 和行动限值以及 NIOSH REL 和 RAL 的数值，所以 它们在三个标准体系中相同。



<a id="fig:pha_heat"></a>
![示例的热量（<em>Heat</em>）选项卡：热表面、各组最热的一小时以及工作点处的热环境。](images/screens_pha/pha_19_heat.png)

*图 12: 示例的热量（<em>Heat</em>）选项卡：热表面、各组最热的一小时以及工作点处的热环境。*



##### 手动阀门

**手动阀门**（*Manual valves*）选项卡按 ABS Guide for Ergonomic Notations \[22\] 和 EN 12570 \[23\] 检查 3D 装置模型中的手动阀门。对于每个阀门， DWSIM 找出操作员站立的表面（地面，或距阀门 600 mm 以内的 平台），并判断操作员是否必须越过 栏杆去操作。它将手轮或手柄在该表面以上的高度 与该阀门类别对应的高度区间进行比较，并将轮缘处的力 与起始开启阀门的 450 N 以及 EN 12570 的操作力进行比较。 该力来自根据关闭阀门上的压力对扭矩进行的筛选估算， 直到团队输入制造商给出的数值为止。判定结果为 *需要更改*（*Needs a change*）、*应改进*（*Should be improved*）或 *良好*（*Fine*）， 检查结果会说明如何解决阀门的问题。

当装置的排液系统绘制在 3D 窗口中时，其排液阀与其他阀门一样是手动阀门。排液很少打开，只用于维护， 因此其阀门属于 3 类。每个排液点的第一个阀门还说明 排液点排放什么以及去向何处。如果会燃烧或有毒的流体被送到 开口漏斗，或者高于双截断压力的危险排液只设一个阀门， 就需要整改，因为通常的做法是采用密闭排液和两个 串联的阀门。热于 60 °C 的排液应予改进， 因为流体会灼伤溅到的皮肤（ISO 13732-1 \[32\]）： 操作员需要手套和面罩，或者排液点需要冷却器。

低于 0 °C 的排放应予改进，因为阀门及其 管线会结冰，低温会冻伤皮肤（ISO 13732-3 \[33\]）：操作员 需要隔热手套和面罩。低于 $-29$ °C 的排放需要更改，因为普通排放系统的碳钢 在低于 ASME B31.3 \[34\] 对未做冲击试验的碳钢所规定的限值时会变脆。 这样的排放需要低温排放罐或汽化器，或者 在排放前先让容器升温。

##### 高处作业

**高处作业**（*Work at height*）选项卡列出了 3D 装置模型的平台、直梯和 斜梯：高大容器的各圈平台、 DWSIM 在高于 1.83 m 的阀门处增设的平台，以及用户 绘制、从建议中接受，或在导入的模型或点云中 找到的登高设施。“来源”列说明每个位置的出处。坠落高度大于 0.5 m 的 平台需要 1.1 m 高的扶手、中间栏杆和踢脚板 （ISO 14122-3 \[29\]）。攀爬高度大于 3 m 的直梯需要护笼或 防坠落系统；高于 10 m 时，直梯分为错开的梯段，每段不超过 6 m（ISO 14122-4）。斜梯的坡度为 20 到 45 度， 宽度至少为 600 mm。节流阀门的操作很频繁， 因此用斜梯到达比用直梯更好（ISO 14122-1）。根据 NR-35 \[30\]，高于 2 m 的位置属于高处 作业。到达某个位置以及每个手动阀门所需的时间是筛选数值： 从控制室出发，沿比直线长 30 % 的路线步行，上梯需要 5 s， 直梯的攀爬速度为 0.25 m/s，斜梯为 0.35 m/s。

当绘制了装置的泄放系统时，火炬列（*Flare*）会按 API 521 \[31\] 的简单方法，给出高架火炬在燃烧峰值泄放时各位置的 辐射：气体热量的 20 % 从烟囱顶端的一点辐射出来， 不考虑风和日照。人员可以停留的位置，辐射不超过 1.58 kW/m$^2$； 可以作业 2 到 3 分钟的位置，辐射不超过 4.73 kW/m$^2$；可以作业最多 30 s 的位置，辐射不超过 6.31 kW/m$^2$，因此辐射高于 4.73 kW/m$^2$ 的位置需要整改，辐射高于 1.58 kW/m$^2$ 的位置应予 改进。封闭式地面火炬的火焰保持在其壳体内，因此 研究不计算它的辐射。排向大气的泄放阀放空管 末端比 15 m 范围内的平台高 3 m，不满足这一要求的平台需要整改。

##### 风险清单

**风险清单**（*Risk inventory*）选项卡（巴西框架中为 **PGR 清单**（*PGR inventory*）） 把其他选项卡的结果汇总为一份清单：对于每个组，当该组在装置中工作时，清单包括其 噪声、热、其吸入的每种化合物及其混合物、手动阀门、 高处作业、排液和火炬辐射，并给出来源、可能的危害 以及暴露与限值的对比。DWSIM 根据暴露超出限值的程度，按 AIHA 策略 \[28\] 的暴露等级把可能性评为 1 到 4，并根据因子的危害，按同一策略的 健康影响等级把严重度评为 1 到 4。风险等级为二者的乘积： 不超过 3 为低，不超过 6 为中，不超过 9 为高，从 12 起为严重。当 DWSIM 的评级不适用时，团队 自行输入评级、现有的控制措施 和计划中的行动，研究只保留团队输入的内容，因此 清单会随其他选项卡的每次更改而更新。



<a id="fig:pha_pgr"></a>
![示例的风险清单及其概率和严重度矩阵。](images/screens_pha/pha_21_pgr.png)

*图 13: 示例的风险清单及其概率和严重度矩阵。*



#### 风险图 {#sec:pha_riskmap}

风险图是一张装置图纸，在人员会接触风险的每个地点画有一个圆圈， 并张贴在每个区域的入口处。其颜色来自 NR-5 的 Portaria 25/1994 \[25\]：绿色表示物理风险，红色表示化学风险，棕色 表示生物风险，黄色表示人机工效风险，蓝色表示事故风险。每个圆圈 按风险的严重度分为小、中或大，同一 地点、同一大小的风险共用一个分成扇区的圆圈。**布局**（*Layout*）组的 **风险图**（*Risk map*）选项卡（在巴西标准体系中为 **风险图（NR-5）**（*Risk map (NR-5)*））根据研究中已有的内容 提出各项风险：噪声源、热表面和 冷表面、设备项中的有毒和腐蚀性组分、工作点处的暴露、 手动阀门、每个含有可燃物料的设备项的火灾和爆炸、 按 TNT 当量计的每个容器的压力、旋转机械、高于 4 m 的设备，以及场地的控制室、 仓库、维修车间、变电站和大门。 安全委员会（在巴西为 CIPA）审查风险图：它会修改某项风险的大小或 文字，将不适用的风险搁置，并添加自己的风险。



<a id="fig:pha_riskmap"></a>
![示例的风险图（<em>Risk map</em>）选项卡：DWSIM 在 6 个地点提出的 10 项风险。](images/screens_pha/pha_22_risk_map.png)

*图 14: 示例的风险图（<em>Risk map</em>）选项卡：DWSIM 在 6 个地点提出的 10 项风险。*



**在总平面布置图上显示**（*Show on the plot plan*）会在每个地点下方绘制圆圈， **在 3D 中显示**（*Show in 3D*）会为每项风险在地面上绘制一个圆环，颜色为 其所属组的颜色（图 [15](#fig:pha_3d_riskmap)）。**保存海报...**（*Save the poster...*）会将 风险图写到 A3 横向页面上，格式为 PDF 或 PNG，其中包含平面图和 风险表（图 [16](#fig:pha_poster)）。**文档格式...** (*Document form...*) 位于 **导出到 Excel...** 旁边，用于选择工作簿和海报的格式（Petrobras N-381 或 ISO 7200），并填写其字段（第 [文档格式](247-cadcraft.md#sec:document_forms) 节）。



<a id="fig:pha_3d_riskmap"></a>
![3D 窗口中示例的风险图。](images/screens_pha/pha_3d_risk_map.jpg)

*图 15: 3D 窗口中示例的风险图。*





<a id="fig:pha_poster"></a>
![A3 页面上示例的风险图海报。](images/screens_pha/pha_22b_poster.png)

*图 16: A3 页面上示例的风险图海报。*



#### 设置与导出

**设置**（*Settings*）选项卡包含研究的每一项假设： 使表面被视为热表面或冷表面的温度、毒性准则、区域、 孔径、流量系数、气象条件、 环境温度和湿度、泄放高度、热辐射和 超压等级、爆炸强度、无围堰液池的深度、 最长泄放时间和最长暴露时间、建筑物的换气次数、 场地边界、3D 图中的风向，以及 频率类别的界限。再往下是危险 区域、建筑物选址、消防水、逃生路线、风险 等值线和职业健康研究的设置。按 **应用并重新建立**（*Apply and build again*）即可用新的数值运行研究。

**导出到 Excel...**（*Export to Excel...*）将整个研究写入一个工作簿，每个部分一个 工作表：物料清单、区域、各设备项的组分、 化合物数据、泄放、影响及其区域、建筑物、 PrHA 工作表、风险矩阵、危险区域、建筑物选址 及其贡献、消防覆盖、消防水需求、逃生 路线和建议的出口、个人风险、人口和 F-N 曲线、噪声源和噪声剂量、化学品源和化学品暴露、 热源和热应激、手动阀门、风险清单以及 风险图。如果研究中有来自 AI 助手的条目，工作簿会将 它们列在 **AI辅助项目**（*AI-assisted items*）工作表中。

结果（*Results*）菜单中的报告（*Report*）窗口为研究中每个有结果的部分 提供一个章节：**定量风险**（*Quantitative risk*）、**职业噪声**（*Occupational noise*）、**职业化学品暴露**（*Occupational chemical exposure*）、**职业热应激**（*Occupational heat stress*）、**手动阀门的人机工效**（*Ergonomics of the manual valves*）、**职业风险清单**（*Occupational risk inventory*）和 **装置风险图**（*Risk map of the plant*），每个章节都包含其总平面布置图、 表格和方法。

#### 提示与审查 {#sec:pha_hints}

PrHA 窗口具有与 HAZOP 窗口相同的 **提示**（*Hints*）面板 （见第 [提示与审查](254-hazop.md#sec:hazop_hints) 节）。当工作表的某一行或选址中的某座建筑物 有未处理的提示时，其行标题中会显示一个灯泡：黄色表示 信息，如果其中一条提示是警告则为橙色。面板在“PrHA 工作表”选项卡中显示 所选行的提示，在“建筑物选址”选项卡中显示所选 建筑物的提示，在其他选项卡中则显示整个研究的 提示。顶部的 **提示** 按钮统计未处理提示的数量。

DWSIM 的检查能发现以下问题：选址要求加固或迁移、但工作表的建议 中未提及的有人建筑物；位于某一情景危险区内的每个集合点； 所需水量超过消防出水口供水量的最大火灾；采取建议措施后比之前更差、 或者更低但没有说明的等级；最高严重程度的行 没有隔离存量的建议；小组给出的等级 与 DWSIM 的等级相差两级或以上；以及某个节点的 HAZOP 建议 未在其 PrHA 行中提及。**搁置**（*Set aside*）用于去除小组已经 权衡过的发现，**显示该行**（*Show the row*）则转到提示所对应的行或 建筑物。

面板下方的按钮会就所选内容向 DWSIM AI 助手发送请求： **审查此假设**（*Review this hypothesis*）（或 **审查此 建筑物**（*Review this building*）、**审查研究**（*Review the study*））、**缺少什么？**（*What’s missing?*）和 **质疑各类别**（*Challenge the categories*）。助手将其意见作为提示写入 面板，每条都附有依据。助手关于某一行的提示 可以附带对该行的修改：DWSIM 添加到原因、检测、 建议或备注中的文本，以及它设定的等级。只有当小组单击 **接受 更改**（*Accept the change*）时，DWSIM 才会将修改写入该行。



<a id="fig:pha_hints"></a>
![示例中事故假设 3 的提示：一个严重程度为 IV 的行没有隔离存量的建议。](images/screens_pha/pha_14_hints.png)

*图 17: 示例中事故假设 3 的提示：一个严重程度为 IV 的行没有隔离存量的建议。*



#### 示例：两级分离装置

示例是 HAZOP 研究中的两级分离装置 （第 [§](254-hazop.md#sec:hazop) 节）：30 bar 的进料进入 V-100，其液体 经 LV-100 进入 8 bar 的 V-200。其场地在 3D 窗口中建立，包括 V-100 以东 36 m 处的控制室、以北 45 m 处位于拖车内的装置办公室、 以西 32 m 处的仓库、东南方向 130 m 外的行政楼、 两个消火栓、以西 90 m 处的集合点，以及一道 120 m × 120 m、 西侧设有大门的围栏。

清单中 2 个区域共有 12 个设备项，存有 1945 kg 物料，全部为 易燃物（图 [1](#fig:pha_inventory)）。V-100 在 29 bar g 和 31.5 °C 下存有 1067 kg 液体和 117 kg 气体，其危险为 *易燃*（*Flammable*）、*高于闪点*（*Above flash point*）、*闪蒸液体*（*Flashing liquid*）和 *压力*（*Pressure*）。V-100 气相空间的小泄漏以 0.18 kg/s 的速率泄放， 频率为每年 $7.4\times10^{-5}$；破裂时在 0.2 s 内以 707 kg/s 的速率泄放， 频率为每年 $3.5\times10^{-6}$。表 [7](#tab:pha_example_effects) 列出了部分 影响。



<a id="tab:pha_example_effects"></a>



| **影响** | **影响范围** | **严重程度** |
|:---|:---|:---|
| 喷射火，V-100 气相空间小泄漏，D 5 m/s | 2.6 m 处为 5 kW/m$^{2}$（火焰长 6.5 m） | II 轻微 |
| 池火，V-100 液相空间小泄漏，D 5 m/s | 9.7 m 处为 12.5 kW/m$^{2}$，10.5 m 处致死率为 1 % | III 严重 |
| 火球，V-100 气相空间大泄漏 | 47.1 m 处为 12.5 kW/m$^{2}$，81 m 处为 5 kW/m$^{2}$ | III 严重 |
| 闪火，V-200 气相空间小泄漏，F 1.5 m/s | 11.7 m 处达到 LFL (3.31 %)，16.5 m 处达到 LFL 的一半 | III 严重 |
| 爆炸，V-100 气相空间小泄漏，D 5 m/s | 8.7 m 处为 0.1 bar，23.8 m 处为 0.03 bar | II 轻微 |

表 7: 示例的部分影响。



危险区域划分找到 35 个释放源：其中 22 个 形成最远达 3.6 m 的 2 区，13 个的范围可以忽略。在 建筑物选址中（图 [5](#fig:pha_siting)），控制室的 个人风险为每年 $1.6\times10^{-5}$，决策为 *降低（ALARP）*（*Reduce (ALARP)*）；爆炸占其风险的 99 %。装置办公室是位于 API RP 753 的 1 区内的轻型 木制拖车，其决策为 *迁移*（*Relocate*）。仓库无人，行政 楼的个人风险为每年 $2.0\times10^{-6}$，决策为 *降低（ALARP）*。所有建筑物的 潜在生命损失为每年 $4.7\times10^{-4}$。

两个消火栓都能到达 V-100 和 V-200，但 V-100 的池火对 V-100 造成 139.1 kW/m$^{2}$ 的热辐射，V-200 的喷射火对 V-200 造成 149.5 kW/m$^{2}$ 的热辐射， 因此两个容器都需要固定冷却，DWSIM 建议在每个容器上设置 喷淋系统。设计火灾是 V-100 气相空间破裂产生的火球， 它需要 223 L/min 的冷却水和 1900 L/min 的水枪水流，即在火灾持续的 120 分钟内需要 255 m$^{3}$ 的水 （图 [6](#fig:pha_coverage)）。逃生路线涉及 5 个岗位、1 个集合 点和 24 个危险区。在 F 类气象条件下，管线 8 破裂产生的闪火会覆盖 唯一的集合点，因此建议在装置的另一侧增设 第二个紧急集合点。

工作表中有 28 个事故假设（图 [8](#fig:pha_worksheet)）：7 个 为可容许，21 个为中等，矩阵中没有 不可容许的风险。对于频率为 A、严重程度为 IV 的 V-100 气相空间破裂， DWSIM 建议设置带报警的可燃气体探测器、用于隔离 V-100 存量的 远程操作切断阀、被动 防火保护和邻近设备的冷却、对控制室 选址的复核，以及对场地边界以外公众风险的 定量风险分析。提示面板的检查发现： 装置办公室必须迁移，管线 8 的闪火覆盖了 唯一的集合点，并且四个严重程度为 IV 的行的建议中没有远程 操作切断阀。

风险等值线统计了 172 个具有频率的情景 （图 [9](#fig:pha_risk)）。最高的个人风险为每年 $1.7\times10^{-4}$，出现在设备项处，围栏处达到每年 $6.9\times10^{-6}$，处于公众准则的 ALARP 区间内。控制室的位置风险为每年 $2.2\times10^{-5}$， 人员风险为每年 $5.1\times10^{-6}$。F-N 曲线最高到 6 人死亡，这来自 F 类气象条件下管线破裂引起的爆炸， 并且曲线始终处于 ALARP 区间内，潜在生命损失为每年 $1.9\times10^{-4}$。

当 DWSIM 提出工作点和组时，它添加了 5 个点和两个 组。五个调节阀是仅有的噪声源：PV-200 是 最响的，声功率为 89.7 dB(A)，地图上的最高声级为 80.1 dB(A)，位于其旁边（图 [11](#fig:pha_noise)）。17 个排放点 总共泄漏 0.632 kg/h，两个组吸入的正己烷分别为 0.076 和 0.078 ppm， 而 NIOSH REL 为 50 ppm。V-100 是唯一的热表面，温度为 31.5 °C，两个组最热的一小时的 WBGT 都为 22.5 °C，而限值分别为 30.8 和 30.0 °C （图 [12](#fig:pha_heat)）。唯一的手动阀门 FV-100 的手轮位于 地面以上 2020 mm，这个高度够不着，所以它需要一个平台、一个 链轮或一根加长阀杆。风险清单有 17 项风险， 除了现场操作员的手动阀门风险为高以外，其余都为低 （图 [13](#fig:pha_pgr)）。风险图在 6 个地点有 10 项风险：2 项为大， 5 项为中，3 项为小（图 [14](#fig:pha_riskmap)）。

#### 限制

- 频率采用 Purple Book 的通用频率。该书中没有容器的中孔和 大孔的频率，所以它们不会成为 工作表中的行。

- 影响模型是平坦地面上的筛选模型。气云 采用高斯烟羽模型，爆炸采用 TNO 多能法， 整个装置使用一个爆炸强度。

- 位置来自 3D 装置模型和 3D 窗口中的场地。如果体积或长度是 DWSIM 根据布局估算的，就会带有一个 星号。

- 危险区域划分是初步提议，团队 在将其用于图纸之前要对照标准进行核对。

- DWSIM 不知道一项建议会使频率或 严重度降低多少，所以由团队设定采纳建议之后的类别。

- PrHA 的工作表可以导出到 Excel 工作簿。报告窗口 有定量风险、职业健康研究和 风险图的章节，但没有工作表的章节。

- 个人风险是针对一个不撤离的户外人员， 利用平坦地面上的筛选模型计算的，所以这些等值线是 用于选址和土地使用规划的初步估算。

- 职业暴露是基于模型、针对正常运行的装置 得出的估算。排放系数描述的是没有泄漏 检测与修复计划的装置，热量选项卡只采用一组气象 条件，而阀门的扭矩是筛选估算值。团队 在针对高等级和严重等级的风险采取行动之前，要用测量加以核实。

- 风险清单和风险图涵盖 DWSIM 能够 在研究、3D 装置模型和场地中找到的有害因素。振动、辐射、 受限空间、皮肤接触和任务风险都不在其中，所以 由团队添加它们。

#### 参考文献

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

