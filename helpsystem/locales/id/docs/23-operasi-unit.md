# Operasi Unit

#### **Mixer**

##### Ikhtisar

Mixer adalah operasi unit yang menggabungkan dua aliran material atau lebih menjadi satu aliran keluaran. Mixer melakukan neraca massa dan energi yang rigorous pada semua umpan yang terhubung, dengan menghitung komposisi, suhu, tekanan, dan entalpi keluaran dari prinsip dasar. Mixer adalah unit pasif. Mixer tidak menambahkan kerja poros, panas, atau tekanan, dan memodelkan titik pencampuran adiabatik yang ideal.

##### Koneksi

Mixer menerima hingga enam masukan aliran material dan menghasilkan tepat satu keluaran aliran material. Setidaknya satu masukan dan keluarannya harus terhubung agar perhitungan dapat dilanjutkan.

| **Port**    | **Arah** | **Tipe** | **Deskripsi**            |
|:------------|:---------|:---------|:-------------------------|
| Masukan 1–6 | Masukan  | Material | Hingga enam aliran umpan |
| Keluaran    | Keluaran | Material | Aliran campuran gabungan |

Koneksi Mixer

##### Perhitungan

Mixer menyelesaikan neraca berikut pada semua $N$ aliran masukan yang terhubung, yang diindeks oleh $k$ .

###### Laju alir massa total: {#laju-alir-massa-total-.unnumbered}



\[
\dot{m}_{\text{out}}=\sum_{k=1}^{N}\dot{m}_{k}
\]


###### Fraksi massa komponen (aturan pencampuran berdasarkan massa): {#fraksi-massa-komponen-aturan-pencampuran-berdasarkan-massa-.unnumbered}



\[
w_{i,\text{out}}=\frac{{\displaystyle \sum_{k=1}^{N}\dot{m}_{k}\,w_{i,k}}}{\dot{m}_{\text{out}}}
\]


dengan $w_{i,k}$ adalah fraksi massa komponen $i$ pada aliran $k$ .

###### Entalpi spesifik (neraca energi, adiabatik): {#entalpi-spesifik-neraca-energi-adiabatik-.unnumbered}



\[
h_{\text{out}}=\frac{{\displaystyle \sum_{k=1}^{N}\dot{m}_{k}\,h_{k}}}{\dot{m}_{\text{out}}}
\]


##### Tekanan keluaran (dapat dikonfigurasi pengguna)

Suhu keluaran dan keadaan fasa tidak ditetapkan secara langsung. Aliran keluaran dikirim ke perhitungan flash pada $(P_{\text{out}},h_{\text{out}})$ hasil perhitungan, dan paket properti termodinamika menentukan suhu dan fraksi fasa.

Ketika hanya satu aliran masukan yang membawa laju alir bukan nol, keluaran ditetapkan langsung dari aliran tersebut tanpa flash pencampuran, sehingga meningkatkan efisiensi komputasi.

##### Mode Perhitungan Tekanan

Karena aliran masukan dapat tiba pada tekanan yang berbeda, pengguna harus memilih bagaimana tekanan keluaran ditentukan:

| **Mode** | **Deskripsi** |
|:---|:---|
| Minimum (default) | Tekanan keluaran sama dengan tekanan terendah di antara semua aliran masukan yang terhubung. Ini adalah pilihan konservatif secara fisik, karena merepresentasikan tingkat tekanan tempat semua aliran dapat hidup berdampingan tanpa aliran balik. |
| Maksimum | Tekanan keluaran sama dengan tekanan tertinggi di antara semua aliran masukan. Berguna ketika memodelkan titik pencampuran di hilir check valve, tempat aliran bertekanan tertinggi menentukan tekanan sistem. |
| Rata-rata | Tekanan keluaran adalah rata-rata aritmetika semua tekanan masukan. Cocok sebagai pendekatan ketika tekanan masukan berdekatan satu sama lain. |

Mode Perhitungan Tekanan Mixer

##### Mode Dinamis

Mixer mendukung simulasi dinamis. Pada mode dinamis, tekanan keluaran dirambatkan kembali ke semua aliran masukan (bukan diturunkan dari aliran tersebut), sehingga peralatan hulu menentukan tekanan. Neraca massa dan energi tetap identik dengan keadaan tunak.

#### **Splitter**

##### Ikhtisar

Splitter membagi satu aliran material menjadi dua atau tiga aliran keluaran. Semua keluaran memiliki suhu, tekanan, komposisi, dan entalpi spesifik yang sama dengan masukan. Splitter tidak melakukan pemisahan fasa, pertukaran panas, atau perubahan komposisi. Splitter adalah perangkat distribusi aliran yang murni mekanis, serupa dengan tee pipa atau manifold.

##### Koneksi

Splitter memiliki satu masukan aliran material dan hingga tiga keluaran aliran material. Port keluaran harus dihubungkan secara berurutan: port 2 tidak dapat digunakan kecuali port 1 sudah terhubung, dan port 3 tidak dapat digunakan kecuali port 2 sudah terhubung.

| **Port**   | **Arah** | **Tipe** | **Deskripsi**                   |
|:-----------|:---------|:---------|:--------------------------------|
| Masukan    | Masukan  | Material | Satu aliran umpan               |
| Keluaran 1 | Keluaran | Material | Aliran produk pertama           |
| Keluaran 2 | Keluaran | Material | Aliran produk kedua (opsional)  |
| Keluaran 3 | Keluaran | Material | Aliran produk ketiga (opsional) |

Koneksi Splitter

##### Mode Operasi

Splitter mendukung tiga mode operasi yang mengendalikan cara laju alir keluaran ditentukan:

| **Mode** | **Deskripsi** |
|:---|:---|
| Rasio Pembagian (default) | Pengguna menentukan fraksi pembagian tanpa dimensi $\alpha_1, \alpha_2, \ldots$ untuk setiap keluaran. Jumlah fraksi harus sama dengan 1. Fraksi terakhir selalu dihitung secara otomatis sebagai tambahan dari fraksi lainnya. |
| Spesifikasi Laju Alir Massa Aliran | Pengguna menentukan laju alir massa (kg/s) untuk keluaran 1 dan (secara opsional) 2. Keluaran yang tersisa menerima sisa laju alir massa masukan. Laju alir yang ditentukan tidak boleh melebihi total laju alir massa masukan. |
| Spesifikasi Laju Alir Molar Aliran | Pengguna menentukan laju alir molar (kmol/s) untuk keluaran 1 dan (secara opsional) 2. Keluaran yang tersisa menerima sisa laju alir molar masukan. Laju alir yang ditentukan tidak boleh melebihi total laju alir molar masukan. |

Mode Operasi Splitter

##### Perhitungan

###### Mode Rasio Pembagian: laju alir massa keluaran {#mode-rasio-pembagian-laju-alir-massa-keluaran-.unnumbered}



\[
\dot{m}_{i}=\alpha_{i}\,\dot{m}_{\text{in}},\qquad\sum_{i=1}^{n}\alpha_{i}=1
\]


Fraksi pembagian terakhir selalu dihitung sebagai tambahan:



\[
\alpha_{n}=1-\sum_{i=1}^{n-1}\alpha_{i}
\]


###### Mode Spesifikasi Laju Alir Massa Aliran: {#mode-spesifikasi-laju-alir-massa-aliran-.unnumbered}



\[
\begin{align}
\dot{m}_{1} & =\dot{m}_{\text{spec},1}\\
\dot{m}_{2} & =\dot{m}_{\text{spec},2}\quad\text{(if three outlets)}\\
\dot{m}_{n} & =\dot{m}_{\text{in}}-\sum_{i=1}^{n-1}\dot{m}_{\text{spec},i}
\end{align}
\]


dengan batasan $\dot{m}{\text{spec},1}+\dot{m}{\text{spec},2}\leq\dot{m}_{\text{in}}$ .

###### Mode Spesifikasi Laju Alir Molar Aliran {#mode-spesifikasi-laju-alir-molar-aliran-.unnumbered}

Strukturnya identik dengan spesifikasi laju alir massa, diterapkan pada laju alir molar $\dot{n}_{i}$ .

###### Perambatan properti {#perambatan-properti-.unnumbered}

Untuk setiap keluaran $i$ , apa pun modenya:



\[
T_{i}=T_{\text{in}},\quad P_{i}=P_{\text{in}},\quad h_{i}=h_{\text{in}},\quad x_{c,i}=x_{c,\text{in}}\;\forall c
\]


Tidak ada perhitungan flash yang dilakukan pada aliran keluaran: aliran tersebut mewarisi keadaan fasa dan komposisi masukan secara identik.

##### Spesifikasi Fraksi Pembagian

| **Properti** | **Akses** | **Deskripsi** |
|:---|:---|:---|
| $\alpha_1$ (SR1) | Baca/Tulis | Fraksi pembagian untuk Keluaran 1 |
| $\alpha_2$ (SR2) | Baca/Tulis | Fraksi pembagian untuk Keluaran 2 (hanya pada mode tiga keluaran) |
| $\alpha_3$ (SR3) | Hanya baca | Tambahan yang dihitung otomatis: $1 - \alpha_1 - \alpha_2$ |

Properti Fraksi Pembagian

##### Mode Dinamis

Splitter mendukung simulasi dinamis. Pada mode dinamis, laju alir masukan dihitung balik sebagai jumlah semua laju alir keluaran, sehingga spesifikasi tekanan hilir dapat menentukan pembagian. Komposisi dan properti termal tetap merambat dari masukan ke semua keluaran tanpa perubahan.

##### Batasan dan Validasi

Port keluaran harus dihubungkan secara berurutan.

Pada mode Rasio Pembagian, semua fraksi harus berada dalam $[0,1]$ dan berjumlah 1.

Pada mode spesifikasi laju alir massa atau mol, jumlah laju alir keluaran yang ditentukan tidak boleh melebihi total laju alir masukan; simulasi menghasilkan galat jika batasan ini dilanggar.

#### **Bejana Pemisah**

##### Ikhtisar

Bejana Pemisah (*Separator Vessel*), yang juga dikenal sebagai Flash Drum, adalah operasi unit yang memisahkan aliran umpan campuran menjadi fasa uap dan cair berdasarkan kesetimbangan termodinamika. Alat ini merupakan salah satu peralatan yang paling umum digunakan dalam simulasi proses kimia, yang merepresentasikan bejana tempat penurunan tekanan atau penambahan/pengeluaran panas menyebabkan umpan menguap atau mengembun sebagian, sehingga fasa yang dihasilkan dapat dikumpulkan secara terpisah.

Di DWSIM, Bejana Pemisah menerima hingga enam aliran masukan material dan satu aliran energi (panas) opsional. Bejana ini menghasilkan hingga empat aliran keluaran material, satu untuk fasa uap, satu atau dua untuk fasa cair, dan satu keluaran tambahan, ditambah aliran keluaran energi opsional.

##### Mode Operasi

Bejana Pemisah mendukung dua mode pemisahan fasa:

- **Pemisahan Dua Fasa**: Bejana memisahkan umpan menjadi fasa uap dan satu fasa cair. Ini adalah mode standar untuk sebagian besar aplikasi flash drum.

- **Pemisahan Tiga Fasa:** Bejana memisahkan umpan menjadi fasa uap, fasa cair ringan, dan fasa cair berat. Mode ini digunakan ketika dua fasa cair yang tidak bercampur terbentuk (misalnya fasa air dan fasa organik). Cairan yang lebih ringan (densitas lebih rendah) diarahkan ke keluaran cair pertama, dan cairan yang lebih berat (densitas lebih tinggi) diarahkan ke keluaran cair kedua. Jika material fasa padat ada, material tersebut didistribusikan secara proporsional di antara keluaran cair berdasarkan rasio laju alir massa masing-masing.

##### Mode Perhitungan

Empat mode perhitungan tersedia, yang masing-masing menentukan bagaimana kondisi kesetimbangan flash ditetapkan:

- **Adiabatik:** Bejana beroperasi tanpa pertukaran panas dengan lingkungan. Ketika ada beberapa aliran masukan, aliran tersebut dicampur dan flash tekanan-entalpi (PH) dilakukan pada kondisi campuran. Untuk satu aliran masukan, kondisi keluaran sama dengan masukan tanpa perhitungan kesetimbangan tambahan.

- **Lama:** Pemisahan dilakukan pada suhu dan tekanan tertentu. Pengguna dapat menimpa suhu masukan, tekanan masukan, atau keduanya. Jika aliran energi terhubung, beban panasnya ditambahkan ke sistem sebelum perhitungan flash.

- **Isotermik (Pemanasan/Pendinginan)**: Sejumlah panas tertentu ditambahkan ke atau dikeluarkan dari sistem sambil mempertahankan suhu konstan. Bejana menyesuaikan tekanan operasinya untuk memenuhi neraca energi pada suhu yang diberikan.

- **Isobarik (Pemanasan/Pendinginan):** Sejumlah panas tertentu ditambahkan ke atau dikeluarkan dari sistem sambil mempertahankan tekanan konstan. Bejana menyesuaikan suhu operasinya untuk memenuhi neraca energi pada tekanan yang diberikan.

##### Penanganan Tekanan Masukan

Ketika beberapa aliran masukan terhubung, bejana harus menentukan satu tekanan operasi untuk perhitungan flash. Tiga opsi tersedia:

- **Minimum (default)**: Menggunakan tekanan terendah di antara semua aliran masukan yang terhubung.

- **Maksimum:** Menggunakan tekanan tertinggi di antara semua aliran masukan yang terhubung.

- **Rata-rata:** Menggunakan rata-rata aritmetika dari semua tekanan aliran masukan.

##### Perpindahan Panas dan Aliran Energi

Aliran energi masukan opsional dapat dihubungkan untuk memasok atau mengeluarkan panas dari bejana. Selain itu, tersedia opsi neraca panas rigorous, yang memperhitungkan perpindahan panas melalui dinding bejana, termasuk konduktivitas termal material dinding, lapisan isolasi, suhu lingkungan, dan secara opsional radiasi matahari. Ketika diaktifkan, neraca panas rigorous menghitung koefisien perpindahan panas internal dan eksternal serta menyesuaikan neraca energi bejana sesuai hasilnya.

##### Penentuan Ukuran Bejana

Bejana Pemisah menyertakan perhitungan penentuan ukuran bawaan untuk orientasi vertikal maupun horizontal. Rutin penentuan ukuran memperkirakan diameter dan panjang (atau tinggi) bejana berdasarkan kecepatan pelepasan uap, yang merupakan fungsi dari selisih densitas cair-uap. Parameter penentuan ukuran utama meliputi:

- **Rasio Dimensi:** Rasio panjang terhadap diameter (default: 3).

- **Faktor Surge:** Pengali ukuran berlebih yang diterapkan pada volume hasil perhitungan (default: 1.2).

- **Waktu Tinggal:** Waktu tinggal cairan yang diperlukan dalam detik (default: 5 s).

- **Ketebalan Dinding:** Ketebalan selubung bejana dalam meter (default: 0.01 m).

- **Material Dinding:** Opsinya meliputi Baja, Baja Karbon, Besi Tuang, Baja Tahan Karat, dan Tembaga Komersial.

- **Jenis Tutup:** Geometri tutup ujung bejana, seperti Elipsoidal (2:1), Hemisferis, atau Torisferis (ASME F&D).

Diameter nosel untuk masukan, keluaran uap, dan keluaran cair juga diperkirakan berdasarkan batasan kecepatan.

##### Mode Dinamis

Bejana Pemisah mendukung simulasi dinamis (bergantung waktu). Pada mode dinamis, bejana melacak holdup cairan dan uap di dalam bejana dari waktu ke waktu, dan level cairan berubah seiring variasi laju alir masukan dan keluaran. Parameter dinamis utama meliputi volume bejana, level cairan, tekanan operasi, dan batasan tekanan minimum. Isi bejana dapat diinisialisasi dari aliran masukan atau diatur ulang menjadi kosong pada awal eksekusi dinamis.

#### Katup Pengaman (Katup Pengaman Tekanan / Katup Pelepas) {#katup-pengaman-katup-pengaman-tekanan-katup-pelepas}

##### Ikhtisar

Katup Pengaman, yang juga disebut Katup Pengaman Tekanan (PSV) atau Katup Pelepas, adalah operasi unit yang dirancang untuk simulasi dinamis. Katup ini memodelkan perangkat pelepas tekanan berpegas yang dimaksudkan untuk melindungi peralatan bertekanan (seperti bejana pemisah, pipa, tangki, dan reaktor) agar tidak melampaui batas tekanan operasi yang aman. Ketika tekanan masukan naik di atas set point yang ditentukan pengguna, katup terbuka secara bertahap, sehingga fluida dapat dibuang sampai tekanan terlepas. Ketika tekanan turun kembali di bawah set point, katup menutup.

Di DWSIM, Katup Pengaman diklasifikasikan sebagai pengubah tekanan dan menggunakan awalan penamaan “PSV-”. Katup ini terhubung ke peralatan bertekanan pada sisi masukannya dan ke header pelepas hilir, drum blowdown, atau atmosfer pada sisi keluarannya. Karena dirancang khusus untuk simulasi dinamis, metode Calculate keadaan tunaknya tidak melakukan perhitungan apa pun: katup hanya aktif selama eksekusi integrator dinamis.

##### Koneksi

Katup Pengaman memiliki dua port koneksi:

| **Port** | **Arah** | **Deskripsi** |
|:---|:---|:---|
| Masukan | Masuk | Terhubung ke peralatan bertekanan (bejana, pipa, dan sebagainya) |
| Keluaran | Keluar | Terhubung ke tujuan pelepasan (sistem blowdown, flare, atmosfer) |

Port Koneksi Katup Pengaman

Aliran masukan dan keluaran harus memiliki jenis spesifikasi dinamis yang diatur ke Tekanan agar katup beroperasi dengan benar selama simulasi dinamis.

##### Set Point Tekanan

Dua ambang tekanan mengatur perilaku katup:

- **Tekanan Set Point:** Tekanan tempat katup mulai terbuka. Di bawah tekanan ini, katup tetap tertutup penuh dan tidak ada aliran yang melaluinya.

- **Tekanan Terbuka Penuh:** Tekanan tempat katup mencapai bukaan maksimum. Di antara set point dan nilai ini, bukaan katup bervariasi secara kontinu.

Persentase bukaan katup dihitung sebagai:



\[
\text{Opening} (\%) = \frac{P_{\text{inlet}} - P_{\text{set point}}}{P_{\text{fully opened}} - P_{\text{set point}}}
\]


Nilai ini dibatasi antara 0% (tertutup penuh) dan 100% (terbuka penuh), sehingga menghasilkan aksi modulasi dan bukan perilaku hidup/mati sederhana.

| **Huruf** | **Luas (in<sup>2</sup>)** | **Luas (cm<sup>2</sup>)** |
|:----------|--------------------------:|--------------------------:|
| D         |                      0.11 |                      0.71 |
| E         |                      0.20 |                      1.26 |
| F         |                      0.31 |                      1.98 |
| G         |                      0.50 |                      3.24 |
| H         |                      0.79 |                      5.06 |
| J         |                      1.29 |                      8.30 |
| K         |                      1.84 |                     11.85 |
| L         |                      2.85 |                     18.40 |
| M         |                      3.60 |                     23.23 |
| N         |                      4.34 |                     28.00 |
| P         |                      6.38 |                     41.16 |
| Q         |                     11.05 |                     71.29 |
| R         |                     16.00 |                    103.22 |
| T         |                     26.00 |                    167.74 |

Ukuran Orifis Standar API 526

##### Koefisien Koreksi

Tiga koefisien tanpa dimensi memungkinkan pengguna memperhitungkan penyimpangan dunia nyata dari aliran nosel ideal:

- **Koefisien Pelepasan ( $K_{d}$ ):** Memperhitungkan kerugian akibat geometri katup sebenarnya dibandingkan dengan nosel ideal. Default: 1.0.

- **Koefisien Tekanan Balik ( $K_{b}$ ):** Mengoreksi pengaruh tekanan hilir (tekanan balik) terhadap kapasitas pelepasan katup, yang sangat penting untuk katup balanced-bellows atau katup yang dioperasikan pilot. Default: 1.0.

- **Koefisien Viskositas ( $K_{v}$ ):** Mengoreksi pengaruh viskositas fluida terhadap aliran melalui orifis, yang relevan untuk cairan yang sangat kental. Default: 1.0.

##### Kurva Karakteristik Katup

Hubungan antara persentase bukaan katup dan koefisien alir efektifnya ( $K_{v}/K_{v,\text{max}}$ ) dapat dikonfigurasi menggunakan salah satu dari lima jenis karakteristik:

- **Linear:** Koefisien alir berbanding lurus dengan persentase bukaan. Ini adalah default.

- **Persentase Sama:** Koefisien alir mengikuti kurva eksponensial, yang menghasilkan perubahan aliran kecil pada bukaan rendah dan perubahan besar mendekati bukaan penuh. Parameter karakteristik mengendalikan bentuk kurva.

- **Bukaan Cepat:** Koefisien alir mengikuti kurva akar kuadrat, yang menghasilkan kenaikan aliran awal yang besar pada bukaan rendah dan mereda seiring katup terbuka lebih lebar.

- **Ekspresi Buatan Pengguna:** Ekspresi matematika dievaluasi saat runtime. Variabel $OP$ merepresentasikan persentase bukaan (0–100), dan fungsi matematika standar tersedia.

- **Tabel Data:** Pengguna menyediakan tabel pasangan persentase bukaan versus persentase $K_{v}/K_{v,\text{max}}$ , dan katup menginterpolasi di antaranya selama simulasi.

Persamaan yang sesuai adalah:



\[
K_{vc} = \frac{OP}{100} \quad \text{(Linear)}
\]




\[
K_{vc} = R^{\left(\frac{OP}{100} - 1\right)} \quad \text{(Equal Percentage, where } R \text{ is the characteristic parameter)}
\]




\[
K_{vc} = \sqrt{\frac{OP}{100}} \quad \text{(Quick Opening)}
\]


##### Perhitungan Aliran

Pada setiap langkah waktu dinamis, katup menentukan laju alir massa melalui orifis berdasarkan fasa fluida masukan.

- **Aliran uap (gas)**: Katup pertama-tama memeriksa apakah aliran tercekik (sonik) dengan membandingkan rasio tekanan keluaran terhadap masukan dengan rasio tekanan kritis:



\[
r_c = \left(\frac{2}{\gamma + 1}\right)^{\frac{\gamma}{\gamma - 1}}
\]


dengan $\gamma=C_{p}/C_{v}$ adalah rasio kapasitas panas gas.

- **Aliran tercekik** (ketika $P_{2}/P_{1}\geq r_{c}$ ):



\[
\dot{m} = A \cdot K_{vc} \cdot K_d \cdot K_b \cdot
\sqrt{\frac{P_1 \cdot \gamma}{v_1} \cdot
\left(\frac{2}{\gamma + 1}\right)^{\frac{\gamma - 1}{\gamma + 1}}}
\]


- **Aliran tidak tercekik** (ketika $P_{2}/P_{1}<r_{c}$ ):



\[
\dot{m} = A \cdot K_{vc} \cdot K_d \cdot
\sqrt{\frac{P_1}{v_1} \cdot \frac{2\gamma}{\gamma + 1} \cdot
\left[\left(\frac{P_2}{P_1}\right)^{\frac{2}{\gamma}} -
\left(\frac{P_2}{P_1}\right)^{\frac{\gamma + 1}{\gamma}}\right]}
\]


- **Aliran cairan:**



\[
\dot{m} = A \cdot K_{vc} \cdot K_d \cdot K_v \cdot
\sqrt{2 \cdot (P_1 - P_2) \cdot \rho}
\]


dengan $A$ adalah luas orifis, $P_{1}$ dan $P_{2}$ adalah tekanan masukan dan keluaran, $v_{1}$ adalah volume spesifik masukan, dan \$\rho\$ adalah densitas cairan masukan.

Ekspansi melintasi katup diperlakukan sebagai isentalpik: entalpi aliran keluaran sama dengan entalpi aliran masukan, dan komposisi fluida dipertahankan tanpa perubahan.

**Catatan:** Aliran dua fasa (campuran uap-cair) melalui katup saat ini tidak didukung. Jika fraksi uap masukan berada di antara 0.01 dan 0.99, perhitungan akan menghasilkan galat.

##### Ringkasan Spesifikasi Utama

| **Properti** | **Deskripsi** | **Bawaan** |
|:---|:---|:--:|
| Tekanan Set Point | Tekanan tempat katup mulai terbuka | 0 Pa |
| Tekanan Terbuka Penuh | Tekanan tempat katup terbuka 100% | 0 Pa |
| Luas Orifis | Luas aliran efektif nosel katup | 0.71 cm<sup>2</sup> (huruf D) |
| Koefisien Pelepasan ($K_d$) | Koreksi kerugian aliran geometris | 1.0 |
| Koefisien Tekanan Balik ($K_b$) | Koreksi tekanan hilir | 1.0 |
| Koefisien Viskositas ($K_v$) | Koreksi viskositas fluida | 1.0 |
| Jenis Karakteristik | Kurva hubungan bukaan terhadap $K_v$ | Linear |

Spesifikasi Utama Katup Pengaman

##### Catatan Penggunaan

- Katup Pengaman hanya aktif selama eksekusi simulasi dinamis. Pada mode keadaan tunak, katup tidak melakukan perhitungan.

- Hubungkan port masukan ke operasi unit bertekanan (bejana pemisah, segmen pipa, tangki) dan keluaran ke tujuan pelepasan.

- Kedua aliran yang terhubung harus menggunakan jenis spesifikasi dinamis **Tekanan**.

- Atur tekanan set point ke tekanan kerja maksimum yang diizinkan (MAWP) peralatan atau ambang pelepasan yang diinginkan, dan tekanan terbuka penuh ke tekanan akumulasi (biasanya 10–21% di atas set point, sesuai kode yang berlaku).

- Pilih ukuran orifis API 526 yang sesuai atau gunakan utilitas penentuan ukuran PSV bawaan untuk menentukan luas orifis yang tepat bagi skenario Anda.

- Sesuaikan koefisien koreksi berdasarkan data pabrikan katup atau standar yang berlaku (API 520/521).

##### Luas Orifis

Luas orifis menentukan luas aliran efektif katup ketika terbuka penuh. Pengguna dapat memasukkan nilai kustom atau memilih dari serangkaian penunjukan huruf orifis standar API 526:

#### **Tangki**

Di DWSIM, model Tangki menerapkan penurunan tekanan yang ditentukan pengguna pada fluida proses pada suhu konstan (operasi adiabatik).

###### *Parameter Masukan* {#parameter-masukan-1-.unnumbered}

- Penurunan tekanan: selisih tekanan antara aliran keluaran dan masukan.

###### *Metode Perhitungan* {#metode-perhitungan-1-.unnumbered}

Tekanan keluaran dihitung sebagai tekanan masukan dikurangi penurunan tekanan yang ditentukan. Suhu diasumsikan konstan (tidak ada pertukaran panas). Flash TP kemudian dilakukan pada kondisi keluaran untuk menentukan distribusi fasa dan properti termodinamika aliran keluaran.

###### *Parameter Keluaran* {#parameter-keluaran-2-.unnumbered}

Objek ini tidak memiliki parameter keluaran.

#### **Segmen Pipa**

Operasi unit Segmen Pipa memodelkan aliran fluida satu fasa dan dua fasa melalui sistem perpipaan, dengan menghitung penurunan tekanan dan perpindahan panas sepanjang pipa. Beberapa korelasi penurunan tekanan yang banyak digunakan tersedia (lihat di bawah). Profil termal dapat dihitung secara rigorous dengan menentukan koefisien perpindahan panas dan kondisi lingkungan. Dengan menggabungkan beberapa Segmen Pipa dengan operasi logika Recycle, jaringan perpipaan yang kompleks (misalnya sistem distribusi air) dapat dimodelkan.

Pipa dibagi menjadi beberapa bagian, yang masing-masing dapat merepresentasikan pipa lurus, fitting (katup, siku, tee, dan sebagainya), atau perubahan elevasi. Setiap bagian didiskretisasi lebih lanjut menjadi sejumlah inkremen yang ditentukan pengguna untuk integrasi numerik profil tekanan dan suhu.

###### *Parameter Masukan* {#parameter-masukan-2-.unnumbered}

- Profil hidrolik: editor profil hidrolik pipa memungkinkan pengguna menentukan jenis setiap bagian (pipa lurus, fitting, dan sebagainya), jumlah inkremen komputasi, material pipa, panjang, perubahan elevasi, diameter dalam dan luar, serta, untuk bagian lurus, azimutnya pada denah.

- Korelasi penurunan tekanan: pilih model yang akan digunakan untuk perhitungan penurunan tekanan pada segmen pipa.

- Profil termal: Pada editor profil termal, pengguna dapat menentukan bagaimana profil suhu pada pipa dihitung. Konfigurasi pada jendela ini berlaku untuk **seluruh** segmen pipa. Perubahan disimpan secara otomatis.

###### *Menggambar Rute dalam 2.5D* {#menggambar-rute-dalam-2.5d-.unnumbered}

Tombol Gambar dalam 2.5D (*Draw in 2.5D*) pada editor profil hidrolik membuka rute pipa dalam tampilan 2.5D, pada antarmuka Klasik maupun Lintas Platform. Tampilan ini bekerja seperti Plant Designer pada Jaringan Pipa: setiap bagian lurus adalah segmen yang dimulai di tempat segmen sebelumnya berakhir, panjang dan perubahan elevasinya menentukan sejauh mana segmen itu berjalan dan seberapa tinggi naiknya, dan azimutnya menentukan arahnya pada denah, dalam derajat dari timur (+X) ke utara (+Y). Fitting berada pada titik-titik di antara segmen, dan tampilan menggambarnya pada bidang pipa seperti isometrik perpipaan: batang katup menghadap ke atas, belokan membulatkan sudutnya, dan reducer, tee, orifis, pintu masuk, serta pintu keluar memiliki simbol sendiri. Perhitungan tidak membaca azimut, sehingga rute pada denah tidak mengubah hasil.

Dengan alat pipa, pengguna menggambar rute pada kisi kubus, satu sudut per klik, dan kontrol Level, Step, Snap, dan sumbu bekerja seperti pada Plant Designer. Ketika fitting dipilih pada kotak Fitting, klik pada sebuah titik menempatkannya di sana. Kotak pipa dan material menentukan ukuran dan material dinding segmen yang akan digambar pengguna berikutnya, serta segmen yang dipilih. Terapkan ke Profil (*Apply to Profile*) menuliskan gambar kembali ke profil sebagai bagian-bagian, berurutan dari masukan, dan editor menampilkannya seketika. Jika Siku pada Sudut Baru dicentang, Terapkan ke Profil juga menambahkan siku pada setiap sudut baru yang belum memiliki belokan. Ketika bagian berasal dari profil, bagian tersebut mempertahankan inkremen, kekasaran, dan konduktivitas dindingnya. Baca Profil (*Read Profile*) menggambar ulang profil, dan Baca Profil maupun Tutup meminta konfirmasi sebelum membuang perubahan yang belum diterapkan pengguna.

Ketika Elevasi aktif, tampilan menandai setiap bagian pipa yang mendatar dan berada di atas atau di bawah level 0 dengan garis putus-putus ke level 0 beserta elevasinya dari level tersebut, misalnya EL +5.00 m. Level 0 adalah ketinggian masukan. Label menampilkan nama fitting, Ukuran menambahkan ukuran pipa, dan Ekspor PNG (*Export PNG*) menyimpan tampilan sebagai gambar.

Profil juga menyimpan titik awal pipa di dalam pabrik. Ketika wizard Impor Segmen Pipa dari Isometrik Perpipaan (*Import Pipe Segment from Piping Isometric*) atau Jaringan Pipa (*Pipe Network*) menulis profil, wizard atau jaringan tersebut memberi setiap segmen azimutnya dan memberi profil titik awalnya, sehingga tampilan 2.5D dan model 3D menggambar pipa di tempat isometrik atau jaringan menempatkannya.




![Rute segmen pipa pada tampilan 2.5D antarmuka Klasik, dengan katup gerbang, katup searah, dan katup bola, belokan pada sudutnya, serta elevasi bagian atasnya.](images/screens_pipe/route_designer.png)

*Rute segmen pipa pada tampilan 2.5D antarmuka Klasik, dengan katup gerbang, katup searah, dan katup bola, belokan pada sudutnya, serta elevasi bagian atasnya.*



###### *Metode Perhitungan* {#metode-perhitungan-2-.unnumbered}

Segmen pipa diselesaikan dengan maju secara bertahap sepanjang pipa, dengan melakukan neraca massa dan energi yang terkopel pada setiap inkremen. Algoritma menggunakan tiga loop iterasi bersarang: loop luar maju melalui inkremen berturut-turut, loop tengah mengonvergenkan suhu, dan loop dalam mengonvergenkan tekanan. Prosedur pada setiap inkremen adalah sebagai berikut:

1.  Suhu dan tekanan masukan digunakan untuk memperkirakan tekanan dan suhu keluaran inkremen.

2.  Properti fluida dievaluasi pada rata-rata aritmetika kondisi masukan dan kondisi keluaran yang diperkirakan.

3.  Properti hasil perhitungan dan tekanan masukan digunakan untuk menghitung penurunan tekanan. Dengan itu, tekanan keluaran dihitung.

4.  Tekanan keluaran hasil perhitungan dibandingkan dengan perkiraan awal; jika selisihnya melebihi toleransi konvergensi, perkiraan diperbarui dan langkah 2–3 diulang.

5.  Setelah loop internal konvergen, suhu keluaran dihitung. Jika koefisien perpindahan panas global (U) diberikan, suhu keluaran dihitung dari persamaan berikut:\


\[
Q=UA\Delta T_{ml}
\]


    \
    dengan: $Q$ = panas yang dipindahkan, $A$ = luas perpindahan panas (permukaan luar) dan $\Delta T_{ml}$ = selisih suhu rata-rata logaritmik.

6.  Suhu hasil perhitungan dibandingkan dengan suhu perkiraan, dan jika selisihnya melebihi toleransi yang ditentukan, suhu baru diperkirakan dan properti baru dihitung (kembali ke langkah 2).

7.  Setelah tekanan dan suhu konvergen dalam toleransi masing-masing, kondisi keluaran hasil perhitungan menjadi kondisi masukan untuk inkremen berikutnya, dan prosedur diulang.

###### *Parameter Keluaran* {#parameter-keluaran-3-.unnumbered}

- Delta-T: variasi suhu pada segmen pipa.

- Delta-P: variasi tekanan pada segmen pipa.

- Panas yang dipertukarkan: jumlah panas yang dipertukarkan dengan lingkungan, atau hilang akibat gesekan pada dinding pipa.

- Hasil (tabel): hasil ditampilkan bagian demi bagian dalam tabel.

- Hasil (grafik): grafik menampilkan profil suhu, tekanan, holdup cairan, kecepatan, dan panas yang dipertukarkan.

##### Deskripsi metode perhitungan

###### Neraca Massa dan Panas

Untuk setiap bagian pada setiap segmen, lakukan:







Langkah 1 Baca properti dari fluida yang memasuki bagian

Langkah 2 Untuk perhitungan viskositas emulsi:





\[
\phi=\frac{Q_{l1}}{Q_{l1}+Q_{l2}}
\]




\[
\eta_{lh}=\eta_{l1}\exp\left[3.6\left(1-\phi\right)\right]
\]




\[
\eta_{ll}=\eta_{l2}\left(1+2.5\phi\frac{\left(\eta_{l1}+0.4\eta_{l2}\right)}{\left(\eta_{l1}+\eta_{l2}\right)}\right)
\]




\[
\begin{align}
\phi & >0.5:\eta_{liq}=\eta_{lh}\\
\phi & <0.33:\eta_{liq}=\eta_{ll}\\
0.33<\phi & <0.5:\eta_{liq}=\frac{\phi-0.33}{0.17}\eta_{lh}+\left(1-\frac{\phi-0.33}{0.17}\right)\eta_{ll}
\end{align}
\]








Langkah 3 Untuk perhitungan viskositas slurry:





\[
\phi_{s}=\frac{Q_{s}}{Q_{l}+Q_{s}}
\]




\[
\eta_{r}=1+3\frac{\phi_{s}}{1-\frac{\phi_{s}}{0.52}}
\]




\[
\eta_{slurry}=\eta_{liq}\times\eta_{r}
\]








Langkah 4 Mulai neraca panas untuk bagian tersebut, dengan perkiraan awal untuk $T_{2}$ :





\[
T_{ext}>T_{1}:T_{2}=1.005T_{1}
\]




\[
T_{ext}<T_{1}:T_{2}=\nicefrac{T_{1}}{1.005}
\]








Langkah 5 Loop konvergensi suhu dimulai

Langkah 6 Hitung penurunan tekanan untuk bagian tersebut menggunakan model Beggs-Brill (), Lockhart-Martinelli (), atau Petalas-Aziz (). Perhitungan secara default menggunakan korelasi Darcy-Weisbach untuk fluida satu fasa:





\[
\Delta P_{f}=f\frac{Lv^{2}}{2gD}
\]




\[
\begin{align}
Re & <2100:f=\frac{64}{Re}\\
Re & >4000:f=\log\left[\frac{\left(\frac{k}{D}\right)}{2.8257}^{1.1096}+\left(\frac{5.8506}{Re}\right)^{0.8961}\right]\\
2100\leq Re & \leq4000:f=8\left(\frac{\left(\frac{8}{Re}\right)^{12}}{\left(\left(2.457\log\left(\frac{1}{\left(\frac{7}{Re}\right)^{0.9}+0.27\frac{\varepsilon}{D}}\right)^{16}\right)+\left(\frac{37530}{Re}\right)^{16}\right)^{1.5}}\right)^{\frac{1}{12}}
\end{align}
\]




\[
\Delta P_{h}=9.8\rho\sin\left(\arcsin\left(\frac{\Delta h}{L}\right)\right)L
\]




\[
\Delta P_{t}=\Delta P_{h}+\Delta P_{f}
\]








Langkah 7 Hitung tekanan keluaran $P_{2}$ dan bandingkan dengan perhitungan sebelumnya. Setelah 3 iterasi tekanan, percepat konvergensi dengan prosedur secant:





\[
P_{2}=P_{1}-\Delta P_{t}
\]




\[
n_{iterations,P}>3:P_{2}=P_{2}-f_{P}\frac{P_{2}-P_{2,i-1}}{f_{P}-f_{P,i-1}}
\]


dengan



\[
f_{P}=P_{2}-P_{2,i-1}
\]




\[
f_{P,i-1}=P_{2,i-1}-P_{2,i-2}
\]








Langkah 8 Hitung Koefisien Perpindahan Panas Keseluruhan ( $U$ )



Jika $U$ ditentukan oleh pengguna, baca nilai langsung dari masukan. Jika tidak, hitung dengan



\[
\frac{1}{U}=\frac{1}{h_{i}}+\frac{D_{i}}{\log\left(\frac{D_{e}}{D_{i}}\right)k_{wall}}+\frac{D_{e}}{\ln\left(\frac{D_{e}+2L_{ins}}{D_{e}}\right)k_{ins}}+\frac{D_{i}}{\left(D_{e}+2L_{ins}\right)h_{e}}
\]




\[
h_{i}=\frac{k_{fluid}}{D_{i}}\frac{f}{8}\left(Re-1000\right)\frac{Pr}{1+12.7\sqrt{\frac{f}{8}}\left(Pr^{2/3}-1\right)}
\]




\[
h_{e}=0.25\frac{k_{fluid,e}}{D_{e}}Re^{0.6}Pr^{0.38}
\]








Langkah 9 Hitung Panas yang Dipertukarkan ( $Q$ )





\[
\Delta Q=\frac{\left(T_{2}-T_{1}\right)}{\ln\left(\frac{T_{ext}-T_{1}}{T_{ext}-T_{2}}\right)}UA
\]




\[
A=\pi D_{e}L
\]


Jika Iradiasi Matahari disertakan, maka



\[
\Delta Q=\Delta Q+Q_{solar}
\]




\[
Q_{solar}=\frac{S_{r}}{t_{flux}}A
\]




\[
t_{flux}=\pi\frac{D_{e}^{2}}{4}L\left(Q_{v}+Q_{l}+Q_{s}\right)
\]


$Q_{v}$ , $Q_{l}$ , dan $Q_{s}$ masing-masing adalah laju alir volumetrik uap, cairan, dan padatan.







Langkah 8 Hitung suhu keluaran $T_{2}$ dan bandingkan dengan perhitungan sebelumnya:





\[
f_{T}=T_{2}-T_{2,i-1}
\]


Jika $f_{T}$ lebih kecil dari toleransi konvergensi, suhu telah konvergen dan algoritma berlanjut ke bagian berikutnya. Jika tidak, hitung properti fluida rata-rata yang baru dengan $P_{avg}=\frac{\left(P_{1}-P_{2}\right)}{2}$ dan $T_{avg}=\frac{\left(T_{1}-T_{2}\right)}{2}$ lalu kembali ke Langkah 2.

#### **Katup**

Katup memodelkan proses throttling isentalpik: fluida mengalami penurunan tekanan pada entalpi konstan, dan suhu keluaran serta keadaan fasa ditentukan oleh flash Tekanan–Entalpi (PH) pada tekanan yang diturunkan.

###### *Parameter Masukan* {#parameter-masukan-3-.unnumbered}

- Penurunan tekanan: selisih tekanan antara aliran keluaran dan masukan.

###### *Metode Perhitungan* {#metode-perhitungan-3-.unnumbered}

Tekanan keluaran dihitung sebagai tekanan masukan dikurangi penurunan tekanan yang ditentukan. Flash Tekanan–Entalpi (PH) pada tekanan keluaran dan entalpi masukan kemudian menentukan suhu keluaran dan keadaan fasa. Karena prosesnya isentalpik, suhu keluaran biasanya sama dengan atau lebih rendah dari suhu masukan (pendinginan Joule–Thomson), kecuali untuk fluida yang koefisien Joule–Thomson-nya negatif pada kondisi operasi.

###### *Parameter Keluaran* {#parameter-keluaran-4-.unnumbered}

- Delta-T: penurunan suhu yang teramati pada proses ekspansi katup.

##### Jenis Hubungan Bukaan (OP)/Koefisien Alir (Kv\[Cv\])

- **Linear**



\[
K_{V}=K_{Vmax}\times OP
\]


- **Bukaan Cepat**



\[
K_{V}=K_{Vmax}\times\sqrt{OP}
\]


- **Persentase Sama**



\[
K_{V}=K_{Vmax}\times R^{OP-1}
\]


dengan $R$ adalah parameter karakteristik (rentang: 20 - 50)

- **Ekspresi Buatan Pengguna**



\[
K_{V}=K_{Vmax}\times f(OP)
\]


- **Tabel Data**

Nilai koefisien alir sebenarnya ditentukan dengan menginterpolasi data dari tabel yang ditentukan pengguna.

#### **Pompa**

Pompa menaikkan tekanan aliran cair dengan mengubah kerja poros menjadi energi hidrolik. Kerja ideal (isentropik) dikoreksi dengan efisiensi adiabatik yang ditentukan pengguna untuk memperhitungkan ketidakreversibelan (gesekan, kerugian resirkulasi, dan sebagainya).

###### *Mode Perhitungan* {#mode-perhitungan-1-.unnumbered}

Mode perhitungan menentukan nilai mana yang ditentukan pengguna dan mana yang dihitung pompa.

- Kenaikan Tekanan: kenaikan tekanan ditentukan; tekanan keluaran, daya, dan suhu keluaran dihitung.

- Tekanan Keluaran: tekanan buang ditentukan; sisanya mengikuti seperti pada mode sebelumnya.

- Daya: daya poros ditentukan; kenaikan tekanan dihitung.

- Aliran Energi: seperti pada mode Daya, dengan daya dibaca dari aliran energi yang terhubung ke pompa.

- Kurva Kinerja: titik operasi dibaca dari kurva head, efisiensi, daya, dan NPSHr (lihat di bawah).

- Perpindahan Positif: laju alir berasal dari perpindahan, kecepatan, dan efisiensi volumetrik (lihat di bawah).

###### *Parameter Masukan* {#parameter-masukan-4-.unnumbered}

- Efisiensi (%): efisiensi adiabatik pompa. Efisiensi ini digunakan pada setiap mode kecuali Kurva Kinerja dengan kurva efisiensi.

- Kenaikan Tekanan, Tekanan Keluaran, atau Daya: spesifikasi mode yang dipilih.

- Kurva Kinerja: kurva dan kecepatan operasi.

- Perpindahan Positif: perpindahan per putaran, efisiensi volumetrik, pengaturan katup pelepas, kecepatan operasi, dan tekanan keluaran.

###### *Metode Perhitungan* {#metode-perhitungan-4-.unnumbered}

Pada mode Kenaikan Tekanan dan Tekanan Keluaran, tekanan buang diketahui:



\[
P_{2}=P_{1}+\Delta P
\]


Daya poros dan entalpi keluaran mengikuti dari kenaikan tekanan, densitas cairan pada masukan, dan efisiensi:



\[
Pot=\frac{W\,\Delta P}{\rho\,\eta}
\]




\[
H_{2}=H_{1}+\frac{Pot}{W}
\]


Kerja yang hilang akibat efisiensi tetap berada dalam cairan sebagai panas, sehingga keluaran sedikit lebih hangat daripada masukan. Suhu keluaran berasal dari flash PH pada $P_{2}$ dan $H_{2}$ .

Pada mode Daya dan Aliran Energi, daya diketahui dan kenaikan tekanan dihitung. Bagian daya yang efisien menaikkan tekanan, dan seluruhnya mencapai cairan sebagai entalpi, sisanya sebagai panas, seperti pada dua mode lainnya:



\[
P_{2}=P_{1}+\frac{\rho\,\eta\,Pot}{W}
\]




\[
H_{2}=H_{1}+\frac{Pot}{W}
\]


Suhu keluaran kembali berasal dari flash PH. NPSH yang tersedia dihitung dari tekanan gelembung umpan pada suhu masukan:



\[
NPSH_{a}=\frac{P_{1}-P_{bub}\left(T_{1}\right)}{\rho\,g}
\]


dengan:







$Pot$ daya poros

$W$ laju alir massa

$\rho$ densitas cairan pada masukan

$\eta$ efisiensi pompa

$H_{1},H_{2}$ entalpi spesifik masukan dan keluaran

$P_{1},P_{2}$ tekanan masukan dan keluaran

$P_{bub}$ tekanan gelembung umpan

$g$ percepatan gravitasi



###### *Parameter Keluaran* {#parameter-keluaran-5-.unnumbered}

- Kenaikan Tekanan dan Tekanan Keluaran, ketika bukan merupakan spesifikasi.

- Daya yang Dibutuhkan: daya poros.

- Selisih Suhu: kenaikan suhu cairan.

- Head: kenaikan tekanan yang dinyatakan sebagai tinggi cairan.

- NPSH yang tersedia.

###### *Kurva Kinerja* {#kurva-kinerja-.unnumbered}

Pada mode perhitungan Kurva Kinerja, pompa dijelaskan oleh kurva hasil pengukurannya dan bukan oleh efisiensi tetap: head, daya, efisiensi, dan NPSHr terhadap laju alir, masing-masing berupa tabel titik dengan satuannya sendiri, yang diedit pada editor kurva di kedua antarmuka. Kurva head diperlukan; dengan kurva efisiensi dinonaktifkan, pompa kembali ke efisiensi yang diketikkan pada editor, dan dengan kurva daya dinonaktifkan, daya mengikuti dari head dan efisiensi. Pompa tidak melakukan ekstrapolasi: laju alir di luar rentang suatu kurva dilaporkan sebagai galat dan tidak ditebak.

Pompa yang digerakkan oleh variable-frequency drive berjalan pada kecepatan selain kecepatan saat kurvanya diukur. Kolom Kecepatan Operasi (*Operating Speed*) menentukan kecepatan tersebut; jika dibiarkan nol, pompa berjalan pada kecepatan kurvanya. Ketika pompa membawa satu set kurva, kecepatan lain ditangani oleh hukum afinitas: titik operasi dibaca pada laju alir dibagi rasio kecepatan, head dan NPSHr diskalakan dengan kuadrat rasio tersebut, daya dengan pangkat tiganya, dan efisiensi dianggap tidak berubah sepanjang parabola afinitas. Ini adalah pendekatan yang tepat untuk pompa dengan satu kurva yang dipublikasikan.

Pabrikan biasanya mempublikasikan set data untuk pompa frekuensi variabel: satu set kurva per kecepatan terukur. Editor kurva menerima sebanyak apa pun set tersebut, masing-masing dikunci oleh kecepatan saat diukur dan diberi label frekuensi suplai yang akan menggerakkan pompa pada kecepatan itu, yang mengikuti dari frekuensi yang diberikan untuk kecepatan acuan. Di antara dua kecepatan terukur, pompa membaca titik operasi dari kedua set pada laju alir sebenarnya dan menginterpolasi secara linier di antara dua pembacaan, sehingga efisiensi dan NPSHr terukur diikuti dan tidak diasumsikan. Di atas kecepatan terukur tertinggi atau di bawah yang terendah, set terdekat diskalakan dengan hukum afinitas dan log diagram alir mencatat bahwa kurva diekstrapolasi. Set disimpan bersama simulasi, dan editor kurva klasik mengekspor dan mengimpor seluruh set data sebagai berkas JSON.

###### *Perpindahan Positif* {#perpindahan-positif-.unnumbered}

Pompa meter, dosis, atau plunger adalah kebalikan dari pompa sentrifugal: pompa ini menghantarkan volume yang disapunya per putaran, dikalikan kecepatan dan efisiensi volumetriknya, sehingga laju alir bersifat linier terhadap putaran dan tidak bergantung pada tekanan buang. Mode perhitungan Perpindahan Positif memodelkan mesin dengan cara itu. Perpindahan, efisiensi volumetrik, dan pengaturan pelepasan dimasukkan bersama data pompa lainnya; tekanan pada buang adalah tekanan yang dikenakan oleh saluran, dibatasi oleh pengaturan pelepasan, yang mewakili katup pelepas yang diperlukan setiap mesin semacam itu. Daya poros mengikuti dari laju alir yang dihantarkan, kenaikan tekanan, dan efisiensi pompa.

Laju alir volumetrik dan massa yang dihantarkan dilaporkan sebagai properti pompa, dan log diagram alir menyatakan ketika aliran umpan membawa laju alir yang berbeda dari yang dipindahkan pompa, yang pada instalasi nyata diserap oleh akumulator hisap atau katup pelepas. Pada mode dinamis, mesin bertindak sebagai sumber aliran bagi salurannya: laju alir yang dihantarkan mengikuti kecepatan penggerak melalui inersia dan torsi motor, sehingga pengendali aliran yang menulis kecepatan adalah loop yang menetapkan dosis. Hukum afinitas tidak berlaku pada mesin ini, dan tidak ada kurva head yang perlu diskalakan.

#### **Kompresor/Ekspander**

Kompresor/Ekspander memodelkan kompresi atau ekspansi aliran fasa uap. Proses acuan idealnya isentropik (entropi konstan); ketidakreversibelan diperhitungkan melalui efisiensi yang ditentukan pengguna. Pengguna memilih antara lintasan termodinamika adiabatik (isentropik) atau politropik, bergantung pada data kinerja yang tersedia.

###### *Parameter Masukan* {#parameter-masukan-5-.unnumbered}

- Delta-P: perubahan tekanan pada peralatan.

- Efisiensi: efisiensi adiabatik/politropik;

- Abaikan cairan pada aliran masukan: menentukan apakah kalkulator harus mengabaikan cairan apa pun pada aliran masukan;

- Lintasan termodinamika: pilih lintasan termodinamika sesuai data eksperimen/lapangan yang tersedia.

###### *Metode Perhitungan* {#metode-perhitungan-5-.unnumbered}

Daya Isentropik (Adiabatik) atau Politropik dihitung dari:



\[
P=\frac{H_{2s}-H_{1}}{\eta}W
\]


untuk kompresor, dan



\[
P=\left(H_{2s}-H_{1}\right)\times W\times\eta
\]


untuk ekspander, dengan:







$H_{2s}$ Entalpi Keluaran untuk Proses Isentropik

$H_{1}$ Entalpi Masukan

$W$ Laju Alir Massa

$\eta$ Efisiensi Adiabatik atau Politropik



Koefisien Isentropik (Adiabatik) dan Politropik dihitung dari:



\[
n_{i}=\frac{\ln\left(P_{2}/P_{1}\right)}{\ln\left(\rho_{2i}/\rho_{1}\right)}
\]




\[
n_{p}=\frac{\ln\left(P_{2}/P_{1}\right)}{\ln\left(\rho_{2}/\rho_{1}\right)}
\]


dengan:







$\rho_{2i}$ Densitas Gas Keluaran yang dihitung dengan Entropi Gas Masukan



Head Adiabatik dan Politropik dihitung dari:



\[
H=\frac{P}{W\times g}
\]








dengan:

$H$ Head Adiabatik atau Politropik

$P$ Daya Adiabatik atau Politropik

$W$ Laju Alir Massa

$\eta$ Efisiensi Adiabatik atau Politropik

$g$ Konstanta Gravitasi (9.8 m/s2)



#### **Pemanas/Pendingin**

Pemanas dan Pendingin adalah model pertukaran panas satu sisi: keduanya menambah atau mengeluarkan energi termal dari aliran proses tanpa memodelkan fluida sisi utilitas secara eksplisit. Keduanya digunakan untuk merepresentasikan tungku, pemanas listrik, penukar air pendingin, atau perangkat lain yang beban atau kondisi keluarannya diketahui tetapi aliran utilitasnya tidak perlu disimulasikan.

###### *Mode Perhitungan* {#mode-perhitungan-2-.unnumbered}

- **Aliran Energi:** aliran energi dari aliran yang terhubung digunakan untuk memanaskan atau mendinginkan aliran masukan.

- **Tentukan Suhu Keluaran:** suhu keluaran ditentukan dan jumlah panas yang ditambahkan atau dikeluarkan dihitung lalu ditulis ke aliran energi.

- **Tentukan Fraksi Uap Keluaran:** kualitas fluida keluaran ditentukan dan jumlah panas yang diperlukan untuk ditambahkan atau dikeluarkan ditulis ke aliran energi.

- **Perubahan Suhu:** selisih suhu ditentukan dan jumlah panas yang diperlukan untuk ditambahkan atau dikeluarkan ditulis ke aliran energi.

- **Panas Ditambahkan/Dikeluarkan:** panas yang ditambahkan atau dikeluarkan ditentukan langsung dari operasi unit.

###### *Parameter Masukan/Keluaran* {#parameter-masukankeluaran-.unnumbered}

- **Penurunan Tekanan (hanya masukan):** menentukan penurunan tekanan pada pemanas/pendingin.

- **Pemanasan/Pendinginan:** digunakan sebagai masukan pada mode perhitungan *Panas Ditambahkan/Dikeluarkan*, jika tidak, merupakan nilai hasil perhitungan.

- **Efisiensi (hanya masukan):** efisiensi pemanasan/pendinginan.

- **Fraksi Uap Keluaran:** digunakan sebagai masukan pada mode *Tentukan Fraksi Uap Keluaran*, jika tidak, merupakan nilai hasil perhitungan.

- **Suhu Keluaran:** digunakan sebagai masukan pada mode *Tentukan Suhu Keluaran*, jika tidak, merupakan nilai hasil perhitungan.

- **Perubahan Suhu:** digunakan sebagai masukan pada mode *Perubahan Suhu*, jika tidak, merupakan nilai hasil perhitungan.

#### Kolom Shortcut

##### Ikhtisar

Kolom Shortcut adalah operasi unit yang melakukan perhitungan desain distilasi perkiraan menggunakan metode shortcut klasik. Alih-alih menyelesaikan persamaan MESH tahap demi tahap pada kolom rigorous, kolom ini menerapkan metode Fenske–Underwood–Gilliland (FUG) untuk memperkirakan dengan cepat jumlah tahap minimum, rasio refluks minimum, jumlah tahap ideal sebenarnya, lokasi tahap umpan optimal, laju alir internal, serta beban kondensor dan reboiler. Kolom ini sangat sesuai untuk desain proses tahap awal, survei penentuan ukuran peralatan, dan menghasilkan perkiraan awal untuk simulasi kolom rigorous.

Kolom Shortcut menerima satu aliran umpan multikomponen dan menghasilkan distilat dan produk bawah. Pemisahan dicirikan dengan menentukan komponen **kunci ringan** dan **kunci berat**, yang perolehannya pada produk atas dan bawah menentukan pemisahan yang diinginkan. Kolom menggunakan paket properti termodinamika yang terhubung untuk menghitung nilai K, volatilitas relatif, dan entalpi produk pada kondisi operasi.

##### Koneksi

| **Port** | **Arah** | **Tipe** | **Deskripsi** |
|:---|:---|:---|:---|
| Umpan | Masukan | Material | Satu aliran umpan |
| Distilat | Keluaran | Material | Produk atas |
| Produk Bawah | Keluaran | Material | Produk bawah |
| Beban Panas Kondensor | Keluaran | Energi | Panas yang dikeluarkan kondensor (opsional) |
| Beban Panas Reboiler | Masukan | Energi | Panas yang ditambahkan pada reboiler (opsional) |

Koneksi Kolom Shortcut

##### Jenis Kondensor

| **Tipe** | **Deskripsi** |
|:---|:---|
| Kondensor Total | Semua uap atas dikondensasikan. Distilat ditarik sebagai cairan jenuh atau subdingin. Refluks dikembalikan sebagai cairan. Suhu distilat dihitung pada titik gelembung. |
| Kondensor Parsial | Uap atas hanya dikondensasikan sebagian. Distilat ditarik sebagai uap jenuh yang setimbang dengan cairan refluks. Suhu distilat dihitung pada titik embun. |

Jenis Kondensor

##### Spesifikasi dan Perolehan Komponen Kunci

Pengguna menunjuk satu komponen sebagai **kunci ringan (LK)**, yang lebih mudah menguap di antara kedua komponen kunci dan seharusnya terutama berada pada distilat, dan satu komponen sebagai **kunci berat (HK)**, yang kurang mudah menguap di antara keduanya dan seharusnya terutama berada pada produk bawah. Semua komponen yang lebih ringan dari LK diasumsikan seluruhnya masuk ke distilat (non-kunci ringan); semua komponen yang lebih berat dari HK diasumsikan seluruhnya masuk ke produk bawah (non-kunci berat).

Perolehan dikendalikan secara tidak langsung melalui dua spesifikasi kemurnian:

- **Fraksi mol kunci berat pada distilat** ( $x_{D,\text{HK}}$ ): mengendalikan seberapa banyak HK yang diperbolehkan muncul pada produk atas (default: 0.01).

- **Fraksi mol kunci ringan pada produk bawah** ( $x_{B,\text{LK}}$ ): mengendalikan seberapa banyak LK yang diperbolehkan muncul pada produk bawah (default: 0.01).

Distribusi semua komponen non-kunci yang tersisa (terdistribusi) di antara kedua produk kemudian diselesaikan secara iteratif.

##### Urutan Perhitungan

###### Langkah 1: Karakterisasi Umpan {#langkah-1-karakterisasi-umpan-.unnumbered}

Parameter kondisi termal umpan $q$ dihitung dari entalpi umpan relatif terhadap entalpi titik gelembung dan titik embunnya:



\[
q=1+\frac{h_{\text{bub}}-h_{F}}{h_{\text{dew}}-h_{\text{bub}}}
\]


dengan $h_{F}$ adalah entalpi molar umpan, $h_{\text{bub}}$ adalah entalpi pada titik gelembung, dan $h_{\text{dew}}$ adalah entalpi pada titik embun pada tekanan umpan.

###### Langkah 2: Volatilitas Relatif {#langkah-2-volatilitas-relatif-.unnumbered}

Nilai K untuk semua komponen dievaluasi pada suhu dan tekanan umpan menggunakan paket properti yang dipilih. Volatilitas relatif setiap komponen didefinisikan terhadap kunci berat:



\[
\alpha_{i}=\frac{K_{i}}{K_{\text{HK}}}
\]


Komponen kemudian diklasifikasikan sebagai non-kunci ringan ( $\alpha_{i}>\alpha_{\text{LK}}$ ), non-kunci terdistribusi ( $\alpha_{\text{HK}}<\alpha_{i}<\alpha_{\text{LK}}$ ), atau non-kunci berat ( $\alpha_{i}<\alpha_{\text{HK}}$ ).

###### Langkah 3: Jumlah Tahap Minimum (Persamaan Fenske) {#langkah-3-jumlah-tahap-minimum-persamaan-fenske-.unnumbered}

Jumlah tahap ideal minimum pada refluks total adalah:



\[
N_{\min}=\frac{\ln\!\left(\dfrac{x_{D,\text{LK}}}{x_{D,\text{HK}}}\cdot\dfrac{x_{B,\text{HK}}}{x_{B,\text{LK}}}\right)}{\ln\!\left(\dfrac{\alpha_{\text{LK}}}{\alpha_{\text{HK}}}\right)}
\]


Persamaan Fenske juga digunakan secara iteratif untuk mendistribusikan setiap komponen non-kunci di antara kedua produk, sesuai dengan perolehan kunci yang ditentukan.

###### Langkah 4: Rasio Refluks Minimum (Metode Underwood) {#langkah-4-rasio-refluks-minimum-metode-underwood-.unnumbered}

Persamaan Underwood mencari akar \$\theta\$ (pada interval $\alpha_{\text{HK}}<\theta<\alpha_{\text{LK}}$ ) dari:



\[
\sum_{i=1}^{C}\frac{\alpha_{i}\,z_{i}}{\alpha_{i}-\theta}=1-q
\]


Rasio refluks minimum kemudian adalah:



\[
R_{\min}=\sum_{i=1}^{C}\frac{\alpha_{i}\,x_{D,i}}{\alpha_{i}-\theta}-1
\]


Ketika non-kunci terdistribusi ada, beberapa akar $\theta$ muncul (satu di antara setiap pasangan nilai $\alpha$ komponen yang berdekatan) dan sistem persamaan yang dihasilkan diselesaikan dengan inversi matriks. Jika rasio refluks yang ditentukan lebih rendah dari $R_{\min}$ , perhitungan menghasilkan galat.

###### Langkah 5: Jumlah Tahap Aktual (Korelasi Gilliland) {#langkah-5-jumlah-tahap-aktual-korelasi-gilliland-.unnumbered}

Jumlah tahap ideal aktual diperoleh dari korelasi Gilliland:



\[
X=\frac{R-R_{\min}}{R+1}
\]




\[
Y=0.75\left(1-X^{0.5668}\right)
\]




\[
N=\frac{Y+N_{\min}}{1-Y}
\]


dengan $R$ adalah rasio refluks operasi yang ditentukan.

###### Langkah 6: Laju Alir Internal {#langkah-6-laju-alir-internal-.unnumbered}

Laju alir molar pada setiap seksi kolom adalah:



\[
\begin{align}
L &= R \cdot D & &\text{(rectifying liquid)} \\
V &= D + L & &\text{(rectifying vapor)} \\
L' &= L + q \cdot F & &\text{(stripping liquid)} \\
V' &= L' - B & &\text{(stripping vapor)}
\end{align}
\]


dengan $D$ adalah laju alir molar distilat, $B$ adalah laju alir molar produk bawah, dan $F$ adalah laju alir molar umpan.

###### Langkah 7: Tahap Umpan Optimal (Kirkbride/Fenske) {#langkah-7-tahap-umpan-optimal-kirkbridefenske-.unnumbered}

Lokasi tahap umpan optimal dari atas diperkirakan sebagai:



\[
N_{F}=\frac{N_{\min,S}}{N_{\min}}\cdot N
\]


dengan $N_{\min,S}$ adalah jumlah tahap minimum Fenske untuk seksi stripping saja, yang dihitung menggunakan volatilitas relatif seksi stripping dan komposisi komponen kunci produk bawah.

###### Langkah 8: Suhu dan Entalpi Produk {#langkah-8-suhu-dan-entalpi-produk-.unnumbered}

Suhu distilat dihitung dengan melakukan flash pada komposisi distilat pada tekanan kondensor hingga fraksi uap 0 (kondensor total) atau 1 (kondensor parsial).

Suhu produk bawah dihitung dengan melakukan flash pada komposisi produk bawah pada tekanan reboiler hingga fraksi uap 0 (titik gelembung).

###### Langkah 9: Beban Panas {#langkah-9-beban-panas-.unnumbered}

**Beban panas kondensor** (negatif, pengeluaran panas):

Untuk kondensor total:



\[
Q_{C}=-\left(h_{L}-h_{V}^{\text{sat}}\right)\left(L+D\right)
\]


Untuk kondensor parsial:



\[
Q_{C}=-\left(h_{L}-h_{D}\right)L
\]


dengan $h_{L}$ adalah entalpi cairan jenuh pada tekanan kondensor dan $h_{V}^{\text{sat}}$ (atau $h_{D}$ ) adalah entalpi uap jenuh.

**Beban panas reboiler** (positif, masukan panas), dari neraca energi kolom secara keseluruhan:



\[
Q_{R}=D\,h_{D}+B\,h_{B}-F\,h_{F}-Q_{C}
\]


Semua entalpi dinyatakan dalam basis molar.

#### Kolom Distilasi Rigorous

##### Ikhtisar

Kolom Distilasi Rigorous adalah operasi unit yang memodelkan pemisahan campuran multikomponen menjadi dua aliran produk atau lebih dengan memanfaatkan perbedaan volatilitas komponen pada serangkaian tahap kesetimbangan. Berbeda dengan Kolom Shortcut, yang mengandalkan korelasi perkiraan (Fenske, Underwood, Gilliland), model rigorous menyelesaikan seluruh persamaan MESH (neraca Material, relasi kesetimbangan (Equilibrium), batasan penjumlahan (Summation), dan neraca panas (entalpi) (Heat)) secara simultan untuk setiap tahap.

Di DWSIM, Kolom Distilasi mendukung beberapa aliran umpan pada tahap sembarang, pengambilan samping cair dan uap, penukar panas antartahap, dan pump-around. Kolom dibatasi oleh kondensor di bagian atas dan reboiler di bagian bawah. Kolom juga dapat dikonfigurasi sebagai Absorber dengan Reboiler (*Reboiled Absorber*) (tanpa kondensor) atau Absorber dengan Refluks (*Refluxed Absorber*) (tanpa reboiler) untuk memodelkan seksi stripping dan pengayaan secara independen.

##### Struktur Kolom

Kolom distilasi rigorous terdiri dari $N$ tahap kesetimbangan yang diberi nomor dari atas ke bawah. Tahap 1 adalah kondensor dan tahap $N$ adalah reboiler. Setiap tahap $j$ menerima cairan dari tahap di atasnya ( $L_{j-1}$ ), uap dari tahap di bawahnya ( $V_{j+1}$ ), dan secara opsional aliran umpan ( $F_{j}$ ). Pengambilan samping cair dan uap ( $U_{j}$ dan $W_{j}$ , masing-masing) serta beban panas tahap ( $Q_{j}$ ) juga dapat ditentukan.

##### Persamaan MESH

Untuk setiap tahap $j$ dan setiap komponen $i$ , solver rigorous memenuhi sistem persamaan berikut:

- **Neraca material (M):**



\[
M_{i,j}=L_{j-1}\,x_{i,j-1}+V_{j+1}\,y_{i,j+1}+F_{j}\,z_{i,j}-(L_{j}+U_{j})\,x_{i,j}-(V_{j}+W_{j})\,y_{i,j}=0
\]


dengan $x_{i,j}$ dan $y_{i,j}$ adalah fraksi mol cair dan uap komponen $i$ pada tahap \$j\$, $z_{i,j}$ adalah komposisi umpan, $U_{j}$ adalah laju alir pengambilan samping cair, dan $W_{j}$ adalah laju alir pengambilan samping uap.

- **Relasi kesetimbangan (E):**



\[
E_{i,j}=y_{i,j}-\eta_{j}\,K_{i,j}\,x_{i,j}-(1-\eta_{j})\,y_{i,j}^{*}=0
\]


dengan $K_{i,j}$ adalah rasio kesetimbangan uap-cair yang dievaluasi oleh paket properti termodinamika yang dipilih dan $\eta_{j}$ adalah efisiensi tahap Murphree (default: 1.0 untuk tahap ideal).

- **Batasan penjumlahan (S):**



\[
S_{j}^{L}=\sum_{i=1}^{C}x_{i,j}-1=0\qquad\qquad S_{j}^{V}=\sum_{i=1}^{C}y_{i,j}-1=0
\]


- **Neraca energi (H):**



\[
H_{j}=L_{j-1}\,h_{j-1}^{L}+V_{j+1}\,h_{j+1}^{V}+F_{j}\,h_{j}^{F}-(L_{j}+U_{j})\,h_{j}^{L}-(V_{j}+W_{j})\,h_{j}^{V}-Q_{j}=0
\]


dengan $h^{L}$ , $h^{V}$ , dan $h^{F}$ adalah entalpi molar cairan, uap, dan umpan.

##### Jenis Kondensor

Kondensor kolom dapat dikonfigurasi dalam salah satu dari tiga mode:

| **Tipe** | **Deskripsi** |
|:---|:---|
| Kondensor Total | Semua uap atas dikondensasikan menjadi cairan. Distilat |
|  | ditarik sebagai cairan subdingin atau jenuh. Opsi |
|  | subpendinginan $\Delta T$ dapat ditentukan. |
| Kondensor Parsial | Hanya sebagian uap atas yang dikondensasikan. Distilat |
|  | ditarik sebagai uap yang setimbang dengan cairan refluks. |
| Refluks Total | Semua cairan terkondensasi dikembalikan ke kolom sebagai refluks. |
|  | Tidak ada produk distilat yang ditarik. |

Jenis Kondensor

Dua spesifikasi independen diperlukan untuk mendefinisikan kolom sepenuhnya: satu terkait dengan kondensor dan satu terkait dengan reboiler. Jenis spesifikasi yang tersedia adalah:

| **Jenis Spesifikasi** | **Deskripsi** |
|:---|:---|
| Beban Panas | Beban kondensor atau reboiler ($Q$, dalam W) |
| Laju Alir Molar Produk | Laju alir molar total distilat atau produk bawah (mol/s) |
| Laju Alir Massa Produk | Laju alir massa total distilat atau produk bawah (kg/s) |
| Laju Alir Molar Komponen | Laju alir molar komponen tertentu pada produk (mol/s) |
| Laju Alir Massa Komponen | Laju alir massa komponen tertentu pada produk (kg/s) |
| Fraksi Komponen | Fraksi mol atau massa komponen pada produk |
| Perolehan Komponen | Fraksi komponen umpan yang diperoleh pada produk (%) |
| Rasio Aliran | Rasio refluks ($L/D$) atau rasio boilup ($V/B$) |
| Suhu | Suhu tahap (K) |
| Perolehan Umpan | Perolehan umpan secara keseluruhan pada produk (%) |

Jenis Spesifikasi Kolom

##### Metode Penyelesaian

DWSIM menyediakan empat metode penyelesaian bawaan untuk kolom rigorous, yang masing-masing memiliki keunggulan berbeda:

| **Metode** | **Deskripsi** |
|:---|:---|
| Wang-Henke (Titik Gelembung) | Metode matriks tridiagonal klasik. Menggunakan suhu tahap $T_j$ dan laju alir uap $V_j$ sebagai variabel tear. Menyelesaikan neraca material terlinearisasi dengan algoritma Thomas dan memperbarui suhu melalui perhitungan titik gelembung. Paling sesuai untuk sistem dengan rentang didih sempit di mana suhu merupakan fungsi yang kuat dari komposisi. |
| Wang-Henke Termodifikasi | Varian yang ditingkatkan dari metode titik gelembung dengan perilaku konvergensi yang lebih baik untuk sistem sulit atau dengan rentang didih lebar. |
| Naphtali-Sandholm (Koreksi Simultan) | Menyelesaikan semua persamaan MESH secara simultan menggunakan metode Newton-Raphson dengan matriks Jacobian penuh. Lebih andal untuk sistem yang sangat tidak ideal, kolom dengan beberapa umpan dan pengambilan samping, serta masalah ketika metode titik gelembung gagal konvergen. |
| Burningham-Otto (Sum-Rates) | Memperbarui laju alir cair dari penjumlahan neraca material komponen bukan dari neraca energi. Dirancang untuk absorber dan stripper ketika profil suhu relatif datar dan metode titik gelembung berkondisi buruk. |

Metode Penyelesaian yang Tersedia

Solver eksternal (pihak ketiga) juga dapat didaftarkan melalui antarmuka plug-in.

Ketika metode titik gelembung (Wang-Henke dan Wang-Henke Termodifikasi) tidak konvergen, DWSIM mencoba langkah-langkah berikut secara berurutan dan berhenti pada langkah pertama yang konvergen:

- solver berjalan pada langkah suhu milik kolom itu sendiri (Fraksi Langkah Suhu (*Temperature Step Fraction*) pada parameter konvergensi) dan seluruh anggaran iterasinya;

- langkah suhu dikurangi menjadi 0.25 lalu 0.1, masing-masing percobaan dengan anggaran iterasi yang lebih kecil;

- jalur rentang didih lebar, yang menggerakkan suhu tahap dengan langkah Broyden; solusinya hanya diterima ketika titik gelembung tahap menutup dalam toleransi;

- kolom diselesaikan lagi dari perkiraan awal yang baru, yang dibangun dari produk yang dibagi berdasarkan volatilitas;

- solver Naphtali-Sandholm, dari perkiraan awal yang sama.

Peringatan pada log melaporkan setiap langkah. Ketika semua langkah gagal, galat solver titik gelembung dilaporkan. Kolom yang konvergen pada langkah pertama diselesaikan persis seperti sebelumnya.

##### Strategi Inisialisasi

Perkiraan awal yang baik sangat penting untuk konvergensi perhitungan kolom rigorous. DWSIM menawarkan empat skema inisialisasi:

- **Langsung:** Menggunakan spesifikasi masalah mentah tanpa modifikasi.

- **Nilai K Ideal:** Menginisialisasi rasio kesetimbangan dari hukum Raoult ( $K_{i}=P_{i}^{\text{sat}}/P$ ), yang menyediakan titik awal sederhana untuk profil komposisi.

- **Entalpi Ideal:** Menginisialisasi entalpi tahap dari aturan pencampuran ideal.

- **Nilai K dan Entalpi Ideal:** Menggabungkan kedua idealisasi untuk penyederhanaan awal yang paling luas.

Pengguna juga dapat memberikan perkiraan awal manual untuk suhu tahap, laju alir uap dan cair, serta komposisi. Jika opsi **Perbarui Otomatis Perkiraan Awal** (*Auto-Update Initial Estimates*) diaktifkan, solusi konvergen dari eksekusi sebelumnya disimpan dan digunakan kembali sebagai titik awal untuk perhitungan berikutnya.

##### Parameter Konvergensi

| **Parameter** | **Deskripsi** | **Bawaan** |
|:---|:---|:--:|
| Iterasi Maksimum | Batas atas iterasi solver | 100 |
| Toleransi Loop Internal | Kriteria konvergensi untuk loop dalam | $1 \times 10^{-5}$ |
| Toleransi Loop Eksternal | Kriteria konvergensi untuk loop luar | $1 \times 10^{-5}$ |
| Akselerasi Broyden | Gunakan metode Broyden untuk mempercepat | Aktif |
|  | pembaruan substitusi berturut-turut |  |

Pengaturan Konvergensi

Laporan konvergensi terperinci dapat dihasilkan secara opsional, yang mencatat norma galat pada setiap iterasi.

##### Properti Tahap

Setiap tahap kesetimbangan memiliki properti berikut yang dapat dikonfigurasi:

| **Properti** | **Deskripsi** | **Bawaan** |
|:---|:---|:--:|
| Tekanan ($P_j$) | Tekanan operasi tahap (Pa) | — |
| Efisiensi ($\eta_j$) | Efisiensi tray Murphree (0–1) | 1.0 |
| Beban Panas ($Q_j$) | Panas eksternal yang ditambahkan atau dikeluarkan (W) | 0 |
| Pengambilan Samping Cair ($U_j$) | Laju penarikan cairan (mol/s) | 0 |
| Pengambilan Samping Uap ($W_j$) | Laju penarikan uap (mol/s) | 0 |

Properti Tahap

Parameter hidrolik tray tambahan tersedia untuk desain terperinci: koefisien penurunan tekanan tray kering, luas lubang total, panjang downcomer, tinggi downcomer, dan koefisien persamaan aliran cair.

##### Koneksi

| **Port** | **Arah** | **Tipe** | **Deskripsi** |
|:---|:---|:---|:---|
| Umpan | Masukan | Material | Satu atau lebih umpan pada tahap mana pun |
| Distilat | Keluaran | Material | Produk cair atas (kondensor total) |
|  |  |  | atau produk uap atas (kondensor parsial) |
| Produk Bawah | Keluaran | Material | Produk cair bawah |
| Uap Atas | Keluaran | Material | Uap dari kondensor parsial (jika berlaku) |
| Pengambilan Samping Cair | Keluaran | Material | Cairan yang ditarik dari tahap antara |
| Pengambilan Samping Uap | Keluaran | Material | Uap yang ditarik dari tahap antara |
| Beban Panas Kondensor | Keluaran | Energi | Panas yang dikeluarkan oleh kondensor |
| Beban Panas Reboiler | Masukan | Energi | Panas yang dipasok ke reboiler |
| Penukar Antar-tahap | Masuk/Keluar | Energi | Beban pemanasan atau pendinginan tingkat tahap |

Koneksi Kolom Distilasi

##### Spesifikasi Sekunder<span id="sec:column-secondary-specs" label="sec:column-secondary-specs"></span>

Spesifikasi kondensor dan reboiler menetapkan besaran kolom itu sendiri: rasio refluks, laju produk, beban panas, komposisi. Menara kilang dioperasikan untuk memenuhi kualitas produk, seperti titik 95 % D86 solar atau titik nyala kerosin. Spesifikasi sekunder menetapkan kualitas ini secara langsung: masing-masing menyebutkan properti produk kolom dan nilai target, lalu menggerakkan salah satu variabel bebas kolom sampai produk mencapai target.

**Tempat menemukannya:** pada antarmuka Windows, buka editor kolom dan pilih tab Sekunder pada area spesifikasi. Pada antarmuka lintas platform, tab Sekunder berada di bawah Spesifikasi pada editor kolom. Setiap baris adalah satu spesifikasi, dengan kolom berikut:

- **Produk:** produk kolom tempat properti dibaca (distilat, uap atas, produk bawah, atau pengambilan samping).

- **Properti:** titik kurva distilasi seperti `D86 95%` atau `TBP 10%`, properti produk dari utilitas Kurva Distilasi (*Distillation Curves*) seperti `Flash Point (Closed Cup)` atau `Density @ 20 C` (Bagian [Kurva Distilasi dan Properti Produk Minyak Bumi](266-properti-lainnya.md#sec:distillation-curves)), atau ID properti aliran material mana pun.

- **Target dan toleransi:** nilai yang akan dicapai dan selisih terbesar yang dapat diterima darinya. Toleransi nol menggunakan 0.1 % dari target.

- **Variabel manipulasi:** nilai spesifikasi kondensor, nilai spesifikasi reboiler, atau laju alir molar pengambilan samping.

- **Minimum dan maksimum:** batas variabel manipulasi, dalam satuannya sendiri. Batas yang sama membiarkan variabel tanpa batas.

**Solusi:** spesifikasi sekunder membentuk loop luar di sekitar solver kolom, dan setiap evaluasi adalah penyelesaian kolom penuh. Loop dimulai dari kolom yang diselesaikan pada nilai variabel saat ini, membangun Jacobian dengan selisih hingga (langkah 2 % dari setiap variabel), dan mengambil langkah Newton, memperbarui Jacobian dengan Broyden setelah setiap langkah. Tidak ada variabel yang bergerak lebih dari setengah nilainya dalam satu langkah, dan langkah dibagi dua selama residu tidak turun. Properti setiap produk dievaluasi pada salinan produk pada suhu dan tekanan tahap, dengan perhitungan yang sama seperti utilitas Kurva Distilasi. Produk ditulis satu kali, dari solusi akhir.

**Aturan:** setiap variabel hanya melayani satu spesifikasi, dan jumlah spesifikasi aktif tidak boleh melebihi variabel bebas kolom (spesifikasi kondensor dan reboiler ditambah satu per pengambilan samping). Ketika target tidak tercapai dalam 30 iterasi, kolom mempertahankan solusi terdekat yang ditemukan dan peringatan menyebutkan spesifikasi yang terlewat. Iterasi dicantumkan pada log spesifikasi sekunder kolom. Ketika produk dan pengambilan samping semuanya ditentukan berdasarkan laju alir, neraca massa keseluruhan tidak menyisakan laju yang bebas bergerak: salah satu ujung kolom kemudian memerlukan rasio refluks atau beban panas sebagai spesifikasinya.

**Otomatisasi:** fluent API menambahkan spesifikasi dengan `WithSecondarySpec` pada builder kolom distilasi (target dan toleransi dalam satuan SI).

**Contoh** (*Example*)**:** pada menara minyak mentah atmosferik dengan pengambilan samping kerosin dan solar, spesifikasi D86 95 % kerosin = 259 °C dan D86 95 % solar = 377 °C, dengan menggerakkan kedua laju pengambilan samping, konvergen dalam 3 iterasi dan 7 penyelesaian kolom.

##### Dimensi Fisik

Kolom memperkirakan dimensi fisiknya dari solusi yang konvergen:

- **Diameter:** Diperkirakan dari lalu lintas uap dan cair maksimum menggunakan korelasi banjir.

- **Tinggi:** Dihitung sebagai $H=N_{s}\cdot\Delta h+h_{\text{top}}+h_{\text{bottom}}$ , dengan $\Delta h$ adalah jarak antartray (default 0.5 m), $h_{\text{top}}$ adalah ruang bebas atas (default 0.1 m), dan $h_{\text{bottom}}$ adalah tinggi sump bawah (default 0.5 m).

##### Mode Dinamis

Kolom Distilasi mendukung simulasi dinamis (bergantung waktu). Pada mode dinamis, solver melacak holdup cair dan uap pada setiap tahap dari waktu ke waktu menggunakan aliran akumulasi per tahap. Tiga parameter mengendalikan perubahan maksimum yang diizinkan per langkah waktu:

| **Parameter** | **Deskripsi** | **Bawaan** |
|:---|:---|:--:|
| Perubahan P maks. (%) | Perubahan tekanan maksimum per langkah | 10% |
| Perubahan L maks. (%) | Perubahan laju alir cair maksimum per langkah | 10% |
| Perubahan V maks. (%) | Perubahan laju alir uap maksimum per langkah | 10% |

Parameter Mode Dinamis

Kolom dapat diinisialisasi dari solusi keadaan tunaknya sebelum memulai eksekusi dinamis.

#### Kolom Absorpsi Rigorous

##### Ikhtisar

Kolom Absorpsi memodelkan operasi absorpsi gas-cair dan ekstraksi cair-cair menggunakan pendekatan rigorous tahap demi tahap. Kolom ini memiliki kerangka matematika dan kelas dasar yang sama dengan Kolom Distilasi tetapi beroperasi tanpa kondensor atau reboiler secara default. Produk atas keluar sebagai uap (pada mode absorpsi) dan produk bawah keluar sebagai cairan, tanpa refluks atau boilup yang dihasilkan secara internal. Pemisahan sepenuhnya didorong oleh kontak antara gas umpan dan pelarut.

##### Mode Operasi

Kolom Absorpsi mendukung dua mode operasi:

| **Mode** | **Deskripsi** |
|:---|:---|
| Absorber | Absorpsi gas-cair. Umpan gas masuk di dekat bagian bawah dan pelarut lean masuk di dekat bagian atas. Komponen yang larut berpindah dari fasa gas ke fasa cair saat kedua aliran mengalir berlawanan arah melalui tahap-tahap. Produk atas adalah gas yang telah dicuci (uap) dan produk bawah adalah pelarut rich (cair). |
| Extractor | Ekstraksi cair-cair. Dua umpan cair yang tidak bercampur saling bersentuhan berlawanan arah. Komponen berpindah di antara kedua fasa cair berdasarkan koefisien partisinya. Solver menggunakan perhitungan kesetimbangan cair-cair (LLE) dan memerlukan komposisi coba-coba untuk kedua fasa cair sebagai inisialisasi. |

Mode Operasi Kolom Absorpsi

##### Perbedaan dari Kolom Distilasi

| **Fitur** | **Kolom Distilasi** | **Kolom Absorpsi** |
|:---|:---|:---|
| Kondensor | Ada (Total, Parsial, atau Refluks Total) | Tidak ada |
| Reboiler | Ada | Tidak ada |
| Solver default | Wang-Henke (Titik Gelembung) | Burningham-Otto (Sum-Rates) |
| Produk atas | Distilat (cair atau uap) | Uap atas (atau cair |
|  |  | pada mode extractor) |
| Ekstraksi LLE | Tidak didukung | Didukung |
| Pengambilan samping | Didukung | Didukung |
| Mode dinamis | Didukung | Didukung |

Perbandingan: Kolom Distilasi vs. Kolom Absorpsi

Dua konfigurasi varian menjembatani kedua jenis kolom:

- **Absorber dengan Reboiler:** Kolom absorpsi dengan reboiler pada tahap bawah, yang digunakan untuk operasi stripping ketika pembangkitan uap tambahan diperlukan untuk melucuti komponen terlarut dari pelarut rich.

- **Absorber dengan Refluks:** Kolom absorpsi dengan kondensor pada tahap atas, yang digunakan ketika kondensasi parsial uap atas diperlukan untuk meningkatkan pemisahan.

##### Metode Penyelesaian

Kolom Absorpsi menggunakan metode penyelesaian berikut:

- **Burningham-Otto (Sum-Rates)**: metode default. Metode ini memperbarui laju alir cair dari penjumlahan neraca material komponen, yang sangat sesuai untuk absorber dan stripper ketika profil suhu hampir datar dan neraca energi berpengaruh lemah pada solusi. Jika kesulitan konvergensi muncul, solver secara otomatis mencoba lagi dengan relaksasi pembaruan suhu dan komposisi.

- **Naphtali-Sandholm (Koreksi Simultan)**: tersedia sebagai alternatif untuk sistem yang terkopel lebih kuat.

Untuk mode Extractor, solver memerlukan beberapa set komposisi coba-coba untuk kedua fasa cair. Solver mengiterasi setiap set perkiraan coba-coba sampai salah satunya menghasilkan konvergensi; jika semua percobaan gagal, perhitungan menghasilkan galat.

##### Koneksi

| **Port** | **Arah** | **Tipe** | **Deskripsi** |
|:---|:---|:---|:---|
| Umpan | Masukan | Material | Umpan gas dan pelarut pada tahap mana pun |
| Produk Atas | Keluaran | Material | Gas yang telah dicuci (uap) atau ekstrak (cair) |
| Produk Bawah | Keluaran | Material | Pelarut rich (cair) atau rafinat |
| Pengambilan Samping Cair | Keluaran | Material | Cairan dari tahap antara |
| Pengambilan Samping Uap | Keluaran | Material | Uap dari tahap antara |

Koneksi Kolom Absorpsi

##### Parameter Konvergensi

Kolom Absorpsi menggunakan pengaturan konvergensi yang sama dengan Kolom Distilasi:

| **Parameter** | **Deskripsi** | **Bawaan** |
|:---|:---|:--:|
| Iterasi Maksimum | Batas atas iterasi solver | 100 |
| Toleransi Konvergensi | Ambang norma galat untuk konvergensi | $1 \times 10^{-5}$ |
| Akselerasi Broyden | Mempercepat substitusi berturut-turut | Aktif |
| Buat Laporan | Keluarkan laporan konvergensi terperinci | Nonaktif |

Pengaturan Konvergensi Kolom Absorpsi

##### Properti Tahap

Setiap tahap pada Kolom Absorpsi memiliki properti yang dapat dikonfigurasi yang sama seperti pada Kolom Distilasi: tekanan, efisiensi Murphree, beban panas, dan laju pengambilan samping cair/uap. Parameter hidrolik tray (luas lubang, geometri downcomer, koefisien penurunan tekanan tray kering) juga tersedia untuk desain terperinci.

##### Mode Dinamis

Kolom Absorpsi mendukung simulasi dinamis dengan pelacakan akumulasi per tahap dan batasan perubahan maksimum (tekanan, laju alir cair, laju alir uap) yang sama seperti Kolom Distilasi. Aliran akumulasi produk bawah melacak holdup cair pada sump kolom. Kolom dapat diinisialisasi dari solusi keadaan tunaknya sebelum memulai eksekusi transien.

##### Catatan Penggunaan

Untuk absorpsi gas, hubungkan umpan gas ke tahap di dekat bagian bawah dan pelarut lean ke tahap di dekat bagian atas sehingga kedua fasa mengalir berlawanan arah.

- Untuk ekstraksi cair-cair, berikan komposisi coba-coba untuk kedua fasa cair pada perkiraan awal agar solver LLE lebih mudah konvergen.

- Jika solver Burningham-Otto gagal konvergen, coba metode Naphtali-Sandholm atau sesuaikan tekanan tahap dan profil suhu awal.

- Untuk aplikasi stripping yang memerlukan sumber panas di bagian bawah, gunakan varian **Absorber dengan Reboiler**. Untuk aplikasi yang memerlukan kondensasi parsial di bagian atas, gunakan varian **Absorber dengan Refluks**.

- Profil tekanan tahap harus ditentukan secara konsisten: DWSIM tidak menghitung penurunan tekanan hidrolik antartahap secara otomatis; pengguna harus menetapkan tekanan pada setiap tahap atau menentukan penurunan tekanan kolom secara keseluruhan.

#### Penukar Panas

Penukar Panas memodelkan perangkat pertukaran panas dua aliran dengan arus berlawanan. Penukar panas mendukung perubahan fasa (pendidihan, kondensasi) dan aliran multifasa di kedua sisi, dengan mengevaluasi perubahan entalpi dari paket properti yang dipilih untuk memperhitungkan efek panas laten dengan benar.

###### *Parameter Masukan* {#parameter-masukan-6-.unnumbered}

Penukar panas di DWSIM memiliki tujuh mode perhitungan:

1.  Hitung suhu keluaran fluida panas: Anda harus memberikan suhu keluaran fluida dingin dan luas pertukaran untuk menghitung suhu fluida panas.

2.  Hitung suhu keluaran fluida dingin: pada mode ini, DWSIM memerlukan suhu keluaran fluida panas dan luas pertukaran untuk menghitung suhu fluida dingin.

3.  Hitung kedua suhu: pada mode ini, DWSIM memerlukan luas pertukaran dan panas yang dipertukarkan untuk menghitung kedua suhu.

4.  Hitung luas: pada mode ini Anda harus memberikan HTC dan kedua suhu untuk menghitung luas pertukaran.

5.  Rating penukar Shell and Tube: pada mode ini Anda harus memberikan geometri penukar dan DWSIM akan menghitung suhu keluaran, penurunan tekanan pada shell dan tube, HTC keseluruhan, LMTD, dan luas pertukaran.

6.  Pinch-Point (selisih suhu minimum antara aliran keluaran)

7.  Tentukan Fraksi Uap Keluaran (Aliran 1 atau Aliran 2)

###### *Mode Perhitungan* {#mode-perhitungan-3-.unnumbered}

Semua mode perhitungan didasarkan pada persamaan laju perpindahan panas fundamental:



\[
Q=UA\Delta T_{ml},
\]


\
dengan: $Q$ = panas yang dipindahkan, $A$ = luas perpindahan panas (permukaan luar) dan $\Delta T_{ml}$ = Selisih Suhu Rata-rata Logaritmik (LMTD). Neraca energi untuk setiap aliran adalah:



\[
Q=\dot{m}\,\Delta H,
\]


\
dengan $\dot{m}$ adalah laju alir massa dan $\Delta H$ adalah perubahan entalpi spesifik antara keluaran dan masukan.

Bergantung pada mode yang dipilih, besaran yang tidak diketahui diselesaikan sebagai berikut:

1.  Hitung suhu keluaran fluida panas: HTC (Koefisien Perpindahan Panas), suhu keluaran fluida panas, beban panas, dan LMTD.

2.  Hitung suhu keluaran fluida dingin: HTC, suhu keluaran fluida dingin, beban panas, dan LMTD.

3.  Hitung kedua suhu: HTC, suhu keluaran fluida dingin dan panas, dan LMTD.

4.  Hitung luas: luas pertukaran dan LMTD.

5.  Rating penukar Shell and Tube: informasi geometri penukar.

###### ***Hasil*** {#hasil-1-.unnumbered}

Besaran keluaran yang dihitung oleh penukar panas bergantung pada mode yang dipilih:

1.  Hitung suhu keluaran fluida panas: HTC keseluruhan, suhu keluaran fluida panas, beban panas, dan LMTD.

2.  Hitung suhu keluaran fluida dingin: HTC keseluruhan, suhu keluaran fluida dingin, beban panas, dan LMTD.

3.  Hitung kedua suhu: HTC keseluruhan, suhu keluaran fluida dingin dan panas, dan LMTD.

4.  Hitung luas: luas pertukaran dan LMTD.

5.  Rating penukar Shell and Tube: luas, LMTD, faktor koreksi LMTD (F), HTC keseluruhan, suhu keluaran fluida panas, suhu keluaran fluida dingin, penurunan tekanan fluida panas (hanya shell/tube), penurunan tekanan fluida dingin (hanya shell/tube).

##### Deskripsi metode perhitungan

###### Shell and Tube

Metode perhitungan untuk Desain dan Rating Shell and Tube didasarkan pada metode Tinker ().

###### Persamaan Fundamental

Perpindahan panas $Q$ antara fluida panas dan dingin pada penukar panas shell and tube dapat dituliskan:



\[
Q=m_{t}C_{pt}(T_{t1}-T_{t2})
\]




\[
Q=m_{s}C_{ps}(T_{s1}-T_{s2})
\]




\[
Q=h_{i}A_{ti}(T_{t}-T_{ti})
\]




\[
Q=\frac{2k_{t}\pi nL}{\ln\frac{d_{e}}{d_{i}}}(T_{ti}-T_{te})
\]




\[
Q=h_{e}A_{te}(T_{te}-T_{s})
\]




\[
Q=UA_{te}\Delta T_{m}
\]


Kehilangan panas ke lingkungan tidak diperhitungkan.

Simbol:







$m_{t}$ laju alir sisi tube

$C_{pt}$ kapasitas panas rata-rata fluida sisi tube

$T_{t1}$ suhu fluida masukan sisi tube

$T_{t2}$ suhu fluida keluaran sisi tube

$m_{s}$ laju alir sisi shell

$C_{ps}$ kapasitas panas rata-rata fluida sisi shell

$T_{s1}$ suhu fluida masukan sisi shell

$T_{s2}$ suhu fluida keluaran sisi shell

$h_{i}$ koefisien film rata-rata pada dinding dalam tube

$A_{ti}$ luas pertukaran panas permukaan dalam tube

$T_{t}$ suhu fluida tube rata-rata

$T_{ti}$ suhu permukaan dalam tube rata-rata

$k_{t}$ konduktivitas termal tube

$L$ panjang total tube

$n$ jumlah total tube pada penukar

$d_{i}$ diameter dalam tube

$d_{e}$ diameter luar tube

$T_{te}$ suhu permukaan luar tube rata-rata

$h_{e}$ koefisien film rata-rata pada dinding luar tube

$A_{te}$ luas pertukaran panas permukaan luar tube

$T_{s}$ suhu rata-rata fluida sisi shell

$U$ koefisien pertukaran panas keseluruhan

$\triangle T_{m}$ selisih suhu rata-rata



Fluks massa $G_{t}$ untuk aliran sisi tube dapat dituliskan:



\[
G_{t}=\rho_{t}V_{t}=\frac{m_{t}}{\frac{n}{N_{t}}S_{ti}}
\]


dengan:







$\rho_{t}$ densitas fluida sisi tube

$V_{t}$ kecepatan aliran sisi tube

$N_{t}$ jumlah laluan tube

$S_{ti}$ luas penampang aliran silang dalam tube:


\[
S_{ti}=\frac{\pi d_{i}^{2}}{4}
\]



Fluks massa $G_{s}$ untuk aliran sisi shell dapat dituliskan:



\[
G_{s}=\frac{m_{b}}{S_{s}}
\]


dengan:







$m_{b}$ fraksi aliran total yang melintasi bundel tube

$S_{s}$ luas penampang aliran silang melalui bundel tube:





\[
S_{s}=C_{a}lD_{f}
\]


dengan:







$l$ jarak antara dua baffle yang berdekatan

$D_{f}$ diameter bundel





\[
C_{a}=C_{b}\frac{s-d_{e}}{s}
\]


dengan $s$ adalah laluan tube dan







$C_{b}=0.97$ untuk ▷ dan □

$C_{b}=1.37$ untuk ◇



Untuk menentukan koefisien film bagi aliran sisi shell, kita memiliki:



\[
G_{sh}=\frac{m_{s}}{S_{sh}}
\]




\[
S_{sh}=\frac{S_{s}M}{F_{h}}
\]




\[
F_{h}=\frac{1}{1+N_{h}\sqrt{\frac{D_{i}}{s}}}
\]








$S_{sh}$ luas penampang efektif untuk pertukaran panas

$F_{h}$ fraksi aliran total yang melintasi $S_{s}$



$M$ dan $N_{h}$ adalah faktor koreksi yang diperoleh dari tabel pada Gambar [1](#fig:Shell-side-heat-transfer), [2](#fig:Shell-side-pressure-drop), [3](#fig:Shell-side-heat-transfer-1), [4](#fig:Shell-side-pressure-drop-1), [5](#fig:Shell-side-heat-transfer-2), dan [6](#fig:Shell-side-pressure-drop-2).



<a id="fig:Shell-side-heat-transfer"></a>
![<span id="fig:Shell-side-heat-transfer" data-label="fig:Shell-side-heat-transfer"></span>Karakteristik perpindahan panas sisi shell untuk tata letak segitiga.](images/screens90/tinker1.png)

*Gambar 1: <span id="fig:Shell-side-heat-transfer" data-label="fig:Shell-side-heat-transfer"></span>Karakteristik perpindahan panas sisi shell untuk tata letak segitiga.*





<a id="fig:Shell-side-pressure-drop"></a>
![<span id="fig:Shell-side-pressure-drop" data-label="fig:Shell-side-pressure-drop"></span>Karakteristik penurunan tekanan sisi shell untuk tata letak segitiga.](images/screens90/tinker2.png)

*Gambar 2: <span id="fig:Shell-side-pressure-drop" data-label="fig:Shell-side-pressure-drop"></span>Karakteristik penurunan tekanan sisi shell untuk tata letak segitiga.*





<a id="fig:Shell-side-heat-transfer-1"></a>
![<span id="fig:Shell-side-heat-transfer-1" data-label="fig:Shell-side-heat-transfer-1"></span>Karakteristik perpindahan panas sisi shell untuk tata letak persegi.](images/screens90/tinker3.png)

*Gambar 3: <span id="fig:Shell-side-heat-transfer-1" data-label="fig:Shell-side-heat-transfer-1"></span>Karakteristik perpindahan panas sisi shell untuk tata letak persegi.*





<a id="fig:Shell-side-pressure-drop-1"></a>
![<span id="fig:Shell-side-pressure-drop-1" data-label="fig:Shell-side-pressure-drop-1"></span>Karakteristik penurunan tekanan sisi shell untuk tata letak persegi.](images/screens90/tinker4.png)

*Gambar 4: <span id="fig:Shell-side-pressure-drop-1" data-label="fig:Shell-side-pressure-drop-1"></span>Karakteristik penurunan tekanan sisi shell untuk tata letak persegi.*





<a id="fig:Shell-side-heat-transfer-2"></a>
![<span id="fig:Shell-side-heat-transfer-2" data-label="fig:Shell-side-heat-transfer-2"></span>Karakteristik perpindahan panas sisi shell untuk tata letak persegi terotasi.](images/screens90/tinker5.png)

*Gambar 5: <span id="fig:Shell-side-heat-transfer-2" data-label="fig:Shell-side-heat-transfer-2"></span>Karakteristik perpindahan panas sisi shell untuk tata letak persegi terotasi.*





<a id="fig:Shell-side-pressure-drop-2"></a>
![<span id="fig:Shell-side-pressure-drop-2" data-label="fig:Shell-side-pressure-drop-2"></span>Karakteristik penurunan tekanan sisi shell untuk persegi terotasi.](images/screens90/tinker6.png)

*Gambar 6: <span id="fig:Shell-side-pressure-drop-2" data-label="fig:Shell-side-pressure-drop-2"></span>Karakteristik penurunan tekanan sisi shell untuk persegi terotasi.*



###### Koefisien Perpindahan Panas Keseluruhan

HTC Keseluruhan $U$ diberikan oleh ekspresi



\[
U=\frac{1}{\frac{d_{e}}{h_{i}d_{i}}+\frac{R_{di}d_{e}}{d_{i}}+\frac{d_{e}}{2k_{t}}\ln\frac{d_{e}}{d_{i}}+R_{de}+\frac{1}{h_{e}}}
\]


dengan







$R_{di}$ tahanan akibat endapan pada permukaan dalam tube

$R_{de}$ tahanan akibat endapan pada permukaan luar tube



###### Selisih Suhu Rata-rata

Persamaan dasar perpindahan panas yang digunakan dalam desain penukar panas adalah



\[
U=\intop U\Delta TdA
\]


Suhu fluida tidak konstan, berubah pada setiap titik seiring panas berpindah dari fluida panas ke fluida dingin, sehingga selisih suhu antarfluida bervariasi di sepanjang penukar.

Terkait dengan variasi suhu adalah properti termal fluida dan material, yang berimplikasi pada variasi tahanan termal, dan dengan demikian pada koefisien keseluruhan $U$ .

Namun ketika merancang penukar, kita biasanya menghitung nilai rata-rata untuk $U$ , dan properti setiap fluida dievaluasi pada rata-rata aritmetika suhu ujung, dan nilai hasilnya diasumsikan konstan. Dengan demikian, kita dapat menuliskan:



\[
Q=UA\Delta T_{m}
\]


dengan



\[
\Delta T_{m}=\frac{1}{A}\intop_{0}^{A}\Delta TdA
\]


Dengan mengetahui bagaimana $\Delta T$ berubah di dalam penukar, ekspresi di atas dapat diintegrasikan, sehingga menghasilkan sesuatu seperti



\[
\Delta T_{m}=F\times LMTD
\]


dengan $LMTD$ adalah selisih suhu rata-rata log untuk kondisi penukar, yang dihitung seolah-olah penukar beraliran berlawanan, dengan hanya satu laluan shell dan satu laluan tube.

$F$ adalah faktor koreksi yang diberikan dalam rumus dan grafik seperti pada Gambar [7](#fig:Shell-side-heat-transfer-3), dengan P dan R diberikan oleh



\[
P=\frac{T_{t2}-T_{t1}}{T_{s1}-T_{t1}}
\]




\[
R=\frac{T_{s1}-T_{s2}}{T_{t2}-T_{t1}}
\]




<a id="fig:Shell-side-heat-transfer-3"></a>
![<span id="fig:Shell-side-heat-transfer-3" data-label="fig:Shell-side-heat-transfer-3"></span>Faktor koreksi untuk LMTD.](images/screens90/tinker7.png)

*Gambar 7: <span id="fig:Shell-side-heat-transfer-3" data-label="fig:Shell-side-heat-transfer-3"></span>Faktor koreksi untuk LMTD.*



###### Koefisien Film

Koefisien film $h_{e}$ diperoleh dari grafik pada Gambar [1](#fig:Shell-side-heat-transfer), [3](#fig:Shell-side-heat-transfer-1), dan [5](#fig:Shell-side-heat-transfer-2) sebagai fungsi dari bilangan Reynolds $Re_{h}$ dan $\nicefrac{s}{d_{e}}$ :



\[
Re_{h}=\frac{G_{sh}d_{e}}{\mu_{s}}
\]


###### Penurunan Tekanan Sisi Tube



\[
P_{1}-P_{2}=f_{D}\frac{L}{d_{i}}\frac{\rho_{t}V_{t}^{2}}{2}
\]




\[
\frac{1}{\sqrt{f_{d}}}=-2\log\left(\frac{\varepsilon/d_{i}}{3.7}+\frac{2.51}{Re\sqrt{f_{D}}}\right)
\]


Nilai awal untuk $f_{D}$ :



\[
f_{D0}=0.25\left[\log\left(\frac{\varepsilon/d_{i}}{3.7}+\frac{5.74}{\sqrt{Re}}\right)\right]^{-2}
\]


Koreksi viskositas:



\[
f_{Dc}=f_{D}\left(\frac{\mu_{ti}}{\mu_{t}}\right)^{0.14}
\]


###### Penurunan Tekanan Sisi Shell



\[
\Delta P_{s}=4f_{s}\frac{G_{sf}^{2}}{2\rho_{c}}C_{x}\left(1-\frac{H}{D_{i}}\right)\frac{D_{i}}{s}N'_{B}\left(1+\frac{Ys}{D_{i}}\right)\left(\frac{\mu_{te}}{\mu_{s}}\right)^{0.14}
\]








$C_{x}=1.154$ untuk susunan ▷

$C_{x}=1.0$ untuk susunan □

$C_{x}=1.414$ untuk susunan ◇



$\left(1+\frac{Ys}{D_{i}}\right)$ diperoleh dari grafik pada Gambar [1](#fig:Shell-side-heat-transfer), [3](#fig:Shell-side-heat-transfer-1), dan [5](#fig:Shell-side-heat-transfer-2). $N'_{B}$ adalah jumlah ruang di antara baffle dan diberikan oleh $N'_{B}=N_{B}+1$ dengan $N_{B}$ adalah jumlah baffle.

#### Pendingin Udara




![Model Pendingin Udara](images/screens80/aircooler.png)

*Model Pendingin Udara*



Pendingin Udara memodelkan penukar panas fin-fan tempat fluida proses mengalir melalui bundel tube dan udara sekitar menjadi media pendingin pada sisi shell (luar). Perhitungan didasarkan pada varian sederhana dari model perpindahan panas shell-and-tube.

###### *Parameter Masukan* {#parameter-masukan-7-.unnumbered}

Model Pendingin Udara di DWSIM memiliki tiga mode perhitungan:

- Tentukan Suhu Keluar: Anda harus memberikan suhu keluaran fluida dan DWSIM akan menghitung UA Keseluruhan dan Panas Dipertukarkan.

- Tentukan Geometri Tabung: pada mode ini Anda harus memberikan geometri tube dan DWSIM akan menghitung suhu keluaran, penurunan tekanan pada tube, HTC keseluruhan (U), LMTD, dan luas pertukaran. Mode perhitungan ini menggunakan versi sederhana dari metode Tinker untuk perhitungan penukar Shell and Tube, dengan modifikasi untuk koefisien perpindahan panas luar (konveksi).

- Tentukan UA Keseluruhan: pada mode ini Anda harus memberikan UA Keseluruhan dan DWSIM akan menghitung Panas Dipertukarkan dan Suhu Keluaran.

Anda dapat memberikan penurunan tekanan untuk fluida panas pada penukar hanya untuk mode 1 dan 3.

###### *Mode Perhitungan* {#mode-perhitungan-4-.unnumbered}

Pendingin Udara dihitung menggunakan persamaan laju perpindahan panas fundamental:



\[
Q=UA\Delta T_{ml},
\]


\
dengan: $Q$ = panas yang dipindahkan, $A$ = luas perpindahan panas (permukaan luar) dan $\Delta T_{ml}$ = Selisih Suhu Rata-rata Logaritmik (LMTD). Neraca energi untuk setiap aliran adalah:



\[
Q=\dot{m}\,\Delta H,
\]


\
dengan $\dot{m}$ adalah laju alir massa dan $\Delta H$ adalah perubahan entalpi spesifik antara keluaran dan masukan.

#### Pemisah Komponen

Pemisah Komponen adalah operasi unit neraca massa yang diidealkan, yang membagi komponen umpan di antara dua aliran produk sesuai fraksi pembagian atau laju alir absolut yang ditentukan pengguna. Tidak ada kesetimbangan termodinamika yang diselesaikan untuk pemisahan itu sendiri; setelah pembagian komponen diterapkan, neraca energi dan keadaan fasa aliran keluaran dihitung melalui perhitungan flash.

###### *Parameter Masukan* {#parameter-masukan-8-.unnumbered}

- Aliran yang ditentukan: menetapkan aliran tempat spesifikasi pemisahan akan diterapkan. ”0” sesuai dengan aliran Keluaran 1 (atas) dan ”1” sesuai dengan aliran Keluaran 2 (bawah).

###### ***Hasil*** {#hasil-2-.unnumbered}

- Ketidakseimbangan energi: Selisih antara entalpi aliran keluaran dan masukan. Pada beberapa kasus, hal ini dapat ditafsirkan sebagai energi yang diperlukan untuk melakukan pemisahan.

#### Pelat Orifis

Model ini mengimplementasikan standar ISO 5167 untuk flow meter pelat orifis tipis. Model ini menghitung tekanan diferensial melintasi orifis serta kehilangan tekanan permanen. Ketika digunakan bersama operasi logika Adjust, model ini dapat dipakai untuk menghitung balik laju alir aliran dari tekanan diferensial yang terukur.

###### *Parameter Masukan* {#parameter-masukan-9-.unnumbered}

- Tapping tekanan: pilih opsi yang sesuai dengan susunan tapping untuk pembacaan tekanan.

- Diameter orifis: diameter dalam pelat.

- Beta (d/D): rasio antara diameter dalam dan luar pelat.

- Faktor koreksi: pengali untuk laju alir massa yang digunakan dalam perhitungan penurunan tekanan melintasi orifis. Defaultnya adalah 1.

###### ***Hasil*** {#hasil-3-.unnumbered}

- Penurunan tekanan orifis: Penurunan tekanan melintasi orifis. Ini adalah nilai yang dibaca melalui tapping.

- Penurunan tekanan keseluruhan: kehilangan tekanan permanen setelah pemulihan tekanan hilir. Nilai ini selalu lebih kecil dari atau sama dengan tekanan diferensial orifis.

- Delta T: penurunan suhu melintasi orifis, dengan menganggap prosesnya merupakan ekspansi adiabatik.

#### Operasi Unit Kustom

Operasi Unit Kustom memungkinkan pengguna mendefinisikan logika perhitungan melalui skrip yang dijalankan di dalam metode Calculate() yang dipanggil oleh solver diagram alir. Hingga enam aliran material tersedia: tiga masukan dan tiga keluaran.

Bahasa yang didukung adalah IronPython, IronRuby, VBScript, dan JScript. Anda dapat menggunakan beberapa variabel referensi yang telah ditentukan di dalam skrip Anda, yang didefinisikan sebagai pintasan ke objek yang paling umum:







**ims1** Aliran Material Masukan pada slot 1 (instance kelas MaterialStream)

**ims2** Aliran Material Masukan pada slot 2 (instance kelas MaterialStream)

**ims3** Aliran Material Masukan pada slot 3 (instance kelas MaterialStream)

**oms1** Aliran Material Keluaran pada slot 1 (instance kelas MaterialStream)

**oms2** Aliran Material Keluaran pada slot 2 (instance kelas MaterialStream)

**oms3** Aliran Material Keluaran pada slot 3 (instance kelas MaterialStream)

**Me** Variabel referensi ke instance objek UO Kustom (kelas CustomUO UnitOperation)

**Flowsheet** Variabel referensi ke objek diagram alir yang aktif (kelas FormChild)

**Solver** Instance kelas solver diagram alir, digunakan untuk mengirim perintah ke kalkulator (kelas COMSolver)

**Spreadsheet** Variabel referensi ke objek Lembar Kerja.



#### Pemisah Padatan

Pemisah Padatan membagi aliran umpan multifasa menjadi produk cair dan produk padat, berdasarkan efisiensi pemisahan untuk setiap fasa yang ditentukan pengguna.

###### *Parameter Masukan* {#parameter-masukan-10-.unnumbered}

- Efisiensi Pemisahan Padatan: menentukan jumlah padatan pada aliran cair. Efisiensi 100% berarti aliran cair bebas dari padatan.

- Efisiensi Pemisahan Cairan: menentukan jumlah cairan pada aliran padatan. Efisiensi 100% berarti aliran padatan bebas dari cairan.

###### *Metode Perhitungan* {#metode-perhitungan-6-.unnumbered}

Pemisah padatan melakukan neraca massa komponen, dengan mendistribusikan fasa padat dan cair dari aliran masukan ke dua aliran produk terpisah sesuai efisiensi yang ditentukan.

#### Filter Cake Kontinu

Pada filter kontinu, umpan, filtrat, dan cake bergerak dengan laju tetap yang konstan. Jelas bahwa proses ini terdiri dari beberapa langkah berseri - pembentukan cake, pencucian, pengeringan, dan pembuangan - dan setiap langkah melibatkan perubahan kondisi yang progresif dan terus-menerus. Namun penurunan tekanan melintasi filter selama pembentukan cake dijaga konstan.

###### *Metode Perhitungan* {#metode-perhitungan-7-.unnumbered}

Untuk filter cake kontinu, persamaan yang menghubungkan karakteristik filter dengan laju produksi padatan adalah



\[
\frac{\dot{m_{c}}}{A_{T}}=\frac{\left[2c\alpha\triangle Pfn/\mu+\left(nR_{m}\right)^{2}\right]^{0,5}-nR_{m}}{\alpha},
\]








dengan:

$\dot{m_{c}}$ laju produksi padatan, $kg/s$

$A_{T}$ luas filter total, $m^{2}$

$\Delta P$ penurunan tekanan total, $Pa$

$f$ fraksi luas filter yang tersedia untuk pembentukan cake

$c$ konsentrasi padatan pada aliran padatan

$\alpha$ resistansi cake spesifik, $m/kg$

$R_{m}$ resistansi media filter, $m^{-1}$

$n$ kecepatan drum, $s^{-1}$



###### *Parameter Masukan dan Keluaran* {#parameter-masukan-dan-keluaran-.unnumbered}

- Resistansi Media Filter: resistansi aliran media filter;

- Resistansi Spesifik Cake: resistansi aliran cake spesifik;

- Waktu Siklus: waktu siklus filter.

- Kelembapan Relatif Cake: kelembapan cake filter dalam % basis basah;

- Mode Perhitungan Filter: Desain atau Simulasi. Jika ***Desain*** dipilih, DWSIM akan menghitung luas filter berdasarkan penurunan tekanan total. Jika ***Simulasi*** dipilih, DWSIM akan melakukan sebaliknya;

- Luas Total Filter: luas filter yang diukur tegak lurus terhadap arah aliran;

- Penurunan Tekanan: penurunan tekanan total melintasi filter (cake + media).

#### Operasi Unit Excel

Operasi Unit Excel (Spreadsheet) memungkinkan model perhitungan buatan pengguna diimplementasikan dalam buku kerja Microsoft Excel eksternal.

Setiap instans operasi unit ini dikaitkan dengan satu berkas Excel tersendiri yang mengikuti templat yang telah ditentukan. Pada setiap iterasi solver, DWSIM menuliskan data aliran masukan dan parameter buatan pengguna ke dalam buku kerja, memicu perhitungan lembar kerja, lalu membaca kembali hasilnya untuk mengisi aliran keluaran. Parameter buatan pengguna dapat ditransfer ke kedua arah. Hingga empat aliran material dapat dihubungkan ke sisi masukan maupun sisi keluaran. Sebuah aliran energi menerima energi yang dihitung dari neraca entalpi keseluruhan.

###### Parameter Perhitungan (*Calculation Parameters*)

Parameter perhitungan didefinisikan di dalam berkas definisi Excel sebagai parameter masukan.

**Editor:** menampilkan berkas Excel yang dikaitkan dengan operasi unit ini. Klik nama berkas untuk membuka editor unit. Setelah model lembar kerja dievaluasi, DWSIM menghitung neraca entalpi keseluruhan antara semua aliran masukan dan keluaran untuk menentukan kalor bersih yang ditambahkan atau dilepaskan. Parameter keluaran tambahan yang didefinisikan di dalam buku kerja juga dibaca kembali ke DWSIM.

**Tombol Cari:** untuk mencari berkas Excel yang akan dikaitkan dengan Operasi Unit

**Tombol Buat Baru** (***Create New***)**:** membuat berkas definisi baru dari templat bawaan. Berkas tersebut kemudian dapat dibuka dan diedit langsung di Excel; perubahan disimpan dari dalam Excel.

**Berkas definisi Excel:** berkas definisi Excel memiliki struktur tetap yang tidak boleh diubah. Jika tata letaknya diubah, DWSIM tidak dapat membaca dan menulis data dengan benar.

###### Tab Masukan

DWSIM menuliskan properti semua aliran masukan yang terhubung ke dalam area biru. Mulai dari baris 12 ke bawah, semua komponen beserta laju alir molarnya dicantumkan. Area merah berisi parameter yang diperlukan untuk perhitungan. Parameter ini ditampilkan di DWSIM sebagai “Parameter Perhitungan” di dalam tab properti ExcelUO. Anda dapat mencantumkan properti sebanyak yang Anda inginkan di sini. DWSIM mulai membaca daftar di bawah judul ke arah bawah sampai menemukan sel kosong. Setiap parameter memiliki nama, nilai, satuan, dan keterangan.

###### Tab Keluaran

Tab keluaran memiliki struktur yang sama dengan tab masukan. Laju alir molar setiap komponen dari setiap aliran keluaran harus ditulis ke dalam kolomnya oleh prosedur perhitungan buatan pengguna. Anda juga harus menghitung temperatur dan tekanan semua aliran yang meninggalkan unit. Entalpi setiap aliran dihitung oleh DWSIM secara otomatis setelah perhitungan Excel selesai.

###### Hasil

DWSIM menghitung neraca entalpi unit sebagai entalpi aliran keluaran dikurangi entalpi aliran masukan. Hasil perhitungan ini ditulis ke aliran energi. Setelah perhitungan di Excel selesai, DWSIM memeriksa neraca massa unit tersebut. Jika neraca massa tidak sesuai, DWSIM akan menampilkan pesan galat.

#### Operasi Unit Flowsheet (*Flowsheet Unit Operation*)

Operasi Unit Flowsheet (*Flowsheet Unit Operation*) memungkinkan Anda menjalankan berkas simulasi XML sebagai sebuah blok di dalam flowsheet lain. Hal ini berguna jika Anda memiliki simulasi besar dan ingin membaginya menjadi beberapa blok yang lebih kecil yang dapat dijalankan sebagai simulasi independen, sehingga pemeliharaan, modifikasi, dan perbaikan galat pada blok-blok kecil tersebut menjadi lebih mudah.

Transfer massa antar-flowsheet dilakukan per senyawa, yaitu setiap senyawa yang tidak cocok di kedua simulasi akan dihapus data alirnya di flowsheet dalam dan diabaikan di flowsheet luar. Massa ditransfer ke dan dari flowsheet dalam dengan mencocokkan masukan dan keluaran

Aliran Material (*Material Streams*) yang terhubung ke UO Flowsheet dengan aliran di flowsheet dalam. Selain informasi laju alir massa/mol, temperatur, tekanan, dan entalpi juga ditulis ke dan dibaca dari flowsheet dalam.

DWSIM menggunakan model Paket Properti (*Property Package*) yang didefinisikan di flowsheet dalam untuk melakukan neraca massa dan energi. Hanya pengaturan seperti perhitungan Parallel CPU dan Parallel GPU yang memengaruhi cara DWSIM melakukan perhitungan di dalam blok, karena DWSIM akan menggunakan parameter yang didefinisikan saat flowsheet dalam terakhir disimpan.

Anda dapat memilih Parameter/Properti dari objek di flowsheet dalam untuk dipaparkan ke flowsheet luar, sehingga parameter tersebut dapat digunakan dalam kasus Optimasi dan Analisis Sensitivitas (*Sensitivity Analysis*), blok Script, dan juga untuk ditampilkan di flowsheet luar.

###### Koneksi

Sepuluh port Aliran Material masukan dan sepuluh port keluaran tersedia untuk dihubungkan dengan Aliran Material dari flowsheet dalam.

Setelah menghubungkan aliran ke port, Anda harus membuka Panel Kendali (*Control Panel*) untuk memetakan aliran yang terhubung ke aliran di flowsheet dalam.

###### Parameter Perhitungan

**Berkas simulasi:** memilih berkas simulasi XML yang digunakan sebagai flowsheet dalam.

**Panel Kendali:** membuka Panel Kendali untuk menginisialisasi flowsheet, menentukan pemetaan aliran, memaparkan parameter masukan dan keluaran dari flowsheet dalam, serta menentukan mode transfer massa.

**Inisialisasi saat memuat:** jika bernilai true, flowsheet dalam diinisialisasi saat flowsheet utama dibuka.

**Perbarui data proses saat menyimpan:** ketika berkas simulasi utama disimpan, DWSIM akan memperbarui data proses dari flowsheet dalam di berkas XML yang dipilih. Hanya data proses objek yang dihitung oleh solver yang diperbarui. Pengaturan lainnya tetap tidak berubah.

**Alihkan pesan kalkulator:** menampilkan rincian perhitungan dari flowsheet dalam di jendela log flowsheet utama.

**Lihat diagram alir:** menampilkan PFD flowsheet dalam.

###### Parameter Masukan Terhubung

Bagian ini menampilkan parameter yang Anda pilih di panel kendali untuk digunakan sebagai parameter masukan di flowsheet luar. Parameter tersebut dapat diubah kapan saja dan akan memicu perhitungan blok flowsheet.

###### Parameter Keluaran Terhubung

Bagian ini menampilkan parameter yang Anda pilih di panel kendali untuk digunakan sebagai parameter keluaran di flowsheet luar. Parameter ini hanya dapat dibaca dan hanya diperbarui setelah blok flowsheet berhasil dihitung.

###### Hasil

**Galat neraca massa:** menampilkan galat neraca massa dalam %. Informasi ini berguna untuk mendeteksi aliran yatim di flowsheet dalam, yaitu aliran yang berfungsi sebagai aliran masukan atau keluaran di flowsheet dalam tetapi tidak terhubung ke aliran mana pun di flowsheet utama, karena hal ini dapat menyebabkan galat neraca massa yang besar.

**Panel Kendali:** gunakan Panel Kendali untuk menginisialisasi flowsheet. Hanya setelah inisialisasi Anda dapat membuat koneksi dan memaparkan parameter dari flowsheet dalam. Anda juga dapat menggunakan tombol “Inisialisasi/Muat Ulang” untuk memuat ulang berkas simulasi setelah Anda melakukan perubahan pada simulasi dengan membukanya di jendela DWSIM lain.

###### Melihat flowsheet dalam

Dengan mengklik tombol “Lihat Diagram Alir” di kisi properti, Anda dapat melihat flowsheet dalam, memeriksa properti objek, dan melihat tata letak keseluruhan. Anda tidak dapat mengubah apa pun di sini, sehingga setiap upaya untuk melakukannya akan menghasilkan galat.

#### Sel Bahan Bakar PEM




![Model Sel Bahan Bakar PEM](images/screens80/pemfc.png)

*Model Sel Bahan Bakar PEM*



**Sel bahan bakar membran pertukaran proton (PEMFC)**, juga dikenal sebagai sel bahan bakar membran elektrolit polimer (PEM), adalah jenis sel bahan bakar yang dikembangkan terutama untuk aplikasi transportasi, serta untuk aplikasi sel bahan bakar stasioner dan portabel. Ciri khasnya meliputi rentang temperatur/tekanan yang lebih rendah (50 hingga 100 °C) dan membran elektrolit polimer penghantar proton yang khusus. PEMFC menghasilkan listrik dan beroperasi dengan prinsip yang berkebalikan dengan elektrolisis PEM, yang mengonsumsi listrik.

Model Sel Bahan Bakar PEM di DWSIM merupakan antarmuka untuk **Model Statik Amphlett** dari **Pustaka Python OPEM** (<https://www.ecsim.ir/opem/>).

Model statik Amphlett telah digunakan untuk memprediksi kinerja sel bahan bakar membran pertukaran proton. Konsep utama dalam model statik Amphlett adalah tegangan Nernst, kehilangan polarisasi aktivasi, kehilangan polarisasi ohmik, dan kehilangan polarisasi konsentrasi. Model statik Amphlett memiliki pendekatan mekanistik dan empiris untuk menggambarkan kinerja sel bahan bakar membran pertukaran proton. Potensial standar ideal sel bahan bakar H2/O2 adalah 1.229 V dengan produk air cair. Potensial sel yang sebenarnya lebih rendah daripada potensial acuannya karena adanya kehilangan yang tidak reversibel.

Untuk informasi lebih lanjut tentang masukan dan keluaran model, silakan kunjungi [https://www.ecsim.ir/opem/doc/Static/Amphlett.html](this link).

#### Elektroliser Air (*Water Electrolyzer*)




![Model Elektroliser Air (<em>Water Electrolyzer</em>)](images/screens80/electrolyzer.png)

*Model Elektroliser Air (<em>Water Electrolyzer</em>)*



Elektrolisis air, juga dikenal sebagai pemisahan air secara elektrokimia, adalah proses menggunakan listrik untuk menguraikan air menjadi gas oksigen dan hidrogen melalui proses yang disebut elektrolisis. Gas hidrogen yang dilepaskan dengan cara ini dapat digunakan sebagai bahan bakar hidrogen, atau dicampur kembali dengan oksigen untuk membuat gas oksihidrogen, yang digunakan dalam pengelasan dan aplikasi lainnya.

Elektrolisis air memerlukan beda potensial minimum sebesar 1.23 volt, meskipun pada tegangan tersebut kalor eksternal dari lingkungan diperlukan.

###### Panduan Pengaturan dan Perhitungan {#panduan-pengaturan-dan-perhitungan-.unnumbered}

- Model Elektroliser Air memerlukan Air, Hidrogen, dan Oksigen yang ditambahkan ke simulasi dengan Air Cair hadir di aliran masukan.

- Parameter Masukan (*Input Parameters*): Tegangan Total dan Jumlah Sel.

- Parameter Keluaran (*Output Parameters*): Tegangan Sel, Arus, Transfer Elektron, dan Kalor Buangan.

- Setelah perhitungan, daya yang dihasilkan diarahkan ke aliran energi, sedangkan kalor buangan ditambahkan ke aliran material keluaran sehingga temperaturnya naik.

#### Turbin Hidroelektrik (*Hydroelectric Turbine*)




![Model Turbin Hidroelektrik (<em>Hydroelectric Turbine</em>)](images/screens80/hydroelectricturbine.png)

*Model Turbin Hidroelektrik (<em>Hydroelectric Turbine</em>)*



Turbin Hidroelektrik adalah mesin rotari yang mengubah energi kinetik dan energi potensial air menjadi kerja mekanik.

Turbin air dikembangkan pada abad ke-19 dan banyak digunakan sebagai tenaga industri sebelum adanya jaringan listrik. Saat ini, turbin air sebagian besar digunakan untuk pembangkitan tenaga listrik. Turbin air paling sering ditemukan di bendungan untuk membangkitkan tenaga listrik dari energi potensial air.

###### Panduan Pengaturan dan Perhitungan {#panduan-pengaturan-dan-perhitungan-1-.unnumbered}

- Model Turbin Hidroelektrik mengubah head dan kecepatan dari aliran masukan menjadi energi yang dapat digunakan oleh proses.

- Parameter masukan: Head Statis, Kecepatan Masuk, Kecepatan Keluar, dan Efisiensi.

- Parameter keluaran: Head Kecepatan, Head Total, Daya yang Dihasilkan.

- Daya yang dihasilkan dihitung dari



\[
P=\eta\,\rho\,g\,h\,q
\]


dengan:







$P$ daya yang dihasilkan (W)

$\eta$ efisiensi (0.00-1.00)

$\rho$ massa jenis fluida (kg/m3)

$g$ percepatan gravitasi (9.81 m/s2)

$h$ head total (m)



- Head total dihitung dari



\[
h=h_{s}+h_{v}
\]


dengan







$h_{s}$ head statis (m)

$h_{v}$ head kecepatan (m), dihitung dari





\[
h_{v}=\frac{v_{in}^{2}-v_{out}^{2}}{2g}
\]


#### Turbin Angin (*Wind Turbine*)




![Model Turbin Angin (<em>Wind Turbine</em>)](images/screens80/windturbine.png)

*Model Turbin Angin (<em>Wind Turbine</em>)*



Turbin angin adalah perangkat yang mengubah energi kinetik angin menjadi energi listrik. Ratusan ribu turbin besar dipasang dalam instalasi yang dikenal sebagai ladang angin. Turbin angin merupakan sumber energi terbarukan intermiten yang semakin penting, dan digunakan di banyak negara untuk menurunkan biaya energi serta mengurangi ketergantungan pada bahan bakar fosil.

###### Panduan Pengaturan dan Perhitungan {#panduan-pengaturan-dan-perhitungan-2-.unnumbered}

- Model Turbin Angin mengubah energi dari udara (angin) menjadi energi yang dapat digunakan oleh proses.

- Parameter masukan: Kecepatan Angin, Temperatur dan Tekanan Atmosfer, Kelembapan Relatif, Diameter Rotor, Efisiensi, dan Jumlah Unit.

- Parameter keluaran: Daya yang Dihasilkan, Daya Teoretis Maksimum, dan Massa Jenis Udara yang Dihitung.

- Kondisi atmosfer digunakan untuk menghitung massa jenis udara.

- Hukum kekekalan massa mengharuskan jumlah udara yang masuk dan keluar dari turbin sama. Sejalan dengan itu, hukum Betz menyatakan bahwa daya angin maksimum yang dapat diekstraksi oleh turbin angin adalah 16⁄27 (59.3%) dari laju kedatangan energi kinetik udara pada turbin (lihat [T̈he Physics of Wind Turbines Kira Grogg Carleton College, 2005, p. 8̈](http://apps.carleton.edu/campus/library/digitalcommons/assets/pacp_7.pdf)).

- Dengan demikian, daya keluaran teoretis maksimum mesin angin adalah 16/27 kali laju kedatangan energi kinetik udara pada luas cakram efektif mesin tersebut. Jika luas efektif cakram adalah $A$ , dan kecepatan angin $v$ , maka daya keluaran teoretis maksimum $P_{max}$ adalah:



\[
{\displaystyle P_{max}=\frac{16}{27}\frac{1}{2}\rho v^{3}A=\frac{8}{27}\rho v^{3}A},
\]


dengan $ρ$ adalah massa jenis udara. Daya yang sebenarnya dihasilkan diberikan oleh



\[
{\displaystyle P=}n\,\eta\,P_{max}
\]


#### Panel Surya (*Solar Panel*)




![Model Panel Surya (<em>Solar Panel</em>)](images/screens80/solarpanel.png)

*Model Panel Surya (<em>Solar Panel</em>)*



Panel sel surya, panel listrik surya, modul fotovoltaik (PV), atau panel surya adalah rakitan sel fotovoltaik yang dipasang dalam sebuah rangka untuk dipasang. Panel surya menggunakan sinar matahari sebagai sumber energi untuk menghasilkan listrik arus searah. Kumpulan modul PV disebut panel PV, dan sistem panel PV disebut larik (array). Larik pada sistem fotovoltaik memasok listrik surya ke peralatan listrik.

###### Panduan Pengaturan dan Perhitungan {#panduan-pengaturan-dan-perhitungan-3-.unnumbered}

- Panel Surya mengubah energi dari iradiasi matahari menjadi energi yang dapat digunakan oleh proses.

- Parameter masukan: Iradiasi Matahari (kW/m2), Luas Panel, Efisiensi Panel, dan Jumlah Panel.

- Parameter keluaran: Daya yang Dihasilkan.

- Daya yang Dihasilkan dihitung dari



\[
{\displaystyle P=}\eta\,n\,S\,A\,
\]


dengan







$P$ daya yang dihasilkan (kW)

$\eta$ efisiensi panel

$n$ jumlah panel

$S$ iradiasi matahari (kW/m2)

$A$ luas panel (m2)



#### Pemanas Api Langsung (*Fired Heater*)

##### Ikhtisar

Pemanas Api Langsung (*Fired Heater*), yang juga disebut tungku proses atau pemanas berapi langsung, adalah operasi unit yang digunakan secara luas dalam pengilangan minyak bumi dan proses petrokimia. Pemanas ini memindahkan kalor yang dilepaskan oleh pembakaran bahan bakar, biasanya gas bahan bakar kilang atau gas alam, ke fluida proses yang mengalir melalui pipa di dalam tungku.

Implementasi DWSIM ini memodelkan pemanas api langsung dua zona yang terdiri atas seksi radiasi, seksi shield (kejut) opsional, dan seksi konveksi, yang di bagian atasnya terdapat cerobong (stack). Model menerima dua aliran material sebagai masukan: fluida proses yang akan dipanaskan dan aliran gas bahan bakar. Model menghasilkan dua aliran keluaran: fluida proses yang telah dipanaskan dan gas buang.

##### Konfigurasi tungku yang didukung

Model mendukung tiga geometri tungku: silinder vertikal berapi dari bawah (cangkang silinder dengan kumparan pipa vertikal dan burner yang menyala dari lantai), kotak horizontal (kabin persegi panjang dengan lintasan pipa horizontal), dan kotak vertikal (kabin persegi panjang dengan lintasan pipa vertikal di sepanjang dinding samping dan burner yang menyala dari lantai, konfigurasi yang paling umum dalam pengilangan minyak bumi).

##### Mode operasi

Tungku dapat ditentukan dalam tiga mode. Dalam mode temperatur keluaran, pengguna menentukan temperatur keluaran proses yang diinginkan dan model menghitung konsumsi bahan bakar yang diperlukan. Dalam mode beban, pengguna menentukan total beban yang diserap dan model menghitung konsumsi bahan bakar serta temperatur keluaran proses. Dalam mode laju alir bahan bakar, pengguna menentukan laju alir aliran bahan bakar sebagai aliran material dan model menghitung beban yang diserap serta temperatur keluaran proses.

##### Koneksi

Operasi unit ini memiliki empat koneksi aliran. Masukan proses adalah aliran material yang membawa fluida proses dingin yang masuk ke seksi konveksi, dan memerlukan temperatur, tekanan, laju alir, dan komposisi. Masukan bahan bakar adalah aliran material yang membawa gas bahan bakar atau bahan bakar cair yang masuk ke burner, yang komposisinya digunakan untuk perhitungan pembakaran stoikiometris. Keluaran proses adalah aliran material yang membawa fluida proses panas yang keluar dari seksi radiasi. Keluaran gas buang adalah aliran material yang membawa produk pembakaran yang keluar dari seksi konveksi, dengan komposisi yang mencakup $CO_{2}$ , $H_{2}O$ , $N_{2}$ , $O_{2}$ , dan $SO_{2}$ .

##### Model Pembakaran

Model pembakaran menghitung pembakaran stoikiometris aliran bahan bakar berdasarkan komposisi molarnya. Setiap komponen yang dapat terbakar mengalami oksidasi sempurna.

###### Reaksi pembakaran

Untuk hidrokarbon umum $\text{C}_{n}\text{H}_{m}$ :



\[
\text{C}_{n}\text{H}_{m}+\left(n+\frac{m}{4}\right)\text{O}_{2}\rightarrow n\,\text{CO}_{2}+\frac{m}{2}\,\text{H}_{2}\text{O}
\]


Untuk hidrogen:



\[
\text{H}_{2}+\frac{1}{2}\,\text{O}_{2}\rightarrow\text{H}_{2}\text{O}
\]


Untuk karbon monoksida:



\[
\text{CO}+\frac{1}{2}\,\text{O}_{2}\rightarrow\text{CO}_{2}
\]


Untuk hidrogen sulfida:



\[
\text{H}_{2}\text{S}+\frac{3}{2}\,\text{O}_{2}\rightarrow\text{SO}_{2}+\text{H}_{2}\text{O}
\]


###### Komponen bahan bakar yang didukung

| **Komponen** | **Rumus** | $\nu_{\text{O}_{2}}$ | $\nu_{\text{CO}_{2}}$ | $\nu_{\text{H}_{2}\text{O}}$ | **LHV \[kJ/mol\]** |
|:---|:--:|:--:|:--:|:--:|:--:|
| Metana | CH$_{4}$ | 2.0 | 1 | 2 | 802.3 |
| Etana | C$_{2}$H$_{6}$ | 3.5 | 2 | 3 | 1427.8 |
| Propana | C$_{3}$H$_{8}$ | 5.0 | 3 | 4 | 2043.9 |
| n-Butana | C$_{4}$H$_{10}$ | 6.5 | 4 | 5 | 2657.3 |
| n-Pentana | C$_{5}$H$_{12}$ | 8.0 | 5 | 6 | 3272.1 |
| Hidrogen | H$_{2}$ | 0.5 | 0 | 1 | 241.8 |
| Karbon monoksida | CO | 0.5 | 1 | 0 | 283.0 |
| Hidrogen sulfida | H$_{2}$S | 1.5 | 0 | 1 | 518.0 |
| Etilena | C$_{2}$H$_{4}$ | 3.0 | 2 | 2 | 1323.1 |
| Propilena | C$_{3}$H$_{6}$ | 4.5 | 3 | 3 | 1926.4 |

Koefisien stoikiometris dan nilai kalor bawah untuk komponen bahan bakar yang didukung.

###### Kebutuhan udara

Total kebutuhan oksigen stoikiometris adalah:



\[
\dot{n}_{\text{O}_{2},\text{stoich}}=\sum_{i}\dot{n}_{f,i}\;\nu_{\text{O}_{2},i}
\]


dengan $\dot{n}_{f,i}$ adalah laju alir molar komponen bahan bakar $i$ , $\nu_{\text{O}_{2},i}$ adalah koefisien stoikiometris $\text{O}_{2}$ untuk komponen tersebut, dan penjumlahan dilakukan atas semua spesies yang dapat terbakar dalam aliran bahan bakar.

Laju alir molar udara yang sebenarnya, dengan memperhitungkan fraksi kelebihan udara $e_{a}$ , adalah:



\[
\dot{n}_{\text{air}}=\frac{\dot{n}_{\text{O}_{2},\text{stoich}}}{y_{\text{O}_{2},\text{air}}}\left(1+e_{a}\right)
\]


dengan $y_{\text{O}_{2},\text{air}}=0.2095$ adalah fraksi mol $\text{O}_{2}$ dalam udara kering dan $e_{a}$ adalah fraksi kelebihan udara (misalnya $e_{a}=0.15$ untuk kelebihan $15\%$ ). Komposisi udara diasumsikan $20.95\%$ $\text{O}_{2}$ , $78.08\%$ $\text{N}_{2}$ , dan $0.93\%$ $\text{Ar}$ berdasarkan basis molar, dengan kelembapan sekitar $1\%$ .

###### Kalor yang dilepaskan

Total kalor yang dilepaskan oleh pembakaran berdasarkan nilai kalor bawah adalah:



\[
Q_{\text{rel}}=\sum_{i}\dot{n}_{f,i}\cdot\text{LHV}_{i}
\]


dengan $\text{LHV}_{i}$ adalah nilai kalor bawah komponen bahan bakar $i$ dalam $\text{J}/\text{mol}$ .

###### Temperatur nyala adiabatik

Temperatur nyala adiabatik $T_{\text{flame}}$ diperoleh dengan menyelesaikan neraca entalpi secara iteratif:



\[
Q_{\text{rel}}+\dot{n}_{\text{air}}\int_{T_{\text{ref}}}^{T_{\text{air}}}C_{p,\text{air}}(T)\,dT=\sum_{j}\dot{n}_{fg,j}\int_{T_{\text{ref}}}^{T_{\text{flame}}}C_{p,j}(T)\,dT
\]


dengan $T_{\text{ref}}=298.15\;\text{K}$ adalah temperatur acuan, $T_{\text{air}}$ adalah temperatur masuk udara pembakaran, $C_{p,j}(T)$ adalah fungsi polinomial kapasitas panas untuk setiap spesies gas buang $j$ , dan $\dot{n}_{fg,j}$ adalah laju alir molar spesies gas buang $j$ . Model menggunakan iterasi Newton–Raphson untuk menyelesaikan $T_{\text{flame}}$ .

###### Korelasi kapasitas panas

Kapasitas panas molar $C_{p}$ \[ $\text{J}/(\text{mol}\cdot\text{K})$ \] dinyatakan sebagai polinomial orde ketiga dalam temperatur $T$ \[K\]:



\[
C_{p}(T)=a+bT+cT^{2}+dT^{3}
\]


dengan $a$ , $b$ , $c$ , dan $d$ adalah koefisien khusus tiap spesies yang tercantum dalam Tabel  [1](#tab:Cp_coefficients) .



<a id="tab:Cp_coefficients"></a>



| **Spesies** | $a$ | $b$ | $c$ | $d$ |
|:---|:--:|:--:|:--:|:--:|
| $\text{CO}_{2}$ | 22.26 | $5.981\times10^{-2}$ | $-3.501\times10^{-5}$ | $7.469\times10^{-9}$ |
| $\text{H}_{2}\text{O}$ | 32.24 | $1.924\times10^{-3}$ | $1.055\times10^{-5}$ | $-3.596\times10^{-9}$ |
| $\text{N}_{2}$ | 28.90 | $-1.571\times10^{-3}$ | $8.081\times10^{-6}$ | $-2.873\times10^{-9}$ |
| $\text{O}_{2}$ | 25.48 | $1.520\times10^{-2}$ | $-7.156\times10^{-6}$ | $1.312\times10^{-9}$ |
| $\text{SO}_{2}$ | 25.78 | $5.795\times10^{-2}$ | $-3.812\times10^{-5}$ | $8.612\times10^{-9}$ |
| $\text{Ar}$ | 20.786 | 0 | 0 | 0 |

Tabel 1: Koefisien polinomial untuk kapasitas panas molar $C_{p}$ \[$\text{J}/(\text{mol}\cdot\text{K})$\].



##### Model Seksi Radiasi (*Radiant Section*)

Seksi radiasi adalah zona perpindahan panas utama tempat fluida proses menyerap kalor terutama melalui radiasi termal dari gas pembakaran panas dan dinding refraktori. Model menggunakan metode Lobo–Evans (Lobo dan Evans, 1939).

###### Panjang berkas rata-rata

Panjang berkas rata-rata $L_{b}$ untuk volume gas pembakaran dihitung sebagai:



\[
L_{b}=0.9\times\frac{3.6\,V_{\text{chamber}}}{A_{\text{chamber}}}
\]


dengan $V_{\text{chamber}}$ adalah volume ruang \[ $\text{m}^{3}$ \] dan $A_{\text{chamber}}$ adalah total luas permukaan dalam \[ $\text{m}^{2}$ \]. Faktor $0.9$ adalah koreksi dari limit optis tipis ke panjang berkas rata-rata yang sebenarnya.

###### Emisivitas gas (metode Hottel)

Emisivitas total gas pembakaran $\varepsilon_{g}$ dihitung sebagai jumlah kontribusi dari $\text{CO}_{2}$ dan $\text{H}_{2}\text{O}$ dengan koreksi tumpang tindih $\Delta\varepsilon$ :



\[
\varepsilon_{g}=\varepsilon_{\text{CO}_{2}}+\varepsilon_{\text{H}_{2}\text{O}}-\Delta\varepsilon
\]


Emisivitas masing-masing $\varepsilon_{\text{CO}_{2}}$ dan $\varepsilon_{\text{H}_{2}\text{O}}$ merupakan fungsi hasil kali tekanan parsial dan panjang lintasan $pL$ \[ $\text{atm}\cdot\text{m}$ \] serta temperatur gas, yang dievaluasi dari korelasi Hottel yang disederhanakan. Koreksi tumpang tindih $\Delta\varepsilon$ memperhitungkan interferensi pita spektral antara $\text{CO}_{2}$ dan $\text{H}_{2}\text{O}$ :



\[
\Delta\varepsilon=0.02\;\frac{p_{\text{H}_{2}\text{O}}L}{(p_{\text{CO}_{2}}+p_{\text{H}_{2}\text{O}})L}\;\left(1-\frac{p_{\text{H}_{2}\text{O}}L}{(p_{\text{CO}_{2}}+p_{\text{H}_{2}\text{O}})L}\right)\;(p_{\text{CO}_{2}}+p_{\text{H}_{2}\text{O}})L
\]


dengan $p_{\text{CO}_{2}}$ dan $p_{\text{H}_{2}\text{O}}$ adalah tekanan parsial $\text{CO}_{2}$ dan $\text{H}_{2}\text{O}$ dalam gas buang \[atm\] dan $L$ adalah panjang berkas rata-rata $L_{b}$ \[m\].

###### Faktor pertukaran

Faktor pertukaran total $\mathcal{F}$ memperhitungkan susunan geometris pipa dan dinding refraktori menggunakan formulasi Lobo–Evans:



\[
\mathcal{F}=\frac{1}{\dfrac{1}{\varepsilon_{g}}+\dfrac{A_{cp}}{A_{cp}+A_{r}}\left(\dfrac{1}{\varepsilon_{t}}-1\right)}
\]


dengan $\varepsilon_{g}$ adalah emisivitas gas, $\varepsilon_{t}$ adalah emisivitas permukaan pipa (biasanya $0.9$ untuk baja teroksidasi), $A_{cp}$ adalah luas bidang dingin (luas proyeksi bank pipa seperti yang terlihat dari nyala api) \[ $\text{m}^{2}$ \], dan $A_{r}$ adalah luas refraktori yang terbuka \[ $\text{m}^{2}$ \].

###### Faktor luas bidang dingin (alfa)

Fraksi bidang pipa yang menangkap radiasi dicirikan oleh faktor alfa $\alpha$ , yang bergantung pada diameter luar pipa $D_{o}$ dan jarak pitch antarpusat pipa $S$ :



\[
\alpha=1-\left(1-\frac{D_{o}}{S}\right)\sqrt{1-\left(\frac{D_{o}}{S}\right)^{2}}-\frac{1}{\pi}\arcsin\left(\frac{D_{o}}{S}\right)
\]


Luas bidang dingin efektif kemudian adalah $A_{cp,\text{eff}}=\alpha\;A_{cp}$ , dengan $A_{cp}=N_{t}\;D_{o}\;L_{t}$ adalah total luas bidang proyeksi, $N_{t}$ adalah jumlah pipa, dan $L_{t}$ adalah panjang pipa efektif.

###### Perpindahan panas radiasi

Kalor yang diserap di seksi radiasi $Q_{\text{rad}}$ terdiri atas komponen radiatif yang dominan dan komponen konvektif yang kecil:



\[
Q_{\text{rad}}=\mathcal{F}\;\sigma\;A_{cp,\text{eff}}\left(T_{g,\text{mean}}^{4}-T_{t}^{4}\right)+h_{c,\text{rad}}\;A_{t}\left(T_{g,\text{mean}}-T_{t}\right)
\]


dengan $\sigma=5.67\times10^{-8}$ $\text{W}/(\text{m}^{2}\cdot\text{K}^{4})$ adalah konstanta Stefan–Boltzmann, $T_{g,\text{mean}}=(T_{\text{flame}}+T_{bw})/2$ adalah temperatur gas rata-rata di seksi radiasi, $T_{t}$ adalah temperatur permukaan pipa rata-rata \[K\], $A_{t}$ adalah total luas permukaan luar pipa $A_{t}=N_{t}\;\pi\;D_{o}\;L_{t}$ \[ $\text{m}^{2}$ \], dan $h_{c,\text{rad}}\approx11.4$ $\text{W}/(\text{m}^{2}\cdot\text{K})$ adalah koefisien konveksi alamiah di dalam ruang radiasi.

###### Temperatur bridgewall

Temperatur bridgewall $T_{bw}$ (temperatur gas pada keluaran seksi radiasi, yang masuk ke seksi konveksi) ditemukan melalui penyelesaian iteratif neraca energi:



\[
Q_{\text{rad}}+\dot{n}_{fg}\;C_{p,fg}(T_{bw})\;\left(T_{bw}-T_{\text{ref}}\right)=Q_{\text{rel}}\left(1-f_{\text{wall}}\right)
\]


dengan $\dot{n}_{fg}$ adalah total laju alir molar gas buang \[ $\text{mol}/\text{s}$ \], $C_{p,fg}(T_{bw})$ adalah kapasitas panas molar rata-rata campuran gas buang yang dievaluasi pada $T_{bw}$ \[ $\text{J}/(\text{mol}\cdot\text{K})$ \], $T_{\text{ref}}=298.15\;\text{K}$ adalah temperatur acuan, $Q_{\text{rel}}$ adalah total kalor yang dilepaskan oleh pembakaran \[W\], dan $f_{\text{wall}}$ adalah fraksi kehilangan kalor melalui dinding tungku (biasanya $0.02$ ). Iterasi dilakukan menggunakan metode Newton–Raphson.

###### Temperatur kulit pipa

Temperatur logam pipa rata-rata (temperatur kulit) $T_{\text{skin}}$ sangat penting untuk desain metalurgi dan dihitung dari model tahanan termal dari dalam ke luar:



\[
T_{\text{skin}}=T_{\text{process}}+\dot{q}_{\text{avg}}\left(\frac{D_{o}}{D_{i}\;h_{\text{int}}}+\frac{D_{o}}{2k_{w}}\ln\frac{D_{o}}{D_{i}}\right)
\]


dengan $T_{\text{process}}$ adalah temperatur fluida proses curah \[K\], $\dot{q}_{\text{avg}}=Q_{\text{rad}}/A_{t}$ adalah fluks kalor rata-rata \[ $\text{W}/\text{m}^{2}$ \], $D_{o}$ adalah diameter luar pipa \[m\], $D_{i}$ adalah diameter dalam pipa \[m\], $h_{\text{int}}$ adalah koefisien film internal fluida proses \[ $\text{W}/(\text{m}^{2}\cdot\text{K})$ \], dan $k_{w}$ adalah konduktivitas termal material dinding pipa \[ $\text{W}/(\text{m}\cdot\text{K})$ \].

Temperatur kulit maksimum $T_{\text{skin,max}}$ memperhitungkan variasi fluks kalor keliling dengan faktor $f_{\text{circ}}\approx1.5$ untuk pipa satu baris yang disandarkan pada refraktori:



\[
T_{\text{skin,max}}=T_{\text{process}}+f_{\text{circ}}\;\dot{q}_{\text{avg}}\left(\frac{D_{o}}{D_{i}\;h_{\text{int}}}+\frac{D_{o}}{2k_{w}}\ln\frac{D_{o}}{D_{i}}\right)
\]


##### Model Seksi Shield (*Shield Section*)

Seksi shield terdiri atas satu atau dua baris pipa polos (tanpa sirip) yang terletak di antara seksi radiasi dan seksi konveksi. Pipa-pipa ini menerima radiasi langsung dari ruang radiasi dan juga perpindahan panas konvektif dari gas buang yang melintasinya. Total beban yang diserap oleh shield $Q_{\text{shield}}$ adalah:



\[
Q_{\text{shield}}=f_{r}\;\varepsilon_{g}\;\sigma\;A_{\text{shield}}\left(T_{bw}^{4}-T_{t,s}^{4}\right)+h_{c,s}\;A_{\text{shield}}\left(T_{bw}-T_{t,s}\right)
\]


dengan $f_{r}$ adalah fraksi kalor radiasi yang mencapai shield (biasanya $0.08$ sampai $0.12$ ), $A_{\text{shield}}$ adalah total luas permukaan pipa di seksi shield \[ $\text{m}^{2}$ \], $T_{t,s}$ adalah temperatur permukaan pipa di shield \[K\], dan $h_{c,s}$ adalah koefisien konvektif untuk gas buang yang melintasi pipa shield \[ $\text{W}/(\text{m}^{2}\cdot\text{K})$ \].

Temperatur gas yang keluar dari shield $T_{g,\text{out,shield}}$ diperoleh dari neraca energi pada sisi gas:



\[
T_{g,\text{out,shield}}=T_{bw}-\frac{Q_{\text{shield}}}{\dot{n}_{fg}\;C_{p,fg}(T_{bw})}
\]


##### Model Seksi Konveksi (*Convection Section*)

Seksi konveksi memulihkan kalor tambahan dari gas buang ketika gas tersebut mengalir melintasi bank pipa (sering bersirip) sebelum keluar melalui cerobong. Model menggunakan korelasi Zukauskas untuk aliran silang melintasi bank pipa.

###### Koefisien perpindahan panas eksternal

Bilangan Nusselt $\text{Nu}$ untuk aliran silang melintasi bank pipa adalah:



\[
\text{Nu}=C_{1}\;C_{2}\;\text{Re}^{m}\;\text{Pr}^{0.36}
\]


dengan $\text{Re}=\rho_{g}\;V_{\max}\;D_{o}/\mu_{g}$ adalah bilangan Reynolds berdasarkan kecepatan maksimum $V_{\max}$ pada luas aliran minimum, $\text{Pr}=\mu_{g}\;C_{p,g}/(k_{g}\;M_{fg})$ adalah bilangan Prandtl gas buang, $\rho_{g}$ adalah massa jenis gas \[ $\text{kg}/\text{m}^{3}$ \], $\mu_{g}$ adalah viskositas dinamis \[ $\text{Pa}\cdot\text{s}$ \], $k_{g}$ adalah konduktivitas termal \[ $\text{W}/(\text{m}\cdot\text{K})$ \], dan konstanta $C_{1}$ dan $m$ bergantung pada rentang Reynolds dan susunan pipa seperti ditunjukkan pada Tabel  [2](#tab:zukauskas) .



<a id="tab:zukauskas"></a>



<table>
<caption>Tabel 2: Konstanta korelasi Zukauskas untuk aliran silang melintasi bank pipa.</caption>
<thead>
<tr>
<th style="text-align: left;"><strong>Rentang Re</strong></th>
<th colspan="2" style="text-align: center;"><strong>Sebaris</strong></th>
<th style="text-align: center;"></th>
<th colspan="2" style="text-align: center;"><strong>Selang-seling</strong></th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;"><span>2-3</span></td>
<td style="text-align: center;"><span class="math inline">\(C_{1}\)</span></td>
<td style="text-align: center;"><span class="math inline">\(m\)</span></td>
<td style="text-align: center;"></td>
<td style="text-align: center;"><span class="math inline">\(C_{1}\)</span></td>
<td style="text-align: center;"><span class="math inline">\(m\)</span></td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(\text{Re}&lt;500\)</span></td>
<td style="text-align: center;">0.9</td>
<td style="text-align: center;">0.4</td>
<td style="text-align: center;"></td>
<td style="text-align: center;">1.04</td>
<td style="text-align: center;">0.4</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(500\leq\text{Re}&lt;10^{3}\)</span></td>
<td style="text-align: center;">0.52</td>
<td style="text-align: center;">0.5</td>
<td style="text-align: center;"></td>
<td style="text-align: center;">0.71</td>
<td style="text-align: center;">0.5</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(10^{3}\leq\text{Re}&lt;2\times10^{5}\)</span></td>
<td style="text-align: center;">0.27</td>
<td style="text-align: center;">0.63</td>
<td style="text-align: center;"></td>
<td style="text-align: center;">0.35</td>
<td style="text-align: center;">0.63</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(\text{Re}\geq2\times10^{5}\)</span></td>
<td style="text-align: center;">0.033</td>
<td style="text-align: center;">0.8</td>
<td style="text-align: center;"></td>
<td style="text-align: center;">0.031</td>
<td style="text-align: center;">0.8</td>
</tr>
</tbody>
</table>



Faktor koreksi baris $C_{2}$ memperhitungkan jumlah baris pipa $N_{r}$ :



\[
C_{2}\approx0.70+0.30\;\frac{N_{r}}{20}\quad\text{for }N_{r}<20;\quad C_{2}=1\quad\text{for }N_{r}\geq20
\]


Koefisien perpindahan panas eksternal $h_{o}$ \[ $\text{W}/(\text{m}^{2}\cdot\text{K})$ \] kemudian adalah:



\[
h_{o}=\frac{\text{Nu}\;k_{g}}{D_{o}}
\]


dengan $k_{g}$ adalah konduktivitas termal gas buang \[ $\text{W}/(\text{m}\cdot\text{K})$ \] dan $D_{o}$ adalah diameter luar pipa \[m\].

###### Efisiensi sirip

Untuk pipa bersirip, efisiensi sirip anular $\eta_{f}$ dihitung menggunakan solusi Harper-Brown:



\[
\eta_{f}=\frac{\tanh(m\,r_{1}\,\phi)}{m\,r_{1}\,\phi}
\]


dengan parameter $m$ dan koreksi geometris $\phi$ didefinisikan sebagai:



\[
\begin{align}
m & =\sqrt{\frac{2\,h_{o}}{k_{f}\,t_{f}}}\\
\phi & =\left(\frac{r_{2}}{r_{1}}-1\right)\left(1+0.35\ln\frac{r_{2}}{r_{1}}\right)
\end{align}
\]


dengan $r_{1}=D_{o}/2$ adalah jari-jari luar pipa \[m\], $r_{2}=r_{1}+H_{f}$ jari-jari ujung sirip \[m\], $H_{f}$ tinggi sirip \[m\], $k_{f}$ konduktivitas termal material sirip \[ $\text{W}/(\text{m}\cdot\text{K})$ \], dan $t_{f}$ tebal sirip \[m\].

###### Koefisien perpindahan panas keseluruhan

Koefisien perpindahan panas keseluruhan $U$ \[ $\text{W}/(\text{m}^{2}\cdot\text{K})$ \] berdasarkan luas permukaan luar adalah:



\[
U=\frac{1}{\dfrac{1}{h_{o}\,\eta_{f}}+R_{\text{foul}}+\dfrac{D_{o}}{2k_{w}}\ln\dfrac{D_{o}}{D_{i}}+\dfrac{D_{o}}{D_{i}\,h_{\text{int}}}}
\]


dengan $h_{o}$ adalah koefisien perpindahan panas eksternal (sisi gas), $\eta_{f}$ adalah efisiensi sirip (sama dengan $1.0$ untuk pipa polos), $R_{\text{foul}}$ adalah tahanan pengotoran \[ $\text{m}^{2}\cdot\text{K}/\text{W}$ \] (biasanya $0.0002$ untuk layanan gas buang bersih), $k_{w}$ adalah konduktivitas termal dinding pipa \[ $\text{W}/(\text{m}\cdot\text{K})$ \], $D_{o}$ dan $D_{i}$ adalah diameter luar dan dalam pipa \[m\], dan $h_{\text{int}}$ adalah koefisien film internal (sisi proses) \[ $\text{W}/(\text{m}^{2}\cdot\text{K})$ \].

###### Perhitungan beban

Kalor yang dipindahkan di seksi konveksi $Q_{\text{conv}}$ \[W\] adalah:



\[
Q_{\text{conv}}=U\;A_{\text{eff}}\;\Delta T_{\text{lm}}
\]


dengan $A_{\text{eff}}$ adalah luas permukaan efektif (terbobot sirip) \[ $\text{m}^{2}$ \] dan $\Delta T_{\text{lm}}$ adalah beda temperatur rata-rata logaritmik untuk aliran berlawanan arah \[K\]:



\[
\Delta T_{\text{lm}}=\frac{\left(T_{g,\text{in}}-T_{p,\text{out}}\right)-\left(T_{g,\text{out}}-T_{p,\text{in}}\right)}{\ln\dfrac{T_{g,\text{in}}-T_{p,\text{out}}}{T_{g,\text{out}}-T_{p,\text{in}}}}
\]


Di sini $T_{g,\text{in}}$ adalah temperatur masuk gas ke bank konveksi (sama dengan $T_{g,\text{out,shield}}$ , keluaran seksi shield) \[K\], $T_{g,\text{out}}$ adalah temperatur keluar gas \[K\], $T_{p,\text{in}}$ adalah temperatur masuk fluida proses ke seksi konveksi \[K\], dan $T_{p,\text{out}}$ adalah temperatur fluida proses yang keluar dari seksi konveksi dan masuk ke seksi radiasi \[K\].

##### Model Draft

###### Draft alamiah

Draft yang tersedia $\Delta P_{\text{draft}}$ \[Pa\] dari cerobong dibangkitkan oleh perbedaan massa jenis antara udara ambien dan gas buang panas:



\[
\Delta P_{\text{draft}}=g\;H_{\text{stack}}\left(\rho_{\text{amb}}-\rho_{fg}\right)
\]


dengan $g=9.81$ $\text{m}/\text{s}^{2}$ adalah percepatan gravitasi, $H_{\text{stack}}$ adalah tinggi cerobong \[m\], $\rho_{\text{amb}}$ adalah massa jenis udara ambien \[ $\text{kg}/\text{m}^{3}$ \], dan $\rho_{fg}$ adalah massa jenis gas buang pada temperatur cerobong \[ $\text{kg}/\text{m}^{3}$ \], yang dihitung dari hukum gas ideal:



\[
\rho_{fg}=\frac{P\;M_{fg}}{R\;T_{\text{stack}}}
\]


dengan $P$ adalah tekanan absolut \[Pa\], $M_{fg}$ adalah massa molar rata-rata gas buang \[ $\text{kg}/\text{mol}$ \], $R=8.314$ $\text{J}/(\text{mol}\cdot\text{K})$ adalah konstanta gas universal, dan $T_{\text{stack}}$ adalah temperatur gas buang di cerobong \[K\]. Hukum gas ideal sesuai untuk perhitungan massa jenis gas buang dan udara ambien karena gas-gas ini berada pada tekanan mendekati atmosfer dan temperatur tinggi, sehingga faktor kompresibilitas $Z\approx1.000$ . Sebaliknya, massa jenis sisi proses diperoleh dari paket properti (lihat Penurunan Tekanan Sisi Proses di bawah).

###### Penurunan tekanan

Penurunan tekanan seksi konveksi $\Delta P_{\text{conv}}$ \[Pa\] diperkirakan menggunakan pendekatan bilangan Euler:



\[
\Delta P_{\text{conv}}=\text{Eu}\;N_{r}\;\frac{\rho_{g}\;V_{\max}^{2}}{2}
\]


dengan $\text{Eu}$ adalah bilangan Euler (kira-kira $1.0$ untuk susunan selang-seling dan $0.7$ untuk susunan sebaris), $N_{r}$ adalah jumlah baris pipa, $\rho_{g}$ adalah massa jenis gas pada temperatur konveksi rata-rata \[ $\text{kg}/\text{m}^{3}$ \], dan $V_{\max}$ adalah kecepatan gas maksimum pada penampang aliran minimum \[ $\text{m}/\text{s}$ \].

Kehilangan gesekan cerobong $\Delta P_{\text{stack}}$ \[Pa\] diperkirakan dengan persamaan Darcy–Weisbach:



\[
\Delta P_{\text{stack}}=f\;\frac{H_{\text{stack}}}{D_{\text{stack}}}\;\frac{\rho_{fg}\;V_{\text{stack}}^{2}}{2}
\]


dengan $f$ adalah faktor gesekan Darcy (biasanya $0.02$ ), $D_{\text{stack}}$ adalah diameter dalam cerobong \[m\], $\rho_{fg}$ adalah massa jenis gas buang pada kondisi cerobong \[ $\text{kg}/\text{m}^{3}$ \], dan $V_{\text{stack}}$ adalah kecepatan gas buang di dalam cerobong \[ $\text{m}/\text{s}$ \].

Draft bersih $\Delta P_{\text{net}}$ \[Pa\] adalah:



\[
\Delta P_{\text{net}}=\Delta P_{\text{draft}}-\Delta P_{\text{conv}}-\Delta P_{\text{rad}}-\Delta P_{\text{stack}}
\]


dengan $\Delta P_{\text{rad}}$ adalah penurunan tekanan melintasi ruang radiasi (biasanya kecil, sekitar $5\;\text{Pa}$ untuk kotak api terbuka). Nilai $\Delta P_{\text{net}}$ yang positif menunjukkan bahwa sistem bersifat draft sendiri; nilai negatif berarti draft paksa atau draft induksi diperlukan.

##### Efisiensi Termal (*Thermal Efficiency*)

Efisiensi termal keseluruhan $\eta$ adalah:



\[
\eta=1-\frac{Q_{\text{stack}}}{Q_{\text{rel}}}-f_{\text{wall}}
\]


dengan $Q_{\text{rel}}$ adalah total kalor yang dilepaskan oleh pembakaran \[W\], $f_{\text{wall}}$ adalah fraksi kehilangan dinding, dan kehilangan cerobong $Q_{\text{stack}}$ \[W\] adalah:



\[
Q_{\text{stack}}=\dot{n}_{fg}\;C_{p,fg}(T_{\text{stack}})\;\left(T_{\text{stack}}-T_{\text{amb}}\right)
\]


dengan $\dot{n}_{fg}$ adalah total laju alir molar gas buang \[ $\text{mol}/\text{s}$ \], $C_{p,fg}(T_{\text{stack}})$ adalah kapasitas panas molar rata-rata gas buang yang dievaluasi pada temperatur cerobong \[ $\text{J}/(\text{mol}\cdot\text{K})$ \], $T_{\text{stack}}$ adalah temperatur keluar gas buang \[K\], dan $T_{\text{amb}}$ adalah temperatur ambien \[K\]. Efisiensi termal tipikal untuk tungku proses yang dirancang dengan baik berkisar dari $80\%$ sampai $92\%$ , bergantung pada temperatur cerobong dan kelebihan udara.

##### Emisi

###### $CO_{2}$ dan $SO_{2}$

Keduanya dihitung langsung dari stoikiometri pembakaran:



\[
\begin{align}
\dot{m}_{\text{CO}_{2}} & =\dot{n}_{\text{CO}_{2}}\;M_{\text{CO}_{2}}\\
\dot{m}_{\text{SO}_{2}} & =\dot{n}_{\text{SO}_{2}}\;M_{\text{SO}_{2}}
\end{align}
\]


dengan $\dot{n}_{\text{CO}_{2}}$ dan $\dot{n}_{\text{SO}_{2}}$ adalah laju alir molar dari model pembakaran \[ $\text{mol}/\text{s}$ \], $M_{\text{CO}_{2}}=0.04401$ $\text{kg}/\text{mol}$ adalah massa molar karbon dioksida, dan $M_{\text{SO}_{2}}=0.06406$ $\text{kg}/\text{mol}$ adalah massa molar belerang dioksida.

###### $NO_{x}$

Pembentukan $\text{NO}_{x}$ diperkirakan menggunakan korelasi empiris yang memperhitungkan temperatur nyala puncak $T_{\text{flame}}$ dan konsentrasi oksigen berlebih $y_{\text{O}_{2}}$ :



\[
C_{\text{NO}_{x}}\;\text{[mg/Nm}^{3}\text{]}=4.0\times10^{-8}\;\exp\left(0.01\;T_{\text{flame}}\right)\;\sqrt{y_{\text{O}_{2}}\times100}
\]


dengan $T_{\text{flame}}$ adalah temperatur nyala adiabatik \[K\] dan $y_{\text{O}_{2}}$ adalah fraksi mol $\text{O}_{2}$ berlebih dalam gas buang. Ini adalah perkiraan sederhana yang sesuai untuk burner berbahan bakar gas konvensional. Untuk kinerja burner $\text{NO}_{x}$ rendah, pengguna sebaiknya merujuk pada data produsen.

###### Penurunan Tekanan Sisi Proses

Penurunan tekanan melalui pipa proses $\Delta P_{\text{process}}$ \[Pa\] dihitung menggunakan persamaan Darcy–Weisbach dengan koreksi untuk belokan balik:



\[
\Delta P_{\text{process}}=f\;\frac{L_{\text{total}}+L_{\text{eq,bends}}}{D_{i}}\;\frac{\rho_{p}\;V_{p}^{2}}{2}
\]


dengan $f$ adalah faktor gesekan Darcy, $L_{\text{total}}=L_{\text{tube}}\times N_{\text{passes}}$ adalah total panjang pipa \[m\], $L_{\text{eq,bends}}=(N_{\text{passes}}-1)\times30\;D_{i}$ adalah panjang ekuivalen untuk belokan balik \[m\], $D_{i}$ adalah diameter dalam pipa \[m\], $\rho_{p}$ adalah massa jenis fluida proses \[ $\text{kg}/\text{m}^{3}$ \] yang diperoleh dari paket properti (massa jenis fasa keseluruhan aliran masukan proses), $V_{p}$ adalah kecepatan fluida proses di dalam pipa \[ $\text{m}/\text{s}$ \], $L_{\text{tube}}$ adalah panjang pipa efektif per lintasan \[m\], dan $N_{\text{passes}}$ adalah jumlah lintasan fluida proses melalui tungku. Kecepatan fluida proses dihitung sebagai:



\[
V_{p}=\frac{\dot{m}_{p}}{\rho_{p}\;A_{\text{flow}}}
\]


dengan $\dot{m}_{p}$ adalah total laju alir massa proses \[ $\text{kg}/\text{s}$ \] dan $A_{\text{flow}}=N_{\text{tubes/pass}}\;\pi\;D_{i}^{2}/4$ adalah total luas penampang aliran per lintasan \[ $\text{m}^{2}$ \]. Penggunaan massa jenis dari paket properti memastikan perkiraan penurunan tekanan yang benar untuk fluida proses fasa cair maupun gas, termasuk layanan bertekanan tinggi atau superkritis yang tidak akurat jika menggunakan hukum gas ideal.

##### Algoritma Penyelesaian

Prosedur perhitungan keseluruhan mengikuti langkah-langkah berikut:

1.  Baca properti aliran masukan proses dan masukan bahan bakar (temperatur, tekanan, laju alir, komposisi).

2.  Berdasarkan mode operasi, perkirakan laju alir bahan bakar atau temperatur keluaran.

3.  Hitung stoikiometri pembakaran, kalor yang dilepaskan $Q_{\text{rel}}$ , dan temperatur nyala adiabatik $T_{\text{flame}}$ .

4.  Asumsikan pembagian awal beban radiasi/konveksi ( $70/30$ ).

5.  Iterasikan model seksi radiasi untuk menemukan temperatur bridgewall $T_{bw}$ .

6.  Hitung beban seksi shield $Q_{\text{shield}}$ dan temperatur keluar gas $T_{g,\text{out,shield}}$ .

7.  Hitung beban seksi konveksi $Q_{\text{conv}}$ , temperatur keluar gas $T_{g,\text{out}}$ , dan koefisien keseluruhan $U$ .

8.  Perbarui pembagian beban dan temperatur proses antara; ulangi dari langkah 5 sampai konvergen (perubahan temperatur $<0.5\;\text{K}$ antar-iterasi).

9.  Hitung draft $\Delta P_{\text{net}}$ , emisi ( $\dot{m}_{\text{CO}_{2}}$ , $\dot{m}_{\text{SO}_{2}}$ , $C_{\text{NO}_{x}}$ ), dan efisiensi termal $\eta$ .

10. Perbarui semua aliran keluaran.

Konvergensi biasanya tercapai dalam $10$ sampai $30$ iterasi luar dengan faktor sub-relaksasi $0.4$ demi stabilitas.

##### Parameter Masukan (*Input Parameters*)



<a id="tab:radiant_params"></a>



| **Parameter** | **Deskripsi** | **Satuan** |
|:---|:---|:--:|
| Length | Panjang dalam ruang | m |
| Width | Lebar dalam ruang | m |
| Height | Tinggi dalam ruang | m |
| TubeOuterDiameter | Diameter luar pipa ($D_{o}$) | m |
| TubeWallThickness | Tebal dinding pipa | m |
| TubeEffectiveLength | Panjang pipa yang dipanaskan ($L_{t}$) | m |
| NumberOfTubes | Total pipa di seksi radiasi ($N_{t}$) | – |
| NumberOfPasses | Lintasan fluida proses ($N_{\text{passes}}$) | – |
| TubePitch | Jarak antarpusat ($S$) | m |
| TubeToWallDistance | Pusat pipa ke dinding refraktori | m |
| TubeThermalConductivity | Konduktivitas material pipa ($k_{w}$) | $\text{W}/(\text{m}\cdot\text{K})$ |
| TubeEmissivity | Emisivitas permukaan pipa teroksidasi ($\varepsilon_{t}$) | – |
| RefractoryEmissivity | Emisivitas dinding refraktori | – |
| RefractoryThickness | Tebal lapisan refraktori | m |

Tabel 3: Parameter geometri seksi radiasi.





<a id="tab:convection_params"></a>



| **Parameter** | **Deskripsi** | **Satuan** |
|:---|:---|:--:|
| TubeOuterDiameter | Diameter luar pipa ($D_{o}$) | m |
| TubeWallThickness | Tebal dinding pipa | m |
| TubeEffectiveLength | Panjang pipa | m |
| NumberOfTubes | Total pipa | – |
| NumberOfRows | Baris pipa tegak lurus aliran gas ($N_{r}$) | – |
| NumberOfPasses | Lintasan fluida proses | – |
| TransversePitch | Pitch tegak lurus aliran gas ($S_{T}$) | m |
| LongitudinalPitch | Pitch searah aliran gas ($S_{L}$) | m |
| Arrangement | Sebaris atau selang-seling | – |
| FinType | Polos, sirip padat, atau sirip bergerigi | – |
| FinHeight | Tinggi sirip dari permukaan pipa ($H_{f}$) | m |
| FinThickness | Tebal sirip ($t_{f}$) | m |
| FinDensity | Jumlah sirip per satuan panjang | $1/\text{m}$ |
| FinThermalConductivity | Konduktivitas material sirip ($k_{f}$) | $\text{W}/(\text{m}\cdot\text{K})$ |

Tabel 4: Parameter geometri seksi konveksi.





<a id="tab:stack_params"></a>



| **Parameter** | **Deskripsi** | **Satuan** |
|:---|:---|:--:|
| StackHeight | Tinggi cerobong ($H_{\text{stack}}$) | m |
| StackInnerDiameter | Diameter dalam cerobong ($D_{\text{stack}}$) | m |
| AmbientTemperature | Temperatur udara sekitar ($T_{\text{amb}}$) | K |
| AmbientPressure | Tekanan atmosfer ($P$) | Pa |
| ExcessAir | Fraksi kelebihan udara ($e_{a}$, misalnya $0.15=15\%$) | – |
| WallHeatLossFraction | Kehilangan kalor sebagai fraksi dari $Q_{\text{rel}}$ ($f_{\text{wall}}$) | – |
| DraftType | Alamiah, paksa, atau induksi | – |

Tabel 5: Parameter cerobong dan parameter operasi umum.



##### Variabel Keluaran (*Output Variables*)

Model melaporkan hasil berikut: total beban yang diserap $Q_{\text{total}}$ \[W\], efisiensi termal $\eta$ \[ $\%$ \], konsumsi bahan bakar \[ $\text{kg}/\text{s}$ \], temperatur bridgewall $T_{bw}$ \[K\], temperatur kulit pipa rata-rata dan maksimum $T_{\text{skin}}$ dan $T_{\text{skin,max}}$ \[K\], fluks kalor rata-rata dan maksimum $\dot{q}_{\text{avg}}$ dan $\dot{q}_{\max}$ \[ $\text{W}/\text{m}^{2}$ \], temperatur keluar gas buang $T_{g,\text{out}}$ \[K\], draft tersedia dan draft bersih $\Delta P_{\text{draft}}$ dan $\Delta P_{\text{net}}$ \[Pa\], kecepatan gas cerobong $V_{\text{stack}}$ \[ $\text{m}/\text{s}$ \], laju emisi $\text{CO}_{2}$ $\dot{m}_{\text{CO}_{2}}$ \[ $\text{kg}/\text{h}$ \], laju emisi $\text{SO}_{2}$ $\dot{m}_{\text{SO}_{2}}$ \[ $\text{g}/\text{h}$ \], konsentrasi $\text{NO}_{x}$ $C_{\text{NO}_{x}}$ \[ $\text{mg}/\text{Nm}^{3}$ \], dan profil temperatur lengkap di semua seksi.

#### Adsorber Zeolit (*Zeolite Adsorber*)

##### Ikhtisar

**Adsorber Zeolit** (*Zeolite Adsorber*) adalah operasi unit adsorpsi fasa gas serba guna yang memodelkan pemisahan campuran gas multikomponen pada adsorben zeolit (atau mikropori lainnya). Model ini mendukung dua mode operasi:

- **Mode kesetimbangan**: perhitungan shortcut keadaan tunak berdasarkan kapasitas kerja pada kondisi adsorpsi dan desorpsi yang ditentukan.

- **Mode Siklus PSA** (*PSA Cycle*): siklus adsorpsi ayunan tekanan (atau ayunan temperatur) Skarstrom empat langkah yang disederhanakan, yang menghasilkan laju alir rafinat dan desorbat rata-rata siklus.

Tersedia tiga keluarga isoterm: Langmuir situs tunggal, Langmuir dua situs (DSL), dan Freundlich. Kompetisi multikomponen ditangani melalui aturan pencampuran Langmuir yang diperluas (kompetitif) dan DSL.

##### Topologi Aliran

Operasi unit ini memiliki port sambungan berikut:







| **Port** | **Arah** | **Deskripsi** |
|:---|:---|:---|
| Feed Gas In | Masukan (material) | Aliran umpan gas campuran |
| Raffinate Out | Keluaran (material) | Produk yang kurang atau tidak teradsorpsi |
| Desorbate Out | Keluaran (material) | Produk teradsorpsi (gas regenerasi) |



##### Model Isoterm {#sec:isotherms}

Semua perhitungan isoterm menggunakan tekanan parsial $p_i = y_i P$ sebagai variabel bebas, dengan $y_i$ adalah fraksi mol komponen $i$ dan $P$ adalah tekanan total. Muatan dinyatakan dalam mol kg$^{-1}$ (mol adsorbat per kg adsorben kering).

###### Ketergantungan Konstanta Afinitas pada Temperatur

Untuk model Langmuir dan DSL, konstanta afinitas mengikuti hubungan van’t Hoff:


<a id="eq:vantHoff"></a>

\[
b_i(T) = b_{0,i} \exp\!\left(\frac{\Delta H_i}{R T}\right)\tag{1}
\]


dengan $b_{0,i}$ adalah faktor pra-eksponensial (Pa$^{-1}$), $\Delta H_i > 0$ adalah kalor adsorpsi isosterik (J mol$^{-1}$, konvensi tanda: positif untuk adsorpsi eksotermik), $R = 8.314$ J mol$^{-1}$ K$^{-1}$ adalah konstanta gas universal, dan $T$ adalah temperatur absolut (K). Konvensi ini memastikan bahwa $b_i$ meningkat ketika temperatur menurun, yang secara fisik benar untuk fisisorpsi.

###### Langmuir Situs Tunggal (SSL)

Isoterm Langmuir situs tunggal untuk komponen murni adalah


<a id="eq:langmuir_pure"></a>

\[
q_i = \frac{q_{\mathrm{sat},i}\, b_i(T)\, p_i}
               {1 + b_i(T)\, p_i}\tag{2}
\]


dengan $q_{\mathrm{sat},i}$ (mol kg$^{-1}$) adalah kapasitas saturasi.

Untuk campuran multikomponen, aturan pencampuran **Langmuir yang diperluas** diterapkan:


<a id="eq:langmuir_multi"></a>

\[
q_i = \frac{q_{\mathrm{sat},i}\, b_i(T)\, p_i}
               {1 + \displaystyle\sum_{j=1}^{N} b_j(T)\, p_j}\tag{3}
\]


Ekspresi ini konsisten secara termodinamika (memenuhi Gibbs–Duhem) hanya jika semua kapasitas saturasi sama; ekspresi ini digunakan sebagai pendekatan praktis untuk nilai $q_{\mathrm{sat}}$ yang tidak sama.

###### Langmuir Dua Situs (DSL)

Zeolit sering memiliki dua situs adsorpsi yang berbeda secara struktural (misalnya situs kation dan situs jendela pada zeolit 5A, atau situs sangkar dan jendela pada zeolit 13X). Isoterm DSL untuk komponen murni adalah


<a id="eq:DSL_pure"></a>

\[
q_i = \frac{q_{\mathrm{sat}1,i}\, b_{1,i}(T)\, p_i}
               {1 + b_{1,i}(T)\, p_i}
        + \frac{q_{\mathrm{sat}2,i}\, b_{2,i}(T)\, p_i}
               {1 + b_{2,i}(T)\, p_i}\tag{4}
\]


Untuk campuran, setiap tipe situs diperlakukan secara independen dan aturan pencampuran Langmuir kompetitif diterapkan situs demi situs:


<a id="eq:DSL_multi"></a>

\[
q_i = \frac{q_{\mathrm{sat}1,i}\, b_{1,i}(T)\, p_i}
               {1 + \displaystyle\sum_j b_{1,j}(T)\, p_j}
        + \frac{q_{\mathrm{sat}2,i}\, b_{2,i}(T)\, p_i}
               {1 + \displaystyle\sum_j b_{2,j}(T)\, p_j}\tag{5}
\]


###### Freundlich

Isoterm Freundlich adalah ekspresi hukum pangkat empiris:


<a id="eq:freundlich"></a>

\[
q_i = K_i\, p_i^{1/n_i}\tag{6}
\]


dengan $K_i$ (mol kg$^{-1}$ Pa$^{-1/n}$) adalah faktor pra-pengali Freundlich dan $n_i > 0$ adalah indeks heterogenitas. Untuk $n_i > 1$ isoterm bersifat sub-linear (cekung), yang tipikal untuk permukaan heterogen. Karena tidak ada perluasan IAST yang rigorus untuk isoterm Freundlich, pendekatan aditif (independen) digunakan untuk campuran; pendekatan ini hanya berlaku jika kompetisi antar komponen lemah.

###### Catatan tentang ketergantungan pada temperatur

Implementasi saat ini memperlakukan $K_i$ sebagai tidak bergantung pada temperatur. Pengguna yang perlu memperhitungkan efek temperatur sebaiknya memasukkan nilai $K_i$ yang diukur pada temperatur operasi yang diinginkan.

##### Kapasitas Kerja {#sec:working_capacity}

Kapasitas *kerja* (atau *delta*) adalah selisih muatan kesetimbangan antara kondisi adsorpsi dan desorpsi:


<a id="eq:working_capacity"></a>

\[
\Delta q_i = q_i(T_{\mathrm{ads}}, p_i^{\mathrm{ads}})
               - q_i(T_{\mathrm{des}}, p_i^{\mathrm{des}})\tag{7}
\]


dengan tekanan parsial desorpsi didekati sebagai


<a id="eq:des_partial"></a>

\[
p_i^{\mathrm{des}} = y_i^{\mathrm{feed}}\, P_{\mathrm{des}}\tag{8}
\]


Hal ini mengasumsikan bahwa fraksi mol umpan tidak berubah selama regenerasi, yaitu suatu pendekatan yang paling akurat untuk sistem encer dan untuk proses PSA dengan blowdown yang cepat.

##### Mode Kesetimbangan (Shortcut) {#sec:equilibrium_mode}

Pada mode Kesetimbangan, model mengonversi kapasitas kerja siklus menjadi laju alir molar keadaan tunak yang setara dari spesies teradsorpsi dengan menggunakan waktu siklus $t_{\mathrm{cyc}}$ (s) sebagai basis waktu:


<a id="eq:ads_flow"></a>

\[
\dot{n}_{i}^{\mathrm{ads}} = \frac{\Delta q_i\, M_{\mathrm{ads}}}
                                       {t_{\mathrm{cyc}}}\tag{9}
\]


dengan $M_{\mathrm{ads}}$ (kg) adalah massa total adsorben.

Laju alir rafinat sebelum koreksi purge adalah


<a id="eq:raff_gross"></a>

\[
\dot{n}_{i}^{\mathrm{raff,0}} = \dot{n}_{i}^{\mathrm{feed}}
                                  - \dot{n}_{i}^{\mathrm{ads}}\tag{10}
\]


Fraksi $\phi_{\mathrm{purge}}$ dari rafinat bersih didaur ulang sebagai gas purge untuk membantu regenerasi. Laju alir rafinat dan desorbat akhir adalah


<a id="eq:raff_net"></a><a id="eq:des_flow"></a>

\[
\begin{align}
    \dot{n}_{i}^{\mathrm{raff}} &= \dot{n}_{i}^{\mathrm{raff,0}}
                                 \left(1 - \phi_{\mathrm{purge}}\right)
    \tag{11}\\[4pt]
    \dot{n}_{i}^{\mathrm{des}}  &= \dot{n}_{i}^{\mathrm{ads}}
                                 + \phi_{\mathrm{purge}}\,
                                   \dot{n}_{i}^{\mathrm{raff,0}}
    \tag{12}
\end{align}
\]


Suatu kendala fisik diterapkan agar laju alir teradsorpsi tidak melebihi laju alir umpan ($\dot{n}_{i}^{\mathrm{ads}} \le \dot{n}_{i}^{\mathrm{feed}}$).

##### Mode Siklus PSA {#sec:psa_mode}

Mode Siklus PSA (*PSA Cycle*) mensimulasikan **siklus Skarstrom** empat langkah yang disederhanakan yang beroperasi pada kesetimbangan lokal (pendekatan front tajam). Keempat langkah dan neraca massanya dijelaskan di bawah ini. Semua besaran mol merujuk pada satu unggun; laju alir rata-rata siklus diperoleh dengan membagi dengan $t_{\mathrm{cyc}}$.

Waktu siklus dibagi sebagai berikut. Misalkan $f_{\mathrm{press}}$ adalah fraksi siklus yang dialokasikan untuk pemberian tekanan; sisa waktu dibagi sama rata antara adsorpsi/umpan dan blowdown+purge:


\[
\begin{align*}
    t_{\mathrm{press}} &= f_{\mathrm{press}}\, t_{\mathrm{cyc}} \\
    t_{\mathrm{feed}}  &= \tfrac{1}{2}(1 - f_{\mathrm{press}})\, t_{\mathrm{cyc}} \\
    t_{\mathrm{blow}}  &= t_{\mathrm{purge}}
                        = \tfrac{1}{4}(1 - f_{\mathrm{press}})\, t_{\mathrm{cyc}}
\end{align*}
\]


###### Langkah 1 – Pemberian Tekanan {#langkah-1-pemberian-tekanan}

Unggun diberi tekanan dari $P_{\mathrm{des}}$ ke $P_{\mathrm{ads}}$ menggunakan gas rafinat (ujung produk). Total mol yang dikonsumsi adalah


<a id="eq:pressurisation"></a>

\[
\Delta n_{\mathrm{press}}
        = \underbrace{\frac{V_{\mathrm{void}}(P_{\mathrm{ads}}-P_{\mathrm{des}})}{Z\,R\,T_{\mathrm{ads}}}}_{\text{void filling}}
        + \underbrace{f_{\mathrm{press}} \sum_i \Delta q_i\, M_{\mathrm{ads}}}_{\text{adsorbent loading}}\tag{13}
\]


dengan $Z$ adalah faktor kompresibilitas gas pada kondisi adsorpsi, yang diturunkan dari densitas molar paket properti: $Z = P_{\mathrm{ads}} / (\rho_{\mathrm{mol}}\, R\, T_{\mathrm{ads}})$. dengan $V_{\mathrm{void}} = V_{\mathrm{bed}}\,\varepsilon$ adalah volume rongga unggun (m$^3$) dan $\varepsilon$ adalah fraksi rongga. Volume unggun adalah


<a id="eq:bed_volume"></a>

\[
V_{\mathrm{bed}} = \frac{M_{\mathrm{ads}}}{\rho_{\mathrm{bulk}}(1-\varepsilon)}\tag{14}
\]


Tidak ada produk yang ditarik selama langkah ini.

###### Langkah 2 – Umpan / Adsorpsi {#langkah-2-umpan-adsorpsi}

Gas umpan mengalir ke dalam unggun pada $P_{\mathrm{ads}}$. Komponen berat (yang lebih teradsorpsi) membebani adsorben dan produk ringan keluar sebagai rafinat. Mol teradsorpsi per komponen selama langkah ini:


<a id="eq:adsorption_step"></a>

\[
\Delta n_{i}^{\mathrm{feed}} = \frac{1-f_{\mathrm{press}}}{2}
                                   \Delta q_i\, M_{\mathrm{ads}}\tag{15}
\]


Rafinat per komponen dari langkah ini adalah


<a id="eq:raff_step"></a>

\[
\Delta n_{i}^{\mathrm{raff}} = \max\!\left(0,\;
        \dot{n}_{i}^{\mathrm{feed}}\, t_{\mathrm{feed}}
        - \Delta n_{i}^{\mathrm{feed}}\right)\tag{16}
\]


###### Langkah 3 – Blowdown {#langkah-3-blowdown}

Tekanan turun dari $P_{\mathrm{ads}}$ ke $P_{\mathrm{des}}$ secara searah arus. Gas yang dilepaskan terdiri dari gas ruang rongga dan adsorbat yang terdesorpsi. Setengah dari kapasitas kerja diatribusikan pada langkah ini:


<a id="eq:blowdown_void"></a><a id="eq:blowdown_des"></a>

\[
\begin{align}
    \Delta n_{\mathrm{void}}^{\mathrm{blow}}
        &= \frac{V_{\mathrm{void}}(P_{\mathrm{ads}}-P_{\mathrm{des}})}{Z\,R\,T_{\mathrm{des}}}
    \tag{17}\\[4pt]
    \Delta n_{i}^{\mathrm{des,blow}}
        &= \tfrac{1}{2}\,\Delta q_i\, M_{\mathrm{ads}}
    \tag{18}
\end{align}
\]


Efluen blowdown ditambahkan ke aliran desorbat.

###### Langkah 4 – Purge {#langkah-4-purge}

Fraksi $\phi_{\mathrm{purge}}$ dari laju alir rafinat bersih dialirkan berlawanan arah melalui unggun pada $P_{\mathrm{des}}$ untuk melucuti sisa adsorbat. Setengah sisa kapasitas kerja didesorpsi selama langkah ini. Buangan purge (gas purge dalam $+$ gas terdesorpsi) membentuk bagian dari aliran desorbat.

###### Neraca Massa Rata-rata Siklus

Laju alir molar rata-rata siklus (mol s$^{-1}$) yang dikembalikan ke aliran DWSIM adalah:


<a id="eq:des_avg"></a><a id="eq:raff_avg"></a>

\[
\begin{align}
    \dot{n}_{i}^{\mathrm{des}} &=
        \frac{\Delta n_{i}^{\mathrm{blow}} + \Delta n_{i}^{\mathrm{purge,out}}}
             {t_{\mathrm{cyc}}}
    \tag{19}\\[4pt]
    \dot{n}_{i}^{\mathrm{raff}} &=
        \max\!\left(0,\;\frac{\Delta n_{i}^{\mathrm{raff}}}{t_{\mathrm{cyc}}}
        - \frac{\Delta n_{\mathrm{press}}}{t_{\mathrm{cyc}}}\,y_i
        - \phi_{\mathrm{purge}}\,\dot{n}_{i}^{\mathrm{raff}}\right)
    \tag{20}
\end{align}
\]


dengan beban pemberian tekanan didistribusikan ke aliran rafinat secara proporsional terhadap fraksi mol umpan.

##### Indikator Kinerja Pemisahan

Model melaporkan indikator kinerja utama berikut untuk komponen yang paling teradsorpsi (komponen *kunci*) $k$:



<a id="eq:recovery"></a><a id="eq:purity_des"></a><a id="eq:purity_raff"></a>

\[
\begin{align}
    \text{Recovery} &= \frac{\dot{n}_k^{\mathrm{des}}}
                            {\dot{n}_k^{\mathrm{feed}}}
    \tag{21}\\[6pt]
    \text{Purity (desorbate)} &= \frac{\dot{n}_k^{\mathrm{des}}}
                                      {\displaystyle\sum_i \dot{n}_i^{\mathrm{des}}}
    \tag{22}\\[6pt]
    \text{Purity (raffinate)} &= \frac{\dot{n}_k^{\mathrm{raff}}}
                                      {\displaystyle\sum_i \dot{n}_i^{\mathrm{raff}}}
    \tag{23}
\end{align}
\]


##### Penurunan Tekanan (Persamaan Ergun) {#sec:pressure_drop}

Jika parameter geometri unggun (diameter bejana, panjang unggun, diameter partikel, sferisitas partikel) ditentukan, model menghitung penurunan tekanan sepanjang unggun terpadatkan dengan **persamaan Ergun** :


<a id="eq:ergun"></a>

\[
\frac{\Delta P}{L}
    = \frac{150\,\mu\,u\,(1-\varepsilon)^2}
           {\varphi^2\,d_p^2\,\varepsilon^3}
    + \frac{1.75\,\rho\,u^2\,(1-\varepsilon)}
           {\varphi\,d_p\,\varepsilon^3}\tag{24}
\]


dengan $L$ (m) adalah panjang unggun, $\mu$ (Pa s) adalah viskositas dinamis gas, $u$ (m s$^{-1}$) adalah kecepatan superfisial gas, $\varepsilon$ adalah fraksi rongga unggun, $\varphi$ adalah sferisitas partikel, $d_p$ (m) adalah diameter partikel rata-rata, dan $\rho$ (kg m$^{-3}$) adalah densitas gas.

Suku pertama menyatakan kehilangan viskos (Blake–Kozeny) dan suku kedua menyatakan kehilangan inersia (Burke–Plummer). Penurunan tekanan total adalah


<a id="eq:dp_total"></a>

\[
\Delta P = \frac{\Delta P}{L}\, L\tag{25}
\]


Kecepatan superfisial dihitung *per unggun* dari total laju alir umpan dibagi jumlah unggun paralel $N_{\mathrm{beds}}$:


<a id="eq:superficial_vel"></a>

\[
u = \frac{Q_{\mathrm{vol}}}{A_{\mathrm{cross}}}
    \;,\qquad
    Q_{\mathrm{vol}} = \frac{\dot{m}_{\mathrm{total}}}
                            {\rho\, N_{\mathrm{beds}}}
    \;,\qquad
    A_{\mathrm{cross}} = \frac{\pi}{4}\,D^2\tag{26}
\]


dengan $D$ (m) adalah diameter bejana, $\dot{m}_{\mathrm{total}}$ (kg s$^{-1}$) adalah laju alir massa total, dan $\rho$ (kg m$^{-3}$) adalah densitas gas yang diperoleh dari paket properti (fasa uap).

Tekanan keluaran (rafinat) ditetapkan sebesar $P_{\mathrm{raff}} = P_{\mathrm{ads}} - \Delta P$, dengan batas bawah minimum 1 kPa. Jika ada parameter geometri yang nol atau tidak diatur, penurunan tekanan dianggap nol dan tekanan keluaran sama dengan tekanan masukan.

###### Parameter Geometri Unggun







| **Parameter**       | **Simbol**  | **Satuan SI** | **Bawaan** |
|:--------------------|:------------|:--------------|:-----------|
| Diameter bejana     | $D$       | m             | 1.0        |
| Panjang unggun      | $L$       | m             | 3.0        |
| Diameter partikel   | $d_p$     | m             | 0.002      |
| Sferisitas partikel | $\varphi$ | –             | 1.0        |



##### Estimasi Panas Adsorpsi

Beban panas perkiraan yang terkait dengan adsorpsi dihitung dari kalor isosterik dan laju alir teradsorpsi rata-rata siklus:


<a id="eq:heat_ads"></a>

\[
\dot{Q}_{\mathrm{ads}} = \sum_i \dot{n}_i^{\mathrm{ads}}\,\Delta H_i\tag{27}
\]


Estimasi ini tidak memperhitungkan panas sensibel yang diperlukan untuk memanaskan unggun selama regenerasi TSA. Untuk neraca energi yang rigorus, model dinamis terperinci direkomendasikan.

Pada ayunan temperatur, rafinat menerima panas ini: entalpinya adalah entalpi umpan ditambah $\dot{Q}_{\mathrm{ads}}$, dan panas regenerasi berasal dari luar. Pada ayunan tekanan, adsorpsi dan desorpsi berjalan pada temperatur yang sama, sehingga selama satu siklus desorpsi mengambil kembali panas dari unggun, dan rafinat serta desorbat keduanya keluar pada temperatur adsorpsi.

##### Parameter Model {#sec:parameters}

###### Parameter Unggun







| **Parameter**  | **Simbol**               | **Satuan SI** | **Bawaan** |
|:---------------|:-------------------------|:--------------|:-----------|
| Massa adsorben | $M_{\mathrm{ads}}$     | kg            | 1000       |
| Fraksi rongga  | $\varepsilon$          | –             | 0.40       |
| Densitas curah | $\rho_{\mathrm{bulk}}$ | kg m$^{-3}$ | 700        |
| Jumlah unggun  | $N_{\mathrm{beds}}$    | –             | 2          |



###### Parameter Siklus







| **Parameter** | **Simbol** | **Satuan** | **Bawaan** |
|:---|:---|:---|:---|
| Waktu siklus | $t_{\mathrm{cyc}}$ | s | 600 |
| Fraksi purge | $\phi_{\mathrm{purge}}$ | – | 0.10 |
| Fraksi waktu pemberian tekanan | $f_{\mathrm{press}}$ | – | 0.10 |
| Tekanan adsorpsi | $P_{\mathrm{ads}}$ | Pa | (dari aliran umpan) |
| Tekanan desorpsi | $P_{\mathrm{des}}$ | Pa | 20 000 |
| Temperatur adsorpsi | $T_{\mathrm{ads}}$ | K | (dari aliran umpan) |
| Temperatur desorpsi | $T_{\mathrm{des}}$ | K | 423.15 |



###### Parameter Isoterm (per komponen)







| **Parameter** | **Simbol** | **Model yang Berlaku** | **Satuan** |  |
|:---|:---|:---|:---|:---|
| Kapasitas saturasi (situs 1) | $q_{\mathrm{sat}1}$ | SSL, DSL | mol kg$^{-1}$ |  |
| Afinitas pra-eksp. (situs 1) | $b_{0,1}$ | SSL, DSL | Pa$^{-1}$ |  |
| Kalor isosterik (situs 1) | $\Delta H_1$ | SSL, DSL | J mol$^{-1}$ |  |
| Kapasitas saturasi (situs 2) | $q_{\mathrm{sat}2}$ | hanya DSL | mol kg$^{-1}$ |  |
| Afinitas pra-eksp. (situs 2) | $b_{0,2}$ | hanya DSL | Pa$^{-1}$ |  |
| Kalor isosterik (situs 2) | $\Delta H_2$ | hanya DSL | J mol$^{-1}$ |  |
| Faktor pra-pengali Freundlich | $K$ | Freundlich | mol kg$^{-1}$ Pa$^{-1/n}$ |  |
| Eksponen Freundlich | $n$ | Freundlich | – |  |



##### Prasetel Zeolit Bawaan

Parameter Langmuir dan DSL indikatif untuk sistem zeolit–gas yang umum disediakan sebagai prasetel titik awal. Nilai-nilai ini diambil dari literatur yang dipublikasikan dan sebaiknya diganti dengan data eksperimen sebelum perhitungan rekayasa dilakukan.







| **Prasetel** | **Ukuran pori**  | **Pemisahan target**                     |
|:-------------|:-----------------|:-----------------------------------------|
| Zeolit 3A    | $\approx 3$ Å  | Penghilangan air (hidrokarbon tak jenuh) |
| Zeolit 4A    | $\approx 4$ Å  | Pengeringan umum, penghilangan CO$_2$  |
| Zeolit 5A    | $\approx 5$ Å  | Pemisahan udara O$_2$/N$_2$          |
| Zeolit 13X   | $\approx 10$ Å | Pemurnian biogas CO$_2$/CH$_4$       |



##### Asumsi dan Keterbatasan

1.  **Kesetimbangan lokal**: model mengasumsikan kesetimbangan seketika antara fasa gas dan fasa teradsorpsi (laju perpindahan massa tak hingga). Kolom nyata menunjukkan zona perpindahan massa yang terdispersi; hasil shortcut menyatakan kinerja terbaik yang dapat dicapai untuk himpunan data kesetimbangan tertentu.

2.  **Rata-rata siklus keadaan tunak**: mode Siklus PSA mengonversi proses siklik menjadi laju alir setara keadaan tunak. Profil konsentrasi sesaat di dalam satu siklus tidak diselesaikan.

3.  **Gas nyata di ruang rongga**: inventaris ruang rongga menggunakan faktor kompresibilitas $Z$ yang diturunkan dari densitas molar paket properti pada kondisi adsorpsi. $Z$ yang sama diterapkan pada kondisi desorpsi sebagai pendekatan.

4.  **Komposisi desorpsi yang disederhanakan**: tekanan parsial desorpsi didekati menggunakan fraksi mol umpan ([8](#eq:des_partial)). Pada kenyataannya desorbat diperkaya dengan komponen berat; penanganan yang lebih rigorus memerlukan penyelesaian neraca material kolom secara iteratif.

5.  **Operasi isotermal**: untuk perhitungan PSA, temperatur unggun dijaga konstan. Efek panas akibat adsorpsi dan desorpsi tidak diumpankan kembali ke neraca energi; efek tersebut dilaporkan terpisah sebagai $\dot{Q}_{\mathrm{ads}}$ ([27](#eq:heat_ads)).

6.  **Penurunan tekanan Ergun**: penurunan tekanan diperkirakan dari persamaan Ergun ([24](#eq:ergun)) dengan menggunakan densitas dan viskositas gas dari paket properti. Perhitungan ini mengasumsikan aliran gas satu fasa yang seragam, isotermal melalui unggun terpadatkan yang homogen.

##### Prosedur Penyelesaian Numerik

1.  Tentukan kondisi aliran umpan: $T$, $P$, $\{y_i\}$, $\dot{n}_{\mathrm{total}}$.

2.  Sinkronkan daftar data isoterm komponen dengan daftar senyawa dari aliran umpan.

3.  Hitung tekanan parsial $p_i = y_i P_{\mathrm{ads}}$.

4.  Evaluasi muatan kesetimbangan pada kondisi adsorpsi $q_i^{\mathrm{ads}}$ menggunakan isoterm yang dipilih ([3](#eq:langmuir_multi), [5](#eq:DSL_multi), atau [6](#eq:freundlich)).

5.  Evaluasi muatan kesetimbangan pada kondisi desorpsi $q_i^{\mathrm{des}}$.

6.  Hitung kapasitas kerja $\Delta q_i$ ([7](#eq:working_capacity)).

7.  Peroleh densitas molar gas $\rho_{\mathrm{mol}}$ dari densitas fasa uap paket properti serta laju alir massa dan molar umpan. Turunkan $Z = P/({\rho_{\mathrm{mol}}\,R\,T})$ untuk perhitungan ruang rongga.

8.  *Mode Kesetimbangan:* terapkan [9](#eq:ads_flow)–[12](#eq:des_flow).\
    *Mode Siklus PSA:* jalankan empat langkah Skarstrom dan hitung laju alir rata-rata siklus ([13](#eq:pressurisation)–[20](#eq:raff_avg)).

9.  Hitung penurunan tekanan unggun dengan persamaan Ergun ([24](#eq:ergun)) jika parameter geometri ditentukan.

10. Atur temperatur, tekanan dan laju alir molar aliran keluaran. Tekanan rafinat dikurangi sebesar $\Delta P$.

11. Hitung indikator kinerja pemisahan ([21](#eq:recovery)–[23](#eq:purity_raff)) dan estimasi panas adsorpsi ([27](#eq:heat_ads)).

Tidak diperlukan iterasi untuk kedua mode; perhitungannya eksplisit dengan parameter isoterm dan kondisi operasi yang diberikan.

##### Alur Kerja Penggunaan Tipikal

1.  Tambahkan blok *Adsorber Zeolit* (*Zeolite Adsorber*) ke diagram alir dan hubungkan aliran material umpan, rafinat, dan desorbat.

2.  Tentukan mode operasi (*Kesetimbangan* atau *Siklus PSA*) dan model isoterm pada tab **Parameter**.

3.  Pilih prasetel zeolit atau masukkan parameter isoterm kustom pada tab **Parameter Isoterm**. Jika aliran umpan terhubung, tabel komponen terisi secara otomatis.

4.  Atur tekanan adsorpsi (diambil dari aliran umpan) dan kondisi desorpsi ($P_{\mathrm{des}}$, $T_{\mathrm{des}}$).

5.  Untuk mode PSA, sesuaikan waktu siklus, fraksi purge, dan fraksi waktu pemberian tekanan.

6.  Jalankan simulasi dan tinjau tab **Hasil** untuk ringkasan aliran, muatan per komponen, dan indikator kinerja pemisahan.

#### Adsorber Merkuri Unggun Tembaga (*Copper Bed Mercury Adsorber*)

##### Ikhtisar

**Adsorber Merkuri Unggun Tembaga** (*Copper Bed Mercury Adsorber*) memodelkan bejana pelindung unggun tetap yang digunakan untuk menghilangkan merkuri unsur ($\ce{Hg^0}$) dari aliran proses gas alam, NGL, dan LNG. Unit ini menggambarkan unggun sorben sekali pakai yang tidak dapat diregenerasi berbasis tembaga sulfida (CuS/Al$_2$O$_3$), tembaga logam pada karbon aktif (Cu/C), atau karbon aktif yang diimpregnasi belerang (SIAC).

Merkuri terdapat dalam gas alam pada konsentrasi jejak (biasanya 0.001–10,000 μg/Nm$^3$) dan harus dihilangkan untuk melindungi penukar panas aluminium, unggun katalis, dan peralatan hilir, serta untuk memenuhi spesifikasi mutu produk . Mekanisme penghilangan utamanya adalah kemisorpsi ireversibel:


<a id="eq:hg_cus"></a><a id="eq:hg_amal"></a>

\[
\begin{align}
    \ce{Hg^0 + CuS &-> HgS + Cu}      \tag{28}\\
    \ce{Hg^0 + Cu  &-> Cu\text{--}Hg} \quad \text{(amalgam)} \tag{29}
\end{align}
\]


Karena reaksinya pada dasarnya ireversibel, regenerasi tidak dilakukan; unggun diganti ketika kapasitas merkuri habis.

Tersedia dua mode perhitungan:

- **Mode Berbasis Kapasitas**: model pengukuran yang disederhanakan yang menggunakan kapasitas merkuri maksimum $q_{\max}$ menurut peringkat vendor untuk menghitung umur unggun pada konsentrasi masukan dan laju alir gas tertentu. Penghilangan penuh (konsentrasi keluaran sama dengan spesifikasi breakthrough) diasumsikan hingga kapasitas habis.

- **Mode Wheeler-Jonas**: model breakthrough yang rigorus berdasarkan persamaan Wheeler-Jonas , digabungkan dengan isoterm adsorpsi Langmuir atau Freundlich. Model ini memprediksi konsentrasi Hg keluaran yang berubah terhadap waktu sebagai fungsi umur unggun, kondisi masukan, dan kinetika perpindahan massa.

##### Topologi Aliran

Operasi unit ini memiliki port sambungan berikut:







| **Port** | **Arah** | **Deskripsi** |
|:---|:---|:---|
| Feed Gas In | Masukan (material) | Gas mentah yang mengandung merkuri jejak |
| Treated Gas Out | Keluaran (material) | Gas bersih dengan kandungan Hg berkurang |



Tidak ada keluaran kedua karena sorben bersifat habis pakai; unggun yang telah jenuh dikeluarkan dari layanan dan tidak diregenerasi.

Merkuri diidentifikasi pada aliran umpan melalui nama senyawa yang dapat dikonfigurasi (bawaan: `Mercury`). Jika senyawa tersebut tidak ada dalam daftar komponen, pengguna dapat menentukan konsentrasi Hg masukan secara langsung dalam μg/Nm$^3$.

##### Konsentrasi Merkuri dan Konversi Satuan {#sec:hg_units}

Konsentrasi merkuri gas alam paling sering dilaporkan pada *kondisi normal* (0 °C, 101 325 Pa) dalam satuan μg/Nm$^3$. Model menggunakan kondisi *aktual* (operasi $T$, $P$) secara internal dan mengonversinya untuk ditampilkan.

###### Fraksi mol ke konsentrasi aktual

Konsentrasi massa merkuri pada kondisi operasi adalah


<a id="eq:c_act"></a>

\[
C_{\mathrm{act}} \; [\mu\text{g/m}^3]
    = y_{\mathrm{Hg}}\, \rho_{\mathrm{mol}}\, M_{\mathrm{Hg}} \times 10^6\tag{30}
\]


dengan $y_{\mathrm{Hg}}$ adalah fraksi mol merkuri, $\rho_{\mathrm{mol}}$ (mol m$^{-3}$) adalah densitas molar gas dari paket properti, dan $M_{\mathrm{Hg}} = 200.59$ g mol$^{-1}$. Densitas molar dihitung sebagai $\rho_{\mathrm{mol}} = \dot{n}_{\mathrm{total}} / Q$, dengan $Q$ adalah laju alir volumetrik aktual yang diperoleh dari laju alir massa dan densitas paket properti.

###### Kondisi aktual ke normal



<a id="eq:c_norm"></a>

\[
C_{\mathrm{Nm}^3} \; [\mu\text{g/Nm}^3]
    = C_{\mathrm{act}} \cdot \frac{\rho_{\mathrm{mol}}^{\mathrm{NTP}}}
                                   {\rho_{\mathrm{mol}}}\tag{31}
\]


dengan $\rho_{\mathrm{mol}}^{\mathrm{NTP}} = P_{\mathrm{NTP}}/(R\,T_{\mathrm{NTP}})
\approx 44.6$ mol m$^{-3}$ adalah densitas molar gas ideal pada kondisi normal ($T_{\mathrm{NTP}} = 273.15$ K, $P_{\mathrm{NTP}} = 101{,}325$ Pa). Konversi balik digunakan untuk membawa konsentrasi masukan yang ditentukan pengguna (diberikan pada kondisi normal) ke kondisi aktual untuk neraca massa.

##### Model Isoterm {#sec:hg_isotherms}

Kedua model isoterm menggunakan tekanan parsial Hg $p_{\mathrm{Hg}} = y_{\mathrm{Hg}}\,P$ sebagai variabel bebas. Muatan dinyatakan dalam mol kg$^{-1}$ dan dikonversi ke mg Hg g$^{-1}$ untuk ditampilkan melalui


<a id="eq:loading_conv"></a>

\[
q \; [\text{mg Hg/g}] = q \; [\text{mol/kg}] \times M_{\mathrm{Hg}} \; [\text{g/mol}]\tag{32}
\]


###### Isoterm Langmuir

Model Langmuir situs tunggal dengan konstanta afinitas yang bergantung pada temperatur adalah


<a id="eq:langmuir_hg"></a>

\[
q = \frac{q_{\mathrm{sat}}\, b(T)\, p_{\mathrm{Hg}}}
             {1 + b(T)\, p_{\mathrm{Hg}}}\tag{33}
\]


dengan $q_{\mathrm{sat}}$ (mol kg$^{-1}$) adalah kapasitas saturasi dan konstanta afinitas yang bergantung pada temperatur mengikuti hubungan van’t Hoff:


<a id="eq:vanthoff_hg"></a>

\[
b(T) = b_0 \exp\!\left(\frac{\Delta H}{R T}\right)\tag{34}
\]


Di sini $b_0$ (Pa$^{-1}$) adalah faktor pra-eksponensial dan $\Delta H > 0$ (J mol$^{-1}$) adalah kalor kemisorpsi isosterik (konvensi tanda: positif untuk eksotermik). Untuk kemisorpsi tembaga-sulfida, $\Delta H$ biasanya berada pada rentang 50,000–80,000 J mol$^{-1}$, yang mencerminkan ikatan Hg–belerang yang sangat kuat.

Pada konsentrasi jejak yang ditemukan dalam gas alam ($p_{\mathrm{Hg}} \ll
1/b(T)$), isoterm Langmuir mendekati perilaku hukum Henry:


<a id="eq:henry_limit"></a>

\[
q \approx q_{\mathrm{sat}}\, b(T)\, p_{\mathrm{Hg}}
    \qquad (b\,p_{\mathrm{Hg}} \ll 1)\tag{35}
\]


Sebaliknya, pada konsentrasi tinggi atau dengan sorben yang sangat kemisorptif ($b\,p_{\mathrm{Hg}} \gg 1$), muatan mendekati $q_{\mathrm{sat}}$, yang menunjukkan bahwa sorben beroperasi pada atau mendekati kejenuhan.

###### Isoterm Freundlich

Model Freundlich empiris adalah


<a id="eq:freundlich_hg"></a>

\[
q = K_F\, p_{\mathrm{Hg}}^{1/n_F}\tag{36}
\]


dengan $K_F$ (mol kg$^{-1}$ Pa$^{-1/n_F}$) adalah faktor pra-pengali dan $n_F > 0$ adalah indeks heterogenitas. Untuk kemisorpsi pada konsentrasi jejak, $n_F > 1$ memberikan isoterm yang menguntungkan (cekung). Implementasi saat ini memperlakukan $K_F$ dan $n_F$ sebagai tidak bergantung pada temperatur; pengguna sebaiknya memasukkan nilai yang diukur pada temperatur operasi desain.

##### Mode Berbasis Kapasitas {#sec:capacity_mode}

Pada mode yang disederhanakan ini, sorben dicirikan hanya oleh *kapasitas kerja maksimum*-nya $q_{\max}$ (mg Hg g$^{-1}$), yang biasanya diperoleh dari lembar data vendor sorben atau dari uji laboratorium dipercepat.

Kapasitas penyimpanan merkuri total unggun adalah


<a id="eq:total_cap"></a>

\[
\hat{N} = q_{\max} \; [\text{mg/g}] \times W_s \; [\text{kg}] \times 10^3
    \; [\text{g/kg}]  \quad [\text{mg Hg}]\tag{37}
\]


Laju alir gas volumetrik aktual pada kondisi operasi adalah


<a id="eq:vol_flow"></a>

\[
Q = \frac{\dot{m}_{\mathrm{total}}}{\rho}\tag{38}
\]


dengan $\dot{m}_{\mathrm{total}}$ (kg s$^{-1}$) adalah laju alir massa umpan total dan $\rho$ (kg m$^{-3}$) adalah densitas gas dari paket properti.

Umur unggun (waktu dari start-up hingga breakthrough) adalah


<a id="eq:lifetime_cap"></a>

\[
t_b = \frac{\hat{N} \; [\text{mg Hg}] \times 10^3 \; [\mu\text{g/mg}]}
               {C_{\mathrm{in}} \; [\mu\text{g/m}^3] \times Q \; [\text{m}^3/\text{s}]}
         = \frac{q_{\max}\, W_s \times 10^6}
               {C_{\mathrm{in}}\, Q}\tag{39}
\]


Konsentrasi keluaran ditetapkan sama dengan spesifikasi breakthrough $C_b$ (sesuai dengan rata-rata dari baru hingga breakthrough), yang menyatakan batas desain untuk unggun pelindung yang sedang beroperasi.

##### Model Breakthrough Wheeler-Jonas {#sec:wheeler_jonas}

Persamaan Wheeler-Jonas memberikan estimasi bentuk tertutup waktu breakthrough untuk adsorber unggun tetap dengan kinetika perpindahan massa orde pertama dan isoterm yang menguntungkan (cekung). Persamaan ini banyak digunakan untuk mengukur sistem sorben fasa gas, termasuk unggun pelindung merkuri pada layanan gas alam .

###### Waktu breakthrough stoikiometrik

Waktu breakthrough stoikiometrik sesuai dengan front perpindahan massa yang ideal (sangat tajam tak hingga) dan sama dengan rasio kapasitas unggun total terhadap laju alir massa Hg umpan:


<a id="eq:t_stoich"></a>

\[
t_s = \frac{q_e \; [\text{mg/g}] \times W_s \; [\text{kg}] \times 10^6}
               {C_{\mathrm{in}} \; [\mu\text{g/m}^3] \times Q \; [\text{m}^3/\text{s}]}\tag{40}
\]


dengan $q_e$ adalah muatan kesetimbangan pada konsentrasi masukan, yang diperoleh dari Persamaan [33](#eq:langmuir_hg) atau Persamaan [36](#eq:freundlich_hg) dan dikonversi dengan Persamaan [32](#eq:loading_conv). Faktor $10^6$ mengonversi kg mg/g $\to$ μg secara konsisten dengan $C_{\mathrm{in}}$ yang dinyatakan dalam μg/m$^3$.

###### Waktu breakthrough Wheeler-Jonas

Zona perpindahan massa (MTZ) menggeser kurva breakthrough relatif terhadap front stoikiometrik. Waktu breakthrough terkoreksi Wheeler-Jonas adalah


<a id="eq:wj_time"></a>

\[
t_b = t_s - \frac{1}{k_v} \ln\!\left(\frac{C_{\mathrm{in}}}{C_b} - 1\right)\tag{41}
\]


dengan $k_v$ (s$^{-1}$) adalah koefisien perpindahan massa volumetrik orde pertama keseluruhan dan $C_b$ (μg/m$^3$) adalah konsentrasi breakthrough (spesifikasi keluaran pada kondisi aktual).

Suku kedua pada Persamaan [41](#eq:wj_time) adalah koreksi perpindahan massa $\delta t = k_v^{-1} \ln(C_{\mathrm{in}}/C_b - 1)$, yang bernilai negatif ketika $C_b < C_{\mathrm{in}}/2$ (tipikal untuk spesifikasi yang ketat), artinya unggun nyata mengalami breakthrough *lebih awal* daripada prediksi stoikiometrik. Persamaan [40](#eq:t_stoich) dan [41](#eq:wj_time) berlaku asalkan $C_b < C_{\mathrm{in}}$.

###### Profil konsentrasi breakthrough

Pada setiap waktu layanan yang berlalu $t$ (s), konsentrasi keluaran diberikan oleh kurva breakthrough logistik (berbentuk S)


<a id="eq:wj_profile"></a>

\[
C_{\mathrm{out}}(t) = \frac{C_{\mathrm{in}}}
                              {1 + \exp\!\left[k_v \left(t_b - t\right)\right]}\tag{42}
\]


Ekspresi ini mereproduksi perilaku yang diharapkan: $C_{\mathrm{out}} \to 0$ untuk $t \ll t_b$ (unggun baru) dan $C_{\mathrm{out}} \to C_{\mathrm{in}}$ untuk $t \gg t_b$ (unggun jenuh). Kecuraman kurva S dikendalikan oleh $k_v$; ketika $k_v \to \infty$ profil mendekati batas front tajam.

###### Fraksi kejenuhan unggun

Fraksi kapasitas unggun yang terpakai pada umur $t$ didekati sebagai


<a id="eq:saturation"></a>

\[
f_{\mathrm{sat}} = \min\!\left(1,\; \frac{t}{t_b}\right)\tag{43}
\]


yang dilaporkan untuk keperluan pemantauan dan digunakan untuk mengatur properti keluaran *Kejenuhan Unggun* (*Bed Saturation*).

##### Neraca Massa Merkuri {#sec:hg_balance}

Laju alir molar merkuri yang dihilangkan dihitung dari selisih konsentrasi aktual dan laju alir gas volumetrik:


<a id="eq:hg_removed_mass"></a><a id="eq:hg_removed_mol"></a>

\[
\begin{align}
    \dot{m}_{\mathrm{Hg}}^{\mathrm{removed}} \; [\mu\text{g/s}]
        &= \left(C_{\mathrm{in}} - C_{\mathrm{out}}\right) \times Q
    \tag{44}\\[6pt]
    \dot{n}_{\mathrm{Hg}}^{\mathrm{removed}} \; [\text{mol/s}]
        &= \frac{\dot{m}_{\mathrm{Hg}}^{\mathrm{removed}}}{M_{\mathrm{Hg}} \times 10^6}
    \tag{45}
\end{align}
\]


dengan faktor $10^6$ mengonversi μg mol$^{-1}$ ke g mol$^{-1}$. Laju alir molar Merkuri keluaran adalah


<a id="eq:hg_out"></a>

\[
\dot{n}_{\mathrm{Hg}}^{\mathrm{out}} =
        \max\!\left(0,\; \dot{n}_{\mathrm{Hg}}^{\mathrm{feed}}
        - \dot{n}_{\mathrm{Hg}}^{\mathrm{removed}}\right)\tag{46}
\]


Semua komponen lain melewati unggun tanpa berubah.

###### Efisiensi penghilangan



<a id="eq:removal_eff"></a>

\[
\eta = \frac{C_{\mathrm{in}} - C_{\mathrm{out}}}{C_{\mathrm{in}}}\tag{47}
\]


##### Penurunan Tekanan (Persamaan Ergun) {#sec:hg_pressure_drop}

Jika parameter geometri unggun (diameter bejana, panjang unggun, diameter partikel, sferisitas partikel) ditentukan, penurunan tekanan sepanjang unggun terpadatkan dihitung dengan **persamaan Ergun** :


<a id="eq:ergun_hg"></a>

\[
\frac{\Delta P}{L}
    = \frac{150\,\mu\,u\,(1-\varepsilon)^2}
           {\varphi^2\,d_p^2\,\varepsilon^3}
    + \frac{1.75\,\rho\,u^2\,(1-\varepsilon)}
           {\varphi\,d_p\,\varepsilon^3}\tag{48}
\]


dengan $L$ (m) adalah panjang unggun, $\mu$ (Pa s) adalah viskositas dinamis gas, $u$ (m s$^{-1}$) adalah kecepatan superfisial gas, $\varepsilon$ adalah fraksi rongga unggun, $\varphi$ adalah sferisitas partikel, $d_p$ (m) adalah diameter partikel rata-rata, dan $\rho$ (kg m$^{-3}$) adalah densitas gas.

Suku pertama memperhitungkan kehilangan viskos (Blake–Kozeny) dan suku kedua memperhitungkan kehilangan inersia (Burke–Plummer). Penurunan tekanan total adalah $\Delta P = (\Delta P / L)\, L$.

Kecepatan superfisial dihitung dari laju alir massa dan densitas gas yang diperoleh dari paket properti:


<a id="eq:vel_density_hg"></a>

\[
u = \frac{Q}{A}
    \;,\qquad
    Q = \frac{\dot{m}_{\mathrm{total}}}{\rho}
    \;,\qquad
    A = \frac{\pi}{4}\,D^2\tag{49}
\]


dengan $D$ (m) adalah diameter bejana, $\dot{m}_{\mathrm{total}}$ (kg s$^{-1}$) adalah laju alir massa total, dan $\rho$ (kg m$^{-3}$) adalah densitas gas dari paket properti (fasa uap).

Tekanan keluaran ditetapkan sebesar $P_{\mathrm{out}} = P_{\mathrm{in}} - \Delta P$, dengan batas bawah minimum 1 kPa. Jika ada parameter geometri yang nol atau tidak diatur, penurunan tekanan bernilai bawaan nol.

###### Parameter Geometri Unggun







| **Parameter**       | **Simbol**  | **Satuan SI** | **Bawaan** |
|:--------------------|:------------|:--------------|:-----------|
| Diameter bejana     | $D$       | m             | 1.0        |
| Panjang unggun      | $L$       | m             | 3.0        |
| Diameter partikel   | $d_p$     | m             | 0.002      |
| Sferisitas partikel | $\varphi$ | –             | 1.0        |



##### Prasetel Sorben {#sec:hg_presets}

Parameter representatif untuk tiga tipe sorben yang umum disediakan sebagai prasetel titik awal. Nilai-nilai diambil dari literatur yang dipublikasikan dan dari lembar data unggun pelindung yang tersedia secara komersial. **Parameter ini harus selalu diganti dengan data eksperimen khusus lokasi sebelum perhitungan rekayasa dilakukan.**







| **Prasetel** | **Mekanisme** | $q_{\max}$ \[mg/g\] | $k_v$ \[s$^{-1}$\] |
|:---|:---|:---|:---|
| CuS / Al$_2$O$_3$ | Hg + CuS $\to$ HgS + Cu | 100 | 0.002 |
| Cu / Karbon Aktif | Amalgam + sulfida | 200 | 0.003 |
| Karbon Terimpregnasi Sulfur | Hg + S $\to$ HgS | 150 | 0.003 |



Parameter isoterm Langmuir untuk setiap prasetel sesuai dengan perilaku mendekati jenuh pada kondisi gas alam tipikal, yang mencerminkan mekanisme kemisorpsi yang pada dasarnya ireversibel: $\Delta H \approx 55\text{--}60$ kJ/mol dengan nilai $b(T)$ yang sangat besar (unggun beroperasi pada daerah plateau isoterm).

##### Parameter Model {#sec:hg_parameters}

###### Parameter Unggun







| **Parameter**  | **Simbol**      | **Satuan SI** | **Bawaan** |
|:---------------|:----------------|:--------------|:-----------|
| Massa sorben   | $W_s$         | kg            | 1000       |
| Densitas curah | $\rho_b$      | kg m$^{-3}$ | 700        |
| Fraksi rongga  | $\varepsilon$ | –             | 0.40       |



###### Parameter Berbasis Kapasitas







| **Parameter**       | **Simbol**   | **Satuan** | **Bawaan** |
|:--------------------|:-------------|:-----------|:-----------|
| Kapasitas Hg maks.  | $q_{\max}$ | mg Hg/g    | 100        |



###### Parameter Isoterm (mode Wheeler-Jonas)







| **Parameter** | **Simbol** | **Model** | **Satuan** | **Bawaan** |
|:---|:---|:---|:---|:---|
| Kapasitas saturasi | $q_{\mathrm{sat}}$ | Langmuir | mol kg$^{-1}$ | 0.5 |
| Konstanta afinitas pra-eksp.  | $b_0$ | Langmuir | Pa$^{-1}$ | $2\times 10^{-6}$ |
| Kalor isosterik | $\Delta H$ | Langmuir | J mol$^{-1}$ | 60,000 |
| Faktor pra-pengali Freundlich | $K_F$ | Freundlich | mol kg$^{-1}$ Pa$^{-1/n_F}$ | 10 |
| Eksponen Freundlich | $n_F$ | Freundlich | – | 3 |



###### Parameter Wheeler-Jonas dan Operasi







| **Parameter** | **Simbol** | **Satuan** | **Bawaan** |
|:---|:---|:---|:---|
| Koefisien perpindahan massa | $k_v$ | s$^{-1}$ | 0.002 |
| Umur unggun | $t$ | h | 0 |
| Spesifikasi breakthrough | $C_b$ | μg/Nm$^3$ | 1.0 |
| Konsentrasi Hg masukan$^\dagger$ | $C_{\mathrm{in}}$ | μg/Nm$^3$ | 100 |
| Temperatur operasi | $T$ | K | (dari aliran umpan) |



$^\dagger$Hanya digunakan jika senyawa Merkuri tidak ada pada aliran umpan; jika ada, konsentrasi diturunkan dari fraksi mol melalui Persamaan [30](#eq:c_act).

##### Asumsi dan Keterbatasan

1.  **Kemisorpsi ireversibel**: sorben dimodelkan sebagai tidak dapat diregenerasi. Mode berbasis kapasitas mengasumsikan bahwa sorben sepenuhnya efektif (penghilangan 100 %) hingga breakthrough; kinetika deaktivasi atau reaksi bersaing tidak dimodelkan.

2.  **Hanya merkuri unsur**: hanya Hg$^0$ unsur yang dipertimbangkan. Senyawa organomerkuri (misalnya dimetilmerkuri) dan spesies ionik (Hg$^{2+}$) memiliki perilaku adsorpsi yang berbeda dan memerlukan penanganan terpisah.

3.  **Kesetimbangan lokal pada mode Wheeler-Jonas**: model mengasumsikan bahwa dispersi aksial dan hambatan film eksternal digabung menjadi satu parameter $k_v$. Analisis perpindahan massa yang rigorus (misalnya gaya dorong linear atau model difusi pori) berada di luar cakupan operasi unit ini.

4.  **Penurunan tekanan Ergun**: penurunan tekanan diperkirakan dari persamaan Ergun ([48](#eq:ergun_hg)) dengan menggunakan densitas dan viskositas gas dari paket properti. Perhitungan ini mengasumsikan aliran gas satu fasa yang seragam, isotermal melalui unggun terpadatkan yang homogen.

5.  **Operasi isotermal**: temperatur gas keluaran ditetapkan sama dengan nilai masukan. Panas yang dilepaskan oleh kemisorpsi ($\Delta H \approx 50\text{--}80$ kJ/mol) tidak diumpankan kembali ke neraca energi; panas tersebut dilaporkan secara implisit melalui laju alir molar yang dihilangkan dan parameter kalor isosterik.

6.  **Properti gas nyata**: semua laju alir volumetrik, densitas gas, dan konversi konsentrasi merkuri menggunakan densitas molar gas dari paket properti, yang memperhitungkan efek kompresibilitas gas nyata. Besaran kondisi normal (Nm$^3$) menggunakan densitas molar gas ideal pada NTP sesuai definisi standar.

7.  **Tidak ada adsorpsi kompetitif**: parameter isoterm hanya menggambarkan interaksi Hg–sorben. Adsorpsi kompetitif oleh H$_2$S, COS, atau hidrokarbon berat (yang dapat mengurangi kapasitas Hg efektif) tidak dimodelkan.

8.  **Profil konsentrasi seragam**: persamaan Wheeler-Jonas mengasumsikan muatan Hg awal yang seragam secara aksial. Persamaan ini tidak menyelesaikan profil konsentrasi spasial di dalam unggun.

##### Prosedur Penyelesaian Numerik

1.  Tentukan kondisi aliran umpan: $T$, $P$, $\{y_i\}$, $\dot{n}_{\mathrm{total}}$.

2.  Tentukan konsentrasi Hg masukan $C_{\mathrm{in,act}}$ (μg/m$^3$) dari fraksi mol aliran (Persamaan [30](#eq:c_act)) atau dari nilai yang ditentukan pengguna yang dikonversi dengan kebalikan Persamaan [31](#eq:c_norm).

3.  Hitung laju alir volumetrik aktual $Q$ dari laju alir massa dan densitas paket properti (Persamaan [38](#eq:vol_flow)), dan turunkan densitas molar gas $\rho_{\mathrm{mol}} = \dot{n}_{\mathrm{total}} / Q$.

4.  Konversi spesifikasi breakthrough $C_b$ dari μg/Nm$^3$ ke kondisi aktual dengan Persamaan [31](#eq:c_norm).

5.  *Mode Berbasis Kapasitas:*

    1.  Hitung kapasitas unggun total $\hat{N}$ (Persamaan [37](#eq:total_cap)).

    2.  Hitung umur unggun $t_b$ (Persamaan [39](#eq:lifetime_cap)).

    3.  Tetapkan $C_{\mathrm{out}} = C_b$ (asumsi desain).

6.  *Mode Wheeler-Jonas:*

    1.  Hitung $p_{\mathrm{Hg}} = y_{\mathrm{Hg}} P$ dan evaluasi muatan kesetimbangan $q_e$ dari isoterm yang dipilih (Persamaan [33](#eq:langmuir_hg) atau [36](#eq:freundlich_hg)).

    2.  Konversi $q_e$ ke mg/g (Persamaan [32](#eq:loading_conv)).

    3.  Hitung waktu breakthrough stoikiometrik $t_s$ (Persamaan [40](#eq:t_stoich)) dan waktu breakthrough Wheeler-Jonas $t_b$ (Persamaan [41](#eq:wj_time)).

    4.  Hitung konsentrasi keluaran pada umur unggun yang ditentukan (Persamaan [42](#eq:wj_profile)).

    5.  Hitung fraksi kejenuhan unggun (Persamaan [43](#eq:saturation)).

7.  Hitung efisiensi penghilangan Hg $\eta$ (Persamaan [47](#eq:removal_eff)) dan laju alir molar yang dihilangkan (Persamaan [44](#eq:hg_removed_mass) dan [45](#eq:hg_removed_mol)).

8.  Hitung penurunan tekanan unggun dengan persamaan Ergun ([48](#eq:ergun_hg)) jika parameter geometri ditentukan.

9.  Atur aliran keluaran: semua komponen non-Hg tidak berubah; laju alir molar Merkuri ditetapkan sebesar $\dot{n}_{\mathrm{Hg}}^{\mathrm{out}}$ (Persamaan [46](#eq:hg_out)); $T$ sama dengan nilai masukan; $P_{\mathrm{out}} = P_{\mathrm{in}} - \Delta P$.

Perhitungan bersifat eksplisit (tidak memerlukan iterasi) pada kedua mode.

##### Alur Kerja Penggunaan Tipikal

1.  Tambahkan blok *Adsorber Hg Unggun Tembaga* (*Copper Bed Hg Adsorber*) ke diagram alir dan hubungkan aliran material umpan dan gas terolah.

2.  Pada tab **Parameter**, pilih mode operasi (*CapacityBased* atau *WheelerJonas*).

3.  Pilih prasetel sorben atau masukkan parameter kustom. Jika aliran gas mengandung senyawa Merkuri, pastikan kolom **Nama Komponen Hg** (*Hg Compound Name*) sesuai dengan nama senyawa DWSIM dan atur **Hg Concentration Source** ke *From Stream*. Jika tidak, pilih *Specified* dan masukkan konsentrasi masukan dalam μg/Nm$^3$.

4.  Masukkan geometri unggun (massa, densitas curah, fraksi rongga) dan spesifikasi breakthrough $C_b$.

5.  Untuk mode *WheelerJonas*, masukkan parameter isoterm (gunakan prasetel sebagai titik awal) dan koefisien perpindahan massa $k_v$. Untuk memperoleh konsentrasi keluaran pada umur unggun tertentu, atur kolom **Bed Age** ke jam layanan yang telah berlalu.

6.  Jalankan simulasi dan tinjau tab **Hasil** untuk konsentrasi Hg masukan dan keluaran, efisiensi penghilangan, kapasitas kesetimbangan, kapasitas unggun total, dan umur unggun.

7.  Untuk studi desain, gunakan alat *Sensitivitas* atau *Optimizer* DWSIM untuk menilai bagaimana umur unggun bervariasi menurut massa sorben, konsentrasi masukan, atau spesifikasi breakthrough.

##### Contoh Terselesaikan

Aliran gas alam pada 50 bar dan 40 °C dengan konsentrasi merkuri masukan 100 μg/Nm$^3$ mengalir pada 500 Nm$^3$/jam melalui unggun pelindung CuS yang diisi 500 kg sorben ($q_{\max} = 100$ mg/g).

Laju alir volumetrik aktual (dengan mengasumsikan $Z \approx 0.9$ dari paket properti pada 50 bar, 313 K) adalah


\[
Q = \frac{500\,\text{Nm}^3/\text{h} \times \tfrac{1}{3600}\,\text{h/s}
              \times 313.15\,\text{K}}
             {273.15\,\text{K}} \times \frac{101\,325\,\text{Pa}}{50 \times 10^5\,\text{Pa}}
             \times Z
      \approx 2.91 \times 10^{-3}\,\text{m}^3/\text{s}
\]


(Dalam praktiknya, model memperoleh $Q$ langsung dari laju alir massa aliran dan densitas paket properti; perhitungan di atas hanya untuk ilustrasi.)

Konsentrasi masukan aktual menggunakan densitas molar paket properti $\rho_{\mathrm{mol}} = P/(ZRT) \approx 2186$ mol/m$^3$:


\[
C_{\mathrm{in,act}} = 100 \times \frac{\rho_{\mathrm{mol}}}{\rho_{\mathrm{mol}}^{\mathrm{NTP}}}
      \approx 100 \times \frac{2186}{44.6}
      \approx 4899\,\mu\text{g/m}^3
\]


Dari Persamaan [39](#eq:lifetime_cap), umur unggun pada mode Berbasis Kapasitas adalah


\[
t_b = \frac{100 \times 500 \times 10^6}{4899 \times 2.91 \times 10^{-3}}
        \approx 3.51 \times 10^9\,\text{s}
        \approx 40{,}600\,\text{days}
\]


Umur yang tidak realistis panjang ini menunjukkan bahwa pada laju alir yang rendah ini hambatannya bukan kapasitas volumetrik melainkan massa merkuri yang terakumulasi. Mengurangi massa unggun menjadi 10 kg memberikan hasil yang lebih tipikal sebesar $\approx 828$ hari.

#### Jaringan Pipa (*Pipe Network*)

##### Ikhtisar

Operasi unit **Jaringan Pipa** (*Pipe Network*) melakukan simulasi keadaan tunak yang rigorus atas aliran fluida, distribusi tekanan, dan perpindahan panas pada sistem perpipaan yang terhubung secara sembarang. Model ini menyelesaikan neraca massa, momentum, dan energi secara simultan untuk semua segmen dan simpul sambungan dalam jaringan, mendukung aliran satu fasa dan dua fasa (gas–cair) dengan integrasi properti termodinamika penuh.

Jaringan dibangun dengan menempatkan dan menghubungkan sekumpulan *objek jaringan* (pipa, simpul, pompa, kompresor, katup, separator, sumber dan sink) pada kanvas grafis. Solver persamaan nonlinear kemudian menentukan laju alir massa, tekanan, dan temperatur di seluruh jaringan yang memenuhi semua neraca yang berlaku secara simultan.

##### Objek Jaringan {#sec:network_objects}







| **Objek** | **Masukan / Keluaran** | **Peran** |
|:---|:---|:---|
| Sumber | 0 masuk / 1 keluar | Masukan kondisi batas |
| Sink | 1 masuk / 0 keluar | Keluaran kondisi batas |
| Simpul | $\le10$ masuk / $\le10$ keluar | Sambungan pembagi/pencampur aliran |
| Pipa | 1 masuk / 1 keluar | Segmen penurunan tekanan dan perpindahan panas |
| Pompa | 1 masuk / 1 keluar | Penguat tekanan cairan |
| Kompresor | 1 masuk / 1 keluar | Penguat tekanan gas |
| Katup | 1 masuk / 1 keluar | Elemen pencekik atau pengendali |
| Separator | 1 masuk / 2 keluar | Separator flash gas–cair |
| Jembatan | 1 masuk / 1 keluar | Sambungan bypass tanpa pencampuran |



###### Sumber dan Sink

Sumber dan sink menetapkan kondisi batas pada jaringan. Masing-masing dapat ditentukan secara independen dalam tujuh mode:







| **Mode spesifikasi**         | **Besaran tetap**  |
|:-----------------------------|:-------------------|
| Tekanan saja                 | $P$              |
| Laju alir massa saja         | $\dot{m}$        |
| Laju alir molar saja         | $\dot{n}$        |
| Laju alir volumetrik saja    | $\dot{V}$        |
| Tekanan & laju alir massa    | $P$, $\dot{m}$ |
| Tekanan & laju alir molar    | $P$, $\dot{n}$ |
| Tekanan & laju alir vol.     | $P$, $\dot{V}$ |
| Tidak ada (sepenuhnya bebas) | —                  |



Sumber yang diumpani oleh operasi unit lain pada diagram alir, seperti splitter atau kompresor, dapat mengambil lajunya dari aliran tersebut: dengan opsi *Laju alir dari aliran yang terhubung* (*Flow from the connected stream*) dicentang, setpoint laju alir massa, molar dan volumetrik disalin dari aliran material terkait sebelum setiap penyelesaian, dan jaringan menghitung tekanan yang dibutuhkannya pada sumber. Mencentangnya mengubah sumber yang hanya bertekanan (atau bebas) menjadi sumber laju alir massa. Tanpa opsi tersebut, sumber yang ditentukan oleh tekanan menghitung lajunya sendiri dan menuliskannya kembali di atas laju unit hulu, yang merusak neraca massa diagram alir di sekitar unit tersebut.

###### Simpul

Simpul sambungan mencampur atau membagi aliran. Model memberlakukan neraca massa, tekanan, dan energi keseluruhan per simpul (lihat [Persamaan Neraca Simpul](#sec:node_balances)). Mode *neraca panas rigorus* opsional menggunakan entalpi aliran penuh dari paket properti termodinamika, bukan pendekatan pencampuran ideal.

###### Pipa

Segmen pipa menghitung penurunan tekanan dan profil termal untuk satu bagian pipa berdasarkan geometri, orientasi, dan korelasi aliran dua fasa yang dipilih (lihat [Penurunan Tekanan (Persamaan Ergun)](#sec:pressure_drop)). Flash kesetimbangan per segmen dapat dilakukan pada interval yang dapat dikonfigurasi untuk memperbarui properti termodinamika aliran sepanjang pipa.

###### Pompa, Kompresor, dan Katup

Objek-objek ini membungkus operasi unit dasar DWSIM yang bersesuaian pada mode perhitungan $\Delta P$, sehingga dapat disematkan langsung ke dalam jaringan tanpa sambungan diagram alir terpisah.

Katup diselesaikan berdasarkan koefisien alirnya, dan bagaimana bukaan mencapai koefisien tersebut adalah urusan katup itu sendiri: dengan hubungan bukaan terhadap $K_v$ diaktifkan, koefisien mengikuti bukaan melalui karakteristik yang dipilih di sana (linear, persentase sama, bukaan cepat, tabel atau ekspresi), yang memungkinkan pengendali, atau aktuator pada [Mode Dinamis](#sec:pn_dynamic), menggerakkan katup selama proses berjalan. Jika hubungan dinonaktifkan, yang merupakan pengaturan bawaan, koefisien yang dimasukkan pada katup tetap berlaku apa pun nilai bukaannya. Koefisien nol berarti cabang tertutup.

###### Separator

Melakukan pembagian flash adiabatik. Keluaran uap memasok aliran fasa gas dan keluaran cairan memasok aliran fasa cair ke jaringan hilir.

###### Blok Tambahan (Solver Nodal)

Dengan solver Newton nodal ([Solver Jaringan](#sec:solver)), palet menambahkan blok untuk distribusi air dan produksi minyak bumi: **Water Pipe** (pipa satu fasa ringan yang menggunakan korelasi Hazen–Williams  atau Darcy–Weisbach dengan head statis, untuk jaringan air), batas head tetap **Reservoir/Tank**, **Pressure Control Valve** (PRV pereduksi yang menjaga tekanan hilir, PSV penahan yang menjaga tekanan hulu, atau katup kendali aliran FCV yang menjaga laju alir volumetrik melaluinya dan terbuka penuh ketika tekanan hulu tidak dapat mendorong laju alir tersebut), blok sumur **Inflow Performance (IPR)**, dan pembatas bean **Choke** (lihat [Sumur Produksi dan Analisis Nodal](#sec:pn_nodal)).

##### Persamaan Neraca Simpul {#sec:node_balances}

Untuk simpul $k$ dengan $n_{\mathrm{in}}$ masukan dan $n_{\mathrm{out}}$ keluaran, tiga residu tak berdimensi dibentuk dan diminimalkan oleh solver jaringan.

###### Neraca Massa



<a id="eq:mass_balance"></a>

\[
r_{m,k} = \frac{\displaystyle\sum_{i \in \mathrm{in}} \dot{m}_i
                  - \displaystyle\sum_{j \in \mathrm{out}} \dot{m}_j}
                   {\dot{m}_{\mathrm{total}}}\tag{50}
\]


###### Neraca Tekanan

Semua aliran yang meninggalkan simpul memiliki tekanan simpul $P_k$ yang sama. Aliran yang tiba di simpul diasumsikan sama dengan $P_k$ setelah elemen penurunan tekanan di hulu. Residu didefinisikan sebagai



<a id="eq:pressure_balance"></a>

\[
r_{P,k} = \frac{1}{n_{\mathrm{in}}}
               \sum_{i \in \mathrm{in}} \left(\frac{P_i}{P_k}\right)^{\!2}
             - \frac{1}{n_{\mathrm{out}}}
               \sum_{j \in \mathrm{out}} \left(\frac{P_j}{P_k}\right)^{\!2}\tag{51}
\]


###### Neraca Energi



<a id="eq:energy_balance"></a>

\[
r_{E,k} = \frac{\displaystyle\sum_{i \in \mathrm{in}} \dot{m}_i h_i
                  - \displaystyle\sum_{j \in \mathrm{out}} \dot{m}_j h_j}
                   {\dot{H}_{\mathrm{total}}}\tag{52}
\]


dengan $h_i$ adalah entalpi spesifik aliran $i$ dan $\dot{H}_{\mathrm{total}}$ adalah skala entalpi acuan untuk normalisasi.

##### Model Penurunan Tekanan Pipa {#sec:pressure_drop}

Pengguna memilih korelasi penurunan tekanan secara independen untuk setiap segmen pipa. Tersedia tiga korelasi dua fasa, ditambah persamaan Darcy–Weisbach satu fasa yang mendasarinya.

###### Aliran Satu Fasa (Darcy–Weisbach)

Untuk pipa dengan panjang $L$, diameter dalam $D$, dan faktor gesekan $f$ yang mengalirkan fluida dengan densitas $\rho$ pada kecepatan rata-rata $u$:



<a id="eq:dw"></a>

\[
\Delta P = f \frac{L}{D} \frac{\rho u^2}{2} + \rho g L \sin\theta\tag{53}
\]


dengan $\theta$ adalah sudut kemiringan pipa dari horizontal dan $g$ adalah percepatan gravitasi. Faktor gesekan Fanning $f$ dievaluasi dari persamaan implisit **Colebrook–White** :



<a id="eq:colebrook"></a>

\[
\frac{1}{\sqrt{f}} = -2\log_{10}\!\left(
        \frac{\varepsilon}{3.7\,D} + \frac{2.51}{Re\sqrt{f}}
    \right)\tag{54}
\]


dengan $\varepsilon$ adalah kekasaran pipa dan $Re = \rho u D / \mu$ adalah bilangan Reynolds. Persamaan [54](#eq:colebrook) diselesaikan secara iteratif (atau melalui pendekatan eksplisit Swamee–Jain untuk inisialisasi).

###### Beggs dan Brill (1973)

Korelasi Beggs–Brill adalah metode bawaan untuk aliran dua fasa gas–cair. Korelasi ini memprediksi holdup cairan in-situ $H_L$ dan pengali gesekan dua fasa $\phi_{tp}$ dari bilangan Froude campuran $Fr_m$, fraksi volume cairan masukan $\lambda_L$, dan bilangan kecepatan $N_{vL}$, $N_{vG}$.

Gradien tekanan total diuraikan sebagai



<a id="eq:bb_gradient"></a>

\[
\left.\frac{dP}{dz}\right|_{\mathrm{total}} =
        \left.\frac{dP}{dz}\right|_{\mathrm{fric}}
      + \left.\frac{dP}{dz}\right|_{\mathrm{el}}
      + \left.\frac{dP}{dz}\right|_{\mathrm{acc}}\tag{55}
\]


Suku gesekan menggunakan densitas campuran $\rho_m$ dan faktor gesekan dua fasa $f_{tp}$:


<a id="eq:bb_fric"></a>

\[
\left.\frac{dP}{dz}\right|_{\mathrm{fric}}
        = f_{tp}\,\frac{\rho_m u_m^2}{2D}\tag{56}
\]


Suku elevasi (hidrostatik) menggunakan densitas rata-rata in-situ:


<a id="eq:bb_el"></a>

\[
\left.\frac{dP}{dz}\right|_{\mathrm{el}}
        = \bar{\rho}\,g\sin\theta,
    \qquad
    \bar{\rho} = \rho_L H_L + \rho_G (1 - H_L)\tag{57}
\]


Peta pola aliran mengidentifikasi empat rezim (terpisah, intermiten, terdistribusi dan transisi) dan korelasi holdup diterapkan per rezim dengan faktor koreksi inklinasi $\psi(\theta, H_L)$. Faktor gesekan dikoreksi oleh pengali empiris $e^S$ yang bergantung pada $\lambda_L / H_L^2$:


<a id="eq:bb_ftwo"></a>

\[
f_{tp} = f_{ns}\,e^S\tag{58}
\]


dengan $f_{ns}$ adalah faktor gesekan tanpa selip yang dievaluasi pada bilangan Reynolds campuran.

###### Lockhart dan Martinelli (1949)

Korelasi Lockhart–Martinelli menghubungkan gradien tekanan dua fasa dengan gradien cairan satu fasa melalui pengali dua fasa $\phi_L^2$:



<a id="eq:lm_multiplier"></a>

\[
\left.\frac{dP}{dz}\right|_{tp}
        = \phi_L^2 \left.\frac{dP}{dz}\right|_{L}\tag{59}
\]


Pengali dikorelasikan terhadap parameter Martinelli $X$:


<a id="eq:martinelli_X"></a>

\[
X = \sqrt{\frac{(dP/dz)_L}{(dP/dz)_G}}\tag{60}
\]


Parameterisasi Chisholm  digunakan untuk $\phi_L^2$:


<a id="eq:chisholm"></a>

\[
\phi_L^2 = 1 + \frac{C}{X} + \frac{1}{X^2}\tag{61}
\]


dengan konstanta $C$ bergantung pada apakah setiap fasa berada dalam aliran laminar ($C$ = 5 atau 10) atau turbulen ($C$ = 12 atau 20).

###### Petalas dan Aziz (2000)

Model Petalas–Aziz adalah pendekatan terpadu mekanistik yang menggunakan klasifikasi pola aliran yang komprehensif dan hubungan penutup terpisah untuk setiap rezim, termasuk aliran berlapis, kabut-annular, slug, dan gelembung terdispersi. Model ini direkomendasikan untuk aplikasi bertekanan tinggi dan GOR tinggi, yang korelasi empirisnya mungkin kurang andal.

##### Model Termal {#sec:thermal}

Profil temperatur sepanjang setiap segmen pipa ditentukan dari neraca energi keadaan tunak:



<a id="eq:energy_pipe"></a>

\[
\dot{m}\,\frac{dh}{dz} = q(z) - \dot{m}\,g\sin\theta\tag{62}
\]


dengan $q(z) = U_o \pi D_o [T_{\mathrm{amb}}(z) - T(z)]$ adalah fluks panas per satuan panjang, $U_o$ adalah koefisien perpindahan panas keseluruhan berdasarkan diameter luar $D_o$, dan $T_{\mathrm{amb}}(z)$ adalah temperatur lingkungan.

**Koreksi Joule-Thomson** opsional memperhitungkan perubahan temperatur isentalpik yang menyertai penurunan tekanan pada fluida kompresibel. Koefisien Joule-Thomson dievaluasi dari persamaan keadaan melalui



<a id="eq:jt"></a>

\[
\mu_{JT} = \left(\frac{\partial T}{\partial P}\right)_h
             = -\frac{1}{\dot{m}\,c_P}\left(\frac{\partial H}{\partial P}\right)_T\tag{63}
\]


Untuk aliran minyak-air beremulsi, **koreksi viskositas emulsi** opsional (Yoshida dkk.) menyesuaikan viskositas campuran untuk memperhitungkan peningkatan viskositas akibat tetesan, yang dapat sangat memengaruhi penurunan tekanan gesekan pada emulsi berfasa kontinu minyak.

##### Solver Jaringan {#sec:solver}

###### Formulasi Masalah

Jaringan diformulasikan sebagai masalah optimasi nonlinear. Variabel keputusan $\mathbf{x}$ adalah tekanan sumber dan/atau laju alir massa yang tidak diketahui. Agar nilainya bermakna secara fisik (benar-benar positif), variabel ditransformasi dengan logaritma:



<a id="eq:log_transform"></a>

\[
x_i = \ln\!\left(\frac{v_i}{s_i}\right),
    \qquad v_i = s_i\,e^{x_i}\tag{64}
\]


dengan $v_i$ adalah besaran fisik (Pa atau kg s$^{-1}$) dan $s_i$ adalah faktor skala ($P_{\max}$ atau $\dot{m}_{\max}$).

Fungsi objektif yang diminimalkan adalah jumlah kuadrat residu simpul:



<a id="eq:objective"></a>

\[
F(\mathbf{x}) = \sum_k \left(r_{m,k}^2 + r_{P,k}^2 + r_{E,k}^2\right)\tag{65}
\]


Untuk setiap evaluasi $F$, semua blok jaringan dihitung secara berurutan (sumber terlebih dahulu, kemudian pipa, pompa, kompresor, katup dan separator) dan residu simpul dirakit dari kondisi aliran yang dihasilkan.

###### Opsi Solver

Tersedia dua metode numerik:

- **Simplex** (bawaan): metode simplex Nelder–Mead tanpa turunan . Tangguh untuk jaringan berukuran sedang dan tidak memerlukan informasi gradien.

- **IPOPT**: optimasi titik-dalam  dengan gradien numerik yang dihitung dengan beda hingga. Dapat konvergen lebih cepat untuk jaringan besar atau kaku.

Kedua metode di atas memformulasikan jaringan sebagai masalah kuadrat terkecil atas tekanan dan laju alir batas serta dipertahankan demi kompatibilitas mundur; keduanya tidak merepresentasikan jaringan berlingkar maupun pembalikan aliran dan lebih lambat daripada solver Newton nodal yang dijelaskan berikutnya.

###### Solver Newton Nodal (Todini–Pilati)

Bawaan yang direkomendasikan untuk jaringan baru adalah metode Newton nodal jarang yang berdasarkan Algoritma Gradien Global dari Todini dan Pilati . Yang tidak diketahui adalah tekanan nodal, yang diperoleh dengan menyelesaikan sistem linear simetris definit-positif tereduksi pada setiap iterasi; laju alir cabang mengikuti dari tekanan nodal. Karena setiap laju alir cabang membawa tanda, jaringan berlingkar (berjala) dan pembalikan aliran ditangani secara otomatis, apa pun arah yang digunakan saat pipa digambar, dan metode ini konvergen dalam beberapa iterasi hingga kontinuitas presisi mesin.

###### Model Aliran

Solver Newton nodal menawarkan dua model aliran. Pada model **tak termampatkan** (satu fasa), setiap pipa adalah hukum penurunan tekanan bentuk tertutup, Hazen–Williams  atau Darcy–Weisbach dengan faktor gesekan Churchill , ditambah head statis; ini adalah model untuk jaringan distribusi air. Pada model **komposisional** (multifasa), setiap pipa membungkus segmen pipa dua fasa penuh ([Penurunan Tekanan (Persamaan Ergun)](#sec:pressure_drop)) sebagai kotak hitam, dan loop luar menyegarkan tekanan dan temperatur setiap cabang sementara langkah Newton dalam menyelesaikan hidrolikanya; ini adalah model untuk jaringan pengumpul dan produksi minyak bumi.

###### Diskretisasi Spasial dan Ekstrapolasi Richardson

Pada model aliran komposisional, setiap pipa dilalui inkremen demi inkremen, dan lintasan itu *orde pertama* terhadap ukuran inkremen: membagi dua inkremen menghilangkan sekitar setengah dari galat yang tersisa. Untuk saluran cairan satu fasa hal ini tidak menjadi masalah, karena gradien tekanan pada dasarnya konstan sepanjang pipa dan diskretisasi apa pun memberikan jawaban yang sama. Untuk aliran multifasa tidak demikian: holdup, densitas in-situ dan kecepatan fasa semuanya bervariasi sepanjang pipa, dan pada jaringan pengumpul atau produksi, laju hasil perhitungan dapat bergeser beberapa persen antara diskretisasi yang digunakan saat jaringan digambar dan grid yang cukup halus untuk konvergen. Memperhalus grid membayarnya dengan mahal, karena konvergensi orde pertama berarti pekerjaan delapan kali lipat hanya mengurangi galat sekitar enam kali.

Dua grid dan satu ekstrapolasi memberikan hasil yang jauh lebih baik. Dengan menuliskan $f(h)$ untuk keadaan keluaran yang dihitung dengan ukuran inkremen $h$, galat orde pertama memberikan



<a id="eq:richardson"></a>

\[
f_{\mathrm{exact}} \;\approx\; 2\,f(h/2) - f(h),\tag{66}
\]


yang menghilangkan suku utama. Dengan **ekstrapolasi Richardson** diaktifkan, setiap pipa dievaluasi pada gridnya sendiri dan pada grid yang dua kali lebih halus, dan [66](#eq:richardson) diterapkan pada tekanan dan temperatur keluaran. Biayanya tiga perhitungan pipa untuk setiap satu perhitungan semula, dan sebagai imbalannya biasanya diperoleh jawaban konvergen dari diskretisasi yang sudah dimiliki jaringan.

Ekstrapolasi hanya diterapkan jika bermakna. Jika kedua grid berbeda lebih dari seperempat penurunan tekanan, pasangan tersebut tidak berada dalam rentang asimtotik, tidak ada satu suku utama yang dapat dihilangkan, dan grid yang lebih halus diberikan tanpa ekstrapolasi; pengaman yang sama berlaku jika keadaan hasil ekstrapolasi tidak masuk akal secara fisik. Hal ini juga menetapkan ekspektasi yang jujur untuk fitur ini: fitur ini mengoreksi diskretisasi yang sudah dekat, dan bukan pengganti bagi diskretisasi yang terlalu kasar sehingga sama sekali tidak berada dalam rentang asimtotik. Jaringan yang lajunya masih bergeser cukup besar di antara penghalusan grid berturut-turut memerlukan lebih banyak inkremen, bukan ekstrapolasi.

Opsi ini nonaktif secara bawaan, karena melipatgandakan tiga kali biaya setiap evaluasi pipa dan mengubah hasil jaringan yang sudah ada.

###### Derajat Kebebasan

Sebelum penyelesaian, model memeriksa bahwa jaringan telah ditentukan dengan benar. Untuk setiap sumber, jumlah besaran tetap (tekanan, laju alir massa, atau keduanya) menentukan derajat kebebasan yang disumbangkan kepada sistem. Jaringan dengan sumber yang tidak terhubung atau kondisi batas yang tidak memadai tidak akan konvergen.

##### Mode Dinamis {#sec:pn_dynamic}

Jaringan Pipa (*Pipe Network*) ikut serta dalam simulasi dinamis (domain waktu). Ia adalah peserta *kuasi-tunak*: pada setiap langkah tekanan-aliran dari integrasi, jaringan diselesaikan ulang pada keadaan tunak terhadap kondisi batas pada saat itu, dengan menggunakan solver dan model aliran yang dikonfigurasi untuknya. Jaringan itu sendiri tidak memiliki inventaris, sehingga tidak ada yang terakumulasi di dalamnya di antara langkah-langkah, dan satu-satunya memori yang dibawanya dari satu langkah ke langkah berikutnya adalah solusinya yang telah konvergen.

###### Validitas

Perlakuan kuasi-tunak berlaku selama dinamika yang menjadi perhatian lebih lambat daripada waktu transit saluran, yang mencakup semua yang digerakkan oleh pengendalian: loop level dan tekanan, gerakan katup dan choke, penutupan sumur, permintaan yang meningkat bertahap. Model ini *bukan* model hidrolik transien. Line pack, surge dan water hammer tidak direpresentasikan, dan kasus yang jawabannya bergantung padanya harus dirumuskan secara berbeda. Karena itu susunan yang alami adalah yang meletakkan inventaris di tempat lain pada diagram alir, dalam bejana atau tangki, dan jaringan menyediakan hidrolikanya: saluran mencapai keadaan mantap dalam hitungan detik sedangkan bejana memerlukan puluhan menit, sehingga jaringan adalah bagian aljabar dari masalah dan bejana memegang keadaannya.

###### Struktur Langkah

Integrator DWSIM memisahkan setiap langkah menjadi bagian tekanan-aliran dan bagian kesetimbangan, dan dapat menjalankannya pada laju yang berbeda. Jaringan hanya bergerak pada bagian tekanan-aliran, karena tanpa inventaris tidak ada yang perlu direlaksasi oleh bagian kesetimbangan. Pada langkah ketika kesetimbangan tidak dijadwalkan, jaringan tetap menyelesaikan hidrolikanya tetapi melewati flash aliran batasnya.

###### Warm Start

Setiap langkah menginisialisasi solver dengan tekanan simpul, laju alir cabang, temperatur dan komposisi campuran dari langkah sebelumnya. Inilah yang membuat operasi dinamis praktis pada jaringan komposisional: kasus lapangan yang memerlukan beberapa menit dari start dingin menyelesaikan satu langkah dalam hitungan detik setelah mengikuti solusinya sendiri.

###### Keadaan di Antara Percobaan

Integrasi implisit atau penggandaan langkah menyelesaikan interval yang sama lebih dari satu kali dari titik awal yang sama, dengan memulihkan keadaan setiap objek di antaranya. Jaringan menyerahkan warm start, target aktuator yang diperintahkan, antrean perintah yang masih berada dalam waktu mati, dan posisi aktuator saat ini. Memulihkan keempatnya inilah yang membuat percobaan berulang dimulai dari tebakan yang sama dan geometri yang sama; tanpanya, estimasi galat akan mengukur inisialisasi solver dan bukan integrasinya.

Karena jaringan tidak membawa inventaris, ia tidak melaporkan isi kepada integrator adaptif dan karena itu tidak ikut menentukan estimasi galat ukuran langkah. Ukuran langkah ditentukan oleh objek yang memang mengakumulasi.

###### Dinamika Aktuator

Pengendali yang menuliskan perubahan langkah ke sebuah blok jaringan adalah diskontinuitas: solver diberi jaringan yang melompat, warm start tidak lagi menggambarkannya, dan model cabang dapat terdorong ke daerah yang tidak memberikan gradien untuk diikuti. Elemen kendali akhir yang nyata juga tidak dapat melompat. Blok yang besaran termanipulasinya biasanya digerakkan oleh pengendali karena itu bergerak menuju nilai yang diperintahkan melalui lag orde pertama dengan waktu mati.







| **Blok**               | **Besaran yang digerakkan**                      |
|:-----------------------|:-------------------------------------------------|
| Katup                  | Bukaan                                           |
| Choke                  | Diameter bean                                    |
| Pompa (ESP)            | Frekuensi operasi                                |
| Pressure Control Valve | Tekanan setelan (set point aliran pada mode FCV) |
| Gas Lift               | Tekanan casing permukaan                         |



Perintah yang dikeluarkan pada waktu $t$ menjadi target $x_{\mathrm{sp}}$ setelah waktu mati $t_d$ berlalu, dan posisi aktuator $x$ kemudian maju sepanjang langkah integrasi $\Delta t$ menurut solusi eksak dari $\tau\,\dot{x} = x_{\mathrm{sp}} - x$:



<a id="eq:pn_actuator"></a>

\[
x(t + \Delta t) = x(t)
        + \left[x_{\mathrm{sp}} - x(t)\right]
          \left(1 - e^{-\Delta t / \tau}\right)\tag{67}
\]


Menggunakan bentuk tertutup alih-alih inkremen eksplisit berarti hasil tidak bergantung pada cara integrator memotong interval, dan langkah besar tidak dapat melampaui target. Konstanta waktu $\tau$ dan waktu mati $t_d$ adalah properti setiap blok dan disimpan bersama diagram alir. Keduanya bernilai bawaan nol, yang mereproduksi gerakan seketika dengan tepat, sehingga jaringan yang dibangun sebelum aktuator ada berperilaku seperti sebelumnya. Keduanya tidak berpengaruh pada penyelesaian keadaan tunak.

###### Mengendalikan Jaringan

Setiap blok di dalam jaringan menerbitkan propertinya sendiri ke diagram alir dengan nama gabungan berbentuk `<block>: <property>`. Pengendali PID yang ditempatkan pada diagram alir karena itu dapat membaca tekanan simpul atau laju alir cabang sebagai variabel prosesnya dan menuliskan bukaan katup, bean choke atau setelan pressure control valve sebagai variabel termanipulasinya, tanpa pengendali perlu mengetahui bahwa keduanya berada di dalam satu operasi unit.

Jika besaran yang dikendalikan dan yang dimanipulasi berada pada satuan yang berbeda dan berorde besaran berbeda, yang biasanya terjadi di sini (laju alir dalam kg s$^{-1}$ yang dijaga oleh tekanan dalam Pa), *rentang variabel termanipulasi* (*manipulated variable span*) pengendali sebaiknya diatur agar keluarannya diskalakan pada skala variabel termanipulasi itu sendiri di sekitar bias, dan bukan di sekitar set point variabel yang dikendalikan.

###### Aturan Spesifikasi

Mode dinamis lebih ketat daripada keadaan tunak mengenai kondisi batas, dan aturannya diperiksa sebelum langkah pertama dan bukan di tengah proses. Setidaknya satu batas harus menetapkan tekanan: jika semua batas berupa laju alir, jaringan tidak memiliki tingkat tekanan dan sistem nodal menjadi singular, hal yang pada penyelesaian keadaan tunak hanya dapat tertutup secara kebetulan. Jaringan menuliskan laju alir massa aliran batasnya, sehingga aliran tersebut sebaiknya membawa spesifikasi dinamika *laju alir* (*flow*); aliran batas yang dibiarkan pada spesifikasi tekanan bersaing dengan jaringan untuk variabel yang sama dan jawabannya menjadi bergantung pada urutan perhitungan.

###### Pengaturan







| **Pengaturan**                    | **Satuan** | **Bawaan**                  |
|:----------------------------------|:-----------|:----------------------------|
| Laju perhitungan tekanan-aliran   | langkah    | 1                           |
| Mode kegagalan                    | —          | Pertahankan solusi terakhir |
| Waktu penyelesaian maksimum       | s          | 0 (tanpa batas)             |
| Laju penyegaran diagram           | langkah    | 1                           |
| Konstanta waktu aktuator $\tau$ | s          | 0                           |
| Waktu mati aktuator $t_d$       | s          | 0                           |



Empat yang pertama adalah properti jaringan dan diatur pada tab **Dinamika** (*Dynamics*) editornya; dua yang terakhir adalah properti setiap blok beraktuator. Menaikkan laju perhitungan tekanan-aliran menyelesaikan ulang jaringan hanya setiap $N$ langkah, yang layak dilakukan ketika jaringan komposisional besar terlalu lambat diselesaikan pada setiap langkah dan hidrolikanya jauh lebih cepat daripada loop yang dipelajari. Mode kegagalan menentukan apa yang terjadi ketika suatu langkah tidak terselesaikan: mempertahankan solusi terakhir dan memberi peringatan memungkinkan integrasi bertahan dari satu langkah yang buruk, sedangkan membatalkan menghentikan proses di langkah tersebut. Waktu penyelesaian maksimum adalah batas waktu dinding (wall-clock) pada satu langkah, dan laju penyegaran diagram membatasi seberapa sering editor jaringan yang terbuka dibangun ulang selama proses berjalan.

Menjalankan jaringan pipa dalam mode dinamis memerlukan tingkat langganan yang lebih tinggi. Berbeda dengan pilihan solver, yang beralih ke metode yang lebih lambat, di sini tidak ada metode pengganti.

##### Sumur Produksi dan Analisis Nodal {#sec:pn_nodal}

Pada solver Newton nodal dengan model aliran komposisional, Jaringan Pipa berfungsi ganda sebagai alat jaringan produksi keadaan tunak dan analisis nodal. Sumur produksi dirakit dari **Inflow Performance Relationship** (IPR) pada sandface, rangkaian tubing yang terdiri dari satu atau lebih segmen pipa multifasa, dan **Choke** kepala sumur; manifold dan flowline ekspor kemudian mengumpulkan beberapa sumur ke dalam sistem bersama.

###### Inflow Performance (IPR)

Blok IPR menentukan laju yang diberikan reservoir ke dasar sumur sebagai fungsi drawdown $P_r - P_{wf}$, dengan $P_r$ adalah tekanan reservoir dan $P_{wf}$ tekanan alir dasar sumur . Tersedia dua bentuk: indeks produktivitas linear,


<a id="eq:ipr_pi"></a>

\[
q = J\,(P_r - P_{wf}),\tag{68}
\]


dan hubungan solution-gas-drive Vogel untuk reservoir jenuh,


<a id="eq:ipr_vogel"></a>

\[
\frac{q}{q_{\max}} = 1 - 0.2\,\frac{P_{wf}}{P_r}
                          - 0.8\left(\frac{P_{wf}}{P_r}\right)^{\!2}.\tag{69}
\]


Ditempatkan di antara batas reservoir dan simpul dasar sumur, IPR menutup analisis inflow–outflow (IPR $\times$ VLP) bersama tubing yang mengangkat fluida ke permukaan.

###### Choke Kepala Sumur

Choke adalah pembatas subkritis yang ditentukan oleh diameter bean dan koefisien pelepasan. Untuk aliran kritis (sonik), choke menawarkan model orifis mekanistik, yang membatasi laju pada penurunan tekanan kritis melalui bean, dan korelasi choke kepala sumur tipe Gilbert ,


<a id="eq:gilbert"></a>

\[
P_1 = \frac{A\,q_L\,\mathrm{GLR}^{B}}{d^{C}},\tag{70}
\]


dengan $P_1$ adalah tekanan hulu, $q_L$ laju cairan kotor, GLR rasio gas–cair produksi dan $d$ ukuran bean, dengan himpunan koefisien yang dapat dipilih (Gilbert, Ros, Baxendell, Achong, atau himpunan kustom yang dapat disetel). GLR dan laju cairan berasal dari flash kondisi standar fluida yang diproduksi, sehingga model Gilbert berlaku pada jaringan komposisional; aliran gas kering atau minyak mati kembali ke orifis mekanistik.

###### Artificial Lift

Blok **Pompa** (*Pump*) pada tubing merepresentasikan electrical submersible pump (ESP). Penurunan peringkat gas bebas opsionalnya memodelkan kehilangan head akibat gas bebas pada intake: fraksi volume gas (GVF) intake dibaca dari flash pada tekanan intake yang hidup, dan head yang dihasilkan diskalakan dengan faktor yang turun secara linear dari satu (di bawah GVF onset yang dapat disetel) hingga nol pada GVF gas-lock yang dapat disetel . Karena tekanan intake diambil langsung dari penyelesaian, penurunan peringkat mengikuti titik operasi. Injeksi **Gas-lift** dimodelkan pada sebuah simpul, tempat gas yang diinjeksikan bercampur dan mengalami flash dengan fluida yang diproduksi; produksi kemudian mengikuti kurva kinerja gas-lift klasik, naik seiring injeksi hingga optimum dan turun ketika gas tambahan menaikkan gradien gesekan .

##### Penyaringan Flow Assurance {#sec:pn_flowassurance}

Dengan memilih segmen pipa yang telah terselesaikan dan memilih *Flow Assurance* dari menu Tools pada desainer, pipa disaring terhadap sekumpulan batas integritas di sepanjang panjangnya. Setiap penyaringan membaca profil hidrolik segmen yang telah konvergen, sehingga hasilnya konsisten dengan jaringan yang terselesaikan; fluida yang tidak memiliki fasa atau data yang diperlukan suatu penyaringan hanya melaporkan tidak ada risiko untuk penyaringan tersebut.

- **Erosi**: batas kecepatan erosi API RP 14E , $V_e = C/\sqrt{\rho_{ns}}$, yang dievaluasi pada densitas campuran tanpa selip $\rho_{ns} = \lambda_L\rho_L + (1-\lambda_L)\rho_g$; plot menggambar kecepatan campuran terhadap batas dan menandai setiap inkremen tempat rasionya mencapai satu.

- **Hidrat**: temperatur pembentukan hidrat pada tekanan pipa, dari model hidrat gas alam (van der Waals–Platteeuw sebagaimana diimplementasikan oleh Parrish dan Prausnitz, Klauda–Sandler, dan Chen–Guo)  , diinterpolasi sepanjang traverse; temperatur alir ditumpangkan dan bagian yang mendingin ke daerah hidrat diarsir. Memerlukan air dalam fluida.

- **Wax**: temperatur kemunculan wax (cloud point), diambil sebagai temperatur tertinggi tempat fasa wax padat pertama kali mengendap pada tekanan pipa dalam flash kesetimbangan padat–cair mesin ; inkremen tempat temperatur alir turun di bawahnya ditandai. Memerlukan senyawa yang memiliki data peleburan (parafin berat).

- **Asfalten**: penyaringan stabilitas de Boer indikatif  yang mengklasifikasikan minyak (tidak bermasalah, ringan-hingga-sedang, atau parah) dari densitas stock-tank-nya dan superjenuh $P_r - P_b$ pada masukan, dan menggambar profil titik gelembung yang dihitung secara rigorus terhadap tekanan alir, menandai tempat pipa melewati titik gelembung. DWSIM tidak memiliki model asfalten prinsip pertama, sehingga batas de Boer merupakan penyaringan indikatif yang perlu disetel dengan pengalaman lapangan. Memerlukan minyak dengan titik gelembung.

- **Liquid loading**: untuk sumur gas, kriteria tetesan Turner , dengan kecepatan gas kritis


<a id="eq:turner"></a>

\[
V_c = \frac{C\,\sigma^{1/4}(\rho_L - \rho_g)^{1/4}}{\rho_g^{1/2}}\tag{71}
\]


  (konstanta SI $C = 6.558$, nilai yang disesuaikan 20%; nilai Coleman yang tidak disesuaikan adalah 5.464) digambar terhadap kecepatan gas superfisial; inkremen tempat kecepatan gas turun di bawah $V_c$ ditandai sebagai loading. Memerlukan aliran dua fasa gas–cair.

##### Analisis Scaling dan Korosi {#sec:pn_scaling}

Dengan memilih segmen pipa yang telah terselesaikan dan memilih *Scaling & Corrosion* dari menu Tools, kimia air elektrolit dikopel dengan flowline, kemampuan yang tidak dimiliki alat jaringan nodal standar. Inkremen demi inkremen, dari pH in-situ dan spesiasi ionik, alat ini menghitung laju korosi $\mathrm{CO_{2}}$/$\mathrm{H_{2}S}$/$\mathrm{O_{2}}$ (de Waard–Milliams dengan faktor film NORSOK M-506, dan penyaringan retak tegangan sulfida NACE MR0175)  dan kecenderungan scaling mineral, yang dinyatakan sebagai indeks saturasi untuk kalsit, barit, gipsum, anhidrit, selestit, siderit dan lainnya,


<a id="eq:si"></a>

\[
\mathrm{SI} = \log_{10}\!\left(\frac{\mathrm{IAP}}{K_{sp}}\right) > 0\tag{72}
\]


yang menunjukkan superjenuh . Tampilan ini memplot laju korosi dan indeks saturasi terhadap jarak dan menampilkan laporan lengkap ekstensi, termasuk dosis inhibitor dan estimasi sisa umur API 570/579 . Fitur ini memerlukan air terproduksi membawa senyawa ion brine (spesies *(ion)* dari basis data elektrolit DWSIM) bersama $\mathrm{CO_{2}}$/$\mathrm{H_{2}S}$, dan ekstensi *Corrosion & Scaling* terpasang.

##### Fluida Black Oil dan Kalibrasi PVT {#sec:pn_blackoil}

Untuk jaringan minyak bumi, fluida dapat dimodelkan dengan paket properti **Black Oil**, yang merepresentasikan fluida terproduksi dengan rasio gas–minyak larutan $R_s$, faktor volume formasi minyak $B_o$, titik gelembung $P_b$, dan viskositas fasa bukan dengan deskripsi komposisional penuh. Korelasinya adalah korelasi Standing untuk $R_s$, $P_b$ dan $B_o$ , Beggs–Robinson untuk viskositas minyak , dan Dranchuk–Abou-Kassem untuk faktor kompresibilitas gas .

Karena korelasi tersebut bersifat umum, pembuat senyawa Black Oil menawarkan langkah kalibrasi PVT laboratorium. Masukkan titik PVT terukur (tekanan, temperatur, dan salah satu dari $R_s$, $B_o$ dan viskositas minyak) bersama titik gelembung terukur dan temperatur reservoir, dan *Calibrate* mencocokkan pengali koreksi untuk setiap besaran sebagai rata-rata rasio terukur-terhadap-terkorelasi. Keempat pengali (bawaan satu, artinya belum dikalibrasi) disimpan bersama senyawa (`BO_RsMult`, `BO_BoMult`, `BO_PbMult`, `BO_OilViscMult`) dan diterapkan pada $R_s$, $B_o$, $P_b$ dan viskositas minyak pada setiap evaluasi dan dalam pemisahan flash, sehingga fluida black-oil dapat dicocokkan dengan laporan laboratorium tanpa meninggalkan model black-oil.

##### Alat Analisis dan Plot {#sec:pn_tools}

Menu Tools pada desainer menghimpun tampilan analisis. Selain *Flow Assurance* dan *Scaling & Corrosion*, menu ini menyediakan:

- **Plot Profiles of Selected Pipes**: mengurutkan segmen pipa terpilih dari kepala ke ekor menurut simpul bersama dan menggabungkan profil per inkremennya menurut jarak kumulatif, menghasilkan satu traverse sepanjang rangkaian sumur atau jalur aliran (tekanan, temperatur, holdup, kecepatan fasa dan lainnya).

- **Nodal Analysis Plot (IPR $\times$ VLP)**: untuk sumur produksi, memplot kurva inflow (IPR) dan outflow (VLP) dalam tekanan alir dasar sumur terhadap laju dan menandai titik operasi pada perpotongannya. Kurva dibangun dari model cabang yang sama dengan yang digunakan solver , sehingga titik operasi cocok dengan jaringan yang terselesaikan.

- **Laporan Lapangan** (*Field Report*), **Alokasi Gas Lift** (*Gas Lift Allocation*) dan **Target Lapangan** (*Field Target*) melengkapi alat analisis produksi.

- **Laporan Jaringan Pipa...** (*Pipe Network Report...*): membuka laporan jaringan di jendela laporan diagram alir, dengan tabel blok menurut jenisnya dan profil kontinu di sepanjang jalur yang terdiri atas beberapa segmen pipa (Bagian [Laporan Jaringan Pipa](#sec:pn_report)).

##### Jaringan Flare dan Relief {#sec:pn_flare}

Jaringan flare adalah jaringan pipa yang sumbernya adalah perangkat pelepas tekanan dan satu-satunya batas tekanannya adalah atmosfer di belakang ujung flare. Solver nodal kemudian mengembalikan backpressure terbangun pada setiap perangkat secara implisit. Empat blok dan satu model aliran melayani keperluan ini.

Dua pertanyaan yang berbeda diajukan pada jaringan semacam ini, dan masing-masing memiliki perintahnya sendiri pada menu Tools di editor jaringan. Jika jaringan sudah ada dan pertanyaannya adalah apakah jaringan itu mampu menahan beban pelepasan, *Evaluasi Jaringan Flare yang Ada (Rating)* (*Rate Existing Flare Network (Rating)*) mengambil ukuran pipa dan orifis apa adanya, menjalankan skenario, dan melaporkan apa yang lolos dan apa yang gagal; perintah ini tidak mengubah ukuran apa pun. Jika jaringan sedang didesain dan pertanyaannya adalah ukuran apa yang diperlukan, *Tentukan Ukuran Jaringan Flare* memperbesar pipa hingga setiap batas terpenuhi. Keduanya membaca masukan yang sama: perangkat pelepas tekanan, pipa, dan skenario pelepasan yang dijelaskan di bawah.

###### Perangkat relief

Sumber khusus (PSV, katup balanced-bellows atau pilot-operated, rupture disk) yang menginjeksikan laju relieving, komposisi (aliran terkaitnya) dan temperatur ke simpul di flensa keluarannya. Dari tekanan simpul yang telah terselesaikan, sumber ini melaporkan, menurut API 520 Bagian I , backpressure total dan terbangun sebagai persentase tekanan set gauge terhadap batas yang diizinkan untuk tipenya: backpressure terbangun pada katup konvensional tidak boleh melebihi overpressure yang diizinkan (10 % pada overpressure 10 %), backpressure total pada katup balanced-bellows dibatasi 30 % (dengan koreksi kapasitas Gambar 30 $K_b$ untuk overpressure yang diizinkan hingga 50 %) dan pada katup pilot-operated 50 %. Sumber ini juga melaporkan rezim aliran (kritis ketika backpressure di bawah tekanan aliran kritis), luas efektif yang dibutuhkan lajunya (gas, cairan dengan koreksi viskositas dan faktor Gambar 31 $K_w$, atau dua fasa dengan metode omega), orifis API 526  yang menampungnya, dan kapasitas terperingkat dari orifis terpasang pada backpressure tersebut. Pada mode *Rated Capacity* laju yang diinjeksikan adalah kapasitas orifis terpasang; pada mode *Penentuan Ukuran* (*Sizing*) laju diberikan dan orifis dilaporkan.

###### Model aliran gas kompresibel

Untuk header gas, jaringan menjalankan model aliran *Compressible Gas*: setiap pipa dilalui per inkremen dengan neraca momentum


<a id="eq:pn_gasmarch"></a>

\[
-\mathrm{d}p = \frac{f}{D}\,\frac{\rho v^2}{2}\,\mathrm{d}x
    + K_f\,\frac{\rho v^2}{2}\,\frac{\mathrm{d}x}{L}
    + G^2\,\mathrm{d}\!\left(\frac{1}{\rho}\right) + \rho g\,\mathrm{d}z\tag{73}
\]


dengan $G$ adalah fluks massa, $f$ faktor gesekan Churchill dan $K_f$ tahanan fitting yang tersebar sepanjang panjang pipa; keadaan gas mengikuti jalur isotermal secara bawaan, yang direkomendasikan API 521 untuk pipa pembuangan karena sedikit lebih konservatif, atau jalur adiabatik (Fanno). Setiap pipa melaporkan bilangan Mach maksimum dan keluarannya terhadap batas per pipa (0.5 pada header, 0.7 pada lateral untuk beban puncak singkat ), tekanan keluar sonik ketika tercekik, temperatur minimum di sepanjangnya, serta bagian gesekan, percepatan dan statis dari penurunan tekanannya. Pipa yang tercekik tidak dapat melewatkan lebih dari laju sonik, yang diberlakukan solver melalui penghalang mulus sehingga jaringan tetap konvergen; relief dua fasa tetap menggunakan model komposisional.

###### Knockout drum, seal drum dan ujung flare

Knockout drum adalah separator sebaris dengan pemeriksaan ukuran API 521: kecepatan uap yang diizinkan dari pengendapan tetesan desain (300 hingga 600 $\mu$m) terhadap kecepatan aktual, serta volume holdup yang dibutuhkan cairan skenario terhadap volume yang tersedia. Seal drum adalah cabang satu arah yang penurunan tekanannya adalah head seal $\rho_s g h$ ditambah kehilangan velocity head. Ujung flare menjatuhkan velocity head keluar pada densitas keluar, membatasi laju pada nilai sonik ujung dan memeriksa bilangan Mach keluar; ia juga menghitung pelepasan panas dari nilai kalor bawah campuran, panjang nyala $L = 0.00326\,Q^{0.478}$, nyala yang dibengkokkan angin menurut diagram distorsi API 521 (rentang horizontal dan vertikalnya terhadap rasio kecepatan angin terhadap kecepatan keluar, pusat nyala pada setengah dari masing-masing), panas radiasi pada target


<a id="eq:pn_radiation"></a>

\[
K = \frac{\tau F Q}{4 \pi D^2}\tag{74}
\]


dengan transmisivitas API 521 $\tau$ dan fraksi teradiasi $F$, tinggi stack yang menurunkan $K$ hingga batas (4.73 kW m$^{-2}$ ketika diperlukan tindakan darurat beberapa menit, 1.58 kW m$^{-2}$ untuk paparan kontinu), dan tingkat tekanan suara pada 30 m, $L_{30} = L(\mathrm{PR}) + 10\log_{10}(\tfrac{1}{2} m c^2)$, yang diredam oleh $20\log_{10}(r/30)$ hingga target .

###### Skenario relief dan kasus beban

Skenario adalah satu kontingensi: perangkat yang melakukan relief bersama dan lajunya; perangkat yang tidak disebut skenario tetap tertutup. *Relief Scenarios* pada menu Tools menyimpan tabel perangkat-menurut-skenario, menjalankan setiap skenario secara berurutan (setiap penyelesaian dimulai dari yang terakhir) dan menyebutkan skenario penentu per perangkat (margin terbesar atas backpressure yang diizinkan), per pipa (bilangan Mach tertinggi) dan keseluruhan; jaringan ditinggalkan dalam keadaan terselesaikan pada skenario penentu, dan properti *Active Relief Scenario* memilih skenario yang diberlakukan setiap penyelesaian berikutnya. *Relief Load Cases* menghitung laju dari diagram alir dengan metode API 521: api pada bejana basah ($Q = C F A^{0.82}$ pada luas basah dalam zona api, $W = Q/\lambda$ pada tekanan relieving), api pada bejana berisi gas (bentuk temperatur dinding), keluaran terblokir di belakang pompa (kurva head) atau katup kendali terbuka lebar (bentuk ISA gas, cairan dan dua fasa), katup kendali gagal-terbuka dan gas blow-by, kehilangan pendinginan dan masukan panas abnormal ($W = Q/\lambda$), ekspansi termal cairan yang terkurung ($W = \alpha_v Q/c_p$), pecahnya tabung penukar panas (dua kali luas tabung: gas tercekik atau subsonik, cairan orifis, dua fasa omega) dan kasus komposit yang menjumlahkan kasus lain. Objek diagram alir yang dilindungi menyediakan geometri, beban, kurva dan tekanan; kasus yang dituliskan ke dalam skenario dihitung ulang pada setiap proses batch. *Flare Network Report* menghimpun tabel perangkat, pipa, peralatan dan radiasi dari semua skenario.

###### Mengevaluasi jaringan yang ada

*Evaluasi Jaringan Flare yang Ada (Rating)* pada menu Tools menjawab apakah jaringan yang sudah dibangun mampu menahan beban pelepasannya. Prosedurnya adalah sebagai berikut.

1.  Gambar jaringan sebagaimana dibangun: satu *Perangkat Pelepas Tekanan* untuk setiap katup atau cakram, tailpipe, lateral, dan header sebagai blok *Pipa* dengan panjang nyata dan diameter dalamnya, knockout drum, seal drum, dan ujung flare jika sistem memilikinya, dan sebuah *Sink* dengan spesifikasi tekanan (atmosfer) di ujungnya.

2.  Pada setiap perangkat pelepas tekanan, pilih aliran material terkait (fluida yang dilepaskannya), masukkan tekanan setel dan overpressure, pilih tipe perangkat, dan pilih *Orifis Terpasang* yang tercantum pada pelat namanya.

3.  Pada *Pengaturan*, pilih solver *Newton Nodal* dan model aliran *Gas kompresibel*.

4.  Buka *Evaluasi Jaringan Flare yang Ada (Rating)*, klik *Skenario Pelepasan* dan tambahkan satu skenario untuk setiap kontingensi (kebakaran pabrik, kegagalan daya, outlet tersumbat), dengan laju setiap perangkat yang melepas tekanan di dalamnya. Jika laju tersebut tidak diketahui, *Kasus Beban Pelepasan* menghitungnya dari diagram alir dengan metode API 521.

5.  Baca tab *Daftar periksa masukan*. Setiap baris menyebutkan sebuah blok, menyatakan apa yang hilang dan di mana mengisinya. Baris yang ditandai *Perbaiki* menghentikan evaluasi, baris yang ditandai *Tinjau* layak diperiksa, dan baris yang ditandai *Catatan* bersifat informasi. Klik *Periksa Masukan* setelah setiap perbaikan.

6.  Klik *Evaluasi Jaringan*.

Evaluasi kemudian menjalankan setiap skenario pada jaringan sebagaimana dibangun. Jika opsi *Jalankan juga setiap perangkat secara tunggal pada kapasitas terukur orifisnya* dicentang, evaluasi menambahkan satu proses per perangkat pada kapasitas orifis terpasangnya, karena API 520 Part II (Section 5.3)  memeriksa lateral dan tailpipe sebuah perangkat pada kapasitas ratingnya. Ukuran pipa dan orifis sama setelah proses selesai seperti sebelumnya, dan diagram dibiarkan terselesaikan pada skenario terburuk dalam daftar.

Hasilnya muncul dalam lima tab. *Temuan* mencantumkan apa yang gagal sebagai kalimat: perangkat atau pipa, skenario, nilai terhadap batasnya, dan, untuk perangkat di atas tekanan balik yang diizinkan, pipa dengan penurunan tekanan terbesar pada jalurnya menuju flare, yang menjadi kandidat pertama untuk ukuran yang lebih besar. *Perangkat pelepas tekanan* memiliki dua penilaian untuk setiap perangkat. Penilaian kapasitas membandingkan luas orifis yang diperlukan beban terbesar pada tekanan balik skenario itu (API 520 Part I) dengan luas terpasang, sebagai persentase: di atas 100 % orifis terpasang terlalu kecil untuk beban tersebut. Penilaian tekanan balik membandingkan tekanan balik yang terbentuk pada katup konvensional, atau tekanan balik total pada tipe lainnya, dengan nilai yang diizinkan. Jika tekanan balik mencapai tekanan pelepasan dalam suatu skenario, perangkat sama sekali tidak dapat melepaskan fluida dan baris itu menyatakannya. *Pipa* memberikan bilangan Mach tertinggi setiap pipa terhadap batasnya dan apakah pipa tersebut tercekik (choke), beserta skenario yang menentukan. *Drum, seal, dan ujung flare* memberikan kecepatan uap knockout drum, penurunan tekanan seal drum dan bilangan Mach keluaran ujung flare terhadap batasnya. *Laporan* berisi tabel yang sama sebagai satu dokumen, yang disalin oleh *Salin Laporan* ke clipboard. *Detail Skenario* membuka Laporan Jaringan Flare dengan tabel setiap skenario, termasuk tabel radiasi.

Jaringan dinyatakan lolos jika setiap perangkat, pipa, dan item peralatan berada dalam batasnya pada setiap proses; properti *Flare Rating Pass* dari blok itu kemudian bernilai 1. Jika suatu skenario tidak konvergen, evaluasi menyatakannya dalam temuan dan angka skenario tersebut harus dibaca sebagai indikatif.

###### Desain

*Tentukan Ukuran Jaringan Flare* adalah perintah desain: perintah ini mengubah ukuran pipa, sehingga bukan perintah yang digunakan pada jaringan yang hanya diperiksa. Perintah ini memperbesar pipa yang ditandai untuk penentuan ukuran melalui ukuran nominal ASME B36.10  (dinding standar atau extra-strong), menjalankan setiap skenario pada setiap putaran, ditambah satu skenario per perangkat sendiri pada kapasitas rating orifis terpasangnya, karena API 520 Part II (Section 5.3)  menentukan ukuran lateral dan tailpipe perangkat berdasarkan kapasitas ratingnya dan header bersama berdasarkan kapasitas yang diperlukan, hingga tidak ada pipa yang melebihi batas Mach-nya atau tercekik dan setiap perangkat berada dalam tekanan balik yang diizinkan: pelanggaran Mach melompatkan diameter dalam sebesar $\sqrt{\mathrm{Ma}/\mathrm{Ma}_{\max}}$, dan pelanggaran tekanan balik memperbesar pipa dengan penurunan terbesar pada jalur perangkat menuju flare. Perangkat dalam mode Sizing menerima orifis API 526 yang dibutuhkan skenario yang menentukannya. Temuan drum, seal, dan ujung flare tetap berada dalam laporan untuk insinyur.

###### Alat penentuan ukuran flare stack

*Size Flare Stack* pada menu Tools mengambil ujung flare yang dipilih (gasnya dari penyelesaian terakhir) atau masukan yang diketik dan mengerjakan Bagian 4.4.2 dan 5.4.3 API RP 521 : diameter ujung untuk bilangan Mach desain (5.4.3.1.1, persamaan 24; 0.2 untuk aliran normal, 0.5 untuk puncak singkat), penurunan tekanan ujung, pelepasan panas dan panjang nyala (Gambar 9), nyala yang dibengkokkan angin (Gambar 10), tinggi stack yang menjaga batas radiasi pada suatu target (persamaan 20 dengan transmisivitas C-2, radiasi matahari ditambahkan), serta profil radial ke arah searah dan berlawanan angin dari stack untuk panas radiasi, temperatur kesetimbangan permukaan yang terpapar (neraca panas 4.4.2.3.2, radiasi terserap terhadap konveksi dan re-radiasi), waktu paparan hingga ambang nyeri (Tabel 7) dan kebisingan (5.4.4.3). Alat ini juga menelusuri gas naik melalui riser, isotermal atau adiabatik dengan gesekan, fitting dan gravitasi, dan melaporkan profil tekanan, temperatur, kecepatan dan Mach serta tekanan dasar yang diberikan stack pada header. Ujung dan stack yang telah ditentukan ukurannya dapat dituliskan ke blok.

###### Alat penentuan ukuran knockout drum

*Size Knockout Drum* mengikuti 5.4.2.1: kecepatan pengendapan tetesan desain dari koefisien drag (Gambar 20, persamaan 30 dan 32), drum vertikal berdasarkan luas uap dan holdup cairan (persamaan 46 sampai 49), dan drum horizontal berdasarkan tabel percobaan standar (Tabel 13 dan 14): untuk setiap diameter, segmen cairan slop dan holdup, ruang uap yang tersisa, waktu pengendapan melintasinya, kecepatan uap untuk satu atau dua lintasan dan panjang silinder minimum; cangkang terkecil dipilih dan setiap percobaan yang layak dapat dituliskan ke blok.

###### Flare di jendela 3D

*Flare dalam 3D* (*Flare in 3D*), yang dibuka dari dialog Penentuan Ukuran Flare Stack (*Flare Stack Sizing*) dan dari Laporan Jaringan Flare (*Flare Network Report*), menggambar stack ujung flare dalam ukuran sebenarnya pada jendela 3D DWSIM, dengan nyala sepanjang sumbu Gambar 10-nya, dan medan radiasi dari pendekatan sederhana API RP 521  di atas pabrik. Stack berdiri pada posisi pabrik simpul masukan ujung, dalam kerangka model pabrik 3D, dan pengguna dapat menyeretnya di jendela ke tempat baru, yang diingat oleh simpul. Pusat nyala terletak di tengah sumbu nyala (C.2.5), dan pada setiap titik radiasi adalah $K = \tau F Q / (4 \pi D^2)$, dengan $D$ diukur dari pusat nyala dan $\tau$ dari persamaan C-2. Kurva tanah pada tingkat Tabel 8 (1.58, 4.73, 6.31, 9.46 dan 15.77 kW/m$^2$, atau tingkat milik pengguna) berasal dari grid dengan marching squares, pada permukaan tanah atau pada elevasi yang dipilih, dan isoterm permukaan yang terpapar berasal dari neraca panas yang sama dengan alat penentuan ukuran. Dengan setiap arah angin, angin terburuk membengkokkan pusat nyala menuju setiap titik, sehingga medan hanya bergantung pada jarak $\rho$ dari sumbu stack, dengan jarak horizontal $|\rho - \Sigma\Delta x/2|$ ke pusat nyala, dan kurvanya adalah selubung yang menjadi dasar penggambaran area steril. Penampang vertikal melalui stack sepanjang angin menunjukkan medan pada platform dan stack itu sendiri. Peralatan pada model pabrik 3D dan bangunan pada situs 3D diperiksa pada titik jejaknya yang terdekat dengan pusat nyala terhadap batas untuk bangunan (1.58 kW/m$^2$, paparan kontinu) dan batas untuk peralatan (9.46 kW/m$^2$, tindakan darurat mendesak), dan laporan mendapat jangkauan setiap tingkat searah angin, berlawanan angin dan dengan setiap arah angin, serta tabel paparan ini. Tingkat tersebut dapat dibandingkan dengan nyala saja, seperti tinggi stack dan radiasi pada target, atau dengan nyala dan matahari. Sepanjang sumbu searah dan berlawanan angin, medan mereproduksi profil radial alat penentuan ukuran, dan kurva nyala tanpa angin adalah lingkaran dengan jari-jari analitik. Metode ini mempertahankan keterbatasan pendekatan sederhana: sumber titik pada pusat nyala, tanah datar, dan tidak ada perisai oleh peralatan atau bangunan.

###### Validasi terhadap contoh terselesaikan API

Perhitungan jaringan relief diperiksa terhadap contoh terselesaikan API RP 520 Bagian I  dan API RP 521 , yang dijalankan melalui kode yang sama dengan yang digunakan blok. Tabel [6](#tab:pn_flare_valid) mencantumkan kasus, bagian standar tempat setiap kasus berasal, nilai yang diberikan standar, dan nilai yang dikembalikan DWSIM.



<a id="tab:pn_flare_valid"></a>



| **Kasus** | **Referensi** | **Standar** | **DWSIM** |
|:---|:---|:---|:---|
| Luas relief gas, aliran kritis (24 260 kg/h, $M$ = 65, 348 K, 670 kPa, $Z$ = 0.84, $k$ = 1.09) | API 520 Pt I, 3.6.2.2 | 3179 mm$^2$ | 3185 mm$^2$ |
| Luas relief gas, aliran subkritis (tekanan balik 532 kPa) | API 520 Pt I, 3.6.3.2 | 3610 mm$^2$ | 3644 mm$^2$ |
| Tekanan aliran kritis pada kasus yang sama | API 520 Pt I, Tabel 7 | 395 kPa | 393 kPa |
| Luas relief cairan (6814 L/menit, $G$ = 0.90, $K_d$ = 0.65, $K_w$ = 0.97) | API 520 Pt I, 3.8.2 | 3066 mm$^2$ | 3067 mm$^2$ |
| Sama, dengan koreksi viskositas $K_v$ = 0.964 | API 520 Pt I, 3.8.2.5 | 3180 mm$^2$ | 3188 mm$^2$ |
| Balanced-bellows $K_b$, overpressure 10 %, 40 % dari set | API 520 Pt I, Gbr. 30 | 0.85 | 0.85 |
| Balanced-bellows $K_w$ (cairan), 50 % dari set | API 520 Pt I, Gbr. 31 | 0.67 | 0.67 |
| Panjang nyala pada $Q$ = 6.3 $\times$ 10$^8$ W | API 521, Gbr. 9 | 52 m | 52.4 m |
| Distorsi nyala, $U_\infty/U_j$ = 0.156 ($\Sigma\Delta x$, $\Sigma\Delta y$) | API 521, C.2.4, Gbr. 10 | 44.2 m, 18.2 m | 44.3 m, 18.1 m |
| Distorsi nyala, $U_\infty/U_j$ = 0.062 | API 521, C.2.4, Gbr. 10 | 37.4 m, 27.6 m | 37.5 m, 27.5 m |
| Tinggi stack untuk 6.3 kW/m$^2$ pada 45.7 m, Mach ujung 0.2 | API 521, C.2.5 | 33.7 m | 33.7 m |
| Tinggi stack untuk 6.3 kW/m$^2$ pada 45.7 m, Mach ujung 0.5 | API 521, C.2.5 | 27 m | 27.0 m |
| Jarak dari pusat nyala untuk 9.5 kW/m$^2$ ($Q$ = 6.3 $\times$ 10$^6$ kW, $F$ = 0.3) | API 521, C.3.4 | 126 m | 125.8 m |
| Transmisivitas, kelembapan 50 %, 30.5 m | API 521, pers. C-2 | 0.825 | 0.825 |
| Diameter ujung untuk Mach 0.2 dan 0.5 (45 455 kg/h, $M$ = 46.1, 422 K) | API 521, C.2.2 | 0.46 m, 0.29 m | 0.457 m, 0.289 m |
| Kecepatan pengendapan knockout drum (300 $\mu$m, 496.6 / 2.9 kg/m$^3$, 0.01 cP) | API 521, 5.4.2.1 | 0.71 m/s | 0.69 m/s |
| Percobaan drum horizontal, $D$ = 2.44 m: luas uap, kecepatan uap, panjang minimum | API 521, Tabel 14 | 1.89 m$^2$, 3.9 m/s, 5.6 m | 1.89 m$^2$, 3.88 m/s, 5.83 m |
| Diameter drum vertikal untuk kasus yang sama | API 521, pers. 49 | 3.6 m | 3.68 m |
| Kebisingan flare pada 30 m (14.6 kg/s, $c$ = 353 m/s, PR = 3) | API 521, 5.4.4.3 | 114 dB | 113.6 dB |

Tabel 6: Perhitungan jaringan flare terhadap contoh terselesaikan API RP 520 / 521



Luas subkritis gas dan kecepatan pengendapan berbeda dari standar karena pembacaan grafik: standar membaca $F_2$ = 0.86 dari Gambar 34 dan koefisien drag $C$ = 1.3 dari Gambar 20, sedangkan DWSIM mengevaluasi ekspresi $F_2$ dan kurva drag bola standar. Perbedaan lainnya berasal dari pembulatan pada aritmetika standar. Beban relief mengikuti API 521 Bagian 3: api pada bejana basah dengan persamaan 3 dan 4 dengan faktor lingkungan Tabel 5 (3.15.2.1), api pada bejana berisi gas dengan persamaan 8 (3.15.2.1.2), kalor laten minimum 50 Btu/lb di dekat titik kritis (3.15.3.1), pecahnya tabung sebagai dua orifis (3.18.3), dan kegagalan daya sebagai jumlah beban yang terdampak (3.17). Pipa pembuangan mengikuti Bagian 5.4.1.3: aliran isotermal secara bawaan (5.4.1.3.2), tekanan kritis pada keluaran pipa (persamaan 25 dan 26), tahanan fitting Tabel 11 yang dimasukkan sebagai $K_f$, batas backpressure terbangun sekitar 10 % dari set untuk katup konvensional dan 30 sampai 50 % untuk katup balanced (5.4.1.3.1), dan kecepatan ujung hingga Mach 0.5 untuk aliran puncak (5.4.3.1.1). Kedalaman seal mengikuti persamaan 51 (5.4.2.2) dan drum memeriksa prosedur kecepatan pengendapan pada 5.4.2.1.

##### Jaringan Air Pemadam Kebakaran {#sec:pn_fire}

Jaringan air pemadam kebakaran adalah jaringan air tak termampatkan yang keluarannya adalah outlet pemadam: hidran, hose reel, monitor, nosel semprot, sprinkler dan ruang busa. Jaringan diperiksa terhadap *profil persyaratan*, yaitu kode kebakaran suatu negara bagian atau NFPA dalam edisi yang dipilih pengguna untuk setiap area pabrik yang dilindungi (sebuah *zona*). Pabrik yang dibangun bertahap dapat memiliki satu zona per tahap, masing-masing dengan profil tahun persetujuannya. Alat proteksi kebakaran berada pada menu Tools desainer (Proteksi Kebakaran, *Fire Protection*) di kedua antarmuka, dan perhitungan yang sama tersedia melalui API Otomasi.

###### Outlet pemadam

Outlet pemadam adalah cabang dari simpulnya ke atmosfer. Sebagai *emitter*, alirannya mengikuti tekanan pada katupnya, $p_v$:


<a id="eq:pn_fire_k"></a>

\[
q = K \sqrt{p_v}\tag{75}
\]


dengan $K$ dalam L min$^{-1}$ bar$^{-1/2}$, satuan yang digunakan katalog, atau melalui selang dan ujung nosel, tempat kehilangan Hazen-Williams selang dan kenaikan ke nosel dikurangkan sebelum ujung nosel mengalirkan $q = C_d A_t \sqrt{2 p_n / \rho}$ pada tekanan nosel $p_n$. Dengan *kebutuhan terpaksa* (*imposed demand*), outlet menarik laju alir yang dibutuhkannya dan yang diperiksa adalah tekanan yang diberikan jaringan kepadanya, sebagaimana kode menyatakan persyaratan (laju alir pada tekanan minimum, dibaca pada katup atau pada nosel). Ketika perangkat outlet itu sendiri diketahui, katup juga harus memiliki tekanan yang dibutuhkan perangkat tersebut untuk melewatkan laju alir yang disyaratkan, $(Q/K)^2$ untuk faktor K, sehingga nosel yang terlalu kecil gagal dalam pemeriksaan bahkan ketika jaringan memenuhi tekanan minimum kode. Proporsioner busa adalah cabang yang kehilangannya tumbuh dengan kuadrat laju alir air dari titik terperingkatnya; proporsioner ini melaporkan konsentrat yang didosiskannya (konsentrasi dikali laju larutan) dan apakah laju alir air berada dalam rentang kerjanya. Pipa air mengambil bentuk Hazen-Williams dari profilnya: bentuk SI $J = 10.67\,Q^{1.852}C^{-1.852}D^{-4.871}$ atau bentuk kode kebakaran Brasil $J = 605\,Q^{1.85}C^{-1.85}D^{-4.87}\,10^4$ ($Q$ dalam L min$^{-1}$, $D$ dalam mm), dengan fitting sebagai panjang ekuivalen atau sebagai jumlah $K$ .

###### Profil persyaratan

Profil adalah berkas JSON dalam satuan tetap (L min$^{-1}$, mca, m, mm) dengan tipe sistem hidran (laju alir, tekanan dan tempat pembacaannya, selang dan nosel), jumlah outlet yang terbuka bersamaan, batas (kecepatan, tekanan maksimum, faktor pompa, rentang tekanan taman tangki) dan laju untuk risiko yang dilindungi (pendinginan, busa, saluran tambahan, semprotan pada bejana LPG), setiap nilai dengan sumbernya dan penanda ketika masih harus diperiksa terhadap teksnya. Pustaka menyertakan instruksi São Paulo 2011, 2019 dan 2025 , kode negara bagian Brasil lainnya (beberapa di antaranya mengadopsi kode São Paulo), NBR 13714  dan NFPA; jaringan menyimpan salinan profil yang digunakan zonanya, sehingga berkas membawa persyaratannya sendiri, dan salinan tersebut dapat disunting dan disimpan sebagai profil pengguna. Jika jaringan memiliki profil pembanding, verifikasi dijalankan lagi terhadapnya dan laporan mencantumkan putusan yang berubah.

###### Skenario kebakaran

Skenario menyebutkan outlet yang terbuka dalam satu kebakaran, katup atau pipa seksi yang tidak beroperasi, pompa yang tidak tersedia dan apakah cadangan berada pada tingkat minimumnya; skenario ini diberlakukan pada jaringan untuk satu penyelesaian dan dilepas setelahnya. Pompa siaga tetap mati dalam skenario kecuali pompa utama tidak beroperasi. Pembangkit menuliskan, untuk setiap zona, himpunan hidran atau hose reel yang dibuka bersama oleh profil yang memberikan margin terendah terhadap persyaratan (semua kombinasi hingga sepuluh kandidat, pencarian greedy atas outlet tunggal terburuk di atas jumlah itu), pencarian yang sama dengan setiap katup seksi atau pompa utama tidak beroperasi (outlet yang diisolasi katup dikeluarkan), cadangan pada tingkat minimumnya, dan kebakaran pada setiap risiko yang dilindungi.

###### Risiko yang dilindungi

Risiko yang dilindungi adalah tangki, bola, atau bejana tekan dengan geometri, kelas produk, posisi pada denah pabrik dan outlet yang melindunginya. Kebakaran padanya diubah menjadi kebutuhan outlet dari profil zona: setiap baris adalah


<a id="eq:pn_fire_risk"></a>

\[
Q = r\,A\,f\,F\tag{76}
\]


dengan laju $r$ dari profil, luas $A$ (cangkang tangki yang terbakar, atap atau luas seal untuk busa, permukaan bola), fraksi $f$ (misalnya setengah cangkang tetangga) dan faktor $F$ untuk metode aplikasi; tetangga adalah risiko yang cangkangnya berada dalam jarak profil, dan saluran busa tambahan mengikuti tangki terbesar pada tanggul. Setiap baris membawa durasinya, sehingga air dan konsentrat skenario adalah laju alirnya dikali waktunya.

###### Verifikasi

Setiap skenario diselesaikan dan diperiksa terhadap batas paling ketat dari profil zonanya: laju alir dan tekanan setiap outlet yang terbuka, tekanan maksimum pada nosel, kecepatan dalam pipa dan pada hisap pompa, rentang tekanan hidran taman tangki dan tekanan statis jaringan saat diam, pompa pada kurvanya (tekanan pada churn, head pada 150 % laju alir terperingkat terhadap 65 % head terperingkat, NPSH pada titik operasi dan pada 150 % laju alir terperingkat, titik terperingkat pada kurva) , pompa jockey, cadangan kebakaran (tabel profil, atau laju alir terbesar dikali durasi skenario) dan konsentrat busa, dua kali kebutuhan terbesar ketika harus mencakup pengisian ulang. Laporan perhitungan (HTML atau Markdown, dalam bahasa Portugis atau Inggris, dalam satuan metrik atau AS) memuat dasar perhitungan, diagram, penurunan kebutuhan setiap risiko, tabel hidrolik setiap skenario beserta marginnya, kurva pompa dengan titik operasinya, pemeriksaan beserta sumbernya dan blok tanda tangan.

###### Evaluasi jaringan yang sudah ada

Uji aliran hidran membaca tekanan statis pada pengukur, kemudian tekanan residual ketika satu atau lebih hidran mengalir pada laju terukur. Laju alir yang tersedia pada tekanan residual acuan mengikuti NFPA 291 :


<a id="eq:pn_fire_nfpa291"></a>

\[
Q_R = Q_F \left(\frac{h_R}{h_F}\right)^{0.54}\tag{77}
\]


dengan kedua penurunan dihitung dari tekanan statis. Uji-uji tersebut mengkalibrasi jaringan : pipa dikelompokkan (menurut umur, bahan atau area) dan satu faktor pada C Hazen-Williams setiap kelompok dicocokkan dengan Levenberg-Marquardt  pada logaritma faktor, sehingga penurunan hasil perhitungan dari pembacaan statis ke residual sesuai dengan penurunan terukur; penurunan tersebut menghilangkan galat elevasi dan kurva pompa yang dimiliki bersama oleh kedua pembacaan. Kelompok yang tidak dialiri air oleh uji mempertahankan faktornya satu. Uji pompa tahunan memberikan laju alir, tekanan hisap dan tekanan buang, serta kecepatan pada setiap titik; head bersih menambahkan tinggi pengukur dan velocity head, titik-titik dikoreksi ke kecepatan kurva dengan hukum afinitas ($Q \propto N$, $H \propto N^2$), dibandingkan dengan kurva pabrikan (NFPA 25 meminta investigasi di bawah 95 % dari kurva penerimaan ), dan dicocokkan dengan kuadratik yang dapat digunakan solver sebagai pengganti kurva pabrikan. Ketika jaringan gagal dalam pemeriksaannya, studi peningkatan memberikan ukuran nominal terkecil yang membawa setiap pipa di bawah batas kecepatannya dan dua alternatif untuk outlet di bawah tekanannya: rasio kecepatan pompa kebakaran yang memenuhi setiap skenario (dengan bisection, dengan titik tugas baru) atau pipa yang lebih besar, satu ukuran setiap kali pada pipa dengan kehilangan gesekan terbesar di hulu outlet yang paling tidak menguntungkan.

###### Impor dan ekspor

Berkas masukan EPANET  masuk ke jaringan beserta junction, reservoir, tangki, pipa (termasuk katup searah dan pipa tertutup), pompa beserta kurva head-nya, katup, demand dan emitter, dan jaringan ditulis kembali sebagai berkas EPANET dengan outlet terbuka dari suatu skenario sebagai demand atau emitter. Tabel parit dari spreadsheet (CSV atau XLSX, dengan tabel pipa, simpul, outlet dan reservoir) juga membangun jaringan. Jaringan dari berkas EPANET diselesaikan di sini hingga dalam 3 mm dari tekanan yang diberikan EPANET pada setiap junction.

Model AFT Fathom (berkas `.fth` dari Fathom 12 dan yang lebih baru) masuk dari skenario dasarnya. Pipa membawa panjang, diameter dalam, kekasaran atau C Hazen–Williams, elevasi ujungnya dan fitting-nya (elbow dan tee sebagai panjang ekuivalen NFPA 13 pada pipa Hazen–Williams, dan sebagai nilai K Crane pada yang lain), dan faktor desain gesekan pipa menjadi panjang ekuivalen tambahan. Cabang, tee dan tikungan menjadi simpul, dan K tikungan masuk ke pipa yang mengalir ke dalamnya. Reservoir dan tekanan yang ditetapkan menjadi reservoir, dan pelepasan semprotan dan sprinkler menjadi outlet dengan faktor K-nya. Pompa mengambil polinomial head, efisiensi dan NPSHR dari konfigurasi yang digunakan model, katup K-nya, katup kendali mode dan setpoint-nya, dan penukar panas masuk sebagai katup dengan Kv dari kurva penurunan tekanannya. Skenario lain, kehilangan tee dan perpindahan panas penukar tidak ikut masuk, dan laporan impor mencantumkannya. Pada contoh Hot Water System dari Fathom, katup kendali aliran menahan 220 gal/min, ketiga pompa berjalan pada 82 % sampai 85 % laju alir efisiensi terbaiknya, dan menarik 5.668 hp bersama-sama dibandingkan 5.671 hp pada contoh.

###### Dinamika

Pada proses dinamis (Bagian [Mode Dinamis](#sec:pn_dynamic)), sakelar tekanan bekerja pada pompa kebakaran: pompa dengan tekanan start memulai tundanya setelah tekanan pada pembuangannya turun di bawah setelan, pompa jockey berhenti di atas tekanan stopnya, dan pompa kebakaran tanpa tekanan stop tetap berjalan setelah dimulai, sebagaimana NFPA 20 mensyaratkan pada pengendali otomatis. Sakelar pompa siaga direset ketika pompa lain mengembalikan tekanan sebelum timernya habis. Setelah setiap langkah, reservoir terkuras oleh aliran keluarnya terhadap luas permukaannya, $\mathrm{d}L/\mathrm{d}t = -Q/A$, dan tangki busa oleh konsentrat yang didosiskan; proses mencatat sakelar, start dan stop, cadangan pada tingkat minimumnya dan konsentrat yang habis.

###### Geometri pabrik

Gambar, model 3D dan jangkauan selang memerlukan jaringan berada di pabrik: posisi (timur, utara dan elevasi, dalam m) pada setiap simpul dan outlet serta rute pada setiap pipa, yaitu daftar sudutnya di antara kedua simpul. Posisi berasal dari susunan CAD (DXF, atau DWG melalui CADCraft), tempat outlet dicocokkan dengan tag bloknya dan simpul dengan teks di samping garis, dan topologi menempatkan simpul yang tidak memiliki tag. Posisi juga berasal dari isometrik perpipaan yang dibaca oleh CAD Tools, dari kolom X, Y dan elevasi spreadsheet parit, dari koordinat dan vertex berkas EPANET, atau secara perkiraan dari diagram jaringan, dan setiap posisi mencatat asalnya. Denah pabrik memuat garis luar area yang dilindungi, bangunan, tanggul dan penghalang. Pemeriksaan geometri membandingkan setiap pipa dengan rutenya: jika panjang hidrolik lebih pendek daripada rute, atau perubahan elevasi berbeda dari elevasi simpulnya, pemeriksaan menandai pipa, dan panjang serta perubahan elevasi dapat diambil dari rute.

###### Jangkauan selang

Pemeriksaan jangkauan selang mencakup setiap area yang dilindungi dengan grid titik dan menanyakan apakah hidran atau hose reel menjangkau setiap titik dengan selangnya ditambah jet dari profil . Titik di dalam radius sebuah outlet kemudian diperiksa sepanjang jalur yang dapat ditempuh selang: selang mengikuti jalur terpendek di sekitar bangunan, penghalang dan tangki, dengan kelonggaran di sudut, dan jet mencakup ruas lurus terakhir yang terlihat dari titik. Tanggul tidak menghalangi selang. Pemeriksaan melaporkan fraksi setiap area yang dijangkau selang dan bagian yang tidak dijangkau, dengan outlet terdekat dan panjang selang yang kurang, dan verifikasi menggagalkan zona yang area terlindunginya tidak sepenuhnya terjangkau.

###### Gambar dan model

Tab Dokumen (*Documents*) pada jendela Proteksi Kebakaran menggambar jaringan di CADCraft dan SolidCraft, program ekstensi CAD Tools, dan setiap gambar disimpan sebagai DXF, DWG, PDF dan PNG dengan bingkai dan blok judul:

- P&ID yang disederhanakan digambar dari diagram jaringan. Setiap pipa menjadi satu garis di antara kedua simpulnya dengan nomor garis, ukuran nominal dan panah aliran, dan reservoir, pompa dengan titik tugasnya, katup, proporsioner dan outlet mendapat simbolnya. P&ID lebih mudah dibaca ketika diagram telah ditata secara ortogonal terlebih dahulu.

- Denah hidran menampilkan denah pabrik pada skala yang sesuai dengan lembar, jaringan menurut ukuran, outlet, lingkaran jangkauan setiap hidran dan bagian yang tidak dijangkau selang, beserta jadwal outlet dan ringkasan jangkauan.

- Isometrik garis mengambil setiap garis (pipa dengan tag garis yang sama, atau satu ukuran di antara titik cabang) beserta rute dan dimensinya.

- Lembar data mencakup pompa kebakaran (titik terperingkat, churn, titik 150 %, NPSH, penggerak dan sakelar), proporsioner, reservoir dan outlet.

- Daftar garis dan take-off material memberikan pipa menurut ukuran dan bahan, elbow dari sudut rute, tee dan reducer pada simpul, katup, hidran, selang dan nosel, dalam XLSX dan CSV.

- Model 3D dibangun di SolidCraft (STEP, berkas desain dan gambar), dengan laju alir suatu skenario pada garis dan pemeriksaan benturan, dan model IFC4  membawa hasil hidrolik setiap elemen dalam set properti.

###### Set dokumen

Set dokumen menyimpan setiap gambar dan model dalam satu folder dan menomorinya sebagai satu set (daftar gambar, P&ID, denah hidran, isometrik, lembar data, model 3D dan IFC, dan take-off), dan nama berkas setiap dokumen diawali dengan nomornya. Daftar gambar ditulis dalam XLSX dan CSV dan disimpan dalam berkas jaringan, sehingga laporan perhitungan mengutip gambar dalam bagiannya sendiri. Data blok judul (proyek, pemilik, area, revisi, status, nama penyusun, pemeriksa dan penyetuju, awalan nomor dokumen dan bahasa) juga disimpan dalam berkas jaringan dan dicantumkan pada setiap lembar.

###### Water hammer

Tab Water Hammer pada jendela Proteksi Kebakaran menjalankan transien dengan metode karakteristik . Setiap pipa dipotong menjadi seksi yang dilintasi gelombang tekanan dalam satu langkah waktu $\Delta t$, dan sepanjang karakteristik, tekanan piezometrik $P = p + \rho g z$ dan laju alir $Q$ memenuhi


<a id="eq:pn_moc"></a>

\[
P_i = C_P - B\,Q_i, \qquad P_i = C_M + B\,Q_i, \qquad B = \frac{\rho a}{A}\tag{78}
\]


dengan $C_P$ dan $C_M$ membawa nilai seksi tetangga pada langkah sebelumnya dan gesekan reach. Gesekannya adalah kehilangan Hazen-Williams atau Darcy-Weisbach milik pipa itu sendiri pada laju alir saat itu, sehingga keadaan tunak tempat transien dimulai dipertahankan secara tepat. Kecepatan gelombang setiap pipa adalah


<a id="eq:pn_wavespeed"></a>

\[
a = \sqrt{\frac{K/\rho}{1 + \dfrac{K}{E}\,\dfrac{D}{e}\,c_1}}\tag{79}
\]


dengan modulus bulk $K$ air, modulus $E$ dan tebal $e$ dinding, dan faktor $c_1$ pipa berdinding tebal yang diangkur di seluruh panjang, hanya pada ujung hulunya atau dengan sambungan ekspansi . Langkah waktu menyesuaikan bilangan bulat seksi pada setiap pipa, dan setiap kecepatan gelombang bergeser paling banyak 10 % untuk menyesuaikannya. Pipa yang jauh lebih pendek daripada yang lain bergerak sebagai kolom air kaku.

Pompa, katup, outlet, proporsioner dan perangkat proteksi adalah elemen terkumpul di antara ujung pipa. Pada setiap langkah, simpul yang digabungkan elemen dan laju alir elemen tersebut diselesaikan bersama dengan metode Newton. Ketika tekanan pada suatu seksi atau simpul turun hingga tekanan uap, rongga uap diskret terbentuk dan runtuh ketika volumenya kembali nol (pemisahan kolom). Pompa mengikuti kurvanya sendiri pada zona normalnya dengan hukum afinitas. Di luar zona normal, pompa mengikuti data empat kuadran yang dipublikasikan untuk pompa radial dalam bentuk Suter (kecepatan spesifik 25, SI), dan pergeseran yang menghubungkan kedua kurva memudar menjauh dari tepi zona. Setelah trip, pompa melambat karena inersianya, $I\,\mathrm{d}\omega/\mathrm{d}t = -T$; ketika inersia tidak diberikan, nilainya diperkirakan dari daya dan kecepatan dengan korelasi Thorley . Katup searah pembuangan menutup ketika aliran berbalik, seketika atau setelah tunda, dan pompa yang dimulai naik hingga kecepatan terperingkatnya dalam waktu run-up. Bejana udara menahan bantalan gas yang mengikuti hukum politropik di belakang orifis dengan kehilangan berbeda ke dalam bejana dan keluar darinya. Katup udara membiarkan udara masuk melalui orifis masukannya ketika tekanan turun di bawah atmosfer, dan kantong udara kemudian keluar melalui orifis keluaran yang lebih kecil; laju udaranya adalah laju orifis subsonik atau tercekik. Katup relief terbuka di atas setelannya dalam waktu bukaannya dan membuang ke atmosfer.

Kasus dimulai dari skenario kebakaran, dengan outlet terbuka berjalan sebagai emitter dan dengan outlet tertutup atau pompa berhenti pada awalnya ketika kasus membuka atau memulainya. Generate Cases menuliskan, untuk setiap zona, kegagalan daya, trip setiap pompa kebakaran yang berjalan, outlet terbuka yang menutup dalam 2 s dan kebakaran yang dimulai (outlet terbuka sementara pompa kebakaran start setelah tundanya). Setiap proses memberikan selubung tekanan setiap pipa, riwayat pada simpul, kecepatan dan laju alir pompa serta keadaan perangkat, dan pemeriksaan: tekanan tertinggi terhadap tekanan yang diizinkan setiap pipa, rongga uap, tekanan di bawah atmosfer dan pompa yang berputar mundur. Laporan perhitungan memuatnya dalam bagiannya sendiri. Pada reservoir, pipa dan outlet yang menutup, kenaikannya adalah $\rho a \Delta V$ Joukowsky ditambah line packing, dan gelombang kembali setelah $2L/a$. Pada jaringan berlingkar, head sesuai dengan TSNet  dalam 0.1 % dari ayunan.

##### Tampilan Pabrik dan Perancang Pabrik {#sec:pn_plant_designer}

Ketika simpul memiliki posisi pabrik (lihat geometri pabrik pada bagian [Jaringan Air Pemadam Kebakaran](#sec:pn_fire)), Tampilan Pabrik (*Plant View*) menampilkan jaringan pada pabrik dalam proyeksi paralel yang dapat diputar pengguna di sekelilingnya. Perancang Pabrik (*Plant Designer*), pada jendela yang sama, memungkinkan pengguna menggambar jaringan pada pabrik dengan mouse, kemudian membangun atau memperbarui blok jaringan dari gambar. Keduanya dibuka dari menu Tools perancang jaringan, pada antarmuka klasik dan lintas platform.

###### Tampilan Pabrik

Tampilan berputar mengelilingi dengan seret kanan, bergeser dengan seret tengah (atau seret kiri yang dimulai pada ruang kosong) dan memperbesar dengan roda di sekitar kursor. Tombol 1 sampai 4 memutarnya ke empat tampilan isometrik, 5 ke denah, 6 dan 7 ke elevasi depan dan samping, dan Q dan E memutarnya sebesar 90°; tampilan berpindah ke arah baru dengan animasi singkat. Garis yang lebih jauh dari pengamat memudar ke latar belakang, sehingga kedalaman terlihat tanpa perspektif. Katup, pressure control valve, choke dan proporsioner busa digambar pada bidang pipanya, seperti isometrik perpipaan menggambarnya, sedangkan pompa dan kompresor menghadap pengamat. Pipa dapat diwarnai menurut laju alir, kecepatan atau penurunan tekanan per panjang dari penyelesaian terakhir, dan simpul menurut tekanannya, dalam lima pita dari satu rampa biru dengan legenda; hasil juga dapat berasal dari skenario kebakaran, yang diselesaikan tampilan ketika pengguna memilihnya. Sebuah kartu di pojok kanan atas mencantumkan pintasan mouse dan keyboard alat yang sedang digunakan, dan F1 menyembunyikannya. Minimap di pojok kanan bawah menampilkan seluruh jaringan dengan bagian yang ada di layar, dan klik padanya memindahkan tampilan ke sana. Klik ganda pada pipa, simpul atau outlet membuka bloknya pada perancang jaringan. Tampilan dapat disimpan sebagai gambar, dan laporan perhitungan jaringan air pemadam kebakaran memuat tampilan isometrik dengan tag dan ukuran pipa di samping diagram jaringan.

###### Menggambar pada grid kubus

Perancang menggambar pada grid kubus yang tepi horizontal dan vertikalnya ditentukan pengguna, dan pada level kerja, yaitu bidang horizontal pada bilangan bulat tepi vertikal. Dengan alat pipa, klik pertama mengambil titik: titik gambar yang ada, titik pada pipa (bilangan bulat tepi dari awalnya, yang membuat tee di sana) atau titik grid pada level kerja. Saat mouse bergerak, ruas berikutnya mengikuti sumbu yang ditunjuk mouse, timur-barat, utara-selatan atau vertikal, dan panjangnya mengait ke tepi kubus bulat. Setiap klik menetapkan sudut dan rangkaian berlanjut darinya. Tombol H dan V menjaga ruas tetap horizontal atau vertikal, X, Y dan Z menjaganya pada satu sumbu, dan PageUp dan PageDown menggerakkan level kerja; level kerja juga mengikuti ketinggian rangkaian, sehingga titik berikutnya setelah riser tetap berada di puncaknya. Angka yang diketik selama rangkaian, diikuti Enter, memberikan ruas panjang persis tersebut dalam meter. Jika ruas bertemu titik yang ada pada sumbunya, atau melintasi pipa, ruas berakhir di sana dan bergabung dengan jaringan, dan rangkaian selesai; Esc, klik kanan atau klik ganda juga mengakhiri rangkaian.

Dengan alat pilih, klik memilih ruas pipa, titik atau item, dan seret titik memindahkannya sepanjang sumbu sementara ruasnya mengikuti. Tombol Delete menghapus pilihan, dan setiap suntingan dapat dibatalkan dan diulang dengan Ctrl+Z dan Ctrl+Y. Alat tempatkan menaruh blok jaringan ke dalam gambar: hidran, hose reel, monitor, nosel semprot, sprinkler, ruang busa, reservoir, sumber dan sink berdiri pada satu titik, dan pompa, katup, pressure control valve, proporsioner busa, choke dan kompresor masuk ke dalam pipa di bawah mouse, pada arah pipa digambar. Salinan blok setengah transparan menunjukkan tempat klik akan menaruhnya.

###### Pena dan properti

Pipa digambar dengan pena: tipe pipa (pipa air atau pipa multifasa), ukuran, dipilih di antara ukuran dinding standar ASME B36.10M dari DN 15 hingga DN 600 atau diberikan sebagai diameter dalam, bahan, tag garis dan koefisien Hazen-Williams. Panel di sisi kiri jendela menampilkan pena ketika tidak ada yang dipilih, dan properti pilihan dalam kasus lain: pena, panjang, arah dan tag ruas pipa, jenis, tag, panjang dan arah aliran blok sebaris, jenis dan tag item, dan posisi titik. Ketika pengguna mengubah panjang ruas yang bukan bagian dari lingkaran, semua yang berada di luar ruas bergerak bersama ujungnya, sehingga sudut berikutnya tetap siku.

###### Memperbarui jaringan

Update 2D Diagram mengubah gambar menjadi blok. Simpul ditempatkan pada setiap ujung, cabang, item dan blok sebaris, dan pada setiap titik tempat pena berubah; pipa ditempatkan pada setiap rangkaian ruas di antara dua simpul, dengan sudutnya sebagai rute. Konversi bersifat inkremental, karena setiap elemen gambar mempertahankan nama blok yang menjadi dirinya. Blok elemen baru dibuat; blok yang sudah ada mendapat geometri, ukuran, bahan, tag garis dan posisi pabriknya, dan mempertahankan semua yang lain yang dimasukkan pengguna padanya; koneksi yang berubah disambungkan ulang; dan blok elemen yang dihapus dari gambar dihilangkan setelah pengguna mengonfirmasi daftarnya. Pipa air baru mengambil panjang dan perubahan elevasinya dari rutenya dan menghitung setiap sudut sebagai elbow 90°, dengan $K = 30 f_T$ dari Crane TP-410 , ditambahkan ke tahanan fitting-nya. Pipa yang tidak dipindahkan gambar mempertahankan panjang hidrolik, perubahan elevasi dan elbow-nya, sehingga jaringan yang ditempatkan pada susunan CAD, yang panjang hidroliknya mungkin berbeda dari rute, dapat diperluas dalam perancang tanpa mengubah pipa yang sudah ada. Pipa baru berjalan menjauhi reservoir atau sumber terdekat, sehingga laju alirnya bernilai positif. Blok baru ditempatkan pada diagram dalam susunan ortogonal ketika diagram kosong, atau sebagai denah miring dari gambar. Read Network melakukan kebalikannya: membangun ulang gambar dari posisi pabrik dan rute jaringan setelah perubahan pada diagram, sebagai satu langkah yang dapat dibatalkan.

Rangkaian multifasa menjadi Pipa jaringan yang profil hidroliknya memiliki satu seksi lurus per ruas, dengan panjang dan perubahan elevasi ruas dan diameter pena; sudut masuk ke elbow blok, yang ditambahkan model gas kompresibel ke tahanan fitting-nya. Profil juga menyimpan azimut setiap ruas dan titik awal rangkaian, sehingga Draw in 2.5D pada editor profil pipa dan model 3D menggambarnya di tempat jaringan menempatkannya. Ketika pengguna hanya mengubah pena rangkaian tersebut, profil mempertahankan seksi dan inkremen yang disunting pengguna, dan perancang hanya menulis ulang ketika rute atau diameter berubah. Setelah dibaca dari contoh jaringan air pemadam kebakaran dan dikonversi kembali, jaringan mempertahankan setiap blok, koneksi, panjang, perubahan elevasi, diameter dan fitting, dan diselesaikan ke laju alir yang sama. FluentAPI mengekspos operasi yang sama (`SetPlantPen`, `DrawPlantRun`, `PlacePlantBlock`, `UpdateFromPlantDrawing`, `ReadPlantDrawing` dan `RenderPlantView`), dan contoh `Pipe Network - Plant Designer` digambar dengannya.

###### Mengimpor isometrik

Import Isometric menggambar isometrik perpipaan di perancang. Berkasnya berupa hasil pembacaan yang disimpan CAD Tools \> Import Isometric sebagai JSON, atau PDF atau gambar yang dibaca Asisten AI melalui ekstensi CAD Tools, ruas demi ruas, dengan arah, panjang dan kenaikan setiap ruas serta fitting padanya. Garis dimulai pada titik terpilih ketika satu titik dipilih, jika tidak pada koordinat yang tertulis pada lembar, jika tidak di samping gambar pada level kerja, dan bergabung dengan gambar di tempat ia dimulai atau berakhir pada titik atau pipa. Ketika lembar menuliskan kedua ujung, perancang memperingatkan jika ruas berakhir lebih dari 0.1 m dari koordinat ujung. Pipa baru mengambil ukuran nominal lembar (dengan diameter luar dan dinding ketika dituliskan), bahan dengan kekasaran absolut tipikal dan koefisien Hazen-Williams-nya dari NFPA 13 untuk sistem basah, dan nomor garis sebagai tag garis. Katup gate, globe, ball, butterfly, plug dan swing check serta tee (aliran melalui run) masuk ke koefisien fitting ruas tempatnya berada, sebagai $K = n f_T$ dengan nilai Crane TP-410 , dan pipa yang terbuat dari beberapa ruas menjumlahkan koefisiennya di atas elbow sudutnya. Elbow pada ujung ruas terakhir dihitung dengan cara yang sama, sedangkan elbow pada sudut diserahkan kepada konversi. Katup kendali menjadi katup sebaris di tengah ruasnya, searah aliran. Impor adalah satu langkah yang dapat dibatalkan, dan laporan mencantumkan bagian yang tidak dihitungnya (strainer, orifis) agar pengguna dapat memasukkan koefisiennya. Ketika garis melintasi beberapa lembar, pengguna memilih semua lembar bersama, atau PDF dengan satu halaman per lembar, dan perancang menggabungkannya menjadi satu garis. Lembar disusun menurut nomor lembar yang dituliskan blok judulnya, atau menurut urutan yang diberikan ketika lembar tidak menuliskannya, dan ruasnya saling menyambung. Perancang memperingatkan ketika lembar memuat nomor garis atau ukuran yang berbeda, ketika lembar tidak dimulai di tempat lembar sebelumnya berakhir (ketika keduanya menuliskan koordinatnya), dan ketika lembar dari garis tersebut hilang. FluentAPI melakukan hal yang sama dengan `ImportPlantIsometric`.

##### Parameter Model {#sec:pn_parameters}

###### Pengaturan Solver







| **Parameter**           | **Simbol**   | **Satuan** | **Bawaan**   |
|:------------------------|:-------------|:-----------|:-------------|
| Metode solver           | —            | —          | Newton Nodal |
| Iterasi maksimum        | $N_{\max}$ | —          | 1000         |
| Toleransi konvergensi   | $\epsilon$ | —          | $10^{-4}$  |
| Ekstrapolasi Richardson | —            | —          | Nonaktif     |



###### Parameter Segmen Pipa







| **Parameter** | **Simbol** | **Satuan** | **Deskripsi** |
|:---|:---|:---|:---|
| Diameter dalam | $D$ | m | Bore pipa |
| Panjang | $L$ | m | Panjang segmen |
| Kekasaran dinding | $\varepsilon$ | m | Kekasaran absolut |
| Sudut kemiringan | $\theta$ | $^\circ$ | Sudut dari horizontal |
| Temperatur lingkungan | $T_{\mathrm{amb}}$ | K | Temperatur sekitar |
| HTC keseluruhan | $U_o$ | W m$^{-2}$ K$^{-1}$ | Berdasarkan diameter luar |
| Inkremen per seksi | — | — | Sel tempat segmen dilalui |
| Model penurunan tekanan | — | — | BB / LM / PA |
| Koreksi Joule-Thomson | — | — | Aktif / Nonaktif |
| Koreksi emulsi | — | — | Aktif / Nonaktif |
| Iterasi segmen maks.  | — | — | Batas konvergensi per pipa |



###### Singkatan:

BB = Beggs & Brill; LM = Lockhart & Martinelli; PA = Petalas & Aziz; HTC = koefisien perpindahan panas.

##### Hasil yang Dilaporkan {#sec:pn_results}

Untuk setiap objek jaringan, solver melaporkan:







| **Kuantitas**                       | **Simbol**   | **Satuan**         |
|:------------------------------------|:-------------|:-------------------|
| Laju alir massa                     | $\dot{m}$  | kg s$^{-1}$      |
| Laju alir molar                     | $\dot{n}$  | mol s$^{-1}$     |
| Laju alir volumetrik                | $\dot{V}$  | m$^3$ s$^{-1}$ |
| Tekanan (masuk/keluar/rata-rata)    | $P$        | Pa                 |
| Temperatur (masuk/keluar/rata-rata) | $T$        | K                  |
| Penurunan tekanan                   | $\Delta P$ | Pa                 |
| Perubahan temperatur                | $\Delta T$ | K                  |



Untuk setiap simpul, solver juga melaporkan residu neraca massa, tekanan, dan energi tanpa dimensi ($r_m$, $r_P$, $r_E$) sebagai indikator konvergensi. Solusi jaringan yang konvergen memiliki ketiga residu di bawah toleransi yang ditentukan $\epsilon$.

##### Laporan Jaringan Pipa {#sec:pn_report}

Item *Laporan Jaringan Pipa...* (*Pipe Network Report...*) di bagian atas menu Alat (*Tools*) pada desainer membuka jendela laporan diagram alir pada laporan bernama *Jaringan Pipa* (*Pipe Network*) yang diikuti oleh tag blok. Jika laporan itu belum ada, DWSIM membuatnya dengan enam bagian jaringan pipa, dan jika laporan itu sudah ada, jendela memilihnya, sehingga perubahan yang dibuat padanya tetap tersimpan. Laporan ini bekerja seperti laporan lain pada diagram alir: jendela menampilkan pratinjau halaman, dan *Ekspor...* (*Export...*) menuliskannya ke PDF, Word (DOCX), Excel (XLSX), HTML, CSV atau teks. Di dalam berkas Excel, setiap tabel dan setiap grafik mendapat lembar sendiri, sehingga data jaringan dapat langsung dimasukkan ke spreadsheet. Keenam bagian tersebut juga ada dalam daftar *Tambah...* (*Add...*) pada setiap laporan diagram alir, agar laporan simulasi dapat menampilkan jaringan pipa di samping bagian lain pabrik. Ketika diagram alir memiliki lebih dari satu jaringan, opsi *Jaringan pipa* (*Pipe network*) pada setiap bagian memilih salah satunya atau semuanya. Laporan ini memerlukan langganan Premium atau Premium+ yang aktif.

- **Ringkasan Jaringan Pipa** (*Pipe Network Summary*): solver, model aliran, status solusi terakhir, residual neraca massa, tekanan dan energi, jumlah blok setiap jenis, dan tabel aliran yang melintasi batas jaringan. Tabel itu mengelompokkan sumber, sink, dan blok batas lainnya menurut jenisnya dan diakhiri dengan total yang masuk dan total yang keluar dari jaringan.

- **Diagram Jaringan Pipa** (*Pipe Network Diagram*): gambar diagram, yang disesuaikan dengan halaman. Jika gambar menjadi lebih besar ketika diputar 90 derajat ke kiri, bagian ini memutarnya, dan opsi *Putar 90 derajat ke kiri* (*Turn 90 degrees to the left*) dapat memaksa atau mencegah pemutaran itu. Opsi *Keterangan* (*Caption*) menuliskan teks di bawah gambar.

- **Blok Jaringan Pipa** (*Pipe Network Blocks*): satu tabel untuk setiap jenis blok (sumber, segmen pipa, pompa, katup, perangkat pelepas tekanan, dan seterusnya), dengan blok dalam kolom dan propertinya dalam baris. Tab *Objek* (*Objects*) memilih blok, dan tab *Properti* (*Properties*) mencantumkan properti yang dikelompokkan menurut jenis, sehingga setiap jenis mendapat barisnya sendiri. Jika suatu jenis tidak memiliki properti yang dicentang, tabelnya menampilkan properti bawaan, dan opsi *Semua properti setiap blok* (*Every property of each block*) menampilkan semuanya.

- **Sambungan Jaringan Pipa** (*Pipe Network Connections*): satu baris untuk setiap sambungan antara blok dan simpul, dengan laju alir massa, molar, dan volumetrik, tekanan, temperatur, fraksi massa uap, dan densitas aliran di titik tempat sambungan bertemu dengan simpulnya.

- **Profil Jaringan Pipa** (*Pipe Network Profiles*): satu grafik untuk setiap segmen pipa dan variabel, di sepanjang segmen. Variabelnya sama dengan variabel pada plot profil di desainer, termasuk elevasi.

- **Profil Jalur Jaringan Pipa** (*Pipe Network Path Profiles*): profil kontinu di sepanjang jalur yang terdiri atas beberapa segmen pipa, dengan satu kurva untuk setiap jalur pada grafik yang sama, seperti pada plot profil multicabang di simulator sumur dan pipeline. Jarak pada sumbu horizontal berjalan dari awal segmen pertama hingga akhir segmen terakhir.

Karena sebuah jaringan dapat memiliki ratusan segmen pipa, laporan simulasi bawaan diagram alir tidak menyertakan kedua bagian profil. Kedua bagian itu aktif dalam laporan yang dibuka oleh desainer, dan juga aktif ketika Anda menambahkannya ke laporan dengan *Tambah...* (*Add...*).

###### Jalur:

Ada dua cara untuk menentukan jalur pada bagian *Profil Jalur Jaringan Pipa* (*Pipe Network Path Profiles*). Ketika opsi *Jalur* (*Paths*) kosong, bagian ini mengambil segmen pipa yang dicentang pada tab *Objek* (*Objects*), atau semuanya jika tidak ada yang dicentang, lalu merangkainya menurut arah aliran. Bagian ini mengikuti aliran dari setiap segmen melalui simpul dan melalui blok yang bukan pipa, seperti pompa, kompresor, katup, dan choke, hingga mencapai segmen tercentang berikutnya, sehingga segmen-segmen dalam satu jalur tidak perlu saling bersentuhan. Segmen yang tidak memiliki segmen tercentang di hulunya memulai sebuah jalur. Opsi *Jalur* juga dapat mencantumkan jalur secara manual: tag segmen ditulis menurut urutan aliran, dipisahkan dengan koma, dan titik koma memisahkan satu jalur dari jalur berikutnya, seperti pada `FL-W1, SUCTION, EXPORT; FL-W2, SUCTION, EXPORT`. Jika suatu tag tidak ada di dalam jaringan, atau suatu segmen belum memiliki hasil, laporan akan melewatinya dan menuliskan peringatan. Bagian ini diawali dengan tabel jalur, beserta segmen dan panjang totalnya, lalu menggambar satu grafik untuk setiap variabel yang dicentang. Opsi *Tabel titik di bawah setiap grafik* (*Table of the points under each chart*) menambahkan nilai setiap kurva di bawah grafiknya, dan *Ukuran grafik* (*Chart size*) mengatur ukuran grafik pada halaman.

##### Asumsi dan Keterbatasan

1.  **Keadaan tunak, atau kuasi-tunak**: model ini tidak menyelesaikan perilaku transien seperti surge, water hammer, atau awal terbentuknya slug. Semua laju alir dan tekanan menyatakan kondisi keadaan tunak rata-rata waktu. Dalam simulasi dinamis, jaringan tetap diselesaikan dalam keadaan tunak pada setiap langkah, terhadap kondisi batas pada saat itu ([Mode Dinamis](#sec:pn_dynamic)); yang berubah terhadap waktu adalah kondisi batas dan posisi aktuator, bukan keadaan fluida di dalam pipa.

2.  **Aliran satu dimensi**: setiap segmen pipa diperlakukan sebagai elemen aliran sumbat (plug-flow) 1-D. Gradien temperatur dan konsentrasi arah radial pada penampang pipa diabaikan.

3.  **Campuran homogen di dalam pipa**: jika korelasi dua fasa yang rigorus tidak dipilih, kedua fasa diperlakukan sebagai campuran homogen untuk evaluasi properti. Slip antarfasa ditangkap oleh korelasi holdup pada metode Beggs–Brill dan Lockhart–Martinelli.

4.  **Secara bawaan tidak ada kondensasi atau penguapan di sepanjang pipa**: perubahan fasa di dalam pipa diperhitungkan hanya jika opsi flash kesetimbangan per segmen diaktifkan. Jika opsi itu tidak diaktifkan, komposisi aliran keseluruhan yang masuk ke setiap segmen dianggap konstan.

5.  **Pencampuran seketika di simpul**: aliran yang bercampur pada simpul percabangan dianggap mencapai kesetimbangan termodinamika seketika. Pemisahan fasa di simpul tidak dimodelkan; gunakan objek *Separator* untuk keperluan ini.

6.  **Secara bawaan pompa/kompresor/katup bersifat adiabatik**: efek termal pada elemen pompa, kompresor, dan katup mengikuti asumsi operasi unit dasar DWSIM yang standar.

7.  **Satu komposisi di seluruh jaringan**: jaringan saat ini belum mendukung reaksi. Perubahan komposisi hanya timbul dari kesetimbangan fasa pada separator atau pada objek pipa yang mengaktifkan flash kesetimbangan.

8.  **Diskretisasi spasial**: penelusuran inkremen di sepanjang pipa berorde pertama, sehingga jumlah inkremen pembagi sebuah segmen merupakan pengaturan akurasi dan bukan hanya resolusi pelaporan. Pada aliran multifasa, laju alir hasil perhitungan dapat bergeser beberapa persen antara diskretisasi kasar dan diskretisasi yang telah konvergen, yang pada jaringan semacam itu merupakan galat yang lebih besar daripada toleransi numerik mana pun. Perhalus segmen sampai jawabannya tidak lagi bergeser, atau aktifkan ekstrapolasi Richardson yang dijelaskan pada [Solver Jaringan](#sec:solver). Jalur cairan satu fasa tidak terpengaruh karena gradiennya pada dasarnya konstan di sepanjang pipa.

9.  **Rentang korelasi penurunan tekanan**: korelasi empiris (Beggs–Brill, Lockhart–Martinelli) dikembangkan dari kumpulan data pada rentang tekanan, kecepatan, dan properti fluida tertentu. Ekstrapolasi di luar rentang ini dapat menurunkan akurasi. Model mekanistik Petalas–Aziz umumnya memiliki penerapan yang lebih luas.

##### Prosedur Penyelesaian Numerik

1.  Parse topologi jaringan: identifikasi semua objek, koneksi, sumber, sink, dan simpul.

2.  Periksa derajat kebebasan: hitung kondisi batas yang independen terhadap tekanan dan laju alir yang tidak diketahui.

3.  Inisialisasi semua kondisi aliran internal dengan merambatkan nilai batas dari sumber ke seluruh jaringan.

4.  Susun vektor variabel keputusan $\mathbf{x}$ menggunakan tekanan dan/atau laju alir sumber yang ditransformasi logaritmik ([64](#eq:log_transform)).

5.  Pada setiap iterasi solver:

    1.  Pulihkan nilai fisik $v_i = s_i\,e^{x_i}$.

    2.  Tetapkan nilai yang dipulihkan ke aliran sumber yang bersesuaian.

    3.  Hitung semua blok jaringan secara berurutan: pipa, pompa, kompresor, katup, separator.

    4.  Susun residu simpul $r_{m,k}$, $r_{P,k}$, $r_{E,k}$ ([50](#eq:mass_balance)–[52](#eq:energy_balance)).

    5.  Evaluasi fungsi objektif $F(\mathbf{x})$ ([65](#eq:objective)).

6.  Lanjutkan sampai $F < \epsilon^2$ atau jumlah iterasi maksimum $N_{\max}$ tercapai.

7.  Perbarui semua hasil objek jaringan dan laporkan status konvergensi.

##### Alur Kerja Penggunaan Tipikal

1.  Buka diagram alir DWSIM yang baru atau yang sudah ada dan tambahkan blok *Jaringan Pipa* (*Pipe Network*) dari palet operasi unit.

2.  Klik dua kali blok tersebut untuk membuka editor kanvas jaringan.

3.  Seret objek *Sumber* (*Source*) dan *Sink* ke kanvas dan tentukan kondisi batasnya (tekanan, laju alir, dan komposisi). Komposisi aliran diwarisi dari aliran material DWSIM yang terhubung.

4.  Tambahkan *Pipa* (*Pipe*), *Node*, *Pompa* (*Pump*), dan objek lain sesuai kebutuhan untuk membangun topologi jaringan. Hubungkan objek dengan menggambar tautan antara port masuk dan port keluaran.

5.  Untuk setiap segmen pipa, tentukan geometri (diameter, panjang, kekasaran, sudut), kondisi termal (suhu lingkungan, HTC keseluruhan), dan korelasi penurunan tekanan yang dipilih.

6.  Pilih metode solver dan pengaturan konvergensi pada tab **Solver**.

7.  Kembali ke diagram alir utama dan jalankan simulasi. Solver melakukan iterasi hingga fungsi objektif turun di bawah toleransi konvergensi atau batas iterasi tercapai.

8.  Periksa hasil dengan membuka editor jaringan: setiap objek menampilkan hasil tekanan, suhu, dan laju alirnya, dan node menampilkan residu neracanya sebagai indikator konvergensi.

9.  Untuk jaringan flare, ikuti Bagian [Jaringan Flare dan Relief](#sec:pn_flare): gunakan *Evaluasi Jaringan Flare yang Ada (Rating)* (*Rate Existing Flare Network (Rating)*) untuk memeriksa jaringan yang sudah dibangun, atau *Tentukan Ukuran Jaringan Flare* untuk menentukan ukuran jaringan baru.

10. Untuk membawa jaringan yang telah konvergen ke proses dinamis, atur aliran batas ke spesifikasi laju alir, beri blok yang digerakkan konstanta waktu pada editornya, tinjau tab **Dinamika** (*Dynamics*) pada editor jaringan, dan jalankan dari Manajer Dinamika (*Dynamics Manager*) diagram alir ([Mode Dinamis](#sec:pn_dynamic)).

#### Restriction Orifice {#sec:restriction_orifice}

##### Ikhtisar

Operasi unit **Restriction Orifice** memodelkan pelat orifis konsentris bertepi tajam yang dipasang pada pipa gas. Blok ini memiliki dua fungsi sekaligus: sebagai *elemen pembatas aliran* dengan memberikan penurunan tekanan permanen yang ditentukan pengguna pada bagian aliran yang melewati orifis, dan sebagai *pembagi aliran* dengan mengarahkan fraksi sisa aliran masuk ke keluaran bypass pada tekanan masukan semula.

Koefisien pelepasan mengikuti standar **ISO 5167-2** untuk pelat orifis konsentris dengan corner tap . Faktor ekspansi kompresibilitas $Y$ memperhitungkan perubahan densitas gas melalui orifis. Tersedia dua mode operasi: *mode penentuan ukuran* (menghitung diameter orifis untuk laju alir target) dan *mode operasi* (menghitung laju alir aktual melalui orifis yang diketahui).

##### Topologi Aliran







| **Port** | **Arah** | **Deskripsi** |
|:---|:---|:---|
| Port Masukan 1 | Masukan (material) | Aliran gas hulu pada $P_1$, $T_1$ |
| Port Keluaran 1 | Keluaran (material) | Aliran yang melewati orifis pada $P_2 = P_1 - \Delta P_{\mathrm{perm}}$ |
| Port Keluaran 2 | Keluaran (material) | Aliran bypass pada $P_1$ |



Aliran masuk harus 100 % fasa uap. Kedua aliran keluar mewarisi komposisi dan temperatur aliran masuk; hanya laju alir massa dan tekanan Keluaran 1 yang diubah.

##### Mode Perhitungan

1.  **Mode penentuan ukuran** (`SizingMode = True`): pengguna menentukan diameter dalam pipa $D$, penurunan tekanan permanen $\Delta P_{\mathrm{perm}}$, dan laju alir massa *target* $\dot{m}_{\mathrm{spec}}$; model melakukan iterasi untuk mencari diameter orifis yang diperlukan $d_o$.

2.  **Mode operasi** (`SizingMode = False`): pengguna menentukan $D$, $\Delta P_{\mathrm{perm}}$, dan diameter orifis $d_o$; model melakukan iterasi untuk mencari laju alir volumetrik aktual $Q$ (dan dengan demikian laju alir massa $\dot{m}$) melalui orifis.

##### Geometri Orifis

Rasio diameter (rasio beta) adalah


<a id="eq:ro_beta"></a>

\[
\beta = \frac{d_o}{D}\tag{80}
\]


dan luas penampang orifis adalah


<a id="eq:ro_area"></a>

\[
A_o = \frac{\pi d_o^2}{4}\tag{81}
\]


##### Hubungan Tekanan

Pengguna menentukan penurunan tekanan *permanen* (tidak dapat dipulihkan) $\Delta P_{\mathrm{perm}}$. Beda tekanan di antara tap orifis, $\Delta P_o$, berhubungan dengan kehilangan permanen melalui


<a id="eq:ro_dp"></a>

\[
\Delta P_o = \frac{\Delta P_{\mathrm{perm}}}{1 - \beta^2}\tag{82}
\]


Tekanan hilir pada Keluaran 1 adalah


<a id="eq:ro_P2"></a>

\[
P_2 = P_1 - \Delta P_{\mathrm{perm}}\tag{83}
\]


dan rasio tekanan yang digunakan dalam perhitungan faktor ekspansi adalah


<a id="eq:ro_Pi"></a>

\[
\Pi = \frac{P_2}{P_1}\tag{84}
\]


##### Bilangan Reynolds Orifis

Bilangan Reynolds didasarkan pada diameter orifis dan kondisi aliran lokal:


<a id="eq:ro_Re"></a>

\[
Re = \frac{\dot{m}\,d_o}{A_o\,\mu}\tag{85}
\]


dengan $\mu$ (Pa s) adalah viskositas dinamis fasa gas yang dievaluasi pada kondisi masukan.

##### Koefisien Pelepasan (ISO 5167-2, Corner Tap)

Koefisien pelepasan $C$ dihitung dari korelasi ISO 5167-2 untuk **corner tap** ($L_1 = L_2 = 0$) . Parameter kekasaran bantu dievaluasi terlebih dahulu:


<a id="eq:ro_A1"></a>

\[
A_1 = \left(\frac{19000\,\beta}{Re}\right)^{0.8}\tag{86}
\]


Ketiga komponen aditif $C$ adalah:

###### Suku dasar $c_1$



<a id="eq:ro_c1"></a>

\[
c_1 = 0.5961
        + 0.0261\beta^2
        - 0.216\beta^8
        + 0.000521\!\left(\frac{10^6\beta}{Re}\right)^{\!0.7}
        + \left(0.0188 + 0.0063 A_1\right)\beta^{3.5}
          \left(\frac{10^6}{Re}\right)^{\!0.3}\tag{87}
\]


###### Suku pemulihan tekanan corner tap $c_2$

Pada corner tap, koefisien posisi tap dalam ISO 5167-2 bernilai nol, sehingga diperoleh


<a id="eq:ro_c2"></a>

\[
c_2 = (0.043 + 0.080 - 0.123)(1 - 0.11 A_1)
          \frac{\beta^4}{1-\beta^4} = 0\tag{88}
\]


###### Koreksi orifis kecil $c_3$



<a id="eq:ro_c3"></a>

\[
c_3 = \begin{cases}
        0.011(0.75 - \beta)
        \!\left(2.8 - \dfrac{d_o\,[\text{mm}]}{25.4}\right) &
        d_o < 71.12\ \text{mm} \\[8pt]
        0 & d_o \geq 71.12\ \text{mm}
    \end{cases}\tag{89}
\]


###### Koefisien pelepasan gabungan



<a id="eq:ro_C"></a>

\[
C = c_1 + c_2 + c_3 = c_1 + c_3\tag{90}
\]


Nilai tipikal berada pada rentang $0.60 < C < 0.75$ untuk $0.10 < \beta < 0.75$ dan $Re > 5\times10^3$.

##### Faktor Ekspansi (ISO 5167-2)

Faktor ekspansi $Y$ mengoreksi penurunan densitas gas saat gas mengalami percepatan melalui orifis . Dua subkorelasi digunakan tergantung pada rasio tekanan $\Pi$:

###### Aliran subsonik ($\Pi \geq 0.63$) {#aliran-subsonik-pi-geq-0.63}



<a id="eq:ro_Y_sub"></a>

\[
Y = 1 - \frac{1-\Pi}{\kappa}\left(0.41 + 0.35\beta^4\right)\tag{91}
\]


###### Penurunan tekanan tinggi ($\Pi < 0.63$) {#penurunan-tekanan-tinggi-pi-0.63}



<a id="eq:ro_Y_hi"></a>

\[
Y = 1 - \frac{0.4604}{\kappa}
          - \frac{0.413}{\kappa}\beta^4
          + \left(0.49 + 0.45\beta^4\right)\frac{\Pi}{\kappa}\tag{92}
\]


Pada kedua persamaan, $\kappa = C_p/C_v$ adalah eksponen isentropik gas yang dievaluasi pada kondisi masukan. Untuk fluida takmampat berlaku $Y \to 1$.

##### Persamaan Aliran Dasar

Dengan menggabungkan semua faktor, laju alir volumetrik melalui orifis adalah


<a id="eq:ro_Q"></a>

\[
Q = A_o\,C\,Y\,\sqrt{\frac{2\,\Delta P_o}{\rho_1}}\tag{93}
\]


dan laju alir massa yang bersesuaian adalah


<a id="eq:ro_mdot"></a>

\[
\dot{m} = \rho_1\,Q\tag{94}
\]


dengan $\rho_1$ (kg m$^{-3}$) adalah densitas fasa gas pada masukan.

##### Prosedur Solusi Iteratif

Karena $C$ bergantung pada $Re$ dan $Re$ bergantung pada $\dot{m}$ (atau $d_o$), sistem diselesaikan dengan iterasi titik tetap.

###### Mode Penentuan Ukuran

Penataan ulang [93](#eq:ro_Q) untuk $d_o$ menghasilkan pembaruan iterasi:


<a id="eq:ro_iter_sizing"></a>

\[
d_o^{(k+1)} = \left[
        \frac{4Q_{\mathrm{spec}}}{\pi\,C^{(k)}\,Y^{(k)}}
        \sqrt{\frac{\rho_1}{2\,\Delta P_o^{(k)}}}
    \right]^{1/2}\tag{95}
\]


dengan $Q_{\mathrm{spec}} = \dot{m}_{\mathrm{spec}}/\rho_1$.

###### Mode Operasi

Dengan mensubstitusikan $d_o$ yang tetap langsung ke dalam [93](#eq:ro_Q), diperoleh pembaruan:


<a id="eq:ro_iter_op"></a>

\[
Q^{(k+1)} = A_o\,C^{(k)}\,Y^{(k)}
                \sqrt{\frac{2\,\Delta P_o}{\rho_1}}\tag{96}
\]


###### Konvergensi

Kedua mode melakukan iterasi sampai perubahan absolut variabel utama turun di bawah $10^{-8}$ (m untuk $d_o$; m$^3$ s$^{-1}$ untuk $Q$):


<a id="eq:ro_conv"></a>

\[
\left|x^{(k+1)} - x^{(k)}\right| < 10^{-8}\tag{97}
\]


Iterasi dibatasi sampai 100 langkah; konvergensi biasanya tercapai dalam 5–15 iterasi.

##### Penetapan Aliran Keluaran

Setelah konvergen, kedua aliran keluaran ditetapkan sebagai berikut:







| **Properti** | **Keluaran 1 (melewati orifis)** | **Keluaran 2 (bypass)** |
|:---|:---|:---|
| Laju alir massa | $\dot{m}$ | $\dot{m}_{\mathrm{in}} - \dot{m}$ |
| Tekanan | $P_2 = P_1 - \Delta P_{\mathrm{perm}}$ | $P_1$ |
| Temperatur | $T_1$ (adiabatik) | $T_1$ |
| Komposisi | Sama seperti masukan | Sama seperti masukan |
| Spesifikasi flash | Tekanan & entalpi | — |



Sebuah batasan fisik menjamin $\dot{m} \le \dot{m}_{\mathrm{in}}$; pengecualian (exception) akan dimunculkan jika laju alir hasil perhitungan atau laju alir yang ditentukan melebihi aliran masuk.

##### Parameter Model {#parameter-model}







| **Parameter** | **Simbol** | **Satuan** | **Bawaan** |
|:---|:---|:---|:---|
| Diameter dalam pipa | $D$ | m | 0.0254 |
| Penurunan tekanan permanen | $\Delta P_{\mathrm{perm}}$ | Pa | 0 |
| Diameter orifis | $d_o$ | m | 0.005 |
| Laju alir massa target (penentuan ukuran) | $\dot{m}_{\mathrm{spec}}$ | kg s$^{-1}$ | 0 |
| Mode penentuan ukuran | — | — | True |



##### Hasil yang Dilaporkan {#hasil-yang-dilaporkan}







| **Kuantitas**                      | **Simbol**        | **Satuan**    |
|:-----------------------------------|:------------------|:--------------|
| Rasio beta                         | $\beta$         | —             |
| Luas orifis                        | $A_o$           | m$^2$       |
| Bilangan Reynolds                  | $Re$            | —             |
| Koefisien pelepasan                | $C$             | —             |
| Faktor ekspansi                    | $Y$             | —             |
| Penurunan tekanan orifis           | $\Delta P_o$    | Pa            |
| Rasio tekanan                      | $\Pi = P_2/P_1$ | —             |
| Diameter orifis (penentuan ukuran) | $d_o$           | m             |
| Laju alir massa (operasi)          | $\dot{m}$       | kg s$^{-1}$ |



##### Asumsi dan Keterbatasan

1.  **Hanya fasa gas**: aliran masuk harus 100 % uap. Aliran cair atau dua fasa ditolak dengan pesan galat.

2.  **Corner tap**: koefisien pelepasan dievaluasi untuk geometri corner tap ($L_1 = L_2 = 0$). Suku pemulihan tekanan $c_2$ menjadi nol secara identik untuk konfigurasi ini ([88](#eq:ro_c2)).

3.  **Rentang penerapan ISO 5167**: korelasi ini divalidasi untuk $0.10 < \beta < 0.75$ dan $Re > 4000$ (aliran turbulen). Hasil di luar rentang ini tidak andal.

4.  **Aliran subsonik**: batas aliran tersedak (sonik) tidak dimodelkan. Korelasi faktor ekspansi mengasumsikan $\Pi > 0$; pada penurunan tekanan yang sangat tinggi ($\Pi \to 0$) model dapat tidak konvergen atau menghasilkan hasil yang tidak fisik.

5.  **Adiabatik, tanpa koreksi Joule-Thomson**: temperatur keluaran sama dengan temperatur masukan. Penurunan temperatur isentropik melalui orifis tidak dihitung.

6.  **Properti masukan konstan**: densitas $\rho_1$, viskositas $\mu$, dan eksponen isentropik $\kappa$ dievaluasi satu kali pada kondisi masukan dan dijaga tetap selama iterasi.

7.  **Tanpa efek sirip atau panjang pelepasan**: model ini hanya berlaku untuk pelat tipis bertepi tajam. Nosel, elemen venturi, atau orifis berlubang panjang memerlukan koefisien yang berbeda.

8.  **Pipa diasumsikan horizontal**: tidak ada koreksi head gravitasi yang diterapkan.

9.  **Persyaratan Premium**: rutin perhitungan memerlukan langganan DWSIM Premium Supporter yang aktif.

##### Alur Kerja Penggunaan Tipikal

1.  Hubungkan aliran material gas ke **Port Masukan 1** (*Inlet Port 1*) dan dua aliran material ke **Port Keluaran 1** (*Outlet Port 1*, aliran terbatasi) dan **Port Keluaran 2** (*Outlet Port 2*, bypass).

2.  Pada tab **Parameter** (*Parameters*), masukkan diameter dalam pipa dan penurunan tekanan permanen.

3.  *Mode penentuan ukuran*: aktifkan *Mode Penentuan Ukuran* (*Sizing Mode*), masukkan laju alir massa yang diinginkan, lalu jalankan simulasi. Baca diameter orifis hasil perhitungan dari hasil simulasi.

4.  *Mode operasi* (*Operation mode*): nonaktifkan *Mode Penentuan Ukuran*, masukkan diameter orifis dari langkah desain, lalu jalankan simulasi. Baca laju alir aktual melalui orifis dan laju alir bypass dari aliran keluaran.

5.  Pastikan bahwa $\beta$ berada dalam rentang 0.10–0.75 dan $Re > 4000$ pada panel hasil; sesuaikan geometri jika diperlukan.

#### Penukar Panas Lanjutan (*Advanced Heat Exchanger*) {#sec:ahx}

##### Ikhtisar

**Penukar Panas Lanjutan** (*Advanced Heat Exchanger*) adalah model penukar panas shell-and-tube yang rigorus, yang melakukan integrasi inkremental (zona demi zona) untuk perpindahan panas dan penurunan tekanan di sepanjang penukar. Berbeda dengan penukar panas DWSIM standar, operasi unit ini mengevaluasi properti termofisika lokal pada setiap inkremen integrasi, menangani perubahan fasa (kondensasi dan penguapan) pada sisi shell maupun sisi tube, dan menggunakan metode Bell–Delaware lengkap  untuk perhitungan termal–hidrolik sisi shell.

Tersedia empat mode perhitungan:

- **Mengevaluasi** (*Rating*): Menghitung beban panas, temperatur keluaran, dan penurunan tekanan dari geometri yang ditentukan sepenuhnya.

- **Desain** (*Design*): Menentukan ukuran penukar (jumlah tube dan diameter shell) agar memenuhi temperatur keluaran yang ditentukan.

- **Simulasi** (*Simulation*): Menggunakan koefisien keseluruhan $U$ yang diberikan pengguna untuk menghitung beban panas dan temperatur keluaran.

- **Faktor Fouling** (*Fouling Factor*): Menghitung balik tahanan fouling keseluruhan dari temperatur masukan dan keluaran yang diketahui.

##### Topologi Aliran







| **Port**      | **Arah**            | **Deskripsi**               |
|:--------------|:--------------------|:----------------------------|
| Hot Side In   | Masukan (material)  | Aliran masukan sisi panas   |
| Cold Side In  | Masukan (material)  | Aliran masukan sisi dingin  |
| Hot Side Out  | Keluaran (material) | Aliran keluaran sisi panas  |
| Cold Side Out | Keluaran (material) | Aliran keluaran sisi dingin |



Salah satu fluida dapat ditempatkan pada sisi shell atau sisi tube melalui pengaturan `Shell_Fluid` dan `Tube_Fluid`.

##### Geometri {#sec:ahx:geometry}

Geometri penukar didefinisikan oleh kelas data `STHXPropertiesAdvanced`. Masukan utama dari pengguna adalah:

###### Parameter shell

Diameter dalam shell $D_s$ (mm), jumlah lintasan shell, jumlah shell dalam seri, penunjukan tipe shell TEMA, tipe baffle (segmental tunggal, segmental ganda, atau tanpa tube pada jendela), baffle cut $B_c$ (%), jarak baffle tengah $L_b$ (m), jarak baffle masukan dan keluaran $L_{bi}$ dan $L_{bo}$ (m), celah diametral shell-ke-baffle $D_{sb}$ (mm), jumlah pasang strip penyekat $N_{ss}$, dan faktor fouling sisi shell $R_{f,s}$ (m$^2$ K/W).

###### Parameter tube

Diameter luar tube $d_o$ (mm), diameter dalam $d_i$ (mm), panjang tube $L_t$ (m), jumlah tube $N_t$, lintasan tube $N_{tp}$, pitch tube $P_t$ (mm), pola susunan tube (segitiga 30°  persegi 90°  segitiga terputar 60°  atau persegi terputar 45°), konduktivitas termal dinding tube $k_w$ (W/m K), kekasaran dalam $\varepsilon$ (mm), celah tube-ke-baffle $d_{tb}$ (mm), dan faktor fouling sisi tube $R_{f,t}$ (m$^2$ K/W).

###### Parameter nosel

Diameter dalam nosel masukan/keluaran sisi shell dan nosel masukan/keluaran sisi tube (mm).

###### Besaran turunan

Besaran antara berikut dihitung satu kali dari masukan pengguna :


<a id="eq:ahx:Dotl"></a><a id="eq:ahx:Dctl"></a><a id="eq:ahx:Nb"></a><a id="eq:ahx:Sm"></a><a id="eq:ahx:Asb"></a><a id="eq:ahx:Atb"></a>

\[
\begin{align}
  D_\mathit{otl}  &= D_s - D_{sb},                              \tag{98} \\
  D_\mathit{ctl}  &= D_\mathit{otl} - d_o,                      \tag{99} \\
  N_b              &= \left\lfloor\frac{L_t - L_{bi} - L_{bo}}{L_b}\right\rfloor + 1,  \tag{100} \\
  S_m              &= L_b\left(D_s - D_\mathit{otl} + D_\mathit{ctl}\,\frac{P_t' - d_o}{P_t'}\right),  \tag{101} \\
  A_\mathit{sb}    &= \pi\,D_s\,\frac{D_{sb}}{2}\,(1 - B_c),   \tag{102} \\
  A_\mathit{tb}    &= \frac{\pi}{4}\bigl[(d_o + d_{tb})^2 - d_o^2\bigr]\,N_t\,(1-F_w),  \tag{103}
\end{align}
\]


dengan $P_t'$ adalah pitch efektif (disesuaikan untuk susunan terputar), $F_w$ adalah fraksi tube pada zona jendela, dan $S_m$ adalah luas aliran silang pada garis tengah bundel.

Luas perpindahan panas total sisi luar adalah:


<a id="eq:ahx:area"></a>

\[
A = N_t\,\pi\,d_o\,L_t.\tag{104}
\]


##### Integrasi Inkremental (Mode Mengevaluasi) {#sec:ahx:rating}

Penukar dibagi menjadi $N$ inkremen dengan luas yang sama. Pada setiap inkremen $k$, properti termofisika lokal (densitas, viskositas, konduktivitas termal, kapasitas panas, fraksi uap) dievaluasi dengan melakukan flash tekanan–temperatur pada kondisi lokal. Beban panas lokal adalah:


<a id="eq:ahx:dQ"></a>

\[
\delta Q_k = U_k\,\delta A\,\Delta T_k,\tag{105}
\]


dengan $U_k$ adalah koefisien keseluruhan lokal, $\delta A = A/N$ adalah luas inkremental, dan $\Delta T_k = T_{h,k} - T_{c,k}$ adalah beda temperatur lokal.

Setelah setiap inkremen, entalpi yang baru adalah:


<a id="eq:ahx:Hh"></a><a id="eq:ahx:Hc"></a>

\[
\begin{align}
  H_{h,k+1} &= H_{h,k} - \frac{\delta Q_k}{\dot{m}_h}, \tag{106} \\
  H_{c,k+1} &= H_{c,k} + \frac{\delta Q_k}{\dot{m}_c}, \tag{107}
\end{align}
\]


dan temperatur lokal dipulihkan dengan flash tekanan–entalpi. Iterasi diulang sampai beban panas total $Q = \sum_k \delta Q_k$ konvergen.

##### Perpindahan Panas Sisi Shell (Metode Bell–Delaware) {#sec:ahx:belldelaware}

###### Koefisien aliran silang ideal

Koefisien perpindahan panas sisi shell yang ideal (belum dikoreksi) dihitung dari korelasi faktor-$j$ Taborek :


<a id="eq:ahx:hid"></a>

\[
h_\mathit{id} = j_i\,\frac{c_p\,G_s}{\Pr^{2/3}}
                  \left(\frac{\mu}{\mu_w}\right)^{0.14},\tag{108}
\]


dengan $G_s = \dot{m}_s / S_m$ adalah kecepatan massa sisi shell, $\Pr$ adalah bilangan Prandtl, $\mu/\mu_w$ adalah koreksi viskositas, dan faktor-$j$ adalah:


<a id="eq:ahx:ji"></a>

\[
j_i = a_1\left(\frac{1.33}{P_t/d_o}\right)^{a}\,\Re_s^{a_2},
  \qquad
  a = \frac{a_3}{1 + 0.14\,\Re_s^{a_4}},\tag{109}
\]


dengan konstanta $a_1$–$a_4$ yang ditabulasikan oleh Taborek untuk setiap susunan tube dan rentang bilangan Reynolds ($\Re_s = d_o\,G_s/\mu$).

###### Faktor koreksi

Koefisien sisi shell yang sebenarnya adalah:


<a id="eq:ahx:hs"></a>

\[
h_s = h_\mathit{id}\,J_c\,J_l\,J_b\,J_s\,J_r,\tag{110}
\]


dengan lima faktor koreksi Bell–Delaware memperhitungkan efek berikut:







| **Faktor** | **Deskripsi** |
|:---|:---|
| $J_c = 0.55 + 0.72\,F_c$ | Koreksi baffle cut; $F_c$ adalah fraksi tube pada zona aliran silang. |
| $J_l$ | Koreksi kebocoran baffle untuk aliran celah shell–baffle ($A_{sb}$) dan tube–baffle ($A_{tb}$). |
| $J_b = \exp\!\bigl[-C_{bh}\,F_{sbp}\,(1 - (2N_{ss}/N_{cl})^{1/3})\bigr]$ | Koreksi bypass bundel; $C_{bh} = 1.35$ (laminar) atau $1.25$ (turbulen); $F_{sbp}$ adalah fraksi bypass; $N_{ss}$ adalah jumlah pasang strip penyekat. |
| $J_s$ | Koreksi jarak baffle yang tidak sama untuk jarak masukan/keluaran terhadap jarak tengah. |
| $J_r$ | Koreksi aliran laminar ($\Re_s < 100$) untuk gradien temperatur yang merugikan. |



##### Perpindahan Panas Sisi Tube {#sec:ahx:tubeside}

Koefisien sisi tube satu fasa dihitung dari korelasi Gnielinski  pada rezim turbulen ($\Re \geq 10\,000$), korelasi Sieder–Tate  pada rezim laminar ($\Re \leq 2300$), dan interpolasi linear pada zona transisi:

###### Gnielinski (turbulen)



<a id="eq:ahx:gnielinski"></a>

\[
\Nu = \frac{(f/8)\,(\Re - 1000)\,\Pr}
             {1 + 12.7\,\sqrt{f/8}\,(\Pr^{2/3} - 1)}
       \left(\frac{\mu}{\mu_w}\right)^{0.14},\tag{111}
\]


dengan $f = (0.79\ln\Re - 1.64)^{-2}$ adalah faktor gesekan Petukhov.

###### Sieder–Tate (laminar)



<a id="eq:ahx:sieder"></a>

\[
\Nu = \max\!\left(3.66,\; 1.86\,\Gz^{1/3}\left(\frac{\mu}{\mu_w}\right)^{0.14}\right),\tag{112}
\]


dengan $\Gz = \Re\,\Pr\,(d_i/L_t)$ adalah bilangan Graetz.

##### Korelasi Dua Fasa {#sec:ahx:twophase}

###### Deteksi rezim aliran

Pada setiap inkremen integrasi, fraksi uap lokal pada kedua sisi dibandingkan dengan inkremen sebelumnya untuk mengklasifikasikan rezim aliran sebagai cairan satu fasa, uap satu fasa, kondensasi, penguapan, atau dua fasa (kualitas tidak berubah). Korelasi dua fasa yang sesuai kemudian dipilih.

###### Parameter Lockhart–Martinelli

Parameter Martinelli turbulen–turbulen digunakan oleh beberapa korelasi:


<a id="eq:ahx:Xtt"></a>

\[
X_\mathit{tt} = \left(\frac{1-x}{x}\right)^{0.9}
                  \left(\frac{\rho_V}{\rho_L}\right)^{0.5}
                  \left(\frac{\mu_L}{\mu_V}\right)^{0.1},\tag{113}
\]


dengan $x$ adalah kualitas uap lokal.

###### Kondensasi sisi shell

Koefisien kondensasi sisi shell diambil sebagai nilai maksimum antara kontribusi yang dikendalikan gravitasi (film Nusselt) dan kontribusi yang dikendalikan geser (McNaught/Boyko–Kruzhilin) :


<a id="eq:ahx:nusselt_cond"></a><a id="eq:ahx:mcnaught"></a>

\[
\begin{align}
  h_\mathrm{grav} &= 0.725\left[\frac{\rho_L(\rho_L - \rho_V)\,g\,h_{fg}\,k_L^3}
                     {N_r\,\mu_L\,d_o\,\Delta T_\mathrm{film}}\right]^{0.25},
                     \tag{114} \\
  h_\mathrm{shear} &= h_{L}\sqrt{\frac{\rho_L}{\rho_\mathit{TP}}},
                     \tag{115}
\end{align}
\]


dengan $N_r$ adalah jumlah baris tube, $h_{fg}$ adalah kalor laten, dan $\rho_\mathit{TP}$ adalah densitas campuran dua fasa.

###### Kondensasi sisi tube (Shah)

Korelasi kondensasi Shah  memodifikasi koefisien untuk cairan saja:


<a id="eq:ahx:shah_cond"></a>

\[
h_\mathrm{cond} = h_L\left(0.55 + \frac{2.09}{X_\mathit{tt}^{0.38}}\right).\tag{116}
\]


###### Penguapan sisi shell (Chen)

Pendidihan sisi shell menggunakan superposisi Chen  dari pendidihan kolam nukleat (korelasi Mostinski ) dan peningkatan konveksi paksa:


<a id="eq:ahx:chen_shell"></a>

\[
h_\mathrm{boil} = S\,h_\mathit{nb} + F\,h_L,\tag{117}
\]


dengan $h_\mathit{nb}$ adalah koefisien pendidihan nukleat Mostinski:


<a id="eq:ahx:mostinski"></a>

\[
h_\mathit{nb} = 0.00417\,P_c^{0.69}\,q^{0.7}\,F_P,
  \qquad
  F_P = 1.8\,P_r^{0.17} + 4\,P_r^{1.2} + 10\,P_r^{10},\tag{118}
\]


dan faktor peningkatan Chen $F$ serta faktor penekanan $S$ adalah:


<a id="eq:ahx:chen_F"></a><a id="eq:ahx:chen_S"></a>

\[
\begin{align}
  F &= \max\!\left(1,\; 2.35\,(1/X_\mathit{tt} + 0.213)^{0.736}\right),
      \tag{119} \\
  S &= \frac{1}{1 + 2.53 \times 10^{-6}\,\Re_\mathit{TP}^{1.17}},
      \quad \Re_\mathit{TP} = \Re_L\,F^{1.25}.
      \tag{120}
\end{align}
\]


###### Penguapan sisi tube (Chen/Forster–Zuber)

Pendidihan aliran sisi tube menggunakan korelasi Chen  lengkap dengan koefisien pendidihan nukleat Forster–Zuber:


<a id="eq:ahx:forster_zuber"></a>

\[
h_\mathit{FZ} = 0.00122\,
      \frac{k_L^{0.79}\,c_{p,L}^{0.45}\,\rho_L^{0.49}}
           {\sigma^{0.5}\,\mu_L^{0.29}\,h_{fg}^{0.24}\,\rho_V^{0.24}}
      \,\Delta T_\mathrm{sat}^{0.24}\,\Delta P_\mathrm{sat}^{0.75},\tag{121}
\]


dan $h_\mathrm{boil} = S\,h_\mathit{FZ} + F\,h_L$ dengan faktor $F$ dan $S$ yang sama seperti di atas.

###### Fluks panas kritis

Fluks panas maksimum (kritis) diperiksa menggunakan korelasi Zuber :


<a id="eq:ahx:zuber"></a>

\[
q_\mathrm{max} = 0.149\,h_{fg}\,\rho_V
      \left[\frac{\sigma\,g\,(\rho_L - \rho_V)}{\rho_V^2}\right]^{0.25}
      \!\cdot f_b,\tag{122}
\]


dengan $f_b \approx 0.5$ adalah faktor koreksi bundel.

##### Koefisien Perpindahan Panas Keseluruhan {#sec:ahx:overallU}

Koefisien keseluruhan lokal berdasarkan luas sisi luar tube adalah:


<a id="eq:ahx:overallU"></a>

\[
\frac{1}{U} = \frac{1}{h_s} + R_{f,s}
                + \frac{d_o\,\ln(d_o/d_i)}{2\,k_w}
                + \frac{d_o}{d_i}\,R_{f,t}
                + \frac{d_o}{d_i}\,\frac{1}{h_t},\tag{123}
\]


dengan $h_s$ dan $h_t$ adalah koefisien sisi shell dan sisi tube, $k_w$ adalah konduktivitas termal dinding tube, dan $R_{f,s}$, $R_{f,t}$ adalah tahanan fouling sisi shell dan sisi tube.

##### LMTD dan Faktor Koreksi F {#sec:ahx:lmtd}

Beda temperatur rata-rata logaritmik untuk aliran berlawanan arah adalah:


<a id="eq:ahx:lmtd"></a>

\[
\Delta T_\mathrm{lm} = \frac{(T_{h,\mathrm{in}} - T_{c,\mathrm{out}})
                               - (T_{h,\mathrm{out}} - T_{c,\mathrm{in}})}
                              {\ln\!\dfrac{T_{h,\mathrm{in}} - T_{c,\mathrm{out}}}
                                          {T_{h,\mathrm{out}} - T_{c,\mathrm{in}}}}.\tag{124}
\]


Untuk konfigurasi multi-lintasan, faktor koreksi LMTD $F$ dihitung menggunakan metode $P$–$R$ untuk penukar shell-and-tube 1–$N$:


<a id="eq:ahx:PR"></a>

\[
P = \frac{T_{c,\mathrm{out}} - T_{c,\mathrm{in}}}
           {T_{h,\mathrm{in}} - T_{c,\mathrm{in}}},
  \qquad
  R = \frac{T_{h,\mathrm{in}} - T_{h,\mathrm{out}}}
           {T_{c,\mathrm{out}} - T_{c,\mathrm{in}}},\tag{125}
\]


dengan rumus analitik untuk $F$ sebagai fungsi dari $P$, $R$, dan jumlah lintasan shell.

##### Penurunan Tekanan {#sec:ahx:pressuredrop}

###### Penurunan tekanan sisi shell (Bell–Delaware)

Penurunan tekanan sisi shell total terdiri atas empat kontribusi:


<a id="eq:ahx:dPs"></a>

\[
\Delta P_s = \Delta P_\mathrm{cross} + \Delta P_\mathrm{window}
             + \Delta P_\mathrm{end} + \Delta P_\mathrm{nozzle}.\tag{126}
\]


Penurunan aliran silang ideal per ruang baffle adalah:


<a id="eq:ahx:dPid"></a>

\[
\Delta P_\mathrm{id} = 2\,f_i\,N_{cl}\,\frac{G_s^2}{\rho_s},\tag{127}
\]


dengan $f_i$ adalah faktor gesekan ideal (ditabulasikan menurut susunan dan $\Re_s$) dan $N_{cl}$ adalah jumlah baris tube yang dilintasi. Kontribusi aliran silang, jendela, dan zona ujung kemudian adalah :


<a id="eq:ahx:dPcross"></a><a id="eq:ahx:dPwin"></a><a id="eq:ahx:dPend"></a>

\[
\begin{align}
  \Delta P_\mathrm{cross}  &= (N_b - 1)\,\Delta P_\mathrm{id}\,R_l\,R_b,
      \tag{128} \\
  \Delta P_\mathrm{window} &= N_b\,(2 + 0.6\,N_{tw})\,\frac{G_w^2}{2\,\rho_s}\,R_l,
      \tag{129} \\
  \Delta P_\mathrm{end}    &= 2\,\Delta P_\mathrm{id}
      \left(1 + \frac{N_{cw}}{N_{cl}}\right) R_b,
      \tag{130}
\end{align}
\]


dengan $G_w = \dot{m}_s / \sqrt{S_m\,A_w}$ adalah kecepatan massa rata-rata geometrik pada zona jendela, $N_{tw}$ adalah jumlah baris tube pada jendela, $N_{cw}$ adalah jumlah baris aliran silang pada zona ujung, dan $R_l$, $R_b$ adalah faktor koreksi kebocoran dan bypass (secara numerik sama dengan $J_l$ dan $J_b$). Kehilangan pada nosel dihitung sebagai $\frac{1}{2}\rho v_n^2$ untuk setiap nosel.

###### Penurunan tekanan sisi tube

Penurunan tekanan sisi tube dihitung menggunakan persamaan Darcy–Weisbach dengan faktor gesekan Churchill  (berlaku untuk semua rezim aliran):


<a id="eq:ahx:dPt"></a>

\[
\Delta P_t = N_{tp}\,f\,\frac{L_t}{d_i}\,\frac{\rho\,v^2}{2}
             + N_{tp}\,4\,\frac{\rho\,v^2}{2}
             + \Delta P_\mathrm{nozzle},\tag{131}
\]


dengan suku pertama adalah kehilangan gesekan, suku kedua adalah kehilangan belokan balik ($4\times$ velocity head per lintasan), dan kehilangan nosel kembali dihitung sebagai $\frac{1}{2}\rho v_n^2$ untuk setiap nosel.

###### Penurunan tekanan dua fasa

Jika aliran dua fasa terdeteksi, penurunan tekanan satu fasa dikalikan dengan pengali dua fasa Lockhart–Martinelli :


<a id="eq:ahx:LM_mult"></a>

\[
\phi_L^2 = 1 + \frac{C}{X_\mathit{tt}} + \frac{1}{X_\mathit{tt}^2},\tag{132}
\]


dengan $C = 20$ (turbulen–turbulen). Pada sisi shell, korelasi Grant menyediakan pengali alternatif:


<a id="eq:ahx:grant"></a>

\[
\phi_\mathrm{Grant}^2 = 1 + x\left(\frac{\rho_L}{\rho_V} - 1\right).\tag{133}
\]


##### Analisis Getaran (*Vibration Analysis*) {#sec:ahx:vibration}

Pemeriksaan getaran tube dilakukan pada akhir setiap perhitungan mode Mengevaluasi. Tiga mekanisme dievaluasi:

1.  **Frekuensi alami.** Frekuensi alami mode pertama untuk bentang tube terjepit–terjepit di antara baffle adalah:


<a id="eq:ahx:fn"></a>

\[
f_n = \frac{22.4}{2\pi}\sqrt{\frac{EI}{m_\mathrm{total}\,L_b^4}},\tag{134}
\]


    dengan $E$ adalah modulus Young tube (bawaan 200 GPa, baja karbon), $I$ adalah momen inersia luas, dan $m_\mathrm{total}$ adalah massa per satuan panjang (dinding tube + fluida di dalam + massa tambahan di luar).

2.  **Vortex shedding.** Frekuensi vortex shedding $f_{vs} = 0.2\,v_\mathrm{cross}/d_o$ dibandingkan dengan $f_n$. Peringatan dikeluarkan jika $0.8 < f_{vs}/f_n < 1.2$.

3.  **Ketidakstabilan fluida-elastik (kriteria Connors).** Kecepatan aliran silang kritis adalah:


<a id="eq:ahx:vcrit"></a>

\[
v_\mathrm{crit} = 3.3\,f_n\,d_o
              \sqrt{\frac{2\pi\,\zeta\,m_\mathrm{total}}{\rho_s\,d_o^2}},\tag{135}
\]


    dengan $\zeta = 0.01$ adalah rasio redaman yang diasumsikan. Peringatan dikeluarkan jika $v_\mathrm{cross}/v_\mathrm{crit} > 0.7$.

##### Mode Desain {#sec:ahx:design}

Pada mode Desain, pengguna menentukan satu temperatur keluaran. Model pertama-tama memperkirakan luas yang diperlukan dari perhitungan LMTD pintas dengan $U = 500$ W/m$^2$ K yang diasumsikan, menghitung jumlah tube awal sebagai $N_t = A_\mathrm{req}/(\pi\,d_o\,L_t)$, dan menurunkan diameter shell dari aturan jumlah tube $D_\mathrm{otl}^2 = (4/\pi)(C_L/C_\mathrm{TP})\,N_t\,p_t^2$ ($C_L = 1$ untuk susunan persegi dan $0.866$ untuk susunan segitiga, $C_\mathrm{TP}$ adalah faktor partisi lintasan), aturan yang sama dengan pemeriksaan geometri, dengan margin 2%. Model kemudian melakukan iterasi (hingga 20 kali) dengan menjalankan perhitungan Mengevaluasi lengkap dan menyesuaikan $N_t$ dengan rasio $Q_\mathrm{req}/Q_\mathrm{calc}$ sampai konvergen dalam 2%. Jika batasan penurunan tekanan sisi shell maksimum aktif, jarak baffle dinaikkan 20% pada setiap iterasi ketika batasan tersebut dilanggar.

##### Reboiler Kettle (*Kettle Reboiler*) {#sec:ahx:kettle}

Penukar dapat dijalankan sebagai reboiler kettle (shell TEMA K), pilihan yang lazim untuk reboiler kolom distilasi. Opsinya ada pada halaman Sisi Shell. Pada mode ini fluida proses yang mendidih adalah fluida dingin dan harus berada di sisi shell; media pemanas (uap air, minyak termal, aliran proses panas) mengalir melalui tube.

###### Model termal {#model-termal}

Sisi shell sebuah kettle adalah kolam cairan pada satu temperatur, tanpa baffle dan tanpa aliran melintasi bundel. Integrasi inkremental pada Bagian [Integrasi Inkremental (Mode Mengevaluasi)](#sec:ahx:rating) dipertahankan untuk sisi tube, dan sisi shell dianggap sebagai kolam yang tercampur sempurna pada keadaan keluaran fluida proses: temperatur kolam dan fraksi uap adalah temperatur keluaran dan fraksi uap keluaran, dan ditetapkan melalui iterasi luar pada perhitungan Mengevaluasi. Koefisien pada bundel adalah koefisien pendidihan nukleat Mostinski  pada tekanan pseudo-kritis campuran (rata-rata fraksi mol dari tekanan kritis), yang diselesaikan bersama dengan fluks panas lokal, setelah kolam mencapai titik gelembungnya; selama kolam masih subdingin, koefisiennya adalah koefisien konveksi alami pada tube horizontal (Churchill dan Chu). Koreksi Bell–Delaware, penurunan tekanan sisi shell, dan pemeriksaan getaran tidak berlaku untuk kolam dan tidak dihitung.

###### Shell kettle

Diameter dalam shell pada halaman geometri adalah port yang menampung bundel tube. Shell kettle di sekelilingnya diukur dari layanan:

- tinggi cairan adalah diameter bundel ditambah celah bawah ditambah tinggi yang dijaga weir di atas baris tube teratas (bawaan 75 mm), yaitu tinggi weir;

- kecepatan uap melintasi permukaan cairan bebas (tali busur shell pada tinggi cairan dikalikan panjang tube) harus tetap di bawah nilai yang diizinkan $u_\mathrm{v} = K \sqrt{(\rho_L - \rho_V)/\rho_V}$, dengan $K = 0.2$ m/s sebagai bawaan ;

- ruang uap di atas cairan tidak boleh lebih kecil daripada minimum yang diberikan (bawaan 300 mm).

Jika diameter shell kettle dibiarkan nol, diambil nilai terbesar di antara 1.6 kali diameter bundel, tinggi cairan ditambah ruang uap minimum, dan diameter yang memenuhi batas kecepatan, dibulatkan ke atas ke 10 mm. Jika diameter diberikan, pemeriksaan dilaporkan terhadap diameter tersebut. Hasilnya mencakup diameter shell kettle dan rasionya terhadap bundel, tinggi weir, ruang uap, luas permukaan bebas, kecepatan uap dan nilai yang diizinkan, uap yang dihasilkan dan fraksi umpan yang menguap, temperatur kolam, dan inventori cairan sampai weir (segmen lingkaran di bawah tinggi cairan dikurangi tube). Volume sisi shell dan bobot mengikuti shell kettle.

###### Fluks panas

Fluks panas desain $q = Q/A$ dibandingkan dengan fluks panas kritis bundel,


<a id="eq:ahx:kettlechf"></a>

\[
q_{c,b} = \phi_b \, q_{c,1}, \qquad
  q_{c,1} = 3.67 \times 10^{4}\, P_c\, P_r^{0.35}\,(1 - P_r)^{0.9}, \qquad
  \phi_b = \min\!\left(1,\; 3.1\,\frac{D_b}{N_t\, d_o}\right),\tag{136}
\]


dengan $q_{c,1}$ adalah fluks kritis tube tunggal menurut Mostinski ($P_c$ dalam bar, hasil dalam W/m$^2$) dan $\phi_b$ adalah faktor bundel Palen dan Small , yaitu rasio selubung bundel terhadap permukaan tube: tube bagian dalam pada bundel besar tertutup oleh uap dari tube di bawahnya sehingga bundel mencapai fluks maksimumnya jauh lebih awal daripada satu tube tunggal. Peringatan dikeluarkan jika $q$ melebihi fraksi $q_{c,b}$ yang dipilih (bawaan 70%), dan batas mutlak untuk fluks dapat ditetapkan bagi praktik perusahaan yang membatasinya (misalnya 40 kW/m$^2$ menurut Kern untuk senyawa organik).

###### Desain sebuah kettle

Pada mode Desain, beban panas dapat diberikan sebagai fraksi molar cairan hasil bawah yang harus diuapkan, yaitu angka yang diberikan kolom (uap yang dikembalikan ke kolom terhadap cairan ke reboiler); beban panas diperoleh dari flash tekanan dan fraksi uap fluida shell. Spesifikasi temperatur keluaran panas pada Bagian [Mode Desain](#sec:ahx:design) tetap tersedia. Setelah jumlah tube ditetapkan untuk beban panas tersebut, fluks panas diperiksa; jika di atas batas, jumlah tube dinaikkan sampai fluks berada dalam batas ($q \propto 1/N_t$ sementara $q_{c,b} \propto 1/\sqrt{N_t}$), dan sebuah peringatan menyatakan bahwa luas ditentukan oleh fluks dan bahwa media pemanas harus dicekik (throttle) untuk mempertahankan penguapan yang ditentukan.

###### Metodologi

Untuk penentuan ukuran awal reboiler sebuah kolom: ambil beban reboiler, cairan ke reboiler, dan uap yang dihasilkan dari kolom yang telah diselesaikan; tempatkan cairan hasil bawah pada sisi shell dan media pemanas pada tube dari sebuah Penukar Panas Lanjutan (*Advanced Heat Exchanger*) dengan opsi kettle; jalankan mode Desain dengan fraksi uap dari kolom; baca jumlah dan panjang tube, diameter bundel, diameter shell kettle, tinggi weir, dan inventori cairan untuk daftar peralatan dan datasheet. Shell kettle merupakan ukuran konseptual; desain mekanisnya menjadi tanggung jawab fabrikator.

##### Mode Simulasi {#sec:ahx:simulation}

Pada mode Simulasi, pengguna memberikan koefisien keseluruhan konstan $U$. Perhitungan Mengevaluasi lengkap dilakukan untuk memperoleh LMTD dan faktor-$F$ yang bergantung pada geometri, kemudian beban panas dihitung ulang sebagai $Q = U\,A\,F\,\Delta T_\mathrm{lm}$, dan temperatur keluaran dipulihkan dengan flash tekanan–entalpi.

##### Mode Faktor Fouling {#sec:ahx:fouling}

Pada mode Faktor Fouling (*Fouling Factor*), kedua temperatur keluaran ditentukan. Model menghitung $Q$ dari neraca energi sisi panas, kemudian koefisien keseluruhan “kotor” $U_\mathrm{dirty} = Q/(A\,F\,\Delta T_\mathrm{lm})$. Perhitungan Mengevaluasi diulang dengan fouling nol untuk memperoleh $U_\mathrm{clean}$. Tahanan fouling keseluruhan adalah:


<a id="eq:ahx:Rf"></a>

\[
R_f = \frac{1}{U_\mathrm{dirty}} - \frac{1}{U_\mathrm{clean}}.\tag{137}
\]


##### Ringkasan Parameter

Tabel [7](#tab:ahx:params) mencantumkan parameter utama yang dapat dikonfigurasi pengguna.



<a id="tab:ahx:params"></a>



<table>
<caption>Tabel 7: Parameter utama Penukar Panas Lanjutan.</caption>
<thead>
<tr>
<th style="text-align: left;">Parameter</th>
<th style="text-align: left;">Satuan</th>
<th style="text-align: left;">Bawaan</th>
<th style="text-align: left;">Deskripsi</th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;">Parameter</td>
<td style="text-align: left;">Satuan</td>
<td style="text-align: left;">Bawaan</td>
<td style="text-align: left;">Deskripsi</td>
</tr>
<tr>
<td colspan="4" style="text-align: right;"><em>Berlanjut ke halaman berikutnya</em></td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">Mode Perhitungan</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Mengevaluasi</td>
<td style="text-align: left;">Mengevaluasi, Desain, Simulasi, atau Faktor Fouling</td>
</tr>
<tr>
<td style="text-align: left;">Arah Aliran</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Berlawanan arah</td>
<td style="text-align: left;">Berlawanan arah atau searah</td>
</tr>
<tr>
<td style="text-align: left;">Jumlah Inkremen</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">20</td>
<td style="text-align: left;">Resolusi integrasi</td>
</tr>
<tr>
<td style="text-align: left;">Iterasi Maks</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">100</td>
<td style="text-align: left;">Batas loop konvergensi luar</td>
</tr>
<tr>
<td style="text-align: left;">Toleransi</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;"><span class="math inline">\(10^{-6}\)</span></td>
<td style="text-align: left;">Toleransi konvergensi beban panas relatif</td>
</tr>
<tr>
<td style="text-align: left;">Koefisien Keseluruhan</td>
<td style="text-align: left;">W/m<span class="math inline">\(^2\)</span>K</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;"><span class="math inline">\(U\)</span> yang ditentukan pengguna (mode Simulasi)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Shell</em></td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(D_s\)</span> shell</td>
<td style="text-align: left;">mm</td>
<td style="text-align: left;">500</td>
<td style="text-align: left;">Diameter dalam shell</td>
</tr>
<tr>
<td style="text-align: left;">Lintasan shell</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">1</td>
<td style="text-align: left;">Jumlah lintasan shell</td>
</tr>
<tr>
<td style="text-align: left;">Shell dalam seri</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">1</td>
<td style="text-align: left;">Jumlah shell dalam seri</td>
</tr>
<tr>
<td style="text-align: left;">Tipe TEMA</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">AEL</td>
<td style="text-align: left;">Penunjukan TEMA</td>
</tr>
<tr>
<td style="text-align: left;">Tipe baffle</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Segmental tunggal</td>
<td style="text-align: left;">Segmental tunggal, segmental ganda, NTIW</td>
</tr>
<tr>
<td style="text-align: left;">Baffle cut <span class="math inline">\(B_c\)</span></td>
<td style="text-align: left;">%</td>
<td style="text-align: left;">25</td>
<td style="text-align: left;">Persentase baffle cut</td>
</tr>
<tr>
<td style="text-align: left;">Jarak baffle <span class="math inline">\(L_b\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">0.25</td>
<td style="text-align: left;">Jarak baffle tengah</td>
</tr>
<tr>
<td style="text-align: left;">Fouling shell</td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span>K/W</td>
<td style="text-align: left;">0.0002</td>
<td style="text-align: left;">Tahanan fouling sisi shell</td>
</tr>
<tr>
<td style="text-align: left;">Strip penyekat</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">1</td>
<td style="text-align: left;">Pasangan strip penyekat</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Tube</em></td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(d_o\)</span> tube</td>
<td style="text-align: left;">mm</td>
<td style="text-align: left;">25.4</td>
<td style="text-align: left;">Diameter luar tube</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(d_i\)</span> tube</td>
<td style="text-align: left;">mm</td>
<td style="text-align: left;">21.2</td>
<td style="text-align: left;">Diameter dalam tube</td>
</tr>
<tr>
<td style="text-align: left;">Panjang tube <span class="math inline">\(L_t\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">4.88</td>
<td style="text-align: left;">Panjang tube</td>
</tr>
<tr>
<td style="text-align: left;">Jumlah tube <span class="math inline">\(N_t\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">100</td>
<td style="text-align: left;">Tube per shell</td>
</tr>
<tr>
<td style="text-align: left;">Lintasan tube <span class="math inline">\(N_{tp}\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">2</td>
<td style="text-align: left;">Lintasan tube per shell</td>
</tr>
<tr>
<td style="text-align: left;">Pitch tube <span class="math inline">\(P_t\)</span></td>
<td style="text-align: left;">mm</td>
<td style="text-align: left;">31.75</td>
<td style="text-align: left;">Pitch dari pusat ke pusat</td>
</tr>
<tr>
<td style="text-align: left;">Susunan tube</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Segitiga 30° </td>
<td style="text-align: left;">Pola susunan</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(k_w\)</span> tube</td>
<td style="text-align: left;">W/m K</td>
<td style="text-align: left;">50</td>
<td style="text-align: left;">Konduktivitas termal dinding tube</td>
</tr>
<tr>
<td style="text-align: left;">Fouling tube</td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span>K/W</td>
<td style="text-align: left;">0.0002</td>
<td style="text-align: left;">Tahanan fouling sisi tube</td>
</tr>
</tbody>
</table>



##### Hasil

Setelah perhitungan berhasil, hasil berikut tersedia:

- Beban panas $Q$, temperatur keluaran sisi panas dan sisi dingin.

- Koefisien perpindahan panas sisi shell dan sisi tube (lokal dan rata-rata).

- Koefisien keseluruhan $U$ (hasil perhitungan atau yang ditentukan).

- LMTD dan faktor koreksi $F$.

- Efisiensi termal $\varepsilon$.

- Penurunan tekanan sisi shell dan sisi tube.

- Faktor fouling keseluruhan (mode Faktor Fouling).

- Profil temperatur, beban panas, dan fraksi uap di sepanjang penukar.

- Peringatan getaran (jika ada).

- Reboiler kettle: diameter shell, tinggi weir, ruang uap, permukaan bebas, kecepatan uap, uap yang dihasilkan, fluks panas terhadap fluks kritis bundel, inventori cairan, dan pemeriksaan kettle (Bagian [Reboiler Kettle (*Kettle Reboiler*)](#sec:ahx:kettle)).

#### Chiller Kompresi Uap (*Vapor Compression Chiller*) {#sec:vcc}

##### Ikhtisar

**Chiller Kompresi Uap** (*Vapor Compression Chiller*) adalah operasi unit kustom yang mensimulasikan siklus refrigerasi mekanis multi-tahap yang lengkap. Operasi unit ini dirancang untuk aplikasi kilang dan petrokimia ketika aliran proses harus didinginkan sampai di bawah temperatur yang dapat dicapai oleh air pendingin atau udara saja, seperti pada perolehan LPG, pengendalian titik embun gas, pendinginan umpan alkilasi, dan intercooling unit amina.

Model ini mencakup siklus termodinamika lengkap (evaporasi, kompresi, kondensasi, dan ekspansi) bersama dengan penentuan ukuran awal item peralatan utama: kompresor dan penukar panas. Semua perhitungan termodinamika dilakukan melalui paket properti flowsheet, sehingga persamaan keadaan atau model koefisien aktivitas apa pun yang tersedia di DWSIM dapat digunakan untuk sisi refrigeran.

##### Topologi Aliran

Operasi unit ini memiliki port sambungan berikut:







| **Port** | **Arah** | **Tipe** | **Deskripsi** |
|:---|:---|:---|:---|
| Process In | Masukan | Material | Fluida proses yang akan didinginkan (sisi shell evaporator) |
| Cooling Fluid In | Masukan | Material | Media pendingin kondensor (air, glikol, udara, dll.) |
| Shaft Power In | Masukan | Energi | Daya listrik/mekanis yang menggerakkan kompresor (opsional) |
| Process Out | Keluaran | Material | Fluida proses yang telah didinginkan keluar dari evaporator |
| Cooling Fluid Out | Keluaran | Material | Media pendingin yang telah dipanaskan keluar dari kondensor |



##### Konfigurasi

###### Tahap kompresi

Satu sampai tiga tahap kompresi dapat ditentukan. Tekanan antartahap didistribusikan secara geometrik (rasio tekanan sama per tahap):


<a id="eq:vcc:interstage"></a>

\[
r = \left(\frac{P_{\mathrm{cond}}}{P_{\mathrm{evap}}}\right)^{1/N},
  \qquad
  P_i = P_{\mathrm{evap}}\,r^{i}, \quad i = 0, 1, \ldots, N,\tag{138}
\]


dengan $N$ adalah jumlah tahap, $P_{\mathrm{evap}}$ adalah tekanan evaporator, dan $P_{\mathrm{cond}}$ adalah tekanan kondensor.

###### Economizer flash

Economizer flash siklus terbuka dapat dipasang secara opsional di antara dua tahap yang berdekatan. Refrigeran cair yang meninggalkan kondensor hulu atau header cairan antartahap di-flash ke tekanan antartahap. Uap yang dihasilkan diinjeksikan ke suction tahap berikutnya, sehingga mengurangi laju sirkulasi refrigeran pada tingkat evaporator dan meningkatkan koefisien kinerja siklus. Fraksi uap pada kondisi flash diperoleh dari flash isentalpik:


<a id="eq:vcc:econ_flash"></a>

\[
H_{\mathrm{in}} = H_{\mathrm{liq}}\,(1-\psi) + H_{\mathrm{vap}}\,\psi,\tag{139}
\]


dengan $\psi$ adalah fraksi uap molar dan $H_{\mathrm{in}}$ adalah entalpi cairan yang masuk ke economizer pada entalpi konstan (katup isentalpik di hulu).

###### Refrigeran

Komposisi refrigeran ditentukan dengan memilih senyawa yang sudah ada di flowsheet dan menentukan fraksi molnya. Paket properti apa pun yang terdaftar di flowsheet dapat ditetapkan ke sisi refrigeran secara independen. EOS Peng–Robinson direkomendasikan untuk refrigeran hidrokarbon dan HFC yang umum.

##### Model Termodinamika

###### Titik keadaan

Siklus refrigeran dijelaskan oleh empat titik keadaan kanonik per tahap:

- **Titik 1**: Keluaran evaporator: uap jenuh (atau sedikit superheated) pada $P_{\mathrm{evap}}$, diperoleh dari flash titik embun.

- **Titik 2s**: Pelepasan kompresor isentropik: entropi sama dengan Titik 1, tekanan sama dengan tekanan pelepasan tahap. Diperoleh dari flash $P$–$S$.

- **Titik 2**: Pelepasan kompresor aktual: entalpi dikoreksi untuk efisiensi isentropik.

- **Titik 3**: Keluaran kondensor: cairan jenuh pada $P_{\mathrm{cond}}$, diperoleh dari flash titik gelembung.

- **Titik 4**: Keluaran katup ekspansi: flash isentalpik ke $P_{\mathrm{evap}}$.

###### Kompresor

Kerja spesifik aktual dan keadaan pelepasan untuk setiap tahap adalah:


<a id="eq:vcc:w_is"></a><a id="eq:vcc:w_act"></a><a id="eq:vcc:h2"></a><a id="eq:vcc:shaft"></a>

\[
\begin{align}
  w_{\mathrm{is}} &= H_{2\mathrm{s}} - H_1, \tag{140} \\
  w_{\mathrm{act}} &= \frac{w_{\mathrm{is}}}{\eta_{\mathrm{is}}}, \tag{141} \\
  H_2 &= H_1 + w_{\mathrm{act}}, \tag{142} \\
  \dot{W}_{\mathrm{shaft},i} &= \dot{n}_{\mathrm{ref},i}\,\frac{w_{\mathrm{act}}}{\eta_{\mathrm{mech}}}, \tag{143}
\end{align}
\]


dengan $\eta_{\mathrm{is}}$ dan $\eta_{\mathrm{mech}}$ masing-masing adalah efisiensi isentropik dan efisiensi mekanis, dan $\dot{n}_{\mathrm{ref},i}$ adalah laju alir molar refrigeran melalui tahap $i$.

###### Laju sirkulasi refrigeran

Laju alir molar pada tingkat evaporator ditentukan dari neraca panas aliran proses:


<a id="eq:vcc:refflow"></a>

\[
\dot{n}_{\mathrm{ref}} = \frac{\dot{Q}_{\mathrm{evap}}}{H_1 - H_4},\tag{144}
\]


dengan $\dot{Q}_{\mathrm{evap}} = \dot{n}_{\mathrm{proc}}\,(H_{\mathrm{proc,in}} - H_{\mathrm{proc,out}})$ adalah beban panas sisi proses. Jika economizer ada, aliran melalui setiap tahap berikutnya bertambah dengan uap flash yang diinjeksikan.

###### Neraca energi

Neraca energi keseluruhan adalah:


<a id="eq:vcc:energy"></a>

\[
\dot{Q}_{\mathrm{cond}} = \dot{Q}_{\mathrm{evap}} + \sum_{i=1}^{N} \dot{W}_{\mathrm{shaft},i}.\tag{145}
\]


###### Koefisien kinerja



<a id="eq:vcc:cop"></a>

\[
\mathrm{COP} = \frac{\dot{Q}_{\mathrm{evap}}}{\displaystyle\sum_{i=1}^{N} \dot{W}_{\mathrm{shaft},i}}.\tag{146}
\]


##### Spesifikasi Evaporator dan Kondensor

###### Evaporator

Pengguna dapat menentukan temperatur evaporator $T_{\mathrm{evap}}$ (dari sini $P_{\mathrm{evap}}$ diperoleh melalui perhitungan titik embun) atau langsung menentukan tekanan evaporator $P_{\mathrm{evap}}$.

###### Kondensor

Tersedia tiga mode spesifikasi:

1.  Temperatur kondensor tetap $T_{\mathrm{cond}}$.

2.  Tekanan kondensor tetap $P_{\mathrm{cond}}$.

3.  Beda temperatur approach: $T_{\mathrm{cond}} = T_{\mathrm{cool,in}} + \Delta T_{\mathrm{app}}$, dengan $T_{\mathrm{cool,in}}$ adalah temperatur masukan aliran pendingin.

##### Penentuan Ukuran Peralatan

###### Penentuan ukuran kompresor

Untuk setiap tahap, laju alir volumetrik aktual pada kondisi suction adalah:


<a id="eq:vcc:vdot"></a>

\[
\dot{V}_{\mathrm{suc}} = \dot{n}_{\mathrm{ref},i}\,\hat{V}_{m,\mathrm{suc}},\tag{147}
\]


dengan $\hat{V}_{m,\mathrm{suc}}$ adalah volume molar pada kondisi suction dari paket properti.

Indeks politropik $n$ diperkirakan dari rasio temperatur isentropik dan rasio temperatur aktual:


<a id="eq:vcc:polytropic"></a>

\[
\gamma \approx 1 + \frac{\ln r}{\ln\!\left(T_{2\mathrm{s}}/T_1\right)},
  \qquad
  \eta_p = \frac{\gamma - 1}{\gamma}\,\frac{\ln r}{\ln\!\left(T_2/T_1\right)},
  \qquad
  \frac{n}{n-1} = \eta_p\,\frac{\gamma}{\gamma - 1},\tag{148}
\]


dengan $r = P_{\mathrm{dis}}/P_{\mathrm{suc}}$ adalah rasio tekanan tahap.

Head politropik (metode Schultz, disederhanakan) adalah:


<a id="eq:vcc:polhead"></a>

\[
H_p = \frac{R\,T_{\mathrm{suc}}}{M_w}\,\frac{n}{n-1}
        \left[\left(\frac{P_{\mathrm{dis}}}{P_{\mathrm{suc}}}\right)^{(n-1)/n} - 1\right],\tag{149}
\]


dalam J/kg, dengan $M_w$ adalah massa molar refrigeran.

Untuk kompresor *sentrifugal*, kecepatan spesifik tanpa dimensi adalah:


<a id="eq:vcc:ns"></a>

\[
N_s = \frac{n_{\mathrm{rev}}\,\sqrt{\dot{V}_{\mathrm{suc}}}}{H_p^{3/4}},\tag{150}
\]


dengan $n_{\mathrm{rev}}$ dalam putaran/s, $\dot{V}$ dalam m$^3$/s, dan $H_p$ dalam m.

Untuk kompresor *torak*, efisiensi volumetrik adalah:


<a id="eq:vcc:etavol"></a>

\[
\eta_{\mathrm{vol}} = 1 + c - c\,r^{1/n},\tag{151}
\]


dengan $c$ adalah rasio clearance (masukan pengguna). Laju perpindahan piston yang diperlukan adalah:


<a id="eq:vcc:disp"></a>

\[
\dot{V}_{\mathrm{disp}} = \frac{\dot{V}_{\mathrm{suc}}}{\eta_{\mathrm{vol}}}.\tag{152}
\]


###### Penentuan ukuran penukar panas

Evaporator dan kondensor sama-sama ditentukan ukurannya dengan metode LMTD. Untuk aliran berlawanan arah:


<a id="eq:vcc:lmtd"></a>

\[
\Delta T_{\mathrm{lm}} = \frac{\Delta T_1 - \Delta T_2}{\ln(\Delta T_1/\Delta T_2)},\tag{153}
\]


dengan $\Delta T_1$ dan $\Delta T_2$ adalah beda temperatur terminal pada setiap ujung penukar.

Luas perpindahan panas yang diperlukan adalah:


<a id="eq:vcc:area"></a>

\[
A = \frac{\dot{Q}}{U\,\Delta T_{\mathrm{lm}}},\tag{154}
\]


dengan koefisien perpindahan panas keseluruhan:


<a id="eq:vcc:U"></a>

\[
\frac{1}{U} = \frac{1}{h_{\mathrm{ref}}} + \frac{1}{h_{\mathrm{fluid}}} + R_f,\tag{155}
\]


dengan $R_f$ adalah tahanan fouling gabungan (m$^2$ K/W).

###### Evaporator: pendidihan sisi refrigeran. {#evaporator-pendidihan-sisi-refrigeran.}

Koefisien perpindahan panas pendidihan diperkirakan dengan korelasi pendidihan kolam tekanan tereduksi Cooper :


<a id="eq:vcc:cooper"></a>

\[
h_{\mathrm{boil}} = 55\,P_r^{0.12}\,\bigl(-\log_{10} P_r\bigr)^{-0.55}
                      M_w^{-0.5}\,q^{0.67},\tag{156}
\]


dalam W/m$^2$ K, dengan $P_r = P/P_c$ adalah tekanan tereduksi, $M_w$ adalah massa molar dalam g/mol, dan $q$ adalah fluks panas dalam W/m$^2$. Karena $h = q/\Delta T_{\mathrm{lm}}$, substitusi $q = h\,\Delta T_{\mathrm{lm}}$ dan penyelesaian untuk $h$ menghasilkan:


<a id="eq:vcc:cooper_solved"></a>

\[
h_{\mathrm{boil}}
    = \left[55\,P_r^{0.12}\,\bigl(-\log_{10} P_r\bigr)^{-0.55} M_w^{-0.5}
      \,\Delta T_{\mathrm{lm}}^{0.67}\right]^{1/0.33}.\tag{157}
\]


Tekanan kritis campuran refrigeran diperkirakan dengan aturan pencampuran Kay: $P_{c,\mathrm{mix}} = \sum_i z_i\,P_{c,i}$.

###### Kondensor: kondensasi sisi refrigeran. {#kondensor-kondensasi-sisi-refrigeran.}

Koefisien perpindahan panas kondensasi diperkirakan dengan korelasi Shah  yang dievaluasi pada kualitas uap rata-rata $x = 0.5$:


<a id="eq:vcc:shah"></a>

\[
h_{\mathrm{cond}} = h_L\left(0.55 + \frac{2.09}{P_r^{0.38}}\right),\tag{158}
\]


dengan $h_L$ adalah koefisien perpindahan panas aliran tunggal fasa cair, yang didekati sebagai 800 W/m$^2$ K untuk refrigeran tipikal pada kondisi kondensasi. Korelasi ini memadai untuk perkiraan luas awal; penentuan ukuran yang rigorus memerlukan properti transport yang spesifik untuk fluida.

###### Sisi fluida proses dan fluida pendingin. {#sisi-fluida-proses-dan-fluida-pendingin.}

Koefisien perpindahan panas pada sisi fluida proses (evaporator) atau fluida pendingin (kondensor) dapat diberikan langsung oleh pengguna atau dibiarkan pada nilai bawaan yang konservatif. Jika nilai bawaan digunakan, model memakai 2000 W/m$^2$ K untuk sisi proses (cairan) dan memilih antara 80 W/m$^2$ K (aliran gas/udara, dikenali dari densitas rendah) dan 4000 W/m$^2$ K (aliran cair) untuk sisi pendingin.

##### Ringkasan Parameter

Tabel [8](#tab:vcc:params) mencantumkan semua parameter yang dapat dikonfigurasi pengguna.



<a id="tab:vcc:params"></a>



<table>
<caption>Tabel 8: Parameter Chiller Kompresi Uap.</caption>
<thead>
<tr>
<th style="text-align: left;">Parameter</th>
<th style="text-align: left;">Satuan</th>
<th style="text-align: left;">Bawaan</th>
<th style="text-align: left;">Deskripsi</th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;">Parameter</td>
<td style="text-align: left;">Satuan</td>
<td style="text-align: left;">Bawaan</td>
<td style="text-align: left;">Deskripsi</td>
</tr>
<tr>
<td colspan="4" style="text-align: right;"><em>Berlanjut ke halaman berikutnya</em></td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">Jumlah tahap</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">1</td>
<td style="text-align: left;">Bilangan bulat 1–3</td>
</tr>
<tr>
<td style="text-align: left;">Mask economizer</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">0</td>
<td style="text-align: left;">Bitmask: bit 0 = setelah tahap 1, bit 1 = setelah tahap 2</td>
</tr>
<tr>
<td style="text-align: left;">PP refrigeran</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Nama paket properti untuk refrigeran</td>
</tr>
<tr>
<td style="text-align: left;">Komp. refrigeran</td>
<td style="text-align: left;">mol/mol</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Fraksi mol senyawa flowsheet</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Evaporator</em></td>
</tr>
<tr>
<td style="text-align: left;">Spesifikasi evaporator</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Temperatur</td>
<td style="text-align: left;">Temperatur atau Tekanan</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(T\)</span> evaporator</td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">258.15</td>
<td style="text-align: left;">Temperatur evaporator (jika spesifikasi = T)</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(P\)</span> evaporator</td>
<td style="text-align: left;">Pa</td>
<td style="text-align: left;">2  10<span class="math inline">\(^5\)</span></td>
<td style="text-align: left;">Tekanan evaporator (jika spesifikasi = P)</td>
</tr>
<tr>
<td style="text-align: left;">Tipe HX (evap.)</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Shell&amp;Tube</td>
<td style="text-align: left;">Shell-and-tube atau Plate</td>
</tr>
<tr>
<td style="text-align: left;">Penimpaan <span class="math inline">\(U\)</span> (evap.)</td>
<td style="text-align: left;">W/m<span class="math inline">\(^2\)</span>K</td>
<td style="text-align: left;">0</td>
<td style="text-align: left;">0 = gunakan korelasi</td>
</tr>
<tr>
<td style="text-align: left;">Fouling (evap.)</td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span>K/W</td>
<td style="text-align: left;">2  10<span class="math inline">\(^{-4}\)</span></td>
<td style="text-align: left;">Tahanan fouling gabungan</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(h\)</span> sisi proses</td>
<td style="text-align: left;">W/m<span class="math inline">\(^2\)</span>K</td>
<td style="text-align: left;">0</td>
<td style="text-align: left;">0 = gunakan nilai bawaan (2000)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Kondensor</em></td>
</tr>
<tr>
<td style="text-align: left;">Spesifikasi kondensor</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;"><span class="math inline">\(T\)</span> tetap</td>
<td style="text-align: left;">T tetap, P tetap, atau approach <span class="math inline">\(\Delta T\)</span></td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(T\)</span> kondensor</td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">318.15</td>
<td style="text-align: left;">(jika spesifikasi = T tetap)</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(P\)</span> kondensor</td>
<td style="text-align: left;">Pa</td>
<td style="text-align: left;">12  10<span class="math inline">\(^5\)</span></td>
<td style="text-align: left;">(jika spesifikasi = P tetap)</td>
</tr>
<tr>
<td style="text-align: left;">Approach <span class="math inline">\(\Delta T\)</span></td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">5.0</td>
<td style="text-align: left;">(jika spesifikasi = approach <span class="math inline">\(\Delta T\)</span>)</td>
</tr>
<tr>
<td style="text-align: left;">Tipe HX (kond.)</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Shell&amp;Tube</td>
<td style="text-align: left;">Shell-and-tube atau Plate</td>
</tr>
<tr>
<td style="text-align: left;">Penimpaan <span class="math inline">\(U\)</span> (kond.)</td>
<td style="text-align: left;">W/m<span class="math inline">\(^2\)</span>K</td>
<td style="text-align: left;">0</td>
<td style="text-align: left;">0 = gunakan korelasi</td>
</tr>
<tr>
<td style="text-align: left;">Fouling (kond.)</td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span>K/W</td>
<td style="text-align: left;">2  10<span class="math inline">\(^{-4}\)</span></td>
<td style="text-align: left;">Tahanan fouling gabungan</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(h\)</span> sisi pendingin</td>
<td style="text-align: left;">W/m<span class="math inline">\(^2\)</span>K</td>
<td style="text-align: left;">0</td>
<td style="text-align: left;">0 = deteksi otomatis</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Kompresor (per tahap, <span class="math inline">\(i\)</span> = 1, 2, 3)</em></td>
</tr>
<tr>
<td style="text-align: left;">Tipe<span class="math inline">\(_i\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Sentrifugal</td>
<td style="text-align: left;">Sentrifugal atau Torak</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(\eta_{\mathrm{is},i}\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">0.75</td>
<td style="text-align: left;">Efisiensi isentropik</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(\eta_{\mathrm{mech},i}\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">0.95</td>
<td style="text-align: left;">Efisiensi mekanis</td>
</tr>
<tr>
<td style="text-align: left;">Kecepatan<span class="math inline">\(_i\)</span></td>
<td style="text-align: left;">rpm</td>
<td style="text-align: left;">3000</td>
<td style="text-align: left;">Kecepatan putar (sentrifugal)</td>
</tr>
<tr>
<td style="text-align: left;">Clearance<span class="math inline">\(_i\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">0.05</td>
<td style="text-align: left;">Rasio clearance (torak)</td>
</tr>
</tbody>
</table>



##### Hasil

Setelah perhitungan berhasil, hasil berikut tersedia dalam laporan operasi unit dan pada tab Hasil di editor:

- Siklus: COP, beban evaporator, beban kondensor, daya poros total, laju alir molar refrigeran, tekanan antartahap.

- Per tahap: temperatur, tekanan, entalpi, dan entropi suction dan pelepasan; rasio tekanan; daya poros; indeks dan head politropik; efisiensi politropik; laju alir suction volumetrik; hasil penentuan ukuran yang spesifik untuk tipe kompresor (kecepatan spesifik atau efisiensi volumetrik dan perpindahan).

- Per economizer: fraksi uap flash, uap yang diinjeksikan, carryover cairan.

- Evaporator dan kondensor: LMTD, $h$ sisi refrigeran, $h$ sisi fluida, $U$ keseluruhan, tahanan fouling, luas perpindahan panas yang diperlukan, temperatur terminal.

#### Pendingin Udara 2 (*Air Cooler 2*) {#sec:aircooler2}

##### Ikhtisar. {#ikhtisar.}

**Pendingin Udara 2** (*Air Cooler 2*) memodelkan penukar panas berpendingin udara dengan draft paksa, tempat fluida proses (sisi panas) mengalir melalui tube horizontal dan udara ambien (sisi dingin) dipaksa mengalir melintasi bagian luar bundel tube oleh sebuah fan. Model ini merupakan penyederhanaan metode perhitungan shell-and-tube TEMA yang disesuaikan untuk pendinginan udara.

##### Topologi Aliran. {#topologi-aliran.}







| **Port**     | **Arah**            | **Deskripsi**                        |
|:-------------|:--------------------|:-------------------------------------|
| Fluid Inlet  | Masukan (material)  | Fluida proses panas                  |
| Power Inlet  | Masukan (energi)    | Daya poros fan (opsional)            |
| Fluid Outlet | Keluaran (material) | Fluida proses yang telah didinginkan |



Aliran sisi udara dihasilkan secara internal oleh model dari kondisi ambien yang ditentukan pengguna dan tidak terhubung langsung ke flowsheet.

##### Model Aliran Udara Fan. {#model-aliran-udara-fan.}

Laju alir udara volumetrik aktual sebanding dengan kecepatan fan relatif terhadap kondisi acuan:


<a id="eq:ac_fan"></a>

\[
\dot{V}_{\mathrm{air}} = \dot{V}_{\mathrm{ref}}
        \frac{N_{\mathrm{actual}}}{N_{\mathrm{ref}}}\tag{159}
\]


dengan $\dot{V}_{\mathrm{ref}}$ (m$^3$ s$^{-1}$) dan $N_{\mathrm{ref}}$ (rpm) adalah nilai acuan yang ditentukan pengguna.

##### Mode Perhitungan. {#mode-perhitungan.}

Tersedia tiga mode perhitungan:

1.  **Tentukan Suhu Keluar** (*Specify Outlet Temperature*): pengguna menetapkan temperatur keluaran fluida panas $T_{h,\mathrm{out}}$; model menghitung beban panas $Q$, temperatur keluaran udara $T_{c,\mathrm{out}}$, dan hasil kali $UA$.

2.  **Tentukan Geometri**: pengguna memberikan geometri bundel tube; model melakukan iterasi untuk mencari $T_{h,\mathrm{out}}$ dan $T_{c,\mathrm{out}}$ menggunakan metode Tinker yang disederhanakan  untuk perhitungan shell-and-tube.

3.  **Tentukan UA Keseluruhan** (*Specify Overall UA*): pengguna memberikan hasil kali $UA$ (W K$^{-1}$); model menerapkan metode $\varepsilon$-NTU untuk mencari temperatur keluaran dan $Q$.

##### Neraca Panas Keseluruhan. {#neraca-panas-keseluruhan.}

Semua mode menggunakan persamaan penukar panas yang mendasar:


<a id="eq:ac_UAFLMTD"></a>

\[
Q = U A F \,\Delta T_{\mathrm{lm}}\tag{160}
\]




<a id="eq:ac_enthalpy"></a>

\[
Q = -\dot{m}_h \bigl(h_{h,\mathrm{out}} - h_{h,\mathrm{in}}\bigr)
      =  \dot{m}_c \bigl(h_{c,\mathrm{out}} - h_{c,\mathrm{in}}\bigr)\tag{161}
\]


dengan $U$ (W m$^{-2}$ K$^{-1}$) adalah koefisien perpindahan panas keseluruhan, $A$ (m$^2$) adalah luas permukaan tube sisi luar, dan $F$ adalah faktor koreksi beda temperatur rata-rata logaritmik.

##### LMTD dan Faktor Koreksi. {#lmtd-dan-faktor-koreksi.}

Beda temperatur rata-rata logaritmik untuk aliran berlawanan arah adalah


<a id="eq:ac_lmtd"></a>

\[
\Delta T_{\mathrm{lm}} =
        \frac{(T_{h,\mathrm{in}}-T_{c,\mathrm{out}})
            - (T_{h,\mathrm{out}}-T_{c,\mathrm{in}})}
             {\ln\!\dfrac{T_{h,\mathrm{in}}-T_{c,\mathrm{out}}}
                         {T_{h,\mathrm{out}}-T_{c,\mathrm{in}}}}\tag{162}
\]


Faktor koreksi $F$ memperhitungkan geometri multi-lintasan (1 shell–2 lintasan tube) . Dengan mendefinisikan


<a id="eq:ac_RP"></a>

\[
R = \frac{T_{h,\mathrm{in}}-T_{h,\mathrm{out}}}
             {T_{c,\mathrm{out}}-T_{c,\mathrm{in}}}, \qquad
    P = \frac{T_{c,\mathrm{out}}-T_{c,\mathrm{in}}}
             {T_{h,\mathrm{in}}-T_{c,\mathrm{in}}}\tag{163}
\]


dan variabel bantu $S = \dfrac{(1-RP)/(1-P)-1}{(1-RP)/(1-P)-R}$, faktor koreksi untuk $R \neq 1$ adalah


<a id="eq:ac_F"></a>

\[
F = \frac{\sqrt{R^2+1}\ln\!\dfrac{1-S}{1-RS}}
             {(R-1)\ln\!\dfrac{2-S\!\left(R+1-\sqrt{R^2+1}\right)}
                              {2-S\!\left(R+1+\sqrt{R^2+1}\right)}}\tag{164}
\]


Jika $R = 1$, bentuk limit $F = \dfrac{S\sqrt{2}}{(1-S)\ln\!
\dfrac{2(1-S)+S\sqrt{2}}{2(1-S)-S\sqrt{2}}}$ diterapkan.

##### Perpindahan Panas Sisi Tube (Gnielinski / Petukhov). {#perpindahan-panas-sisi-tube-gnielinski-petukhov.}

Koefisien perpindahan panas internal $h_i$ (W m$^{-2}$ K$^{-1}$) dievaluasi dari korelasi Gnielinski–Petukhov :


<a id="eq:ac_hi"></a>

\[
h_i = \frac{k_h}{D_i}\,
          \frac{(f/8)(Re_t - 1000)\,Pr_t}
               {1 + 12.7\sqrt{f/8}\,(Pr_t^{2/3}-1)}\tag{165}
\]


Faktor gesekan Darcy sisi tube $f$ dihitung menggunakan pendekatan eksplisit ; untuk aliran laminar ($Re \le 3250$), $f = 64/Re$.

##### Penurunan Tekanan Sisi Tube. {#penurunan-tekanan-sisi-tube.}



<a id="eq:ac_dptube"></a>

\[
\Delta P_{\mathrm{tube}} = f\,\frac{L\,n_{\mathrm{pass}}}{D_i}
        \,\frac{\rho_h u_t^2}{2}\tag{166}
\]


dengan $u_t = \dot{m}_h / (\rho_h\,n_t\,\pi D_i^2/4)$ adalah kecepatan tube dan $n_t = N_{\mathrm{tubes}} / n_{\mathrm{pass}}$ adalah jumlah tube per lintasan.

##### Perpindahan Panas Sisi Udara (Holman). {#perpindahan-panas-sisi-udara-holman.}

Koefisien perpindahan panas eksternal (sisi udara) $h_e$ (W m$^{-2}$ K$^{-1}$) pada bundel tube dievaluasi dari korelasi Holman :


<a id="eq:ac_he"></a>

\[
\frac{h_e D_e}{k_c} = 0.287\,Re_e^{0.61}\,Pr_c^{1/3}\tag{167}
\]


dengan $Re_e = G_s D_e / \mu_c$ adalah bilangan Reynolds sisi shell dan $G_s = \dot{m}_c / S_{\mathrm{flow}}$ adalah fluks massa melalui luas aliran bebas minimum $S_{\mathrm{flow}}$.

##### Koefisien Perpindahan Panas Keseluruhan. {#koefisien-perpindahan-panas-keseluruhan.}

Koefisien perpindahan panas keseluruhan berdasarkan luas eksternal adalah


<a id="eq:ac_U"></a>

\[
\frac{1}{U} = \frac{D_e}{h_i D_i}
                + r_f \frac{D_e}{D_i}
                + \frac{D_e}{2k_t}\ln\frac{D_e}{D_i}
                + \frac{1}{h_e}\tag{168}
\]


dengan $r_f$ (m$^2$ K W$^{-1}$) adalah tahanan fouling sisi tube dan $k_t$ (W m$^{-1}$ K$^{-1}$) adalah konduktivitas termal dinding tube.

##### Luas Permukaan Eksternal. {#luas-permukaan-eksternal.}



<a id="eq:ac_area"></a>

\[
A = N_{\mathrm{tubes}}\,\pi D_e (L - 2D_e)\tag{169}
\]


##### Metode $\varepsilon$-NTU (Mode 3). {#metode-varepsilon-ntu-mode-3.}

Jika $UA$ ditentukan, temperatur keluaran dicari dari jumlah unit transfer $NTU = UA / (W \cdot c_p)$ dan parameter perubahan temperatur tanpa dimensi $P$:


<a id="eq:ac_ntu"></a>

\[
P = \frac{1 - \exp[(R-1)\,NTU]}{1 - R\exp[(R-1)\,NTU]}\tag{170}
\]


dengan $R = W_c c_{p,c}/(W_h c_{p,h})$ adalah rasio laju kapasitas panas. Temperatur keluaran diperbarui secara iteratif sampai beban panas $Q$ konvergen.

##### Parameter Model. {#parameter-model.}







| **Parameter** | **Simbol** | **Satuan** | **Bawaan** |
|:---|:---|:---|:---|
| Diameter dalam tube | $D_i$ | mm | 50 |
| Diameter luar tube | $D_e$ | mm | 60 |
| Panjang tube | $L$ | m | 5 |
| Pitch tube | $p_t$ | mm | 80 |
| Jumlah tube per shell | $N_{\mathrm{tubes}}$ | — | 160 |
| Lintasan per shell | $n_{\mathrm{pass}}$ | — | 1 |
| Tahanan fouling tube | $r_f$ | m$^2$ K W$^{-1}$ | 0 |
| Kekasaran dinding tube | $\varepsilon$ | mm | 0.045 |
| Konduktivitas termal tube | $k_t$ | W m$^{-1}$ K$^{-1}$ | 70 |
| Temperatur masukan udara | $T_{c,\mathrm{in}}$ | K | 298.15 |
| Tekanan udara | $P_c$ | Pa | 101 325 |
| Laju alir udara acuan | $\dot{V}_{\mathrm{ref}}$ | m$^3$ s$^{-1}$ | 1 |
| Kecepatan fan acuan | $N_{\mathrm{ref}}$ | rpm | 100 |
| Kecepatan fan aktual | $N_{\mathrm{actual}}$ | rpm | 100 |
| Penurunan tekanan sisi panas | $\Delta P_h$ | Pa | 0 |



##### Hasil yang Dilaporkan. {#hasil-yang-dilaporkan.}







| **Kuantitas**             | **Simbol**                 | **Satuan**   |
|:--------------------------|:---------------------------|:-------------|
| Beban panas               | $Q$                      | kW           |
| UA Keseluruhan            | $UA$                     | W K$^{-1}$ |
| Luas pertukaran           | $A$                      | m$^2$      |
| LMTD                      | $\Delta T_{\mathrm{lm}}$ | K            |
| Faktor koreksi LMTD       | $F$                      | —            |
| Temperatur keluaran udara | $T_{c,\mathrm{out}}$     | K            |
| Pertukaran panas maksimum | $Q_{\max}$               | kW           |
| Efisiensi penukar         | $Q/Q_{\max}$             | —            |



#### Evaporator Film Jatuh (*Falling Film Evaporator*) {#sec:fffe}

##### Ikhtisar. {#ikhtisar.-1}

**Evaporator Film Jatuh** (*Falling Film Evaporator*, FFE) memodelkan evaporator shell-and-tube vertikal, tempat cairan umpan didistribusikan di bagian atas tube pemanas dan turun sebagai film tipis di bawah pengaruh gravitasi dan aliran uap searah. Panas yang diberikan pada bagian luar tube menguapkan sebagian film; campuran uap–cairan yang dihasilkan dipisahkan di dasar calandria. Prosedur integrasi entalpi bertahap digunakan, sehingga model tidak bergantung pada korelasi perpindahan panas tertentu dan sebaliknya mengandalkan paket properti termodinamika untuk perhitungan kesetimbangan fasa dan entalpi.

##### Topologi Aliran. {#topologi-aliran.-1}







| **Port**            | **Arah**            | **Deskripsi**                  |
|:--------------------|:--------------------|:-------------------------------|
| Material Inlet      | Masukan (material)  | Umpan cair (atau sebagian uap) |
| Energy Inlet        | Masukan (energi)    | Beban pemanasan $Q$ (kW)     |
| Vapour Outlet       | Keluaran (material) | Produk uap yang diuapkan       |
| Concentrated Liquid | Keluaran (material) | Konsentrat cairan sisa         |



##### Mode Perhitungan. {#mode-perhitungan.-1}

1.  **Suhu Keluaran** (*Outlet Temperature*): pengguna menentukan temperatur keluar $T_{\mathrm{out}}$; model mengintegrasikan entalpi dalam $N_{\mathrm{steps}}$ inkremen temperatur yang sama dan melaporkan beban panas total.

2.  **Fraksi Uap Keluaran**: pengguna menentukan fraksi mol uap keluar $\psi_{\mathrm{out}}$; model mengintegrasikan dalam $N_{\mathrm{steps}}$ inkremen fraksi uap yang sama.

3.  **Aliran Energi** (*Energy Stream*): beban panas dibaca langsung dari aliran energi masukan yang terhubung; model maju dalam inkremen entalpi sampai beban yang ditentukan habis terpakai.

##### Integrasi Bertahap. {#integrasi-bertahap.}

Jalur penguapan dibagi menjadi $N_{\mathrm{steps}}$ interval. Pada setiap langkah $i$, aliran di-flash pada kondisi lokal $(T_i, P_i)$ atau $(P_i, H_i)$ menggunakan paket properti flowsheet. Panas yang ditambahkan pada langkah $i$ adalah


<a id="eq:ffe_dQ"></a>

\[
\delta Q_i = \dot{m}\,(h_i - h_{i-1})\tag{171}
\]


dan beban panas total adalah


<a id="eq:ffe_Q"></a>

\[
Q = \sum_{i=1}^{N_{\mathrm{steps}}} \delta Q_i
      = \dot{m}\,(h_{\mathrm{out}} - h_{\mathrm{in}})\tag{172}
\]


Tekanan menurun secara linear di sepanjang panjang tube:


<a id="eq:ffe_P"></a>

\[
P_i = P_{\mathrm{in}} - \frac{\Delta P_{\mathrm{tube}}}{N_{\mathrm{steps}}}\,i\tag{173}
\]


##### Pemisahan Fasa. {#pemisahan-fasa.}

Setelah integrasi, aliran keluaran dipisahkan pada fraksi massa uap keluar $\psi_v$:


<a id="eq:ffe_vapour"></a><a id="eq:ffe_liquid"></a>

\[
\begin{align}
    \dot{m}_{\mathrm{vapour}} &= \dot{m}\,\psi_v
    \tag{174}\\
    \dot{m}_{\mathrm{liquid}} &= \dot{m}\,(1 - \psi_v)
    \tag{175}
\end{align}
\]


##### Profil Penguapan (*Evaporation Profile*). {#profil-penguapan-evaporation-profile.}

Pada setiap langkah integrasi, model mencatat sebuah item profil yang berisi: temperatur, tekanan, panas kumulatif yang ditambahkan, kalor penguapan ($\Delta h_{\mathrm{vap}} = h_{\mathrm{vapour}} - h_{\mathrm{liquid}}$), serta fraksi fasa uap/cair, densitas, entalpi, kapasitas panas, dan konduktivitas termal. Profil ini dapat diekspor atau digunakan untuk perhitungan penentuan ukuran penukar yang rinci.

##### Parameter Model. {#parameter-model.-1}







| **Parameter** | **Simbol** | **Satuan** | **Bawaan** |
|:---|:---|:---|:---|
| Mode perhitungan | — | — | Fraksi Uap Keluaran |
| Temperatur keluaran | $T_{\mathrm{out}}$ | K | 300 |
| Fraksi uap keluaran | $\psi_{\mathrm{out}}$ | — | 0.3 |
| Jumlah langkah integrasi | $N_{\mathrm{steps}}$ | — | 10 |
| Penurunan tekanan tube | $\Delta P_{\mathrm{tube}}$ | Pa | 0 |



#### Mixer Energi (*Energy Mixer*) {#sec:emixer}

##### Ikhtisar. {#ikhtisar.-2}

**Mixer Energi** (*Energy Mixer*) menjumlahkan hingga enam aliran energi masukan menjadi satu aliran energi keluaran. Perhitungannya berupa neraca energi sederhana tanpa parameter yang dapat disesuaikan pengguna.

##### Topologi Aliran. {#topologi-aliran.-2}

Hingga 6 masukan energi; 1 keluaran energi.

##### Persamaan Pengatur. {#persamaan-pengatur.}



<a id="eq:emix"></a>

\[
\dot{E}_{\mathrm{out}} = \sum_{i=1}^{N} \dot{E}_i\tag{176}
\]


dengan $N \le 6$ adalah jumlah aliran masukan yang terhubung dan $\dot{E}_i$ (kW) adalah aliran energi dari setiap aliran.

#### Energy Splitter {#sec:esplitter}

##### Ikhtisar. {#ikhtisar.-3}

**Energy Splitter** membagi satu aliran energi masukan menjadi hingga tiga aliran energi keluaran.

##### Topologi Aliran. {#topologi-aliran.-3}

1 masukan energi; 1–3 keluaran energi.

##### Mode Perhitungan. {#mode-perhitungan.-2}

1.  **Rasio Pembagian** (*Split Ratios*): pengguna menentukan fraksi $r_1, r_2, r_3$ dengan batasan $\sum r_i = 1$. Setiap keluaran menerima


<a id="eq:esplit_ratio"></a>

\[
\dot{E}_i = r_i\,\dot{E}_{\mathrm{in}}\tag{177}
\]


2.  **Spesifikasi Aliran Energi**: pengguna menentukan aliran energi dari aliran keluaran pertama (dan secara opsional yang kedua); aliran sisanya ditentukan oleh neraca energi:


<a id="eq:esplit_spec"></a>

\[
\begin{align}
                  \dot{E}_1 &= \dot{E}_{1,\mathrm{spec}} \\
                  \dot{E}_2 &= \dot{E}_{2,\mathrm{spec}} \\
                  \dot{E}_3 &= \dot{E}_{\mathrm{in}}
                               - \dot{E}_{1,\mathrm{spec}}
                               - \dot{E}_{2,\mathrm{spec}}
                  \tag{178}
    \end{align}
\]


    Nilai yang ditentukan tidak boleh melebihi aliran energi masukan.

#### Sakelar Aliran Energi (*Energy Stream Switch*) {#sec:esswitch}

##### Ikhtisar. {#ikhtisar.-4}

**Sakelar Aliran Energi** (*Energy Stream Switch*) mengarahkan aliran energi masukan ke salah satu dari dua keluaran bergantung pada hasil ekspresi Boolean yang didefinisikan pengguna.

##### Topologi Aliran. {#topologi-aliran.-4}

1 masukan energi; 2 keluaran energi.

##### Logika Pengarahan. {#logika-pengarahan.}

Pengguna memberikan string ekspresi yang dievaluasi pada saat dijalankan. Variabel yang tersedia adalah:







| **Variabel** | **Arti**              | **Satuan** |
|:-------------|:----------------------|:-----------|
| `HF`         | Aliran energi masukan | kW         |



Aturan pengarahannya adalah:


<a id="eq:esswitch"></a>

\[
\dot{E}_{\mathrm{out\,1}} = \begin{cases}
        \dot{E}_{\mathrm{in}} & \text{if expression is TRUE} \\
        0 & \text{otherwise}
    \end{cases}
    \quad
    \dot{E}_{\mathrm{out\,2}} = \dot{E}_{\mathrm{in}} - \dot{E}_{\mathrm{out\,1}}\tag{179}
\]


Operator aritmetika dan perbandingan standar (`+`, `-`, `*`, `/`, `>`, `<`, `=`, `AND`, `OR`, `NOT`) dan semua fungsi dalam `System.Math` didukung dalam ekspresi.

#### Sakelar Aliran Material (*Material Stream Switch*) {#sec:msswitch}

##### Ikhtisar. {#ikhtisar.-5}

**Sakelar Aliran Material** (*Material Stream Switch*) mengarahkan aliran material masukan ke salah satu dari dua aliran material keluaran berdasarkan ekspresi Boolean yang didefinisikan pengguna dan dievaluasi terhadap properti aliran masukan.

##### Topologi Aliran. {#topologi-aliran.-5}

1 masukan material; 2 keluaran material.

##### Variabel yang Tersedia. {#variabel-yang-tersedia.}







| **Variabel** | **Arti**              | **Satuan SI**      |
|:-------------|:----------------------|:-------------------|
| `T`          | Temperatur            | K                  |
| `P`          | Tekanan               | Pa                 |
| `W`          | Laju alir massa       | kg s$^{-1}$      |
| `M`          | Laju alir molar       | mol s$^{-1}$     |
| `Q`          | Laju alir volumetrik  | m$^3$ s$^{-1}$ |
| `VF`         | Fraksi mol fasa uap   | —                  |
| `LF`         | Fraksi mol fasa cair  | —                  |
| `SF`         | Fraksi mol fasa padat | —                  |



##### Logika Pengarahan. {#logika-pengarahan.-1}



<a id="eq:msswitch"></a>

\[
\text{Outlet 1} \leftarrow \begin{cases}
        \text{inlet stream} & \text{if expression is TRUE} \\
        \text{zero flow}    & \text{otherwise}
    \end{cases}
    \quad
    \text{Outlet 2} \leftarrow \begin{cases}
        \text{zero flow}    & \text{if expression is TRUE} \\
        \text{inlet stream} & \text{otherwise}
    \end{cases}\tag{180}
\]


Semua properti aliran (komposisi, temperatur, tekanan, entalpi) disalin ke keluaran yang aktif. Keluaran yang tidak aktif diberi laju alir massa nol dengan komposisi dan kondisi yang sama seperti masukan.

##### Contoh Ekspresi. {#contoh-ekspresi.}

- `T > 373.15`: arahkan ke Keluaran 1 jika temperatur melebihi 100 $^\circ$C.

- `VF > 0.5 AND P < 500000`: arahkan ke Keluaran 1 jika aliran sebagian besar berupa uap pada tekanan di bawah 5 bar.

- `W > 1.0`: arahkan ke Keluaran 1 jika laju alir massa melebihi 1 kg s$^{-1}$.

#### Pemeta Aliran Material (*Material Stream Mapper*) {#sec:msmapper}

##### Ikhtisar. {#ikhtisar.-6}

**Pemeta Aliran Material** (*Material Stream Mapper*) menyalin aliran material masukan ke aliran keluaran dan secara opsional menimpa properti tertentu dan laju alir per senyawa. Fitur ini sangat berguna untuk:

- menghubungkan aliran yang menggunakan daftar senyawa yang berbeda (pemetaan senyawa);

- memaksakan temperatur, tekanan, laju alir, atau spesifikasi flash tertentu di hilir tanpa mengubah aliran di hulu;

- menskalakan jumlah masing-masing senyawa dengan fraksi tetap atau nilai absolut.

##### Topologi Aliran. {#topologi-aliran.-6}

1 masukan material (Aliran Sumber); 1 keluaran material (Aliran Tujuan).

##### Prosedur Perhitungan. {#prosedur-perhitungan.}

1.  Salin semua properti dari masukan ke keluaran: $\text{outlet} \leftarrow \text{inlet}$.

2.  Terapkan penimpaan properti opsional dalam urutan berikut:

    1.  Spesifikasi flash (T-P, P-H, dll.)

    2.  Penimpaan temperatur: $T_{\mathrm{out}} = T_{\mathrm{spec}}$

    3.  Penimpaan tekanan: $P_{\mathrm{out}} = P_{\mathrm{spec}}$

    4.  Penimpaan laju alir total (massa, molar, atau volumetrik)

3.  Terapkan penimpaan jumlah per senyawa untuk setiap senyawa $c$:


<a id="eq:msmap_comp"></a>

\[
\dot{m}_c^{\mathrm{out}} = \begin{cases}
                      \dot{m}_{c,\mathrm{spec}}  & \text{(Mass Flow mode)} \\
                      \dot{n}_{c,\mathrm{spec}} M_c & \text{(Molar Flow mode)} \\
                      \dot{m}_c^{\mathrm{in}} \times v_c/100 &
                                  \text{(Percentage of Source mode)}
                  \end{cases}\tag{181}
\]


    dengan $v_c$ adalah persentase yang ditentukan pengguna dan $M_c$ adalah massa molar senyawa $c$.

4.  Terapkan pemetaan senyawa: pindahkan laju alir massa senyawa $c_1$ ke senyawa $c_2$ dan nolkan $c_1$:


<a id="eq:msmap_remap"></a>

\[
\dot{m}_{c_2}^{\mathrm{out}} \mathrel{+}=
                      \dot{m}_{c_1}^{\mathrm{in}},
                  \qquad
                  \dot{m}_{c_1}^{\mathrm{out}} = 0\tag{182}
\]


Setelah semua penimpaan diterapkan, aliran keluaran ditandai untuk dihitung ulang agar paket properti termodinamika memperbarui keadaan kesetimbangan secara konsisten.

##### Opsi Penimpaan. {#opsi-penimpaan.}







| **Penimpaan** | **Deskripsi** |
|:---|:---|
| Spesifikasi flash | Mengubah tipe flash (mis. T-P, P-H, P-VF) |
| Temperatur | Menetapkan temperatur keluaran pada nilai tertentu |
| Tekanan | Menetapkan tekanan keluaran pada nilai tertentu |
| Laju alir | Menetapkan laju alir massa, molar, atau volumetrik total |
| Jumlah senyawa | Menetapkan laju alir massa, laju alir molar, atau persentase laju alir masukan per senyawa |
| Peta senyawa | Menamai ulang/menetapkan ulang senyawa melalui pemindahan laju alir massa |



#### Editor Properti Termodinamika (*Thermo Property Editor*) {#sec:thermopropedit}

##### Ikhtisar. {#ikhtisar.-7}

**Editor Properti Termodinamika** (*Thermo Property Editor*) adalah blok pass-through yang menyediakan antarmuka grafis untuk melihat dan mengubah parameter paket properti termodinamika (koefisien interaksi biner, parameter persamaan keadaan, parameter model aktivitas, dll.) yang terkait dengan sebuah aliran material di flowsheet.

##### Topologi Aliran. {#topologi-aliran.-7}

1 masukan material; 1 keluaran material.

##### Perhitungan. {#perhitungan.}

Aliran keluaran adalah salinan langsung aliran masukan ($\text{outlet} \leftarrow \text{inlet}$); tidak ada transformasi material yang dilakukan. Satu-satunya tujuan blok ini adalah menampilkan pengaturan paket properti untuk diedit secara interaktif tanpa mengharuskan pengguna membuka editor paket properti global.

##### Kasus Penggunaan Tipikal. {#kasus-penggunaan-tipikal.}

- Menyesuaikan parameter interaksi biner ($k_{ij}$) untuk bagian tertentu dari flowsheet tanpa mengubah paket properti global.

- Memeriksa parameter komponen murni (properti kritis, faktor asentrik, dll.) untuk senyawa pada aliran tertentu.

- Membandingkan prediksi paket properti dengan data eksperimen pada lokasi yang mudah di flowsheet.

#### Asumsi dan Keterbatasan (Operasi Unit Tambahan)

1.  **Pendingin Udara 2, asumsi udara murni**: fluida sisi dingin diperlakukan sebagai 100 % udara menggunakan paket properti Raoult. Udara lembap atau media pendingin alternatif tidak didukung.

2.  **Pendingin Udara 2, tanpa model sirip**: model saat ini menghitung luas permukaan eksternal tube polos (Persamaan [169](#eq:ac_area)) dan tidak memperhitungkan permukaan yang diperluas (sirip). Pengguna dengan tube bersirip harus menerapkan koreksi efisiensi sirip yang setara pada $A$ secara eksternal.

3.  **Pendingin Udara 2, koreksi aliran silang**: faktor koreksi $F$ diturunkan untuk susunan satu shell dan dua lintasan tube. Konfigurasi lain memerlukan penyesuaian $F$ secara manual.

4.  **Evaporator Film Jatuh, tanpa model temperatur dinding**: fluks panas didistribusikan secara seragam sepanjang tube (penurunan tekanan linear); efek dry-out atau nukleasi lokal tidak ditangkap.

5.  **Evaporator Film Jatuh, flash kesetimbangan pada setiap langkah**: model mengasumsikan kesetimbangan termodinamika pada setiap langkah integrasi, yang setara dengan mengasumsikan waktu tinggal yang tak terhingga panjangnya. Keterbatasan perpindahan massa tidak dimodelkan.

6.  **Sakelar aliran, evaluasi seketika**: ekspresi Boolean dievaluasi satu kali per iterasi solver menggunakan properti aliran saat ini. Tidak ada logika histeresis atau deadband yang bawaan; pengguna yang memerlukan histeresis harus mengimplementasikannya melalui skrip Python kustom.

7.  **Pemeta Aliran Material, tanpa neraca energi**: penimpaan properti (temperatur, tekanan, laju alir) diterapkan langsung tanpa memeriksa neraca energi atau massa keseluruhan di sekitar blok. Pengguna bertanggung jawab memastikan bahwa nilai yang ditimpa konsisten secara fisik.

8.  **Persyaratan Premium**: semua operasi unit tambahan memerlukan langganan DWSIM Premium Supporter yang aktif.

#### Reaktor Polimerisasi Radikal Bebas

##### Ikhtisar {#ikhtisar-18}

**Reaktor Polimerisasi** (*Polymerization Reactor*) memodelkan polimerisasi radikal bebas yang homogen dan isotermal dari satu atau dua monomer. Reaktor ini menyelesaikan neraca populasi keadaan tunak atau transien dengan *metode momen* dan melaporkan konversi monomer, massa molar rata-rata jumlah dan rata-rata berat ($M_n$, $M_w$), indeks polidispersitas (PDI), dan, untuk dua monomer, komposisi kopolimer. Satu bejana dapat dioperasikan dengan empat cara:

- **Continuous stirred tank (CSTR)**: reaktor tercampur sempurna yang diselesaikan pada keadaan tunak; komposisi ditetapkan pada kondisi keluaran.

- **Aliran sumbat / batch (PFR)**: neraca diintegrasikan sepanjang waktu tinggal; komposisi bergeser seiring monomer yang lebih reaktif menipis.

- **Semibatch**: muatan awal ditambah umpan terukur; pengumpanan monomer yang reaktif menjaga komposisi kopolimer tetap konstan.

- **Mode dinamis**: reaktor digerakkan oleh integrator dinamis DWSIM sebagai holdup tercampur sempurna, sehingga menghasilkan lintasan konversi dan massa molar yang transien.

Model kinetika mengikuti skema radikal bebas standar : dekomposisi inisiator, propagasi, terminasi melalui kombinasi dan disproporsionasi, serta transfer rantai ke monomer dan ke pelarut atau agen transfer rantai. Untuk dua monomer digunakan *model terminal* , dengan massa molar rata-rata yang diperoleh melalui metode konstanta laju pseudo-kinetik . Efek auto-akselerasi (gel)  tersedia sebagai pengurangan konstanta laju yang bergantung pada konversi secara opsional.

##### Topologi Aliran {#topologi-aliran-5}







| **Port** | **Arah** | **Deskripsi** |
|:---|:---|:---|
| Feed | Masukan (material) | Monomer, inisiator, pelarut / CTA opsional |
| Product | Keluaran (material) | Umpan yang tidak bereaksi ditambah polimer |
| Energy | Masukan (energi) | Beban panas (mode isotermal / temperatur keluaran) |



Monomer, inisiator, pelarut opsional, dan produk polimer diidentifikasi melalui nama senyawa yang dapat dikonfigurasi. Produk polimer adalah pseudokomponen tidak mudah menguap yang sudah ada di flowsheet (misalnya polimer PC-SAFT); massa molarnya ditetapkan pada $M_n$ hasil perhitungan. Korelasi kapasitas panas sebuah pseudokomponen disimpan per kmol pada massa molarnya, sehingga reaktor menskalakannya dengan faktor yang sama dengan massa molar: kapasitas panas spesifik polimer, dan bersamanya entalpi spesifiknya, tetap sama dengan kimianya berapa pun panjang rantainya. Jika monomer kedua ditetapkan, reaktor beralih ke model kopolimerisasi biner.

##### Skema Kinetika {#sec:poly_kinetics}

Setiap konstanta laju berbentuk Arrhenius $k = A\,\exp(-E/RT)$, dengan faktor pra-eksponensial $A$ dalam s$^{-1}$ (inisiator) atau L mol$^{-1}$ s$^{-1}$ (bimolekular) dan energi aktivasi $E$ dalam J mol$^{-1}$. Untuk satu monomer, langkah-langkah elementernya adalah



<a id="eq:poly_init"></a><a id="eq:poly_prop"></a><a id="eq:poly_term"></a><a id="eq:poly_transfer"></a>

\[
\begin{align}
    \text{Initiation:}    &\quad \ce{I ->[k_d] 2R^{.}}, \qquad
                                  \ce{R^{.} + M ->[k_i] P_1^{.}} \tag{183}\\
    \text{Propagation:}   &\quad \ce{P_n^{.} + M ->[k_p] P_{n+1}^{.}} \tag{184}\\
    \text{Termination:}   &\quad \ce{P_n^{.} + P_m^{.} ->[k_{tc}] D_{n+m}}, \quad
                                  \ce{P_n^{.} + P_m^{.} ->[k_{td}] D_n + D_m} \tag{185}\\
    \text{Transfer:}      &\quad \ce{P_n^{.} + M ->[k_{trM}] D_n + P_1^{.}}, \quad
                                  \ce{P_n^{.} + S ->[k_{trS}] D_n + P_1^{.}} \tag{186}
\end{align}
\]


dengan $I$ adalah inisiator, $M$ adalah monomer, $S$ adalah pelarut atau agen transfer rantai, $P_n^{.}$ adalah radikal hidup dengan panjang $n$, dan $D_n$ adalah rantai mati. Konstanta terminasi total adalah $k_t = k_{tc} + k_{td}$.

###### Populasi radikal

Konsentrasi radikal hidup diperoleh dari asumsi keadaan kuasi-tunak (waktu hidup radikal jauh lebih pendek daripada waktu reaktor), yang menghasilkan hasil klasik


<a id="eq:poly_mu0"></a>

\[
\mu_0 = \sqrt{\frac{f\,k_d\,[I]}{k_t}}\tag{187}
\]


dengan $f$ adalah efisiensi inisiator dan $\mu_0$ adalah konsentrasi radikal hidup total (momen hidup ke-nol).

##### CSTR Keadaan Tunak {#sec:poly_cstr}

Dalam reaktor tercampur sempurna dengan volume $V$ yang diumpankan pada laju volumetrik $Q$, waktu tinggalnya adalah $\theta = V/Q$. Inisiator terdekomposisi menurut orde pertama, sehingga keluarannya berbentuk tertutup,


<a id="eq:poly_initiator"></a>

\[
[I] = \frac{[I]_{\mathrm{in}}}{1 + k_d\,\theta}\tag{188}
\]


dan monomer, yang dikonsumsi oleh propagasi dan transfer ke monomer, mengikuti


<a id="eq:poly_monomer"></a>

\[
[M] = \frac{[M]_{\mathrm{in}}}{1 + \theta\,(k_p + k_{trM})\,\mu_0},
    \qquad
    X = 1 - \frac{[M]}{[M]_{\mathrm{in}}},
    \qquad
    R_p = k_p\,\mu_0\,[M]\tag{189}
\]


dengan $X$ adalah konversi dan $R_p$ adalah laju polimerisasi.

###### Metode momen

Dengan closure paling mungkin (eksak pada limit rantai panjang), momen hidup ditetapkan oleh probabilitas propagasi


<a id="eq:poly_alpha"></a>

\[
\alpha = \frac{k_p\,[M]}{k_p\,[M] + \Psi},
    \qquad
    \Psi = k_t\,\mu_0 + k_{trM}\,[M] + k_{trS}\,[S]\tag{190}
\]


dengan $\Psi$ adalah laju penghentian rantai total. Dua momen hidup pertama adalah


<a id="eq:poly_livemoments"></a>

\[
\mu_1 = \frac{\mu_0}{1-\alpha},
    \qquad
    \mu_2 = \frac{\mu_0\,(1+\alpha)}{(1-\alpha)^2}\tag{191}
\]


Rantai mati dihasilkan oleh terminasi dan transfer. Dengan menuliskan laju transfer sebagai $\tau = k_{trM}\,[M] + k_{trS}\,[S]$, suku sumber momen adalah


<a id="eq:poly_G0"></a><a id="eq:poly_G1"></a><a id="eq:poly_G2"></a>

\[
\begin{align}
    G_0 &= \tau\,\mu_0 + \left(k_{td} + \tfrac{1}{2}k_{tc}\right)\mu_0^2
    \tag{192}\\
    G_1 &= \tau\,\mu_1 + k_t\,\mu_0\,\mu_1
    \tag{193}\\
    G_2 &= \tau\,\mu_2 + k_t\,\mu_0\,\mu_2 + k_{tc}\,\mu_1^2
    \tag{194}
\end{align}
\]


Faktor $\tfrac{1}{2}k_{tc}$ pada $G_0$ menghitung satu rantai mati per kejadian kombinasi, sedangkan suku $k_{tc}\,\mu_1^2$ pada $G_2$ adalah konvolusi dua rantai yang berkombinasi. Dalam CSTR, rantai mati hanya dihasilkan dan terbawa keluar, sehingga setiap momen mati bersifat eksplisit,


<a id="eq:poly_deadmoments"></a>

\[
\lambda_k = \theta\,G_k\tag{195}
\]


dan massa molar rata-rata langsung diperoleh:


<a id="eq:poly_mnmw"></a>

\[
M_n = M_0\,\frac{\lambda_1}{\lambda_0},
    \qquad
    M_w = M_0\,\frac{\lambda_2}{\lambda_1},
    \qquad
    \mathrm{PDI} = \frac{\lambda_0\,\lambda_2}{\lambda_1^2}\tag{196}
\]


dengan $M_0$ adalah massa molar monomer. Pada limit rantai panjang, polidispersitas mencapai nilai teoretis $3/2$ untuk terminasi murni melalui kombinasi dan $2$ untuk terminasi murni melalui disproporsionasi ; transfer rantai memperlebarnya menuju $2$.

##### Kopolimerisasi Biner (Model Terminal) {#sec:poly_copolymer}

Dengan monomer kedua, reaktor menggunakan model terminal, yang reaktivitas rantai yang tumbuh hanya bergantung pada unit terminalnya. Propagasi dijelaskan oleh dua konstanta homo-propagasi $k_{p,11}$, $k_{p,22}$ dan dua rasio reaktivitas


<a id="eq:poly_ratios"></a>

\[
r_1 = \frac{k_{p,11}}{k_{p,12}},
    \qquad
    r_2 = \frac{k_{p,22}}{k_{p,21}}\tag{197}
\]


Fraksi radikal yang berakhir pada monomer 1 diperoleh dari keadaan tunak pada tipe radikal,


<a id="eq:poly_phi"></a>

\[
\phi_1 = \frac{k_{p,21}\,[M_1]}{k_{p,21}\,[M_1] + k_{p,12}\,[M_2]}\tag{198}
\]


dan komposisi kopolimer sesaat adalah persamaan Mayo-Lewis


<a id="eq:poly_mayolewis"></a>

\[
F_1 = \frac{r_1 f_1^2 + f_1 f_2}
               {r_1 f_1^2 + 2 f_1 f_2 + r_2 f_2^2}\tag{199}
\]


dengan $f_i = [M_i]/([M_1]+[M_2])$ adalah fraksi mol monomer dan $F_1$ adalah fraksi mol monomer 1 dalam kopolimer yang terbentuk. Reaktor memulihkan $F_1$ langsung dari laju konsumsi monomer, sehingga secara konstruksi identik dengan Persamaan [199](#eq:poly_mayolewis).

###### Massa molar dengan metode pseudo-kinetik

Massa molar rata-rata diperoleh dengan memperlakukan kopolimerisasi sebagai homopolimerisasi dengan konstanta laju pseudo-kinetik (rata-rata terhadap fraksi radikal) . Konstanta pseudo-propagasi adalah $\bar{k}_p = R_p/(\mu_0\,[M])$ dengan $[M] = [M_1]+[M_2]$, konstanta rata-rata transfer-ke-monomer adalah $\bar{k}_{trM} = \phi_1 k_{trM,1} + \phi_2 k_{trM,2}$, dan massa unit ulang rata-rata adalah


<a id="eq:poly_mbar"></a>

\[
\bar{M} = F_1\,M_{0,1} + (1 - F_1)\,M_{0,2}\tag{200}
\]


Persamaan [190](#eq:poly_alpha)–[196](#eq:poly_mnmw) kemudian berlaku dengan $k_p \to \bar{k}_p$, $M_0 \to \bar{M}$, dan suku transfer yang dibangun dari konstanta rata-rata. Rasio reaktivitas tidak berubah oleh transfer rantai maupun efek gel, sehingga komposisi dan massa molar tidak saling terkait: komposisi selalu mengikuti Persamaan [199](#eq:poly_mayolewis), sementara transfer dan efek gel hanya bekerja pada panjang rantai.

##### Efek Gel (Trommsdorff) {#sec:poly_gel}

Pada konversi tinggi, medium mengental dan terminasi rantai menjadi dikendalikan difusi, yang menyebabkan auto-akselerasi . Hal ini diwakili oleh faktor pengali $g(X) \in (0,1]$ pada konstanta terminasi, dan secara opsional pada konstanta propagasi di dekat vitrifikasi (efek kaca), dengan bentuk polinomial-eksponensial empiris


<a id="eq:poly_gel"></a>

\[
g(X) = \exp\!\left[-\left(c_1 X + c_2 X^2 + c_3 X^3\right)\right]\tag{201}
\]


sehingga $k_t(X) = k_{t,0}\,g_t(X)$ dan $k_p(X) = k_{p,0}\,g_p(X)$. Karena faktor-faktor ini bergantung pada konversi, yang bergantung padanya, keduanya diselesaikan dengan iterasi titik tetap di sekitar neraca reaktor; dengan model bawaan yang dinonaktifkan ($g \equiv 1$) kinetikanya tidak berubah. $k_t$ yang lebih rendah meningkatkan konversi sekaligus massa molar, sehingga mereproduksi auto-akselerasi yang teramati.

##### Operasi Aliran Sumbat dan Batch {#sec:poly_pfr}

Reaktor aliran sumbat (setara dengan reaktor batch, dengan waktu tinggal dibaca sebagai waktu reaksi) tidak tercampur sempurna pada arah aliran, sehingga komposisi *bergeser* seiring konversi meningkat. Neraca monomer, inisiator, momen rantai mati, dan monomer yang terinkorporasi diintegrasikan sepanjang waktu tinggal dengan metode Runge-Kutta orde empat, dengan kinetika sesaat dari Bagian [CSTR Keadaan Tunak](#sec:poly_cstr) dan [Kopolimerisasi Biner (Model Terminal)](#sec:poly_copolymer) yang dievaluasi pada setiap titik. Reaktor melaporkan komposisi *sesaat* (nilai Mayo-Lewis pada rasio monomer lokal, yang bergerak di sepanjang reaktor) dan komposisi *kumulatif* (rata-rata atas seluruh polimer yang terbentuk),


<a id="eq:poly_cumcomp"></a>

\[
F_1^{\mathrm{cum}} = \frac{\Psi_1}{\Psi_1 + \Psi_2}\tag{202}
\]


dengan $\Psi_i$ adalah total mol monomer $i$ yang terinkorporasi ke dalam rantai. Untuk umpan nonazeotropik, keduanya menyimpang seiring monomer yang lebih reaktif menipis; pada komposisi azeotropik ($F_1 = f_1$) tidak ada pergeseran. Polidispersitas kumulatif melebar melampaui limit kombinasi sesaat sebesar $3/2$ karena batch mengakumulasi rantai yang terbentuk pada kondisi yang berubah.

##### Operasi Semibatch dan Pengendalian Komposisi {#sec:poly_semibatch}

Dalam reaktor semibatch, holdup bertambah seiring umpan ditambahkan, sehingga neraca dituliskan pada jumlah total (mol, volume) dan bukan konsentrasi, lalu diintegrasikan terhadap waktu. Kebijakan pengumpanan berupa muatan awal ditambah laju umpan molar dan volumetrik konstan selama jendela pengumpanan. Memasukkan monomer yang lebih reaktif secara terukur selama proses menjaga rasio monomer di reaktor, dan dengan demikian komposisi kopolimer sesaat, kira-kira konstan. Itulah rute industri untuk memperoleh kopolimer yang seragam. Pada limit monomer *kekurangan* (fluks radikal tinggi dan umpan lambat), monomer bereaksi secepat diumpankan, sehingga komposisi kopolimer sama dengan komposisi *umpan* dan bukan nilai Mayo-Lewis dari rasio tersebut, dan pergeseran ditekan.

##### Mode Dinamis {#sec:poly_dynamic}

Jika flowsheet diselesaikan dalam mode dinamis, integrator DWSIM memajukan reaktor sebagai holdup tercampur sempurna: pada setiap langkah integrasi, umpan masukan ditambahkan ke holdup, reaksi diintegrasikan sepanjang langkah tersebut, dan konversi, massa molar rata-rata, serta komposisi diperbarui dari keadaan yang terakumulasi. Pengisian bejana lalu pemutusan umpan mereproduksi lintasan batch; pemasukan umpan secara terukur mereproduksi lintasan semibatch. Langkah tersebut disubintegrasikan secara internal, sehingga langkah integrasi yang kasar tetap akurat. Operasi bersifat isotermal.

##### Neraca Energi {#sec:poly_energy}

Panas yang dilepaskan oleh polimerisasi sebanding dengan monomer yang terkonversi,


<a id="eq:poly_qgen"></a>

\[
\dot{Q}_{\mathrm{gen}} = \dot{n}_{\mathrm{conv}}\,(-\Delta H_p)\tag{203}
\]


dengan $\dot{n}_{\mathrm{conv}}$ adalah laju molar monomer yang ditambahkan ke rantai (kedua monomer dalam mode kopolimer) dan $\Delta H_p < 0$ adalah kalor polimerisasi per mol monomer. Pada operasi isotermal atau temperatur keluaran, beban panas menjaga reaktor pada temperatur yang ditetapkan, $\dot{Q} = \dot{m}\,c_p\,(T_r - T_{\mathrm{in}}) - \dot{Q}_{\mathrm{gen}}$ (negatif jika panas dibuang, kasus yang lazim untuk polimerisasi eksotermik). Pada operasi adiabatik, tidak ada panas yang dibuang dan kenaikan temperatur serta konversi saling terkait melalui Persamaan [203](#eq:poly_qgen) dan konstanta Arrhenius; keduanya diselesaikan bersama sampai titik tetap.

###### Neraca massa

Polimer yang terbentuk membawa massa monomer yang bereaksi, yang diambil pada massa molar senyawa monomer, ditambah massa inisiator yang dikonsumsi, yang fragmennya menjadi gugus ujung rantai. Polimer yang sudah ada di umpan mempertahankan massanya dan keluar sebagai mol senyawa yang sama pada $M_n$ yang baru. Dengan demikian laju alir massa produk sama dengan laju alir massa umpan, dan monomer yang tidak bereaksi pada produk sesuai dengan konversi yang dilaporkan.

##### Emisi Distribusi Massa Molar {#sec:poly_mwd}

Secara bawaan, polimer meninggalkan reaktor sebagai satu senyawa gabungan yang massa molarnya ditetapkan pada $M_n$. Secara opsional, reaktor mengeluarkan distribusi massa molar yang nyata: distribusi Schulz-Zimm atau lognormal yang mereproduksi $M_n$ dan $M_w$ hasil perhitungan didiskretisasi menjadi sekumpulan potongan pseudokomponen yang berbagi parameter polimer dasar, dan massa yang bereaksi didistribusikan pada potongan-potongan tersebut sehingga massa total dan massa molar rata-rata jumlah tetap terjaga. Kumpulan potongan yang tidak mudah menguap memungkinkan paket properti hilir menyelesaikan devolatilisasi (pelucutan monomer residu sementara polimer tetap berada dalam cairan). Setiap potongan adalah klon polimer dasar pada massa molarnya sendiri, dengan korelasi kapasitas panasnya diskalakan dengan cara yang sama, sehingga semua potongan berbagi kapasitas panas spesifik polimer dasar.

##### Parameter Model {#sec:poly_parameters}

###### Konfigurasi







| **Parameter**       | **Simbol**     | **Satuan SI**  |
|:--------------------|:---------------|:---------------|
| Volume reaktor      | $V$          | m$^3$        |
| Temperatur operasi  | $T_r$        | K              |
| Kalor polimerisasi  | $\Delta H_p$ | J mol$^{-1}$ |
| Efisiensi inisiator | $f$          | –              |



###### Konstanta laju Arrhenius

Setiap konstanta dimasukkan sebagai faktor pra-eksponensial $A$ dan energi aktivasi $E$: dekomposisi inisiator ($k_d$), propagasi ($k_p$), terminasi melalui kombinasi ($k_{tc}$) dan disproporsionasi ($k_{td}$), transfer ke monomer ($k_{trM}$), dan transfer ke pelarut ($k_{trS}$). Dalam mode kopolimer, monomer kedua menambahkan konstanta propagasinya $k_{p,22}$, konstanta transfer-ke-monomernya, massa molarnya, dan dua rasio reaktivitas $r_1$, $r_2$. Preset stirena/AIBN (homopolimer) dan preset stirena/metil metakrilat (kopolimer) disediakan sebagai titik awal dan harus diganti dengan data untuk sistem yang diminati.

###### Efek gel dan distribusi

Model gel dinonaktifkan secara bawaan. Jika diaktifkan, koefisien terminasi $c_1$, $c_2$, $c_3$ (dan secara opsional koefisien propagasi) pada Persamaan [201](#eq:poly_gel) diberikan oleh pengguna. Emisi distribusi dikendalikan oleh jumlah potongan dan bentuk distribusi.

##### Asumsi dan Keterbatasan

1.  **Medium homogen dan isotermal**: isi reaktor adalah satu fasa yang tercampur sempurna (CSTR, semibatch, dinamis) atau aliran sumbat (PFR), pada temperatur seragam. Polimerisasi emulsi, suspensi, dan presipitasi tidak diwakili.

2.  **Radikal keadaan kuasi-tunak**: populasi radikal hidup mengikuti Persamaan [187](#eq:poly_mu0); waktu hidup radikal diasumsikan jauh lebih pendek daripada waktu reaktor atau waktu langkah.

3.  **Closure rantai panjang / paling mungkin**: momen radikal hidup ditutup dengan distribusi paling mungkin, yang eksak pada limit rantai panjang.

4.  **Model kopolimerisasi terminal**: reaktivitas hanya bergantung pada unit terminal; efek unit penultimat tidak disertakan. Massa molar menggunakan perata-rataan pseudo-kinetik, dan transfer ke monomer dianggap tidak bergantung pada monomer mana yang diabstraksi.

5.  **Densitas konstan**: laju alir volumetrik (dan, pada semibatch, volume holdup) bersifat aditif terhadap umpan; perubahan volume akibat reaksi diabaikan.

6.  **Efek gel empiris**: faktor gel dan kaca merupakan korelasi empiris terhadap konversi (Persamaan [201](#eq:poly_gel)); koefisiennya spesifik untuk sistem dan harus dicocokkan dengan data.

##### Prosedur Penyelesaian Numerik

1.  Baca kondisi umpan serta laju alir molar monomer, inisiator, dan pelarut opsional; bentuk konsentrasi masukan dan waktu tinggal $\theta = V/Q$.

2.  Tentukan temperatur reaksi $T_r$ dari mode operasi (isotermal, temperatur keluaran, atau adiabatik); untuk operasi adiabatik, iterasikan $T_r$ dan konversi sampai titik tetap melalui neraca energi.

3.  Selesaikan kinetika pada $T_r$:

    1.  *CSTR:* neraca bentuk tertutup (Persamaan [188](#eq:poly_initiator)–[195](#eq:poly_deadmoments)), dengan titik tetap luar untuk faktor gel dan, dalam mode kopolimer, iterasi dalam untuk neraca monomer yang berpasangan.

    2.  *PFR / batch:* integrasikan neraca sepanjang waktu tinggal dengan Runge-Kutta.

    3.  *Semibatch / dinamis:* integrasikan neraca jumlah total terhadap waktu, dengan menambahkan umpan pada setiap langkah.

4.  Bentuk $M_n$, $M_w$, PDI (Persamaan [196](#eq:poly_mnmw)) dan, dalam mode kopolimer, komposisi (Persamaan [199](#eq:poly_mayolewis) atau [202](#eq:poly_cumcomp)).

5.  Terapkan neraca energi (Persamaan [203](#eq:poly_qgen)) dan tetapkan beban panas.

6.  Tuliskan keluaran: monomer dan inisiator yang tidak bereaksi, ditambah polimer (monomer yang bereaksi dan inisiator yang dikonsumsi, serta polimer umpan apa pun pada massanya sendiri) sebagai senyawa gabungan pada $M_n$ atau sebagai distribusi yang dikeluarkan.

##### Alur Kerja Penggunaan Tipikal

1.  Tambahkan produk polimer sebagai senyawa tidak mudah menguap ke flowsheet (misalnya polimer PC-SAFT), lalu tambahkan monomer dan inisiator.

2.  Letakkan blok *Reaktor Polimerisasi* (*Polymerization Reactor*) dan hubungkan aliran umpan, produk, dan (untuk operasi isotermal atau temperatur keluaran) aliran energi.

3.  Pada editor, pilih model aliran (CSTR, PFR/batch) dan mode operasi (isotermal, adiabatik, temperatur keluaran). Tetapkan senyawa monomer, inisiator, pelarut opsional, dan produk polimer; untuk kopolimer, tetapkan juga monomer kedua dan rasio reaktivitas.

4.  Muat preset atau masukkan konstanta Arrhenius, efisiensi inisiator, kalor polimerisasi, dan (secara opsional) koefisien gel.

5.  Untuk mengeluarkan distribusi massa molar, atur jumlah potongan dan bentuknya, buat potongan tersebut, lalu aktifkan emisi distribusi.

6.  Jalankan simulasi dan baca konversi, $M_n$, $M_w$, PDI, dan komposisi kopolimer pada tab **Hasil** (*Results*). Untuk kajian transien, konfigurasikan jadwal dinamis dan pantau konversi dan massa molar terhadap waktu.

##### Contoh Terselesaikan

Polimerisasi stirena massal yang diinisiasi oleh AIBN pada 60 °C dalam CSTR dengan waktu tinggal satu jam dan inisiator 0.02 mol L$^{-1}$ menghasilkan konversi beberapa persen, massa molar rata-rata jumlah pada orde $10^5$ g mol$^{-1}$, dan polidispersitas mendekati limit kombinasi sebesar $1.5$, yang sedikit melebar akibat transfer ke monomer. Jika stirena diganti dengan umpan stirena/metil metakrilat dan rasio reaktivitas ditetapkan $r_1 = 0.52$, $r_2 = 0.46$, dihasilkan kopolimer yang hampir berselang-seling (kedua rasio di bawah satu): untuk umpan ekuimolar, komposisi sesaatnya mendekati $0.5$, dan umpan yang sama yang dijalankan sebagai batch sampai konversi tinggi menunjukkan fraksi stirena bergeser turun karena monomer yang lebih cepat menipis, sedangkan umpan semibatch yang kekurangan monomer pada rasio target menjaga komposisi tetap konstan.

#### Depresurisasi Bejana (Blowdown) (*Vessel Depressurization*) {#sec:vessel_depressurization}

##### Ikhtisar {#ikhtisar-19}

Alat **Depresurisasi Bejana** (*Vessel Depressurization*) (menu Dinamika, baik pada antarmuka klasik maupun lintas platform) menghitung riwayat tekanan, temperatur, laju alir yang dilepaskan, dan temperatur dinding sebuah bejana yang di-blowdown melalui orifis pembatas atau katup blowdown, atau yang terpapar kebakaran kolam (pool fire) sementara bejana tersebut melepaskan tekanan. Alat ini menjawab pertanyaan yang diajukan oleh sebuah kajian depresurisasi dalam arti API Standard 521 : berapa lama bejana mencapai tekanan target, berapa temperatur fluida dan logam terendah (pemeriksaan temperatur logam desain minimum), berapa laju pelepasan yang dikenakan oleh kebakaran, dan seberapa panas logam yang tidak terbasahi.

Alat ini mengambil sebuah aliran material dari flowsheet sebagai sumbernya, yang menyediakan komposisi dan paket properti (pada antarmuka klasik, alat ini juga dapat dipasang pada aliran melalui Utilitas, Tambah Utilitas (*Utilities, Add Utility*)). Semua yang lain dimasukkan pada utilitas itu sendiri: tekanan dan temperatur awal, level cairan awal, orientasi dan dimensi bejana, tipe head, ketebalan dan material dinding, ketinggian nosel keluaran, diameter lubang orifis dan koefisien pelepasan (atau $C_v$ katup), tekanan balik, waktu pembukaan katup, kasus panas (adiabatik, kebakaran, atau isotermal), temperatur ambien, parameter kebakaran API 521, langkah waktu, dan durasi. Hasilnya berupa ringkasan (waktu sampai tekanan henti, laju alir puncak, massa yang dilepaskan, temperatur fluida dan dinding minimum, temperatur dinding kering maksimum), tiga plot (tekanan, temperatur, laju alir yang dilepaskan), dan deret waktu lengkap, yang dapat diekspor.

Utilitas ini menjalankan model bejana dan katup dinamis yang sama dengan yang digunakan flowsheet dinamis; utilitas membangun flowsheet privat dengan sebuah bejana, katup blowdown, dan sink, lalu mengintegrasikannya dengan integrator standar. Oleh karena itu, properti dinamis yang dijelaskan di bawah juga tersedia pada blok Bejana dalam simulasi dinamis.

##### Isi bejana

Bejana adalah volume kaku $V$ yang menampung massa $m$ fluida pada temperatur seragam $T$ dan tekanan $P$. Selama langkah waktu $\Delta t$, isinya berubah oleh aliran masuk dan keluar,


\[
m_{1} = m_{0} + \sum_{\text{in}} \dot{m}_{i}\,\Delta t
              - \sum_{\text{out}} \dot{m}_{o}\,\Delta t ,
\]


dan, dengan properti **Neraca Energi Rigorus (UV)** (*Rigorous Energy Balance (UV)*) diaktifkan, energi dalam berubah oleh entalpi yang dibawa masuk dan keluar serta oleh panas yang diterima melalui dinding,


<a id="eq:blowdown_uv"></a>

\[
U_{1} = m_{0}\,h_{0} - P_{0}\,V
            + \sum_{\text{in}} \dot{m}_{i} h_{i}\,\Delta t
            - \sum_{\text{out}} \dot{m}_{o} h_{o}\,\Delta t
            + Q\,\Delta t .\tag{204}
\]


Keadaan yang baru adalah solusi flash volume-energi dalam: temperatur dan tekanan tempat campuran bermassa $m_{1}$ menempati tepat $V$ dengan energi dalam $U_{1}$. Flash diselesaikan sebagai pencarian temperatur luar yang ditutup oleh flash volume-temperatur untuk tekanan, sehingga isi bejana selalu berada pada permukaan tekanan-volume-temperatur-energi milik paket properti itu sendiri. Dengan demikian gas yang berekspansi melalui orifis mendingin sepanjang isentrop yang dikoreksi untuk panas yang diterimanya, cairan yang mendidih mendingin sepanjang kurva gelembungnya, dan kebakaran memanaskan isi bejana serta menaikkan tekanannya. Jika neraca energi dinonaktifkan, perilaku lama dipertahankan: isi bejana di-flash pada temperatur konstan, yaitu kasus isotermal.

Dua detail flash volume penting untuk sebuah blowdown. Senyawa murni (atau campuran dengan lebih dari 99.9 % satu senyawa, yang menjadi keadaan inventori CO$_2$ atau uap air yang telah dilucuti) tidak memiliki jendela tekanan dua fasa: pada temperatur tertentu senyawa itu berupa cairan di atas tekanan uapnya, uap di bawahnya, dan pembagian apa pun tepat pada tekanan itu. Flash volume-temperatur menangani kasus tersebut dengan tekanan gelembung dari paket dan aturan tuas antara volume cairan jenuh dan uap jenuh. Cairan terkompresi mengambil volume jenuhnya dari korelasi densitas cairan pada paket dan kompresinya dari persamaan keadaan, sehingga tekanan, volume, dan energi dalam berasal dari satu permukaan yang konsisten; koreksi tekanan pada korelasi densitas terlalu kaku di dekat titik kritis, dan jika digunakan sendiri akan membuat bejana yang penuh cairan kehilangan sebagian besar tekanannya pada langkah pertama. Di atas lokus kritis campuran, tempat tidak ada titik gelembung, fasa padat mengambil volumenya dari persamaan keadaan.

Properti **Tekanan Minimum** (*Minimum Pressure*) merupakan batas bawah: bejana yang diventilasi ke atmosfer, atau yang dilengkapi vacuum breaker, tetap pada tekanan itu dan mempertahankan level cairannya setelah blowdown selesai.

##### Keluaran

Level cairan diperoleh dari volume cairan hasil flash dan geometri bejana (silinder vertikal atau horizontal dengan head yang dipilih). Keluaran gas membawa uap selama level berada di bawah nosel dan membawa cairan setelah level mencapainya, dengan campuran berbobot massa pada pita transisi yang pendek sehingga integrasi tidak pernah melihat lompatan. Dengan nosel di atas (bawaan), bejana yang penuh cairan di-blowdown sebagai cairan sampai ruang gas terbentuk; dengan nosel pada ketinggian tengah, pipa yang di-blowdown melalui lubang di ujungnya melewatkan cairan sampai level turun di bawah lubang; nosel di bawah bagian atas dianggap sebagai lubang yang membentang sepanjang diameternya sendiri, sehingga keluaran melewatkan campuran selama level berada di dalamnya. Dengan opsi **Keluaran Gas Homogen** (*Gas Outlet Homogeneous*), keluaran mengambil isi bejana pada kualitas curahnya selama kedua fasa ada, yaitu aliran dua fasa homogen pada pipa yang di-blowdown melalui lubang di ujungnya, tempat aliran menyapu cairan ke lubang. Keluaran cairan adalah bayangan cerminnya: keluaran ini membawa cairan selama level berada di atas nosel dan gas setelah level turun di bawahnya, yaitu kasus gas blow-by yang harus diperiksa untuk sistem tekanan rendah di hilir. Fraksi gas pada keluaran cairan dan fraksi cairan pada keluaran gas dilaporkan sebagai properti hanya-baca.

##### Orifis blowdown

Katup blowdown adalah blok Katup dalam mode $K_v$ dengan opsi **Gunakan Aliran Orifis** (*Use Orifice Flow*), yang diberikan oleh diameter lubangnya $d$ dan koefisien pelepasan $C_d$. Laju alir massa adalah laju alir nosel kesetimbangan homogen pada isentrop milik paket properti itu sendiri. Fluida berekspansi dari keadaan bejana $(h_{0}, s_{0})$ ke tekanan throat $P_{t}$ sepanjang isentrop, dan fluks massanya adalah


<a id="eq:blowdown_hem"></a>

\[
G(P_{t}) = \frac{\sqrt{2\,\left[h_{0} - h(P_{t}, s_{0})\right]}}
                    {v(P_{t}, s_{0})} ,
    \qquad
    \dot{m} = C_d\,\frac{\pi d^{2}}{4}\,\max_{P_{2} \le P_{t} \le P_{1}} G(P_{t}) ,\tag{205}
\]


dengan $v$ adalah volume spesifik campuran (yang mungkin dua fasa) pada throat. Fluks naik seiring tekanan throat turun sampai campuran mencapai kecepatan suaranya sendiri; aliran tersedak di titik itu dan tidak lagi merespons tekanan balik. Untuk gas ideal, ini direduksi menjadi rumus nosel dalam buku teks dengan rasio tekanan kritis $(2/(k+1))^{k/(k-1)}$. Untuk fluida superkritis yang rapat atau cairan yang mengalami flash, titik tersedak berada jauh di atas rasio gas ideal, yaitu kasus yang harus dijadikan dasar penentuan ukuran katup blowdown atau kebocoran pada jalur bertekanan tinggi . Tekanan throat dicari dengan metode golden-section atas logaritma tekanan, atau dengan hill climb singkat dari throat pada langkah waktu sebelumnya, dan dilaporkan oleh katup. Jika flash isentropik tidak dapat diikuti, bentuk tertutup digunakan sebagai cadangan: nosel gas ideal untuk gas dan $C_d A \sqrt{2 \rho \Delta P}$ untuk cairan. Pembukaan katup dapat dinaikkan secara linear selama waktu tertentu, yang menskalakan luas bukaan.

Katup yang diberikan oleh koefisien alirannya menggunakan bentuk penentuan ukuran ISA/IEC 60534 dari blok Katup, dengan efek tersedak untuk gas dan bentuk dua fasa untuk masukan campuran.

##### Dinding dan perpindahan panas

Dengan properti **Dinding Terbagi (Basah/Kering)** (*Split Wall (Wetted/Dry)*) diaktifkan, dinding terdiri atas dua segmen logam, yang satu dibasahi cairan dan yang lain bersentuhan dengan uap, dengan luas yang mengikuti level cairan. Setiap segmen adalah lempeng konduksi satu dimensi melintasi ketebalan dinding, didiskretisasi menjadi tiga sampai dua belas simpul dan diintegrasikan secara implisit (backward Euler dengan penyelesaian tridiagonal), sehingga dinding tipis tidak memerlukan langkah waktu yang lebih kecil daripada bejana itu sendiri. Simpul dalam bertukar panas dengan fluida melalui koefisien film dari fasa yang disentuhnya, simpul luar dengan lingkungan melalui koefisien eksternal dan menerima fluks surya atau kebakaran apa pun. Temperatur permukaan dalam adalah yang dilaporkan dan dilacak sebagai temperatur dinding basah dan kering minimum, yang diperhatikan oleh termokopel atau pemeriksaan temperatur logam desain minimum; simpul terpanas pada segmen kering adalah temperatur dinding kering maksimum pada kasus kebakaran.

Bejana yang diam tidak memiliki konveksi paksa, sehingga koefisien film adalah koefisien konveksi alami turbulen pada dinding,


<a id="eq:blowdown_natconv"></a>

\[
\mathrm{Nu} = 0.13\,(\mathrm{Gr}\,\mathrm{Pr})^{1/3}
    \quad \Rightarrow \quad
    h = 0.13\,k\left(\frac{g\,\beta\,|T_{w} - T|\,\rho^{2}}{\mu^{2}}\,\mathrm{Pr}\right)^{1/3} ,\tag{206}
\]


dengan skala panjang saling meniadakan . Propertinya adalah properti cairan untuk segmen basah dan properti uap untuk segmen kering, dievaluasi pada tekanan bejana, sehingga koefisien pada sisi gas turun bersama densitas seiring bejana mengosong. Batas bawah 50 dan 5 W/(m$^2$K) mencegah pertukaran panas berhenti sama sekali. **Faktor Perpindahan Panas Internal** (*Internal Heat Transfer Factor*) mengalikan kedua koefisien; faktor ini menjadi tuas untuk kajian sensitivitas, dan validasi di bawah menunjukkan pengaruh faktor 0.5 sampai 0.7 pada blowdown dingin. Jika profil termal bejana ditetapkan ke koefisien keseluruhan yang ditentukan pengguna, nilai itu digunakan untuk kedua segmen sebagai gantinya.

Pada kasus kebakaran, panas yang diserap cairan mengikuti API 521 ,


<a id="eq:blowdown_fire"></a>

\[
Q_{\text{fire}} = C\,F\,A_{w}^{0.82} ,\tag{207}
\]


dengan $C = 43\,200$ W/m$^{1.64}$ jika ada drainase yang memadai dan pemadaman kebakaran yang cepat dan $70\,900$ jika tidak, $F$ adalah faktor lingkungan, dan $A_{w}$ adalah luas basah dalam jarak 7.6 m dari permukaan tanah, dihitung dari **Elevasi Dasar Bejana** (*Vessel Bottom Elevation*). Logam basah tetap pada temperatur cairan, seperti diasumsikan API 521 untuk dinding yang didukung cairan mendidih. Dinding kering menerima **Fluks Panas Dinding Kering Kebakaran** (*Fire Dry Wall Heat Flux*) yang diberikan pengguna pada muka luarnya dan meneruskan panas ke uap melalui lempeng konduksi, sehingga uap menjadi superheated dan temperatur logam yang tidak terbasahi dilacak.

##### Integrasi

Bejana diintegrasikan dengan langkah eksplisit orde pertama dengan panjang yang dipilih; flash dan dinding diselesaikan secara implisit di dalam langkah. Langkah 0.5 sampai 1 s memadai untuk blowdown gas selama beberapa menit; bejana yang penuh cairan, yang tekanannya turun megapascal per kilogram yang dilepaskan, memerlukan 0.1 sampai 0.2 s sampai ruang gas terbentuk. Proses berhenti pada durasi yang ditentukan atau ketika tekanan henti tercapai, dan peringatan dikeluarkan jika integrasi berhenti lebih awal.

##### Validasi

Model ini diperiksa terhadap solusi bentuk tertutup, terhadap paket propertinya sendiri, dan terhadap kasus-kasus terpublikasi di bawah ini. Semua proses menggunakan paket Peng-Robinson. Pengujian ini merupakan bagian dari rangkaian pengujian engine (`DepressurizationValidationTests`), sehingga angka-angkanya direproduksi pada setiap build.

###### Blowdown gas ideal

Blowdown adiabatik gas ideal melalui orifis tersedak memiliki bentuk tertutup: dengan $a = (C_d A/V)\,c_0\,\psi$, $\psi = (2/(k+1))^{(k+1)/(2(k-1))}$ dan $c_0 = \sqrt{k R T_0/M}$,


\[
\frac{P}{P_0} = \left[1 + \tfrac{k-1}{2}\,a\,t\right]^{-2k/(k-1)},
    \qquad
    \frac{T}{T_0} = \left[1 + \tfrac{k-1}{2}\,a\,t\right]^{-2} .
\]


Metana pada 10 bar dan 300 K berada dalam 2 % dari ideal. Selama blowdown 280 s sampai 2 bar, model mengikuti kurva tekanan dalam 0.8 % dan temperatur dalam 5 K (bentuk tertutup mengambil $k$ konstan; $c_p$ pada paket bervariasi menurut temperatur).

###### Isentrop gas nyata

Dengan dinding dinonaktifkan, isi blowdown harus tetap berada pada isentrop paket properti. Blowdown gas nyata dari 60 sampai 5 bar tetap berada dalam 1.4 K dari temperatur yang diberikan flash tekanan-entropi pada tekanan yang sama, yang merupakan penyimpangan langkah eksplisit.

###### Blowdown nitrogen oleh Haque dkk. {#blowdown-nitrogen-oleh-haque-dkk.}

Haque, Richardson, Saville, Chamberlain, dan Shirvill me-blowdown nitrogen dari 150 bar dan sekitar 20 $^{\circ}$C dalam bejana vertikal berdiameter dalam 0.273 m $\times$ 1.524 m dengan dinding baja karbon 25 mm melalui orifis atas 6.35 mm; rekamannya digambar ulang dalam tinjauan Shafiq dkk. , Gambar 5b, sebagai perubahan dari temperatur awal. Tabel [9](#tab:blowdown_haque) membandingkan hasil proses dengan gambar tersebut. Dinding terreproduksi, tekanan terreproduksi, dan minimum gas keluar 15 sampai 20 K lebih hangat daripada yang terukur dengan koefisien konveksi alami seperti yang diperkirakan; faktor 0.6 sampai 0.7 pada koefisien mereproduksi kurva gas terukur, itulah sebabnya faktor ini diekspos. Batas adiabatik diberikan sebagai acuan.



<a id="tab:blowdown_haque"></a>



| Kuantitas | Terukur | Model, faktor 1.0 | Model, faktor 0.5 | Adiabatik |
|:---|:--:|:--:|:--:|:--:|
| Penurunan temperatur gas pada minimumnya | 108 K pada $\approx$<!-- -->40 s | 90 K pada 32 s | 115 K pada 42 s | 230 K |
| Penurunan temperatur gas pada 100 s | 60 K | 43 K | 76 K | 214 K |
| Penurunan temperatur dinding dalam | 5.5 K | 4 K | 2.6 K | 0 |
| Waktu sampai tekanan atmosfer | $\approx$<!-- -->100 s | 2 bar pada 82 s, 1 bar pada 100 s | 2 bar pada 84 s | 2 bar pada 78 s |

Tabel 9: Blowdown nitrogen oleh Haque dkk. : 150 bar, orifis 6.35 mm, 0.0892 m$^3$, dinding 25 mm.



###### Blowdown CO$_2$ oleh Fredenhagen dan Eggers

Fredenhagen dan Eggers me-blowdown CO$_2$ dengan pengotor nitrogen dari bejana 0.05 m$^3$ yang diventilasi di atas dan penuh cairan (diameter dalam 0.242 m) pada 14 MPa dan 298 K melalui orifis 17 mm$^2$; transien tekanan dan temperatur digambar ulang dalam , Gambar 10 dan 11. Kandungan nitrogen tidak diberikan dalam tinjauan tersebut dan disimpulkan dari tekukan rekaman tekanan pada 8 MPa, akhir tahap penuh cairan: 6 mol% menghasilkan tekanan gelembung 7.3 MPa pada 286 K, dan kurva gelembung Peng-Robinson berakhir antara 7 dan 8 % pada temperatur itu. Bejana dijalankan dengan dinding baja karbon 25 mm dan $C_d = 0.8$. Tabel [10](#tab:blowdown_co2) memberikan perbandingan untuk CO$_2$ murni dan untuk campuran yang disimpulkan. Tahap dua fasa, yang merupakan tahap yang diminati, terreproduksi dalam 0.5 MPa dan 5 K sampai 100 s. Durasi tahap penuh cairan tepat untuk CO$_2$ murni dan terlalu pendek untuk campuran, yang fasa padatnya dibuat Peng-Robinson terlalu mudah dikompresi di dekat lokus kritis; pada akhir proses, campuran mendingin terlalu cepat saat mendekati titik tripel CO$_2$, yang tidak diwakili model.



<a id="tab:blowdown_co2"></a>



| Kuantitas | Terukur | CO$_2$ murni | CO$_2$ + 6 % N$_2$ |
|:---|:--:|:--:|:--:|
| Akhir tahap penuh cairan | $\approx$<!-- -->3 s, pada 8 MPa | 3.5 s, pada 4.8 MPa | $<$<!-- -->1 s, pada 6.7 MPa |
| Tekanan pada 20 / 40 / 80 s, MPa | 5.6 / 3.9 / 2.05 | 4.0 / 3.3 / 2.2 | 4.8 / 3.4 / 1.9 |
| Temperatur pada 20 / 40 / 80 s, K | 277 / 270 / 255 | 279 / 271 / 257 | 275 / 266 / 251 |
| Temperatur pada 150 s, K | 236 | 241 | 225 |

Tabel 10: Blowdown CO$_2$ oleh Fredenhagen dan Eggers : 0.05 m$^3$, 14 MPa, 298 K, orifis 17 mm$^2$, penuh cairan.



###### Aliran lubang etilena oleh Saville, Richardson, dan Barker

Saville, Richardson, dan Barker menghitung dengan program BLOWDOWN aliran etilena pada 10 $^{\circ}$C dari sebuah pipa melalui lubang 10 dan 50 mm ke atmosfer, dengan fluida superkritis (90, 79, 69, dan 59.6 bar) atau berupa gas (44 dan 28 bar), dan menemukan lubang tersedak bahkan untuk fasa padat yang seluruhnya cair, pada tekanan throat 41 sampai 45 bar, jauh di atas rasio kritis gas ideal. Ini merupakan prediksi model kesetimbangan homogen dan bukan pengukuran, sehingga perbandingan dalam Tabel [11](#tab:blowdown_ethylene) dilakukan antara dua implementasi dari fisika yang sama. Model orifis pada persamaan ([205](#eq:blowdown_hem)) dengan $C_d = 1$ mereproduksi laju alir dalam 8 % untuk fasa padat dan 3 % untuk gas, dan throat fasa padat dalam 4 bar. Model ini menghasilkan nilai 3 sampai 8 % lebih tinggi pada fasa padat, sejalan dengan densitas Peng-Robinson pada 90 bar (367 kg/m$^3$, sekitar 6 % di bawah nilai nyata). Pada kasus gas, kurva fluks bersifat bimodal, dengan maksimum sisi gas di dekat 27 bar dan maksimum dua fasa di dekat 15 bar dengan tinggi yang sama; makalah tersebut melaporkan yang dua fasa.



<a id="tab:blowdown_ethylene"></a>



| $P_0$ (bar) | Lubang (mm) | Keadaan | $\dot{m}$ BLOWDOWN (kg/s) | $\dot{m}$ DWSIM (kg/s) | Deviasi | $P_t$ BLOWDOWN (bar) | $P_t$ DWSIM (bar) |
|:--:|:--:|:--:|:--:|:--:|:--:|:--:|:--:|
| 90 | 10 | rapat | 4.40 | 4.75 | +7.9 % | 41.4 | 37.9 |
| 79 | 10 | rapat | 3.80 | 4.05 | +6.5 % | 43.1 | 39.4 |
| 69 | 10 | rapat | 3.20 | 3.31 | +3.4 % | 45.4 | 41.1 |
| 59.6 | 10 | rapat | 2.30 | 2.45 | +6.4 % | n/a | 43.6 |
| 44 | 10 | gas | 0.95 | 0.98 | +2.7 % | 15.5 | 27.3 |
| 28 | 10 | gas | 0.55 | 0.56 | +2.6 % | n/a | 15.7 |
| 90 | 50 | rapat | 114 | 118 | +3.6 % | 45.4 | 37.8 |
| 44 | 50 | gas | 24 | 24.4 | +1.7 % | 17.7 | 27.4 |

Tabel 11: Etilena pada 283 K melalui lubang ke atmosfer, $C_d = 1$: prediksi BLOWDOWN terhadap model orifis. $\dot{m}$ adalah laju alir massa dan $P_t$ adalah tekanan throat.



###### Blowdown pipa LPG oleh Richardson dan Saville

Richardson dan Saville membandingkan BLOWDOWN dengan pengujian Isle of Grain, tempat jalur sepanjang 100 m yang penuh LPG (95 mol% propana, 5 % butana) di-blowdown melalui orifis di ujungnya. Pengujian P47 menggunakan jalur berdiameter dalam 154 mm (dinding 7.3 mm, 1.86 m$^3$) pada 21.3 bar dan 14.6 $^{\circ}$C, ambien 15.4 $^{\circ}$C, dengan orifis nominal 50 mm yang diameter ekuivalennya diadopsi makalah sebesar 70.4 mm dan $C_d = 0.80$. Orifis kecil dibandingkan diameter pipa, dan makalah mencatat bahwa tekanan ujung terbuka dan ujung tertutup hampir berimpit pada pengujian ini, sehingga jalur dapat diperlakukan sebagai bejana. BLOWDOWN menganggap aliran sepanjang jalur sebagai dua fasa homogen, dan Tabel [12](#tab:blowdown_lpg) membandingkan rekaman terukur (Gambar 4 makalah, ujung tertutup) dengan proses model yang dijalankan dengan cara yang sama, yaitu keluaran mengambil kualitas curah, dan dengan proses terstratifikasi tempat lubang melewatkan fasa pada levelnya. Proses homogen mengikuti pengukuran sampai sekitar 60 s, dalam 0.6 bar, 3 K, dan 0.07 t; setelah itu jalur dikosongkan, seperti prediksi BLOWDOWN, sedangkan inventori terukur mempertahankan sisa sekitar 0.1 t karena orifis bertindak sebagai bendungan, dan tekanan serta temperatur terukur menurun lebih lambat. Proses terstratifikasi menahan cairan di bawah lubang dan membiarkan tekanan turun terlalu cepat, itulah sebabnya opsi homogen ada.



<a id="tab:blowdown_lpg"></a>



<table>
<caption>Tabel 12: Pengujian Isle of Grain P47 <span class="citation" data-cites="Richardson1996"></span>: LPG, 21.3 bar, 14.6 <span class="math inline">\(^{\circ}\)</span>C, orifis ekuivalen 70.4 mm, <span class="math inline">\(C_d = 0.80\)</span>. Tekanan dan temperatur ujung tertutup; inventori dalam ton. Tekanan terukur pada 0 s adalah nilai setelah ekspansi kurang dari satu detik dari cairan terkompresi.</caption>
<tbody>
<tr>
<td style="text-align: center;">Waktu (s)</td>
<td colspan="3" style="text-align: center;">Terukur</td>
<td colspan="3" style="text-align: center;">Model, keluaran homogen</td>
</tr>
<tr>
<td style="text-align: center;"></td>
<td style="text-align: center;"><span class="math inline">\(P\)</span> (bar)</td>
<td style="text-align: center;"><span class="math inline">\(T\)</span> (<span class="math inline">\(^{\circ}\)</span>C)</td>
<td style="text-align: center;">Inventori (t)</td>
<td style="text-align: center;"><span class="math inline">\(P\)</span> (bar)</td>
<td style="text-align: center;"><span class="math inline">\(T\)</span> (<span class="math inline">\(^{\circ}\)</span>C)</td>
<td style="text-align: center;">Inventori (t)</td>
</tr>
<tr>
<td style="text-align: center;">0</td>
<td style="text-align: center;">7.4</td>
<td style="text-align: center;">14.6</td>
<td style="text-align: center;">0.95</td>
<td style="text-align: center;">21.3</td>
<td style="text-align: center;">14.6</td>
<td style="text-align: center;">0.97</td>
</tr>
<tr>
<td style="text-align: center;">20</td>
<td style="text-align: center;">7.0</td>
<td style="text-align: center;">11</td>
<td style="text-align: center;">0.60</td>
<td style="text-align: center;">6.4</td>
<td style="text-align: center;">11.7</td>
<td style="text-align: center;">0.64</td>
</tr>
<tr>
<td style="text-align: center;">40</td>
<td style="text-align: center;">6.3</td>
<td style="text-align: center;">5</td>
<td style="text-align: center;">0.37</td>
<td style="text-align: center;">5.8</td>
<td style="text-align: center;">8.1</td>
<td style="text-align: center;">0.36</td>
</tr>
<tr>
<td style="text-align: center;">60</td>
<td style="text-align: center;">5.0</td>
<td style="text-align: center;">–3</td>
<td style="text-align: center;">0.22</td>
<td style="text-align: center;">4.5</td>
<td style="text-align: center;">–0.5</td>
<td style="text-align: center;">0.15</td>
</tr>
<tr>
<td style="text-align: center;">80</td>
<td style="text-align: center;">3.3</td>
<td style="text-align: center;">–13</td>
<td style="text-align: center;">0.15</td>
<td style="text-align: center;">2.1</td>
<td style="text-align: center;">–23</td>
<td style="text-align: center;">0.03</td>
</tr>
<tr>
<td style="text-align: center;">100</td>
<td style="text-align: center;">2.0</td>
<td style="text-align: center;">–24</td>
<td style="text-align: center;">0.11</td>
<td style="text-align: center;">1.0</td>
<td style="text-align: center;">–40</td>
<td style="text-align: center;">0.01</td>
</tr>
<tr>
<td style="text-align: center;">Minimum</td>
<td style="text-align: center;"></td>
<td style="text-align: center;">–33</td>
<td style="text-align: center;"></td>
<td style="text-align: center;"></td>
<td style="text-align: center;">–40</td>
<td style="text-align: center;"></td>
</tr>
<tr>
<td colspan="7" style="text-align: center;">Keluaran terstratifikasi, sebagai pembanding: 4.3 bar, –1.4 <span class="math inline">\(^{\circ}\)</span>C dan 0.50 t pada 40 s; 1.8 bar, –26 <span class="math inline">\(^{\circ}\)</span>C dan 0.37 t pada 80 s.</td>
</tr>
</tbody>
</table>



##### Keterbatasan

Isi bejana adalah satu zona gas yang tercampur sempurna dan satu zona cairan yang tercampur sempurna pada temperatur yang sama; model ini tidak memiliki stratifikasi termal gas, tidak ada flash nonkesetimbangan (metastabil) pada orifis, tidak ada pembentukan padatan (es kering, hidrat), tidak ada zona air bebas, dan tidak ada penurunan tekanan sepanjang pipa. Pipa diwakili sebagai bejana hanya jika lubangnya kecil dibandingkan diameter pipa. Dinding berupa lempeng: head mengambil ketebalan shell, dan tidak ada konduksi aksial. Korelasi konveksi alami menghasilkan nilai yang terlalu hangat pada minimum gas pada blowdown dingin, seperti ditunjukkan di atas; temperatur fluida minimum yang konservatif diperoleh dengan faktor perpindahan panas pada 0.5.

#### Internal Kolom (Tray dan Packing) (*Column Internals*) {#sec:column_internals}

##### Ikhtisar {#ikhtisar-20}

Alat **Internal Kolom** (*Column Internals*) (menu Utilitas, baik pada antarmuka klasik maupun lintas platform) mengevaluasi internal kolom rigorus tahap demi tahap setelah kolom diselesaikan. Untuk seksi bertray, alat ini melaporkan fraksi flooding, penurunan tekanan, margin weeping, entrainment fraksional, backup downcomer, dan waktu tinggal downcomer pada setiap tray, ditambah keadaan katup pada tray katup dan bukaan slot pada tray bubble-cap; untuk seksi berpacking, alat ini melaporkan fraksi flooding, penurunan tekanan per meter, holdup cairan, rasio pembasahan, HETP, dan tinggi bed yang diperlukan oleh tahap-tahap seksi tersebut. Seksi yang diameternya dibiarkan nol ditentukan ukurannya sehingga tahap terburuknya berada pada fraksi flooding target; seksi yang memiliki diameter dievaluasi apa adanya.

Alat ini juga ada sebagai utilitas yang dipasang pada kolom (Tambah Utilitas pada antarmuka klasik, tab Utilitas pada editor kolom di antarmuka lintas platform). Utilitas yang terpasang menyimpan kasusnya dalam berkas simulasi, mempublikasikan fraksi flooding tertinggi, penurunan tekanan kolom, diameter yang diperlukan, dan tinggi internal di antara properti kolom, dan mengevaluasi kolom lagi setiap kali flowsheet diselesaikan dengan opsi pembaruan diaktifkan.

Alat ini membaca semua yang diperlukannya dari solusi terakhir kolom: uap yang naik ke setiap tahap, cairan yang meninggalkannya, serta densitas, viskositas, dan tegangan permukaan kedua fasa pada temperatur, tekanan, dan komposisi tahap, yang dihitung oleh paket properti kolom. Kolom dibagi menjadi **seksi**, rentang tahap yang membawa satu jenis internal (tray sieve, katup, atau bubble-cap, packing acak atau terstruktur) dengan satu geometri. Tahap 1 adalah tahap teratas; pada kolom distilasi, kondensor dan reboiler adalah tahap 1 dan $N$ dan biasanya tidak dimasukkan dalam seksi.

Masukannya adalah target desain (fraksi flooding untuk penentuan ukuran tray dan packing, waktu tinggal downcomer minimum, rasio turndown yang diperiksa untuk weeping), pengaturan iterasi dengan solver, dan, per seksi, geometrinya: untuk setiap tray, jarak tray, fraksi luas downcomer, tinggi weir, celah downcomer, ketebalan pelat, korelasi flooding, dan faktor sistem (pembentukan busa); untuk tray sieve, diameter lubang dan fraksi luas lubang; untuk tray katup, jumlah katup per satuan luas aktif, diameter lubang dek, ketebalan katup, densitas material, kaki, dan bentuk orifis; untuk tray bubble-cap, diameter cap dan riser, pitch, slot (jumlah, lebar, tinggi), seal statis, celah skirt, dan, secara opsional, gradien cairan; untuk packing, packing dari katalog bawaan atau yang ditentukan pengguna, tinggi bed, model kapasitas dan penurunan tekanan, model HETP, dan difusivitas komponen yang berpindah. Kasus disimpan ke berkas `.dwint`, dan berkas kasus yang memiliki nama flowsheet itu sendiri di sampingnya dimuat saat alat dibuka.

##### Tray sieve

Evaluasi tray mengikuti prosedur desain Towler dan Sinnott (juga Coulson dan Richardson volume 6), dengan alternatif yang direkomendasikan Kister . Semua head dinyatakan dalam milimeter cairan jernih, seperti yang ditabulasikan buku-buku tersebut.

###### Luas

Dengan diameter kolom $D_c$, luas total $A_c$, luas downcomer $A_d = f_d A_c$ (segmen lingkaran; panjang weir $l_w$ diperoleh dari geometri tali busur, $A_d/A_c = (\theta - \sin\theta)/2\pi$ dengan $l_w/D_c = \sin(\theta/2)$), luas bersih $A_n = A_c - A_d$ yang tersedia bagi uap di atas tray, luas aktif $A_a = A_c - 2A_d$, dan luas lubang $A_h = f_h A_a$.

###### Flooding akibat entrainment

Parameter aliran adalah $F_{LV} = (L_w/V_w)\sqrt{\rho_V/\rho_L}$ pada laju alir massa. Dengan korelasi Fair (1961) bawaan, kecepatan flooding pada luas bersih adalah


\[
u_f = K_1 \left(\frac{\sigma}{0.02}\right)^{0.2}
          \sqrt{\frac{\rho_L - \rho_V}{\rho_V}} ,
\]


dengan $K_1(F_{LV}, l_t)$ adalah diagram Fair (Towler Gambar 11.29) dalam bentuk analitik Lygeros dan Magoulas ,


\[
K_1 = 0.0105 + 8.127\times10^{-4}\, l_t^{\,0.755}
          \exp\left(-1.463\,F_{LV}^{\,0.842}\right) ,
\]


dengan $l_t$ adalah jarak tray dalam milimeter dan $K_1$ dalam m/s. Pencocokan ini mereproduksi diagram dalam 3 % pada $0.01 \le F_{LV} \le 1$. Alternatifnya adalah korelasi Kister dan Haas , yang direkomendasikan Kister untuk tray sieve dan katup,


\[
C_{SB} = 0.144 \left(\frac{d_h^2 \sigma}{\rho_L}\right)^{0.125}
             \left(\frac{\rho_V}{\rho_L}\right)^{0.1}
             \left(\frac{S}{h_{ct}}\right)^{0.5} ,
\]


dalam ft/s dengan $d_h$, $S$, dan $h_{ct}$ dalam inci, $\sigma$ dalam dyn/cm (dibatasi pada 25) dan densitas dalam lb/ft$^3$; $h_{ct}$ adalah tinggi cairan jernih pada transisi froth-ke-spray dari korelasi Jeronimo dan Sawistowski dengan koreksi properti Kister dan Haas (persamaan Kister 6.68 sampai 6.70). Untuk tray katup, luas katup terbuka menggantikan luas lubang. Fraksi flooding adalah $u_n/u_f$ dengan $u_n$ adalah kecepatan uap pada luas bersih, setelah faktor sistem.

###### Entrainment

Entrainment fraksional $\psi$ (kg yang terbawa per kg laju alir cairan kotor) dibaca dari diagram Fair (Towler Gambar 11.31), didigitalkan sebagai tabel dalam $F_{LV}$ dan persen flooding. Pengaruhnya terhadap efisiensi tray adalah $E_a = E_{mv}/[1 + E_{mv}\psi/(1-\psi)]$ menurut Colburn.

###### Weeping

Crest weir adalah rumus Francis untuk weir segmental, $h_{ow} = 750\,[L_w/(\rho_L l_w)]^{2/3}$, dan kecepatan lubang pada titik weep adalah


\[
u_{h,\min} = \frac{K_2 - 0.90\,(25.4 - d_h)}{\sqrt{\rho_V}} ,
\]


dengan $d_h$ dalam mm dan $K_2$ adalah konstanta Eduljee yang dibaca dari Towler Gambar 11.32 pada kedalaman cairan jernih $h_w + h_{ow}$ pada laju turndown. Alat ini melaporkan rasio kecepatan lubang aktual terhadap titik weep pada laju desain dan pada turndown.

###### Penurunan tekanan {#penurunan-tekanan-1}

Penurunan pelat kering adalah bentuk orifis $h_d = 51\,(u_h/C_0)^2\,\rho_V/\rho_L$ dengan koefisien Liebson $C_0$ (Towler Gambar 11.36) sebagai fungsi rasio ketebalan pelat terhadap diameter lubang dan fraksi luas lubang; head residu adalah $h_r = 12500/\rho_L$; head total adalah $h_t = h_d + h_w + h_{ow} + h_r$ dan penurunan tekanan $9.81\times10^{-3}\,h_t\rho_L$ Pa.

###### Downcomer

Kehilangan head di bawah apron adalah $h_{dc} = 166\,[L_w/(\rho_L A_m)]^2$, dengan $A_m$ adalah yang lebih kecil antara luas downcomer dan luas di bawah apron; backup adalah $h_b = h_w + h_{ow} + h_t + h_{dc}$ dan harus tetap di bawah setengah jarak tray ditambah tinggi weir; waktu tinggal adalah $A_d h_b \rho_L/L_w$ dan sebaiknya melebihi 3 s.

###### Efisiensi

Setiap tray juga melaporkan efisiensi keseluruhan O’Connell dalam bentuk Eduljee yang digunakan Towler dan Sinnott (persamaan 11.67), $E_o = 0.51 - 0.325\log_{10}(\mu_L \alpha)$, dengan $\mu_L$ adalah viskositas cairan dalam mPa$\cdot$s dan $\alpha$ adalah volatilitas relatif dua komponen kunci pada tahap tersebut (komponen yang paling banyak berpindah ke uap terhadap yang paling banyak berpindah ke cairan).

###### Menuliskan hasil evaluasi kembali ke kolom

Dua tombol mengirim hasil evaluasi ke kolom. **Tekanan ke kolom** (*Pressures to column*) mempertahankan tekanan tahap teratas dan menambahkan penurunan tekanan hasil evaluasi setiap tray (atau bagian bed untuk setiap tahap berpacking) ke tahap di bawahnya, dan menonaktifkan penurunan tekanan linear kolom sehingga solver menggunakan tekanan tahap. **Efisiensi ke kolom** (*Efficiencies to column*) menuliskan nilai O’Connell setiap tray yang dievaluasi ke efisiensi tahap. Kolom dibiarkan untuk diselesaikan lagi; mengevaluasinya sekali lagi menutup loop, dan putaran kedua biasanya hanya mengubah penurunan tekanan beberapa persen.

###### Bed berpacking dan jumlah tahap

Seksi berpacking yang tinggi bed-nya diberikan membawa jumlah tahap teoretisnya sendiri: tinggi bed dibagi HETP rata-rata seksi. **Tahap ke kolom** (*Stages to column*) menetapkannya pada kolom, dengan menyisipkan tahap teoretis secara merata ke dalam seksi atau menghapus tahap yang tidak membawa umpan, penarikan, atau beban, sehingga setiap aliran mempertahankan tahap tempat ia terhubung; rentang tahap seksi lain bergeser mengikutinya. Evaluasi ini juga menuliskan diameter hasil penentuan ukuran, tinggi internal, dan tinggi setiap tahap yang dievaluasi (jarak tray, atau HETP tahap berpacking) ke dalam kolom, tempat perhitungan biaya dan holdup dinamis membacanya, dan menetapkan efisiensi tahap berpacking menjadi 1, karena HETP sudah membawa efisiensi bed. Kasus itu sendiri (seksi, geometri, model) disimpan dalam kolom dan disimpan bersama simulasi; alat memuatnya kembali ketika kolom dipilih, sebelum mencari berkas kasus di samping flowsheet.

###### Tahap berpacking pada kolom dinamis

Evaluasi ini juga menandai setiap tahap seksi berpacking sebagai berpacking dan mencatat packing-nya (nama katalog, atau konstanta packing yang ditentukan pengguna) dan model kapasitasnya pada tahap, dan ini disimpan bersama kolom. Dalam mode dinamis, tahap seperti itu adalah irisan bed dengan tinggi sama dengan HETP-nya: uap yang mengalir naik melaluinya berasal dari korelasi penurunan tekanan bed pada seksi (Robbins, Billet dan Schultes, atau Rocha, Bravo dan Fair, pada laju cairan saat itu) yang dibalik untuk beda tekanan antara tahap di bawah dan tahap tersebut, dan cairan yang mengalir darinya berasal dari korelasi holdup bed (Rocha, Bravo dan Fair untuk packing terstruktur dengan sisi korugasinya, Billet dan Schultes untuk lainnya) yang dibalik untuk cairan yang ditampung irisan tersebut, sebagai pengganti persamaan orifis dan weir pada tray. Ketika dinamika dimulai, isi tahap berpacking diskalakan sehingga volume cairannya sama dengan holdup bed pada laju cairan keadaan tunak. Alarm Flooding pada kolom aktif ketika tahap berpacking melewati titik flood pada korelasi packing-nya dan alarm Weeping ketika turun di bawah laju pembasahan minimum packing; tahap tray mempertahankan pemeriksaan Souders-Brown.

###### Iterasi dengan solver

**Evaluasi dan iterasi dengan solver** (*Rate and iterate with the solver*) menutup loop itu dengan sendirinya: alat ini mengevaluasi kolom, menata ulang tahap pada bed berpacking yang memiliki tinggi bed (ini dapat dinonaktifkan), menuliskan tekanan dan efisiensi (masing-masing dapat dinonaktifkan), menyelesaikan flowsheet, mengevaluasi lagi, dan mengulang sampai penurunan tekanan kolom berubah kurang dari toleransi (2 % secara bawaan), tidak ada efisiensi tahap yang bergerak lebih dari 0.01 dan jumlah tahap berhenti berubah, atau sampai putaran habis (enam secara bawaan). Ringkasan mencantumkan setiap putaran. Pada contoh distilasi ekstraktif, profil menetap setelah satu putaran.

##### Tray katup

Tray katup berbagi luas, crest weir, downcomer, dan entrainment dengan prosedur tray sieve, serta salah satu korelasi flooding: Fair, atau Kister dan Haas pada luas katup terbuka. Penurunan tekanan kering mengikuti Klein , prosedur yang direkomendasikan Kister (bagian 6.3.2 dan Tabel 6.9 dari ), yang menyempurnakan model Bolles (1976). Kecepatan lubang $u_h$ diambil pada lubang dek, $A_h = n_v\,\pi d_v^2/4$ dengan $n_v$ adalah jumlah katup dan $d_v$ adalah diameter lubang dek (distandarkan pada 1.5 in). Dua titik keseimbangan berasal dari bobot katup: pada titik keseimbangan tertutup, uap mulai mengangkat katup,


\[
u_{h,CBP} = \sqrt{t_v R_{vw}\,\frac{C_{vw}}{K_c}\,\frac{\rho_{vm}}{\rho_V}}
    \quad\text{(ft/s, $t_v$ in inches)},
\]


dengan $t_v$ adalah ketebalan katup, $R_{vw}$ adalah rasio bobot dengan kaki terhadap bobot tanpa kaki (1.23, 1.34, dan 1.00 untuk katup datar dengan tiga kaki, empat kaki, dan bersangkar; 1.29, 1.45, dan 1.00 untuk katup venturi), $C_{vw} = 1.3$ adalah koefisien kehilangan eddy, $K_c$ adalah koefisien kehilangan tertutup (6.154 datar, 3.077 venturi), dan $\rho_{vm}$ adalah densitas logam katup; pada titik keseimbangan terbuka semua katup terbuka, $u_{h,OBP} = u_{h,CBP}\sqrt{K_c/K_o}$ dengan koefisien kehilangan terbuka $K_o$ (0.448 untuk katup venturi; 0.821, 0.931, dan 1.104 untuk katup datar pada dek 0.134, 0.104, dan 0.074 in, diskalakan dengan $1/\sqrt{t}$ pada ketebalan dek lain). Penurunan kering kemudian adalah $h_d = K\,(\rho_V/\rho_L)\,u_h^2$ dalam inci dengan $K = K_c$ di bawah titik keseimbangan tertutup, $K = K_o$ di atas titik keseimbangan terbuka dan, di antara keduanya, nilai konstan titik keseimbangan tertutup. Cairan beraerasi adalah $h_L = \beta\,(h_w + h_{ow})$ dengan faktor aerasi $\beta = 0.5 + 0.48\exp(-1.4 F_{va})$, pencocokan kurva Fair dan Bolles (Kister Gambar 6.22) melalui titik tray katup pada contoh Klein, $F_{va} = u_a\sqrt{\rho_V}$ dalam ft/s(lb/ft$^3$)$^{0.5}$ pada luas aktif. Weeping dibaca terhadap titik keseimbangan tertutup: di bawahnya katup duduk pada dek dan cairan menemukan celah, sehingga tray memberi peringatan jika $u_h$ pada turndown turun di bawah $u_{h,CBP}$, dan jika referensi satuan $u_h/u_{h,OBP}$ pada turndown turun di bawah 40 % (Kister meminta 40, 60, dan 80 % untuk tray satu, dua, dan empat lintasan untuk menghindari kanalisasi uap). Tabel melaporkan keadaan katup dan referensi satuan setiap tray.

###### Prosedur Glitsch

Alternatif untuk tray katup adalah prosedur dalam Glitsch Ballast Tray Design Manual , dalam satuan manual tersebut (beban uap $V_{load} = CFS\sqrt{D_V/(D_L - D_V)}$ dalam ft$^3$/s, cairan dalam gpm, luas dalam ft$^2$, panjang dalam inci, head dalam inci cairan). Faktor kapasitas uap pada beban cairan nol, $CAF_0$, dibaca dari Gambar 5 manual untuk jarak tray dan densitas uap (kurva diagram untuk 12 sampai 48 in, ditabulasikan dan diinterpolasi; persamaan densitas rendah $CAF_0 = TS^{0.63} D_V^{1/6}/12$ di bawah 0.17 lb/ft$^3$; garis batas di atas 4 lb/ft$^3$; yang terkecil dari ketiganya), $CAF = CAF_0$ dikalikan faktor sistem, dan persen flood pada V/L konstan adalah


\[
\frac{\%\,\text{flood}}{100} = \frac{V_{load} + GPM\,FPL/13000}{AA\,CAF} ,
\]


dengan $AA$ adalah luas aktif dan $FPL$ adalah panjang jalur aliran pada tray satu lintasan, $12 D_T$ dikurangi dua kali lebar downcomer. Weir yang lebih tinggi dari 15 % jarak tray memperpendek jarak yang digunakan untuk $CAF_0$ sebesar kelebihannya. Downcomer diperiksa terhadap kecepatan desainnya, yang terkecil dari 250, $41\sqrt{D_L - D_V}$ dan $7.5\sqrt{TS}\sqrt{D_L - D_V}$ gpm/ft$^2$ dikalikan faktor sistem. Penurunan tekanan kering adalah yang lebih besar dari $1.35\,t_m D_m/D_L + K_1 V_H^2 D_V/D_L$ (unit terbuka sebagian) dan $K_2 V_H^2 D_V/D_L$ (unit terbuka penuh), dengan kecepatan lubang $V_H$ pada $NU/78.5$ ft$^2$ lubang untuk $NU$ unit Ballast, $K_1 = 0.20$ dan $K_2 = 1.18$, 0.95, 0.86, 0.67, dan 0.61 pada dek 0.074 sampai 0.250 in untuk unit V-1 (orifis datar), $K_1 = 0.10$ dan $K_2 = 0.68$ untuk unit V-4 (venturi); totalnya adalah $\Delta P = \Delta P_{dry} + 0.4\,(GPM/L_{wi})^{2/3}
+ 0.4 H_w$ dan backup-nya $H_{dc} = H_w + 0.4\,(GPM/L_{wi})^{2/3} + (\Delta P + H_{ud})\,D_L/(D_L - D_V)$ dengan $H_{ud} = 0.65 V_{ud}^2$ di bawah downcomer, dibatasi pada 40, 50, atau 60 % dari jarak tray sesuai densitas uap di atas 3, antara 1 dan 3, atau di bawah 1 lb/ft$^3$. Titik kebocoran adalah tabel manual untuk $V_H\sqrt{D_V/D_L}$ terhadap level cairan untuk unit V-1 dan V-4, dan penurunan kering di atas 0.2 kali jarak tray adalah batas kapasitas manual berdasarkan penurunan tekanan.

##### Tray bubble-cap

Tray bubble-cap mengikuti metode Bolles (1956) sebagaimana disajikan Ludwig (bab 8, persamaan 8-225 sampai 8-245, Gambar 8-108, 8-113, dan 8-114), dalam satuan AS aslinya: head dalam inci cairan, $V$ adalah beban uap dalam ft$^3$/s, luas dalam ft$^2$. Cap ditata dengan pitch segitiga pada luas aktif, $N_c$ cap berdiameter dalam $d_c$ dengan riser berdiameter dalam $d_r$ (dinding cap 2 mm, dinding riser 1 mm). Penurunan riser, pembalikan, dan annulus adalah


\[
h_{pc} = K_c\,\frac{\rho_V}{\rho_L - \rho_V}\left(\frac{V}{A_r}\right)^2 ,
\]


dengan $A_r$ adalah luas riser total dan $K_c$ dibaca dari diagram Bolles terhadap rasio luas annulus terhadap riser (0.65 pada 1.0, 0.515 pada 1.2, 0.42 pada 1.5); bukaan slot untuk slot persegi panjang, $N_s$ per cap dengan lebar $w_s$ (dalam inci) dan tinggi $H_s$,


\[
h_s = 32\left(\frac{\rho_V}{\rho_L - \rho_V}\right)^{1/3}
          \left(\frac{V}{N_c N_s w_s}\right)^{2/3} ,
\]


dibandingkan dengan tinggi slot (Bolles mendesain slot terbuka 50 sampai 60 %; slot yang terbuka penuh meniupkan uap ke bawah skirt cap, bukaan di bawah 0.5 in pada turndown membuat tray berdenyut) dan beban uap dengan kapasitas slot maksimum $V_m = 0.79 A_s [H_s(\rho_L - \rho_V)/\rho_V]^{1/2}$. Slot trapesium, dengan lebar atas $R_s$ kali lebar dasar, mengikuti persamaan Bolles 8-227 untuk kapasitas, $V_m = 2.36 A_s\,[\tfrac{2}{3}R_s/(1+R_s) + \tfrac{4}{15}(1-R_s)/(1+R_s)]
[H_s(\rho_L - \rho_V)/\rho_V]^{1/2}$ (0.63, 0.74, dan 0.79 kali $A_s[\ldots]^{1/2}$ untuk $R_s$ = 0, 0.5, dan 1), dan bukaan dari korelasi umum Gambar 8-107 miliknya, yang diperoleh dari integrasi aliran orifis di atas jalur terbuka slot dengan kedalaman cairan di bawah puncak slot sebagai head,


\[
\frac{V}{V_m} = \frac{\tfrac{2}{3}R_s\,x^{3/2} + \tfrac{4}{15}(1-R_s)\,x^{5/2}}
                        {\tfrac{2}{3}R_s + \tfrac{4}{15}(1-R_s)} , \qquad x = \frac{h_s}{H_s} ;
\]


untuk $R_s = 1$ ini adalah $x = (V/V_m)^{2/3}$, persamaan slot persegi panjang di atas, dan untuk slot segitiga $x = (V/V_m)^{0.4}$. Penurunan tray total adalah persamaan Bolles 8-239, $h_t = h_{pc} + h_s + h_{ss} + h_{ow} + \Delta/2$, dengan $h_{ss}$ adalah seal statis (puncak weir di atas puncak slot) dan $\Delta$ adalah gradien cairan melintasi tray; $h_{ss} + h_{ow} + \Delta/2$ adalah seal dinamis yang ditabulasikan Bolles menurut tekanan operasi.

Relasi **Dauphine termodifikasi** (Bolles menurut Dauphine, persamaan Ludwig 8-232 sampai 8-237) adalah penurunan tekanan cap alternatif: penurunan riser $h_r = 0.111\,(d_r/\rho_L)\,[\rho_V^{1/2} V/A_r]^{2.09}$ jika luas pembalikan melebihi luas riser (dengan $(a_r/a_x)^{1/2}$ dan eksponen 2.1 jika tidak), penurunan pembalikan dan annulus $h_{ra} = 0.68/\rho_L\,[(2a_r^2/a_x a_c)\,\rho_V^{1/2} V/A_r]^{1.71}$ untuk riser yang lebih tinggi dari 2.5 in, dan penurunan slot kering $h'_s = 0.163/\rho_L\,[(d_c\rho_V)^{1/2} V/A_s]^{1.73}$, dengan $d_r$ dan $d_c$ adalah diameter dalam riser dan cap dalam inci dan $a_r$, $a_x$, dan $a_c$ adalah luas dalam riser, pembalikan (silinder antara puncak riser dan langit-langit cap, yang memerlukan tinggi riser dan tinggi dalam cap), dan cap per cap. Penurunan cap kering $h'_c = h_r + h_{ra} + h'_s$ dikalikan koreksi cap basah $C_w$ dari diagram Dauphine (Ludwig Gambar 8-115, terhadap $(V/A_s)\,[(\rho_V/\rho_L)(a_s/a_{an})]^{1/2}$) adalah penurunan cap basah $h_c$, dan penurunan tray adalah $h_c + h_{ss} + h_{ow} + \Delta/2$. Cap tidak boleh melebihi $h_r + h_{ra}$ ditambah tinggi slot (dan cincin shroud), atau uap akan menembus ke bawah cincin shroud; alat ini memberi peringatan. Gradien dimasukkan oleh pengguna atau diperkirakan dengan persamaan Davies seperti yang digambarkan Bolles dalam diagramnya: gradien per baris cap $\Delta'_r$ menyelesaikan


\[
\frac{Q/L_w}{C_d} = 25.8\,\frac{\gamma}{1+\gamma}\,\Delta_r'^{\,1/2}
    \left[1.6\Delta'_r + 3\left(h_l + \frac{0.3 s}{\gamma}\right)\right] ,
\]


ruas kiri dibaca dari Gambar 8-108 Bolles terhadap beban cairan per kaki lebar tray rata-rata, $\gamma$ adalah celah antara cap terhadap diameter cap, $h_l$ adalah kedalaman cairan jernih dan $s$ adalah celah skirt dalam inci; gradien adalah nilai per baris dikalikan baris cap di sepanjang jalur aliran, dikalikan koreksi beban uap Davies (Gambar 8-113). Bolles menjaga rasio distribusi uap $\Delta/h_c$, dengan $h_c = h_{pc} + h_s$ adalah penurunan cap, di bawah 0.5; di atasnya cap masukan berhenti menggelembung, dan alat memberi peringatan. Backup downcomer adalah persamaan Ludwig 8-245, $H_d = h_w + h_{ow} + \Delta + h_{dc} + h_t$. Flooding menggunakan diagram Fair, yang digambar untuk tray bubble-cap dan sieve; seal slot positif menghilangkan pemeriksaan weeping.

##### Packing

###### Robbins dan Kister-Gill

Jalur kapasitas bawaan hanya memerlukan faktor packing. Penurunan tekanan adalah korelasi Robbins dalam bentuk umum Perry’s Handbook :


\[
\begin{align}
    \Delta P &= C_3 G_f^2 10^{C_4 L_f}
              + 0.4 \left(\frac{L_f}{20000}\right)^{0.1}
                \left[C_3 G_f^2 10^{C_4 L_f}\right]^4 , \\
    G_f &= 986\,F_s \left(\frac{F_{pd}}{20}\right)^{0.5} 10^{0.3\rho_G} ,
\end{align}
\]


dengan $C_3 = 7.4\times10^{-8}$, $C_4 = 2.7\times10^{-5}$, faktor pembebanan cairan $L_f = L\,(62.4/\rho_L)(F_{pd}/20)^{0.5}\mu_L^{0.2}$ untuk $F_{pd} > 200$ atau $L\,(62.4/\rho_L)(20/F_{pd})^{0.5}\mu_L^{0.1}$ di bawahnya, dan satuan AS aslinya ($\Delta P$ dalam inci air per kaki, $F_s$ dalam ft/s(lb/ft$^3$)$^{0.5}$, $L$ dalam lb/h ft$^2$, $\mu_L$ dalam cP, $F_{pd}$ dalam 1/ft). Titik flood adalah kecepatan uap tempat penurunan tekanan ini mencapai nilai Kister dan Gill , $\Delta P_{flood} = 0.115\,F_p^{0.7}$ inci air per kaki dengan $F_p$ dalam 1/ft.

###### Billet dan Schultes

Jika packing memiliki konstanta Billet dan Schultes , model mereka memberikan holdup di bawah titik pembebanan,


\[
h_L = \left(12\,\frac{Fr_L}{Re_L}\right)^{1/3}
          \left(\frac{a_h}{a}\right)^{2/3} , \qquad
    \frac{a_h}{a} = C_h Re_L^{0.15} Fr_L^{0.1}\ (Re_L < 5),\quad
    0.85\,C_h Re_L^{0.25} Fr_L^{0.1}\ (Re_L \ge 5),
\]


kecepatan pembebanan (Seader dan Henley , persamaan 6-105 sampai 6-108), kecepatan flooding $u_{V,f} = u_{V,l}/0.7$, penurunan tekanan bed kering $\Delta P_0/l = \Psi_0\,(a/\varepsilon^3)(u_V^2\rho_V/2)/K_W$ dengan $\Psi_0 = C_p\,(64/Re_V + 1.8/Re_V^{0.08})$ dan faktor dinding $K_W$, dan penurunan tekanan teririgasi $\Delta P/\Delta P_0 = [\varepsilon/(\varepsilon - h_L)]^{1.5}
\exp(13300\,Fr_L^{0.5}/a^{1.5})$. Tinggi satuan transfer adalah persamaan 6-132 dan 6-133 milik mereka dengan konstanta $C_L$ dan $C_V$ serta rasio luas antarmuka dari persamaan 6-136 sampai 6-140.

###### Rocha, Bravo, dan Fair

Packing terstruktur (lembaran bergelombang) dievaluasi dengan model Rocha, Bravo, dan Fair , dalam bentuk yang didaftarkan Kooijman dan Taylor . Geometrinya adalah sisi korugasi $S$ (nilai katalog Fair dan Bravo untuk Flexipac 2, Gempak 2A, Intalox 2T, Montz B1-200, Mellapak 250Y, dan Sulzer BX; $4.5\varepsilon/a$ untuk yang lain, yang mereproduksi nilai tersebut dalam sekitar 15 %), sudut korugasi $\theta$ (45$^\circ$, 60$^\circ$ untuk tipe X), fraksi rongga, dan luas spesifik. Faktor koreksi holdup


\[
F_t = \frac{29.12\,(We_L Fr_L)^{0.15} S^{0.359}}
               {Re_L^{0.2}\,\varepsilon^{0.6}\,(\sin\theta)^{0.3}\,(1 - 0.93\cos\gamma)} ,
\]


dengan $\cos\gamma = 0.9$ di bawah 0.0453 N/m dan $5.211\times10^{-16.835\sigma}$ di atasnya, memberikan holdup $h_t = (4F_t/S)^{2/3}[3\mu_L u_L/(\rho_L\sin\theta\,\varepsilon\,g_{eff})]^{1/3}$ pada gravitasi efektif $g_{eff} = g\,[(\rho_L - \rho_V)/\rho_L]\,[1 - (\Delta P/\Delta z)/(\Delta P/\Delta z)_{flood}]$, dan penurunan tekanan


\[
\frac{\Delta P}{\Delta z} = \left[\frac{0.177\rho_V}{S\varepsilon^2\sin^2\theta}\,u_V^2
        + \frac{88.774\mu_V}{S^2\varepsilon\sin\theta}\,u_V\right]
        \left(\frac{1}{1 - K_2 h_t}\right)^5 , \qquad K_2 = 0.614 + 71.35 S .
\]


Holdup dan penurunan tekanan diselesaikan bersama; penurunan tekanan flood adalah nilai Kister dan Gill dari faktor packing (1025 Pa/m, angka para penulis, jika packing tidak memiliki faktor), dan kecepatan flooding adalah laju uap di atas mana pasangan tersebut tidak memiliki solusi di bawahnya. Untuk HETP, kecepatan efektif $u_{Le} = u_L/(\varepsilon h_t\sin\theta)$ dan $u_{Ge} = u_V/[\varepsilon(1 - h_t)\sin\theta]$ memberikan $k_G = 0.054\,(D_G/S)\,Re_G^{0.8}Sc_G^{0.33}$ dengan $Re_G$ pada $u_{Ge} + u_{Le}$, $k_L = 2\sqrt{D_L C_E u_{Le}/(\pi S)}$ dengan $C_E = 0.9$, dan luas efektif $a_e = F_{SE}F_t a_p$ dengan faktor peningkatan permukaan $F_{SE} = 0.35$ untuk lembaran logam timbul. Seksi terstruktur menggunakan model ini secara bawaan; packing acak yang meminta model ini kembali ke Robbins dan Onda dengan sebuah catatan.

###### Onda

Untuk packing acak tanpa konstanta perpindahan massa, HETP berasal dari korelasi Onda, Takeuchi, dan Okumoto untuk luas terbasahi, $k_L$ dan $k_G$, dengan $H_L = u_L/(k_L a_w)$, $H_G = u_V/(k_G a_w)$, $H_{OG} = H_G + \lambda H_L$, dan $\text{HETP} = H_{OG}\ln\lambda/(\lambda - 1)$, dengan $\lambda = K V/L$ adalah faktor stripping komponen yang berpindah ke uap pada tahap tersebut.

###### Aturan praktis dan pembasahan

HETP aturan praktis selalu dilaporkan di samping nilai model, seperti disarankan Kister : $1.5\,d_p$ untuk cincin Pall dan packing acak sejenis, $100/a + 4/12$ ft (dengan $a$ dalam ft$^2$/ft$^3$) untuk packing terstruktur, dan setidaknya diameter kolom di bawah 2 ft (persamaan Seader 6-116 sampai 6-118). Kecepatan cairan diperiksa terhadap laju pembasahan minimum material packing (keramik 0.15, logam teroksidasi 0.3, logam mengilap 0.9, plastik 1.2 mm/s). Tinggi bed sebuah seksi adalah jumlah HETP tahap-tahapnya, atau tinggi yang diberikan pengguna.

###### Katalog

Katalog packing memuat packing acak dan terstruktur dari Seader dan Henley Tabel 6.8 (luas spesifik, fraksi rongga, $F_p$, dan konstanta Billet dan Schultes) dan dari Perry’s Handbook Tabel 14-7a dan 14-7b ($F_p$ milik Kister dan Gill dan $F_{pd}$ milik Robbins), setiap baris dengan sumbernya, ditambah sisi korugasi dari Fair dan Bravo untuk packing terstruktur yang mereka ukur. Packing yang ditentukan pengguna menerima kolom isian yang sama, dengan sisi korugasi, sudut, dan faktor peningkatan permukaan untuk packing terstruktur.

##### Kolom berbasis laju

Dengan **Berbasis laju** (*Rate-based*) diaktifkan pada editor kolom, kolom rigorus mempertahankan solver tahap kesetimbangannya (Wang-Henke, Naphtali-Sandholm) tetapi mengambil efisiensi uap Murphree setiap komponen pada setiap tahap dari perpindahan massa, dan membiarkannya mengikuti solusi: kolom diselesaikan, mengevaluasi tahap-tahapnya dari laju alir, komposisi, dan properti yang baru ditemukannya, menyelesaikan lagi dengan efisiensi yang baru, dan mengulang sampai tidak ada efisiensi yang bergerak lebih dari toleransi (0.01 secara bawaan, paling banyak delapan putaran). Solver membawa efisiensi per komponen dalam persamaan kesetimbangannya, $y_{ij} = E_{ij} K_{ij} x_{ij} + (1 - E_{ij})\,y_{i+1,j}$, termasuk dalam Jacobian Naphtali-Sandholm. Geometri tray dan packing berasal dari kasus internal kolom yang disimpan di kolom; tahap di luar kasus adalah tray sieve standar (weir 50 mm, downcomer 12 %) pada diameter perkiraan kolom.

###### Tray

Efisiensi titik adalah $E_{OG,j} = 1 - \exp(-N_{OG,j})$ dengan $1/N_{OG,j} = 1/N_{G,j} + \lambda_j/N_{L,j}$ dan $\lambda_j = K_j V/L$ adalah faktor stripping komponen pada tahap (Perry’s Handbook , persamaan 14-132 sampai 14-142). Satuan transfer adalah yang ada pada AIChE Bubble-Tray Design Manual, $N_{G} = (0.776 + 4.57 h_w - 0.238 F_{va} + 104.8 Q_L/W_l)/\sqrt{Sc_G}$ dan $N_L = 19700\sqrt{D_L}\,(0.4 F_{va} + 0.17)\,t_L$ (SI, dengan $F_{va} = u_a\sqrt{\rho_V}$ pada luas aktif dan $t_L = h_L A_a/Q_L$), atau, untuk fasa gas pada tray sieve, Chan dan Fair, $k_G a = 316\sqrt{D_G}\,(1030 f - 867 f^2)/\sqrt{h_L}$ dengan $h_L$ dalam mm dan $f$ adalah fraksi flood dari evaluasi tray, $N_G = k_G a\,t_G$ dengan $t_G = (1 - \phi_e) h_L A_a/(\phi_e Q_G)$. Tinggi cairan jernih adalah milik Bennett, $h_L = \phi_e [h_w + C (Q_L/W_l\phi_e)^{0.67}]$ dengan densitas froth $\phi_e = \exp(-12.55 K_s^{0.91})$ dan $C = 0.5 + 0.438 e^{-137.8 h_w}$. Efisiensi tray Murphree diperoleh dari efisiensi titik dengan relasi pencampuran parsial Gerster dkk. (Seader dan Henley , persamaan 6-34 sampai 6-36), dengan bilangan Peclet $Pe = Z_L^2/(D_E t_L)$ dan difusivitas eddy AIChE $D_E = (3.93\times10^{-3} + 0.0171 u_a + 3.67 Q_L/W_l + 0.18 h_w)^2$. Jalur aliran yang panjang dengan sedikit pencampuran balik menghasilkan efisiensi Murphree di atas 1 (contoh Seader mencapai 1.25) dan kolom menerapkannya sebagaimana dihitung, dijaga antara 0.02 dan 3. Pada komponen yang dilucuti tahap (nilai uap kesetimbangannya di bawah uap yang datang dari tahap di bawah), efisiensi di atas 1 melampaui nilai tersebut, dan melewati $y_{n+1}/(y_{n+1} - y^*)$ fraksi keluaran akan menjadi negatif; solver menghentikan lonjakan itu pada setengah nilai kesetimbangan, sehingga komponen jejak tetap positif. Tinggi cairan jernih, satuan transfer, efisiensi titik, bilangan Peclet, dan efisiensi Murphree setiap tray tercantum dalam catatan tahap pada laporan properti.

###### Tahap berpacking

Tahap berpacking adalah irisan bed setinggi $H$ (tinggi tahapnya, yang ditetapkan evaluasi menjadi HETP). Untuk setiap komponen, model packing seksi tersebut (Onda, Billet dan Schultes, atau Rocha, Bravo, dan Fair) memberikan HETP dengan difusivitas dan faktor stripping komponen itu, irisan tersebut memuat $n_j = H/\text{HETP}_j$ tahap teoretis darinya, dan efisiensi Murphree ekuivalen adalah relasi Lewis yang dibalik, $E_j = (\lambda_j^{n_j} - 1)/(\lambda_j - 1)$ (sama dengan $n_j$ pada $\lambda_j = 1$), dijaga antara 0.02 dan 1.

###### Difusivitas

Jika seksi internal tidak memberikannya, difusivitas gas berasal dari Fuller, Schettler, dan Giddings, $D_{AB} = 1.013\times10^{-2}\,T^{1.75}(1/M_A + 1/M_B)^{1/2}/[P (v_A^{1/3} + v_B^{1/3})^2]$, digabungkan menjadi difusivitas setiap komponen melalui campuran dengan aturan Wilke dan Fairbanks, dan difusivitas cairan dari Wilke dan Chang dengan campuran sebagai pelarut (faktor asosiasi 2.6 jika air membawa lebih dari setengah mol). Volume molar pada titik didih adalah perkiraan Tyn dan Calus dari volume kritis, $V_b = 0.285 V_c^{1.048}$, dan volume difusi Fuller diambil sebesar 0.8 darinya, sehingga ini adalah nilai orde besaran; memasukkan difusivitas terukur pada seksi adalah cara untuk memperbaikinya. Efisiensi setiap putaran dan nilai komponen akhir tercantum dalam laporan properti kolom.

##### Validasi

Hidrolika tray mereproduksi Contoh 11.11 dari Towler dan Sinnott , pelat dasar kolom aseton-air (Tabel [13](#tab:internals_towler)). Perbedaannya berasal dari pembacaan diagram dalam buku dan pembulatan luasnya (buku membulatkan luas bersih menjadi 0.44 m$^2$ dan luas lubang menjadi 0.038 m$^2$).



<a id="tab:internals_towler"></a>



| Kuantitas                                      | Buku     | DWSIM      |
|:-----------------------------------------------|:---------|:-----------|
| Parameter aliran $F_{LV}$                    | 0.14     | 0.137      |
| $K_1$ pada jarak 0.5 m (diagram, pencocokan) | 0.075    | 0.078      |
| Kecepatan flooding, m/s                        | 3.38     | 3.49       |
| Crest weir $h_{ow}$, mm                      | 27       | 27.6       |
| $K_2$ pada 72 mm, kecepatan titik weep, m/s  | 30.6, 14 | 30.6, 14.5 |
| Kecepatan lubang, m/s                          | 29.7     | 30.3       |
| $C_0$, penurunan kering $h_d$, mm          | 0.84, 48 | 0.839, 50  |
| Head total $h_t$, mm                         | 138      | 141        |
| Backup downcomer $h_b$, mm                   | 221      | 223        |
| Waktu tinggal downcomer, s                     | 3.1      | 3.09       |
| Persen flood                                   | 76       | 75         |
| Entrainment $\psi$                           | 0.018    | 0.016      |
| Diameter untuk flood 85 %, m                   | 0.77     | 0.74       |

Tabel 13: Pelat sieve pada Contoh 11.11 Towler dan Sinnott: diameter 0.79 m, jarak 0.5 m, downcomer 12 %, weir 50 mm, lubang 5 mm pada 10 % luas aktif; uap 0.81 kg/s pada 0.72 kg/m$^3$, cairan 4.06 kg/s pada 954 kg/m$^3$, $\sigma$ = 57 mN/m.



Tinggi transisi Kister dan Haas sesuai dengan percobaan pertama contoh penentuan ukuran Kister (bagian 6.5 dari ): dengan lubang 0.5 in, luas lubang 10 %, dan 6.45 gpm per inci weir, nilai air adalah 0.937 in dalam buku dan 0.950 in di sini.

Implementasi Billet dan Schultes mereproduksi contoh terselesaikan dari Seader dan Henley (Tabel [14](#tab:internals_seader)). Pada Contoh 6.15, buku mencetak holdup 0.0128 untuk cincin mirip Pall 1.5 in, sedangkan persamaan 6-97 dan 6-101 miliknya sendiri dengan angka yang dinyatakan memberikan 0.0182; satuan transfer dalam tabel diperiksa dengan holdup buku sehingga persamaan 6-132 dan 6-133 dibandingkan secara tersendiri.



<a id="tab:internals_seader"></a>



| Kuantitas | Buku | DWSIM |
|:---|:---|:---|
| Cont. 6.12, holdup cincin Hiflow logam 50 mm, m$^3$/m$^3$ | 0.0637 | 0.0637 |
| Cont. 6.12, holdup Montz B1-200, m$^3$/m$^3$ | 0.0722 | 0.0721 |
| Cont. 6.14, cincin Bialecki logam 25 mm: kecepatan pembebanan, m/s | 1.46 | 1.463 |
| Cont. 6.14, kecepatan flooding, m/s | 2.09 | 2.09 |
| Cont. 6.14, holdup pada titik pembebanan | 0.0440 | 0.0440 |
| Cont. 6.14, faktor dinding $K_W$ | 0.944 | 0.945 |
| Cont. 6.14, penurunan tekanan kering dan teririgasi, Pa/m | 281, 331 | 282, 332 |
| Cont. 6.15, rasio luas antarmuka $a_{Ph}/a$ | 0.242 | 0.242 |
| Cont. 6.15, $H_L$, $H_G$, m | 0.26, 1.03 | 0.260, 1.031 |
| Cont. 6.15, $H_{OG}$, HETP, ft | 3.96, 4.73 | 3.97, 4.75 |

Tabel 14: Contoh Billet dan Schultes dari Seader dan Henley.



Untuk jalur Robbins, Contoh 6.13 pada buku yang sama mengevaluasi IMTP logam 1 in pada 70 % flood dan $F_{LV}$ = 0.092: diagram GPDC memberikan 0.88 inci air per kaki dan data pabrikan 0.63; Robbins memberikan 0.56, dan titik flood Kister dan Gill menempatkan kecepatan flooding pada 2.58 m/s terhadap 8.5 ft/s (2.59 m/s) yang dibaca buku dari diagram.

Properti tahap diambil dari kolom persis seperti yang dihitung oleh profil properti kolom itu sendiri; pengujian pada contoh distilasi ekstraktif memeriksa bahwa setiap tray di antara kondensor dan reboiler membawa kedua fasa dengan densitas, viskositas, dan tegangan permukaan yang fisik, dan bahwa seksi tray sieve yang ditentukan ukurannya untuk flood 80 % menempatkan tahap terburuknya pada nilai tersebut.

Titik keseimbangan tray katup mereproduksi contoh terselesaikan Klein (Contoh Ludwig 8-41): katup venturi gauge 16 dengan empat kaki dari baja karbon, $\rho_V = 1.91$ dan $\rho_L = 31.0$ lb/ft$^3$, memberikan 3.06 ft/s pada titik keseimbangan tertutup dan 8.01 ft/s pada titik keseimbangan terbuka serta penurunan kering 1.77 in cairan selama katup membuka, dengan faktor aerasi 0.61 pada $F_{va} = 1.04$. Prosedur Glitsch mereproduksi contoh desain manual itu sendiri (splitter C$_3$ pada jarak 20 in, uap pada 2.75 dan cairan pada 29.33 lb/ft$^3$): $CAF_0$ 0.395 dari diagram, kecepatan desain downcomer 170 gpm/ft$^2$, 68.6 % flood, penurunan kering 1.75 in melalui 534 unit V-1, 3.88 in secara total, dan backup 7.88 in. Tray bubble-cap mereproduksi tray teratas pada Contoh 8-36 Ludwig (menara finishing vakum 6 ft dengan 129 cap berukuran 3 7/8 in pada pusat 5.5 in, 50 slot 1/8 kali 1.5 in, seal statis 0.5 in): dengan jumlah cap yang ditata alat (132), $h_{pc}$ 0.11 terhadap 0.118 in, $h_s$ 0.61 terhadap 0.626 in, $h_{ow}$ 0.10 terhadap 0.099 in, gradien 0.09 terhadap 0.12 in, dan total 1.37 terhadap 1.50 in; alat ini, seperti buku, menemukan bukaan slot pada sisi yang rendah. Dengan relasi Dauphine termodifikasi, tray yang sama memberikan $h_r$ 0.063, $h_{ra}$ 0.045, dan $h'_s$ 0.031 in seperti buku, $C_w$ 0.18 terhadap 0.16, penurunan cap basah dalam 0.1 in dari 0.87 in milik buku, dan total dalam 0.2 in dari 1.53 in miliknya. Rocha, Bravo, dan Fair pada Mellapak 250Y pada refluks total dengan properti mirip sikloheksana / n-heptana pada 1 atm memberikan faktor-F flood sebesar 2.5 Pa$^{0.5}$, 212 Pa/m, dan holdup 0.08 pada $F = 2$, dan HETP 0.41 m terhadap aturan praktis 0.50 m. Perpindahan massa tray mereproduksi Contoh 12 dari Perry’s Handbook (tray sieve etilbenzena-stirena pada 74 % flood): $N_G$ 1.51, $N_L$ 18.6, dan efisiensi titik 0.75 menurut Chan dan Fair. Pada contoh distilasi ekstraktif, kolom berbasis laju menetapkan efisiensinya dalam beberapa putaran pada nilai dengan orde yang sama seperti milik O’Connell.

##### Model dinamis kolom

Geometri tray dan packing yang dituliskan evaluasi pada tahap adalah dasar yang dijalankan model dinamis kolom. Setiap tahap menampung isi (aliran material yang di-flash pada tekanan dan entalpinya sendiri), tahap kondensor berfungsi ganda sebagai drum refluks (volumenya adalah luas kolom dikalikan Bottom Spacing, cairannya keluar melalui relasi weir, sehingga Downcomer Length yang pendek dengan Tinggi Downcomer (*Downcomer Height*) sama dengan tinggi mati drum menghasilkan jalur refluks yang alirannya menjawab level drum dengan halus) dan, dalam formulasi kuasi-tunak, tahap reboiler berfungsi ganda sebagai sump (mempertahankan cairannya, volumenya adalah tinggi tahap ditambah Top Spacing, menerima beban reboiler dan memberikan produk bawah, seperti reboiler kettle atau termosifon terhadap dasar kolom). Level tahap, level sump, temperatur tahap, dan laju uap dan cairan yang dikirim setiap tahap ke atas dan ke bawah merupakan properti kolom (`Stage_LiquidLevel_i`, `Sump_LiquidLevel`, `Stage_Temperature_i`, `Stage_VaporFlow_i`, `Stage_LiquidFlow_i`) yang dapat dipantau integrator dan dibaca pengendali.

###### Uap kuasi-tunak

Dengan **Uap Kuasi-Tunak** (*Quasi-Steady Vapor*) diaktifkan, holdup cairan adalah keadaannya dan uap bukan: tahap mempertahankan uap yang ditampung volume bebasnya pada tekanannya dan mengirim sisanya ke atas dalam sub-langkah, disapu dari sump ke atas, sehingga perubahan boilup mencapai kondensor seketika, seperti pada kolom nyata ketika waktu transit uap jauh di bawah konstanta waktu cairan mana pun. Drum kondensor adalah satu-satunya keadaan tekanan, pada tekanan gelembung cairannya (sedikit di atasnya), dan setiap tahap di bawahnya berada pada tekanan drum ditambah penurunan kering uap melalui tray di atasnya dan head cairan pada tray tersebut, dari atas ke bawah, dari laju uap pada sub-langkah sebelumnya. Formulasi eksplisit (opsi dinonaktifkan) mengintegrasikan holdup uap setiap tray terhadap hukum aliran yang digerakkan tekanan, yang memiliki konstanta waktu milidetik pada kolom nyata dan tidak dapat dijalankan pada langkah apa pun yang akan dipilih pengguna. Langkah integrasi dibagi menjadi sub-langkah (**Diskretisasi langkah waktu**); sub-langkah satu detik sudah cukup setelah uap kuasi-tunak, karena konstanta waktu cairan sebuah tray berorde sepuluh detik.

###### Keadaan awal

Langkah dinamis pertama menanamkan holdup dari keadaan tunak: setiap tahap pada komposisi dan temperatur keadaan tunaknya, tray pada level yang melewatkan laju cairan keadaan tunak di atas weir, ruang uap penuh pada tekanan tahap, sump setengah penuh. Dengan **Kalibrasi Koefisien Tray** (*Calibrate Tray Coefficients*), koefisien penurunan tekanan tray kering setiap tray ditetapkan sehingga laju uap keadaan tunak melintasi lubangnya pada penurunan tekanan tahap keadaan tunak, dan kolom kemudian tetap di tempatnya jika tidak ada yang berubah, yaitu hal pertama yang diperiksa pada kolom dinamis mana pun.

###### Startup dari kolom kosong

Dengan **Mulai Kosong** (*Start Empty*), langkah pertama menanamkan kolom kosong: lapisan film cairan dengan komposisi umpan pada setiap tahap dan di sump (atau **Level Sump Awal**), pada **Tekanan Awal** (*Initial Pressure*) (selimut inert) dan **Suhu Awal** (*Initial Temperature*), tanpa uap dan tanpa aliran. Proses kemudian menjadi startup yang digerakkan jadwal seperti yang akan dilakukan operator: umpan dinyalakan, cairan jatuh melalui lubang tray yang belum ditahan uap (**Weeping Tray**: aliran orifis dari head cairan jernih melalui luas lubang, diskalakan oleh seberapa jauh penurunan tekanan kering uap kurang dari 0.4 head tersebut, titik weep Fair), beban reboiler naik bertahap setelah tahapnya tertutup, uap naik dan mengisi drum, refluks mulai pada level drum, kolom dibertekanan dari selimut sampai setpoint pengendali tekanan, dan pengendali level dialihkan dari manual ke otomatis oleh event (properti `ManualOverride` pengendali PID; dalam manual, pengendali menuliskan keluaran manualnya, nol secara bawaan, ke katup). **Tekanan Minimum** adalah tekanan yang tidak dapat dilampaui turun oleh drum, selimut inert atau ventilasi ke atmosfer; **Temperatur Pendingin** (*Coolant Temperature*) mencegah kondensor membuang panas dari holdup yang sudah lebih dingin daripada pendinginnya, dan tahap beban yang hanya menampung film cairan menghangat atau mendingin paling banyak 25 K per sub-langkah. Startup dan weeping sama-sama memerlukan uap kuasi-tunak. Kolom benzena-toluena dari pustaka kasus dijalankan dengan cara ini dari kolom kosong yang dingin sampai keadaan tunak desainnya dalam dua jam waktu simulasi.

##### Cakupan dan batas

Tray katup menggunakan penurunan tekanan kering Klein dan perluasan Bolles pada titik weep melalui titik keseimbangan tertutup, dengan kecepatan flooding dari Fair atau dari Kister dan Haas pada luas katup terbuka, atau prosedur Glitsch untuk tray Ballast V-1 dan V-4 satu lintasan; alokasi multilintasan Glitsch untuk luas downcomer dan diagram efisiensi trayinya tidak disertakan. Tray bubble-cap menggunakan metode Bolles dengan slot persegi panjang atau trapesium dan, sebagai alternatif, relasi Dauphine termodifikasi dengan koreksi cap basah; diagram gradien Bolles menurut jarak cap tidak disertakan, gradien berasal dari persamaan Davies yang menjadi dasar penggambarannya (atau dari pengguna). Model Rocha, Bravo, dan Fair memerlukan sisi korugasi, yang disediakan katalog untuk enam packing dan diperkirakan untuk sisanya; packing kasa menggunakan persamaan yang sama dengan faktor peningkatan permukaan lembaran logam. Kolom berbasis laju adalah model nonkesetimbangan melalui efisiensi komponen yang dihitung dari perpindahan massa pada setiap tahap, dengan kesetimbangan pada antarmuka yang tersirat oleh nilai K; model ini tidak menyelesaikan komposisi antarmuka dan persamaan film model Maxwell-Stefan, sehingga keterkaitan di antara fluks campuran multikomponen tidak terwakili. Iterasi dengan solver menuliskan efisiensi O’Connell untuk tray dan profil tekanan; iterasi ini tidak mengubah ukuran seksi di antara putaran.

#### Blok Pelatihan Operator (*Operator Training*) {#sec:ots_blocks}

Ekstensi Pelatihan Operator (*Operator Training*) menambahkan empat blok untuk pabrik dinamis yang dijalankan operator dari ruang kontrol: Flow-Through Exchanger, Quasi-Steady Column, Refrigeration System, dan Vapor Pressure Analyzer. Blok-blok ini hadir bersama Operator Training Simulator (OTS), yang merupakan bagian dari edisi Patreon untuk anggota Premium+, dan berfungsi pada flowsheet dinamis mana pun. Refrigeration System dan Vapor Pressure Analyzer diperbarui sebelum setiap langkah sesi OTS, sehingga pada proses dinamis di luar sesi, keduanya mempertahankan nilai dari perhitungan tunak terakhir. Blok-blok tersebut membuka editor yang sama, yang mencantumkan masukannya dan, di bawahnya, hasilnya.

##### Flow-Through Exchanger

Flow-Through Exchanger adalah penukar shell-and-tube atau kettle tanpa holdup, yang dievaluasi menurut UA-nya. Setiap sisi meneruskan aliran masukannya langsung, sehingga katup di hulu atau hilir menetapkan laju alir, dan penukar meneruskan tekanan peralatan di hilir kembali ke masukannya. Penukar ini dibuat untuk rangkaian gas, ketika holdup kecil pada penukar biasa di antara katup membuat aliran berosilasi.

###### Port:

Side 1 Inlet dan Side 1 Outlet, Side 2 Inlet dan Side 2 Outlet. Pada layanan Two Streams, sisi 1 adalah sisi panas dan memberikan panas ke sisi 2. Pada layanan Utility, hanya sisi 1 yang terhubung.

###### Dua aliran:

beban panas mengikuti relasi efektivitas-NTU berlawanan arah. Laju kapasitas panas setiap sisi adalah perubahan entalpinya di antara dua temperatur masukan dibagi selisih tersebut, sehingga gas yang mengembun atau cairan yang mendidih diambil bersama kalor latennya:


\[
C_h = \frac{w_h\,[h_h(T_h) - h_h(T_c)]}{T_h - T_c}, \qquad
C_c = \frac{w_c\,[h_c(T_h) - h_c(T_c)]}{T_h - T_c}, \qquad
Q = \varepsilon\, C_{\min} (T_h - T_c)
\]




\[
\varepsilon = \frac{1 - e^{-\mathrm{NTU}(1 - C_r)}}{1 - C_r\, e^{-\mathrm{NTU}(1 - C_r)}}, \qquad
\mathrm{NTU} = \frac{UA\,(1 - f)}{C_{\min}}, \qquad
C_r = \frac{C_{\min}}{C_{\max}}
\]


dengan $f$ adalah fouling. Jika sisi 1 tidak lebih panas daripada sisi 2, beban panas adalah nol.

###### Utility:

aliran bertukar panas dengan utilitas pada temperatur tetap $T_u$, seperti refrigeran mendidih dalam kettle atau media pemanas, dan tidak dapat melewati temperatur itu:


\[
Q_{\max} = w\,[h(T) - h(T_u)], \qquad
Q = Q_{\max}\left[1 - e^{-UA(1-f)(T - T_u)/Q_{\max}}\right] a
\]


dengan $a$ adalah ketersediaan utilitas. Pengendali temperatur dapat membatasi beban panas melalui Duty Demand, seperti katup refrigeran pada chiller. Sampai ada yang menuliskan Duty Demand, beban panas tidak dibatasi. Refrigeration System yang mencantumkan penukar tersebut sebagai anggota menuliskan temperatur evaporasinya ke Utility Temperature pada setiap langkah.







| **Masukan** | **Bawaan** | **Deskripsi** |
|:---|:---|:---|
| Service | Two Streams | Two Streams atau Utility |
| UA | 50000 W/K | Koefisien keseluruhan dikalikan luas |
| Fouling | 0 | UA yang digunakan adalah UA (1 $-$ Fouling), dari 0 sampai 0.95 |
| Pressure Drop 1, 2 | 0 | Pada setiap sisi |
| Utility Temperature | $-$<!-- -->34 $^\circ$C | Layanan Utility |
| Duty Demand | tidak dibatasi | Layanan Utility: beban panas terbanyak yang diambil utilitas |
| Availability | 1 | Layanan Utility: 1 normal, 0 hilang |



Hasilnya adalah Duty (positif jika panas meninggalkan sisi 1) dan Effectiveness.

##### Quasi-Steady Column

Quasi-Steady Column adalah kolom tray untuk pabrik dinamis, absorber atau absorber dengan reboiler, yang diselesaikan DWSIM secara rigorus dari waktu ke waktu. Salinan privat kolom, dengan solver Napthali-Sandholm untuk absorber dan solver Inside-Out dengan reboiler, diselesaikan lagi dari umpan saat ini setiap Refresh Interval waktu simulasi, atau lebih cepat jika umpan total, tekanan atas, atau beban reboiler berubah lebih dari 5 % (tetapi tidak lebih sering daripada setiap 5 s). Penyelesaian berjalan di luar thread integrasi, sehingga pabrik terus bergerak sementara kolom diselesaikan. Di antara solusi, setiap langkah membagi setiap senyawa dari umpan antara uap atas dan produk bawah dengan fraksi dari solusi terakhir, dan keluaran mengikuti solusi baru dengan lag orde pertama, yaitu Konstanta Waktu (*Time Constant*), yang mewakili inersia tray.

###### Port:

empat masukan umpan, masing-masing ke tahap yang dicantumkan Feed Stages untuknya (0 adalah tray teratas), keluaran uap atas, dan keluaran produk bawah.

###### Kondensor, drum, dan sump:

kondensor dan drum refluks tidak berada di dalam kolom. Uap atas menuju drum pabrik itu sendiri, dan refluks kembali sebagai umpan ke tahap teratas. Jika Anda menetapkan Beban Panas Kondensor (*Condenser Duty*), kolom mengambil panas tersebut dari uap atas sebelum meninggalkan kolom, tanpa holdup, sehingga loop temperatur pada drum dapat memanipulasinya, dan Condenser Coolant Temperature mencegah uap atas didinginkan di bawah temperatur pendingin. Jika Anda menetapkan Sump Volume, produk bawah masuk ke sump di bawah tray: keluaran produk bawah membawa apa yang ditarik katup di hilir, pada tekanan dasar ditambah head cairan, dan level sump naik dan turun sesuai selisihnya.

###### Tekanan:

pada proses dinamis, kolom mengambil tekanan atasnya dari aliran keluaran atas, yang dituliskan drum di hilir, dan memberikan setiap umpan tekanan tahapnya.

###### Reboiler:

jika Anda menetapkan Reboiler menjadi Yes, tahap bawah menjadi reboiler, dan kolom diselesaikan sebagai absorber dengan reboiler. Reboiler mendapatkan beban panas dari katup pemanasnya, yaitu Maximum Duty dikalikan Heating Valve Opening dikalikan Heating Availability, sehingga loop temperatur memanipulasi bukaan, dan malfungsi Heating medium loss menurunkan ketersediaan. Ketika perhitungan tunak berjalan dengan Steady Bottom Temperature, kolom memenuhi temperatur tersebut dan menentukan ukuran katup pemanas: jika Maximum Duty adalah nol, nilainya menjadi dua kali beban panas yang ditemukan, dan bukaan mengambil nilai yang memberikan beban panas tersebut. Ketika Anda menyalakan atau mematikan reboiler, kolom membuang solusi terakhirnya dan menyelesaikan lagi dari awal.

###### Tray tanpa cairan:

jika refluks hilang, tray di antara bagian atas dan umpan berikutnya di bawahnya mengering, dan solver rigorus tidak dapat menyelesaikan tray tanpa cairan. Kolom kemudian menyelesaikan seksi di bawahnya saja, dengan tray kering pada temperatur uap yang melewatinya, dan status menyatakan tahap mana yang kering. Dengan reboiler, jika seksi itu gagal pada beban panas saat ini, kolom mempertahankan temperatur bawah saat ini, yang kemudian digerakkan oleh loop temperatur bawah.







| **Masukan** | **Bawaan** | **Deskripsi** |
|:---|:---|:---|
| Stages | 10 | Tray, termasuk reboiler |
| Reboiler | No | Yes menjadikan tahap bawah sebagai reboiler |
| Feed Stages | 0,9 | Tahap setiap masukan, dipisahkan koma |
| Top Pressure, Pressure Drop | 20 bar, 0.2 bar | Untuk perhitungan tunak |
| Refresh Interval | 20 s | Waktu simulasi antar solusi |
| Time Constant | 120 s | Lag keluaran setelah sebuah solusi |
| Steady Bottom Temperature | 0 (off) | Temperatur bawah perhitungan tunak |
| Maximum Duty | 0 | Beban reboiler dengan katup terbuka penuh |
| Heating Valve Opening | 50 % | Dimanipulasi oleh loop temperatur bawah |
| Heating Availability | 1 | 1 normal, 0 hilang |
| Condenser Duty | 0 (tidak ada) | Panas yang diambil dari uap atas |
| Condenser Coolant Temperature | 0 (tanpa batas) | Temperatur terendah uap atas |
| Sump Volume, Height, Initial Level | 0, 1 m, 0.5 m | Sump di bawah tray |
| Solver | otomatis | Solver kolom privat |
| Property Package | otomatis | Paket umpan pertama jika kosong |



Hasilnya adalah temperatur atas dan bawah, beban reboiler, laju alir uap atas dan produk bawah, beban kondensor yang diterapkan, level sump, temperatur setiap tahap, waktu solusi terakhir, dan status kolom. Kolom menyimpan solusi terakhirnya dalam berkas simulasi, sehingga pabrik yang Anda muat mulai dari solusi tersebut.

##### Refrigeration System

Refrigeration System adalah paket refrigerasi mekanis (kompresor sekrup, kondensor, dan akumulator) seperti yang dilihat proses. Evaporator yang dilayaninya mengambil panas pada temperatur evaporasi, dan selama kompresor yang berjalan dapat menanggung beban, temperatur itu tetap pada nilai desainnya. Jika beban di atas yang dapat ditanggung, karena kompresor trip atau proses membawa lebih banyak panas, refrigeran di dalam kettle menghangat, dan temperatur evaporasi naik:


\[
\frac{dT_{\mathrm{evap}}}{dt} = \frac{Q_{\mathrm{load}} - n_{\mathrm{running}}\,Q_{\mathrm{compressor}}}{C_{\mathrm{inventory}}}
\]


sehingga evaporator kehilangan beban panas sampai beban dan kapasitas bertemu lagi. Ketika kompresor dijalankan lagi, temperatur turun dengan cara yang sama. Temperatur tetap berada di antara nilai desain dan 15 $^\circ$C.

Blok ini tidak memiliki port. Members mencantumkan, dipisahkan koma, tag unit yang dilayaninya: Flow-Through Exchanger pada layanan Utility dan Quasi-Steady Column dengan kondensor. Sebelum setiap langkah, blok menjumlahkan beban panas unit-unit tersebut sebagai beban dan menuliskan temperatur evaporasi ke Utility Temperature atau Condenser Coolant Temperature milik unit tersebut.







| **Masukan** | **Bawaan** | **Deskripsi** |
|:---|:---|:---|
| Members |  | Tag unit yang dilayani |
| Compressors Installed | 2 | Dari 1 sampai 6 |
| Compressor $i$ Running | 1, 0 | 1 menjalankan kompresor, 0 menghentikannya |
| Capacity per Compressor | 820 kW | Pada temperatur evaporasi desain |
| Design Evaporating Temperature | $-$<!-- -->34 $^\circ$C |  |
| Inventory Heat Capacity | 7.5 MJ/K | Refrigeran di dalam kettle dan pipa |



Hasilnya adalah temperatur evaporasi, beban dan kapasitas refrigerasi, dan jumlah kompresor yang berjalan. Faceplate blok memiliki tombol start dan stop untuk setiap kompresor. Malfungsi Refrigeration compressor trip menghentikan kompresor, dan trainee hanya dapat menjalankannya lagi setelah instruktur menghapus kesalahan tersebut.

##### Vapor Pressure Analyzer

Vapor Pressure Analyzer adalah analyzer on-line pada aliran produk, seperti yang mengawasi tekanan uap C5+ atau LPG pada pabrik gas. Sekali per siklus, analyzer mengambil komposisi aliran, mencari tekanan titik gelembungnya pada temperatur acuan, dan menahan hasilnya sampai siklus berikutnya, seperti analyzer sampling atau hasil laboratorium. Hasilnya adalah tekanan uap sebenarnya pada temperatur acuan, dan bukan tekanan uap Reid dari pengujian standar. Sebuah transmitter membaca properti Tekanan Uap (*Vapor Pressure*) pada blok, sehingga analyzer dapat memberi umpan ke alarm, tren, dan sasaran sebuah latihan.

Blok ini tidak memiliki port: Sample Stream mengambil tag aliran yang disampelnya.







| **Masukan**           | **Bawaan**       | **Deskripsi**                   |
|:----------------------|:-----------------|:--------------------------------|
| Sample Stream         |                  | Tag aliran yang disampel        |
| Reference Temperature | 37.8 $^\circ$C | 100 $^\circ$F                 |
| Cycle Time            | 180 s            | Hasil berubah sekali per siklus |



