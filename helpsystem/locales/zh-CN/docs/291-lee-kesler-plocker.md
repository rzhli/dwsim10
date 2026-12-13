# Lee-Kesler-Plocker

Lee-Kesler-Plocker 物性包是一个对应状态模型：混合物由一个简单流体和一个参考流体表示，二者都服从 Benedict-Webb-Rubin 方程，混合物的性质用混合物偏心因子进行内插。它的导数是所有物性包中最复杂的，因此下面写出了每一个组成部分。

#### 混合物虚拟临界规则

采用以下二元组合量



<a id="eq:d-lkp-pair"></a>

\[
v_{cjk}=\tfrac{1}{8}\!\left(V_{c,j}^{1/3}+V_{c,k}^{1/3}\right)^{3},\qquad t_{cjk}=\sqrt{T_{c,j}T_{c,k}}\;k_{jk}\tag{1}
\]


混合物的临界性质为



<a id="eq:d-lkp-mix"></a>

\[
\begin{aligned}w_{m} & =\sum_{i}x_{i}w_{i},\qquad V_{cm}=\sum_{j}\sum_{k}x_{j}x_{k}v_{cjk},\qquad T_{cm}=V_{cm}^{-1/4}\sum_{j}\sum_{k}x_{j}x_{k}\,v_{cjk}^{1/4}\,t_{cjk}\\
P_{cm} & =(0.2905-0.085\,w_{m})\frac{RT_{cm}}{V_{cm}},\qquad z_{cm}=\frac{P_{cm}V_{cm}}{RT_{cm}}
\end{aligned}\tag{2}
\]


氢在这些规则中采用 Gunn、Chueh 和 Prausnitz 的有效（量子修正）常数，这些常数在计算温度下用摩尔质量 $M$ (g/mol) 求值：



<a id="eq:d-lkp-h2"></a>

\[
T_{c}=\frac{43.6}{1+21.8/(MT)}\ \mathrm{K},\qquad P_{c}=\frac{20.5}{1+44.2/(MT)}\ \mathrm{atm},\qquad V_{c}=\frac{51.5}{1-9.91/(MT)}\ \mathrm{cm^{3}/mol},\qquad w=0\tag{3}
\]


表中氢的 $k_{jk}$ 与这些常数配套使用。如果表中缺少某个含氢的二元对，则取



<a id="eq:d-lkp-h2kij"></a>

\[
k_{\mathrm{H_{2}},k}=0.2036+0.002246\,T_{c,k}+0.8364\,w_{k}+1.2111\,V_{c,k}^{1/3}\tag{4}
\]


其中 $T_{c,k}$ 的单位为 K， $V_{c,k}$ 的单位为 m3/kmol，该式由表中的十一个含氢二元对以及氢在正十二烷、苯、甲苯、环己烷和甲基环己烷中的溶解度拟合得到。表中的值和用户设定的值保持不变。因为氢的常数依赖于温度，所以当体系中存在氢时，逸度系数的温度导数通过有限差分求取。

如果表中缺少的其他二元对中一个组分是烃（只含 C 和 H 元素，或者是石油馏分），而另一个是较轻的烃、氮或一氧化碳，则只要满足 $T_{c2}/T_{c1}\geq1.3$ （组分 2 为较重者），就会得到一个估算值：



<a id="eq:d-lkp-hckij"></a>

\[
k_{12}=1+0.2802\,\ln\frac{T_{c2}}{T_{c1}}\,\ln\frac{V_{c2}}{V_{c1}}-0.0561\,\ln\frac{T_{c2}}{T_{c1}}\tag{5}
\]


二氧化碳与 $T_{c}\geq304.21$ K 的烃组成的二元对取



<a id="eq:d-lkp-co2kij"></a>

\[
k_{\mathrm{CO_{2}},k}=0.9276+0.10719\,X+0.04505\,X^{2},\qquad X=\ln\frac{T_{c,k}}{304.21}\,\ln\frac{V_{c,k}}{0.094}\tag{6}
\]


其中 $V_{c,k}$ 的单位为 m3/kmol；硫化氢取二氧化碳的值减去 0.027。式 [5](#eq:d-lkp-hckij) 拟合表中 87 个烃类二元对的均方根偏差为 0.011，拟合氮这一行的偏差在 0.02 以内；两个关联式都是根据该表以及由甲烷、乙烷、氮、一氧化碳、二氧化碳和硫化氢在重质烷烃、芳烃和环烷烃中约 800 个溶解度数据点回归得到的参数拟合的。所有其他二元对取 1。表中的值和用户设定的值永远不会被替换，参数编辑器会显示这些估算值。

#### 压缩因子和逸度系数

每种流体（简单流体 $s$ 和参考流体 $h$ ，各有一套常数）由对比体积 $V_{r}=P_{c}V/(RT_{c})$ 给出一个压缩因子，混合物用 $w_{h}=0.3978$ 进行内插：



<a id="eq:d-lkp-bwr"></a>

\[
\begin{aligned}z=\frac{P_{r}V_{r}}{T_{r}} & =1+\frac{B}{V_{r}}+\frac{C}{V_{r}^{2}}+\frac{D}{V_{r}^{5}}+\frac{c_{4}}{T_{r}^{3}V_{r}^{2}}\!\left(\beta+\frac{\gamma}{V_{r}^{2}}\right)e^{-\gamma/V_{r}^{2}}\\
z_{m} & =z^{(s)}+\frac{w_{m}}{w_{h}}\!\left(z^{(h)}-z^{(s)}\right)
\end{aligned}\tag{7}
\]


其中 $B=b_{1}-b_{2}/T_{r}-b_{3}/T_{r}^{2}-b_{4}/T_{r}^{3}$ 、 $C=c_{1}-c_{2}/T_{r}+c_{3}/T_{r}^{3}$ 、 $D=d_{1}+d_{2}/T_{r}$ （两种流体的常数组取自标准的 Lee-Kesler 表）。组分逸度系数由混合规则的组成导数构成，



<a id="eq:d-lkp-lnphi"></a>

\[
\ln\varphi_{i}=\ln\varphi_{m}-\frac{\hat{H}}{T}\,S_{i}^{a}+\frac{z_{m}-1}{P_{cm}}\,S_{i}^{b}-\Big(\tfrac{\partial\ln\varphi_{m}}{\partial w_{m}}\Big)S_{i}^{c}\tag{8}
\]


其中 $\ln\varphi_{m}$ 是混合物（对应状态）逸度系数， $\hat{H}=H_{m}^{\mathrm{dep}}M_{m}/(RT_{cm})$ 是对比焓偏差， $\partial\ln\varphi_{m}/\partial w_{m}=(\ln\varphi^{(h)}-\ln\varphi^{(s)})/w_{h}$ ，且



<a id="eq:d-lkp-S"></a>

\[
S_{i}^{a}=\sum_{j\neq i}x_{j}\,T_{cm}^{(ij)},\qquad S_{i}^{b}=\sum_{j\neq i}x_{j}\,P_{cm}^{(ij)},\qquad S_{i}^{c}=\sum_{j\neq i}x_{j}(w_{j}-w_{i})\tag{9}
\]


二元混合规则的导数为



<a id="eq:d-lkp-pairderiv"></a>

\[
\begin{aligned}V_{cm}^{(ij)} & =2\sum_{l}x_{l}(v_{clj}-v_{cli}),\qquad Z_{cm}^{(ij)}=-0.085\,(w_{j}-w_{i})\\
T_{cm}^{(ij)} & =V_{cm}^{-1/4}\!\left[2\sum_{l}x_{l}\!\left(v_{clj}^{1/4}t_{clj}-v_{cli}^{1/4}t_{cli}\right)-\tfrac{1}{4}V_{cm}^{-3/4}V_{cm}^{(ij)}T_{cm}\right]\\
P_{cm}^{(ij)} & =P_{cm}\!\left(\frac{Z_{cm}^{(ij)}}{z_{cm}}+\frac{T_{cm}^{(ij)}}{T_{cm}}-\frac{V_{cm}^{(ij)}}{V_{cm}}\right)
\end{aligned}\tag{10}
\]


#### 温度导数

因为 $T_{r}=T/T_{cm}$ ，且 $P_{r}=P/P_{cm}$ 在 $T$ 下为常数，所以每种流体都需要在固定 $P_{r}$ 下的 Benedict-Webb-Rubin 导数。将残差写为 $\mathcal{R}=P_{r}V_{r}/T_{r}-1-B/V_{r}-C/V_{r}^{2}-D/V_{r}^{5}-\phi_{4}=0$ ，其中 $\phi_{4}=(c_{4}/T_{r}^{3}V_{r}^{2})(\beta+\gamma/V_{r}^{2})e^{-\gamma/V_{r}^{2}}$ ，隐函数求导给出



<a id="eq:d-lkp-dVr"></a>

\[
\begin{aligned}\frac{dV_{r}}{dT_{r}} & =-\frac{\partial\mathcal{R}/\partial T_{r}}{\partial\mathcal{R}/\partial V_{r}},\qquad\frac{dz}{dT_{r}}=\frac{P_{r}}{T_{r}}\frac{dV_{r}}{dT_{r}}-\frac{P_{r}V_{r}}{T_{r}^{2}}\\
\frac{\partial\mathcal{R}}{\partial V_{r}} & =\frac{P_{r}}{T_{r}}+\frac{B}{V_{r}^{2}}+\frac{2C}{V_{r}^{3}}+\frac{5D}{V_{r}^{6}}-\frac{\partial\phi_{4}}{\partial V_{r}}\\
\frac{\partial\mathcal{R}}{\partial T_{r}} & =-\frac{P_{r}V_{r}}{T_{r}^{2}}-\frac{B'}{V_{r}}-\frac{C'}{V_{r}^{2}}-\frac{D'}{V_{r}^{5}}+\frac{3\phi_{4}}{T_{r}}
\end{aligned}\tag{11}
\]


其中 $B'=b_{2}/T_{r}^{2}+2b_{3}/T_{r}^{3}+3b_{4}/T_{r}^{4}$ 、 $C'=c_{2}/T_{r}^{2}-3c_{3}/T_{r}^{4}$ 、 $D'=-d_{2}/T_{r}^{2}$ 。单一流体的逸度系数及其温度导数为



<a id="eq:d-lkp-dlnfug"></a>

\[
\begin{aligned}\ln\varphi & =z-1-\ln z+\frac{B}{V_{r}}+\frac{C}{2V_{r}^{2}}+\frac{D}{5V_{r}^{5}}+E\\
\frac{d\ln\varphi}{dT_{r}} & =\frac{dz}{dT_{r}}\!\left(1-\frac{1}{z}\right)+\Big(\frac{B'}{V_{r}}-\frac{B}{V_{r}^{2}}\frac{dV_{r}}{dT_{r}}\Big)+\Big(\frac{C'}{2V_{r}^{2}}-\frac{C}{V_{r}^{3}}\frac{dV_{r}}{dT_{r}}\Big)\\
 & \quad{}+\Big(\frac{D'}{5V_{r}^{5}}-\frac{D}{V_{r}^{6}}\frac{dV_{r}}{dT_{r}}\Big)+\frac{dE}{dT_{r}}
\end{aligned}\tag{12}
\]


其中 $E=\dfrac{c_{4}}{2T_{r}^{3}\gamma}\big[\beta+1-(\beta+1+\gamma/V_{r}^{2})e^{-\gamma/V_{r}^{2}}\big]$ 。混合物的导数对两种流体进行内插， $dz_{m}/dT_{r}=dz^{(s)}/dT_{r}+(w_{m}/w_{h})(dz^{(h)}/dT_{r}-dz^{(s)}/dT_{r})$ ， $d\ln\varphi_{m}/dT_{r}$ 同理，组分导数组合为



<a id="eq:d-lkp-dT"></a>

\[
\frac{\partial\ln\varphi_{i}}{\partial T}=\frac{1}{T_{cm}}\frac{d\ln\varphi_{m}}{dT_{r}}+S_{i}^{a}\!\left(\frac{\hat{H}}{T^{2}}-\frac{1}{T}\frac{d\hat{H}}{dT}\right)+\frac{S_{i}^{b}}{P_{cm}T_{cm}}\frac{dz_{m}}{dT_{r}}-\frac{S_{i}^{c}}{T_{cm}}\frac{d}{dT_{r}}\!\Big(\tfrac{\partial\ln\varphi_{m}}{\partial w_{m}}\Big)\tag{13}
\]


对比焓偏差的导数是唯一的非解析组成部分，它通过步长很小的中心有限差分求取。组成导数通过虚拟临界混合规则对同一个逸度表达式求导；因为这些规则既直接出现，又通过对应状态函数出现，所以少数混合物项同样通过有限差分求取，因此该物性包使用混合式的组成导数。

