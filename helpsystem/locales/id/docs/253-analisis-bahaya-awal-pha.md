# Analisis Bahaya Awal (PHA)

#### Ikhtisar {#ikhtisar-72}

Analisis bahaya awal (PHA, disebut APR di Brasil) menanyakan apa yang disimpan di pabrik, bagaimana hal itu dapat keluar, dan apa yang terjadi pada manusia, bangunan, dan peralatan di sekitarnya ketika hal itu terjadi. Setiap baris lembar kerjanya adalah hipotesis kecelakaan: kebocoran dengan ukuran tertentu dari item tertentu, dengan penyebabnya, cara operator mendeteksinya, efeknya, frekuensinya, tingkat keparahannya, dan risiko yang diberikan oleh pasangan tersebut. Pedoman CCPS \[1\] menjelaskan metodenya.

Tim PHA biasanya mengisi efek dan frekuensi berdasarkan pengalaman. PHA pada DWSIM menghitungnya dari diagram alir. PHA mengambil hold-up dan kondisi setiap bejana dan lini dari simulasi, membuka lubang standar pada keduanya, menjalankan model pelepasan dan efek, dan menuliskan lembar kerja dari hasilnya. Jika diagram alir memiliki model pabrik 3D, DWSIM mengetahui letak setiap item, sehingga juga memberi tahu bangunan mana yang dicapai suatu efek, area mana yang berbahaya, apakah air pemadam mencapai setiap item, dan apakah orang dapat berjalan keluar. Jendela 3D menampilkan setiap hasil ini di atas pabrik. Apa pun yang diusulkan DWSIM adalah draf: tim membaca lembar kerja, mengubah bagian yang tidak disetujuinya, dan memeringkat rekomendasi.

PHA merupakan bagian dari DWSIM Patreon, level 3 (Premium+), pada antarmuka Klasik dan antarmuka lintas platform. Setelah langganan aktif, menu **Keselamatan** (*Process Safety*) memiliki entri **Preliminary Hazard Analysis (PHA)**. Satu diagram alir memiliki satu PHA, yang disimpan di dalam berkas simulasi. DWSIM menyimpan PHA pada diagram alir setiap kali tim mengubahnya, dan **Simpan** (*Save*) di bagian atas melakukan hal yang sama sesuai permintaan; berkas simulasi tetap harus disimpan agar PHA tersimpan. Label jendela berbahasa Inggris, dan daftar **Bahasa** (*Language*) di bagian atas menuliskan teks yang dihasilkan (bahaya, penyebab, efek, dan rekomendasi) dalam bahasa Inggris atau dalam bahasa Portugis.

#### Jendela

Tombol di bagian atas adalah **Susun inventaris** (*Build the inventory*), **Simpan**, dan **Ekspor ke Excel...** (*Export to Excel...*), dan tombol **Petunjuk** (*Hints*) di sebelahnya menampilkan dan menyembunyikan panel petunjuk di sisi kanan tab (bagian [Petunjuk dan Tinjauan](#sec:pha_hints)). Garis abu-abu di bagian bawah jendela menyatakan posisi studi: item, hipotesis kecelakaan, dan berapa banyak yang berada pada setiap kategori risiko setelah rekomendasi. Tab terbagi menjadi lima kelompok, sesuai urutan kerja (tabel [1](#tab:pha_tabs)). Ketika bagian ini menyebut sebuah tab, tab tersebut berada di dalam kelompoknya.



<a id="tab:pha_tabs"></a>



| **Grup** | **Tab** | **Isinya** |
|:---|:---|:---|
| Pabrik | Inventaris, Area, Data senyawa | Apa yang dimuat pabrik dan di mana |
| Pelepasan dan efek | Pelepasan, Efek, Bangunan | Apa yang dapat bocor, seberapa jauh efeknya mencapai, dan bangunan mana yang dicapainya |
| Tata letak | Denah tata letak, Area berbahaya, Penempatan bangunan, Cakupan pemadam, Jalur evakuasi | Studi yang bergantung pada posisi peralatan dan bangunan |
| Risiko | Lembar kerja PHA, Matriks risiko | Hipotesis kecelakaan dengan frekuensi, tingkat keparahan, dan risikonya |
| Pengaturan |  | Asumsi studi |

Tabel 1: Kelompok tab pada jendela PHA.



Ketika tabel pada jendela lebih lebar daripada ruang yang dimilikinya, tabel bergulir ke samping dan menjaga header kolomnya tetap utuh. Pada layar yang lebih sempit daripada 1400 piksel, jendela terbuka dengan panel petunjuk tersembunyi, sehingga tabel memiliki seluruh lebar.

#### Inventaris, Area, dan Data Senyawa

Jendela terbuka pada tab **Inventaris** (*Inventory*). Ketika studi baru, tekan **Susun inventaris**: DWSIM membaca diagram alir, membaginya menjadi item, dan menjalankan setiap model studi. Baris status di bagian bawah menunjukkan kapan inventaris disusun. Tekan tombol itu lagi setiap kali diagram alir atau situs 3D berubah, sehingga PHA mengikuti kondisi yang baru.

Tabel memiliki satu baris per item. Sebuah bejana adalah item, demikian pula setiap lini pada model pabrik 3D yang keluar darinya. Untuk setiap item, DWSIM memberikan volumenya, cairan dan uap yang dimuatnya, berapa banyak yang mudah terbakar atau beracun, tekanan dan temperaturnya, energi yang tersimpan oleh tekanan, serta bahaya yang ditemukannya. Jika DWSIM harus mengestimasi volume (misalnya lini yang panjangnya berasal dari tata letak 3D), DWSIM menandai volume tersebut dengan tanda bintang. Ketika Anda memilih sebuah baris, panel di bawahnya menjelaskan setiap bahaya dengan angka item tersebut, dan tabel di sebelah kanan mencantumkan senyawa pada item dan kelasnya.



<a id="fig:pha_inventory"></a>
![Tab Inventaris pada contoh: 12 item dalam 2 area memuat 1945 kg, seluruhnya mudah terbakar.](images/screens_pha/pha_00_inventory.png)

*Gambar 1: Tab Inventaris pada contoh: 12 item dalam 2 area memuat 1945 kg, seluruhnya mudah terbakar.*



Tab **Area** mengelompokkan item. Area adalah node studi HAZOP (bagian [§](254-studi-hazop.md#sec:hazop)): jika diagram alir memiliki studi HAZOP, PHA mengambil node dari studi pertama, dan jika tidak, PHA mengambil node yang diusulkan DWSIM. Daftar **Area** pada tab Pengaturan (*Settings*) memilih studi lain atau node yang diusulkan. Lembar kerja, denah tata letak, dan jalur evakuasi memakai area tersebut.

Model efek memerlukan batas mudah terbakar, titik nyala, dan temperatur swa-nyala setiap senyawa, dan model toksik memerlukan batas paparan dan konstanta probit. Tab **Data senyawa** (*Compound data*) menampilkannya beserta sumbernya. Nilainya berasal dari tabel yang disertakan dengan DWSIM (NIOSH, EPA AEGL, DOE PAC, dan PubChem), dan probit berasal dari Green Book Belanda \[2\]. Tabel membiarkan ERPG AIHA kosong, karena AIHA melisensikannya hanya untuk penggunaan nonkomersial. Ketik nilai pada sel untuk menggantikan nilai tabel bagi diagram alir ini, dan kosongkan sel untuk mengembalikan nilai tabel.

#### Pelepasan

Tab **Pelepasan** (*Releases*) membuka lubang standar pada setiap item: kebocoran kecil sebesar 6.4 mm, kebocoran sedang sebesar 25 mm, kebocoran besar sebesar 102 mm, dan rupture (406 mm, atau diameter dalam lini jika lebih kecil). Bejana bocor dari ruang gas dan ruang cairnya, dan lini bocor dari satu titik. Untuk setiap lubang, DWSIM memberikan fasa yang keluar, laju, tekanan pada lubang ketika aliran tercekik, inventaris yang dapat keluar, berapa lama waktunya, umpan yang terus masuk, dan tipe pelepasan. Gas atau fluida dua fasa melewati nozel kesetimbangan homogen pada paket properti, sehingga laju dan flash pada lubang berasal dari termodinamika yang sama dengan diagram alir. Cairan mengikuti Bernoulli dengan tinggi statiknya, lalu mengalami flash. Pelepasan bersifat seketika ketika melepaskan 4536 kg dalam waktu kurang dari 3 menit (API RP 581 \[3\]).

Kolom terakhir adalah frekuensi pelepasan per tahun, dari tabel Purple Book Belanda \[4\]: tabel 3.3 untuk bejana dan tabel 3.7 untuk lini. Purple Book tidak memberikan frekuensi pada lubang sedang dan besar pada bejana, sehingga baris tersebut memiliki frekuensi nol. DWSIM tetap menghitung efeknya, tetapi efek tersebut tidak dihitung dalam risiko dan tidak menjadi baris lembar kerja.

#### Efek

Tab **Efek** (*Effects*) mengikuti setiap pelepasan pada setiap kasus cuaca. Penyalaan seketika menghasilkan jet fire (Chamberlain), pool fire, atau fireball (Yellow Book \[5\]). Penyalaan tertunda membakar awan sebagai flash fire hingga batas mudah terbakar bawahnya, dan bagian awan di antara kedua batas meledak (TNO multi-energy). Jika fluida bersifat toksik, awan mencapai batas toksik senyawanya yang terburuk. Tab Pengaturan mendefinisikan kasus cuaca.

Untuk setiap efek, tabel memberikan model, ukuran nyala, kolam atau fireball, massa yang terlibat, jarak ke level studi (37.5, 12.5, dan 5 kW/m$^{2}$ untuk panas, 0.3, 0.1, dan 0.03 bar untuk over-tekanan, LFL dan setengahnya untuk awan), jarak ke letalitas 1 % dan 50 %, tingkat keparahan, dan frekuensi. Kolom **Catatan** (*Notes*) menjelaskan hasilnya, misalnya mengapa efek memiliki tingkat keparahan tersebut.



<a id="fig:pha_effects"></a>
![Tab Efek, dengan fireball dari kebocoran besar ruang gas V-100 terpilih.](images/screens_pha/pha_04b_effects_fireball.png)

*Gambar 2: Tab Efek, dengan fireball dari kebocoran besar ruang gas V-100 terpilih.*



Pilih sebuah baris dan tekan **Tampilkan dalam 3D** (*Show in 3D*), atau klik ganda baris, untuk melihat efeknya pada jendela 3D. Jika jendela 3D tidak terbuka, DWSIM membukanya. Jendela menggambar nyala, kolam, fireball, atau awan pada item yang bocor, menempatkan cincin pada tanah di level studi, dan menuliskan nama efek di atasnya (gambar [3](#fig:pha_3d_fireball)). Efek tetap berada di jendela hingga Anda menampilkan efek lain atau menekan **Bersihkan tampilan 3D** (*Clear the 3D view*). Awan melayang ke arah yang diberikan oleh **Wind toward, in the 3D drawings** pada tab Pengaturan, dalam derajat dari sumbu +X model 3D dan berlawanan arah jarum jam.



<a id="fig:pha_3d_fireball"></a>
![Fireball dari kebocoran gas besar V-100 pada jendela 3D, dengan cincin 37.5, 12.5, dan 5 kW/m<span class="math inline">\(^{2}\)</span>.](images/screens_pha/pha_3d_fireball.jpg)

*Gambar 3: Fireball dari kebocoran gas besar V-100 pada jendela 3D, dengan cincin 37.5, 12.5, dan 5 kW/m<span class="math inline">\(^{2}\)</span>.*



#### Situs, Bangunan, dan Denah Tata Letak

PHA menempatkan efek pada pabrik dengan model pabrik 3D, yang DWSIM bangun dari diagram alir. Bangunan, hidran, titik kumpul, dan pagar berasal dari situs pada jendela 3D, tempat bilah pembangunan menempatkannya. PHA mengambil efek pada setiap bangunan dan penempatannya, menghitung aliran selang setiap Hidran Kebakaran (*Fire Hydrant*), mengambil setiap Titik Kumpul (*Assembly Point*) sebagai titik kumpul jalur evakuasi, dan mengambil pagar sebagai batas situs serta gerbangnya sebagai jalan keluar. Setelah situs berubah, tekan **Susun inventaris** lagi agar studi membacanya.

Tab **Bangunan** (*Buildings*) mencantumkan, untuk setiap bangunan, setiap efek yang mencapainya, dimulai dari yang terburuk. Kolom memberikan kebocoran, efek, cuaca, jarak dari kebocoran ke bangunan, efek pada bangunan (panas, over-tekanan, atau konsentrasi), peluang kematian bagi orang di dalam dan di luar, serta peluang kerusakan berat pada bangunan akibat ledakan.

Tab **Denah tata letak** (*Plot plan*) menggambar pabrik dari atas, dengan peralatan dan lini model pabrik 3D serta bangunan dan pagar situs. Tombol di bagian atas memilih apa yang ditampilkan (tabel [2](#tab:pha_plot)), dan **Simpan PNG...** (*Save PNG...*) menuliskan gambar ke berkas. Pada setiap mode, bangunan yang diberi garis tepi merah dicapai dengan letalitas 1 % atau kerusakan berat.



<a id="tab:pha_plot"></a>



| **Tombol** | **Yang digambar** |
|:---|:---|
| Ikhtisar | Letalitas 1 % terjauh setiap item, pada semua kebocorannya yang memiliki frekuensi dan semua kasus cuaca |
| Efek yang dipilih pada tab Efek | Level dan letalitas 1 % dari efek yang dipilih pada tab Efek |
| Area berbahaya | Zona klasifikasi area berbahaya |
| Penempatan bangunan | Bangunan yang diwarnai menurut keputusannya dan zona 1 API RP 753 |
| Cakupan air pemadam | Jangkauan hidran, monitor, dan sistem semprot, serta status setiap item |
| Jalur evakuasi | Jalur dari setiap bangunan dan area proses ke titik kumpul |

Tabel 2: Mode denah tata letak.





<a id="fig:pha_plot"></a>
![Denah tata letak satu efek: fireball dari kebocoran gas besar V-100, dengan bangunan dan pagar situs.](images/screens_pha/pha_06_plot_effect.png)

*Gambar 4: Denah tata letak satu efek: fireball dari kebocoran gas besar V-100, dengan bangunan dan pagar situs.*



#### Area Berbahaya

Tab **Area berbahaya** (*Hazardous areas*) mengklasifikasikan pabrik menurut IEC 60079-10-1 \[6\]. Sumber pelepasan adalah flange, sambungan instrumen, batang katup, dan seal setiap item, seluruhnya berderajat sekunder (kebocoran yang hanya terjadi pada operasi abnormal). Untuk setiap sumber, DWSIM mengambil lubang pada lampiran B, menghitung laju pelepasan fluida pada kondisi item, lalu pelepasan karakteristiknya. Kecepatan ventilasi pada lampiran C memberikan pengenceran (tinggi, sedang, atau rendah), dan pengenceran serta ketersediaan ventilasi memberikan zona (lampiran D). Kurva pada gambar D.1 yang sesuai dengan pelepasan (jet, difusif, atau gas berat) memberikan jangkauan zona. Kolom **Catatan** menjelaskan pilihan standar, dan tab Pengaturan memuat koefisien pelepasan, faktor keselamatan pada LFL, ketersediaan ventilasi, dan apakah pabrik menghalangi angin.

**Tampilkan zona dalam 3D** (*Show the zones in 3D*) menggambar setiap Zona 2 sebagai volume kuning di sekitar sumbernya. Klasifikasi ini adalah usulan pertama untuk gambar klasifikasi area. Tim tetap memeriksa ventilasi, derajat setiap sumber, dan zona yang tumpang tindih, sebagaimana diminta standar.

#### Penempatan Bangunan

Tab **Penempatan bangunan** (*Building siting*) memeriksa setiap bangunan pada situs 3D terhadap setiap skenario yang memiliki frekuensi, sebagaimana diminta API RP 752 \[7\] (bangunan permanen) dan API RP 753 \[8\] (bangunan portabel). Untuk setiap bangunan, DWSIM mencari over-tekanan, panas, dan dosis toksik terburuk, risiko individu bagi orang di dalam per tahun, potensi kehilangan nyawa (PLL) bangunan, dan suatu keputusan. Kerentanan ledakan berasal dari kurva API RP 752 (2003) dan CIA, sebagaimana direproduksi AIGA 093/16 \[9\]. Kriterianya adalah kriteria HSE \[10\]: risiko individu di atas $10^{-3}$ per tahun tidak dapat ditoleransi, dan di bawah $10^{-6}$ per tahun secara umum dapat diterima. Di antara keduanya, risiko harus diturunkan sejauh yang secara wajar dapat dilaksanakan (ALARP).

Kolom pertama menjelaskan setiap bangunan, dan Anda dapat mengeditnya: konstruksi (API B1, trailer kayu, hingga API B5, bangunan tahan ledakan), apakah bangunan portabel, jumlah penghuni, jam per minggu bangunan ditempati, dan jam per minggu setiap orang berada di dalamnya. DWSIM mengusulkan nilai untuk setiap jenis bangunan. Kolom **Alasan** (*Reasons*) menjelaskan setiap keputusan, dan kolom **Pindahkan** (*Move away*) menyatakan seberapa jauh lagi dari pabrik bangunan harus berdiri agar mencapai $10^{-6}$ per tahun.



<a id="fig:pha_siting"></a>
![Tab Penempatan bangunan pada contoh.](images/screens_pha/pha_08_siting.png)

*Gambar 5: Tab Penempatan bangunan pada contoh.*



**Tampilkan bangunan dalam 3D** (*Show the buildings in 3D*) mewarnai bangunan pada situs menurut keputusannya: hijau ketika risiko dapat diterima, kuning tua untuk ALARP, oranye ketika bangunan harus diperkuat, merah ketika harus dipindahkan, dan abu-abu ketika bangunan tidak ditempati. Setiap bangunan membawa label dengan keputusan dan risiko individunya.

#### Cakupan Air Pemadam

Tab **Cakupan pemadam** (*Fire coverage*) memeriksa hidran, hose reel, monitor, dan nozel semprot pada jaringan air pemadam diagram alir serta hidran pada situs 3D terhadap item dan kebakaran PHA. Untuk setiap item, DWSIM mencari panas terburuk yang diberikan kebakaran item lain dan kebakarannya sendiri padanya. Ketika panas melampaui ambang pendinginan, item memerlukan air pendingin pada permukaannya. Ketika panas melampaui 32 kW/m$^{2}$, aliran selang tidak cukup, dan item memerlukan sistem semprot air tetap. DWSIM kemudian menghitung aliran dari hidran dan monitor yang mencapai item, sepanjang jalur selang yang sebenarnya dan dengan jangkauan pancaran.

Tabel di tengah memberikan air pemadam setiap kebakaran yang memiliki frekuensi: pendinginan setiap item yang dipanaskannya di atas ambang, ditambah aliran selang. Yang terbesar adalah kebutuhan rancangan pabrik, dan tabel menyorotinya. Tabel terakhir mencantumkan outlet yang disarankan DWSIM: sebuah hidran untuk item dengan aliran yang terlalu sedikit, sebuah monitor di tempat kebakaran terlalu panas bagi awak selang, dan sistem semprot untuk item yang memerlukan pendinginan tetap. **Tampilkan cakupan dalam 3D** (*Show the coverage in 3D*) menggambar jangkauan setiap hidran sebagai lingkaran biru pada tanah dan mewarnai item menurut statusnya.



<a id="fig:pha_coverage"></a>
![Tab Cakupan pemadam pada contoh, dengan air pemadam setiap kebakaran dan outlet yang disarankan.](images/screens_pha/pha_09_coverage.png)

*Gambar 6: Tab Cakupan pemadam pada contoh, dengan air pemadam setiap kebakaran dan outlet yang disarankan.*



PHA dan jaringan air pemadam pabrik, yang merupakan jaringan pipa DWSIM, berbagi hasilnya melalui diagram alir. **Send to the fire network** menuliskan kebakaran PHA, outlet yang dibuka setiap kebakaran beserta aliran-alirannya, dan saran ke dalam diagram alir. Pada jendela **Fire Protection** jaringan pipa, **Plant from the 3D Model** menggambar area pabrik model 3D pada denah jaringan, **Add PHA Suggestions** menambahkan setiap outlet yang disarankan dengan cabang baru dari node terdekat, dan **Import PHA Fires** mengubah setiap kebakaran PHA menjadi skenario jaringan, dengan outlet kebakaran tersebut terbuka pada aliran yang diperlukannya. Ketika Anda menyusun inventaris PHA lagi setelah ini, cakupan menghitung outlet jaringan dan aliran terselesaikannya.

#### Jalur Evakuasi

Tab **Jalur evakuasi** (*Escape routes*) menggerakkan orang dari setiap bangunan yang ditempati dan setiap area proses ke titik kumpul pada situs 3D. Jalur mengitari peralatan, bangunan, dan pagar, dan keluar dari situs melalui gerbang. DWSIM menghitung jalur tanpa bahaya apa pun, lalu pada setiap zona bahaya yang menyentuh pos atau jalurnya: panas kebakaran di atas 4.73 kW/m$^{2}$ (batas Standar API 521 \[11\] bagi orang yang menyelamatkan diri), fireball, atau awan mudah terbakar atau toksik yang digambar dengan angin berembus menuju pos. Orang berjalan dengan 1.2 m/s setelah 60 s untuk merespons. Setiap jalur berakhir dengan sebuah status (tabel [3](#tab:pha_escape)).



<a id="tab:pha_escape"></a>



| **Status** | **Artinya** |
|:---|:---|
| Bebas | Jalur tidak menyentuh zona bahaya apa pun |
| Memutar | Jalur mengitari zona, dan kolom Memutar menyatakan seberapa lebih panjang jalur tersebut |
| Melintasi zona | Satu-satunya jalur melintasi zona |
| Tidak ada waktu keluar | Orang mulai di dalam zona dan memerlukan waktu lebih lama untuk keluar daripada yang diberikan efek |
| Tidak ada titik kumpul yang aman | Zona mencakup setiap titik kumpul |
| Berlindung di bangunan | Orang tetap berada di bangunan selama fireball atau awan lewat, dan penempatan bangunan menghitung risikonya |

Tabel 3: Status jalur evakuasi.



**Tampilkan jalur dalam 3D** (*Show the routes in 3D*) menggambar jalur di atas situs: hijau untuk jalur tanpa bahaya, oranye untuk jalur memutar, dan merah untuk jalur yang melintasi zona atau keluar terlalu terlambat. Tombol **Jalur evakuasi** pada denah tata letak menggambar jalur yang sama dari atas (gambar [7](#fig:pha_escape)).



<a id="fig:pha_escape"></a>
![Jalur evakuasi pada contoh di denah tata letak.](images/screens_pha/pha_06_plot_escape.png)

*Gambar 7: Jalur evakuasi pada contoh di denah tata letak.*



#### Lembar Kerja dan Matriks Risiko

Tab **Lembar kerja PHA** (*PHA worksheet*) memiliki satu baris per hipotesis kecelakaan: setiap kebocoran setiap item yang memiliki frekuensi. DWSIM mengusulkan setiap kolom dari hasil tab lain (tabel [4](#tab:pha_columns)).



<a id="tab:pha_columns"></a>



| **Kolom** | **Yang dituliskan DWSIM di dalamnya** |
|:---|:---|
| Bahaya (hipotesis kecelakaan) | Lubang, fluida, tempat bocornya, dan laju pelepasan |
| Penyebab | Penyebab khas lubang dengan ukuran tersebut, dan sumber frekuensi generiknya pada Purple Book |
| Deteksi | Instrumen diagram alir pada item yang akan melihat kebocoran, operator lapangan, dan detektor gas di tempat yang dipasangi |
| Efek | Efek kebocoran dengan jaraknya ke 5 kW/m$^{2}$, ke letalitas 1 %, ke setengah LFL, dan ke 0.03 bar |
| Frekuensi, Keparahan, Risiko | Kategori frekuensi kebocoran, keparahan terburuk efeknya, dan risiko yang diberikan matriks pada pasangan tersebut |
| Rekomendasi | Tindakan yang sesuai dengan efek dan bangunan yang dicapainya |
| Frekuensi setelah, Keparahan setelah, Risiko setelah | Peringkat setelah rekomendasi diterapkan |

Tabel 4: Kolom lembar kerja PHA.





<a id="fig:pha_worksheet"></a>
![Lembar kerja PHA pada contoh.](images/screens_pha/pha_11_worksheet.png)

*Gambar 8: Lembar kerja PHA pada contoh.*



Usulan tersebut adalah draf. Ketik pada sel untuk mengganti usulan dengan teks tim: sel yang masih memuat usulan menampilkannya dengan warna biru. Kosongkan sel untuk mengembalikan usulan. Studi menyimpan apa yang ditulis tim, dan menyimpannya ketika Anda menyusun inventaris lagi.

Matriks bawaan studi memiliki lima kategori frekuensi dan empat kategori keparahan (tabel [5](#tab:pha_matrix)). Risikonya adalah *Dapat ditoleransi* (*Tolerable*), *Sedang* (*Moderate*), atau *Tidak dapat ditoleransi* (*Not tolerable*). Risiko yang dapat ditoleransi mempertahankan pengaman yang ada, risiko sedang dikurangi jika memungkinkan, dan risiko yang tidak dapat ditoleransi harus dikurangi sebelum pabrik beroperasi. Batas kategori frekuensi berada pada tab Pengaturan.



<a id="tab:pha_matrix"></a>



| **Frekuensi** | **Per tahun** | **Keparahan** | **Artinya** |
|:---|:---|:---|:---|
| A, sangat jarang | di bawah $10^{-4}$ | I, dapat diabaikan | Tidak terjadi cedera, dan kerusakan tetap berada di dalam pabrik |
| B, jarang | $10^{-4}$ hingga $10^{-3}$ | II, marjinal | Cedera tanpa letalitas (efek mencapai orang di bawah letalitas 1 %) |
| C, tidak mungkin | $10^{-3}$ hingga $10^{-2}$ | III, kritis | Letalitas 1 % atau lebih di dalam situs |
| D, mungkin | $10^{-2}$ hingga $10^{-1}$ | IV, katastrofik | Letalitas 1 % atau lebih di luar batas situs atau pada bangunan yang ditempati |
| E, sering | $10^{-1}$ atau lebih |  |  |

Tabel 5: Kategori frekuensi dan keparahan pada matriks bawaan.



DWSIM tidak dapat mengetahui seberapa besar setiap rekomendasi menurunkan frekuensi atau keparahan, sehingga kolom *setelah* dimulai dengan kategori yang sama dengan kolom sebelumnya. Tim menetapkannya setelah menerima rekomendasi. Tab **Matriks risiko** (*Risk matrix*) menghitung hipotesis pada setiap sel, sebelum dan setelah rekomendasi, dan legenda di bawahnya memberikan kategorinya.

#### Pengaturan dan Ekspor

Tab **Pengaturan** (*Settings*) memuat setiap asumsi studi: temperatur yang membuat permukaan panas atau dingin, kriteria toksik, area, diameter lubang, koefisien pelepasan, kasus cuaca, temperatur dan kelembapan sekitar, ketinggian pelepasan, level panas dan over-tekanan, kekuatan ledakan, kedalaman kolam tanpa tanggul, pelepasan terlama dan paparan terlama, pertukaran udara bangunan, batas situs, arah angin pada gambar 3D, dan batas kategori frekuensi. Lebih ke bawah terdapat pengaturan area berbahaya, penempatan bangunan, air pemadam, dan jalur evakuasi. Tekan **Terapkan dan susun ulang** (*Apply and build again*) untuk menjalankan studi dengan nilai baru.

**Ekspor ke Excel...** (*Export to Excel...*) menuliskan seluruh studi ke dalam workbook, dengan satu lembar untuk setiap bagian: inventaris, area, senyawa per item, data senyawa, pelepasan, efek beserta zonanya, bangunan, lembar kerja PHA, matriks risiko, area berbahaya, penempatan bangunan dan kontribusinya, cakupan pemadam, kebutuhan air pemadam, jalur evakuasi, dan outlet yang disarankan. Ketika studi memiliki item dari asisten AI, workbook mencantumkannya pada lembar **Item yang dibantu AI** (*AI-assisted items*).

#### Petunjuk dan Tinjauan {#sec:pha_hints}

Jendela PHA memiliki panel **Petunjuk** (*Hints*) yang sama dengan jendela HAZOP (bagian [Petunjuk dan Tinjauan](254-studi-hazop.md#sec:hazop_hints)). Ketika sebuah baris lembar kerja atau bangunan pada penempatan memiliki petunjuk terbuka, sebuah bola lampu muncul pada header barisnya: kuning untuk informasi, oranye jika salah satu petunjuk adalah peringatan. Panel menampilkan petunjuk baris terpilih pada tab Lembar kerja PHA dan bangunan terpilih pada tab Penempatan bangunan, dan pada tab lain panel menampilkan petunjuk seluruh studi. Tombol **Petunjuk** di bagian atas menghitung petunjuk yang terbuka.

Pemeriksaan DWSIM menemukan bangunan yang ditempati yang diminta penempatan untuk diperkuat atau dipindahkan sementara rekomendasi lembar kerja tidak menyebutkannya, setiap titik kumpul di dalam zona bahaya suatu skenario, kebakaran terbesar yang memerlukan lebih banyak air daripada yang diberikan outlet pemadam, kategori setelah rekomendasi yang lebih buruk daripada sebelumnya atau lebih rendah tanpa catatan, baris dengan keparahan tertinggi tanpa rekomendasi yang mengisolasi inventaris, kategori tim yang berselisih dua langkah atau lebih dari DWSIM, dan rekomendasi HAZOP untuk node yang tidak disebutkan oleh baris PHA-nya. **Sisihkan** (*Set aside*) membuang temuan yang telah dipertimbangkan tim, dan **Tampilkan baris** (*Show the row*) menuju baris atau bangunan petunjuk tersebut.

Tombol di bawah panel mengirim permintaan ke asisten AI DWSIM tentang apa yang dipilih: **Tinjau hipotesis ini** (*Review this hypothesis*) (atau **Review this building**, **Tinjau studi** (*Review the study*)), **Apa yang kurang?** (*What’s missing?*), dan **Pertanyakan kategori** (*Challenge the categories*). Asisten menuliskan poinnya ke dalam panel sebagai petunjuk, masing-masing dengan buktinya. Petunjuk asisten tentang suatu baris dapat membawa perubahan padanya: teks yang ditambahkan DWSIM pada penyebab, deteksi, rekomendasi, atau catatan, dan kategori yang ditetapkannya. DWSIM menuliskan perubahan ke dalam baris hanya ketika tim menekan **Accept the change**.



<a id="fig:pha_hints"></a>
![Petunjuk hipotesis 3 pada contoh: baris dengan keparahan IV tanpa rekomendasi yang mengisolasi inventaris.](images/screens_pha/pha_14_hints.png)

*Gambar 9: Petunjuk hipotesis 3 pada contoh: baris dengan keparahan IV tanpa rekomendasi yang mengisolasi inventaris.*



#### Contoh: Pabrik Pemisahan Dua Tahap

Contohnya adalah pabrik pemisahan dua tahap pada studi HAZOP (bagian [§](254-studi-hazop.md#sec:hazop)): umpan pada 30 bar menuju V-100, dan cairannya melewati LV-100 menuju V-200 pada 8 bar. Situsnya, yang dibangun pada jendela 3D, memiliki ruang kendali 36 m di timur V-100, kantor pabrik pada trailer 45 m di utara, gudang 32 m di barat, gedung administrasi 130 m di sebelah tenggara, dua hidran kebakaran, titik kumpul 90 m di barat, dan pagar 120 m kali 120 m dengan gerbang di sisi baratnya.

Inventaris memiliki 12 item pada 2 area, yang memuat 1945 kg, seluruhnya mudah terbakar (gambar [1](#fig:pha_inventory)). V-100 memuat 1067 kg cairan dan 117 kg uap pada 29 bar g dan 31.5 °C, dan bahayanya adalah *Mudah terbakar*, *Di atas titik nyala*, *Cairan yang menguap seketika*, dan *Tekanan*. Kebocoran kecil ruang gas V-100 melepaskan 0.18 kg/s pada $7.4\times10^{-5}$ per tahun, dan rupture melepaskan 707 kg/s dalam 0.2 s pada $3.5\times10^{-6}$ per tahun. Tabel [6](#tab:pha_example_effects) memberikan beberapa efeknya.



<a id="tab:pha_example_effects"></a>



| **Efek** | **Yang dicapainya** | **Keparahan** |
|:---|:---|:---|
| Jet fire, kebocoran kecil ruang gas V-100, D 5 m/s | 5 kW/m$^{2}$ pada 2.6 m (nyala 6.5 m) | II Marjinal |
| Pool fire, kebocoran kecil ruang cair V-100, D 5 m/s | 12.5 kW/m$^{2}$ pada 9.7 m, letalitas 1 % pada 10.5 m | III Kritis |
| Fireball, kebocoran besar ruang gas V-100 | 12.5 kW/m$^{2}$ pada 47.1 m, 5 kW/m$^{2}$ pada 81 m | III Kritis |
| Flash fire, kebocoran kecil ruang gas V-200, F 1.5 m/s | LFL (3.31 %) pada 11.7 m, setengah LFL pada 16.5 m | III Kritis |
| Ledakan, kebocoran kecil ruang gas V-100, D 5 m/s | 0.1 bar pada 8.7 m, 0.03 bar pada 23.8 m | II Marjinal |

Tabel 6: Beberapa efek pada contoh.



Klasifikasi area berbahaya menemukan 35 sumber pelepasan: 22 di antaranya membentuk Zona 2 yang mencapai hingga 3.6 m, dan 13 memiliki jangkauan yang dapat diabaikan. Pada penempatan bangunan (gambar [5](#fig:pha_siting)), ruang kendali memiliki risiko individu sebesar $1.6\times10^{-5}$ per tahun dan keputusan *Kurangi (ALARP)*; ledakan memberikan 99 % risikonya. Kantor pabrik adalah trailer kayu ringan di dalam zona 1 API RP 753, dan keputusannya adalah *Pindahkan*. Gudang tidak ditempati, dan gedung administrasi memiliki $2.0\times10^{-6}$ per tahun dan *Kurangi (ALARP)*. Potensi kehilangan nyawa seluruh bangunan adalah $4.7\times10^{-4}$ per tahun.

Kedua hidran mencapai V-100 dan V-200, tetapi pool fire V-100 memberikan 139.1 kW/m$^{2}$ pada V-100 dan jet fire V-200 memberikan 149.5 kW/m$^{2}$ pada V-200, sehingga kedua bejana memerlukan pendinginan tetap, dan DWSIM menyarankan sistem semprot pada masing-masing. Kebakaran rancangan adalah fireball dari rupture ruang gas V-100, yang meminta 223 L/menit pendinginan dan 1900 L/menit aliran selang, atau 255 m$^{3}$ air untuk 120 menit kebakaran (gambar [6](#fig:pha_coverage)). Jalur evakuasi memiliki 5 pos, 1 titik kumpul, dan 24 zona bahaya. Flash fire dari rupture lini 8 mencakup satu-satunya titik kumpul pada cuaca F, sehingga titik kumpul kedua di sisi lain pabrik menjadi rekomendasinya.

Lembar kerja memiliki 28 hipotesis kecelakaan (gambar [8](#fig:pha_worksheet)): 7 dapat ditoleransi dan 21 sedang, dan matriks tidak memiliki risiko yang tidak dapat ditoleransi. Untuk rupture ruang gas V-100, dengan frekuensi A dan keparahan IV, DWSIM merekomendasikan detektor gas mudah terbakar dengan alarm, katup penutup yang dioperasikan jarak jauh untuk mengisolasi inventaris V-100, proteksi kebakaran pasif dan pendinginan peralatan di dekatnya, peninjauan penempatan ruang kendali, dan analisis risiko kuantitatif atas risiko bagi publik di luar batas situs. Pemeriksaan pada panel petunjuk menemukan bahwa kantor pabrik harus dipindahkan, bahwa flash fire lini 8 mencakup satu-satunya titik kumpul, dan bahwa empat baris dengan keparahan IV tidak memiliki katup penutup yang dioperasikan jarak jauh di antara rekomendasinya.

#### Keterbatasan

- Frekuensinya adalah frekuensi generik Purple Book. Lubang sedang dan besar pada bejana tidak memiliki frekuensi di sana, sehingga tidak menjadi baris lembar kerja.

- Model efek adalah model penyaringan di atas tanah datar. Awan mengikuti plume Gaussian, dan ledakan mengikuti metode multi-energi TNO dengan satu kekuatan ledakan untuk seluruh pabrik.

- Posisi berasal dari model pabrik 3D dan dari situs pada jendela 3D. Volume atau panjang yang diestimasi DWSIM dari tata letak diberi tanda bintang.

- Klasifikasi area berbahaya adalah usulan pertama, dan tim memeriksanya terhadap standar sebelum masuk ke gambar.

- DWSIM tidak mengetahui seberapa besar rekomendasi menurunkan frekuensi atau keparahan, sehingga tim menetapkan kategori setelah rekomendasi.

- PHA diekspor ke workbook Excel; PHA tidak memiliki laporan Word atau PDF.

#### Referensi

Center for Chemical Process Safety, Guidelines for Hazard Evaluation Procedures, 3rd ed., Wiley/AIChE, New York, 2008.

Committee for the Prevention of Disasters, Methods for the Determination of Possible Damage (Green Book), CPR 16E, The Hague, 1992.

API Recommended Practice 581, Risk-Based Inspection Methodology, 3rd ed., American Petroleum Institute, Washington, 2016.

Committee for the Prevention of Disasters, Guidelines for Quantitative Risk Assessment (Purple Book), CPR 18E, The Hague, 1999.

Committee for the Prevention of Disasters, Methods for the Calculation of Physical Effects (Yellow Book), CPR 14E, 3rd ed., The Hague, 1997.

IEC 60079-10-1:2020, Explosive atmospheres, Part 10-1: Classification of areas, Explosive gas atmospheres, International Electrotechnical Commission, Geneva, 2020.

API Recommended Practice 752, Management of Hazards Associated with Location of Process Plant Permanent Buildings, American Petroleum Institute, Washington.

API Recommended Practice 753, Management of Hazards Associated with Location of Process Plant Portable Buildings, American Petroleum Institute, Washington.

AIGA 093/16, Guideline for the Location of Occupied Buildings in Industrial Gas Plants, Asia Industrial Gases Association, Singapore, 2016.

Health and Safety Executive, Reducing Risks, Protecting People (R2P2), HSE Books, Sudbury, 2001.

API Standard 521, Pressure-relieving and Depressuring Systems, 7th ed., American Petroleum Institute, Washington, 2020.

