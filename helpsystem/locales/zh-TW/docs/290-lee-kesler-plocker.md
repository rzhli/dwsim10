# Lee-Kesler-Plocker

Lee-Kesler-Plocker 物性包是一個對應狀態模型：混合物由一個簡單流體和一個參考流體表示，二者都服從 Benedict-Webb-Rubin 方程，混合物的性質用混合物偏心因子進行內插。它的導數是所有物性包中最複雜的，因此下面寫出了每一個組成部分。

#### 混合物虛擬臨界規則

採用以下二元組合量



<a id="eq:d-lkp-pair"></a>

\[
v_{cjk}=\tfrac{1}{8}\!\left(V_{c,j}^{1/3}+V_{c,k}^{1/3}\right)^{3},\qquad t_{cjk}=\sqrt{T_{c,j}T_{c,k}}\;k_{jk}\tag{1}
\]


混合物的臨界性質為



<a id="eq:d-lkp-mix"></a>

\[
\begin{aligned}w_{m} & =\sum_{i}x_{i}w_{i},\qquad V_{cm}=\sum_{j}\sum_{k}x_{j}x_{k}v_{cjk},\qquad T_{cm}=V_{cm}^{-1/4}\sum_{j}\sum_{k}x_{j}x_{k}\,v_{cjk}^{1/4}\,t_{cjk}\\
P_{cm} & =(0.2905-0.085\,w_{m})\frac{RT_{cm}}{V_{cm}},\qquad z_{cm}=\frac{P_{cm}V_{cm}}{RT_{cm}}
\end{aligned}\tag{2}
\]


氫在這些規則中採用 Gunn、Chueh 和 Prausnitz 的有效（量子修正）常數，這些常數在計算溫度下用摩爾質量 $M$ (g/mol) 求值：



<a id="eq:d-lkp-h2"></a>

\[
T_{c}=\frac{43.6}{1+21.8/(MT)}\ \mathrm{K},\qquad P_{c}=\frac{20.5}{1+44.2/(MT)}\ \mathrm{atm},\qquad V_{c}=\frac{51.5}{1-9.91/(MT)}\ \mathrm{cm^{3}/mol},\qquad w=0\tag{3}
\]


表中氫的 $k_{jk}$ 與這些常數配套使用。如果表中缺少某個含氫的二元對，則取



<a id="eq:d-lkp-h2kij"></a>

\[
k_{\mathrm{H_{2}},k}=0.2036+0.002246\,T_{c,k}+0.8364\,w_{k}+1.2111\,V_{c,k}^{1/3}\tag{4}
\]


其中 $T_{c,k}$ 的單位為 K， $V_{c,k}$ 的單位為 m3/kmol，該式由表中的十一個含氫二元對以及氫在正十二烷、苯、甲苯、環己烷和甲基環己烷中的溶解度擬合得到。表中的值和使用者設定的值保持不變。因為氫的常數依賴於溫度，所以當體系中存在氫時，逸度係數的溫度導數通過有限差分求取。

如果表中缺少的其他二元對中一個組分是烴（只含 C 和 H 元素，或者是石油餾分），而另一個是較輕的烴、氮或一氧化碳，則只要滿足 $T_{c2}/T_{c1}\geq1.3$ （組分 2 為較重者），就會得到一個估算值：



<a id="eq:d-lkp-hckij"></a>

\[
k_{12}=1+0.2802\,\ln\frac{T_{c2}}{T_{c1}}\,\ln\frac{V_{c2}}{V_{c1}}-0.0561\,\ln\frac{T_{c2}}{T_{c1}}\tag{5}
\]


二氧化碳與 $T_{c}\geq304.21$ K 的烴組成的二元對取



<a id="eq:d-lkp-co2kij"></a>

\[
k_{\mathrm{CO_{2}},k}=0.9276+0.10719\,X+0.04505\,X^{2},\qquad X=\ln\frac{T_{c,k}}{304.21}\,\ln\frac{V_{c,k}}{0.094}\tag{6}
\]


其中 $V_{c,k}$ 的單位為 m3/kmol；硫化氫取二氧化碳的值減去 0.027。式 [5](#eq:d-lkp-hckij) 擬合表中 87 個烴類二元對的均方根偏差為 0.011，擬合氮這一行的偏差在 0.02 以內；兩個關聯式都是根據該表以及由甲烷、乙烷、氮、一氧化碳、二氧化碳和硫化氫在重質烷烴、芳烴和環烷烴中約 800 個溶解度資料點回歸得到的參數擬合的。所有其他二元對取 1。表中的值和使用者設定的值永遠不會被替換，參數編輯器會顯示這些估算值。

#### 壓縮因子和逸度係數

每種流體（簡單流體 $s$ 和參考流體 $h$ ，各有一套常數）由對比體積 $V_{r}=P_{c}V/(RT_{c})$ 給出一個壓縮因子，混合物用 $w_{h}=0.3978$ 進行內插：



<a id="eq:d-lkp-bwr"></a>

\[
\begin{aligned}z=\frac{P_{r}V_{r}}{T_{r}} & =1+\frac{B}{V_{r}}+\frac{C}{V_{r}^{2}}+\frac{D}{V_{r}^{5}}+\frac{c_{4}}{T_{r}^{3}V_{r}^{2}}\!\left(\beta+\frac{\gamma}{V_{r}^{2}}\right)e^{-\gamma/V_{r}^{2}}\\
z_{m} & =z^{(s)}+\frac{w_{m}}{w_{h}}\!\left(z^{(h)}-z^{(s)}\right)
\end{aligned}\tag{7}
\]


其中 $B=b_{1}-b_{2}/T_{r}-b_{3}/T_{r}^{2}-b_{4}/T_{r}^{3}$ 、 $C=c_{1}-c_{2}/T_{r}+c_{3}/T_{r}^{3}$ 、 $D=d_{1}+d_{2}/T_{r}$ （兩種流體的常陣列取自標準的 Lee-Kesler 表）。組分逸度係數由混合規則的組成導數構成，



<a id="eq:d-lkp-lnphi"></a>

\[
\ln\varphi_{i}=\ln\varphi_{m}-\frac{\hat{H}}{T}\,S_{i}^{a}+\frac{z_{m}-1}{P_{cm}}\,S_{i}^{b}-\Big(\tfrac{\partial\ln\varphi_{m}}{\partial w_{m}}\Big)S_{i}^{c}\tag{8}
\]


其中 $\ln\varphi_{m}$ 是混合物（對應狀態）逸度係數， $\hat{H}=H_{m}^{\mathrm{dep}}M_{m}/(RT_{cm})$ 是對比焓偏差， $\partial\ln\varphi_{m}/\partial w_{m}=(\ln\varphi^{(h)}-\ln\varphi^{(s)})/w_{h}$ ，且



<a id="eq:d-lkp-S"></a>

\[
S_{i}^{a}=\sum_{j\neq i}x_{j}\,T_{cm}^{(ij)},\qquad S_{i}^{b}=\sum_{j\neq i}x_{j}\,P_{cm}^{(ij)},\qquad S_{i}^{c}=\sum_{j\neq i}x_{j}(w_{j}-w_{i})\tag{9}
\]


二元混合規則的導數為



<a id="eq:d-lkp-pairderiv"></a>

\[
\begin{aligned}V_{cm}^{(ij)} & =2\sum_{l}x_{l}(v_{clj}-v_{cli}),\qquad Z_{cm}^{(ij)}=-0.085\,(w_{j}-w_{i})\\
T_{cm}^{(ij)} & =V_{cm}^{-1/4}\!\left[2\sum_{l}x_{l}\!\left(v_{clj}^{1/4}t_{clj}-v_{cli}^{1/4}t_{cli}\right)-\tfrac{1}{4}V_{cm}^{-3/4}V_{cm}^{(ij)}T_{cm}\right]\\
P_{cm}^{(ij)} & =P_{cm}\!\left(\frac{Z_{cm}^{(ij)}}{z_{cm}}+\frac{T_{cm}^{(ij)}}{T_{cm}}-\frac{V_{cm}^{(ij)}}{V_{cm}}\right)
\end{aligned}\tag{10}
\]


#### 溫度導數

因為 $T_{r}=T/T_{cm}$ ，且 $P_{r}=P/P_{cm}$ 在 $T$ 下為常數，所以每種流體都需要在固定 $P_{r}$ 下的 Benedict-Webb-Rubin 導數。將殘差寫為 $\mathcal{R}=P_{r}V_{r}/T_{r}-1-B/V_{r}-C/V_{r}^{2}-D/V_{r}^{5}-\phi_{4}=0$ ，其中 $\phi_{4}=(c_{4}/T_{r}^{3}V_{r}^{2})(\beta+\gamma/V_{r}^{2})e^{-\gamma/V_{r}^{2}}$ ，隱函數求導給出



<a id="eq:d-lkp-dVr"></a>

\[
\begin{aligned}\frac{dV_{r}}{dT_{r}} & =-\frac{\partial\mathcal{R}/\partial T_{r}}{\partial\mathcal{R}/\partial V_{r}},\qquad\frac{dz}{dT_{r}}=\frac{P_{r}}{T_{r}}\frac{dV_{r}}{dT_{r}}-\frac{P_{r}V_{r}}{T_{r}^{2}}\\
\frac{\partial\mathcal{R}}{\partial V_{r}} & =\frac{P_{r}}{T_{r}}+\frac{B}{V_{r}^{2}}+\frac{2C}{V_{r}^{3}}+\frac{5D}{V_{r}^{6}}-\frac{\partial\phi_{4}}{\partial V_{r}}\\
\frac{\partial\mathcal{R}}{\partial T_{r}} & =-\frac{P_{r}V_{r}}{T_{r}^{2}}-\frac{B'}{V_{r}}-\frac{C'}{V_{r}^{2}}-\frac{D'}{V_{r}^{5}}+\frac{3\phi_{4}}{T_{r}}
\end{aligned}\tag{11}
\]


其中 $B'=b_{2}/T_{r}^{2}+2b_{3}/T_{r}^{3}+3b_{4}/T_{r}^{4}$ 、 $C'=c_{2}/T_{r}^{2}-3c_{3}/T_{r}^{4}$ 、 $D'=-d_{2}/T_{r}^{2}$ 。單一流體的逸度係數及其溫度導數為



<a id="eq:d-lkp-dlnfug"></a>

\[
\begin{aligned}\ln\varphi & =z-1-\ln z+\frac{B}{V_{r}}+\frac{C}{2V_{r}^{2}}+\frac{D}{5V_{r}^{5}}+E\\
\frac{d\ln\varphi}{dT_{r}} & =\frac{dz}{dT_{r}}\!\left(1-\frac{1}{z}\right)+\Big(\frac{B'}{V_{r}}-\frac{B}{V_{r}^{2}}\frac{dV_{r}}{dT_{r}}\Big)+\Big(\frac{C'}{2V_{r}^{2}}-\frac{C}{V_{r}^{3}}\frac{dV_{r}}{dT_{r}}\Big)\\
 & \quad{}+\Big(\frac{D'}{5V_{r}^{5}}-\frac{D}{V_{r}^{6}}\frac{dV_{r}}{dT_{r}}\Big)+\frac{dE}{dT_{r}}
\end{aligned}\tag{12}
\]


其中 $E=\dfrac{c_{4}}{2T_{r}^{3}\gamma}\big[\beta+1-(\beta+1+\gamma/V_{r}^{2})e^{-\gamma/V_{r}^{2}}\big]$ 。混合物的導數對兩種流體進行內插， $dz_{m}/dT_{r}=dz^{(s)}/dT_{r}+(w_{m}/w_{h})(dz^{(h)}/dT_{r}-dz^{(s)}/dT_{r})$ ， $d\ln\varphi_{m}/dT_{r}$ 同理，組分導數組合為



<a id="eq:d-lkp-dT"></a>

\[
\frac{\partial\ln\varphi_{i}}{\partial T}=\frac{1}{T_{cm}}\frac{d\ln\varphi_{m}}{dT_{r}}+S_{i}^{a}\!\left(\frac{\hat{H}}{T^{2}}-\frac{1}{T}\frac{d\hat{H}}{dT}\right)+\frac{S_{i}^{b}}{P_{cm}T_{cm}}\frac{dz_{m}}{dT_{r}}-\frac{S_{i}^{c}}{T_{cm}}\frac{d}{dT_{r}}\!\Big(\tfrac{\partial\ln\varphi_{m}}{\partial w_{m}}\Big)\tag{13}
\]


對比焓偏差的導數是唯一的非解析組成部分，它通過步長很小的中心有限差分求取。組成導數通過虛擬臨界混合規則對同一個逸度表示式求導；因為這些規則既直接出現，又通過對應狀態函數出現，所以少數混合物項同樣通過有限差分求取，因此該物性包使用混合式的組成導數。

