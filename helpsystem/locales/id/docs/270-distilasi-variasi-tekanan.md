# Distilasi Variasi Tekanan

#### Pendahuluan

Simulasi ini adalah contoh Distilasi Azeotropik Variasi Tekanan. Kasus uji diambil dari COCO Simulator ([link](http://www.cocosimulator.org/down.php?dl=CScasebook_MA.fsd)) (penulis asli: Harry Kooijman - [www.chemsep.org](http://www.chemsep.org)). Diadaptasi dari diagram alir variasi tekanan dalam W. L. Luyben, Comparison of Extractive Distillation and Pressure-Swing Distillation for Acetone-Methanol Separation, Ind. Eng. Chem. Res. (2008) 47 hlm. 2696-2707, doi:10.1021/ie701695u.

#### Latar Belakang

Metanol dan aseton membentuk azeotrop suhu minimum, tetapi komposisi azeotrop ini peka terhadap tekanan. Kita dapat memanfaatkan hal ini untuk memisahkan kedua komponen menjadi produk murni dengan mengoperasikan dua kolom pada tekanan yang berbeda.




![Diagram Alir Proses.](images/screens58/tut2/Pressure_Swing_MA_iecr47p2696.png)

*Diagram Alir Proses.*



#### Model DWSIM (Antarmuka Klasik)

1.  Buat Simulasi Keadaan Tunak Baru. Klik Batal pada wisaya Simulasi Baru.

    > 
    >
    > | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Ingat untuk* **Simpan <span class="sans-serif"></span>simulasi Anda di akhir setiap langkah.**</span> |
    > |:---|:--:|

2.  Buka **Sunting** \> **Pengaturan Simulasi** \> **Komponen**, lalu pilih Metanol dan Aseton untuk menambahkan senyawa tersebut ke simulasi.

    


![Pemilihan Senyawa](images/screens58/tut2/tut2-1.png)

*Pemilihan Senyawa*



3.  Buka tab **Termodinamika**, pilih **NRTL** pada daftar di bagian atas tab (pilih Paket Properti dari daftar untuk menambahkannya ke simulasi). DWSIM langsung menambahkannya ke grid Paket Properti yang Ditambahkan sebagai **NRTL (1)**. Klik Salin pada barisnya untuk menambahkan salinan kedua, lalu klik nama salinan tersebut dan ganti namanya menjadi **NRTL (Inside-Out)** pada grid Paket Properti yang Ditambahkan, kemudian klik **Konfigurasi** pada baris itu dan, pada tab **Pengaturan Perhitungan Kesetimbangan**, atur **Metode Numerik** ke **Inside-Out**. Algoritma flash merupakan pengaturan paket properti, sehingga salinan kedua memungkinkan satu bagian diagram alir memakai algoritma yang berbeda.

    


![Pemilihan Paket Properti](images/screens58/tut2/tut2-30.png)

*Pemilihan Paket Properti*



4.  Periksa apakah semua Parameter Interaksi NRTL sudah terisi (klik **Konfigurasi** pada bagian Paket Properti yang Ditambahkan).

    


![Parameter Interaksi NRTL untuk Metanol/Aseton](images/screens58/tut2/tut2-3.png)

*Parameter Interaksi NRTL untuk Metanol/Aseton*



5.  Buka tab **Sistem Satuan** dan buat Sistem Satuan baru dengan pengaturan berikut (klik Buat Baru..., masukkan nama, pilih satuan, lalu klik Buat dan Tambahkan). Satuan yang penting di sini adalah C untuk Suhu, bar untuk Tekanan, kmol/h untuk Laju Alir Molar, dan MW untuk Aliran Energi, sehingga beban termal keluar dalam satuan masalah aslinya:

    


![Sistem Satuan Baru](images/screens58/tut2/tut2-4.png)

*Sistem Satuan Baru*



6.  Setelah Set Satuan ini dibuat, pilih set tersebut pada kotak kombo Sistem Satuan.

7.  Tambahkan objek ke diagram alir (aliran, pompa, katup, resirkulasi, dan kolom distilasi) seperti terlihat pada gambar berikut, dan ganti namanya sesuai kebutuhan. Koneksi di antara objek-objek tersebut akan Anda atur nanti dalam tutorial ini.

    


![Diagram Alir Proses](images/screens58/tut2/tut2-24.png)

*Diagram Alir Proses*



8.  Nonaktifkan perhitungan otomatis diagram alir.

    


![Aktifkan/Nonaktifkan Kalkulator/Solver Diagram Alir](images/screens58/tut2/tut2-23.png)

*Aktifkan/Nonaktifkan Kalkulator/Solver Diagram Alir*



9.  Atur kolom dan koneksinya sebagai berikut:

    1.  Kolom Metanol: pada tab Umum, 52 tahap, Solver Kolom Keadaan Tunak Wang-Henke (Bubble Point), Jumlah Iterasi Maksimum 1000, Tekanan Kondensor/Atas 1.01325 bar dan Penurunan Tekanan Kolom 0; pada tab Spesifikasi, kondensor Total dengan Rasio Refluks 2.36 dan reboiler dengan Laju Alir Molar Produk 269 kmol/h; pada tab Koneksi, Methanol Column Inlet diumpankan ke Stage37, Methanol Recycle diumpankan ke Stage41, MSTR-001 sebagai distilat, Methanol Product sebagai produk bawah, C. Duty 1 dan R. Duty 1 sebagai beban kondensor dan reboiler. Kolom ini membutuhkan sekitar 140 iterasi setelah resirkulasi mendekati komposisi akhirnya, jadi pertahankan batas iterasi jauh di atas nilai bawaan 100.

        


![Konfigurasi Kolom Metanol](images/screens58/tut2/tut2-25.png)

*Konfigurasi Kolom Metanol*



    2.  Kolom Aseton: 61 tahap, Wang-Henke (Bubble Point), Jumlah Iterasi Maksimum 1000, Tekanan Kondensor/Atas 10 bar dan Penurunan Tekanan Kolom 0; kondensor Total dengan Rasio Refluks 3.11 dan reboiler dengan Laju Alir Molar Produk 271 kmol/h; Acetone Column Inlet diumpankan ke Stage41, Recycle (3) sebagai distilat, Acetone Product sebagai produk bawah, C. Duty 2 dan R. Duty 2 sebagai beban kondensor dan reboiler.

        


![Konfigurasi Kolom Aseton](images/screens58/tut2/tut2-33.png)

*Konfigurasi Kolom Aseton*



10. Pada tab Estimasi editor Kolom Aseton, masukkan perkiraan awal untuk profil suhu, dan centang kotak **Suhu** agar DWSIM dapat memakainya. Masukkan hanya nilai batas (133 C untuk kondensor dan 142 C untuk reboiler, mendekati solusi pada 10 bar) lalu klik tombol **Interpolasi Suhu (sel kosong)** untuk menghitung nilai tahap bagian dalam.

    


![Perkiraan awal profil suhu Kolom Aseton](images/screens58/tut2/tut2-31.png)

*Perkiraan awal profil suhu Kolom Aseton*



11. Setelah kolom dikonfigurasi dengan benar dan terhubung ke aliran terkait, atur koneksi pompa, katup, dan resirkulasi melalui Panel Editor masing-masing.

12. Atur properti pompa dan katup sebagai berikut: PUMP-003 dengan Jenis Perhitungan Tekanan Keluaran, 10 bar, Efisiensi 75 % dan ESTR-011 sebagai Aliran Energi; VALV-018 dengan Jenis Perhitungan Tekanan Keluaran, 1.0325 bar.

    


![Properti pompa dan katup](images/screens58/tut2/tut2-21.png)

*Properti pompa dan katup*



13. Konfigurasikan aliran Methanol Column Inlet sebagai berikut: 43 C, 1.01325 bar, 540 kmol/h, fraksi mol 0.5 metanol dan 0.5 aseton.

    


![Konfigurasi Aliran Masuk Metanol](images/screens58/tut2/tut2-35.png)

*Konfigurasi Aliran Masuk Metanol*



14. Konfigurasikan aliran Methanol Recycle (perkiraan awal untuk resirkulasi) sebagai berikut: 54 C, 1.01325 bar, 187 kmol/h, fraksi mol 0.61 metanol dan 0.39 aseton. Mulailah dari komposisi yang mendekati komposisi akhir: dengan metanol murni, seperti pada tutorial ini versi lama, lintasan pertama mengirim umpan ke Kolom Aseton yang butuh berjam-jam untuk diselesaikan.

    


![Konfigurasi Aliran Resirkulasi Metanol](images/screens58/tut2/tut2-17.png)

*Konfigurasi Aliran Resirkulasi Metanol*



15. Tetapkan paket properti **NRTL (Inside-Out)** ke aliran berikut, pada bagian **Pengaturan Paket Properti** (*Property Package Settings*) di editor masing-masing aliran: **MSTR-001**, **Methanol Product**, **Acetone Product** dan **Recycle (3)**. Versi yang lebih lama memerlukan langkah ini untuk menghindari galat flash PH. DWSIM 10.2.10 juga menyelesaikan kasus ini dengan NRTL pada setiap aliran dan memberikan hasil yang sama, sehingga langkah ini sekarang hanya menunjukkan bahwa sebuah aliran dapat menggunakan paket propertinya sendiri.

    


![Menetapkan paket properti Inside-Out ke aliran-aliran](images/screens58/tut2/tut2-34.png)

*Menetapkan paket properti Inside-Out ke aliran-aliran*



16. Aktifkan kembali solver (tekan F6) dan hitung diagram alir (tekan F5). Tunggu hingga recycle konvergen. Proses ini membutuhkan dua kali putaran recycle dan beberapa detik.

17. Setelah diagram alir terselesaikan, sisipkan sebuah Tabel Properti (*Property Table*) baru:

    


![Menyisipkan Tabel Properti (<em>Property Table</em>)](images/screens58/tut2/tut2-28.png)

*Menyisipkan Tabel Properti (<em>Property Table</em>)*



18. Klik ganda pada tabel yang disisipkan, cari kolom aliran energi dan pilih Aliran Energi (*Energy Flow*) untuk semuanya, agar nilai-nilai ini dapat ditampilkan pada Tabel Properti (*Property Table*).

    


![Menyiapkan Tabel Properti (<em>Property Table</em>)](images/screens58/tut2/tut2-36.png)

*Menyiapkan Tabel Properti (<em>Property Table</em>)*



19. Bandingkan hasil yang diperoleh dengan beban yang ditetapkan pada soal asli.

    


![Hasil akhir](images/screens58/tut2/tut2-29.png)

*Hasil akhir*



