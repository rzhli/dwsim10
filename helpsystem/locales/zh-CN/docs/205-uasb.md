# UASB 反应器和后处理

**UASB反应器**（*UASB Reactor*）有两种模式。经验模式采用 Chernicharo 的 COD 和 BOD 去除关联式，


\[
E_{COD}=1-0.68\,\mathrm{HRT}^{-0.35},\qquad E_{BOD}=1-0.70\,\mathrm{HRT}^{-0.50}\quad(\mathrm{HRT\ in\ h}),
\]


或者采用设定的去除率，并计算观测污泥产率、硫酸盐还原（每 kg S 对应 2 kg COD）， 按 NBR 12209 检查污水温度下的停留时间、 上升流速和高度。其甲烷平衡遵循 Lobato 的方法：由去除的 COD 产生的甲烷 被分为以 1.2 倍亨利饱和度溶解在出水中的甲烷、 废气、泄漏和回收的甲烷。 动力学模式以污泥停留时间运行 ADM1；对于生活污水，它需要 校准乙酸营养型产甲烷菌和顶空氮气。

**生物滴滤池**（*Trickling Filter*）对碎石滤料采用 NRC 方程去除 BOD，


\[
E=\frac{1}{1+0.4432\sqrt{W/\left(V\,F\right)}},
\]


对塑料滤料采用 Germain 方程，或者采用设定的去除率。它使设定 份额的氨硝化，沉降腐殖质（每去除 1 kg COD 产生 0.47 kg TSS），并吹脱 UASB 出水中溶解的甲烷和硫化物。**稳定塘**（*Stabilization Pond*） 采用分散流的 Wehner 和 Wilhelm 方程去除 BOD 和大肠菌群，其中 分散数由长宽比求出，兼性塘和熟化塘的衰减系数采用 von Sperling 的数值。

