# Regresi Data

![](images/screens64/Regression01.png)



Utilitas Regresi Data mendukung regresi data biner eksperimen untuk menentukan parameter interaksi bagi model-model berikut:

- PC-SAFT

- Peng-Robinson

- Peng-Robinson-Stryjek-Vera 2

- Soave-Redlich-Kwong

- UNIQUAC

- NRTL

- Lee-Kesler-Plöcker

Rentang default parameter Lee-Kesler-Plöcker adalah 0.5 sampai 4, yang mencakup hidrogen dan gas ringan dengan hidrokarbon berat; mulailah dari nilai yang ditampilkan editor parameter.

Set data berikut didukung:

- VLE Suhu dan fraksi mol (Txy)

- VLE Tekanan dan fraksi mol (Pxy)

- VLE Suhu, Tekanan, dan fraksi mol (TPxy)

- LLE Suhu dan fraksi mol (Txx)

- LLE Tekanan dan fraksi mol (Pxx)

- LLE Suhu, Tekanan, dan fraksi mol (TPxx)

Utilitas Regresi Data juga memiliki beberapa fitur tambahan yang berguna, seperti:

- Perhitungan nilai awal untuk biner menggunakan informasi struktur UNIFAC/MODFAC

- Perhitungan data eksperimen yang hilang menggunakan model/biner yang diketahui untuk menentukan parameter model lain

- Pemilihan metode optimasi

- Pemilihan Fungsi Objektif (Kuadrat Terkecil suhu/tekanan ditambah fraksi uap)

Utilitas Regresi Data juga mendukung pemuatan dan penyimpanan studi/kasus regresi untuk digunakan nanti. Saat ini, belum ada cara untuk mengekspor biner yang dihasilkan ke simulasi atau basis data, sehingga Anda harus melakukannya secara manual.

#### Regresi Data - Cara Penggunaan

Pada contoh ini, kita akan meregresi data eksperimen Txy untuk menentukan parameter interaksi UNIQUAC bagi biner 1-Propanol/Air.

###### Judul dan Deskripsi

Masukkan judul dan deskripsi untuk kasus regresi Anda.




![](images/screens64/Regression002.png)



###### Pemilihan Senyawa

Pilih senyawa 1-Propanol dan Air pada combo box yang sesuai.




![](images/screens64/Regression003.png)



###### Pemilihan Model (*Model Selection*)

Pilih UNIQUAC pada combobox Model Termo. Pada tabel di bawahnya, Anda dapat memasukkan perkiraan awal sendiri untuk biner, guna membantu optimizer menemukan nilai yang meminimalkan selisih antara nilai hasil perhitungan dan nilai eksperimen. Anda juga dapat menggunakan informasi struktur UNIFAC untuk memperkirakan nilai awal melalui model UNIFAC dan/atau UNIFAC Termodifikasi.

Jika ***Gunakan Model Fasa Uap Ideal*** dicentang, DWSIM akan menghitung fugasitas fasa uap menggunakan model ideal ( $\phi=1$ ), jika tidak, DWSIM akan menghitungnya menggunakan EOS Peng-Robinson.




![](images/screens64/Regression004.png)



###### Masukan Data Eksperimen (*Experimental Data*)

Pada bagian “Data Eksperimen”, pilih jenis data Anda (Txy), serta satuan untuk Suhu dan Tekanan. x1, x2, dan y1 akan selalu dalam fraksi mol.

Masukkan data eksperimen Anda pada tabel di bawah. Jika Anda memilih jenis data Txy, tekanan hanya perlu diisi pada sel pertama kolom yang sesuai. Hal yang sama berlaku untuk data Pxy, Anda akan memasukkan semua tekanan dan suhu hanya perlu diisi pada sel pertama.




![](images/screens64/Regression005.png)



###### Mengosongkan sel dan baris

DWSIM hanya akan menerima baris terakhir sebagai baris kosong. Jika Anda ingin menghapus data dari tabel, tekan tombol “Del” setelah memilih sel yang ingin Anda kosongkan. Untuk menghapus satu baris penuh, pilih semua sel pada baris tersebut lalu tekan “Shift+Del”.

###### Menghitung data yang hilang

DWSIM dapat “melengkapi” set data eksperimen Anda dengan menggunakan model yang parameter interaksinya diketahui. Misalnya, Anda ingin menambahkan beberapa pasang data tetapi hanya memiliki informasi fraksi mol fasa cair dan tekanan. Dalam kasus ini, Anda dapat menggunakan DWSIM untuk memperkirakan fraksi mol fasa uap dan suhu yang hilang.




![](images/screens64/Regression009.png)



Untuk memperkirakan data yang hilang, cukup pilih sel yang sesuai lalu klik dengan tombol kanan mouse, kemudian pilih model yang ingin Anda gunakan untuk menghitung nilainya. DWSIM kemudian akan mengisi sel yang dipilih dengan data hasil perhitungan.




![](images/screens64/Regression008.png)



###### Regresi data

Pada bagian “Parameter Regresi” (*Regression Parameters*), pilih metode optimasi dari combobox “Metode” (*Method*) dan Fungsi Objektif (*Objective Function*) dari combobox yang sesuai. Saat ini, hanya fungsi objektif Kuadrat Terkecil yang tersedia. Di sini, Anda akan mendapatkan opsi berikut:

- Kuadrat Terkecil (min T/P): meminimalkan selisih antara tekanan/suhu hasil perhitungan dan eksperimen SAJA

- Kuadrat Terkecil (min y): meminimalkan selisih antara fraksi mol fasa uap hasil perhitungan dan eksperimen SAJA

- Kuadrat Terkecil (min T/P+y): meminimalkan selisih antara tekanan/suhu hasil perhitungan dan eksperimen ditambah fraksi mol fasa uap

  


![](images/screens64/Regression006.png)



Sekarang klik “Jalankan Regresi” (*Run Regression*). DWSIM kemudian akan menjalankan optimizer untuk mencari nilai optimum bagi biner menggunakan data yang Anda berikan. DWSIM akan memberi tahu Anda ketika selesai, dan setelah itu Anda dapat menyimpan kasus regresi untuk digunakan nanti.

PENTING: parameter interaksi hasil perhitungan tidak disalin ke basis data BIP, nilainya hanya “ditampilkan” pada kotak teks hasil. Anda harus memasukkannya secara manual pada simulasi Anda.




![](images/screens64/Regression009.png)



Berkas Regresi Data DWSIM memiliki ekstensi berkas “.dwrsd”.




![](images/screens64/Regression010.png)



#### Mencari Data Kesetimbangan Fasa Biner

Utilitas Regresi Data menyertakan pencarian bawaan untuk set data eksperimen kesetimbangan fasa biner, yang didukung oleh cache luring data campuran NIST ThermoML. Buka dari jendela Regresi Data melalui **Cari Daring \> Cari Arsip ThermoML**.

Anda dapat melakukan kueri berdasarkan satu atau dua pengenal senyawa (nama, nomor CAS, atau InChIKey), dan secara opsional menyaring berdasarkan jenis data (VLE / LLE / SLE), metode pengukuran (sel statis, ebuliometer, GC headspace, DSC, dan lainnya) serta rentang suhu atau tekanan. Hasil diurutkan berdasarkan jumlah titik eksperimen sehingga set data yang paling informatif muncul lebih dahulu.

Setiap hasil menampilkan pasangan komponen, jenis kesetimbangan fasa, jumlah titik, rentang T/P, metode pengukuran, dan kutipan bibliografi lengkap yang diperkaya Crossref (penulis, jurnal, tahun, DOI). Mengeklik ganda sebuah hasil memuat seluruh set titik eksperimen langsung ke kisi regresi: suhu, tekanan, fraksi mol fasa cair (x) dan, untuk set data VLE, fraksi mol fasa uap (y). Kisi tersebut kemudian siap untuk pencocokan parameter dengan model termodinamika apa pun yang didukung (PC-SAFT, Peng-Robinson, PRSV2, SRK, UNIQUAC, NRTL, Lee-Kesler-Plöcker).

Seperti pada pengimpor senyawa murni, arsip LiteDB yang mendasarinya di-cache secara lokal di bawah` %LOCALAPPDATA%/DWSIM/PhaseEquilibrium` dan diunduh pada penggunaan pertama. Setelah itu, pencarian sepenuhnya dilakukan secara luring.

