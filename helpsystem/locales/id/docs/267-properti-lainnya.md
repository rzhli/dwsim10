# Properti Lainnya

#### Titik Kritis Sejati

Kriteria Gibbs untuk titik kritis sejati suatu campuran dengan $n$ komponen dapat dinyatakan dalam berbagai bentuk, tetapi bentuk yang paling praktis ketika menggunakan persamaan keadaan kubik eksplisit tekanan adalah



<a id="eq:PC1"></a>

\[
L=\left|\begin{array}{cccc}
A_{11} & A_{12} & \ldots & A_{1n}\\
A_{21} & A_{22}\\
\vdots\\
A_{n1} & \ldots & \ldots & A_{nn}
\end{array}\right|=0\tag{1}
\]




<a id="eq:PC2"></a>

\[
M=\left|\begin{array}{cccc}
A_{11} & A_{12} & \ldots & A_{1n}\\
A_{21} & A_{22}\\
\vdots\\
A_{n-1,1} & \ldots & \ldots & A_{n-1,n}\\
\frac{\partial L}{\partial n_{1}} & \ldots & \ldots & \frac{\partial L}{\partial n_{n}}
\end{array}\right|=0,\tag{2}
\]


dengan



\[
A_{12}=\left(\frac{\partial^{2}A}{\partial n_{1}\partial n_{2}}\right)_{T,V}
\]


Semua suku $A$ dalam persamaan [1](#eq:PC1) dan [2](#eq:PC2) adalah turunan kedua energi Helmholtz total $\underline{A}$ terhadap mol pada $T$ dan $V$ konstan. Determinan yang dinyatakan oleh [1](#eq:PC1) dan [2](#eq:PC2) diselesaikan secara simultan untuk volume dan suhu kritis. Tekanan kritis kemudian dicari dengan menggunakan EOS asli.

DWSIM menggunakan metode yang dijelaskan oleh Heidemann dan Khalil untuk menghitung titik kritis sejati dengan persamaan keadaan *Peng-Robinson* dan *Soave-Redlich-Kwong*.

#### Tabel Pencarian Selubung Fasa

DWSIM dapat menghitung selubung fasa suatu aliran material terlebih dahulu dan menyimpannya sebagai tabel pencarian. Tabel ini digunakan untuk dua tujuan: identifikasi wilayah fasa yang cepat dan perkiraan awal suhu untuk perhitungan flash berbasis entalpi dan entropi.

###### Identifikasi Wilayah Fasa

Untuk titik kueri $(T,P)$ , tabel pencarian menentukan wilayah fasa dengan algoritma berikut:

1.  Jika data Kesetimbangan Padat-Cair tersedia, interpolasikan suhu solidus $T_{\mathrm{sol}}(P)$ dari kurva SLE. Jika $T<T_{\mathrm{sol}}$ , titik tersebut berada di wilayah Padat. Jika kurva likuidus juga ada dan $T_{\mathrm{sol}}\leq T\leq T_{\mathrm{liq}}$ , titik tersebut berada di wilayah Padat+Cair.

2.  Poligon tertutup dibentuk dengan menggabungkan kurva titik gelembung (diurutkan menurut tekanan naik) dengan kurva titik embun (dibalik). Uji titik-dalam-poligon dengan ray-casting menentukan apakah $(T,P)$ berada di dalam wilayah Kesetimbangan Uap-Cair.

3.  Untuk tekanan di atas tekanan kritis $P_{c}$ , garis Widom rata-rata diinterpolasi pada tekanan kueri. Jika $T\leq T_{\mathrm{Widom}}(P)$ , fluida diklasifikasikan seperti cairan; jika tidak, seperti uap.

4.  Di luar selubung VLE pada tekanan subkritis: jika $T\leq T_{c}$ , fasanya Cair; jika tidak, fasanya Uap.

###### Perkiraan Awal Flash

Tabel pencarian menyimpan nilai entalpi $H$ dan entropi $S$ sepanjang kurva titik gelembung dan titik embun. Untuk perhitungan flash Tekanan-Entalpi (PH) dan Tekanan-Entropi (PS), DWSIM menginterpolasi sepanjang kurva ini untuk memberikan perkiraan awal suhu $T_{0}$ yang menggantikan nilai bawaan yang diteruskan ke solver iteratif.

Untuk flash PH pada $(P,H)$ yang ditentukan:

- Kurva titik gelembung dan titik embun ditelusuri untuk mencari segmen tempat entalpi yang ditentukan berada di antara dua nilai pada tekanan tersebut.

- Jika titik berada di antara entalpi titik gelembung $H_{\mathrm{bub}}(P)$ dan entalpi titik embun $H_{\mathrm{dew}}(P)$ , suhu diperkirakan dengan interpolasi linear:



\[
T_{0}=T_{\mathrm{bub}}+\frac{H-H_{\mathrm{bub}}}{H_{\mathrm{dew}}-H_{\mathrm{bub}}}\left(T_{\mathrm{dew}}-T_{\mathrm{bub}}\right)
\]


- Jika titik berada di luar wilayah dua fasa, suhu pada batas terdekat (titik gelembung atau titik embun) digunakan sebagai perkiraan awal.

Prosedur yang sama berlaku untuk flash PS dengan nilai entropi. Perkiraan ini memperbaiki konvergensi secara signifikan di wilayah superkritis dan mendekati kritis, tempat tebakan awal bawaan sering kali jauh dari solusi.

###### Konfigurasi

Tabel pencarian dikendalikan oleh dua properti aliran material:

- **GeneratePhaseEnvelopeLookup** (Boolean, bawaan False) - mengaktifkan atau menonaktifkan pembuatan tabel pencarian. Jika diaktifkan, tabel dibuat secara sinkron sebelum setiap perhitungan kesetimbangan.

- **PhaseEnvelopeLookupMode** - memilih antara *WidomOnly* (kurva titik gelembung, titik embun, dan Widom) dan *FullEnvelope* (ditambah kurva Kesetimbangan Padat-Cair).

Tabel disimpan bersama aliran material ketika simulasi disimpan, sehingga tidak perlu dihitung ulang saat dimuat kembali. Pemeriksaan validasi komposisi memastikan bahwa tabel yang tersimpan hanya digunakan kembali jika komposisi aliran tidak berubah.

#### Properti Aliran Dingin Minyak Bumi

##### Indeks Bias

###### Prosedur API 2B5.1 {#prosedur-api-2b5.1-.unnumbered}



\[
\begin{eqnarray}
I & = & 0.02266\exp(0.0003905\times(1.8MeABP)+2.468SG-0.0005704(1.8MeABP)\times SG)\times \\
 &  & \times(1.8MeABP)^{0.0572}SG^{-0.72}
\end{eqnarray}
\]




\[
r=\left(\frac{1+2I}{1-I}\right)^{1/2}
\]


\
dengan







$r$ Indeks bias

$SG$ Berat jenis

$MeABP$ Titik didih rerata rata-rata (K)



##### Titik Nyala

###### Prosedur API 2B7.1 {#prosedur-api-2b7.1-.unnumbered}



\[
PF=\left\{ \left[0.69\times((t_{10ASTM}-273.15)\times9/5+32)-118.2\right]-32\right\} \times5/9+273.15
\]


\
dengan







$PF$ Titik nyala (K)

$t_{10ASTM}$ Suhu 10% teruapkan menurut ASTM D93 (K)



##### Titik Tuang

###### Prosedur API 2B8.1 {#prosedur-api-2b8.1-.unnumbered}



\[
PFL=\left[753+136(1-\exp(-0.15v_{100}))-572SG+0.0512v_{100}+0.139(1.8MeABP)\right]/1.8
\]


\
dengan







$PFL$ Titik tuang (K)

$v_{100}$ Viskositas pada 100 °F (cSt)



##### Titik Beku

###### Prosedur API 2B11.1 {#prosedur-api-2b11.1-.unnumbered}



\[
PC=-2390.42+1826SG+122.49K-0.135\times1.8\times MeABP
\]


dengan







$PC$ Titik beku (K)

$K$ Faktor karakterisasi API (API)



##### Titik Kabut

###### Prosedur API 2B12.1 {#prosedur-api-2b12.1-.unnumbered}



\[
PN=\left[10^{(-7.41+5.49\log(1.8MeABP)-0.712\times(1.8MeABP)^{0.315}-0.133SG)}\right]/1.8
\]


dengan







$PN$ Titik kabut (K)



##### Indeks Setana

###### Prosedur API 2B13.1 {#prosedur-api-2b13.1-.unnumbered}



\[
\begin{eqnarray}
IC & = & 415.26-7.673API+0.186\times(1.8MeABP-458.67)+3.503API\times \\
 &  & \times\log(1.8MeABP-458.67)-193.816\times\log(1.8MeABP-458.67)
\end{eqnarray}
\]


dengan







$IC$ Indeks setana

$API$ Derajat API minyak



#### Kurva Distilasi dan Properti Produk Minyak Bumi {#sec:distillation-curves}

Utilitas Kurva Distilasi melaporkan kurva distilasi aliran material apa pun (senyawa nyata, pseudokomponen, atau keduanya) beserta properti produk yang diperlukan untuk pemeriksaan kolam produk: titik nyala, densitas, viskositas, titik aliran dingin, dan indeks setana. Utilitas ini dimaksudkan untuk produk menara minyak mentah dan vakum, ketika setiap potongan harus diperiksa terhadap kolam tujuannya (nafta, bahan bakar jet, diesel, gas oil).

###### Lokasi

Pada antarmuka Windows, buka dari **Utilitas \> Kurva Distilasi** atau lampirkan ke aliran melalui **Utilitas \> Tambah Utilitas** (Aliran Material, Kurva Distilasi). Pada antarmuka lintas platform, gunakan **Utilitas \> Kurva Distilasi...** atau tab Utilitas pada editor aliran. Jendela ini memiliki masukan di sebelah kiri serta kurva (plot dan tabel) dan properti produk di sebelah kanan; **Salin data** menempatkan tabel di clipboard.

###### Pengaturan

- **Hanya fase cair** (*Liquid phase only*): menghitung kurva fase cair aliran, bukan seluruh aliran.

- **Basis TBP** (*TBP basis*): persen volume cair (bawaan), massa, atau mol yang terdistilasi untuk kurva TBP. Kurva D86, D1160, dan EFV selalu dalam volume cair dan kurva D2887 dalam massa, sebagaimana didefinisikan oleh metode ujinya.

- **Persen terdistilasi** (*Percents distilled*): titik yang dilaporkan, dipisahkan koma, dari 0 (titik didih awal) sampai 100 (titik didih akhir). Nilai bawaannya adalah 0, 5, 10, 30, 50, 70, 90, 95, dan 100.

- **Tekanan D1160** (*D1160 pressure*): tekanan kurva D1160 (10 mmHg secara bawaan).

- **Tekanan dan metode EFV** (*EFV pressure and method*): tekanan kurva penguapan flash kesetimbangan, dan apakah kurva itu berasal dari perhitungan flash atau dari korelasi Riazi-Daubert.

##### Kurva TBP dari Komposisi Aliran

Kurva titik didih sebenarnya dibangun dari senyawa itu sendiri. Senyawa diurutkan menurut titik didih normal $T_{b,i}$; setiap senyawa menempati porsinya dari aliran pada basis yang dipilih, dan mendidih pada titik didih normalnya di tengah porsi tersebut. Pada basis volume cair, porsi senyawa $i$ adalah


\[
v_{i}=\frac{x_{i}M_{i}/\rho_{i}^{60}}{\sum_{k}x_{k}M_{k}/\rho_{k}^{60}}
\]


dengan $\rho_{i}^{60}$ adalah densitas cair standar senyawa pada 60°F (dari gravitasi jenisnya untuk pseudokomponen). Dengan fraksi kumulatif $V_{i}=\sum_{k\le i}v_{k}$, senyawa $i$ memberikan titik $\left(100\,(V_{i}-v_{i}/2),\;T_{b,i}\right)$, dan kurva melewati titik-titik ini dengan interpolasi kubik monoton (Fritsch-Carlson), diekstrapolasi secara linear ke 0 dan 100 %. Senyawa jejak yang jatuh pada persen yang sama digabung menjadi satu titik. Senyawa yang porsinya jauh lebih kecil daripada tetangganya dapat menentukan ujung kurva sendirian: kurva akan berjalan dari titik tetangga ke titik didih jejak itu melintasi setengah porsi tetangga, dan senyawa berat pada fraksi mol $10^{-15}$ akan menggeser titik 95 % beberapa derajat. Bergerak ke luar dari senyawa dengan porsi terbesar, titik yang setengah porsinya $h_{i}$ kurang dari sepersepuluh setengah porsi $h_{a}$ tetangga di sisi dalamnya ditarik ke arah suhu $T_{ref}$ dari garis lurus melalui kedua titik di sebelah dalamnya,


\[
T_{i}=T_{ref}+\left(\frac{h_{i}}{0.1\,h_{a}}\right)^{2}\left(T_{b,i}-T_{ref}\right)
\]


sehingga jejak meninggalkan kurva ketika menghilang dari aliran, dan titik kurva yang dipakai sebagai spesifikasi sekunder kolom berubah secara mulus terhadap variabel kolom. Aliran yang dipotong dari assay dengan beberapa pseudokomponen mengembalikan kurva TBP assay tersebut; aliran dengan sedikit senyawa menghasilkan kurva yang kasar.

##### ASTM D86

Kurva D86 diperoleh dari kurva TBP dengan prosedur API 3A1.1 secara terbalik. Titik 50 % dihubungkan oleh


\[
T_{50}^{TBP}=0.87180\,\left(T_{50}^{D86}\right)^{1.0258}
\]


(suhu dalam °F), dan setiap segmen kurva oleh $\Delta T^{TBP}=A\,\left(\Delta T^{D86}\right)^{B}$, dengan koefisien pada Tabel [1](#tab:d86-tbp). Membalik hukum pangkat memberikan segmen D86. Prosedur ini berakhir pada 95 %: segmen terakhirnya adalah 90–95 %, sehingga prosedur diterapkan pada titik TBP 95 %, dan kurva D86 di atas 95 % diekstrapolasi dengan kemiringan segmen itu. Korelasi EFV Riazi-Daubert, yang bekerja pada titik D86 hingga 100 %, memakai titik akhir hasil ekstrapolasi. Segmen D86 tidak pernah lebih lebar daripada segmen TBP-nya: di luar batas itu, hukum pangkat terbalik menjadi tidak terkendali (beberapa fraksi ringan pada aliran samping menempatkan titik didih awal TBP jauh di bawah titik 10 %-nya), sehingga setiap segmen D86 dibatasi pada segmen TBP asalnya.



<a id="tab:d86-tbp"></a>



| Segmen (vol %) |  $A$  |  $B$  |
|:---------------|:-------:|:-------:|
| 95–90          | 0.11798 | 1.6606  |
| 90–70          | 3.0419  | 0.75497 |
| 70–50          | 2.5282  | 0.82002 |
| 50–30          | 3.0305  | 0.80076 |
| 30–10          | 4.9004  | 0.71644 |
| 10–0           | 7.4012  | 0.60244 |

Tabel 1: Koefisien prosedur API 3A1.1



##### ASTM D2887 (Distilasi Simulasi)

Kurva D2887 (persen massa) diperoleh dari kurva TBP dengan prosedur API 3A3.1 secara terbalik: titik 50 % sama, dan setiap segmen mengikuti $\Delta T^{TBP}=C\,\left(\Delta T^{SD}\right)^{D}$ dengan koefisien pada Tabel [2](#tab:sd-tbp).



<a id="tab:sd-tbp"></a>



| Segmen (%) |  $C$   | $D$  |
|:-----------|:--------:|:------:|
| 100–95     | 0.02172  | 1.9733 |
| 95–90      | 0.97476  | 0.8723 |
| 90–70      | 0.31531  | 1.2938 |
| 70–50      | 0.19861  | 1.3975 |
| 50–30      | 0.05342  | 1.6988 |
| 30–10      | 0.011903 | 2.0253 |
| 10–5       | 0.15779  | 1.4296 |

Tabel 2: Koefisien prosedur API 3A3.1



##### ASTM D1160

Kurva D1160 adalah distilasi vakum. Kurva TBP terlebih dahulu dibawa ke 10 mmHg dengan relasi tekanan uap Maxwell-Bonnell (prosedur API 5A1.19), dan kurva D1160 pada 10 mmHg diperoleh dari relasi Edmister-Okamoto pada gambar API 3A2.1: titik 50 % sama, segmen di atas 50 % sama, dan segmen di bawah 50 % mengikuti kurva terdigitalkan pada gambar tersebut. Tekanan selain 10 mmHg dicapai kembali melalui Maxwell-Bonnell.

##### Penguapan Flash Kesetimbangan (EFV)

Dua metode ditawarkan:

- **Flash:** setiap titik EFV adalah suhu ketika uap memuat porsi tertentu dari volume cair standar aliran, pada tekanan EFV. Suhu dicari di antara titik gelembung dan titik embun dengan metode Illinois, dengan perhitungan flash paket properti pada setiap langkah.

- **Korelasi Riazi-Daubert:** setiap titik EFV berasal dari titik D86 pada persen yang sama dan gravitasi jenis ,


\[
T^{EFV}=a\,\left(T^{D86}\right)^{b}SG^{c}
\]


  dengan suhu dalam K dan koefisien persamaan 3.16 Riazi untuk setiap persen.

##### Properti Produk

###### Gravitasi jenis, gravitasi API, dan K Watson

Gravitasi jenis adalah massa aliran dibagi volume cair standarnya pada 60°F, relatif terhadap air. Titik didih rata-rata rerata (MeABP) adalah rata-rata titik didih rata-rata molal dan kubik, dan faktor karakterisasi Watson adalah $K_{W}=(1.8\,\mathrm{MeABP})^{1/3}/SG$.

###### Densitas dan viskositas kinematik

Densitas pada 15°C dijangkarkan pada densitas cair standar senyawa (gravitasi jenisnya, yang diukur oleh assay); paket properti hanya memberikan perubahan densitas terhadap suhu. Untuk suhu $T$ apa pun,


\[
\rho(T)=SG\,\rho_{w}^{60}\,\frac{\rho_{PP}(T)}{\rho_{PP}(60\,\text{\textdegree F})}
\]


Hal ini menjaga densitas potongan berat tetap benar, ketika densitas cair persamaan keadaan kubik jauh meleset. Densitas pada 15 dan 20°C serta viskositas kinematik pada 40 dan 100°C (viskositas dinamis paket properti dibagi densitas ini) dilaporkan.

###### Titik nyala

Prosedur API 2B7.1, dari titik 10 % D86 (°F): cawan tertutup $FP=0.69\,T_{10}^{D86}-118.2$, cawan terbuka $FP=0.68\,T_{10}^{D86}-109.6$.

###### Indeks setana

Dua nilai diberikan: indeks prosedur API 2B13.1 dari gravitasi API dan MeABP, dan indeks setana terhitung ASTM D4737 (prosedur A) dari titik 10, 50, dan 90 % D86 (°C) dan densitas pada 15°C (g/mL):


\[
\begin{eqnarray}
CCI & = & 45.2+0.0892\,T_{10N}+(0.131+0.901B)\,T_{50N}+(0.0523-0.420B)\,T_{90N}\\
 &  & +0.00049\,(T_{10N}^{2}-T_{90N}^{2})+107B+60B^{2}
\end{eqnarray}
\]


dengan $T_{10N}=T_{10}-215$, $T_{50N}=T_{50}-260$, $T_{90N}=T_{90}-310$, $B=\exp(-3.5\,(\rho_{15}-0.85))-1$.

###### Properti lain

Titik anilin (API 2B9.1), titik asap (API 2B10.1), indeks bias, titik tuang, titik kabut, titik beku, dan tekanan uap Reid memakai korelasi utilitas Properti Aliran Dingin Minyak Bumi, yang diberi masukan kurva D86 dan gravitasi jenis yang dihitung di sini. Titik tuang dibiarkan kosong ketika viskositas kinematik pada 100°F berada di luar rentang tempat korelasi disesuaikan (hingga sekitar 1000 cSt). Kandungan sulfur adalah sulfur terbobot massa dari senyawa yang membawanya.

##### Menggunakan Hasil

Setiap titik kurva dan properti pada utilitas yang terlampir menjadi properti aliran tempat utilitas itu dilampirkan, dengan nama seperti pada tabel utilitas: misalnya `D86 95%`, `TBP 10%`, `EFV 50%`, atau `Flash Point (Closed Cup)`. Properti ini dapat dibaca dari spreadsheet, divariasikan dalam studi sensitivitas, dipakai oleh Adjust, dan dipakai sebagai spesifikasi sekunder kolom distilasi rigorus (Bagian [Spesifikasi Sekunder](23-operasi-unit.md#sec:column-secondary-specs)). Utilitas menghitung ulang setiap kali alirannya berubah, dan pengaturannya disimpan bersama simulasi.

##### Validasi

Konversi ini mereproduksi contoh perhitungan pada API Technical Data Book: prosedur 3A1.1 (titik D86 10/30/50/70/90 % sebesar 350, 380, 404, 433, dan 469°F memberikan TBP 316.6, 372.6, 411.2, 451.2, dan 496.7°F, dan sebaliknya), 3A2.1 (D1160 ke TBP pada 10 mmHg), dan 3A3.1 (distilasi simulasi ke TBP); korelasi EFV Riazi-Daubert mereproduksi contoh 3.2 Riazi, dan korelasi produk mereproduksi contoh pada prosedur 2B7.1, 2B9.1, 2B10.1, dan 2B13.1. Aliran yang dibangun dari pseudokomponen yang dipotong dari kurva TBP yang diketahui mengembalikan kurva tersebut.

##### Keterbatasan

- Kurva berasal dari senyawa dan titik didih normalnya: aliran dengan sedikit senyawa menghasilkan kurva yang kasar.

- Konversi D86, D1160, dan D2887 adalah konversi API Technical Data Book, dengan akurasinya (beberapa °F pada kurva yang mulus). Titik di luar rentang suatu metode uji, seperti titik D86 berat pada residu atmosferik, adalah hasil ekstrapolasi.

- Korelasi properti produk disesuaikan pada fraksi minyak bumi; untuk aliran senyawa nyata yang jauh dari kelas tersebut, korelasi ini hanya bersifat indikatif.

#### Parameter Chao-Seader

Parameter Chao-Seader yang diperlukan oleh model CS/GS adalah Faktor Asentrik Termodifikasi, Parameter Kelarutan, dan Volume Molar Cairan. Jika tidak ada, Faktor Asentrik Termodifikasi diambil sama dengan faktor asentrik normal, baik yang dibaca dari basis data maupun yang dihitung dengan metode yang dijelaskan sebelumnya dalam dokumen ini. Parameter Kelarutan diberikan oleh



\[
\delta=\left(\frac{\Delta H_{v}-RT}{V_{L}}\right)^{1/2}
\]


dengan







$\Delta H_{v}$ Kalor penguapan molar

$V_{L}$ Volume molar cairan pada 20 °C



