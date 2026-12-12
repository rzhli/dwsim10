# Penilaian Siklus Hidup (LCA)

#### Ikhtisar

Ekstensi **Penilaian Siklus Hidup** (*Life Cycle Assessment*, LCA) melakukan penilaian dampak lingkungan pada proses kimia mengikuti kerangka ISO 14040/14044 . Ekstensi ini mengotomatiskan penyusunan Inventaris Siklus Hidup (LCI) dari diagram alir DWSIM yang telah konvergen, menerapkan metode karakterisasi titik tengah baseline CML 2001 , dan menormalkan hasil ke unit fungsional yang ditentukan pengguna.

#### Metodologi LCA {#sec:lca_method}

Kerangka empat fase ISO 14040 diimplementasikan sebagai berikut:

##### Fase 1: Definisi Tujuan dan Ruang Lingkup

Dikonfigurasi pada panel kiri jendela LCA:

- **Unit fungsional**: pengguna memilih aliran produk dan kuantitasnya (bawaan: 1 kg dari aliran produk terbesar).

- **Batas sistem** (*System boundary*): *cradle-to-gate* (mencakup produksi bahan baku hulu) atau *gate-to-gate* (hanya proses di lokasi).

- **Alokasi** (*Allocation*): berbasis massa, ekonomi, atau energi untuk sistem multiproduk.

- **Bauran listrik jaringan** (*Electricity grid mix*): dapat dipilih dari 20 profil negara/wilayah.

##### Fase 2: Inventaris Siklus Hidup (LCI)

Inventaris dibangun secara otomatis dari graf diagram alir. Jenis aliran berikut diidentifikasi:









Operasi unit tanpa beban energi (katup, mixer, splitter, pemisah padatan/komponen, pelat orifis, Pencampur Produk, dll.) dilewati secara otomatis.

###### Pencocokan senyawa

Setiap senyawa aliran umpan dicocokkan dengan basis data faktor emisi tertanam (sekitar 50 bahan kimia proses yang umum) dengan nomor CAS sebagai kunci utama dan nama senyawa sebagai cadangan. Faktor emisi mewakili dampak *cradle-to-gate* per kilogram zat yang diproduksi dan bersumber dari ecoinvent 3.9  dan GREET 2023 .

###### Emisi utilitas

Faktor emisi listrik tersedia untuk 20 bauran jaringan negara/wilayah berdasarkan data IEA . Emisi pemanasan mengasumsikan boiler industri berbahan bakar gas alam dengan efisiensi termal 85 % ($0.217$ kg CO$_2$-eq/kWh$_{\mathrm{th}}$ termasuk dampak hulu). Emisi pendinginan diturunkan dari konsumsi listrik menara pendingin draf mekanis ($\sim$<!-- -->0.02 kWh$_e$/kWh$_{\mathrm{th}}$).

###### Operasi kilang {#sec:lca_refinery}

Sebelas operasi unit kilang shortcut dari paket *Refining Unit Operations* mengemisikan atau mengonsumsi utilitas yang ditangkap secara otomatis selama penyusunan inventaris:

- **Konsumen hidrogen**: unit HDS dan Hydrocracker melaporkan konsumsi hidrogen melalui `Results.H2Consumption­KgPerS`. Nilai ini ditambahkan sebagai item inventaris *Raw Material* dengan CAS 1333-74-0, sehingga beban lingkungan *cradle-to-gate* produksi H$_2$ industri dapat dibebankan pada unit-unit ini.

- **Reaktor endotermik dengan pemanas berapi**: Catalytic Reformer, Isomerization, dan Delayed Coker melaporkan beban pemanas umpan melalui `Results.HeaterDuty`. Nilai ini ditambahkan sebagai item inventaris *Heating* dan menggunakan faktor emisi boiler gas alam.

- **Emisi langsung regenerator FCC**: Fluid Catalytic Cracker membakar kokas pada katalis yang diregenerasi. Emisi CO$_2$ dihitung dari $m_{\mathrm{coke}} \times 0.85 \times (44/12)$ (dengan asumsi kokas $\sim$<!-- -->85 wt % karbon) dan SO$_2$ dari $m_{\mathrm{coke}} \times w_{\mathrm{S,coke}} \times (64/32)$. Keduanya ditandai sebagai item *DirectEmission*.

- **Gas buang Claus SRU**: fraksi H$_2$S yang tidak dipulihkan dari umpan diasumsikan dibakar di flare, menghasilkan SO$_2$. SO$_2$ gas buang dihitung sebagai $m_{\mathrm{H_2S}}(1 - \eta_{\mathrm{rec}}) \times (64/34)$.

- **Pendinginan Alkylation dan Hydrocracker**: beban reaksi eksotermik diperlakukan sebagai kebutuhan utilitas pendinginan (faktor emisi menara pendingin draf mekanis).

- **Pompa sirkulasi amina**: kebutuhan listrik diperkirakan sebesar $\sim$<!-- -->2 kW/(L/s) laju alir amina yang dilaporkan oleh `Results.AmineCirculationLPerS`.

- **Tungku minyak mentah CDU Shortcut**: beban pemanas berapi didekati sebagai $\sim$<!-- -->300 kJ/kg umpan minyak mentah (kebutuhan panas distilasi atmosferik yang khas) dan diperlakukan sebagai item utilitas pemanasan.

- **Unit pasif**: Pencampur Produk tidak memiliki kontribusi energi atau emisi dan dilewati.

###### Sensitivitas inventaris berbasis PNA

Item inventaris hidrogen, kokas, dan pemanas berapi di atas dihitung dari hasil blok kilang dan karena itu mewarisi modulasi hasil (yield) yang digerakkan PNA (lihat subbagian *PNA-Aware Yield Modulation* pada bab Refining Unit Operations). Secara khusus, umpan kaya aromatik ke Hydrocracker atau HDS meningkatkan `H2ConsumptionKgPerS`, dan bersamanya beban bahan baku H$_2$, dibandingkan dengan umpan parafinik pada laju yang sama; umpan Coker atau FCC yang kaya aromatik meningkatkan yield kokas dan emisi regenerator atau penanganan kokas yang terkait. Tidak diperlukan konfigurasi tambahan: inventaris LCA dibangun ulang dari `Results` setiap blok saat ini pada setiap proses.

###### Operasi bio {#sec:lca_bio}

Keenam operasi unit bio/bioteknologi dikenali dari nama kelasnya (terlepas dari `ObjectType` karena mewarisi kelas dasar reaktor / operasi unit generik) dan dialihkan ke penangan bio khusus. Emisi dan kebutuhan utilitasnya ditangkap sebagai berikut:

- **BioReactor**: beban panas bersih `Result_Q_duty_kW` (dihitung dari neraca panas metabolik dan mode termal) ditambahkan sebagai item *Heating* atau *Cooling* bergantung pada tandanya. Pada fermentasi aerob, nilainya biasanya pendinginan karena oksidasi metabolik bersifat eksotermik ($\sim$<!-- -->450 kJ/mol O$_2$). Listrik pengadukan/aerasi diperkirakan sebesar $\sim$<!-- -->1 kW/m$^3$ volume kerja (basis desain bioreaktor tangki berpengaduk standar).

- **Digester Anaerobik**: beban pemanasan untuk mempertahankan temperatur operasi mesofilik ($\sim$<!-- -->35 °C) atau termofilik ($\sim$<!-- -->55 °C) diambil dari `Result_Q_duty_kW`. Keluaran CO$_2$ biogenik (`Result_CO2_kgs`) ditandai sebagai *DirectEmission* dengan CAS 124-38-9; faktor karakterisasi biogenik secara konvensional nol menurut ISO 14067 tetapi alirannya dicantumkan demi transparansi. Listrik pencampuran diperkirakan sebesar $\sim$<!-- -->0,2 kW/m$^3$.

- **Pra-perlakuan Biomassa**: beban pemanasan diskalakan dengan laju alir massa umpan melalui energi spesifik khusus teknologi (DiluteAcid 500 kJ/kg, SteamExplosion 1500 kJ/kg, Alkaline 300 kJ/kg, Organosolv 800 kJ/kg). Konsumsi bahan kimia ditambahkan sebagai masukan *Raw Material* dengan faktor emisi hulu *cradle-to-gate*-nya: 1 wt % H$_2$SO$_4$ untuk DiluteAcid (CAS 7664-93-9), 2 wt % NaOH untuk Alkaline (CAS 1310-73-2), atau 5 % dari make-up Etanol 0.5 kg/kg untuk Organosolv (CAS 64-17-5).

- **Lisis Sel**: listrik bergantung pada teknologi: homogenizer tekanan tinggi menggunakan $0.0005 \times\mathrm{passes}\times
      p_{\mathrm{MPa}}$ kWh/kg (yang memberikan $\sim$<!-- -->0.08 kWh/kg pada 2 lintasan dan 80 MPa); bead-mill $\sim$<!-- -->0,1 kWh/kg; ultrasound menggunakan `Ultrasound_PowerDensity_WmL` yang langsung diskalakan dengan laju alir; mode kimia / enzimatik / osmotik memiliki energi langsung yang dapat diabaikan.

- **Pemurni Biogas**: listrik dan panas bergantung teknologi (per kg biogas mentah):

  - *WaterScrubbing*: 0.25 kWh$_e$/kg, tanpa panas.

  - *Amine*: 0.15 kWh$_e$/kg + 0.6 kWh$_{\mathrm{th}}$/kg (regenerator).

  - *PSA*: 0.30 kWh$_e$/kg.

  - *MembraneSeparation*: 0.20 kWh$_e$/kg.

  Slip CH$_4$ (dari `CH4LossFraction`) ditambahkan sebagai *DirectEmission* dengan CAS 74-82-8 untuk menangkap dampak GWP$_{100}$ = 28-nya, yang merupakan titik kritis pada LCA pemurnian biogas.

- **Pirolisis Cepat CFB**: LCI dibagi menurut mode pasokan pasir (`SandMode`):

  - Mode *External*: beban pirolisis bersih `Result_PyrolysisDuty_kW` dipasok oleh sumber panas eksternal (boiler gas alam atau pasir utilitas temperatur tinggi) dan ditambahkan sebagai item *Heating*.

  - Mode *InternalCharCombustor*: reaktor bersifat autotermal: char dibakar di tempat untuk meregenerasi pasir panas. Tidak ada panas eksternal yang dikonsumsi, tetapi pembakaran menghasilkan emisi langsung CO$_2$ biogenik yang diperkirakan sebesar $m_{\mathrm{CO_2}} = 3.12 \, m_{\mathrm{char}}$ (dari $m_{\mathrm{char}} = m_{\mathrm{biomass}} \times
            w_{\mathrm{char,yield}}$, dengan asumsi $\sim$<!-- -->85 % karbon dalam char dan konversi penuh menjadi CO$_2$). CO$_2$ biogenik memiliki faktor karakterisasi 0 menurut ISO 14067 tetapi dicantumkan demi transparansi.

  Kedua mode memiliki kesamaan: listrik blower gas pembawa untuk aliran N$_2$ fluidisasi ($\sim$<!-- -->0.05 kWh per kg umpan biomassa) dan listrik pengangkat pasir pneumatik ($\sim$<!-- -->0.02 kWh per kg pasir yang disirkulasikan, menggunakan `Result_SandCirculation_kgps`). Reaktor ini juga tercakup oleh pengaman penghitungan ganda.

Untuk mencegah penghitungan ganda, pemindai emisi keluaran reaktor pada pembangun inventaris melewati setiap objek yang nama kelasnya cocok dengan operasi unit bio; emisinya sudah ditangkap secara eksplisit di atas.

##### Fase 3: Penilaian Dampak Siklus Hidup (LCIA)

LCIA menerapkan metode titik tengah baseline CML 2001 . Untuk setiap kategori dampak $j$, total dampak dihitung sebagai:


<a id="eq:lcia"></a>

\[
I_j = \sum_{i} m_i \times \mathrm{CF}_{i,j}\tag{1}
\]


dengan $m_i$ adalah massa tahunan zat $i$ (kg/tahun) dan $\mathrm{CF}_{i,j}$ adalah faktor karakterisasi untuk zat $i$ pada kategori dampak $j$.

Tujuh kategori dampaknya adalah:







| **Kategori** | **Singkatan** | **Satuan** | **Zat Acuan** |
|:---|:---|:---|:---|
| Potensi Pemanasan Global | GWP$_{100}$ | kg CO$_2$-eq | CO$_2$ ($\mathrm{CF}=1$) |
| Potensi Pengasaman | AP | kg SO$_2$-eq | SO$_2$ ($\mathrm{CF}=1$) |
| Potensi Eutrofikasi | EP | kg PO$_4$-eq | PO$_4^{3-}$ |
| Potensi Penipisan Ozon | ODP | kg CFC-11-eq | CFC-11 ($\mathrm{CF}=1$) |
| Pembentukan Ozon Fotokimia | POCP | kg C$_2$H$_4$-eq | Etilena ($\mathrm{CF}=1$) |
| Potensi Toksisitas Manusia | HTP | kg DCB-eq | 1,4-Diklorobenzena |
| Penipisan Abiotik (bahan bakar fosil) | ADP$_{\mathrm{fossil}}$ | MJ | Energi bahan bakar fosil |



###### Potensi Pemanasan Global

Nilai GWP$_{100}$ mengikuti IPCC AR5 : CO$_2 = 1$, CH$_4 = 28$, N$_2$O $= 265$, CFC-11 $= 4660$, CFC-12 $= 10200$, HCFC-22 $= 1760$, CO $= 1.57$.

###### Normalisasi ke unit fungsional

Total dampak tahunan dinormalkan ke unit fungsional:


<a id="eq:norm"></a>

\[
I_j^{\mathrm{FU}} = I_j \times \frac{m_{\mathrm{FU}}}{m_{\mathrm{product,annual}}}\tag{2}
\]


dengan $m_{\mathrm{FU}}$ adalah massa unit fungsional (misalnya, 1 kg) dan $m_{\mathrm{product,annual}}$ adalah total produksi tahunan.

##### Fase 4: Interpretasi

Bentuk seluruh pabrik menyediakan:

- **Analisis kontribusi**: rincian per operasi unit untuk semua kategori dampak (GWP, AP, EP, ADP), dengan kontribusi persentase dan identifikasi kategori dominan.

- **Identifikasi titik kritis**: penyorotan otomatis 3 kontributor teratas untuk *setiap* kategori dampak.

- **Sensitivitas terhadap bauran jaringan**: pengguna dapat mengubah wilayah jaringan listrik dan menjalankan ulang untuk menilai pengaruhnya terhadap hasil.

- **Interpretasi dengan bantuan AI**: analisis ahli yang dihasilkan LLM atas hasil beserta rekomendasi perbaikan.

#### Normalisasi dan Pembobotan {#sec:lca_normweight}

Dampak yang telah dikarakterisasi dapat dinormalkan dan diagregasi menjadi satu skor tunggal.

###### Normalisasi

Dampak ternormalisasi dihitung sebagai:


<a id="eq:lca_norm"></a>

\[
I_j^{\mathrm{norm}} = \frac{I_j^{\mathrm{FU}}}{R_j}\tag{3}
\]


dengan $R_j$ adalah nilai acuan dunia CML 2001 untuk kategori dampak $j$ (total dunia, tahun 2000):







| **Kategori** | **Nilai Acuan**         | **Satuan**                |
|:-------------|:------------------------|:--------------------------|
| GWP          | $4.22 \times 10^{13}$ | kgCO$_2$-eq/tahun       |
| AP           | $2.39 \times 10^{11}$ | kgSO$_2$-eq/tahun       |
| EP           | $1.58 \times 10^{11}$ | kgPO$_4$-eq/tahun       |
| ODP          | $2.27 \times 10^{8}$  | kgCFC-11-eq/tahun         |
| POCP         | $3.68 \times 10^{10}$ | kgC$_2$H$_4$-eq/tahun |
| HTP          | $2.58 \times 10^{12}$ | kgDCB-eq/tahun            |
| ADP          | $3.80 \times 10^{14}$ | MJ/tahun                  |



###### Pembobotan

Skor tunggal terbobot adalah:


<a id="eq:lca_single"></a>

\[
S = \sum_j I_j^{\mathrm{norm}} \times \frac{w_j}{100}\tag{4}
\]


dengan $w_j$ adalah bobot (%) yang ditetapkan pengguna untuk kategori $j$. Bobot bawaannya adalah: GWP = 30, HTP = 20, AP/EP/ODP/POCP/ADP = 10 masing-masing. Bobot dapat disunting pada tab Normalisasi dan pembobotan (*Normalization and weighting*), disimpan bersama studi, dan **Bobot bawaan** (*Default weights*) mengembalikannya.

#### Batas Sistem {#sec:lca_boundary}

Tersedia dua opsi batas :

###### Cradle-to-gate

Mencakup beban lingkungan produksi semua bahan baku (dampak hulu dari basis data faktor emisi) ditambah dampak proses di lokasi (utilitas, emisi langsung).

###### Gate-to-gate

Hanya mencakup dampak proses di lokasi. Dampak bahan baku hulu tidak disertakan; aliran bahan baku tetap dicantumkan dalam inventaris untuk keperluan neraca massa tetapi tidak membawa beban lingkungan.

#### Basis Data Faktor Karakterisasi

Basis data faktor karakterisasi tertanam memuat faktor titik tengah baseline CML 2001 untuk 15 zat emisi langsung yang umum (ke kompartemen udara). Entri utamanya meliputi:







| **Zat**  | **GWP** | **AP** | **EP** | **ODP** | **POCP** |
|:---------|:-------:|:------:|:------:|:-------:|:--------:|
| CO$_2$ |   1.0   |   —    |   —    |    —    |  0.006   |
| CH$_4$ |   28    |   —    |   —    |    —    |  0.006   |
| N$_2$O |   265   |   —    |   —    |  0.017  |    —     |
| SO$_2$ |    —    |  1.0   |   —    |    —    |  0.048   |
| NO$_x$ |    —    |  0.7   |  0.13  |    —    |  0.028   |
| NH$_3$ |    —    |  1.88  |  0.35  |    —    |    —     |



#### Basis Data Bauran Listrik Jaringan

Nilai intensitas karbon (kg CO$_2$-eq/kWh) tersedia untuk 20 wilayah berdasarkan data IEA dan jaringan nasional :







| **Daerah**      | **kg CO$_2$/kWh** | **Daerah**   | **kg CO$_2$/kWh** |
|:----------------|:-------------------:|:-------------|:-------------------:|
| Rata-rata Dunia |        0.475        | Prancis      |        0.052        |
| Amerika Serikat |        0.386        | Inggris Raya |        0.193        |
| Uni Eropa       |        0.231        | Norwegia     |        0.017        |
| Tiongkok        |        0.555        | Swedia       |        0.013        |
| India           |        0.708        | Brasil       |        0.074        |



#### Antarmuka Pengguna {#sec:lca_ui}

LCA seluruh pabrik dijalankan dari menu **Analisis Diagram Alir** pada jendela diagram alir di antarmuka Klasik, dan dari menu **Alat** pada antarmuka Lintas Platform, di bawah **Penilaian Siklus Hidup $\rightarrow$ Penilaian Siklus Hidup Seluruh Pabrik**. Jendela ini mengikuti tata letak jendela TEA (§[Antarmuka Pengguna](18-analisis-tekno-ekonomi-tea.md#sec:tea_ui)):

- **Panel kiri**: **Muat kasus...** dan **Simpan kasus...** di bagian atas; nama dan deskripsi studi, aliran produk (atau produk utama, yang terdeteksi), kuantitas unit fungsional, batas sistem (cradle-to-gate atau gate-to-gate), metode alokasi, wilayah bauran listrik jaringan, jam operasi per tahun, tarif pajak karbon dan sakelar penyertaan (emisi hulu, langsung, utilitas); **Jalankan** dan **Ekspor CSV...** di bagian bawah, di atas baris status yang menampilkan unit fungsional dan produksi tahunan.

- **Panel kanan**: tujuh kategori dampak per unit fungsional dan per tahun, serta skor tunggal, di bagian atas; di bawah pemisah, tab-tab yang tercantum di bawah ini.

<!-- -->

- **Inventaris**: semua aliran material dan energi yang melintasi batas, dengan laju alir, jumlah tahunan, operasi unit sumber dan apakah faktor emisi cocok, serta jumlah setiap jenis aliran.

- **Kontribusi**: dampak per operasi unit pada ketujuh kategori, dengan porsi kategori yang dipilih di atas grafik dan kategori dominan. Grafik menampilkan dua belas kontributor terbesar dan menambahkan sisanya dalam satu batang (Gambar [1](#fig:lca_contribution)).

- **Titik kritis**: 3 kontributor teratas per kategori dampak.

- **Normalisasi dan pembobotan**: skor ternormalisasi menggunakan acuan dunia CML 2001, dengan bobot yang dapat disunting per kategori dan skor tunggal agregat (lihat §[Normalisasi dan Pembobotan](#sec:lca_normweight)). Bobot yang disunting langsung memperbarui skor; **Bobot bawaan** mengembalikan nilai bawaan.

- **Laporan**: seluruh penilaian sebagai satu dokumen (hasil dampak, analisis kontribusi, titik kritis per kategori, inventaris siklus hidup lengkap, dan hasil normalisasi/pembobotan). **Salin laporan** menempatkannya di clipboard sebagai Markdown.



<a id="fig:lca_contribution"></a>
![Jendela Penilaian Siklus Hidup (<em>Life Cycle Assessment</em>) pada antarmuka Klasik: dampak per unit fungsional di atas dan tab Kontribusi di bawah.](images/screens_tealca/lca_contribution.png)

*Gambar 1: Jendela Penilaian Siklus Hidup (<em>Life Cycle Assessment</em>) pada antarmuka Klasik: dampak per unit fungsional di atas dan tab Kontribusi di bawah.*





<a id="fig:lca_norm"></a>
![Tab Normalisasi dan pembobotan.](images/screens_tealca/lca_normalization_and_weighting.png)

*Gambar 2: Tab Normalisasi dan pembobotan.*



##### Berkas Kasus

Studi (nama, deskripsi, pengaturan dan bobot) disimpan di dalam diagram alir dan ikut tersimpan bersamanya; ketika jendela dibuka pada diagram alir yang memuat studi, penilaian berjalan dengan sendirinya. **Simpan kasus...** dan **Muat kasus...** menulis dan membaca studi yang sama sebagai berkas `.dwlca`.

##### Analisis dengan Bantuan AI

Tombol “Analisis dengan AI” pada tab Laporan mengirim laporan lengkap ke asisten AI DWSIM, yang memberikan wawasan ahli tentang titik kritis lingkungan utama, peluang perbaikan, tolok ukur terhadap nilai tipikal, penilaian kualitas data, dan rekomendasi yang diprioritaskan. Respons AI ditampilkan secara streaming dan ditambahkan ke laporan.

##### Ekspor CSV

Tombol “Ekspor CSV...” mengekspor seluruh analisis ke berkas yang dipisahkan titik koma berisi hasil dampak, inventaris siklus hidup, rincian operasi unit serta tabel normalisasi dan pembobotan.

##### Laporan Simulasi

Jika diagram alir memiliki penilaian siklus hidup tersimpan dan langganannya adalah Premium+, jendela Laporan pada menu Hasil menawarkan bagian **Penilaian Siklus Hidup**. Bagian ini menuliskan kategori dampak per unit fungsional dan per tahun, kontribusi setiap operasi unit pada kategori yang Anda pilih, beserta grafiknya, titik kritis, inventaris siklus hidup, serta normalisasi dan pembobotan. Opsi bagian ini menghilangkan bagian yang tidak Anda inginkan. Bagian ini menghitung penilaian lagi dari kasus yang tersimpan dan membiarkan diagram alir seperti semula.

##### Antarmuka Lintas Platform

Antarmuka Lintas Platform memiliki jendela, masukan, tab dan grafik yang sama (Gambar [3](#fig:lca_av)). Tab Laporannya menampilkan laporan sebagai teks Markdown.



<a id="fig:lca_av"></a>
![Jendela Penilaian Siklus Hidup pada antarmuka Lintas Platform.](images/screens_tealca/av_lca_contribution.png)

*Gambar 3: Jendela Penilaian Siklus Hidup pada antarmuka Lintas Platform.*



#### Kunci ExtraProperties

Hasil LCA per peralatan disimpan pada `ExtraProperties` setiap operasi unit dengan kunci berikut:







| **Kunci** | **Deskripsi** |
|:---|:---|
| `LCA_{Tag}_GWP_kgCO2eq` | Potensi Pemanasan Global (kg CO$_2$-eq/tahun) |
| `LCA_{Tag}_AP_kgSO2eq` | Potensi Pengasaman (kg SO$_2$-eq/tahun) |
| `LCA_{Tag}_EP_kgPO4eq` | Potensi Eutrofikasi (kg PO$_4$-eq/tahun) |
| `LCA_{Tag}_ODP_kgCFC11eq` | Potensi Penipisan Ozon (kg CFC-11-eq/tahun) |
| `LCA_{Tag}_POCP_kgC2H4eq` | Pembentukan Ozon Fotokimia (kg C$_2$H$_4$-eq/tahun) |
| `LCA_{Tag}_HTP_kgDCBeq` | Potensi Toksisitas Manusia (kg DCB-eq/tahun) |
| `LCA_{Tag}_ADP_MJ` | Penipisan Abiotik, fosil (MJ/tahun) |
| `LCA_{Tag}_DominantCategory` | Nama kategori dampak dominan |
| `LCA_{Tag}_MarkdownReport` | Laporan dampak per peralatan (Markdown) |



###### Hasil seluruh pabrik

Ketika analisis seluruh pabrik atau API dijalankan, kunci berikut disimpan pada `ExtraProperties` *tingkat diagram alir*:









#### API Terprogram {#sec:lca_api}

Kelas statis `LCAApi` menyediakan antarmuka terprogram untuk menjalankan penilaian siklus hidup lengkap dari kode.

##### Penggunaan Dasar

    using DWSIM.Extensions.LifeCycleAssessment;

    // Run LCA with default settings
    LCAApiResult result = LCAApi.Analyze(flowsheet);

    // Access key impacts (per functional unit)
    double gwp = result.GWP;   // kg CO2-eq per FU
    double ap  = result.AP;    // kg SO2-eq per FU
    double ep  = result.EP;    // kg PO4-eq per FU

    // Access annual totals
    double gwpAnnual = result.GWP_Annual;

    // Identify hotspots
    foreach (string hotspot in result.Hotspots)
        Console.WriteLine($"Hotspot: {hotspot}");

    // Get the full Markdown report
    string report = result.MarkdownReport;

##### Pengaturan Kustom

    var settings = new LCASettings
    {
        SystemBoundary = SystemBoundaryType.CradleToGate,
        ElectricityGridRegion = "European Union",
        OperatingHoursPerYear = 8000,
        IncludeUpstreamEmissions = true,
        IncludeDirectEmissions = true,
        IncludeUtilityEmissions = true
    };
    LCAApiResult result = LCAApi.Analyze(flowsheet, settings);

##### Struktur Hasil

Kelas `LCAApiResult` memuat:

- **Lingkup**: `FunctionalUnit` (string deskripsi), `AnnualProductionFU` (produksi tahunan dalam unit fungsional).

- **Dampak per FU**: `GWP`, `AP`, `EP`, `ODP`, `POCP`, `HTP`, `ADP`.

- **Dampak tahunan**: `GWP_Annual`, `AP_Annual`, `EP_Annual`, `ODP_Annual`, `POCP_Annual`, `HTP_Annual`, `ADP_Annual`.

- **Rincian terperinci**: `Impacts`, `Contributions`, `Hotspots` (nama 3 kontributor teratas).

- **Inventaris**: `InventorySummary` (jumlah menurut jenis aliran) dan `Inventory` (daftar lengkap item inventaris).

- **Laporan**: `MarkdownReport`, analisis lengkap dalam format Markdown.

API secara otomatis menyimpan semua hasil pada `ExtraProperties` diagram alir (lihat tabel di atas), sehingga dapat diakses oleh ekstensi lain, skrip, dan asisten AI DWSIM.

