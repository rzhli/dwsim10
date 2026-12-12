# Kembaran Digital

Kembaran digital adalah model dinamis yang berjalan berdampingan dengan pabrik yang digambarkannya. **Kembaran Digital** (*Digital Twin*) DWSIM (DWSIM Patreon, level 3, pada antarmuka Classic dan lintas platform) menghubungkan flowsheet dinamis dengan pabrik yang sedang berjalan melalui OPC UA. Model membaca apa yang dibaca pabrik, selaras dengan jam pabrik, dan menghitung apa yang seharusnya dilakukan pabrik. Jika keduanya sesuai, model memberi tahu Anda hal-hal yang tidak dapat diukur oleh pabrik; jika keduanya menyimpang, penyimpangan itu memberi tahu Anda bahwa ada yang berubah pada peralatan. Jendelanya dibuka dari **Kembaran Digital \> Koneksi Pabrik dan Tag** (*Digital Twin \> Plant Connection and Tags*) di jendela flowsheet.

Kembaran ini membutuhkan flowsheet yang diselesaikan dalam mode dinamis, dengan integrator dan jadwal. Semua yang diketahuinya (koneksi, peta tag, parameter, prakiraan, pengaturan rekonsiliasi dan optimasi, aturan penulisan balik, serta pengaturan layanan) disimpan di file flowsheet. Kata sandi disimpan terpisah, di penyimpanan terlindungi milik pengguna, sehingga rekan yang membuka file akan mendapatkan kembaran tanpa kata sandinya. Situs Tutorials memiliki kursus delapan halaman tentang kembaran ini, lengkap dengan contoh aftercooler dan sebuah pabrik virtual.

Jendela ini memiliki panel **Data pabrik** (*Plant data*) di sebelah kiri, dengan **Terapkan** (*Apply*), **Kembalikan** (*Revert*), **Ekspor...** (*Export...*) dan **Impor...** (*Import...*) di bagian bawahnya, dan tab di sebelah kanan. Tombol panah di sebelah kiri judul tab menyembunyikan panel agar tab memakai seluruh jendela, dan tombol yang sama menampilkan panel kembali.

#### Koneksi pabrik dan peta tag

**Pabrik virtual:** **Pabrik virtual...** (*Virtual plant...*) memulai DWSIM kedua dengan salinan simulasi yang tersimpan. Salinan itu berjalan sebagai sesi *Pelatihan Operator* (*Operator Training*), menyajikan tag-nya melalui OPC UA pada komputer yang sama, dan membuka **Stasiun Instruktur** (*Instructor Station*) miliknya, tempat Anda dapat mengubah setpoint dan menyuntikkan gangguan, seperti derau sensor, drift dan pembekuan, katup macet, serta hilangnya duty secara tersembunyi pada heater atau cooler. Kembaran ini mempercayai sertifikat server tersebut, memetakan tag, dan terhubung, sehingga seluruh kembaran dapat dicoba tanpa pabrik.

**Koneksi:** pada pabrik nyata, panel **Data pabrik** (*Plant data*) menerima URL server, keamanan (yang paling aman yang ditawarkan server, atau None hanya pada jaringan uji tertutup), nama pengguna dan kata sandi jika server memintanya, interval publikasi dan pengambilan sampel, serta waktu setelah tag yang diam dianggap basi. Kembaran berlangganan ke tag, menyimpan stempel waktu dan kualitas setiap nilai, dan menyambung kembali dengan sendirinya. Saat pertama kali bertemu dengan sebuah server, kembaran berhenti dan menampilkan **Percayai sertifikat server...** (*Trust server certificate...*) beserta subjek, thumbprint, dan masa berlaku sertifikat; seseorang memeriksa thumbprint tersebut kepada pemilik server sebelum menerimanya. Kembaran tidak pernah mempercayai sertifikat dengan sendirinya, kecuali sertifikat pabrik virtual yang dimulainya.

**Peta tag:** **Telusuri tag pabrik...** (*Browse plant tags...*) membuka ruang alamat server, dan **Petakan otomatis** (*Map automatically*) mencocokkan nama tag pabrik dengan objek dan titik model melalui pola nama seperti `{tag}.{point}`. Setiap tag memiliki peran. Sebuah masukan menggerakkan model: umpan, setpoint, keluaran pengendali, atau bukaan katup. Sebuah pengukuran juga dihitung oleh model, sehingga kedua nilai dibandingkan. Sebuah keluaran dihitung oleh model dan dipublikasikan: sensor lunak atau setpoint yang direkomendasikan. Setiap tag juga memiliki satuan pabriknya, skala dan offset, filter orde pertama, batas lonjakan (sampel yang melompat terlalu jauh dari nilai baik terakhir ditolak), waktu setelah nilai yang tidak berubah ditandai sebagai beku, nilai failsafe opsional, derau pengukuran (sigma), dan konstanta waktu untuk koreksi keadaan. Tabel selalu menampilkan satuan pabrik, dan menampilkan kolom dari skala sampai waktu koreksi hanya jika **Kolom lanjutan** (*Advanced columns*) di atas tabel dicentang.

**Kualitas data:** setiap tag berstatus Good, Held (sampel terakhir datang dengan status buruk), Spike, Frozen, Stale, atau Failsafe. Model mempertahankan nilai baik terakhir dari tag yang tidak baik. Kembaran tidak menyertakan tag beku dan basi dalam residual, dan menyesuaikan parameternya hanya pada data yang baik.




![Peta tag contoh aftercooler setelah pemetaan otomatis terhadap pabrik virtual.](images/screens_twin/tags.png)

*Peta tag contoh aftercooler setelah pemetaan otomatis terhadap pabrik virtual.*



#### Mengikuti pabrik

**Mulai mengikuti** (*Start following*) menjalankan model sebagai sesi Pelatihan Operator (*Operator Training*) yang jamnya dikaitkan dengan jam dinding: jika satu langkah memakan waktu lebih lama dari seharusnya, langkah berikutnya langsung dimulai, dan jika model tidak dapat mengejar, baris status menyebutkan seberapa jauh model tertinggal. Sebelum setiap langkah, kembaran menuliskan masukan pabrik ke dalam model. Dengan **Pengendali mengambil keluaran pabrik** (*Controllers take the plant’s output*), setiap pengendali yang keluarannya dipetakan berjalan secara manual selama kembaran mengikuti pabrik dan mengambil keluarannya dari pengendali pabrik, sehingga model melihat bukaan katup dan duty yang sama dengan pabrik. Dengan **Bejana dimulai pada level pabrik** (*Vessels start at the plant’s levels*), langkah pertama membangun ulang holdup setiap bejana yang levelnya berbeda dari level pabrik lebih dari 5 %. **Kecepatan model** (*Model speed*) tetap 1 untuk pabrik nyata.

Setelah setiap langkah, kembaran menghitung residual setiap tag terukur (nilai pabrik dikurangi nilai model), dalam satuan, sebagai persentase nilai pabrik, dan dalam sigma, serta RMS-nya. Tab **Nilai langsung** (*Live values*) mencantumkannya bersama kualitas dan stempel waktu setiap tag. Residual yang besar sejak awal biasanya berasal dari peta tag (masukan yang hilang, satuan yang salah); residual yang tumbuh perlahan berarti pabrik berubah; lonjakan pada satu tag saja biasanya berasal dari instrumen.




![Tab Nilai langsung ketika kembaran mengikuti pabrik virtual: residual tetap di bawah 0.1 %.](images/screens_twin/live.png)

*Tab Nilai langsung ketika kembaran mengikuti pabrik virtual: residual tetap di bawah 0.1 %.*



Pada jendela DWSIM 3D, setiap objek dengan tag terukur menampilkan label berisi nilai pabrik dan nilai model serta residualnya, dan halo dengan warna tag terburuknya: hijau di bawah 2 %, kuning ambar mulai 2 %, merah mulai 5 %, dan abu-abu jika datanya tidak baik. Klik pada sebuah objek membuka tren tag-nya, dengan pabrik, model, dan prakiraan terbaru. Kaca pengintip bejana, batang bukaan katup, rotor pompa, dan nyala pembakar pada heater berbahan bakar mengikuti pabrik, dan H menyembunyikan dan menampilkan semuanya.




![Kembaran pada jendela DWSIM 3D: nilai pabrik dan model pada peralatan.](images/screens_twin/following_3d.png)

*Kembaran pada jendela DWSIM 3D: nilai pabrik dan model pada peralatan.*



#### Kesehatan peralatan dan sensor lunak

**Koreksi keadaan:** holdup yang menyimpang dari pabrik akan tetap salah selamanya, karena model tidak mengetahui level pabrik. Untuk setiap tag terukur dengan waktu koreksi di atas nol, kembaran menarik keadaan model ke arah pengukuran sebelum setiap langkah: level bejana mengoreksi massa cairannya, tekanannya mengoreksi massa uapnya, dan suhunya mengoreksi energi holdup melalui flash pada suhu terukur. Pemetaan otomatis memberi 30 s pada level, tekanan, dan suhu setiap bejana.

**Parameter terlacak:** parameter terlacak adalah angka yang disesuaikan kembaran secara perlahan agar residual satu tag terukur menuju nol. Gain masukan mengalikan sebuah masukan sebelum sampai ke model (duty heater atau cooler, bukaan katup); sebuah properti dituliskan ke dalam objek model (UA penukar panas, Kv katup, efisiensi pompa). Setiap parameter memiliki arah, nilai nominal, rentang, konstanta waktu, dan waktu pabrik harus tenang sebelum parameter bergerak. Kembaran menggerakkannya hanya ketika pabrik tenang dan datanya baik, dan mengurangi separuh lajunya setiap kali residual berganti tanda, sehingga parameter menetap. Nilai sebagai persentase dari nominal adalah kesehatan peralatan tersebut.

Pada contoh aftercooler, sebuah parameter mengalikan keluaran TIC-101 (duty cooler) dan digerakkan oleh suhu keluaran E-101. Ketika 30 % duty cooler diambil di pabrik virtual, pengendali pabrik meminta lebih banyak duty dan menjaga keluaran tetap pada setpoint-nya, sehingga instrumen pabrik menunjukkan nilai normal. Model, yang menyalurkan seluruh duty yang lebih besar itu, berjalan lebih dingin, dan kembaran menurunkan efektivitas sampai menetap pada 0.70, yang tampak sebagai 70 % dari nominal berwarna merah pada cooler di jendela 3D.




![Efektivitas duty E-101 menetap pada 70 % dari nominal setelah hilangnya 30 % duty secara tersembunyi di pabrik virtual.](images/screens_twin/params.png)

*Efektivitas duty E-101 menetap pada 70 % dari nominal setelah hilangnya 30 % duty secara tersembunyi di pabrik virtual.*






![Kembaran ketika mempelajari hilangnya duty: tag cooler dan efektivitasnya berwarna merah.](images/screens_twin/health_3d.png)

*Kembaran ketika mempelajari hilangnya duty: tag cooler dan efektivitasnya berwarna merah.*



**Sensor lunak:** tag dengan peran keluaran adalah nilai yang dihitung model dan tidak diukur pabrik, seperti gas ke flare. Kembaran menampilkannya di tab Nilai langsung (*Live values*), menandainya sebagai nilai model di jendela 3D, dan mempublikasikannya pada server OPC UA miliknya sendiri.

#### Riwayat dan pemutaran ulang

Selama terhubung, kembaran merekam pabrik: nilai mentah dan kualitas setiap tag pabrik. Selama mengikuti pabrik, kembaran juga merekam nilai pabrik dan model setiap tag yang dipetakan serta nilai setiap parameter, setelah setiap langkah. Rekaman disimpan dalam satu file CSV terkompresi per jam, dengan indeks, di sebuah folder di bawah data aplikasi lokal pengguna atau di folder pilihan Anda sendiri, dan file yang lebih lama dari masa retensi yang Anda atur dihapus. Tab **Riwayat** (*History*) menggambar periode mana pun, dengan pabrik dan model setiap tag dalam pita tersendiri, dan mengekspornya ke file CSV.




![Tab Riwayat: duty cooler naik bertahap, suhu keluaran model turun lalu pulih ketika efektivitas menetap pada 0.70.](images/screens_twin/history.png)

*Tab Riwayat: duty cooler naik bertahap, suhu keluaran model turun lalu pulih ketika efektivitas menetap pada 0.70.*



Kembaran juga dapat berjalan pada periode yang direkam seakan-akan pabrik sedang hidup, dari file CSV (satu kolom waktu dan satu kolom per tag), dari historian miliknya sendiri, atau dari riwayat server OPC UA (Historical Access), dengan kecepatan pemutaran ulang yang mengalikan kecepatan model. Pemutaran ulang tidak pernah direkam. Satu jam pabrik virtual yang direkam pada lima kali waktu nyata dan diputar ulang pada sepuluh kali waktu nyata mendekati proses langsung dalam 0.4 % RMS, baik dari historian maupun dari server.

#### Prakiraan dan what-if

Di antara dua langkah, kembaran menyimpan keadaan model dan menyerahkannya kepada DWSIM kedua tanpa jendela, yang mengembalikan pengendali ke mode pengendali pabrik dan berjalan sampai cakrawala secepat mungkin. Setengah jam pabrik contoh memakan waktu sekitar satu menit. Tab **Prakiraan** (*Forecast*) menjalankan prakiraan setiap beberapa menit (secara bawaan setiap 5 menit, 30 menit ke depan) atau sesuai permintaan, dan what-if menjalankan prakiraan yang sama dengan perubahan masukan pada waktu tertentu. Worker menerapkan batas alarm pabrik, dan baris status mencantumkan alarm yang diprediksinya beserta menit ke depannya. Setelah langkah setpoint, prakiraan 30 menit 5 sampai 20 kali lebih dekat dengan apa yang dilakukan pabrik virtual dibandingkan dengan mempertahankan nilai saat ini. Gain masukan terlacak pada keluaran pengendali tidak terbawa ke dalam prakiraan, karena pengendali dalam prakiraan menggerakkan keluaran itu sendiri; properti terlacak terbawa.




![Sebuah what-if: setpoint keluaran aftercooler berubah dari 45 menjadi 42 °C satu menit dari sekarang, dan kembaran tidak memprediksi alarm apa pun.](images/screens_twin/forecast.png)

*Sebuah what-if: setpoint keluaran aftercooler berubah dari 45 menjadi 42 °C satu menit dari sekarang, dan kembaran tidak memprediksi alarm apa pun.*



#### Menulis ke pabrik

Kembaran hanya menulis tag yang tercantum dalam aturannya. Setiap aturan memiliki nilai minimum dan maksimum (nilai di luar keduanya ditolak), laju maksimum (kembaran menaikkan atau menurunkan nilai secara bertahap menuju nilai tujuan menurut jam pabrik), dan deadband. Sebuah rekomendasi diketik di tab **Penulisan ke pabrik** (*Write-back*) sebagai tag dan nilai yang diikuti **Rekomendasikan** (*Recommend*), diambil dari what-if terbaru dengan **Rekomendasikan skenario what-if terakhir** (*Recommend the last what-if*), atau ditinggalkan oleh asisten AI. Pada mode penasihat, yang bawaan, seseorang memilih setiap rekomendasi dan menerapkannya dengan **Terapkan** (*Apply*) atau menolaknya dengan **Tolak** (*Turn down*). Mode siaga menerapkannya ketika sudah waktunya, sesuai aturan; mengaktifkan mode siaga membutuhkan kata sandi, yang hanya disimpan flowsheet sebagai hash dengan salt, dan keadaan siaga tidak pernah disimpan. **Hentikan penulisan** (*Stop writing*) menonaktifkan kembaran, mengakhiri setiap kenaikan atau penurunan bertahap, dan menolak yang sedang menunggu. Sebelum setiap penulisan, kembaran memeriksa bahwa ia terhubung ke sumber hidup, bahwa ia mengikuti pabrik, bahwa residual RMS dan porsi data baiknya berada dalam batas yang Anda atur, dan bahwa kualitas tag baik.

Tag heartbeat memberi tahu logika pabrik bahwa kembaran masih hidup: kembaran menulis penghitung ke tag itu setiap beberapa detik, dan watchdog pabrik bereaksi ketika penghitung berhenti. Server OPC UA dari sesi Pelatihan Operator (*Operator Training*), dan karena itu pabrik virtual, memiliki folder Watchdog untuk keperluan ini. Setiap penulisan, penolakan, penahanan, pengaktifan, dan penonaktifan masuk ke daftar Writes, ke log, dan ke jurnal sesi. Kembaran juga dapat mempublikasikan nilainya pada server OPC UA miliknya sendiri, dalam namespace `urn:dwsim:twin`: nilai pabrik dan model, residual, kualitas, dan prakiraan setiap tag, kesehatannya, parameternya, dan keadaan penulisan balik, agar dapat dibaca oleh DCS atau historian.




![Tab Penulisan ke pabrik: 47 °C diterapkan dengan kenaikan bertahap 6 °C/menit, dan 60 °C ditolak oleh aturan.](images/screens_twin/writeback.png)

*Tab Penulisan ke pabrik: 47 °C diterapkan dengan kenaikan bertahap 6 °C/menit, dan 60 °C ditolak oleh aturan.*



#### Rekonsiliasi data

Residual membandingkan setiap pengukuran dengan model satu tag demi satu tag, sehingga residual yang tumbuh tidak menjelaskan apakah pabrik yang berubah atau instrumennya. Rekonsiliasi data memandang semua pengukuran sekaligus. Ketika pabrik tunak, kembaran merata-ratakan masukan dan tag terukurnya selama jendela keadaan tunak dan menyerahkan rata-rata itu kepada DWSIM kedua tanpa jendela, tempat model berjalan pada keadaan tunak. Rekonsiliasi kemudian menyesuaikan beberapa nilai model agar model sesuai dengan pengukuran rata-rata, masing-masing diberi bobot menurut sigma-nya: parameter terlacak, tekanan umpan jika **Sesuaikan tekanan umpan** (*Adjust the feed pressures*) dicentang, dan properti objek yang tercantum di bawah **Masukan tambahan yang disesuaikan** (*Extra inputs to adjust*), masing-masing dalam rentangnya. Jika sebuah tag tidak memiliki sigma di peta tag, kembaran memakai sebarannya selama jendela, minimal 0.2 °C untuk suhu dan 1 % dari nilai untuk yang lain. Pada pabrik contoh, satu rekonsiliasi memakan waktu 5 sampai 10 detik, dan model yang mengikuti pabrik terus berjalan selama rekonsiliasi bekerja.

Kembaran terus memeriksa apakah pabrik tunak, selama jendela 10 menit terakhir waktu proses (jam pabrik dikalikan kecepatan model). Setiap tag terukur harus tetap dalam batas sebaran dan tidak boleh melayang: tag dengan sigma dibatasi 8 sigma untuk sebaran dan 3 sigma untuk drift, dan tag tanpa sigma dibatasi 2 % dan 1 % dari rata-ratanya. Level bejana juga tidak boleh memindahkan massa lebih dari 1 % cairan yang mengalir melalui bejana selama jendela. Hasilnya adalah baris kedua status koneksi, misalnya `Plant steady since 03:45 (31 tags over 10 min)`. Batas-batas ini disimpan bersama pengaturan kembaran, di bagian `SteadyState` dari file yang ditulis oleh **Ekspor...** (*Export...*) dan dibaca oleh **Impor...** (*Import...*).

Tab **Rekonsiliasi** (*Reconciliation*) menjalankan rekonsiliasi setiap beberapa menit selama pabrik tunak (**Rekonsiliasi setiap** (*Reconcile every*), secara bawaan 30 menit) atau sesuai permintaan (**Rekonsiliasi sekarang** (*Reconcile now*)), dengan solver yang dipilih di **Metode** (*Method*). **Tag terukur** (*Measured tags*) mencantumkan setiap pengukuran beserta rata-ratanya, sigma-nya, nilai terekonsiliasi, penyesuaian, dan residual ternormalisasi, yaitu penyesuaian dibagi simpangan bakunya sendiri. **Estimasi** (*Estimates*) mencantumkan apa yang disesuaikan oleh rekonsiliasi, dengan nilai awal, estimasi, dan sigma-nya. Jumlah kuadrat penyesuaian ternormalisasi dibandingkan dengan batas chi-kuadrat pada tingkat kepercayaan yang Anda atur (secara bawaan 95 %) untuk redundansi pengukuran. Jika jumlahnya di bawah batas, uji global lulus, dan pengukuran sesuai dengan model dalam sigma-nya. Jika di atas batas, setidaknya satu pengukuran salah atau model tidak menggambarkan sebagian proses, dan kembaran menandai tag dengan residual ternormalisasi terbesar sebagai tersangka, di tab ini dan di tab **Nilai langsung** (*Live values*). Rekonsiliasi tidak mengubah model yang mengikuti pabrik: **Gunakan estimasi di cermin** (*Use the estimates in the mirror*) menyalin estimasi parameter terlacak ke dalam kembaran, dalam rentangnya.

Pada pabrik virtual, bias sensor membuat TT-101, transmiter pengendali suhu aftercooler, membaca 3 °C terlalu tinggi. Karena TIC-101 menjaga TT-101 pada setpoint-nya sebesar 45 °C, gas meninggalkan aftercooler pada 42 °C sementara layar pabrik menunjukkan 45 °C. Rekonsiliasi gagal pada uji globalnya dengan jumlah 176.57 terhadap batas 18.31 untuk 10 derajat kebebasan, dan menyebut TT-101 sebagai tersangka, dengan residual ternormalisasi 13.2 dan suhu terekonsiliasi 42.56 °C. Setelah bias dihapus, uji lulus dengan nilai 1.59.




![Tab Rekonsiliasi dengan transmiter yang membaca 3 °C terlalu tinggi: uji global gagal dan TT-101 menjadi tersangka.](images/screens_twin/reconciliation.png)

*Tab Rekonsiliasi dengan transmiter yang membaca 3 °C terlalu tinggi: uji global gagal dan TT-101 menjadi tersangka.*



#### Optimasi waktu nyata

Segera setelah rekonsiliasi yang lulus uji global, DWSIM kedua mulai dari keadaan tunak terekonsiliasi dan menggerakkan tag keputusan ke nilai terbaik dari fungsi tujuan dalam batas kendala. Tab **Optimasi** (*Optimization*) mengatur hal ini. **Optimalkan setelah setiap rekonsiliasi** (*Optimize after each reconciliation*) menyalakannya, dan **Tujuan** (*Objective*) memilih apakah akan meminimalkan atau memaksimalkan. Setiap suku tujuan memiliki target, nama, satuan tempat nilainya dibaca, dan bobot. Target adalah tag pada peta, titik pabrik seperti `E-101.Duty`, atau id properti objek seperti `E-101.PROP_CL_3`. Tanpa **Ekspresi tujuan** (*Objective expression*), tujuan adalah jumlah berbobot dari suku-suku; dengan ekspresi, suku-suku masuk ke dalam ekspresi menurut namanya, dalam bahasa ekspresi blok Spec. Setiap kendala menjaga target di antara nilai minimum dan maksimum, dan **Jaga transmiter dalam batas alarmnya** (*Keep the transmitters within their alarm limits*) menambahkan batas alarm rendah dan tinggi setiap transmiter sebagai kendala.

Tag keputusan adalah tag dengan aturan di tab **Penulisan ke pabrik** (*Write-back*), dan nilai minimum serta maksimum aturan itu adalah rentang yang boleh dipakai optimizer. Untuk setpoint pengendali, optimizer menggerakkan apa yang dipegang pengendali dalam model (duty cooler untuk setpoint suhu aftercooler), dan sebuah kendala menjaga variabel terkendali dalam rentang aturan. Untuk masukan lainnya, seperti bukaan katup, optimizer menggerakkan masukan itu sendiri. **Tag keputusan pada titik optimum** (*Decision tags at the optimum*) memberikan nilai yang direkomendasikan untuk setiap tag keputusan, dan **Tujuan dan kendala** (*Objective and constraints*) memberikan setiap suku dan kendala pada titik terekonsiliasi dan pada titik optimum, dengan kendala yang menghentikan titik optimum ditandai berada pada batasnya.

Jika titik optimum memperbaiki tujuan paling sedikit sebesar persentase yang Anda atur (secara bawaan 0.5 %), kembaran menempatkannya di tab Penulisan ke pabrik sebagai rekomendasi dari `optimization of HH:mm`, dengan catatan yang menyebutkan keuntungannya; **Rekomendasikan titik optimum** (*Recommend the optimum*) melakukan hal yang sama secara manual. Titik optimum yang lebih baru menggantikan rekomendasi dari titik optimum lama yang masih menunggu. Rekomendasi mengikuti penulisan balik seperti rekomendasi lainnya: pada mode penasihat seseorang menerapkan setiap rekomendasi, dan kembaran menaikkan atau menurunkan pabrik secara bertahap menuju nilai itu dalam aturan. **Optimasi sekarang** (*Optimize now*) menjalankan rekonsiliasi dan optimasi setelahnya. Kembaran juga merekam titik optimum di historian, dalam kolom yang diawali `opt:`, dan kembaran yang berjalan sebagai layanan menuliskannya ke file statusnya.

Pada pabrik contoh, tujuannya adalah meminimalkan duty aftercooler, dengan suhu drum pada atau di bawah 48 °C dan setpoint suhu aftercooler sebagai tag keputusan, dalam aturan 40 sampai 55 °C. Optimizer menaikkan setpoint dari 45 menjadi 48.89 °C, dan duty turun dari 475.32 menjadi 451.35 kW, 5.04 % lebih rendah, dalam tiga iterasi dan sekitar 3 detik. Suhu drum, pada 48 °C, adalah kendala yang menghentikan setpoint. Ketika titik optimum semacam ini diterapkan pada pabrik virtual, duty pabrik menetap pada 443.67 kW dibandingkan dengan 444.77 kW yang diprediksi optimizer.




![Tab Optimasi: setpoint aftercooler naik dari 45 menjadi 48.89 °C, dan batas suhu drum menghentikannya.](images/screens_twin/optimization.png)

*Tab Optimasi: setpoint aftercooler naik dari 45 menjadi 48.89 °C, dan batas suhu drum menghentikannya.*



#### Berjalan sebagai layanan

Tab **Layanan** (*Service*) menyimpan launcher (file .cmd pada Windows, file .sh pada Linux dan macOS) yang menjalankan simulasi tersimpan sebagai kembaran tanpa jendela, di bawah supervisor yang memulainya lagi setiap kali berhenti, setelah jeda yang bertambah panjang jika kembaran terus gagal. Layanan terhubung, mengikuti pabrik, merekam, membuat prakiraan, dan menulis sesuai pengaturan simulasi. Foldernya berisi log bergulir, log supervisor, file status.json yang diperbarui layanan setiap lima detik, dan file berhenti: jika file bernama stop muncul di sana, layanan berhenti.

Layanan dapat menyajikan layar 3D hanya-baca untuk ruang kendali dan stasiun lapangan, masing-masing pada port sendiri dan dengan kata sandi sendiri. Tab ini mengelompokkan pengaturannya dalam tiga kotak: **Menjalankan layanan** (*Running the service*) (apakah layanan terhubung dan mengikuti pabrik segera setelah mulai, folder log, ukuran dan jumlah file log, serta jeda sebelum dimulai ulang), **Layar ruang kendali** (*Screens of the control room*) dan **Stasiun lapangan** (*Field station*). Masing-masing dari dua yang terakhir memiliki tombol **Kata sandi...** (*Password...*) sendiri, dan teks di samping tombol menyebutkan apakah kata sandi sudah diatur. Sebuah layar adalah jendela DWSIM 3D pada komputer lain, dimulai dengan `DWSIM3D.exe -- --view`: layar ini menampilkan pabrik yang diikuti kembaran, dengan label, halo, dan trennya, dan dapat melihat, memilih, membuka tren, dan terbang mengelilingi pabrik, tetapi tidak dapat mengubah apa pun. Tautan ke layar dan ke stasiun lapangan dapat dienkripsi dengan TLS, dengan sertifikat yang dibuat DWSIM sendiri; layar yang dimulai dengan `--tls-cert=link.crt` juga memeriksa sertifikat itu. DWSIM di meja kerja dapat menyajikan layar tanpa layanan, dari baris Layar pada panel Pengaturan jendela 3D.




![Tab Layanan.](images/screens_twin/service.png)

*Tab Layanan.*



#### Kembaran pada jendela 3D

DWSIM 3D (**CAD \> Desainer/Penampil 3D** (*CAD Tools \> 3D Designer/Viewer*)) menampilkan pabrik yang diikuti kembaran. Selain pengukur hidup, label dengan nilai pabrik dan model, serta halo, jendela ini menampilkan apa yang disimpulkan kembaran, mengirim operator lapangan ke tempat pembacaan diperlukan, bergerak mengikuti jam pabrik, dan menjaga pemeliharaan dan alarm tetap terlihat. Spanduk satu baris di bagian atas jendela menyebutkan sumber, jam pabrik, dan seberapa jauh model dari pabrik. Panah di ujung kanannya membuka baris-baris yang menyebutkan apa yang dilakukan kembaran, dengan rekonsiliasi dan titik optimum, dan berubah merah jika rekonsiliasi mencurigai sebuah transmiter.

**Diagnosis:** Ketika rekonsiliasi gagal pada uji globalnya, spanduk menyatakannya dengan warna merah dan menyebut tag tersangka, dan label serta halo tersangka berubah merah di pabrik. **Go to** membawa tampilan ke instrumen. Ketika rekonsiliasi lulus dan optimasi menemukan setpoint yang lebih baik, spanduk menyebutkan keuntungannya dan label setiap tag keputusan menunjukkan ke mana nilainya akan pergi (misalnya `TIC-101.SP 45.0 to 48.9 C at the optimum`). Label kendala yang menahan titik optimum menyatakan bahwa kendala itu **pada batasnya** (*at its limit*).

**Putaran lapangan:** Ketika rekonsiliasi mencurigai sebuah transmiter, kembaran mengusulkan satu putaran: papan klip pada bilah bawah berubah oranye, dan panelnya menyebutkan pengukur lokal mana yang harus dibaca, pada titik yang sama dengan tersangka, serta alasannya. **Tunjukkan** (*Show me*) membawa tampilan ke pengukur itu, tempat mercusuar berdiri, dan jalur putus-putus mengarah ke sana dari operator lapangan. Ketika operator menekan **Saya berangkat** (*I’m going*), kembaran menandai putaran itu sebagai sudah diambil; operator berjalan ke pengukur, membaca penunjuk, mengetik nilainya, dan menekan **Kirim** (*Send*). Jika pabrik tunak, kembaran langsung merekonsiliasi, dan pembacaan itu masuk ke dalam rekonsiliasi sebagai satu pengukuran tambahan dengan sigma pengukur lokal. Panel kemudian memberikan putusannya: pada pabrik contoh, dengan TT-101 membaca 3 °C terlalu tinggi, pembacaan lokal 42.6 °C sesuai dengan nilai terekonsiliasi 42.56 °C, dan kembaran menyatakan bahwa TT-101 membaca 2.4 °C terlalu tinggi dan harus dikalibrasi ulang atau diganti. Daftar **Field readings** di bawah tag terukur pada tab Rekonsiliasi, di kedua antarmuka, menampilkan setiap pembacaan, siapa yang mengambilnya, dan rekonsiliasi yang memakainya. Rekonsiliasi memakai suatu pembacaan selama 30 menit setelah diambil; waktu ini dan sigma-nya ada di bagian `Field` pada file pengaturan kembaran.




![Putaran dari kembaran pada jendela 3D, dengan putusan untuk TT-101.](images/screens_twin/twin3d_round.png)

*Putaran dari kembaran pada jendela 3D, dengan putusan untuk TT-101.*



**Bilah waktu:** Bilah waktu, di samping bilah bawah, menggerakkan tampilan mengikuti jam pabrik. Di sebelah kiri saat ini, label menampilkan nilai yang dimiliki pabrik dan model pada saat itu, dari memori cermin atau dari historian, dan spanduk menyebutkan saat mana yang ditampilkan. Di sebelah kanan, label menampilkan prakiraan terbaru sebagai bayangan: setiap nilai yang akan bergerak lebih dari 1 % digambar dengan warna ungu bersama nilai masa depannya dan nilai saat ini. **What-if** menampilkan akhir what-if terbaru dengan cara yang sama, dan **Optimum** menampilkan titik optimum dari optimasi terbaru, dengan kendala yang membatasinya. **Saat ini** (*Now*) kembali ke pabrik hidup.




![Prakiraan sebagai bayangan: suhu drum 20 menit ke depan.](images/screens_twin/twin3d_time_ahead.png)

*Prakiraan sebagai bayangan: suhu drum 20 menit ke depan.*



**Catatan pemeliharaan:** Untuk setiap parameter terlacak, kembaran menarik garis lurus melalui kesehatannya (persen dari nominal) selama beberapa hari terakhir di historian, dan menghitung kapan garis itu memotong batas pembersihan, secara bawaan 70 % dari nominal. Ketika batas sudah dekat, peralatan mendapat perintah kerja yang menggantung di atasnya di pabrik, dengan laju, tanggal, dan kurva kecil kesehatannya. **Catatan pemeliharaan** (*Maintenance notes*) di spanduk (**Work orders** jika ada) mencantumkan setiap parameter dengan perintah kerja di urutan pertama, dan satu klik terbang ke peralatan itu. Ketika historian belum menyimpan riwayat yang cukup, catatan menyatakannya. Kru pemeliharaan di jendela 3D mengambil perintah kerja dari kembaran sebelum pekerjaan acak.




![Perintah kerja dari kembaran pada aftercooler.](images/screens_twin/twin3d_maint.png)

*Perintah kerja dari kembaran pada aftercooler.*



**Alarm:** Ketika alarm sangat tinggi atau sangat rendah masuk, spanduk berkedip, alarm terbaru semacam itu tetap berada di spanduk, dan, dengan **Ikuti alarm HH/LL** (*Follow HH/LL alarms*) dicentang, tampilan terbang ke instrumen dan memilihnya. Opsi ini aktif secara bawaan pada layar hanya-baca ruang kendali dan nonaktif di jendela flowsheet. Alarm yang sudah aktif ketika jendela dibuka tidak menggerakkan tampilan.

**Flare hidup:** Ketika flowsheet memiliki jaringan pipa dengan Ujung Flare (*Flare Tip*), kembaran menggambar nyala ujung yang paling banyak membakar menurut hasil penyelesaian terakhir jaringan, dengan radiasinya, dan menggambarnya kembali ketika pelepasan panas berubah lebih dari 10 %, paling sering setiap 30 detik. Di bawah 0.5 MW, ujung hanya membakar gas purge dan jendela tidak menggambar nyala. Spanduk menyebutkan pelepasan panas dan target paling terpapar beserta radiasinya.




![Flare hidup dari jaringan flare contoh.](images/screens_twin/twin3d_flare.png)

*Flare hidup dari jaringan flare contoh.*



Layar ruang kendali dapat dimulai pada satu peralatan dengan `DWSIM3D.exe -- --view --focus=E-101`: tampilan membingkai objek itu segera setelah adegan tiba, yang cocok untuk layar di samping peralatan atau tautan dari perintah kerja.

#### Latihan dari riwayat pabrik

Selama model mengikuti pabrik, kembaran menyimpan salinan model setiap 15 menit waktu pabrik, di folder `snapshots` milik historian, selama 7 hari. **Latihan pelatihan...** (*Training exercise...*) pada tab Riwayat mengubah periode yang ditampilkan menjadi latihan *Pelatihan Operator* (*Operator Training*): kembaran mengambil salinan tepat sebelum periode, mengembalikan pengendali ke mode yang dimilikinya di pabrik, dan menambahkan skenario yang dimulai dari keadaan itu. Skenario memutar ulang masukan pabrik (umpan, katup, dan tag masukan lainnya) dan parameter terlacak seperti yang direkam, sehingga gangguan tersembunyi berkembang dalam latihan seperti di pabrik, dan alarm pada periode itu menjadi sasaran yang harus dihindari. Setpoint, mode, dan keluaran pengendali tetap berada pada peserta latihan: perubahan yang dilakukan operator di pabrik masuk ke respons yang diharapkan skenario, dan deskripsi, yang dibaca instruktur, menyebut gangguan tersembunyi itu. DWSIM kedua tanpa jendela membuat file tersebut, seperti pada prakiraan.

Jika periode dimulai sebelum salinan pertama, latihan dimulai pada salinan pertama. Pengaturan salinan ada di bagian `Training` pada file pengaturan kembaran (**Ekspor...** (*Export...*) dan **Impor...** (*Import...*) pada tab pertama): `SnapshotMinutes`, `RetentionDays`, dan `Enabled`.

Pada pabrik contoh, duty aftercooler turun menjadi 68 % dari nominal di pabrik virtual. Kembaran membuat latihan sepanjang 19 menit yang dimulai dari salinan yang diambil 2 menit sebelum gangguan, dan karena pabrik tidak masuk ke alarm mana pun pada periode itu, skenario tidak memiliki sasaran untuk dihindari. Ketika latihan berjalan tanpa ada yang menyentuh pengendali, suhunya mendekati rekaman pabrik dalam 3.2 % (RMS), dan aliran, level, serta tekanannya dalam 2.5 %.

#### Asisten AI dan kembaran

Asisten AI membaca kembaran ketika kembaran berjalan. Asisten mencantumkan residual terbesar dan kualitas data, menjelaskan kesehatan peralatan, membaca riwayat, menjalankan prakiraan dan what-if, merekonsiliasi data pabrik dan menyebut instrumen yang harus diperiksa jika uji global gagal, membaca titik optimum terbaru, membaca nilai pada suatu saat di masa lalu atau di masa prakiraan, mencantumkan catatan pemeliharaan, dan membuat latihan pelatihan dari sebagian riwayat. Jika aturan penulisan balik mengizinkan sebuah tag, asisten meninggalkan rekomendasi beserta alasannya agar diterapkan oleh seseorang, atau menempatkan titik optimum di tab Penulisan ke pabrik (*Write-back*). Asisten tidak pernah mempercayai sertifikat server, mengaktifkan penulisan balik, atau menerapkan penulisan.

