# Operasi Bioproses

Bagian ini mengelompokkan operasi unit berorientasi bioproses yang ditambahkan ke DWSIM untuk mendukung alur kerja biorefineri, fermentasi, dan biologik. Bersama-sama, operasi unit ini memungkinkan pemodelan menyeluruh dari tiga rangkaian proses yang representatif: (i) etanol generasi kedua / bahan bakar penerbangan berkelanjutan (Pretreatment → Hidrolisis Enzimatik (*Enzymatic Hydrolysis*) → Fermentasi → Sentrifus → UF/DF → Distilasi); (ii) manufaktur protein rekombinan dan enzim (Fermentasi → Sentrifus → Lisis → UF/DF → Kromatografi → Kristalisasi); dan (iii) gas alam terbarukan (Digester Anaerobik (*Anaerobic Digester*) → Pemurni Biogas (*Biogas Upgrader*)). Unit reaktif berbagi model Neraca Termal (*Thermal Balance*) yang sama (Isotermal / Adiabatik / Suhu Keluaran Ditentukan) dan menerbitkan beban panas bersih ke aliran energi Beban Panas (*Heat Duty*) yang terpasang.

#### Pretreatment Biomassa

###### Ikhtisar {#ikhtisar-25-.unnumbered}

Blok Pretreatment mengubah slurry lignoselulosa (selulosa + hemiselulosa + lignin) menjadi slurry terolah awal yang sesuai untuk hidrolisis enzimatik lanjutan atau fermentasi langsung. Empat teknologi dapat dipilih melalui parameter **Teknologi** (*Technology*): Asam Encer (*Dilute Acid*), Ledakan Uap (*Steam Explosion*), Alkali, dan Organosolv. Memilih salah satunya akan memuat sekumpulan fraksi konversi tipikal yang dapat diubah oleh pengguna.

###### Reaksi dan Stoikiometri {#reaksi-dan-stoikiometri-.unnumbered}

- **Selulosa → Glukosa** (hidrolisis): $(C_{6}H_{10}O_{5})_{n}+n\,H_{2}O\rightarrow n\,C_{6}H_{12}O_{6}$ , 1.111 g glukosa per g selulosa yang terkonsumsi.

- **Glukosa → HMF** (dehidrasi): C $_{6}$ H $_{12}$ O $_{6}\rightarrow$ C $_{6}$ H $_{6}$ O $_{3}+3\,H_{2}O$ , inhibitor furanik.

- **Hemiselulosa → Xilosa**: $(C_{5}H_{8}O_{4})_{n}+n\,H_{2}O\rightarrow n\,C_{5}H_{10}O_{5}$ , 1.136 g xilosa per g xilan.

- **Xilosa → Furfural**: C $_{5}$ H $_{10}$ O $_{5}\rightarrow$ C $_{5}$ H $_{4}$ O $_{2}+3\,H_{2}O$ .

- **Pelepasan asam asetat**: sebanding dengan hemiselulosa yang terkonsumsi, melalui parameter Acetic Acid Yield on Hemi (default 0.12 g/g).

- **Solubilisasi lignin**: fraksi lignin yang ditetapkan pengguna dikonversi menjadi pseudo-komponen Soluble Lignin.

###### Port {#port-2-.unnumbered}

- **Slurry Biomassa (masukan)**: lignoselulosa yang tersuspensi dalam air.

- **Slurry Terolah Awal (keluaran)**: gula, inhibitor, padatan residu, dan lignin terlarut.

###### Parameter Masukan (*Input Parameters*) {#parameter-masukan-input-parameters-3-.unnumbered}

- **Umum** (*General*): Teknologi, Severity log R $_{0}$ , Waktu Tinggal, Muatan Padatan, dan Suhu Keluaran opsional.

- **Peran Senyawa**: Selulosa, Hemiselulosa, Lignin, Glukosa, Xilosa, HMF, Furfural, Asam Asetat, Air, Lignin Terlarut.

- **Fraksi Konversi** (0–1): Selulosa → Glukosa, Glukosa → HMF, Hemiselulosa → Xilosa, Xilosa → Furfural, Solubilisasi Lignin, Acetic Acid Yield on Hemi.

###### Hasil {#hasil-8-.unnumbered}

- Laju alir massa (kg/s) selulosa dan hemiselulosa yang terkonsumsi, lignin yang tersolubilisasi, serta glukosa, xilosa, HMF, furfural, dan asam asetat yang dihasilkan.

###### Catatan Praktis {#catatan-praktis-.unnumbered}

- Fraksi konversi pretreatment dikaitkan dengan Teknologi yang dipilih; preset Alkali dan Organosolv lebih mengutamakan penyisihan lignin daripada pelepasan gula, sedangkan Asam Encer memaksimalkan perolehan xilosa (dengan konsekuensi furfural yang lebih tinggi).

- Perolehan HMF/furfural yang rendah diinginkan karena inhibitor ini menekan pertumbuhan mikroba di hilir; keduanya dilaporkan secara eksplisit agar model fermentor dapat memperhitungkannya (misalnya melalui ekspresi kinetik UserScript di Bioreaktor).

#### Bioreaktor

###### Ikhtisar {#ikhtisar-26-.unnumbered}

Bioreaktor memodelkan sistem kultur mikroba tempat biomassa (sel) tumbuh pada substrat pembatas dan, secara opsional, menghasilkan satu atau lebih produk metabolik. Berbeda dengan reaktor kimia yang dijelaskan di atas, Bioreaktor tidak bergantung pada reaksi yang didefinisikan di Pengelola Reaksi (*Reactions Manager*) flowsheet. Sebagai gantinya, Bioreaktor menggunakan ekspresi kinetik keluarga Monod bersama peran senyawa yang dipilih pengguna (biomassa, substrat, produk, O $_{2}$ , CO $_{2}$ , sumber-N, air) untuk menghitung pertumbuhan sel, konsumsi substrat, pembentukan produk, dan, untuk kultur aerobik, pengambilan oksigen serta pelepasan karbon dioksida.

Bioreaktor mendukung tiga mode operasi:

- **Kontinu** (*Continuous*): chemostat keadaan tunak dengan umpan konstan dan aliran keluaran kaldu konstan.

- **Batch**: merepresentasikan reaktor batch diskontinu sebagai keadaan tunak rata-rata siklus bagi flowsheet di sekitarnya. Neraca mikroba diintegrasikan dari konsentrasi substrat/biomassa masukan selama *Durasi Batch* (*Batch Duration*) $t_{b}$ yang ditentukan pengguna; konsentrasi akhir $S(t_{b}),\,X(t_{b}),\,P(t_{b})$ ditulis ke keluaran kaldu, dan laju alir volumetrik ekuivalen yang dilihat flowsheet adalah $Q_{eff}=V/t_{b}$ (satu muatan bervolume V diproses setiap $t_{b}$ detik). Laju alir massa aliran masukan diskalakan dengan $Q_{eff}/Q_{in}$ sehingga masukan rata-rata siklus sesuai dengan $Q_{eff}$ ; peringatan dikeluarkan jika $Q_{in}$ dari aliran hulu berbeda dari $V/t_{b}$ lebih dari 5%.

- **Fed-Batch**: representasi keadaan tunak rata-rata siklus yang sama seperti Batch pada model yang disederhanakan ini: reaktor menerima substrat secara kontinu, terisi sampai volume kerja $V$ selama $t_{b}$ , dan dikosongkan di akhir. Laju alir ekuivalen yang dilihat flowsheet kembali $Q_{eff}=V/t_{b}$ . Penanganan rigorus pengisian volume (dengan konsentrasi yang terencerkan) belum diimplementasikan.

###### Model Kinetika {#model-kinetika-.unnumbered}

Laju pertumbuhan spesifik $\mu$ (1/jam) dapat dijelaskan oleh salah satu ekspresi berikut:

- **Monod**: $\mu=\mu_{max}\,S/(K_{s}+S)$ .

- **Contois**: $\mu=\mu_{max}\,S/(K_{s}\,X+S)$ , dengan konstanta saturasi diskalakan menurut konsentrasi biomassa; berguna untuk kultur padat.

- **Moser**: $\mu=\mu_{max}\,S^{n}/(K_{s}+S^{n})$ , generalisasi Monod dengan eksponen $n$ .

- **Haldane**: $\mu=\mu_{max}\,S/(K_{s}+S+S^{2}/K_{i})$ , yang mencakup inhibisi substrat melalui $K_{i}$ .

- **Skrip Pengguna** (*User Script*): mengevaluasi skrip IronPython pada setiap langkah integrasi; skrip menerima $X$ , $S$ , $P$ , $T$ , $p$ saat ini dan harus mengembalikan laju pertumbuhan spesifik $\mu$ (1/s). Hal ini memungkinkan model sembarang (Luedeking–Piret, Andrews, pembatasan multisubstrat, dan seterusnya). Variabel Python berikut tersedia di dalam lingkup skrip:

- `S`: konsentrasi substrat (g/L)

- `X`: konsentrasi biomassa (g/L)

- `Px`: konsentrasi produk (g/L)

- `T`: temperatur (K)

- `P`: tekanan (Pa)

- `mu_max`: laju pertumbuhan spesifik maksimum (1/s)

- `Ks`: konstanta saturasi (g/L)

- `Ki`: konstanta inhibisi (g/L)

- `reactor`: referensi ke objek Bioreaktor

- `Flowsheet`: referensi ke objek flowsheet

Skrip harus mengatur variabel`mu` ke laju pertumbuhan spesifik yang dihitung dalam satuan 1/s.

###### Neraca Massa {#neraca-massa-2-.unnumbered}

Model tak terstruktur mengintegrasikan sistem PDB berikut:



\[
\begin{align*}
\frac{dX}{dt} & =\mu X-k_{d}X-\frac{F_{out}}{V}X\\
\frac{dS}{dt} & =-\frac{\mu X}{Y_{x/s}}-m_{s}X+\frac{F_{in}}{V}\bigl(S_{in}-S\bigr)\\
\frac{dP}{dt} & =Y_{p/s}\frac{\mu X}{Y_{x/s}}-\frac{F_{out}}{V}P
\end{align*}
\]


dengan $X$ , $S$ , dan $P$ adalah konsentrasi biomassa, substrat, dan produk (g/L), $Y_{x/s}$ dan $Y_{p/s}$ adalah koefisien perolehan (g/g), $m_{s}$ adalah koefisien pemeliharaan (g/g/jam), $k_{d}$ adalah laju kematian endogen (1/jam), dan $V$ adalah volume kerja (m $^{3}$ ).

###### Operasi Aerobik dan Pertukaran Gas {#operasi-aerobik-dan-pertukaran-gas-.unnumbered}

Ketika opsi **Aerobik** (*Aerobic*) diaktifkan, Bioreaktor secara otomatis menutup neraca unsur (C/H/O/N) stoikiometri pertumbuhan menggunakan rumus senyawa biomassa, substrat, oksigen, karbon dioksida, sumber nitrogen, dan air yang ditetapkan. Reaksi pertumbuhan dituliskan dalam bentuk umum



\[
\mathrm{Substrate}+a\,\mathrm{O_{2}}+b\,\mathrm{NH_{3}}\;\longrightarrow\;Y_{x/s}\,\mathrm{Biomass}+Y_{p/s}\,\mathrm{Product}+c\,\mathrm{CO_{2}}+d\,\mathrm{H_{2}O}
\]


dan koefisien $a$ , $b$ , $c$ , $d$ diselesaikan dari empat neraca unsur. Dari sini, model melaporkan:

- **Laju Pengambilan Oksigen (OUR)**, g O $_{2}$ /L/jam

- **Laju Pelepasan Karbon Dioksida (CER)**, g CO $_{2}$ /L/jam

- **Kuosien Respirasi** $RQ=CER/OUR$ (mol/mol)

Koefisien perpindahan oksigen volumetrik $k_{L}a$ (1/jam) digunakan untuk memeriksa bahwa OUR yang ditentukan dapat dipertahankan pada saturasi oksigen terlarut yang diasumsikan; jika tidak, laju pertumbuhan dibatasi oleh perpindahan oksigen maksimum.

###### Operasi Anaerobik {#operasi-anaerobik-.unnumbered}

Ketika opsi **Aerobik** dinonaktifkan, konsumsi oksigen dipaksa menjadi nol dan neraca unsur diselesaikan dalam bentuk fermentatif: dengan $a=0$ , neraca oksigen tertutup melalui koefisien air $d$ , yang dapat menjadi negatif ketika substrat lebih teroksidasi daripada yang diperlukan untuk menghasilkan CO $_{2}$ , biomassa, dan produk yang diasumsikan (yaitu air terkonsumsi bersih, gaya Buswell). Neraca hidrogen tidak lagi diberlakukan secara ketat, karena hidrogen meninggalkan reaktor secara implisit sebagai produk tereduksi yang tidak dimodelkan (H $_{2}$ , asam lemak volatil, alkohol); agar neraca tetap tertutup, pengguna sebaiknya mengonfigurasi senyawa **Produk** dan perolehan **Y $_{p/s}$** secara konsisten dengan fermentasi yang dimaksudkan (misalnya etanol dengan Y $_{p/s}\approx0.51$ g/g untuk glukosa). Pada mode anaerobik, suku kalor metabolik diatur menjadi nol, karena sebagian besar entalpi pembakaran dibawa keluar oleh produk tereduksi.

###### Aliran Keluaran {#aliran-keluaran-.unnumbered}

Bioreaktor menyediakan dua keluaran material:

- **Keluaran Kaldu** (port 0, lateral): membawa fasa cair curah: substrat residu, biomassa, produk, air, dan sumber nitrogen terlarut.

- **Keluaran Gas Buang** (port 1, atas): membawa spesies volatil: CO $_{2}$ yang dihasilkan secara metabolik dan, pada mode aerobik, oksigen yang tidak terkonsumsi. Port gas buang bersifat opsional; jika tidak ada aliran yang dihubungkan, komponen-komponen ini tetap berada di kamus kaldu tetapi tidak ditulis ke hilir.

###### Neraca Termal (*Thermal Balance*) {#neraca-termal-thermal-balance-.unnumbered}

Fermentasi bersifat eksotermik: pada kultur aerobik, pelepasan kalor metabolik berkaitan erat dengan laju pengambilan oksigen (OUR). Bioreaktor memperkirakan kalor metabolik dari korelasi Cooney-Wang-Mateles,



\[
\dot{Q}_{met}=\Delta H_{O_{2}}\cdot\dot{n}_{O_{2},\,consumed}\quad\mathrm{with}\quad\Delta H_{O_{2}}\approx460\;\mathrm{kJ/mol\,O_{2}}
\]


dengan $\dot{n}_{O_{2}}$ adalah laju pengambilan oksigen molar yang diperoleh dari langkah neraca unsur. Kalor jenis per mol O $_{2}$ merupakan masukan pengguna (default 460 kJ/mol). Untuk kultur anaerobik, suku kalor metabolik diatur menjadi nol, karena sebagian besar entalpi pembakaran meninggalkan reaktor sebagai produk tereduksi (etanol, laktat, dan seterusnya).

Tiga mode termal tersedia melalui parameter **Mode Termal** (*Thermal Mode*):

- **Isotermal** (*Isothermal*): temperatur kaldu dijaga pada temperatur masuk dan beban bersih yang diperlukan dilaporkan sebagai pendinginan ( $\dot{Q}_{duty}$ negatif). Ini adalah default dan mode operasi industri yang paling umum.

- **Adiabatik** (*Adiabatic*): tidak ada beban eksternal yang diterapkan; kalor metabolik menaikkan temperatur keluaran menurut $\Delta T=\dot{Q}_{met}/(\dot{m}\,c_{p})$ untuk operasi kontinu, atau $\Delta T=\dot{Q}_{met}\tau/(m_{holdup}\,c_{p})$ untuk batch / fed-batch.

- **Suhu Keluaran Ditentukan** (*Defined Outlet Temperature*): pengguna menetapkan temperatur keluaran dan Bioreaktor menghitung mundur beban panas bersih dari neraca entalpi $\dot{m}\,c_{p}(T_{out}-T_{in})=\dot{Q}_{met}+\dot{Q}_{duty}$ .

Pada semua mode, $\dot{Q}_{duty}$ yang dihitung (kW, positif = pemanasan, negatif = pendinginan) diterbitkan melalui aliran energi **Beban Panas** (*Heat Duty*) yang terpasang.

###### Senyawa dan Pembuat Senyawa Biomassa {#senyawa-dan-pembuat-senyawa-biomassa-.unnumbered}

Biomassa diperlakukan sebagai senyawa DWSIM biasa dengan rumus unsur yang ditentukan pengguna (biasanya C $_{a}$ H $_{b}$ O $_{c}$ N $_{d}$ , misalnya CH $_{1.8}$ O $_{0.5}$ N $_{0.2}$ untuk sel kering yang representatif). Sebuah formulir bantu,*Pembuat Senyawa Biomassa* (*Biomass Compound Creator*), disediakan di bawah alat basis data senyawa: pengguna memasukkan rumus, bobot molekul-C, dan beberapa default kinetik, dan alat tersebut menghasilkan definisi senyawa JSON (termasuk perkiraan panas pembentukan gaya Heijnen). Senyawa yang dihasilkan mempertahankan temperatur kritis 8000 K, sehingga tidak pernah menguap, dan mengambil tekanan kritisnya dari volume molar pada massa jenis cair 1100 kg/m $^{3}$ , yang memberikan persamaan keadaan kubik (Peng-Robinson, SRK) kovolume sebesar ukuran molekul. Slurry yang membawa senyawa semacam itu kemudian tetap cair dengan paket-paket tersebut.

Basis data kecil mikroorganisme umum disertakan bersama DWSIM dan dapat ditambahkan ke simulasi seperti senyawa biasa:*Escherichia coli*, *Saccharomyces cerevisiae* (ragi roti), *Pichia pastoris* (Komagataella phaffii), *CHO* (sel mamalia), *Microalgae* fotosintetik generik, *Activated Sludge* kultur campuran, dan penampung *Biomass* generik (CH $_{1.8}$ O $_{0.5}$ N $_{0.2}$ ).

###### Port {#port-3-.unnumbered}

Bioreaktor menyediakan dua aliran masukan dan dua aliran keluaran:

- **Masukan (Umpan)**: umpan cair (substrat, inokulum, nutrisi, air).

- **Masukan Gas Sparger (Opsional)**: umpan gas (biasanya udara) untuk kultur aerobik; menyuplai O $_{2}$ dan membawa pergi CO $_{2}$ .

- **Keluaran Kaldu**: keluaran cair yang berisi substrat residu, biomassa, dan produk.

- **Keluaran Gas Buang**: keluaran gas yang membawa CO $_{2}$ , O $_{2}$ yang tidak bereaksi, dan uap air.

- **Beban Panas** (aliran energi): menerbitkan beban termal bersih $\dot{Q}_{duty}$ (kW, positif = pemanasan, negatif = pendinginan) yang diperlukan untuk memenuhi mode termal yang dipilih.

###### Parameter Masukan (*Input Parameters*) {#parameter-masukan-input-parameters-4-.unnumbered}

Editor disusun dalam empat tab (Koneksi, Parameter, Hasil, Anotasi). Parameter masukan adalah:

- **Umum**: Paket Properti, Mode Operasi, Model Kinetika, opsi Aerobik, Volume Kerja, Durasi Batch.

- **Peran Senyawa**: senyawa Biomassa, Substrat, Produk, Oksigen, CO $_{2}$ , Sumber-N, dan Air.

- **Kinetika**: $\mu_{max}$ (1/jam), $K_{s}$ (g/L), $K_{i}$ (g/L, Haldane), eksponen Moser $n$ .

- **Stoikiometri / Perolehan**: $Y_{x/s}$ (g/g), $Y_{p/s}$ (g/g), pemeliharaan $m_{s}$ (g/g/jam), laju kematian $k_{d}$ (1/jam).

- **Perpindahan Oksigen**: $k_{L}a$ (1/jam).

- **Neraca Termal**: Mode Termal (Isotermal / Adiabatik / DefinedOutletTemperature), Panas per mol O $_{2}$ (J/mol, default Cooney 460 000), Set Point Suhu Keluaran (K, hanya digunakan ketika Mode Termal = DefinedOutletTemperature).

- **Skrip Kinetika Pengguna**: skrip flowsheet yang dievaluasi ketika Model Kinetika diatur ke UserScript.

###### Hasil {#hasil-9-.unnumbered}

Tab Hasil melaporkan, setelah perhitungan:

- Konsentrasi biomassa, substrat, dan produk keluaran (g/L).

- Laju pertumbuhan spesifik rata-rata $\mu$ (1/jam).

- Laju pengambilan oksigen dan pelepasan CO $_{2}$ (g/L/jam) serta kuosien respirasi.

- Pelepasan kalor metabolik $\dot{Q}_{met}$ (kW) yang diperkirakan dari korelasi Cooney.

- Beban panas bersih $\dot{Q}_{duty}$ (kW, positif = pemanasan, negatif = pendinginan) yang diterbitkan ke aliran energi Beban Panas.

- Temperatur keluaran (K): sama dengan temperatur masuk pada mode Isotermal, diselesaikan dari neraca entalpi pada mode Adiabatik, atau sama dengan set point pengguna pada mode Suhu Keluaran Ditentukan.

###### Catatan Praktis {#catatan-praktis-1-.unnumbered}

- Berikan himpunan peran senyawa yang konsisten: setidaknya senyawa Biomassa dan Substrat harus ditetapkan; Oksigen, CO $_{2}$ , sumber-N, dan Air hanya diperlukan ketika **Aerobik** diaktifkan.

- Untuk mode Batch dan Fed-Batch, Durasi Batch $t_{b}$ menentukan interval integrasi sekaligus periode siklus representasi keadaan tunak ekuivalen: laju alir volumetrik ekuivalen yang dipertukarkan dengan flowsheet adalah $Q_{eff}=V/t_{b}$ . Agar neraca massa flowsheet tetap tertutup, atur laju alir volumetrik aliran hulu sehingga $Q_{in}\approx V/t_{b}$ (peringatan dikeluarkan jika tidak). Durasi yang lebih pendek dengan toleransi yang lebih ketat meningkatkan akurasi di sekitar fasa pertumbuhan eksponensial.

- Ketika menggunakan model kinetika UserScript, buatlah skrip tetap pendek dan bebas efek samping: skrip dipanggil pada setiap langkah integrasi.

- Jika neraca unsur tidak dapat ditutup (misalnya peran senyawa yang diperlukan hilang atau rumusnya tidak lengkap), Bioreaktor beralih ke neraca kinetik murni tanpa melaporkan OUR, CER, dan RQ.

###### Lintasan Dinamis dan Grafik {#lintasan-dinamis-dan-grafik-.unnumbered}

Setiap perhitungan Bioreaktor sekarang merekam lintasan internal lengkap integrator forward-Euler dalam objek transien`LastTrajectory`. Untuk mode kinetika pertumbuhan (Monod, Contois, Moser, Haldane), deret yang disimpan adalah X(t), S(t), P(t), laju pertumbuhan spesifik μ(t), laju spesifik substrat dan produk q $_{S}$ / q $_{P}$ , serta fluks metabolik OUR, CER, dan RQ. Untuk mode Hidrolisis Enzimatik (*Enzymatic Hydrolysis*), deret tersebut mengikuti konsentrasi Selulosa, Hemiselulosa, Glukosa, dan Xilosa terhadap waktu. Dua tombol baru di bagian bawah tab Parameter membuka hasilnya: **Results & Charts…** meluncurkan dialog modal OxyPlot dengan tab Pertumbuhan, Laju Spesifik, Fluks Metabolik (atau Hidrolisis), tab Kustom untuk memilih dan memplot, serta kisi Tabel Data (*Data Table*); bilah alatnya mengekspor CSV, PNG (1600×900) grafik saat ini, dan Salin-CSV-ke-Papan-Klip. **Ekspor Deret Waktu…** (*Export Time Series*) adalah pintasan CSV sekali klik. Lintasan dibatasi pada 2000 sampel dengan penggandaan interval geometris dan ditandai` XmlIgnore` /`JsonIgnore` sehingga diisi ulang pada setiap Calculate dan tidak pernah disimpan ke berkas flowsheet.

#### Reaktor Pirolisis Cepat CFB (*CFB Fast Pyrolysis*)

###### Ikhtisar {#ikhtisar-27-.unnumbered}

Reaktor Pirolisis Cepat Circulating Fluidized Bed (CFB) memodelkan reaktor riser encer untuk konversi termokimia cepat biomassa lignoselulosa kering menjadi bio-oil, gas tak terkondensasi, dan arang. Pasir sirkulasi panas (biasanya silika atau olivin) menyediakan kalor pirolisis endotermik; pasir dikembalikan pada temperatur tetap yang ditentukan pengguna (mode eksternal) atau dipanaskan ulang dengan membakar arang yang dihasilkan di regenerator terkopel (mode pembakar arang internal). Blok ini dimaksudkan sebagai pengganti langsung kotak hitam kesetimbangan gaya Aspen/CHEMCAD yang tidak dapat menyelesaikan profil temperatur aksial, waktu tinggal, atau perolehan.

###### Skema kinetika {#skema-kinetika-.unnumbered}

Reaktor menggunakan versi tereduksi dari skema pirolisis lignoselulosa multilangkah Ranzi dkk.. Selulosa, hemiselulosa, dan lignin masing-masing mula-mula teraktivasi menjadi padatan antara (CELLA, HCEA, LIGA) lalu terurai sepanjang cabang paralel menjadi uap primer (kumpulan bio-oil), gas tak terkondensasi, dan arang, dengan langkah perengkahan uap sekunder BIO_OIL $\rightarrow$ GAS yang menjadi signifikan untuk waktu tinggal uap di atas 2 s. Setiap langkah elementer berorde pertama terhadap fraksi massa padatan atau uap yang bersangkutan dan mengikuti bentuk Arrhenius $k=A\exp(-E_{a}/RT)$ . Faktor pra-eksponensial dan energi aktivasi default mereproduksi rentang perolehan bio-oil 65–75 wt % yang dilaporkan untuk pinus dan kayu keras pada 773–823 K dan waktu tinggal uap di bawah 2 s, serta kembali secara mulus ke perilaku tiga-kumpulan Shafizadeh klasik ketika laju aktivasi spesies antara besar. Properti arang menggunakan korelasi Debiagi dkk..

###### Hidrodinamika dan neraca energi {#hidrodinamika-dan-neraca-energi-.unnumbered}

Riser didiskretisasi menjadi*NumAxialCells* (default 50) sel PFR satu dimensi dengan panjang $\Delta z=H/N$ . Setiap sel diselesaikan dengan sub-stepper RK2 untuk neraca massa spesies terkopel dan neraca energi sel demi sel antara padatan (biomassa + antara + arang) dan gas pembawa yang terangkat plus pasir. Hold-up padatan diambil sebagai nilai riser encer yang ditetapkan pengguna (default 0.05, pasir Geldart-A). Aliran pasir panas masuk pada*SandInletTemperature_K* dengan rasio massa pasir-terhadap-biomassa*SandToBiomassRatio* (default 15 kg/kg) dan didinginkan secara adiabatik (dikurangi*HeatLossFraction*) saat menyuplai endoterm $\Delta H_{pyr}\approx250$ kJ/kg. Kecepatan gas per sel diperbesar dengan akumulasi uap yang dihasilkan di hulu, sehingga waktu tinggal uap efektif yang dilaporkan di keluaran mengoreksi dirinya sendiri terhadap pertambahan massa dari devolatilisasi primer.

###### Pembakar arang internal opsional {#pembakar-arang-internal-opsional-.unnumbered}

Ketika*SandMode = InternalCharCombustor*, reaktor mengiterasikan rasio pasir-terhadap-biomassa (dimulai dari tebakan awal yang diberikan pengguna) sampai beban pembakar arang sesuai dengan endoterm riser bersih dalam 0.5 %. Pembakar dirancang secara stoikiometris pada arang yang dihasilkan (diasumsikan karbon murni), dengan*CharCombustorExcessAir* yang ditetapkan pengguna (default 20 %) dan fraksi kehilangan kalor yang kecil; temperatur gas buang adiabatik dan laju alir massa udara dilaporkan di tab Hasil dan diekspor ke konektor keluaran gas buang jika ada. Pada mode ini, konektor energi membawa beban nol (sistem bersifat autotermal); mode eksternal melaporkan beban pirolisis bersih pada konektor energi seperti pada konfigurasi hamparan terpanaskan klasik.

###### Lintasan aksial, grafik, dan ekspor {#lintasan-aksial-grafik-dan-ekspor-.unnumbered}

Setiap Calculate merekam profil aksial lengkap, temperatur $T(z)$ , waktu tinggal uap kumulatif $\tau(z)$ , kecepatan padatan dan gas, hold-up padatan, dan lintasan fraksi massa 9 spesies (CELL, CELLA, HCE, HCEA, LIG, LIGA, CHAR, BIO_OIL, GAS), dalam properti transien`LastTrajectory` bertipe`CFBPyrolysisTrajectoryResult`. Tab Parameter pada editor menyediakan dua tombol:*Results“ Charts…* membuka dialog multitab berbasis OxyPlot (Temperatur, Spesies, Hidrodinamika, Waktu Tinggal Uap, Ringkasan, Kustom, Tabel Data (*Data Table*)) dengan ekspor PNG pada 1600×900 dan ekspor CSV untuk profil lengkap beserta ringkasan keluaran;*Ekspor Deret Waktu…* (*Export Time Series*) adalah pintasan CSV sekali klik. Lintasan ditandai`XmlIgnore` /`JsonIgnore` dan diisi ulang pada setiap Calculate (tidak disimpan ke berkas flowsheet).

#### Digester Anaerobik (*Anaerobic Digester*)

###### Ikhtisar {#ikhtisar-28-.unnumbered}

Digester Anaerobik mengubah satu senyawa Substrat Organik yang dipilih pengguna menjadi biogas (CH $_{4}$ + CO $_{2}$ ) ditambah biomassa lumpur, menggunakan stoikiometri tipe Buswell yang digerakkan oleh rumus unsur substrat dan diskalakan oleh efisiensi penyisihan COD yang ditentukan pengguna. Model ini merupakan representasi kotak hitam Tier-A yang sesuai untuk neraca massa dan energi tingkat flowsheet serta estimasi perolehan biogas.

###### Stoikiometri dan Neraca COD {#stoikiometri-dan-neraca-cod-.unnumbered}

Untuk substrat C $_{a}$ H $_{b}$ O $_{c}$ N $_{d}$ , persamaan Buswell memberikan



\[
C_{a}H_{b}O_{c}N_{d}S_{e}+\bigl(a-\tfrac{b}{4}-\tfrac{c}{2}+\tfrac{3d}{4}+\tfrac{e}{2}\bigr)\,H_{2}O\;\longrightarrow\;\bigl(\tfrac{a}{2}-\tfrac{b}{8}+\tfrac{c}{4}+\tfrac{3d}{8}+\tfrac{e}{4}\bigr)\,CO_{2}+\bigl(\tfrac{a}{2}+\tfrac{b}{8}-\tfrac{c}{4}-\tfrac{3d}{8}-\tfrac{e}{4}\bigr)\,CH_{4}+d\,NH_{3}+e\,H_{2}S
\]


COD teoretis substrat dihitung dari rumusnya dan digunakan untuk menskalakan ekstensi reaksi: COD yang disisihkan sebenarnya = COD umpan × **CODRemovalEfficiency**. Sebagian COD yang disisihkan dialokasikan untuk sintesis biomassa melalui parameter **Biomass Yield on COD** (≈ 1.42 g COD per g VSS); sisanya menggerakkan produksi biogas. Pengguna dapat menimpa fraksi mol CH $_{4}$ dalam biogas (jika tidak, mengikuti pembagian Buswell).

Sulfur yang terikat dalam rumus substrat tidak memerlukan penanganan terpisah di sini: Buswell melepaskannya sebagai H $_{2}$ S dan suku $-e/4$ pada koefisien CH $_{4}$ adalah metana yang menjadi harganya. Sulfat, yang bukan bagian dari molekul, ditangani oleh neraca sulfur di bawah.

###### Port {#port-4-.unnumbered}

- **Umpan (masukan)**: air limbah organik, lumpur, atau slurry residu pertanian.

- **Efluen (keluaran)**: cairan terstabilisasi dengan COD residu, NH $_{3}$ , dan biomassa (lumpur).

- **Biogas (keluaran)**: campuran CH $_{4}$ / CO $_{2}$ , ditambah H $_{2}$ S jika umpan membawa sulfur (lihat Neraca Sulfur di bawah), ditambah gas terlarut apa pun yang terbawa dari umpan. Dengan Saturate Biogas with Water diaktifkan, biogas juga membawa uap air sampai titik embunnya pada temperatur keluaran.

- **Beban Panas (aliran energi)**: beban termal bersih yang diperlukan untuk mempertahankan Mode Termal yang dipilih.

###### Parameter Masukan (*Input Parameters*) {#parameter-masukan-input-parameters-5-.unnumbered}

- **Umum**: Volume Kerja, HRT.

- **Peran Senyawa**: Substrat Organik, Metana, CO $_{2}$ , Air, NH $_{3}$ , Biomassa (lumpur), H $_{2}$ S. Yang terakhir bersifat opsional: tanpa senyawa ini neraca sulfur tetap berjalan dan melaporkan, tetapi H $_{2}$ S tidak ditulis ke aliran keluaran. ADM1-S menambahkan satu peran opsional lagi, pembawa sulfat, yang membawa sulfat yang tidak direspirasi oleh pereduksi keluar bersama efluen; asam sulfat atau garam sulfat apa pun dapat digunakan, karena sulfur dikonversi melalui rumus unsur senyawa itu sendiri.

- **Parameter Digester**: COD Removal Efficiency (0–1), Biomass Yield on COD (g VSS / g COD), Methane Mole Fraction Override.

- **Neraca Termal**: Mode Termal, Heat per g COD Removed (J/g, default -500), Saturate Biogas with Water (nonaktif secara default). Pencernaan anaerobik hampir termonetral: kalor yang dilepaskan adalah kalor pembakaran substrat dikurangi kalor pembakaran metana yang terbentuk, sekitar -700 J/g COD untuk karbohidrat dan mendekati nol, atau sedikit endotermik, untuk asam lemak, lipid, dan protein; -200 sampai -800 J/g COD mencakup sebagian besar umpan. Ketika diaktifkan, air berpindah dari efluen ke biogas sampai gas mencapai titik embunnya pada temperatur dan tekanan keluaran; titik embun berasal dari flash biogas kering dengan air berlebih dalam paket properti reaktor. Kalor penguapan air tersebut ditambahkan ke beban panas, atau, pada mode adiabatik, menurunkan temperatur keluaran. Aktifkan opsi ini ketika unit di hilir (desulfurisasi, penampung gas, kompresi) harus melihat beban air biogas yang sebenarnya; jika nonaktif, biogas keluar dalam keadaan kering, seperti pada versi sebelumnya.

###### Neraca Sulfur (*Sulfur Balance*) {#neraca-sulfur-sulfur-balance-.unnumbered}

ADM1 standar (Batstone dkk. 2002) tidak mencakup reduksi sulfat, sehingga tidak satu pun dari keempat model melacak sulfur dengan sendirinya. DWSIM menambahkan neraca sulfur di atasnya, tersedia pada keempatnya: Anda menyatakan sulfur yang masuk ke digester, dan model memineralisasinya menjadi sulfida serta membaginya antara biogas (sebagai H $_{2}$ S) dan efluen. Hal ini penting untuk biogas karena H $_{2}$ S menentukan ukuran tahap desulfurisasi primer sebelum peningkatan mutu apa pun, dan substrat seperti slurry babi membawa banyak sulfur.

Sulfat dan sulfur organik dinyatakan secara terpisah karena keduanya berperilaku berbeda, dan perbedaan itulah intinya:

- **Sulfur sulfat** tidak membawa COD sendiri. Mereduksinya menjadi sulfida memerlukan delapan elektron per sulfur, 64 kg COD per kmol S, atau 2 g COD per g S, yang diambil dari kumpulan yang sama yang seharusnya menghasilkan metana. Perkirakan adanya kehilangan CH $_{4}$ yang nyata.

- **Sulfur organik** sudah dalam keadaan tereduksi di dalam molekul substrat. Memineralisasinya bukan langkah redoks, sehingga menghasilkan H $_{2}$ S tanpa mengorbankan metana.

- **Masukan**: Influent Sulfate Sulfur (mg S/L, sebagai S bukan sebagai SO $_{4}$ ), Substrate Organic Sulfur (g S/kg substrat), Assumed pH for Sulfide Speciation, dan peran senyawa H $_{2}$ S.

Biarkan Substrate Organic Sulfur pada $-1$ agar dibaca dari rumus unsur senyawa substrat, yang menjaganya tetap konsisten dengan COD teoretis; atur ke suatu nilai hanya untuk menyatakan sulfur yang tidak ada dalam rumus. Hanya H $_{2}$ S tak terdisosiasi yang volatil, dan pK $_{a1}$ -nya sekitar 7 tepat berada dalam rentang operasi, sehingga pembagian gas/cair sangat bergantung pada pH: Assumed pH digunakan oleh BlackBox dan ADM1-Lite, yang tidak memiliki pH mekanistik, sedangkan ADM1-Full dan ADM1-S mengabaikannya dan menggunakan pH neraca muatan mereka sendiri.

Sulfida yang sudah terlarut dalam umpan bergabung dalam kumpulan yang sama dan tidak melewatinya begitu saja. Pada BlackBox, ADM1-Lite, dan ADM1-Full, neraca ini bersifat stoikiometris: perhitungan elektronnya benar, tetapi setiap sulfat yang diumpankan dianggap tereduksi dan tidak ada dinamika populasi di baliknya. Persaingan kinetik antara bakteri pereduksi sulfat dan metanogen untuk hidrogen dan asetat adalah pokok bahasan model keempat, ADM1-S, yang dijelaskan di akhir bagian ini.

###### Hasil {#hasil-10-.unnumbered}

- COD umpan, COD yang disisihkan, substrat yang terkonsumsi, laju alir molar biogas, laju alir massa CH $_{4}$ dan CO $_{2}$ , fraksi mol CH $_{4}$ , perolehan CH $_{4}$ spesifik (Nm³/kg COD), produksi lumpur, kalor metabolik, beban panas bersih, temperatur keluaran.

- Sulfur: H $_{2}$ S dalam Biogas (ppmv, basis kering, angka yang menentukan ukuran tahap desulfurisasi), laju alir massa H $_{2}$ S, dan Sulfida Terlarut dalam efluen (kg S/m³).

###### Catatan Praktis {#catatan-praktis-2-.unnumbered}

- AD mesofilik tipikal berjalan pada 35 °C dengan CODRemovalEfficiency 0.75–0.90 dan BiomassYield_gVSS 0.04–0.10. Operasi termofilik (55 °C) memberikan penyisihan lebih tinggi tetapi memerlukan Beban Panas yang signifikan.

###### Model ADM1-Lite (ADM1 tereduksi) {#model-adm1-lite-adm1-tereduksi-.unnumbered}

Mode fidelitas kedua (**Digester Model = ADM1Lite**) menggantikan stoikiometri kotak hitam Buswell dengan versi tereduksi dari Anaerobic Digestion Model No. 1 IWA. Model tereduksi ini melacak empat substrat terlarut terkumpul (gula S $_{s}$ , asam lemak volatil S $_{VFA}$ , asetat S $_{Ac}$ , dan hidrogen S $_{H_{2}}$ ) dan empat populasi mikroba (hidrolisis/asidogen X $_{hyd}$ , asetogen X $_{ace}$ , metanogen asetoklastik X $_{am}$ , metanogen hidrogenotrofik X $_{hm}$ ). Kinetika Monod menggerakkan setiap langkah pengambilan, dengan inhibisi H $_{2}$ nonkompetitif pada asetogenesis:



\[
\rho_{j}=k_{m,j}\,\frac{S_{j}}{K_{S,j}+S_{j}}\,X_{j}\,I_{H_{2}},\qquad I_{H_{2}}=\frac{1}{1+S_{H_{2}}/K_{I,H_{2}}}
\]


Biomassa tumbuh dengan perolehan Y $_{j}$ pada setiap substrat dan meluruh berorde pertama (k $_{dec}$ ). Sistem diintegrasikan selama 10× HRT (kontinu) atau BatchDuration (batch) melalui stepper forward-Euler (20 000 langkah) sampai diperoleh komposisi keluaran kuasi-tunak; pembentukan CH $_{4}$ dan CO $_{2}$ kemudian dihitung dari neraca COD (4 g COD / g CH $_{4}$ ). Perkiraan pH kasar disediakan, berdasarkan konsentrasi VFA terakumulasi.

###### Masukan ADM1-Lite {#masukan-adm1-lite-.unnumbered}

- **Keadaan awal (8)**: S $_{s,0}$ , S $_{VFA,0}$ , S $_{Ac,0}$ , S $_{H_{2},0}$ , X $_{hyd,0}$ , X $_{ace,0}$ , X $_{am,0}$ , X $_{hm,0}$ (semuanya dalam g COD / L atau g VSS / L).

- **Kinetika (15)**: k $_{hyd}$ , k $_{m,su}$ / K $_{S,su}$ / Y $_{su}$ , k $_{m,vfa}$ / K $_{S,vfa}$ / Y $_{ace}$ , K $_{I,H_{2}}$ , k $_{m,ac}$ / K $_{S,ac}$ / Y $_{am}$ , k $_{m,h_{2}}$ / K $_{S,h_{2}}$ / Y $_{hm}$ , k $_{dec}$ . Default mengikuti nilai parameter mesofilik Batstone.

###### Hasil ADM1-Lite {#hasil-adm1-lite-.unnumbered}

- S $_{s}$ , S $_{VFA}$ , S $_{Ac}$ , S $_{H_{2}}$ , X $_{hyd}$ , X $_{ace}$ , X $_{am}$ , X $_{hm}$ akhir; perkiraan pH kasar. Laju alir massa biogas, neraca COD, dan perpipaan termal dibagi bersama dengan jalur BlackBox.

###### Model ADM1-Full (Batstone 2002 / BSM2) {#model-adm1-full-batstone-2002-bsm2-.unnumbered}

Mode fidelitas ketiga (**Digester Model = ADM1Full**) mengaktifkan Anaerobic Digestion Model No. 1 IWA lengkap sebagaimana dispesifikasikan oleh Batstone dkk. dan diimplementasikan menurut Rosen & Jeppsson untuk tolok ukur IWA BSM2. Jalur ADM1-Full mengintegrasikan 31 variabel keadaan dinamis: 12 spesies terlarut (monosakarida, asam amino, LCFA, valerat, butirat, propionat, asetat, H $_{2}$ terlarut, CH $_{4}$ terlarut, C anorganik, N anorganik, inert terlarut), 12 partikulat (komposit, karbohidrat, protein, lipid, tujuh populasi biomassa, inert partikulat), 2 pengganti ion (S $_{cat}$ , S $_{an}$ ), 4 spesies fasa gas (H $_{2}$ , CH $_{4}$ , CO $_{2}$ , H $_{2}$ S), dan sulfida anorganik terlarut. Dua yang terakhir adalah ekstensi sulfur, yang tereduksi tepat menjadi ADM1 standar ketika tidak ada sulfur yang dinyatakan; vektor keadaan membawa lima lagi (sulfat terlarut dan empat populasi pereduksi sulfat) yang hanya digerakkan oleh ADM1-S. Integrasi berjalan dengan 19 proses biokimia, selubung pH Hill pada tiga kelompok asidogen/asetoklas/hidrogenotrof, inhibisi NH $_{3}$ bebas dan H $_{2}$ , serta perpindahan gas-cair dengan konstanta Henry per spesies. Karbon dan nitrogen anorganik ditutup atas seluruh 19 proses dari kandungan karbon dan nitrogen setiap komponen, sehingga CO $_{2}$ dalam biogas adalah karbon yang benar-benar dilepaskan reaksi dan amonia meningkat ketika lisis sel mengembalikannya. pH neraca muatan aljabar diselesaikan dengan Newton-Raphson (dengan cadangan bisection) pada setiap tahap PDB, dan konstanta asam-basa serta Henry dikoreksi dari acuan 25 °C ke temperatur reaktor melalui van’t Hoff, sehingga mengatur temperatur operasi menggeser seluruh kimia bersamanya.

pH neraca muatan itulah yang menjadi sasaran masukan Feed Alkalinity (eq/L). Nilainya adalah kation mineral kuat yang dibawa cairan umpan (kalium, natrium, kalsium, magnesium) di luar amonia dan bikarbonat, bukan alkalinitas total yang dilaporkan oleh titrasi. Alkalinitas hasil titrasi suatu slurry sudah menghitung bikarbonat dan amonia, dan model menghasilkan keduanya sendiri dari karbon dan nitrogen substrat, sehingga memasukkan angka hasil titrasi menghitung keduanya dua kali dan mendorong pH jauh terlalu tinggi (supernatan pupuk kandang sebesar 457 meq/L, jika dimasukkan apa adanya, membawa digester ke pH 12). Atur Feed Alkalinity melalui kalibrasi: naikkan sampai pH yang dilaporkan digester sesuai dengan pH yang diukur pada substrat atau digestat, yang untuk digester sehat berada di dekat 7. Untuk substrat kaya amonia seperti slurry babi, nilai terkalibrasi merupakan fraksi kecil dari alkalinitas hasil titrasi, karena sebagian besar alkalinitas hasil titrasi tersebut adalah amonia yang sudah diperhitungkan model.

Sistem dimajukan dengan integrator adaptif RK45 tertanam Cash-Karp. H $_{2}$ terlarut tidak diintegrasikan tetapi diselesaikan dari neraca massanya sendiri pada setiap tahap (bentuk DAE Rosen & Jeppsson): nilainya berada di dekat $2.5\times10^{-7}$ kg COD/m³ terhadap setengah-saturasi $7\times10^{-6}$ , yang memberikan konstanta waktu sepersekian detik dalam model yang waktu retensinya berminggu-minggu, dan metode eksplisit harus menyelesaikan mode tercepat yang diberikan padanya. Mengintegrasikannya secara langsung mengunci langkah pada sekitar $2\times10^{-6}$ d dan perhitungan tidak pernah selesai.

Hasil lintasan membawa informasi apakah perhitungan konvergen, waktu yang benar-benar dicapai, jumlah langkah, dan, jika berhenti lebih awal, alasannya. Perhitungan yang gagal mencapai horizonnya menimbulkan galat dan tidak melaporkan transien yang setengah selesai sebagai jawaban. Pengambilan sampel dipisahkan dari langkah adaptif: langkah yang diterima diinterpolasi ke kisi sampel tetap (default 500 titik, dibatasi 2000) untuk pelaporan dan pembuatan grafik.

Validasi: model mereproduksi keadaan tunak loop terbuka BSM2 yang dipublikasikan (Rosen & Jeppsson 2006; 3400 m³ cair, 178.47 m³/d, 35 °C) dalam 0.25 % di seluruh vektor keadaan: asam lemak volatil, populasi biomassa, karbon dan nitrogen anorganik, konsentrasi fasa gas, pH, dan amonia bebas. Model juga konvergen kembali ke keadaan tunak ini dari awal yang terganggu. Uji regresi otomatis menggerakkan integrator dengan influen tolok ukur yang tepat dan memeriksa seluruh efluen terhadap tabel keadaan tunak yang dipublikasikan pada setiap build, sehingga kesesuaian ini dijaga dari perubahan di masa depan.

###### Apa yang Harus Disediakan Aliran Umpan (*Feed Stream*) {#apa-yang-harus-disediakan-aliran-umpan-feed-stream-.unnumbered}

- Satu MaterialStream yang terhubung pada Input 0 dengan T, P, dan laju alir massa yang ditentukan sepenuhnya.

- Laju alir volumetrik cair yang tidak nol (diambil dari fasa cair, dengan cadangan ke laju alir volumetrik keseluruhan). Nilai ini menjadi Q $_{in}$ untuk neraca massa CSTR.

- Senyawa Substrat Organik harus ada dalam aliran dengan laju alir massa positif dan COD teoretis yang dapat dihitung (yaitu atom C/H/O/N didefinisikan dalam ConstantProperties-nya; S juga dibaca jika ada, dan berkontribusi pada COD). COD umpan diperoleh sebagai m $_{sub}\times\text{TheoreticalCOD}$ .

- Senyawa Metana dan CO $_{2}$ harus dipetakan (digunakan untuk menulis keluaran biogas). Pemetaan Air dan NH $_{3}$ bersifat opsional tetapi dianjurkan untuk komposisi efluen cair yang realistis; senyawa Biomassa (lumpur) bersifat opsional dan, jika ditetapkan, menerima total laju alir massa biomassa (ΣX $_{*}$ ) pada keluaran cair.

- Dua MaterialStream produk harus dihubungkan ke keluaran digester: Keluaran 0 = efluen cair (digestat), Keluaran 1 = biogas. Sebuah Aliran Energi (*Energy Stream*) dapat dipasang secara opsional untuk menampung beban termal.

Opsi operasi **UseInfluentFromFeedStream** (di dialog Parameter ADM1 (*ADM1 Parameters*), tab Operating) memilih cara vektor influen S $_{in}$ dibangun: ketika **true**, seluruh COD umpan diarahkan ke slot karbohidrat terhidrolisis X $_{ch}$ (default pragmatis untuk substrat organik apa pun), sedangkan C/N anorganik, kation, anion, dan inert berasal dari default JSON. Ketika **false**, influen berbutir halus penuh (Sin\_ $\ast$ , Xin\_ $\ast$ ) dan laju alir Q $_{in}$ keduanya diambil dari set parameter, bukan dari aliran. Ini adalah mode yang digunakan untuk perhitungan gaya BSM2, tempat influen adalah milik tolok ukur dan bukan milik flowsheet. Temperatur operasi yang menggerakkan kinetika dan kimia asam-basa berasal dari Mode Termal reaktor dalam kedua kasus: temperatur umpan pada operasi Isotermal atau Adiabatik, atau temperatur reaktor tetap ketika Mode Termal menetapkannya.

Perhatikan bahwa pada mode ini tidak ada slot sulfat influen: set parameter membawa Sin_IS, yaitu sulfida, yang sudah tereduksi, dan pengurangan COD tidak berlaku padanya karena Anda menyatakan keadaan influen secara langsung. Untuk memodelkan reduksi sulfat dan metana yang menjadi harganya, gunakan mode aliran umpan dan masukan Influent Sulfate Sulfur.

###### Dialog dan Keluaran ADM1-Full {#dialog-dan-keluaran-adm1-full-.unnumbered}

Ketika **Digester Model = ADM1Full** dipilih, tiga tombol muncul di bagian bawah tab Parameter pada formulir pengeditan:

- **ADM1 Parameters…**: membuka dialog modal dengan tujuh tab (Stoikiometri, Kinetika, Inhibisi & pH, Fisikokimia, Kondisi Awal, Operasi, Numerik) yang memaparkan seluruh ~100 parameter. Perhatikan bahwa konstanta Fisikokimia dinyatakan pada 25 °C dan dikoreksi ke temperatur operasi oleh model, sehingga mengedit konstanta tersebut berarti mengedit kimia pada 25 °C. Aksi di bagian bawah: Atur Ulang ke Benchmark (*Reset to Benchmark*), Muat JSON (*Load JSON*), Simpan JSON (*Save JSON*), OK, Batal. Set parameter dapat disimpan dan dimuat kembali melalui string JSON yang dipersistenkan pada operasi unit sehingga ikut tersimpan bersama berkas flowsheet.

- **ADM1 Results & Charts…**: membuka dialog modal yang berisi grafik deret waktu OxyPlot pada tab Biogas (Q $_{gas}$ , x $_{CH_{4}}$ , x $_{CO_{2}}$ , x $_{H_{2}}$ ), VFA & Asam, pH & Anorganik, Biomassa, Substrat, Gas terlarut, ditambah tab Kustom (pilih-dan-plot deret apa pun), tab Tabel Data (*Data Table*) (lintasan penuh sebagai kisi), dan bilah alat untuk Ekspor CSV (*Export CSV*), Ekspor PNG (*Export PNG*) (grafik saat ini), dan Salin CSV (*Copy CSV*) ke Papan Klip.

- **Ekspor Deret Waktu…** (*Export Time Series*): pintasan yang menulis lintasan 29-keadaan penuh (ditambah pH turunan dan komposisi biogas) ke berkas CSV.

Tombol Hasil dan Ekspor dinonaktifkan sampai perhitungan yang berhasil mengisi lintasan.

- **ADM1 Regression…**: membuka dialog pencocokan parameter modal. Pengguna memuat (atau menempel) kumpulan data CSV observasi deret waktu terukur, kombinasi apa pun dari pH, laju alir biogas Q_gas, fraksi CH4/CO2/H2, keadaan ADM1 individual (misalnya S_ac, S_pro, X_ac), atau Total_VFA turunan, lalu memilih parameter ADM1 yang akan dicocokkan menurut jalur refleksi bertitik (misalnya`Kinetics.k_m_ac`,`Kinetics.K_S_ac`,`Inhibition.K_I_nh3`,`GasTransfer.k_La`) dengan batas bawah/atas dan opsi skala log. Simpleks Nelder-Mead (DotNumerics) meminimalkan jumlah kuadrat residu terbobot ternormalisasi rentang antara lintasan simulasi (diinterpolasi linear pada waktu pengukuran) dan observasi. Optimasi berjalan di pekerja latar belakang dengan grafik konvergensi SSR logaritmik langsung dan log per iterasi. Ketika selesai, tab Hasil menampilkan tabel Awal / Terfit / Rasio dan memungkinkan pengguna menumpangkan titik terukur pada kurva simulasi yang dicocokkan untuk setiap observabel. Apply menulis nilai yang dicocokkan kembali ke`ADM1Params` digester (dan snapshot JSON-nya); Export Report menulis CSV multibagian dengan kumpulan data, tabel parameter, RMSE per deret, riwayat iterasi lengkap, dan lintasan yang dicocokkan.

###### Set Parameter Contoh {#set-parameter-contoh-.unnumbered}

Tiga berkas JSON siap muat dipasang bersama mesin, di bawah` Reactors\ADM1\Samples`, dan dapat dimuat dari dialog **ADM1 Parameters…** melalui **Muat JSON** (*Load JSON*):

- `ADM1_BSM2_Mesophilic.json`: tolok ukur BSM2 Rosen & Jeppsson pada 35 °C (V $_{liq}$ = 3400 m $^{3}$ , V $_{gas}$ = 300 m $^{3}$ , Q $_{in}$ = 178.47 m $^{3}$ /d). Keadaan tunak yang diharapkan: pH ≈ 7.47, Q $_{gas}$ ≈ 2955 Nm $^{3}$ /d, x $_{CH_{4}}$ ≈ 0.650.

- `ADM1_Thermophilic_55C.json`: geometri reaktor yang sama, operasi termofilik pada 55 °C. K $_{w}$ , pK $_{a}$ (CO $_{2}$ /NH $_{3}$ ), konstanta Henry, dan P $_{gas,H_{2}O}$ terkoreksi temperatur; laju kinetik ~1.75× mesofilik; K $_{I,NH_{3}}$ yang lebih rendah untuk menampilkan efek inhibisi amonia pada asetoklas.

- `ADM1_SwineManure_Mesophilic.json`: digester mesofilik berkekuatan tinggi skala peternakan (V $_{liq}$ = 1000 m $^{3}$ , V $_{gas}$ = 100 m $^{3}$ , Q $_{in}$ = 50 m $^{3}$ /d, HRT ≈ 20 d) dengan influen kaya protein dan N tinggi untuk menguji inhibisi NH $_{3}$ pada populasi pengurai asetat.

###### Hasil ADM1-Full {#hasil-adm1-full-.unnumbered}

- Vektor 29-keadaan akhir (baris terakhir lintasan) ditambah pH turunan, pembagian NH $_{3}$ bebas / NH $_{4}^{+}$ , spesies VFA terdisosiasi, HCO $_{3}^{-}$ , dan komposisi biogas (x $_{CH_{4}}$ , x $_{CO_{2}}$ , x $_{H_{2}}$ , Q $_{gas}$ dalam Nm $^{3}$ /d).

- Deret waktu penuh tersedia di dialog Results & Charts dan sebagai ekspor CSV (~500 baris secara default, dapat dikonfigurasi melalui parameter Operating.SimulationTime_d dan sampleInterval internal). Neraca COD (COD Umpan, COD efluen cair, COD biogas) dan perpipaan termal menggunakan mekanisme yang sama dengan jalur BlackBox dan ADM1-Lite.

###### Model ADM1-S (reduksi sulfat kinetik) {#model-adm1-s-reduksi-sulfat-kinetik-.unnumbered}

Mode fidelitas keempat (**Digester Model = ADM1Sulfate**) menjalankan ADM1 lengkap dari bagian sebelumnya dengan reduksi sulfat ditambahkan sebagai proses kinetik, sebagai ganti asumsi stoikiometris yang dibuat oleh tiga model lainnya. Gunakan model ini ketika umpan membawa sulfat dan bukan hanya sulfur organik: vinase molase tebu dan stillage distilasi, efluen pabrik kertas dan penyamakan kulit, blowdown scrubber, atau aliran apa pun yang sulfat dan metanogenesisnya bersaing untuk elektron yang sama.

###### Populasi dan reaksi {#populasi-dan-reaksi-.unnumbered}

Empat populasi pereduksi sulfat bergabung dengan tujuh kelompok ADM1, masing-masing hidup dari salah satu donor elektron yang digunakan kelompok standar:



\[
\begin{aligned}4\,H_{2}+SO_{4}^{2-} & \longrightarrow HS^{-}+4\,H_{2}O\\
CH_{3}COO^{-}+SO_{4}^{2-} & \longrightarrow2\,HCO_{3}^{-}+HS^{-}\\
4\,CH_{3}CH_{2}COO^{-}+3\,SO_{4}^{2-} & \longrightarrow4\,CH_{3}COO^{-}+4\,HCO_{3}^{-}+3\,HS^{-}\\
2\,CH_{3}(CH_{2})_{2}COO^{-}+SO_{4}^{2-} & \longrightarrow4\,CH_{3}COO^{-}+HS^{-}
\end{aligned}
\]


Pereduksi propionat dan butirat adalah pengoksidasi tidak lengkap: keduanya berhenti pada asetat dan meneruskan elektron yang tersisa, itulah sebabnya sulfat dapat menaikkan konsentrasi asetat dan bukan menurunkannya. Membagi COD setiap donor antara sulfida yang terbentuk dan asetat yang ditinggalkannya merupakan keseluruhan stoikiometri, dan kedua pembagian itu tepat. Dari 112 kg COD per kmol propionat, 64 keluar sebagai asetat dan 48 masuk ke sulfat; dari 160 per kmol butirat, 128 keluar sebagai asetat dan 32 masuk ke sulfat. Hidrogen dan asetat dioksidasi sempurna, pada 64 kg COD per kmol S yang diterima satu sulfat.

###### Laju dan inhibisi {#laju-dan-inhibisi-.unnumbered}

Setiap pengambilan berbentuk Monod ganda, pada donor elektron dan pada sulfat, di bawah selubung pH dan nitrogen anorganik yang sama dengan yang dibawa kelompok ADM1 serta di bawah inhibisi H $_{2}$ S milik pereduksi itu sendiri. Suku sulfat itulah yang mengembalikan substrat kepada metanogen ketika sulfat habis, sehingga digester yang dimulai dengan sulfat melimpah dan berakhir dengan sulfat terbatas melewati peralihan tersebut dengan sendirinya.

H $_{2}$ S bebas, bukan sulfida total, yang meracuni sel: hanya asam tak terdisosiasi yang melintasi membran. Karena itu model menginhibisi berdasarkan fraksi tak terdisosiasi yang tersisa dari neraca muatan setelah spesiasi, yang membuat seluruh efek berayun mengikuti pH. Inhibisi ini berlaku pada asetogen, pada kedua kelompok metanogen, dan pada pereduksi itu sendiri, yang terakhir dengan konstanta sekitar tiga kali lebih besar. Nilai default adalah 0.003 kmol/m $^{3}$ untuk kelompok ADM1, sekitar 96 mg S/L dan bagian tengah pita IC $_{50}$ yang dilaporkan untuk metanogen asetoklastik, serta 0.009 kmol/m $^{3}$ untuk pereduksi.

###### Apa yang berubah dibandingkan tiga model lainnya {#apa-yang-berubah-dibandingkan-tiga-model-lainnya-.unnumbered}

BlackBox, ADM1-Lite, dan ADM1-Full mengurangi elektron sulfat dari COD umpan sebelum perhitungan dimulai dan menganggap setiap sulfat yang diumpankan tereduksi; ketika pengurangan itu tidak muat, model membatasinya dan memberi peringatan. ADM1-S memasukkan sulfat sebagai sulfat dan membiarkan pereduksi menarik elektronnya sendiri dari kumpulan donor. Tiga hal mengikutinya: kehilangan metana adalah apa pun yang dihasilkan persaingan dan bukan asumsi, sulfat yang tidak dapat dijangkau pereduksi bertahan sampai efluen dan dilaporkan, dan digester yang terbatas sulfat menjadi keadaan yang benar-benar dapat dicapai model.

Sulfat umpan datang bersama kation pasangannya, sehingga influen bersifat netral muatan dan kenaikan alkalinitas berasal dari reduksi itu sendiri, ketika sulfat divalen menjadi bisulfida monovalen. Memuat anion saja sama dengan mengumpankan asam sulfat.

Pereduksi sulfat yang populasinya dimulai tepat dari nol tetap berada di sana, karena pertumbuhannya sebanding dengan biomassanya sendiri. Karena itu digester menyemai masing-masing dari empat kelompok pada 0.01 kg COD/m $^{3}$ ketika keempatnya dibiarkan nol pada kondisi awal, dan tidak pernah menimpa inokulum yang sengaja diberikan. Semai ini tidak menentukan jawabannya: pada keadaan tunak, populasi yang bertahan ditentukan oleh beban sulfat, perolehan, dan jumlah laju pengenceran dan peluruhan.

###### Parameter dan Hasil ADM1-S {#parameter-dan-hasil-adm1-s-.unnumbered}

- **Parameter**: tab Sulfate Reduction di dialog Parameter ADM1 (*ADM1 Parameters*) memuat laju pengambilan maksimum dan setengah-saturasi donor keempat kelompok, setengah-saturasi sulfat, perolehan dan laju peluruhannya, dua konstanta inhibisi H $_{2}$ S, dan sulfat influen. Nilai default kinetik adalah nilai mesofilik dari Fedorovich dkk.

- **Hasil**: selain keluaran H $_{2}$ S yang dibagi bersama model lain, ADM1-S melaporkan Residual Sulfate (kg S/m $^{3}$ ), Sulfate Reduction (fraksi sulfat influen yang benar-benar direspirasi), dan SRB Biomass (kg COD/m $^{3}$ ).

- **Sulfat efluen**: sulfat yang tidak tereduksi keluar melalui peran senyawa pembawa sulfat. Jika tidak ada yang dipilih, digester memberi peringatan bahwa sulfur meninggalkan flowsheet tanpa terhitung, yang hanya dapat dilakukan ADM1-S, karena ketiga model lainnya mengasumsikan reduksi sempurna.

#### Sentrifus

###### Ikhtisar {#ikhtisar-29-.unnumbered}

Sentrifus adalah pemisah padat/cair yang biasanya digunakan sebagai langkah hilir pertama setelah bioreaktor (pemanenan sel), atau untuk pengeringan lumpur di hilir digester anaerobik. Tersedia tiga preset teknologi: Disk-Stack (klarifikasi kontinu), Decanter (pengeringan berpadatan tinggi), dan Tubular (skala kecil dengan G tinggi).

###### Model {#model-.unnumbered}

Setiap senyawa dibagi antara keluaran Heavy (konsentrat) dan Light (terklarifikasi) melalui fraksi **RecoveryToHeavy** per senyawa $r_{i}\in[0,1]$ : $\dot{m}_{i,heavy}=r_{i}\,\dot{m}_{i,feed}$ . Nilai default perolehan disarankan dari bobot molekul: MW \> 10 kDa → 0.95 (makromolekul/sel ke heavy); 1–10 kDa → 0.60 (koloid); lebih kecil → default pengguna (0.05 secara default, yaitu zat terlarut tetap berada di fasa light). Pengguna dapat menimpa setiap perolehan secara eksplisit per senyawa. Faktor sigma (Σ, luas pengendapan ekuivalen) dan kecepatan mangkuk dilaporkan tetapi tidak digunakan dalam pembagian itu sendiri; keduanya berfungsi sebagai masukan penentuan ukuran/peningkatan skala.

###### Port {#port-5-.unnumbered}

- **Umpan (masukan)**: kaldu sel atau slurry.

- **Heavy / Konsentrat (keluaran)**: sel, padatan, kue.

- **Light / Terklarifikasi (keluaran)**: supernatan / sentrat.

###### Parameter Masukan (*Input Parameters*) {#parameter-masukan-input-parameters-6-.unnumbered}

- Teknologi, Kecepatan Mangkuk (rpm), Faktor Sigma Σ (m²), Default Recovery to Heavy, tabel Recovery per senyawa.

###### Hasil {#hasil-11-.unnumbered}

- Laju alir massa Umpan, Heavy, dan Light; Solids Recovery (fraksi senyawa dengan MW \> 10 kDa yang tertangkap di fasa heavy).

#### Lisis Sel / Homogenizer Tekanan Tinggi (*Cell Lysis / High-Pressure Homogenizer*) {#lisis-sel-homogenizer-tekanan-tinggi-cell-lysis-high-pressure-homogenizer}

###### Ikhtisar {#ikhtisar-30-.unnumbered}

Unit Lisis Sel (*Cell Lysis*) memodelkan pelepasan produk intraseluler (protein rekombinan, PHB, pigmen, DNA) melalui disrupsi sel secara mekanis, kimia, atau enzimatik. Model pelepasan orde pertama Hetherington digunakan untuk menghitung pelepasan sebagai fungsi jumlah lintasan dan tekanan operasi:



\[
R=1-\exp\!\bigl(-k\,N\,P^{\alpha}\bigr)
\]


dengan $N$ adalah jumlah lintasan dan $P$ tekanan operasi. Konstanta laju $k$ dan eksponen tekanan $\alpha$ dapat disetel pengguna (default menargetkan homogenisasi ragi/E. coli komersial pada 60–100 MPa).

###### Pembagian Aliran {#pembagian-aliran-.unnumbered}

Setiap senyawa diarahkan antara keluaran Lysate (supernatan bebas sel) dan Debris (sel utuh/sebagian + dinding sel). Nilai default disarankan berdasarkan MW: makromolekul (MW \> 5 kDa) mengikuti kurva pelepasan Hetherington; zat terlarut kecil berdifusi bebas dan sepenuhnya masuk ke lisat; senyawa yang ditandai sebagai **Biomassa** diarahkan seluruhnya ke aliran debris. Pengguna dapat menimpa setiap fraksi secara eksplisit.

###### Port {#port-6-.unnumbered}

- **Kaldu Sel (masukan)**: suspensi sel dari sentrifus atau bioreaktor.

- **Lysate (keluaran)**: fraksi bebas sel dengan isi intraseluler yang dilepaskan.

- **Debris (keluaran)**: sel utuh/sebagian ditambah bahan yang tidak dilepaskan.

###### Parameter Masukan (*Input Parameters*) {#parameter-masukan-input-parameters-7-.unnumbered}

- Teknologi (HighPressureHomogenizer / BeadMill / Chemical / Enzymatic / Osmotic / Ultrasound), Jumlah Lintasan (*Number of Passes*), Tekanan Operasi (*Operating Pressure*), k dan α Hetherington, Senyawa Biomassa (*Biomass Compound*), Default Release Fraction, tabel Release per senyawa.

- **Khusus ultrasonik** (ketika Teknologi = Ultrasound): Kerapatan Daya Akustik P $_{a}$ (W/mL), Waktu Sonikasi t (s), konstanta laju k $_{u}$ , eksponen daya β.

###### Mode Ultrasonik (*Ultrasound*) {#mode-ultrasonik-ultrasound-.unnumbered}

Ketika Teknologi diatur ke **Ultrasonik**, kurva pelepasan beralih dari korelasi tekanan–lintasan Hetherington ke hukum kinetik kavitasi akustik yang digerakkan oleh waktu sonikasi dan kerapatan daya akustik:



\[
R_{u}=1-\exp\!\bigl(-k_{u}\,P_{a}^{\beta}\,t\bigr)
\]


dengan $P_{a}$ adalah kerapatan daya akustik (W/mL), t total waktu sonikasi (s), dan k $_{u}$ , β adalah parameter pencocokan empiris (default 0.008 dan 1.2 menargetkan sonikasi probe skala bangku pada sel mikroba yang cukup keras). Seluruh perpipaan lainnya (pembagian aliran, pelepasan default berbasis MW, penimpaan per senyawa, dan pengarahan biomassa) identik dengan mode mekanis, sehingga keluaran Lysate/Debris dan tabel pelepasan yang sama berlaku.

###### Hasil {#hasil-12-.unnumbered}

- Laju alir massa Umpan, Lysate, dan Debris; pelepasan intrinsik R (%): berlabel *Hetherington R* untuk mode mekanis dan *Ultrasound R* untuk sonikasi; pelepasan makromolekul Keseluruhan (%).

#### Ultrafiltrasi / Diafiltrasi Aliran Silang (UF/DF) {#ultrafiltrasi-diafiltrasi-aliran-silang-ufdf}

###### Ikhtisar {#ikhtisar-31-.unnumbered}

Unit UF/DF Aliran Silang memekatkan atau menukar buffer pada aliran cair menggunakan membran yang dijelaskan oleh koefisien penyaringan per senyawa $\sigma_{i}\in[0,1]$ (0 = tertahan sepenuhnya, 1 = dapat ditembus bebas). Dua mode operasi didukung.

- **Konsentrasi**: volume retentat dikurangi oleh Volume Concentration Factor VCF yang ditetapkan pengguna (volume umpan / volume retentat). Per senyawa, $\dot{m}_{ret,i}/\dot{m}_{feed,i}=VCF^{-\sigma_{i}}$ .

- **Diafiltrasi Volume Konstan**: N diavolume buffer dipertukarkan pada volume retentat konstan. $\dot{m}_{ret,i}/\dot{m}_{in,i}=\exp\!\bigl(-N\cdot(1-\sigma_{i})\bigr)$ .

###### Default Koefisien Penyaringan {#default-koefisien-penyaringan-.unnumbered}

Nilai σ yang disarankan dikaitkan dengan bobot molekul: MW \< 200 Da → σ = 1 (dapat ditembus bebas); 200–1000 Da → σ = 0.5 (MW menengah); \> 1000 Da → σ = 0 (tertahan). Setiap nilai dapat ditimpa per senyawa.

###### Port {#port-7-.unnumbered}

- **Umpan (masukan)**.

- **Buffer Diafiltrasi (masukan, opsional)**: hanya bermakna pada mode DF; komposisinya ditambahkan ke kumpulan retentat sebelum hukum penyaringan diterapkan.

- **Retentat (keluaran)**: produk terkonsentrasi.

- **Permeat (keluaran)**: cairan yang menembus membran + zat terlarut yang disisihkan.

###### Parameter Masukan (*Input Parameters*) {#parameter-masukan-input-parameters-8-.unnumbered}

- Mode Operasi, VCF, Diavolume, σ Default, Fluks Permeat (kg/m²/s), Tekanan Transmembran; tabel σ per senyawa.

###### Hasil {#hasil-13-.unnumbered}

- Laju alir massa Umpan, Buffer, Retentat, dan Permeat; VCF Efektif; Luas Membran yang Diperlukan (dihitung dari fluks).

###### Mode Konsentrasi dan Diafiltrasi Dinamis {#mode-konsentrasi-dan-diafiltrasi-dinamis-.unnumbered}

Dua mode operasi tambahan, **ConcentrationDynamic** dan **DiafiltrationDynamic**, mengintegrasikan neraca massa batch dalam domain waktu dengan penurunan fluks filtrasi kue Hermia J(t) = J $_{0}$ / (1 + t/τ), dengan satu parameter fouling` FoulingHalfLife_s` menetapkan τ (biarkan 0 untuk menonaktifkan fouling dan memperoleh integrasi fluks konstan). `MembraneArea_m2` yang ditetapkan pengguna menutup neraca dV/dt = −J·A/ρ; massa retentat per senyawa mengikuti dm $_{i}$ /dt = −σ $_{i}$ ·J·A·c $_{i}$ , memperoleh limit analitik VCF $^{1-\sigma_{i}}$ klasik pada t → ∞. Pada diafiltrasi dinamis, V $_{ret}$ dijaga konstan sementara buffer segar menggantikan permeat, menyapu sampai` Diavolumes` target. Ketika salah satu mode dinamis aktif, tab Parameter menyediakan tombol **Results & Charts…** dan **Ekspor Deret Waktu…** (*Export Time Series*) yang membuka dialog OxyPlot dengan tab Fluks & Volume, VCF & Diavolume, Konsentrasi per senyawa, tab Kustom untuk memilih dan memplot, serta kisi Tabel Data (*Data Table*), ditambah ekspor CSV / PNG. Mode lama **Concentration** dan **DiafiltrationConstantVolume** dipertahankan tanpa perubahan dan menghasilkan aliran keluaran yang identik dengan rilis sebelumnya.

#### Kromatografi

###### Ikhtisar {#ikhtisar-32-.unnumbered}

Unit Kromatografi memodelkan kolom hamparan terpadatkan dengan pengikatan gaya Langmuir. Tersedia dua mode operasi dan lima preset kimia.

- **Bind-Elute**: target terikat pada resin selama pemuatan dan diperoleh dalam Produk selama elusi.

- **Flow-Through**: kontaminan terikat; produk mengalir melewati tanpa tertahan.

- **Preset kimia**: IonExchange, Affinity, HIC (Hydrophobic Interaction), SizeExclusion, MixedMode.

###### Model {#model-1-.unnumbered}

Setiap senyawa diberi fraksi **RecoveryToProduct**. Nilai default berbasis MW berbalik menurut mode operasi: pada Bind-Elute, makromolekul terikat dan terelusi ke produk; pada Flow-Through, makromolekul terikat dan tetap berada di kolom sementara produk mengalir melewati. **Dynamic Binding Capacity** (g/L resin) yang dikombinasikan dengan Volume Kolom memberikan total massa yang dapat terikat per siklus. Rasio muat = massa makromolekul umpan ÷ (DBC × CV) dilaporkan, dan unit menandai **Saturated = YES** ketika nilainya melebihi 1.0, memperingatkan pengguna bahwa kapasitas kolom telah terlampaui dan perhitungan perolehan akan terlalu optimistis.

###### Port {#port-8-.unnumbered}

- **Umpan (masukan)**: aliran pemuatan.

- **Produk (keluaran)**: eluat (BindElute) atau aliran lewat (FlowThrough).

- **Limbah (keluaran)**: fraksi aliran lewat, pelucutan, dan regenerasi yang digabung.

###### Parameter Masukan (*Input Parameters*) {#parameter-masukan-input-parameters-9-.unnumbered}

- Mode Operasi, Kimia, Volume Kolom, Dynamic Binding Capacity, Default Recovery to Product, tabel Recovery per senyawa.

###### Hasil {#hasil-14-.unnumbered}

- Laju alir massa Umpan, Produk, dan Limbah; Target Recovery (%), Load Ratio, tanda Saturated.

###### Kurva Terobosan Thomas (Mode Dinamis) {#kurva-terobosan-thomas-mode-dinamis-.unnumbered}

Mode operasi ketiga, **BindElute_Dynamic**, menggantikan pemeriksaan rasio muat kesetimbangan dengan kurva terobosan Thomas analitik untuk langkah pemuatan:


\[
\frac{C}{C_{0}}=\frac{1}{1+\exp\left(\frac{k_{Th}}{Q}\left(q_{max}\,m_{resin}-C_{0}\,Q\,t\right)\right)}
\]


dengan k $_{Th}$ adalah konstanta laju Thomas (`ThomasRateConstant_Lgs`, L/(g·s)), q $_{max}$ menggunakan kembali entri` DynamicBindingCapacity_gL`, m $_{resin}$ = V $_{col}$ ·ρ $_{resin}$ (dengan` ResinDensity_gL`), dan Q, C $_{0}$ diturunkan dari umpan senyawa target (MW \> 5 kDa).` LoadingTime_s` = 0 memilih secara otomatis durasi yang mencapai saturasi ≈ 99 %. Rutin ini menghasilkan 500 sampel t, volume hamparan Q·t/V $_{col}$ , C/C $_{0}$ , q $_{loaded}$ (t) kumulatif, dan fraksi terobosan. Tab Parameter menyediakan tombol **Results & Charts…** dan **Ekspor Deret Waktu…** (*Export Time Series*) yang membuka dialog OxyPlot dengan tab Kurva Terobosan (C/C $_{0}$ terhadap volume hamparan), tab Muatan Kumulatif, tab Kustom dan Tabel Data (*Data Table*), serta ekspor CSV / PNG. Mode lama **BindElute** dan **FlowThrough** tetap tidak berubah.

#### Kristalizer

###### Ikhtisar {#ikhtisar-33-.unnumbered}

Kristalizer membagi aliran cair antara keluaran Kristal dan keluaran Larutan Induk (Mother Liquor) berdasarkan kelarutan zat terlarut terpilih dalam pelarut terpilih. Tersedia tiga mode operasi.

- **Kristalisasi pendinginan**: temperatur keluaran ditentukan pengguna (biasanya jauh di bawah T umpan).

- **Kristalisasi evaporatif**: Evaporation Fraction pelarut yang ditetapkan pengguna dihilangkan sebelum pemeriksaan kelarutan diterapkan.

- **Kristalisasi antipelarut**: masukan kedua (Antisolvent) dicampur dengan umpan; kelarutan efektif dikurangi oleh faktor Solubility Reduction yang ditetapkan pengguna.

###### Kelarutan dan Perolehan {#kelarutan-dan-perolehan-.unnumbered}

Kelarutan zat terlarut dalam pelarut pada temperatur $T$ (dalam K) mengikuti bentuk Van’t-Hoff/Apelblat yang dimodifikasi



\[
C_{sat}(T)=A+B\,(T-298)+C\,(T-298)^{2}\quad[\mathrm{g\,solute/g\,solvent}]
\]


Massa yang mengkristal adalah $\max(0,\,\dot{m}_{solute,in}-C_{sat}\cdot\dot{m}_{solvent,eff})$ dengan $\dot{m}_{solvent,eff}$ mencerminkan evaporasi jika berlaku. Ukuran kristal rata-rata dilaporkan sebagai masukan untuk penentuan ukuran peralatan di hilir tetapi tidak digunakan dalam perhitungan perolehan.

###### Kelarutan dari Paket Properti (*Property Package*) {#kelarutan-dari-paket-properti-property-package-.unnumbered}

Dengan Solubility Source diatur ke Paket Properti, korelasi di atas tidak digunakan. Saturasi berasal dari kesetimbangan padat-cair paket properti pada larutan apa adanya, dengan setiap senyawa umpan dan antipelarut:



\[
\ln\left(x_{1}\gamma_{1}\right)=-\frac{\Delta H_{fus}}{R\,T}\left(1-\frac{T}{T_{f}}\right)-\frac{\Delta C_{p}}{R}\left(\frac{T-T_{f}}{T}+\ln\frac{T_{f}}{T}\right)
\]


dengan $x_{1}$ dan $\gamma_{1}$ adalah fraksi mol dan koefisien aktivitas zat terlarut dalam larutan jenuh, $T_{f}$ titik lelehnya, $\Delta H_{fus}$ entalpi peleburannya, dan $\Delta C_{p}$ selisih antara kapasitas panas cairan dan padatan pada titik leleh. Zat terlarut memerlukan titik leleh dan entalpi peleburan.

Pada opsi ini, ketiga mode berjalan pada Suhu Operasi (*Operating Temperature*), faktor Antisolvent Solubility Reduction tidak dibaca, dan Senyawa Pelarut (*Solvent Compound*) hanya diperlukan pada mode Evaporatif. Hanya zat terlarut terpilih yang mengkristal; peringatan ditampilkan ketika senyawa lain berada di atas kelarutannya sendiri dalam larutan induk. Keluaran Kristal ditulis sebagai fasa padat, sehingga Beban Panas (*Heat Duty*) mencakup kalor kristalisasi. Alat Kelarutan dan Penyaringan Pelarut (*Solubility and Solvent Screening*) menggunakan perhitungan yang sama.

Ketika zat terlarut membawa daftar bentuk padat (polimorf), yang dimasukkan di grup padat editor senyawa, bidang Crystal Form memilih bentuk yang mengkristal, yang dapat berupa bentuk metastabil. Jika dibiarkan kosong, data peleburan senyawa digunakan. Hasil menyebutkan bentuk yang stabil pada temperatur operasi. Beban Panas menggunakan data peleburan senyawa dalam kedua kasus.

###### Port {#port-9-.unnumbered}

- **Umpan (masukan)**: larutan lewat jenuh atau yang dapat dijenuhkan.

- **Antipelarut (masukan, opsional)**: hanya digunakan pada mode Antisolvent.

- **Kristal (keluaran)**: produk padat kristalin.

- **Larutan Induk (keluaran)**: sisa jenuh yang berisi zat terlarut residu, pelarut, dan pengotor.

###### Parameter Masukan (*Input Parameters*) {#parameter-masukan-input-parameters-10-.unnumbered}

- Mode, Solubility Source (Correlation atau Paket Properti), Crystal Form, Senyawa Zat Terlarut, Senyawa Pelarut, Suhu Operasi, konstanta Apelblat A/B/C, Evaporation Fraction, Antisolvent Solubility Reduction, Mean Crystal Size.

###### Hasil {#hasil-15-.unnumbered}

- C $_{sat}$ pada T operasi, Zat Terlarut dalam Umpan, massa Terkristalisasi, massa Larutan Induk, Perolehan Kristalisasi (%), rasio Lewat jenuh umpan, Kristal dalam slurry (wt %), Beban Panas dan, dengan paket properti sebagai sumber kelarutan, fraksi mol dan koefisien aktivitas zat terlarut pada saturasi serta temperatur saturasi larutan.

#### Pemurni Biogas (*Biogas Upgrader*)

###### Ikhtisar {#ikhtisar-34-.unnumbered}

Pemurni Biogas memproses aliran biogas mentah (biasanya 50–65 % CH $_{4}$ , 35–50 % CO $_{2}$ , jejak H $_{2}$ S dan air) menjadi Gas Alam Terbarukan (RNG) berspesifikasi pipa. Empat teknologi pemurnian dapat dipilih, masing-masing memuat efisiensi penyisihan tipikal dan kehilangan slippage CH $_{4}$ : WaterScrubbing, absorpsi Amina, Pressure-Swing Adsorption (PSA), dan MembraneSeparation.

###### Model {#model-2-.unnumbered}

Model aljabar dua tahap membagi setiap senyawa antara keluaran Upgraded-Gas (RNG) dan Off-gas:

- **Pemolesan H $_{2}$ S**: hamparan ZnO atau pencucian kaustik; penyisihan default 99 %.

- **Penyisihan curah CO $_{2}$** : efisiensi khusus teknologi; kehilangan CH $_{4}$ terkait diarahkan ke off-gas.

- **Pemolesan H $_{2}$ O**: langkah pengeringan opsional; penyisihan default 98 %.

- Inert (N $_{2}$ , O $_{2}$ ) dibawa ke aliran yang dimurnikan secara default.

###### Port {#port-10-.unnumbered}

- **Biogas (masukan)**: biogas mentah, biasanya dari Digester Anaerobik (*Anaerobic Digester*).

- **Upgraded Gas / RNG (keluaran)**: metana berspesifikasi pipa (biasanya \> 95 % CH $_{4}$ ).

- **Off-gas (keluaran)**: CO $_{2}$ , H $_{2}$ S, air, dan CH $_{4}$ yang hilang.

###### Parameter Masukan (*Input Parameters*) {#parameter-masukan-input-parameters-11-.unnumbered}

- Teknologi, Penyisihan H $_{2}$ S, Penyisihan CO $_{2}$ , Kehilangan CH $_{4}$ , Penyisihan H $_{2}$ O, Target Kemurnian CH $_{4}$ (hanya untuk pelaporan), peran senyawa untuk CH $_{4}$ , CO $_{2}$ , H $_{2}$ S, H $_{2}$ O, N $_{2}$ .

###### Hasil {#hasil-16-.unnumbered}

- Laju alir massa Umpan, Upgraded, dan Off-gas; fraksi massa CH $_{4}$ Upgraded; perolehan CH $_{4}$ (%).

###### Catatan Praktis {#catatan-praktis-3-.unnumbered}

- Absorpsi amina menawarkan penyisihan CO $_{2}$ tertinggi (\> 99 %) dengan slip CH $_{4}$ minimal (\< 0.2 %) tetapi memiliki biaya regenerasi termal tertinggi. Sistem PSA dan membran lebih sederhana dan lebih murah dioperasikan tetapi menyelipkan 2–3 % CH $_{4}$ ke off-gas; gas ini sering dibakar atau didaur ulang ke oksidator di hilir.

#### Fermentor Alkohol (*Alcoholic Fermenter*) {#sec:alcoholic_fermenter}

##### Ikhtisar {#ikhtisar-35}

**Fermentor Alkohol** (*Alcoholic Fermenter*) memodelkan fermentasi must tebu pada sebuah distileri di Brasil berdasarkan yield, seperti yang dicatat pabrik itu sendiri. Blok ini menginversi sukrosa, mengonsumsi fraksi tetap dari total gula pereduksi (ART, *açúcares redutores totais*), dan mengirim gula yang dikonsumsi ke etanol, gliserol, ragi, asam asetat, dan alkohol tinggi dalam porsi tetap, sedangkan sisa gula yang dikonsumsi menjadi asam laktat, yang mewakili kontaminasi bakteri. Wine dan gas keluar pada temperatur fermentasi, dan panas yang harus dilepaskan tangki agar tetap pada temperatur tersebut dikirim ke aliran energi.

Blok ini merupakan bagian dari edisi Patreon, untuk anggota Premium+, dan palet objek mencantumkannya di bawah Gula dan Etanol (*Sugar and Ethanol*).

##### Port







| **Port** | **Tipe** | **Deskripsi** |
|:---|:---|:---|
| Must | Masukan material | Must tebu (jus, molase, atau campuran keduanya) |
| Nutrients or Yeast | Masukan material | Opsional: amonia, nutrien, atau ragi terolah yang kembali |
| Wine | Keluaran material | Cairan terfermentasi |
| Gas (CO2) | Keluaran material | Karbon dioksida beserta etanol dan air yang dibawanya |
| Heat Removed | Keluaran energi | Opsional: beban pendinginan tangki |



##### Senyawa

Blok ini menemukan setiap senyawa berdasarkan nomor CAS-nya, dan berdasarkan namanya jika nomor CAS tidak cocok: air, sukrosa, glukosa, fruktosa, etanol, karbon dioksida, amonia, gliserol, asam asetat, dan asam laktat. Senyawa yang namanya mengandung “yeast” (atau yang nomor CAS-nya diawali BIO-YEAST) adalah ragi, dan alkohol tinggi adalah satu senyawa yang mewakili fusel oil. Jika Anda membiarkan Higher Alcohol Compound pada otomatis, blok mengambil yang pertama ditemukannya di antara isoamil alkohol, 2-metil-1-butanol, isobutanol, dan 1-propanol.

Simulasi harus memiliki air, etanol, karbon dioksida, dan glukosa atau fruktosa. Setiap produk dengan porsi di atas nol juga harus ada di simulasi, sehingga jika Anda tidak menginginkan sebuah produk, atur porsinya menjadi nol. Nitrogen ragi (dan produk apa pun yang bernitrogen) berasal dari amonia. Jika simulasi tidak memiliki amonia dan memiliki non-gula organik tebu dari paket gula, blok mengambil nitrogen ragi dari non-gula tersebut, berdasarkan massa.

##### Model

###### Inversi:

fraksi sukrosa yang ditetapkan menyerap air dan menjadi glukosa dan fruktosa:


\[
\mathrm{C_{12}H_{22}O_{11} + H_2O \rightarrow C_6H_{12}O_6\ (glucose) + C_6H_{12}O_6\ (fructose)}
\]


###### Konsumsi:

blok mengonsumsi fraksi glukosa dan fruktosa yang ditetapkan, sebanding dengan laju alirnya. ART yang diumpankan adalah heksosa pada umpan setelah inversi, dalam basis heksosa (C$_6$H$_{12}$O$_6$).

###### Tujuan gula yang dikonsumsi:

setiap produk $p$ mendapat porsinya $s_p$ dari heksosa yang dikonsumsi, dan asam laktat mengambil apa yang ditinggalkan oleh porsi lain:


\[
s_{\mathrm{lactic}} = 1 - s_{\mathrm{ethanol}} - s_{\mathrm{glycerol}} - s_{\mathrm{yeast}} - s_{\mathrm{acetic}} - s_{\mathrm{higher\ alcohols}}
\]


Setiap jalur mengubah heksosa menjadi produknya hanya dengan karbon dioksida dan air (dan amonia untuk nitrogen), tanpa oksigen, seperti yang terjadi pada fermentasi anaerobik. Mol produk per mol heksosa menjaga elektron gula:


\[
\gamma_p = 4C + H - 2O - 3N, \qquad
\nu_p = \frac{24}{\gamma_p}, \qquad
\nu_{\mathrm{CO_2}} = 6 - \nu_p C, \qquad
\nu_{\mathrm{H_2O}} = \frac{12 + 3\nu_p N - \nu_p H}{2}
\]


dengan $C$, $H$, $O$, dan $N$ adalah atom-atom produk dan 24 adalah derajat reduksi heksosa. Etanol menghasilkan persamaan Gay-Lussac, C$_6$H$_{12}$O$_6$ $\rightarrow$ 2 C$_2$H$_5$OH + 2 CO$_2$; gliserol menghasilkan 7 C$_6$H$_{12}$O$_6$ + 6 H$_2$O $\rightarrow$ 12 C$_3$H$_8$O$_3$ + 6 CO$_2$; asam asetat mengambil 3 mol dan asam laktat 2 mol per mol heksosa, tanpa karbon dioksida. Ragi mengikuti rumusnya dalam basis data senyawa, dengan nitrogennya dari amonia atau dari non-gula.

###### Wine dan gas:

blok meng-flash produk pada temperatur fermentasi dan pada tekanan masukan dikurangi penurunan tekanan. Uap menuju keluaran gas, sehingga gas membawa etanol dan air yang terbawa oleh karbon dioksida, dan cairan menuju wine.

###### Panas yang dilepas:

panas yang meninggalkan tangki adalah entalpi umpan dikurangi entalpi wine dan gas, dikurangi kalor reaksi pada 25 $^\circ$C:


\[
Q_{\mathrm{removed}} = H_{\mathrm{in}} - H_{\mathrm{wine}} - H_{\mathrm{gas}} - \sum_i (n_i^{\mathrm{out}} - n_i^{\mathrm{in}})\,\Delta H_{f,i}
\]


Entalpi pembentukan gula dalam air dan produk cair berasal dari tabel NBS properti termodinamika kimia (Wagman dkk., 1982), karena nilai gas ideal pada basis data senyawa berasal dari perkiraan yang tidak memperhitungkan kalor fermentasi untuk gula. Blok membawa setiap nilai ke keadaan acuan paket properti, sehingga hasilnya sesuai dengan entalpi aliran.

###### Ukuran tangki:

setelah setiap perhitungan, blok memperkirakan tangki untuk alat CAD dan perkiraan biaya: wine tinggal 8 jam dalam tangki yang terisi 85 %, dengan hingga 1500 m$^3$ masing-masing dan tinggi 1.2 diameter.

##### Masukan







| **Masukan** | **Bawaan** | **Deskripsi** |
|:---|:---|:---|
| Fermentation Temperature | 34 $^\circ$C | Temperatur wine dan gas |
| Pressure Drop | 0 | Dari tekanan masukan terendah |
| Sucrose Inversion | 100 % | Fraksi sukrosa yang diinversi |
| Consumption of the Total Reducing Sugars (ART) | 99.5 % | Fraksi heksosa yang dikonsumsi |
| Ethanol (Fermentation Efficiency) | 90 % ART | Porsi ART yang dikonsumsi yang menjadi etanol |
| Glycerol | 4 % ART |  |
| Yeast Growth | 1.5 % ART |  |
| Acetic Acid | 0.4 % ART |  |
| Higher Alcohols | 0.3 % ART |  |
| Higher Alcohol Compound | otomatis | Senyawa yang mewakili fusel oil |



Dengan nilai bawaan, 3.8 % ART yang dikonsumsi menjadi asam laktat.

##### Hasil

Lihat Hasil (*View Results*) menampilkan ART yang diumpankan, dikonsumsi, dan tersisa di wine; porsi yang menjadi asam laktat; etanol yang dihasilkan, etanol teoretis dari ART yang diumpankan (0.511 kg per kg ART) dan yield fermentasi, yaitu rasio keduanya; kadar etanol pada wine dan fraksi etanol yang dibawa gas; karbon dioksida dan setiap produk samping yang terbentuk; panas yang dilepas, per kg ART yang dikonsumsi dan per kg etanol yang dihasilkan; dan galat neraca massa. Grafik Tujuan Gula yang Dikonsumsi (*Destination of the Consumed Sugars*) menampilkan porsi pada skala logaritmik.

##### Keterbatasan

- Blok ini bekerja berdasarkan yield. Blok tidak memodelkan kinetika, inhibisi oleh etanol, atau pertumbuhan ragi terhadap waktu, sehingga Anda menetapkan yield dari pabrik atau dari literatur.

- Ragi yang kembali dari centrifuge masuk melalui masukan kedua dan keluar bersama wine. Blok tidak memisahkannya.

