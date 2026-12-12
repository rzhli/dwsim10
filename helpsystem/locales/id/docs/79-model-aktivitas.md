# Model Aktivitas

Energi Gibbs ekses cairan adalah model S-UNIFAC dari Spiliotis dan Tassios \[1\] pada air, etanol, dan gula, ditambah suku Margules yang dicocokkan untuk larutan tebu:



\[
\frac{G^{E}}{RT}=x_{U}\,\frac{G^{E}_{\text{S-UNIFAC}}}{RT}\Big|_{x'}+\sum_{\text{pairs }i,j}x_{i}x_{j}\left(A_{ji}x_{i}+A_{ij}x_{j}\right)
\]


S-UNIFAC adalah UNIFAC-LLE dengan dua gugus utama baru: CHOH$_\text{sugar}$, dengan subgugus CH$_{2}$OH, CHOH$_\text{axial}$, CHOH$_\text{equatorial}$, dan subgugus COH dari ketosa, serta CH-O-CH untuk ikatan glikosidik disakarida. Model ini diterapkan pada air, etanol, dan gula yang dinormalisasi ulang di antara mereka sendiri ($x'$), dan $x_{U}$ adalah fraksi mol totalnya. Abu dan nongula organik masuk hanya melalui suku Margules. Setiap parameter pasangan berubah terhadap temperatur sebagai



\[
A=a+b\,\tau,\qquad\tau=\frac{1000}{T}-\frac{1000}{348.15}
\]








| Pasangan $i$/$j$ | $a_{ij}$ | $b_{ij}$ | $a_{ji}$ | $b_{ji}$ |
|:---|:--:|:--:|:--:|:--:|
| Air / sukrosa | $-2.7108$ | $-4.1875$ | $1.0568$ | $0.1547$ |
| Air / abu, air / nongula organik | $-19.5941$ | $-9.4816$ | $-1.7995$ | 0 |
| Sukrosa / abu, sukrosa / nongula organik | $-32.3125$ | $-21.937$ | $-3.5614$ | 0 |



Suku air-sukrosa dicocokkan dengan kelarutan sukrosa dalam air dari 0 sampai 100 °C \[2\], dengan kenaikan titik didih sirup sukrosa murni pada kondisi pan (65 sampai 85 °C dan 3 sampai 4.5 kg sukrosa per kg air) \[3\], dan dengan aktivitas air larutan encer \[4\]. Suku pengotor dicocokkan dengan koefisien kelarutan molase tebu Australia (korelasi SC-1 dari Miller dan Beath, seperti yang diberikan oleh Broadfoot dan Fraga \[6\]) dan dengan kenaikan titik didih sirup tebu dengan kemurnian 60 sampai 90 \[3\]. Pengotor dibagi sebagai abu dan nongula organik tebu, dan gula pereduksi sebagai setengah glukosa dan setengah fruktosa.

#### Kristalisasi {#kristalisasi-.unnumbered}

Sukrosa mengkristal ketika aktivitasnya dalam cairan mencapai aktivitas padatan,



\[
\ln\left(x\gamma\right)=-\frac{\Delta H_{f}}{RT}\left(1-\frac{T}{T_{f}}\right)-\frac{\Delta c_{p}}{R}\left(\frac{T-T_{f}}{T}+\ln\frac{T_{f}}{T}\right)
\]


dengan $T_{f}=459.15$ K, $\Delta H_{f}=57$ kJ/mol, dan $\Delta c_{p}=200.1$ J/(mol K), nilai dari model S-UNIFAC. Flash bawaan menangani padatan, cairan, dan uap secara bersamaan: pemanas pada temperatur didih suatu pan memberikan massecuite beserta kristalnya, cairan induknya, dan uap yang meninggalkannya.

