# Add-In Excel untuk Perhitungan Termodinamika

#### Pendahuluan

Add-In Excel DWSIM mengekspos beberapa rutin perhitungan properti termodinamika internal ke Microsoft Excel, termasuk:

- Properti Senyawa Tunggal (misalnya Titik Didih, Kapasitas Panas, Viskositas...)

- Properti Campuran Satu Fasa (misalnya Entalpi, Entropi, Massa Molar, Konduktivitas Termal, Viskositas...)

- Kalkulator Flash Pressure-Temperature, Pressure-Enthalpy, Pressure-Entropy, Pressure-VaporFraction dan Temperature-VaporFraction, dengan algoritma pilihan Anda

- Fungsi bantu lainnya

Fungsionalitas perhitungan properti dan kesetimbangan kini tersedia di Excel seperti fungsi add-in lainnya.

#### Instalasi

Add-In Excel merupakan bagian dari DWSIM Simulator untuk Desktop Windows - Anda harus menginstalnya terlebih dahulu.

Ingat lokasi tempat DWSIM diinstal, karena Anda akan menggunakan lokasi ini untuk menemukan berkas XLL Add-In.

Setelah menginstal DWSIM, buka Excel dan pergi ke File \> Options \> Add-Ins \> Manage (Excel Add-Ins) \> Go \> Browse. Informasi lebih lanjut: Add or remove add-ins in Excel

Cari **DWSIM.xll** di direktori instalasi DWSIM jika Anda menjalankan Excel versi 32-bit, atau cari **DWSIM_64.xll** jika Anda menjalankan versi 64-bit.

#### Penggunaan

Fungsi yang diekspos oleh add-in ini akan dikelompokkan dalam kategori bernama DWSIM:




![](images/screens64/Excel03.png)



Fungsi perhitungan properti dan kesetimbangan memerlukan parameter yang harus berupa satu atau lebih nilai yang dikembalikan oleh **GetPropPackList**, **GetCompoundList**, **GetPropList**, **GetCompoundPropList** dan **GetPhaseList**. Parameter ini sudah jelas dengan sendirinya dan akan mengembalikan nilai yang tercantum dalam satu kolom, sehingga Anda mungkin perlu memilih beberapa sel dalam satu kolom dan memanggil fungsi dengan Ctrl+Shift+Enter:




![](images/screens64/Excel04.png)



Misalnya, fungsi **PTFlash** memerlukan nama Paket Properti (*Property Package*) yang digunakan, nama senyawa dan fraksi molnya, temperatur dalam K, tekanan dalam Pa, dan Anda dapat memberikan parameter interaksi baru secara opsional yang akan menimpa parameter yang digunakan secara internal oleh DWSIM. Hasil perhitungan akan dikembalikan sebagai matriks (n+2) x (4), dengan n adalah jumlah senyawa. Baris pertama berisi nama fasa (Vapor, Liquid, Liquid2 dan Solid, dengan urutan ini), baris kedua berisi fraksi mol fasa, dan baris-baris lainnya berisi fraksi mol senyawa pada fasa yang bersangkutan:




![](images/screens64/Excel05.png)



Untuk fungsi perhitungan flash PH, PS, TVF dan PVF, satu baris tambahan dikembalikan yang berisi temperatur dalam K atau tekanan dalam Pa pada kolom pertama.

#### Menimpa Parameter Interaksi (*Interaction Parameters*)

Anda dapat langsung menimpa parameter interaksi yang digunakan oleh Paket Properti saat memanggil perhitungan dari Excel dengan memberikan matriks n x n yang berisi nilai-nilainya, dengan n adalah jumlah senyawa. Fitur ini bersifat opsional dan hanya boleh digunakan jika Anda tahu persis apa yang Anda lakukan.

Tabel berikut menunjukkan parameter interaksi yang dapat ditentukan pengguna untuk setiap Paket Properti:




![](images/screens64/excel1.png)



