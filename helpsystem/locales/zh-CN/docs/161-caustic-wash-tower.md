# 碱洗塔（*Caustic Wash Tower*）

#### 模型

气体从最底级的下方进入，碱液从最顶级的上方进入。在 每一级 $j$ 上，气体中的 CO<sub>2</sub> 以 Murphree 效率 $E$ 向该级液体上方的 CO<sub>2</sub> 分压 趋近，以 CO<sub>2</sub> 与惰性气体的摩尔比计：


\[
Y_j = Y_{j+1} + E\left(Y^*_j - Y_{j+1}\right)
\]


未知量是离开每一级的液体中的碳。模块先进行 几次阻尼代入，然后采用有限差分雅可比矩阵的 Newton 法。 当碱液耗尽后，单纯的代入法会发生振荡。

**形态分布：**$Y^*_j$ 由该级水中 Na<sup>+</sup>、 H<sup>+</sup>、OH<sup>-</sup>、$\ce{CO3^{2-}}$、$\ce{HCO3^-}$ 和 溶解 CO<sub>2</sub> 的形态分布计算。电荷平衡


\[
m_{Na} + m_H = m_{OH} + m_{HCO3} + 2m_{CO3}
\]


以 $\log a_H$ 为变量求解，同时满足碳衡算和以下平衡：


\[
K_w = \frac{a_Ha_{OH}}{a_w},\quad K_1 = \frac{a_Ha_{HCO3}}{a_{CO2}a_w},\quad
K_2 = \frac{a_Ha_{CO3}}{a_{HCO3}},\quad K_H = \frac{m_{CO2}}{P_{CO2}}
\]


常数采用 USGS PHREEQC 数据库（phreeqc.dat）中的解析表达式， 对于碳酸盐体系，这些表达式即为 Plummer 和 Busenberg \[6\] 的表达式。在 25 °C 下，它们给出 $\log K_w=-14.00$、$\log K_1=-6.352$、 $\log K_2=-10.329$ 和 $\log K_H=-1.468$。离子的活度系数和 水的活度来自 Plus 电解质物性包中的扩展 UNIQUAC（*Extended UNIQUAC*）模型， 采用其数据库中的 Thomsen \[7\] 参数。溶解的 CO<sub>2</sub> 的活度系数取 1。

**物流：**物流携带表观组分 Sodium Hydroxide、 Sodium Carbonate 和 Sodium Bicarbonate，以及溶解的 CO<sub>2</sub> 和 水；Peng-Robinson 将这些盐保留在液相中。如果没有 Sodium Bicarbonate 组分，模块会将每 2 mol 碳酸氢盐写成 1 mol 碳酸盐加上 CO<sub>2</sub> 和水。洗涤后的气体在最顶级上方以饱和状态离开。 气体中的其他组分不溶解。两个出口在由包含反应热的能量衡算 得到的同一温度下离开，各级也在 该温度下运行。

**结果：**模块报告进出口的 CO<sub>2</sub>（以 ppm 摩尔和 质量计）、加入和消耗的 NaOH、NaOH 相对于每 mol CO<sub>2</sub> 需要 2 mol 的化学计量值之比、废碱液中的游离 NaOH、碳酸盐和碳酸氢盐、 顶级和底级的 pH、与顶级平衡的 CO<sub>2</sub>、 反应热、气体带走的水，以及塔的 直径（能力因子）和高度。

#### 为何采用专用模块

Plus 扩展 UNIQUAC（*Extended UNIQUAC*）物性包无法让绿色乙烯工厂的气体 通过 DWSIM 吸收塔，原因有两个。其 Henry 表 不包含乙烯，所以物性包会将乙烯当作溶解的中性 物种处理。如果注册了乙烯，粗乙烯（99.8 % 乙烯、30 kg/h 水、21.8 bar）的闪蒸不会收敛。模块让气体 使用流程图的物性包，只对液相使用电解质模型。

#### 校核

- 四个平衡常数与 phreeqc.dat 在 25 °C 下的 log_k 值相差在 0.006 以内，$K_2$ 在 10、40 和 80 °C 下与 \[6\] 的表达式一致。

- 0.01 mol/kg NaHCO<sub>3</sub> 溶液的 pH 为 8.25，理论值为 $(pK_1+pK_2)/2=8.34$。

- Maia \[2\] 的碱洗塔（21.8 bar 下 756 ppm CO<sub>2</sub>， 5 级，0.10 t/h NaOH）的计算结果为 1.84 ppm，文献值为 2.05 ppm，级效率 70 % 是根据该数据拟合的。NaOH 为化学计量量的 3 倍， 其中三分之一发生反应。

- 当钠少于 CO<sub>2</sub> 时，碱液被消耗为 碳酸氢盐，CO<sub>2</sub> 发生穿透（233 ppm mol）。

- 在每个案例中，钠、碳、质量和能量衡算都是闭合的。

