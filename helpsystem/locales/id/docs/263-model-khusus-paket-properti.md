# Model Khusus / Paket Properti

#### Tabel Uap IAPWS-IF97

Air dipakai sebagai media pendingin atau fluida perpindahan panas dan memegang peran penting untuk pengondisian udara. Untuk pengawetan atau untuk mencapai properti yang diinginkan, air harus dihilangkan dari suatu zat (pengeringan). Pada kasus lain air harus ditambahkan (pelembapan). Selain itu, banyak reaksi kimia berlangsung dalam larutan berair. Karena itu, banyak upaya telah dicurahkan selama bertahun-tahun untuk penyelidikan dan pengukuran properti air. Properti termodinamika, transpor, dan lainnya dari air lebih dikenal daripada zat mana pun. Data yang akurat sangat dibutuhkan terutama untuk desain peralatan pada pembangkit listrik tenaga uap (boiler, turbin, kondensor). Di bidang ini juga penting bahwa semua pihak yang terlibat, misalnya perusahaan yang menawar peralatan untuk pembangkit listrik tenaga uap baru, mendasarkan perhitungannya pada nilai data properti yang sama karena perbedaan kecil dapat menghasilkan perbedaan yang berarti.

Standar untuk properti termodinamika air pada rentang suhu dan tekanan yang luas dikembangkan pada tahun 1960-an, yaitu Formulasi IFC 1967 untuk Penggunaan Industri (IFC-67). Sejak 1967, IFC-67 dipakai untuk perhitungan “resmi” seperti perhitungan jaminan kinerja siklus daya.

Pada 1997, IFC-67 digantikan oleh formulasi baru, yaitu IAPWS Industrial Formulation 1997 untuk Properti Termodinamika Air dan Uap atau **IAPWS-IF97** untuk singkatnya. IAPWS-IF97 dikembangkan dalam proyek penelitian internasional yang dikoordinasikan oleh International Association for the Properties of Water and Steam (IAPWS). Formulasi ini dijelaskan dalam makalah oleh W. Wagner dkk., “The IAPWS Industrial Formulation 1997 for the Thermodynamic Properties of Water and Steam,” ASME J. Eng. Gas Turbines and Power, Vol. 122 (2000), hlm. 150-182 dan beberapa buku tabel uap, antara lain ASME Steam Tables dan Properties of Water and Steam oleh W. Wagner, Springer 1998.

IAPWS-IF97 membagi permukaan termodinamika menjadi lima wilayah:

- Wilayah 1 untuk keadaan cair dari tekanan rendah sampai tinggi,

- Wilayah 2 untuk keadaan uap dan gas ideal,

- Wilayah 3 untuk keadaan termodinamika di sekitar titik kritis,

- Wilayah 4 untuk kurva saturasi (kesetimbangan uap-cair),

- Wilayah 5 untuk suhu tinggi di atas 1073.15 K (800 °C) dan tekanan hingga 10 MPa (100 bar).

Untuk wilayah 1, 2, 3, dan 5, para penulis IAPWS-IF97 telah mengembangkan persamaan fundamental dengan akurasi sangat tinggi. Wilayah 1, 2, dan 5 dicakup oleh persamaan fundamental untuk energi bebas Gibbs g(T,p), wilayah 3 oleh persamaan fundamental untuk energi bebas Helmholtz f(T,v). Semua properti termodinamika kemudian dapat dihitung dari persamaan fundamental ini dengan memakai relasi termodinamika yang sesuai. Untuk wilayah 4, persamaan tekanan saturasi telah dikembangkan.

Pada penerapan teknik kimia, terutama wilayah 1, 2, 4, dan sampai batas tertentu juga wilayah 3 yang menarik. Rentang keabsahan wilayah-wilayah ini, persamaan untuk menghitung properti termodinamika, dan acuannya dirangkum dalam Lampiran 1. Persamaan wilayah suhu tinggi 5 sebaiknya dilihat pada acuan. Untuk wilayah 1 dan 2, properti termodinamika diberikan sebagai fungsi suhu dan tekanan, untuk wilayah 3 sebagai fungsi suhu dan densitas. Untuk variabel bebas lainnya, perhitungan iteratif biasanya dibutuhkan. Persamaan yang disebut persamaan mundur (backward) disediakan dalam IAPWS-IF97 yang memungkinkan perhitungan langsung properti sebagai fungsi beberapa himpunan variabel lain (lihat acuan).

Akurasi persamaan dan konsistensi di sepanjang batas wilayah lebih dari cukup untuk penerapan teknik.

Informasi lebih lanjut tentang formulasi Tabel Uap IAPWS-IF97 (*IAPWS-IF97 Steam Tables*) dapat ditemukan di <http://www.thermo.ruhr-uni-bochum.de/en/prof-w-wagner/software/iapws-if97.html?id=172>.

#### Air Laut IAPWS-08

Paket Properti Air Laut IAPWS-08 (*IAPWS-08 Seawater*) didasarkan pada pustaka **Seawater-Ice-Air (SIA)**. Pustaka Seawater-Ice-Air (SIA) memuat subrutin **TEOS-10** untuk mengevaluasi beragam properti termodinamika air murni (memakai IAPWS-95), air laut (memakai IAPWS-08 untuk bagian garamnya), es Ih (memakai IAPWS-06) dan udara lembap (memakai Feistel dkk. (2010a), IAPWS (2010)).

**TEOS-10** didasarkan pada formulasi fungsi Gibbs yang dari fungsi itu semua properti termodinamika air laut (densitas, entalpi, entropi, kecepatan suara, dan seterusnya) dapat diturunkan secara konsisten secara termodinamika. TEOS-10 diadopsi oleh Intergovernmental Oceanographic Commission pada Sidang ke-25 bulan Juni 2009 untuk menggantikan EOS-80 sebagai deskripsi resmi properti air laut dan es dalam ilmu kelautan.

Perubahan penting dibandingkan praktik sebelumnya adalah bahwa TEOS-10 memakai Salinitas Absolut SA (fraksi massa garam dalam air laut) sebagai pengganti Salinitas Praktis SP (yang pada dasarnya merupakan ukuran konduktivitas air laut) untuk menggambarkan kandungan garam air laut. Salinitas laut kini memiliki satuan g/kg.

Salinitas Absolut (g/kg) adalah satuan konsentrasi SI. Properti termodinamika air laut, seperti densitas dan entalpi, kini dinyatakan dengan benar sebagai fungsi Salinitas Absolut dan bukan sebagai fungsi konduktivitas air laut. Variasi spasial komposisi air laut berarti bahwa Salinitas Absolut tidak sekadar sebanding dengan Salinitas Praktis; TEOS-10 memuat prosedur untuk mengoreksi efek tersebut.

Informasi lebih lanjut tentang pustaka SIA dapat ditemukan di <http://www.teos-10.org/software.htm>.

#### Black-Oil

Ketika fluida mengalir dari reservoir minyak bumi ke permukaan, tekanan dan suhu menurun. Hal ini memengaruhi kesetimbangan gas/cair dan properti fasa gas dan cair. Model black-oil memungkinkan estimasi hal-hal ini dari data masukan yang minimum.

Model black-oil memakai 2 pseudokomponen:

1.  Minyak, yang biasanya didefinisikan sebagai minyak yang diproduksi, pada kondisi tangki penyimpanan.

2.  Gas, yang didefinisikan sebagai gas yang diproduksi pada kondisi standar atmosfer.

Asumsi pemodelan dasarnya adalah bahwa gas dapat larut dalam fasa hidrokarbon cair, tetapi tidak ada minyak yang larut dalam fasa gas. Hal ini berarti bahwa komposisi fasa gas diasumsikan sama pada semua tekanan dan suhu.

Asumsi model black-oil masuk akal untuk campuran komponen berat dan ringan, seperti banyak minyak reservoir. Asumsi ini semakin buruk untuk campuran yang banyak mengandung komponen menengah (propana, butana), dan secara langsung menyesatkan untuk campuran komponen ringan dan menengah yang lazim ditemukan pada reservoir kondensat.

Di DWSIM, sekumpulan model menghitung properti fluida black oil sehingga dapat dipakai dalam simulasi proses. Fluida black-oil didefinisikan di DWSIM melalui sekumpulan properti minimum:

- Gravitas spesifik minyak (SGo) pada kondisi standar

- Gravitas spesifik gas (SGg) pada kondisi standar

- Rasio gas terhadap minyak (GOR) pada kondisi standar

- Sedimen Dasar dan Air (%)

Fluida black oil didefinisikan dan dibuat melalui alat **Pembuat Senyawa** (*Compound Creator*). Jika beberapa fluida black-oil ditambahkan ke simulasi, satu fluida dihitung (berdasarkan properti black-oil rata-rata) dan dipakai untuk menghitung kondisi kesetimbangan aliran dan properti fasa.

Paket Properti Black-Oil adalah paket yang disederhanakan untuk perhitungan proses cepat yang melibatkan fluida black-oil yang dijelaskan di atas. Semua properti yang dibutuhkan operasi unit dihitung berdasarkan empat properti dasar (SGo, SGg, GOR, dan BSW), sehingga hasil perhitungan tidak dapat dianggap presisi dalam hal apa pun. Hasilnya dapat menunjukkan kesalahan beberapa orde besaran jika dibandingkan dengan data dunia nyata.

Untuk simulasi fluida minyak bumi yang lebih akurat, gunakan alat karakterisasi minyak bumi yang tersedia di DWSIM bersama model Persamaan Keadaan seperti Peng-Robinson atau Soave-Redlich-Kwong.

#### CoolProp

CoolProp adalah pustaka C++ yang mengimplementasikan persamaan keadaan fluida murni dan semi-murni serta properti transpor untuk 114 komponen.

Pustaka CoolProp saat ini menyediakan data termofisika untuk 114 fluida kerja murni dan semi-murni. Sumber literatur untuk properti termodinamika dan transpor setiap fluida dirangkum dalam tabel pada Supporting Information yang tersedia pada acuan di atas.

Untuk Paket Properti CoolProp, DWSIM mengimplementasikan aturan pencampuran sederhana berdasarkan rata-rata fraksi massa untuk menghitung entalpi, entropi, kapasitas panas, dan densitas campuran (dan faktor kompresibilitas sebagai konsekuensinya). Untuk perhitungan kesetimbangan, DWSIM membutuhkan nilai koefisien fugasitas pada suhu dan tekanan sistem. Pada Paket Properti CoolProp, fasa uap dan cair dianggap ideal.

Informasi lebih lanjut tentang CoolProp dapat ditemukan di <http://www.coolprop.org>.

#### NRTL Elektrolit (eNRTL) {#sec:enrtl}

##### Ikhtisar {#ikhtisar-76}

Model Electrolyte Non-Random Two-Liquid (eNRTL) menghitung koefisien aktivitas untuk larutan elektrolit berair dengan memisahkan energi Gibbs berlebih menjadi dua kontribusi yang bersifat aditif :


<a id="eq:enrtl_split"></a>

\[
\ln\gamma_{i} = \ln\gamma_{i}^{\mathrm{LR}} + \ln\gamma_{i}^{\mathrm{SR}}\tag{1}
\]


dengan suku jarak jauh (LR) mewakili interaksi elektrostatik ion–ion melalui persamaan Pitzer–Debye–Hückel, dan suku jarak pendek (SR) menangkap efek komposisi lokal melalui kerangka NRTL.

##### Suku Jarak Jauh: Pitzer–Debye–Hückel

Kekuatan ionik dalam basis fraksi mol adalah


\[
I_{x} = \tfrac{1}{2}\sum_{i} x_{i} z_{i}^{2}
\]


dengan $x_{i}$ adalah fraksi mol dan $z_{i}$ adalah bilangan muatan spesies $i$.

Untuk sebuah *ion* $i$, kontribusi jarak jauh adalah 


<a id="eq:pdh_ion"></a>

\[
\ln\gamma_{i}^{\mathrm{PDH}} = -A_{\varphi}\, z_{i}^{2}
    \left[
      \frac{\sqrt{I_{x}}}{1+\rho\sqrt{I_{x}}}
      + \frac{2}{\rho}\ln\!\left(1+\rho\sqrt{I_{x}}\right)
    \right]\tag{2}
\]


dengan $\rho = 14.9$ Å adalah parameter pendekatan terdekat (nilai bawaan).

Untuk sebuah *pelarut* $s$:


\[
\ln\gamma_{s}^{\mathrm{PDH}} =
    \frac{2\,A_{\varphi}\,M_{s}}{\rho^{3}}
    \left[
      1 + \rho\sqrt{I_{x}}
      - \frac{1}{1+\rho\sqrt{I_{x}}}
      - 2\ln\!\left(1+\rho\sqrt{I_{x}}\right)
    \right]
\]


dengan $M_{s} = 0.018015$ kg/mol untuk air.

Parameter Debye–Hückel $A_{\varphi}$ (mol$^{1/2}$ kg$^{-1/2}$) bergantung pada suhu dan sifat pelarut:


\[
A_{\varphi} = \frac{1}{3}
    \left(\frac{2\pi N_{\mathrm{A}}\rho_{s}}{1000}\right)^{\!1/2}
    \left(\frac{e^{2}}{\varepsilon\, k_{\mathrm{B}}\, T}\right)^{\!3/2}
\]


dengan $N_{\mathrm{A}}$ adalah bilangan Avogadro, $\rho_{s}$ massa jenis pelarut (kg/m$^{3}$), $e$ muatan elementer, $\varepsilon$ konstanta dielektrik, dan $k_{\mathrm{B}}$ konstanta Boltzmann.

##### Suku Jarak Pendek: NRTL Komposisi Lokal

Kontribusi jarak pendek mengikuti teori dua cairan dari Renon & Prausnitz  yang diperluas ke elektrolit oleh Chen & Evans . Dua asumsi utama dipakai: (1) elektronetralitas lokal di sekitar setiap spesies pusat, dan (2) tolakan antar ion sejenis (ion bermuatan sama tidak bertetangga langsung).

Elemen matriks-$G$ NRTL adalah


\[
G_{ij} = \exp\!\left(-\alpha\,\tau_{ij}\right)
\]


dengan $\alpha = 0.2$ (nilai bawaan untuk pasangan molekul–ion) adalah parameter non-keacakan dan $\tau_{ij}$ adalah parameter energi interaksi biner.

###### Parameter air–elektrolit

Untuk satu garam $\ce{C_{\nu+}A_{\nu-}}$ yang terlarut dalam air, diperlukan dua parameter $\tau$ asimetris: $\tau_{w,ca}$ (air di sekitar pasangan kation–anion) dan $\tau_{ca,w}$ (pasangan ion di sekitar air). Ketergantungan suhu dinyatakan melalui bentuk Gibbs–Helmholtz tiga parameter dari Hossain, Bhattacharia dan Chen :


<a id="eq:tau_T"></a>

\[
\tau_{ij}(T) = \Delta g_{ij}
                + \Delta h_{ij}\!\left(\frac{1}{T} - \frac{1}{T_\mathrm{ref}}\right)
                + \Delta c_{p,ij}\!\left(\frac{T_\mathrm{ref}-T}{T} + \ln\frac{T}{T_\mathrm{ref}}\right)\tag{3}
\]


dengan $T_\mathrm{ref} = 298.15$ K. $\tau_{ij}$, $\Delta g_{ij}$ dan $\Delta c_{p,ij}$ berdimensi tak berdimensi; $\Delta h_{ij}$ memiliki satuan K. Pada $T = T_\mathrm{ref}$, ekspresi menyusut menjadi $\tau_{ij} = \Delta g_{ij}$, sehingga koefisien $\Delta g$ secara numerik identik dengan nilai $\tau_{w,ca}$ dan $\tau_{ca,w}$ pada suhu acuan.

###### Koefisien aktivitas untuk pelarut



\[
\ln\gamma_{m}^{\mathrm{SR}}
  = \sum_{c,a} \left(x_{c} + x_{a}\right)
    \left(
      \frac{x_{m}\,G_{m,c}\,\delta\tau_{m,c}}{D_{c}}
      +\frac{x_{m}\,G_{m,a}\,\delta\tau_{m,a}}{D_{a}}
    \right)
\]


dengan $\delta\tau_{m,c} = \tau_{m,c} - \sum_{j} x_{j} G_{j,c}\tau_{j,c} / D_{c}$, $D_{c} = x_{m} G_{m,c} + x_{a} G_{a,c}$, dan analog untuk anion.

###### Koefisien aktivitas untuk kation



\[
\ln\gamma_{c}^{\mathrm{SR}}
  = \sum_{m,a} \frac{G_{m,c}}{D}
    \left(\tau_{m,c} - \frac{\sum_{j} x_{j} G_{j,c}\tau_{j,c}}{D}\right),
  \qquad
  D = \sum_{m} x_{m} G_{m,c} + \sum_{a'} x_{a'} G_{a',c}
\]


Ekspresi untuk anion bersifat simetris, dengan peran kation dan anion dipertukarkan.

##### Koefisien Aktivitas Ionik Rata-rata

Koefisien aktivitas ionik rata-rata untuk garam $\mathrm{C}_{\nu_{+}}\mathrm{A}_{\nu_{-}}$ adalah


\[
\ln\gamma_{\pm} =
    \frac{\nu_{+}\ln\gamma_{c} + \nu_{-}\ln\gamma_{a}}{\nu_{+} + \nu_{-}}
\]


##### Parameter

| Simbol | Deskripsi | Nilai bawaan |
|:---|:---|:---|
| $\alpha$ | Parameter non-keacakan (molekul–ion) | 0.2 |
| $\varepsilon$ | Konstanta dielektrik pelarut | 78.54 |
| $\rho_{s}$ | Massa jenis pelarut (kg/m$^{3}$) | 997.0 |
| $\rho$ | Parameter pendekatan terdekat Pitzer–DH (Å) | 14.9 |
| $\tau_{w,ca}$ | Parameter energi air–elektrolit | hasil fitting |
| $\tau_{ca,w}$ | Parameter energi elektrolit–air | hasil fitting |
| $\Delta g_{ij}$ | Koefisien energi Gibbs dari $\tau_{ij}(T)$ | hasil fitting |
| $\Delta h_{ij}$ | Koefisien entalpik dari $\tau_{ij}(T)$ (K) | hasil fitting |
| $\Delta c_{p,ij}$ | Koefisien kapasitas panas dari $\tau_{ij}(T)$ | hasil fitting |
| $T_\mathrm{ref}$ | Suhu acuan untuk $\tau_{ij}(T)$ | 298.15 K |

Parameter model eNRTL

##### Rentang Validitas dan Validasi {#sec:enrtl_validity}

| Properti | Rentang yang direkomendasikan |
|:---|:---|
| Suhu | 273–473 K (0–200 $^{\circ}$C) untuk set parameter dasar |
| Kekuatan ionik | 0–6 mol/kg untuk garam hasil fitting; hingga kejenuhan jika sudah divalidasi |
| Tekanan | 1–500 bar (tanpa parameter tekanan eksplisit; memakai uap gas ideal) |
| Pelarut | Hanya air (perluasan pelarut campuran belum diimplementasikan) |
| Kesetimbangan asam–basa | Ditangani melalui reaksi kesetimbangan yang didefinisikan di flowsheet |

Selubung operasi yang direkomendasikan untuk eNRTL

###### Basis data parameter

Implementasi eNRTL di DWSIM dilengkapi berkas parameter JSON `enrtl_parameters.json` yang memuat **137 pasangan $\tau$ air–elektrolit**: 45 dari hasil fitting Chen & Evans  asli (NaCl, KCl, LiCl, HCl, NaBr, KBr, NaI, NaOH, KOH, NaNO$_3$, KNO$_3$, NH$_4$Cl, Na$_2$SO$_4$, K$_2$SO$_4$, CaCl$_2$, MgCl$_2$, BaCl$_2$, MgSO$_4$, CaSO$_4$, H$_2$SO$_4$, ditambah 25 pasangan tambahan 1–1, 1–2, 2–1, 3–1) dan 92 entri hasil fitting otomatis yang diturunkan dari parameter Pitzer garam tunggal Kim & Frederick  (halida logam transisi, perklorat, nitrat, sulfat, dan beberapa garam oksoanion 1–1 pilihan). Ketergantungan suhu dikodekan dengan bentuk tiga parameter pada Pers. [3](#eq:tau_T) jika tersedia data kalorimetri hasil pengukuran; jika tidak, koefisien $\Delta h$ dan $\Delta c_{p}$ bernilai nol secara bawaan.

###### Bidang aplikasi

- **Kimia air pendingin dan air proses:** larutan elektrolit campuran encer untuk analisis pH, konduktivitas dan prekursor korosi.

- **Penanganan brine dan proses geotermal:** aliran klorida dan sulfat Na/K/Ca/Mg pekat hingga batas validitas $\sim$<!-- -->6 mol/kg.

- **Pengolahan gas asam dengan elektrolit kuat:** sistem air asam dan amonia–karbonat tempat reaksi disosiasi ditambahkan ke set reaksi flowsheet.

- **Kristalisasi garam:** flowsheet kristalisasi fraksional yang digabungkan dengan solver kesetimbangan, yang menampilkan reaksi pengendapan $\Delta G^{\circ}$.

###### Validasi terhadap $\gamma_{\pm}$ eksperimen

Untuk garam pada set `water_electrolyte_pairs`, implementasi mereproduksi korelasi Chen–Evans yang dipublikasikan dengan presisi numerik. Untuk subset Kim–Frederick hasil fitting otomatis, residual terhadap data isopiestik / EMF dari Robinson & Stokes  umumnya $\chi^{2} < 10^{-2}$ pada $m = 0.05\,m_{\max}$ hingga $0.95\,m_{\max}$ ($m_{\max}$ adalah molalitas kejenuhan terdokumentasi masing-masing garam), dengan deviasi terburuk terbatas pada ekor $m$ tinggi untuk sistem berpasangan ion kuat (terutama FeCl$_3$, ZnBr$_2$, ZnI$_2$).

###### Pitzer sebagai cadangan untuk pasangan tanpa parameter

Jika garam yang ditemui saat runtime tidak memiliki entri $\tau$ di `enrtl_parameters.json` tetapi set parameter garam tunggal Pitzer tersedia di berkas pendamping `pitzer_parameters.json` (lihat Bagian [Basis Data Parameter Garam Tunggal Pitzer (`pitzer_parameters.json`)](#sec:pitzer_database)), paket properti mengeluarkan peringatan ke log flowsheet yang menyebutkan pasangan tersebut dan melaporkan nilai $\beta^{0}$, $\beta^{1}$, $C^{\varphi}$ Pitzer yang tersedia. Pasangan yang tidak dikenal itu selain itu menyumbang $\tau = 0$ pada suku jarak pendek (kontribusi residual ideal; hanya suku jarak jauh Pitzer–Debye–Hückel yang aktif).

#### UNIQUAC Diperluas {#sec:exuniquac}

##### Ikhtisar {#ikhtisar-77}

Model UNIQUAC Diperluas (*Extended UNIQUAC*) dari Thomsen dkk.  menghitung koefisien aktivitas untuk air dan spesies ionik dalam larutan elektrolit berair. Model ini menambahkan suku elektrostatik Debye–Hückel yang diperluas ke ekspresi UNIQUAC standar :


<a id="eq:uniquac_split"></a>

\[
\ln\gamma_{i} =
    \ln\gamma_{i}^{\mathrm{comb}}
    + \ln\gamma_{i}^{\mathrm{res}}
    + \ln\gamma_{i}^{\mathrm{DH}}\tag{4}
\]


##### Suku Kombinatorial

Suku kombinatorial (entropik) memiliki bentuk UNIQUAC standar:


\[
\ln\gamma_{i}^{\mathrm{comb}}
  = \ln\frac{\Phi_{i}}{x_{i}}
    + 1 - \frac{\Phi_{i}}{x_{i}}
    - \frac{Z}{2}\,q_{i}
      \left[\ln\frac{\Theta_{i}}{\Phi_{i}} + 1 - \frac{\Theta_{i}}{\Phi_{i}}\right]
\]


dengan $Z = 10$ adalah bilangan koordinasi kisi,


\[
\Phi_{i} = \frac{r_{i}\,x_{i}}{\displaystyle\sum_{j} r_{j}\,x_{j}},
  \qquad
  \Theta_{i} = \frac{q_{i}\,x_{i}}{\displaystyle\sum_{j} q_{j}\,x_{j}}
\]


dan $r_{i}$, $q_{i}$ masing-masing adalah parameter volume dan luas permukaan UNIQUAC.

###### Koreksi pengenceran tak hingga untuk ion

Ion memakai konvensi acuan tak simetris (McInnes). Suku kombinatorial pengenceran tak hingga dievaluasi pada $x_{\mathrm{w}} = 1$:


\[
\ln\gamma_{i}^{\mathrm{comb},\infty}
  = \ln\frac{r_{i}}{r_{\mathrm{w}}}
    + 1 - \frac{r_{i}}{r_{\mathrm{w}}}
    - \frac{Z}{2}\,q_{i}
      \left[
        \ln\frac{q_{i}/q_{\mathrm{w}}}{r_{i}/r_{\mathrm{w}}}
        + 1 - \frac{q_{i}/q_{\mathrm{w}}}{r_{i}/r_{\mathrm{w}}}
      \right]
\]


##### Suku Residual

Suku residual (entalpik) adalah


\[
\ln\gamma_{i}^{\mathrm{res}} = q_{i}
    \left[
      1 - \ln\!\left(\sum_{j}\Theta_{j}\,\psi_{ji}\right)
        - \sum_{j}\frac{\Theta_{j}\,\psi_{ij}}{\sum_{k}\Theta_{k}\,\psi_{kj}}
    \right]
\]


dengan parameter interaksi segmen UNIQUAC adalah


\[
\psi_{ji}(T) = \exp\!\left(-\frac{u_{ji}(T) - u_{ii}(T)}{T}\right)
\]


dengan ketergantungan suhu linear pada energi interaksi:


<a id="eq:uT"></a>

\[
u_{ij}(T) = u_{ij}^{0} + u_{ij}^{T}\,(T - 298.15)\tag{5}
\]


Koreksi pengenceran tak hingga yang sama diterapkan pada ion: $\ln\gamma_{i}^{\mathrm{res},*} =
 \ln\gamma_{i}^{\mathrm{res}} - \ln\gamma_{i}^{\mathrm{res},\infty}$.

##### Suku Elektrostatik Debye–Hückel

Mengikuti formulasi Debye–Hückel yang diperluas dari Sander dkk. , kontribusi elektrostatik adalah:

Untuk sebuah *ion* $i$:


<a id="eq:dh_ion"></a>

\[
\ln\gamma_{i}^{\mathrm{DH}}
  = -\frac{A(T)\,z_{i}^{2}\,\sqrt{I_{x}}}{1 + b\sqrt{I_{x}}}\tag{6}
\]


Untuk *air*:


<a id="eq:dh_water"></a>

\[
\ln\gamma_{\mathrm{w}}^{\mathrm{DH}}
  = \frac{2\,A(T)\,M_{\mathrm{w}}}{b^{3}}
    \left[
      1 + b\sqrt{I_{x}}
      - \frac{1}{1+b\sqrt{I_{x}}}
      - 2\ln\!\left(1+b\sqrt{I_{x}}\right)
    \right]\tag{7}
\]


dengan $b = 1.5$ (kg/mol)$^{1/2}$ dan $M_{\mathrm{w}} = 0.018015$ kg/mol.

Parameter Debye–Hückel $A(T)$ diberikan oleh fitting polinomial yang berlaku dari 240 K hingga 540 K :


<a id="eq:A_T"></a>

\[
A(T) = 1.131 + 1.335\times10^{-3}(T-273.15) + 1.164\times10^{-5}(T-273.15)^{2}\tag{8}
\]


Kekuatan ionik berbasis fraksi mol adalah


\[
I_{x} = \tfrac{1}{2}\sum_{i} x_{i}\,z_{i}^{2}
\]


##### Konvensi Acuan untuk Ion

Untuk spesies ionik, koefisien aktivitas total memakai normalisasi tak simetris (pengenceran tak hingga):


\[
\ln\gamma_{i}^{*} =
    \bigl(\ln\gamma_{i}^{\mathrm{comb}} - \ln\gamma_{i}^{\mathrm{comb},\infty}\bigr)
    + \bigl(\ln\gamma_{i}^{\mathrm{res}} - \ln\gamma_{i}^{\mathrm{res},\infty}\bigr)
    + \ln\gamma_{i}^{\mathrm{DH}}
\]


Air memakai konvensi simetris (Raoult): $\ln\gamma_{\mathrm{w}} =
 \ln\gamma_{\mathrm{w}}^{\mathrm{comb}}
 + \ln\gamma_{\mathrm{w}}^{\mathrm{res}}
 + \ln\gamma_{\mathrm{w}}^{\mathrm{DH}}$.

##### Parameter

| Simbol | Deskripsi | Nilai bawaan / sumber |
|:---|:---|:---|
| $Z$ | Bilangan koordinasi | 10 |
| $r_{i}$ | Parameter volume UNIQUAC | Thomsen (1997) |
| $q_{i}$ | Parameter luas permukaan UNIQUAC | Thomsen (1997) |
| $u_{ij}^{0}$ | Energi interaksi dasar (K) | hasil fitting |
| $u_{ij}^{T}$ | Koefisien suhu dari $u_{ij}$ | hasil fitting |
| $b$ | Parameter $b$ Debye–Hückel (kg/mol)$^{1/2}$ | 1.5 |
| $A_{0},A_{1},A_{2}$ | Koefisien polinomial dari $A(T)$ | Pers. [8](#eq:A_T) |

Parameter model UNIQUAC Diperluas

##### Rentang Validitas dan Validasi {#sec:exuniquac_validity}

| Properti | Rentang yang direkomendasikan |
|:---|:---|
| Suhu | 273–473 K (0–200 $^{\circ}$C) untuk set dasar Thomsen 1997 |
|  | hingga 523 K (250 $^{\circ}$C) untuk sistem yang tercakup oleh García 2005–2006 |
| Kekuatan ionik | 0–6 mol/kg untuk set dasar 12 ion |
|  | 0–3 mol/kg untuk logam transisi (jika ditambahkan dari Hashemi 2017) |
| Tekanan | 1–1000 bar ($K_{sp}$ bergantung tekanan melalui García 2006 Tabel 5) |
| Pelarut | air + metanol + etanol + 1-/2-propanol + 1-/2-butanol |
|  | \+ i-/t-butanol + MEA + MDEA |

Selubung operasi yang direkomendasikan untuk UNIQUAC Diperluas

###### Cakupan basis data parameter

Berkas parameter JSON yang dikirimkan bersama program `ExtendedUNIQUAC_Parameters.json` memuat:

- **31 spesies dengan nilai $r,q$ lengkap:** set dasar 12 ion Thomsen 1997 (H$_2$O, H$^{+}$, Na$^{+}$, K$^{+}$, NH$_4^{+}$, Cl$^{-}$, SO$_4^{2-}$, HSO$_4^{-}$, NO$_3^{-}$, OH$^{-}$, CO$_3^{2-}$, HCO$_3^{-}$, S$_2$O$_8^{2-}$); perluasan alkali tanah Ca$^{2+}$, Ba$^{2+}$, Sr$^{2+}$, Mg$^{2+}$ (García 2005, 2006); Cs$^{+}$ (Pereda 2000); tujuh alkohol yaitu metanol, etanol, 1-/2-propanol, 1-/2-/i-/t-butanol (Thomsen 2004B ); CO$_2$(aq) dan H$_2$NCOO$^{-}$ (Faramarzi 2009 ); serta lima spesies alkanolamina yaitu MEA, MEAH$^{+}$, MEA-karbamat, MDEA, MDEAH$^{+}$.

- **$\sim$<!-- -->120 parameter interaksi biner** ($u_{ij}^{0},
          u_{ij}^{T}$): suku kation–anion, kation–netral, anion–netral, ion–pelarut dan interaksi diri yang mencakup kombinasi spesies yang benar-benar difitting dalam publikasi sumber.

- **Parameter ketergantungan tekanan** ($\alpha$, $\beta$ pada $\ln K_{sp}(P)/K_{sp}(P_{0}) = \alpha\,(P{-}P_{0}) +
          \beta\,(P{-}P_{0})^{2}$) untuk BaSO$_4$, SrSO$_4$, CaSO$_4$, CaSO$_4{\cdot}2$H$_2$O, NaCl dan CaCO$_3$ dari García 2006 Tabel 5.

- **Data termodinamika keadaan standar** ($\Delta G_{f}^{\circ}$, $\Delta H_{f}^{\circ}$, $C_{p}^{\circ}(T)$) untuk setiap spesies, konsisten dengan tabel NBS asli dari Wagman .

###### Bidang aplikasi

- **Prediksi pembentukan kerak geotermal:** indeks kejenuhan CaSO$_4$, BaSO$_4$, SrSO$_4$, CaCO$_3$, MgCO$_3$ dalam air produksi pada $T,P$ lapangan (García 2005, 2006).

- **Kristalisasi industri:** kristalisasi fraksional Na$_2$SO$_4{\cdot}10$H$_2$O, K$_2$SO$_4$, NaHCO$_3$ dan hidrat Thomsen 1997 lainnya dengan kesetimbangan padat–cair–uap yang rigorus.

- **Proses garam dengan pelarut campuran:** sistem metanol-, etanol- dan butanol-air-garam untuk kristalisasi dengan pemindahan pelarut (Iliuta 2000 , Thomsen 2004B ).

- **Penangkapan CO$_2$ pascapembakaran:** pemodelan absorber/stripper MEA dan MDEA berair dengan spesiasi MEA-karbamat yang eksplisit (Faramarzi 2009 ).

- **Pengolahan gas asam dalam amina campuran:** campuran MEA–MDEA untuk penyisihan H$_2$S/CO$_2$ secara selektif.

###### Validasi silang terhadap sumber primer

Set parameter yang dikirimkan telah diperiksa silang baris demi baris terhadap publikasi aslinya: nilai $r,q$ untuk set dasar 12 ion sama persis dengan tesis Thomsen 1997 Tabel 1 (misalnya $r_{\mathrm{Na^{+}}} = 1.4034$, $q_{\mathrm{Cl^{-}}} = 10.197$); nilai $u_{ij}^{0}$ mereproduksi tesis Tabel 2 dan 3 hingga semua desimal yang ditampilkan (misalnya $u^{0}(\mathrm{H_2O,Na^{+}}) = 733.286$, $u^{0}(\mathrm{Na^{+},Cl^{-}}) = 1443.23$); perluasan alkohol dan alkanolamina sesuai dengan Thomsen 2004B dan Faramarzi 2009 dalam batas pembulatan.

###### Catatan konvensi: logam transisi

Untuk kation Fe$^{2+/3+}$, Cu$^{2+}$, Zn$^{2+}$, Ni$^{2+}$, Co$^{2+}$, Mn$^{2+}$, Cd$^{2+}$, Pb$^{2+}$, Ag$^{+}$, Al$^{3+}$, Cr$^{3+}$ dan logam berat sejenis, JSON **tidak** memuat parameter konvensi Thomsen (satu-satunya fitting UNIQUAC Diperluas yang dipublikasikan untuk spesies ini ada pada Hashemi 2017 , yang memakai konvensi H$^{+}$ tidak standar yang tidak kompatibel dengan set parameter lainnya). Pada saat runtime, nilai $u_{ij}$ yang hilang bernilai nol secara bawaan, sehingga logam transisi hanya berkontribusi melalui suku jarak jauh Pitzer–Debye–Hückel dan cadangan kombinatorial $r{=}q{=}1$. Gunakan model eNRTL untuk ion ini, karena nilai $\tau$ turunan Pitzer tersedia di sana.

#### Air Asam (Model Edwards) {#sec:sourwater}

##### Ikhtisar {#ikhtisar-78}

Model Air Asam (*Sour Water*) didasarkan pada kerangka VLE berbasis fugasitas dari Edwards, Maurer, Newman dan Prausnitz . Model ini ditujukan untuk sistem berair yang mengandung $\ce{H2S}$, $\ce{NH3}$, $\ce{CO2}$, dan $\ce{HCN}$ yang terlarut dalam air. Koefisien aktivitas untuk spesies molekuler terlarut dihitung dengan ekspresi Margules–Pitzer yang disederhanakan. Paket ini menemukan kelima senyawa berdasarkan nama (`Water`, `Hydrogen sulfide`, `Ammonia`, `Carbon dioxide`, `Hydrogen cyanide`); sebuah aliran dapat memuat sembarang subset dari senyawa tersebut, dalam urutan apa pun, bersama senyawa lain.

##### Kesetimbangan Uap–Cair

Hubungan VLE untuk setiap spesies molekuler yang mudah menguap adalah


<a id="eq:sw_vle"></a>

\[
p_{i} = H_{i}(T)\,c_{i}\,\gamma_{i}\tag{9}
\]


dengan $H_{i}(T)$ adalah konstanta Henry (Pa$\cdot$m$^{3}$/mol), $c_{i}$ (mol/m$^{3}$) konsentrasi bentuk molekuler (tak terdisosiasi) dari spesies, dan $\gamma_{i}$ koefisien aktivitas. Konsentrasi total diambil dari fraksi mol cairan sebagai $55\,500\,x_{i}/x_{w}$ mol/m$^{3}$ (larutan encer), dan bentuk molekuler adalah fraksi $\alpha_{0}$ darinya yang diberikan oleh model spesiasi di bawah. Air mengikuti tekanan uapnya.

##### Koefisien Aktivitas

Mengikuti Edwards dkk. , koefisien aktivitas setiap spesies molekuler terlarut bergantung pada kekuatan ionik melalui ekspresi Pitzer yang disederhanakan:


<a id="eq:beta_I"></a>

\[
\ln\gamma_{i} = \beta_{i}\,I\tag{10}
\]


dengan $I$ (mol/kg) adalah kekuatan ionik dan $\beta_{i}$ adalah parameter interaksi molekul–ion empiris. Nilai dari Edwards dkk.  tercantum pada Tabel [1](#tab:beta).



<a id="tab:beta"></a>



| Spesies      | $\beta_{i}$ |
|:-------------|:-------------:|
| $\ce{H2S}$ |  $-0.324$   |
| $\ce{NH3}$ |  $-0.190$   |
| $\ce{CO2}$ |  $-0.292$   |
| $\ce{HCN}$ |  $-0.160$   |

Tabel 1: Parameter interaksi molekul–ion $\beta_{i}$ (kg/mol)



##### Kekuatan Ionik

Kekuatan ionik pada fasa cair adalah


<a id="eq:ionic_strength"></a>

\[
I = \tfrac{1}{2}\sum_{i} c_{i}\,z_{i}^{2}\tag{11}
\]


dengan penjumlahan dilakukan atas semua spesies ionik. Untuk sistem air asam ($\ce{HS-}$, $\ce{S^{2-}}$, $\ce{NH4+}$, $\ce{HCO3-}$, $\ce{CO3^{2-}}$, $\ce{CN-}$, $\ce{H+}$, $\ce{OH-}$):


\[
I = \tfrac{1}{2}\!\left(
      c_{\ce{HS-}}
    + 4\,c_{\ce{S^{2-}}}
    + c_{\ce{NH4+}}
    + c_{\ce{HCO3-}}
    + 4\,c_{\ce{CO3^{2-}}}
    + c_{\ce{CN-}}
    + c_{\ce{H+}}
    + c_{\ce{OH-}}
  \right)
\]


##### Model Spesiasi

Konsentrasi ionik dihitung dari konsentrasi total gas terlarut dan pH larutan melalui fraksi disosiasi. Dengan $h = 10^{-\mathrm{pH}}$ mol/L:

###### Sistem $\ce{H2S}$:



\[
\alpha_{0}^{\ce{H2S}} = \frac{1}{D_{\ce{H2S}}},
  \quad
  \alpha_{1}^{\ce{H2S}} = \frac{K_{a1}/h}{D_{\ce{H2S}}},
  \quad
  \alpha_{2}^{\ce{H2S}} = \frac{K_{a1}\,K_{a2}/h^{2}}{D_{\ce{H2S}}}
\]


dengan $D_{\ce{H2S}} = 1 + K_{a1}/h + K_{a1}\,K_{a2}/h^{2}$. Ekspresi analog berlaku untuk sistem $\ce{CO2}$ dan $\ce{HCN}$.

###### Sistem $\ce{NH3}$:



\[
\alpha_{\ce{NH3}} = \frac{1}{1 + h/K_{a}^{\ce{NH4+}}},
  \qquad
  \alpha_{\ce{NH4+}} = \frac{h/K_{a}^{\ce{NH4+}}}{1 + h/K_{a}^{\ce{NH4+}}}
\]


##### Ketergantungan Konstanta Kesetimbangan pada Suhu

Semua konstanta kesetimbangan dikoreksi terhadap suhu melalui persamaan van’t Hoff:


\[
K(T) = K_{25}\exp\!\left[
    -\frac{\Delta H_{\mathrm{rxn}}}{R}
    \left(\frac{1}{T} - \frac{1}{298.15}\right)
  \right]
\]


Tabel [2](#tab:sw_keq) mencantumkan konstanta acuan, dari Edwards dkk. , serta entalpi reaksi beserta sumbernya.



<a id="tab:sw_keq"></a>



| Reaksi | $K_{25}$ | $\Delta H_{\mathrm{rxn}}$ (J/mol) | Sumber $\Delta H_{\mathrm{rxn}}$ |
|:---|:---|:---|:---|
| $\ce{H2S <=> H+ + HS-}$ | $1.02\times10^{-7}$ | $+22{,}100$ |  |
| $\ce{HS- <=> H+ + S^{2-}}$ | $1.30\times10^{-14}$ | $+50{,}600$ |  |
| $\ce{NH3 + H2O <=> NH4+ + OH-}$ | $1.80\times10^{-5}$ | $+3{,}860$ |  |
| $\ce{CO2 + H2O <=> H+ + HCO3-}$ | $4.30\times10^{-7}$ | $+9{,}150$ |  |
| $\ce{HCO3- <=> H+ + CO3^{2-}}$ | $4.70\times10^{-11}$ | $+14{,}900$ |  |
| $\ce{HCN <=> H+ + CN-}$ | $6.20\times10^{-10}$ | $+43{,}500$ |  |
| $\ce{H2O <=> H+ + OH-}$ | $1.01\times10^{-14}$ | $+55{,}800$ |  |

Tabel 2: Konstanta kesetimbangan dan entalpi reaksi pada 25 °C



Entalpi $\ce{NH3}$ adalah $\Delta H(K_{w}) - \Delta H(\ce{NH4+ <=> NH3 + H+})
= 55.81 - 51.95$ kJ/mol: $K_{b}$ naik sekitar 1.2 kali lipat antara 25 dan 100 °C.

Konstanta Henry mengikuti $H_{i}(T) = H_{i,25}\exp\!\left[-C_{H,i}\left(1/T - 1/298.15\right)\right]$, dengan nilai pada Tabel [3](#tab:sw_henry). $H_{25}$ untuk $\ce{H2S}$ dan $\ce{CO2}$ berasal dari kelarutannya pada 25 °C dan 1 atm (0.10 dan 0.034 mol/L).



<a id="tab:sw_henry"></a>



| Spesies | $H_{25}$ (Pa$\cdot$m$^{3}$/mol) | $C_{H}$ (K) | Sumber |
|:---|:---|:---|:---|
| $\ce{H2S}$ | $1013$ | 2100 | kelarutan; $C_{H}$ |
| $\ce{NH3}$ | $1.76$ | 4100 | ; $C_{H}$ |
| $\ce{CO2}$ | $2980$ | 2400 | kelarutan; $C_{H}$ |
| $\ce{HCN}$ | $8.4$ | 5000 | ; $C_{H}$ |

Tabel 3: Konstanta Henry pada 25 °C untuk model air asam



##### Perhitungan Flash

Nilai $K$ bergantung pada komposisi cairan melalui spesiasi, sehingga rutin flash pada paket ini memperhitungkan ketergantungan tersebut:

- **Flash PT:** substitusi berurutan pada nilai $K$ dengan persamaan Rachford–Rice. Uji satu fasa memakai cairan yang menjadi kesetimbangan bagi masing-masing fasa: umpan itu sendiri pada titik gelembung, cairan awal $z/K$ pada titik embun.

- **Titik gelembung dan titik embun:** akar dari $\sum_{i} z_{i}K_{i}(\boldsymbol{z}) = 1$ dan $\sum_{i} z_{i}/K_{i}(\boldsymbol{x}_{\mathrm{dew}}) = 1$, dengan cairan awal $\boldsymbol{x}_{\mathrm{dew}}$ ditemukan melalui substitusi berurutan. Kedua penjumlahan bersifat monoton terhadap $T$ dan $\ln P$; setiap akar dibatasi dari perkiraan awal lalu dibagi dua secara berulang.

- **Flash PV dan TV:** untuk fraksi uap di antara 0 dan 1, suhu (atau tekanan) dicari dengan pembagian dua di antara titik gelembung dan titik embun pada fraksi uap flash PT.

Untuk umpan stripper dengan 0.6 mol/kg $\ce{NH3}$ dan 0.45 mol/kg $\ce{H2S}$, tekanan gelembung pada 40 °C adalah 0.22 bar dan suhu gelembung pada 1 atm adalah 72 °C.

#### Konvensi Fugasitas Fasa Uap {#sec:vapor_fugacity_mode}

Setiap paket properti elektrolit mewarisi pengaturan `VaporPhaseFugacityCalculationMode` dari kelas dasar `PropertyPackage` pada inti DWSIM. Tersedia dua mode:

| Mode | $\varphi_{i}^{V}(T,P,\boldsymbol{y})$ | Rentang tekanan yang direkomendasikan |
|:---|:---|:---|
| `Ideal` (bawaan) | $1$ untuk non-ion, $10^{10}$ untuk ion/garam | $\lesssim 10$ bar |
| `PengRobinson` | dievaluasi melalui EOS `ThermoPlugs.PR` | hingga $\sim$<!-- -->200 bar |

Pilihan koefisien fugasitas fasa uap

##### Perilaku mode menurut paket

| Paket properti | Perilaku fugasitas uap |
|:---|:---|
| NRTL Elektrolit | Beralih antara Ideal dan PR melalui helper |
| UNIQUAC Diperluas | Beralih antara Ideal dan PR melalui helper |
| Air Asam (Edwards) | Beralih antara Ideal dan PR melalui helper |
| H$_2$O–HCl (Pitzer) | Beralih antara Ideal dan PR melalui helper |
|  | \+ koreksi Poynting pada $p_{\mathrm{HCl}}$ apa pun modenya |
| Glikol (TEG/MEG/DEG) | Mewarisi pengiriman `ActivityCoefficientPropertyPackage` dasar (PR secara bawaan) |
| Penangkapan CO$_2$ | EOS Peng–Robinson (selalu gas nyata) |
| Penyimpanan CO$_2$ | EOS Peng–Robinson dengan $k_{ij}(\ce{CO2}\text{--}\ce{H2O}) = 0.193$ (selalu gas nyata) |

Cara setiap PP elektrolit menghormati mode fugasitas uap

###### Kapan perlu beralih

Mode `Ideal` bawaan sesuai untuk sebagian besar aplikasi elektrolit, yaitu ketika fasa uap berisi uap air dan sedikit gas asam terlarut ($\ce{CO2}$, $\ce{H2S}$, $\ce{HCl}$, $\ce{NH3}$) pada tekanan total mendekati atmosfer. Beralih ke `PengRobinson` direkomendasikan jika:

- Tekanan total melebihi $\sim$<!-- -->30 bar (pengolahan gas asam, kimia kepala sumur geotermal, injeksi air dalam).

- Uap berisi fraksi mol CO$_2$, N$_2$, metana, atau gas lain yang penyimpangannya dari idealitas tidak dapat diabaikan.

- Validasi silang terhadap pengukuran proses pada tekanan tinggi menunjukkan bahwa asumsi gas ideal memprediksi partisi gas asam pada fasa gas terlalu rendah lebih dari $\sim$<!-- -->5 %.

Pengaturan ini ditampilkan pada tab pengaturan PP standar (editor lintas platform memakai `EditPP.PopulateCrossPlatformEditor`); pengaturan ini disimpan di XML flowsheet melalui hook `SaveData` yang diwarisi pada elemen `<VaporPhaseFugacityCalculationMode>`.

###### Catatan implementasi

Helper bersama `DWSIM.Extensions.PropertyPackages.Electrolytes.PropertyPackages.VaporFugacityHelper.Calculate` mengemas pengiriman tersebut: ketika modenya `Ideal`, helper mengembalikan $\varphi = 1$; ketika modenya `PengRobinson`, helper membuat instans `DWSIM.Thermodynamics.PropertyPackages.ThermoPlugs.PR` dan memanggil rutin `CalcLnFug`-nya dengan larik $T_{c}$, $P_{c}$, $\omega$ dan $k_{ij}$ milik paket properti. Ion dan garam selalu menerima nilai penanda $10^{10}$ apa pun modenya, yang cukup untuk mengeluarkannya dari fasa uap pada algoritma flash standar mana pun.

#### Entalpi Berlebih dan Kapasitas Panas {#sec:gE_deriv}

Ketiga model koefisien aktivitas (eNRTL, UNIQUAC Diperluas, dan model Edwards) mengimplementasikan antarmuka yang sama dan menyediakan properti berlebih turunan melalui diferensiasi numerik.

Entalpi berlebih molar diperoleh dari persamaan Gibbs–Helmholtz:


\[
H^{\mathrm{E}} = -RT^{2} \sum_{i} x_{i}\,\frac{\partial\ln\gamma_{i}}{\partial T}
  \approx -RT^{2} \sum_{i} x_{i}\,
    \frac{\gamma_{i}(T+\varepsilon) - \gamma_{i}(T)}{\varepsilon}
\]


dan kapasitas panas berlebih molar melalui diferensiasi numerik kedua:


\[
C_{p}^{\mathrm{E}} = \frac{\partial H^{\mathrm{E}}}{\partial T}
  \approx \frac{H^{\mathrm{E}}(T+\varepsilon) - H^{\mathrm{E}}(T)}{\varepsilon}
\]


dengan $\varepsilon = 0.001$ K pada kedua kasus.

#### Properti Transpor Fasa Berair {#sec:transport}

Ion terlarut mengubah properti transpor pelarut berair. Korelasi aditif ion berikut diterapkan sebagai faktor koreksi pengali pada viskositas dan konduktivitas termal pelarut tanpa ion: aturan pencampuran dasarnya (`AUX_LIQVISCm` dan `AUX_CONDTL`) dievaluasi atas senyawa yang bukan ion maupun garam (air dan zat terlarut molekuler), dengan fraksinya dinormalisasi ulang. Cairan tanpa ion mempertahankan nilai dari aturan pencampuran.

##### Viskositas: Persamaan Jones–Dole {#sec:jones_dole}

Persamaan Jones–Dole , dengan perluasan Kaminsky , menghubungkan viskositas larutan elektrolit dengan nilai pelarut murni $\eta_{0}$:


<a id="eq:jones_dole"></a>

\[
\frac{\eta}{\eta_{0}}
  = 1
    + A\sqrt{I}
    + \sum_{i} B_{i}(T)\,c_{i}
    + D\,c^{2}\tag{12}
\]


dengan $I$ (mol/L) adalah kekuatan ionik, $c_{i}$ (mol/L) konsentrasi molar ion $i$, $c = \tfrac{1}{2}\sum_{i} c_{i}$ konsentrasi elektrolit (konsentrasi garam pada elektrolit 1:1), $A$ koefisien elektrostatik Falkenhagen, $B_{i}$ *koefisien-B* Jones–Dole yang spesifik untuk ion, dan $D$ koefisien kuadratik empiris Kaminsky. Untuk NaCl 1 mol/kg pada 25 °C, paket ini memberikan 0.979 mPa$\cdot$s, sedangkan hasil pengukuran adalah 0.974 mPa$\cdot$s.

###### Koefisien Falkenhagen

Dipakai ekspresi pendekatan yang bergantung pada suhu: $A \approx 0.005\sqrt{298.15/T}$. Untuk elektrolit 1:1 yang tipikal pada 25 °C, suku $A\sqrt{I}$ menyumbang kurang dari 0.5% dan hanya signifikan pada konsentrasi yang sangat rendah .

###### Koefisien Kaminsky

Rata-rata global $D = 0.007$ L$^{2}$/mol$^{2}$ dipakai untuk semua elektrolit. Suku kuadratik ini menjadi relevan di atas $\sim\!1$ mol/L elektrolit.

###### Koefisien-B

Koefisien-$B$ Jones–Dole bersifat spesifik untuk ion dan mencerminkan apakah ion itu *pembentuk struktur* ($B > 0$, menaikkan viskositas) atau *pemecah struktur* ($B < 0$, menurunkan viskositas) terhadap jaringan ikatan hidrogen air. $B$ memiliki ketergantungan suhu linear yang ringan :


\[
B_{i}(T) = B_{i}^{25} + \frac{dB_{i}}{dT}\,(T - 298.15)
\]


Nilai representatif dari Marcus  dan Jenkins & Marcus  tercantum pada Tabel [4](#tab:jones_dole_B).



<a id="tab:jones_dole_B"></a>



| Kation           | $B^{25}$ | Anion             | $B^{25}$ |
|:-----------------|-----------:|:------------------|-----------:|
| $\ce{H+}$      |  $0.068$ | $\ce{Cl-}$      | $-0.007$ |
| $\ce{Li+}$     |  $0.150$ | $\ce{OH-}$      |  $0.112$ |
| $\ce{Na+}$     |  $0.086$ | $\ce{F-}$       |  $0.107$ |
| $\ce{K+}$      | $-0.007$ | $\ce{Br-}$      | $-0.032$ |
| $\ce{NH4+}$    | $-0.007$ | $\ce{I-}$       | $-0.068$ |
| $\ce{Ca^{2+}}$ |  $0.285$ | $\ce{HCO3-}$    |  $0.032$ |
| $\ce{Mg^{2+}}$ |  $0.385$ | $\ce{CO3^{2-}}$ |  $0.294$ |
| $\ce{Ba^{2+}}$ |  $0.220$ | $\ce{SO4^{2-}}$ |  $0.208$ |
| $\ce{Fe^{2+}}$ |  $0.428$ | $\ce{HS-}$      |  $0.030$ |
| $\ce{Al^{3+}}$ |  $0.744$ | $\ce{NO3-}$     | $-0.046$ |
| $\ce{Fe^{3+}}$ |  $0.690$ | $\ce{CN-}$      |  $0.030$ |

Tabel 4: Koefisien-$B$ Jones–Dole pada 25 °C (L/mol)



###### Implementasi

Untuk paket properti eNRTL dan UNIQUAC Diperluas, yang membawa spesies ionik eksplisit pada aliran material, faktor koreksi dihitung langsung dari komposisi fasa. Untuk paket Air Asam, yang menanamkan spesiasi pada nilai $K$ yang dimodifikasi, konsentrasi ionik terlebih dahulu diperoleh dari model spesiasinya (Bagian [Air Asam (Model Edwards)](#sec:sourwater)) lalu dimasukkan ke Pers. [12](#eq:jones_dole).

Koreksi dibatasi pada rentang $[0.5,\;5.0]$ untuk menghindari ekstrapolasi di luar rentang konsentrasi yang berlaku pada korelasi.

##### Konduktivitas Termal: Persamaan Riedel {#sec:riedel}

Persamaan Riedel  menyediakan koreksi aditif ion yang serupa untuk konduktivitas termal larutan elektrolit berair:


<a id="eq:riedel"></a>

\[
\frac{\lambda}{\lambda_{0}}
  = 1 - \sum_{i} \alpha_{i}\,c_{i}\tag{13}
\]


dengan $\lambda_{0}$ adalah konduktivitas termal pelarut tanpa ion dan $\alpha_{i}$ (L/mol) adalah koefisien penurunan konduktivitas termal yang spesifik untuk ion. Untuk NaCl 1 mol/kg pada 25 °C, paket ini memberikan 0.604 W/(m$\cdot$K).

Sebagian besar ion *menurunkan* konduktivitas termal ($\alpha > 0$) dengan mengganggu jaringan ikatan hidrogen yang membuat air menjadi penghantar panas yang luar biasa efisien. Pengecualian yang menonjol adalah $\ce{H+}$ dan $\ce{OH-}$ ($\alpha < 0$), yang *menaikkan* $\lambda$ melalui mekanisme lompatan proton Grotthuss .

Nilai $\alpha$ representatif yang dihimpun dari Horvath  tercantum pada Tabel [5](#tab:riedel_alpha).



<a id="tab:riedel_alpha"></a>



| Kation           | $\alpha$ | Anion             | $\alpha$ |
|:-----------------|-----------:|:------------------|-----------:|
| $\ce{H+}$      | $-0.030$ | $\ce{Cl-}$      | $0.0053$ |
| $\ce{Li+}$     |  $0.023$ | $\ce{OH-}$      | $-0.016$ |
| $\ce{Na+}$     | $0.0044$ | $\ce{F-}$       | $-0.002$ |
| $\ce{K+}$      | $-0.010$ | $\ce{Br-}$      |  $0.019$ |
| $\ce{NH4+}$    | $-0.007$ | $\ce{I-}$       |  $0.035$ |
| $\ce{Ca^{2+}}$ | $0.0045$ | $\ce{HCO3-}$    |  $0.010$ |
| $\ce{Mg^{2+}}$ |  $0.003$ | $\ce{CO3^{2-}}$ |  $0.005$ |
| $\ce{Ba^{2+}}$ |  $0.013$ | $\ce{SO4^{2-}}$ | $-0.003$ |
| $\ce{Fe^{2+}}$ |  $0.009$ | $\ce{HS-}$      |  $0.008$ |
| $\ce{Al^{3+}}$ |  $0.012$ | $\ce{NO3-}$     |  $0.011$ |

Tabel 5: Koefisien-$\alpha$ Riedel pada 25 °C (L/mol)



Implementasinya mengikuti strategi dua jalur yang sama seperti koreksi viskositas. Hasilnya dibatasi pada $[0.5,\;1.5]$ (rentang yang lebih sempit daripada untuk viskositas, mencerminkan besarnya efek konduktivitas termal yang umumnya lebih kecil).

#### pH dan Kekuatan Ionik Fasa Berair {#sec:ph_ionic}

Semua paket properti elektrolit menghitung dan menyimpan properti fasa berair berikut pada aliran material setelah setiap perhitungan flash:

##### pH

Untuk paket eNRTL dan UNIQUAC Diperluas, pH diperoleh dari hasil spesiasi solver kesetimbangan, yang memperhitungkan semua reaksi disosiasi dan asosiasi serta koreksi koefisien aktivitas:


\[
\mathrm{pH} = -\log_{10}[\ce{H+}]
\]


Ion hidrogen adalah senyawa `Hydron` ($\ce{H+}$) atau `Hydronium` ($\ce{H3O+}$).

Untuk paket Air Asam, pH dihitung oleh `PHSolver` model Edwards, yang menyelesaikan neraca muatan terkopel untuk sistem $\ce{H2S}$–$\ce{NH3}$–$\ce{CO2}$–$\ce{HCN}$–$\ce{H2O}$ (Bagian [Air Asam (Model Edwards)](#sec:sourwater)).

Untuk paket Penangkapan CO$_2$ dengan amina, pH berasal dari spesiasi model amina (Bagian [Penangkapan Karbon (eNRTL)](#sec:ccus_capture)); untuk paket Penyimpanan CO$_2$, dari spesiasi karbonatnya (Bagian [Penyimpanan CO$_2$ (Duan–Sun)](#sec:ccus_storage)).

Jika belum ada penyelesaian kesetimbangan yang dilakukan (misalnya saat inisialisasi), pH pendekatan sebagai cadangan diperkirakan dari komposisi dengan memakai kalkulator elektrolit tambahan.

##### Koefisien Osmotik dan Titik Beku

Koefisien osmotik dan titik beku berasal dari aktivitas air pada model paket itu sendiri, $a_{w} = x_{w}\gamma_{w}$, dengan $\gamma_{w}$ diperoleh dari koefisien fugasitas cairan air. Penurunan titik beku adalah


\[
\Delta T_{f} = -\frac{R\,T_{f}^{2}}{\Delta H_{\mathrm{fus}}}\,\ln a_{w},
  \qquad T_{f}' = T_{f} - \Delta T_{f}
\]


Untuk NaCl 1 mol/kg, paket NRTL Elektrolit memberikan koefisien osmotik 0.933 (0.936 menurut Robinson dan Stokes ) dan titik beku $-3.48$ °C.

##### Kekuatan Ionik

Kekuatan ionik fasa berair dihitung sebagai


\[
I = \tfrac{1}{2}\sum_{i} c_{i}\,z_{i}^{2}
\]


Untuk paket eNRTL dan UNIQUAC Diperluas, penjumlahan dilakukan atas semua spesies ionik yang dikembalikan oleh solver kesetimbangan. Untuk paket Air Asam, konsentrasi ionik diperoleh dari model spesiasinya, yang memberikan kekuatan ionik yang konsisten dengan pH hasil perhitungan.

#### H$_2$O–HCl (Pitzer) {#sec:hcl_pitzer}

##### Ikhtisar {#ikhtisar-79}

Paket properti H$_2$O–HCl mengimplementasikan model interaksi ion Pitzer biner dengan fitting parameter suhu tinggi dari Ruaya & Seward , yang divalidasi secara eksperimental hingga 350 $^{\circ}$C dan HCl 3 mol/kg. HCl diperlakukan sebagai elektrolit kuat 1–1 yang terdisosiasi sepenuhnya ($\ce{HCl(aq) -> H+ + Cl-}$); model ini mengembalikan koefisien aktivitas ionik rata-rata dan koefisien aktivitas ion individual, aktivitas air, koefisien osmotik, pH larutan, tekanan parsial HCl, serta kalor larutan integral dan kapasitas panas molar semu HCl.

Paket ini juga menyediakan:

- **Pelacakan fasa hidrat kristalin** untuk HCl$\cdot$H$_2$O, HCl$\cdot$<!-- -->2H$_2$O dan HCl$\cdot$<!-- -->3H$_2$O pada suhu di bawah nol.

- **Koreksi Poynting** untuk tekanan parsial HCl pada tekanan sistem tinggi.

- **Aturan pencampuran Harvie–Møller–Weare 1984**  untuk HCl dalam brine elektrolit penonton (HCl + NaCl, KCl, Na$_2$SO$_4$).

##### Koefisien Aktivitas Pitzer

Untuk elektrolit 1–1 dengan kekuatan ionik $I = m_{\mathrm{HCl}}$ pada skala molalitas:


\[
\ln\gamma_{\pm} = f^{\gamma}(I,T) + m\,B^{\gamma}(I,T) + m^{2}\,C^{\gamma}(T)
\]


dengan kernel Pitzer–Debye–Hückel


\[
f^{\gamma}(I,T) = -A_{\varphi}(T)\!\left[\frac{\sqrt{I}}{1+b\sqrt{I}}
                    + \frac{2}{b}\ln\!\left(1+b\sqrt{I}\right)\right]
\]


dengan $b = 1.2$ kg$^{1/2}$/mol$^{1/2}$ adalah konstanta Pitzer universal dan $A_{\varphi}(T)$ adalah kemiringan Debye–Hückel (fitting Pitzer 1991 Tabel B.1 yang mereproduksi $A_{\varphi}(298.15) = 0.39150$).

Koefisien virial kedua mengikuti bentuk kanonik Pitzer  Pers. 32:


\[
B^{\gamma}(I,T) = 2\beta^{0}(T)
    + \frac{2\beta^{1}(T)}{\alpha_{1}^{2}I}
      \left[1 - \left(1 + \alpha_{1}\sqrt{I} - \tfrac{1}{2}\alpha_{1}^{2}I\right)e^{-\alpha_{1}\sqrt{I}}\right]
\]


dengan $\alpha_{1} = 2.0$. Koefisien virial ketiga adalah $C^{\gamma}(T) = \tfrac{3}{2}C^{\varphi}(T)$.

###### Ketergantungan suhu Ruaya–Seward 1987

Parameter Pitzer yang bergantung pada suhu $\beta^{0}(T)$ dan $\beta^{1}(T)$ mengikuti Pers. 20 Ruaya & Seward (parameter dijangkarkan pada $T_{\mathrm{ref}} =
298.15$ K):


\[
P(T) = q_{1} + q_{2}\left(\frac{1}{T} - \frac{1}{T_{\mathrm{ref}}}\right)
       + q_{3}\ln\!\left(\frac{T}{T_{\mathrm{ref}}}\right)
       + q_{4}\,(T - T_{\mathrm{ref}})
       + q_{5}\,(T^{2} - T_{\mathrm{ref}}^{2})
\]


dengan koefisien $q$ dari Tabel 2 Ruaya & Seward (direproduksi pada Tabel [6](#tab:hcl_pitzer_params)). $C^{\varphi}$ sengaja ditetapkan sama dengan nol pada fitting ini; untuk sistem yang memerlukan akurasi virial ketiga pada $m > 3$ dan $T < 100~^{\circ}$C, nilai $C^{\varphi}(298) = 8.0\times10^{-4}$ dari Pitzer & Mayorga 1973  merupakan acuan standar.



<a id="tab:hcl_pitzer_params"></a>



| Parameter | $q_{1}$ | $q_{2}$ | $q_{3}$ | $q_{4}$ | $q_{5}$ |
|:---|---:|---:|---:|---:|---:|
| $\beta^{0}$ | 0.17416 | $-773.62$ | $-4.5174$ | $8.1556\!\times\!10^{-3}$ | $-2.8525\!\times\!10^{-6}$ |
| $\beta^{1}$ | 0.28799 | $-374.50$ | $-4.1319$ | $1.0855\!\times\!10^{-2}$ | $-9.2990\!\times\!10^{-7}$ |

Tabel 6: Koefisien parameter Pitzer HCl menurut Ruaya & Seward (1987)



##### Aturan Pencampuran HMW untuk Brine Penonton

Jika aliran berisi elektrolit tambahan (NaCl, KCl, Na$_2$SO$_4$, …), $\gamma_{\pm}$ biner dikoreksi melalui suku pencampuran Harvie–Møller–Weare 1984 :


\[
\begin{align}
  \Delta\ln\gamma_{\mathrm{H^{+}}} &= \sum_{M} m_{M}\!\left[2\,\theta_{\mathrm{H,M}}
                                     + \sum_{X} m_{X}\,\psi_{\mathrm{H,M,X}}\right]  \\
                                  &\quad + \sum_{X<X'} m_{X}m_{X'}\,\psi_{X,X',\mathrm{H}} \\
  \Delta\ln\gamma_{\mathrm{Cl^{-}}} &= \sum_{X} m_{X}\!\left[2\,\theta_{\mathrm{Cl,X}}
                                      + \sum_{M} m_{M}\,\psi_{M,\mathrm{Cl},X}\right]  \\
                                  &\quad + \sum_{M<M'} m_{M}m_{M'}\,\psi_{M,M',\mathrm{Cl}} \\
  \Delta\ln\gamma_{\pm}(\mathrm{HCl}) &= \tfrac{1}{2}\!\left(\Delta\ln\gamma_{\mathrm{H^{+}}} + \Delta\ln\gamma_{\mathrm{Cl^{-}}}\right)
\end{align}
\]


Implementasi DWSIM dilengkapi nilai $\theta$ dan $\psi$ yang dikurasi dari literatur primer; pasangan yang tidak ada dalam basis data secara bawaan bernilai $\theta = \psi = 0$ dan implementasi menurun secara halus ke prediksi Pitzer biner dengan penyaringan pada kekuatan ionik total.



<a id="tab:hmw_db"></a>



| Tipe | Pasangan / Triplet | Nilai | Sumber |
|:---|:---|:---|---:|
| $\theta$ (kation–kation) | H$^{+}$ $|$ Na$^{+}$ | $+0.03416$ | Pierrot 1997  |
| $\theta$ (kation–kation) | H$^{+}$ $|$ K$^{+}$ | $+0.005$ | Pitzer 1991  |
| $\theta$ (anion–anion) | HSO$_4^{-}$ $|$ SO$_4^{2-}$ | $+0.07$ | Clegg 1994  |
| $\psi$ (k–k–a) | H$^{+}$ $|$ Na$^{+}$ $|$ Cl$^{-}$ | $+0.0002$ | Pierrot 1997 |
| $\psi$ (k–k–a) | H$^{+}$ $|$ K$^{+}$ $|$ Cl$^{-}$ | $-0.011$ | Pitzer 1991 |
| $\psi$ (k–a–a) | H$^{+}$ $|$ Cl$^{-}$ $|$ SO$_4^{2-}$ | $-0.006$ | Harvie 1984  |
| $\psi$ (k–a–a) | Na$^{+}$ $|$ Cl$^{-}$ $|$ SO$_4^{2-}$ | $-0.009$ | Møller 1988  |

Tabel 7: Parameter pencampuran HMW pada paket properti H$_2$O–HCl



##### Kesetimbangan Fasa Hidrat Kristalin

Tiga hidrat HCl$\cdot n$H$_2$O dilacak jika sakelar yang bersangkutan diaktifkan di editor paket properti (bawaan: *nonaktif*, karena sebagian besar aliran industri beroperasi di atas 0 $^{\circ}$C):

| Hidrat | Peritektik ($^{\circ}$C) | $m_{\mathrm{sat}}$ pada peritektik (mol/kg) | Stabil di bawah |
|:---|---:|---:|---:|
| HCl$\cdot$H$_2$O | $-15.4$ | $\sim$<!-- -->18.0 | 258 K |
| HCl$\cdot$<!-- -->2H$_2$O | $-17.7$ | $\sim$<!-- -->19.2 | 255 K |
| HCl$\cdot$<!-- -->3H$_2$O | $-24.4$ | $\sim$<!-- -->19.5 | 249 K |

Hidrat HCl$\cdot n$H$_2$O (Linke & Seidell 1965 )

Hasil kali kelarutan dikalibrasi terhadap diagram fasa eksperimental pada titik peritektik dan diekstrapolasi dengan van’t Hoff menggunakan nilai $\Delta H_{\mathrm{diss}}$ dari literatur:


\[
\ln K_{sp}(T) = \ln K_{sp}(T_{\mathrm{anchor}})
    - \frac{\Delta H_{\mathrm{diss}}}{R}\!\left(\frac{1}{T} - \frac{1}{T_{\mathrm{anchor}}}\right)
\]


dengan $K_{sp} = (\gamma_{\pm}m)^{2}\,a_{w}^{n}$. Flash pada paket ini adalah flash uap–cair: hidrat tidak membentuk fasa padat di dalamnya, dan kejenuhannya dilaporkan melalui rasio kejenuhan $(\gamma_{\pm}m)^{2}a_{w}^{n}/K_{sp}(T)$. Di atas titik peritektik, $K_{sp} \to \infty$ dan hidrat tidak pernah jenuh.

##### Tekanan Parsial HCl

Tekanan parsial HCl di atas larutan adalah $p_{\mathrm{HCl}} = K_{H}(T)\,m^{2}\gamma_{\pm}^{2}$, dengan $K_{H}$ adalah kebalikan konstanta kesetimbangan $\ce{HCl(g) <=> H+(aq) + Cl-(aq)}$ pada skala molal. Nilai ini diintegrasikan dari 298.15 K dengan kapasitas panas reaksi yang konstan:


\[
\ln\frac{1}{K_{H}} = \frac{\Delta_{r}G^{\circ}}{RT_{0}}
    + \frac{\Delta_{r}H^{\circ}}{R}\left(\frac{1}{T} - \frac{1}{T_{0}}\right)
    - \frac{\Delta_{r}C_{p}^{\circ}}{R}\left(\ln\frac{T}{T_{0}} + \frac{T_{0}}{T} - 1\right)
\]


dengan $\Delta_{r}G^{\circ} = -35.929$ kJ/mol, $\Delta_{r}H^{\circ} =
-74.852$ kJ/mol dan $\Delta_{r}C_{p}^{\circ} = -165.52$ J/(mol$\cdot$K) dari tabel NBS  ($K_{H}$ dalam bar$\cdot$kg$^{2}$/mol$^{2}$, dikalikan dengan $10^{5}$ untuk Pa). $K_{H}(298.15~\mathrm{K}) =
0.0508$ Pa$\cdot$kg$^{2}$/mol$^{2}$. Kapasitas panas dianggap konstan, yang tidak diverifikasi di atas sekitar 110 °C.

##### Koreksi Poynting

Pada tekanan sistem di atas kejenuhan air, tekanan parsial HCl memuat suku Poynting:


\[
p_{\mathrm{HCl}}(T,P) = K_{H}(T)\,m^{2}\,\gamma_{\pm}^{2}
    \cdot \exp\!\left[\frac{\bar{V}_{\mathrm{HCl}}(P-P_{\mathrm{sat}})}{RT}\right]
\]


dengan volume molar parsial $\bar{V}_{\mathrm{HCl}} = 17.8\times10^{-6}$ m$^{3}$/mol (Söhnel & Novotný 1985 ). Koreksi ini dapat diabaikan pada 1 atm ($<0.01\,\%$), mencapai $\sim$<!-- -->7 % pada 100 bar dan $\sim$<!-- -->2$\times$ pada 1000 bar.

##### Densitas Cairan

Pada densitas cairan, HCl memakai volume molar semunya dalam air, sedangkan sisa cairan mempertahankan volume dari model elektrolit:


\[
\phi_{V} = 17.8164 + 0.021512\,\Delta T - 4.9124\times10^{-4}\,\Delta T^{2}
    + \left(0.8850 + 0.005858\,\Delta T\right)\sqrt{m} - 0.00842\,m
\]


dalam cm$^{3}$/mol, dengan $\Delta T = T - 298.15$ K. Korelasi ini adalah fitting kuadrat terkecil terhadap densitas pada Tabel 2-57 Perry  (1 hingga 30 wt%, 0 hingga 100 °C, 112 titik, dalam 0.28 %).

##### Entalpi Cairan

HCl terlarut memakai entalpi molar semunya pada acuan gas ideal pada uap, sehingga kalor absorpsi muncul dari neraca entalpi:


\[
H_{\mathrm{HCl}}^{\mathrm{app}}(m,T) = \Delta_{\mathrm{sol}}H^{\infty}
    + \phi_{L}(m) + \phi_{C_p}(m)\,(T - 298.15~\mathrm{K})
\]


dengan $\Delta_{\mathrm{sol}}H^{\infty} = \Delta_{f}H^{\circ}(\ce{Cl-},\mathrm{aq})
- \Delta_{f}H^{\circ}(\ce{HCl},\mathrm{g}) = -74.852$ kJ/mol dan entalpi molar semu relatif $\phi_{L}$ dari tabel NBS  ($\Delta_{f}H$ HCl dalam $n$ $\ce{H2O}$, $n$ = 1 hingga 50 000) serta kapasitas panas molar semu $\phi_{C_p}$ dari Parker  pada 25 °C, keduanya diinterpolasi dalam $\sqrt{m}$. Air dan senyawa lain mempertahankan entalpi dari model elektrolit; kapasitas panas cairan menambahkan $n_{\mathrm{HCl}}\,\phi_{C_p}(m)$. Di atas 55.5 mol/kg (satu HCl per air), suku ini bercampur secara linear menuju HCl cair murni.



<a id="tab:hcl_enthalpy"></a>



| Kasus | Model | Acuan |
|:---|---:|---:|
| Kalor larutan integral, 5.55 mol/kg, 25 °C (kJ/mol) | $-69.011$ | $-69.011$ (NBS) |
| Kalor larutan integral, 15 mol/kg, 25 °C (kJ/mol) | $-59.48$ | $-59.46$ (Parker) |
| HCl(g) + air hingga 1 mol/kg dari 25 °C, keluaran (°C) | 43.07 | 42.96 |
| HCl(g) + air hingga 3 mol/kg dari 25 °C, keluaran (°C) | 79.12 | 79.65 |
| Pengenceran dari 15 ke 4 mol/kg pada 25 °C, keluaran (°C) | 36.46 | 36.40 |
| $C_{p}$ cair, 5.55 mol/kg, 25 °C (kJ/(kg$\cdot$K)) | 3.163 | 3.153 |

Tabel 8: H$_2$O–HCl (Pitzer): kalor larutan dan pencampuran adiabatik pada 1 atm



Suhu acuan pada mixer adalah hasil hitungan tangan dari tabel NBS dan Parker.

##### Perhitungan Flash

Tekanan parsial air dan HCl hanya bergantung pada molalitas HCl pada cairan, sehingga nilai $K$ berubah tajam terhadap komposisi cairan ($K_{\mathrm{HCl}}$ berubah dari 0.57 menjadi 0.98 di antara $x_{\mathrm{HCl}} = 0.100$ dan 0.111 pada azeotrop). Karena itu paket ini memiliki flash tersendiri:

- **Flash PT:** yang tidak diketahui adalah fraksi HCl $s$ dari air ditambah HCl dalam cairan. Fraksi ini menentukan molalitas, sehingga fraksi uap $y_{w}(s)$ dan $y_{\mathrm{HCl}}(s)$; neraca air dan HCl memberikan fraksi uap dalam bentuk tertutup, dan setiap senyawa lain terbagi menurut nilai $K$-nya sendiri. Residual $\sum y - 1$ dibatasi dari umpan menuju sisi jauh azeotrop tempat umpan berada dan diselesaikan dengan metode Brent.

- **Titik gelembung dan titik embun:** akar dari logaritma $\sum z_{i}K_{i}(\boldsymbol{z})$ dan dari penjumlahan embun, dalam $T$ atau $\ln P$; cairan embun adalah cairan yang uapnya memiliki rasio HCl terhadap air yang sama dengan umpan.

- **Flash PV, TV, PH dan PS:** spesifikasi memilih daerahnya (subdingin, dua fasa, atau superpanas) dan suhu atau tekanan diselesaikan di dalamnya.

- Aliran tanpa air atau tanpa HCl memakai flash bawaan.

Tabel [9](#tab:hcl_txy) memberikan titik gelembung dan titik embun pada 1 atm. Garis hubung flash PT jatuh pada kurva ini dalam $5\times10^{-10}$ K.



<a id="tab:hcl_txy"></a>



| wt% HCl | model $T_{\mathrm{bubble}}$ (°C) | model $T_{\mathrm{dew}}$ (°C) | $T_{\mathrm{bubble}}$ Perry (°C) |
|---:|---:|---:|---:|
| 6 | 101.87 | 106.62 | 101.65 |
| 10 | 103.69 | 107.31 | 103.12 |
| 14 | 105.91 | 107.64 | 104.98 |
| 18 | 107.67 | 107.75 | 107.50 |
| 20 | 107.51 | 107.74 | 108.19 |
| 22 | 105.72 | 107.71 | 108.10 |
| 26 | 94.13 | 107.54 | 103.34 |
| 30 | 71.73 | 107.28 | 90.33 |

Tabel 9: H$_2$O–HCl (Pitzer): titik gelembung dan titik embun pada 1 atm terhadap Tabel 2-9 dan 2-10 Perry



Absorber yang memasukkan 10 mol/s gas HCl ke dalam 1 kg/s air pada 25 °C dan 1 atm mendidih pada 103.95 °C dengan fraksi uap 0.109, dan entalpi keluarannya sama dengan entalpi umpan; mendinginkannya kembali ke 25 °C memerlukan 646.07 kW (646.1 kW dari tabel NBS).

##### Rentang Validitas dan Validasi {#rentang-validitas-dan-validasi}

| Properti | Rentang yang direkomendasikan |
|:---|:---|
| Suhu | 273–623 K (0–350 $^{\circ}$C) untuk HCl–H$_2$O biner |
|  | 273–373 K (0–100 $^{\circ}$C) jika $m > 3$ mol/kg |
| Molalitas | 0–6 mol/kg (tervalidasi dengan baik) |
|  | 6–16 mol/kg (tervalidasi hingga $\pm 5$ % melalui ekstrapolasi; peringatan muncul di atas 16) |
| Tekanan | 1–1000 bar dengan koreksi Poynting |
| Penonton | NaCl, KCl, Na$_2$SO$_4$ (HMW $\theta/\psi$ tersedia); ion lain menurun secara halus |
| Hidrat | HCl$\cdot$H$_2$O, HCl$\cdot$<!-- -->2H$_2$O, HCl$\cdot$<!-- -->3H$_2$O pada $T <$ peritektik masing-masing |

Selubung operasi yang direkomendasikan untuk H$_2$O–HCl (Pitzer)

###### Validasi terhadap Robinson & Stokes 1959 pada 25 $^{\circ}$C {#validasi-terhadap-robinson-stokes-1959-pada-25-circc}

| $m$ (mol/kg) | $\gamma_{\pm}$ (model) | $\gamma_{\pm}$ (R&S ) | Deviasi |
|---:|---:|---:|---:|
| 0.1 | 0.794 | 0.796 | $-0.3\,\%$ |
| 0.5 | 0.755 | 0.757 | $-0.3\,\%$ |
| 1.0 | 0.804 | 0.809 | $-0.6\,\%$ |
| 3.0 | 1.280 | 1.316 | $-2.7\,\%$ |
| 6.0 | 3.040 | 3.22 | $-5.6\,\%$ |
| 10.0 | 10.65 | 10.4 | $+2.4\,\%$ |

Koefisien aktivitas ionik rata-rata HCl, model terhadap eksperimen

###### Validasi terhadap tabel Perry

Tabel [10](#tab:hcl_perry) membandingkan tekanan parsial HCl pada 25 °C (Tabel 2-10 Perry) dan densitas pada 20 °C (Tabel 2-57) . Pada 1 atm, azeotrop titik didih maksimum berada pada 18.9 wt% HCl dan 107.75 °C, sedangkan hasil pengukuran adalah 20.22 wt% dan 108.58 °C.



<a id="tab:hcl_perry"></a>



| wt% HCl | $m$ (mol/kg) | model $p_{\mathrm{HCl}}$ (Pa) | Perry $p_{\mathrm{HCl}}$ (Pa) | model $\rho$ (kg/m$^{3}$) | Perry $\rho$ (kg/m$^{3}$) |
|---:|---:|---:|---:|---:|---:|
| 4 | 1.14 | 0.045 | 0.059 | 1017.5 | 1018.1 |
| 10 | 3.05 | 0.79 | 0.89 | 1047.4 | 1047.4 |
| 18 | 6.02 | 17.2 | 19.7 | 1087.6 | 1087.8 |
| 24 | 8.66 | 184 | 199 | 1118.0 | 1118.7 |
| 30 | 11.75 | 2472 | 2013 | 1148.6 | 1149.3 |

Tabel 10: H$_2$O–HCl (Pitzer): tekanan parsial HCl pada 25 °C dan densitas pada 20 °C, model terhadap Perry



###### Keterbatasan

- Tekanan parsial HCl sekitar 22 % di bawah nilai pada tabel pada 6 wt% ke bawah, dan 23 % di atasnya pada 30 wt%.

- Di atas sekitar 22 wt%, titik gelembung berada di bawah hasil pengukuran (26 wt%: 94.1 terhadap 103.3 °C pada 1 atm; Tabel [9](#tab:hcl_txy)).

- $\phi_{C_p}$ ditahan pada nilainya di 25 °C; kalor larutan yang jauh dari 25 °C, terutama di atas sekitar 110 °C, merupakan ekstrapolasi.

- Di atas 16 mol/kg, molalitas dibatasi, dan setiap cairan yang lebih pekat berperilaku sebagai asam 36.8 wt%.

- Garam penonton menurunkan aktivitas air hanya melalui kekuatan ionik. Jika asam mengandung garam, fraksi uap melonjak di dekat titik ketika air pada cairan habis mendidih (HCl 20 wt% dengan NaCl 1 mol/kg pada 1 atm: dari 0.234 menjadi 0.969 dalam 0.006 K); spesifikasi di dalam lonjakan tersebut berhenti dengan galat.

- Umpan dengan gas permanen terlarut tidak memiliki titik gelembung; spesifikasi titik gelembungnya memakai flash bawaan.

###### Bidang aplikasi

- **Korosi puncak kolom kilang:** tekanan parsial HCl dan pH kondensat pada puncak distilasi minyak mentah, tempat kondensasi klorida pada titik embun memicu korosi peralatan.

- **Absorber / stripper gas HCl:** desain berbasis VLE untuk kolom perolehan kembali HCl dari aliran gas asam.

- **Penyimpanan HCl kriogenik:** kesetimbangan fasa hidrat untuk analisis keselamatan proses pada suhu di bawah nol.

- **Pemekatan asam klorida:** distilasi azeotropik dan pemekatan HCl berair dengan ayunan tekanan.

- **Pengasaman brine klor-alkali:** kimia elektrolit campuran HCl + NaCl + Na$_2$SO$_4$ melalui aturan pencampuran HMW.

#### Basis Data Senyawa Elektrolit (`electrolyte.xml`) {#sec:electrolyte_db}

Paket properti elektrolit DWSIM berbagi satu basis data senyawa XML yang terletak di `Assets/Databases/electrolyte.xml`, berisi 214 entri yang diklasifikasikan menurut empat flag boolean `<Ion>`, `<Salt>`, `<HydratedSalt>` dan bilangan bulat `<HydrationNumber>`. Setiap senyawa membawa data termodinamika standar ($\Delta G_{f}^{\circ}$, $\Delta H_{f}^{\circ}$, $C_{p}^{\circ}$, titik leleh $T_{f}$, entalpi peleburan $\Delta H_{\mathrm{fus}}$, densitas padat $\rho_{S}$) beserta dekomposisi stoikiometri menjadi ion positif dan negatif.

##### Kategori Senyawa

| Kategori | Jumlah | Contoh |
|:---|---:|:---|
| Kation | 38 | Na$^{+}$, K$^{+}$, NH$_4^{+}$, Ca$^{2+}$, Fe$^{3+}$, Al$^{3+}$, Cu$^{2+}$, Pb$^{2+}$ |
| Anion | 41 | Cl$^{-}$, SO$_4^{2-}$, HCO$_3^{-}$, PO$_4^{3-}$, F$^{-}$, CN$^{-}$, MnO$_4^{-}$ |
| Garam anhidrat | 87 | NaCl, K$_2$SO$_4$, FeCl$_3$, ZnSO$_4$, BaSO$_4$, CaCO$_3$, AgNO$_3$ |
| Garam terhidrasi | 45 | Na$_2$SO$_4{\cdot}10$H$_2$O, MgCl$_2{\cdot}6$H$_2$O, K$_2$CO$_3{\cdot}1.5$H$_2$O |
| Hidrat kristalin HCl | 3 | HCl$\cdot$H$_2$O, HCl$\cdot$<!-- -->2H$_2$O, HCl$\cdot$<!-- -->3H$_2$O |

Kategori pada `electrolyte.xml`

###### Perluasan terbaru (siklus rilis 2026)

Basis data telah diperluas dengan $\sim$<!-- -->110 spesies ionik baru untuk mendukung hidrometalurgi serta analisis korosi/kerak yang lebih luas:

- **Kation:** Ca$^{2+}$, Ba$^{2+}$, Sr$^{2+}$, Fe$^{2+}$, Fe$^{3+}$, Cu$^{+}$, Cu$^{2+}$, Zn$^{2+}$, Mn$^{2+}$, Ni$^{2+}$, Co$^{2+}$, Cd$^{2+}$, Hg$^{2+}$, Pb$^{2+}$, Ag$^{+}$, Al$^{3+}$, Cr$^{3+}$, Rb$^{+}$.

- **Anion:** F$^{-}$, PO$_4^{3-}$, HPO$_4^{2-}$, H$_2$PO$_4^{-}$, CN$^{-}$, SCN$^{-}$, ClO$_3^{-}$, BrO$_3^{-}$, IO$_3^{-}$, NO$_2^{-}$, SO$_3^{2-}$, HSO$_3^{-}$, S$_2$O$_3^{2-}$, MnO$_4^{-}$, CrO$_4^{2-}$, Cr$_2$O$_7^{2-}$, CH$_3$COO$^{-}$ (asetat), HCOO$^{-}$ (format), C$_2$O$_4^{2-}$ (oksalat).

- **Garam:** $\sim$<!-- -->75 kombinasi baru (klorida, sulfat, nitrat, perklorat, fluorida, fosfat, sianida, asetat, dan kromat dari Ca/Ba/Sr/Fe/Cu/Zn/Mn/Al/Ni/Pb/Ag) ditambah entri pelengkap Na$_2$CO$_3$, NaHCO$_3$, K$_2$CO$_3$ dan seluruh seri rubidium.

##### Skema XML

    <compound>
      <Name>Hydrogen Chloride Monohydrate</Name>
      <Formula>HCl.H2O</Formula>
      <MW>54.479</MW>
      <Ion>False</Ion>
      <Salt>True</Salt>
      <HydratedSalt>True</HydratedSalt>
      <PositiveIon>H+</PositiveIon>
      <NegativeIon>Cl-</NegativeIon>
      <HydrationNumber>1</HydrationNumber>
      <PositiveIonStoichCoeff>1</PositiveIonStoichCoeff>
      <NegativeIonStoichCoeff>1</NegativeIonStoichCoeff>
      <StoichSum>2</StoichSum>
      <Charge>0</Charge>
      <DelGF_kJ_mol>-403.30</DelGF_kJ_mol>
      <DelHf_kJ_mol>-481.60</DelHf_kJ_mol>
      <Cp_J_mol_K>97.0</Cp_J_mol_K>
      <Tf_C>-15.4</Tf_C>
      <Hfus_at_Tf_kJ_mol>14.6</Hfus_at_Tf_kJ_mol>
      <DenS_T_C>-25</DenS_T_C>
      <DenS_g_mL>1.49</DenS_g_mL>
    </compound>

#### Basis Data Parameter Garam Tunggal Pitzer (`pitzer_parameters.json`) {#sec:pitzer_database}

Sebuah berkas JSON pendamping disertakan bersama `enrtl_parameters.json` dengan **107 set parameter Pitzer elektrolit tunggal** dari Tabel I–VI Kim & Frederick , yang berlaku pada 25 $^{\circ}$C. Basis data ini memiliki dua tujuan:

1.  **Perhitungan $\gamma_{\pm}$ langsung** untuk komposisi garam tunggal berair apa pun melalui persamaan Pitzer standar (Pitzer & Mayorga 1973 , bentuk Harvie & Weare 1980 ).

2.  **Sumber parameter $\tau$ eNRTL hasil fitting batch** melalui alat CLI `PitzerToENRTLBatch` yang disertakan, yang menghasilkan $\gamma_{\pm}(m)$ dari Pitzer pada beberapa titik molalitas dan menjalankan peminimal Nelder–Mead `FittingCoreENRTL` yang sudah ada untuk menghasilkan pasangan $(\tau_{w,ca}, \tau_{ca,w})$ bergaya Chen–Evans (107 $\to$ 92 hasil fitting yang berhasil digabungkan ke dalam basis data eNRTL).

##### Cakupan

| Tipe muatan | Jumlah | Garam yang menonjol |
|:---|---:|:---|
| 1–1 | 23 | NaSCN, KSCN, NaH$_2$PO$_4$, KCH$_3$COO, AgNO$_3$, RbCl, LiNO$_2$ |
| 2–1 | 53 | MgBr$_2$, CaBr$_2$, SrCl$_2$, BaCl$_2$, FeCl$_2$, MnCl$_2$, NiCl$_2$, CoCl$_2$, |
|  |  | CuCl$_2$, ZnCl$_2$, CdCl$_2$, PbCl$_2$, UO$_2$Cl$_2$, Mg(NO$_3$)$_2$, dsb. |
| 1–2 | 12 | Na$_2$CO$_3$, Na$_2$SO$_3$, K$_2$CrO$_4$, Cs$_2$SO$_4$, (NH$_4$)$_2$HPO$_4$ |
| 2–2 | 11 | ZnSO$_4$, CdSO$_4$, NiSO$_4$, MnSO$_4$, CuSO$_4$, MgSO$_4$, BeSO$_4$ |
| 3–1 | 8 | AlCl$_3$, ScCl$_3$, CrCl$_3$, FeCl$_3$, Na$_3$PO$_4$, K$_3$PO$_4$, Cr(NO$_3$)$_3$ |

Keluarga garam pada `pitzer_parameters.json`

##### Skema JSON

    {
      "salts_2_1": [
        {
          "id": "ZnCl2",
          "cation": "Zn2+",
          "anion": "Cl-",
          "beta0": 0.08887,
          "beta1": 2.94869,
          "Cphi": 0.00095,
          "m_max": 10.0,
          "table": "III"
        }, ...
      ]
    }

Untuk elektrolit 2–2, koefisien keempat $\beta^{2}$ disertakan dengan $\alpha_{1} = 1.4$ dan $\alpha_{2} = 12.0$ menurut Pitzer & Mayorga 1974.

#### Penangkapan Karbon (eNRTL) {#sec:ccus_capture}

##### Ikhtisar {#ikhtisar-80}

Paket properti Penangkapan CO$_2$ menggambarkan pelarut amina berair yang termuati $\ce{CO2}$, seperti pada absorber dan stripper unit penangkapan pascapembakaran dan pengolahan gas. Paket ini mencakup lima pelarut: monoetanolamina (MEA), dietanolamina (DEA), metildietanolamina (MDEA), piperazina (PZ), dan campuran MDEA dengan piperazina.

Flash bekerja pada senyawa semu pada aliran material: air, amina, $\ce{CO2}$ dan gas lainnya. Setiap kali flash memerlukan fugasitas suatu cairan, paket ini memisahkan cairan itu menjadi spesies sebenarnya (molekul dan ion dalam kesetimbangan kimia) dan menghitung koefisien aktivitasnya dengan model NRTL elektrolit yang digeneralisasi. Pada kesetimbangan kimia, potensial kimia senyawa semu sama dengan potensial kimia bentuk molekulernya, sehingga fugasitas $\ce{CO2}$ semu adalah fugasitas $\ce{CO2(aq)}$ pada cairan yang terspesiasi, dan hal yang sama berlaku untuk air dan amina. Komposisi aliran tetap pada basis semu, dan kesetimbangan fasa membawa kimianya. Semua parameter dikompilasi ke dalam paket; paket ini tidak membaca berkas data.

##### Spesies Sebenarnya

Tabel [11](#tab:cap_species) mencantumkan spesies sebenarnya pada setiap pelarut. MDEA adalah amina tersier dan tidak membentuk karbamat. Piperazina adalah diamina: selain karbamat, ia membentuk karbamat terprotonasi $\mathrm{H^{+}PZCOO^{-}}$, zwitterion yang diperlakukan model sebagai zat terlarut molekuler, dan dikarbamat $\mathrm{PZ(COO^{-})_2}$. Ion terdiprotonasi $\mathrm{PZH_2^{2+}}$ dikeluarkan, seperti pada model Hilliard  dan Frailie ; di bawah 0.5 mol $\ce{CO2}$ per mol alkalinitas, jumlahnya dapat diabaikan. Campuran MDEA + PZ membawa spesies dan reaksi kedua amina dalam satu cairan, dengan neraca massa untuk setiap amina.



<a id="tab:cap_species"></a>



| Pelarut | Spesies sebenarnya |
|:---|:---|
| MEA | $\mathrm{H_2O}$, MEA, $\mathrm{CO_2(aq)}$, $\mathrm{MEAH^{+}}$, $\mathrm{MEACOO^{-}}$, $\mathrm{HCO_3^{-}}$, $\mathrm{CO_3^{2-}}$, $\mathrm{OH^{-}}$, $\mathrm{H^{+}}$ |
| DEA | $\mathrm{H_2O}$, DEA, $\mathrm{CO_2(aq)}$, $\mathrm{DEAH^{+}}$, $\mathrm{DEACOO^{-}}$, $\mathrm{HCO_3^{-}}$, $\mathrm{CO_3^{2-}}$, $\mathrm{OH^{-}}$, $\mathrm{H^{+}}$ |
| MDEA | $\mathrm{H_2O}$, MDEA, $\mathrm{CO_2(aq)}$, $\mathrm{MDEAH^{+}}$, $\mathrm{HCO_3^{-}}$, $\mathrm{CO_3^{2-}}$, $\mathrm{OH^{-}}$, $\mathrm{H^{+}}$ |
| PZ | $\mathrm{H_2O}$, PZ, $\mathrm{CO_2(aq)}$, $\mathrm{PZH^{+}}$, $\mathrm{PZCOO^{-}}$, $\mathrm{H^{+}PZCOO^{-}}$, $\mathrm{PZ(COO^{-})_2}$, $\mathrm{HCO_3^{-}}$, $\mathrm{CO_3^{2-}}$, $\mathrm{OH^{-}}$, $\mathrm{H^{+}}$ |
| MDEA + PZ | $\mathrm{H_2O}$, MDEA, PZ, $\mathrm{CO_2(aq)}$, $\mathrm{MDEAH^{+}}$, $\mathrm{PZH^{+}}$, $\mathrm{PZCOO^{-}}$, $\mathrm{H^{+}PZCOO^{-}}$, $\mathrm{PZ(COO^{-})_2}$, $\mathrm{HCO_3^{-}}$, $\mathrm{CO_3^{2-}}$, $\mathrm{OH^{-}}$, $\mathrm{H^{+}}$ |

Tabel 11: Spesies sebenarnya pada paket Penangkapan CO$_2$



##### Kesetimbangan Kimia

Cairan memuat reaksi berikut, dengan Am menyatakan amina:


<a id="rxn:cap_r1"></a><a id="rxn:cap_r2"></a><a id="rxn:cap_r3"></a><a id="rxn:cap_r4"></a><a id="rxn:cap_r5"></a><a id="rxn:cap_r6"></a><a id="rxn:cap_r7"></a>

\[
\begin{alignat}
{2}
  \mathrm{H_2O}                     &\;\rightleftharpoons\; \mathrm{OH^{-} + H^{+}}
    &&\qquad \tag{14} \\
  \mathrm{CO_2(aq) + H_2O}          &\;\rightleftharpoons\; \mathrm{HCO_3^{-} + H^{+}}
    &&\qquad \tag{15} \\
  \mathrm{HCO_3^{-}}                &\;\rightleftharpoons\; \mathrm{CO_3^{2-} + H^{+}}
    &&\qquad \tag{16} \\
  \mathrm{AmH^{+}}                  &\;\rightleftharpoons\; \mathrm{Am + H^{+}}
    &&\qquad \text{(each amine)} \tag{17} \\
  \mathrm{AmCOO^{-} + H_2O}         &\;\rightleftharpoons\; \mathrm{Am + HCO_3^{-}}
    &&\qquad \text{(MEA, DEA, PZ)} \tag{18} \\
  \mathrm{H^{+}PZCOO^{-}}           &\;\rightleftharpoons\; \mathrm{PZCOO^{-} + H^{+}}
    &&\qquad \text{(PZ)} \tag{19} \\
  \mathrm{PZ(COO^{-})_2 + H_2O}     &\;\rightleftharpoons\; \mathrm{PZCOO^{-} + HCO_3^{-}}
    &&\qquad \text{(PZ)} \tag{20}
\end{alignat}
\]


Konstanta kesetimbangan adalah konstanta termodinamika pada skala fraksi mol:


<a id="eq:cap_keq"></a>

\[
\ln K_{x,r}(T) = \sum_{i} \nu_{i,r}\,\ln\!\left(x_{i}\,\gamma_{i}\right)\tag{21}
\]


dengan $\nu_{i,r}$ adalah koefisien stoikiometri spesies sebenarnya $i$ pada reaksi $r$. Air dan amina mengacu pada cairan murni; $\ce{CO2(aq)}$, $\mathrm{H^{+}PZCOO^{-}}$ dan ion mengacu pada pengenceran tak hingga dalam air ($\gamma_{i}^{*} \to 1$ sebagai $x_{\ce{H2O}} \to 1$).

Sebagian besar konstanta yang dipublikasikan berada pada skala molalitas dengan setiap zat terlarut pada pengenceran tak hingga. Paket ini mengonversinya dengan


<a id="eq:cap_kx_km"></a>

\[
\ln K_{x} = \ln K_{m} + \Delta\nu_{s}\,\ln M_{w}\tag{22}
\]


dengan $\Delta\nu_{s}$ adalah jumlah spesies zat terlarut yang terbentuk dikurangi jumlah yang dikonsumsi (air tidak dihitung) dan $M_{w} = 0.018015$ kg/mol. Untuk konstanta protonasi amina, reaksi [17](#rxn:cap_r4), amina kemudian dipindahkan ke acuan cairan murninya:


<a id="eq:cap_k4"></a>

\[
\ln K_{x,4} = \ln K_{m,4} + \ln M_{w} + \ln\gamma_{\mathrm{Am}}^{\infty}\tag{23}
\]


dengan $\gamma_{\mathrm{Am}}^{\infty}$ adalah koefisien aktivitas pengenceran tak hingga amina dalam air dari pasangan NRTL air–amina pada model itu sendiri, sehingga konstanta dan parameter biner tetap konsisten. Tabel [12](#tab:cap_constants) mencantumkan konstanta beserta sumbernya.

Ketiga konstanta karbamat piperazina berasal dari pengukuran $^{1}$H NMR oleh Ermatchkov, Pérez-Salado Kamps dan Maurer  (283 hingga 333 K), seperti yang ditabulasikan oleh Cullinane  pada skala fraksi mol dengan setiap zat terlarut pada pengenceran tak hingga dalam air. Konstanta ini diberikan pada 313.15 K dengan ketergantungan suhu van ’t Hoff:


<a id="eq:cap_vanthoff"></a>

\[
\ln K(T) = \ln K(313.15\,\mathrm{K})
    - \frac{\Delta H}{R}\left(\frac{1}{T} - \frac{1}{313.15\,\mathrm{K}}\right)\tag{24}
\]


Nilai pada 313.15 K adalah nilai dari sumbernya. Entalpi reaksi digeser dalam jumlah kecil pada fitting parameter pasangan terhadap tekanan parsial $\ce{CO2}$ dan kalor hingga 150 °C, karena data NMR berhenti pada 333 K. Reaksi [18](#rxn:cap_r5) dan [20](#rxn:cap_r7) untuk PZ diperoleh dengan menggabungkan konstanta ini dengan reaksi [15](#rxn:cap_r2), dan PZ dipindahkan ke acuan cairan murninya dengan $\ln\gamma_{\mathrm{PZ}}^{\infty}$ seperti pada Pers. [23](#eq:cap_k4).



<a id="tab:cap_constants"></a>



| Reaksi | Korelasi | Sumber |
|:---|:---|:---|
| [14](#rxn:cap_r1) | $\ln K_{m} = 140.932 - 13445.9/T - 22.4773\ln T$ | Edwards dkk.  |
| [15](#rxn:cap_r2) | $\ln K_{m} = 235.482 - 12092.1/T - 36.7816\ln T$ | Edwards dkk.  |
| [16](#rxn:cap_r3) | $\ln K_{m} = 220.067 - 12431.7/T - 35.4819\ln T$ | Edwards dkk.  |
| [17](#rxn:cap_r4), MEA | $\mathrm{p}K_{m} = 2677.91/T + 0.3869 + 0.0004277\,T$ | Bates dan Pinching , Pers. 10 |
| [17](#rxn:cap_r4), DEA | $\ln K_{m} = -26.5 - 4035/T + 3.44\ln T$ | Posey , Tabel 5.8 |
| [17](#rxn:cap_r4), MDEA | $\ln K_{m} = -59.55 - 1709/T + 8.01\ln T$ | Posey , Tabel 5.8 |
| [17](#rxn:cap_r4), PZ | $\mathrm{p}K_{m} = 9.86$ pada 20 °C, entalpi disosiasi 42.87 kJ/mol pada 25 °C, $\Delta C_{p} = 75$ J/(mol K) | Hetzer, Robinson dan Bates , seperti dirangkum oleh Cullinane , Tabel 5.9 |
| [18](#rxn:cap_r5), MEA | $\ln K_{x} = 2.8898 - 3635.09/T$ | Austgen , Tabel 4.1 (25 hingga 120 °C) |
| [18](#rxn:cap_r5), DEA | $\ln K_{x} = 4.5146 - 3417.34/T$ | Austgen , Tabel 4.1 (25 hingga 120 °C) |
| $\mathrm{PZ + CO_2(aq)} \rightleftharpoons \mathrm{PZCOO^{-} + H^{+}}$ | $K_{x}(313.15\,\mathrm{K}) = 9.24\times10^{-6}$; $\Delta H = -26.64$ kJ/mol (sumber $-25.3$) | Ermatchkov dkk. , melalui Cullinane , Tabel 5.12 |
| [19](#rxn:cap_r6) | $K_{x}(313.15\,\mathrm{K}) = 1.13\times10^{-11}$; $\Delta H = +33.72$ kJ/mol (sumber $+29.0$) | sama |
| $\mathrm{PZCOO^{-} + CO_2(aq)} \rightleftharpoons \mathrm{PZ(COO^{-})_2 + H^{+}}$ | $K_{x}(313.15\,\mathrm{K}) = 8.86\times10^{-7}$; $\Delta H = -7.12$ kJ/mol (sumber $-6.2$) | sama |

Tabel 12: Konstanta kesetimbangan pada paket Penangkapan CO$_2$ ($T$ dalam K). $K_{m}$: skala molalitas, dikonversi dengan Pers. [22](#eq:cap_kx_km) dan [23](#eq:cap_k4); $K_{x}$: skala fraksi mol.



##### Koefisien Aktivitas

Koefisien aktivitas spesies sebenarnya berasal dari model NRTL elektrolit dalam bentuk yang digeneralisasi oleh Chen dan Song , yang ditulis untuk pelarut campuran. Energi Gibbs berlebih adalah jumlah suku jarak jauh dan suku jarak pendek:


<a id="eq:cap_gex"></a>

\[
\frac{G^{\mathrm{ex}}}{RT} = \frac{G^{\mathrm{ex,PDH}}}{RT} + \frac{G^{\mathrm{ex,lc}}}{RT}\tag{25}
\]


###### Suku jarak jauh

Suku Pitzer–Debye–Hückel sama dengan suku pada paket eNRTL (Bagian [NRTL Elektrolit (eNRTL)](#sec:enrtl)), dengan air sebagai pelarut:


<a id="eq:cap_pdh"></a>

\[
\frac{G^{\mathrm{ex,PDH}}}{RT} = -\Big(\sum_{k} n_{k}\Big)
    \left(\frac{1}{M_{w}}\right)^{1/2}
    \frac{4A_{\varphi}I_{x}}{\rho}\,\ln\!\left(1 + \rho I_{x}^{1/2}\right),
  \qquad
  I_{x} = \frac{1}{2}\sum_{i} x_{i} z_{i}^{2}\tag{26}
\]


dengan parameter pendekatan terdekat $\rho = 14.9$ dan parameter Debye–Hückel $A_{\varphi}$ dihitung dari konstanta dielektrik dan densitas air pada suhu sistem. Suku Born untuk perubahan permitivitas antara air dan pelarut campuran tidak disertakan.

###### Suku jarak pendek

Suku komposisi lokal memiliki satu sel untuk setiap spesies molekuler $m$ (air, amina, $\ce{CO2(aq)}$ dan, untuk PZ, $\mathrm{H^{+}PZCOO^{-}}$) dan satu sel untuk setiap ion. Dengan $X_{j} = x_{j}C_{j}$ ($C_{j} = |z_{j}|$ untuk ion dan 1 untuk molekul), sel molekuler menyumbang


<a id="eq:cap_lc_mol"></a>

\[
\frac{G^{\mathrm{ex,lc}}_{\mathrm{mol}}}{RT} = \sum_{m} n_{m}\,
    \frac{\sum_{j} X_{j}G_{jm}\tau_{jm}}{\sum_{j} X_{j}G_{jm}}\tag{27}
\]


dengan $j$ mencakup semua spesies. Untuk pasangan molekul–molekul, $G_{jm} = \exp(-\alpha\tau_{jm})$. Untuk ion di sekitar molekul, parameternya adalah rata-rata atas pasangan ion: $G_{cm} = \sum_{a} Y_{a}G_{ca,m}$ dan $\tau_{cm} = -\ln(G_{cm})/\alpha$, dengan $Y_{a}$ fraksi muatan anion $a$ di antara anion (dan hal yang sama untuk anion dengan fraksi kation). Sel kation dan anion mengikuti Chen dan Song ; untuk kation $c$,


<a id="eq:cap_lc_cat"></a>

\[
\frac{G^{\mathrm{ex,lc}}_{c}}{RT} = z_{c}n_{c}\sum_{a'} Y_{a'}\,
    \frac{\sum_{m} X_{m}G_{m c,a'c}\tau_{m c,a'c}}
         {\sum_{m} X_{m}G_{m c,a'c} + \sum_{a} X_{a}},
  \qquad
  \tau_{m c,a'c} = \tau_{cm} - \tau_{ca',m} + \tau_{m,ca'}\tag{28}
\]


dan sel anion ditulis dengan cara yang sama. Faktor non-keacakan adalah $\alpha = 0.2$ untuk setiap pasangan. Ion, $\ce{CO2(aq)}$ dan $\mathrm{H^{+}PZCOO^{-}}$ mengacu pada pengenceran tak hingga dalam air dengan mengurangkan dari $G^{\mathrm{ex}}$ bagian yang linear terhadap jumlahnya pada pengenceran tak hingga dalam air murni. Koefisien aktivitas adalah turunan $\ln\gamma_{i} = \partial(G^{\mathrm{ex}}/RT)/\partial n_{i}$, yang diambil secara eksak dalam satu lintasan atas jumlah sebenarnya, sehingga memenuhi persamaan Gibbs–Duhem.

Setiap parameter pasangan memiliki bentuk


<a id="eq:cap_tau"></a>

\[
\tau = a + b\left(\frac{1}{T} - \frac{1}{298.15\,\mathrm{K}}\right)\tag{29}
\]


kecuali pasangan air–PZ, yang memakai $\tau = a + d\,T$ seperti yang dipublikasikan oleh Hilliard . Tabel [13](#tab:cap_tau) mencantumkan parameter dan data yang menjadi dasar fitting setiap set. Pasangan air–amina pada MEA dan MDEA difitting terhadap kesetimbangan uap–cair amina + air; pasangan air–DEA dan air–PZ adalah nilai yang dipublikasikan dan dipakai apa adanya. Parameter pasangan molekul–ion difitting terhadap tekanan parsial $\ce{CO2}$ dan kalor absorpsi kalorimetri secara bersamaan. Setiap pasangan yang tidak tercantum memakai nilai bawaan Chen dan Evans : $\tau_{m,ca} = 8$ dan $\tau_{ca,m} = -4$ untuk pasangan molekul–ion, nol untuk pasangan molekul–molekul (termasuk air–$\ce{CO2}$ dan amina–$\ce{CO2}$).



<a id="tab:cap_tau"></a>



<table>
<caption>Tabel 13: Parameter NRTL Elektrolit pada paket Penangkapan CO<span class="math inline">\(_2\)</span>, <span class="math inline">\(\tau = a + b\,(1/T - 1/298.15\,\mathrm{K})\)</span>. “Air, (MEAH<span class="math inline">\(^{+}\)</span>, MEACOO<span class="math inline">\(^{-}\)</span>)” adalah <span class="math inline">\(\tau_{m,ca}\)</span> air di sekitar pasangan ion; urutan sebaliknya adalah <span class="math inline">\(\tau_{ca,m}\)</span>.</caption>
<thead>
<tr>
<th style="text-align: left;">Pasangan</th>
<th style="text-align: right;"><span class="math inline">\(a\)</span></th>
<th style="text-align: right;"><span class="math inline">\(b\)</span> (K)</th>
<th style="text-align: left;">Difitting ke</th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;">Pasangan</td>
<td style="text-align: right;"><span class="math inline">\(a\)</span></td>
<td style="text-align: right;"><span class="math inline">\(b\)</span> (K)</td>
<td style="text-align: left;">Difitting ke</td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: right;"></td>
<td style="text-align: right;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">air, MEA (air di sekitar MEA)</td>
<td style="text-align: right;"><span class="math inline">\(0.8270\)</span></td>
<td style="text-align: right;"><span class="math inline">\(1616.5\)</span></td>
<td style="text-align: left;">tekanan total MEA + air, 283–363 K <span class="citation" data-cites="Belabbaci2009"></span>; tekanan total dan MEA dalam uap, 313–373 K <span class="citation" data-cites="KimSvendsen2008"></span></td>
</tr>
<tr>
<td style="text-align: left;">MEA, air</td>
<td style="text-align: right;"><span class="math inline">\(-1.6974\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-1422.8\)</span></td>
<td style="text-align: left;">sama</td>
</tr>
<tr>
<td style="text-align: left;">air, (MEAH<span class="math inline">\(^{+}\)</span>, MEACOO<span class="math inline">\(^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(8.6390\)</span></td>
<td style="text-align: right;"><span class="math inline">\(4330.6\)</span></td>
<td style="text-align: left;">tekanan parsial <span class="math inline">\(\ce{CO2}\)</span> <span class="citation" data-cites="Jou1995 Wagner2013"></span>; kalor larutan integral <span class="citation" data-cites="Arcis2011"></span></td>
</tr>
<tr>
<td style="text-align: left;">(MEAH<span class="math inline">\(^{+}\)</span>, MEACOO<span class="math inline">\(^{-}\)</span>), air</td>
<td style="text-align: right;"><span class="math inline">\(-4.3474\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-1619.4\)</span></td>
<td style="text-align: left;">sama</td>
</tr>
<tr>
<td style="text-align: left;">air, (MEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(6.6966\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-3457.6\)</span></td>
<td style="text-align: left;">sama</td>
</tr>
<tr>
<td style="text-align: left;">(MEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>), air</td>
<td style="text-align: right;"><span class="math inline">\(-3.2317\)</span></td>
<td style="text-align: right;"><span class="math inline">\(1691.2\)</span></td>
<td style="text-align: left;">sama</td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: right;"></td>
<td style="text-align: right;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">air, DEA (air di sekitar DEA)</td>
<td style="text-align: right;"><span class="math inline">\(4.7593\)</span></td>
<td style="text-align: right;"><span class="math inline">\(175.1\)</span></td>
<td style="text-align: left;">diambil dari Posey <span class="citation" data-cites="Posey1996"></span>, Tabel 3.8 (<span class="math inline">\(\tau = 4.172 + 175.1/T\)</span>)</td>
</tr>
<tr>
<td style="text-align: left;">DEA, air</td>
<td style="text-align: right;"><span class="math inline">\(-3.4116\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-546.4\)</span></td>
<td style="text-align: left;">diambil dari Posey <span class="citation" data-cites="Posey1996"></span>, Tabel 3.8 (<span class="math inline">\(\tau = -1.579 - 546.4/T\)</span>)</td>
</tr>
<tr>
<td style="text-align: left;">air, (DEAH<span class="math inline">\(^{+}\)</span>, DEACOO<span class="math inline">\(^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(11.5183\)</span></td>
<td style="text-align: right;"><span class="math inline">\(554.4\)</span></td>
<td style="text-align: left;">tekanan parsial <span class="math inline">\(\ce{CO2}\)</span> <span class="citation" data-cites="Ghalib2016 Suleman2016"></span>; kalor larutan integral <span class="citation" data-cites="Arcis2012"></span></td>
</tr>
<tr>
<td style="text-align: left;">(DEAH<span class="math inline">\(^{+}\)</span>, DEACOO<span class="math inline">\(^{-}\)</span>), air</td>
<td style="text-align: right;"><span class="math inline">\(-5.4626\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-458.2\)</span></td>
<td style="text-align: left;">sama</td>
</tr>
<tr>
<td style="text-align: left;">air, (DEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(8.2991\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-4494.8\)</span></td>
<td style="text-align: left;">sama</td>
</tr>
<tr>
<td style="text-align: left;">(DEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>), air</td>
<td style="text-align: right;"><span class="math inline">\(-4.0348\)</span></td>
<td style="text-align: right;"><span class="math inline">\(1674.2\)</span></td>
<td style="text-align: left;">sama</td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: right;"></td>
<td style="text-align: right;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">air, MDEA (air di sekitar MDEA)</td>
<td style="text-align: right;"><span class="math inline">\(-2.8375\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-2679.1\)</span></td>
<td style="text-align: left;">tekanan total, 313–373 K <span class="citation" data-cites="KimSvendsen2008"></span>; suhu gelembung dan MDEA dalam uap, 5 hingga 40 kPa <span class="citation" data-cites="Soames2018"></span></td>
</tr>
<tr>
<td style="text-align: left;">MDEA, air</td>
<td style="text-align: right;"><span class="math inline">\(2.5972\)</span></td>
<td style="text-align: right;"><span class="math inline">\(2415.3\)</span></td>
<td style="text-align: left;">sama</td>
</tr>
<tr>
<td style="text-align: left;">air, (MDEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(8.3416\)</span></td>
<td style="text-align: right;"><span class="math inline">\(3958.8\)</span></td>
<td style="text-align: left;">tekanan parsial <span class="math inline">\(\ce{CO2}\)</span> <span class="citation" data-cites="Dey2018 Najafloo2015 Xiao2018 Shokouhi2015"></span>; kalor larutan integral <span class="citation" data-cites="Arcis2008 Arcis2009"></span></td>
</tr>
<tr>
<td style="text-align: left;">(MDEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>), air</td>
<td style="text-align: right;"><span class="math inline">\(-4.0854\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-1532.9\)</span></td>
<td style="text-align: left;">sama</td>
</tr>
<tr>
<td style="text-align: left;">MDEA, (MDEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(14.6616\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">sama</td>
</tr>
<tr>
<td style="text-align: left;">(MDEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>), MDEA</td>
<td style="text-align: right;"><span class="math inline">\(3.9382\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">sama</td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: right;"></td>
<td style="text-align: right;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">air, PZ (air di sekitar PZ)</td>
<td colspan="2" style="text-align: left;"><span class="math inline">\(-7.68 + 0.0107\,T\)</span></td>
<td style="text-align: left;">diambil dari Hilliard <span class="citation" data-cites="Hilliard2008"></span>, Tabel 9.3-4</td>
</tr>
<tr>
<td style="text-align: left;">PZ, air</td>
<td colspan="2" style="text-align: left;"><span class="math inline">\(-6.42 + 0.0249\,T\)</span></td>
<td style="text-align: left;">sama</td>
</tr>
<tr>
<td style="text-align: left;">air, (PZH<span class="math inline">\(^{+}\)</span>, PZCOO<span class="math inline">\(^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(6.7270\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">tekanan parsial <span class="math inline">\(\ce{CO2}\)</span> <span class="citation" data-cites="Dugas2011 Ermatchkov2006 Xu2011"></span>; kalor absorpsi diferensial yang diukur oleh Kim (2007) dan ditabulasikan oleh Hilliard <span class="citation" data-cites="Hilliard2008"></span>; difitting bersama ketiga pergeseran entalpi karbamat</td>
</tr>
<tr>
<td style="text-align: left;">(PZH<span class="math inline">\(^{+}\)</span>, PZCOO<span class="math inline">\(^{-}\)</span>), air</td>
<td style="text-align: right;"><span class="math inline">\(-3.8619\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">sama</td>
</tr>
<tr>
<td style="text-align: left;">air, (PZH<span class="math inline">\(^{+}\)</span>, PZ(COO<span class="math inline">\(^{-}\)</span>)<span class="math inline">\(_2\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(8.3952\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">sama</td>
</tr>
<tr>
<td style="text-align: left;">(PZH<span class="math inline">\(^{+}\)</span>, PZ(COO<span class="math inline">\(^{-}\)</span>)<span class="math inline">\(_2\)</span>), air</td>
<td style="text-align: right;"><span class="math inline">\(-5.0428\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">sama</td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: right;"></td>
<td style="text-align: right;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">MDEA, PZ (MDEA di sekitar PZ)</td>
<td style="text-align: right;"><span class="math inline">\(-0.0629\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">tekanan parsial <span class="math inline">\(\ce{CO2}\)</span> pada 7 m MDEA/2 m PZ dan 5 m MDEA/5 m PZ <span class="citation" data-cites="ChenX2011"></span>; tekanan parsial PZ dan MDEA pada campuran yang sama <span class="citation" data-cites="Nguyen2013"></span></td>
</tr>
<tr>
<td style="text-align: left;">PZ, MDEA</td>
<td style="text-align: right;"><span class="math inline">\(-5.7042\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">sama</td>
</tr>
<tr>
<td style="text-align: left;">air, (MDEAH<span class="math inline">\(^{+}\)</span>, PZCOO<span class="math inline">\(^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(7.0549\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">sama</td>
</tr>
<tr>
<td style="text-align: left;">(MDEAH<span class="math inline">\(^{+}\)</span>, PZCOO<span class="math inline">\(^{-}\)</span>), air</td>
<td style="text-align: right;"><span class="math inline">\(-4.6114\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">sama</td>
</tr>
<tr>
<td style="text-align: left;">air, (MDEAH<span class="math inline">\(^{+}\)</span>, PZ(COO<span class="math inline">\(^{-}\)</span>)<span class="math inline">\(_2\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(10.3464\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">sama</td>
</tr>
<tr>
<td style="text-align: left;">(MDEAH<span class="math inline">\(^{+}\)</span>, PZ(COO<span class="math inline">\(^{-}\)</span>)<span class="math inline">\(_2\)</span>), air</td>
<td style="text-align: right;"><span class="math inline">\(-5.3367\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">sama</td>
</tr>
</tbody>
</table>



###### Catatan tentang pasangan biner

Pasangan air–PZ dari Hilliard mereproduksi tekanan parsial PZ di atas PZ tanpa muatan yang diukur oleh Hilliard  (0.9 hingga 5 mol/kg, 33 hingga 63 °C) dalam 24 % dan data Nguyen  dalam 12 dan 21 %, yang semuanya tidak difitting. Tidak ada data uap–cair DEA + air terbuka pada rentang model yang tersedia: Austgen  dan Posey  memfitting pasangan air–DEA mereka terutama terhadap tekanan total yang tidak dipublikasikan. Pasangan Posey mereproduksi entalpi berlebih DEA + air yang diukur oleh Li dkk.  dengan rata-rata 5.2 % dan memberikan fitting $\ce{CO2}$ yang lebih baik daripada pasangan Austgen, sehingga paket ini memakainya.

##### Kesetimbangan Fasa dan Flash

Fugasitas cairan senyawa semu adalah fugasitas spesies molekulernya dalam cairan yang terspesiasi:


<a id="eq:cap_fw"></a><a id="eq:cap_fa"></a><a id="eq:cap_fc"></a>

\[
\begin{align}
  f_{\ce{H2O}}^{L} &= x_{\ce{H2O}}\,\gamma_{\ce{H2O}}\,P_{\ce{H2O}}^{\mathrm{sat}}(T)
    \tag{30} \\
  f_{\mathrm{Am}}^{L} &= x_{\mathrm{Am}}\,\gamma_{\mathrm{Am}}\,P_{\mathrm{Am}}^{\mathrm{sat}}(T)
    \tag{31} \\
  f_{\ce{CO2}}^{L} &= x_{\ce{CO2(aq)}}\,\gamma_{\ce{CO2(aq)}}^{*}\,H_{\ce{CO2}}(T)\,
    \exp\!\left[\frac{\bar{v}_{\ce{CO2}}^{\infty}\,(P - P_{\ce{H2O}}^{\mathrm{sat}})}{RT}\right]
    \tag{32}
\end{align}
\]


dengan $x_{i}$ dan $\gamma_{i}$ adalah fraksi mol sebenarnya dan koefisien aktivitas. $P^{\mathrm{sat}}$ adalah tekanan uap cairan murni; untuk amina, ini adalah tekanan uap cairan juga di bawah titik leleh (piperazina meleleh pada 106 °C, DEA pada 28 °C). Konstanta Henry $\ce{CO2}$ dalam air adalah milik Carroll, Slupsky dan Mather ,


<a id="eq:cap_henry"></a>

\[
\ln\frac{H_{\ce{CO2}}}{\mathrm{MPa}} = -6.8346 + \frac{1.2817\times10^{4}}{T}
    - \frac{3.7668\times10^{6}}{T^{2}} + \frac{2.997\times10^{8}}{T^{3}}\tag{33}
\]


dan $\bar{v}_{\ce{CO2}}^{\infty} = 34$ cm$^{3}$/mol adalah volume molar parsial $\ce{CO2}$ pada pengenceran tak hingga dalam air. Koefisien fugasitas yang dipakai flash adalah $\varphi_{i}^{L} = f_{i}^{L}/(x_{i}^{\mathrm{app}}P)$, dengan $x_{i}^{\mathrm{app}}$ fraksi mol semu. Fasa uap mengikuti persamaan keadaan Peng–Robinson .

Spesiasi menyelesaikan persamaan kesetimbangan [21](#eq:cap_keq) bersama dengan neraca setiap amina, karbon dan oksigen serta elektronetralitas, dengan metode Newton pada logaritma jumlah sebenarnya (8 hingga 13 yang tidak diketahui), dengan turunan koefisien aktivitas pada Jacobian dan pencarian garis. Setiap spesiasi dimulai dari yang terdekat di antara spesiasi terbaru. Gas selain $\ce{CO2}$ ($\ce{N2}$, $\ce{O2}$, $\ce{H2S}$ dan seterusnya) tidak ikut dalam reaksi apa pun: gas tersebut larut secara fisik (hukum Henry untuk $\ce{H2S}$ dan gas superkritis) dan hanya mengencerkan spesies sebenarnya. Karena itu, paket ini tidak menggambarkan pengolahan $\ce{H2S}$.

Flash PT menyelesaikan $\ln K_{i} = \ln\varphi_{i}^{L}(\boldsymbol{x})
- \ln\varphi_{i}^{V}(\boldsymbol{y})$ dengan metode Newton pada $\ln K$ setelah beberapa langkah substitusi teredam. Di sekitar loading 0.5 mol/mol, tekanan parsial $\ce{CO2}$ naik sepuluh kali lipat dalam beberapa perseratus loading, dan substitusi berurutan biasa berosilasi di sana. Persamaan Rachford–Rice diselesaikan sebagai flash negatif, sehingga flash PV dan TV menemukan titik gelembung atau titik embun dengan membatasi pada fraksi uap yang kontinu. Flash PH dan PS memanggil flash PT; untuk MDEA + PZ, flash ini membatasi suhu secara langsung, karena kurva didih campuran yang curam di dekat titik gelembungnya dapat menghentikan algoritma PH standar pada suhu yang salah. Cairan uji yang $\ce{CO2}$-nya lebih dari separuh dari air + amina + $\ce{CO2}$ berada di luar model dan memakai fugasitas molekuler yang dijelaskan di bawah untuk aliran tanpa amina.

##### Entalpi dan Entropi

Entalpi molar parsial suatu senyawa relatif terhadap gas idealnya mengikuti ketergantungan suhu fugasitas cairannya:


<a id="eq:cap_hbar"></a>

\[
\bar{H}_{i} - H_{i}^{\mathrm{ig}} = -RT^{2}
    \left(\frac{\partial\ln f_{i}^{L}}{\partial T}\right)_{P,\boldsymbol{x}^{\mathrm{app}}}\tag{34}
\]


Untuk $\ce{CO2}$, yang dijaga pada acuan gas idealnya, suku ini memuat kalor larutan fisik, entalpi reaksi (melalui kemiringan suhu konstanta reaksi) dan entalpi berlebih pada model NRTL elektrolit, sehingga kalor absorpsi muncul dari neraca entalpi operasi unit apa pun. Air dan amina mempertahankan kalor penguapan paket untuk bagian $\partial\ln P^{\mathrm{sat}}/\partial T$ dan menambahkan $-RT^{2}\,\partial\ln(x\gamma)/\partial T$ dari spesies sebenarnya. Turunannya adalah selisih terpusat pada spesiasi di $T \pm 0.01$ K. Entropi konsisten dengan entalpi melalui $G^{R} = RT\sum_{i} x_{i}^{\mathrm{app}}\ln(f_{i}/f_{i}^{\mathrm{ref}})$ dengan fugasitas acuan yang sama.

Cairan tanpa amina memakai entalpi paket elektrolit (gas ideal dikurangi kalor penguapan), ditambah entalpi berlebih brine jika opsi itu aktif (Bagian [Penyimpanan CO$_2$ (Duan–Sun)](#sec:ccus_storage)). Entalpi dan entropi uap adalah nilai gas ideal ditambah residual akar uap Peng–Robinson, dengan $k_{ij}$ yang sama seperti pada fugasitas uap: untuk $\ce{CO2}$ pada 40 °C dan 30 bar, entalpi residualnya adalah $-28.9$ kJ/kg (CoolProp $-28.1$), dan kompresor $\ce{CO2}$ dari 1.5 ke 30 bar pada efisiensi 75 % menyerap 1425.4 kW (CoolProp 1423.8 kW).

##### Densitas Cairan

Densitas cairan berasal dari volume molar pada fraksi mol semu:


<a id="eq:cap_density"></a>

\[
V = x_{W}V_{W}(T) + x_{A}V_{A}(T) + x_{W}x_{A}(k_{0} + k_{1}\theta)
      + x_{C}(k_{2} + k_{3}\theta),
  \qquad \theta = T - 298.15\,\mathrm{K},
  \qquad \rho = M/V\tag{35}
\]


dengan W, A dan C masing-masing menyatakan air, amina dan $\ce{CO2}$, $V_{A} = A_{0} + A_{1}\theta$ dan $V_{W}$ adalah fitting kuadratik terhadap densitas air IAPWS-95 pada 0.1 MPa . Volume molar semu $\ce{CO2}$ mendekati nol (sekitar 0.4 cm$^{3}$/mol untuk MEA): karbamat dan bikarbonat yang dibentuknya hampir tidak memakan ruang, sehingga pelarut yang termuati lebih padat daripada pelarut lean. Parameter difitting terhadap Amundsen, Øi dan Eimer  untuk MEA, Han dkk.  untuk DEA dan MDEA, serta Freeman dan Rochelle  bersama Samanta dan Bandyopadhyay  untuk PZ. Untuk piperazina, $V_{A}$ dan $k_{0}$ adalah konstanta hasil fitting untuk larutan berair dan tidak mewakili volume piperazina cair. Campuran MDEA + PZ memakai suku setiap amina, suku $\ce{CO2}$ dibobot dengan fraksi mol amina, dan satu suku silang $x_{\mathrm{MDEA}}x_{\mathrm{PZ}}k_{MP}$ yang difitting terhadap campuran lean . Senyawa terlarut lain menambahkan volume molar cairnya sendiri.

##### pH dan Kekuatan Ionik

pH dan kekuatan ionik suatu cairan berasal dari spesiasinya. pH berada pada skala molalitas,


<a id="eq:cap_ph"></a>

\[
\mathrm{pH} = -\log_{10}\!\left(\frac{x_{\ce{H+}}\,\gamma_{\ce{H+}}^{*}}{M_{w}}\right)\tag{36}
\]


dengan koefisien aktivitas model yang dikonversi dari skala fraksi mol ke skala molalitas.

##### Cakupan dan Keterbatasan

Paket ini mendeteksi amina dari nomor CAS-nya, kemudian dari namanya (huruf besar/kecil, spasi dan tanda baca diabaikan). Bergantung pada daftar senyawa, paket ini mengambil salah satu dari tiga jalur:

- Air dengan MEA, DEA, MDEA, PZ, atau MDEA dengan PZ (tanpa ion atau garam): model NRTL elektrolit dengan kesetimbangan kimia yang dijelaskan di atas.

- Air dan gas tanpa amina: flash molekuler, dengan tekanan uap untuk air, hukum Henry untuk $\ce{CO2}$ dan $\ce{H2S}$ (juga di bawah suhu kritisnya jika ada air) dan Peng–Robinson untuk uap.

- Air dengan ion atau garam dan tanpa amina: spesiasi elektrolit dari paket elektrolit dasar.

Paket ini menolak, dengan pesan pada flash, AMP dan setiap campuran amina selain MDEA + PZ, serta amina apa pun bersama ion atau garam (garam tahan panas, $\ce{Na+}$, $\ce{Cl-}$ dan seterusnya). Model ini tidak memiliki parameter untuk ion lain, dan spesiasi ion pada paket dasar tidak membawa kimia amina yang konsisten dengannya.

Keterbatasan utamanya adalah:

- **Rentang fitting.** MEA: 15 dan 30 mass % (2.8 hingga 7.3 mol/kg), 313 hingga 393 K. DEA: 2 dan 4 M, 303 hingga 353 K. MDEA: 298 hingga 363 K, dengan kalor pada 322.5 dan 372.9 K; di atas 100 °C, kelarutan bertumpu pada konstanta protonasi Posey (data hingga 150 °C) dan pada kalor. PZ: 1 hingga 12 mol/kg, 313 hingga 423 K. MDEA + PZ: parameter silang bertumpu pada dua komposisi (7 m/2 m dan 5 m/5 m) dari 40 hingga 100 °C; di atas 100 °C, campuran 7/2 menghasilkan nilai sekitar 2 kali lebih rendah daripada Xu . Tekanan parsial $\ce{CO2}$ hingga 1.2 MPa (MEA hingga 500 kPa). Di atas 120 °C, konstanta karbamat MEA dan DEA dari Austgen diekstrapolasi.

- **Piperazina padat.** Piperazina heksahidrat padat (dan, pada larutan yang sangat kaya, hidrat $\mathrm{H^{+}PZCOO^{-}}$) tidak dimodelkan. Freeman  menemukan PZ 8 hingga 10 mol/kg tidak larut di bawah sekitar 0.22 hingga 0.25 mol $\ce{CO2}$ per mol alkalinitas pada 21 °C dan di bawah sekitar 0.05 pada 40 °C. Flash pada daerah tersebut mengembalikan cairan yang sebenarnya akan mengendap.

- **Kalor absorpsi PZ pada 120 °C.** Kalor diferensial Kim (2007) pada 393 K berada 25 hingga 35 kJ/mol di atas model, sedangkan kalornya pada 313 dan 353 K serta kemiringan suhu data kelarutan menempatkan kalor di dekat 70 hingga 82 kJ/mol. Kalor model untuk PZ 8 mol/kg pada 0.5 mol/mol adalah 80, 73, 67 dan 63 kJ/mol pada 40, 80, 120 dan 150 °C.

- **Kinetika MDEA.** Flash adalah flash kesetimbangan. Reaksi lambat $\ce{CO2}$ dengan MDEA pada absorber nyata tidak dimodelkan; model kolom berbasis laju harus menyediakannya.

- **Pasangan air–DEA.** Pasangan ini berasal dari Posey, yang memfittingnya terhadap tekanan total yang tidak dipublikasikan; satu-satunya pemeriksaan terbuka adalah entalpi berlebih DEA + air. Tekanan total Shin dan Kim  pada 393 K mengimplikasikan koefisien aktivitas air sebesar 2.5 pada $x_{\ce{H2O}} = 0.23$, sedangkan kedua pasangan air–DEA yang dipublikasikan memberikan 0.48 hingga 0.5, sehingga data itu tidak dipakai.

- **Kalor MEA.** Kalor diferensial pada 313 K lebih eksotermik hingga 13 kJ/mol daripada kalorimetri Mondal dkk.  di antara 0.2 dan 0.45 mol/mol, sedangkan kalor integral Arcis dkk. pada 322.5 K, yang diikuti oleh fitting, berada pada $-88$ hingga $-97$ kJ/mol.

- **Volatilitas amina.** Tidak tersedia volatilitas MEA hasil pengukuran di atas larutan termuati; MEA pada uap mengikuti parameter air–MEA dan spesiasi (sekitar 1.9 Pa di atas MEA 30 mass % pada 0.4 mol/mol dan 40 °C). MDEA pada uap di atas campuran kaya MDEA sekitar 50 % di atas data Soames dkk. (Tabel [16](#tab:capture_amine_volatility)).

- **Kecepatan.** Spesiasi PZ, dengan sebelas spesies sebenarnya, memerlukan waktu sekitar dua kali lipat MEA; campuran MDEA + PZ, dengan tiga belas, sekitar tiga kali lipat MDEA saja.

##### Validasi

Tabel [14](#tab:capture_co2_solubility) hingga [17](#tab:capture_density) membandingkan paket dengan data eksperimen. Tabel tersebut dihasilkan oleh skrip `validate.py` di folder fitting pada sumber paket (`Capture/Fitting`), yang memanggil paket yang dikirimkan untuk setiap titik data: fugasitas cairan, entalpi dan densitas pada komposisi semu setiap titik, tanpa flash. Folder yang sama berisi berkas data (satu per sumber, dengan kutipan, DOI dan penggunaan setiap baris), skrip fitting dan hasil titik demi titik.

Kolom *Penggunaan* menyatakan bagaimana setiap set data masuk ke dalam paket: *fit* berarti parameter diregresikan terhadapnya, *cek* berarti set itu hanya dibandingkan. Tekanan parsial $\ce{CO2}$ hasil pengukuran dikonversi menjadi fugasitas dengan koefisien virial kedua $\ce{CO2}$ dan dibandingkan dengan fugasitas $\ce{CO2}$ pada cairan; untuk set data yang melaporkan tekanan total, tekanan parsial $\ce{CO2}$ adalah tekanan total dikurangi tekanan parsial air dari hukum Raoult. Kolom loading memberikan selisih rata-rata antara loading terukur dan loading yang membuat paket memenuhi tekanan parsial terukur. Kalor larutan integral adalah entalpi cairan termuati dikurangi entalpi cairan lean dan gas $\ce{CO2}$ pada $T$ dan $P$, per mol $\ce{CO2}$; kalor diferensial adalah hal yang sama pada langkah loading 0.02 mol/mol.

Beberapa titik tidak disertakan: data Wagner dkk. di atas 500 kPa $\ce{CO2}$, data $\ce{CO2}$ lainnya di atas 1.2 MPa, data PZ dan MDEA + PZ di atas 150 °C, serta kalor Arcis dkk. melewati batas kelarutan setiap percobaan (dengan percobaan MEA di dekat 5 MPa pada 372.9 K).

Beberapa set data tidak sesuai dengan yang lain, dan fitting mengikuti mayoritas:

- MDEA: set Dey dkk., Zoghi dkk. dan Harris dkk. berbeda 2 hingga 8 kali lipat dari yang lain pada konsentrasi dan suhu yang sama. Pada 313 K dan sekitar 0.47 mol/mol, Dey dkk. memberikan 8 kPa dalam MDEA 30 mass %, sedangkan Leontiadis dkk. memberikan 20 kPa dalam 23.4 mass %.

- PZ: set Bougie dan Iliuta, Dash dkk. dan Suleman dkk. berbeda dari data University of Texas dan Maurer sebesar satu hingga tiga orde besar pada tekanan parsial $\ce{CO2}$ pada loading yang sama (untuk PZ 4.35 mol/kg pada 0.77 mol/mol dan 308 K, 1048 kPa terhadap sekitar 3 kPa dari model, yang mengikuti Dugas dan Rochelle di sana).

- DEA: Ghalib dkk. dan Suleman dkk. saling tidak sesuai di antara 0.5 dan 0.8 mol/mol pada 313 K; model berada hingga 70 % di atas yang pertama dan hingga 30 % di bawah yang kedua. Titik-titik Han dan Wee, yang dibaca sebagai gram $\ce{CO2}$ per kg pelarut, berada 0.1 hingga 0.15 mol/mol di bawah model di atas DEA 20 mass %.

- MEA: di dekat 0.5 mol/mol, Jou dkk. dan Wagner dkk. berbeda sekitar 2 kali lipat pada 313 K; model berada di antara keduanya.

Nama singkat pada tabel merujuk pada sumber berikut. Kelarutan $\ce{CO2}$: Jou 1995 , Tong 2012 , Wagner 2013 , Dugas 2011 , Li 2015 , Bernhardsen 2019 , Ghalib 2016 , Suleman 2016 , Dash 2011 (DEA) , Han 2017 , Dey 2018 , Najafloo 2015 , Xiao 2018 , Shokouhi 2015 , Leontiadis 2019 , Zoghi 2012 , Shirazizadeh 2019 , Harris 2009 , Sairi 2015 , Arcis 2008, 2009 , Ermatchkov 2006 , Xu 2011 , Hilliard 2008 , Bougie 2011 , Dash 2011 (PZ) , Chen 2011 . Kalor: Arcis 2008 hingga 2012 , Mondal 2017 , Ojala 2014 , dan Kim 2007, yang ditabulasikan oleh Hilliard . Amina dan air: Belabbaci 2009 , Kim 2008 , Soames 2018 , Barreau 2007 , Li 2015 , Shin 2023 , Hilliard 2008 , Nguyen 2013 . Densitas: Amundsen 2009 , Han 2012 , Jayarathna 2012 , Freeman 2011 , Samanta 2006 , Muhammad 2009 , Derks 2005 , Derks 2008 , Speyer 2010 , Paul 2006 , Böttger 2009 , Kessler 2019 , Frailie 2014 .



<a id="tab:capture_co2_solubility"></a>



| Sistem | Sumber | Kondisi | Penggunaan | $n$ | $p_{\mathrm{CO_2}}$ AAD (%) | Bias (%) | $|\ln|$ | AAD loading (mol/mol) |
|:---|:---|:---|:--:|---:|---:|---:|---:|---:|
| MEA | Jou 1995 | mol/kg, 313-393 K | fit | $17$ | $41$ | $+34$ | $0.31$ | $0.013$ |
| MEA | Tong 2012 | mol/kg, 313-393 K | cek | $17$ | $35$ | $+7$ | $0.30$ | $0.019$ |
| MEA | Wagner 2013 | -7.3 mol/kg, 313-393 K | fit | $59$ | $14$ | $-8$ | $0.15$ | $0.008$ |
| MEA | Dugas 2011 | -13.0 mol/kg, 313-373 K | cek | $50$ | $18$ | $+3$ | $0.19$ | $0.009$ |
| MEA | Li 2015 | mol/kg, 313-393 K | cek | $31$ | $18$ | $-12$ | $0.21$ | $0.013$ |
| MEA | Bernhardsen 2019 | mol/kg, 313-393 K | cek | $50$ | $20$ | $+3$ | $0.18$ | $0.009$ |
| DEA | Ghalib 2016 | mol/kg, 313-353 K | fit | $15$ | $29$ | $+8$ | $0.29$ | $0.025$ |
| DEA | Suleman 2016 | -6.4 mol/kg, 303-343 K | fit | $18$ | $15$ | $-4$ | $0.15$ | $0.016$ |
| DEA | Dash 2011 | mol/kg, 323 K | cek | $11$ | $12$ | $-7$ | $0.13$ | $0.011$ |
| DEA | Han 2017 | -9.7 mol/kg, 298 K | cek | $5$ | $65$ | $-64$ | $1.69$ | $0.111$ |
| MDEA | Dey 2018 | mol/kg, 313 K | fit | $9$ | $97$ | $+97$ | $0.67$ | $0.102$ |
| MDEA | Najafloo 2015 | -5.4 mol/kg, 313-358 K | fit | $29$ | $12$ | $-7$ | $0.13$ | $0.019$ |
| MDEA | Najafloo 2015, tekanan total | mol/kg, 298-348 K | cek | $25$ | $15$ | $-13$ | $0.18$ | $0.019$ |
| MDEA | Xiao 2018 | mol/kg, 298-313 K | fit | $20$ | $20$ | $-19$ | $0.24$ | $0.044$ |
| MDEA | Shokouhi 2015 | mol/kg, 303-363 K | fit | $23$ | $12$ | $-2$ | $0.14$ | $0.017$ |
| MDEA | Leontiadis 2019 | -2.6 mol/kg, 298-333 K | cek | $69$ | $14$ | $-13$ | $0.15$ | $0.019$ |
| MDEA | Suleman 2016 | -7.1 mol/kg, 303-343 K | cek | $18$ | $40$ | $-6$ | $0.44$ | $0.065$ |
| MDEA | Zoghi 2012 | -8.1 mol/kg, 313-343 K | cek | $17$ | $71$ | $-71$ | $1.40$ | $0.230$ |
| MDEA | Shirazizadeh 2019 | mol/kg, 313 K | cek | $5$ | $6$ | $-5$ | $0.07$ | $0.008$ |
| MDEA | Harris 2009 | mol/kg, 313 K | cek | $3$ | $83$ | $-83$ | $1.99$ | $0.285$ |
| MDEA | Sairi 2015 | mol/kg, 303 K | cek | $3$ | $18$ | $-11$ | $0.20$ | $0.038$ |
| MDEA | Arcis 2008, 2009, batas kelarutan | -3.6 mol/kg, 322-373 K | cek | $8$ | $17$ | $+7$ | $0.16$ | $0.026$ |
| PZ | Dugas 2011 | -12.0 mol/kg, 313-373 K | fit | $43$ | $32$ | $+26$ | $0.26$ | $0.028$ |
| PZ | Ermatchkov 2006 | -4.4 mol/kg, 313-393 K | fit | $52$ | $16$ | $-9$ | $0.20$ | $0.015$ |
| PZ | Xu 2011 | -9.9 mol/kg, 354-423 K | fit | $123$ | $28$ | $+6$ | $0.27$ | $0.034$ |
| PZ | Hilliard 2008 | -5.2 mol/kg, 313-333 K | cek | $62$ | $28$ | $+20$ | $0.25$ | $0.024$ |
| PZ | Bougie 2011 | -2.0 mol/kg, 287-313 K | cek | $56$ | $61$ | $-38$ | $1.59$ | $0.125$ |
| PZ | Suleman 2016 | -6.0 mol/kg, 303-343 K | cek | $15$ | $60$ | $-18$ | $0.78$ | $0.056$ |
| PZ | Dash 2011 | -7.2 mol/kg, 298-328 K | cek | $293$ | $55$ | $-52$ | $1.42$ | $0.113$ |
| MDEA + PZ | Chen 2011 | m MDEA/2 m PZ, 313-373 K | fit | $13$ | $19$ | $-16$ | $0.24$ | $0.011$ |
| MDEA + PZ | Chen 2011 | m MDEA/5 m PZ, 313-373 K | fit | $13$ | $20$ | $+17$ | $0.18$ | $0.017$ |
| MDEA + PZ | Xu 2011 | m MDEA/2 m PZ, 373-423 K | cek | $14$ | $51$ | $-51$ | $0.74$ | $0.111$ |
| MDEA + PZ | Xu 2011 | m MDEA/5 m PZ, 373-423 K | cek | $10$ | $23$ | $-23$ | $0.28$ | $0.055$ |

Tabel 14: Tekanan parsial CO$_2$ di atas amina berair yang termuati CO$_2$: paket Penangkapan CO$_2$ terhadap data eksperimen. pCO$_2$: 100 (hitung/eksp - 1) pada loading terukur; $|\ln|$: rata-rata $|\ln(\mathrm{calc}/\mathrm{exp})|$; loading: rata-rata \|hitung - eksp\| loading yang membuat paket memenuhi pCO$_2$ terukur. Loading dalam mol CO$_2$ per mol amina (MDEA + PZ: per mol MDEA + PZ).



fit: parameter paket diregresikan terhadap data ini; cek: hanya dibandingkan. pCO$_2$ pada set tekanan total adalah tekanan total dikurangi tekanan parsial air (Raoult).



<a id="tab:capture_heat"></a>



| Sistem | Sumber | Kalor | Kondisi | Penggunaan | $n$ | AAD (kJ/mol) | Bias (kJ/mol) | Maks (kJ/mol) |
|:---|:---|:---|:---|:--:|---:|---:|---:|---:|
| MEA | Arcis 2011 | integral | 2.9-7.0 mol/kg, 322.5 K | fit | $46$ | $3.2$ | $+0.5$ | $11.2$ |
| MEA | Arcis 2011 | integral | 2.9-7.0 mol/kg, 372.9 K | fit | $90$ | $3.9$ | $-1.3$ | $13.0$ |
| MEA | Mondal 2017 | diferensial | 7.0 mol/kg, 313.1 K | cek | $10$ | $7.9$ | $-7.3$ | $12.4$ |
| MEA | Ojala 2014 | integral | 1.8-4.1 mol/kg, 298.0 K | cek | $8$ | $2.1$ | $+2.0$ | $3.7$ |
| DEA | Arcis 2012 | integral | 1.7-4.1 mol/kg, 322.5 K | fit | $75$ | $3.3$ | $-0.1$ | $8.4$ |
| DEA | Arcis 2012 | integral | 1.7-4.1 mol/kg, 372.9 K | fit | $52$ | $4.3$ | $-1.2$ | $11.2$ |
| MDEA | Arcis 2008 | integral | 1.5-3.6 mol/kg, 322.5 K | fit | $61$ | $3.2$ | $+2.8$ | $6.5$ |
| MDEA | Arcis 2009 | integral | 1.5-3.6 mol/kg, 372.9 K | fit | $70$ | $3.8$ | $-3.6$ | $13.4$ |
| PZ | Kim 2007 | diferensial | 2.4 mol/kg, 313.1 K | fit | $17$ | $6.0$ | $-5.1$ | $9.5$ |
| PZ | Kim 2007 | diferensial | 2.4 mol/kg, 353.1 K | fit | $16$ | $7.1$ | $+6.7$ | $13.2$ |
| PZ | Kim 2007 | diferensial | 2.4 mol/kg, 393.1 K | cek | $14$ | $32.8$ | $+32.8$ | $45.8$ |

Tabel 15: Kalor absorpsi CO$_2$ pada amina berair: paket Penangkapan CO$_2$ (entalpi cairan termuati dikurangi entalpi cairan lean dan gas CO$_2$) terhadap data kalorimetri, hitung - eksp dalam kJ/mol CO$_2$.



Kalor integral: dari loading nol hingga loading terukur; kalor diferensial: entalpi absorpsi molar parsial pada loading terukur.



<a id="tab:capture_amine_volatility"></a>



| Sistem | Besaran | Sumber | Kondisi | Penggunaan | $n$ | AAD | Bias | Maks | Satuan |
|:---|:---|:---|:---|:---|:--:|---:|---:|---:|:---|
| MEA + air | tekanan total | Belabbaci 2009 | -363 K | fit | $72$ | $2.7$ | $-0.3$ | $6.4$ | % |
| MEA + air | tekanan total | Kim 2008 | -373 K | fit | $86$ | $1.2$ | $-0.5$ | $5.3$ | % |
| MEA + air | fraksi uap MEA | Kim 2008 | -373 K | fit | $56$ | $13.7$ | $+1.4$ | $59.6$ | % |
| MDEA + air | tekanan total | Kim 2008 | -373 K | fit | $58$ | $0.7$ | $+0.1$ | $3.0$ | % |
| MDEA + air | suhu gelembung | Soames 2018 | -40 kPa | fit | $33$ | $0.8$ | $+0.2$ | $2.7$ | K |
| MDEA + air | fraksi uap MDEA | Soames 2018 | -40 kPa | fit | $25$ | $46.9$ | $+46.9$ | $105.1$ | % |
| MDEA + air | suhu gelembung | Barreau 2007 | -90 kPa | cek | $9$ | $1.6$ | $-0.3$ | $4.2$ | K |
| DEA + air | entalpi berlebih | Li 2015 | K | cek | $8$ | $5.2$ | $-4.5$ | $7.2$ | % |
| DEA + air | tekanan total | Shin 2023 | K | tidak dipakai | $18$ | $35.4$ | $-35.4$ | $80.9$ | % |
| PZ | tekanan parsial PZ | Hilliard 2008 | -5.0 mol/kg, 306-337 K | cek | $46$ | $23.8$ | $-22.5$ | $47.6$ | % |
| PZ | tekanan parsial PZ | Nguyen 2013 | mol/kg, 313-343 K | cek | $7$ | $12.2$ | $+2.3$ | $24.6$ | % |
| PZ | tekanan parsial PZ | Nguyen 2013, aktivitas | -10.0 mol/kg, 333 K | cek | $4$ | $21.4$ | $-8.0$ | $34.4$ | % |
| MDEA + PZ | tekanan parsial MDEA | Nguyen 2013 | m MDEA/2 m PZ, 5 m MDEA/5 m PZ, 313-343 K | fit | $28$ | $23.0$ | $+21.0$ | $55.5$ | % |
| MDEA + PZ | tekanan parsial PZ | Nguyen 2013 | m MDEA/2 m PZ, 5 m MDEA/5 m PZ, 313-343 K | fit | $28$ | $43.1$ | $-43.1$ | $57.9$ | % |
| MDEA + PZ | tekanan parsial CO$_2$ | Nguyen 2013 | m MDEA/2 m PZ, 5 m MDEA/5 m PZ, 313-343 K | cek | $14$ | $10.4$ | $+3.9$ | $24.1$ | % |

Tabel 16: Kesetimbangan uap-cair amina dan air: paket Penangkapan CO$_2$ terhadap data eksperimen (amina + air tanpa CO$_2$, dan tekanan parsial amina di atas pelarut tanpa muatan maupun termuati).



DEA dan PZ: pasangan air-amina diambil sebagaimana dipublikasikan (Posey 1996; Hilliard 2008). Shin 2023 dilaporkan tetapi tidak dipakai (lihat README data fitting).



<a id="tab:capture_density"></a>



| Sistem | Sumber | Kondisi | Penggunaan | $n$ | AAD (kg/m$^3$) | Bias (kg/m$^3$) | Maks (kg/m$^3$) |
|:---|:---|:---|:---|:--:|---:|---:|---:|
| MEA | Amundsen 2009 | lean dan termuati, 298-353 K | fit | $103$ | $2.6$ | $+0.1$ | $7.2$ |
| DEA | Han 2012 | lean dan termuati, 298-393 K | fit | $278$ | $1.2$ | $-0.2$ | $4.6$ |
| DEA | Jayarathna 2012 | lean dan termuati, 293-423 K | cek | $304$ | $3.8$ | $+3.8$ | $10.8$ |
| MDEA | Han 2012 | lean dan termuati, 298-393 K | fit | $271$ | $2.0$ | $-0.4$ | $8.2$ |
| MDEA | Jayarathna 2012 | lean dan termuati, 293-423 K | cek | $247$ | $2.8$ | $+2.1$ | $11.5$ |
| PZ | Freeman 2011 | lean dan termuati, 293-333 K | fit | $147$ | $3.7$ | $+0.1$ | $17.4$ |
| PZ | Samanta 2006 | lean, 298-333 K | fit | $32$ | $0.9$ | $-0.9$ | $2.5$ |
| PZ | Muhammad 2009 | lean, 298-338 K | cek | $27$ | $0.7$ | $-0.4$ | $1.0$ |
| PZ | Derks 2005 | lean, 293-323 K | cek | $19$ | $0.4$ | $-0.1$ | $0.7$ |
| PZ | Speyer 2010 | lean, 293 K | cek | $6$ | $0.2$ | $+0.2$ | $0.6$ |
| MDEA + PZ | Paul 2006 | lean, 288-333 K | fit | $40$ | $1.7$ | $-1.4$ | $3.3$ |
| MDEA + PZ | Muhammad 2009 | lean, 298-338 K | fit | $54$ | $2.4$ | $+1.7$ | $9.7$ |
| MDEA + PZ | Derks 2008 | lean, 293-323 K | fit | $78$ | $1.4$ | $-1.4$ | $2.9$ |
| MDEA + PZ | Böttger 2009 | lean, 289-303 K | fit | $24$ | $1.0$ | $-1.0$ | $2.1$ |
| MDEA + PZ | Kessler 2019 | lean, 293-353 K | fit | $7$ | $3.9$ | $-3.9$ | $4.6$ |
| MDEA + PZ | Speyer 2010 | lean, 293 K | fit | $37$ | $1.1$ | $-0.5$ | $3.1$ |
| MDEA + PZ | Frailie 2014 | lean dan termuati, 293-333 K | cek | $16$ | $2.0$ | $-1.9$ | $4.9$ |

Tabel 17: Densitas amina berair, lean dan termuati CO$_2$: paket Penangkapan CO$_2$ terhadap data eksperimen, hitung - eksp dalam kg/m$^3$.



MDEA + PZ: parameter setiap amina ditambah satu suku MDEA-PZ yang difitting terhadap campuran lean.

###### Bidang aplikasi

- **Penangkapan CO$_2$ pascapembakaran:** desain absorber dan stripper dengan MEA, PZ, atau MDEA + PZ, termasuk beban panas reboiler melalui kalor absorpsi.

- **Penyisihan CO$_2$ dari gas alam dan syngas:** pelarut MDEA dan MDEA + PZ (hanya kesetimbangan; $\ce{H2S}$ bukan bagian dari kimia).

- **Perbandingan pelarut:** kapasitas $\ce{CO2}$, kurva tekanan parsial dan kalor regenerasi kelima pelarut.

#### Transportasi CO$_2$ (Span-Wagner / PR) {#sec:ccus_transport}

##### Ikhtisar {#ikhtisar-81}

Paket properti Transportasi CO$_2$ menyediakan properti termodinamika dan transpor berakurasi tinggi untuk aliran kaya CO$_2$ pada aplikasi pipa dan pengapalan. Dua rezim persamaan keadaan dipakai bergantung pada kemurnian aliran:

- **CO$_2$ murni** ($x_{\ce{CO2}} > 0.9999$): persamaan keadaan multiparameter Span–Wagner , formulasi energi bebas Helmholtz 42 suku yang menjadi standar acuan IUPAC/NIST untuk CO$_2$.

- **CO$_2$ dengan pengotor** ($x_{\ce{CO2}} \leq 0.9999$): persamaan keadaan Peng–Robinson  dengan parameter interaksi biner khusus transpor ($k_{ij}$).

##### Persamaan Keadaan Span–Wagner

Energi bebas Helmholtz tak berdimensi dinyatakan sebagai


<a id="eq:sw_helmholtz"></a>

\[
\frac{a(\rho,T)}{RT} = \alpha(\delta,\tau) = \alpha^{0}(\delta,\tau) + \alpha^{r}(\delta,\tau)\tag{37}
\]


dengan $\delta = \rho/\rho_{c}$ dan $\tau = T_{c}/T$ adalah densitas tereduksi dan kebalikan suhu tereduksi, dengan parameter kritis $T_{c} = 304.1282$ K, $P_{c} = 73.773$ bar, $\rho_{c} = 467.6$ kg/m$^{3}$.

Bagian residual $\alpha^{r}$ memuat 42 suku : 7 polinomial, 27 eksponensial, 5 berbentuk lonceng Gaussian dan 3 suku non-analitik:


<a id="eq:sw_residual"></a>

\[
\begin{multline}
  \alpha^{r}(\delta,\tau) =
    \sum_{i=1}^{7} n_{i}\,\delta^{d_{i}}\,\tau^{t_{i}}
    + \sum_{i=8}^{34} n_{i}\,\delta^{d_{i}}\,\tau^{t_{i}}\,
      e^{-\delta^{c_{i}}} \\
    + \sum_{i=35}^{39} n_{i}\,\delta^{d_{i}}\,\tau^{t_{i}}\,
      e^{-\alpha_{i}(\delta-\varepsilon_{i})^{2} - \beta_{i}(\tau-\gamma_{i})^{2}}
    + \sum_{i=40}^{42} n_{i}\,\Delta^{b_{i}}\,\delta\,\psi
  \tag{38}
\end{multline}
\]


dengan $\Delta = \theta^{2} + B_{i}[(\delta-1)^{2}]^{a_{i}}$, $\theta = (1-\tau) + A_{i}[(\delta-1)^{2}]^{1/(2\beta_{i})}$ dan $\psi = e^{-C_{i}(\delta-1)^{2} - D_{i}(\tau-1)^{2}}$. Semua properti termodinamika (tekanan, entalpi, entropi, kapasitas panas, kecepatan suara, koefisien fugasitas) diperoleh sebagai turunan analitik dari $\alpha(\delta,\tau)$. Densitas ditentukan dengan penyelesaian iteratif $P = \rho RT(1 + \delta\,\partial\alpha^{r}/\partial\delta)$.

Paket ini mengambil densitas, entalpi, entropi, fugasitas, kapasitas panas dan kecepatan suara dari Span–Wagner ($\ce{CO2}$ murni) atau dari Peng–Robinson dengan $k_{ij}$ transpor (campuran, $C_{p}$ dan $C_{v}$ persamaan keadaan yang eksak). Untuk $\ce{CO2}$ murni, kapasitas panas dan kecepatan suara sesuai dengan implementasi acuan (CoolProp) hingga 0.00 % pada 12 titik di daerah gas, cair, padat dan dekat kritis; pada 25 °C dan 110 bar, aliran menunjukkan $C_{p} = 2.694$ kJ/(kg$\cdot$K), $C_{v} = 0.937$ kJ/(kg$\cdot$K) dan $w = 456.4$ m/s, yaitu nilai NIST. Untuk $\ce{CO2}$ 95 % dengan $\ce{N2}$ 5 %, $C_{p}$ Peng–Robinson berada dalam 1 hingga 9 %, $C_{v}$ lebih rendah 5 hingga 10 %, dan kecepatan suara dalam 4 % dari model campuran multiparameter.

##### Properti Transpor

###### Viskositas

Korelasi Fenghour–Vesovic–Wakeham  menguraikan viskositas menjadi kontribusi gas encer, densitas awal dan residual:


<a id="eq:co2_visc"></a>

\[
\eta(\rho,T) = \eta_{0}(T) + \Delta\eta_{\mathrm{excess}}(\rho,T)\tag{39}
\]


Berlaku untuk 200–1500 K, 0–300 MPa, dengan ketidakpastian $< 5$% pada sebagian besar rentang.

###### Konduktivitas termal

Korelasi Vesovic dkk.  mengikuti penguraian yang serupa:


<a id="eq:co2_cond"></a>

\[
\lambda(\rho,T) = \lambda_{0}(T) + \Delta\lambda_{\mathrm{excess}}(\rho,T) + \Delta\lambda_{\mathrm{crit}}(\rho,T)\tag{40}
\]


dengan $\Delta\lambda_{\mathrm{crit}}$ adalah peningkatan kritis. Paket ini menghilangkan suku tersebut, sehingga di dekat titik kritis, tempat suku itu signifikan, konduktivitas hasil hitungan menjadi rendah. Viskositas juga dihitung tanpa peningkatan kritis.

##### Mode Campuran: Peng–Robinson dengan $k_{ij}$ Transpor

Untuk aliran CO$_2$ yang tidak murni, EOS Peng–Robinson  dipakai dengan parameter interaksi biner yang diambil dari literatur untuk pengotor pipa yang lazim; editor paket menampilkan sumber setiap pasangan. Tabel [18](#tab:transport_kij) mencantumkan nilai $k_{ij}$ yang dikirimkan.



<a id="tab:transport_kij"></a>



| Pasangan                  |  $k_{ij}$ |
|:--------------------------|------------:|
| $\ce{CO2}$–$\ce{N2}$  |  $0.0070$ |
| $\ce{CO2}$–$\ce{O2}$  |  $0.1140$ |
| $\ce{CO2}$–$\ce{Ar}$  |  $0.1150$ |
| $\ce{CO2}$–$\ce{H2S}$ |  $0.0974$ |
| $\ce{CO2}$–$\ce{H2O}$ |  $0.1896$ |
| $\ce{CO2}$–$\ce{SO2}$ |  $0.0440$ |
| $\ce{CO2}$–$\ce{CH4}$ |  $0.0919$ |
| $\ce{CO2}$–$\ce{H2}$  |  $0.0920$ |
| $\ce{CO2}$–$\ce{CO}$  |  $0.0490$ |
| $\ce{CO2}$–$\ce{NO2}$ |  $0.0500$ |
| $\ce{N2}$–$\ce{O2}$   | $-0.0119$ |
| $\ce{N2}$–$\ce{Ar}$   | $-0.0060$ |
| $\ce{N2}$–$\ce{H2}$   | $-0.0200$ |

Tabel 18: Parameter interaksi biner Transportasi CO$_2$



##### Rentang Validitas dan Validasi {#rentang-validitas-dan-validasi-1}

| Properti | Rentang yang direkomendasikan |
|:---|:---|
| Suhu | 216–1100 K (rentang berlaku Span–Wagner) |
| Tekanan | 0–800 MPa (Span–Wagner) |
| Kemurnian CO$_2$ | $> 90$ mol% untuk aplikasi pipa |
| Pengotor | N$_2$, O$_2$, Ar, H$_2$S, H$_2$O, SO$_2$, CH$_4$, H$_2$, CO, NO$_2$ |

Selubung operasi yang direkomendasikan untuk PP Transportasi CO$_2$

###### Validasi terhadap NIST

Densitas CO$_2$ murni dari Span–Wagner sesuai dengan data acuan NIST WebBook hingga $< 0.01$% di seluruh rentang fluida. Titik uji tertentu: 228.8 kg/m$^{3}$ pada 350 K / 100 bar (superkritis, deviasi $+0.003$%); 938.2 kg/m$^{3}$ pada 280 K / 100 bar (cair, deviasi $+0.001$%).

###### Bidang aplikasi

- **Desain pipa CO$_2$:** perhitungan selubung fasa, properti transpor fasa padat, deteksi dua fasa untuk analisis keselamatan.

- **Rangkaian kompresi CO$_2$:** perhitungan kompresor isentropik dan politropik dengan fungsi penyimpangan gas nyata.

- **Transportasi kapal:** properti CO$_2$ cair pada kondisi suhu rendah dan tekanan menengah.

- **Penilaian dampak pengotor:** pengaruh N$_2$, O$_2$, H$_2$S pada perilaku fasa dan properti transpor.

#### Penyimpanan CO$_2$ (Duan–Sun) {#sec:ccus_storage}

##### Ikhtisar {#ikhtisar-82}

Paket properti Penyimpanan CO$_2$ menggambarkan $\ce{CO2}$ dengan air dan brine klorida pada kondisi penyimpanan geologis: injeksi akuifer salin, pemulihan minyak tingkat lanjut dengan CO$_2$, dan kimia brine yang mengarah ke penjebakan mineral. Senyawa semunya adalah air, $\ce{CO2}$, gas lain, dan ion atau garam pada brine. Ion dan garam bersifat tidak mudah menguap dan tetap berada di cairan.

Kesetimbangan fasa menggabungkan empat bagian:

- $\ce{CO2}$ pada fasa berair dari model Duan dan Sun , yang mengacu pada fasa $\ce{CO2}$ jenuh air yang dihitung dengan Peng–Robinson;

- air dari IAPWS-IF97 , dengan koreksi Poynting dan hukum Raoult pada partikel terlarut;

- fasa kaya $\ce{CO2}$ dari persamaan keadaan Peng–Robinson  dengan $k_{ij}$ untuk pasangan $\ce{CO2}$–air yang difitting terhadap kandungan air pada model Spycher, Pruess dan Ennis-King ;

- $\ce{H2S}$ dan gas superkritis melalui hukum Henry.

Flash adalah algoritma uap–cair standar DWSIM untuk paket molekuler, yang dijalankan pada koefisien fugasitas ini. Hasil PT dengan uap kurang dari $10^{-5}$ yang umpannya berada di bawah titik gelembung dikembalikan sebagai cair seluruhnya. Semua parameter dikompilasi ke dalam paket; paket ini tidak membaca berkas data.

##### CO$_2$ pada Fasa Air

Duan dan Sun  menulis kelarutan $\ce{CO2}$ dalam brine sebagai


<a id="eq:duansun"></a>

\[
\ln m_{\ce{CO2}} = \ln\!\left(y_{\ce{CO2}}\,\varphi_{\ce{CO2}}\,P\right)
    - \frac{\mu_{\ce{CO2}}^{l(0)}}{RT} - \ln\gamma_{\ce{CO2}}\tag{41}
\]


dengan $m_{\ce{CO2}}$ adalah molalitas $\ce{CO2}$ terlarut (mol/kg $\ce{H2O}$), $P$ dalam bar, $\mu^{l(0)}/RT$ adalah potensial kimia standar $\ce{CO2}$ terlarut (fungsi 11 suku dari $T$ dan $P$ yang difitting oleh Duan dan Sun terhadap data kelarutan), dan $\gamma_{\ce{CO2}}$ adalah koefisien aktivitas $\ce{CO2}$ terlarut pada skala molalitas, dari Pers. 9 mereka:


<a id="eq:duansun_gamma"></a>

\[
\ln\gamma_{\ce{CO2}} = 2\lambda\left(m_{\ce{Na+}} + m_{\ce{K+}}
      + 2m_{\ce{Ca^{2+}}} + 2m_{\ce{Mg^{2+}}}\right)
    + \zeta\,m_{\ce{Cl-}}\left(m_{\ce{Na+}} + m_{\ce{K+}}
      + m_{\ce{Ca^{2+}}} + m_{\ce{Mg^{2+}}}\right)
    - 0.07\,m_{\ce{SO4^{2-}}}\tag{42}
\]


dengan $\lambda$ dan $\zeta$ parameter interaksi $\ce{CO2}$–$\ce{Na+}$ dan $\ce{CO2}$–$\ce{Na+}$–$\ce{Cl-}$, fungsi $T$ dan $P$ dalam bentuk yang sama. Ion di luar kelas ini diurutkan menurut muatan: kation monovalen dihitung sebagai $\ce{Na+}$, kation divalen sebagai $\ce{Ca^{2+}}$, kation bermuatan $z > 2$ sebagai $z$ $\ce{Na+}$, anion divalen sebagai $\ce{SO4^{2-}}$ dan anion lain sebagai $|z|$ $\ce{Cl-}$.

Duan dan Sun memfitting $\mu^{l(0)}/RT$ dengan fasa $\ce{CO2}$ dianggap $\ce{CO2}$ murni yang diencerkan oleh air pada tekanan uapnya, $y_{\ce{CO2}} =
(P - P_{w}^{\mathrm{sat}})/P$, dan dengan koefisien fugasitas $\ce{CO2}$ murni dari persamaan keadaan Duan, Møller dan Weare . Kandungan air sebenarnya pada fasa $\ce{CO2}$ pada kondisi reservoir beberapa kali lipat $P_{w}^{\mathrm{sat}}/P$, dan Peng–Robinson memberikan $\ce{CO2}$ koefisien fugasitasnya sendiri. Karena itu paket ini menulis fugasitas cair $\ce{CO2}$ sebagai


<a id="eq:storage_fco2"></a>

\[
f_{\ce{CO2}}^{L} = m_{\ce{CO2}}\,\gamma_{\ce{CO2}}\,
    \exp\!\left(\frac{\mu_{\ce{CO2}}^{l(0)}}{RT}\right) C(T,P),
  \qquad
  C(T,P) = \frac{f_{\ce{CO2}}^{\mathrm{PR}}(T,P)}
               {(P - P_{w}^{\mathrm{sat}})\,\varphi_{\ce{CO2}}^{\mathrm{Duan}}(T,P)}\tag{43}
\]


dengan $f_{\ce{CO2}}^{\mathrm{PR}}$ adalah fugasitas $\ce{CO2}$ pada fasa $\ce{CO2}$ yang jenuh air, dihitung dengan fasa Peng–Robinson milik paket itu sendiri di atas air murni. Di bawah fasa $\ce{CO2}$, flash kemudian mengembalikan kelarutan Duan–Sun (dalam 0.25 % pada air murni), dan $C$ cenderung ke satu pada batas gas ideal. Koefisien fugasitas yang dipakai flash adalah $\varphi_{\ce{CO2}}^{L} = f_{\ce{CO2}}^{L}/(x_{\ce{CO2}}P)$, dengan $x_{\ce{CO2}}$ fraksi mol semu. Cairan yang tidak mengandung air ($\ce{CO2}$ padat) memakai fugasitas $\ce{CO2}$ murni dari persamaan keadaan Span–Wagner .

##### Air

Fugasitas air pada cairan adalah


<a id="eq:storage_fw"></a>

\[
f_{\ce{H2O}}^{L} = a_{w}\,P_{w}^{\mathrm{sat}}\,\varphi_{w}^{\mathrm{sat}}
    \exp\!\left[\frac{V_{w}\,(P - P_{w}^{\mathrm{sat}})}{RT}\right],
  \qquad
  a_{w} = \frac{1}{1 + M_{w}\sum_{i} m_{i}}\tag{44}
\]


dengan $P_{w}^{\mathrm{sat}}$ dan volume cair $V_{w}$ dari IAPWS-IF97 , $\varphi_{w}^{\mathrm{sat}}$ dari persamaan keadaan uap pada kejenuhan, dan penjumlahan atas setiap partikel terlarut (ion garam dihitung terpisah, $\ce{CO2}$ terlarut dan zat terlarut lain). Koefisien fugasitas adalah $\varphi_{\ce{H2O}}^{L} =
f_{\ce{H2O}}^{L}/(x_{\ce{H2O}}P)$, sehingga pengenceran air oleh zat terlarut dihitung sekali. Hukum Raoult tidak membawa koefisien osmotik: tekanan uap air di atas NaCl 3.6 mol/kg menghasilkan nilai 2.2 % lebih tinggi (Tabel [24](#tab:storage_brine_vapour_pressure)).

##### Fasa Kaya CO$_2$

Uap, atau fasa kaya $\ce{CO2}$ padat, mengikuti Peng–Robinson pada senyawa molekuler. Parameter biner $\ce{CO2}$–air $k_{ij} = 0.193$ difitting terhadap kandungan air pada fasa $\ce{CO2}$ yang diberikan oleh Spycher, Pruess dan Ennis-King  dari 288 hingga 373 K dan 75 hingga 500 bar (deviasi rata-rata 2.6 %); dengan $k_{ij} = 0$, kandungan air adalah tiga hingga empat kali terlalu tinggi di bawah 310 K. Akar dengan energi Gibbs lebih rendah dipilih, kecuali untuk fasa kaya air, yang tetap pada akar uap: di bawah suhu kritis $\ce{CO2}$ dan di atas tekanan uapnya, fasa kaya $\ce{CO2}$ adalah cairan, dan akar uapnya akan menjadi keadaan metastabil dengan fugasitas yang sekitar 50 % terlalu tinggi. Entalpi dan entropi residual fasa ini berasal dari fugasitas Peng–Robinson yang sama.

##### Densitas Cairan

Densitas cairan berair dihitung per kilogram air:


<a id="eq:storage_density"></a>

\[
V = \frac{1}{\rho_{w}(T,P)} + \sum_{s} m_{s}\,V_{\varphi,s}(T,P,m^{*})
      + m_{\ce{CO2}}\,V_{\varphi,\ce{CO2}}(T,P),
  \qquad
  \rho = \frac{1 + \sum_{s} m_{s}M_{s} + m_{\ce{CO2}}M_{\ce{CO2}}}{V}\tag{45}
\]


dengan $\rho_{w}$ adalah densitas air IAPWS-IF97. Brine dianggap sebagai klorida dari kationnya (aturan Young), dengan setiap volume molar semu $V_{\varphi,s}$ dievaluasi pada kekuatan ionik seluruh brine. Volume molar semu NaCl, KCl, $\ce{CaCl2}$ dan $\ce{MgCl2}$ adalah polinomial 13 suku dalam $T$, $P$ dan $\sqrt{m}$ yang difitting terhadap densitas Al Ghafri, Maitland dan Trusler  (283 hingga 473 K, hingga 68 MPa dan 6 mol/kg). Volume molar semu $\ce{CO2}$ terlarut difitting terhadap McBride-Wright, Maitland dan Trusler  (274 hingga 449 K, hingga 70 MPa). Ion lain dipetakan menurut muatan: kation monovalen selain $\ce{Na+}$ dan $\ce{K+}$ dihitung sebagai $\ce{Na+}$, kation divalen sebagai $\ce{Ca^{2+}}$, kation trivalen sebagai tiga $\ce{Na+}$; anion selain $\ce{Cl-}$ dianggap sebagai klorida bermuatan sama dengan massanya sendiri. Di dalam $V_{\varphi}$, suhu, tekanan dan molalitas dijaga pada rentang fitting. Zat terlarut molekuler lain menambahkan volume molar cairnya sendiri.

##### Entalpi dan Kalor Larutan

$\ce{CO2}$ terlarut berada pada acuan gas idealnya, ditambah entalpi larutan molar parsialnya dari kemiringan suhu potensial kimia Duan–Sun:


<a id="eq:storage_hsol"></a>

\[
\bar{H}_{\ce{CO2}} - H_{\ce{CO2}}^{\mathrm{ig}} = -RT^{2}
    \left[\frac{\partial}{\partial T}\left(\frac{\mu_{\ce{CO2}}^{l(0)}}{RT}
      + \ln\gamma_{\ce{CO2}}\right)\right]_{P,m}\tag{46}
\]


Sisa cairan memakai entalpi paket elektrolit (gas ideal dikurangi kalor penguapan). Entalpi berlebih brine adalah opsi yang nonaktif secara bawaan: jika diaktifkan, $H^{E} = -RT^{2}\sum_{i}x_{i}\,\partial\ln\gamma_{i}/\partial T$ dari model NRTL elektrolit atas spesies sebenarnya (air, ion garam dan gas terlarut), dengan setiap pasangan kation–anion memakai parameter NaCl yang suku entalpinya difitting terhadap entalpi molar semu relatif larutan NaCl dari Pitzer, Peiper dan Busey  (rms 119 J/mol pada 25 °C, 151 pada 60 °C dan 169 pada 100 °C). Hanya NaCl yang divalidasi, dan KCl berada dalam 260 J/mol dari data Parker  hingga 2.5 mol/kg. Dengan opsi aktif, kapasitas panas brine menjauh dari nilai terukur (NaCl 5 mol/kg pada 20 °C: 3.550 terhadap 3.345 kJ/(kg$\cdot$K), 3.197 dengan opsi nonaktif), itulah sebabnya opsi ini tetap nonaktif. Uap adalah gas ideal ditambah entalpi residual fugasitas Peng–Robinsonnya. Cairan tanpa air ($\ce{CO2}$ padat yang dilabeli flash sebagai cairan) memakai entalpi persamaan keadaan uap, sehingga labelnya tidak mengubah entalpinya.

##### pH dan Spesiasi Karbonat

pH dan kekuatan ionik suatu cairan berasal dari spesiasi karbonat pada total karbon terlarutnya. Konstanta disosiasi pertama dan kedua asam karbonat serta hasil kali ion air adalah milik Edwards dkk. ; neraca muatan dengan ion kuat pada brine menentukan $m_{\ce{H+}}$. Ion memakai koefisien aktivitas Davies ,


<a id="eq:storage_davies"></a>

\[
\log_{10}\gamma_{i} = -A\,z_{i}^{2}\left(\frac{\sqrt{I}}{1 + \sqrt{I}}
    - 0.3\,I\right),
  \qquad A = 0.51,\tag{47}
\]


$\ce{CO2}$ terlarut memakai koefisien Duan–Sun pada Pers. [42](#eq:duansun_gamma), dan aktivitas air adalah aktivitas pada Pers. [44](#eq:storage_fw). pH adalah $-\log_{10}(\gamma_{\ce{H+}}
m_{\ce{H+}})$. Persamaan Davies kehilangan akurasi di atas kekuatan ionik sekitar 0.5 mol/kg, sehingga pH brine pekat bersifat indikatif.

##### Penjebakan Mineral

Paket ini melaporkan indeks kejenuhan mineral karbonat pada brine,


<a id="eq:storage_si"></a>

\[
\mathrm{SI} = \log_{10}\frac{\mathrm{IAP}}{K_{sp}(T)}\tag{48}
\]


dengan IAP adalah hasil kali aktivitas ion dari spesiasi (koefisien Davies). $\mathrm{SI} > 0$ berarti brine lewat jenuh dan mineral dapat mengendap; $\mathrm{SI} < 0$ berarti mineral dapat larut. Hasil kali kelarutan ditulis pada basis $\ce{CO3^{2-}}$:


\[
\begin{alignat}
{2}
  $\ce{CaCO3}$             &\;$\ce{<=>}$\; $\ce{Ca^{2+} + CO3^{2-}}$
    &&\qquad \text{calcite~[Plummer1982]} \\
  $\ce{MgCO3}$             &\;$\ce{<=>}$\; $\ce{Mg^{2+} + CO3^{2-}}$
    &&\qquad \text{magnesite~[Benezeth2011]} \\
  $\ce{FeCO3}$             &\;$\ce{<=>}$\; $\ce{Fe^{2+} + CO3^{2-}}$
    &&\qquad \text{siderite~[Benezeth2009]} \\
  $\ce{CaMg(CO3)2}$        &\;$\ce{<=>}$\; $\ce{Ca^{2+} + Mg^{2+} + 2 CO3^{2-}}$
    &&\qquad \text{dolomite~[Benezeth2018]} \\
  $\ce{NaAlCO3(OH)2}$      &\;$\ce{<=>}$\; $\ce{Na+ + Al^{3+} + CO3^{2-} + 2 OH-}$
    &&\qquad \text{dawsonite~[ParkhurstAppelo2013]}
\end{alignat}
\]


dengan $\log_{10}K_{sp} = a + bT + c/T + d\log_{10}T + eT^{2} + f/T^{2}$. Kalsit mengikuti Plummer dan Busenberg  (0 hingga 90 °C), magnesit, siderit dan dolomit mengikuti pengukuran Benezeth dkk. (50 hingga 200, 25 hingga 250 dan 50 hingga 253 °C), dan dawsonit mengikuti basis data `llnl.dat` pada PHREEQC , yang dipindahkan ke basis ini dengan konstanta disosiasi kedua asam karbonat dari Plummer dan Busenberg dan hasil kali ion air dari `llnl.dat`. Di luar rentang ini, korelasi diekstrapolasi. Paket ini tidak membawa spesies aluminium, sehingga dawsonit memiliki hasil kali kelarutan tetapi tidak memiliki indeks kejenuhan. Tabel [25](#tab:storage_ksp) membandingkan korelasi dengan `llnl.dat`.

##### Rentang Validitas dan Keterbatasan



<a id="tab:storage_envelope"></a>



| Properti | Rentang yang direkomendasikan |
|:---|:---|
| Suhu | 273–533 K (Duan–Sun); densitas difitting pada 283–473 K |
| Tekanan | hingga 2000 bar (Duan–Sun); densitas difitting hingga 700 bar |
| Salinitas | NaCl hingga sekitar 6 mol/kg; lihat keterbatasan untuk KCl, $\ce{CaCl2}$, $\ce{MgCl2}$ |
| Kandungan CO$_2$ | dari jejak hingga jenuh |
| Mineral | kalsit, magnesit, siderit, dolomit (dawsonit: hanya $K_{sp}$) |

Tabel 19: Selubung operasi yang direkomendasikan untuk PP Penyimpanan CO$_2$



- Duan dan Sun menghitung $\ce{K+}$ sebagai $\ce{Na+}$ dan $\ce{Mg^{2+}}$ sebagai $\ce{Ca^{2+}}$ (Pers. [42](#eq:duansun_gamma)). Pada brine KCl, $\ce{CaCl2}$ dan $\ce{MgCl2}$, model mengeluarkan $\ce{CO2}$ melalui salting-out lebih banyak daripada hasil pengukuran, paling besar pada molalitas tinggi dan suhu rendah: rata-rata 18 % lebih rendah pada KCl, 11 % pada $\ce{CaCl2}$ dan 10 % pada $\ce{MgCl2}$ (Tabel [20](#tab:storage_co2_solubility)), dan hingga 24 % pada $\ce{CaCl2}$ 6 mol/kg dan 15 % pada $\ce{MgCl2}$ 5 mol/kg.

- Flash tidak membentuk fasa garam padat. Pada 473 K dan 1 bar, brine dapat mengering seluruhnya, dan paket tidak mengendapkan garamnya.

- Kandungan air pada fasa $\ce{CO2}$ mengikuti Spycher dan Pruess serta titik embun Kim dkk. ; data Raman Wang dkk.  berada jauh di atas keduanya (Tabel [23](#tab:storage_water_in_co2)).

- pH dan indeks kejenuhan memakai koefisien aktivitas Davies dan bersifat indikatif di atas kekuatan ionik sekitar 0.5 mol/kg.

##### Validasi

Tabel [20](#tab:storage_co2_solubility) hingga [25](#tab:storage_ksp) membandingkan paket dengan data eksperimen. Tabel tersebut dihasilkan oleh skrip `validate.py` di folder fitting pada sumber paket (`Storage/Fitting`), yang menjalankan sekitar 3000 flash pada paket yang dikirimkan, satu atau lebih per titik data; folder yang sama berisi berkas data beserta kutipan dan DOI-nya, skrip fitting dan hasil titik demi titik. Pada kolom *Penggunaan*, *fit* berarti parameter diregresikan terhadap set data dan *cek* berarti set itu hanya dibandingkan. Tidak ada parameter yang difitting terhadap data kelarutan $\ce{CO2}$: parameter Duan–Sun adalah parameter yang dipublikasikan. Set data Song dkk., Hebach dkk., Kim dkk. dan Nasirzadeh dkk. tidak dipakai dalam fitting mana pun.

Set NaCl Mohammadian dkk. berada jauh dari set NaCl lainnya (rata-rata 24 % di atas model dan hingga 240 % pada titik tunggal, dibandingkan 1.5 hingga 5 % untuk yang lain) dan tidak disertakan dalam total NaCl. Tidak disertakan juga: titik McBride-Wright dkk. pada 100 MPa (fitting berhenti pada 70 MPa), titik Kamps dkk. tanpa $\ce{CO2}$, set KI dan $\ce{AlCl3}$ Al Ghafri dkk., serta set 5 Song dkk., yang mengulang titik bebas $\ce{CO2}$ pada set 1 hingga 4 dan dipakai satu kali sebagai pemeriksaan brine.

Nama singkat pada tabel merujuk pada sumber berikut. Kelarutan $\ce{CO2}$: Messabeb 2016 , Koschel 2006 , Qin 2008 , Lucile 2012 , Tong 2013 , Messabeb 2017 , Wang 2019 , Mohammadian 2015 , Carvalho 2015 , Guo 2016 , Kamps 2007 . Densitas: Al Ghafri 2012 , Song 2013 , McBride-Wright 2015 , Hebach 2004 . Kalor larutan: Koschel 2006 . Air pada fasa $\ce{CO2}$: Kim 2012 , Wang 2018 . Tekanan uap brine: Nasirzadeh 2004 .



<a id="tab:storage_co2_solubility"></a>



| Sistem | Sumber | Penggunaan | $n$ | AAD (%) | Bias (%) | Maks (%) |
|:---|:---|:---|---:|---:|---:|---:|
| Air | Messabeb 2016 | cek | $4$ | $1.6$ | $-1.6$ | $2.8$ |
| Air | Koschel 2006 | cek | $8$ | $2.5$ | $+1.1$ | $5.4$ |
| Air | Qin 2008 | cek | $7$ | $4.1$ | $-4.1$ | $8.4$ |
| Air | Lucile 2012 | cek | $30$ | $3.0$ | $-0.8$ | $8.4$ |
| Air | Tong 2013 | cek | $5$ | $0.1$ | $0.0$ | $0.2$ |
| Air | Messabeb 2017 | cek | $8$ | $2.5$ | $-2.5$ | $3.8$ |
| Air | Wang 2019 | cek | $198$ | $1.6$ | $-0.7$ | $5.4$ |
| Air | Mohammadian 2015 | cek | $20$ | $1.0$ | $+0.7$ | $4.1$ |
| Air | Carvalho 2015 | cek | $66$ | $6.3$ | $-2.5$ | $30.8$ |
| Air | Semua set | cek | $346$ | $2.6$ | $-1.0$ | $30.8$ |
| NaCl | Messabeb 2016 | cek | $36$ | $3.7$ | $-3.2$ | $10.2$ |
| NaCl | Koschel 2006 | cek | $14$ | $5.1$ | $-0.9$ | $13.7$ |
| NaCl | Wang 2019 | cek | $306$ | $1.5$ | $-0.4$ | $7.7$ |
| NaCl | Mohammadian 2015 (tidak masuk total) | cek | $49$ | $24.2$ | $+24.2$ | $237.8$ |
| NaCl | Carvalho 2015 | cek | $44$ | $5.2$ | $-3.3$ | $13.8$ |
| NaCl | Guo 2016 | cek | $180$ | $3.3$ | $-1.4$ | $11.0$ |
| NaCl | Semua set | cek | $580$ | $2.6$ | $-1.1$ | $13.8$ |
| KCl | Kamps 2007 | cek | $98$ | $17.6$ | $-17.6$ | $35.6$ |
| CaCl$_2$ | Tong 2013 | cek | $36$ | $8.3$ | $-7.9$ | $24.8$ |
| CaCl$_2$ | Messabeb 2017 | cek | $36$ | $14.0$ | $-13.9$ | $39.7$ |
| CaCl$_2$ | Semua set | cek | $72$ | $11.1$ | $-10.9$ | $39.7$ |
| MgCl$_2$ | Tong 2013 | cek | $39$ | $10.2$ | $-9.3$ | $33.5$ |

Tabel 20: Kelarutan CO$_2$ dalam air dan brine klorida: flash paket Penyimpanan CO$_2$ terhadap data eksperimen (deviasi 100 (hitung/eksp - 1)). Tidak ada parameter paket yang difitting terhadap data ini.



Mohammadian 2015 (NaCl) berada jauh dari set NaCl lainnya dan tidak disertakan dalam total NaCl. Duan dan Sun menghitung K+ sebagai Na+ dan Mg2+ sebagai Ca2+ (Pers. 9 mereka): model mengeluarkan CO$_2$ melalui salting-out lebih banyak daripada hasil pengukuran pada brine KCl, CaCl$_2$ dan MgCl$_2$, paling besar pada molalitas tinggi dan suhu rendah.



<a id="tab:storage_density"></a>



| Cairan | Sumber | Penggunaan | $n$ | AAD (kg/m$^3$) | Bias (kg/m$^3$) | Maks (kg/m$^3$) |
|:---|:---|:---|---:|---:|---:|---:|
| Brine NaCl | Al Ghafri 2012 | fit | $189$ | $0.39$ | $-0.01$ | $2.10$ |
| Brine KCl | Al Ghafri 2012 | fit | $189$ | $0.37$ | $0.00$ | $1.84$ |
| Brine CaCl$_2$ | Al Ghafri 2012 | fit | $197$ | $0.63$ | $-0.02$ | $3.10$ |
| Brine MgCl$_2$ | Al Ghafri 2012 | fit | $204$ | $0.65$ | $0.00$ | $3.30$ |
| Brine NaCl+KCl | Al Ghafri 2012 | cek | $260$ | $0.45$ | $-0.33$ | $2.44$ |
| Brine NaCl | Song 2013 | cek | $100$ | $1.36$ | $-0.39$ | $3.83$ |
| CO$_2$ + air | McBride-Wright 2015 | fit | $74$ | $0.21$ | $-0.04$ | $0.66$ |
| CO$_2$ + brine NaCl | Song 2013 | cek | $300$ | $1.59$ | $-1.46$ | $4.61$ |
| Air jenuh CO$_2$ | Hebach 2004 | cek | $205$ | $1.01$ | $-0.63$ | $2.14$ |

Tabel 21: Densitas cairan brine dan larutan CO$_2$: paket Penyimpanan CO$_2$ terhadap data eksperimen (deviasi hitung - eksp).





<a id="tab:storage_heat_of_solution"></a>



| Pelarut | $T$ | Penggunaan | $n$ | AAD (kJ/mol) | Bias (kJ/mol) | Maks (kJ/mol) |
|:---|:---|:---|---:|---:|---:|---:|
| Air | 323.1 K | cek | $5$ | $0.33$ | $+0.05$ | $0.54$ |
| NaCl 1 mol/kg | 323.1 K | cek | $4$ | $0.41$ | $+0.41$ | $1.23$ |
| NaCl 3 mol/kg | 323.1 K | cek | $4$ | $0.12$ | $-0.10$ | $0.22$ |
| Air | 373.1 K | cek | $3$ | $0.30$ | $+0.30$ | $0.49$ |
| NaCl 1 mol/kg | 373.1 K | cek | $3$ | $0.40$ | $+0.40$ | $0.57$ |
| NaCl 3 mol/kg | 373.1 K | cek | $3$ | $0.23$ | $+0.23$ | $0.33$ |
| Semua |  | cek | $22$ | $0.30$ | $+0.20$ | $1.23$ |

Tabel 22: Kalor larutan CO$_2$ dalam air dan brine NaCl pada pengenceran tak hingga: paket Penyimpanan CO$_2$ (mixer dan pemanas kembali ke suhu umpan) terhadap Koschel dkk. (2006), diambil sebagai rata-rata $H_{mix}/x$(CO$_2$) dari tiga titik paling encer pada setiap isoterm dan isobar (deviasi hitung - eksp).





<a id="tab:storage_water_in_co2"></a>



| Sumber    | Penggunaan |  $n$ |  AAD (%) |  Bias (%) | Maks (%) |
|:----------|:-----------|-------:|---------:|----------:|---------:|
| Kim 2012  | cek        | $25$ |  $7.3$ |  $-7.3$ | $12.1$ |
| Wang 2018 | cek        | $45$ | $34.1$ | $-34.1$ | $48.0$ |

Tabel 23: Kandungan air pada fasa kaya CO$_2$ di atas air: flash paket Penyimpanan CO$_2$ terhadap data eksperimen (deviasi 100 (hitung/eksp - 1)). Nilai kij CO$_2$-air sebesar 0.193 difitting terhadap korelasi Spycher, Pruess dan Ennis-King (2003), bukan terhadap data ini.



Kim 2012: suhu embun pada 8.1, 10.1 dan 20.1 MPa, 283 hingga 312 K. Wang 2018: Raman in-situ, 313 hingga 473 K, 10 hingga 50 MPa.



<a id="tab:storage_brine_vapour_pressure"></a>



| Brine              | Penggunaan |  $n$ | AAD (%) | Bias (%) | Maks (%) |
|:-------------------|:-----------|-------:|--------:|---------:|---------:|
| NaCl 1.0684 mol/kg | cek        | $14$ | $0.1$ |  $0.0$ |  $0.4$ |
| NaCl 2.195 mol/kg  | cek        | $14$ | $0.4$ | $+0.4$ |  $0.6$ |
| NaCl 3.5714 mol/kg | cek        | $14$ | $2.2$ | $+2.2$ |  $2.6$ |
| Semua              | cek        | $42$ | $0.9$ | $+0.9$ |  $2.6$ |

Tabel 24: Tekanan uap air di atas brine NaCl, 298 hingga 363 K: tekanan gelembung brine dengan paket Penyimpanan CO$_2$ terhadap Nasirzadeh dkk. (2004) (deviasi 100 (hitung/eksp - 1)).



Paket ini memakai hukum Raoult pada ion terlarut (tanpa koefisien osmotik).



<a id="tab:storage_ksp"></a>



| Mineral | Sumber | Rentang ($^\circ$C) | 0 $^\circ$C | 25 $^\circ$C | 50 $^\circ$C | 100 $^\circ$C | 150 $^\circ$C |
|:---|:---|:---|---:|---:|---:|---:|---:|
| Kalsit | Plummer and Busenberg 1982 | 0 to 90 | $-8.38$ | $-8.48$ | $-8.66$ | ($-9.27$) | ($-10.16$) |
|  | llnl.dat (PHREEQC) | 0 to 300 | $-8.37$ | $-8.53$ | $-8.73$ | $-9.28$ | $-10.06$ |
| Magnesit | Benezeth et al. 2011 | 50 to 200 | ($-7.40$) | ($-7.80$) | $-8.26$ | $-9.35$ | $-10.57$ |
|  | llnl.dat (PHREEQC) | 0 to 300 | $-7.62$ | $-8.08$ | $-8.53$ | $-9.46$ | $-10.51$ |
| Siderit | Benezeth et al. 2009 | 25 to 250 | ($-10.73$) | $-10.90$ | $-11.18$ | $-11.93$ | $-12.81$ |
|  | llnl.dat (PHREEQC) | 0 to 300 | $-10.30$ | $-10.57$ | $-10.86$ | $-11.55$ | $-12.43$ |
| Dolomit | Benezeth et al. 2018 | 50 to 253 | ($-16.77$) | ($-17.19$) | $-17.82$ | $-19.52$ | $-21.63$ |
|  | llnl.dat (PHREEQC) | 0 to 300 | $-17.78$ | $-18.23$ | $-18.74$ | $-20.01$ | $-21.66$ |
| Dawsonit | llnl.dat, K2 of Plummer and Busenberg | 0 to 200 | $-34.91$ | $-34.02$ | $-33.42$ | $-32.91$ | $-33.10$ |
|  | llnl.dat (PHREEQC) | 0 to 200 | $-34.89$ | $-34.04$ | $-33.44$ | $-32.83$ | $-32.89$ |

Tabel 25: Hasil kali kelarutan mineral karbonat, $\log_{10} K_{sp}$ pada basis CO$_3^{2-}$ (MineralTrapping.cs), dengan basis data LLNL pada PHREEQC yang dipindahkan ke basis yang sama sebagai pembanding. Nilai dalam tanda kurung berada di luar rentang suhu sumbernya.



Baris pertama setiap mineral adalah paket. Nilai llnl.dat dipindahkan ke basis CO$_3^{2-}$ dengan K2 dan Kw dari llnl.dat; dawsonit pada paket memakai K2 dari Plummer dan Busenberg (1982). Dolomit terhadap 14 konstanta terukur Benezeth dkk. (2018), Tabel 6: deviasi rata-rata 0.35, bias -0.02, terbesar 1.03 satuan log.

###### Bidang aplikasi

- **Injeksi akuifer salin:** kelarutan $\ce{CO2}$, densitas brine dan kandungan air pada fasa $\ce{CO2}$ pada $T$, $P$ reservoir dan salinitas.

- **CO$_2$-EOR dan sumur injeksi:** perilaku fasa $\ce{CO2}$–brine dan kalor larutan dalam neraca energi.

- **Penyimpanan jangka panjang:** indeks kejenuhan mineral karbonat sebagai penyaring untuk penjebakan mineral (hanya kesetimbangan; tanpa kinetika pengendapan).

- **Integritas sumur:** pH dan kimia karbonat pada brine di dekat lubang sumur.

#### PC-SAFT untuk Polimer {#sec:pcsaft_polymers}

##### Ikhtisar {#ikhtisar-83}

Persamaan keadaan Perturbed-Chain SAFT  menuliskan energi Helmholtz residual suatu campuran sebagai jumlah acuan rantai keras, kontribusi dispersi dan, untuk spesies berikatan hidrogen, suku asosiasi :


<a id="eq:pcsaft_ares"></a>

\[
\tilde{a}^{\mathrm{res}} = \tilde{a}^{\mathrm{hc}} + \tilde{a}^{\mathrm{disp}}
    + \tilde{a}^{\mathrm{assoc}}\tag{49}
\]


dengan setiap molekul adalah rantai dari $m$ bola bersinggungan berdiameter $\sigma$ dan energi dispersi $\varepsilon/k$. DWSIM memperluas model ini ke polimer dengan menskalakan jumlah segmen terhadap massa molar, dengan menambahkan pengaman numerik yang menjaga kestabilan solusi pada jumlah segmen makromolekul yang sangat besar, dengan memberi nilai awal pada flash cair–cair sehingga larutan polimer memisah tanpa perkiraan manual, dan dengan menyediakan properti transpor untuk fasa yang mengandung polimer. Penanganan polimer mengikuti Tumakaka dkk.  dan pekerjaan parameter Tihic dkk.  serta Kontogeorgis dan Folas .

##### Jumlah Segmen dan Parameter Senyawa Murni

Polimer dengan massa molar rata-rata jumlah $M_n$ adalah rantai yang jumlah segmennya bertambah secara linear terhadap massa molar. DWSIM menyimpan rasio spesifik massa molar $(m/M)$ per unit pengulangan dan menghitung


<a id="eq:pcsaft_msegment"></a>

\[
m = \left(\frac{m}{M}\right) M_n\tag{50}
\]


sehingga satu baris parameter mencakup panjang rantai apa pun; molekul kecil mempertahankan $m$ mutlak yang ditabulasikan. Hanya tiga parameter senyawa murni yang diperlukan untuk setiap polimer: rasio $(m/M)$ serta ukuran segmen $\sigma$ dan energi $\varepsilon/k$, semuanya mengacu pada unit pengulangan. Tabel [26](#tab:pcsaft_polymers) mencantumkan polimer bawaan. Konstanta kritis pseudokomponen yang diinjeksikan hanya menjadi nilai awal tebakan; fugasitas PC-SAFT hanya memakai $(m/M)$, $\sigma$ dan $\varepsilon/k$.



<a id="tab:pcsaft_polymers"></a>



| Polimer | $m/M$ (mol/g) | $\sigma$ (Å) | $\varepsilon/k$ (K) | Asosiasi |
|:---|:--:|:--:|:--:|:---|
| Polietilena (HDPE) | 0.0263 | 4.0217 | 252.0 | tidak ada |
| Polietilena (LDPE) | 0.0263 | 4.0217 | 249.5 | tidak ada |
| Polipropilena | 0.02305 | 4.1000 | 217.0 | tidak ada |
| Polibutena | 0.0140 | 4.2000 | 230.0 | tidak ada |
| Poliisobutena | 0.02350 | 4.1000 | 265.5 | tidak ada |
| Polistirena | 0.0190 | 4.1071 | 267.0 | tidak ada |
| Poli(vinil asetat) | 0.03211 | 3.3972 | 204.65 | tidak ada |
| Polidimetilsiloksana | 0.0324 | 3.5310 | 204.9 | tidak ada |
| Poli(n-butil metakrilat) | 0.0241 | 3.8840 | 264.7 | tidak ada |
| Polibutadiena | 0.0245 | 4.0970 | 288.84 | tidak ada |
| Poli($\alpha$-metilstirena) | 0.0204 | 4.2040 | 354.05 | tidak ada |
| Poli(metil metakrilat) | 0.0270 | 3.5530 | 264.60 | tidak ada |
| Poli(metil akrilat) | 0.0292 | 3.5110 | 268.3 | tidak ada |
| Poli(etilena glikol) | 0.0192 | 4.0890 | 322.2 | 4C/eter |

Tabel 26: Parameter polimer PC-SAFT bawaan (per unit pengulangan)



Untuk sebagian besar polimer, $\sigma$ dan $\varepsilon/k$ diambil sebagai nilai asimtotik massa molar tinggi, yang akurat untuk rentang makromolekul. Untuk glikol, $\sigma$ dan $\varepsilon/k$ benar-benar bergantung pada massa molar, sehingga rentang oligomer memerlukan parameter spesifik massa molar, bukan satu baris yang dikirimkan.

##### Asosiasi dengan Multiplisitas Situs

Untuk polimer berikatan hidrogen, suku asosiasi memakai model situs Chapman dan Huang–Radosz . Kekuatan asosiasi antara situs $A$ pada molekul $i$ dan situs $B$ pada molekul $j$ adalah


<a id="eq:pcsaft_delta"></a>

\[
\Delta^{A_i B_j} = d_{ij}^{3}\, g_{ij}^{\mathrm{hs}}\, \kappa^{A_i B_j}
    \left[ \exp\!\left(\frac{\varepsilon^{A_i B_j}}{kT}\right) - 1 \right]\tag{51}
\]


dengan $\kappa$ dan $\varepsilon$ adalah volume dan energi asosiasi, serta $g_{ij}^{\mathrm{hs}}$ fungsi distribusi radial bola keras. Asosiasi silang antara spesies yang berbeda memakai aturan pencampuran standar, $\varepsilon^{A_i B_j} = \tfrac{1}{2}(\varepsilon^{A_i}+\varepsilon^{B_j})$ dan rata-rata geometrik $\kappa$ yang diskalakan dengan ukuran segmen.

Fraksi $X^{A_i}$ situs bertipe $A$ pada molekul $i$ yang *tidak* berikatan mengikuti neraca aksi massa


<a id="eq:pcsaft_xa"></a>

\[
X^{A_i} = \left[ 1 + \sum_{j} \rho\, x_j \sum_{B_j}
    n_{B_j}\, X^{B_j}\, \Delta^{A_i B_j} \right]^{-1}\tag{52}
\]


dengan $\rho$ adalah kerapatan jumlah, $x_j$ fraksi mol, dan $n_{B_j}$ *multiplisitas* tipe situs $B$, yaitu berapa banyak situs identik bertipe itu yang dibawa setiap molekul. Kontribusi asosiasi pada energi Helmholtz kemudian adalah


<a id="eq:pcsaft_aassoc"></a>

\[
\tilde{a}^{\mathrm{assoc}} = \sum_i x_i \sum_{A_i} n_{A_i}
    \left[ \ln X^{A_i} - \frac{X^{A_i}}{2} + \frac{1}{2} \right] .\tag{53}
\]


Multiplisitas $n$ memungkinkan satu tipe situs donor dan satu tipe situs akseptor mewakili banyak situs identik, yang membuat rantai pengasosiasi yang panjang dapat ditangani: tanpa itu, molekul dengan ratusan situs pengikat memerlukan sistem fraksi situs yang sama besarnya. Tiga skema didukung: *2B* (satu donor dan satu akseptor), *4C* (dua donor dan dua akseptor), dan *4C/eter*, model poli(etilena glikol) dari Kontogeorgis dan Folas . Pada skema 4C/eter, kedua gugus ujung hidroksil memberikan dua situs donor dan dua situs akseptor, dan setiap oksigen eter di sepanjang tulang punggung menambahkan satu situs akseptor, dengan jumlah yang bertambah menurut massa molar sebagai


<a id="eq:peg_ether"></a>

\[
N_{\mathrm{ether}} = 0.022\, M_n - 1.409 .\tag{54}
\]


Poli(etilena glikol) karena itu diwakili dengan dua situs donor dan $2 + N_{\mathrm{ether}}$ situs akseptor, semuanya membawa volume asosiasi yang sama $\kappa = 0.0235$ dan energi $\varepsilon/k = 2080$ K.

##### Penanganan Numerik pada Jumlah Segmen Tinggi

Tiga pengaman menjaga perhitungan tetap stabil ketika $m$ besar.

###### Fugasitas logaritmik

Koefisien fugasitas makromolekul mengalami underflow menjadi nol pada presisi ganda, karena $\ln\varphi_i$ berorde jumlah segmen dan dapat mencapai beberapa ratus hingga beberapa ribu besarnya. Karena itu DWSIM membawa *logaritma* koefisien fugasitas di seluruh perhitungan, dan rasio pemisahan fasa diperoleh sebagai


<a id="eq:pcsaft_kvalue"></a>

\[
K_i = \exp\!\left( \ln\varphi_i^{\,L} - \ln\varphi_i^{\,V} \right)\tag{55}
\]


bukan sebagai rasio $\varphi_i^{L}/\varphi_i^{V}$ dari dua bilangan yang keduanya terbulatkan menjadi nol.

###### Akar densitas berbatas

Densitas tereduksi (fraksi pengepakan $\eta$) ditemukan dengan membatasi perubahan tanda $P - P_{\mathrm{calc}}(\eta)$ pada rentang fisik $(0,\,0.7405)$ dan memilih akar cair ($\eta$ tertinggi) atau akar uap ($\eta$ terendah). Cara ini menghindari akar densitas rendah yang palsu dan singularitas pengepakan rapat yang dapat menjebak peminimal berfungsi tujuan kuadrat pada fasa yang kaya polimer.

###### Penyelesaian fraksi situs berbatas

Fraksi situs pada Persamaan [52](#eq:pcsaft_xa) diselesaikan dengan substitusi berurutan teredam, yang menjaga setiap fraksi tetap dalam $(0,1]$ secara konstruksi. Peminimal tanpa batasan dapat mengembalikan fraksi negatif dan mengubah suku $\ln X^{A_i}$ menjadi bukan angka, terutama pada rantai pengasosiasi dengan segmen tinggi.

##### Kesetimbangan Cair–Cair

Larutan polimer memisah pada pengenceran ekstrem berbasis mol (fraksi mol polimer pada batas fasa dapat berorde $10^{-5}$), yang tidak dicapai oleh pencarian kestabilan biasa dari perkiraan senyawa murni. DWSIM memberi nilai awal pada pemisahan dari *spinodal* persamaan keadaan: batas kestabilan intrinsik ditemukan dari turunan komposisi analitik koefisien fugasitas logaritmik, dan kedua perkiraan cairan ditempatkan tepat di luar jendela tersebut. Pemisahan kemudian dikonvergenkan dengan menurunkan energi Gibbs dua fasa secara langsung, yang menjauh dari solusi trivial (satu fasa) yang runtuh pada langkah substitusi berurutan biasa atau Newton residual. Identitas fasa dinilai berdasarkan *massa*, karena kedua cairan pada sistem polimer hampir tidak dapat dibedakan menurut fraksi mol tetapi terpisah jelas menurut fraksi massa. Dengan pemberian nilai awal ini, celah miscibility dicapai secara otomatis, baik oleh flash Simple LLE khusus maupun flash umum Nested Loops (VLLE) yang dipakai aliran material, tanpa perkiraan fasa manual.

##### Properti Fasa yang Mengandung Polimer

Densitas fasa polimer berasal dari persamaan keadaan, $\rho = PM/(ZRT)$ dengan kompresibilitas $Z$ dari PC-SAFT, bukan dari korelasi massa molar rendah. Properti transpor memakai data yang diberikan pengguna pada setiap senyawa jika ada. Jika polimer tidak memiliki data, dipakai perkiraan per polimer sebagai pengganti korelasi keadaan bersesuaian, karena korelasi tersebut bergantung pada konstanta kritis polimer, yang hanya berupa penampung: konduktivitas termal cairan dari kurva tereduksi Van Krevelen yang dijangkarkan pada nilai pada 298 K, dan tegangan permukaan dari nilai acuan pada 293 K dengan kemiringan suhu linear. Properti transpor campuran digabungkan berdasarkan fraksi massa, secara logaritmik (Arrhenius) untuk viskositas, yang nilainya mencakup beberapa orde besar, dan secara linear untuk konduktivitas termal dan tegangan permukaan. Rata-rata fraksi mol akan membuat fraksi mol polimer yang sangat kecil menghapus kontribusi polimer.

##### Polidispersitas

Polimer nyata adalah campuran panjang rantai, bukan satu massa molar. Alat Karakterisasi Polimer (*Polymer Characterization*, pada menu Alat) mendiskretisasi distribusi massa molar menjadi sejumlah kecil pseudokomponen dengan kimia yang sama dan massa molar yang berbeda, sehingga sampel polidispers dapat dimodelkan secara langsung. Dua distribusi tersedia, Schulz-Zimm (distribusi Gamma) dan log-normal; keduanya dimasukkan melalui massa molar rata-rata jumlah $M_n$ dan indeks polidispersitas $M_w/M_n$. Massa molar dan fraksi mol potongan dipilih sehingga massa molar rata-rata jumlah dan rata-rata berat potongan sama dengan targetnya. Potongan memakai parameter polimer dasar, hanya berbeda pada massa molar (sehingga jumlah segmen), dan flash cair–cair memisahkannya menjadi fasa encer dan fasa pekat, dengan memfraksinasi panjang rantai antara keduanya.

##### Kopolimer

PC-SAFT juga memodelkan kopolimer acak dan bergantian, mengikuti Gross, Spuhl, Tumakaka dan Sadowski . Kopolimer diperlakukan pada tingkat *segmen* unit pengulangannya: suku rantai keras dan dispersi dijumlahkan menurut tipe segmen, bukan menurut seluruh molekul, sehingga kopolimer dari unit pengulangan R dan S memakai ulang parameter senyawa murni kedua homopolimer. Kopolimer didefinisikan oleh dua unit pengulangan, komposisi kopolimer (fraksi massa setiap unit pengulangan) dan massa molar rata-rata jumlah; jumlah segmen setiap tipe mengikuti $m_{iR} = w_{iR}\,M\,(m/M)_R$, dan fraksi ikatan antara segmen sejenis dan tidak sejenis ditetapkan oleh komposisi. Interaksi segmen–segmen yang tidak sejenis memakai aturan pencampuran yang sama dengan homopolimer, dengan parameter interaksi biner segmen–segmen, termasuk koreksi unit pengulangan internal, yang dibaca dari tabel parameter interaksi menurut nomor CAS segmen (misalnya koreksi etilena–propilena $k_{ij} = -0.009$ pada poli(etilena-ko-propilena)). Kopolimer dibuat dari alat Karakterisasi Polimer (*Polymer Characterization*) dengan memilih dua unit pengulangan, fraksi massa dan urutannya, lalu ikut serta dalam kesetimbangan uap–cair dan cair–cair seperti senyawa lainnya.

##### Validasi

###### Larutan polimer non-asosiasi (cair–cair)

Tabel [27](#tab:pcsaft_polymer_val) membandingkan model dengan data titik kabut dari literatur. Tekanan titik kabut polipropilena/$n$-pentana dan polietilena densitas tinggi/etilena mereproduksi pengukuran Tumakaka dkk.  dalam beberapa bar dan beberapa puluh bar, dan suhu kritis larutan atas poli(metil metakrilat)/1-klorobutana sesuai dengan kubah Kontogeorgis dan Folas  dalam sekitar dua kelvin.



<a id="tab:pcsaft_polymer_val"></a>



| Sistem | Besaran | Eksperimen | Model |
|:---|:---|:---|:---|
| PP/$n$-pentana ($M_w$ 50.4 kg/mol) | titik kabut $P$, 5 wt%, 177/187/197 °C | 47/59/73 bar | 48/62/72 bar |
| HDPE/etilena ($M_w$ 118 kg/mol) | titik kabut $P$, 5 wt%, 140/150/170 °C | 1850/1780/1650 bar | 1850/1750/1650 bar |
| PMMA/1-klorobutana ($M_w$ 36.5 kg/mol) | UCST ($k_{ij} = -0.0032$) | $\approx 281$ K | $\approx 283$ K |

Tabel 27: Validasi LLE polimer PC-SAFT



###### Sistem asosiasi (asosiasi silang)

Suku asosiasi menggerakkan setiap campuran tempat dua komponen berikatan hidrogen, termasuk larutan polimer berair, dan divalidasi secara terpisah. Situs yang tidak sejenis berasosiasi silang hanya antara donor dan akseptor, dan potensial kimia asosiasi mengikuti energi Helmholtz asosiasi setiap kali dua senyawa atau lebih berasosiasi, sehingga model memenuhi hubungan Gibbs-Duhem. Tabel [28](#tab:pcsaft_assoc_val) membandingkan titik gelembung air dengan metanol dan etanol, dihitung dengan $k_{ij}$ air–alkohol yang dikirimkan pada tabel parameter (metanol $-0.06$, etanol $-0.035$, 1-propanol $-0.04$), dengan data isobarik Yang dkk.  dan Kamihama dkk. . Suhu gelembung sesuai dalam 0.7 K dan komposisi uap dalam 0.03 fraksi mol. Dengan $k_{ij}$ ini, ketiga alkohol tetap dapat bercampur dengan air pada seluruh rentang komposisi pada 298 K, seperti kenyataannya. Air dua situs pada tabel parameter tidak dapat mereproduksi sekaligus kesetimbangan uap-cair dan koefisien aktivitas pengenceran tak hingga alkohol dalam air; $k_{ij}$ mengikuti data uap-cair. Asosiasi silang yang sama memberikan *tanda* yang benar pada poli(etilena glikol) dalam air untuk deviasi dari hukum Raoult: aktivitas air ditekan di bawah nilai ideal pada setiap komposisi dan massa molar, deviasi negatif yang membuat polimer larut dalam air.



<a id="tab:pcsaft_assoc_val"></a>



| Sistem | $x_w$ | $T$ eksp. (K) | $T$ model (K) | $y_w$ eksp. | $y_w$ model |
|:---|---:|---:|---:|---:|---:|
| metanol + air, 37.5 kPa | 0.181 | 316.24 | 316.48 | 0.078 | 0.071 |
|  | 0.550 | 322.68 | 322.63 | 0.231 | 0.218 |
|  | 0.926 | 337.78 | 337.72 | 0.596 | 0.623 |
| etanol + air, 101.3 kPa | 0.099 | 351.26 | 350.56 | 0.100 | 0.083 |
|  | 0.430 | 352.39 | 352.75 | 0.312 | 0.312 |
|  | 0.910 | 359.70 | 360.01 | 0.559 | 0.589 |

Tabel 28: Validasi asosiasi silang PC-SAFT: titik gelembung air + alkohol (fraksi mol air cair $x_w$, fraksi mol air uap $y_w$)



###### Kopolimer

Model kopolimer tingkat segmen mereproduksi kedua batas homopolimer dan menginterpolasi di antara keduanya. Larutan poli(etilena-ko-propilena) dalam $n$-pentana memisah menjadi fasa kaya polimer yang komposisinya berada di antara komposisi larutan polietilena dan polipropilena pada suhu dan tekanan yang sama, memakai parameter internal etilena–propilena yang dikirimkan dan parameter homopolimer–pelarut.

##### Rentang Validitas dan Keterbatasan

Model polimer akurat untuk sistem polimer–pelarut non-asosiasi dan berinteraksi lemah, tempat satu parameter interaksi biner kecil $k_{ij}$ mewakili campuran, dan untuk kesetimbangan uap–cair sistem tersebut. Beberapa keterbatasan perlu diingat. Sistem berair yang berikatan hidrogen kuat hanya direproduksi secara semi-kuantitatif. Asosiasi silang disertakan dan memberikan tanda deviasi yang benar dari idealitas, tetapi aturan pencampuran rata-rata aritmetik menetapkan energi asosiasi silang sebagai rata-rata kedua energi asosiasi diri, yang lebih lemah daripada asosiasi diri air; sehingga cabang uap–cair kaya air pada poli(etilena glikol) dalam air yang diukur oleh Herskowitz dan Gottlieb  masih memerlukan $k_{ij}$ hasil fitting agar sesuai secara kuantitatif, perilaku cair–cair loop tertutup eksperimental tidak direproduksi, dan kesetimbangan uap–cair air–alkohol memerlukan $k_{ij}$ kecil yang dikirimkan untuk alkohol yang umum. Oligomer memerlukan $\sigma$ dan $\varepsilon/k$ spesifik massa molar, bukan nilai asimtotik yang dikirimkan. Polimer polidispers dimasukkan sebagai beberapa pseudokomponen, yang dihasilkan oleh alat Karakterisasi Polimer (*Polymer Characterization*) dari distribusi Schulz-Zimm atau log-normal, dan penanganan kopolimer terbatas pada dua unit pengulangan.

#### Cairan Ionik (PC-SAFT) {#sec:ionic_liquids}

##### Ikhtisar {#ikhtisar-84}

Paket properti Cairan Ionik (PC-SAFT) (DWSIM Patreon) menggambarkan cairan ionik yang dipakai sebagai pelarut fisik untuk $\ce{CO2}$, $\ce{H2S}$, $\ce{CH4}$, $\ce{N2}$, $\ce{H2}$ dan air: penyisihan $\ce{CO2}$ dari gas alam, syngas atau biogas, tempat gas larut dalam cairan tanpa bereaksi dan dilepaskan kembali dengan menurunkan tekanan atau dengan pemanasan ringan . Paket ini adalah paket PC-SAFT pada Bagian [PC-SAFT untuk Polimer](#sec:pcsaft_polymers) dengan dua tabel parameter miliknya sendiri dan aturan viskositas untuk fasa yang memuat cairan ionik. Persamaan keadaan, flash dan properti kalorik sama dengan paket PC-SAFT.

Setiap cairan ionik adalah satu senyawa netral, yaitu pasangan ion, dengan dua situs asosiasi (skema 2B: satu donor dan satu akseptor). Paket ini memuat 29 cairan ionik:

- imidazolium tetrafluoroborat \[emim\], \[bmim\], \[hmim\] dan \[omim\]\[BF$_4$\];

- heksafluorofosfat \[bmim\], \[hmim\] dan \[omim\]\[PF$_6$\];

- bis(trifluorometilsulfonil)imida \[emim\], \[bmim\], \[hmim\], \[omim\] dan \[dmim\]\[Tf$_2$N\], \[bmpyrr\]\[Tf$_2$N\], \[N4111\]\[Tf$_2$N\] dan \[P66614\]\[Tf$_2$N\];

- trifluorometanasulfonat \[emim\], \[bmim\] dan \[hmim\]\[OTf\];

- asetat \[emim\] dan \[bmim\]\[Ac\];

- disianamida, tiosianat dan trisianometanida dari \[emim\] dan \[bmim\] (\[DCA\], \[SCN\], \[TCM\]);

- , \[bmim\]\[MeSO$_4$\] dan \[P66614\]\[Cl\].

Senyawa ini dipasang bersama paket (satu berkas senyawa untuk masing-masing, di folder `addcomps`) dan muncul di daftar senyawa seperti senyawa lainnya. Paket juga menyediakan parameter PC-SAFT untuk $\ce{H2}$, yang tidak ada pada tabel PC-SAFT umum.

Asetat menyerap $\ce{CO2}$ dan $\ce{H2S}$ secara kimia, dan paket tidak mewakili reaksi tersebut: pasangan $\ce{CO2}$ dan $\ce{H2S}$ milik asetat tidak memiliki parameter hasil fitting dan kelarutan kedua gas ini yang diprediksi pada asetat jauh di bawah nilai terukur. Asetat dapat dipakai dengan zat terlarut lainnya.

##### Parameter Senyawa Murni

Jumlah segmen $m$, diameter segmen $\sigma$ dan energi dispersi $\varepsilon/k$ setiap cairan ionik difitting terhadap densitas cairan pada basis data NIST ILThermo  pada rentang suhu dan tekanan (hingga 400 titik per cairan ionik, 250–480 K dan hingga 300 MPa) dan, dengan bobot kecil, terhadap entalpi penguapan. Energi dan volume asosiasi sama untuk setiap cairan ionik, $\varepsilon^{AB}/k = 3134$ K dan $\kappa^{AB} = 0.026$, yaitu median parameter yang difitting oleh Bülow dkk. terhadap dua belas cairan ionik \[C$_2$mim\] .

Untuk keluarga imidazolium (\[BF$_4$\], \[PF$_6$\], \[Tf$_2$N\], \[OTf\], \[Ac\], \[DCA\], \[SCN\], \[TCM\]), fitting dilakukan bersama: $m$, $m\sigma^3$ dan $m\varepsilon/k$ linear terhadap massa molar dengan kemiringan per gugus $\ce{CH2}$ dari $n$-alkana menurut Gross dan Sadowski , dan hanya tiga intersep setiap keluarga yang diregresikan. Parameter kemudian berubah secara mulus sepanjang deret homolog. Cairan ionik lainnya difitting satu per satu; \[emim\]\[EtSO$_4$\] dan \[bmim\]\[MeSO$_4$\] ditahan pada $\varepsilon/k \le 400$ K, karena energi dispersi yang lebih tinggi memberi persamaan keadaan akar cair padat kedua yang palsu. Tabel (tab.) mencantumkan parameter dan deviasi densitas.

Hidrogen adalah satu segmen ($m = 1$) dengan $\sigma = 2.8183$ Å dan $\varepsilon/k = 20.168$ K, yang difitting terhadap densitas hidrogen normal dari NIST Chemistry WebBook (persamaan keadaan Leachman dkk. ), 250–450 K dan 1–30 MPa.

###### Berkas senyawa

Korelasi suhu pada berkas senyawa (densitas cairan, viskositas dalam bentuk Vogel-Fulcher-Tammann, kapasitas panas, konduktivitas termal dan tegangan permukaan) difitting terhadap data ILThermo pada 0.1 MPa. Pada paket ini, densitas cairan berasal dari persamaan keadaan; korelasi densitas dipakai oleh paket properti lain. Konstanta kritis, faktor asentrik, titik didih normal dan tekanan uap pada berkas adalah milik fluida model PC-SAFT: cairan ionik terurai jauh sebelum mendidih, dan nilai-nilai ini hanya menjadi perkiraan awal flash. Tekanan uap model lebih tinggi daripada nilai terukur (sekitar dua orde besar untuk \[emim\]\[Tf$_2$N\] pada 400 K ) dan tetap dapat diabaikan dalam proses: pelarut tidak ikut keluar bersama gas. Kapasitas panas gas ideal adalah kapasitas panas cairan terukur dikurangi kapasitas panas residual PC-SAFT, sehingga paket mereproduksi kapasitas panas cairan (Tabel (tab.)).

###### Viskositas cairan

Fasa cair yang memuat cairan ionik memakai campuran logaritmik viskositas senyawa yang dibobot dengan fraksi massa. Campuran berdasarkan fraksi mol akan membuat beberapa persen gas terlarut, yang ringan dan melimpah secara molar, menurunkan viskositas pelarut jauh lebih besar daripada nilai terukur. Fasa tanpa cairan ionik memakai aturan paket PC-SAFT.

##### Parameter Interaksi Biner

Parameter interaksi biner dapat bergantung pada suhu,


<a id="eq:il_kij"></a>

\[
k_{ij}(T) = k_{ij} + k_{ij,T}\,(T - 298.15~\mathrm{K})\tag{56}
\]


dan difitting untuk setiap pasangan cairan ionik dengan $\ce{CO2}$, $\ce{CH4}$, $\ce{N2}$, $\ce{H2}$, $\ce{H2S}$ dan air terhadap kelarutan gas ILThermo (fraksi mol cairan pada $T$ dan $P$), konstanta Henry dan data uap-cair air. Kemiringan $k_{ij,T}$ difitting jika suatu pasangan memiliki data pada rentang minimal 30 K dan 15 titik; jika tidak, $k_{ij}$ bernilai konstan. Sekitar seperempat set data setiap pasangan (satu titik dari empat untuk pasangan dengan satu set) ditahan dari fitting dan hanya dipakai untuk memeriksanya. Set yang tidak sesuai dengan yang lain lebih dari faktor 1.6 setelah fitting pertama tidak disertakan; untuk $\ce{H2}$ hanya tekanan 10 bar ke atas yang dipakai, karena konstanta Henry tekanan rendah dari laboratorium yang berbeda berbeda dua kali lipat. Air berasosiasi dengan cairan ionik melalui aturan asosiasi silang donor-akseptor pada paket PC-SAFT .

Pasangan $\ce{CH4}$, $\ce{N2}$, $\ce{H2}$ atau $\ce{H2S}$ tanpa data memakai median pasangan hasil fitting pada gas yang sama (parameter generik). Pasangan $\ce{CO2}$ dan air tanpa data dibiarkan pada $k_{ij} = 0$. Tabel (tab.) merangkum pasangan tersebut; parameter setiap pasangan, beserta deviasinya, ada di folder fitting pada sumber paket.

##### Validasi

Tabel (tab.) hingga [29](#tab:il_co2_heat) membandingkan paket dengan data eksperimen. Tabel tersebut dihasilkan oleh skrip `validate.py` di folder fitting pada sumber paket (`Fitting`), yang memanggil paket yang dikirimkan untuk setiap titik data. Folder yang sama berisi berkas data (set NIST ILThermo beserta kutipan, DOI dan penggunaan setiap baris), skrip fitting, yang mereproduksi parameter yang dikirimkan, dan hasil titik demi titik.

###### Cairan murni

Pada semua cairan ionik, densitas cairan berada dalam 0.47 % dari data yang menjadi dasar fitting parameter dan dalam 0.52 % dari data yang ditahan; deviasi median adalah 4.3 % untuk viskositas, 1.1 % untuk kapasitas panas, 1.7 % untuk konduktivitas termal dan 1.5 % untuk tegangan permukaan. Deviasi viskositas terbesar, \[P66614\]\[Cl\] (21 %) dan asetat, mengikuti sebaran antarlaboratorium dan kandungan air sampel. Satu set kapasitas panas \[bmim\]\[MeSO$_4$\] berada sekitar 45 % di bawah yang lain, dan korelasi senyawa tersebut mengikutinya sebagian (deviasi 10.7 %).

###### Gas dan air

Deviasi median kelarutan $\ce{CO2}$ adalah 9.5 % pada data fitting dan 16 % pada data yang ditahan; sebagian perbedaannya adalah ketidaksesuaian antarlaboratorium. $\ce{H2S}$ dan $\ce{H2}$ direproduksi dalam beberapa persen, $\ce{CH4}$ dan $\ce{N2}$ dalam sekitar 6 hingga 14 %. Untuk air, deviasi median tekanan parsial adalah 9.0 % pada data fitting dan 12.9 % pada data yang ditahan. Deviasi air gabungan pada data yang ditahan (47.6 %) berasal dari tiga set yang tidak sesuai dengan set fitting (\[bmim\]\[BF$_4$\] hingga 448 K, \[emim\]\[Ac\] dan \[emim\]\[EtSO$_4$\]).

Kalor absorpsi $\ce{CO2}$ mengikuti ketergantungan suhu konstanta Henry paket (Tabel [29](#tab:il_co2_heat)) dan sesuai dengan data dalam 1 hingga 2 kJ/mol untuk sebagian besar cairan ionik. \[omim\]\[Tf$_2$N\] adalah pengecualian: $k_{ij,T}$-nya difitting hanya terhadap kelarutan dan memberikan ketergantungan suhu yang terlalu lemah.



<a id="tab:il_co2_heat"></a>



| Cairan ionik           | Paket | Data: set |  Data: rentang | Data: median |
|:-----------------------|------:|----------:|---------------:|-------------:|
| \[emim\]\[BF$_4$\]   | -11.2 |         1 |          -13.3 |        -13.3 |
| \[bmim\]\[BF$_4$\]   | -14.5 |         4 |  -14.9 to -9.7 |        -14.1 |
| \[omim\]\[BF$_4$\]   | -10.2 |         2 | -13.8 to -10.9 |        -12.4 |
| \[bmim\]\[PF$_6$\]   | -13.9 |         6 | -15.5 to -13.3 |        -14.2 |
| \[emim\]\[Tf$_2$N\]  | -13.9 |         5 | -16.7 to -13.1 |        -14.1 |
| \[bmim\]\[Tf$_2$N\]  | -13.0 |         4 | -14.5 to -11.3 |        -12.5 |
| \[hmim\]\[Tf$_2$N\]  | -12.2 |         1 |          -12.0 |        -12.0 |
| \[omim\]\[Tf$_2$N\]  |  -5.5 |         1 |          -12.0 |        -12.0 |
| \[emim\]\[EtSO$_4$\] | -13.6 |         1 |          -13.0 |        -13.0 |

Tabel 29: Kalor absorpsi CO$_2$ (kJ/mol) dari ketergantungan suhu konstanta Henry: paket (293.15-323.15 K) terhadap set konstanta Henry NIST ILThermo pada cairan ionik yang sama (rentang atas set).



##### Cakupan dan Keterbatasan

- Hanya absorpsi fisik. Absorpsi kimia $\ce{CO2}$ dan $\ce{H2S}$ oleh asetat, dan oleh anion basa lainnya, tidak diwakili.

- Di bawah suhu kritis $\ce{CO2}$ dan di atas tekanan uapnya, fasa kaya $\ce{CO2}$ adalah cairan padat, dan flash uap-cair melaporkannya sebagai uap; komposisi fasa kaya cairan ionik tidak terpengaruh. Di atas sekitar 190 bar, model dapat memberikan satu fasa, yaitu daerah kritis campurannya sendiri.

- Kesetimbangan cair-cair air dengan cairan ionik hidrofobik tidak difitting. Di dekat fraksi mol air 0.4 pada suhu tinggi, model dapat memprediksi dua fasa cair, padahal data menunjukkan satu.

- Parameter generik untuk pasangan tanpa data adalah perkiraan. Pasangan $\ce{CO2}$ atau air tanpa data memiliki $k_{ij} = 0$.

- Energi dan volume asosiasi bersifat generik, sehingga hasil untuk air bergantung pada $k_{ij}$ hasil fitting; di luar rentang data air, deviasinya bertambah.

- Cairan ionik terurai jauh di atas suhu proses absorpsi fisik, tetapi stabilitas jangka panjangnya berada 100 hingga 150 K di bawah awal penguraian yang diukur dengan termogravimetri . Jaga regenerasi di bawah sekitar 150 °C.

##### Menambahkan Cairan Ionik

Cairan ionik yang tidak ada dalam paket dapat ditambahkan ke simulasi. Parameternya dimasukkan di editor paket dan disimpan bersama flowsheet; tabel parameter paket itu sendiri tidak diedit.

1.  **Buat berkas senyawa.** Cara paling mudah adalah menyalin salah satu berkas senyawa paket (folder `addcomps` pada instalasi DWSIM, berkas `IL_*.json`). Ubah namanya dan beri senyawa nomor CAS tersendiri: paket menemukan setiap parameter melalui nomor CAS, sehingga nomor tersebut tidak boleh sama dengan yang sudah dipakai. Pertahankan tag `Ionic liquid`, yang memberi fasa cair aturan viskositas fraksi massa. Masukkan massa molar dan, jika ada data, korelasi (densitas cairan, viskositas, kapasitas panas, konduktivitas termal, tegangan permukaan, kapasitas panas gas ideal). Pembuat senyawa pada antarmuka Klasik juga dapat mengekspor senyawa baru ke berkas jenis ini. Kolom PC-SAFT pada berkas senyawa tidak dibaca oleh paket.

2.  **Masukkan ke simulasi.** Pada pengaturan simulasi, gunakan opsi untuk mengimpor senyawa dari berkas JSON (antarmuka Klasik dan lintas platform). Sebagai alternatif, letakkan berkas di folder `addcomps` pada instalasi, atau (antarmuka Klasik) tambahkan ke daftar berkas senyawa pada opsi umum, lalu mulai ulang DWSIM; senyawa tersebut kemudian muncul di daftar senyawa.

3.  **Masukkan parameter PC-SAFT.** Buka editor paket Cairan Ionik (PC-SAFT). Senyawa baru memiliki barisnya sendiri dengan nilai nol. Masukkan $m$, $\sigma$ (Å) dan $\varepsilon/k$ (K), serta volume dan energi asosiasi; nilai pada cairan ionik yang dikirimkan, $\kappa^{AB} = 0.026$ dan $\varepsilon^{AB}/k = 3134$ K, adalah pilihan yang konsisten. Senyawa yang dibiarkan dengan parameter nol menghentikan perhitungan dengan pesan tentang parameter PC-SAFT yang hilang.

4.  **Masukkan parameter biner.** Pada editor yang sama, masukkan $k_{ij}$ untuk setiap pasangan cairan ionik baru dengan senyawa lain, dan $k_{ij,T}$ (1/K) jika parameter bergantung pada suhu (Pers. [56](#eq:il_kij)). Pasangan yang dikosongkan memiliki $k_{ij} = 0$. Tanpa data, parameter generik paket adalah awal yang wajar: $k_{ij} = -0.0615$ dan $k_{ij,T} = 8.90\times10^{-4}$ K$^{-1}$ dengan $\ce{CH4}$, $-0.0275$ dan 0 dengan $\ce{N2}$, $-0.380$ dan $1.21\times10^{-3}$ K$^{-1}$ dengan $\ce{H2}$, $-0.0151$ dan $5.67\times10^{-5}$ K$^{-1}$ dengan $\ce{H2S}$. Untuk $\ce{CO2}$ dan air, nilai hasil fitting terlalu bervariasi antar cairan ionik sehingga tidak cocok untuk nilai generik; ambil nilai dari cairan ionik terdekat yang dikirimkan.

5.  **Simpan flowsheet.** Parameter berada di berkas simulasi. Untuk memakainya kembali, simpan flowsheet templat dengan senyawa tersebut dan parameternya.

Memfitting $m$, $\sigma$ dan $\varepsilon/k$ terhadap densitas cairan pada rentang suhu dan tekanan, seperti pada senyawa yang dikirimkan, memberikan hasil terbaik; skrip fitting di folder `Fitting` pada sumber paket dapat dipakai untuk itu. Dengan asosiasi yang ditetapkan pada nilai di atas, ketiga parameter cairan ionik dari keluarga yang dikirimkan juga dapat diinterpolasi dari anggota keluarga pada Tabel (tab.), yang bervariasi secara linear terhadap massa molar.

#### Asfaltena (PC-SAFT) {#sec:asphaltenes_pcsaft}

##### Ikhtisar {#ikhtisar-85}

Paket properti Asfaltena (PC-SAFT) (DWSIM Patreon) memprediksi kapan dan seberapa banyak asfaltena keluar dari minyak mentah sebagai fasa terpisah ketika tekanan, suhu, atau komposisinya berubah: penurunan tekanan minyak hidup di atas titik gelembungnya, injeksi $\ce{CO2}$, $\ce{N2}$ atau gas hidrokarbon, dan pengenceran minyak mati dengan pelarut parafinik. Paket ini mengikuti pendekatan Chapman dan rekan-rekannya . Minyak digambarkan dengan persamaan keadaan PC-SAFT pada Bagian [PC-SAFT untuk Polimer](#sec:pcsaft_polymers) tanpa suku asosiasi. Asfaltena adalah satu pseudokomponen dari molekul yang sudah teragregasi, 1700 g/mol secara bawaan, dan pengendapannya adalah pemisahan cair–cair minyak menjadi minyak yang tersisa dan fasa padat yang kaya asfaltena. Pada gambaran ini, pengendapan bersifat reversibel: fasa kaya asfaltena terbentuk di bawah tekanan awal atas, tumbuh hingga titik gelembung, dan larut kembali ketika gas keluar dari minyak, hingga tekanan awal bawah.

Paket ini adalah paket PC-SAFT dengan tiga tambahan: karakterisasi minyak dari analisis SARA-nya, tabel parameter interaksi biner untuk pseudokomponen, dan flash yang menambahkan fase kaya asfaltena pada hasil flash PC-SAFT. Fase kaya asfaltena dilaporkan pada fase padat aliran, sehingga jumlah yang mengendap terbaca sebagai laju alir padatan aliran dan filter atau pemisah padatan dapat mengeluarkannya dari flowsheet.

##### Karakterisasi Minyak

Fluida hidup dimasukkan sebagai gas ringannya (senyawa basis data seperti $\ce{N2}$, $\ce{CO2}$, $\ce{H2S}$, metana, etana, dan propana), gumpalan gas berat C$_4$–C$_6$ opsional beserta massa molarnya, dan minyak tangki penyimpanan beserta massa molarnya $M_{\mathrm{oil}}$, densitasnya pada 15 °C, dan analisis SARA-nya (saturat, aromatik, resin, dan asfaltena, dalam persen massa). Gas separator dan minyak tangki penyimpanan juga dapat digabungkan kembali pada rasio gas–minyak tertentu. Minyak tangki penyimpanan menjadi tiga pseudokomponen mengikuti Panuganti dkk. : saturat (S), aromatik + resin (AR), dan asfaltena (A).

###### Massa molar

Asfaltena memakai massa molar $M_A$ yang ditetapkan pengguna (1700 g/mol secara bawaan). Massa molar saturat serta aromatik + resin diperoleh dari massa molar minyak dan rasio tetap $r = M_{AR}/M_S$ (1.4 secara bawaan):


<a id="eq:asph_mw"></a>

\[
\frac{1}{M_{\mathrm{oil}}} = \frac{w_S}{M_S} + \frac{w_{AR}}{r\,M_S} + \frac{w_A}{M_A}\tag{57}
\]


dengan $w$ adalah fraksi massa dari analisis SARA.

###### Parameter PC-SAFT

Saturat dan gas berat memakai korelasi $n$-alkana, dengan $M$ dalam g/mol, $\sigma$ dalam Å dan $\varepsilon/k$ dalam K:


<a id="eq:asph_sat"></a>

\[
m = 0.0257\,M + 0.8444, \qquad
  \sigma = 4.047 - 4.8013\,\frac{\ln M}{M}, \qquad
  \ln\frac{\varepsilon}{k} = 5.5769 - \frac{9.523}{M}\tag{58}
\]


Aromatik + resin dan asfaltena memadukan korelasi turunan benzena (BD) dan aromatik polinuklir (PNA) melalui aromatisitas $\gamma$, dengan setiap parameter sebagai $(1-\gamma)\,\theta_{BD} + \gamma\,\theta_{PNA}$:


<a id="eq:asph_bd"></a><a id="eq:asph_pna"></a>

\[
\begin{align}
  m_{BD} &= 0.0223\,M + 0.751, & \sigma_{BD} &= 4.1377 - \frac{38.1483}{M}, &
  (\varepsilon/k)_{BD} &= 0.00436\,M + 283.93 \tag{59}\\
  m_{PNA} &= 0.0101\,M + 1.7296, & \sigma_{PNA} &= 4.6169 - \frac{93.98}{M}, &
  (\varepsilon/k)_{PNA} &= 508 - \frac{234100}{M^{1.5}} \tag{60}
\end{align}
\]


Aromatisitas aromatik + resin disesuaikan dengan bisection antara 0 dan 1 sampai ketiga pseudokomponen menghasilkan densitas minyak tangki penyimpanan terukur pada 15 °C dan 1 atm; jika densitas terukur tidak ada, aromatisitas memakai nilai yang dimasukkan (0.35 secara bawaan). Aromatisitas asfaltena (0.5 secara bawaan) adalah parameter yang menentukan tekanan onset, dan parameter ini dimaksudkan untuk disetel terhadap onset terukur (Bagian [Alat](#sec:asph_tools)). $m$, $\sigma$, dan $\varepsilon/k$ asfaltena juga dapat dimasukkan secara langsung.

###### Konstanta lain

Untuk properti paket yang lain, pseudokomponen memerlukan konstanta kritis, titik didih normal, dan kapasitas panas gas ideal. Nilai ini berasal dari korelasi minyak bumi pada pembuat senyawa (konstanta kritis Riazi–Daubert, faktor asentrik Lee–Kesler) pada gravitasi jenis yang dihitung dari densitas PC-SAFT setiap pseudokomponen. Titik didih membalik korelasi massa molar Riazi–Daubert dan dibatasi pada 1100 K untuk asfaltena, yang berada jauh di luar rentang korelasi tersebut. Parameter PC-SAFT dan kelas SARA disimpan di dalam senyawa itu sendiri, sehingga flowsheet yang disimpan tetap menyimpannya.

##### Parameter Interaksi Biner

$k_{ij}$ bawaan adalah milik Panuganti dkk.  sebagaimana ditabulasikan oleh Arya , Tabel [30](#tab:asph_kij). Paket ini mencari pasangan terlebih dahulu berdasarkan nomor CAS kedua senyawa, kemudian berdasarkan kelas SARA setiap pseudokomponen, sehingga nilai ini berlaku untuk setiap minyak yang dikarakterisasi dengan paket ini. Senyawa basis data dari butana sampai heksana memakai baris gas berat terhadap pseudokomponen; $n$-heptana, yang dipakai sebagai pengendap titrasi, memiliki pasangan sendiri dengan asfaltena serta aromatik + resin dan selebihnya mengikuti saturat. Pasangan gas–gas dalam tabel menggantikan pasangan pada paket PC-SAFT, sehingga sisi gas adalah sisi yang dipakai ketika metode ini dikembangkan. Setiap pasangan dapat diubah di editor paket.



<a id="tab:asph_kij"></a>



|                  | Gas berat | Saturat | Aromatik + resin |  Asfaltena |
|:-----------------|----------:|--------:|-----------------:|-----------:|
| $\ce{N2}$      |     0.075 |    0.14 |            0.158 |       0.16 |
| $\ce{CO2}$     |      0.12 |    0.13 |             0.10 |      0.191 |
| $\ce{H2S}$     |      0.07 |    0.09 |            0.015 |      0.015 |
| Metana           |      0.03 |    0.03 |            0.029 |       0.07 |
| Etana            |      0.02 |   0.012 |            0.025 |       0.06 |
| Propana          |     0.015 |    0.01 |             0.01 |       0.01 |
| Gas berat        |           |   0.005 |            0.012 |       0.01 |
| Saturat          |           |         |            0.007 | $-0.004$ |
| Aromatik + resin |           |         |                  |          0 |
| $n$-Heptana    |           |         |             0.01 |       0.01 |

Tabel 30: Parameter interaksi biner bawaan $k_{ij}$ paket Asfaltena (PC-SAFT) .



##### Perhitungan Flash

Setiap flash berjalan dalam tiga langkah.

1.  Flash PC-SAFT pada paket menghitung fase uap dan cair (serta cairan kaya air jika ada). Minyak adalah cairan yang memuat sebagian besar asfaltena.

2.  Uji stabilitas  pada minyak menentukan apakah fase kaya asfaltena terbentuk. Uji ini dimulai dari dua fase percobaan kaya asfaltena (fraksi mol asfaltena 0.3 dan 0.05) dan meminimalkan jarak bidang singgung termodifikasi


<a id="eq:asph_tm"></a>

\[
tm^{*}(\mathbf{W}) = 1 + \sum_i W_i \left( \ln W_i + \ln\hat\varphi_i(\mathbf{W}) - d_i - 1 \right),
              \qquad d_i = \ln x_i + \ln\hat\varphi_i(\mathbf{x})\tag{61}
\]


    dengan substitusi berturut-turut, yang dipercepat setiap langkah kelima dengan metode eigenvalue dominan umum . Minyak tidak stabil jika $tm^{*} < -10^{-6}$ pada fase percobaan yang lebih kaya asfaltena daripada minyak (lebih dari dua kali fraksi mol asfaltenanya); fase percobaan yang kembali mendekati komposisi minyak dibuang, sehingga derau pada solusi densitas tidak pernah membagi minyak yang stabil.

3.  Minyak yang tidak stabil dibagi menjadi minyak dan fase kaya asfaltena dengan substitusi berturut-turut pada persamaan Rachford–Rice cair–cair, lalu diselesaikan dengan metode Newton pada jumlah mol fase kaya asfaltena. Di bawah titik gelembung, uap, minyak, dan fase kaya asfaltena diselesaikan bersama-sama, dengan persamaan Rachford–Rice dua yang tidak diketahui dan kemudian metode Newton, karena ketika asfaltena dikeluarkan dari minyak, fraksi uap berubah, dan sebaliknya. Jika ada cairan kaya air, endapan dikeluarkan dari minyak dan sisa fluida di-flash kembali.

Flash tekanan–entalpi dan tekanan–entropi melakukan iterasi pada suhu dengan flash tekanan–suhu ini, dimulai dari hasil flash PC-SAFT; flash dengan spesifikasi volume menambahkan fase kaya asfaltena pada suhu dan tekanan yang mereka temukan.

###### Properti fase kaya asfaltena

Fase kaya asfaltena adalah cairan dalam model. Densitasnya berasal dari persamaan keadaan, dan entalpi serta entropinya sama dengan cairan dengan komposisi yang sama, tanpa kalor peleburan. Untuk fluida A pada Tabel [31](#tab:asph_envelope), fase ini memuat sekitar 52 wt% asfaltena, dan sisanya sebagian besar aromatik + resin.

##### Alat {#sec:asph_tools}

Tiga utilitas (menu Utilitas, antarmuka Klasik dan lintas platform) bekerja dengan paket ini:

- **Karakterisasi Asfaltena** (*Asphaltene Characterization*): mengambil masukan karakterisasi minyak di atas, menampilkan pseudokomponen beserta parameternya, dan menambahkan senyawa, paket (jika flowsheet belum memilikinya), dan aliran berisi fluida hidup ke flowsheet. Masukan dapat disimpan ke berkas kasus (`.dwasph`) dan dimuat ke flowsheet lain.

- **Selubung Asfaltena** (*Asphaltene Envelope*): untuk aliran yang memakai paket ini, menghitung garis titik gelembung serta tekanan onset atas dan bawah terhadap suhu, secara opsional untuk beberapa porsi gas injeksi yang diambil dari aliran lain; jumlah yang mengendap sepanjang suatu isoterm; dan onset titrasi minyak mati dengan pengendap ($n$-heptana, $n$-pentana), dalam mL pengendap per gram minyak. Kedua onset dicari dari titik gelembung, onset atas ke arah naik (hingga 1500 bar) dengan uji stabilitas dan onset bawah ke arah turun dengan flash, dalam langkah-langkah sampai minyak stabil lagi, lalu disempurnakan dengan bisection.

- **Penyetelan Asfaltena** (*Asphaltene Tuning*): menyesuaikan aromatisitas asfaltena atau energi dispersinya $\varepsilon/k$ terhadap tekanan onset terukur (atas atau bawah, pada satu suhu atau lebih, dengan atau tanpa gas injeksi). Satu titik dicocokkan dengan bisection dari rentang di sekitar nilai saat ini; beberapa titik dengan pencarian golden-section pada jumlah kuadrat deviasi. Onset atas terukur yang berada di bawah titik gelembung model tidak dapat dicapai; alat ini menyesuaikannya pada titik gelembung dan memberi tahu hal itu, karena biasanya hal ini menunjukkan komposisi gas atau karakterisasi yang tidak mereproduksi tekanan saturasi fluida. Nilai hasil penyesuaian dapat ditulis ke senyawa asfaltena dan paket.

Pengaturan studi selubung terakhir dan onset dari penyesuaian terakhir disimpan bersama flowsheet, di dalam paket, dan kembali ketika alat dibuka lagi. Titik selubung, tekanan isoterm, dan titrasi berjalan secara paralel.

Perhitungan yang sama tersedia dari skrip (`WithAsphalteneOil`, `AsphalteneEnvelope`, dan `TuneAsphaltene` pada flowsheet FluentAPI). Laporan jaminan aliran pada Jaringan Pipa menghitung jumlah yang mengendap sepanjang pipa yang fluidanya memakai paket ini, sebagai pengganti penyaringan de Boer. Flowsheet contoh *Asphaltene Precipitation in a Choke* membawa fluida A dari 300 ke 200 bar pada 400 K, ketika 28 % asfaltenanya mengendap, lalu ke 170 bar, di bawah onset bawah, ketika asfaltena larut kembali.

##### Validasi

Paket ini diperiksa terhadap implementasi independen dari model yang sama pada persamaan keadaan PC-SAFT milik ThermoPack , untuk fluida A Jamaluddin  dengan parameter Panuganti dkk. sebagaimana diberikan oleh Arya . Skrip dan data referensi berada di folder penyesuaian pada sumber paket (`Fitting`). Tabel [31](#tab:asph_envelope) membandingkan selubung dan Tabel [32](#tab:asph_amount) membandingkan jumlah yang mengendap sepanjang isoterm 400 K. Kedua implementasi sesuai dalam 0.05 % untuk tekanan dan dalam 0.01 poin persentase untuk jumlah. Dengan 10 mol% $\ce{N2}$ yang diinjeksikan, onset atas pada 419 K adalah 431.3 bar pada keduanya. Penyesuaian $\varepsilon/k$ asfaltena terhadap onset terukur pada 361 K (373 bar) dengan alat penyetelan menghasilkan 413.4 K, dibandingkan dengan 413.2 K yang dipublikasikan oleh Panuganti dkk. untuk fluida yang sama. Titrasi minyak mati dengan $n$-heptana pada 25 °C memberikan onset pada 0.61 mL/g; untuk minyak ini tidak ada nilai terukur.



<a id="tab:asph_envelope"></a>



<table>
<caption>Tabel 31: Fluida A: tekanan onset bawah (LOP), titik gelembung (<span class="math inline">\(P_b\)</span>), dan onset atas (UOP) dalam bar, referensi ThermoPack dan DWSIM, beserta onset atas terukur <span class="citation" data-cites="Jamaluddin2002Asph"></span>.</caption>
<thead>
<tr>
<th style="text-align: right;"></th>
<th colspan="2" style="text-align: center;">LOP</th>
<th colspan="2" style="text-align: center;"><span class="math inline">\(P_b\)</span></th>
<th colspan="3" style="text-align: center;">UOP</th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: right;"><span>2-3</span>(lr)<span>4-5</span>(lr)<span>6-8</span> <span class="math inline">\(T\)</span> (K)</td>
<td style="text-align: right;">ThermoPack</td>
<td style="text-align: right;">DWSIM</td>
<td style="text-align: right;">ThermoPack</td>
<td style="text-align: right;">DWSIM</td>
<td style="text-align: right;">ThermoPack</td>
<td style="text-align: right;">DWSIM</td>
<td style="text-align: right;">terukur</td>
</tr>
<tr>
<td style="text-align: right;">383</td>
<td style="text-align: right;">159.8</td>
<td style="text-align: right;">159.8</td>
<td style="text-align: right;">189.5</td>
<td style="text-align: right;">189.5</td>
<td style="text-align: right;">274.3</td>
<td style="text-align: right;">274.2</td>
<td style="text-align: right;">280</td>
</tr>
<tr>
<td style="text-align: right;">400</td>
<td style="text-align: right;">175.9</td>
<td style="text-align: right;">175.9</td>
<td style="text-align: right;">197.6</td>
<td style="text-align: right;">197.6</td>
<td style="text-align: right;">248.8</td>
<td style="text-align: right;">248.8</td>
<td style="text-align: right;">251</td>
</tr>
</tbody>
</table>





<a id="tab:asph_amount"></a>



| $P$ (bar) | ThermoPack |  DWSIM |
|------------:|-----------:|-------:|
|         300 |          0 |      0 |
|         240 |      5.572 |  5.573 |
|         220 |     17.506 | 17.506 |
|         200 |     28.495 | 28.495 |
|         190 |     21.358 | 21.357 |
|         180 |      6.844 |  6.844 |
|         170 |          0 |      0 |

Tabel 32: Fluida A pada 400 K: asfaltena yang mengendap, dalam persen dari asfaltena pada umpan.



Terhadap pengukuran, parameter yang dipublikasikan mereproduksi onset atas dari 361 sampai 400 K dalam 2 % (366.1, 274.3, dan 248.8 bar terhadap 373, 280, dan 251 bar) dan 8 % lebih rendah pada 422 K (240.2 terhadap 262 bar). Titik gelembung pada 397 K lebih rendah 6 % dari 209.9 bar terukur pada kedua implementasi; nilai ini bergantung pada $k_{ij}$ gas dari metode tersebut, yang disesuaikan terhadap onset. Onset atas dengan 5 sampai 20 mol% $\ce{N2}$ lebih rendah 13 sampai 19 %. Deviasi ini berasal dari karakterisasi. Penggunaan paket yang diharapkan adalah penyesuaian asfaltena terhadap satu onset terukur dan, jika titik gelembung diketahui, pemeriksaan parameter gas terhadapnya.

###### Injeksi gas

Fluida 1 dari Arya , minyak ringan yang dipelajari oleh AlHammadi dkk. , diukur dengan injeksi 0 sampai 30 mol% gas hidrokarbon (72 mol% metana, 4 mol% $\ce{CO2}$). Parameter Arya untuk minyak ini disesuaikan terhadap onset dengan 5 mol% gas, sehingga tingkat yang lain adalah prediksi. DWSIM dan ThermoPack sesuai dalam 0.03 % pada sepuluh titik gelembung dan delapan onset pada Tabel [33](#tab:asph_fluid1), dan keduanya tidak menemukan onset pada 0 mol% dan 347 atau 394 K, ketika minyak pada titik gelembungnya stabil. Kedua onset terukur itu berada di bawah titik gelembung model. Prediksi dengan lebih banyak gas menjadi tinggi pada 347 K dan mendekati data pada 394 K.



<a id="tab:asph_fluid1"></a>



<table>
<caption>Tabel 33: Fluida 1 dengan gas injeksi: tekanan onset atas dalam bar, terukur <span class="citation" data-cites="AlHammadi2015Asph Arya2017Asph"></span> dan terhitung (DWSIM, sama dengan ThermoPack dalam 0.03 %), dengan parameter Arya dan dengan minyak yang dikarakterisasi dari analisis SARA-nya dan disetel terhadap onset 5 mol%.</caption>
<thead>
<tr>
<th style="text-align: right;">Gas (mol%)</th>
<th style="text-align: right;"><span class="math inline">\(T\)</span> (K)</th>
<th style="text-align: right;">terukur</th>
<th style="text-align: right;">Parameter Arya</th>
<th style="text-align: right;">SARA, disetel</th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: right;">0</td>
<td style="text-align: right;">347</td>
<td style="text-align: right;">126</td>
<td style="text-align: right;">tidak ada<span class="math inline">\(^a\)</span></td>
<td style="text-align: right;"></td>
</tr>
<tr>
<td style="text-align: right;">0</td>
<td style="text-align: right;">394</td>
<td style="text-align: right;">152</td>
<td style="text-align: right;">tidak ada<span class="math inline">\(^a\)</span></td>
<td style="text-align: right;"></td>
</tr>
<tr>
<td style="text-align: right;">5</td>
<td style="text-align: right;">347</td>
<td style="text-align: right;">193</td>
<td style="text-align: right;">193.2</td>
<td style="text-align: right;">193.9<span class="math inline">\(^b\)</span></td>
</tr>
<tr>
<td style="text-align: right;">5</td>
<td style="text-align: right;">394</td>
<td style="text-align: right;">168</td>
<td style="text-align: right;">169.9</td>
<td style="text-align: right;">tidak ada<span class="math inline">\(^c\)</span></td>
</tr>
<tr>
<td style="text-align: right;">15</td>
<td style="text-align: right;">347</td>
<td style="text-align: right;">296</td>
<td style="text-align: right;">362.2</td>
<td style="text-align: right;">362.5</td>
</tr>
<tr>
<td style="text-align: right;">15</td>
<td style="text-align: right;">394</td>
<td style="text-align: right;">257</td>
<td style="text-align: right;">271.4</td>
<td style="text-align: right;">270.6</td>
</tr>
<tr>
<td style="text-align: right;">30</td>
<td style="text-align: right;">347</td>
<td style="text-align: right;">630</td>
<td style="text-align: right;">835.5</td>
<td style="text-align: right;">811.6</td>
</tr>
<tr>
<td style="text-align: right;">30</td>
<td style="text-align: right;">394</td>
<td style="text-align: right;">481</td>
<td style="text-align: right;">471.9</td>
<td style="text-align: right;">472.6</td>
</tr>
<tr>
<td colspan="5" style="text-align: left;"><span class="math inline">\(^a\)</span> minyak stabil pada titik gelembungnya (132.7 dan 147.1 bar).</td>
</tr>
<tr>
<td colspan="5" style="text-align: left;"><span class="math inline">\(^b\)</span> titik yang disesuaikan.</td>
</tr>
<tr>
<td colspan="5" style="text-align: left;"><span class="math inline">\(^c\)</span> onset terukur berada di bawah titik gelembung karakterisasi ini (178 bar).</td>
</tr>
</tbody>
</table>



###### Karakterisasi dari analisis SARA dan penyetelan

Penggunaan paket yang diharapkan dimulai dari analisis SARA saja. Untuk fluida A, karakterisasi paket, dengan aromatisitas asfaltena yang disetel terhadap onset pada 361 K (aromatisitas 0.64), memprediksi onset pada 383, 400, dan 422 K sebesar 286.5, 262.6, dan 254.9 bar (terukur 280, 251, dan 262 bar, dalam 5 %) dan onset dengan 5, 10, dan 20 mol% $\ce{N2}$ pada 419 K sebesar 344.2, 446.4, dan 703.8 bar (terukur 379, 532, dan 804 bar, lebih rendah 9 sampai 16 %, dibandingkan dengan 13 sampai 19 % untuk parameter yang dipublikasikan). Untuk fluida 1, karakterisasi dari analisis SARA (66.26, 25.59, 5.35, dan 2.8 wt%, minyak tangki penyimpanan 193 g/mol dan 823 kg/m$^3$) memberikan titik gelembung 177.7 bar pada 394 K dengan 5 mol% gas, di atas onset terukur 168 bar; penyetelan menandai titik tersebut, mengikuti titik pada 347 K (aromatisitas 0.35), dan prediksi dengan 15 dan 30 mol% gas sesuai dengan prediksi parameter Arya dalam 3 % (Tabel [33](#tab:asph_fluid1)). Kasus validasi x30 sampai x34 pada rangkaian validasi DWSIM menjalankan semua perbandingan ini.

##### Cakupan dan Keterbatasan

- Hanya kesetimbangan termodinamika. Laju agregasi, pengendapan endapan pada dinding, dan pengaruh inhibitor atau dispersan tidak direpresentasikan. Jumlah yang dilaporkan adalah jumlah yang dapat mengendap pada kesetimbangan.

- Asfaltena adalah satu pseudokomponen dengan massa molar tetap. Tekanan onset dijelaskan dengan baik setelah disetel; jumlah yang mengendap kurang pasti, karena bergantung pada massa molar asfaltena dan polidispersitasnya.

- Tidak ada suku asosiasi. Interaksi antara resin dan asfaltena ditangani oleh energi dispersi dan $k_{ij}$, seperti pada metode Panuganti dkk.

- Korelasi dan $k_{ij}$ bawaan dikembangkan pada minyak ringan dan sedang. Untuk minyak lain, setel asfaltena terhadap onset terukur; jika tidak ada, tekanan onset hanyalah perkiraan.

- Endapan adalah cairan dalam model, yang dilaporkan pada fase padat. Entalpinya tidak memiliki kalor peleburan, dan properti transportnya sama dengan cairan dengan komposisinya.

- Titrasi dengan pengendap selain $n$-heptana memakai parameter saturat untuk pasangannya; sesuaikan parameter itu di editor paket jika data titrasi tersedia.

#### Persamaan Keadaan Patel–Teja {#sec:pt}

##### Ikhtisar {#ikhtisar-86}

Persamaan keadaan Patel–Teja (PT)  adalah EOS kubik tiga parameter yang menggeneralisasi bentuk Peng–Robinson dan Soave–Redlich–Kwong dengan memperkenalkan parameter translasi volume tambahan $c$:


<a id="eq:pt_eos"></a>

\[
P = \frac{RT}{v - b}
    - \frac{a(T)}{v(v+b) + c(v-b)}\tag{62}
\]


Derajat kebebasan tambahan ini secara substansial meningkatkan prediksi densitas cairan untuk fluida polar dan nonpolar tanpa mengorbankan akurasi kesetimbangan uap–cair .

##### Ketergantungan Parameter Tarik pada Suhu

Parameter tarik yang bergantung pada suhu adalah


<a id="eq:pt_alpha"></a>

\[
a(T) = a(T_{\mathrm{c}})\,\alpha(T),
  \qquad
  \alpha(T) = \left[1 + F\!\left(1 - \sqrt{\frac{T}{T_{\mathrm{c}}}}\right)\right]^{2}\tag{63}
\]


dengan parameter spesifik zat $F$ dikorelasikan dengan faktor asentrik $\omega$:


<a id="eq:pt_F"></a>

\[
F = 0.452413 + 1.30982\,\omega - 0.295937\,\omega^{2}\tag{64}
\]


##### Batasan Kritis

Ketiga konstanta $a(T_{\mathrm{c}})$, $b$, dan $c$ diperoleh dari kondisi $(\partial P/\partial v)_{T_{\mathrm{c}}} = 0$ dan $(\partial^{2} P/\partial v^{2})_{T_{\mathrm{c}}} = 0$, sehingga menghasilkan


<a id="eq:pt_abc"></a>

\[
a(T_{\mathrm{c}}) = \Omega_{a}\,\frac{R^{2}T_{\mathrm{c}}^{2}}{P_{\mathrm{c}}},
  \quad
  b = \Omega_{b}\,\frac{RT_{\mathrm{c}}}{P_{\mathrm{c}}},
  \quad
  c = \Omega_{c}\,\frac{RT_{\mathrm{c}}}{P_{\mathrm{c}}}\tag{65}
\]


Parameter tak berdimensi $\Omega_{b}$ dan $\Omega_{a}$ memenuhi:


<a id="eq:pt_omega"></a>

\[
\Omega_{b}^{3} - (2 - 3\zeta_{\mathrm{c}})\Omega_{b}^{2}
  + 3\zeta_{\mathrm{c}}^{2}\Omega_{b} - \zeta_{\mathrm{c}}^{3} = 0,
  \quad
  \Omega_{c} = 1 - 3\zeta_{\mathrm{c}},
  \quad
  \Omega_{a} = 3\zeta_{\mathrm{c}}^{2} + 3(1-2\zeta_{\mathrm{c}})\Omega_{b}
             + \Omega_{b}^{2} + \Omega_{c}\tag{66}
\]


dengan $\zeta_{\mathrm{c}} = P_{\mathrm{c}} v_{\mathrm{c}} / (RT_{\mathrm{c}})$ adalah faktor kompresibilitas kritis. Jika $\zeta_{\mathrm{c}}$ tidak diketahui, nilainya diperkirakan dari korelasi umum Patel–Teja:


\[
\zeta_{\mathrm{c}} = 0.329032 - 0.076799\,\omega + 0.0211947\,\omega^{2}
\]


##### Aturan Pencampuran

Untuk campuran, aturan pencampuran satu fluida van der Waals diterapkan:


\[
a = \sum_{i}\sum_{j} x_{i}\,x_{j}\,a_{ij},
  \quad a_{ij} = \sqrt{a_{i}\,a_{j}}\,(1 - k_{ij})
\]




\[
b = \sum_{i} x_{i}\,b_{i},
  \quad
  c = \sum_{i} x_{i}\,c_{i}
\]


dengan $k_{ij}$ adalah parameter interaksi biner.

##### Parameter

| Simbol | Deskripsi | Sumber |
|:---|:---|:---|
| $T_{\mathrm{c}},\,P_{\mathrm{c}}$ | Suhu dan tekanan kritis | Basis data |
| $\omega$ | Faktor asentrik | Basis data |
| $\zeta_{\mathrm{c}}$ | Faktor kompresibilitas kritis | Basis data atau Pers. (4) |
| $k_{ij}$ | Parameter interaksi biner | Disesuaikan atau 0 |

Parameter EOS Patel–Teja

#### Persamaan Keadaan Schmidt–Wenzel {#sec:sw}

##### Ikhtisar {#ikhtisar-87}

EOS Schmidt–Wenzel (SW)  adalah persamaan kubik tiga parameter yang memasukkan faktor asentrik $\omega$ secara langsung ke dalam suku volume tolak/tarik, sehingga menghasilkan satu bentuk EOS yang bergantung pada faktor asentrik:


<a id="eq:sw_eos"></a>

\[
P = \frac{RT}{v - b}
    - \frac{a(T)}{v^{2} + (1 + 3\omega)\,b\,v - 3\omega\,b^{2}}\tag{67}
\]


Ketika $\omega = 1/3$, penyebut menjadi $v(v+2b)$, yang memulihkan bentuk Peng–Robinson; untuk $\omega = 0$, penyebut van der Waals  dipulihkan.

##### Ketergantungan Suhu dan Parameter Kritis

Fungsi $\alpha$ mengambil bentuk Soave:


\[
a(T) = a_{c}\,\alpha(T),
  \quad
  \alpha(T) = \left[1 + m\!\left(1 - \sqrt{\frac{T}{T_{\mathrm{c}}}}\right)\right]^{2}
\]


dengan


\[
m = 0.465 + 1.347\,\omega - 0.528\,\omega^{2}
\]


Konstanta kritisnya adalah:


\[
a_{c} = \Omega_{a}\,\frac{R^{2}T_{\mathrm{c}}^{2}}{P_{\mathrm{c}}},
  \quad
  b = \Omega_{b}\,\frac{RT_{\mathrm{c}}}{P_{\mathrm{c}}}
\]


dengan $\Omega_{a}$ dan $\Omega_{b}$ adalah akar kondisi kritikalitas yang bergantung pada $\omega$ .

##### Aturan Pencampuran

Aturan pencampuran satu fluida van der Waals yang sama seperti pada Persamaan [65](#eq:pt_abc)–[66](#eq:pt_omega) dipakai, dengan $\omega$ dievaluasi pada faktor asentrik rata-rata campuran $\bar\omega = \sum_{i}x_{i}\omega_{i}$.

#### Persamaan Keadaan Cubic-Plus-Association (CPA) {#sec:cpa}

##### Ikhtisar {#ikhtisar-88}

EOS Cubic-Plus-Association (CPA), yang diusulkan oleh Kontogeorgis dkk. , menggabungkan EOS kubik standar dengan suku asosiasi dari teori perturbasi orde pertama Wertheim . Dua varian tersedia bergantung pada kubik yang mendasarinya:

- **SRK-CPA**: kubik Soave–Redlich–Kwong 

- **PR-CPA**: kubik Peng–Robinson 

Ekspresi tekanannya adalah


<a id="eq:cpa_pressure"></a>

\[
P = P_{\mathrm{cubic}}(T,v) + P_{\mathrm{assoc}}(T,v,\mathbf{x})\tag{68}
\]


dengan $P_{\mathrm{cubic}}$ adalah persamaan SRK atau PR dan $P_{\mathrm{assoc}}$ adalah kontribusi asosiasi.

##### Kontribusi Kubik

Untuk SRK-CPA:


\[
P_{\mathrm{cubic}}^{\mathrm{SRK}} = \frac{RT}{v-b} - \frac{a(T)}{v(v+b)}
\]


Untuk PR-CPA:


\[
P_{\mathrm{cubic}}^{\mathrm{PR}} = \frac{RT}{v-b} - \frac{a(T)}{v(v+b)+b(v-b)}
\]


Parameter tarik yang bergantung pada suhu memakai fungsi Soave $\alpha$ dengan parameter spesifik zat $a_{0}$ dan $b_{1}$ (menggantikan nilai standar turunan titik kritis untuk senyawa yang berasosiasi) .

##### Kontribusi Asosiasi

Energi Helmholtz residual dari asosiasi adalah :


<a id="eq:cpa_assoc"></a>

\[
\frac{A^{\mathrm{assoc}}}{NkT}
  = \sum_{i} x_{i} \sum_{A_{i}}
    \left[\ln X^{A_{i}} - \frac{X^{A_{i}}}{2} + \frac{1}{2}\right]\tag{69}
\]


dengan $X^{A_{i}}$ adalah fraksi monomer pada situs asosiasi $A$ dari spesies $i$ (fraksi molekul $i$ yang *tidak* terikat pada situs $A$), yang diperoleh dengan menyelesaikan persamaan aksi massa:


<a id="eq:cpa_XA"></a>

\[
X^{A_{i}} = \frac{1}{1 + \rho\displaystyle\sum_{j}x_{j}
                        \sum_{B_{j}} X^{B_{j}}\,\Delta^{A_{i}B_{j}}}\tag{70}
\]


##### Kekuatan Asosiasi

Kekuatan asosiasi antara situs $A_{i}$ dan $B_{j}$ adalah


<a id="eq:cpa_delta"></a>

\[
\Delta^{A_{i}B_{j}}
  = g^{\mathrm{hs}}(\bar{\sigma})\,b_{ij}\,\beta^{A_{i}B_{j}}
    \left[\exp\!\left(\frac{\varepsilon^{A_{i}B_{j}}}{kT}\right) - 1\right]\tag{71}
\]


dengan $g^{\mathrm{hs}}$ adalah fungsi distribusi radial pada kontak untuk bola keras (ekspresi Carnahan–Starling yang disederhanakan ), $\varepsilon^{AB}$ adalah energi asosiasi, dan $\beta^{AB}$ adalah parameter volume asosiasi.

##### Skema Asosiasi

Skema asosiasi yang umum beserta jenis situsnya tercantum pada Tabel [34](#tab:cpa_schemes).



<a id="tab:cpa_schemes"></a>



| Skema | Situs positif | Situs negatif  |
|:------|:--------------|:---------------|
| 2B    | 1 (donor H)   | 1 (akseptor H) |
| 3B    | 1             | 2              |
| 4C    | 2             | 2              |
| 1A    | 1             | 0 (inert)      |

Tabel 34: Skema asosiasi standar yang dipakai pada CPA



##### Parameter Komponen Murni

Setiap senyawa yang berasosiasi memerlukan lima parameter CPA: $a_{0}$ (J$\cdot$m$^{3}$/mol$^{2}$), $b$ (m$^{3}$/mol), $b_{1}$ (koefisien suhu $\alpha$), $\varepsilon^{AB}/k$ (K), dan $\beta^{AB}$ (tak berdimensi), yang disesuaikan terhadap data tekanan saturasi dan densitas cairan.

#### Teori Fluida Asosiasi Statistik Rantai Terperturbasi (PC-SAFT) {#sec:pcsaft}

##### Ikhtisar {#ikhtisar-89}

EOS Perturbed-Chain SAFT (PC-SAFT) dari Gross & Sadowski  memodelkan molekul sebagai rantai segmen bola keras dengan interaksi dispersif (van der Waals) dan asosiatif. Energi Helmholtz residual total per mol adalah


<a id="eq:pcsaft_ares"></a>

\[
\tilde{a}^{\mathrm{res}} =
    \tilde{a}^{\mathrm{hc}} + \tilde{a}^{\mathrm{disp}} + \tilde{a}^{\mathrm{assoc}}\tag{49}
\]


Varian yang diimplementasikan di ThermoPack adalah PCP-SAFT , yang menambahkan kontribusi polar untuk molekul dipolar/kuadrupolar: $\tilde{a}^{\mathrm{res}} = \tilde{a}^{\mathrm{hc}} + \tilde{a}^{\mathrm{disp}}
+ \tilde{a}^{\mathrm{assoc}} + \tilde{a}^{\mathrm{polar}}$.

##### Suku Rantai Keras

Kontribusi rantai keras adalah :


\[
\tilde{a}^{\mathrm{hc}} =
    \bar{m}\,\tilde{a}^{\mathrm{hs}} - \sum_{i} x_{i}(m_{i}-1)\ln g_{ii}^{\mathrm{hs}}
\]


dengan $\bar{m} = \sum_{i} x_{i}\,m_{i}$ adalah bilangan segmen rata-rata, $\tilde{a}^{\mathrm{hs}}$ adalah energi Helmholtz bola keras Carnahan–Starling, dan $g_{ii}^{\mathrm{hs}}$ adalah fungsi distribusi radial bola keras pada kontak. Fraksi kemasan didefinisikan dalam diameter segmen yang bergantung pada suhu $d_{i}(T)$:


\[
\eta = \frac{\pi}{6}\,\rho\sum_{i}x_{i}\,m_{i}\,d_{i}^{3}(T),
  \quad
  d_{i}(T) = \sigma_{i}\!\left[1 - 0.12\exp\!\left(-\frac{3\varepsilon_{i}}{kT}\right)\right]
\]


##### Suku Dispersi

Ekspansi perturbasi orde kedua Barker–Henderson memberikan :


\[
\tilde{a}^{\mathrm{disp}} =
    -2\pi\rho\,I_{1}(\eta,\bar{m})\,\overline{m^{2}\varepsilon\sigma^{3}}
    - \pi\rho\,\bar{m}\,C_{1}\,I_{2}(\eta,\bar{m})\,\overline{m^{2}\varepsilon^{2}\sigma^{3}}
\]


dengan $I_{1}$ dan $I_{2}$ adalah deret pangkat dalam $\eta$ dengan koefisien yang bergantung pada $\bar{m}$, $C_{1}$ adalah faktor kompresibilitas, dan integral campurannya adalah:


\[
\overline{m^{2}\varepsilon^{n}\sigma^{3}} =
    \sum_{i}\sum_{j} x_{i}\,x_{j}\,m_{i}\,m_{j}
      \!\left(\frac{\varepsilon_{ij}}{kT}\right)^{\!n} \sigma_{ij}^{3}
\]


dengan aturan kombinasi Lorentz–Berthelot $\sigma_{ij} = (\sigma_{i}+\sigma_{j})/2$ dan $\varepsilon_{ij} = \sqrt{\varepsilon_{i}\varepsilon_{j}}(1-k_{ij})$.

##### Suku Asosiasi

Suku asosiasi mengikuti Persamaan [69](#eq:cpa_assoc)–[71](#eq:cpa_delta) dengan fungsi distribusi radial rantai keras $g^{\mathrm{hc}}$ menggantikan $g^{\mathrm{hs}}$, dan memakai aturan kombinasi tipe SAFT untuk pasangan yang berasosiasi silang .

##### Parameter Komponen Murni

Setiap molekul yang tidak berasosiasi memerlukan tiga parameter komponen murni: $m$ (bilangan segmen), $\sigma$ (diameter segmen, Å), dan $\varepsilon/k$ (energi dispersi, K). Molekul yang berasosiasi memerlukan tambahan $\varepsilon^{AB}/k$ (K) dan $\kappa^{AB}$ (volume asosiasi, tak berdimensi).

#### Persamaan Keadaan PC-SAFT Sederhana (SPC-SAFT) {#sec:spcsaft}

##### Ikhtisar {#ikhtisar-90}

SPC-SAFT  mempertahankan suku rantai dan asosiasi PC-SAFT tetapi mengganti dispersi perturbasi orde kedua penuh dengan ekspresi orde pertama yang disederhanakan berdasarkan pendekatan medan rata-rata. Energi Helmholtz residualnya adalah


\[
\tilde{a}^{\mathrm{res}} =
    \tilde{a}^{\mathrm{hc}} + \tilde{a}^{\mathrm{disp,simplified}} + \tilde{a}^{\mathrm{assoc}}
\]


##### Suku Dispersi yang Disederhanakan

Suku dispersi yang disederhanakan memakai integral medan rata-rata $J(\eta,\bar{m})$ dengan himpunan parameter tereduksi :


\[
\tilde{a}^{\mathrm{disp,simplified}}
  = -2\pi\rho\,\bar{m}^{2}\,\varepsilon_{m}\sigma_{m}^{3}\,J(\eta)
\]


Formulasi ini mengurangi biaya komputasi sekaligus mempertahankan akurasi untuk perhitungan VLE kelas industri dengan himpunan parameter yang lebih kecil dibandingkan PC-SAFT penuh. Parameter komponen murni ($m$, $\sigma$, $\varepsilon/k$, dan opsional parameter asosiasi) dapat dipindahkan langsung dari PC-SAFT .

#### Persamaan Keadaan SAFT-VR Mie {#sec:saftvrmie}

##### Ikhtisar {#ikhtisar-91}

EOS SAFT-VR Mie dari Lafitte dkk.  memakai potensial pasangan Mie umum sebagai pengganti potensial bola keras/sumur persegi pada varian SAFT sebelumnya. Hal ini memberikan derajat kebebasan tambahan dalam memodelkan “kelembutan” inti tolak dan rentang sumur tarik.

##### Potensial Mie

Potensial interaksi segmen–segmen adalah


<a id="eq:mie_potential"></a>

\[
u(r) = C\,\varepsilon
  \left[
    \left(\frac{\sigma}{r}\right)^{\!\lambda_{r}}
    - \left(\frac{\sigma}{r}\right)^{\!\lambda_{a}}
  \right],
  \quad
  C = \frac{\lambda_{r}}{\lambda_{r}-\lambda_{a}}
      \left(\frac{\lambda_{r}}{\lambda_{a}}\right)^{\!\lambda_{a}/(\lambda_{r}-\lambda_{a})}\tag{72}
\]


dengan $\lambda_{r}$ dan $\lambda_{a}$ masing-masing adalah eksponen tolak dan tarik. Potensial Lennard-Jones 12-6 dipulihkan untuk $\lambda_{r}=12$, $\lambda_{a}=6$.

##### Energi Helmholtz Residual

Energi Helmholtz residual total per mol adalah


<a id="eq:saftvrmie_ares"></a>

\[
\tilde{a}^{\mathrm{res}}
  = \tilde{a}^{\mathrm{mono}} + \tilde{a}^{\mathrm{chain}} + \tilde{a}^{\mathrm{assoc}}\tag{73}
\]


Suku monomer dievaluasi dengan ekspansi perturbasi Barker–Henderson orde ketiga yang diterapkan pada fluida acuan Mie :


\[
\tilde{a}^{\mathrm{mono}} = \tilde{a}^{\mathrm{hs}} + \tilde{a}_{1} + \tilde{a}_{2} + \tilde{a}_{3}
\]


Suku perturbasi orde pertama:


\[
\tilde{a}_{1} = 2\pi\rho\sum_{i}\sum_{j}x_{i}x_{j}m_{i}m_{j}
    \int_{0}^{\infty} u_{ij}(r)\,g_{ij}^{\mathrm{hs}}(r)\,r^{2}\,\mathrm{d}r
\]


Suku orde lebih tinggi $\tilde{a}_{2}$ dan $\tilde{a}_{3}$ menangkap fluktuasi densitas lokal dan dievaluasi secara analitik dengan teorema nilai rata-rata dan pendekatan kompresibilitas lokal .

Suku rantai:


\[
\tilde{a}^{\mathrm{chain}} = -\sum_{i} x_{i}(m_{i}-1)\ln\,y_{ii}^{\mathrm{Mie}}(\sigma_{ii})
\]


dengan $y_{ii}^{\mathrm{Mie}}$ adalah fungsi korelasi rongga.

##### Parameter Komponen Murni

| Simbol                 | Deskripsi                          | Satuan |
|:-----------------------|:-----------------------------------|:-------|
| $m$                  | Jumlah segmen per rantai           | –      |
| $\sigma$             | Diameter segmen                    | Å      |
| $\varepsilon/k$      | Energi dispersi segmen             | K      |
| $\lambda_{r}$        | Eksponen Mie tolak                 | –      |
| $\lambda_{a}$        | Eksponen Mie tarik (sering 6)      | –      |
| $\varepsilon^{AB}/k$ | Energi asosiasi (jika berasosiasi) | K      |
| $\kappa^{AB}$        | Volume asosiasi (jika berasosiasi) | –      |

Parameter komponen murni SAFT-VR Mie

#### Persamaan Keadaan SAFT-VRQ Mie {#sec:saftvrqmie}

##### Ikhtisar {#ikhtisar-92}

SAFT-VRQ Mie  memperluas SAFT-VR Mie ke efek mekanika kuantum yang relevan untuk molekul ringan seperti $\ce{H2}$, $\ce{D2}$, $\ce{He}$, dan $\ce{Ne}$. Koreksi kuantum dimasukkan melalui pendekatan perturbasi Feynman–Hibbs (FH) .

##### Potensial Pasangan Terkoreksi Kuantum

Potensial pasangan efektif pada orde pertama dalam panjang gelombang termal de Broglie adalah :


<a id="eq:fh1"></a>

\[
u^{\mathrm{FH1}}(r) = u^{\mathrm{Mie}}(r)
    + \frac{\hbar^{2}}{24\mu\,kT}\nabla^{2}u^{\mathrm{Mie}}(r)\tag{74}
\]


dengan $\mu = m_{1}m_{2}/(m_{1}+m_{2})$ adalah massa tereduksi, dan Laplacian potensial Mie adalah:


\[
\nabla^{2}u^{\mathrm{Mie}}(r) = C\,\varepsilon\,\sigma^{2}
    \left[
      \frac{\lambda_{r}(\lambda_{r}+1)}{\sigma^{2}}
      \!\left(\frac{\sigma}{r}\right)^{\!\lambda_{r}+2}
      - \frac{\lambda_{a}(\lambda_{a}+1)}{\sigma^{2}}
      \!\left(\frac{\sigma}{r}\right)^{\!\lambda_{a}+2}
    \right]
\]


Koreksi orde kedua $u^{\mathrm{FH2}}$ tersedia untuk spesies teringan ($\ce{H2}$, $\ce{He}$) . Potensial terkoreksi kemudian dipakai sebagai pengganti $u^{\mathrm{Mie}}$ pada semua integral perturbasi SAFT-VR Mie.

##### Parameter Kuantum Tak Berdimensi

Kekuatan koreksi kuantum dicirikan oleh parameter de Broglie:


\[
Q^{2} = \frac{\hbar^{2}}{m\,\varepsilon\,\sigma^{2}\,k}
\]


$Q$ yang lebih besar (massa lebih kecil, sumur potensial lebih kecil) menunjukkan efek kuantum yang lebih kuat. Untuk $\ce{H2}$ pada 298 K, koreksi pada koefisien virial kedua melebihi 20% .

#### Persamaan Benedict–Webb–Rubin Termodifikasi (MBWR) {#sec:mbwr}

##### Ikhtisar {#ikhtisar-93}

Persamaan Modified Benedict–Webb–Rubin (MBWR) adalah EOS multiparameter berakurasi tinggi yang dinyatakan sebagai deret pangkat dalam densitas molar $\rho$. Dua varian tersedia di pustaka ThermoPack:

- **MBWR19** : bentuk 19 suku, banyak dipakai untuk fluida kriogenik (N$_2$, O$_2$, Ar, CH$_4$, dll.)

- **MBWR32** : perluasan 32 suku yang memberikan akurasi lebih tinggi pada rentang suhu dan tekanan yang luas

##### Bentuk MBWR19

Tekanannya adalah :


<a id="eq:mbwr19"></a>

\[
P = \rho RT + \sum_{n=2}^{9} a_{n}(T)\,\rho^{n}
    + \exp\!\left(-\gamma\rho^{2}\right)
      \sum_{n=1}^{5} a_{n+9}(T)\,\rho^{2n-1}\tag{75}
\]


dengan $\gamma = 1/\rho_{\mathrm{c}}^{2}$ dan koefisien yang bergantung pada suhu memiliki bentuk umum:


\[
a_{n}(T) = \sum_{k=1}^{K_{n}}
    \frac{c_{nk}}{T^{k-1}}
\]


dengan konstanta empiris $c_{nk}$ yang disesuaikan terhadap data PVT, saturasi, dan kalorik.

##### Bentuk MBWR32

Persamaan Younglove–Ely MBWR32  memakai 32 suku:


<a id="eq:mbwr32"></a>

\[
P = \sum_{n=1}^{9} a_{n}(T)\,\rho^{n}
    + \exp\!\left(-\gamma\rho^{2}\right)
      \sum_{n=10}^{15} a_{n}(T)\,\rho^{2n-21}\tag{76}
\]


Koefisien $a_{n}$ adalah fungsi polinomial dari $1/T$ dengan hingga lima suku masing-masing, sehingga totalnya 32 parameter yang bergantung pada suhu. Bentuk MBWR19 maupun MBWR32 menghasilkan densitas, entalpi, entropi, dan batas fase dengan akurasi yang mendekati eksperimen untuk komponen murni.

##### Properti Turunan

Semua properti termodinamika diturunkan secara analitik dari Persamaan [75](#eq:mbwr19)–[76](#eq:mbwr32) melalui identitas termodinamika standar. Energi Helmholtz residual diperoleh dengan integrasi:


\[
\frac{A^{\mathrm{res}}}{RT}
  = \int_{\infty}^{\rho} \frac{P/(\rho RT) - 1}{\rho}\,\mathrm{d}\rho
\]


#### Persamaan Keadaan Multiparameter NIST (NIST-MEOS) {#sec:nistmeos}

##### Ikhtisar {#ikhtisar-94}

Persamaan keadaan multiparameter NIST, yang dikembangkan terutama oleh Span, Lemmon, Wagner, dan rekan-rekannya , merepresentasikan akurasi termodinamika fluida murni yang paling mutakhir. Persamaan ini dirumuskan sebagai fungsi eksplisit dari energi Helmholtz tereduksi $\alpha(\delta,\tau)$:


<a id="eq:meos_alpha"></a>

\[
\frac{A(\rho,T)}{RT} = \alpha(\delta,\tau)
    = \alpha^{\mathrm{o}}(\delta,\tau) + \alpha^{\mathrm{r}}(\delta,\tau)\tag{77}
\]


dengan $\delta = \rho/\rho_{\mathrm{c}}$ dan $\tau = T_{\mathrm{c}}/T$ adalah densitas tereduksi dan kebalikan suhu tereduksi.

##### Bagian Gas Ideal

Kontribusi Helmholtz gas ideal adalah :


<a id="eq:meos_ideal"></a>

\[
\alpha^{\mathrm{o}}(\delta,\tau)
  = \ln\delta + a_{1} + a_{2}\tau + a_{3}\ln\tau
  + \sum_{k=4}^{K} a_{k}\ln\!\left[1 - \exp(-\vartheta_{k}\tau)\right]\tag{78}
\]


Suku logaritmik merepresentasikan osilator kuantum (Einstein) yang sesuai dengan mode vibrasi molekul.

##### Bagian Residual

Energi Helmholtz residual adalah fungsional multisuku dengan bentuk:


<a id="eq:meos_residual"></a>

\[
\alpha^{\mathrm{r}}(\delta,\tau)
  = \sum_{k=1}^{K_{1}} n_{k}\,\delta^{d_{k}}\,\tau^{t_{k}}
  + \sum_{k=K_{1}+1}^{K_{2}} n_{k}\,\delta^{d_{k}}\,\tau^{t_{k}}
    \exp(-\delta^{c_{k}})
  + \sum_{k=K_{2}+1}^{K_{3}} n_{k}\,\delta^{d_{k}}\,\tau^{t_{k}}
    \exp\!\left[-\eta_{k}(\delta-\varepsilon_{k})^{2}-\beta_{k}(\tau-\gamma_{k})^{2}\right]\tag{79}
\]


Kelompok ketiga suku Gaussian (suku “bank”) dipakai untuk merepresentasikan daerah dekat kritis .

##### Properti Termodinamika dari Turunan Helmholtz

Semua properti kesetimbangan diperoleh dari turunan parsial $\alpha$. Beberapa hubungan utama adalah:


\[
Z = \frac{Pv}{RT} = 1 + \delta\,\alpha^{\mathrm{r}}_{\delta}
\]




\[
\frac{H - H^{\mathrm{ig}}}{RT}
  = \tau\!\left(\alpha^{\mathrm{o}}_{\tau} + \alpha^{\mathrm{r}}_{\tau}\right)
    + \delta\,\alpha^{\mathrm{r}}_{\delta} + 1
    - \frac{H^{\mathrm{ig}}}{RT}
  \quad\text{(simplified form)}
\]




\[
\frac{S - S^{\mathrm{ig}}}{R}
  = \tau\!\left(\alpha^{\mathrm{o}}_{\tau} + \alpha^{\mathrm{r}}_{\tau}\right)
    - \alpha^{\mathrm{o}} - \alpha^{\mathrm{r}}
  \quad\text{(simplified form)}
\]


dengan subskrip menyatakan turunan parsial: $\alpha^{\mathrm{r}}_{\delta} = (\partial\alpha^{\mathrm{r}}/\partial\delta)_{\tau}$, dan seterusnya.

##### Akurasi dan Cakupan Komponen

Persamaan NIST-MEOS tersedia untuk lebih dari 200 fluida dalam basis data ThermoPack, termasuk refrigeran, hidrokarbon, fluida kriogenik, dan gas umum. Untuk fluida acuan seperti air (IAPWS-IF97 ), karbon dioksida , dan nitrogen , persamaan ini berlaku pada seluruh rentang fluida dari titik tripel hingga beberapa kali suhu kritis, dengan ketidakpastian densitas biasanya di bawah 0.1% dan kecepatan suara di bawah 0.02%.

#### Backend ThermoPack dan Fitur Komputasi Umum {#sec:thermopack_backend}

Semua paket properti pada bagian ini memakai pustaka sumber terbuka ThermoPack  sebagai backend komputasi, yang diakses dari DWSIM melalui lapisan interoperabilitas Python .NET. Fitur umumnya meliputi:

- **Fugasitas dan kesetimbangan fase.** Koefisien fugasitas $\ln\hat\phi_{i}$ diperoleh secara analitik dari turunan energi Helmholtz atau turunan eksplisit tekanan yang bersangkutan.

- **Properti kalorik.** Deviasi entalpi dan entropi dari acuan gas ideal dihitung secara analitik dengan identitas termodinamika standar.

- **Koreksi Poynting.** Volume molar parsial untuk fase terkondensasi dipakai untuk menerapkan koreksi tekanan Poynting pada fugasitas cairan.

- **Kapasitas panas.** $C_{p}$ dan $C_{v}$ dievaluasi melalui turunan residual analitik yang dilengkapi dengan polinomial gas ideal atau korelasi NASA.

- **Properti transport.** Viskositas, konduktivitas termal, dan tegangan permukaan disediakan oleh korelasi Lee–Kesler dan korelasi bawaan lain dalam kerangka properti transport standar DWSIM.

