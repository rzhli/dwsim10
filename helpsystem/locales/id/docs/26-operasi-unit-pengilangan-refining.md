# Operasi Unit Pengilangan (*Refining*)

Bagian ini menjelaskan rangkaian model operasi unit shortcut yang ditujukan untuk desain konseptual, penutupan neraca massa/energi, dan penapisan tekno-ekonomi kilang minyak bumi. Setiap model merupakan perhitungan eksplisit keadaan tunak yang menangkap perilaku yield, konversi, dan pemartisian kontaminan utama dari proses acuannya tanpa memerlukan penyetelan parameter kinetika yang rinci. Semua model berbagi vektor kontaminan yang sama (sulfur, nitrogen, sulfur merkaptan, Ni/V/Fe, CCR, aspalten, TAN) yang dibawa di seluruh flowsheet melalui pemartisian pseudokomponen berbobot massa.

#### Unit Distilasi Minyak Mentah Shortcut (CDU)

##### Ikhtisar {#ikhtisar-36}

**Shortcut CDU** memodelkan menara distilasi minyak mentah atmosferik (secara opsional digabungkan dengan vakum) sebagai kumpulan pemisahan berdasarkan titik potong TBP. Assay minyak mentah umpan dikarakterisasi oleh sekumpulan pseudokomponen yang dibangkitkan dari kurva TBP curah mengikuti metode Riazi dan Daubert . Tidak ada perhitungan tray demi tray; menara diperlakukan sebagai urutan pemotongan tajam yang ideal dengan tumpang tindih yang ditentukan pengguna dan dinyatakan melalui pita ketidakpastian titik potong.

##### Topologi Aliran {#topologi-aliran-6}







| **Port** | **Arah** | **Deskripsi** |
|:---|:---|:---|
| Crude In | Masukan (material) | Minyak mentah yang dipanaskan awal (setelah desalter) |
| LPG / OffGas | Keluaran (material) | Fraksi ringan di puncak menara |
| Naphtha | Keluaran (material) | Potongan gabungan nafta ringan + berat |
| Kerosene | Keluaran (material) | Penarikan samping kerosin / jet |
| Diesel | Keluaran (material) | Penarikan samping diesel ringan + berat (AGO) |
| AR / Bottoms | Keluaran (material) | Residu atmosferik |



##### Distribusi Titik Potong

Setiap pseudokomponen $c$ pada umpan ditetapkan ke potongan produk yang jendela TBP-nya memuat titik didih normalnya $T_{b,c}$:


<a id="eq:cdu_cutweight"></a>

\[
w_{c \rightarrow k}
      = \tfrac{1}{2}\!\left[
          \mathrm{erf}\!\left(\frac{T_{b,c} - T_{k-1}}{\sigma\sqrt{2}}\right)
        - \mathrm{erf}\!\left(\frac{T_{b,c} - T_{k}}{\sigma\sqrt{2}}\right)
        \right]\tag{1}
\]


dengan $T_{k-1}$ dan $T_{k}$ adalah titik potong TBP bawah dan atas untuk produk $k$ dan $\sigma$ (K) adalah ketidakpastian titik potong. Jika $\sigma \rightarrow 0$, [1](#eq:cdu_cutweight) menjadi penetapan potongan tajam.

Laju alir massa produk diperoleh dengan menjumlahkan fraksi potongan atas semua pseudokomponen:


<a id="eq:cdu_mprod"></a>

\[
\dot m_k = \sum_{c} w_{c \rightarrow k}\, \dot m_c\tag{2}
\]


##### Pemartisian Kontaminan

Kontaminan (S, N, Ni, V, Fe, CCR, aspalten) didistribusikan menurut kurva konsentrasi bergantung titik didih yang diberikan pengguna atau, sebagai alternatif, menggunakan korelasi bawaan Gary, Handwerk & Kaiser . Logam dan CCR terkonsentrasi di residu menurut


<a id="eq:cdu_contam"></a>

\[
x_k^{\mathrm{cont}} = f_{\mathrm{cont}}(T_{b,k})\tag{3}
\]


dengan langkah penutupan neraca massa yang menormalkan ulang distribusi sehingga massa kontaminan total pada semua produk sesuai dengan umpan.

#### Reaktor Hidrodesulfurisasi (HDS)

##### Ikhtisar {#ikhtisar-37}

Model **Shortcut HDS** mewakili reaktor hidrotreating unggun tetap yang beroperasi pada umpan distilat menengah. Konversi sulfur mengikuti ekspresi kinetika hukum pangkat orde ke-$n$ dengan ketergantungan tekanan parsial hidrogen yang eksplisit , dievaluasi pada liquid hourly space velocity (LHSV). Penghilangan nitrogen secara opsional dihitung menggunakan hukum Arrhenius yang independen.

##### Topologi Aliran {#topologi-aliran-7}







| **Port** | **Arah** | **Deskripsi** |
|:---|:---|:---|
| Feed In | Masukan (material) | Umpan hidrokarbon |
| H$_2$ Make-up | Masukan (material) | Umpan hidrogen |
| Product Out | Keluaran (material) | Hidrokarbon yang telah didesulfurisasi |
| Sour Gas Out | Keluaran (material) | H$_2$S + NH$_3$ + H$_2$ yang tidak bereaksi |



##### Kinetika

Laju konversi sulfur pseudo-homogen adalah


<a id="eq:hds_rate"></a>

\[
r_{\mathrm{S}} = k(T)\, C_{\mathrm{S}}^{\,n}\, P_{\mathrm{H_2}}^{\,m}\tag{4}
\]


dengan


<a id="eq:hds_arrhenius"></a>

\[
k(T) = k_0\, \exp\!\left(-\frac{E_a}{R T}\right)\tag{5}
\]


dengan $n$ adalah orde reaksi terhadap sulfur (biasanya 1.5–2), $m$ adalah orde tekanan parsial hidrogen, $k_0$ adalah faktor pra-eksponensial, $E_a$ adalah energi aktivasi semu, $T$ adalah temperatur reaktor, dan $C_{\mathrm{S}}$ adalah konsentrasi massa sulfur dalam fasa cair.

Integrasi [4](#eq:hds_rate) terhadap waktu tinggal reaktor $\tau = 1/\mathrm{LHSV}$ untuk $n \ne 1$ memberikan konversi sulfur:


<a id="eq:hds_conversion"></a>

\[
X_{\mathrm{S}} = 1 - \left[\,1 + (n-1)\, k\, P_{\mathrm{H_2}}^m
          \, C_{\mathrm{S,0}}^{\,n-1}\, \tau\,\right]^{-1/(n-1)}\tag{6}
\]


Sulfur merkaptan dihilangkan pada fraksi yang ditentukan pengguna $X_{\mathrm{RSH}}$ dan sulfur yang dihilangkan ditambahkan ke aliran sour gas sebagai H$_2$S.

##### Neraca Hidrogen

Konsumsi hidrogen kimiawi sebanding dengan massa sulfur dan (secara opsional) nitrogen yang dihilangkan:


<a id="eq:hds_h2cons"></a>

\[
\dot n_{\mathrm{H_2}}^{\mathrm{chem}}
        = \alpha_{\mathrm{S}}\, \dot m_{\mathrm{S,rem}}
        + \alpha_{\mathrm{N}}\, \dot m_{\mathrm{N,rem}}\tag{7}
\]


dengan koefisien stoikiometri $\alpha_{\mathrm{S}}$ (mol H$_2$ / kg S) dan $\alpha_{\mathrm{N}}$ (mol H$_2$ / kg N).

#### Unit Fluid Catalytic Cracking (FCC)

##### Ikhtisar {#ikhtisar-38}

**Shortcut FCC** mendukung dua metode yield: *yield-slate* empiris yang disesuaikan menurut kualitas umpan (CCR) dan model *kinetika Weekman* tiga-lump yang disederhanakan . Unit ini memodelkan pasangan riser/regenerator yang digabung sebagai satu volume konversi yang beroperasi pada temperatur, tekanan, dan rasio katalis-terhadap-minyak yang ditentukan.

##### Topologi Aliran {#topologi-aliran-8}







| **Port** | **Arah** | **Deskripsi** |
|:---|:---|:---|
| Feed In | Masukan (material) | Umpan VGO / gas-oil |
| Dry Gas | Keluaran (material) | Gas hasil cracking C$_2^-$ |
| LPG | Keluaran (material) | Potongan kaya olefin C$_3$–C$_4$ |
| Gasoline | Keluaran (material) | Bensin FCC (rentang nafta) |
| LCO | Keluaran (material) | Light cycle oil |
| Slurry | Keluaran (material) | Heavy cycle oil / slurry |
| Flue Gas | Keluaran (material) | Efluen regenerator (CO$_2$, O$_2$, N$_2$) |



##### Kinetika Tiga-Lump Weekman

Formulasi tiga-lump klasik Weekman & Nace melacak gas-oil ($A$), bensin ($B$), dan kokas+gas ($C$):


<a id="eq:fcc_lumps"></a>

\[
\begin{align}
    A \xrightarrow{k_1} B, \qquad
    A \xrightarrow{k_3} C, \qquad
    B \xrightarrow{k_2} C
    \tag{8}
\end{align}
\]


Dengan mengasumsikan cracking gas-oil orde kedua dan overcracking bensin orde pertama, neraca lump sepanjang riser adalah


<a id="eq:fcc_odes"></a>

\[
\begin{align}
    \frac{\mathrm d A}{\mathrm d\tau} &= -(k_1 + k_3)\, A^2 \\
    \frac{\mathrm d B}{\mathrm d\tau} &= k_1\, A^2 - k_2\, B
    \tag{9}
\end{align}
\]


dengan $\tau$ adalah waktu tinggal riser. Semua konstanta laju dimodulasi oleh fungsi deaktivasi katalis $\phi(t_c)$ yang bergantung pada waktu katalis berada di aliran $t_c$ . Konversi $X = 1 - A/A_0$ diperoleh melalui integrasi eksplisit.

##### Metode Yield-Slate

Jika metode *Slate* dipilih, yield produk $Y_i^0$ pada CCR acuan ditabulasikan dan dikoreksi untuk CCR umpan menurut


<a id="eq:fcc_cokeccr"></a>

\[
Y_{\mathrm{coke}} = Y_{\mathrm{coke}}^0 + \beta_{\mathrm{CCR}}
                        \left(\mathrm{CCR}_{\mathrm{feed}}
                            - \mathrm{CCR}_{\mathrm{ref}}\right)\tag{10}
\]


dengan semua yield lain disetimbangkan ulang untuk menutup neraca massa.

##### Pelepasan Panas Regenerator

Beban pembakaran kokas di regenerator adalah


<a id="eq:fcc_regenduty"></a>

\[
\dot Q_{\mathrm{regen}} = \dot m_{\mathrm{coke}}\,
                              \Delta H_{\mathrm{coke}}^{\mathrm{comb}}\tag{11}
\]


dengan $\Delta H_{\mathrm{coke}}^{\mathrm{comb}}$ adalah kalor pembakaran kokas yang dapat diedit pengguna (bawaan 32 500 kJ kg$^{-1}$).

#### Hydrocracker (HCR)

##### Ikhtisar {#ikhtisar-39}

**Shortcut HCR** mengonversi VGO / residu atmosferik menjadi fraksi ringan, nafta, kerosin, diesel, dan minyak tak terkonversi (UCO) menurut konversi target dan yield slate yang disesuaikan seiring konversi menjauhi titik acuan. Konsumsi hidrogen diturunkan dari konversi dan kalor reaksi.

##### Topologi Aliran {#topologi-aliran-9}







| **Port** | **Arah** | **Deskripsi** |
|:---|:---|:---|
| Feed In | Masukan (material) | Umpan VGO / DAO |
| H$_2$ Make-up | Masukan (material) | Hidrogen |
| Light Ends | Keluaran (material) | C$_1$–C$_4$ |
| Naphtha | Keluaran (material) | C$_5$–C$_{11}$ |
| Kerosene | Keluaran (material) | C$_{11}$–C$_{14}$ |
| Diesel | Keluaran (material) | C$_{14}$–C$_{20}$ |
| UCO | Keluaran (material) | Minyak tak terkonversi |
| Sour Gas | Keluaran (material) | H$_2$S + NH$_3$ + H$_2$ yang tidak bereaksi |



##### Model Yield

Pada konversi target $X$, yield setiap potongan ringan adalah


<a id="eq:hcr_yield"></a>

\[
Y_i = Y_i^{\mathrm{base}}
         \left( 1 + \gamma_i \left( X - X_{\mathrm{base}} \right) \right)\tag{12}
\]


dengan $Y_i^{\mathrm{base}}$ adalah yield tabulasi pada konversi acuan $X_{\mathrm{base}}$ dan $\gamma_i$ adalah sensitivitas konversi. Yield UCO diperoleh melalui penutupan neraca massa. Sulfur dan nitrogen dihilangkan pada fraksi yang ditentukan pengguna $X_{\mathrm{S}}$ dan $X_{\mathrm{N}}$ dengan massa yang dihilangkan dilaporkan sebagai H$_2$S dan NH$_3$.

##### Kalor Reaksi

Eksoterm reaktor bersih adalah


<a id="eq:hcr_duty"></a>

\[
\dot Q_{\mathrm{rxn}} = - \dot m_{\mathrm{feed}}\, X\,
                              \Delta H_{\mathrm{conv}}\tag{13}
\]


dengan $\Delta H_{\mathrm{conv}}$ adalah entalpi yang dilepaskan per kg gas-oil yang dikonversi.

#### Delayed Coker

##### Ikhtisar {#ikhtisar-40}

**Shortcut Coker** memodelkan drum delayed-coking pada temperatur keluaran heater dan tekanan drum yang ditentukan. Yield produk dihitung dari korelasi empiris berbasis CCR dalam gaya Gary, Handwerk & Kaiser, dengan pemartisian eksplisit gas kering dari gas total dan LGO dari gas-oil total.

##### Topologi Aliran {#topologi-aliran-10}







| **Port** | **Arah**            | **Deskripsi**             |
|:---------|:--------------------|:--------------------------|
| Feed In  | Masukan (material)  | Residu vakum              |
| Dry Gas  | Keluaran (material) | C$_2^-$                 |
| LPG      | Keluaran (material) | C$_3$–C$_4$           |
| Naphtha  | Keluaran (material) | Nafta coker               |
| LGO      | Keluaran (material) | Gas-oil ringan            |
| HGO      | Keluaran (material) | Gas-oil berat             |
| Coke Out | Keluaran (material) | Kokas minyak bumi (padat) |



##### Korelasi Yield

Yield kokas adalah fungsi linear dari Conradson carbon residue (CCR) umpan:


<a id="eq:coker_cokeyield"></a>

\[
Y_{\mathrm{coke}} = f_{\mathrm{coke}}\,\mathrm{CCR}_{\mathrm{feed}}\tag{14}
\]


Gas total dan nafta total dinyatakan sebagai


<a id="eq:coker_gasnph"></a>

\[
\begin{align}
    Y_{\mathrm{gas}} &= a_{\mathrm{gas}}
                     + b_{\mathrm{gas}}\,\mathrm{CCR}_{\mathrm{feed}} \\
    Y_{\mathrm{nph}} &= a_{\mathrm{nph}}
                     + b_{\mathrm{nph}}\,\mathrm{CCR}_{\mathrm{feed}}
    \tag{15}
\end{align}
\]


Gas total dibagi menjadi gas kering dan LPG melalui fraksi $\phi_{\mathrm{dg}}$; gas-oil total (diperoleh melalui penutupan neraca massa) dibagi menjadi LGO dan HGO melalui $\phi_{\mathrm{LGO}}$. Logam (Ni, V, Fe) terkonsentrasi secara kuantitatif di kokas. Beban fired heater adalah $\dot Q = h_{\mathrm{heater}}\, \dot m_{\mathrm{feed}}$.

#### Catalytic Reformer

##### Ikhtisar {#ikhtisar-41}

**Shortcut Reformer** memodelkan catalytic reformer unggun tetap yang beroperasi pada umpan nafta berat. Yield produk (H$_2$, fraksi ringan, reformat) bergantung pada severity RON target; koefisien sensitivitas RON memungkinkan pengguna mengkalibrasi model untuk generasi katalis tertentu (semi-regeneratif, siklik, atau CCR).

##### Topologi Aliran {#topologi-aliran-11}







| **Port**     | **Arah**            | **Deskripsi**                          |
|:-------------|:--------------------|:---------------------------------------|
| Feed In      | Masukan (material)  | Nafta berat yang telah dihidrotreating |
| H$_2$ Rich | Keluaran (material) | Gas hidrogen bersih                    |
| Light Ends   | Keluaran (material) | C$_1$–C$_4$                        |
| Reformate    | Keluaran (material) | Produk aromatik beroktan tinggi        |



##### Korelasi Yield-Severity

Misalkan $R$ adalah RON reformat target dan $R_{\mathrm{base}}$ adalah severity acuan. Yield produk adalah


<a id="eq:reformer_yield"></a>

\[
Y_i = Y_i^{\mathrm{base}}
        + s_i\,(R - R_{\mathrm{base}}),\qquad i \in \{\mathrm{H_2, LE, Reformate}\}\tag{16}
\]


dengan $s_i$ adalah sensitivitas RON (biasanya $s_{\mathrm{H_2}}>0$, $s_{\mathrm{LE}}>0$, $s_{\mathrm{Reformate}}<0$). Beban heater adalah $\dot Q = h_{\mathrm{heater}}\, \dot m_{\mathrm{feed}}$.

#### Amine Treater

##### Ikhtisar {#ikhtisar-42}

**Shortcut Amine Treater** (*Pengolah Amina Shortcut*) memisahkan H$_2$S dan CO$_2$ dari sour gas menggunakan pelarut alkanolamina berair. Alih-alih menyelesaikan kesetimbangan uap–cair dari sistem reaktif H$_2$S/CO$_2$/amina, unit ini menggunakan fraksi penghilangan yang ditentukan pengguna yang dikalibrasi terhadap simulasi kolom rigorus atau data operasi.

##### Topologi Aliran {#topologi-aliran-12}







| **Port**    | **Arah**            | **Deskripsi**                         |
|:------------|:--------------------|:--------------------------------------|
| Sour Gas In | Masukan (material)  | Gas yang mengandung H$_2$S/CO$_2$ |
| Sweet Gas   | Keluaran (material) | Gas yang telah diolah                 |
| Acid Gas    | Keluaran (material) | Puncak stripper (H$_2$S + CO$_2$) |



##### Penghilangan Komponen

Untuk setiap komponen gas asam $i \in \{\mathrm{H_2S, CO_2}\}$,


<a id="eq:amine_removal"></a>

\[
\begin{align}
    \dot n_{i}^{\mathrm{acid}} &= X_i^{\mathrm{rem}}\,
                                  \dot n_{i}^{\mathrm{feed}}\\
    \dot n_{i}^{\mathrm{sweet}} &= (1 - X_i^{\mathrm{rem}})\,
                                   \dot n_{i}^{\mathrm{feed}}
    \tag{17}
\end{align}
\]


Selip hidrokarbon kecil $\phi_{\mathrm{HC}}$ (fraksi mol hidrokarbon sweet gas) ikut terserap dan masuk ke aliran gas asam. Laju sirkulasi amina dihitung dari


<a id="eq:amine_circ"></a>

\[
\dot V_{\mathrm{amine}} = \lambda\, \dot n_{\mathrm{H_2S}}^{\mathrm{acid}}\tag{18}
\]


dengan $\lambda$ adalah sirkulasi amina yang ditentukan pengguna (L larutan amina per mol H$_2$S yang terserap, tipikal 25–50 untuk MDEA).

#### Unit Pemulihan Sulfur Claus

##### Ikhtisar {#ikhtisar-43}

**Shortcut Claus** memodelkan SRU Claus termodifikasi dua atau tiga tahap sebagai reaktor konversi gabungan. Unit mengambil gas asam (H$_2$S + CO$_2$, biasanya dari regenerator Amine) dan mengonversi H$_2$S menjadi sulfur unsur pada fraksi pemulihan yang ditentukan, yang mencerminkan batas kesetimbangan global + kinetika dari reaktor dan kondensor Claus.

##### Topologi Aliran {#topologi-aliran-13}







| **Port** | **Arah** | **Deskripsi** |
|:---|:---|:---|
| Acid Gas In | Masukan (material) | Umpan kaya H$_2$S |
| Sulfur Out | Keluaran (material) | Sulfur unsur (pengganti S$_n$) |
| Tail Gas Out | Keluaran (material) | H$_2$S + SO$_2$ yang tidak terkonversi + inert |
| Waste Heat | Keluaran (energi) | Beban steam generator |



##### Stoikiometri Reaksi

Reaksi Claus keseluruhan adalah


<a id="eq:claus_overall"></a>

\[
3\,\mathrm{H_2S} + \tfrac{3}{2}\,\mathrm{O_2}
        \rightarrow \tfrac{3}{n}\,\mathrm{S}_n + 3\,\mathrm{H_2O}\tag{19}
\]


Mol H$_2$S yang bereaksi adalah


<a id="eq:claus_hsrxn"></a>

\[
\dot n_{\mathrm{H_2S}}^{\mathrm{rxn}} = X_{\mathrm{rec}}\,
                                            \dot n_{\mathrm{H_2S}}^{\mathrm{feed}}\tag{20}
\]


dengan $X_{\mathrm{rec}}$ adalah fraksi pemulihan sulfur (biasanya 0.95–0.99). Sulfur yang dihasilkan dilaporkan menggunakan pengganti sulfur unsur yang dipilih pengguna (bawaan S$_1$).

##### Kalor Buangan (*Waste Heat*)

Reaksi melepaskan panas yang dapat disetel pengguna per mol H$_2$S yang bereaksi $\Delta H_{\mathrm{rxn}}$ (bawaan 220 kJ/mol):


<a id="eq:claus_whb"></a>

\[
\dot Q_{\mathrm{WHB}} = \dot n_{\mathrm{H_2S}}^{\mathrm{rxn}}\,
                             \Delta H_{\mathrm{rxn}}\tag{21}
\]


#### Product Blender

##### Ikhtisar {#ikhtisar-44}

**Product Blender** mengumpulkan beberapa masukan aliran material menjadi satu keluaran, mengagregasi massa, energi, komposisi, dan beban kontaminan. Blok ini paling umum digunakan di hulu tangki penyimpanan atau untuk membentuk umpan off-site gabungan pada penutupan flowsheet TEA/LCA.

##### Topologi Aliran {#topologi-aliran-14}

Blender memiliki jumlah port masukan yang variabel ($n_{\mathrm{inlets}} \ge 2$) dan satu keluaran.

##### Persamaan Pencampuran

Massa dan entalpi keluaran mengikuti kekekalan sederhana:


<a id="eq:blender_mass"></a>

\[
\begin{align}
    \dot m_{\mathrm{out}} &= \sum_{j=1}^{n_{\mathrm{inlets}}} \dot m_j \\
    \dot H_{\mathrm{out}} &= \sum_{j=1}^{n_{\mathrm{inlets}}} \dot H_j
    \tag{22}
\end{align}
\]


Tekanan keluaran adalah salah satu dari


<a id="eq:blender_pressure"></a>

\[
\begin{align}
    P_{\mathrm{out}} &= \min_{j}\, P_j
        \qquad\text{(mode \textit{Min}, conservative)} \\
    P_{\mathrm{out}} &= \frac{\sum_j \dot m_j\, P_j}{\sum_j \dot m_j}
        \qquad\text{(mode \textit{Average}, mass-weighted)}
    \tag{23}
\end{align}
\]


Temperatur keluaran adalah rata-rata temperatur masukan berbobot laju alir massa. Konsentrasi kontaminan pada pool berbobot massa:


<a id="eq:blender_contam"></a>

\[
x_{\mathrm{out}}^{\mathrm{cont}}
        = \frac{\displaystyle\sum_{j} \dot m_j\, x_j^{\mathrm{cont}}}
               {\displaystyle\sum_{j} \dot m_j}\tag{24}
\]


##### Pencampuran Oktan dan RVP

Jika pool bensin dicampur, blender juga dapat memperkirakan angka oktan dan tekanan uap Reid (RVP) produk dari nilai per masukan, mengikuti korelasi dalam Gary dan Handwerk (bab 12). Setiap masukan $j$ membawa research octane number $r_j$, motor octane number $m_j$, RVP, serta kandungan olefin dan aromatik $O_j$, $A_j$ (%vol). Nilainya dibaca dari properti tambahan aliran masukan (`RON`, `MON`, `RVP` dalam Pa, `OlefinsVolPct`, `AromaticsVolPct`) jika ada, dan dari konfigurasi per port jika tidak. Masukan tanpa nilai tidak disertakan dalam campuran itu, dan porsi pool yang diwakilinya dilaporkan sebagai tidak tercakup. Jika MON tidak diberikan, diasumsikan $m_j = r_j$. Jika kandungan aromatik tidak diberikan dan masukan membawa data PNA, fraksi massa aromatik umpan digunakan.

Fraksi campuran $f_j$ adalah laju alir volumetrik masukan pada kondisi aliran (basis *Volume*, bawaan) atau laju alir massa masukan (basis *Massa*); basis volume beralih ke massa jika laju alir volumetrik tidak tersedia. Dengan garis atas menyatakan rata-rata berbobot fraksi, $\bar r = \sum_j f_j r_j$, $\bar m = \sum_j f_j m_j$, $\overline{rs} = \sum_j f_j r_j s_j$ dan seterusnya, dengan $s_j = r_j - m_j$ adalah sensitivitas, metode oktan adalah:

- *Linear*: $R = \bar r$, $M = \bar m$.

- *Ethyl* (metode interaksi Ethyl RT-70):


<a id="eq:blender_ethyl"></a>

\[
\begin{align}
          R &= \bar r + a_1 \left(\bar r\,\bar s - \overline{rs}\right)
                      + a_2 \left(\bar O^2 - \overline{O^2}\right)
                      + a_3 \left(\bar A^2 - \overline{A^2}\right) \
          M &= \bar m + b_1 \left(\bar m\,\bar s - \overline{ms}\right)
                      + b_2 \left(\bar O^2 - \overline{O^2}\right)
                      + b_3 \left[\frac{\bar A^2 - \overline{A^2}}{100}\right]^2
          \tag{25}
  \end{align}
\]


  dengan $a_1 = 0.03324$, $a_2 = 0.00085$, $a_3 = 0$, $b_1 = 0.04285$, $b_2 = 0.00066$ dan $b_3 = -0.00632$.

- *Koefisien Pengguna*: persamaan [25](#eq:blender_ethyl) dengan enam koefisien yang dimasukkan pengguna (secara bawaan adalah set yang dipublikasikan).

Indeks anti-knock $(R + M)/2$, sensitivitas $R - M$, dan rata-rata linear dilaporkan bersama nilai campuran.

Metode RVP adalah *Linear*, $\mathrm{RVP} = \sum_j f_j\,
\mathrm{RVP}_j$, dan *Chevron Index*, yang mencampur indeks pencampuran Chevron $\mathrm{RVPBI} = \mathrm{RVP}^{1.25}$ secara linear:


<a id="eq:blender_rvp"></a>

\[
\mathrm{RVP}_{\mathrm{blend}}
        = \left(\sum_j f_j\, \mathrm{RVP}_j^{1.25}\right)^{1/1.25}\tag{26}
\]


Hukum pangkat tidak bergantung pada skala, sehingga satuan tekanan tidak berpengaruh.

RON, MON, olefin, aromatik, dan RVP campuran dituliskan ke properti tambahan aliran keluaran dengan kunci yang sama, sehingga blender di hilir mengambilnya secara otomatis.

#### Unit Isomerisasi

##### Ikhtisar {#ikhtisar-45}

Unit **Shortcut Isomerization** mengonversi nafta straight-run ringan (C$_5$–C$_6$) menjadi isomerat beroktan tinggi melalui penataan ulang $n$-parafin menjadi iso-parafin pada katalis Pt/Al$_2$O$_3$-Cl atau zeolit. Yield diparameterisasi sebagai fungsi kenaikan oktan dari RON umpan ke RON isomerat.

##### Topologi Aliran {#topologi-aliran-15}







| **Port**   | **Arah**            | **Deskripsi**                            |
|:-----------|:--------------------|:-----------------------------------------|
| Feed In    | Masukan (material)  | Nafta straight-run ringan                |
| Isomerate  | Keluaran (material) | Produk iC$_5$/iC$_6$ beroktan tinggi |
| Light Ends | Keluaran (material) | Produk samping C$_1$–C$_4$           |



##### Model Yield

Misalkan $R_{\mathrm{iso}}$ dan $R_{\mathrm{feed}}$ adalah RON isomerat dan umpan. Yield adalah


<a id="eq:isom_yield"></a>

\[
Y_i = Y_i^{\mathrm{base}}
        + s_i\,(R_{\mathrm{iso}} - R_{\mathrm{feed}}),\qquad i \in
        \{\mathrm{Isomerate, LightEnds}\}\tag{27}
\]


Beban heater adalah $\dot Q = h_{\mathrm{heater}}\, \dot m_{\mathrm{feed}}$. Sulfur dan nitrogen pada umpan dipartisi ke produk menurut fraksi yang ditentukan pengguna ($\mathrm{SFrac}_{\mathrm{iso}}$, $\mathrm{SFrac}_{\mathrm{LE}}$, $\mathrm{NFrac}_{\mathrm{iso}}$, $\mathrm{NFrac}_{\mathrm{LE}}$).

#### Unit Alkilasi

##### Ikhtisar {#ikhtisar-46}

Unit **Shortcut Alkylation** memodelkan alkilasi isobutana yang dikatalisis asam dengan olefin ringan (propilena dan butena) untuk menghasilkan alkilat beroktan tinggi dan rendah sulfur. Modelnya adalah perhitungan yield konversi olefin gabungan pada temperatur reaktor, tekanan, rasio mol iC$_4$/olefin, dan konversi olefin yang ditentukan.

##### Topologi Aliran {#topologi-aliran-16}







| **Port**      | **Arah**            | **Deskripsi**                  |
|:--------------|:--------------------|:-------------------------------|
| Olefin Feed   | Masukan (material)  | Potongan propilena / butilena  |
| iC$_4$ Feed | Masukan (material)  | Isobutana (segar + recycle)    |
| Alkylate      | Keluaran (material) | Alkilat beroktan tinggi        |
| Purge         | Keluaran (material) | Purge nC$_4$ + fraksi berat  |
| Cooler Duty   | Keluaran (energi)   | Beban pembuangan panas reaktor |



##### Yield dan Beban Panas

Misalkan $\dot m_{\mathrm{ol}}$ adalah laju alir massa olefin dan $X_{\mathrm{ol}}$ adalah konversi olefin. Massa alkilat adalah


<a id="eq:alk_mass"></a>

\[
\dot m_{\mathrm{alk}} = y_{\mathrm{alk}}\, X_{\mathrm{ol}}\,
                            \dot m_{\mathrm{ol}}\tag{28}
\]


dengan $y_{\mathrm{alk}}$ (tipikal 1.7–2.2) adalah yield alkilat per kg olefin yang bereaksi. Olefin yang tidak bereaksi ditambah nC$_4$ apa pun yang masuk ke purge membentuk aliran purge. Eksoterm reaktor adalah


<a id="eq:alk_duty"></a>

\[
\dot Q_{\mathrm{cool}} = -\, X_{\mathrm{ol}}\, \dot m_{\mathrm{ol}}\,
                              \Delta H_{\mathrm{alk}}\tag{29}
\]


dengan $\Delta H_{\mathrm{alk}}$ adalah pelepasan panas per kg olefin yang bereaksi (tipikal 1350–1500 kJ kg$^{-1}$).

#### Vektor Kontaminan Bersama

Semua blok pengilangan di atas membawa dan memperbarui **vektor kontaminan bersama** yang menyertai setiap aliran material:







| **Properti**                 | **Simbol**            | **Satuan** |
|:-----------------------------|:----------------------|:-----------|
| Sulfur total                 | $x_{\mathrm{S}}$    | %berat     |
| Nitrogen total               | $x_{\mathrm{N}}$    | %berat     |
| Sulfur merkaptan             | $x_{\mathrm{RSH}}$  | %berat     |
| Nikel                        | $x_{\mathrm{Ni}}$   | ppm massa  |
| Vanadium                     | $x_{\mathrm{V}}$    | ppm massa  |
| Besi                         | $x_{\mathrm{Fe}}$   | ppm massa  |
| Karbon Conradson             | $x_{\mathrm{CCR}}$  | %berat     |
| Aspalten (tak larut C$_7$) | $x_{\mathrm{asph}}$ | %berat     |
| Bilangan asam total          | $\mathrm{TAN}$      | mg KOH/g   |



Pada operasi unit mana pun, vektor kontaminan aliran keluaran dihitung dengan pemartisian berbobot massa menggunakan fraksi pembagi yang dapat diedit pengguna atau bawaan; kontaminan yang dihilangkan (mis. sulfur yang masuk sebagai H$_2$S) dikonversi menjadi pengganti molekul yang sesuai dan dilaporkan pada aliran produk samping.

#### Modulasi Yield Sadar-PNA {#sec:refining_pna}

Selain vektor kontaminan, setiap pseudokomponen dapat membawa triplet komposisi parafin / nafta / aromatik (PNA) $(x_{\mathrm{P}}, x_{\mathrm{N}}, x_{\mathrm{A}})$ yang diperkirakan pada saat karakterisasi dari kurva TBP dan SG curah (lihat bagian Karakterisasi Minyak Bumi) atau ditimpa oleh pengguna. Komposisi PNA rata-rata umpan diagregasi sebagai rata-rata berbobot massa atas pseudokomponen umpan yang memiliki triplet PNA yang ditetapkan:


<a id="eq:pna_agg"></a>

\[
\bar{x}_{i} \;=\;
        \frac{\displaystyle\sum_{c \in \mathcal{C}_{\mathrm{PF}}}
              \dot m_{c}\, x_{i,c}}
             {\displaystyle\sum_{c \in \mathcal{C}_{\mathrm{PF}}} \dot m_{c}},
        \qquad i \in \{\mathrm{P}, \mathrm{N}, \mathrm{A}\}\tag{30}
\]


dengan $\mathcal{C}_{\mathrm{PF}}$ adalah himpunan pseudokomponen fraksi minyak bumi yang setidaknya salah satu dari $x_{\mathrm{P}},\,x_{\mathrm{N}},\,
x_{\mathrm{A}}$ didefinisikan. Jika $\mathcal{C}_{\mathrm{PF}} = \varnothing$, mesin PNA tidak aktif dan yield bawaan (tidak bergantung PNA) digunakan. Triplet dinormalkan ulang agar berjumlah satu sebelum digunakan. Triplet PNA umpan dilaporkan oleh setiap operasi unit sadar-PNA (properti keluaran `Feed xP`, `Feed xN`, `Feed xA`).

Setiap unit sadar-PNA menerapkan modulasi perkalian dalam bentuk


<a id="eq:pna_mod"></a>

\[
y'_{j} \;=\; y_{j}\,\bigl(1 + \alpha_{j}\,(\bar{x}_{i} - \bar{x}^{\mathrm{ref}}_{i})\bigr),
    \qquad
    \bar{x}^{\mathrm{ref}}_{i} \;\text{user-configurable}\tag{31}
\]


pada yield atau konsumsi dasar $y_{j}$ (dengan kumpulan yield yang dimodulasi dinormalkan ulang jika $j$ mengindeks slate produk yang lengkap). Koefisien sensitivitas $\alpha_{j}$ dan fraksi PNA acuan $\bar{x}^{\mathrm{ref}}_{i}$ merupakan parameter konfigurasi yang spesifik untuk setiap unit. Perilaku setiap blok yang bergantung pada PNA diringkas di bawah:







| **Satuan** | **Efek PNA umpan** |
|:---|:---|
| Reformer | Yield H$_2$ dan fraksi ringan diskalakan dengan $(\bar{x}_{\mathrm{P}} - \bar{x}^{\mathrm{ref}}_{\mathrm{P}})$, sehingga nafta kaya parafin mengalami dehidrosiklisasi menjadi aromatik, dengan melepaskan H$_2$ dan gas. |
| Isomerization | Aromatik bersifat inert pada isomerisasi C$_5$/C$_6$; fraksi aromatik di atas $\bar{x}^{\mathrm{ref}}_{\mathrm{A}}$ secara linear menurunkan yield isomerat dan menambah selip fraksi ringan. |
| FCC | Konversi riser target diskalakan oleh $(1 + \alpha_{X}(\bar{x}_{\mathrm{P}} - \bar{x}^{\mathrm{ref}}_{\mathrm{P}}))$ (gas-oil kaya parafin lebih mudah mengalami cracking); yield kokas dinaikkan oleh $(1 + \alpha_{\mathrm{coke}}(\bar{x}_{\mathrm{A}} - \bar{x}^{\mathrm{ref}}_{\mathrm{A}}))$ di atas dasar yang digerakkan CCR. |
| HCR | Konversi per lintasan dipercepat parafin melalui $(\bar{x}_{\mathrm{P}} - \bar{x}^{\mathrm{ref}}_{\mathrm{P}})$; konsumsi H$_2$ kimiawi per kg umpan dipercepat aromatik melalui $(\bar{x}_{\mathrm{A}} - \bar{x}^{\mathrm{ref}}_{\mathrm{A}})$ untuk memperhitungkan penjenuhan cincin. |
| HDS | Suku penjenuhan aromatik menambahkan $\dot m_{\mathrm{feed}}\,\bar{x}_{\mathrm{A}}\,f_{\mathrm{sat}}\,(\mathrm{H}_2/\mathrm{kg~Ar})$ pada kebutuhan hidrogen yang dihitung dari kinetika HDS/HDN sulfur/nitrogen. |
| Coker | Yield kokas ditingkatkan oleh $(1 + \alpha_{\mathrm{coke}}(\bar{x}_{\mathrm{A}} - \bar{x}^{\mathrm{ref}}_{\mathrm{A}}))$ melampaui jangkar CCR; yield gas dan nafta ditingkatkan oleh $(1 + \alpha_{\mathrm{gas}}(\bar{x}_{\mathrm{P}} - \bar{x}^{\mathrm{ref}}_{\mathrm{P}}))$. Yield dinormalkan ulang sehingga $\sum_j y_j + y_{\mathrm{coke}} = 1$. |



Kesadaran PNA dapat dinonaktifkan per unit melalui flag `UseFeedPNA`; kesadaran ini juga tidak aktif setiap kali umpan tidak memiliki data PNA yang terlampir, sehingga korelasi bersifat sepenuhnya aditif terhadap yield slate dasar.

#### Asumsi dan Keterbatasan Umum

1.  **Keadaan tunak.** Semua blok diselesaikan sebagai model kekekalan keadaan tunak; tidak ada inventori dinamis atau efek start-up yang ditangkap.

2.  **Volume konversi gabungan.** Reaktor diperlakukan sebagai satu lump; profil temperatur, tekanan, atau komposisi di dalam reaktor tidak diselesaikan. LHSV dan waktu tinggal masuk hanya melalui pengaruh terintegrasinya terhadap konversi global.

3.  **Basis pseudokomponen.** Aliran umpan dikarakterisasi melalui mesin pseudokomponen DWSIM yang standar; akurasi model karena itu bergantung pada kualitas assay umpan (kurva TBP, sulfur curah, nitrogen, CCR, logam).

4.  **Tanpa VLE rinci untuk sistem reaktif.** Sistem reaktif (Amine, Claus) dimodelkan melalui fraksi penghilangan / pemulihan yang dikalibrasi pengguna dan bukan VLE reaktif yang rigorus. Hal ini memadai untuk desain konseptual tetapi harus diverifikasi terhadap simulasi kolom/reaktor rigorus sebelum rekayasa detail.

5.  **Fraksi pembagi kontaminan adalah data pengguna.** Koefisien pemartisian bawaan hanya bersifat indikatif dan harus dikalibrasi terhadap data operasi untuk kilang tertentu.

6.  **Penutupan neraca energi.** Eksoterm / endoterm reaktor dikembalikan sebagai aliran samping (port energi atau hasil beban panas). Pengguna bertanggung jawab menempatkan aliran utilitas yang bersesuaian (fired heater, cooler, steam generator) pada flowsheet untuk menutup neraca panas keseluruhan.

#### Prosedur Solusi Numerik

Semua operasi unit pengilangan mengikuti pola perhitungan eksplisit yang sama:

1.  Selesaikan aliran material dan energi masukan yang terhubung; baca temperatur, tekanan, komposisi, dan vektor kontaminan.

2.  Inisialisasi daftar pseudokomponen dari koleksi `SelectedCompounds` pada umpan.

3.  Evaluasi persamaan konversi / yield unit sebagai fungsi kondisi operasi yang dikonfigurasi ([6](#eq:hds_conversion), [8](#eq:fcc_lumps), [12](#eq:hcr_yield), [16](#eq:reformer_yield), [20](#eq:claus_hsrxn), dll.).

4.  Partisi massa umpan di antara aliran keluaran; tutup neraca massa dengan menyesuaikan aliran residu / UCO / purge.

5.  Perbarui vektor kontaminan setiap keluaran dengan menerapkan fraksi pembagi yang ditentukan pengguna dan memperhitungkan kontaminan yang terkonversi di dalam reaktor (S $\rightarrow$ H$_2$S, N $\rightarrow$ NH$_3$, S $\rightarrow$ S$_n$).

6.  Tetapkan temperatur dan tekanan aliran keluaran; jika tidak ditentukan secara independen, temperatur keluaran dihitung dari flash $(P, H)$ yang mencerminkan eksoterm reaktor.

7.  Tuliskan beban panas neraca energi ke keluaran aliran energi yang terhubung (heater, cooler, waste-heat boiler).

8.  Kumpulkan indikator kinerja utama per unit (konversi, severity, pemulihan, CCR, RON) ke dalam objek hasil untuk ditampilkan di editor dan untuk dikonsumsi TEA / LCA di hilir.

Tidak ada iterasi yang diperlukan untuk model shortcut pengilangan mana pun; semua persamaan memungkinkan evaluasi bentuk tertutup eksplisit atau satu lintasan berdasarkan kondisi aliran masukan dan parameter konfigurasi.

#### Alur Kerja Penggunaan Tipikal

1.  Bangun assay minyak mentah dengan menambahkan pseudokomponen dari kurva TBP (lihat *Characterise Crude Assay* pada menu Alat utama) dan tetapkan properti kontaminan curah dari aliran material umpan.

2.  Letakkan *CDU Shortcut* (*Shortcut CDU*) pada flowsheet dan hubungkan umpan minyak mentah; pastikan bahwa potongan produk menutup neraca massa umpan dan distribusi kontaminan.

3.  Bangun kilang hilir dengan merangkai operasi unit pengilangan yang tersisa (HDS, FCC, HCR, Coker, Reformer, Isomerization, Alkylation) ke potongan CDU sesuai kebutuhan.

4.  Hubungkan *Amine Treater* ke aliran sour gas mana pun yang memerlukan penghilangan H$_2$S, dan arahkan gas asam ke *Claus SRU*.

5.  Gunakan *Product Blender* untuk mengumpulkan aliran menjadi pool bensin, diesel, dan fuel-oil sebelum penyimpanan.

6.  Tinjau tab **Hasil** (*Results*) setiap unit untuk ringkasan konversi, yield, severity, dan vektor kontaminan, lalu berikan kualitas pool yang dihasilkan ke ekstensi TEA / LCA DWSIM untuk penilaian ekonomi dan lingkungan.

