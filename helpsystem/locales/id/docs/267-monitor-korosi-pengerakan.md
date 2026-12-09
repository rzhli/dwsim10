# Monitor Korosi & Pengerakan

*Monitor Korosi dan Pengerakan* (*Corrosion & Scaling Monitor*, CSM) mengevaluasi risiko korosi dan pengerakan pada pipa, penukar panas, dan peralatan logam dari aliran material berair DWSIM. Monitor ini adalah ekstensi operasi unit: monitor dilampirkan ke Segmen Pipa, Penukar Panas, atau Penukar Panas Shell-and-Tube Lanjutan melalui **Alat** $\rightarrow$ **Manajer Ekstensi Operasi Unit**, dan berjalan setiap kali operasi unit induknya dihitung. Monitor membaca aliran masuk induknya beserta profil suhu, tekanan, dan kecepatan yang dihitungnya, dan tidak mengubah aliran apa pun. Hasil ditulis sebagai properti tambahan operasi unit induk (kunci yang diawali dengan `CSA_`) dan sebagai laporan Markdown di `CSA_MarkdownReport`, yang terbuka di Penampil Laporan Markdown.

Perhitungan disusun dalam empat modul berurutan: (1) spesiasi ion; (2) laju korosi; (3) indeks pengerakan; (4) sisa umur pakai dan dosis inhibitor.

#### Spesiasi Ion {#sec:csm:speciation}

Spesiasi ion menentukan konsentrasi dan aktivitas ion dalam larutan dari komposisi analitik (total) aliran (konsentrasi karbon total, sulfida, sulfat, dan kation logam) serta kondisi operasi $T$ dan $P$.

##### Kekuatan Ion {#kekuatan-ion-.unnumbered}

Kekuatan ion $I$ (mol kg$^{-1}$) dihitung sebagai:


<a id="eq:ionic_strength"></a>

\[
I = \frac{1}{2}\sum_{i} m_i z_i^2\tag{1}
\]


dengan $m_i$ adalah molalitas ion $i$ (mol kg$^{-1}$) dan $z_i$ adalah bilangan muatannya.

##### Koefisien Aktivitas {#koefisien-aktivitas-2-.unnumbered}

Model Debye–Hückel yang diperluas (EDHE) dipakai dengan parameter ukuran ion individual $a_i$ :


<a id="eq:edhe"></a>

\[
\log_{10}\gamma_i
    = -\frac{A\,z_i^2\,\sqrt{I}}{1 + B\,a_i\,\sqrt{I}}\tag{2}
\]


Parameter Debye–Hückel $A$ dan $B$ bervariasi terhadap suhu menurut korelasi :


<a id="eq:A_DH"></a><a id="eq:B_DH"></a>

\[
\begin{align}
  A(T) &= 1.131 + 1.335\times10^{-3}(T-298.15)
            + 1.164\times10^{-5}(T-298.15)^2
  \tag{3} \\
  B(T) &= 3.281 + 5.793\times10^{-3}(T-298.15)
  \tag{4}
\end{align}
\]


dengan $T$ adalah suhu dalam kelvin. Untuk kekuatan ion di atas 0.5 mol kg$^{-1}$, model Davies dipakai sebagai alternatif:


<a id="eq:davies"></a>

\[
\log_{10}\gamma_i
    = -A\,z_i^2
      \left(\frac{\sqrt{I}}{1+\sqrt{I}} - 0.3\,I\right)\tag{5}
\]


##### Konstanta Kesetimbangan {#konstanta-kesetimbangan-1-.unnumbered}

Semua konstanta kesetimbangan dikoreksi terhadap suhu. Konstanta ionisasi air mengikuti :


<a id="eq:Kw"></a>

\[
\ln K_w(T)
    = -\frac{4808.1}{T} - 7.077\ln T + 26.88\tag{6}
\]


Untuk sistem karbonat, konstanta disosiasi pertama dan kedua asam karbonat adalah:


<a id="eq:Ka1"></a><a id="eq:Ka2"></a>

\[
\begin{align}
  \log_{10}K_{a1,\mathrm{CO_{2}}}(T)
    &\approx -6.35 + 5.0\times10^{-3}(T-298.15)
  \tag{7} \\
  \log_{10}K_{a2,\mathrm{CO_{2}}}(T)
    &\approx -10.33 - 1.4\times10^{-2}(T-298.15)
  \tag{8}
\end{align}
\]


dan untuk sistem sulfida :


<a id="eq:Ka1H2S"></a>

\[
\log_{10}K_{a1,\mathrm{H_{2}S}}(T)
    \approx -6.99 - 6.0\times10^{-3}(T-298.15)\tag{9}
\]


##### Prosedur Penyelesaian {#prosedur-penyelesaian-.unnumbered}

Neraca muatan listrik larutan adalah:


<a id="eq:charge_balance"></a>

\[
\sum_{\mathrm{cations}} z_i m_i
    = \sum_{\mathrm{anions}} |z_j| m_j\tag{10}
\]


pH ditentukan secara iteratif dengan Newton–Raphson sampai $|\Delta\mathrm{pH}| < 10^{-8}$ dan $|\Delta I| < 10^{-6}$, dengan menghitung ulang koefisien aktivitas pada setiap iterasi. Aktivitas setiap spesies kemudian adalah:


<a id="eq:activity"></a>

\[
a_i = \gamma_i \, m_i\tag{11}
\]


Tabel [1](#tab:ion_params) mencantumkan parameter ukuran ion $a_i$ dan muatan $z_i$ yang dipakai pada model EDHE.



<a id="tab:ion_params"></a>



| Ion        | Rumus           | $z_i$ | $a_i$ (Å) |
|:-----------|:----------------|:-------:|:-----------:|
| Hidrogen   | H$^{+}$       |    1    |     9.0     |
| Hidroksida | OH$^{-}$      |   -1    |     3.5     |
| Kalsium    | Ca$^{2+}$     |    2    |     6.0     |
| Magnesium  | Mg$^{2+}$     |    2    |     8.0     |
| Barium     | Ba$^{2+}$     |    2    |     5.0     |
| Stronsium  | Sr$^{2+}$     |    2    |     5.0     |
| Besi(II)   | Fe$^{2+}$     |    2    |     6.0     |
| Besi(III)  | Fe$^{3+}$     |    3    |     9.0     |
| Natrium    | Na$^{+}$      |    1    |     4.0     |
| Kalium     | K$^{+}$       |    1    |     3.0     |
| Klorida    | Cl$^{-}$      |   -1    |     3.0     |
| Sulfat     | SO$_{4}^{2-}$ |   -2    |     4.0     |
| Bikarbonat | HCO$_{3}^{-}$ |   -1    |     4.0     |
| Karbonat   | CO$_{3}^{2-}$ |   -2    |     4.5     |
| Bisulfida  | HS$^{-}$      |   -1    |     3.5     |
| Sulfida    | S$^{2-}$      |   -2    |     5.0     |

Tabel 1: Parameter ion untuk model Debye–Hückel yang diperluas .



#### Model Laju Korosi {#sec:csm:corrosion}

Tiga mekanisme korosi dievaluasi secara independen. Laju korosi total diperkirakan secara konservatif sebagai jumlah kontribusi masing-masing:


<a id="eq:CR_total"></a>

\[
\mathrm{CR}_{\mathrm{total}} = \mathrm{CR}_{\mathrm{CO_{2}}}
                               + \mathrm{CR}_{\mathrm{O_{2}}}
                               + \mathrm{CR}_{\mathrm{H_{2}S}}\tag{12}
\]


Risiko diklasifikasikan menurut ambang NACE SP0775 (Tabel [2](#tab:corr_risk)).



<a id="tab:corr_risk"></a>



| Klasifikasi     | $\mathrm{CR}_{\mathrm{total}}$ (mm/thn) |
|:----------------|:-----------------------------------------:|
| Dapat diabaikan |                $<0.025$                 |
| Rendah          |             $0.025$–$0.1$             |
| Sedang          |             $0.1$–$0.25$              |
| Tinggi          |             $0.25$–$1.0$              |
| Parah           |                 $>1.0$                  |

Tabel 2: Klasifikasi risiko korosi .



##### Korosi CO$_{2}$: Model de Waard & Milliams {#sec:csm:co2}

Laju korosi CO$_{2}$ dihitung dengan model de Waard & Milliams , yang telah divalidasi secara luas untuk sistem minyak dan gas:


<a id="eq:CR_CO2_base"></a>

\[
\log_{10}\mathrm{CR}_{\mathrm{base}}
    = 5.8 - \frac{1710}{T} + 0.67\,\log_{10}p_{\mathrm{CO_{2}}}\tag{13}
\]


dengan $T$ adalah suhu dalam kelvin dan $p_{\mathrm{CO_{2}}}$ adalah tekanan parsial CO$_{2}$ dalam bar. Ini adalah persamaan di balik nomogram de Waard–Milliams. Hasilnya dalam mm/thn untuk baja karbon polos pada kondisi acuan ($\mathrm{pH} \approx 3.8$, tanpa lapisan pelindung).

Laju yang dikoreksi adalah:


<a id="eq:CR_CO2"></a>

\[
\mathrm{CR}_{\mathrm{CO_{2}}}
    = \mathrm{CR}_{\mathrm{base}}\;
      f_{T}\; f_{\mathrm{pH}}\; f_{m}\; f_{\mathrm{mat}}\tag{14}
\]


**Faktor suhu** $f_{T}$: di atas sekitar 60 °C, lapisan FeCO$_{3}$ yang mengendap menjadi pelindung dan menurunkan laju korosi. Nilainya didasarkan pada NORSOK M-506 (Tabel [3](#tab:fT)).



<a id="tab:fT"></a>



| Suhu (°C) | $f_{T}$ |
|:---------:|:---------:|
|  $<60$  |   1.00    |
|   60–80   |   0.80    |
|  80–100   |   0.60    |
|  100–120  |   0.30    |
| $>120$  |   0.15    |

Tabel 3: Faktor suhu $f_{T}$ untuk korosi CO$_{2}$ .



**Faktor pH** $f_{\mathrm{pH}}$: koreksi relatif terhadap pH acuan larutan yang hanya mengandung CO$_{2}$ (tanpa alkalinitas tambahan):


<a id="eq:f_pH"></a>

\[
f_{\mathrm{pH}}
    = \min\!\left(10,\;
        10^{0.317\,(\mathrm{pH}_{\mathrm{ref}} - \mathrm{pH})}\right)\tag{15}
\]


Batas atas 10 mencegah pH menurunkan laju lebih dari satu orde besaran di bawah acuan.

**Faktor perpindahan massa** $f_{m}$: reaksi pada permukaan baja dan transport CO$_{2}$ terlarut ke dinding bekerja sebagai tahanan seri :


<a id="eq:resistances"></a><a id="eq:Vm"></a><a id="eq:fm"></a>

\[
\begin{align}
  \frac{1}{\mathrm{CR}} &= \frac{1}{V_{r}} + \frac{1}{V_{m}} \tag{16} \\
  V_{m} &= 2.45\,\frac{U^{0.8}}{d^{0.2}}\,p_{\mathrm{CO_{2}}} \tag{17} \\
  f_{m} &= \frac{V_{m}}{V_{r} + V_{m}} \tag{18}
\end{align}
\]


dengan $V_{r} = \mathrm{CR}_{\mathrm{base}}\,f_{\mathrm{pH}}$ adalah laju terkendali reaksi (mm/thn), $V_{m}$ adalah laju terbatas perpindahan massa (mm/thn), $U$ adalah kecepatan cairan (m s$^{-1}$), $d$ adalah diameter dalam (m), dan $p_{\mathrm{CO_{2}}}$ dalam bar. Faktor ini mendekati 1 ketika perpindahan massa cepat ($V_{m} \gg V_{r}$) dan turun ketika aliran melambat. Jika kecepatan tidak tersedia, faktornya 1.

**Faktor material** $f_{\mathrm{mat}}$: paduan tahan korosi menunjukkan laju yang jauh lebih rendah daripada baja karbon (Tabel [4](#tab:fmat)).



<a id="tab:fmat"></a>



| Material                       | $f_{\mathrm{mat}}$ |
|:-------------------------------|:--------------------:|
| Baja karbon (API 5L X52/X65)   |        1.000         |
| Baja paduan martensitik 13% Cr |        0.050         |
| Baja tahan karat dupleks 2205  |        0.010         |
| Inconel 625                    |        0.001         |
| Titanium Gr. 2                 |        0.000         |

Tabel 4: Faktor material $f_{\mathrm{mat}}$ untuk korosi CO$_{2}$.



##### Korosi oleh O$_{2}$ Terlarut {#sec:csm:o2}

Korosi oksigen dikendalikan oleh arus pembatas katodik untuk reduksi O$_{2}$:


<a id="eq:iL_O2"></a>

\[
i_{L} = 4F\,k_{m,\mathrm{O_{2}}}\,[\mathrm{O_{2}}]\tag{19}
\]


dengan $F = 96485$ C mol$^{-1}$, $k_{m,\mathrm{O_{2}}}$ adalah koefisien perpindahan massa O$_{2}$ (m s$^{-1}$), dan $[\mathrm{O_{2}}]$ adalah konsentrasi molar (mol L$^{-1}$). Konversi ke laju korosi (faktor NACE RP0176 untuk besi, $n=2$):


<a id="eq:CR_O2"></a>

\[
\mathrm{CR}_{\mathrm{O_{2}}}
    = i_{L}\,f_{T}\,f_{\mathrm{Cl}}\,f_{\mathrm{mat}}
      \times 1.16\times10^{-3}\tag{20}
\]


Faktor klorida memperhitungkan kerusakan lapisan pasif:


<a id="eq:f_Cl"></a>

\[
f_{\mathrm{Cl}}
    = 1 + 0.5\,\log_{10}\!\left(1 + \frac{m_{\mathrm{Cl^{-}}}}{0.1}\right)\tag{21}
\]


##### Korosi H$_{2}$S dan Penilaian SSC {#sec:csm:h2s}

Laju korosi seragam H$_{2}$S mengikuti :


<a id="eq:CR_H2S"></a>

\[
\mathrm{CR}_{\mathrm{H_{2}S}}
    = 0.1\,p_{\mathrm{H_{2}S}}^{0.36}\,
      \exp\!\left[-3200\!\left(\frac{1}{T}-\frac{1}{298.15}\right)\right]
      f_{v}\,f_{\mathrm{pH}}\,f_{\mathrm{mat}}\tag{22}
\]


dengan $p_{\mathrm{H_{2}S}}$ dalam kPa dan:


<a id="eq:fv_H2S"></a>

\[
f_{v} = 1 + 0.15\,v^{1.2}\tag{23}
\]


dengan $v$ adalah kecepatan fluida dalam m s$^{-1}$.

**Penilaian Sulfide Stress Cracking (SSC)** mengikuti NACE MR0175 / ISO 15156 . Indeks keparahannya adalah:


<a id="eq:SSC_IS"></a><a id="eq:pH_lim"></a>

\[
\begin{align}
  \mathrm{IS} &= \mathrm{pH}_{\mathrm{lim}} - \mathrm{pH}
  \tag{24} \\
  \mathrm{pH}_{\mathrm{lim}}
    &= 3.5 + 0.5\,\log_{10}\!\left(\frac{p_{\mathrm{H_{2}S}}}{100}\right)
  \tag{25}
\end{align}
\]


Risiko SSC ditandai jika IS $>0$, $p_{\mathrm{H_{2}S}} \geq 0.3$ kPa, kekerasan melebihi 250 HB (22 HRC) atau tegangan kerja melebihi 450 MPa, dan materialnya rentan (baja karbon atau 13% Cr).

#### Indeks Pengerakan {#sec:csm:scaling}

Indeks kejenuhan umum $\mathrm{SI}_{i}$ untuk spesies mineral $i$ adalah:


<a id="eq:SI"></a>

\[
\mathrm{SI}_{i} = \log_{10}\!\frac{Q_{i}}{K_{\mathrm{sp},i}(T)}\tag{26}
\]


dengan $Q_{i}$ adalah hasil kali ion yang dihitung dari aktivitas ion dan $K_{\mathrm{sp},i}(T)$ adalah hasil kali kelarutan. $\mathrm{SI} > 0$ menunjukkan lewat jenuh (risiko pengendapan); $\mathrm{SI} < 0$ menunjukkan kurang jenuh.

##### Hasil Kali Kelarutan {#hasil-kali-kelarutan-.unnumbered}

Nilai $K_{\mathrm{sp}}$ yang bergantung pada suhu diberikan pada Tabel [5](#tab:Ksp).



<a id="tab:Ksp"></a>



| Mineral | Rumus | $\log_{10}K_{\mathrm{sp}}(T)$ |
|:---|:---|:---|
| Kalsit | CaCO$_{3}$ | $-171.91 - 0.0780\,T + 2839.3/T + 71.60\log_{10}T$ |
| Gipsum | CaSO$_{4}{\cdot}2$H$_{2}$O | $-4.481 + 9.516\times10^{-3}T_{C} - 1.077\times10^{-4}T_{C}^{2}$ |
| Anhidrit | CaSO$_{4}$ | $-4.268 - 1.869\times10^{-3}T_{C} + 2.577\times10^{-7}T_{C}^{2}$ |
| Barit | BaSO$_{4}$ | $-9.90 - 1.24\times10^{-2}T_{C} + 5.9\times10^{-5}T_{C}^{2}$ |
| Selestit | SrSO$_{4}$ | $-6.63 - 6.7\times10^{-3}T_{C}$ |
| Siderit | FeCO$_{3}$ | $-10.89 + 3.0\times10^{-3}(T-298.15)$ |
| Makinawit | FeS | $-3.60 - 8.0\times10^{-3}(T-298.15)$ |

Tabel 5: Korelasi hasil kali kelarutan untuk fase mineral utama.



$T$ dalam kelvin; $T_{C} = T - 273.15$ dalam °C.

##### Indeks Kejenuhan Langelier (LSI) {#indeks-kejenuhan-langelier-lsi-.unnumbered}

LSI mengukur kecenderungan pengendapan CaCO$_{3}$:


<a id="eq:LSI"></a>

\[
\mathrm{LSI} = \mathrm{pH} - \mathrm{pH}_{s}\tag{27}
\]




<a id="eq:pHs"></a>

\[
\mathrm{pH}_{s}
    = \log_{10}\!\frac{K_{a2}}{K_{\mathrm{sp,calcite}}}
      - \log_{10}(a_{\mathrm{Ca^{2+}}})
      - \log_{10}(a_{\mathrm{HCO_{3}^{-}}})\tag{28}
\]


LSI $> 0$: membentuk kerak; LSI $< 0$: korosif (kurang jenuh).

##### Indeks Stabilitas Ryznar (RSI) {#indeks-stabilitas-ryznar-rsi-.unnumbered}

RSI memberikan korelasi lapangan yang lebih baik daripada LSI:


<a id="eq:RSI"></a>

\[
\mathrm{RSI} = 2\,\mathrm{pH}_{s} - \mathrm{pH}\tag{29}
\]


Interpretasinya diberikan pada Tabel [6](#tab:RSI).



<a id="tab:RSI"></a>



|   RSI    | Kecenderungan                            |
|:--------:|:-----------------------------------------|
| $<4.5$ | Pengerakan parah                         |
| 4.5–5.5  | Pengerakan berat                         |
| 5.5–6.5  | Sebagian pengerakan                      |
| 6.5–7.0  | Stabil / kecenderungan pengerakan ringan |
| 7.0–8.0  | Stabil / sedikit korosif                 |
| 8.0–9.0  | Korosif                                  |
| $>9.0$ | Sangat korosif                           |

Tabel 6: Interpretasi Indeks Stabilitas Ryznar .



##### Indeks Stiff–Davis (SDI) {#indeks-stiffdavis-sdi-.unnumbered}

Untuk larutan dengan kekuatan ion tinggi ($I > 0.5$ mol kg$^{-1}$, misalnya air laut dan air garam terproduksi), SDI mengoreksi pengaruh salinitas pada kelarutan kalsit:


<a id="eq:SDI"></a>

\[
\mathrm{SDI} = \mathrm{pH} - (p\mathrm{Ca} + p\mathrm{Alk} + K')\tag{30}
\]




<a id="eq:Kprime_SD"></a>

\[
K'(T,I)
    = \bigl[1.845 + 8.0\times10^{-3}\,T_{C}
            - 1.0\times10^{-4}\,T_{C}^{2}\bigr]
      - 0.45\,\sqrt{I} - 0.06\,I\tag{31}
\]


#### Sisa Umur Pakai {#sec:csm:rul}

Analisis Sisa Umur Pakai (RUL) mengikuti API570 dan API 579-1 / ASME FFS-1 .

##### Ketebalan Pensiun {#ketebalan-pensiun-.unnumbered}

Ketebalan minimum yang diperlukan menurut ASME B31.3 §304.1.2 adalah:


<a id="eq:t_req"></a>

\[
t_{\mathrm{req}}
    = \frac{P\,D}{2(SE + PY)}\tag{32}
\]


dengan $P$ adalah tekanan desain (MPa), $D$ diameter luar (mm), $S$ tegangan yang diizinkan (MPa), $E$ efisiensi sambungan las, dan $Y = 0.4$ untuk baja karbon/paduan di bawah 482 °C. Ketebalan pensiun adalah $t_{\mathrm{ret}} = \max(t_{\min}, t_{\mathrm{req}})$.

##### Laju Korosi Desain {#laju-korosi-desain-.unnumbered}

Laju desain adalah yang lebih konservatif antara model mekanistik dan laju yang diturunkan dari inspeksi:


<a id="eq:CR_design"></a>

\[
\mathrm{CR}_{\mathrm{design}}
    = \max(\mathrm{CR}_{\mathrm{model}},\;\mathrm{CR}_{\mathrm{measured}})\tag{33}
\]




<a id="eq:CR_measured"></a>

\[
\mathrm{CR}_{\mathrm{measured}}
    = \frac{t_{\mathrm{prev}} - t_{\mathrm{last}}}
           {\Delta t_{\mathrm{insp}}}\tag{34}
\]


##### Perhitungan RUL (API 570 Pers. 6.1) {#perhitungan-rul-api-570-pers.-6.1-.unnumbered}

Ketebalan saat ini yang diperkirakan adalah:


<a id="eq:t_current"></a>

\[
t_{\mathrm{current}}
    = t_{\mathrm{last}} - \mathrm{CR}_{\mathrm{design}}\,\Delta t\tag{35}
\]


dan sisa umur pakainya:


<a id="eq:RUL"></a>

\[
\mathrm{RUL}
    = \frac{t_{\mathrm{current}} - t_{\mathrm{ret}}}
           {\mathrm{CR}_{\mathrm{design}}}\tag{36}
\]


Umur proyeksi dibatasi pada 100 tahun, karena laju korosi yang mendekati nol menghasilkan nilai tanpa batas.

##### Basis Komponen pada Eksekusi Ekstensi {#basis-komponen-pada-eksekusi-ekstensi-.unnumbered}

Ketika monitor berjalan sebagai ekstensi, sisa umur dievaluasi pada titik dengan laju korosi tertinggi: bagian pipa dengan laju tertinggi, atau segmen penukar dengan laju tertinggi. Dinding diambil sebagai baru pada ketebalan nominalnya, karena flowsheet tidak membawa riwayat inspeksi, dan tekanan desain adalah tekanan masuk pipa atau sisi proses penukar. Untuk pipa, $t_{\min}$ adalah minimum struktural menurut ukuran pipa (1.8 mm hingga NPS 2, 2.0 mm untuk NPS 3, 2.3 mm untuk NPS 4, 2.8 mm untuk NPS 6 sampai 18, dan 3.1 mm di atasnya), dibatasi setengah dinding nominal. Untuk tabung penukar, $t_{\min}$ adalah 60 % dari dinding nominal, yang sesuai dengan kriteria penyumbatan yang lazim, yaitu kehilangan dinding 40 %. Jika penukar tidak memiliki geometri shell-and-tube, tabung 19.05 mm $\times$ 2.11 mm diasumsikan.

##### MAWP dan Interval Inspeksi {#mawp-dan-interval-inspeksi-.unnumbered}

Maximum Allowable Working Pressure pada ketebalan saat ini (ASME B31.3) adalah:


<a id="eq:MAWP"></a>

\[
\mathrm{MAWP}
    = \frac{2\,S\,E\,t_{\mathrm{current}}}{D - 2\,Y\,t_{\mathrm{current}}}\tag{37}
\]


Jika $\mathrm{MAWP} < P_{\mathrm{design}}$, peringatan penurunan peringkat dihasilkan.

Interval inspeksi ditetapkan sebagai nilai yang lebih kecil antara maksimum kategori risiko dan setengah RUL :


<a id="eq:t_insp"></a>

\[
t_{\mathrm{insp}}
    = \min\!\bigl(t_{\mathrm{max,cat}},\;\tfrac{1}{2}\,\mathrm{RUL}\bigr)\tag{38}
\]




<a id="tab:insp_intervals"></a>



| Risiko korosi   | $t_{\mathrm{max,cat}}$ (tahun) |
|:----------------|:--------------------------------:|
| Dapat diabaikan |                15                |
| Rendah          |                10                |
| Sedang          |                5                 |
| Tinggi          |                2                 |
| Parah           |                1                 |

Tabel 7: Interval inspeksi maksimum menurut kategori risiko .



#### Dosis Inhibitor Kimia {#sec:csm:inhibitors}

Pada eksekusi ekstensi, inhibitor korosi diukur pada titik dengan laju korosi tertinggi dan inhibitor kerak pada titik dengan LSI tertinggi. Volume injeksi memakai laju alir volumetrik cair aliran masuk induk, dengan target bawaan pada Tabel [9](#tab:params).

##### Inhibitor Korosi {#inhibitor-korosi-.unnumbered}

Efisiensi inhibisi amina pembentuk lapisan dan fosfat mengikuti model adsorpsi Langmuir :


<a id="eq:IE"></a>

\[
\eta = 100\,\bigl[1 - e^{-k_{\mathrm{ads}}\,C_{\mathrm{inh}}}\bigr]\tag{39}
\]




<a id="eq:kads"></a>

\[
k_{\mathrm{ads}}(T)
    = k_{\mathrm{ads}}^{0}\,
      \exp\!\left[-E_{a}\!\left(\frac{1}{T}-\frac{1}{298.15}\right)\right]\tag{40}
\]


Parameter menurut keluarga inhibitor tercantum pada Tabel [8](#tab:inh_params).



<a id="tab:inh_params"></a>



| Jenis | Aplikasi | $k_{\mathrm{ads}}^{0}$ (L mg$^{-1}$) | $E_{a}$ (K) |
|:---|:--:|:--:|:--:|
| Imidazolin + amida | CO$_{2}$ | 0.060 | 1200 |
| Imidazolin kuaterner | CO$_{2}$/H$_{2}$S | 0.055 | 1500 |
| Garam seng + fosfat | O$_{2}$ | 0.040 | — |
| Pembentuk lapisan seng fosfat | Umum | 0.050 | — |

Tabel 8: Parameter adsorpsi untuk keluarga inhibitor korosi utama .



Dosis yang diperlukan dan volume produk harian adalah:


<a id="eq:C_inh"></a>

\[
C_{\mathrm{inh}}
    = -\frac{1}{k_{\mathrm{ads}}}\,
       \ln(1 - \eta^{*}), \qquad
  \eta^{*} = 1 - \frac{\mathrm{CR}^{*}}{\mathrm{CR}_{\mathrm{total}}}\tag{41}
\]




<a id="eq:V_prod"></a>

\[
V_{\mathrm{prod}}
    = \frac{C_{\mathrm{inh}}\,Q}{1000\,\chi_{\mathrm{active}}}\tag{42}
\]


dengan $Q$ adalah laju alir fluida (m$^{3}$ hari$^{-1}$) dan $\chi_{\mathrm{active}}$ adalah fraksi massa bahan aktif dalam produk komersial.

##### Inhibitor Kerak: Model Ambang {#inhibitor-kerak-model-ambang-.unnumbered}

Inhibisi ambang bergantung pada konsentrasi fosfonat atau polimer yang sub-stoikiometris untuk menghambat pertumbuhan kristal . Dosis ambang untuk CaCO$_{3}$ adalah:


<a id="eq:Cth_CaCO3"></a>

\[
C_{\mathrm{th,CaCO_{3}}}
    = A\,
      \sqrt{\frac{c_{\mathrm{Ca^{2+}}}}{1000}
            \cdot
            \frac{c_{\mathrm{HCO_{3}^{-}}}}{1000}}\;
      (\mathrm{LSI})^{0.6}\;
      e^{0.02(T_{C} - 25)}\;
      (1 + 0.3\sqrt{I})\tag{43}
\]


dengan $c$ dalam mg L$^{-1}$ dan $A = 0.8$ untuk HEDP (LSI $< 1.5$) atau $A = 1.8$ untuk DTPMP (LSI $\geq 1.5$).

Untuk BaSO$_{4}$ :


<a id="eq:Cth_BaSO4"></a>

\[
C_{\mathrm{th,BaSO_{4}}}
    = 0.45\,
      \sqrt{c_{\mathrm{Ba^{2+}}}}\;
      \mathrm{SI}_{\mathrm{Barite}}^{0.7}\;
      e^{0.025(T_{C} - 25)}\;
      (1 + 0.5\sqrt{I})\tag{44}
\]


Ketika $\mathrm{SI}_{\mathrm{Barite}} > 2.0$, inhibisi ambang saja mungkin tidak memadai; penghilangan sulfat dengan nanofiltrasi atau pengenceran dengan air terproduksi perlu dievaluasi.

Untuk CaSO$_{4}$ (gipsum / anhidrit), campuran ATMP dan poliakrilat lebih disarankan:


<a id="eq:Cth_CaSO4"></a>

\[
C_{\mathrm{th,CaSO_{4}}}
    = 1.5\,
      \sqrt{\frac{c_{\mathrm{Ca^{2+}}}}{1000}
            \cdot
            \frac{c_{\mathrm{SO_{4}^{2-}}}}{1000}}\;
      (\mathrm{SI}_{\mathrm{max}} + 1)^{0.7}\;
      e^{0.015(T_{C} - 25)}\tag{45}
\]


Perkiraan biaya bahan kimia harian adalah:


<a id="eq:cost"></a>

\[
C_{\mathrm{chem}}
    = c_{\mathrm{unit}}\,
      \sum_{j} V_{\mathrm{prod},j}\tag{46}
\]


dengan $c_{\mathrm{unit}}$ adalah biaya produk per satuan (USD L$^{-1}$; bawaan: 3.50 USD L$^{-1}$).

#### Analisis Inkremental pada Penukar Panas {#sec:csm:hx}

Gradien suhu sepanjang penukar panas mengubah konstanta kesetimbangan lokal, indeks kejenuhan, dan laju korosi. CSM membagi penukar menjadi $N$ segmen ($N = 20$ secara bawaan) dengan interpolasi linear:


<a id="eq:T_segment"></a><a id="eq:Tw_segment"></a>

\[
\begin{align}
  T_{\mathrm{fluid},i}
    &= T_{\mathrm{in}} + \frac{i}{N-1}\,(T_{\mathrm{out}} - T_{\mathrm{in}})
  \tag{47} \\
  T_{\mathrm{wall},i}
    &= T_{w,\mathrm{in}} + \frac{i}{N-1}\,(T_{w,\mathrm{out}} - T_{w,\mathrm{in}})
  \tag{48}
\end{align}
\]


Pada setiap segmen $i$, spesiasi dihitung ulang pada suhu lokal sambil mempertahankan konsentrasi analitik masuk (tanpa akumulasi pengendapan), dan semua modul korosi dan pengerakan dievaluasi pada suhu dinding lokal $T_{\mathrm{wall},i}$.

Front pengendapan didefinisikan sebagai posisi aksial relatif $x_{f}$ ketika LSI melewati nol, yang menunjukkan awal pengendapan CaCO$_{3}$ di sepanjang berkas tabung.

#### Parameter Konfigurasi {#sec:csm:params}

Semua parameter yang dapat dikonfigurasi beserta nilai bawaannya tercantum pada Tabel [9](#tab:params). Ketika monitor berjalan sebagai ekstensi, geometri, kecepatan, tekanan, dan laju alir berasal dari operasi unit induk (Bagian [Sisa Umur Pakai](#sec:csm:rul) dan [Dosis Inhibitor Kimia](#sec:csm:inhibitors)) dan entri lainnya tetap memakai nilai bawaan.



<a id="tab:params"></a>



<table>
<caption>Tabel 9: Parameter konfigurasi Monitor Korosi &amp; Pengerakan.</caption>
<thead>
<tr>
<th style="text-align: left;">Parameter</th>
<th style="text-align: center;">Satuan</th>
<th style="text-align: center;">Bawaan</th>
<th style="text-align: left;">Deskripsi</th>
</tr>
</thead>
<tbody>
<tr>
<td colspan="4" style="text-align: center;">Table <a href="#tab:params" data-reference-type="ref" data-reference="tab:params">85</a> (lanjutan)</td>
</tr>
<tr>
<td style="text-align: left;">Parameter</td>
<td style="text-align: center;">Satuan</td>
<td style="text-align: center;">Bawaan</td>
<td style="text-align: left;">Deskripsi</td>
</tr>
<tr>
<td colspan="4" style="text-align: right;">Berlanjut ke halaman berikutnya…</td>
</tr>
<tr>
<td style="text-align: left;">Diameter dalam</td>
<td style="text-align: center;">m</td>
<td style="text-align: center;">0.1016</td>
<td style="text-align: left;">Diameter dalam pipa</td>
</tr>
<tr>
<td style="text-align: left;">Kecepatan fluida</td>
<td style="text-align: center;">m s<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: center;">1.0</td>
<td style="text-align: left;">Kecepatan aliran rata-rata</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(p_{\mathrm{CO_{2}}}\)</span></td>
<td style="text-align: center;">bar</td>
<td style="text-align: center;">0</td>
<td style="text-align: left;">Tekanan parsial CO<span class="math inline">\(_{2}\)</span> (0 = hitung)</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(p_{\mathrm{H_{2}S}}\)</span></td>
<td style="text-align: center;">kPa</td>
<td style="text-align: center;">0</td>
<td style="text-align: left;">Tekanan parsial H<span class="math inline">\(_{2}\)</span>S (0 = hitung)</td>
</tr>
<tr>
<td style="text-align: left;">O<span class="math inline">\(_{2}\)</span> terlarut</td>
<td style="text-align: center;">ppb</td>
<td style="text-align: center;">0</td>
<td style="text-align: left;">Oksigen terlarut</td>
</tr>
<tr>
<td style="text-align: left;">Material</td>
<td style="text-align: center;">—</td>
<td style="text-align: center;">Baja karbon</td>
<td style="text-align: left;">Kelas material</td>
</tr>
<tr>
<td style="text-align: left;">Tegangan kerja</td>
<td style="text-align: center;">MPa</td>
<td style="text-align: center;">200</td>
<td style="text-align: left;">Tegangan operasi</td>
</tr>
<tr>
<td style="text-align: left;">Kekerasan</td>
<td style="text-align: center;">HB</td>
<td style="text-align: center;">200</td>
<td style="text-align: left;">Kekerasan Brinell</td>
</tr>
<tr>
<td style="text-align: left;">Ketebalan nominal</td>
<td style="text-align: center;">mm</td>
<td style="text-align: center;">9.53</td>
<td style="text-align: left;">Ketebalan dinding nominal</td>
</tr>
<tr>
<td style="text-align: left;">Ketebalan minimum</td>
<td style="text-align: center;">mm</td>
<td style="text-align: center;">3.0</td>
<td style="text-align: left;">Ketebalan minimum yang diizinkan</td>
</tr>
<tr>
<td style="text-align: left;">Diameter luar</td>
<td style="text-align: center;">mm</td>
<td style="text-align: center;">114.3</td>
<td style="text-align: left;">Diameter luar</td>
</tr>
<tr>
<td style="text-align: left;">Tekanan desain</td>
<td style="text-align: center;">MPa</td>
<td style="text-align: center;">5.0</td>
<td style="text-align: left;">Tekanan desain</td>
</tr>
<tr>
<td style="text-align: left;">Tegangan yang diizinkan</td>
<td style="text-align: center;">MPa</td>
<td style="text-align: center;">138.0</td>
<td style="text-align: left;">Tegangan yang diizinkan material</td>
</tr>
<tr>
<td style="text-align: left;">Ketebalan ukur terakhir</td>
<td style="text-align: center;">mm</td>
<td style="text-align: center;">0</td>
<td style="text-align: left;">Ketebalan inspeksi UT terakhir</td>
</tr>
<tr>
<td style="text-align: left;">Tanggal ukur terakhir</td>
<td style="text-align: center;">—</td>
<td style="text-align: center;">—</td>
<td style="text-align: left;">Tanggal inspeksi UT terakhir</td>
</tr>
<tr>
<td style="text-align: left;">Ketebalan sebelumnya</td>
<td style="text-align: center;">mm</td>
<td style="text-align: center;">0</td>
<td style="text-align: left;">Ketebalan inspeksi sebelumnya</td>
</tr>
<tr>
<td style="text-align: left;">Tanggal ukur sebelumnya</td>
<td style="text-align: center;">—</td>
<td style="text-align: center;">—</td>
<td style="text-align: left;">Tanggal inspeksi sebelumnya</td>
</tr>
<tr>
<td style="text-align: left;">Tanggal pemasangan</td>
<td style="text-align: center;">—</td>
<td style="text-align: center;">—</td>
<td style="text-align: left;">Tanggal pemasangan komponen</td>
</tr>
<tr>
<td style="text-align: left;">Laju alir fluida</td>
<td style="text-align: center;">m<span class="math inline">\(^{3}\)</span> hari<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: center;">100</td>
<td style="text-align: left;">Laju alir volumetrik total</td>
</tr>
<tr>
<td style="text-align: left;">Target laju korosi</td>
<td style="text-align: center;">mm/thn</td>
<td style="text-align: center;">0.10</td>
<td style="text-align: left;">Target laju korosi setelah inhibisi</td>
</tr>
<tr>
<td style="text-align: left;">Target LSI</td>
<td style="text-align: center;">—</td>
<td style="text-align: center;">0.0</td>
<td style="text-align: left;">Target indeks Langelier</td>
</tr>
<tr>
<td style="text-align: left;">Biaya bahan kimia</td>
<td style="text-align: center;">USD L<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: center;">3.50</td>
<td style="text-align: left;">Biaya satuan produk kimia</td>
</tr>
</tbody>
</table>



#### Properti Keluaran {#sec:csm:outputs}

Setelah perhitungan, hasil tersedia sebagai `ExtraProperties` operasi unit induk, yang dapat diakses melalui editor objek DWSIM, konsol IronPython, dan API CAPE-OPEN (Tabel [10](#tab:outputs)). Segmen pipa juga membawa kunci per bagian (`CSA_Sec{n}_…`) dan profil per inkremen (`CSA_Inc…`); penukar panas membawa kondisi segmen korosi dan pengerakan terburuknya (`CSA_WorstCR_…`, `CSA_WorstLSI_…`).



<a id="tab:outputs"></a>



| Properti                     | Satuan   | Deskripsi                            |
|:-----------------------------|:---------|:-------------------------------------|
| `CSA_MaxCR_mmyr`             | mm/thn   | Laju korosi total tertinggi          |
| `CSA_MaxLSI`                 | —        | Indeks Kejenuhan Langelier tertinggi |
| `CSA_MaxSI_Barite`           | —        | Indeks kejenuhan barit tertinggi     |
| `CSA_MaxSI_Gypsum`           | —        | Indeks kejenuhan gipsum tertinggi    |
| `CSA_HasSSCRisk`             | —        | 1 = risiko SSC; 0 = tidak ada risiko |
| `CSA_RUL_yr`                 | thn      | Sisa umur pakai                      |
| `CSA_CurrentThickness_mm`    | mm       | Ketebalan saat ini yang diperkirakan |
| `CSA_RetirementThickness_mm` | mm       | Ketebalan pensiun                    |
| `CSA_MAWP_MPa`               | MPa      | MAWP pada ketebalan saat ini         |
| `CSA_IntegrityStatus`        | —        | Status integritas (API 570)          |
| `CSA_NextInspection`         | —        | Tanggal inspeksi berikutnya          |
| `CSA_CorrInhib_Dose_ppm`     | ppm      | Dosis inhibitor korosi               |
| `CSA_ChemCost_USD_day`       | USD/hari | Biaya bahan kimia harian             |
| `CSA_TreatmentStrategy`      | —        | Strategi perlakuan utama             |
| `CSA_MarkdownReport`         | —        | Laporan lengkap (Markdown)           |

Tabel 10: Properti keluaran utama Monitor Korosi & Pengerakan.



