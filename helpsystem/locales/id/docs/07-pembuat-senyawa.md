# Pembuat Senyawa

#### Pendahuluan

Utilitas Pembuat Senyawa (*Compound Creator*) yang baru adalah pengganti serbaguna untuk utilitas Senyawa Pengguna dan Pembuat Hipotetik di DWSIM. Utilitas ini memungkinkan penggunaan data eksperimen serta informasi struktur UNIFAC untuk menghitung dan/atau memperkirakan semua properti konstan dan properti yang bergantung pada suhu bagi senyawa yang tidak tersedia pada basis data bawaan mana pun (DWSIM dan ChemSep).




![](images/screens64/Img_v43_030.png)



Untuk membuka utilitas ini, Anda dapat menggunakan kartu Senyawa dan Data (*Compounds and Data*) pada layar selamat datang atau membuka Berkas \> Baru \> Studi Pembuat Senyawa.

#### Properti Konstan Masukan Data

Masukkan ID unik untuk senyawa. ID dapat berupa bilangan bulat apa pun (bilangan bulat acak 5 digit sudah cukup). Masukkan nama untuk senyawa.

DWSIM mempermudah perhitungan sebagian besar properti jika Anda memasukkan beberapa informasi struktur UNIFAC. Dengan informasi struktur UNIFAC, DWSIM akan menghitung semua properti yang kotak centang di sebelahnya dicentang. Tidak ada yang melarang Anda memasukkan nilai sendiri pada kotak teks ini, tetapi jika kotak centang dicentang dan Anda mengubah informasi struktur UNIFAC, DWSIM akan memperbarui nilai tersebut dengan hasil perhitungannya sendiri.




![](images/screens64/Compcreator0005.png)






![](images/screens64/Compcreator0016.png)



Kotak teks properti yang berlatar belakang biru tidak esensial, tetapi diperlukan jika Anda berencana menggunakan senyawa Anda dalam simulasi dengan model PC-SAFT, Chao-Seader, dan/atau Grayson-Streed, misalnya.

#### Properti yang Bergantung pada Suhu

Secara default, properti yang bergantung pada suhu akan dihitung oleh rutin internal DWSIM, tetapi jika Anda memiliki data tabel, Anda dapat menggunakannya agar DWSIM menghasilkan koefisien dan menggunakannya sebagai gantinya.

Misalnya, Anda memiliki data densitas cairan. Anda dapat memasukkannya pada tabel Densitas Cairan (*Liquid Density*) (pastikan satuan saat ini sama dengan satuan Anda) lalu klik “Regresi” (*Regress*). DWSIM akan memberi tahu Anda jika ada yang salah selama regresi pada kotak teks di bawah tombol.




![](images/screens64/Compcreator0006.png)






![](images/screens64/Compcreator0007.png)



Untuk melihat data hasil regresi, klik “Lihat Regresi”. Anda akan melihat titik-titik Anda dan garis yang merepresentasikan persamaan hasil pencocokan yang akan digunakan DWSIM pada simulasi Anda.




![](images/screens64/Compcreator0008.png)



#### Mengimpor Data dari Sumber Daring

Anda dapat mengimpor data senyawa dari beberapa sumber daring seperti Basis Data Cheméo. Buka Senyawa \> Impor Data dari Sumber Daring dan jelajahi opsi yang tersedia.

Setelah Anda selesai mengimpor data dari sumber daring, data apa pun yang sebelumnya dimasukkan pada kotak teks akan ditimpa untuk properti yang telah Anda pilih.




![](images/screens64/Img_v43_030.png)



#### Mengimpor Data Senyawa Murni dari NIST ThermoML

DWSIM dikirim bersama cache luring data eksperimen senyawa murni yang diekstrak dari Arsip NIST ThermoML. Cache ini memberi Anda senyawa yang terisi lengkap (properti kritis, titik didih dan titik leleh normal, entalpi peleburan, kapasitas panas gas ideal, dan korelasi tekanan uap) tanpa memerlukan koneksi internet atau akun Cheméo.

Pengimpor dijalankan dari dua tempat: item **Indeks ThermoData lokal...** (*Local ThermoData Index...*) pada menu **Tambah dari sumber lain** (*Add From Other Sources*), di langkah Komponen (*Compounds*) pada wisaya Simulasi Baru (*New Simulation*), dan **Pengaturan \> Pengaturan Umum \> Komponen** (*Settings \> General Settings \> Compounds*) pada simulasi yang sudah dimuat.

Ketikkan nama, nomor CAS, atau InChIKey pada kotak pencarian lalu pilih senyawa dari daftar hasil. Pengimpor kemudian:

1.  Mengumpulkan setiap rekaman ThermoML untuk senyawa yang dipilih dari cache LiteDB lokal, dari semua sumber, dan memilih rekaman terbaik per properti (mengutamakan pencocokan yang disediakan sumber, lalu jumlah titik data yang lebih banyak, lalu publikasi terbaru).

2.  Untuk properti yang hanya ada sebagai kumpulan titik (T, nilai), mencocokkan persamaan DIPPR-101 untuk tekanan uap jika titik yang tersedia cukup.

3.  Jika rekaman tidak membawa string SMILES (umum pada ThermoML), menentukannya dari PubChem menggunakan InChIKey, nomor CAS, atau nama senyawa.

4.  Memecah SMILES secara otomatis menjadi gugus Joback, UNIFAC, dan UNIFAC Termodifikasi (Dortmund).

5.  Mengisi kekosongan yang tersisa melalui rantai estimator: Joback untuk properti kritis, titik didih/leleh, energetika pembentukan, panas peleburan, dan Cp gas ideal; Lee-Kesler untuk faktor asentrik; Rackett untuk densitas cairan. Tekanan uap, jika tidak tersedia atau tidak dicocokkan, akan kembali pada saat runtime ke korelasi Pvp Lee-Kesler bawaan DWSIM.

Nilai eksperimen dari ThermoML selalu diprioritaskan daripada nilai perkiraan. Kolom **Komentar** (*Comments*) pada senyawa yang dihasilkan diisi dengan blok asal-usul yang mencantumkan, untuk setiap properti, apakah nilainya berasal dari sumber (dengan kutipan DOI), pencocokan kurva lokal, atau estimator mana yang menghasilkannya. Hal ini memungkinkan Anda mengaudit asal setiap angka setelah senyawa ditambahkan ke simulasi Anda.

Paket luring diunduh secara otomatis dari mirror publik saat pengimpor pertama kali digunakan dan disimpan di bawah` %LOCALAPPDATA%/DWSIM/PureCompound` (atau padanan XDG di Linux/macOS). Pencarian berikutnya hanya mengakses basis data lokal.

#### Membuat Senyawa




![](images/screens64/Img_v43_031.png)



Jika semuanya sudah benar, Anda dapat menyimpan data senyawa ke berkas basis data XML. Buka Senyawa \> Ekspor Data ke Basis Data XML (*Compound \> Export Data to XML Database*). Basis data XML memiliki keunggulan karena dapat menangani banyak senyawa dalam satu berkas.

Anda juga dapat mengekspor senyawa Anda ke satu berkas JSON. Format berkas JSON sangat mudah diedit jika Anda memerlukannya:




![](images/screens64/Img_v43_032.png)



Anda juga dapat menyimpan data pembuat senyawa ke berkas jika Anda merasa perlu mengubahnya nanti, atau menggunakannya sebagai titik awal untuk senyawa lain (Berkas \> Simpan Sebagai):




![](images/screens64/Compcreator0016.png)



#### Menambahkan Senyawa ke Simulasi

##### Memuat Senyawa dari Basis Data XML

Untuk memuat senyawa Anda ke dalam simulasi, buka Pengaturan \> Pengaturan Umum \> Set Data Buatan Pengguna lalu klik Tambah Set Data Pengguna (*Add User Dataset*). Pilih berkas basis data XML Anda lalu klik Buka. Buat simulasi baru dan periksa apakah senyawa Anda ada dalam daftar (seharusnya yang terakhir):




![](images/screens64/Img_v43_034.png)



##### Memuat Senyawa dari berkas JSON

Anda dapat memuat senyawa dari file JSON secara langsung melalui menu Tambah dari sumber lain (*Add From Other Sources*) pada langkah Komponen (*Compounds*) wisaya Simulasi Baru (*New Simulation*) dan melalui Panel Pengaturan Simulasi (*Simulation Settings*).




![](images/screens64/Img_v43_001.png)



##### Catatan

Ketika Anda menambahkan senyawa ke simulasi, Anda dapat menggunakan Utilitas Properti Senyawa Murni untuk mengedit datanya, tetapi perubahan tersebut hanya berlaku untuk simulasi saat ini. Jika Anda memerlukan perubahan permanen, Anda harus menggunakan Utilitas Pembuat Senyawa untuk menyimpan senyawa Anda, atau mengedit berkas XML atau JSON secara langsung lalu memuatnya kembali.

Jika Anda memasukkan data densitas cairan berbentuk tabel untuk membuat kurva eksperimen, ingatlah untuk mengaktifkan opsi “Gunakan Data Densitas Cairan Eksperimen” pada jendela konfigurasi Paket Properti, jika tidak DWSIM akan menggunakan korelasi Rackett untuk estimasi densitas cairan.




![](images/screens64/Compcreator0020.png)



