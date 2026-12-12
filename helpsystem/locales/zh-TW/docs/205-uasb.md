# UASB 反應器和後處理

**UASB反應器**（*UASB Reactor*）有兩種模式。經驗模式採用 Chernicharo 的 COD 和 BOD 去除關聯式，


\[
E_{COD}=1-0.68\,\mathrm{HRT}^{-0.35},\qquad E_{BOD}=1-0.70\,\mathrm{HRT}^{-0.50}\quad(\mathrm{HRT\ in\ h}),
\]


或者採用設定的去除率，並計算觀測汙泥產率、硫酸鹽還原（每 kg S 對應 2 kg COD）， 按 NBR 12209 檢查汙水溫度下的停留時間、 上升流速和高度。其甲烷平衡遵循 Lobato 的方法：由去除的 COD 產生的甲烷 被分為以 1.2 倍亨利飽和度溶解在出水中的甲烷、 廢氣、洩漏和回收的甲烷。 動力學模式以汙泥停留時間執行 ADM1；對於生活汙水，它需要 校準乙酸營養型產甲烷菌和頂空氮氣。

**生物滴濾池**（*Trickling Filter*）對碎石濾料採用 NRC 方程去除 BOD，


\[
E=\frac{1}{1+0.4432\sqrt{W/\left(V\,F\right)}},
\]


對塑膠濾料採用 Germain 方程，或者採用設定的去除率。它使設定 份額的氨硝化，沉降腐殖質（每去除 1 kg COD 產生 0.47 kg TSS），並吹脫 UASB 出水中溶解的甲烷和硫化物。**穩定塘**（*Stabilization Pond*） 採用分散流的 Wehner 和 Wilhelm 方程去除 BOD 和大腸菌群，其中 分散數由長寬比求出，兼性塘和熟化塘的衰減係數採用 von Sperling 的數值。

