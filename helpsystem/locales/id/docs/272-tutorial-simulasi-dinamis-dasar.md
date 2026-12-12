# Tutorial Simulasi Dinamis Dasar

#### Pendahuluan

Pada tutorial ini, kita akan belajar melakukan simulasi dinamis sebuah tangki penyimpan air, dengan menambahkan Pengendali PID (*PID Controller*) agar ketinggian cairan di dalam tangki tetap berada di sekitar nilai yang diinginkan.

#### Model DWSIM (Antarmuka Klasik)

Buat dan konfigurasikan simulasi baru. Tambahkan Air sebagai satu-satunya senyawa dan gunakan paket properti Steam Tables (*Property Package*).

##### Membangun Model

1.  Bangun model Anda seperti pada gambar berikut:

    


![Model tangki air](images/screens60/dynmodel1.png)

*Model tangki air*



2.  Aktifkan **Mode Dinamis** (*Dynamic Mode*).

3.  Atur Tekanan aliran masukan menjadi 130000 Pa dan Laju Alir Massa (*Mass Flow*) menjadi 10 kg/s. Pada tab Kondisi Aliran (*Stream Conditions*), atur Dynamic P/F Spec menjadi Flow.

    


![Properti aliran masukan.](images/screens60/dynmodel2.png)

*Properti aliran masukan.*



4.  Atur Jenis Perhitungan (*Calculation Type*) V-01 menjadi Liquid Service Kv/Cv (Deprecated), Kv\[Cv\](max) (IEC 60534) menjadi 100 dengan Kv terpilih, biarkan kotak Use Opening (%) versus Kv\[Cv\]/Kv\[Cv\]max (%) relationship tidak dicentang, dan atur Valve Opening (%) menjadi 50. Laju alir masukan ditetapkan, sehingga V-01 hanya menentukan tekanan ms02. Jika kotak tersebut dicentang, katup melewatkan setengah dari Kv-nya dan keadaan tunak menempatkan ms02 di bawah tekanan atmosfer (0.78 bar).

5.  Atur Volume T-01 menjadi 2 m3 dan, pada panel Properti Mode Dinamis (*Dynamic Mode Properties*), Height menjadi 2 m. Biarkan Reset Content tidak dicentang: setiap kali tutorial ini dijalankan, simulasi dimulai dari keadaan tersimpan NewState1 yang diambil saat tangki kosong, sehingga tangki selalu mulai dalam keadaan kosong.

6.  Atur Jenis Perhitungan (*Calculation Type*) V-02 menjadi Liquid Service Kv/Cv (Deprecated), Kv\[Cv\](max) (IEC 60534) menjadi 400 dengan Kv terpilih, centang Use Opening (%) versus Kv\[Cv\]/Kv\[Cv\]max (%) relationship dengan Opening/Kv\[Cv\] rel. type Linear, lalu atur Valve Opening (%) menjadi 50.

7.  Atur Tekanan aliran keluaran menjadi 101325 Pa. Atur Dynamic P/F Spec-nya menjadi Pressure.

Dengan pengaturan di atas, laju alir air yang masuk ke tangki akan tetap sebesar 10 kg/s. Model dinamis untuk Tangki memperhitungkan kontribusi ketinggian cairan (tekanan statis) terhadap tekanan aliran keluaran tangki. Karena tekanan aliran keluaran V-02 ditetapkan, laju alir keluaran yang sebenarnya akan dihitung oleh katup dengan menggunakan bukaan saat itu dan tekanan aliran-aliran yang terhubung. Akibatnya, ketinggian cairan di dalam tangki akan berubah sesuai dengan selisih antara laju alir masukan dan keluaran.

##### Simulasi Dinamis

1.  Tambahkan Pengukur Level (*Level Gauge*) dan hubungkan dengan properti Liquid Level milik Tangki. Atur nilai maksimumnya menjadi 3 m.

2.  Klik Simpan Keadaan Saat Ini (*Store Current*) (grup Keadaan Diagram Alir (*Flowsheet States*) pada bilah alat diagram alir) dan simpan keadaan diagram alir saat ini sebagai **NewState1**.

3.  Buka **Manajer Dinamika** (*Dynamics Manager*) dan buat Integrator baru (Int1) dengan Langkah Integrasi (*Integration Step*) (ms) sebesar 5000 dan Durasi sebesar 10 menit. Tambahkan ketinggian cairan Tangki terlebih dahulu, lalu bukaan kedua katup, sebagai Variabel yang Dipantau (*Monitored Variables*) untuk integrator ini.

4.  Buat Jadwal (Sch1) baru, pilih Int1 sebagai Integrator Terkait (*Associated Integrator*), biarkan Gunakan Keadaan Saat Ini (*Use Current State*) tidak dicentang, lalu pilih NewState1 sebagai Keadaan Awal Diagram Alir (*Initial Flowsheet State*).

5.  Buka Panel Kontrol Integrator (*Integrator Controls*), pilih Sch1 pada kotak Jadwal, lalu klik Jalankan Jadwal (*Run Schedule*). Ketinggian cairan di tangki naik dengan cepat pada awalnya (0.23 m setelah 1 menit) dan stabil pada 0.33 meter setelah sekitar 7 menit, yaitu saat tinggi tekan cairan mendorong tepat 10 kg/s melalui V-02.

6.  Pada Panel Kontrol Integrator (*Integrator Controls*), klik tombol **Lihat Hasil** (*View Results*). Pada Lembar Kerja yang dibuat, pilih kolom A dan B (waktu dan ketinggian cairan), klik kanan, lalu pilih Buat Grafik XY 2D dari Pilihan (*Create 2D XY Chart from Selection*). Lihat grafik yang dihasilkan.

    


![Ketinggian cairan terhadap waktu.](images/screens60/dynmodel3.png)

*Ketinggian cairan terhadap waktu.*



##### Menambahkan Pengendali PID (*PID Controller*)

1.  Tambahkan Pengendali PID (*PID Controller*) ke diagram alir, lalu atur bukaan V-02 sebagai variabel yang dimanipulasi dan ketinggian cairan Tangki sebagai variabel yang dikendalikan. Set point harus sama dengan 1 (m). Atur Kp menjadi 100, Ki dan Kd menjadi 0 (pengendali baru dimulai dengan Kp 10, Ki 2 dan Kd 2), lalu centang Aksi Terbalik (*Reverse Acting*). Biarkan Rentang Variabel Termanipulasi (*Manipulated Variable Span*) pada tab Advanced tetap 0: pengendali kemudian menskalakan keluarannya dengan set point, sehingga dengan set point 1 m bukaan katup adalah 1 % ditambah Kp % per meter galat ketinggian (Kp 100 membuka V-02 sebesar 100 % per meter).

2.  Tambahkan Grafik baru ke diagram alir dan hubungkan dengan item History milik PID.

3.  Buka Panel Kontrol Integrator (*Integrator Controls*) dan jalankan Sch1 lagi. V-02 tetap tertutup selama tangki terisi, dan ketinggian cairan stabil di sekitar 1.25 meter setelah 3 menit, dengan V-02 terbuka sekitar 26 %. Dengan aksi proporsional saja, pengendali memerlukan galat yang menetap agar katup tetap terbuka: inilah offset pada pengendalian proporsional.

4.  Sekarang atur Ki pengendali menjadi 10 dan jalankan Sch1 lagi. Aksi integral menghilangkan offset: ketinggian cairan naik hingga sekitar 1.6 meter, berayun di sekitar set point sementara V-02 bergerak antara tertutup dan terbuka penuh, lalu mantap pada 1.0 meter setelah sekitar 8 menit, dengan V-02 terbuka sekitar 29 %.

    


![Ketinggian cairan terhadap waktu dengan pengendali aktif.](images/screens60/dynmodel4.png)

*Ketinggian cairan terhadap waktu dengan pengendali aktif.*



##### Penalaan Pengendali PID (*PID Controller Tuning*)

1.  Buka Alat Penalaan Pengendali PID (*PID Controller Tuning Tool*) (Penalaan Pengendali PID (*PID Controller Tuning*) pada menu Dinamika (*Dynamics*)), pilih Sch1 pada Jadwal, centang pengendali yang ditambahkan ke simulasi di bawah Pengendali (*Controllers*), biarkan Iterasi Maks (*Max Iterations*) tetap 30, lalu klik Mulai Penalaan (*Start Tuning*). Alat ini memulihkan keadaan awal jadwal dan menjalankan jadwal satu kali untuk setiap iterasi, mencari Kp, Ki dan Kd dengan galat total terkecil, lalu menuliskan penguatan terbaik ke pengendali. Dimulai dari Kp 100, Ki 10 dan Kd 0, pencarian berakhir di dekat Kp 159, Ki 5.6 dan Kd 15.8, dan galat total turun dari 21.4 menjadi 15.5. Pencarian ini tidak memiliki bagian acak: penguatan awal yang sama memberikan hasil yang sama, dan penguatan awal yang lain memberikan hasil yang berbeda namun serupa.

    


![Alat Penalaan Pengendali PID (<em>PID Controller Tuning Tool</em>).](images/screens60/dynmodel5.png)

*Alat Penalaan Pengendali PID (<em>PID Controller Tuning Tool</em>).*



2.  Buka Panel Kontrol Integrator (*Integrator Controls*) dan jalankan simulasi dinamis. Ketinggian cairan mencapai puncak di dekat 1.5 meter sekitar 2.5 menit setelah proses dimulai dan stabil pada 1 meter setelah 4 sampai 5 menit. Perhatikan bahwa overshoot pada ketinggian cairan masih sangat besar, bahkan setelah penalaan PID. Penyebabnya adalah suku integral: dengan batas keluaran bawaan (-1000 dan 1000), pengendali tidak pernah melihat V-02 jenuh, sehingga selama tangki terisi integral turun hingga batas Pelindung Wind-Up (*Wind-Up Guard*) dan menjaga V-02 tetap tertutup sampai ketinggian jauh di atas set point. Mungkin Anda dapat mencoba menalanya lagi dengan nilai awal Kp, Ki dan Kd yang berbeda dan/atau menambah jumlah proses optimizer. Mengatur Min. Ouput (Absolute) dan Max Output (Absolute) menjadi 0 dan 100, yaitu rentang bukaan katup, menghentikan wind-up: dengan penguatan hasil penalaan yang sama, ketinggian kemudian mencapai puncak sekitar 1.14 meter dan mantap setelah 3 menit.

    


![Ketinggian cairan terhadap waktu dengan pengendali aktif.](images/screens60/dynmodel6.png)

*Ketinggian cairan terhadap waktu dengan pengendali aktif.*



#### Mode Waktu Nyata

1.  Ubah diagram alir ke **Mode Panel Kontrol** (*Control Panel Mode*). Diagram alir akan menjadi gelap dan hanya dapat dibaca, yaitu Anda tidak dapat menyeret dan/atau menambahkan objek baru.

2.  Jalankan simulasi dinamis dalam mode waktu nyata dengan mengklik tombol Real-Time (jam) pada Panel Kontrol Integrator (*Integrator Controls*). Proses waktu nyata dimulai dari keadaan awal jadwal, sehingga tangki terisi lagi dari kosong, dan maju satu detik waktu proses untuk setiap detik.

3.  Setelah beberapa saat, klik Pengendali PID (*PID Controller*) dan atur nilai SP menjadi 1.7 (m). Perhatikan bagaimana sistem bereaksi terhadap perubahan ini: V-02 menutup, ketinggian melampaui hingga sekitar 2.1 meter, di atas tinggi tangki yang 2 m (tangki menuliskan peringatan ke log, karena model ini tidak memiliki luapan), lalu mantap pada 1.7 meter sekitar 3 menit setelah perubahan, dengan V-02 terbuka sekitar 22 %.

    


![Mode Panel Kontrol (<em>Control Panel</em>) dengan perubahan pada parameter PID.](images/screens60/dynmodel7.png)

*Mode Panel Kontrol (<em>Control Panel</em>) dengan perubahan pada parameter PID.*



4.  Ingat bahwa, setelah setiap proses integrator, Anda dapat mengklik **Lihat Hasil** (*View Results*) dan memeriksa nilai variabel yang dipantau pada proses tersebut.

