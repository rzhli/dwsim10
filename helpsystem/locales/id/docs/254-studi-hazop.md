# Studi HAZOP

#### Ikhtisar {#ikhtisar-73}

Studi bahaya dan operabilitas (HAZOP) menelusuri pabrik satu bagian dalam satu waktu dan menanyakan, untuk setiap variabel proses, apa yang terjadi jika variabel tersebut menyimpang dari maksud rancangan: tekanan lebih tinggi, aliran lebih kecil, tanpa level, aliran balik. Untuk setiap penyimpangan, tim menuliskan penyebab, konsekuensi, pengaman yang mendeteksi atau menghentikannya, risiko, dan rekomendasi. Metode ini dijelaskan dalam IEC 61882 \[1\], dan pedoman CCPS \[2\] serta panduan HAZOP oleh Crawley dan Tyler \[3\] menjelaskan cara tim menjalankannya.

Tim HAZOP menghabiskan banyak waktu menyalin informasi yang sudah ada di dalam simulasi: kondisi operasi setiap lini, loop, batas alarm, interlock, dan katup pelepas. Studi HAZOP DWSIM bermula dari informasi tersebut. DWSIM mengusulkan node, menuliskan penyebab yang dapat ditemukannya pada diagram alir beserta pengamannya, dan memberikan setiap penyebab angkanya dari model tunak dan, jika diagram alir memiliki pengaturan dinamis, dari proses dinamis. Tim membaca, mengoreksi, dan melengkapi lembar kerja, memeringkat risiko, dan menuliskan rekomendasi. Apa pun yang diusulkan program atau asisten AI tetap berupa draf hingga tim menerimanya.

Studi HAZOP merupakan bagian dari DWSIM Patreon, level 2 (Premium), pada antarmuka Klasik dan antarmuka lintas platform. Setelah langganan aktif, menu **Keselamatan** (*Process Safety*) muncul pada bilah menu utama dengan entri **Studi HAZOP** (*HAZOP Study*). Studi disimpan di dalam berkas simulasi, sehingga ikut berpindah bersama diagram alir, dan satu diagram alir dapat memuat beberapa studi. Garis abu-abu di bagian bawah jendela menyatakan posisi studi: node, penyimpangan tanpa penyebab, draf yang harus ditinjau, penyebab tanpa peringkat, dan tindakan yang masih terbuka.

#### Studi dan Templatnya

Tab **Studi** (*Study*) memuat nama studi, fasilitas, ruang lingkup, dasar (kasus rancangan dan revisinya), tim, dan sesi. **Studi baru** (*New study*) memulai studi pada templat IEC 61882 berbahasa Inggris, dan daftar **Templat** (*Template*) dengan **Gunakan templat ini** (*Use this template*) mengubahnya. Templat menetapkan bahasa studi, parameter prosesnya, kata panduan setiap parameter, kolom lembar kerja, dan matriks risiko.

DWSIM menyertakan templat IEC 61882 dalam bahasa Inggris dan Portugis. Templat ini memiliki sebelas kata panduan IEC 61882:2016 (tidak ada, lebih, kurang, serta, sebagian, balik, selain, awal, lambat, sebelum, sesudah), sepuluh parameter (aliran, tekanan, temperatur, level, komposisi, reaksi, fasa, utilitas, start-up dan shutdown, perawatan), tiga belas kolom lembar kerja standar, dan matriks risiko 5x5 dengan kategori Rendah, Sedang, Tinggi, dan Sangat tinggi. Perusahaan dapat menyalin templat, mengubahnya, dan mengekspornya sebagai berkas JSON yang diimpor pihak lain. Setelah studi memiliki node, studi mempertahankan templatnya, karena penyimpangan pada lembar kerja mengikutinya.



<a id="fig:hazop_study"></a>
![Tab Studi pada studi contoh: rincian, templat, tim, dan sesi.](images/screens_hazop/hazop_en_01_study.png)

*Gambar 1: Tab Studi pada studi contoh: rincian, templat, tim, dan sesi.*



#### Node

**Usulkan node** (*Propose nodes*) membagi diagram alir menjadi node. Setiap node dimulai pada item utama (bejana, tangki, kolom, penukar, pemanas atau pendingin, reaktor, pompa, kompresor, atau ekspander) dan mengambil lini di sekitarnya hingga suatu batas. Batas adalah katup kendali, katup dengan penurunan tekanan di atas batas (3 bar secara bawaan), katup pelepas, atau item utama lain. Katup pada batas ikut pada node di hulunya, mixer ikut pada node yang diumpaninya, dan splitter ikut pada node yang mengumpaninya. Pengendali dan instrumen ikut pada node tempat besaran yang diukurnya berada, dan DWSIM menuliskan maksud rancangan untuk setiap node dari kondisi operasinya.

Tim kemudian membentuk node. Tim dapat menggabungkan node, membuat node baru dari beberapa objek node lain (**Jadikan node** (*Make a node of these*)), mengubah namanya, mengubah maksud rancangan dan warnanya, serta menambah atau menghapus objek. Objek diagram alir yang tidak berada pada node dicantumkan di bawah grid node. Ketika sebuah node dipilih, node tampil dengan warnanya pada diagram alir 2D, pada jendela 3D (**Tampilkan dalam 3D** (*Show in 3D*)), dan pada P&ID (**P&ID of the node**, yang digambar CADCraft dengan setiap node pada warna dan nomornya).

Di bawah objek, tab Node memuat batas rancangan peralatan node. Sampai tim menuliskan nilai lembar data, DWSIM mengestimasinya sebagai 1.1 kali tekanan operasi (minimal 1 bar di atasnya) dan temperatur operasi ditambah 25 °C, dan menandainya sebagai estimasi. Di bawah batas rancangan, grid isolasi manual memberikan katup tempat operator lapangan dapat mengisolasi node dan jarak tempuh ke setiap katup (bagian [Isolasi Manual dan Jendela 3D](#sec:hazop_3d)).



<a id="fig:hazop_nodes"></a>
![Tab Node dengan lini gas V-100, node yang dibuat tim dari node V-100.](images/screens_hazop/hazop_en_03_gas_node.png)

*Gambar 2: Tab Node dengan lini gas V-100, node yang dibuat tim dari node V-100.*



#### Penyimpangan, Penyebab, dan Pengaman

**Sarankan dari model** (*Suggest from the model*) pada tab Lembar kerja mengisi penyimpangan node dari templat dan menambahkan penyebab yang dapat ditemukan model berdasarkan aturan:

- katup kendali yang gagal tertutup, gagal terbuka, macet, atau bocor, pada keluaran gas atau cair bejana atau pada umpannya;

- katup manual yang tertutup karena kesalahan atau terbuka terlalu lebar;

- katup pada node di hulu yang gagal terbuka dan membiarkan gas lolos masuk ke node;

- pompa atau kompresor yang berhenti, yang juga menimbulkan aliran balik;

- hilangnya pendinginan atau pemanasan pada pendingin atau pemanas, serta fouling atau kebocoran tabung pada penukar;

- sensor loop yang membaca terlalu rendah atau tinggi, yang membuat pengendali menggerakkan katupnya ke arah yang salah;

- perubahan pada umpan, kegagalan udara instrumen atau daya, dan pool fire di bawah setiap bejana.

Setiap penyebab disertai pengaman yang dimiliki diagram alir untuk penyimpangannya: alarm H, HH, L, dan LL pada gauge, pengendali, interlock pada Simulator Pelatihan Operator (*Operator Training Simulator*), dan katup pelepas. Pengaman yang bergantung pada objek yang gagal tidak disertakan. Gauge yang mengawasi node adalah miliknya sendiri dan setiap gauge yang mengukur salah satu objeknya atau objek yang terhubung dengannya, sehingga transmiter tekanan bejana tetap menjaga bejana ketika tim menempatkannya pada node lini gas bejana. Misalnya, interlock yang menutup katup yang sama yang gagal terbuka tidak dihitung, dan pengendali tidak melindungi dari kegagalan katupnya sendiri atau sensornya sendiri.

Penyebab dari model masuk sebagai draf, dengan huruf miring, dengan sumber “model”. Tim menerimanya satu per satu (**Terima** (*Accept*)) atau sekaligus (**Terima semua draf** (*Accept all drafts*)), menghapus penyebab yang tidak berlaku, mengedit teksnya, dan menambahkan penyebabnya sendiri, yang tidak dapat dilihat aturan: kesalahan manusia, perawatan, korosi, kejadian eksternal, bahaya zat. Penyimpangan yang tidak berlaku pada node dapat diberi tanda demikian, dan lembar kerja menyembunyikannya.

Tombol di atas lembar kerja terbagi dalam empat kelompok: **Model** untuk apa yang dihitung DWSIM (**Sarankan dari model**, **Kuantifikasi dengan model**, dan **Simulasi dinamis...**), **Penyebab** (*Causes*) untuk apa yang dilakukan tim pada baris (**Tambah penyebab** (*Add cause*), **Hapus penyebab** (*Remove cause*), dan **Tidak berlaku**), **Draf** (*Drafts*) untuk penyebab yang ditulis aturan, dan **Asisten** (*Assistant*) untuk usulan asisten AI.

#### Kuantifikasi Tunak

**Kuantifikasi dengan model** (*Quantify with the model*) memberikan setiap penyebab node angkanya dari model tunak. Hasilnya masuk ke kolom Hasil model dan ke laporan.

Keluaran terblokir:  
bejana dapat mencapai tekanan tertinggi di hulunya (tekanan settle-out), yang dibandingkan studi dengan tekanan rancangannya. Ketika tekanan melampaui tekanan rancangan, beban pelepasan adalah aliran lini yang terblokir, dan DWSIM menentukan ukuran orifis dengan API 520 Bagian I \[4\] untuk tekanan pelepasan pada over-tekanan 10 %. Pada keluaran cair, studi juga memberikan waktu yang diperlukan level untuk mencapai bagian atas bejana.

Katup terbuka penuh:  
aliran berasal dari Kv katup itu sendiri dengan persamaan IEC 60534-2-1 \[6\]. Pada keluaran cair bejana, gas lolos masuk ke bejana di hilir, dan studi memberikan aliran gas, berapa kali lipat aliran gas normal bejana tersebut, dan beban pelepasan ketika tekanan hulu berada di atas tekanan rancangannya.

Hilangnya pendinginan atau pemanasan:  
DWSIM menyelesaikan diagram alir lagi dengan beban nol, melaporkan temperatur keluaran sebelum dan sesudah, dan mengembalikan diagram alir seperti semula.

Pool fire:  
masukan panas pada luas basah bejana dan beban pelepasan mengikuti API 521 \[5\].

#### Proses Dinamis

Ketika diagram alir memiliki jadwal dinamis dengan integrator, **Run in the dynamic model** menjalankan setiap penyebab node pada model dinamis, melalui sesi Simulator Pelatihan Operator (*Operator Training Simulator*), sementara operator tidak bertindak. **Simulasi dinamis ...**, pada kelompok Model di atas lembar kerja, menampilkan pengaturan proses. Pengaturan ini memilih jadwal, keadaan tersimpan tempat proses dimulai, durasi setiap proses (30 menit secara bawaan), kapan gangguan dimulai (1 menit secara bawaan), dan waktu yang diperlukan operator untuk menanggapi alarm (10 menit secara bawaan). Setiap gangguan dijalankan sekali, walaupun beberapa penyimpangan berbagi gangguan tersebut, dan pabrik kembali ke keadaannya setelah setiap proses.

Proses mencatat alarm dan trip beserta waktunya. Waktu keselamatan proses suatu penyimpangan berjalan dari alarm pertamanya (H atau L) hingga batasnya, yaitu alarm HH atau LL atau trip yang kondisinya mengawasi variabel yang sama. Lembar kerja menandai merah penyebab yang waktunya lebih singkat daripada waktu tanggap operator, dan penyebab yang batasnya datang tanpa alarm sebelumnya. Untuk katup level LV-100 yang macet pada pabrik pemisahan dua tahap, level mencapai H pada 17:05 dan HH pada 27:00 proses: operator memiliki 9.9 menit, kurang dari 10 menit waktu tanggap.



<a id="fig:hazop_dynamic"></a>
![Lembar kerja node V-100 dengan hasil proses dinamis.](images/screens_hazop/hazop_en_05_worksheet_dynamic.png)

*Gambar 3: Lembar kerja node V-100 dengan hasil proses dinamis.*



#### Isolasi Manual dan Jendela 3D {#sec:hazop_3d}

Grid isolasi manual pada tab Node mencantumkan katup tempat operator lapangan dapat mengisolasi node: katup manualnya, stasiun bypass setiap katup kendali, dan katup yang hanya ada di lapangan 3D. Untuk masing-masing, grid memberikan jarak tempuh dari ruang kendali. Setelah jendela 3D dibuka untuk diagram alir, jendela melaporkan pintu ruang kendalinya, dan DWSIM mengestimasi jarak tempuh sebagai jalur terpendek di sepanjang sumbu pabrik dari pintu terdekat, pada 1.2 m/s. Ketika seseorang berjalan dari pintu ke katup pada mode operator lapangan jendela 3D dan memutarnya, jendela mengukur waktu perjalanan, dan waktu tersebut menggantikan estimasi.

Setelah jarak tempuh diketahui, setiap penyebab model mendapat pengaman “Isolasi manual” yang menyatakan apa yang dilakukan operator lapangan (membuka bypass katup yang macet, menutup katup blok katup yang gagal terbuka, menutup atau membuka katup manual) dan berapa lama perjalanannya. Proses dinamis membandingkan waktu perjalanan ditambah satu menit bersiap dengan waktu yang diizinkan proses: waktu keselamatan proses, atau waktu dari gangguan hingga batas ketika alarm tidak datang sebelumnya.

Ketika sebuah baris lembar kerja dipilih, jendela 3D menempatkan pin di atas tempat konsekuensi (bejana yang level atau tekanannya mencapai batas), titik pelepasan, objek yang gagal, dan katup isolasi manual beserta jarak tempuhnya.



<a id="fig:hazop_3d"></a>
![Jendela 3D dengan node V-100 pada warnanya dan pin LV-100 yang macet: batas level V-100, dan penyebab dengan jarak tempuh ke bypass LV-100.](images/screens_hazop/hazop_3d_pins.jpg)

*Gambar 4: Jendela 3D dengan node V-100 pada warnanya dan pin LV-100 yang macet: batas level V-100, dan penyebab dengan jarak tempuh ke bypass LV-100.*



#### Peringkat, Rekomendasi, dan Tindakan

Setiap penyebab memiliki keparahan dan kemungkinan sebelum rekomendasi dan lagi setelahnya, dan matriks templat memberikan kategori risiko setiap pasangan. Lembar kerja mewarnai sel risiko menurut kategori. Setiap baris pada kolom Rekomendasi menjadi tindakan dengan nomor, pemilik, tenggat, status (terbuka, sedang berjalan, selesai), dan tanggapan. Tab **Tindakan** (*Actions*) mencantumkannya dengan filter menurut node, risiko, dan status, dan tab **Matriks risiko** menghitung penyebab pada setiap sel matriks, sebelum dan setelah rekomendasi.



<a id="fig:hazop_actions"></a>
![Daftar tindakan pada studi contoh.](images/screens_hazop/hazop_en_06_actions.png)

*Gambar 5: Daftar tindakan pada studi contoh.*





<a id="fig:hazop_matrix"></a>
![Matriks risiko pada studi contoh, sebelum dan setelah rekomendasi.](images/screens_hazop/hazop_en_07_matrix.png)

*Gambar 6: Matriks risiko pada studi contoh, sebelum dan setelah rekomendasi.*



#### Laporan

**Ekspor laporan** (*Export report*) menuliskan, ke dalam folder, laporan dalam Word dan PDF, workbook Excel dengan studi, satu lembar per node, dan daftar tindakan, daftar tindakan tersendiri, dan P&ID dengan node pada warnanya (satu dengan semua node, dan satu per node). Laporan memuat rincian studi, tim dan sesi, templat, gambar diagram alir dengan node, satu lembar kerja per node dengan angka model, skenario proses dinamis yang dikelompokkan menurut gangguan beserta trennya, matriks risiko, dan daftar tindakan. Ketika asisten AI membawa item ke studi, laporan diakhiri dengan item tersebut dan dengan jawaban tim untuk masing-masing (bagian [Petunjuk dan Tinjauan](#sec:hazop_hints)). **Formulir dokumen...** (*Document form...*) memilih formulir laporan, Petrobras N-381 atau ISO 7200, dan mengisi kolom-kolomnya (bagian [Formulir dokumen](247-gambar-dengan-cadcraft.md#sec:document_forms)).

Studi HAZOP juga masuk ke laporan simulasi. Ketika diagram alir memiliki studi HAZOP dan langganan adalah Premium, jendela Laporan pada menu Hasil menawarkan bagian **Studi HAZOP** (*HAZOP Study*), tempat Anda mencentang studi yang dimasukkan laporan. Bagian ini ditulis bersama bagian laporan lainnya, sebagai PDF, Word, Excel, atau HTML.

#### Asisten AI

Asisten AI DWSIM memiliki alat untuk studi HAZOP. Asisten membaca studi, node, dan angka model, dan menyusun draf apa yang tidak dapat dilihat aturan. Penyebab yang ditambahkan asisten masuk sebagai draf dengan sumber “asisten”. Untuk penyebab yang sudah dimiliki lembar kerja, apa yang diusulkan asisten (konsekuensi, pengaman, rekomendasi, dan peringkat) menunggu pada penyebab tersebut hingga tim mengklik **Terima usulan** (*Accept proposal*) atau **Reject proposal**.

#### Petunjuk dan Tinjauan {#sec:hazop_hints}

Jendela HAZOP memiliki panel **Petunjuk** (*Hints*) di samping tabnya. Ketika sebuah baris lembar kerja atau daftar node memiliki petunjuk terbuka, sebuah bola lampu muncul pada headernya: kuning untuk informasi, oranye jika salah satu petunjuk adalah peringatan. Panel menampilkan petunjuk baris terpilih (penyebab, penyimpangan, dan nodenya), atau petunjuk seluruh studi pada tab tanpa pilihan. Tombol **Petunjuk** di bagian atas menghitung petunjuk yang terbuka serta menyembunyikan atau menampilkan panel, dan daftar di atas petunjuk menampilkan semuanya, hanya peringatan, atau hanya yang berasal dari asisten. Ketika tim memilih sebuah petunjuk, panel menampilkan teksnya, buktinya, dan asalnya, dan tiga tombol menanggapinya: **Terima** (*Accept*) (atau **Terima usulan** (*Accept the proposal*), yang menuliskan usulan petunjuk ke dalam penyebab), **Sisihkan** (*Set aside*), dan **Tampilkan baris** (*Show the row*).

##### Pemeriksaan DWSIM

DWSIM memeriksa studi dengan sendirinya setiap kali studi berubah, tanpa asisten AI dan tanpa biaya. Pemeriksaan tersebut menemukan:

- pengaman yang memerlukan objek yang gagal, atau alarm atau trip yang membaca transmiter yang sama dengan loop kendali yang gagal;

- alarm yang menyisakan waktu bagi operator lebih singkat daripada waktu tanggap operator pada studi sebelum trip, pelepasan, atau batas rancangan;

- tekanan puncak di atas tekanan rancangan tanpa perangkat pelepas;

- penyebab yang diterima tanpa peringkat, risiko tinggi tanpa rekomendasi, dan peringkat setelah rekomendasi yang lebih buruk daripada sebelumnya;

- penyimpangan tanpa penyebab, dan node dengan hanya penyebab peralatan;

- batas rancangan yang masih berupa estimasi;

- tindakan tanpa pemilik atau tenggat, yang terlambat, atau yang dirumuskan secara samar.

Temuan tidak dapat diterima. Temuan hilang ketika tim mengubah studi, atau ketika tim menyisihkannya karena tidak menyetujuinya.

##### Tinjauan oleh Asisten

Tombol **Tinjau node ini** (*Review this node*), **Apa yang kurang?** (*What’s missing?*), dan **Tantang peringkat ini** (*Challenge this ranking*) mengirim permintaan tentang node atau penyebab terpilih ke asisten AI, yang terbuka pada diagram alir dengan permintaan tersebut sebagai pertanyaan pengguna. Asisten membaca temuan DWSIM dan lembar kerja, dan menuliskan poinnya sebagai petunjuk pada panel, masing-masing dengan buktinya dan, untuk penyebab, usulan opsional. Petunjuknya masuk ke dalam studi hanya ketika tim menerimanya.

Kedalaman tinjauan mengikuti model AI. Model pada komputer pengguna dengan kurang dari 30 miliar parameter meninjau pada kedalaman dasar: model menjelaskan temuan DWSIM di chat dan menuliskan paling banyak dua petunjuk, tanpa usulan. Model lokal yang lebih besar atau model yang di-hosting (Claude, GPT, Gemini) meninjau pada kedalaman penuh: model juga membaca alarm dan hasil model node, mencari basis pengetahuannya untuk daftar periksa peralatan, kriteria lapisan perlindungan independen, dan penyebab kesalahan manusia serta perawatan, dan menuliskan petunjuk dengan usulan. Halaman pengaturan asisten memiliki opsi **Safety review depth** untuk menetapkan kedalaman.

Untuk penyebab “LV-100 gagal tertutup” pada contoh, tinjauan penuh oleh claude-opus-5-5 menuliskan empat petunjuk (gambar [7](#fig:hazop_hints)). Petunjuk pertama menyatakan bahwa bypass manual LV-100 tidak dapat dihitung sebagai lapisan perlindungan independen, karena alarm tidak memanggil operator ke sana pada proses dinamis. Petunjuk kedua menyatakan bahwa konsekuensi tidak mencantumkan 37.1 bar g dari proses tersebut. Petunjuk ketiga mengusulkan peringkat 4D sebelum dan 4B setelah trip level sangat tinggi dan katup pelepas. Petunjuk keempat menyatakan bahwa LIC-100 dan alarm level membaca transmiter yang sama.



<a id="fig:hazop_hints"></a>
![Petunjuk untuk penyebab “LV-100 gagal tertutup”: temuan DWSIM (kuning dan oranye) dan tinjauan asisten AI (biru).](images/screens_hazop/hazop_en_08_hints.png)

*Gambar 7: Petunjuk untuk penyebab “LV-100 gagal tertutup”: temuan DWSIM (kuning dan oranye) dan tinjauan asisten AI (biru).*



##### Analisis Bahaya Awal

Jendela analisis bahaya awal (PrHA, APR dalam bahasa Portugis) memiliki panel yang sama, dengan bola lampu pada baris lembar kerjanya dan pada bangunan penempatannya. Pemeriksaannya menemukan bangunan yang ditempati yang diminta penempatan untuk diperkuat atau dipindahkan sementara rekomendasi lembar kerja tidak menyebutkannya, setiap titik kumpul di dalam zona bahaya suatu skenario, kebakaran terbesar yang memerlukan lebih banyak air daripada yang diberikan outlet pemadam, kategori setelah rekomendasi yang lebih buruk daripada sebelumnya atau lebih rendah tanpa catatan, baris dengan keparahan tertinggi tanpa rekomendasi yang mengisolasi inventaris, kategori tim yang berselisih dua langkah atau lebih dari DWSIM, dan rekomendasi HAZOP untuk node yang tidak disebutkan oleh baris PrHA-nya. Petunjuk asisten tentang suatu baris dapat membawa perubahan padanya, yang ditulis DWSIM ke dalam baris ketika tim menerimanya.

##### Catatan pada Laporan

Ketika studi memiliki item dari asisten, laporan diakhiri dengan bagian **Item yang dibantu AI** (*Items assisted by the AI*). Bagian ini mencantumkan setiap penyebab yang disusun asisten, setiap usulan dan setiap petunjuk yang ditulisnya, dengan model, tanggal, dan jawaban tim (diterima, disisihkan, atau menunggu tim), serta temuan pemeriksaan DWSIM yang disisihkan tim. Workbook HAZOP dan workbook PrHA memiliki daftar yang sama pada satu lembar, dan pada lembar kerja, penyebab yang disusun asisten membawa tanda (AI).

#### Contoh: Pabrik Pemisahan Dua Tahap

Tutorial DWSIM memiliki studi contoh pabrik pemisahan dua tahap pada kursus Pelatihan Operator (*Operator Training*), pada berkas `hazop_two_stage_separation.dwxmz`, yang memuat studi yang sama dalam bahasa Inggris dan Portugis. Umpan 10800 kg/h masuk ke separator V-100 pada 30 bar melalui katup manual FV-100. PIC-100 menjaga tekanan V-100 dengan PV-100 pada keluaran gas, dan LIC-100 menjaga levelnya dengan LV-100, yang membiarkan cairan mengalami flash ke separator V-200 pada 8 bar.

DWSIM mengusulkan dua node, V-100 dan V-200, dan tim membuat node ketiga dari node V-100 untuk lini gas (aliran 3 dan 4, PV-100 dan loopnya). Model menemukan 55 penyebab pada ketiga node, dan tim menambahkan dua: sumbatan hidrat pada lini gas pada hari dingin, dan drain V-100 yang dibiarkan terbuka setelah perawatan. Sebuah pintu ruang kendali ditempatkan 25 m dan 20 m dari sudut pabrik, dan satu perjalanan ke bypass LV-100 diukur di lapangan selama 96 s. Tabel [1](#tab:hazop_example) memberikan beberapa angka studi.



<a id="tab:hazop_example"></a>



| **Penyebab** | **Yang diberikan model** |
|:---|:---|
| PV-100 gagal tertutup | V-100 dapat mencapai 44 bar g, di atas rancangannya 31.9 bar g (estimasi); beban pelepasan 1.13 t/h memerlukan 0.07 in$^2$ (API 520, orifis D). PIT-100 mencapai H pada 02:25 dan HH pada 03:40 proses, dan trip tekanan tinggi bekerja pada 03:45: 1.3 menit bagi operator. |
| LV-100 gagal terbuka | 2.62 t/h gas lolos masuk ke V-200, 3.9 kali aliran gas normalnya; V-200 memerlukan 0.596 in$^2$ (orifis H) pada 8 bar g. LIT-100 mencapai L pada 04:45 dan LL pada 06:55, dan trip level rendah bekerja pada 07:00. |
| LV-100 macet | LIT-100 mencapai H pada 17:05 dan HH pada 27:00: 9.9 menit, kurang dari 10 menit tanggapan operator. Operator lapangan membuka bypass LV-100 dalam sekitar 2.6 menit (perjalanan terukur ditambah 1 menit). |
| LV-100 gagal tertutup | Level V-100 mencapai bagian atas dalam sekitar 15 menit (4.2 m$^3$ bebas pada 16.3 m$^3$/h). |
| Pool fire di bawah V-100 | 8.3 m$^2$ basah mengambil 245 kW; beban pelepasan 2.8 t/h memerlukan 0.158 in$^2$ (API 521 dan API 520, orifis E). |

Tabel 1: Angka studi contoh dari model tunak dan dinamis.



Tim memeringkat delapan penyebab. Sebelum rekomendasi, enam di antaranya Tinggi dan dua Sedang; dengan rekomendasi diterapkan, kedelapannya Sedang. Laporan studi contoh (60 halaman) dipublikasikan bersama tutorial, bersama workbook Excel.

#### Keterbatasan

- Aturan hanya menemukan penyebab yang dapat ditunjukkan diagram alir (peralatan, katup, instrumen, dan utilitas). Kesalahan manusia, perawatan, korosi, kejadian eksternal, dan bahaya zat diserahkan kepada tim dan asisten AI.

- Angka tunak keluaran terblokir adalah estimasi studi pelepasan: tekanan tertinggi di hulu bejana dan aliran lini yang terblokir. Proses dinamis memberikan waktunya, dan memerlukan jadwal dinamis dengan integrator.

- Batas rancangan adalah estimasi hingga tim menuliskan nilai lembar data.

- Petunjuk asisten AI sebaik model yang menuliskannya. Model lokal kecil menjelaskan temuan DWSIM, dan tim menimbang petunjuk seperti kontribusi lain pada studi.

- Estimasi jarak tempuh mengikuti sumbu pabrik dan tidak mengetahui rintangan antara pintu dan katup; jarak tempuh yang diukur di lapangan adalah angka yang lebih baik.

#### Referensi

IEC 61882:2016, Hazard and operability studies (HAZOP studies), Application guide, International Electrotechnical Commission, Geneva, 2016.

Center for Chemical Process Safety, Guidelines for Hazard Evaluation Procedures, 3rd ed., Wiley/AIChE, New York, 2008.

F. Crawley, B. Tyler, HAZOP: Guide to Best Practice, 3rd ed., Elsevier, Amsterdam, 2015.

API Standard 520, Sizing, Selection, and Installation of Pressure-relieving Devices, Part I, Sizing and Selection, 10th ed., American Petroleum Institute, Washington, 2020.

API Standard 521, Pressure-relieving and Depressuring Systems, 7th ed., American Petroleum Institute, Washington, 2020.

IEC 60534-2-1:2011, Industrial-process control valves, Part 2-1, Flow capacity, Sizing equations for fluid flow under installed conditions, International Electrotechnical Commission, Geneva, 2011.

