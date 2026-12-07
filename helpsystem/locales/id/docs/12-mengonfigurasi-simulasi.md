# Mengonfigurasi Simulasi

Untuk menjalankan simulasi/diagram alir, Anda perlu menambahkan beberapa Senyawa, menyiapkan Paket Properti (*Property Package*), menambahkan Objek ke Diagram Alir, dan menghubungkannya satu sama lain mengikuti alur proses.

Dua hal pertama dilakukan di salah satu dari dua tempat. **Panduan Pengaturan Simulasi** (*Simulation Setup Wizard*) memandu Anda melaluinya secara berurutan dan muncul dengan sendirinya ketika simulasi dibuat; jendela **Pengaturan Simulasi** (*Simulation Settings*), yang dibuka dari Sunting \> Pengaturan Simulasi atau dengan Alt+M, menyimpan pengaturan yang sama secara permanen dan merupakan tempat untuk mengubahnya setelahnya. Keduanya tidak memiliki tombol OK: setiap perubahan ditulis ke simulasi segera setelah dibuat, sehingga wizard yang ditutup di tengah jalan tetap menyimpan apa pun yang sudah dimasukkan.

Wizard memiliki sembilan langkah, yang tercantum di sisi kirinya: Pendahuluan, Jenis Proses (*Process Type*), Senyawa, Reaksi, Paket Properti (*Property Packages*), Sistem Satuan (*System of Units*), Perilaku, Urungkan/Ulangi, dan Detail. Jendela Pengaturan Simulasi (*Simulation Settings*) menyajikan materi yang sama sebagai tab: Senyawa, Termodinamika, Reaksi, Neraca Massa dan Energi (*Mass and Energy Balances*), Sistem Satuan, Perilaku, Properti Objek (*Object Properties*), dan Detail.

#### Jenis Proses

Langkah **Jenis Proses** (*Process Type*) memungkinkan DWSIM menyiapkan simulasi untuk proses yang umum. Semua yang ada di dalamnya bersifat opsional: **Simulasi Kosong** (*Blank Simulation*) terpilih ketika langkah ini terbuka, dan dengannya wizard berlanjut seperti biasa, dengan senyawa, paket properti, dan reaksi yang dipilih secara manual pada langkah berikutnya.

Untuk menggunakannya, pilih industri di sebelah kiri (atau biarkan **Semua industri** (*All industries*)) dan proses pada daftar tengah. Kotak pencarian di atas daftar menemukan proses berdasarkan nama, deskripsi, senyawa, atau industrinya, dan Enter memilih yang pertama ditemukan. Panel di sebelah kanan menjelaskan proses tersebut dan mencantumkan senyawa, paket properti, reaksi, dan sistem satuannya. Proses yang memerlukan operasi unit atau paket properti Patreon menampilkan lencana tingkat yang sama (L1, L2, atau L3) seperti pada palet objek, dengan gembok jika keanggotaan saat ini tidak mencakup tingkat tersebut.

Ketika Anda meninggalkan langkah ini, DWSIM menambahkan senyawa, paket properti, dan reaksi proses ke simulasi, mengatur sistem satuannya, dan mencatat jenis proses serta senyawa kunci pada metadata simulasi. Langkah-langkah berikutnya menampilkan apa yang ditambahkan, dan Anda dapat mengubah apa pun darinya. Jika Anda kembali dan memilih proses lain, apa yang ditambahkan oleh proses pertama dikeluarkan lagi.

Di bagian bawah panel, **Saat Anda mengklik Selesai** (*When you click Finish*) menentukan apa yang terjadi di akhir wizard:

- **Mulai dengan diagram alir kosong** (*Start with an empty flowsheet*) (default) membiarkan diagram alir kosong.

- **Bangun diagram alir awal proses ini** (*Build the starting flowsheet of this process*) menambahkan aliran umpan, operasi unit utama, dan koneksinya, dengan spesifikasi yang membuat diagram alir dapat diselesaikan apa adanya, lalu menatanya. Komposisi umpan dan spesifikasi hanyalah titik awal: periksa terhadap proses Anda sendiri sebelum Anda menggunakan hasilnya.

- **Minta diagram alir awal kepada Asisten AI** (*Ask the AI Assistant for a starting flowsheet*) mengirim proses ke Asisten DWSIM, yang membangunnya. Opsi ini ditampilkan jika Asisten terpasang.

**Atau buka simulasi siap pakai** (*Or open a ready-made simulation*) mencantumkan simulasi proses tersebut di folder contoh dan di Pustaka Kasus (*Case Library*). **Buka** membuka yang dipilih menggantikan simulasi baru (kasus Pustaka Kasus diunduh lebih dahulu), dan simulasi baru yang kosong ditutup tanpa menanyakan apakah akan disimpan. Beberapa proses, seperti pabrik pulp kraft atau kilang alumina Bayer, hanya ditawarkan dengan cara ini.

Proses berasal dari berkas katalog yang tertanam di DWSIM. Anda dapat menambahkan proses Anda sendiri, atau mengganti proses bawaan dengan id yang sama, dengan menempatkan berkas katalog (JSON) di folder Process Catalog pada DWSIM Application Data di folder Dokumen Anda.




![Langkah Jenis Proses pada Panduan Pengaturan Simulasi.](images/screens103/process_type.png)

*Langkah Jenis Proses pada Panduan Pengaturan Simulasi.*



#### Komponen/Senyawa

Ada dua informasi penting yang diperlukan DWSIM agar dapat memulai simulasi dengan benar. Yang pertama berkaitan dengan komponen (atau senyawa) yang tersedia.

Daftar senyawa adalah langkah **Senyawa** pada wizard dan tab **Senyawa** pada jendela Pengaturan Simulasi. Untuk menambahkan senyawa ke simulasi, temukan dengan kotak pencarian lalu pilih pada daftar. Untuk menghapus senyawa yang sudah ditambahkan, cukup batalkan pilihannya.

Senyawa yang tidak ada di basis data bawaan DWSIM dapat dibuat atau diimpor dengan alat pada menu **Alat**, yang dijelaskan di bagian selanjutnya.




![Memilih Senyawa dengan Panduan Pengaturan Simulasi.](images/screens102/Captura de tela 2026-08-21 101638.png)

*Memilih Senyawa dengan Panduan Pengaturan Simulasi.*



#### Paket Properti

Paket Properti terdiri dari sekumpulan metode dan model untuk menghitung properti fisika dan kimia aliran material dalam simulasi. Paket ini tersusun dari model termodinamika, yaitu persamaan keadaan atau model hibrida, serta metode untuk menghitung properti, seperti tegangan permukaan fasa cair.




![Memilih Paket Properti dengan Panduan Pengaturan Simulasi.](images/screens102/Captura de tela 2026-08-21 101720.png)

*Memilih Paket Properti dengan Panduan Pengaturan Simulasi.*



Paket properti ditambahkan pada langkah **Paket Properti** pada wizard dan pada tab **Termodinamika** pada jendela Pengaturan Simulasi. Memilih salah satu pada combobox menambahkan salinannya ke simulasi; paket yang sama dapat ditambahkan lebih dari sekali, dengan pengaturan berbeda setiap kali.

Paket yang ditambahkan dicantumkan di bawahnya pada sebuah kisi, tempat nama dapat diedit dan setiap paket dapat diperiksa, disalin, atau dihapus. **Konfigurasi** (*Configure*) membuka editor paket properti, yang tab-nya adalah:

- **Parameter Interaksi** - parameter biner model, hanya ditampilkan untuk paket yang menggunakannya. Pasangan yang hilang dapat diperkirakan atau diregresi dari data eksperimen.

- **Perhitungan Kesetimbangan** - metode numerik yang digunakan untuk perhitungan kesetimbangan fasa (Nested Loops, Inside-Out, atau Minimisasi Gibbs), jenis kesetimbangan yang dipaksakan, prosedur fail-safe, dan toleransi konvergensi.

- **Perhitungan Properti** - korelasi yang digunakan untuk setiap properti fisik.

- **Pengaturan Elektrolit** - set reaksi dan pengaturan solver untuk paket elektrolit, hanya ditampilkan untuk paket tersebut.

- **Pengaturan Lanjutan** - senyawa yang dipaksakan ke fasa padat, dan penimpaan properti yang dijelaskan pada bab skrip Python.



<a id="fig:Viewing-Property-Packages"></a>
![<span id="fig:Viewing-Property-Packages" data-label="fig:Viewing-Property-Packages"></span>Paket properti yang ditambahkan pada tab Termodinamika di jendela Pengaturan Simulasi.](images/screens102/Captura de tela 2026-08-21 101745.png)

*Gambar 1: <span id="fig:Viewing-Property-Packages" data-label="fig:Viewing-Property-Packages"></span>Paket properti yang ditambahkan pada tab Termodinamika di jendela Pengaturan Simulasi.*






![Editor paket properti.](images/screens102/Captura de tela 2026-08-21 101759.png)

*Editor paket properti.*



###### Beberapa Paket Properti

DWSIM memungkinkan beberapa Paket Properti ditambahkan ke satu simulasi (Gambar [1](#fig:Viewing-Property-Packages)), yang dapat dikaitkan dengan setiap operasi unit dan aliran material secara individual.

###### Lewati Perhitungan Kesetimbangan pada Aliran yang Terdefinisi Lengkap

Memerintahkan Solver Diagram Alir untuk menghindari pekerjaan ulang dan melewati perhitungan kesetimbangan pada Aliran Material yang terhubung ke port tertentu, seperti keluaran Bejana Pemisah dan Kolom Distilasi.

###### Paksa Fasa Aliran Material

Anda dapat menimpa fasa kesetimbangan untuk **semua** Aliran Material di diagram alir dengan mengatur properti ini ke nilai yang diinginkan (*Uap*, *Cair*, atau *Padat*). Nilai default-nya adalah *Jangan Paksakan*.

Ketika properti ini diatur ke salah satu nama fasa (*Uap*, *Cair*, atau *Padat*), perhitungan kesetimbangan untuk semua Aliran Material dilewati dan semua senyawa ditempatkan pada fasa yang dipilih dengan komposisi yang sama seperti campurannya.

#### Sistem Satuan

Tiga sistem satuan dasar tersedia di DWSIM: **Sistem SI** (dipilih secara default), **Sistem CGS**, dan **Sistem Inggris (Imperial)**. Sistem satuan yang digunakan dipilih pada tab **Sistem Satuan** di jendela Pengaturan Simulasi, yang juga mencantumkan satuan yang dipilih untuk setiap besaran.




![Tab Sistem Satuan pada jendela Pengaturan Simulasi.](images/screens102/Captura de tela 2026-08-21 101814.png)

*Tab Sistem Satuan pada jendela Pengaturan Simulasi.*



Anda juga dapat membuat sistem satuan kustom, dari **Alat \> Sistem Satuan**. Set baru dimulai sebagai salinan set yang sudah ada, lalu setiap besaran diberi satuan yang Anda inginkan. Perlu diingat bahwa sistem satuan dapat diubah kapan saja selama simulasi, dan setiap nilai di layar langsung dikonversi.




![Membuat Sistem Satuan baru.](images/screens102/Captura de tela 2026-08-21 101826.png)

*Membuat Sistem Satuan baru.*



