# Pengaturan Umum

Pengaturan aplikasi dapat diakses melalui item menu **Sunting \> Pengaturan Umum** (*Edit \> General Settings*) (Gambar [1](#fig:generalconfig1)):



<a id="fig:generalconfig1"></a>
![<span id="fig:generalconfig1" data-label="fig:generalconfig1"></span>Bagian Pengaturan Umum.](images/screens58/cui_gensettings.png)

*Gambar 1: <span id="fig:generalconfig1" data-label="fig:generalconfig1"></span>Bagian Pengaturan Umum.*



#### Solver

Tab konfigurasi Solver menampilkan sekelompok pengaturan untuk mengendalikan perilaku solver DWSIM. Lihat artikel Wiki[Solver Configuration](http://dwsim.inforside.com.br/wiki/index.php?title=Solver_Configuration)untuk detail lebih lanjut.

#### Diagram Alir

##### Potong/Salin/Tempel Objek Diagram Alir

- **Komponen**: mengendalikan cara senyawa ditangani selama operasi potong/salin/tempel.

- **Paket Properti**: mengendalikan cara Paket Properti ditangani selama operasi potong/salin/tempel.

##### Urungkan/Ulangi

- **Hitung ulang diagram alir**: menentukan apakah diagram alir dihitung ulang setelah operasi urungkan/ulangi.

##### Editor Objek

- **Aktifkan beberapa editor**: memungkinkan beberapa editor objek ditampilkan sekaligus.

- **Tutup editor saat pilihan dibatalkan**: menutup editor setelah objek yang sedang diedit tidak lagi dipilih.

- **Penempatan awal bawaan**: lokasi default untuk menampilkan editor objek.

#### Set Data Pengguna

Pada tab basis data, Anda memiliki opsi untuk menghapus, menambah, dan mengedit set data senyawa dan parameter interaksi buatan pengguna.

#### Komponen Pengguna

Tambahkan referensi ke berkas JSON yang berisi data senyawa murni, sehingga tersedia saat startup untuk semua diagram alir yang sudah ada maupun yang baru:




![](images/screens88/Captura de tela 2024-07-09 141433.png)



#### Cadangan

Tab Cadangan memiliki opsi untuk mengendalikan frekuensi penyimpanan berkas cadangan. Anda juga dapat mengonfigurasi opsi untuk menyimpan berkas yang sudah ada dengan nama lain alih-alih menimpanya.

#### <span id="subsec:Other" label="subsec:Other"></span>Lainnya

##### Pesan

- **Tampilkan tips**: menampilkan tips sesuai konteks pada jendela informasi (log) diagram alir.

- **Tampilkan ”Yang Baru”**: menampilkan jendela berisi informasi tentang hal-hal baru pada versi yang sedang berjalan.

##### Mode debug

- **Tingkat debug**: mengendalikan jumlah informasi yang ditulis ke jendela informasi (log) diagram alir saat menyelesaikan simulasi.

- **Alihkan keluaran konsol**: mengalihkan keluaran konsol ke jendela konsol di dalam DWSIM.

##### Bahasa Antarmuka

- **Bahasa** (*Language*): mengatur bahasa antarmuka. Memerlukan restart.

##### CAPE-OPEN

- **Hapus fasa padat...**: Ini untuk kompatibilitas dengan ChemSep. Jika diaktifkan, DWSIM akan menyembunyikan fasa padat pada Aliran Material dari Operasi Unit CAPE-OPEN.

##### Properti Konstan Senyawa

- **Abaikan properti konstan senyawa...**: Jika diaktifkan, opsi ini mencegah DWSIM menggunakan data konstan senyawa dari berkas simulasi yang dimuat dan memakai data dari basis data senyawa itu sendiri.

##### Pengaturan Jembatan DWSIM/Python

- **Jalur Biner Python**: Tetapkan jalur tempat biner GNU Octave berada. Hal ini hanya diperlukan jika Anda menjalankan DWSIM di Windows.

- **Batas Waktu Proses Python**: Tetapkan batas waktu untuk proses Octave, dalam menit.

