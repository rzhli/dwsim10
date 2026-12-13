# Chao-Seader 和 Grayson-Streed

这两个模型是半经验关联式，而不是状态方程，并且二者对温度都是显式的：在液相一侧，不需要追踪立方方程的根，也不需要展开迭代，因此它们的导数是本附录中最直接的。液相逸度系数是纯组分项与正规溶液活度系数的乘积，



<a id="eq:d-cs-phi"></a>

\[
\varphi_{i}^{L}=\nu_{i}\,\gamma_{i},\qquad\log_{10}\nu_{i}=\log_{10}\nu_{i}^{(0)}+\omega_{i}^{\mathrm{CS}}\log_{10}\nu_{i}^{(1)}\tag{1}
\]


其中 $\log_{10}\nu_{i}^{(0)}$ 是对比温度 $T_{r,i}$ 的多项式，并带有与压力有关的尾项， $\log_{10}\nu_{i}^{(1)}$ 是仅关于 $T_{r,i}$ 的第二个多项式， $\omega_{i}^{\mathrm{CS}}$ 是 Chao-Seader 偏心因子。最后这个量与普通偏心因子分开列表，二者不能互换：如果用其中一个代替另一个，逸度系数本身不会改变，但仅液相导数就会产生几十个百分点的系统误差，而这正是与有限差分进行对比验证所要发现的那类缺陷。逐项求导并从常用对数换算，得到



<a id="eq:d-cs-dnudt"></a>

\[
\frac{\partial\ln\nu_{i}}{\partial T}=\frac{\ln10}{T_{c,i}}\left(\frac{d\log_{10}\nu_{i}^{(0)}}{dT_{r,i}}+\omega_{i}^{\mathrm{CS}}\frac{d\log_{10}\nu_{i}^{(1)}}{dT_{r,i}}\right)\tag{2}
\]


活度系数为正规溶液表达式 $\ln\gamma_{i}=V_{i}\left(\delta_{i}-\bar{\delta}\right)^{2}/(RT)$ ，其中 $\bar{\delta}=\sum_{j}x_{j}V_{j}\delta_{j}\big/\sum_{j}x_{j}V_{j}$ 。摩尔体积和溶解度参数取为常数，因此全部温度依赖性都集中在 $1/T$ 中，且



<a id="eq:d-cs-dgammadt"></a>

\[
\frac{\partial\ln\gamma_{i}}{\partial T}=-\frac{\ln\gamma_{i}}{T}\tag{3}
\]


这两个关联式的气相都采用 Redlich-Kwong 方程，该方程的两个性质承担了大部分工作。第一， $a_{i}\propto T^{-1/2}$ ，而 $b_{i}$ 为常数，因此混合物的 $a_{m}$ 具有相同的幂次，且



<a id="eq:d-cs-dabdt"></a>

\[
\frac{\partial A}{\partial T}=-\frac{5A}{2T},\qquad\frac{\partial B}{\partial T}=-\frac{B}{T}\tag{4}
\]


第二，逸度表达式中平方根下的比值 $a_{i}/a_{m}$ 完全不依赖于温度，因为 $T^{-1/2}$ 在分子和分母之间恰好约去。将含有该比值的逸度项写为 $t_{i}=(A/B)\left(b_{i}/b_{m}-2\sqrt{a_{i}/a_{m}}\right)$ ，则括号内只与组成有关，只有 $A/B$ 随温度变化，由此一步即可得到 $\partial t_{i}/\partial T=-3t_{i}/(2T)$ 。压缩因子的导数与前几节完全相同，由立方方程的隐函数求导得到，并且取逸度例程所选定的同一个根。

这两个物性包只提供温度导数；组成导数退回到有限差分。

