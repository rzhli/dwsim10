# Peng-Robinson-Stryjek-Vera 2 (PRSV2 dan PRSV2-VL)

PRSV2 mempertahankan rakitan Peng-Robinson tetapi membuat parameter alfa bergantung pada temperatur:



<a id="eq:d-prsv2-kappa"></a>

\[
\begin{aligned}\kappa_{i} & =\kappa_{0,i}+\left[\kappa_{1,i}+\kappa_{2,i}\!\left(\kappa_{3,i}-T_{r,i}\right)\!\left(1-\sqrt{T_{r,i}}\right)\right]\\
 & \quad{}\times\left(1+\sqrt{T_{r,i}}\right)\!\left(0.7-T_{r,i}\right)
\end{aligned}\tag{1}
\]


dengan $T_{r,i}=T/T_{c,i}$ dan $\kappa_{0,i}=0.378893+1.4897153\,\omega_{i}-0.17131848\,\omega_{i}^{2}+0.0196554\,\omega_{i}^{3}$ . Karena $\kappa_{i}$ bergantung pada temperatur, turunan alfa mendapat satu suku tambahan



<a id="eq:d-prsv2-dadt"></a>

\[
\frac{da_{i}}{dT}=\Omega_{a}\frac{R^{2}T_{c,i}^{2}}{P_{c,i}}\,2\sqrt{\alpha_{i}}\left[\frac{d\kappa_{i}}{dT}\!\left(1-\sqrt{T_{r,i}}\right)-\frac{\kappa_{i}}{2\sqrt{T\,T_{c,i}}}\right]\tag{2}
\]


dengan $d\kappa_{i}/dT=(1/T_{c,i})\,d\kappa_{i}/dT_{r,i}$ diperoleh dengan mendiferensialkan ekspresi untuk $\kappa_{i}$ di atas terhadap $T_{r,i}$ . Semua yang lain mengikuti rakitan Peng-Robinson pada bagian sebelumnya. Turunan terhadap komposisi juga mendiferensialkan aturan pencampuran Stryjek-Vera yang bergantung pada komposisi.

Varian PRSV2-VL mengganti aturan pencampuran tersebut dengan bentuk van Laar



<a id="eq:d-prsv2vl-aij"></a>

\[
a_{ij}=\sqrt{a_{i}a_{j}}\left(1-\frac{k_{ij}k_{ji}}{x_{i}k_{ij}+x_{j}k_{ji}}\right)\tag{3}
\]


yang membawa dua matriks interaksi dan bergantung pada komposisi, tetapi tidak pada temperatur. Pengamatan tunggal inilah yang membuat turunan terhadap temperatur dapat diselesaikan: bagian dalam tanda kurung adalah konstanta terhadap $T$ , sehingga setiap $a_{ij}$ dan setiap jumlah yang dibangun darinya mempertahankan faktor komposisinya tanpa berubah dan hanya didiferensialkan melalui $a_{i}$ komponen murni,



<a id="eq:d-prsv2vl-daijdt"></a>

\[
\frac{\partial a_{ij}}{\partial T}=\frac{a_{ij}}{2}\left(\frac{1}{a_{i}}\frac{da_{i}}{dT}+\frac{1}{a_{j}}\frac{da_{j}}{dT}\right)\tag{4}
\]


dengan $da_{i}/dT$ dari Persamaan [2](#eq:d-prsv2-dadt). Hanya turunan terhadap temperatur yang tersedia dalam bentuk tertutup untuk varian ini, sedangkan turunan terhadap komposisi kembali menggunakan beda hingga. Dua pengaman menjaga agar hasil analitik tetap setia pada fungsi yang didiferensialkannya: rutin menolak menjawab, dan pemanggil kembali menggunakan beda hingga, setiap kali langkah pemeriksaan akar telah menggeser tekanan, karena cabang tersebut menambahkan suku yang tidak ikut diturunkan. Rutin ini juga mereproduksi pengaman numerik yang sama dengan yang diterapkan rutin fugasitas pada jumlah koreksinya, sehingga keduanya tidak mungkin mendiferensialkan ekspresi yang berbeda.

