# 鹼洗塔（*Caustic Wash Tower*）

#### 模型

氣體從最底級的下方進入，鹼液從最頂級的上方進入。在 每一級 $j$ 上，氣體中的 CO<sub>2</sub> 以 Murphree 效率 $E$ 向該級液體上方的 CO<sub>2</sub> 分壓 趨近，以 CO<sub>2</sub> 與惰性氣體的摩爾比計：


\[
Y_j = Y_{j+1} + E\left(Y^*_j - Y_{j+1}\right)
\]


未知量是離開每一級的液體中的碳。模組先進行 幾次阻尼代入，然後採用有限差分雅可比矩陣的 Newton 法。 當鹼液耗盡後，單純的代入法會發生振盪。

**形態分佈：**$Y^*_j$ 由該級水中 Na<sup>+</sup>、 H<sup>+</sup>、OH<sup>-</sup>、$\ce{CO3^{2-}}$、$\ce{HCO3^-}$ 和 溶解 CO<sub>2</sub> 的形態分佈計算。電荷平衡


\[
m_{Na} + m_H = m_{OH} + m_{HCO3} + 2m_{CO3}
\]


以 $\log a_H$ 為變數求解，同時滿足碳衡算和以下平衡：


\[
K_w = \frac{a_Ha_{OH}}{a_w},\quad K_1 = \frac{a_Ha_{HCO3}}{a_{CO2}a_w},\quad
K_2 = \frac{a_Ha_{CO3}}{a_{HCO3}},\quad K_H = \frac{m_{CO2}}{P_{CO2}}
\]


常數採用 USGS PHREEQC 資料庫（phreeqc.dat）中的解析表示式， 對於碳酸鹽體系，這些表示式即為 Plummer 和 Busenberg \[6\] 的表示式。在 25 °C 下，它們給出 $\log K_w=-14.00$、$\log K_1=-6.352$、 $\log K_2=-10.329$ 和 $\log K_H=-1.468$。離子的活度係數和 水的活度來自 Plus 電解質物性包中的擴充套件 UNIQUAC（*Extended UNIQUAC*）模型， 採用其資料庫中的 Thomsen \[7\] 參數。溶解的 CO<sub>2</sub> 的活度係數取 1。

**物流：**物流攜帶表觀組分 Sodium Hydroxide、 Sodium Carbonate 和 Sodium Bicarbonate，以及溶解的 CO<sub>2</sub> 和 水；Peng-Robinson 將這些鹽保留在液相中。如果沒有 Sodium Bicarbonate 組分，模組會將每 2 mol 碳酸氫鹽寫成 1 mol 碳酸鹽加上 CO<sub>2</sub> 和水。洗滌後的氣體在最頂級上方以飽和狀態離開。 氣體中的其他組分不溶解。兩個出口在由包含反應熱的能量衡算 得到的同一溫度下離開，各級也在 該溫度下執行。

**結果：**模組報告進出口的 CO<sub>2</sub>（以 ppm 摩爾和 質量計）、加入和消耗的 NaOH、NaOH 相對於每 mol CO<sub>2</sub> 需要 2 mol 的化學計量值之比、廢鹼液中的游離 NaOH、碳酸鹽和碳酸氫鹽、 頂級和底級的 pH、與頂級平衡的 CO<sub>2</sub>、 反應熱、氣體帶走的水，以及塔的 直徑（能力因子）和高度。

#### 為何採用專用模組

Plus 擴充套件 UNIQUAC（*Extended UNIQUAC*）物性包無法讓綠色乙烯工廠的氣體 通過 DWSIM 吸收塔，原因有兩個。其 Henry 表 不包含乙烯，所以物性包會將乙烯當作溶解的中性 物種處理。如果註冊了乙烯，粗乙烯（99.8 % 乙烯、30 kg/h 水、21.8 bar）的閃蒸不會收斂。模組讓氣體 使用流程圖的物性包，只對液相使用電解質模型。

#### 校核

- 四個平衡常數與 phreeqc.dat 在 25 °C 下的 log_k 值相差在 0.006 以內，$K_2$ 在 10、40 和 80 °C 下與 \[6\] 的表示式一致。

- 0.01 mol/kg NaHCO<sub>3</sub> 溶液的 pH 為 8.25，理論值為 $(pK_1+pK_2)/2=8.34$。

- Maia \[2\] 的鹼洗塔（21.8 bar 下 756 ppm CO<sub>2</sub>， 5 級，0.10 t/h NaOH）的計算結果為 1.84 ppm，文獻值為 2.05 ppm，級效率 70 % 是根據該資料擬合的。NaOH 為化學計量量的 3 倍， 其中三分之一發生反應。

- 當鈉少於 CO<sub>2</sub> 時，鹼液被消耗為 碳酸氫鹽，CO<sub>2</sub> 發生穿透（233 ppm mol）。

- 在每個案例中，鈉、碳、質量和能量衡算都是閉合的。

