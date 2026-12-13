# Peng-Robinson-Stryjek-Vera 2（PRSV2 和 PRSV2-VL）

PRSV2 保留了 Peng-Robinson 的組合方式，但使 alpha 參數隨溫度變化：



<a id="eq:d-prsv2-kappa"></a>

\[
\begin{aligned}\kappa_{i} & =\kappa_{0,i}+\left[\kappa_{1,i}+\kappa_{2,i}\!\left(\kappa_{3,i}-T_{r,i}\right)\!\left(1-\sqrt{T_{r,i}}\right)\right]\\
 & \quad{}\times\left(1+\sqrt{T_{r,i}}\right)\!\left(0.7-T_{r,i}\right)
\end{aligned}\tag{1}
\]


其中 $T_{r,i}=T/T_{c,i}$ ， $\kappa_{0,i}=0.378893+1.4897153\,\omega_{i}-0.17131848\,\omega_{i}^{2}+0.0196554\,\omega_{i}^{3}$ 。因為 $\kappa_{i}$ 隨溫度變化，所以 alpha 的導數多出一項



<a id="eq:d-prsv2-dadt"></a>

\[
\frac{da_{i}}{dT}=\Omega_{a}\frac{R^{2}T_{c,i}^{2}}{P_{c,i}}\,2\sqrt{\alpha_{i}}\left[\frac{d\kappa_{i}}{dT}\!\left(1-\sqrt{T_{r,i}}\right)-\frac{\kappa_{i}}{2\sqrt{T\,T_{c,i}}}\right]\tag{2}
\]


其中 $d\kappa_{i}/dT=(1/T_{c,i})\,d\kappa_{i}/dT_{r,i}$ 由上述 $\kappa_{i}$ 的表示式對 $T_{r,i}$ 求導得到。其餘部分均按照上一節的 Peng-Robinson 組合方式進行。組成導數還需要對與組成有關的 Stryjek-Vera 混合規則求導。

PRSV2-VL 變體用 van Laar 形式取代該混合規則



<a id="eq:d-prsv2vl-aij"></a>

\[
a_{ij}=\sqrt{a_{i}a_{j}}\left(1-\frac{k_{ij}k_{ji}}{x_{i}k_{ij}+x_{j}k_{ji}}\right)\tag{3}
\]


它包含兩個交互參數矩陣，並且依賴於組成，但不依賴於溫度。正是這一點使溫度導數易於處理：括號內的部分對 $T$ 而言是常數，因此每個 $a_{ij}$ 以及由其構成的每個求和項都保持其組成因子不變，只需通過純組分的 $a_{i}$ 求導，



<a id="eq:d-prsv2vl-daijdt"></a>

\[
\frac{\partial a_{ij}}{\partial T}=\frac{a_{ij}}{2}\left(\frac{1}{a_{i}}\frac{da_{i}}{dT}+\frac{1}{a_{j}}\frac{da_{j}}{dT}\right)\tag{4}
\]


其中 $da_{i}/dT$ 由式 [2](#eq:d-prsv2-dadt) 給出。對於該變體，只有溫度導數有閉式形式；組成導數退回到有限差分。有兩項保護措施使解析結果忠實於它所求導的函數：每當根檢查步驟改變了壓力時，該例程就不給出結果，呼叫方則改用有限差分，因為該分支增加了一個求導時未考慮的項；此外，它復現了逸度例程對其校正和所施加的同一數值保護，從而保證兩者永遠不會對不同的表示式求導。

