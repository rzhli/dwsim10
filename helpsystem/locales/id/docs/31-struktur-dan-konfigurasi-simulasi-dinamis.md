# Struktur dan Konfigurasi Simulasi Dinamis

#### Pengaturan Model Dinamis

Model dinamis di DWSIM dapat dikonfigurasi dengan memulai dari flowsheet yang telah diselesaikan dalam mode keadaan tunak. Selain itu, setiap Aliran Material (*Material Stream*) batas harus memiliki spesifikasi Tekanan atau Laju Alir. Dalam mode dinamis, Operasi Unit (*Unit Operation*) Katup yang dihubungkan ke aliran-aliran ini akan menentukan hubungan Tekanan-Laju Alir untuk sisa flowsheet ketika blok Operasi Unit lainnya diselesaikan pada setiap langkah waktu (Gambar [1](#fig:dyn1)).



<a id="fig:dyn1"></a>
![<span id="fig:dyn1" data-label="fig:dyn1"></span>Contoh flowsheet yang valid untuk mode dinamis. Kedua aliran batas dihubungkan ke katup. Aliran masukan memiliki spesifikasi Laju Alir sedangkan aliran keluaran memiliki spesifikasi Tekanan.](images/screens60/dyn1.png)

*Gambar 1: <span id="fig:dyn1" data-label="fig:dyn1"></span>Contoh flowsheet yang valid untuk mode dinamis. Kedua aliran batas dihubungkan ke katup. Aliran masukan memiliki spesifikasi Laju Alir sedangkan aliran keluaran memiliki spesifikasi Tekanan.*



#### Set Peristiwa (*Event Sets*)

Kejadian Dinamis adalah perubahan properti yang terjadi pada langkah waktu tertentu. Sekelompok Kejadian Dinamis disebut Set Peristiwa.

Kejadian perubahan properti dapat bertransisi dari keadaan sebelumnya secara ’tiba-tiba’ (perubahan langkah), secara linear, log-linear, log-linear terbalik, atau acak di antara dua keadaan (keadaan acuan dan keadaan yang didefinisikan oleh kejadian itu sendiri).

#### Matriks Sebab-Akibat (*Cause-and-Effect Matrices*)

Matriks Sebab-Akibat terdiri atas sekumpulan perubahan properti yang terjadi setelah alarm diaktifkan selama simulasi dinamis. Setiap aktivasi alarm memicu perubahan properti yang ditentukan oleh pengguna.

#### Integrator

Integrator adalah komponen yang bertanggung jawab menjalankan flowsheet secara berurutan dalam simulasi dinamis. Integrator dapat dikonfigurasi untuk berjalan selama durasi tertentu pada interval tetap, memicu solver neraca massa dan energi sesuai preferensi pengguna.

##### Variabel yang Dipantau (*Monitored Variables*)

Setiap Integrator dapat memiliki sekumpulan variabel yang dipantau, yaitu sekumpulan properti objek yang nilainya akan disimpan setelah setiap langkah integrasi. Nilai variabel yang dipantau dapat diekspor untuk divisualisasikan kemudian di Spreadsheet.

#### Jadwal (*Schedules*)

Jadwal adalah sekumpulan definisi yang, bersama-sama, dapat dianggap sebagai *studi kasus* dalam konteks simulasi dinamis. Sebuah Jadwal harus memiliki item berikut yang didefinisikan agar dapat berjalan:

- Integrator Terkait (*Associated Integrator*) (Wajib)

- Set Peristiwa (Opsional)

- Matriks Sebab-Akibat (Opsional)

- Keadaan Awal Diagram Alir (*Initial Flowsheet State*) (Opsional)

Sebuah Jadwal dapat dijalankan dari jendela **Kontrol Integrator** (*Integrator Controls*). Setelah menjalankan Jadwal, hasilnya (nilai variabel yang dipantau pada setiap langkah) dapat disalin ke spreadsheet baru.

