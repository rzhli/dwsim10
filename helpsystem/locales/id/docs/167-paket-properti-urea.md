# Paket properti urea

Kedua paket tersebut menerima Ammonia, Carbon dioxide, Water, Urea, dan Biuret sebagai senyawa semu dan melakukan spesiasi cairan secara internal menjadi $\ce{NH4+}$, $\ce{NH2COO-}$, $\ce{HCO3-}$, dan molekul bebas, sehingga aliran tidak pernah memerlukan senyawa ion atau karbamat:


\[
\ce{2NH3 + CO2 <=> NH4+ + NH2COO-}\qquad
\ce{NH3 + CO2 + H2O <=> NH4+ + HCO3-}
\]


Pembentukan karbamat dan kesetimbangan bikarbonat berlangsung cepat dan tetap berada pada kesetimbangan di setiap flash. Dehidrasi karbamat menjadi urea berlangsung lambat, sehingga hanya Reaktor Urea dan Stripper Urea (*Urea Stripper*) yang mengubah jumlah urea. Gas lain (N<sub>2</sub>, O<sub>2</sub>, H<sub>2</sub>, Ar, CH<sub>4</sub>) mengikuti hukum Henry atau tekanan uapnya, dan uapnya mengikuti SRK tanpa parameter biner.

Satu model cairan tidak dapat mencakup kedua daerah tekanan pada pabrik urea. Setelah disesuaikan ulang hanya pada data 5 hingga 30 bar, model sintesis tetap memiliki rms 22 % pada tekanan, sehingga setiap daerah memiliki paketnya sendiri dengan acuan entalpi gas ideal yang sama. Karena itu, aliran dari kedua paket dapat dicampur tanpa lompatan entalpi.

#### Urea (Synthesis Loop)

Cairannya adalah UNIQUAC elektrolit dari Isla dan Irazoqui \[1\] seperti yang ditranskripsikan oleh Santos \[2\], dengan konstanta kesetimbangan dari Anderson, fugasitas standar NH<sub>3</sub>, dan konstanta Henry CO<sub>2</sub>. Seperti yang ditranskripsikan, model ini memberikan tekanan gelembung 82 hingga 93 bar, sedangkan Ramasamy \[3\] memberikan 136 hingga 160 bar. Karena itu, lima pergeseran konstanta disesuaikan: $\ln K$ pembentukan karbamat +1.000, $\ln K$ dehidrasi karbamat -0.426, $\ln K$ pembentukan bikarbonat +2.508, $\ln f^0$ NH<sub>3</sub> +0.501, dan $\ln H$ CO<sub>2</sub> -0.513. Targetnya adalah konversi dan tekanan gelembung dari lima titik optimum pada Tabel 6.2 Ramasamy, korelasi Inoue, dan cairan pool condenser (N/C 2.95, H/C 0.4, konversi 36 %) yang mendidih mendekati 140 bar pada 170 °C. Pergeseran tersebut tidak bergantung pada temperatur, sehingga entalpi reaksi tetap sama dengan entalpi konstanta Anderson.







| Titik Tabel 6.2 \[3\]   | Konversi | Tabel  | P gelembung (bar) | Tabel |
|:------------------------|:---------|:-------|:------------------|:------|
| W 0.0, L 2.91, 194.2 °C | 74.4 %   | 77.3 % | 147.6             | 160.0 |
| W 0.2, L 3.04, 192.9 °C | 71.3 %   | 72.6 % | 145.5             | 154.5 |
| W 0.4, L 3.06, 191.6 °C | 67.4 %   | 67.8 % | 141.5             | 148.2 |
| W 0.6, L 3.08, 190.5 °C | 63.8 %   | 63.5 % | 137.6             | 142.8 |
| W 0.8, L 3.10, 188.9 °C | 60.4 %   | 59.6 % | 132.2             | 135.9 |



Konversi pada grid Inoue berada dalam selisih 1.8 poin. Jika 2 NH<sub>3</sub>(g) dan CO<sub>2</sub>(g) membentuk urea(l) dan air(l) pada 185 °C, paket memberikan -112.5 kJ/mol dibandingkan -110.5 kJ/mol dari data NIST dan JANAF.

#### Urea (Recirculation and Finishing)

Cairannya adalah Extended UNIQUAC dari Darde \[4\] sebagaimana dipublikasikan, dengan air simetris, zat terlarut rasional tidak simetris, dan suku Debye-Hückel. Konstanta kesetimbangan air, amonium, CO<sub>2</sub>, dan bikarbonat berasal dari basis data USGS PHREEQC, konstanta karbamat dari data pembentukan Darde untuk $\ce{NH2COO-}$ dengan NBS 1982, dan konstanta Henry NH<sub>3</sub> dan CO<sub>2</sub> dari Rumpf dan Maurer seperti yang dikutip Darde. Urea dan biuret memakai cairan murni sebagai acuan, dan pasangan air terhadap NH<sub>3</sub>, CO<sub>2</sub>, serta ion. Pasangan urea-air disesuaikan dengan kelarutan IUPAC dari 0 hingga 100 °C dan dengan lelehan dari evaporator akhir US 5,273,623 (99.75 % pada 138 °C dan 0.03 bar).

Terhadap 45 cairan pada Tabel 4.1 Ramasamy (5.41 hingga 30 bar), yang tidak dipakai Darde untuk penyesuaian, galat tekanan rata-rata adalah -2 % dengan rms 38 %. Cairan dengan CO<sub>2</sub>/NH<sub>3</sub> hingga 0.45 berada 16 % lebih rendah, dan cairan yang lebih kaya memiliki sebaran lebih besar. Pada evaporator, cairannya sebagian besar urea dan air dengan beberapa persen NH<sub>3</sub> dan CO<sub>2</sub>, yang lebih dekat dengan rentang encer pada data Darde sendiri.

#### Yang Ditambahkan oleh Kedua Paket

**Entalpi:** Entalpi cairan adalah jumlah entalpi keadaan standar spesies sebenarnya ditambah entalpi lebih dari model aktivitas. Urea dan biuret berasal dari kristal NIST-nya dengan data peleburan. Setelah itu, paket mengurangkan entalpi pembentukan yang disimpan DWSIM untuk setiap senyawa.

**Tekanan uap urea:** Urea pada DWSIM mendidih pada 465 K, sehingga lelehan akan dikirim ke fasa uap. Paket memakai Clausius-Clapeyron dengan entalpi sublimasi dan peleburan NIST, yang diberi jangkar pada 34 Pa pada 138 °C dari urea yang meninggalkan evaporator US 5,273,623. Uap tersebut mencakup entrainment, sehingga jangkar ini merupakan batas atas.

**Kristalisasi:** Flash mengendapkan urea dan biuret hingga cairan jenuh, dengan entalpi peleburan NIST (13.9 kJ/mol pada 405.8 K). Larutan 80 % yang didinginkan hingga 50 °C menyisakan cairan 66.96 % dibandingkan 67.03 % (IUPAC).

**Flash:** Paket memiliki flash sendiri: substitusi berturut-turut dengan redaman adaptif dan pemisahan Rachford-Rice, uji bidang singgung terhadap umpan sebagai uap dan sebagai cairan, kandidat dengan energi Gibbs terendah, lalu kristalisasi. Flash PH, PS, PV, dan TV mencari temperatur atau tekanan di sekitarnya.

**Densitas (*Density*):** Cairan memakai pencampuran ideal dari volume molar yang diestimasi, karena sumber terbuka tidak memberikan densitas larutan urea; uap memakai kompresibilitas SRK.

