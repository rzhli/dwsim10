# Mengonfigurasi Simulasi

Untuk menjalankan simulasi/diagram alir, Anda perlu menambahkan beberapa Senyawa, menyiapkan Paket Properti (*Property Package*), menambahkan Objek ke Diagram Alir, dan menghubungkannya satu sama lain mengikuti alur proses.

Dua hal pertama dilakukan di salah satu dari dua tempat. Wisaya **Simulasi Baru** (*New Simulation*) memandu Anda melalui keduanya secara berurutan ketika simulasi dibuat, dan jendela **Pengaturan Simulasi** (*Simulation Settings*), yang dibuka dari Sunting \> Pengaturan Simulasi (*Edit \> Simulation Settings*) atau dengan Alt+M, menyimpan pengaturan yang sama secara permanen dan merupakan tempat pengaturan tersebut diubah setelahnya. Wisaya menyelesaikan simulasi ketika Anda mengklik Selesai (*Finish*), dan Batal (*Cancel*) membatalkan apa yang telah dilakukannya. Jendela Pengaturan Simulasi tidak memiliki tombol OK: setiap perubahan di dalamnya ditulis ke simulasi segera setelah perubahan itu dibuat.

Langkah-langkah wisaya tercantum di sisi kirinya: Titik Awal (*Starting Point*), Proses (*Process*, ketika Anda memulai dari proses dalam katalog), Komponen (*Compounds*), Reaksi (*Reactions*, ketika DWSIM menemukan reaksi antara senyawa-senyawa tersebut), Paket Properti (*Property Package*), serta Satuan dan opsi (*Units and Options*). Jendela Pengaturan Simulasi menyajikan isi yang sama sebagai tab: Komponen, Termodinamika (*Thermodynamics*), Reaksi, Neraca Massa dan Energi (*Mass and Energy Balances*), Sistem Satuan (*System of Units*), Perilaku (*Behavior*), Properti Objek (*Object Properties*), dan Detail (*Details*).

#### Proses {#sec:process-catalog}

Langkah **Proses** (*Process*) memungkinkan DWSIM menyiapkan simulasi untuk proses yang umum. Langkah ini muncul ketika Anda memilih **Proses dari katalog** (*A Process of the Catalog*) pada langkah Titik Awal (*Starting Point*). Jika Anda memilih **Simulasi Kosong** (*Blank Simulation*), Anda sendiri yang memilih senyawa, paket properti, dan reaksi pada langkah-langkah berikutnya.

Untuk menggunakannya, pilih industri dalam daftar di atas daftar proses (atau biarkan **Semua industri** (*All industries*)) dan pilih proses dalam daftar. Kotak pencarian menemukan proses berdasarkan nama, deskripsi, senyawa, atau industrinya. Panel di sebelah kanan mendeskripsikan proses dan mencantumkan senyawa, paket properti, reaksi, sistem satuan, dan diagram alir awalnya. Jika suatu proses membutuhkan operasi unit atau paket properti Patreon, proses tersebut menampilkan lencana tingkat yang sama (L1, L2, atau L3) seperti pada palet objek.

Ketika Anda meninggalkan langkah ini, DWSIM menambahkan senyawa, paket properti, dan reaksi proses ke simulasi, menetapkan sistem satuannya, dan mencatat jenis proses serta senyawa kunci dalam metadata simulasi. Langkah-langkah berikutnya menampilkan apa yang telah ditambahkan, dan Anda dapat mengubah bagian mana pun darinya. Jika Anda kembali dan memilih proses lain, apa yang ditambahkan oleh proses pertama akan dihapus lagi, dan jika Anda mengklik Batal (*Cancel*), semuanya akan dihapus.

Di bawah daftar, **Saat Anda mengklik Selesai** (*When you click Finish*) menentukan apa yang terjadi di akhir wisaya:

- **Biarkan diagram alir kosong (*Leave the flowsheet empty*):** Wisaya tidak menambahkan objek apa pun ke diagram alir. Ini adalah pilihan bawaan untuk proses yang tidak memiliki diagram alir awal.

- **Bangun diagram alir awal (*Build the starting flowsheet*):** Wisaya menambahkan aliran umpan, operasi unit utama, dan sambungannya, dengan spesifikasi yang memungkinkan diagram alir diselesaikan apa adanya, lalu menata letaknya. Ini adalah pilihan bawaan untuk proses yang memiliki diagram alir awal. Komposisi umpan dan spesifikasinya hanyalah titik awal: periksa keduanya terhadap proses Anda sendiri sebelum Anda menggunakan hasilnya.

- **Minta kepada Asisten AI (*Ask the AI Assistant for it*):** Wisaya mengirimkan proses ke Asisten DWSIM (*DWSIM Assistant*), yang kemudian membangun diagram alir awal. Opsi ini muncul ketika Asisten terpasang.

Beberapa proses, seperti pabrik pulp kraft atau kilang alumina Bayer, hanya tersedia sebagai simulasi siap pakai. Panel proses semacam itu menyatakan hal ini, dan simulasinya ada di halaman Contoh dan Kasus (*Examples and Cases*) pada layar selamat datang.

Proses berasal dari berkas katalog yang tertanam di DWSIM. Anda dapat menambahkan proses Anda sendiri, atau mengganti proses bawaan dengan id yang sama, dengan menempatkan berkas katalog (JSON) di folder Process Catalog pada DWSIM Application Data di folder Dokumen Anda.



<a id="fig:newsim-process-cp"></a>
![<span id="fig:newsim-process-cp" data-label="fig:newsim-process-cp"></span>Langkah Proses (<em>Process</em>) pada wisaya Simulasi Baru (<em>New Simulation</em>).](images/screens111/newsim_process_cp.png)

*Gambar 1: <span id="fig:newsim-process-cp" data-label="fig:newsim-process-cp"></span>Langkah Proses (<em>Process</em>) pada wisaya Simulasi Baru (<em>New Simulation</em>).*



#### Komponen/Senyawa

Ada dua informasi penting yang diperlukan DWSIM agar dapat memulai simulasi dengan benar. Yang pertama berkaitan dengan komponen (atau senyawa) yang tersedia.

Daftar senyawa adalah langkah **Komponen** (*Compounds*) pada wisaya dan tab **Komponen** pada jendela Pengaturan Simulasi (*Simulation Settings*). Untuk menambahkan senyawa ke simulasi, cari senyawa tersebut dengan kotak pencarian dan centang senyawa itu di daftar. Untuk menghapus senyawa yang telah ditambahkan, hapus centangnya.

Senyawa yang tidak ada di basis data bawaan DWSIM dapat dibuat atau diimpor dengan alat pada menu **Alat**, yang dijelaskan di bagian selanjutnya.



<a id="fig:newsim-compounds-cp"></a>
![<span id="fig:newsim-compounds-cp" data-label="fig:newsim-compounds-cp"></span>Langkah Komponen (<em>Compounds</em>) pada wisaya Simulasi Baru (<em>New Simulation</em>).](images/screens111/newsim_compounds_cp.png)

*Gambar 2: <span id="fig:newsim-compounds-cp" data-label="fig:newsim-compounds-cp"></span>Langkah Komponen (<em>Compounds</em>) pada wisaya Simulasi Baru (<em>New Simulation</em>).*



#### Paket Properti

Paket Properti terdiri dari sekumpulan metode dan model untuk menghitung properti fisika dan kimia aliran material dalam simulasi. Paket ini tersusun dari model termodinamika, yaitu persamaan keadaan atau model hibrida, serta metode untuk menghitung properti, seperti tegangan permukaan fasa cair.



<a id="fig:newsim-package-cp"></a>
![<span id="fig:newsim-package-cp" data-label="fig:newsim-package-cp"></span>Langkah Paket Properti (<em>Property Package</em>) pada wisaya Simulasi Baru (<em>New Simulation</em>).](images/screens111/newsim_package_cp.png)

*Gambar 3: <span id="fig:newsim-package-cp" data-label="fig:newsim-package-cp"></span>Langkah Paket Properti (<em>Property Package</em>) pada wisaya Simulasi Baru (<em>New Simulation</em>).*



Paket properti ditambahkan pada langkah **Paket Properti** (*Property Package*) di wisaya dan pada tab **Termodinamika** (*Thermodynamics*) di jendela Pengaturan Simulasi (*Simulation Settings*). Pada wisaya, jika Anda mengklik paket yang direkomendasikan atau memilih paket dalam daftar, wisaya menambahkan salinannya ke simulasi, dan pada tab Termodinamika, memilih paket di kotak kombo melakukan hal yang sama. Paket yang sama dapat ditambahkan lebih dari sekali, dengan pengaturan yang berbeda setiap kali.

Paket yang ditambahkan dicantumkan di bawahnya pada sebuah kisi, tempat nama dapat diedit dan setiap paket dapat diperiksa, disalin, atau dihapus. **Konfigurasi** (*Configure*) membuka editor paket properti, yang tab-nya adalah:

- **Parameter Interaksi** - parameter biner model, hanya ditampilkan untuk paket yang menggunakannya. Pasangan yang hilang dapat diperkirakan atau diregresi dari data eksperimen.

- **Perhitungan Kesetimbangan** - metode numerik yang digunakan untuk perhitungan kesetimbangan fasa (Nested Loops, Inside-Out, atau Minimisasi Gibbs), jenis kesetimbangan yang dipaksakan, prosedur fail-safe, dan toleransi konvergensi.

- **Perhitungan Properti** - korelasi yang digunakan untuk setiap properti fisik.

- **Pengaturan Elektrolit** - set reaksi dan pengaturan solver untuk paket elektrolit, hanya ditampilkan untuk paket tersebut.

- **Pengaturan Lanjutan** - senyawa yang dipaksakan ke fasa padat, dan penimpaan properti yang dijelaskan pada bab skrip Python.



<a id="fig:Viewing-Property-Packages"></a>
![<span id="fig:Viewing-Property-Packages" data-label="fig:Viewing-Property-Packages"></span>Paket properti yang ditambahkan pada tab Termodinamika di jendela Pengaturan Simulasi.](images/screens102/Captura de tela 2026-08-21 101745.png)

*Gambar 4: <span id="fig:Viewing-Property-Packages" data-label="fig:Viewing-Property-Packages"></span>Paket properti yang ditambahkan pada tab Termodinamika di jendela Pengaturan Simulasi.*






![Editor paket properti.](images/screens102/Captura de tela 2026-08-21 101759.png)

*Editor paket properti.*



###### Beberapa Paket Properti

DWSIM memungkinkan beberapa Paket Properti ditambahkan ke satu simulasi (Gambar [4](#fig:Viewing-Property-Packages)), yang dapat dikaitkan dengan setiap operasi unit dan aliran material secara individual.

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



