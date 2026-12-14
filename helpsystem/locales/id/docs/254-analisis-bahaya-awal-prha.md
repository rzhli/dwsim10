# Analisis Bahaya Awal (PrHA)

#### Ikhtisar {#ikhtisar-73}

Analisis bahaya awal (PrHA, disebut APR di Brasil) menanyakan apa yang disimpan di pabrik, bagaimana hal itu dapat keluar, dan apa yang terjadi pada manusia, bangunan, dan peralatan di sekitarnya ketika hal itu terjadi. Setiap baris lembar kerjanya adalah hipotesis kecelakaan: kebocoran dengan ukuran tertentu dari item tertentu, dengan penyebabnya, cara operator mendeteksinya, efeknya, frekuensinya, tingkat keparahannya, dan risiko yang diberikan oleh pasangan tersebut. Pedoman CCPS \[1\] menjelaskan metodenya.

Tim PrHA biasanya mengisi efek dan frekuensi berdasarkan pengalaman. PrHA pada DWSIM menghitungnya dari diagram alir. PrHA mengambil hold-up dan kondisi setiap bejana dan lini dari simulasi, membuka lubang standar pada keduanya, menjalankan model pelepasan dan efek, dan menuliskan lembar kerja dari hasilnya. Jika diagram alir memiliki model pabrik 3D, DWSIM mengetahui letak setiap item, sehingga juga memberi tahu bangunan mana yang dicapai suatu efek, area mana yang berbahaya, apakah air pemadam mencapai setiap item, dan apakah orang dapat berjalan keluar. Jendela 3D menampilkan setiap hasil ini di atas pabrik. Apa pun yang diusulkan DWSIM adalah draf: tim membaca lembar kerja, mengubah bagian yang tidak disetujuinya, dan memeringkat rekomendasi.

PrHA merupakan bagian dari DWSIM Patreon, level 2 (Premium), pada antarmuka Classic dan antarmuka lintas platform. Setelah langganan aktif, menu **Keselamatan** (*Process Safety*) memiliki entri **Analisis Bahaya Pendahuluan (PrHA)** (*Preliminary Hazard Analysis (PrHA)*). Sebuah flowsheet menyimpan satu PrHA, yang disimpan di dalam berkas simulasi. DWSIM menyimpan PrHA di flowsheet setiap kali tim mengubahnya, dan **Simpan** (*Save*) di bagian atas melakukan hal yang sama sesuai permintaan; berkas simulasi tetap harus disimpan agar PrHA ikut tersimpan. Jendela dan teks yang ditulis DWSIM dalam studi (bahaya, penyebab, efek, dan rekomendasi) mengikuti bahasa antarmuka.

#### Jendela

Tombol di bagian atas adalah **Susun inventaris** (*Build the inventory*), **Simpan** (*Save*) dan **Ekspor ke Excel...** (*Export to Excel...*), dan tombol **Petunjuk** (*Hints*) di sebelahnya menampilkan dan menyembunyikan panel petunjuk di sebelah kanan tab (Bagian [Petunjuk dan Tinjauan](#sec:pha_hints)). Garis abu-abu di bagian bawah jendela menunjukkan posisi studi: item, hipotesis kecelakaan, dan berapa banyak di antaranya yang masuk ke setiap kategori risiko setelah rekomendasi. Tab-tab terbagi dalam enam grup, sesuai urutan pekerjaan (Tabel [1](#tab:pha_tabs)). Jika bagian ini menyebut sebuah tab, tab itu berada di dalam grupnya.



<a id="tab:pha_tabs"></a>



| **Grup** | **Tab** | **Isinya** |
|:---|:---|:---|
| Pabrik | Inventaris, Area, Data senyawa | Apa yang ada di pabrik dan di mana |
| Pelepasan dan efek | Pelepasan, Efek, Bangunan | Apa yang dapat bocor, seberapa jauh efeknya menjangkau, dan bangunan mana yang dijangkaunya |
| Tata letak | Denah tata letak, Area berbahaya, Penempatan bangunan, Cakupan pemadam, Jalur evakuasi, Peta risiko | Studi yang bergantung pada posisi peralatan dan bangunan, serta peta risiko pabrik |
| Risiko | Lembar kerja PrHA, Matriks risiko, Kontur risiko | Hipotesis kecelakaan beserta frekuensi, tingkat keparahan, dan risikonya, serta risiko individu dan risiko sosial pabrik |
| Kesehatan kerja | Titik kerja dan kelompok, Kebisingan, Bahan kimia, Panas, Katup manual, Bekerja di ketinggian, Inventaris risiko | Paparan harian orang-orang yang bekerja di pabrik |
| Pengaturan |  | Asumsi studi |

Tabel 1: Kelompok tab pada jendela PrHA.



Ketika tabel pada jendela lebih lebar daripada ruang yang dimilikinya, tabel bergulir ke samping dan menjaga header kolomnya tetap utuh. Pada layar yang lebih sempit daripada 1400 piksel, jendela terbuka dengan panel petunjuk tersembunyi, sehingga tabel memiliki seluruh lebar.

#### Inventaris, Area, dan Data Senyawa

Jendela terbuka pada tab **Inventaris** (*Inventory*). Ketika studi baru, tekan **Susun inventaris**: DWSIM membaca diagram alir, membaginya menjadi item, dan menjalankan setiap model studi. Baris status di bagian bawah menunjukkan kapan inventaris disusun. Tekan tombol itu lagi setiap kali diagram alir atau situs 3D berubah, sehingga PrHA mengikuti kondisi yang baru.

Tabel memiliki satu baris per item. Sebuah bejana adalah item, demikian pula setiap lini pada model pabrik 3D yang keluar darinya. Untuk setiap item, DWSIM memberikan volumenya, cairan dan uap yang dimuatnya, berapa banyak yang mudah terbakar atau beracun, tekanan dan temperaturnya, energi yang tersimpan oleh tekanan, serta bahaya yang ditemukannya. Jika DWSIM harus mengestimasi volume (misalnya lini yang panjangnya berasal dari tata letak 3D), DWSIM menandai volume tersebut dengan tanda bintang. Ketika Anda memilih sebuah baris, panel di bawahnya menjelaskan setiap bahaya dengan angka item tersebut, dan tabel di sebelah kanan mencantumkan senyawa pada item dan kelasnya.



<a id="fig:pha_inventory"></a>
![Tab Inventaris pada contoh: 12 item dalam 2 area memuat 1945 kg, seluruhnya mudah terbakar.](images/screens_pha/pha_00_inventory.png)

*Gambar 1: Tab Inventaris pada contoh: 12 item dalam 2 area memuat 1945 kg, seluruhnya mudah terbakar.*



Tab **Area** mengelompokkan item. Area adalah node studi HAZOP (bagian [§](255-studi-hazop.md#sec:hazop)): jika diagram alir memiliki studi HAZOP, PrHA mengambil node dari studi pertama, dan jika tidak, PrHA mengambil node yang diusulkan DWSIM. Daftar **Area** pada tab Pengaturan (*Settings*) memilih studi lain atau node yang diusulkan. Lembar kerja, denah tata letak, dan jalur evakuasi memakai area tersebut.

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

PrHA menempatkan efek pada pabrik dengan model pabrik 3D, yang DWSIM bangun dari diagram alir. Bangunan, hidran, titik kumpul, dan pagar berasal dari situs pada jendela 3D, tempat bilah pembangunan menempatkannya. PrHA mengambil efek pada setiap bangunan dan penempatannya, menghitung aliran selang setiap Hidran Kebakaran (*Fire Hydrant*), mengambil setiap Titik Kumpul (*Assembly Point*) sebagai titik kumpul jalur evakuasi, dan mengambil pagar sebagai batas situs serta gerbangnya sebagai jalan keluar. Setelah situs berubah, tekan **Susun inventaris** lagi agar studi membacanya.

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

Tab **Cakupan pemadam** (*Fire coverage*) memeriksa hidran, hose reel, monitor, dan nozel semprot pada jaringan air pemadam diagram alir serta hidran pada situs 3D terhadap item dan kebakaran PrHA. Untuk setiap item, DWSIM mencari panas terburuk yang diberikan kebakaran item lain dan kebakarannya sendiri padanya. Ketika panas melampaui ambang pendinginan, item memerlukan air pendingin pada permukaannya. Ketika panas melampaui 32 kW/m$^{2}$, aliran selang tidak cukup, dan item memerlukan sistem semprot air tetap. DWSIM kemudian menghitung aliran dari hidran dan monitor yang mencapai item, sepanjang jalur selang yang sebenarnya dan dengan jangkauan pancaran.

Tabel di tengah memberikan air pemadam setiap kebakaran yang memiliki frekuensi: pendinginan setiap item yang dipanaskannya di atas ambang, ditambah aliran selang. Yang terbesar adalah kebutuhan rancangan pabrik, dan tabel menyorotinya. Tabel terakhir mencantumkan outlet yang disarankan DWSIM: sebuah hidran untuk item dengan aliran yang terlalu sedikit, sebuah monitor di tempat kebakaran terlalu panas bagi awak selang, dan sistem semprot untuk item yang memerlukan pendinginan tetap. **Tampilkan cakupan dalam 3D** (*Show the coverage in 3D*) menggambar jangkauan setiap hidran sebagai lingkaran biru pada tanah dan mewarnai item menurut statusnya.



<a id="fig:pha_coverage"></a>
![Tab Cakupan pemadam pada contoh, dengan air pemadam setiap kebakaran dan outlet yang disarankan.](images/screens_pha/pha_09_coverage.png)

*Gambar 6: Tab Cakupan pemadam pada contoh, dengan air pemadam setiap kebakaran dan outlet yang disarankan.*



PrHA dan jaringan air pemadam pabrik, yang merupakan jaringan pipa DWSIM, berbagi hasilnya melalui diagram alir. **Send to the fire network** menuliskan kebakaran PrHA, outlet yang dibuka setiap kebakaran beserta aliran-alirannya, dan saran ke dalam diagram alir. Pada jendela **Fire Protection** jaringan pipa, **Plant from the 3D Model** menggambar area pabrik model 3D pada denah jaringan, **Add PrHA Suggestions** menambahkan setiap outlet yang disarankan dengan cabang baru dari node terdekat, dan **Import PrHA Fires** mengubah setiap kebakaran PrHA menjadi skenario jaringan, dengan outlet kebakaran tersebut terbuka pada aliran yang diperlukannya. Ketika Anda menyusun inventaris PrHA lagi setelah ini, cakupan menghitung outlet jaringan dan aliran terselesaikannya.

#### Pemetaan api dan gas

Tab **Api dan gas** memetakan detektor gas dan detektor api pabrik terhadap pelepasannya, mengikuti ISA TR84.00.07 \[35\]. **Mulai pemetaan** memberikan zona bertingkat untuk setiap area inventaris yang berisi fluida mudah terbakar atau toksik: garis tepi di sekeliling peralatannya, 3 m di luarnya, pada ketinggian pelepasan. Sebuah zona diberi tingkat A jika salah satu hasilnya katastrofik, B jika salah satunya kritis, dan C untuk selebihnya, dan zona tingkat A atau B memerlukan dua detektor untuk bertindak (2ooN). Anda juga dapat memberi zona tingkat A\* untuk area yang risikonya menuntut lebih dari tingkat A; dalam hal itu, laporan teknis juga meminta analisis risiko kuantitatif. Keterkurungan zona (tinggi, sedang, atau rendah) menentukan ukuran awan gas desainnya, dan keterkurungan itu mengikuti tingkat zona kecuali jika Anda mengaturnya: A dan A\* dianggap berketerkurungan tinggi, B berketerkurungan sedang, dan C terbuka. Ketika Anda mengubah tingkat, voting, ketinggian, keterkurungan, atau awan toksik sebuah zona, zona tersebut tetap seperti yang Anda atur, dan **Kembali ke zona DWSIM** mengusulkannya kembali dari pelepasan.

Detektor yang tersedia adalah detektor gas titik untuk gas mudah terbakar atau toksik, detektor gas jalur terbuka, dan detektor api. Detektor titik memiliki alarm rendah dan alarm tinggi, dalam % LFL atau dalam ppm senyawanya; detektor jalur terbuka memilikinya dalam LFL$\cdot$m; dan detektor api memiliki arah bidik, kerucut pandang, dan jangkauan tempat ia melihat api acuan. Anda dapat menambahkannya satu per satu, atau **Usulkan detektor** menata tempat kandidat di setiap zona (grid pada ketinggian pelepasan dan di sisi tujuan gas, cincin di sekeliling setiap item, dan detektor api di sudut dan sisi zona) lalu menambahkan, satu per satu, detektor yang paling menaikkan cakupan di tempat zona masih kurang. Usulan tersebut menempatkan detektor gas titik paling sedikit 1.5 m dari peralatan, karena detektor yang berada di sumber kebocoran cenderung melewatkan awan yang bergerak menjauh darinya. Usulan menunggu dengan warna ungu di tab **Detektor** sampai Anda menerima atau membuangnya.

DWSIM memberikan dua cakupan untuk setiap zona dan bahaya, dengan voting zona:

- **Cakupan geografis:** bagian bidang zona tempat awan gas berdiameter desain zona itu atau api berukuran desain untuk tingkat zona akan terlihat. Awan gas desain selebar 5 m untuk keterkurungan tinggi, 7.5 m untuk keterkurungan sedang, dan 10 m untuk keterkurungan rendah. Awan toksik desain selebar jarak dari pelepasan toksik terkecil di zona itu sampai batas toksik, pada cuaca yang paling sering terjadi, kecuali jika Anda mengetikkan ukurannya. Detektor titik melihat awan jika bolanya mencapai detektor, detektor jalur terbuka melihat awan jika tali busur awan di sepanjang sinarnya mencapai alarmnya dalam LFL$\cdot$m dengan awan pada LFL-nya, dan detektor api melihat api di dalam kerucut dan jangkauannya, dengan garis pandang yang bebas dari peralatan model 3D pabrik. Api desain dinyatakan sebagai keluaran panas radiasi: 50 kW untuk tingkat A\* dan A, 100 kW untuk B, dan 250 kW untuk C. Jangkauan detektor api adalah jangkauan nominalnya untuk api uji FM 3260, yaitu wadah n-heptana berukuran 1 ft kali 1 ft yang memancarkan sekitar 45 kW, dan jangkauan itu bertambah sebanding dengan akar kuadrat keluaran panas radiasi api. Pada tingkat A\* dan A, satu detektor juga harus melihat api yang lebih kecil sebesar 10 kW, yang membunyikan alarm; kolom **Api alarm** memberikan cakupan tersebut.

- **Cakupan skenario:** bagian frekuensi pelepasan zona yang terlihat oleh detektor. DWSIM mengambil setiap pelepasan inventaris dengan setiap kasus cuaca dan setiap arah mawar angin. Detektor gas melihat pelepasan ketika konsentrasi awannya di detektor mencapai alarm rendah, dan detektor jalur terbuka melihatnya ketika integral di sepanjang sinarnya mencapai alarm rendah. Detektor api melihat api jet atau api genangan ketika titik mana pun sepanjang nyalanya terlihat, dalam jangkauan untuk keluaran panas radiasi api tersebut.

- **Efektivitas FGS:** cakupan (cakupan skenario jika zona memiliki pelepasan, atau cakupan geografis jika tidak) dikalikan ketersediaan keselamatan fungsi FGS zona dan efektivitas tindakannya, yang Anda atur untuk setiap zona (99 % dan 90 % secara bawaan). Kolom ini juga memberikan pengurangan risiko yang dimungkinkan oleh efektivitas tersebut, 1 / (1 $-$ efektivitas). Jika cakupan di bawah 90 %, pengurangan risiko tetap di bawah 10, berapa pun ketersediaannya, dan ringkasan menyebutkan zona-zona tersebut.



<a id="fig:pha_firegas"></a>
![Tab Api dan gas pada contoh setelah usulan diterima: cakupan geografis dan cakupan skenario setiap zona.](images/screens_pha/pha_firegas_tab.png)

*Gambar 7: Tab Api dan gas pada contoh setelah usulan diterima: cakupan geografis dan cakupan skenario setiap zona.*



Tab **Pelepasan yang tidak terlihat** mencantumkan pelepasan paling sering yang tidak terlihat oleh detektor, beserta cuaca dan anginnya. **Tampilkan dalam 3D** menggambar zona, peta bidang menurut jumlah detektor yang melihat awan gas di sana, dan setiap detektor dengan apa yang dilihatnya: bola awan acuan, sinar detektor jalur terbuka, atau kerucut detektor api. Dalam mode edit (F3), Anda dapat menyeret detektor di jendela 3D, lalu PrHA memindahkannya dan menghitung ulang cakupan. Legenda pemetaan juga memiliki tombol untuk setiap jenis detektor: klik salah satunya, lalu klik pada tanah tempat detektor itu berdiri. Target, api desain, awan desain, dan pengaturan pemetaan ada di tab **Target dan pengaturan**. Nilai bawaannya berasal dari contoh dalam ISA TR84.00.07: target dari Lampiran A.8, api desain dari Tabel 5, dan awan gas dari Tabel 6. Laporan teknis tersebut menyerahkan nilai akhirnya kepada pemilik pabrik, jadi atur nilai milik perusahaan Anda. Jendela Laporan memiliki bagian **Pemetaan api dan gas**.



<a id="fig:pha_3d_firegas"></a>
![Pemetaan api dan gas di jendela 3D: zona diwarnai menurut cakupan gas, detektor gas dengan bolanya, dan detektor nyala dengan kerucutnya.](images/screens_pha/pha_3d_firegas.jpg)

*Gambar 8: Pemetaan api dan gas di jendela 3D: zona diwarnai menurut cakupan gas, detektor gas dengan bolanya, dan detektor nyala dengan kerucutnya.*



Ketika kepulan dari kebocoran kecil sempit, beberapa detektor mungkin memenuhi target geografis namun hanya melihat sebagian kecil kebocoran tersebut, karena awan Gauss lebarnya kurang dari 1 m pada jarak beberapa meter dari pelepasan. Usulan berhenti ketika satu detektor tambahan menambah kurang dari 2 % pada cakupan zona, dan pesan mencantumkan zona yang tetap berada di bawah targetnya.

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



**Tampilkan jalur dalam 3D** (*Show the routes in 3D*) menggambar jalur di atas situs: hijau untuk jalur tanpa bahaya, oranye untuk jalur memutar, dan merah untuk jalur yang melintasi zona atau keluar terlalu terlambat. Tombol **Jalur evakuasi** pada denah tata letak menggambar jalur yang sama dari atas (gambar [9](#fig:pha_escape)).



<a id="fig:pha_escape"></a>
![Jalur evakuasi pada contoh di denah tata letak.](images/screens_pha/pha_06_plot_escape.png)

*Gambar 9: Jalur evakuasi pada contoh di denah tata letak.*



#### Lembar Kerja dan Matriks Risiko

Tab **Lembar kerja PrHA** (*PrHA worksheet*) memiliki satu baris per hipotesis kecelakaan: setiap kebocoran setiap item yang memiliki frekuensi. DWSIM mengusulkan setiap kolom dari hasil tab lain (tabel [4](#tab:pha_columns)).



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

Tabel 4: Kolom lembar kerja PrHA.





<a id="fig:pha_worksheet"></a>
![Lembar kerja PrHA pada contoh.](images/screens_pha/pha_11_worksheet.png)

*Gambar 10: Lembar kerja PrHA pada contoh.*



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

#### Kontur Risiko dan Kurva F-N {#sec:pha_risk}

Lembar kerja memberi peringkat setiap hipotesis kecelakaan secara tersendiri. Tab **Kontur risiko** (*Risk contours*) pada grup **Risiko** (*Risk*) menjumlahkan semua skenario, seperti yang dilakukan analisis risiko kuantitatif \[4, 12\]. Untuk setiap tempat di sekitar pabrik, tab ini menjumlahkan peluang kematian seseorang yang berada di sana sepanjang waktu atas setiap kebocoran, setiap hasil kejadian, dan setiap kasus cuaca, sehingga diperoleh risiko individu per tahun. Jet fire, pool fire, fireball, dan ledakan bekerja di sekeliling item. Flash fire dan awan beracun bergerak searah angin, sehingga risikonya di suatu tempat bergantung pada seberapa sering angin bertiup ke arah tempat itu, yang diberikan oleh mawar angin pada pengaturan. DWSIM menjumlahkan risiko pada sebuah grid dan menggambar kontur pada setiap dekade dari $10^{-3}$ sampai $10^{-9}$ per tahun.

Tabel di sebelah kiri tab memberikan risiko di pagar dan di setiap bangunan: risiko lokasi bagi seseorang di luar ruangan, risiko orang bagi penghuni bangunan sebagaimana dihitung oleh penempatan bangunan, kriteria, dan kelas (tidak dapat ditoleransi, kurangi (ALARP), atau dapat diabaikan). Tabel di bawahnya mencantumkan orang-orang di sekitar pabrik: bangunan lokasi yang ditempati, di dalam ruangan, setiap area proses, di luar ruangan, dan tempat-tempat yang ditambahkan tim, seperti desa, jalan, atau tempat parkir, dengan posisi, radius, jumlah orang, kehadiran, dan apakah orang-orang itu berada di dalam ruangan. Grafik di sebelah kanan adalah kurva F-N, yaitu frekuensi per tahun dari kecelakaan yang menewaskan $N$ orang atau lebih, terhadap garis risiko sosial yang tidak dapat ditoleransi dan yang dapat diabaikan, dan tabel di bawahnya mencantumkan kejadian yang membentuk kurva. DWSIM mengikuti setiap efek sampai peluang kematian satu per sejuta, sehingga risiko di bawah jumlah frekuensi dikali $10^{-6}$ tidak dapat dibedakan dari nol, dan kontur di bawah resolusi itu tidak digambar.



<a id="fig:pha_risk"></a>
![Tab Kontur risiko pada contoh: risiko di pagar dan di bangunan, orang-orang di sekitar pabrik, dan kurva F-N.](images/screens_pha/pha_15_risk.png)

*Gambar 11: Tab Kontur risiko pada contoh: risiko di pagar dan di bangunan, orang-orang di sekitar pabrik, dan kurva F-N.*



**Tampilkan di denah tata letak** (*Show on the plot plan*) menggambar pita setiap dekade dengan garis kontur, pagar, dan tempat-tempat, dan **Tampilkan kontur dalam 3D** (*Show the contours in 3D*) menggambar pita yang sama di permukaan tanah jendela 3D (Gambar [12](#fig:pha_3d_risk)). Pengaturan risiko adalah mawar angin (porsi waktu angin bertiup dari masing-masing dari 8 arah), utara lokasi 3D, sel grid, risiko individu bagi publik ($10^{-5}$ tidak dapat ditoleransi dan $10^{-6}$ dapat diabaikan per tahun secara bawaan), dan garis F-N ($F = 10^{-3}/N^{2}$ dan $F = 10^{-5}/N^{2}$ secara bawaan). Nilai bawaan kriteria adalah nilai dari CETESB P4.261 \[12\] sebagaimana dikutip oleh sumber sekunder, jadi periksa nilai tersebut terhadap edisi yang berlaku untuk pabrik.



<a id="fig:pha_3d_risk"></a>
![Kontur risiko individu pada contoh di jendela 3D.](images/screens_pha/pha_3d_risk.jpg)

*Gambar 12: Kontur risiko individu pada contoh di jendela 3D.*



#### Integritas dan inspeksi {#sec:pha_integrity}

Tab **Integritas** adalah inspeksi berbasis risiko untuk pabrik dengan gaya API RP 580 dan API RP 581. Tab ini mengelompokkan jalur dan peralatan ke dalam loop korosi, menempatkan titik pengukuran ketebalan padanya, dan dari pembacaan menghitung laju korosi, sisa umur, risiko pada matriks 5x5, dan tanggal inspeksi berikutnya untuk setiap titik. **Mulai studi** mengusulkan loop dan sebuah titik pengukuran ketebalan pada setiap jalur model 3D pabrik dan pada setiap shell bejana, tangki, kolom, atau penukar panas.

- **Loop korosi:** DWSIM memeriksa setiap aliran untuk air bebas, CO2, H2S, oksigen, dan klorida, serta rentang suhunya (di bawah 60 °C, 60 sampai 260 °C, di atas 260 °C). Sebuah operasi unit mengambil lingkungan dari inlet pertamanya, dan dua objek yang bersebelahan berada dalam loop yang sama jika lingkungannya sama. Sebuah loop memakai baja karbon (baja karbon suhu rendah di bawah -29 °C, atau 304L di bawah -46 °C) dan toleransi korosi 3 mm, atau 1.5 mm jika loop itu kering; tim dapat mengubah keduanya. **Usulkan loop lagi** mengusulkan loop dari aliran dalam keadaannya saat ini, untuk diterima atau dibuang.

- **Mekanisme kerusakan:** korosi CO2, H2S, dan oksigen basah serta retak tegangan sulfida (NACE MR0175 / ISO 15156) untuk baja karbon dan baja paduan rendah, retak korosi tegangan klorida pada baja tahan karat austenitik di atas 60 °C, sulfidasi suhu tinggi di atas 260 °C dengan H2S, patah getas di bawah batas material, penurunan tegangan izin di atas batas suhunya, dan erosi di atas kecepatan erosional API RP 14E. Laju prediksi untuk baja karbon dan baja paduan rendah berasal dari model CO2, H2S, dan oksigen ekstensi Corrosion and Scaling pada aliran terburuk dari loop, dan tim dapat mengetikkan laju sendiri untuk loop tersebut.

- **Titik pengukuran ketebalan:** ketebalan nominal sebuah jalur adalah dindingnya dalam model 3D, dan ketebalan nominal sebuah shell adalah pelat pertama di atas ketebalan yang diperlukan ditambah toleransi korosi. Ketebalan yang diperlukan mengikuti desain tekanan ASME B31.3 untuk pipa dan ASME VIII UG-27 untuk shell, pada 1.1 kali tekanan operasi, dengan minimum struktural 1.8 mm untuk pipa dan 2.5 mm untuk shell. Setiap pembacaan menyimpan tanggalnya, siapa yang mengambilnya, dan metodenya, dan **Impor pembacaan...** membacanya dari berkas teks dengan satu pembacaan per baris (titik; tanggal; ketebalan dalam mm; diambil oleh; metode).

- **Laju dan sisa umur:** laju jangka panjang dihitung dari pembacaan pertama (atau dari ketebalan nominal dan tanggal mulai beroperasi) sampai pembacaan terakhir, dan laju jangka pendek dihitung dari pembacaan sebelum yang terakhir (API 570). Sebuah titik memakai yang lebih besar antara kedua laju ini dan laju loop-nya. Ketebalannya pada tanggal studi adalah pembacaan terakhir dikurangi laju dikalikan jumlah tahun sejak saat itu, dan sisa umurnya adalah ketebalan di atas ketebalan yang diperlukan dibagi laju.

- **Risiko:** kategori probabilitas berasal dari sisa umur (kategori 1 mulai 20 tahun, 2 mulai 10, 3 mulai 5, 4 mulai 2, dan 5 di bawahnya), naik satu kategori jika titik tidak memiliki pembacaan atau jika pembacaan terakhirnya lebih tua dari interval terpanjang, dan paling sedikit kategori 3 jika ada mekanisme retak. Kategori konsekuensi berasal dari luas area tempat pelepasan item dalam PrHA mencapai letalitas 1 % di luar ruangan, dibobot dengan frekuensinya, dari A (sampai 100 ft$^2$, 9.3 m$^2$) hingga E (di atas 10000 ft$^2$, 929 m$^2$). Jumlah kedua kategori memberikan tingkat risiko: sampai 4 rendah, 5 dan 6 sedang, 7 dan 8 sedang-tinggi, serta 9 dan 10 tinggi.

- **Rencana inspeksi:** inspeksi berikutnya adalah tanggal pembacaan terakhir ditambah yang lebih kecil antara interval terpanjang untuk tingkat risikonya (10, 5, 3, dan 1 tahun) dan setengah sisa umur (API 510, API 570). Titik tanpa pembacaan memerlukan pembacaan dasar, dan titik yang berada pada atau di bawah ketebalan yang diperlukan memerlukan penilaian kelayakan operasi (API 579-1) atau perbaikan. Kolom **Metode** mengusulkan pengukuran ketebalan ultrasonik untuk penipisan umum, pemindaian ultrasonik atau radiografi profil untuk penipisan lokal, dan pemeriksaan las untuk retak.



<a id="fig:pha_integrity"></a>
![Titik pengukuran ketebalan pada contoh beserta laju, sisa umur, risiko, dan inspeksi berikutnya, serta pembacaan shell V-100.](images/screens_pha/integrity_points.png)

*Gambar 13: Titik pengukuran ketebalan pada contoh beserta laju, sisa umur, risiko, dan inspeksi berikutnya, serta pembacaan shell V-100.*



**Tampilkan dalam 3D** menggambar setiap loop dengan warna risiko titik terburuknya dan setiap titik pengukuran ketebalan sebagai penanda yang dapat diseret pengguna ke tempatnya pada pipa. Jendela Laporan memiliki bagian **Integritas dan inspeksi**, asisten AI membaca dan mengubah studi ini dengan alat integritasnya, dan tutorial *Integritas dan inspeksi pabrik* membahas contohnya langkah demi langkah. Batas kategori, luas, dan interval adalah nilai bawaan DWSIM yang diambil dari ringkasan publik API 580/581, API 510, dan API 570, dan tab **Pengaturan** pada studi ini memungkinkan tim menetapkan nilainya sendiri; probabilitas adalah skala semikuantitatif berdasarkan sisa umur dan tidak menggantikan faktor kerusakan API 581.

#### Kesehatan Kerja {#sec:pha_health}

Kecelakaan adalah kejadian yang jarang. Orang-orang yang menjalankan pabrik juga bertemu dengan agen-agennya setiap hari, dalam dosis kecil: kebisingan katup dan mesin, uap yang bocor dari fitting, panas dari peralatan yang panas, dan tenaga untuk mengoperasikan katup manual. Grup **Kesehatan kerja** (*Occupational health*) pada jendela memperkirakan pajanan ini dari flowsheet yang sama, model pabrik 3D yang sama, dan lokasi yang sama. Hasilnya adalah perkiraan dari model, yang berguna untuk merencanakan pengukuran dan pengendalian, dan hasil ini tidak menggantikan pengukuran yang diwajibkan oleh standar.

##### Standar Studi

Pengaturan **Kesehatan kerja: standar yang diterapkan dan dikutip** (*Occupational health: standards applied and cited*) memilih standar yang diterapkan dan dikutip oleh tab-tab (Tabel [6](#tab:pha_frames)). Studi baru mengambil frame Brasil jika antarmuka dalam bahasa Portugis Brasil, dan frame Internasional dalam bahasa lain. Fisika kebisingan, dispersi, dan panas tidak berubah menurut frame, dan hanya kriteria, nama, dan kutipan yang berubah.



<a id="tab:pha_frames"></a>



| **Frame** | **Kebisingan** | **Panas** | **Inventaris dan peta** |
|:---|:---|:---|:---|
| Brasil | NR-15 Anexo 1 ($q=5$) dan NHO-01 ($q=3$) \[15, 17\] | IBUTG dari NHO-06, NR-15 Anexo 3, dan tingkat tindakan NR-09 \[15, 16, 18\] | Inventaris PGR dari NR-1, peta risiko NR-5 \[24, 25\] |
| Internasional | 85 dB(A), $q=3$ (ACGIH TLV, ISO 9612) \[26\] | WBGT dari ISO 7243, ACGIH TLV \[19, 26\] | Inventaris risiko ISO 45001 \[27\] |
| Amerika Serikat | OSHA PEL ($q=5$) dan NIOSH REL ($q=3$) | WBGT dari ISO 7243, NIOSH REL \[19\] | Inventaris risiko ISO 45001 \[27\] |

Tabel 6: Frame standar pada studi kesehatan kerja.



##### Titik Kerja dan Kelompok Pajanan

Titik kerja adalah tempat orang menghabiskan waktu, dan kelompok pajanan homogen adalah sekumpulan pekerja dengan tugas yang sama, sehingga pajanannya sama. Setiap kelompok memiliki basis, tempat kelompok itu menghabiskan waktu yang tersisa dari tugasnya, dan tugas-tugasnya: tinggal di satu titik atau putaran keliling melalui beberapa titik, dengan menit di setiap titik, berapa kali per shift, dan berselang berapa shift. Sebuah tugas dapat membuka proses (pengambilan sampel, pengurasan, penggantian filter, pigging, pemeliharaan, atau pemuatan) dan memiliki aktivitas, dari istirahat sampai kerja sangat berat. **Usulkan dari pabrik** (*Propose from the plant*), pada tab **Titik kerja dan kelompok** (*Work points and groups*), menambahkan satu titik di setiap bangunan lokasi yang ditempati dan di samping setiap item yang dikunjungi orang, kelompok operator ruang kendali, dan kelompok operator lapangan, yang berkeliling item dua kali per shift. Jika tombol itu ditekan lagi, DWSIM hanya menambahkan yang belum ada, dan titik yang dihapus atau dipindahkan tim tetap seperti yang ditinggalkan tim.

Tab **Data senyawa** (*Compound data*) memuat batas pajanan kerja yang digunakan oleh pajanan bahan kimia: NR-15 Anexo 11, NIOSH REL, dan OSHA PEL. TLV ACGIH dilindungi hak cipta oleh ACGIH, sehingga DWSIM tidak menyertakannya, dan tim dapat mengetikkannya.

##### Kebisingan

Tab **Kebisingan** (*Noise*) menghitung daya bunyi katup kendali pada flowsheet dengan IEC 60534-8-3 untuk gas dan IEC 60534-8-4 untuk cairan \[13, 14\], daya bunyi pompa, kompresor, dan ekspander menurut dayanya (Bies dan Hansen), dan daya bunyi pendingin udara menurut kecepatan ujung kipasnya. Kemudian tab ini merambatkan bunyi ke permukaan tanah dengan ISO 9613-2 \[20\], dalam oktaf dari 63 Hz sampai 8 kHz, dengan memperhitungkan jarak, absorpsi udara, tanah, dan penghalangan oleh peralatan besar dan bangunan. Tim dapat mengetikkan daya bunyi dari pabrikan, mengecualikan sebuah sumber, atau menambahkan sumber yang tidak dimodelkan DWSIM, seperti flare atau fired heater. Dosis harian setiap kelompok mengikuti shift-nya pada hari ketika semua tugas dilakukan, terhadap kriteria dari frame, dan tingkat tindakan adalah dosis 50 %. Denah tata letak dan jendela 3D menggambar peta kebisingan dalam pita 5 dB(A).



<a id="fig:pha_noise"></a>
![Tab Kebisingan pada contoh: sumber, dosis harian kelompok, dan level di titik kerja.](images/screens_pha/pha_17_noise.png)

*Gambar 14: Tab Kebisingan pada contoh: sumber, dosis harian kelompok, dan level di titik kerja.*



##### Bahan Kimia

Tab **Bahan kimia** (*Chemicals*) memperkirakan emisi fugitif setiap item dari fitting-nya (katup, seal pompa dan kompresor, katup pelepas, konektor, jalur ujung terbuka, dan sambungan pengambilan sampel), layanannya, dan faktor emisi rata-rata dari EPA-453/R-95-017 \[21\]. Tab ini menyebarkan emisi ke titik kerja di luar ruangan dengan plume Gauss dalam cuaca dengan angin terendah dan arah terburuk untuk setiap titik, dan ke titik di dalam bangunan yang berisi peralatan dengan model kotak yang tercampur sempurna. Tugas yang membuka proses menambahkan puncaknya di medan dekat pekerja, menurut model dua zona AIHA. Pajanan sebuah kelompok adalah rata-rata tertimbang waktu selama shift dengan puncak 15 menitnya, dan jika shift lebih lama dari 8 jam, batasnya diturunkan menurut Brief dan Scala. Untuk campuran, DWSIM menjumlahkan rasio setiap senyawa terhadap batasnya. Keputusan membandingkan pajanan dengan batas dari frame: di atas batas, di atas tingkat tindakan (setengah dari batas), atau di bawah tingkat tindakan.

##### Panas

Tab **Panas** (*Heat*) menemukan permukaan panas pada model pabrik 3D, yang lebih dari 5 °C di atas suhu udara, beserta insulasinya, dan di setiap titik kerja menghitung suhu udara, suhu radiasi rata-rata, suhu bola (ISO 7726), dan suhu bola basah alami (Liljegren et al.), lalu dari nilai-nilai tersebut menghitung WBGT \[19\]. Titik di luar ruangan terkena matahari jika pengaturan memberikan iradiansi matahari, dan titik di dalam bangunan yang berisi peralatan panas mengambil udara bangunan yang lebih hangat. Batas mengacu pada jam terpanas dalam kerja, sehingga DWSIM mengambil 60 menit dari shift setiap kelompok yang paling jauh di atas batas untuk aktivitasnya sendiri, dan membandingkan WBGT rata-rata dan laju metabolik $M$ (dalam W) selama menit-menit itu dengan batas, $56.7 - 11.5\log_{10}M$, dan tingkat tindakan, $59.9 - 14.1\log_{10}M$. Angka-angka ini adalah angka NR-15 Anexo 3 dan NR-09, ACGIH TLV dan batas tindakannya, serta NIOSH REL dan RAL, sehingga angkanya sama pada ketiga frame.



<a id="fig:pha_heat"></a>
![Tab Panas pada contoh: permukaan panas, jam terpanas setiap kelompok, dan lingkungan termal di titik kerja.](images/screens_pha/pha_19_heat.png)

*Gambar 15: Tab Panas pada contoh: permukaan panas, jam terpanas setiap kelompok, dan lingkungan termal di titik kerja.*



##### Katup Manual

Tab **Katup manual** (*Manual valves*) memeriksa katup tangan pada model pabrik 3D menurut ABS Guide for Ergonomic Notations \[22\] dan EN 12570 \[23\]. Untuk setiap katup, DWSIM menemukan permukaan tempat operator berdiri, yaitu permukaan tanah atau platform dalam jarak 600 mm dari katup, dan menentukan apakah operator harus menjangkau melewati pagar pengaman. DWSIM membandingkan tinggi roda tangan atau tuas di atas permukaan itu dengan pita kategori katup, dan gaya pada tepi roda dengan 450 N untuk membuka katup dan dengan gaya operasi EN 12570. Gaya berasal dari perkiraan penyaringan torsi dari tekanan pada katup yang tertutup, sampai tim mengetikkan angka dari pabrikan. Keputusannya adalah *perlu diubah*, *sebaiknya diperbaiki*, atau *baik*, dan temuan menyebutkan cara memperbaiki katup.

Jika drainase pabrik digambar di jendela 3D, katup drainnya adalah katup manual seperti yang lain. Drain jarang dibuka, hanya untuk pemeliharaan, sehingga katupnya termasuk kategori 3. Katup pertama setiap drain juga menunjukkan apa yang diterima drain itu dan ke mana drain itu mengalir. Fluida yang terbakar atau beracun yang dikirim ke corong terbuka, dan drain berbahaya di atas tekanan blok ganda dengan satu katup, memerlukan perubahan, karena drain tertutup dan dua katup yang dipasang seri adalah praktik yang lazim. Drain yang lebih panas dari 60 °C sebaiknya diperbaiki, karena fluida itu membakar kulit yang terpercik (ISO 13732-1 \[32\]): operator memerlukan sarung tangan dan pelindung wajah, atau drain itu memerlukan pendingin.

Drain yang lebih dingin dari 0 °C sebaiknya diperbaiki, karena katup dan salurannya membeku dan dingin membakar kulit (ISO 13732-3 \[33\]): operator memerlukan sarung tangan berinsulasi dan pelindung wajah. Drain yang lebih dingin dari $-29$ °C memerlukan perubahan, karena baja karbon sistem drainase biasa menjadi getas di bawah batas yang ditetapkan ASME B31.3 \[34\] untuknya tanpa uji impak. Drain seperti itu memerlukan drum drain dingin atau vaporizer, atau bejana dihangatkan dulu sebelum dikuras.

##### Bekerja di Ketinggian

Tab **Bekerja di ketinggian** (*Work at height*) mendaftar platform, tangga vertikal, dan tangga pada model pabrik 3D: cincin pada bejana tinggi, platform yang ditambahkan DWSIM pada katup yang lebih tinggi dari 1.83 m, dan akses yang digambar pengguna, diterima dari usulan, atau ditemukan di model yang diimpor atau awan titik. Kolom Sumber menyatakan dari mana setiap tempat berasal. Platform dengan tinggi jatuh lebih dari 0.5 m memerlukan pegangan tangan setinggi 1.1 m, rel tengah, dan papan kaki (ISO 14122-3 \[29\]). Tangga vertikal yang naik lebih dari 3 m memerlukan sangkar atau sistem penahan jatuh, dan di atas 10 m tangga itu naik dalam bagian-bagian yang digeser dengan tinggi paling banyak 6 m (ISO 14122-4). Tangga memiliki kemiringan 20 hingga 45 derajat dan lebar paling sedikit 600 mm. Katup yang mengatur aliran sering dioperasikan, sehingga lebih baik dicapai dengan tangga daripada dengan tangga vertikal (ISO 14122-1). Pekerjaan di tempat yang lebih tinggi dari 2 m adalah pekerjaan di ketinggian menurut NR-35 \[30\]. Waktu untuk mencapai suatu tempat, dan setiap katup manual, adalah angka penapisan: berjalan dari ruang kendali melalui rute yang 30 % lebih panjang daripada garis lurus, 5 s untuk menaiki tangga vertikal, dan pemanjatan 0.25 m/s pada tangga vertikal atau 0.35 m/s pada tangga.

Jika sistem pelepasan pabrik digambar, kolom Flare memberikan radiasi flare elevasinya di setiap tempat saat flare membakar pelepasan puncak, menurut pendekatan sederhana API 521 \[31\]: 20 % panas gas dipancarkan dari sebuah titik di ujung cerobong, tanpa angin dan tanpa matahari. Orang dapat tinggal di tempat yang radiasinya hingga 1.58 kW/m$^2$, bertindak selama 2 hingga 3 menit hingga 4.73 kW/m$^2$, dan bertindak hingga 30 s hingga 6.31 kW/m$^2$, sehingga tempat di atas 4.73 kW/m$^2$ memerlukan perubahan dan tempat di atas 1.58 kW/m$^2$ sebaiknya diperbaiki. Flare darat tertutup menjaga nyalanya di dalam cangkangnya, sehingga studi tidak menghitung radiasinya. Ventilasi katup pelepas ke atmosfer berakhir 3 m di atas platform dalam radius 15 m darinya, dan platform yang tidak memenuhi ketentuan ini memerlukan perubahan.

##### Inventaris Risiko

Tab **Inventaris risiko** (*Risk inventory*; **Inventaris PGR** pada kerangka Brasil) menggabungkan hasil tab-tab lain ke dalam satu inventaris: untuk setiap kelompok, kebisingannya, panasnya, setiap senyawa yang dihirupnya, campurannya, katup manual, bekerja di ketinggian, drain, dan radiasi flare jika kelompok itu bekerja di pabrik, beserta sumber, kemungkinan bahaya, dan paparan terhadap batasnya. DWSIM menilai probabilitas dari 1 hingga 4 dari paparan terhadap batas, menurut kategori paparan pada strategi AIHA \[28\], dan tingkat keparahan dari 1 hingga 4 dari bahaya agen itu, menurut peringkat dampak kesehatan pada strategi yang sama. Tingkatnya adalah hasil kali keduanya: rendah hingga 3, sedang hingga 6, tinggi hingga 9, dan kritis mulai 12. Tim mengetikkan peringkatnya sendiri jika peringkat DWSIM tidak berlaku, juga pengendalian yang ada dan tindakan pada rencana, dan studi hanya menyimpan apa yang diketikkan tim, sehingga inventaris mengikuti setiap perubahan pada tab-tab lain.



<a id="fig:pha_pgr"></a>
![Inventaris risiko pada contoh, dengan matriks probabilitas dan keparahannya.](images/screens_pha/pha_21_pgr.png)

*Gambar 16: Inventaris risiko pada contoh, dengan matriks probabilitas dan keparahannya.*



#### Peta Risiko {#sec:pha_riskmap}

Peta risiko adalah gambar pabrik dengan lingkaran di setiap tempat orang menghadapi risiko, yang dipasang di pintu masuk setiap area. Warnanya berasal dari Portaria 25/1994 dari NR-5 \[25\]: hijau untuk risiko fisik, merah untuk kimia, cokelat untuk biologis, kuning untuk ergonomis, dan biru untuk kecelakaan. Setiap lingkaran berukuran kecil, sedang, atau besar menurut keparahan risikonya, dan risiko-risiko dengan tempat dan ukuran yang sama berbagi satu lingkaran yang dibagi menjadi sektor. Tab **Peta risiko** (*Risk map*) pada grup **Tata letak** (*Layout*), yang bernama **Peta risiko (NR-5)** (*Risk map (NR-5)*) pada frame Brasil, mengusulkan risiko dari apa yang sudah dimiliki studi: sumber kebisingan, permukaan panas dan dingin, senyawa beracun dan korosif pada item, pajanan di titik kerja, katup manual, kebakaran dan ledakan setiap item dengan material mudah terbakar, tekanan setiap bejana menurut ekuivalen TNT-nya, mesin berputar, peralatan yang lebih tinggi dari 4 m, serta ruang kendali, gudang, bengkel, gardu induk, dan gerbang lokasi. Komite keselamatan (CIPA di Brasil) meninjau peta: komite mengubah ukuran atau teks sebuah risiko, menyisihkan risiko yang tidak berlaku, dan menambahkan risikonya sendiri.



<a id="fig:pha_riskmap"></a>
![Tab Peta risiko pada contoh: 10 risiko yang diusulkan DWSIM di 6 tempat.](images/screens_pha/pha_22_risk_map.png)

*Gambar 17: Tab Peta risiko pada contoh: 10 risiko yang diusulkan DWSIM di 6 tempat.*



**Tampilkan di denah tata letak** (*Show on the plot plan*) menggambar lingkaran di bawah setiap tempat, dan **Tampilkan dalam 3D** (*Show in 3D*) menggambar cincin di permukaan tanah untuk setiap risiko dengan warna kelompoknya (Gambar [18](#fig:pha_3d_riskmap)). **Simpan poster...** (*Save the poster...*) menuliskan peta pada halaman A3 lanskap, sebagai PDF atau PNG, dengan denah dan tabel risiko (Gambar [19](#fig:pha_poster)). **Formulir dokumen...** (*Document form...*), di samping **Ekspor ke Excel...**, memilih formulir buku kerja dan poster, Petrobras N-381 atau ISO 7200, dan mengisi kolom-kolomnya (bagian [Formulir dokumen](247-gambar-dengan-cadcraft.md#sec:document_forms)).



<a id="fig:pha_3d_riskmap"></a>
![Peta risiko pada contoh di jendela 3D.](images/screens_pha/pha_3d_risk_map.jpg)

*Gambar 18: Peta risiko pada contoh di jendela 3D.*





<a id="fig:pha_poster"></a>
![Poster peta risiko pada contoh, pada halaman A3.](images/screens_pha/pha_22b_poster.png)

*Gambar 19: Poster peta risiko pada contoh, pada halaman A3.*



#### Pengaturan dan Ekspor

Tab **Pengaturan** (*Settings*) memuat setiap asumsi studi: suhu yang membuat permukaan menjadi panas atau dingin, kriteria beracun, area, diameter lubang, koefisien discharge, kasus cuaca, suhu dan kelembapan ambien, ketinggian pelepasan, level panas dan overpressure, kekuatan ledakan, kedalaman genangan tanpa tanggul, pelepasan terlama dan pajanan terlama, pertukaran udara bangunan, batas lokasi, arah angin pada gambar 3D, dan batas kategori frekuensi. Lebih ke bawah terdapat pengaturan area berbahaya, penempatan bangunan, air pemadam, jalur evakuasi, kontur risiko, dan studi kesehatan kerja. Tekan **Terapkan dan susun ulang** (*Apply and build again*) untuk menjalankan studi dengan nilai yang baru.

**Ekspor ke Excel...** (*Export to Excel...*) menuliskan seluruh studi ke buku kerja, dengan satu lembar untuk setiap bagian: inventaris, area, senyawa per item, data senyawa, pelepasan, efek dan zonanya, bangunan, lembar kerja PrHA, matriks risiko, area berbahaya, penempatan bangunan dan kontribusinya, cakupan pemadam, kebutuhan air pemadam, jalur evakuasi dan jalan keluar yang disarankan, risiko individu, populasi dan kurva F-N, sumber dan dosis kebisingan, sumber dan pajanan bahan kimia, sumber panas dan tekanan panas, katup manual, inventaris risiko, dan peta risiko. Jika studi memiliki item dari asisten AI, buku kerja mencantumkannya pada lembar **Item yang dibantu AI** (*AI-assisted items*).

Jendela Laporan (*Report*) dari menu Hasil (*Results*) memiliki bagian untuk setiap bagian studi yang memiliki hasil: **Risiko kuantitatif** (*Quantitative risk*), **Kebisingan kerja** (*Occupational noise*), **Pajanan bahan kimia di tempat kerja** (*Occupational chemical exposure*), **Tekanan panas kerja** (*Occupational heat stress*), **Ergonomi katup manual** (*Ergonomics of the manual valves*), **Inventaris risiko kerja** (*Occupational risk inventory*), dan **Peta risiko pabrik** (*Risk map of the plant*), masing-masing dengan denah tata letak, tabel, dan metodenya.

#### Petunjuk dan Tinjauan {#sec:pha_hints}

Jendela PrHA memiliki panel **Petunjuk** (*Hints*) yang sama dengan jendela HAZOP (bagian [Petunjuk dan Tinjauan](255-studi-hazop.md#sec:hazop_hints)). Ketika sebuah baris lembar kerja atau bangunan pada penempatan memiliki petunjuk terbuka, sebuah bola lampu muncul pada header barisnya: kuning untuk informasi, oranye jika salah satu petunjuk adalah peringatan. Panel menampilkan petunjuk baris terpilih pada tab Lembar kerja PrHA dan bangunan terpilih pada tab Penempatan bangunan, dan pada tab lain panel menampilkan petunjuk seluruh studi. Tombol **Petunjuk** di bagian atas menghitung petunjuk yang terbuka.

Pemeriksaan DWSIM menemukan bangunan yang ditempati yang diminta penempatan untuk diperkuat atau dipindahkan sementara rekomendasi lembar kerja tidak menyebutkannya, setiap titik kumpul di dalam zona bahaya suatu skenario, kebakaran terbesar yang memerlukan lebih banyak air daripada yang diberikan outlet pemadam, kategori setelah rekomendasi yang lebih buruk daripada sebelumnya atau lebih rendah tanpa catatan, baris dengan keparahan tertinggi tanpa rekomendasi yang mengisolasi inventaris, kategori tim yang berselisih dua langkah atau lebih dari DWSIM, dan rekomendasi HAZOP untuk node yang tidak disebutkan oleh baris PrHA-nya. **Sisihkan** (*Set aside*) membuang temuan yang telah dipertimbangkan tim, dan **Tampilkan baris** (*Show the row*) menuju baris atau bangunan petunjuk tersebut.

Tombol di bawah panel mengirim permintaan ke asisten AI DWSIM tentang apa yang dipilih: **Tinjau hipotesis ini** (*Review this hypothesis*) (atau **Review this building**, **Tinjau studi** (*Review the study*)), **Apa yang kurang?** (*What’s missing?*), dan **Pertanyakan kategori** (*Challenge the categories*). Asisten menuliskan poinnya ke dalam panel sebagai petunjuk, masing-masing dengan buktinya. Petunjuk asisten tentang suatu baris dapat membawa perubahan padanya: teks yang ditambahkan DWSIM pada penyebab, deteksi, rekomendasi, atau catatan, dan kategori yang ditetapkannya. DWSIM menuliskan perubahan ke dalam baris hanya ketika tim menekan **Accept the change**.



<a id="fig:pha_hints"></a>
![Petunjuk hipotesis 3 pada contoh: baris dengan keparahan IV tanpa rekomendasi yang mengisolasi inventaris.](images/screens_pha/pha_14_hints.png)

*Gambar 20: Petunjuk hipotesis 3 pada contoh: baris dengan keparahan IV tanpa rekomendasi yang mengisolasi inventaris.*



#### Contoh: Pabrik Pemisahan Dua Tahap

Contohnya adalah pabrik pemisahan dua tahap pada studi HAZOP (bagian [§](255-studi-hazop.md#sec:hazop)): umpan pada 30 bar menuju V-100, dan cairannya melewati LV-100 menuju V-200 pada 8 bar. Situsnya, yang dibangun pada jendela 3D, memiliki ruang kendali 36 m di timur V-100, kantor pabrik pada trailer 45 m di utara, gudang 32 m di barat, gedung administrasi 130 m di sebelah tenggara, dua hidran kebakaran, titik kumpul 90 m di barat, dan pagar 120 m kali 120 m dengan gerbang di sisi baratnya.

Inventaris memiliki 12 item pada 2 area, yang memuat 1945 kg, seluruhnya mudah terbakar (gambar [1](#fig:pha_inventory)). V-100 memuat 1067 kg cairan dan 117 kg uap pada 29 bar g dan 31.5 °C, dan bahayanya adalah *Mudah terbakar*, *Di atas titik nyala*, *Cairan yang menguap seketika*, dan *Tekanan*. Kebocoran kecil ruang gas V-100 melepaskan 0.18 kg/s pada $7.4\times10^{-5}$ per tahun, dan rupture melepaskan 707 kg/s dalam 0.2 s pada $3.5\times10^{-6}$ per tahun. Tabel [7](#tab:pha_example_effects) memberikan beberapa efeknya.



<a id="tab:pha_example_effects"></a>



| **Efek** | **Yang dicapainya** | **Keparahan** |
|:---|:---|:---|
| Jet fire, kebocoran kecil ruang gas V-100, D 5 m/s | 5 kW/m$^{2}$ pada 2.6 m (nyala 6.5 m) | II Marjinal |
| Pool fire, kebocoran kecil ruang cair V-100, D 5 m/s | 12.5 kW/m$^{2}$ pada 9.7 m, letalitas 1 % pada 10.5 m | III Kritis |
| Fireball, kebocoran besar ruang gas V-100 | 12.5 kW/m$^{2}$ pada 47.1 m, 5 kW/m$^{2}$ pada 81 m | III Kritis |
| Flash fire, kebocoran kecil ruang gas V-200, F 1.5 m/s | LFL (3.31 %) pada 11.7 m, setengah LFL pada 16.5 m | III Kritis |
| Ledakan, kebocoran kecil ruang gas V-100, D 5 m/s | 0.1 bar pada 8.7 m, 0.03 bar pada 23.8 m | II Marjinal |

Tabel 7: Beberapa efek pada contoh.



Klasifikasi area berbahaya menemukan 35 sumber pelepasan: 22 di antaranya membentuk Zona 2 yang mencapai hingga 3.6 m, dan 13 memiliki jangkauan yang dapat diabaikan. Pada penempatan bangunan (gambar [5](#fig:pha_siting)), ruang kendali memiliki risiko individu sebesar $1.6\times10^{-5}$ per tahun dan keputusan *Kurangi (ALARP)*; ledakan memberikan 99 % risikonya. Kantor pabrik adalah trailer kayu ringan di dalam zona 1 API RP 753, dan keputusannya adalah *Pindahkan*. Gudang tidak ditempati, dan gedung administrasi memiliki $2.0\times10^{-6}$ per tahun dan *Kurangi (ALARP)*. Potensi kehilangan nyawa seluruh bangunan adalah $4.7\times10^{-4}$ per tahun.

Kedua hidran mencapai V-100 dan V-200, tetapi pool fire V-100 memberikan 139.1 kW/m$^{2}$ pada V-100 dan jet fire V-200 memberikan 149.5 kW/m$^{2}$ pada V-200, sehingga kedua bejana memerlukan pendinginan tetap, dan DWSIM menyarankan sistem semprot pada masing-masing. Kebakaran rancangan adalah fireball dari rupture ruang gas V-100, yang meminta 223 L/menit pendinginan dan 1900 L/menit aliran selang, atau 255 m$^{3}$ air untuk 120 menit kebakaran (gambar [6](#fig:pha_coverage)). Jalur evakuasi memiliki 5 pos, 1 titik kumpul, dan 24 zona bahaya. Flash fire dari rupture lini 8 mencakup satu-satunya titik kumpul pada cuaca F, sehingga titik kumpul kedua di sisi lain pabrik menjadi rekomendasinya.

Lembar kerja memiliki 28 hipotesis kecelakaan (gambar [10](#fig:pha_worksheet)): 7 dapat ditoleransi dan 21 sedang, dan matriks tidak memiliki risiko yang tidak dapat ditoleransi. Untuk rupture ruang gas V-100, dengan frekuensi A dan keparahan IV, DWSIM merekomendasikan detektor gas mudah terbakar dengan alarm, katup penutup yang dioperasikan jarak jauh untuk mengisolasi inventaris V-100, proteksi kebakaran pasif dan pendinginan peralatan di dekatnya, peninjauan penempatan ruang kendali, dan analisis risiko kuantitatif atas risiko bagi publik di luar batas situs. Pemeriksaan pada panel petunjuk menemukan bahwa kantor pabrik harus dipindahkan, bahwa flash fire lini 8 mencakup satu-satunya titik kumpul, dan bahwa empat baris dengan keparahan IV tidak memiliki katup penutup yang dioperasikan jarak jauh di antara rekomendasinya.

Kontur risiko menghitung 172 skenario yang memiliki frekuensi (Gambar [11](#fig:pha_risk)). Risiko individu tertinggi adalah $1.7\times10^{-4}$ per tahun, di item, dan di pagar risiko mencapai $6.9\times10^{-6}$ per tahun, yang berada dalam pita ALARP kriteria publik. Ruang kendali memiliki risiko lokasi $2.2\times10^{-5}$ dan risiko orang $5.1\times10^{-6}$ per tahun. Kurva F-N naik sampai 6 kematian, dari ledakan akibat pecahnya jalur pada cuaca F, dan tetap berada dalam pita ALARP, dan potensi kehilangan nyawa adalah $1.9\times10^{-4}$ per tahun.

Ketika DWSIM mengusulkan titik kerja dan kelompok, DWSIM menambahkan 5 titik dan kedua kelompok. Kelima katup kendali adalah satu-satunya sumber kebisingan: PV-200 adalah yang paling bising, dengan daya bunyi 89.7 dB(A), dan level tertinggi pada peta adalah 80.1 dB(A) di dekatnya (Gambar [14](#fig:pha_noise)). Sebanyak 17 titik emisi bocor total 0.632 kg/h, dan kelompok-kelompok menghirup 0.076 dan 0.078 ppm n-heksana terhadap NIOSH REL 50 ppm. V-100 adalah satu-satunya permukaan panas, pada 31.5 °C, dan jam terpanas kedua kelompok memiliki WBGT 22.5 °C terhadap batas 30.8 dan 30.0 °C (Gambar [15](#fig:pha_heat)). Satu-satunya katup manual, FV-100, memiliki roda tangan 2020 mm di atas permukaan tanah, yang berada di luar jangkauan, sehingga katup itu memerlukan platform, roda rantai, atau batang perpanjangan. Inventaris risiko memiliki 17 risiko, dan semuanya rendah kecuali katup manual operator lapangan, yang tinggi (Gambar [16](#fig:pha_pgr)). Peta risiko memiliki 10 risiko di 6 tempat: 2 besar, 5 sedang, dan 3 kecil (Gambar [17](#fig:pha_riskmap)).

#### Keterbatasan

- Frekuensinya adalah frekuensi generik dari Purple Book. Lubang sedang dan besar pada bejana tidak memiliki frekuensi di sana, sehingga tidak menjadi baris lembar kerja.

- Model efeknya adalah model penapisan di atas tanah datar. Awan mengikuti kepulan Gauss, dan ledakan mengikuti metode multi-energi TNO dengan satu kekuatan ledakan untuk seluruh pabrik.

- Posisi berasal dari model pabrik 3D dan dari lokasi jendela 3D. Volume atau panjang yang diperkirakan DWSIM dari tata letak diberi tanda bintang.

- Klasifikasi area berbahaya adalah usulan awal, dan tim memeriksanya terhadap standar sebelum masuk ke gambar.

- DWSIM tidak tahu seberapa besar sebuah rekomendasi menurunkan frekuensi atau keparahan, sehingga tim menetapkan kategori setelah rekomendasi.

- Lembar kerja PrHA diekspor ke buku kerja Excel. Jendela Laporan memiliki bagian untuk risiko kuantitatif, studi kesehatan kerja, dan peta risiko, dan tidak memiliki bagian untuk lembar kerja.

- Risiko individu dihitung untuk orang di luar ruangan yang tidak menyelamatkan diri, dari model penapisan di atas tanah datar, sehingga kontur merupakan perkiraan awal untuk penentuan lokasi dan perencanaan penggunaan lahan.

- Paparan kerja adalah perkiraan dari model untuk pabrik dalam operasi normal. Faktor emisi menggambarkan pabrik tanpa program deteksi dan perbaikan kebocoran, tab panas memakai satu set kondisi cuaca, dan torsi sebuah katup adalah perkiraan penapisan. Tim memeriksa risiko tinggi dan kritis dengan pengukuran sebelum bertindak berdasarkan risiko tersebut.

- Inventaris risiko dan peta risiko mencakup agen yang dapat ditemukan DWSIM dalam studi, model pabrik 3D, dan lokasi. Getaran, radiasi, ruang terbatas, kontak kulit, dan risiko pekerjaan tidak termasuk di dalamnya, sehingga tim menambahkannya.

- Pemetaan api dan gas mengambil awan dari model penapisan pada ketinggian pelepasan dalam pengaturan, tanpa penghalang atau pengurungan, dan jangkauan detektor nyala dari akar kuadrat pelepasan kalor. Target dan api rancangannya adalah nilai bawaan yang ditetapkan oleh tim.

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

CETESB, Norma P4.261, Risco de Acidente de Origem Tecnológica: Método para Decisão e Termos de Referência, Companhia Ambiental do Estado de São Paulo, São Paulo.

IEC 60534-8-3, Industrial-process control valves, Part 8-3: Noise considerations, Control valve aerodynamic noise prediction method, International Electrotechnical Commission, Geneva.

IEC 60534-8-4, Industrial-process control valves, Part 8-4: Noise considerations, Prediction of noise generated by hydrodynamic flow, International Electrotechnical Commission, Geneva.

Ministério do Trabalho e Emprego, NR-15, Atividades e Operações Insalubres, Anexos 1, 3 e 11, Brasília.

Ministério do Trabalho e Emprego, NR-09, Avaliação e Controle das Exposições Ocupacionais a Agentes Físicos, Químicos e Biológicos, Anexo 3, Brasília.

FUNDACENTRO, NHO 01, Avaliação da Exposição Ocupacional ao Ruído, São Paulo, 2001.

FUNDACENTRO, NHO 06, Avaliação da Exposição Ocupacional ao Calor, edisi ke-2, São Paulo, 2017.

ISO 7243:2017, Ergonomics of the thermal environment, Assessment of heat stress using the WBGT index, International Organization for Standardization, Geneva, 2017.

ISO 9613-2:1996, Acoustics, Attenuation of sound during propagation outdoors, Part 2: General method of calculation, International Organization for Standardization, Geneva, 1996.

U.S. Environmental Protection Agency, Protocol for Equipment Leak Emission Estimates, EPA-453/R-95-017, Research Triangle Park, 1995.

American Bureau of Shipping, Guide for Ergonomic Notations, Houston, 2021.

EN 12570, Industrial valves, Method for sizing the operating element, European Committee for Standardization, Brussels.

Ministério do Trabalho e Emprego, NR-1, Disposições Gerais e Gerenciamento de Riscos Ocupacionais, Brasília.

Ministério do Trabalho e Emprego, NR-5, Comissão Interna de Prevenção de Acidentes, dan Portaria 25 tanggal 29 Desember 1994 (peta risiko), Brasília.

ACGIH, TLVs and BEIs, American Conference of Governmental Industrial Hygienists, Cincinnati.

ISO 45001:2018, Occupational health and safety management systems, Requirements with guidance for use, International Organization for Standardization, Geneva, 2018.

Jahn, S. D., Bullock, W. H., Ignacio, J. S., A Strategy for Assessing and Managing Occupational Exposures, edisi ke-4, AIHA, Falls Church, 2015.

ISO 14122, Safety of machinery, Permanent means of access to machinery, Parts 1, 3 and 4, International Organization for Standardization, Geneva, 2016.

Ministério do Trabalho e Emprego, NR-35, Trabalho em Altura.

Standar API 521, Pressure-relieving and Depressuring Systems, 7th ed., American Petroleum Institute, Washington, 2020.

ISO 13732-1:2006, Ergonomics of the thermal environment, Methods for the assessment of human responses to contact with surfaces, Part 1: Hot surfaces, International Organization for Standardization, Geneva, 2006.

ISO 13732-3:2005, Ergonomics of the thermal environment, Methods for the assessment of human responses to contact with surfaces, Part 3: Cold surfaces, International Organization for Standardization, Geneva, 2005.

ASME B31.3-2022, Process Piping, The American Society of Mechanical Engineers, New York, 2022.

ISA-TR84.00.07-2026, Guidance on the Evaluation of Fire, Combustible Gas, and Toxic Gas System Effectiveness, International Society of Automation, Research Triangle Park, 2026.

