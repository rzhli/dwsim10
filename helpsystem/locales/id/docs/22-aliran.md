# Aliran

#### Aliran Material

Aliran Material merepresentasikan aliran materi yang masuk, keluar, atau melewati antaroperasi unit pada diagram alir. Keadaan termodinamikanya ditentukan oleh perhitungan flash yang jenisnya dipilih dari opsi berikut:

- Suhu dan Tekanan

- Tekanan dan Entalpi

- Tekanan dan Entropi

- Tekanan dan Fraksi Uap

- Suhu dan Fraksi Uap

Spesifikasi flash yang dipilih menentukan dua variabel keadaan intensif yang harus diberikan; DWSIM menghitung properti termodinamika lainnya dari keduanya:

- Suhu: suhu aliran

- Tekanan: tekanan absolut aliran

- Entalpi: entalpi spesifik aliran

- Entropi: entropi spesifik aliran

- Fraksi Mol (Fasa Uap): fraksi mol fasa uap pada aliran

###### Komposisi

Komposisi aliran dapat ditentukan pada salah satu basis berikut: fraksi mol, fraksi massa, laju alir mol, laju alir massa, fraksi volumetrik cairan standar, molalitas, atau molaritas. Komposisi dan variabel keadaan aliran material hanya dapat diedit ketika aliran tidak memiliki koneksi hulu, yaitu ketika aliran berfungsi sebagai umpan diagram alir dan bukan sebagai keluaran operasi unit. Ketika aliran menerima propertinya dari operasi unit hulu, aliran menjadi hanya-baca: semua propertinya dihitung oleh blok hulu tersebut.

Ketika menentukan komposisi sebagai fraksi mol atau massa, nilainya harus berjumlah satu. DWSIM menormalkan masukan hanya setelah pengguna menekan tombol “Terapkan / Simpan Perubahan”.

Opsi masukan molaritas dan molalitas ditujukan untuk simulasi elektrolit. Untuk molaritas, jumlah zat terlarut dimasukkan dalam mol dan volume pelarut dalam liter; untuk molalitas, jumlah zat terlarut dimasukkan dalam mol dan massa pelarut dalam kilogram.

###### Laju Alir

Setidaknya satu spesifikasi laju alir (massa, molar, atau volumetrik) harus diberikan. Dua lainnya dihitung dari persamaan keadaan setelah suhu dan tekanan diketahui. Ketika komposisi diberikan sebagai laju alir mol atau massa komponen individual, laju alir total aliran dihitung sebagai jumlahnya. Ketika komposisi diberikan sebagai fraksi, laju alir total terpisah harus ditentukan pada tingkat aliran.

##### Metode Perhitungan

Setelah variabel keadaan, komposisi, dan laju alir yang diperlukan ditentukan, aliran material diselesaikan dengan urutan berikut:

1.  Perhitungan kesetimbangan fasa (flash) menentukan jumlah fasa dan distribusi setiap komponen di antara fasa-fasa tersebut.

2.  Properti termodinamika dan transpor setiap fasa (densitas, entalpi, viskositas, dan sebagainya) dievaluasi secara individual menggunakan paket properti yang dipilih.

3.  Properti campuran bulk dihitung sebagai rata-rata berbobot fraksi fasa dari properti masing-masing fasa.

Secara default, flash Suhu–Tekanan (TP) dilakukan, tetapi spesifikasi alternatif (misalnya Tekanan–Entalpi) dapat dipilih pada konfigurasi simulasi. Ketika aliran berada pada mode hanya-baca (yaitu, aliran merupakan keluaran operasi unit hulu), jenis flash ditentukan oleh parameter yang diberikan oleh operasi tersebut; pada sebagian besar kasus ini juga merupakan flash TP.

###### Menimpa Fasa Kesetimbangan

Anda dapat menimpa fasa kesetimbangan dengan mengatur properti **Paksa Fasa** (*Force Phase*) ke nilai yang diinginkan (*Definisi Global*, *Uap*, *Cair*, atau *Padat*). *Definisi Global* dipilih secara default dan membaca nilainya dari Pengaturan Diagram Alir. Pengaturan default untuk properti tingkat diagram alir adalah *Jangan Paksakan*.

Ketika properti ini diatur ke salah satu nama fasa (*Uap*, *Cair*, atau *Padat*), perhitungan kesetimbangan dilewati dan semua senyawa ditempatkan pada fasa yang dipilih dengan komposisi yang sama seperti campurannya.

##### Parameter keluaran

Item berikut dihitung:

- Distribusi komponen di antara fasa. Komposisi dapat ditampilkan sebagai fraksi mol atau massa melalui daftar tarik-turun Basis Komposisi (*Composition Basis*).

- Properti fasa: entalpi spesifik, entropi spesifik, berat molekul, densitas, laju alir volumetrik pada T dan P, fraksi mol dan massa fasa, faktor kompresibilitas, kapasitas panas tekanan konstan (Cp), Cp/Cv, konduktivitas termal, tegangan permukaan (hanya fasa cair), viskositas kinematik, viskositas dinamik.

- Properti campuran: entalpi spesifik, entropi spesifik, berat molekul, densitas, konduktivitas termal.

Jika pengaturan algoritma flash “Hitung titik gelembung dan titik embun pada kondisi aliran” diaktifkan, nilai ini juga ditampilkan pada bagian properti “Campuran”.

#### Aliran Energi

Aliran Energi merepresentasikan laju perpindahan energi (daya) yang masuk atau keluar dari batas simulasi. Aliran ini menyampaikan beban panas, kerja poros, atau daya listrik yang dikonsumsi atau dihasilkan oleh operasi unit. Karena DWSIM menyelesaikan neraca keadaan tunak, aliran energi ditentukan sebagai daya (energi per satuan waktu) dan bukan sebagai besaran energi total.

Nilai daya ditentukan langsung oleh pengguna (misalnya untuk menetapkan beban tetap pada pemanas) atau dihitung oleh operasi unit yang terhubung sebagai hasil neraca energinya.

###### Parameter Masukan

Energi: Energi per satuan waktu (daya) yang direpresentasikan oleh aliran;

###### Parameter Keluaran

Objek ini tidak memiliki parameter keluaran.

