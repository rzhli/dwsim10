# Chao-Seader 和 Grayson-Streed

這兩個模型是半經驗關聯式，而不是狀態方程，並且二者對溫度都是顯式的：在液相一側，不需要追蹤立方方程的根，也不需要展開迭代，因此它們的導數是本附錄中最直接的。液相逸度係數是純組分項與正規溶液活度係數的乘積，



<a id="eq:d-cs-phi"></a>

\[
\varphi_{i}^{L}=\nu_{i}\,\gamma_{i},\qquad\log_{10}\nu_{i}=\log_{10}\nu_{i}^{(0)}+\omega_{i}^{\mathrm{CS}}\log_{10}\nu_{i}^{(1)}\tag{1}
\]


其中 $\log_{10}\nu_{i}^{(0)}$ 是對比溫度 $T_{r,i}$ 的多項式，並帶有與壓力有關的尾項， $\log_{10}\nu_{i}^{(1)}$ 是僅關於 $T_{r,i}$ 的第二個多項式， $\omega_{i}^{\mathrm{CS}}$ 是 Chao-Seader 偏心因子。最後這個量與普通偏心因子分開列表，二者不能互換：如果用其中一個代替另一個，逸度係數本身不會改變，但僅液相導數就會產生幾十個百分點的系統誤差，而這正是與有限差分進行對比驗證所要發現的那類缺陷。逐項求導並從常用對數換算，得到



<a id="eq:d-cs-dnudt"></a>

\[
\frac{\partial\ln\nu_{i}}{\partial T}=\frac{\ln10}{T_{c,i}}\left(\frac{d\log_{10}\nu_{i}^{(0)}}{dT_{r,i}}+\omega_{i}^{\mathrm{CS}}\frac{d\log_{10}\nu_{i}^{(1)}}{dT_{r,i}}\right)\tag{2}
\]


活度係數為正規溶液表示式 $\ln\gamma_{i}=V_{i}\left(\delta_{i}-\bar{\delta}\right)^{2}/(RT)$ ，其中 $\bar{\delta}=\sum_{j}x_{j}V_{j}\delta_{j}\big/\sum_{j}x_{j}V_{j}$ 。摩爾體積和溶解度參數取為常數，因此全部溫度依賴性都集中在 $1/T$ 中，且



<a id="eq:d-cs-dgammadt"></a>

\[
\frac{\partial\ln\gamma_{i}}{\partial T}=-\frac{\ln\gamma_{i}}{T}\tag{3}
\]


這兩個關聯式的氣相都採用 Redlich-Kwong 方程，該方程的兩個性質承擔了大部分工作。第一， $a_{i}\propto T^{-1/2}$ ，而 $b_{i}$ 為常數，因此混合物的 $a_{m}$ 具有相同的冪次，且



<a id="eq:d-cs-dabdt"></a>

\[
\frac{\partial A}{\partial T}=-\frac{5A}{2T},\qquad\frac{\partial B}{\partial T}=-\frac{B}{T}\tag{4}
\]


第二，逸度表示式中平方根下的比值 $a_{i}/a_{m}$ 完全不依賴於溫度，因為 $T^{-1/2}$ 在分子和分母之間恰好約去。將含有該比值的逸度項寫為 $t_{i}=(A/B)\left(b_{i}/b_{m}-2\sqrt{a_{i}/a_{m}}\right)$ ，則括號內只與組成有關，只有 $A/B$ 隨溫度變化，由此一步即可得到 $\partial t_{i}/\partial T=-3t_{i}/(2T)$ 。壓縮因子的導數與前幾節完全相同，由立方方程的隱函數求導得到，並且取逸度例程所選定的同一個根。

這兩個物性包只提供溫度導數；組成導數退回到有限差分。

