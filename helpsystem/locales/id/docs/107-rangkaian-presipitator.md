# Rangkaian Presipitator

Lindi hamil (pregnant liquor) dan slurry bibit melewati tangki berpengaduk secara seri. Pada setiap tangki, gibsit mengendap pada bibit dengan laju pertumbuhan White dan Bateman \[16\], seperti yang diimplementasikan SysCAD:



\[
G=k_{G}\exp(-E/RT)\,C^{-0.5}\left(\frac{A-A^{*}}{C}\right)^{2}\quad\mu\text{m/h}
\]


dengan $k_{G}=2.5\times10^{12}$ (bawaan pabrik SysCAD) dan $E/R=8500$ K. Hidrat mengendap pada $\rho G$ per m<sup>2</sup> permukaan bibit ($\rho=2420$ kg/m<sup>3</sup>), dan permukaannya adalah permukaan spesifik dikalikan hidrat yang ditahan dalam tangki. Permukaan spesifik tetap pada nilai bibit atau mengikuti jumlah partikel bola yang sama, yang turun karena aglomerasi dengan kernel $K\,G/(D_{i}+D_{j})$ dari Livk dan Ilievski. Tangki mengikuti profil temperatur, dengan beban pendinginan pada port panas, atau berjalan secara adiabatik. Distribusi ukuran partikel dan nukleasi tidak dimodelkan.







| Pemeriksaan | Model | Dipublikasikan |
|:---|:--:|:--:|
| Batch dengan bibit halus, 74 °C (US 4305913): A/C pada 8 / 16 jam | 0.500 / 0.459 | sekitar 0.475 |
| BayeX, 18 tangki pada 65 °C \[18\]: rms profil A/C | 0.013 | (satu $k_{G}$ dicocokkan) |
| BayeX: produktivitas, g/L | 81.1 | 78.1 \[18\] |
| BayeX: kenaikan 24 $\times$ 4000 dibanding 12 $\times$ 8000 m<sup>3</sup>, g/L | 0.76 | 0.8 \[18\] |



Konstanta pertumbuhan pabrik cocok dengan batch, sedangkan model BayeX memerlukan konstanta 2.5 kali lebih tinggi: konstanta pertumbuhan adalah parameter penyetelan setiap kilang.

