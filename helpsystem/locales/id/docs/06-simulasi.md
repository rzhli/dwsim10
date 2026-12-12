# Simulasi

#### Antarmuka Pengguna

Ketika Anda membuat simulasi, dengan kartu Simulasi Baru (*New Simulation*) pada layar selamat datang atau dengan menu Berkas (*File*), DWSIM membuka wisaya **Simulasi Baru** di atasnya (Bagian [Wisaya Simulasi Baru](#sec:new-simulation-wizard)). Pengaturan yang ditulis oleh wisaya tetap tersimpan di **jendela konfigurasi** (Gambar [3](#fig:figura-config)), tempat Anda dapat mengubahnya kapan saja. Jendela konfigurasi memiliki tab-tab berikut:

- ***Komponen* -** Menambah atau menghapus senyawa ke/dari simulasi serta utilitas fraksi minyak bumi (pseudokomponen).

- ***Basis* -** Konfigurasi Paket Properti, pemilihan algoritma flash kesetimbangan fasa, dan pengaturan lanjutan model termodinamika lainnya.

- ***Sistem* **Satuan** -** Pengelolaan Sistem Satuan.

- ***Perilaku*** - Opsi untuk mengendalikan perilaku tertentu pada lingkungan pembuatan diagram alir.

- ***Properti Objek*** - Pendefinisian properti objek yang akan ditampilkan pada tabel mengambang di diagram alir.

- ***Informasi* -** Info simulasi (judul, penulis, dan deskripsi), format angka, dan pengaturan kata sandi.

#### Wisaya Simulasi Baru {#sec:new-simulation-wizard}

Wisaya Simulasi Baru (*New Simulation*) menyiapkan simulasi baru dalam beberapa langkah, yang tercantum di sisi kirinya (Gambar [1](#fig:newsim-start)). Tombol Kembali (*Back*) dan Berikutnya (*Next*) berpindah di antara langkah-langkah, dan Anda dapat mengklik langkah yang sudah pernah Anda kunjungi untuk kembali ke langkah tersebut. Ketika Anda mengklik **Selesai** (*Finish*), wisaya menyelesaikan simulasi. Jika Anda mengklik **Batal** (*Cancel*), wisaya membatalkan apa yang telah dilakukannya, dan simulasi tetap seperti sebelum wisaya dibuka. Antarmuka Klasik dan Antarmuka Lintas Platform menampilkan wisaya yang sama, dengan langkah-langkah yang sama.



<a id="fig:newsim-start"></a>
![<span id="fig:newsim-start" data-label="fig:newsim-start"></span>Langkah Titik Awal (<em>Starting Point</em>) pada wisaya Simulasi Baru (<em>New Simulation</em>).](images/screens111/newsim_start.png)

*Gambar 1: <span id="fig:newsim-start" data-label="fig:newsim-start"></span>Langkah Titik Awal (<em>Starting Point</em>) pada wisaya Simulasi Baru (<em>New Simulation</em>).*



Langkah-langkahnya adalah sebagai berikut:

- **Titik Awal (*Starting Point*):** Anda memulai dari simulasi kosong, dari proses dalam katalog, atau dari contoh siap pakai. Jika Anda memilih contoh, wisaya menutup simulasi baru dan layar selamat datang menampilkan halaman Contoh dan Kasus (*Examples and Cases*). Opsi ini muncul ketika simulasi baru adalah satu-satunya simulasi yang terbuka. Ketika Asisten AI terpasang, Anda juga dapat mendeskripsikan proses kepadanya, dan asisten akan membangun simulasi dari deskripsi Anda.

- **Proses (*Process*):** Langkah ini muncul ketika Anda memulai dari proses dalam katalog. Anda memilih industri dan proses, atau Anda mencari proses dengan kotak pencarian, lalu panel di sebelah kanan mendeskripsikannya dan mencantumkan senyawa, paket properti, reaksi, sistem satuan, dan diagram alir awalnya. Di bawah daftar, **Saat Anda mengklik Selesai** (*When you click Finish*) menentukan apakah wisaya membiarkan diagram alir kosong, membangun diagram alir awal proses, atau meminta Asisten AI untuk membangunnya. Subbagian Proses pada Mengonfigurasi Simulasi, di bagian Lintas Platform, menjelaskan langkah ini secara rinci (Bagian [Proses](12-mengonfigurasi-simulasi.md#sec:process-catalog)).

- **Komponen (*Compounds*):** Anda mencentang senyawa-senyawa simulasi. Kotak pencarian menemukan senyawa berdasarkan nama, rumus, atau nomor CAS-nya, dan tombol Enter mencentang hasil pertama. **Tampilkan properti** (*Show the Properties*) menampilkan data senyawa yang dipilih. **Tambah dari sumber lain** (*Add From Other Sources*) menambahkan senyawa dari pustaka Thermo dan Chemicals, dari sumber daring, dari file JSON, atau dari indeks ThermoData lokal, membuat fraksi minyak bumi, dan membuat senyawa dari gugus UNIFAC. Ketika Anda memulai dari suatu proses, senyawanya sudah tercentang.

- **Reaksi (*Reactions*):** Langkah ini hanya muncul ketika DWSIM menemukan reaksi antara senyawa-senyawa yang dipilih di pustaka reaksinya, yang berisi reaksi pembakaran, kinetik, katalitik, asam dan basa, serta pengendapan. Anda mencentang reaksi yang dibutuhkan simulasi, dan ketika Anda mengklik Selesai, wisaya menambahkannya ke set reaksi bawaan.

- **Paket Properti (*Property Package*):** Wisaya merekomendasikan hingga tiga paket properti untuk senyawa yang dipilih, masing-masing dengan alasan pemilihannya (Gambar [2](#fig:newsim-package)), dan daftar di bawahnya memuat semua paket lainnya. Jika Anda mengklik sebuah rekomendasi atau memilih paket dari daftar, wisaya menambahkannya ke tabel paket properti simulasi, tempat Anda dapat mengganti namanya, mengonfigurasinya, atau menghapusnya. **Fasa dalam flash** (*Phases in the flash*) menetapkan fasa-fasa yang dihitung oleh flash.

- **Satuan dan opsi (*Units and Options*):** Anda memilih sistem satuan, dan Anda dapat menyuntingnya atau membuat yang baru. Langkah ini juga menetapkan perilaku DWSIM selama Anda membangun diagram alir (menyunting objek dengan klik ganda, penyelesaian cerdas, flash fail-safe, urungkan dan ulangi), nama simulasi, dan format angka.



<a id="fig:newsim-package"></a>
![<span id="fig:newsim-package" data-label="fig:newsim-package"></span>Langkah Paket Properti (<em>Property Package</em>) pada wisaya Simulasi Baru (<em>New Simulation</em>).](images/screens111/newsim_package.png)

*Gambar 2: <span id="fig:newsim-package" data-label="fig:newsim-package"></span>Langkah Paket Properti (<em>Property Package</em>) pada wisaya Simulasi Baru (<em>New Simulation</em>).*



Rekomendasi tersebut mengikuti aturan sederhana berdasarkan senyawa. Misalnya, air saja mendapatkan tabel uap, garam atau ion dalam air mendapatkan paket elektrolit, hidrokarbon dengan gas ringan mendapatkan persamaan keadaan kubik, dan senyawa polar mendapatkan model koefisien aktivitas. Jika paket yang direkomendasikan tidak terpasang, wisaya melewatinya.

Ketika Anda mengklik **Selesai**, wisaya menambahkan senyawa, paket properti, dan reaksi ke simulasi, menetapkan satuan dan opsi, dan membangun diagram alir awal jika Anda memintanya. Setelah itu, Anda dapat mengubah semua yang ditetapkan wisaya di jendela konfigurasi.

#### Konfigurasi



<a id="fig:figura-config"></a>
![<span id="fig:figura-config" data-label="fig:figura-config"></span>Jendela Konfigurasi Simulasi.](images/screens84/1.png)

*Gambar 3: <span id="fig:figura-config" data-label="fig:figura-config"></span>Jendela Konfigurasi Simulasi.*



Jendela konfigurasi simulasi (Gambar [3](#fig:figura-config)) adalah antarmuka tempat semua fungsi untuk mengonfigurasi dan mempersonalisasi simulasi di DWSIM dapat ditemukan. Di jendela ini, pengguna dapat mengelola komponen simulasi, paket properti (model termodinamika), mengonfigurasi lingkungan reaksi, sistem satuan, dan format angka, serta opsi lainnya.

> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">Jendela konfigurasi simulasi dapat diakses kapan saja ketika simulasi dibuka di DWSIM. Perubahan yang dilakukan melaluinya langsung berlaku pada simulasi.</span> |
> |:---|:--:|

##### Komponen/Senyawa

Ada dua informasi penting yang diperlukan DWSIM agar dapat memulai simulasi dengan benar. Yang pertama berkaitan dengan ***komponen*** (atau ***senyawa***) yang tersedia. DWSIM dilengkapi enam basis data senyawa bawaan (DWSIM, ChemSep, Biodiesel, CoolProp, ChEDL, dan Electrolytes), dengan total lebih dari 1500 senyawa yang tersedia untuk simulasi Anda.

Untuk menambahkan senyawa ke simulasi, pilih senyawa tersebut dari daftar di sebelah kiri lalu klik **Tambah \>**. Untuk menghapus senyawa yang sudah ditambahkan, pilih senyawa tersebut pada daftar di sebelah kanan lalu klik **\< Hapus**. Untuk melihat data sebuah senyawa dari suatu daftar, klik tombol **Lihat Data** yang sesuai.

DWSIM juga menyediakan impor data senyawa lengkap dari **Sumber daring** (*Online Sources*) atau dari **file JSON**, melalui menu Tambah dari sumber lain (*Add From Other Sources*) pada wisaya Simulasi Baru (*New Simulation*) atau tombol-tombol pada panel Pengaturan Simulasi (*Simulation Settings*). Jika Anda berhasil menemukan senyawa dari sumber-sumber ini dengan set data minimum, senyawa tersebut dapat langsung ditambahkan ke simulasi tanpa tindakan lebih lanjut.

**Berkas** **JSON** diekspor dari utilitas Pembuat Senyawa (*Compound Creator*) atau dari alat Penampil Properti Senyawa Murni.

##### Basis

###### Paket Properti

Paket Properti terdiri dari sekumpulan metode dan model untuk menghitung properti fisika dan kimia aliran material dalam simulasi. Paket ini tersusun dari model termodinamika, yaitu persamaan keadaan atau model hibrida, serta metode untuk menghitung properti, seperti tegangan permukaan fasa cair. Gambar [4](#fig:figura-PP) menunjukkan antarmuka untuk mengonfigurasi paket properti.

DWSIM memungkinkan beberapa Paket Properti ditambahkan ke satu simulasi. Paket Properti dapat dikaitkan dengan setiap operasi unit dan aliran material secara individual. Setiap paket properti memiliki pengaturannya sendiri, bahkan jika dua paket atau lebih bertipe sama.



<a id="fig:figura-PP"></a>
![<span id="fig:figura-PP" data-label="fig:figura-PP"></span>Antarmuka konfigurasi Paket Properti.](images/screens100/16.png)

*Gambar 4: <span id="fig:figura-PP" data-label="fig:figura-PP"></span>Antarmuka konfigurasi Paket Properti.*



Jika paket properti yang dipilih memiliki properti yang dapat diedit, tombol “Konfigurasi” dapat diklik dan pengguna dapat mengekliknya untuk menampilkan jendela konfigurasi paket properti.



<a id="fig:figura-PP3"></a>
![<span id="fig:figura-PP3" data-label="fig:figura-PP3"></span>Jendela konfigurasi paket properti (1).](images/screens64/ppconfig_new1.png)

*Gambar 5: <span id="fig:figura-PP3" data-label="fig:figura-PP3"></span>Jendela konfigurasi paket properti (1).*



###### Opsi konfigurasi Paket Properti

Beberapa Paket Properti memiliki opsi konfigurasi tambahan agar pengguna dapat mengendalikan perhitungan termodinamika dengan lebih mendalam. Opsi tersebut adalah:

- *Gunakan koreksi Translasi Volume Peneloux (hanya untuk EOS PR/SRK)*

Opsi ini tersedia untuk Paket Properti PR dan SRK. Opsi ini mengaktifkan koreksi densitas hasil perhitungan EOS dengan menyertakan faktor koreksi yang disebut *koefisien translasi volume*. Opsi ini hanya efektif jika EOS dipilih sebagai metode perhitungan untuk Densitas Cairan (*Liquid Density*).

- *Abaikan batas salinitas maksimum (hanya untuk Paket Properti Air Laut IAPWS-08)*

Mengabaikan nilai salinitas maksimum yang didukung (0.12 kg/kg) untuk perhitungan dan tidak menampilkan peringatan apa pun. Gunakan 0 untuk menonaktifkan dan 1 untuk mengaktifkan opsi ini. Jika diaktifkan, salinitas hasil perhitungan akan dikirim langsung ke rutin perhitungan properti tanpa pemeriksaan lebih lanjut. Jika dinonaktifkan, nilai maksimum 0.12 akan digunakan apabila salinitas hasil perhitungan lebih tinggi, dan pesan peringatan akan ditampilkan di jendela log diagram alir.

- *Hitung titik Gelembung dan Embun pada kondisi aliran*

Centang kotak ini jika Anda ingin DWSIM menghitung titik gelembung dan titik embun pada kondisi yang ditentukan pada setiap aliran material. Nilai hasil perhitungan hanya akan ditampilkan jika aliran berada dalam kesetimbangan VLE. Perhitungan ini tidak terlalu cepat, sehingga gunakan opsi ini dengan hati-hati dan hanya jika diperlukan.

###### Pengaturan Perhitungan Flash (Kesetimbangan) Paket Properti



<a id="fig:figura-PP3-1"></a>
![<span id="fig:figura-PP3-1" data-label="fig:figura-PP3-1"></span>Pengaturan Perhitungan Kesetimbangan Paket Properti.](images/screens84/3.png)

*Gambar 6: <span id="fig:figura-PP3-1" data-label="fig:figura-PP3-1"></span>Pengaturan Perhitungan Kesetimbangan Paket Properti.*



- ***Jenis Perhitungan Kesetimbangan Fasa***

Jenis perhitungan default mempertimbangkan satu fasa uap dan dua fasa cair. Centang kotak “Tangani Padatan” untuk menyertakan fasa padat pada mode perhitungan kesetimbangan Default.

Ubah pengaturan ini ke nilai yang berbeda jika pengaturan default menyebabkan galat konvergensi pada simulasi.

- ***Metode Numerik***

Anda dapat memilih dari tiga pendekatan berbeda untuk menghitung kesetimbangan fasa: Nested Loops (default), Inside-Out, dan Minimisasi Gibbs. Jika optimizer eksternal tersedia, Anda dapat memilih salah satunya dari daftar tarik-turun Solver Eksternal (*External Solver*) untuk digunakan pada mode Minimisasi Gibbs.

- ***Prosedur Fail-Safe***

Pilih mode perhitungan fail-safe jika perhitungan kesetimbangan fasa utama gagal. Anda dapat memilih salah satu opsi berikut:

1.  VLE Rigorous: melakukan perhitungan VLE menggunakan Paket Properti yang sedang dipilih.

2.  VLE Ideal: melakukan perhitungan VLE menggunakan Paket Properti Hukum Raoult.

3.  Jangan Hitung Kesetimbangan: tidak melakukan perhitungan kesetimbangan apa pun.

4.  Lempar galat/pengecualian: ini adalah perilaku default pada DWSIM versi lama.

- ***Paksa perhitungan Flash Tekanan-Entalpi (PH)***

Jika diaktifkan, semua permintaan Flash Tekanan-Suhu dari operasi unit akan diganti dengan Flash Tekanan-Entalpi.

- ***Validasi Hasil Perhitungan Flash Kesetimbangan***

Jika diaktifkan, DWSIM akan memeriksa energi Gibbs campuran sebelum dan sesudah perhitungan flash kesetimbangan. Jika energi Gibbs *meningkat* setelah perhitungan (energi ini seharusnya selalu *menurun* ketika terjadi pemisahan fasa), pesan galat akan ditampilkan dan perhitungan diagram alir akan dibatalkan.

- ***Terapkan Algoritma Identifikasi Fasa setelah Perhitungan Kesetimbangan***

Centang ini untuk menerapkan algoritma identifikasi pada setiap fasa setelah perhitungan kesetimbangan selesai. Hal ini dapat berguna untuk senyawa superkritis yang berperilaku seperti cairan pada tekanan dan suhu tinggi, atau campuran khusus yang menunjukkan perilaku LLE pada suhu rendah tetapi salah diidentifikasi sebagai VLE oleh algoritma flash.

Kunjungi wiki DWSIM untuk informasi lebih lanjut tentang algoritma identifikasi fasa.

###### Padatan Paksa

Gunakan opsi Padatan Paksa (*Forced Solids*) untuk menentukan senyawa yang akan selalu berada di Fasa Padat (*Solid Phase*).

###### Penimpaan Properti

Sejak DWSIM Versi 5.1, Anda dapat menimpa properti fasa hasil perhitungan melalui skrip Python. Hal ini dapat berguna jika properti hasil perhitungan jauh dari nilai yang diharapkan, atau jika Anda perlu menyertakan aturan pencampuran lanjutan saat menghitung properti fasa campuran.

Untuk informasi lebih lanjut, buka halaman [Overriding Calculated Properties](https://dwsim.inforside.com.br/wiki/index.php?title=Overriding_Calculated_Properties) di Wiki.

###### Panduan Pemilihan Paket Properti

Sebagian besar model termodinamika memiliki parameter interaksi biner yang dicocokkan dengan data eksperimen. Selalu periksa apakah model termodinamika yang dipilih memiliki parameter interaksi untuk senyawa dalam simulasi, jika diperlukan. Untuk melihat daftar IP, buka Jendela Konfigurasi Paket Properti lalu buka tab Parameter Interaksi (*Interaction Parameters*).

Bila memungkinkan, sebaiknya gunakan data eksperimen untuk memeriksa properti hasil prediksi, atau gunakan data tersebut untuk mencocokkan model termodinamika yang sesuai. DWSIM memiliki alat untuk meregresi data eksperimen dan menghitung parameter interaksi biner untuk berbagai model termodinamika.

###### Gas nonpolar pada tekanan rendah (\< 10 atm) {#gas-nonpolar-pada-tekanan-rendah-10-atm}

Gunakan Paket Properti Hukum Raoult. Paket ini mengasumsikan bahwa kedua fasa (gas dan cair) bersifat ideal.

###### Gas nonpolar pada tekanan tinggi (\> 10 atm) {#gas-nonpolar-pada-tekanan-tinggi-10-atm}

Gunakan salah satu model Persamaan Keadaan seperti Peng-Robinson, Soave-Redlich-Kwong, dan PRSV2.

###### Gas polar pada tekanan tinggi (\> 10 atm) {#gas-polar-pada-tekanan-tinggi-10-atm}

Gunakan Paket Properti PRSV2. Periksa apakah paket ini memiliki parameter yang diperlukan untuk sistem Anda, karena DWSIM tidak memiliki banyak parameter untuk model ini. Jika tidak ada, beralihlah ke model EOS seperti PR atau SRK.

###### Sistem dengan kandungan Hidrogen tinggi

Anda dapat menggunakan model Chao-Seader, Grayson-Streed, atau Lee-Kesler-Plöcker. Model LKP sangat lambat tetapi dapat lebih andal bergantung pada sistemnya. Model LKP sangat sensitif terhadap nilai parameter interaksi yang digunakan. LKP memberikan konstanta kritis efektif Gunn, Chueh, dan Prausnitz kepada hidrogen, yang menjadi dasar pencocokan parameter interaksi hidrogen pada tabelnya, dan LKP memperkirakan parameter untuk pasangan yang tidak ada dalam tabel jika salah satu senyawanya adalah hidrokarbon atau fraksi minyak bumi dan senyawa lainnya adalah hidrogen, hidrokarbon yang lebih ringan, nitrogen, karbon monoksida, karbon dioksida, atau hidrogen sulfida. Hidrokarbon yang suhu kritisnya berada dalam faktor 1.3, serta semua pasangan lainnya, mengambil nilai 1. Editor parameter menampilkan perkiraan tersebut; nilai tabel dan nilai yang dimasukkan pengguna tetap dipertahankan.

###### Sistem Pemisahan Udara / Refrigerasi {#sistem-pemisahan-udara-refrigerasi}

Gunakan Paket Properti CoolProp.

###### Simulasi Uap/Air

Gunakan Paket Properti Steam Tables.

###### Senyawa kimia polar

Gunakan salah satu model koefisien aktivitas seperti NRTL atau UNIQUAC. Jika tidak ada parameter interaksi yang tersedia untuk sistem Anda, Anda dapat beralih ke salah satu model tipe UNIFAC. UNIFAC Termodifikasi (NIST) direkomendasikan.

###### Sistem Garam/Air

Gunakan Paket Properti Air Laut.

##### Sistem Satuan

Tiga sistem satuan dasar tersedia di DWSIM: ***Sistem SI*** (dipilih secara default), ***Sistem CGS***, dan ***Sistem Inggris (Imperial)***. Sistem satuan simulasi dapat dilihat/diubah pada bagian “Sistem Satuan” di tab “Opsi” pada jendela konfigurasi simulasi (Gambar [7](#fig:figura-SU)).



<a id="fig:figura-SU"></a>
![<span id="fig:figura-SU" data-label="fig:figura-SU"></span>Antarmuka konfigurasi Sistem Satuan.](images/screens84/7.png)

*Gambar 7: <span id="fig:figura-SU" data-label="fig:figura-SU"></span>Antarmuka konfigurasi Sistem Satuan.*



Tersedia tombol pada antarmuka ini untuk membuat sistem satuan kustom serta menyimpan/memuatnya. Perlu diingat bahwa sistem satuan juga dapat diubah kapan saja selama simulasi, dan perubahannya langsung diterapkan.

##### Perilaku

###### Opsi perilaku untuk Objek Diagram Alir (*Flowsheet Objects*)

- ***Lewati Perhitungan Kesetimbangan pada Aliran yang Terdefinisi Lengkap***

Memerintahkan Solver Diagram Alir untuk menghindari pekerjaan yang tidak perlu dan melewati perhitungan kesetimbangan pada Aliran Material (*Material Streams*) yang terhubung ke port tertentu, seperti keluaran Bejana Pemisah (*Separator Vessel*) dan Kolom Distilasi (*Distillation Column*).

- ***Paksa Fasa Aliran Material***

Anda dapat menimpa fasa kesetimbangan untuk **semua** Aliran Material di diagram alir dengan mengatur properti ini ke nilai yang diinginkan (*Uap*, *Cair*, atau *Padat*). Nilai default-nya adalah *Jangan Paksakan*.

Ketika properti ini diatur ke salah satu nama fasa (*Uap*, *Cair*, atau *Padat*), perhitungan kesetimbangan untuk semua Aliran Material dilewati dan semua senyawa ditempatkan pada fasa yang dipilih dengan komposisi yang sama seperti campurannya.

- ***Paksa perhitungan objek meskipun parameter masukan tidak berubah***

Ini adalah fitur utama Smart Object Solver yang ditambahkan pada v8.4. Anda dapat menonaktifkannya dengan menghapus centang pada kotak yang sesuai.

- ***Mode perhitungan Blok Spesifikasi***

Anda dapat menentukan bagaimana dan kapan blok spesifikasi dihitung di diagram alir.

###### Format Angka

- ***Skema Format Nilai Numerik:*** pilih format untuk angka umum.

- ***Skema Format Komposisi Aliran:*** pilih format untuk komposisi aliran.

###### Umum

- ***Aktifkan Urungkan/Ulangi:*** memungkinkan diagram alir kembali dengan cepat ke keadaan sebelumnya.

- ***Sertakan pesan diagram alir saat menyimpan berkas:*** untuk keperluan debugging, pesan log ditambahkan ke berkas diagram alir secara default.



<a id="fig:figura-NF-2"></a>
![<span id="fig:figura-NF-2" data-label="fig:figura-NF-2"></span>Antarmuka pengaturan Perilaku.](images/screens86/behavior_86.png)

*Gambar 8: <span id="fig:figura-NF-2" data-label="fig:figura-NF-2"></span>Antarmuka pengaturan Perilaku.*



##### Informasi

Pada kotak grup “Deskripsi” (*Description*), Anda dapat mengedit beberapa informasi tentang simulasi aktif (judul, penulis, dan deskripsi). Anda juga dapat menetapkan kata sandi agar simulasi tidak dapat dibuka oleh sembarang orang, tetapi fitur ini hanya berfungsi dengan format berkas simulasi XML Terkompresi (\*.dwxmz).



<a id="fig:figura-NF"></a>
![<span id="fig:figura-NF" data-label="fig:figura-NF"></span>Antarmuka pengaturan Informasi.](images/screens100/04.png)

*Gambar 9: <span id="fig:figura-NF" data-label="fig:figura-NF"></span>Antarmuka pengaturan Informasi.*



##### Tabel Properti

Pada bagian “Tabel Properti”, Anda dapat menentukan properti yang akan ditampilkan untuk setiap jenis objek ketika Anda mengarahkan mouse ke objek pada diagram alir. Daftar properti disimpan per simulasi.



<a id="fig:figura-NF-1"></a>
![<span id="fig:figura-NF-1" data-label="fig:figura-NF-1"></span>Antarmuka pengaturan Tabel Properti.](images/screens84/8.png)

*Gambar 10: <span id="fig:figura-NF-1" data-label="fig:figura-NF-1"></span>Antarmuka pengaturan Tabel Properti.*





<a id="fig:figura-NF-1-1"></a>
![<span id="fig:figura-NF-1-1" data-label="fig:figura-NF-1-1"></span>Properti yang dipilih pada gambar sebelumnya ditampilkan pada diagram alir untuk Aliran Material.](images/screens84/9.png)

*Gambar 11: <span id="fig:figura-NF-1-1" data-label="fig:figura-NF-1-1"></span>Properti yang dipilih pada gambar sebelumnya ditampilkan pada diagram alir untuk Aliran Material.*



#### Pemodelan Proses (Pembuatan Diagram Alir)

Setelah mengonfigurasi simulasi, pengguna dibawa ke jendela simulasi utama (Gambar [12](#fig:figura-JanelaSImulacao)). Pada jendela ini, kita dapat menyoroti area-area berikut:



<a id="fig:figura-JanelaSImulacao"></a>
![<span id="fig:figura-JanelaSImulacao" data-label="fig:figura-JanelaSImulacao"></span>Jendela simulasi DWSIM.](images/screens88/Captura de tela 2024-07-09 141013.png)

*Gambar 12: <span id="fig:figura-JanelaSImulacao" data-label="fig:figura-JanelaSImulacao"></span>Jendela simulasi DWSIM.*



- ***Bilah Menu***: penanganan berkas, penataan jendela, bantuan, pengaturan simulasi, kontrol solver, tombol urungkan/ulangi.

- Jendela ***Palet Objek Diagram Alir*** (*Flowsheet Objects Palette*): menampilkan objek yang dapat ditambahkan dengan menyeretnya ke PFD;

- Jendela ***Daftar Objek Diagram Alir*** (*Flowsheet Objects List*): berisi daftar objek diagram alir yang dapat dicari, termasuk pintasan untuk mengedit, mengganti nama, dan menghapus item;

- Jendela ***Aliran Material*** (*Material Streams*): mencantumkan aliran material di diagram alir beserta properti hasil perhitungannya;

- Jendela ***Diagram Alir*** (*Flowsheet*): area pembuatan dan pengeditan diagram alir proses;

- Jendela ***Informasi*** (*Information*): informasi umum tentang simulasi aktif;

- Jendela ***Lembar Kerja*** (*Spreadsheet*): menampilkan lembar kerja, yaitu utilitas untuk melakukan operasi matematika dengan data yang disediakan oleh objek pada simulasi saat ini;

- Jendela ***Grafik*** (*Charts*): digunakan untuk membuat dan melihat grafik dari objek diagram alir atau dari data lembar kerja;

- Jendela ***Manajer Skrip*** (*Script Manager*): menampilkan manajer skrip, yang dapat digunakan untuk menulis skrip Python guna mengotomatiskan tugas simulasi tertentu.

Ketika menjalankan DWSIM di platform Windows, jendela simulasi dapat diposisikan ulang dengan bebas, dan informasi penataannya disimpan bersama data simulasi lainnya. Untuk memposisikan ulang jendela, pengguna harus mengeklik bilah atas jendela dengan tombol kiri mouse lalu menyeretnya ke tempat yang diinginkan. Pratinjau posisi jendela ditampilkan dengan warna biru (Gambar [13](#fig:figura-posicaojanelas)).



<a id="fig:figura-posicaojanelas"></a>
![<span id="fig:figura-posicaojanelas" data-label="fig:figura-posicaojanelas"></span>Pemosisian ulang jendela.](images/screens40/000036.png)

*Gambar 13: <span id="fig:figura-posicaojanelas" data-label="fig:figura-posicaojanelas"></span>Pemosisian ulang jendela.*



##### Menyisipkan Objek Diagram Alir

Untuk menambahkan objek ke diagram alir, Anda dapat:

- Menggunakan item menu **Sisipkan \> Objek Diagram Alir** (*Insert \> Flowsheet Object*) (pintasan keyboard: Ctrl+A):




![Menyisipkan objek ke diagram alir.](images/screens40/000021.png)

*Menyisipkan objek ke diagram alir.*



- Menyeret item dari jendela **Palet Objek** (*Object Palette*) yang terletak di bagian bawah panel diagram alir:




![Menyisipkan objek ke diagram alir dengan menyeret dari jendela Palet Objek.](images/screens88/Captura de tela 2024-07-09 141219.png)

*Menyisipkan objek ke diagram alir dengan menyeret dari jendela Palet Objek.*



Elemen simulasi (objek) yang dapat ditambahkan ke diagram alir adalah:

- ***Aliran Material*** (*Material Stream*): digunakan untuk merepresentasikan materi yang masuk dan keluar dari batas simulasi serta melewati operasi unit. Pengguna harus menentukan kondisi dan komposisinya agar DWSIM dapat menghitung propertinya;

- ***Aliran Energi*** (*Energy Stream*): digunakan untuk merepresentasikan energi yang masuk dan keluar dari batas simulasi serta melewati operasi unit;

- ***Mixer***: digunakan untuk mencampur hingga tiga aliran material menjadi satu, sambil menjalankan semua neraca massa dan energi;

- ***Mixer Energi:*** mencampur hingga tiga aliran energi menjadi satu;

- ***Splitter***: operasi unit neraca massa, yang membagi satu aliran material menjadi dua atau tiga aliran lain;

- ***Katup*** (*Valve*): bekerja seperti penurunan tekanan tetap pada proses, dengan properti aliran material keluaran dihitung berdasarkan prinsip bahwa ekspansi adalah proses isentalpik;

- ***Pipa*** (*Pipe*): mensimulasikan proses aliran fluida (satu fasa atau dua fasa). Implementasi pipa di DWSIM memberi pengguna berbagai opsi konfigurasi, termasuk perpindahan panas ke lingkungan atau bahkan ke tanah pada pipa yang ditanam. Dua korelasi untuk perhitungan penurunan tekanan tersedia: Beggs & Brill dan Lockhart & Martinelli. Keduanya direduksi menjadi persamaan Darcy untuk aliran satu fasa;

- ***Pompa*** (*Pump*): digunakan untuk memberikan energi kepada aliran cair dalam bentuk tekanan. Prosesnya isentalpik, dan ketidakidealan diperhitungkan berdasarkan efisiensi pompa yang ditentukan pengguna;

- ***Tangki*** (*Tank*): pada DWSIM versi saat ini, tangki bekerja seperti penurunan tekanan tetap pada proses;

- ***Bejana Pemisah*** (*Separator Vessel*): digunakan untuk memisahkan fasa uap dan cair dari suatu aliran menjadi dua aliran terpisah;

- ***Kompresor*** (*Compressor*): digunakan untuk memberikan energi kepada aliran uap dalam bentuk tekanan. Proses idealnya isentropik (entropi konstan), dan ketidakidealan diperhitungkan berdasarkan efisiensi kompresor yang ditentukan pengguna;

- ***Ekspander*** (*Expander*): ekspander digunakan untuk mengekstraksi energi dari aliran uap bertekanan tinggi. Proses idealnya isentropik (entropi konstan), dan ketidakidealan diperhitungkan berdasarkan efisiensi ekspander yang ditentukan pengguna;

- ***Pemanas*** (*Heater*): mensimulasikan proses pemanasan aliran;

- ***Pendingin*** (*Cooler*): mensimulasikan proses pendinginan aliran;

- ***Reaktor Konversi*** (*Conversion Reactor*): mensimulasikan reaktor tempat reaksi konversi terjadi;

- ***Reaktor Kesetimbangan*** (*Equilibrium Reactor*): mensimulasikan reaktor tempat reaksi kesetimbangan terjadi;

- ***PFR***: mensimulasikan Reaktor Aliran Sumbat (*Plug Flow Reactor*, PFR);

- ***CSTR***: mensimulasikan Reaktor Tangki Berpengaduk Kontinu (*Continuous-Stirred Tank Reactor*, CSTR);

- ***Kolom Shortcut*** (*Shortcut Column*): mensimulasikan kolom distilasi sederhana dengan hasil perkiraan menggunakan perhitungan shortcut;

- ***Kolom Distilasi*** (*Distillation Column*): mensimulasikan kolom distilasi menggunakan model termodinamika rigorous;

- ***Kolom Absorpsi*** (*Absorption Column*): mensimulasikan kolom absorpsi menggunakan model termodinamika rigorous;

- ***Absorber dengan Refluks*** (*Refluxed Absorber*): mensimulasikan kolom absorber dengan refluks menggunakan model termodinamika rigorous;

- ***Pelat Orifis:*** (*Orifice Plate*) model untuk mensimulasikan pelat orifis, yang digunakan untuk pengukuran aliran;

- ***Pemisah Komponen:*** (*Component Separator*) model untuk mensimulasikan proses umum pemisahan komponen;

- ***Operasi Unit Kustom:*** (*Custom Unit Operation*) model buatan pengguna berbasis skrip Python;

- ***Operasi Unit CAPE-OPEN:*** (*CAPE-OPEN Unit Operation*) soket Operasi Unit CAPE-OPEN eksternal untuk menambahkan Operasi Unit CO di DWSIM;

- ***Operasi Unit Spreadsheet:*** (*Spreadsheet Unit Operation*) Operasi Unit yang modelnya didefinisikan dan dihitung dalam berkas Spreadsheet (XLS/XLSX/ODS);

- ***Pemisah Padatan:*** (*Solids Separator*) model untuk mensimulasikan proses umum pemisahan senyawa padat;

- ***Filter Cake Kontinu:*** (*Continuous Cake Filter*) model filter cake kontinu untuk pemisahan padatan;

- ***Air Cooler 2:*** operasi unit yang digunakan untuk mendinginkan aliran material menggunakan udara;

- ***Elektroliser Air:*** (*Water Electrolyzer*) model elektrolisis untuk menghasilkan H2 dari air;

- ***PEM Fuel Cell:*** model Sel Bahan Bakar Membran Penukar Proton untuk menghasilkan energi dari H2 dan O2;

- ***Turbin Hidroelektrik:*** (*Hydroelectric Turbine*) menghasilkan energi dari aliran air;

- ***Turbin Angin:*** (*Wind Turbine*) menghasilkan energi dari angin;

- ***Panel Surya:*** (*Solar Panel*) menghasilkan energi dari energi matahari;

- ***Reaktor Gibbs (Reaktoro):*** (*Gibbs Reactor (Reaktoro)*) reaktor kimia serbaguna berbasis Reaktoro.

Selain itu, operasi logika berikut tersedia di DWSIM:

- ***Controller:*** digunakan untuk membuat suatu variabel sama dengan nilai yang ditentukan pengguna dengan mengubah nilai variabel lain (bebas);

- ***Spesifikasi*** (*Specification*): digunakan untuk membuat suatu variabel sama dengan nilai yang merupakan fungsi dari variabel lain, dari aliran lain;

- ***Recycle***: digunakan untuk mencampur material hilir dengan material hulu pada diagram alir,

- ***Recycle Energi*** (*Energy Recycle*): digunakan untuk mencampur energi hilir dengan energi hulu pada diagram alir.

- ***Kotak Masukan:*** (*Input Box*) digunakan untuk mengubah properti suatu objek dengan cepat;

- ***Sakelar:*** (*Switch*) digunakan untuk mengalihkan nilai properti suatu objek di antara dua nilai;

Gambar [14](#fig:figura-matno-fluxog) menunjukkan aliran material yang ditambahkan ke diagram alir dengan salah satu metode yang dijelaskan di atas. Terlihat bahwa aliran tersebut terpilih dan editor propertinya ditampilkan sebagai panel di bagian kiri jendela utama.



<a id="fig:figura-matno-fluxog"></a>
![<span id="fig:figura-matno-fluxog" data-label="fig:figura-matno-fluxog"></span>Aliran material pada diagram alir.](images/screens58/cui_msonfs.png)

*Gambar 14: <span id="fig:figura-matno-fluxog" data-label="fig:figura-matno-fluxog"></span>Aliran material pada diagram alir.*



###### *Menghubungkan objek* {#menghubungkan-objek-.unnumbered}

Aliran material merepresentasikan massa yang mengalir di antara operasi unit. Ada dua cara berbeda untuk menghubungkan aliran material ke operasi unit (atau *sebaliknya*):

- Melalui menu konteks yang diaktifkan dengan klik kanan mouse pada objek (Gambar [15](#fig:figura-contextmenu));



<a id="fig:figura-contextmenu"></a>
![<span id="fig:figura-contextmenu" data-label="fig:figura-contextmenu"></span>Menu konteks objek yang dipilih.](images/screens58/cui_connect.png)

*Gambar 15: <span id="fig:figura-contextmenu" data-label="fig:figura-contextmenu"></span>Menu konteks objek yang dipilih.*



- Melalui jendela editor properti - bagian Koneksi.



<a id="fig:figura-contextmenu2"></a>
![<span id="fig:figura-contextmenu2" data-label="fig:figura-contextmenu2"></span>Menu pemilihan koneksi.](images/screens40/000039.png)

*Gambar 16: <span id="fig:figura-contextmenu2" data-label="fig:figura-contextmenu2"></span>Menu pemilihan koneksi.*



- Melalui tombol “Buat dan Hubungkan” (*Create and Connect*) pada editor objek. Ketika Anda mengeklik tombol ini, DWSIM akan secara otomatis membuat dan menghubungkan aliran ke port yang terkait pada objek yang dipilih.



<a id="fig:figura-contextmenu2-1"></a>
![<span id="fig:figura-contextmenu2-1" data-label="fig:figura-contextmenu2-1"></span>Alat Buat dan Hubungkan.](images/screens40/000040.png)

*Gambar 17: <span id="fig:figura-contextmenu2-1" data-label="fig:figura-contextmenu2-1"></span>Alat Buat dan Hubungkan.*



Sistem ekspander beserta koneksinya ditunjukkan pada Gambar [18](#fig:figura-conexaorapida3).



<a id="fig:figura-conexaorapida3"></a>
![<span id="fig:figura-conexaorapida3" data-label="fig:figura-conexaorapida3"></span>Ekspander dengan semua koneksi yang telah dikonfigurasi dengan benar.](images/screens58/cui_xpcon.png)

*Gambar 18: <span id="fig:figura-conexaorapida3" data-label="fig:figura-conexaorapida3"></span>Ekspander dengan semua koneksi yang telah dikonfigurasi dengan benar.*



###### *Memutuskan hubungan objek* {#memutuskan-hubungan-objek-.unnumbered}

Alat untuk memutuskan hubungan antarobjek terdapat pada lokasi yang sama dengan alat untuk menghubungkannya.

###### *Menghapus objek dari diagram alir* {#menghapus-objek-dari-diagram-alir-.unnumbered}

Objek yang dipilih dapat dihapus dari diagram alir dengan menekan tombol DEL pada keyboard atau dengan menggunakan menu konteks - item “Hapus” (*Delete*) (Gambar [15](#fig:figura-contextmenu)).

###### Hubungkan Otomatis Objek yang Ditambahkan

Ini adalah fitur baru di DWSIM v7.4.0. Fitur ini mengaktifkan koneksi otomatis antara objek yang ditambahkan dan objek di dekatnya.

Ada tiga opsi berbeda untuk pengaturan ini:

- **Tidak**: Tidak ada koneksi otomatis yang dibuat ketika Anda menambahkan objek ke diagram alir.

- **Ya**: Ketika Anda menambahkan operasi unit baru, aliran ditambahkan secara otomatis ke diagram alir dan dihubungkan ke port operasi unit tersebut.

- **Cerdas**: Ketika Anda menambahkan operasi unit baru, aliran di dekatnya dihubungkan ke operasi unit tersebut, dan aliran baru dibuat untuk dihubungkan ke port yang tersisa.

##### Pengelolaan data proses

###### Memasukkan data proses {#memasukkan-data-proses-.unnumbered}

Data proses objek (suhu, tekanan, laju alir, komposisi, dan/atau parameter lain) dapat dimasukkan pada jendela editor properti (Gambar [19](#fig:figura-visual1)). Properti yang tidak dapat diedit (hanya-baca) ditampilkan berwarna abu-abu.



<a id="fig:figura-visual1"></a>
![<span id="fig:figura-visual1" data-label="fig:figura-visual1"></span>Melihat properti objek pada jendela editor.](images/screens58/cui_edit1.png)

*Gambar 19: <span id="fig:figura-visual1" data-label="fig:figura-visual1"></span>Melihat properti objek pada jendela editor.*



Sebagian besar properti dapat diedit langsung dengan mengetikkan nilai pada kotak teks lalu menekan ENTER. DWSIM kemudian akan menerapkan nilai properti yang baru dan memicu solver diagram alir.



<a id="fig:figura-editando1"></a>
![<span id="fig:figura-editando1" data-label="fig:figura-editando1"></span>Pengeditan langsung suatu properti.](images/screens40/000042.png)

*Gambar 20: <span id="fig:figura-editando1" data-label="fig:figura-editando1"></span>Pengeditan langsung suatu properti.*



Anda juga dapat menggunakan konverter satuan inline untuk mengonversi nilai properti dari satuan yang diinginkan ke satuan yang sedang dipilih. Ketikkan nilai properti pada kotak teks lalu pilih satuan asal pada combobox di sebelah kanan. DWSIM kemudian akan mengonversi nilai dari satuan yang dipilih pada combobox ke satuan sebenarnya pada sistem satuan simulasi.



<a id="fig:figura-editando2"></a>
![<span id="fig:figura-editando2" data-label="fig:figura-editando2"></span>Mengonversi 50 C ke satuan suhu saat ini (K).](images/screens40/000017.png)

*Gambar 21: <span id="fig:figura-editando2" data-label="fig:figura-editando2"></span>Mengonversi 50 C ke satuan suhu saat ini (K).*





<a id="fig:figura-editando3"></a>
![<span id="fig:figura-editando3" data-label="fig:figura-editando3"></span>Nilai suhu hasil konversi (323.15 K).](images/screens40/000018.png)

*Gambar 22: <span id="fig:figura-editando3" data-label="fig:figura-editando3"></span>Nilai suhu hasil konversi (323.15 K).*



Jika semua properti objek telah didefinisikan dengan benar, objek tersebut akan dihitung oleh DWSIM dan representasinya pada diagram alir akan memiliki batas biru, bukan merah, yang menandakan bahwa objek berhasil dihitung (Gambar [23](#fig:figura-objcalc)).



<a id="fig:figura-objcalc"></a>
![<span id="fig:figura-objcalc" data-label="fig:figura-objcalc"></span>Objek yang telah dihitung.](images/screens58/cui_calcobj.png)

*Gambar 23: <span id="fig:figura-objcalc" data-label="fig:figura-objcalc"></span>Objek yang telah dihitung.*



##### Potong/Salin/Tempel objek

DWSIM juga mendukung pemotongan, penyalinan, dan penempelan objek diagram alir di dalam satu diagram alir atau di antara diagram alir yang berbeda. Ketika menyalin objek di antara diagram alir, DWSIM juga dapat menyalin senyawa dan paket properti dari satu diagram alir ke diagram alir lain. Perilaku Potong/Salin/Tempel merupakan pengaturan aplikasi dan dapat diatur pada menu Pengaturan Umum (*General Settings*) (Bagian [Lainnya](09-pengaturan-umum.md#subsec:Other)).

##### Simulasi

DWSIM adalah simulator proses modular sekuensial, artinya semua perhitungan dilakukan per modul, sesuai dengan koneksi antarobjek. Kalkulator memeriksa apakah sebuah objek memiliki semua properti yang telah ditentukan dan, jika ya, meneruskan datanya ke objek hilir lalu menghitungnya, dengan mengulangi proses tersebut dalam loop sampai mencapai objek yang tidak memiliki koneksi hilir yang terhubung ke objek mana pun. Dengan cara ini, seluruh diagram alir dapat dihitung sebanyak yang diperlukan tanpa harus “memberi tahu” DWSIM objek mana yang harus dihitung. Pada kenyataannya, hal ini dilakukan secara tidak langsung jika pengguna mendefinisikan semua properti dan membuat semua koneksi antarobjek dengan benar.

**Perhitungan DWSIM dimulai ketika pengguna mengedit properti yang mendefinisikan suatu objek.** Misalnya, mengedit laju alir massa suatu aliran ketika suhu, tekanan, dan komposisinya sudah terdefinisi dengan baik akan mengaktifkan kalkulator DWSIM.

Kalkulator DWSIM dapat dikendalikan dengan menggunakan bilah tombolnya (Gambar [24](#fig:figura-calculador)). Mengeklik tombol <span class="image placeholder" original-image-src="screens58/cui_enablesolver.png" original-image-title="">image</span> mengaktifkan atau menonaktifkan kalkulator. Tombol <span class="image placeholder" original-image-src="screens58/cui_solvebtn.png" original-image-title="">image</span> melakukan perhitungan ulang penuh diagram alir. Kalkulator DWSIM aktif secara default. Jika dinonaktifkan, perubahan properti tetap diterima, tetapi **tidak** menghitung ulang objek tersebut maupun objek hilir pada diagram alir. Tombol <span class="image placeholder" original-image-src="screens58/cui_abortsolver.png" original-image-title="">image</span> menghentikan perhitungan yang sedang berlangsung.



<a id="fig:figura-calculador"></a>
![<span id="fig:figura-calculador" data-label="fig:figura-calculador"></span>Bilah kontrol kalkulator DWSIM.](images/screens58/cui_solverpanel.png)

*Gambar 24: <span id="fig:figura-calculador" data-label="fig:figura-calculador"></span>Bilah kontrol kalkulator DWSIM.*



Saat kalkulator DWSIM bekerja, pesan ditambahkan ke jendela “Informasi” (*Information*). Pesan-pesan ini memberi tahu pengguna apakah objek berhasil dihitung atau terjadi galat saat menghitungnya, serta informasi lainnya (Gambar [25](#fig:figura-mensagem)).



<a id="fig:figura-mensagem"></a>
![<span id="fig:figura-mensagem" data-label="fig:figura-mensagem"></span>Pesan kalkulator DWSIM.](images/screens84/10.png)

*Gambar 25: <span id="fig:figura-mensagem" data-label="fig:figura-mensagem"></span>Pesan kalkulator DWSIM.*



##### Hasil

Hasil simulasi masuk ke laporan yang Anda susun di jendela Laporan, yang dibuka oleh menu Hasil di kedua antarmuka (Gambar [26](#fig:figura-relat)). Laporan adalah daftar bagian, dan setiap bagian menulis satu bagian dokumen:

- **Diagram Alir Proses (*Process Flow Diagram*):** gambar seluruh diagram alir, disesuaikan dengan halaman. Jika diagram alir yang lebar lebih pas pada halaman dalam keadaan diputar, laporan memutarnya 90 derajat ke kiri.

- **Basis Simulasi (*Simulation Basis*):** identifikasi simulasi, senyawa, paket properti, dan reaksinya.

- **Tabel Aliran:** aliran material dalam kolom dan propertinya dalam baris, diikuti oleh aliran energi.

- **Ringkasan Peralatan:** hasil setiap operasi unit.

- **Neraca Massa dan Energi:** umpan, produk, dan selisih di antara keduanya, untuk diagram alir dan untuk setiap operasi unit.

- **Profil dan Kurva:** grafik objek, seperti tahap kolom, panjang pipa atau reaktor aliran sumbat, serta kurva pompa atau kompresor.

- **Utilitas (*Utilities*):** hasil utilitas yang dilampirkan pada objek, seperti selubung fasa.

- **Analisis Sensitivitas dan Optimasi:** hasil dari eksekusi terakhir setiap studi, dalam bentuk tabel dan grafik. Berkas simulasi menyimpan hasil ini, sehingga laporan menampilkannya setelah Anda membuka kembali berkas tersebut.

- **Simulasi Dinamis:** variabel yang dipantau sepanjang eksekusi serta peristiwa pada jadwal.

- **Diagnostik:** hal-hal yang ditemukan Pemeriksaan Diagram Alir (*Flowsheet Check*) pada diagram alir.

Sebuah bagian muncul dalam daftar jika diagram alir memiliki hal yang dilaporkan bagian tersebut, sehingga diagram alir tanpa studi sensitivitas tidak menawarkan bagian Analisis Sensitivitas (*Sensitivity Analysis*). Pada edisi Patreon, studi HAZOP, LOPA, dan Manajemen Perubahan (*Management of Change*) pada diagram alir juga menjadi bagian dengan langganan Premium, sedangkan Analisis Tekno-Ekonomi (*Techno-Economic Analysis*) dan Penilaian Siklus Hidup menjadi bagian dengan langganan Premium+.

Untuk setiap bagian, Anda memilih judul, orientasi halaman, apakah bagian tersebut dimulai pada halaman baru, objek dan properti yang dilaporkannya, serta opsinya sendiri. Jika tidak ada objek yang dicentang, bagian tersebut mencakup semua objek.

Tab Dokumen mengatur judul, ukuran halaman, sampul, daftar isi, sistem satuan, dan format angka laporan, serta branding laporan: perusahaan, proyek, nomor dokumen, revisi, penulis, logo, warna judul dan header tabel, font teks, serta catatan untuk footer setiap halaman. Daftar Font berisi font yang dimiliki komputer, dan laporan menggunakan Calibri jika Anda membiarkannya pada Default. PDF digambar dengan font yang dipilih, sedangkan berkas Word, Excel, dan HTML hanya membawa nama font tersebut, sehingga komputer yang membukanya harus memiliki font itu. Gunakan Branding Ini pada Laporan Baru menyimpan perusahaan, penulis, warna, font, catatan footer, dan logo sebagai awal setiap laporan baru.

Tombol Baru memulai laporan dari templat: Laporan Lengkap, Ringkasan Aliran (*Stream Summary*), Neraca Panas dan Material, Laporan Peralatan, atau Pemecahan Masalah. Simpan Templat (*Save Template*) menyimpan laporan saat ini sebagai templat milik Anda, dan templat tersebut kemudian muncul dalam daftar yang sama untuk setiap simulasi. Jika templat berasal dari simulasi lain, DWSIM menghilangkan bagian dan objek yang tidak dimiliki simulasi saat ini. Sebuah simulasi menyimpan laporan sebanyak yang Anda buat, dan laporan tersebut disimpan dalam berkas simulasi.

Perbarui Pratinjau (*Update Preview*) menampilkan halaman laporan (Gambar [27](#fig:figura-relat2)), dan Ekspor menuliskannya sebagai PDF, Word (DOCX), Excel (XLSX), HTML, CSV, atau teks biasa. Berkas Excel memiliki satu lembar kerja untuk setiap tabel, dengan angka tetap sebagai angka. Skrip menulis laporan yang sama dengan metode GenerateReport pada FluentAPI, dan asisten AI menulisnya dengan alat laporan pada server MCP.



<a id="fig:figura-relat"></a>
![<span id="fig:figura-relat" data-label="fig:figura-relat"></span>Jendela Laporan, dengan bagian-bagian laporan dan pratinjau satu halaman.](images/screens_report/report-window.png)

*Gambar 26: <span id="fig:figura-relat" data-label="fig:figura-relat"></span>Jendela Laporan, dengan bagian-bagian laporan dan pratinjau satu halaman.*





<a id="fig:figura-relat2"></a>
![<span id="fig:figura-relat2" data-label="fig:figura-relat2"></span>Satu halaman laporan.](images/screens_report/report-page.png)

*Gambar 27: <span id="fig:figura-relat2" data-label="fig:figura-relat2"></span>Satu halaman laporan.*



#### Studi Sensitivitas

Utilitas Studi Sensitivitas melakukan penyapuan parametrik pada hingga dua variabel bebas untuk mengevaluasi pengaruhnya terhadap satu atau lebih variabel terikat pada diagram alir. Setiap variabel bebas disapu pada rentang yang ditentukan pengguna di titik-titik dengan jarak yang sama. Misalnya, menyapu suhu dari 200 hingga 400 K dalam 9 titik dan tekanan dari 100 hingga 1000 kPa dalam 5 titik menghasilkan kisi 9 x 5 = 45 titik, dengan seluruh diagram alir diselesaikan ulang pada setiap titik kisi. Total waktu komputasi meningkat secara linier terhadap jumlah titik kisi, sehingga kisi yang besar sebaiknya digunakan dengan bijaksana.



<a id="fig:figura-SA1"></a>
![<span id="fig:figura-SA1" data-label="fig:figura-SA1"></span>Utilitas Analisis Sensitivitas (1).](images/screens30/image0020.png)

*Gambar 28: <span id="fig:figura-SA1" data-label="fig:figura-SA1"></span>Utilitas Analisis Sensitivitas (1).*



Utilitas analisis sensitivitas didasarkan pada studi kasus. Dalam satu simulasi, seseorang dapat mendefinisikan sejumlah kasus, masing-masing dengan variabel, rentang, dan hasilnya sendiri. Kasus-kasus ini akan disimpan bersama simulasi dan tidak dapat diekspor ke simulasi lain. Hasilnya ditampilkan dalam tabel, sehingga data dapat disalin dan ditempelkan ke perangkat lunak analisis data khusus lainnya atau dikirim langsung ke plugin regresi data.

#### Optimasi Diagram Alir

Pengoptimal Multivariabel (*Multivariate Optimizer*) di DWSIM menangani masalah optimasi univariabel dan multivariabel dengan atau tanpa batasan. Fungsi objektif dapat berupa variabel pada diagram alir atau ekspresi sebagai fungsi dari sebanyak mungkin variabel yang Anda perlukan.

Antarmukanya sangat mirip dengan antarmuka Analisis Sensitivitas. Seseorang dapat mendefinisikan sejumlah kasus, masing-masing dengan variabel, rentang, dan hasilnya sendiri. Kasus-kasus ini akan disimpan bersama simulasi saat ini dan tidak dapat diekspor ke simulasi lain.



<a id="fig:figura-MO-1"></a>
![<span id="fig:figura-MO-1" data-label="fig:figura-MO-1"></span>Utilitas Optimasi Multivariabel (1).](images/imagens16/0009.png)

*Gambar 29: <span id="fig:figura-MO-1" data-label="fig:figura-MO-1"></span>Utilitas Optimasi Multivariabel (1).*



Pengoptimal mendukung minimisasi atau maksimisasi fungsi objektif, yang dapat berupa satu variabel diagram alir atau ekspresi buatan pengguna yang melibatkan beberapa variabel diagram alir. Variabel bebas dapat dibatasi (batasan kotak). Konvergensi dikendalikan oleh jumlah iterasi maksimum dan toleransi pada perubahan nilai fungsi objektif di antara iterasi yang berurutan. Tersedia opsi untuk mengembalikan diagram alir ke keadaan semula setelah optimasi, sehingga hasil optimasi hanya dilaporkan pada jendela pengoptimal tanpa mengubah diagram alir secara permanen.

Untuk mendefinisikan variabel yang akan digunakan dalam proses optimasi, variabel dapat ditambahkan dengan mengeklik tombol “+”. Setelah baris variabel ditambahkan ke daftar, seseorang memilih objek, lalu properti yang diinginkan, dan jenis variabel (IND untuk variabel bebas, AUX untuk variabel bantu, atau DEP untuk variabel terikat). Jika perlu, seseorang dapat menentukan batas bawah dan/atau batas atas untuk variabel IND, sesuai dengan sistem satuan saat ini. Nama variabel adalah nama yang akan digunakan dalam ekspresi.

DWSIM hanya mempertimbangkan batas untuk variabel bebas. Selain itu, jika fungsi objektif adalah variabel DEP dan Anda mendefinisikan beberapa variabel DEP, hanya variabel pertama yang akan digunakan. Variabel AUX digunakan oleh ekspresi ketika fungsi objektif diatur untuk mengevaluasi ekspresi. Untuk menghapus variabel, sebuah baris harus dipilih dengan mengeklik header baris sebelum menekan tombol “-”.



<a id="fig:figura-MO-2"></a>
![<span id="fig:figura-MO-2" data-label="fig:figura-MO-2"></span>Utilitas Optimasi Multivariabel (2).](images/imagens16/0010.png)

*Gambar 30: <span id="fig:figura-MO-2" data-label="fig:figura-MO-2"></span>Utilitas Optimasi Multivariabel (2).*



Setelah semua variabel didefinisikan dan kasus dikonfigurasi, optimasi dapat dijalankan dengan mengeklik tombol yang sesuai, dan tombol tersebut akan dinonaktifkan. Setelah beberapa waktu, jika optimasi konvergen, tombol akan aktif kembali, yang menandakan bahwa proses optimasi telah selesai.



<a id="fig:figura-MO-3"></a>
![<span id="fig:figura-MO-3" data-label="fig:figura-MO-3"></span>Utilitas Optimasi Multivariabel (3).](images/imagens16/0011.png)

*Gambar 31: <span id="fig:figura-MO-3" data-label="fig:figura-MO-3"></span>Utilitas Optimasi Multivariabel (3).*



#### Ringkasan Neraca Massa dan Energi

Anda dapat menemukan **alat Ringkasan Neraca Massa dan Energi** (*Mass and Energy Balance Summary*) pada menu Analisis Diagram Alir (*Flowsheet Analysis*):



<a id="fig:figura-MO-3-1"></a>
![<span id="fig:figura-MO-3-1" data-label="fig:figura-MO-3-1"></span>Lokasi alat Ringkasan Neraca Massa dan Energi.](images/screens75/mebs1.png)

*Gambar 32: <span id="fig:figura-MO-3-1" data-label="fig:figura-MO-3-1"></span>Lokasi alat Ringkasan Neraca Massa dan Energi.*



Alat ini memberi Anda gambaran menyeluruh tentang peralatan dan konsumsi/pembangkitan energinya, serta efisiensi yang ditentukan atau dihitung, jika berlaku. Ada juga daftar semua aliran material beserta aliran energi yang terkait (dalam SI, aliran energi = entalpi x laju alir massa = kJ/kg x kg/s = kJ/s = kW).

Di bagian bawah jendela alat, Anda akan menemukan residu neraca massa diagram alir secara keseluruhan dan total konsumsi/pembangkitan energi diagram alir.



<a id="fig:figura-MO-3-2"></a>
![<span id="fig:figura-MO-3-2" data-label="fig:figura-MO-3-2"></span>Alat Ringkasan Neraca Massa dan Energi.](images/screens75/mebs2.png)

*Gambar 33: <span id="fig:figura-MO-3-2" data-label="fig:figura-MO-3-2"></span>Alat Ringkasan Neraca Massa dan Energi.*



#### Utilitas

DWSIM menyertakan beberapa utilitas yang memberi pengguna informasi lebih banyak tentang proses yang disimulasikan.

Utilitas dapat ditambahkan dan dilampirkan pada objek diagram alir (item menu **Utilitas \> Tambah Utilitas** (*Utilities \> Add Utility*)). Setelah dilampirkan, utilitas akan disimpan bersama data simulasi dan dipulihkan saat simulasi dibuka kembali. Sebagian data dari utilitas yang dilampirkan akan tersedia untuk ditampilkan pada tabel properti dan digunakan pada studi analisis sensitivitas dan optimasi.




![Melampirkan Utilitas melalui jendela “Tambah Utilitas”.](images/screens40/000044.png)

*Melampirkan Utilitas melalui jendela “Tambah Utilitas”.*






![Melampirkan Utilitas melalui editor objek.](images/screens40/000019.png)

*Melampirkan Utilitas melalui editor objek.*



Utilitas yang Ditambahkan/Dilampirkan akan terlihat pada menu konteks yang terletak di editor objek, di sebelah kanan kotak teks Nama Objek.



<a id="fig:figura-utPCV-1-2"></a>
![<span id="fig:figura-utPCV-1-2" data-label="fig:figura-utPCV-1-2"></span>Mengakses Utilitas yang dilampirkan.](images/screens40/000045.png)

*Gambar 34: <span id="fig:figura-utPCV-1-2" data-label="fig:figura-utPCV-1-2"></span>Mengakses Utilitas yang dilampirkan.*



- ***Titik Kritis Sejati*** - utilitas untuk menghitung titik kritis sejati suatu campuran (Gambar [35](#fig:figura-utPCV)).



<a id="fig:figura-utPCV"></a>
![<span id="fig:figura-utPCV" data-label="fig:figura-utPCV"></span>Utilitas - Titik Kritis Sejati.](images/screens/snap0020.png)

*Gambar 35: <span id="fig:figura-utPCV" data-label="fig:figura-utPCV"></span>Utilitas - Titik Kritis Sejati.*



- ***Selubung Fasa*** - perhitungan selubung kesetimbangan fasa aliran material (Gambar [36](#fig:figura-utDF));



<a id="fig:figura-utDF"></a>
![<span id="fig:figura-utDF" data-label="fig:figura-utDF"></span>Utilitas - Selubung Fasa.](images/screens34/0004.png)

*Gambar 36: <span id="fig:figura-utDF" data-label="fig:figura-utDF"></span>Utilitas - Selubung Fasa.*



- ***Selubung Biner*** - selubung khusus untuk campuran biner (Gambar [37](#fig:figura-utDB)).



<a id="fig:figura-utDB"></a>
![<span id="fig:figura-utDB" data-label="fig:figura-utDB"></span>Utilitas - Selubung Biner.](images/screens36/snap019_.png)

*Gambar 37: <span id="fig:figura-utDB" data-label="fig:figura-utDB"></span>Utilitas - Selubung Biner.*



- ***Kurva Distilasi*** - kurva TBP, ASTM D86, D1160, D2887, dan EFV suatu aliran, beserta properti produk minyak bumi (titik nyala, densitas, viskositas, titik aliran dingin, dan indeks setana). Lihat Bagian [Kurva Distilasi dan Properti Produk Minyak Bumi](266-properti-lainnya.md#sec:distillation-curves).

- ***Properti Aliran Dingin Minyak Bumi*** - properti khusus fraksi minyak bumi, seperti indeks setana, titik nyala, indeks bias, dan sebagainya (Gambar [38](#fig:figura-utDB-1)).



<a id="fig:figura-utDB-1"></a>
![<span id="fig:figura-utDB-1" data-label="fig:figura-utDB-1"></span>Utilitas - Properti Aliran Dingin Minyak Bumi.](images/snaps/pic0011.png)

*Gambar 38: <span id="fig:figura-utDB-1" data-label="fig:figura-utDB-1"></span>Utilitas - Properti Aliran Dingin Minyak Bumi.*



Utilitas menghitung propertinya hanya untuk satu objek, yang dipilih di dalam jendelanya sendiri. Pada sebagian besar kasus, objek ini harus sudah dihitung agar tersedia untuk dipilih pada jendela utilitas.

> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Silakan lihat Manual Teknis DWSIM untuk detail lebih lanjut tentang model dan metode yang digunakan oleh Utilitas.*</span> |
> |:---|:--:|

#### Reaksi Kimia

DWSIM mengklasifikasikan reaksi kimia ke dalam tiga jenis berbeda: Konversi, yaitu konversi suatu reagen dapat ditentukan sebagai fungsi suhu; Kesetimbangan, yaitu reaksi dicirikan oleh konstanta kesetimbangan K; dan Kinetik/Katalitik Heterogen, yaitu reaksi dikendalikan oleh ekspresi laju yang merupakan fungsi dari konsentrasi reagen dan/atau produk dan/atau katalis.

> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Silakan lihat Manual Teknis dan Panduan Peralatan dan Utilitas DWSIM untuk detail lebih lanjut tentang reaksi kimia dan reaktor.*</span> |
> |:---|:--:|

Reaksi kimia di DWSIM dikelola melalui **Pengelola Reaksi Kimia** (*Chemical Reactions Manager*) (panel **Pengaturan Simulasi \> Reaksi** (*Simulation Settings \> Reactions*)) (Gambar [39](#fig:Chemical-Reactions-Manager.)):



<a id="fig:Chemical-Reactions-Manager."></a>
![<span id="fig:Chemical-Reactions-Manager." data-label="fig:Chemical-Reactions-Manager."></span>Pengelola Reaksi Kimia.](images/screens58/cui_rm.png)

*Gambar 39: <span id="fig:Chemical-Reactions-Manager." data-label="fig:Chemical-Reactions-Manager."></span>Pengelola Reaksi Kimia.*



Pengguna dapat mendefinisikan berbagai reaksi yang dikelompokkan dalam *Set Reaksi*. Set reaksi ini mencantumkan semua reaksi kimia, dan pengguna hanya perlu mengaktifkan reaksi yang ingin ia sediakan untuk satu reaktor atau lebih, karena parameter reaktor adalah **set reaksi**, bukan reaksi kimianya sendiri. Pada jendela konfigurasi set reaksi, urutan reaksi juga dapat didefinisikan. Indeks yang sama mendefinisikan reaksi paralel (Gambar [40](#fig:Reaction-Set-editor.)):



<a id="fig:Reaction-Set-editor."></a>
![<span id="fig:Reaction-Set-editor." data-label="fig:Reaction-Set-editor."></span>Editor Set Reaksi.](images/snaps/pic0015.png)

*Gambar 40: <span id="fig:Reaction-Set-editor." data-label="fig:Reaction-Set-editor."></span>Editor Set Reaksi.*



Ketika reaksi dan set reaksinya telah didefinisikan dengan benar, set tersebut akan tersedia untuk dipilih pada jendela properti reaktor dalam simulasi. Ketika diminta melakukan perhitungan, reaktor kemudian akan mencari reaksi aktif di dalam set yang dipilih.

#### <span id="subsec:Componentes-hipotéticos-e" label="subsec:Componentes-hipotéticos-e"></span>Karakterisasi Fraksi Minyak Bumi

DWSIM menyediakan tiga alat untuk karakterisasi fraksi minyak bumi. Salah satunya mengarakterisasi fraksi C7+ dari properti bulk (Gambar [41](#fig:figura-ps1)). Alat lainnya mengarakterisasi minyak dari kurva distilasi ASTM atau TBP (Gambar [42](#fig:Characterizing-petroleum-from)). Ada pula alat untuk membuat pseudokomponen dari data tabel.

###### ***- Karakterisasi dari properti bulk*** {#karakterisasi-dari-properti-bulk-.unnumbered}

Metode ini memerlukan informasi minimum untuk menghasilkan pseudokomponen, meskipun semakin banyak data yang diberikan pengguna, semakin baik hasilnya (Gambar [41](#fig:figura-ps1)). Disarankan agar pengguna memberikan setidaknya berat jenis fraksi C7+. Data viskositas juga sangat penting.

Alat ini memecah fraksi plus saja, dan fraksi yang dihasilkannya adalah fraksi dari fraksi plus tersebut. Sisa fluida, yang dilaporkan oleh reservoir atau analisis gas senyawa demi senyawa, yaitu inert dan hidrokarbon ringan, dimasukkan ke dalam daftar Komposisi yang Ditentukan (*Defined Composition*) di sebelahnya: satu baris per senyawa, dengan persentasenya terhadap seluruh fluida, berdasarkan basis molar, massa, atau volume cair. Pseudokomponen kemudian diskalakan ke bawah sesuai sisa yang ditinggalkan komposisi tersebut, dengan proporsi yang diberikan oleh distribusi, dan senyawa yang ditentukan dipilih ke dalam simulasi serta dituliskan ke dalam aliran. Jika daftar dibiarkan kosong, fraksi plus dikarakterisasi sendiri.

Apa yang boleh dinyatakan di sana diukur terhadap fraksi plus, bukan terhadap titik didih tetap, karena batasnya bergerak mengikuti fluida: heptana termasuk dalam komposisi yang ditentukan pada fluida C10+ dan berada di dalam pseudokomponen pada fluida C7+. Berat molar senyawa teringan pada fraksi plus, yang sudah diminta oleh alat ini, adalah yang memisahkan keduanya, dan daftar senyawa yang ditawarkan pada setiap baris mengikutinya.



<a id="fig:figura-ps1"></a>
![<span id="fig:figura-ps1" data-label="fig:figura-ps1"></span>Utilitas karakterisasi fraksi minyak bumi C7+.](images/snaps/pic0009.png)

*Gambar 41: <span id="fig:figura-ps1" data-label="fig:figura-ps1"></span>Utilitas karakterisasi fraksi minyak bumi C7+.*



###### ***- Karakterisasi dari kurva distilasi*** {#karakterisasi-dari-kurva-distilasi-.unnumbered}

Alat ini mengambil data dari kurva distilasi ASTM atau TBP untuk menghasilkan pseudokomponen. Kurva viskositas, berat molekul, dan berat jenis juga dapat disertakan untuk meningkatkan karakterisasi.

Antarmukanya bergaya wizard, dengan berbagai opsi penyesuaian (Gambar [42](#fig:Characterizing-petroleum-from)):



<a id="fig:Characterizing-petroleum-from"></a>
![<span id="fig:Characterizing-petroleum-from" data-label="fig:Characterizing-petroleum-from"></span>Mengarakterisasi minyak bumi dari kurva distilasi.](images/snaps/pf5.jpg)

*Gambar 42: <span id="fig:Characterizing-petroleum-from" data-label="fig:Characterizing-petroleum-from"></span>Mengarakterisasi minyak bumi dari kurva distilasi.*



Setelah pseudokomponen dibuat, aliran material dengan komposisi yang ditentukan juga dibuat, yang merepresentasikan fraksi minyak bumi yang telah dikarakterisasi.

> 
>
> | *<span class="image placeholder" original-image-src="dialog-warning.png" original-image-title="">image</span>* | <span class="sans-serif">*Hipokomponen dan pseudokomponen hanya tersedia untuk digunakan dalam simulasi tempat komponen tersebut dihasilkan, meskipun ada lebih dari satu simulasi yang terbuka di DWSIM. Meskipun demikian, pengguna dapat mengekspor komponen ini ke berkas dan mengimpornya ke simulasi lain.*</span> |
> |:---|:--:|

###### ***- Pembuatan massal/batch pseudokomponen/pseudosenyawa*** {#pembuatan-massalbatch-pseudokomponenpseudosenyawa-.unnumbered}

Alat Buat Pseudokomponen Secara Massal (*Bulk Create Pseudocompounds*) dapat digunakan untuk membuat pseudosenyawa secara batch ketika Anda memiliki data yang diperlukan dalam format tabel, atau hanya sebagian data. Jika sebagian data tidak ada, DWSIM dapat memperkirakannya sebelum mengekspor senyawa ke XML, JSON, atau menambahkannya ke Diagram Alir (Gambar [43](#fig:figura-ps1-1)).



<a id="fig:figura-ps1-1"></a>
![<span id="fig:figura-ps1-1" data-label="fig:figura-ps1-1"></span>Pembuatan massal pseudokomponen/pseudosenyawa.](images/screens82/bulkcreatepseudos.png)

*Gambar 43: <span id="fig:figura-ps1-1" data-label="fig:figura-ps1-1"></span>Pembuatan massal pseudokomponen/pseudosenyawa.*



###### ***- Fraksi ringan*** {#fraksi-ringan-.unnumbered}

Assay minyak mentah melaporkan fraksi ringannya terpisah dari kurva distilasi. Kurva dijalankan pada sisa material setelah fraksi ringan dilucuti, dan fraksi ringan datang sebagai daftar pendek senyawa nyata, dari metana hingga pentana, dengan fraksi dari seluruh minyak mentah di samping masing-masing senyawa. Jumlahnya hanya beberapa persen, tetapi fraksi ini menentukan bagian awal flash: minyak mentah yang dikarakterisasi hanya dari kurva tidak akan menghasilkan gas seperti yang dihasilkan minyak mentah sebenarnya, dan tidak ada angka yang memberi tahu hal itu, karena potongan-potongan tersebut tetap berjumlah satu.

Bagian Fraksi Ringan (*Light Ends*) pada alat karakterisasi menerimanya. Setiap baris adalah senyawa yang dipilih dari basis data beserta persentasenya terhadap seluruh minyak mentah; senyawa yang belum ada dalam simulasi akan dipilih ke dalamnya ketika karakterisasi dijalankan. Persentase dibaca berdasarkan basis yang dipilih di samping daftar, yang dapat berupa molar, massa, atau volume cair, dan hal ini lebih penting daripada kelihatannya: kedua bagian assay jarang dilaporkan pada basis yang sama. Lima persen berat propana dalam minyak mentah dengan rata-rata 200 kg/kmol setara dengan sembilan belas persen mol, dan alat ini mengonversi di antara keduanya alih-alih menyerahkan perhitungannya kepada pengguna.

Apa yang terjadi selanjutnya bergantung pada cara kurva diukur, dan itulah fungsi kotak centang di samping daftar. Untuk assay biasa, ketika kurva hanya mencakup material yang tersisa setelah fraksi ringan dihilangkan, pseudokomponen diskalakan ke bawah sesuai bagian yang ditinggalkan fraksi ringan, dengan proporsi yang diberikan oleh kurva, dan fraksi ringan dituliskan ke dalam aliran sebagai senyawa nyata. Ketika kurva dijalankan pada seluruh minyak mentah dan sudah mencakup fraksi ringan, mencentang kotak tersebut membuat potongan dimulai di atasnya, bukan di dasar kurva, sehingga material yang sama tidak dihitung dua kali; kedua bagian kemudian harus diberikan pada basis yang sama, dan alat ini memberi tahu jika keduanya berbeda.

Hanya senyawa yang dapat menjadi fraksi ringan yang diterima. Senyawa yang mendidih di atas rentang n-heptana adalah material yang sudah dibawa oleh kurva distilasi dan ditolak, demikian pula pseudokomponen atau senyawa yang dinamai dua kali. Senyawa di antara pentana dan batas tersebut diterima dengan peringatan, karena beberapa assay melaporkan heksana bersama fraksi ringan. Pemeriksaan kualitas mencantumkan apa yang dimasukkan, dan ketika kurva dimulai di bawah titik didih n-pentana tanpa fraksi ringan yang dinyatakan, alat ini memberi tahu: entah kurva sudah mencakupnya, atau fraksi ringan terlewat.

Fraksi ringan merupakan bagian dari assay, sehingga disimpan bersama simulasi dan dapat dibaca kembali di Pengelola Assay Minyak Bumi (*Petroleum Assay Manager*) bersama kurva dan kontaminan.

###### ***- Komposisi kontaminan dan PNA pada pseudokomponen*** {#komposisi-kontaminan-dan-pna-pada-pseudokomponen-.unnumbered}

Mulai DWSIM 8.9, setiap pseudokomponen yang dihasilkan dapat membawa *vektor kontaminan* (sulfur total dan merkaptan, nitrogen, Ni/V/Fe/Na, karbon Conradson, aspalten, TAN) dan *tripel parafin/nafta/aromatik (PNA).* Properti opsional ini disimpan pada konstanta senyawa bersama berat molekul, berat jenis, dan NBP, serta diteruskan melalui diagram alir oleh setiap operasi unit pengilangan (lihat bab Operasi Unit Pengilangan).

- **Properti bulk (C7+)**: alat yang sesuai ( *FormPCBulk*menyediakan tiga kolom opsional untuk fraksi massa parafin, nafta, dan aromatik secara bulk. Jika diberikan, setiap pseudokomponen yang dihasilkan menerima tripel PNA yang sama, yang dinormalkan ulang menjadi satu.

- **Kurva distilasi**: wizard Karakterisasi Kurva Distilasi (*Distillation Curve Characterization*) menambahkan tiga kolom opsional ( *xP* *xN* *xA* pada kisi assay. Ketika setidaknya dua titik berindeks suhu dimasukkan, komposisi PNA diinterpolasi pada titik didih rata-rata setiap pseudokomponen menggunakan skema barisentris (Floater-Hormann) yang sama dengan yang sudah digunakan untuk kurva berat molekul dan berat jenis.

- **Pembuatan massal**: kisi Buat Pseudokomponen Secara Massal (*Bulk Create Pseudocompounds*) menerima kolom PNA per baris dan blok kontaminan opsional; nilai yang hilang dibiarkan kosong (dan diabaikan begitu saja oleh unit hilir).

Blok pengilangan yang peka terhadap PNA (Reformer, Isomerisasi, FCC, HCR, HDS, Coker) mengagregasi komposisi PNA umpan sebagai rata-rata berbobot massa atas senyawa fraksi minyak bumi yang memiliki tripel, dan menggunakannya untuk memodulasi perolehan serta konsumsi hidrogen/kokas. Jika tidak ada pseudokomponen umpan yang membawa data PNA, koreksi PNA dilewati dan tabel perolehan dasar (tidak bergantung pada PNA) digunakan, sehingga peningkatan ini bersifat aditif murni terhadap perilaku sebelum 8.9.

