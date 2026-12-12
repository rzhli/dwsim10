# Peng-Robinson-Stryjek-Vera 2（PRSV2 和 PRSV2-VL）

PRSV2 保留了 Peng-Robinson 的组合方式，但使 alpha 参数随温度变化：



<a id="eq:d-prsv2-kappa"></a>

\[
\begin{aligned}\kappa_{i} & =\kappa_{0,i}+\left[\kappa_{1,i}+\kappa_{2,i}\!\left(\kappa_{3,i}-T_{r,i}\right)\!\left(1-\sqrt{T_{r,i}}\right)\right]\\
 & \quad{}\times\left(1+\sqrt{T_{r,i}}\right)\!\left(0.7-T_{r,i}\right)
\end{aligned}\tag{1}
\]


其中 $T_{r,i}=T/T_{c,i}$ ， $\kappa_{0,i}=0.378893+1.4897153\,\omega_{i}-0.17131848\,\omega_{i}^{2}+0.0196554\,\omega_{i}^{3}$ 。因为 $\kappa_{i}$ 随温度变化，所以 alpha 的导数多出一项



<a id="eq:d-prsv2-dadt"></a>

\[
\frac{da_{i}}{dT}=\Omega_{a}\frac{R^{2}T_{c,i}^{2}}{P_{c,i}}\,2\sqrt{\alpha_{i}}\left[\frac{d\kappa_{i}}{dT}\!\left(1-\sqrt{T_{r,i}}\right)-\frac{\kappa_{i}}{2\sqrt{T\,T_{c,i}}}\right]\tag{2}
\]


其中 $d\kappa_{i}/dT=(1/T_{c,i})\,d\kappa_{i}/dT_{r,i}$ 由上述 $\kappa_{i}$ 的表达式对 $T_{r,i}$ 求导得到。其余部分均按照上一节的 Peng-Robinson 组合方式进行。组成导数还需要对与组成有关的 Stryjek-Vera 混合规则求导。

PRSV2-VL 变体用 van Laar 形式取代该混合规则



<a id="eq:d-prsv2vl-aij"></a>

\[
a_{ij}=\sqrt{a_{i}a_{j}}\left(1-\frac{k_{ij}k_{ji}}{x_{i}k_{ij}+x_{j}k_{ji}}\right)\tag{3}
\]


它包含两个交互参数矩阵，并且依赖于组成，但不依赖于温度。正是这一点使温度导数易于处理：括号内的部分对 $T$ 而言是常数，因此每个 $a_{ij}$ 以及由其构成的每个求和项都保持其组成因子不变，只需通过纯组分的 $a_{i}$ 求导，



<a id="eq:d-prsv2vl-daijdt"></a>

\[
\frac{\partial a_{ij}}{\partial T}=\frac{a_{ij}}{2}\left(\frac{1}{a_{i}}\frac{da_{i}}{dT}+\frac{1}{a_{j}}\frac{da_{j}}{dT}\right)\tag{4}
\]


其中 $da_{i}/dT$ 由式 [2](#eq:d-prsv2-dadt) 给出。对于该变体，只有温度导数有闭式形式；组成导数退回到有限差分。有两项保护措施使解析结果忠实于它所求导的函数：每当根检查步骤改变了压力时，该例程就不给出结果，调用方则改用有限差分，因为该分支增加了一个求导时未考虑的项；此外，它复现了逸度例程对其校正和所施加的同一数值保护，从而保证两者永远不会对不同的表达式求导。

