# Analisis Tekno-Ekonomi (TEA)

#### Ikhtisar

Ekstensi **Analisis Tekno-Ekonomi** (*Techno-Economic Analysis*, TEA) menyediakan evaluasi ekonomi seluruh pabrik langsung di dalam lingkungan simulasi DWSIM. Ekstensi ini memperkirakan biaya modal (CAPEX) dan biaya operasi (OPEX) untuk semua operasi unit dalam diagram alir, kemudian melakukan analisis arus kas terdiskonto (DCF) untuk menghitung metrik profitabilitas utama: nilai sekarang bersih (NPV), laju pengembalian internal (IRR), periode pengembalian modal, dan pengembalian investasi (ROI).

Mesin penghitung biaya peralatan menerapkan metodologi berbasis korelasi dari Towler & Sinnott  dengan penskalaan Chemical Engineering Plant Cost Index (CEPCI) . Basis data korelasi memuat lebih dari 150 entri yang mencakup kompresor, penukar panas, pompa, bejana, kolom, reaktor, dan filter.

#### Korelasi Biaya Peralatan {#sec:tea_correlations}

Setiap operasi unit dicocokkan dengan korelasi biaya yang dipublikasikan dalam bentuk :


<a id="eq:tea_cost"></a>

\[
C_{\mathrm{p}}^{0} = a + b\,S^{n}\tag{1}
\]


dengan $C_{\mathrm{p}}^{0}$ adalah biaya peralatan yang dibeli (pada tahun acuan), $S$ adalah parameter kapasitas atau ukuran, dan $a$, $b$, $n$ adalah konstanta khusus korelasi.

##### Ekstraksi Parameter Kapasitas

Parameter kapasitas $S$ diekstraksi secara otomatis dari properti operasi unit DWSIM yang telah konvergen:









Untuk pemanas dan pendingin yang luasnya tidak tersedia secara langsung, luas perpindahan panas diperkirakan dari beban:


\[
A = \frac{|\Delta Q|}{U \, \Delta T}
\]


dengan koefisien perpindahan panas menyeluruh bawaan $U = 0.3$ kW/(m$^2$ K).

##### Koreksi Indeks Biaya

Biaya peralatan dieskalasi dari tahun dasar korelasi ke tahun berjalan menggunakan CEPCI :


<a id="eq:cepci"></a>

\[
C_{\mathrm{p}} = C_{\mathrm{p}}^{0} \times
    \frac{\mathrm{CEPCI}_{\mathrm{current}}}{\mathrm{CEPCI}_{\mathrm{base}}}\tag{2}
\]


Indeks dasar bawaan adalah $\mathrm{CEPCI}_{2010} = 550.8$. Faktor lokasi dan faktor koreksi bahan konstruksi dapat diterapkan secara perkalian .

##### Penimpaan Biaya Peralatan

Setiap item peralatan mendukung *Override Price* opsional. Jika diatur, penimpaan ini melewati sepenuhnya biaya berbasis korelasi:


<a id="eq:effective_price"></a>

\[
C_{\mathrm{effective}} =
  \begin{cases}
    C_{\mathrm{override}} & \text{if override is set,}\\
    C_{\mathrm{base}} \times f_{\mathrm{correction}} & \text{otherwise.}
  \end{cases}\tag{3}
\]


Hal ini berguna ketika penawaran vendor atau harga katalog tersedia untuk peralatan tertentu. Semua perhitungan hilir (CAPEX, arus kas, NPV) menggunakan harga efektif.

##### Peralatan Multi-Item {#sec:tea_multiitem}

Beberapa operasi unit memuat beberapa bagian peralatan yang relevan terhadap biaya. Alih-alih menggabungkannya menjadi satu entri biaya, ekstensi menguraikannya menjadi baris terpisah pada kisi Equipment Mapping, masing-masing dengan parameter ukuran dan korelasinya sendiri.

###### Kolom distilasi dan absorpsi

Semua tipe kolom (distilasi, absorpsi, absorber berrefluks, absorber berreboiler, kolom shortcut) dipecah menjadi hingga tiga item peralatan:







| **Item**         | **Parameter $S$** | **Satuan** | **Korelasi**  |
|:-----------------|:--------------------|:-----------|:--------------|
| Cangkang (Shell) | Massa cangkang      | kg         | Separator     |
| Kondensor        | Estimasi luas       | m$^2$    | Penukar Panas |
| Reboiler         | Estimasi luas       | m$^2$    | Penukar Panas |



Luas kondensor dan reboiler diperkirakan dari beban yang telah konvergen dengan menggunakan koefisien perpindahan panas menyeluruh yang umum ($U \cdot \Delta T \approx 15$ kW/m$^2$ untuk kondensor, $\approx 10$ kW/m$^2$ untuk reboiler). Pengguna sebaiknya menyempurnakan nilai-nilai ini pada kisi Equipment Mapping berdasarkan perhitungan desain terperinci. Item dengan beban nol atau dapat diabaikan dihilangkan secara otomatis.

###### Pendingin udara

Pendingin udara dipecah menjadi dua item:







| **Item**  | **Parameter $S$** | **Satuan** | **Korelasi**    |
|:----------|:--------------------|:-----------|:----------------|
| Pendingin | Beban panas         | kW         | Pendingin Udara |
| Kipas     | Daya listrik        | kW         | Kompresor       |



Pada kisi Equipment Mapping, baris peralatan multi-item diberi label dengan akhiran dalam tanda kurung, misalnya, “Kolom Distilasi – DC-001 (Shell)”, “Kolom Distilasi – DC-001 (Condenser)”.

##### Operasi Kilang {#sec:tea_refinery}

Sebelas operasi unit kilang shortcut dari paket *Refining Unit Operations* dihitung biayanya dengan korelasi dan parameter ukuran berikut:

###### Reaktor unggun tetap katalitik

Hidrodesulfurizer (HDS), Hidrokraker (HCR), Reformer Katalitik, Isomerisasi, dan Alkilasi dihitung biayanya dengan korelasi *Reaktor* dengan volume reaktor yang diperkirakan dari kecepatan ruang :


<a id="eq:reactor_volume"></a>

\[
V_{\mathrm{reactor}} = \frac{\dot V_{\mathrm{feed}}}{\mathrm{LHSV}}\tag{4}
\]


dengan $\dot V_{\mathrm{feed}}$ adalah laju alir volumetrik masuk (m$^3$/h) dan LHSV adalah kecepatan ruang cairan per jam (1/h) yang diambil dari konfigurasi unit. Nilai bawaan 1 m$^3$ digunakan jika $\dot V_{\mathrm{feed}}$ atau LHSV tidak tersedia.

###### Reaktor besar berskala laju umpan

FCC dan Delayed Coker dihitung biayanya dengan korelasi *Reaktor* menggunakan laju massa umpan (kg/h) sebagai parameter kapasitas, sesuai dengan penskalaan industri untuk ukuran riser dan drum.

###### Amine treater dan CDU shortcut

Unit bertipe kolom ini dihitung biayanya dengan korelasi *Separator* menggunakan perkiraan massa cangkang (kg). Untuk absorber amina, volume kolom diukur dari laju alir volumetrik masuk dengan mengasumsikan waktu tinggal 2 menit, lalu massa cangkang dihitung sebagai $\sim$<!-- -->2 % baja menurut volume ($\rho_{\mathrm{steel}} = 7850$ kg/m$^3$). Untuk CDU Shortcut, massa cangkang didekati dengan $W \approx 2 \times \dot m_{\mathrm{crude,kg/h}}$, yang mencerminkan data penskalaan CDU industri yang umum.

###### Unit pemulihan belerang Claus

Dihitung biayanya dengan korelasi *Reaktor* dengan laju produksi belerang (ton/hari) sebagai parameter kapasitas, sesuai dengan penawaran vendor SRU yang berkorelasi dengan laju belerang unsur.

###### Pencampur produk

Dihitung biayanya dengan korelasi *Tangki* (dengan cadangan *Separator*) menggunakan laju massa campuran total. Pencampur ini memiliki intensitas modal terendah di antara operasi kilang karena hanya berisi perpipaan, katup, dan tangki penyangga.

##### Operasi Bio {#sec:tea_bio}

Lima operasi unit bio/bioteknologi (BioReactor, Digester Anaerobik, Pra-perlakuan Biomassa, Lisis Sel, Pemurni Biogas) dikenali dari nama kelasnya dan dialihkan ke penangan biaya bio khusus. Cara ini melewati pernyataan switch `ObjectType` karena operasi bio mewarisi dari `Reactor` atau `UnitOpBaseClass` generik tanpa nilai enum `ObjectType` khusus.

###### BioReactor

Dihitung biayanya dengan korelasi *Reaktor* menggunakan *volume kerja* (m$^3$) sebagai parameter kapasitas untuk semua mode operasi (CSTR Kontinu, Batch, Fed-batch). Mode operasi dan model kinetika (Monod, Contois, Moser, Haldane, UserScript, EnzymaticHydrolysis) dicatat dalam komentar laporan biaya tetapi tidak mengubah korelasi dasar. Sesuaikan faktor bahan konstruksi untuk konstruksi 316L atau cGMP kelas farmasi.

###### Digester Anaerobik

Dihitung biayanya dengan korelasi *Reaktor* menggunakan volume bejana (m$^3$). Tipe model (BlackBox, ADM1Lite, ADM1Full) dicatat dalam komentar. Intensitas modalnya biasanya lebih rendah daripada bioreaktor aerob karena tidak diperlukan sparger impeler, pasokan oksigen, atau sistem sterilisasi. Pengguna dapat menerapkan faktor koreksi 0.6–0.8 untuk tangki digester pertanian/air limbah.

###### Pra-perlakuan Biomassa

Dihitung biayanya dengan korelasi *Reaktor* menggunakan volume reaktor (m$^3$). Teknologi pra-perlakuan (DiluteAcid, SteamExplosion, Alkaline, Organosolv) dicatat dalam komentar. Pengguna sebaiknya menyesuaikan faktor koreksi bahan untuk paduan tahan asam (Hastelloy, baja tahan karat dupleks) yang digunakan pada pra-perlakuan kimia yang agresif.

###### Lisis Sel

Mode mekanis (HighPressureHomogenizer, BeadMill) dihitung biayanya dengan korelasi *Kompresor* menggunakan laju massa umpan (kg/h). Mode lainnya (Chemical, Enzymatic, Osmotic, Ultrasound) kembali ke korelasi *Tangki*. Pengguna dapat menyempurnakan kecocokan korelasi melalui faktor koreksi.

###### Pemurni Biogas

Dihitung biayanya dengan korelasi *Separator* (skid absorpsi/pemisahan) menggunakan laju massa umpan (kg/h). Pilihan teknologi (WaterScrubbing, Amine, PSA, MembraneSeparation) dicatat dalam komentar. Faktor bahan konstruksi berbeda antara sistem pelarut berair dan sistem membran.

###### Pirolisis Cepat CFB

Riser adalah bejana tekan silinder vertikal. Parameter kapasitasnya adalah volume dalam riser yang dihitung dari diameter dan tinggi yang diberikan pengguna ($V_\mathrm{riser} = \pi (D/2)^2 H$), dicocokkan dengan korelasi *Reaktor*. Ketika mode pasokan pasir adalah `InternalCharCombustor`, volume efektif dikalikan dengan faktor $1.3$ untuk mencakup bejana pembakar char tambahan, siklon, dan downcomer. Pada mode `External` tidak ada penskalaan yang diterapkan dan hanya riser yang dihitung biayanya (pemanas eksternal/loop pasir diperhitungkan sebagai utilitas pemanas OPEX dalam LCI; lihat §[Operasi bio](19-penilaian-siklus-hidup-lca.md#sec:lca_bio)).

#### Pengukuran Bejana {#sec:tea_vessel}

Untuk bejana, separator, dan kolom distilasi, ekstensi mengukur cangkang menggunakan aturan desain separator dua fasa standar :

###### Bejana vertikal

Kecepatan uap yang diperbolehkan adalah :


<a id="eq:souders_brown"></a>

\[
u_{\mathrm{v}} = K \sqrt{\frac{\rho_L - \rho_V}{\rho_V}}\tag{5}
\]


dengan $K$ adalah konstanta Souders–Brown (bawaan $K = 0.0305$ m/s untuk bejana vertikal). Diameter bejana minimum diperoleh dari laju alir volumetrik uap:


\[
D = \sqrt{\frac{4\,Q_V}{\pi\,u_{\mathrm{v}}}}
\]


Waktu tahan cairan (bawaan $t_h = 300$ s) menentukan tinggi cairan:


\[
h_L = \frac{Q_L \times t_h}{\tfrac{1}{4}\pi D^2}
\]


Tinggi total bejana mencakup ruang pemisahan uap dan kelonggaran lonjakan.

###### Bejana horizontal

Prosedurnya mengikuti Arnold  dengan fraksi tinggi cairan sebesar 50 % dari diameter.

###### Massa cangkang

Massa cangkang diperkirakan dari dimensi bejana, tebal dinding (dari aturan bejana tekan ASME), dan densitas baja ($\rho_{\mathrm{steel}} = 7850$ kg/m$^3$):


<a id="eq:shell_weight"></a>

\[
W = \rho_{\mathrm{steel}} \left[
    \pi\,D\,t\,L + 2 \times \tfrac{\pi}{4}D^2 \times t
  \right]\tag{6}
\]


dengan $t$ adalah tebal dinding dan $L$ adalah panjang tangen ke tangen.

#### Estimasi Biaya Modal {#sec:tea_capex}

Total investasi modal (TCI) disusun dari biaya peralatan yang dibeli menggunakan metode faktorial (Lang) :

##### Modal Langsung







| **Item**                | **% Bawaan dari Biaya Peralatan** |
|:------------------------|:---------------------------------:|
| Pemasangan Peralatan    |               45 %                |
| Perpipaan               |               70 %                |
| Instrumentasi & Kontrol |               20 %                |
| Kelistrikan             |               12 %                |
| Sipil / Struktural      |               10 %                |
| Bangunan & Struktur     |               20 %                |
| Isolasi & Pengecatan    |                5 %                |





<a id="eq:direct_capital"></a>

\[
C_{\mathrm{DC}} = C_{\mathrm{equip}} \left(1 + \sum_{i} f_{i}^{\mathrm{direct}}\right)\tag{7}
\]


##### Modal Tidak Langsung







| **Item**          | **% Bawaan dari Modal Langsung** |
|:------------------|:--------------------------------:|
| Desain & Rekayasa |               25 %               |
| Biaya Kontraktor  |               5 %                |
| Kontingensi       |               10 %               |





<a id="eq:tci"></a>

\[
\mathrm{TCI} = C_{\mathrm{DC}} \left(1 + \sum_{j} f_{j}^{\mathrm{indirect}}\right) + C_{\mathrm{WC}}\tag{8}
\]


dengan $C_{\mathrm{WC}}$ adalah modal kerja (bawaan 15 % dari TCI).

Semua persentase faktor CAPEX serta mode absolut/persentase dapat disunting pada tab Biaya modal (*Capital cost*).

#### Estimasi Biaya Operasi {#sec:tea_opex}

Biaya operasi tahunan dibagi menjadi kategori tetap, variabel, dan lain-lain :

###### Biaya tetap

Tenaga kerja, pemeliharaan (bawaan 6 % dari CAPEX), asuransi (1.5 %), overhead pabrik, dan beban modal (depresiasi + bunga).

###### Biaya variabel

Biaya bahan baku (dari laju alir massa aliran umpan dan harga yang ditentukan pengguna), biaya utilitas (listrik, uap, air pendingin, dari beban aliran energi), dan pembuangan limbah.

###### Total biaya operasi



<a id="eq:opex"></a>

\[
C_{\mathrm{OPEX}} = C_{\mathrm{fixed}} + C_{\mathrm{variable}} + C_{\mathrm{misc}}\tag{9}
\]


#### Analisis Arus Kas {#sec:tea_cashflow}

Ekstensi melakukan analisis arus kas terdiskonto tahun demi tahun selama umur pabrik .

##### Nilai Sekarang Bersih

Arus kas bersih tahunan pada tahun operasi $k$ adalah:


<a id="eq:ncf"></a>

\[
\mathrm{NCF}_k = (R - C_{\mathrm{OPEX}} - D)(1 - t) + D\tag{10}
\]


dengan $R$ adalah pendapatan tahunan, $D$ adalah depresiasi tahunan (garis lurus), dan $t$ adalah tarif pajak perusahaan. Selama masa konstruksi, arus kas berupa pecahan negatif dari TCI.

NPV adalah:


<a id="eq:npv"></a>

\[
\mathrm{NPV} = \sum_{k=0}^{N} \frac{\mathrm{NCF}_k}{(1 + r)^k}\tag{11}
\]


dengan $r$ adalah laju diskonto dan $N$ adalah total umur proyek termasuk konstruksi.

##### Laju Pengembalian Internal

IRR adalah laju diskonto $r^{*}$ yang membuat $\mathrm{NPV} = 0$:


<a id="eq:irr"></a>

\[
\mathrm{NPV}(r^{*}) = 0\tag{12}
\]


##### Periode Pengembalian Modal

Periode pengembalian modal adalah tahun $k$ terkecil ketika arus kas kumulatif tanpa diskonto menjadi positif:


<a id="eq:pbp"></a>

\[
\mathrm{PBP} = \min\left\{k : \sum_{i=0}^{k} \mathrm{NCF}_i \geq 0 \right\}\tag{13}
\]


##### Pengembalian Investasi



<a id="eq:roi"></a>

\[
\mathrm{ROI} = \frac{\overline{\mathrm{NCF}}}{\mathrm{TCI}}\tag{14}
\]


dengan $\overline{\mathrm{NCF}}$ adalah arus kas bersih tahunan rata-rata selama periode operasi.

#### Biaya Produksi

Biaya produksi per satuan produk adalah:


<a id="eq:prod_cost"></a>

\[
c_{\mathrm{prod}} = \frac{C_{\mathrm{OPEX}} + C_{\mathrm{capital\,charge}}}{m_{\mathrm{product}}}\tag{15}
\]


dengan $m_{\mathrm{product}}$ adalah massa produksi tahunan (kg/tahun) dan $C_{\mathrm{capital\,charge}}$ mencakup CAPEX tahunan (faktor pemulihan modal $\times$ TCI).

#### Analisis Titik Impas {#sec:tea_breakeven}

Analisis titik impas menentukan tiga ambang kritis ketika NPV = 0:

1.  **Harga jual titik impas**: harga produk minimum (\$/kg) agar proyek mencapai titik impas selama umur pabrik.

2.  **Laju produksi titik impas**: produksi tahunan minimum (kg/tahun) pada harga jual saat ini.

3.  **CAPEX titik impas**: total investasi modal (TCI) maksimum yang dapat ditanggung proyek dan tetap mencapai NPV $\geq$ 0.

Setiap ambang dicari dengan bisection pada fungsi NPV dengan 100 iterasi.

#### Analisis Sensitivitas {#sec:tea_sensitivity}

Analisis sensitivitas satu-per-satu memvariasikan masing-masing dari tujuh parameter utama sebesar rentang sensitivitas (bawaan $\pm 20\%$) dari nilai dasarnya dan mencatat NPV yang dihasilkan. Parameter yang dianalisis adalah:

- Total Investasi Modal (TCI)

- Pendapatan Tahunan

- OPEX Tahunan

- Laju Diskonto

- Tarif Pajak

- Umur Pabrik (tahun)

- Jam Operasi per Tahun

Hasil diurutkan menurut ayunan NPV dari yang terbesar ($|\text{NPV}_{\mathrm{high}} - \text{NPV}_{\mathrm{low}}|$) dan digambar sebagai diagram tornado, dengan ayunan terbesar di atas.

#### Analisis Ketidakpastian Monte Carlo {#sec:tea_montecarlo}

Analisis Monte Carlo menjalankan sejumlah iterasi stokastik dari analisis DCF (bawaan 1000). Setiap iterasi mengambil sampel TCI, pendapatan tahunan, dan OPEX tahunan secara independen dari distribusi segitiga simetris yang batasnya adalah sebaran Monte Carlo di sekitar nilai kasus dasar (bawaan $\pm 15\%$; kasus dasar adalah modus). Jumlah sampel dan sebaran diatur pada panel kiri jendela. Keluarannya adalah:

- Rata-rata dan simpangan baku NPV

- Persentil P10, P50 (median), dan P90

- Probabilitas NPV positif (%)

- Rata-rata IRR dan rata-rata periode pengembalian modal

- Histogram distribusi frekuensi NPV (20 bin)

#### Perbandingan Skenario {#sec:tea_scenarios}

Pengguna dapat menyimpan hasil analisis saat ini sebagai skenario bernama. Beberapa skenario ditampilkan dalam kisi perbandingan dengan kolom untuk biaya peralatan, CAPEX, TCI, OPEX, pendapatan, NPV, IRR, periode pengembalian modal, ROI, dan biaya produksi. Hal ini memudahkan perbandingan cepat antar alternatif desain, variasi parameter, atau konfigurasi proses.

#### Indeks Eko-Efisiensi {#sec:tea_ecoeff}

Ketika TEA dan LCA sama-sama telah dijalankan, indeks eko-efisiensi menggabungkan kinerja ekonomi (biaya produksi per kg) dengan dampak lingkungan (GWP per kg):


<a id="eq:ecoeff"></a>

\[
\text{EEI} = \frac{1}{c_{\mathrm{prod}} \times \text{GWP}_{\mathrm{per\,kg}}}
  \quad [\text{kg}/(\$ \cdot \text{kgCO}_2\text{eq})]\tag{16}
\]


Nilai yang lebih tinggi menunjukkan eko-efisiensi yang lebih baik. Metrik ini ditampilkan pada ringkasan hasil jendela TEA dan mensyaratkan LCA telah dijalankan sebelumnya.

#### Antarmuka Pengguna {#sec:tea_ui}

TEA seluruh pabrik dijalankan dari menu **Analisis Diagram Alir** (*Flowsheet Analysis*) pada jendela diagram alir di antarmuka Klasik, dan dari menu **Alat** (*Tools*) pada antarmuka Lintas Platform, di bawah **Analisis Tekno-Ekonomi $\rightarrow$ Analisis Tekno-Ekonomi Seluruh Pabrik**. Jendela ini memiliki tata letak yang sama pada kedua antarmuka dan pada alat studi DWSIM lainnya, seperti alat depresurisasi bejana (Gambar [1](#fig:tea_window)):

- **Panel kiri**: masukan studi. **Muat kasus...** (*Load case*) dan **Simpan kasus...** (*Save case*) di bagian atas; kemudian data studi (nama, deskripsi, tanggal dasar, indeks biaya CEPCI atau IPC dan nilainya saat ini, mata uang dan lokasi dasar), parameter ekonomi (laju diskonto, tarif pajak, umur pabrik, periode konstruksi dan depresiasi, modal kerja, nilai sisa, jam operasi), produk (harga jual, produksi tahunan, pajak karbon) dan pengaturan analisis sensitivitas dan Monte Carlo; **Jalankan** (*Run*), **Atur ulang pemetaan** (*Reset mapping*) dan **Ekspor CSV...** (*Export CSV*) di bagian bawah, di atas baris status.

- **Panel kanan**: ringkasan hasil di bagian atas (investasi modal, biaya modal dan peralatan, biaya operasi, pendapatan, NPV, IRR, periode pengembalian modal, ROI, biaya produksi, tiga nilai titik impas, probabilitas NPV positif dan, setelah LCA, GWP per kg dan indeks eko-efisiensi) dan, di bawah pemisah, tab-tab yang tercantum di bawah ini.

**Jalankan** memetakan diagram alir dan menghitung semuanya. Setelah proses pertama, suntingan pada tabel mana pun di panel kanan langsung diterapkan: biaya modal dan operasi, arus kas, grafik, ringkasan dan laporan mengikutinya. **Jalankan** mempertahankan harga, penimpaan, pilihan material dan utilitas, serta komentar yang diketik pada tab pemetaan, dan membaca ulang laju alir dan ukuran. **Atur ulang pemetaan** membuang suntingan tersebut dan memetakan diagram alir lagi dari basis data harga.



<a id="fig:tea_window"></a>
![Jendela Analisis Tekno-Ekonomi (<em>Techno-Economic Analysis</em>) pada antarmuka Klasik, pada contoh sintesis metanol: masukan di kiri, ringkasan hasil dan tab Peralatan di kanan.](images/screens_tealca/tea_equipment.png)

*Gambar 1: Jendela Analisis Tekno-Ekonomi (<em>Techno-Economic Analysis</em>) pada antarmuka Klasik, pada contoh sintesis metanol: masukan di kiri, ringkasan hasil dan tab Peralatan di kanan.*



Tab pada panel kanan adalah:

- **Peralatan** (*Equipment*): semua operasi unit dengan korelasi yang cocok. Setiap baris menampilkan tipe peralatan, properti ukuran, nilai ukuran yang dapat disunting, satuan, harga dasar hasil perhitungan, faktor koreksi yang dapat disunting, harga terkoreksi, harga penimpa opsional (harga tetap yang melewati korelasi) dan harga efektif. **Aktif** mengeluarkan sebuah unit dari estimasi. Peralatan multi-item (kolom, pendingin udara) menghasilkan baris terpisah untuk setiap sub-item (lihat §[Peralatan Multi-Item](#sec:tea_multiitem)).

- **Material**: aliran umpan dan produk dengan laju alir massa dan biaya tahunan. Setiap baris memuat tipe material (Raw Material atau Product), material yang dipilih dari basis data biaya, senyawa utama, harga satuan per kilogram dan faktor koreksi yang dapat disunting. Harga yang diketik dianggap sebagai uang saat ini, sehingga indeks biaya tidak diterapkan padanya.

- **Utilitas**: aliran energi (harga per kJ) dan aliran material yang ditagih sebagai utilitas (harga per kg), dengan tipe utilitas, harga satuan, biaya tahunan dan faktor koreksi. Baris material tidak aktif secara bawaan.

- **Biaya modal** dan **Biaya operasional**: item biaya pada §[Estimasi Biaya Modal](#sec:tea_capex) dan §[Estimasi Biaya Operasi](#sec:tea_opex). Setiap faktor adalah persentase atau nilai absolut (kolom **Basis**); kolom **Persentase dari** menyebutkan basisnya, dan totalnya mengikuti setiap suntingan.

- **Arus kas**: tabel arus kas terdiskonto tahun demi tahun dan grafik arus kas bersih setiap tahun beserta arus kas kumulatif dan kumulatif terdiskonto (Gambar [3](#fig:tea_cashflow)).

- **Sensitivitas**: hasil §[Analisis Sensitivitas](#sec:tea_sensitivity) sebagai tabel dan sebagai diagram tornado (Gambar [4](#fig:tea_tornado)).

- **Monte Carlo**: statistik §[Analisis Ketidakpastian Monte Carlo](#sec:tea_montecarlo) dan histogram NPV, dengan NPV nol dan median ditandai (Gambar [5](#fig:tea_mc)).

- **Skenario**: **Simpan hasil saat ini** menyimpan hasil utama dengan sebuah nama, untuk membandingkan alternatif desain secara berdampingan (§[Perbandingan Skenario](#sec:tea_scenarios)).

- **Laporan**: seluruh analisis sebagai satu dokumen (indikator, biaya peralatan, material, utilitas, rincian CAPEX/OPEX, tabel arus kas, sensitivitas, ringkasan Monte Carlo dan skenario), yang dibuat ulang setelah setiap perubahan. **Salin laporan** menempatkannya di clipboard sebagai Markdown.



<a id="fig:tea_capital"></a>
![Tab Biaya modal: faktor biaya, basisnya dan biaya yang dihasilkan.](images/screens_tealca/tea_capital_cost.png)

*Gambar 2: Tab Biaya modal: faktor biaya, basisnya dan biaya yang dihasilkan.*





<a id="fig:tea_cashflow"></a>
![Tab Arus kas.](images/screens_tealca/tea_cash_flow.png)

*Gambar 3: Tab Arus kas.*





<a id="fig:tea_tornado"></a>
![Diagram tornado pada tab Sensitivitas.](images/screens_tealca/tea_sensitivity.png)

*Gambar 4: Diagram tornado pada tab Sensitivitas.*





<a id="fig:tea_mc"></a>
![Distribusi NPV pada tab Monte Carlo.](images/screens_tealca/tea_monte_carlo.png)

*Gambar 5: Distribusi NPV pada tab Monte Carlo.*



##### Berkas Kasus

Studi (pengaturan, parameter ekonomi, faktor biaya dan setiap suntingan pada tab pemetaan) disimpan di dalam diagram alir dan ikut tersimpan bersamanya. Ketika jendela dibuka pada diagram alir yang memuat studi, analisis berjalan dengan sendirinya. **Simpan kasus...** dan **Muat kasus...** menulis dan membaca studi yang sama sebagai berkas `.dwtea`, yang membawanya dari satu diagram alir ke diagram alir lain.

##### Analisis dengan Bantuan AI

Tombol “Analisis dengan AI” (*Analyze with AI*) pada tab Laporan mengirim laporan lengkap ke asisten AI DWSIM, yang memberikan wawasan ahli tentang kelayakan ekonomi, pendorong biaya, sensitivitas, peluang optimasi, tolok ukur, dan penilaian risiko. Respons AI ditampilkan secara streaming dan ditambahkan ke laporan.

##### Ekspor CSV

Tombol “Ekspor CSV...” mengekspor seluruh analisis ke berkas yang dipisahkan titik koma: ringkasan, biaya peralatan (termasuk harga penimpa dan harga efektif), bahan baku dan produk, utilitas, item biaya modal dan operasi, tabel arus kas, serta hasil sensitivitas dan Monte Carlo.

##### Laporan Simulasi

Jika diagram alir memiliki studi tekno-ekonomi tersimpan dan langganannya adalah Premium+, jendela Laporan pada menu Hasil menawarkan bagian **Analisis Tekno-Ekonomi**. Bagian ini menuliskan indikator ekonomi, tabel peralatan, material dan utilitas, biaya modal dan operasi, arus kas terdiskonto beserta grafiknya, analisis sensitivitas dan distribusi Monte Carlo dari nilai sekarang bersih. Opsi bagian ini menghilangkan bagian yang tidak Anda inginkan. Bagian ini menghitung studi lagi dari kasus yang tersimpan dan membiarkan diagram alir seperti semula.

##### Antarmuka Lintas Platform

Antarmuka Lintas Platform memiliki jendela, masukan, tab dan grafik yang sama (Gambar [6](#fig:tea_av)). Tab Laporannya menampilkan laporan sebagai teks Markdown.



<a id="fig:tea_av"></a>
![Jendela Analisis Tekno-Ekonomi pada antarmuka Lintas Platform.](images/screens_tealca/av_tea_capital_cost.png)

*Gambar 6: Jendela Analisis Tekno-Ekonomi pada antarmuka Lintas Platform.*



#### Kunci ExtraProperties

Hasil per peralatan disimpan pada `ExtraProperties` setiap operasi unit dengan kunci berikut (dengan `{Tag}` adalah tag grafis operasi unit):







| **Kunci**                  | **Deskripsi**                            |
|:---------------------------|:-----------------------------------------|
| `TEA_{Tag}_Price_USD`      | Biaya pembelian terkoreksi CEPCI (USD)   |
| `TEA_{Tag}_BasePrice_USD`  | Biaya pembelian tahun dasar (USD)        |
| `TEA_{Tag}_EquipmentType`  | Nama korelasi yang cocok                 |
| `TEA_{Tag}_CapacityParam`  | Nilai kapasitas yang diekstraksi         |
| `TEA_{Tag}_CapacityUnit`   | Satuan kapasitas (kW, m$^2$, kg, dll.) |
| `TEA_{Tag}_MarkdownReport` | Rincian biaya per peralatan (Markdown)   |



###### Hasil seluruh pabrik

Ketika analisis seluruh pabrik atau API dijalankan, kunci berikut disimpan pada `ExtraProperties` *tingkat diagram alir*:









#### API Terprogram {#sec:tea_api}

Kelas statis `TEAApi` menyediakan antarmuka terprogram untuk menjalankan analisis tekno-ekonomi lengkap dari kode (misalnya, skrip IronPython, alur kerja otomasi, atau aplikasi eksternal).

##### Penggunaan Dasar

    using DWSIM.Extensions.TechnoEconomicAnalysis;

    // Run TEA with default settings
    TEAApiResult result = TEAApi.Analyze(flowsheet);

    // Access key indicators
    double npv = result.NPVUSD;
    double irr = result.IRR;
    double payback = result.PaybackPeriodYears;
    double roi = result.ROI;
    double costPerKg = result.ProductionCostPerKg;

    // Access CAPEX/OPEX
    double capex = result.TotalCapitalInvestmentUSD;
    double opex = result.AnnualOperatingCostsUSD;
    double revenue = result.AnnualRevenueUSD;

    // Get the full Markdown report
    string report = result.MarkdownReport;

##### Pengaturan Kustom

    var settings = new TEASettings
    {
        DiscountRate = 0.10,
        PlantLifeYears = 25,
        TaxRate = 0.25,
        OperatingHoursPerYear = 8000
    };
    TEAApiResult result = TEAApi.Analyze(flowsheet, settings);

##### Struktur Hasil

Kelas `TEAApiResult` memuat:

- **Indikator utama**: `NPVUSD`, `IRR`, `PaybackPeriodYears`, `ROI`, `ProductionCostPerKg`, `ProductionCostPerTonne`.

- **Rincian CAPEX**: `TotalEquipmentCostUSD`, `TotalDirectCapitalUSD`, `TotalIndirectCapitalUSD`, `TotalCapitalCostUSD`, `WorkingCapitalUSD`, `TotalCapitalInvestmentUSD`.

- **Rincian OPEX**: `AnnualFixedCostsUSD`, `AnnualVariableCostsUSD`, `AnnualMiscCostsUSD`, `AnnualOperatingCostsUSD`, `AnnualRevenueUSD`.

- **Daftar terperinci**: `Equipment`, `Materials`, `Utilities`, `CashFlow`.

- **Laporan**: `MarkdownReport`, analisis lengkap dalam format Markdown.

API secara otomatis menyimpan semua hasil pada `ExtraProperties` diagram alir (lihat tabel di atas), sehingga dapat diakses oleh ekstensi lain, skrip, dan asisten AI DWSIM.

