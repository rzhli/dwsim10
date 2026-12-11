# Simulator Pelatihan Operator (OTS)

#### Apa itu OTS

Simulator proses menjawab pertanyaan *apa yang akan dilakukan pabrik?* Simulator pelatihan operator mengajukan pertanyaan yang berbeda: *apa yang akan dilakukan operator?* Simulator Pelatihan Operator (OTS) mengubah flowsheet DWSIM dinamis menjadi sarana pelatihan. Instruktur menjalankan pabrik pada kecepatan yang dipilih, membekukannya saat berbicara, menyuntikkan gangguan, dan menilai peserta pelatihan. Peserta menjalankan pabrik dari layar ruang kendali dengan faceplate, alarm, tren, dan interlock, dan tidak pernah melihat flowsheet. Simulator pelatihan semacam ini merupakan praktik standar di industri proses, dan alasan penggunaannya (start-up yang lebih aman, lebih sedikit trip, operator yang sudah pernah melihat situasi abnormal sebelum benar-benar terjadi) terdokumentasi dengan baik .

OTS merupakan bagian dari DWSIM Patreon, level 3 (Premium+), di kedua antarmuka: antarmuka Klasik di Windows dan antarmuka lintas platform di Windows, Linux, dan macOS. Setelah langganan aktif, menu **Pelatihan Operator** (*Operator Training*) muncul di bilah menu utama dengan lima entri: **Stasiun Instruktur** (*Instructor Station*), **Panel Operator** (*Operator Panel*), **Layar Operator** (*Operator Screens*), **Perancang Layar Operator** (*Operator Screens Designer*), dan **Stasiun Operator (Jarak Jauh)** (*Operator Station (Remote)*). Berkas, skenario, dan layar sama di kedua antarmuka, sehingga instruktur di satu antarmuka dapat menyerahkan kasus kepada peserta di antarmuka lainnya.

Sistem ini memiliki enam bagian, yang semuanya dibangun di atas flowsheet dinamis yang dijelaskan sebelumnya dalam bab ini:

- **Sesi pelatihan**, yang memegang jam: integrasi berkecepatan terkendali dengan faktor kecepatan, freeze dan langkah tunggal, snapshot dan backtracking, serta jurnal semua yang terjadi.

- **Stasiun Instruktur**, jendela tempat instruktur menjalankan sesi: skenario, malfungsi, snapshot, jurnal, dan skor.

- **Sisi operator**: Panel Operator yang dihasilkan dengan satu ubin per pengendali, katup, dan peralatan, serta Layar Operator yang dirancang menyerupai P&ID pabrik, keduanya dengan faceplate, spanduk alarm, dan tren.

- **Alarm dan interlock**: ringkasan alarm dengan pengakuan (acknowledgement), dan sistem keselamatan dengan logika trip, latching, bypass, reset, dan first-out.

- **Jalan keluar dari sesi**: server OPC UA untuk HMI eksternal dan bangku uji PLC, serta stasiun operator jarak jauh yang mencerminkan sesi pada PC lain.

- **Solver jaringan tekanan-laju alir** yang menyeimbangkan laju alir melalui katup yang dipasang seri dan di sekitar mixer, pada setiap langkah.

Skenario, layar operator, dan logika interlock disimpan di dalam berkas flowsheet (.dwxmz). Simpan flowsheet setelah mengedit salah satunya, dan rekan yang membuka berkas yang sama akan mendapatkan latihan, layar, dan trip yang sama.

Bagian-bagian di bawah ini mengikuti urutan penyiapan kursus: menyiapkan pabrik, mempelajari kendali instruktur, menambahkan gangguan, mengemasnya ke dalam skenario bernilai, membangun apa yang dilihat peserta, dan terakhir menjalankan sesi. Kursus praktik lengkap dengan pabrik contoh tersedia di situs Tutorial DWSIM, pada bagian Pelatihan Operator.

#### Menyiapkan model pabrik

Simulator pelatihan hanya sebaik pabrik yang ada di belakangnya. Dalam mode dinamis, dua jenis objek berbagi tugas: **holdup** (separator, tangki, pompa, pemanas, pendingin, penukar panas, reaktor) mengakumulasi massa dan energi serta menentukan tekanan aliran di sekitarnya; **katup** mengubah beda tekanan menjadi laju alir melalui persamaan Kv. Karena itu, aliran di antara holdup dan katup memiliki tekanan yang ditentukan oleh holdup dan laju alir yang ditentukan oleh katup. Aliran umpan dan produk yang tidak menyentuh apa pun di salah satu sisinya mempertahankan spesifikasi yang Anda berikan: tekanan tetap (header) atau laju alir tetap.

Sebelum flowsheet dapat digunakan oleh OTS, telusuri daftar ini satu kali:

1.  Selesaikan dahulu dalam keadaan tunak. Eksekusi dinamis memerlukan titik awal yang konsisten.

2.  Berikan volume dan tinggi pada setiap holdup (tab Dinamika pada editor objek). Bejana secara default bervolume nol, yang menghasilkan lonjakan tekanan seketika.

3.  Letakkan setiap katup kendali pada mode Kv (Kv umum, cair, gas, atau uap) dan masukkan Kv yang realistis; alat penentuan ukuran keadaan tunak pada katup memberikannya. Atur hubungan bukaan/Kv dan, jika Anda menginginkan aktuator yang realistis, konstanta waktu dan penundaan.

4.  Berikan pompa konduktansi aliran, volume, kecepatan terukur, dan kecepatan target agar trip dapat menghentikannya; tambahkan inersia dan torsi motor jika Anda menginginkan coast-down.

5.  Tetapkan spesifikasi aliran: Laju Alir pada umpan tetap, Tekanan di tempat lain.

6.  Tambahkan pengukur (analog, digital, atau level) untuk setiap variabel yang harus dilihat peserta, beserta batas alarm LL, L, H, dan HH-nya.

7.  Buat jadwal dengan integrator dan langkah (5 s adalah awal yang baik), jalankan selama beberapa menit waktu simulasi, dan simpan keadaan yang dihasilkan sebagai keadaan awal flowsheet pada jadwal. OTS memulihkan keadaan ini setiap kali sesi dimulai dari awal; tanpanya, setiap eksekusi dimulai dari tempat eksekusi sebelumnya berakhir.

8.  Simpan berkas.




![Pabrik contoh kursus tutorial dalam mode dinamis: separator gas-cair dengan lingkar tekanan, lingkar level, tiga katup Kv, dan lima pengukur.](images/screens_ots/01_01_flowsheet.png)

*Pabrik contoh kursus tutorial dalam mode dinamis: separator gas-cair dengan lingkar tekanan, lingkar level, tiga katup Kv, dan lima pengukur.*



#### Stasiun Instruktur (*Instructor Station*)

Stasiun Instruktur memegang sesi pelatihan. Buka dari menu Pelatihan Operator; jendela dapat dibiarkan terbuka di samping flowsheet, dan jendela peserta terpisah.




![Stasiun Instruktur: bilah alat, baris status, dan tab Skenario.](images/screens_ots/02_01_instructor.png)

*Stasiun Instruktur: bilah alat, baris status, dan tab Skenario.*



##### Bilah alat

|  |  |
|:---|:---|
| **Kontrol** | **Fungsinya** |
| **Start** | Memulai sesi baru: memulihkan keadaan awal jadwal, mengatur ulang alarm, tren, dan skor, lalu berjalan. Setelah Freeze, tombol yang sama melanjutkan sesi. |
| **Freeze** | Berhenti pada akhir langkah saat ini dan mempertahankan semuanya. Gunakan untuk menjelaskan sesuatu, mengambil snapshot, atau sebelum memulihkan snapshot. |
| **Step** | Menyelesaikan tepat satu langkah. Dari keadaan diam, tombol ini juga memulai sesi baru. |
| **Stop** | Mengakhiri sesi. Start berikutnya dimulai lagi dari keadaan awal. |
| **Kecepatan (x)** | Detik simulasi per detik jam dinding, dari 0.1 sampai 20. Dengan langkah 5 s, 1x berarti satu langkah setiap 5 s waktu Anda dan 10x satu langkah setiap 0.5 s. Dapat diubah saat berjalan. |
| **Jadwal** | Jadwal dinamika yang dijalankan sesi (integrator, keadaan awal, dan daftar kejadiannya). |
| **Flowsheet dalam mode panel kendali** | Mengalihkan jendela flowsheet ke mode panel kendali, tempat peserta dapat menyentuh pengendali dan katup pada gambar. Jendela operator yang dijelaskan di bawah lebih baik untuk peserta; kotak centang ini untuk demonstrasi singkat. |
| **Panel operator..., Interlock..., OPC UA..., Stasiun...** | Membuka panel operator, editor interlock, server OPC UA, dan jendela stasiun jarak jauh. |
| **Jaringan P-F** | Mengaktifkan (default) atau menonaktifkan solver jaringan tekanan-laju alir. |

##### Baris status

Selama sesi berjalan, baris status terbaca seperti *RUNNING, Time 00:02:35, Step 31, 180 ms/step, Overruns 0, Failed steps 0, Alarms 1, Network: no junctions*. Time adalah waktu simulasi sejak Start. Milidetik per langkah memberi tahu berapa lama langkah terakhir berlangsung pada jam dinding; sesi tidur selama sisa anggaran langkah, yaitu langkah dibagi faktor kecepatan. **Overruns** menghitung langkah yang berlangsung lebih lama dari anggarannya. Beberapa kali tidak berbahaya; jika terus-menerus, berarti faktor kecepatan lebih tinggi daripada yang dapat dipenuhi PC, sehingga turunkan faktor tersebut atau perbesar langkah integrasi di Manajer Dinamika (*Dynamics Manager*). **Failed steps** menghitung langkah yang tidak dapat diselesaikan solver.

##### Snapshot dan backtracking

Tab **Snapshot** menyimpan dan memulihkan seluruh keadaan pabrik. **Simpan snapshot** (*Save snapshot*) (dengan nama) hanya berfungsi saat sesi dibekukan. **Pulihkan** (*Restore*) mengembalikan pabrik ke snapshot dan membiarkan sesi tetap beku sehingga Anda dapat melanjutkan dari sana. **Mundur** (*Backtrack*) memutar mundur pabrik sejumlah detik simulasi menggunakan historian, yang memerlukan **Enable historian** di Manajer Dinamika. Snapshot adalah keadaan flowsheet tersimpan biasa, sehingga disimpan bersama berkas dan dapat berfungsi sebagai keadaan awal skenario.

Penggunaan backtrack yang baik: ketika peserta baru saja melakukan langkah yang salah, bekukan, mundur 60 detik, jelaskan, dan lanjutkan. Jurnal menyimpan kedua percobaan.

##### Jurnal

Tab **Jurnal** (*Journal*) mencantumkan semua yang terjadi beserta waktu simulasi dan waktu jam dindingnya, dalam kategori yang dapat disaring: Sesi (dimulai, dihentikan, dilanjutkan, skenario dimuat, stasiun terhubung), Instruktur (freeze, langkah, snapshot, backtrack, malfungsi yang diaktifkan secara manual), Operator (set point diubah, pengendali ke manual, katup dibuka, pompa dihidupkan, alarm dikonfirmasi), Alarm (aktif atau hilang, beserta nilainya), Trip (interlock trip, direset, di-bypass, first-out), Malfungsi (disiapkan, diaktifkan, dihapus), dan Solver (langkah yang gagal beserta alasannya, catatan jaringan). **Ekspor CSV** (*Export CSV*) menulis seluruh daftar untuk debriefing.

Aksi operator dideteksi dengan dua cara. Semua yang dilakukan melalui jendela OTS dicatat di jurnal secara langsung dengan kalimat peserta, misalnya *PID-012 set point -\> 2.5 bar*. Perubahan yang dilakukan pada flowsheet dalam mode panel kendali ditangkap dengan membandingkan pengendali, katup, dan saklar di antara langkah.

##### Ketika sebuah langkah gagal

Penyelesaian dinamis sesekali gagal: flash tidak konvergen, bejana menjadi kosong. Integrator standar berhenti. Sesi OTS sebaliknya memulihkan keadaan sebelum langkah, menulis *Step failed to solve, plant held at the last good state* beserta alasannya di kategori Solver, menghitungnya di Failed steps, dan mencoba langkah berikutnya. Setelah sepuluh kegagalan berturut-turut, sesi membekukan dirinya sendiri dan menyebutkan alasannya, sehingga pabrik yang rusak tidak berjalan liar ketika Anda berbicara dengan peserta. Penyebab yang lazim adalah katup yang tertutup penuh pada umpan berlaju alir tetap atau holdup yang mengosong.

#### Malfungsi (*Malfunctions*)

Sesi pelatihan berkaitan dengan hal-hal yang salah. Instruktur menyuntikkan malfungsi ke pabrik yang sedang berjalan dari tab **Malfungsi**: katup yang macet, pompa yang trip, sensor yang berbohong. Pilih objek flowsheet (daftar malfungsi kemudian hanya menampilkan jenis yang berlaku padanya; dua gangguan seluruh pabrik muncul ketika tidak ada objek yang dipilih), tetapkan **tingkat keparahan** dari 0 sampai 1 dan **ramp** dalam detik simulasi tempat gangguan terbentuk (nol berarti perubahan langkah), lalu tekan **Aktifkan** (*Activate*). **Nonaktifkan** (*Deactivate*) menghapus gangguan dan pabrik pulih sejauh yang diizinkan fisika.

Malfungsi dapat diaktifkan saat berjalan atau saat dibekukan. Malfungsi diterapkan pada awal setiap langkah, sebelum pengendali bertindak, sehingga pengendali tidak dapat membatalkannya.




![Tab Malfungsi dengan malfungsi katup level yang macet aktif.](images/screens_ots/03_01_malfunctions_tab.png)

*Tab Malfungsi dengan malfungsi katup level yang macet aktif.*



|  |  |  |
|:---|:---|:---|
| **Malfungsi** | **Berlaku untuk** | **Yang terjadi** |
| Katup macet | Katup | Batang katup berhenti di tempatnya. Katup menolak apa yang ditulis pengendali, sehingga bukaan yang ditampilkan adalah bukaan yang sebenarnya. |
| Katup gagal tertutup, gagal terbuka | Katup | Batang bergerak ke 0 % atau 100 % sepanjang ramp dan mengabaikan pengendali selama itu. |
| Katup bocor (passing) | Katup | Katup tidak lagi menutup rapat: bukaan tidak dapat turun di bawah tingkat keparahan dikali 100 %. |
| Pompa trip | Pompa | Kecepatan target menjadi nol dan pompa berhenti perlahan sesuai laju yang diizinkan inersianya; kenaikan tekanan mengikuti kuadrat kecepatan. Menghapus gangguan menghidupkan kembali motor. |
| Fouling penukar panas | Penukar panas | Tahanan fouling bertambah dengan laju yang sebanding dengan tingkat keparahan. |
| Kehilangan utilitas | Pemanas, pendingin pada mode beban tetap | Beban turun menjadi (1 - tingkat keparahan) dari semula, sepanjang ramp. |
| Sensor beku, drift, bias, skala penuh, nol | Transmiter | Pembacaan berhenti diperbarui, menyimpang, bergeser, atau terkunci di puncak atau dasar rentang. |
| Kegagalan daya | Seluruh pabrik | Setiap pompa trip dan setiap pemanas serta pendingin kehilangan bebannya. |
| Kegagalan udara instrumen | Seluruh pabrik | Setiap katup kendali bergerak ke posisi gagalnya (tertutup kecuali tercantum sebagai gagal-terbuka). |

#### Blok Transmiter (*Transmitter*)

Pengendali dan pengukur di DWSIM membaca nilai proses yang sebenarnya. Instrumen nyata memiliki lag, penundaan, menambah derau, dan dapat gagal. **Transmiter** adalah operasi unit yang ditambahkan OTS ke palet objek (tag-nya diawali XT-): berada di antara variabel proses dan pihak yang membacanya. Pada editornya, **Variabel proses dan alarm...** (*Process value and alarms*) membuka editor yang sama dengan editor pengukur, tempat Anda memilih objek dan properti yang diukur, satuan, dan batas alarm. **Rentang** (rendah dan tinggi, dalam satuan tampilan), **konstanta waktu** orde pertama, **waktu mati**, dan simpangan baku **derau** melengkapi instrumen. Selama sesi berjalan, editor menampilkan nilai sebenarnya dan nilai terukur berdampingan.




![Editor Transmiter.](images/screens_ots/03_02_transmitter.png)

*Editor Transmiter.*



Agar pengendali membaca instrumen, buka pengendali dan ubah variabel terkendalinya ke Monitored Value milik transmiter. Sejak saat itu setiap malfungsi sensor menjadi pelajaran. Dengan transmiter tekanan yang beku, pengendali mengira tidak ada yang berubah, tekanan sebenarnya menyimpang, dan pengukur yang masih membaca nilai sebenarnya tidak cocok dengan faceplate; peserta harus menyadari ketidaksesuaian itu dan beralih ke manual. Dengan transmiter yang drift, pengendali perlahan menggerakkan tekanan sebenarnya menjauh dari set point sementara tampilannya sendiri terlihat sempurna. Alarm transmiter dihitung pada nilai terukur, seperti DCS sungguhan.

#### Skenario, sasaran, dan penilaian

**Skenario** (*Scenarios*) adalah latihan yang disimpan: dari mana pabrik dimulai, seberapa cepat jam berjalan, gangguan apa yang masuk dan kapan, serta apa yang harus dicapai peserta agar lulus. Skenario berada di dalam berkas flowsheet, sehingga latihan yang sama dapat dijalankan oleh instruktur mana pun yang memiliki berkas. Tab **Skenario** mencantumkannya; **Baru** (*New*) menambahkan satu, **Simpan semua** (*Save all*) menuliskannya ke flowsheet, dan **Muat** (*Load*) menjadikan skenario terpilih sebagai skenario aktif, memulihkan keadaan awalnya, menyiapkan gangguannya, dan mengatur ulang sasarannya.

Skenario memiliki nama dan deskripsi, jadwal, keadaan awal (keadaan flowsheet tersimpan apa pun, termasuk snapshot), faktor kecepatan awal, daftar **malfungsi terjadwal** (malfungsi, target, tingkat keparahan, ramp, dan waktu simulasi saat malfungsi aktif setelah Start), dan daftar **sasaran**.

Setiap sasaran memiliki jenis, kondisi (tag target, properti, operator pembanding, dan nilai; atau tingkat alarm pada pengukur; atau nama interlock), poin kelulusan, dan, untuk dua jenis, penalti. Tenggat dan waktu tahan adalah detik simulasi setelah Start; nilai dinyatakan dalam satuan tampilan flowsheet.

|  |  |  |
|:---|:---|:---|
| **Jenis** | **Lulus ketika** | **Penilaian** |
| **Reach** | Kondisi menjadi benar sebelum tenggat dan tetap benar selama waktu tahan. | Poin penuh jika berhasil; nol jika tenggat terlewati. |
| **Avoid** | Kondisi tidak pernah menjadi benar. | Setiap kejadian dikenai penalti; dengan penalti nol, satu kejadian membuat sasaran gagal. |
| **KeepInRange** | Properti tetap berada di antara Min dan Maks setidaknya selama fraksi latihan yang disyaratkan (90 % secara default). | Setiap detik di luar rentang dikenai penalti; fraksi menentukan lulus atau gagal. |
| **OperatorAction** | Peserta melakukan sesuatu yang teks jurnalnya memuat teks aksi, sebelum tenggat. | Poin penuh jika berhasil. |

Teks yang dicari oleh sasaran OperatorAction adalah teks yang dicatat jurnal. Lakukan aksi itu sekali pada panel operator, baca barisnya di tab Jurnal, dan salin bagian yang mengidentifikasinya: *PID-012 set point* cocok dengan setiap perubahan set point pada pengendali tersebut; *PID-012 mode -\> MANUAL* cocok dengan peralihan ke manual. Penalti tidak pernah membuat sasaran berada di bawah nol.

Selama latihan berjalan, tab **Latihan** (*Exercise*) menampilkan setiap sasaran dengan statusnya (Pending, Passed, Failed), poin sejauh ini, dan rincian seperti *outside for 42 s* atau *met at 00:03:10*. **Akhiri latihan dan beri nilai** (*End exercise and score*) membekukan sesi dan memutuskan sasaran yang masih tertunda berdasarkan apa yang telah terjadi: Reach yang belum terjadi gagal, Avoid yang tidak pernah terpicu lulus. **Laporan...** (*Report*) membuka laporan latihan, dokumen Markdown dengan skor, hasil setiap sasaran, jumlah (aksi operator, alarm yang muncul, trip interlock, gangguan yang disuntikkan, langkah yang gagal), dan lini masa lengkap, siap disimpan dan diserahkan kepada peserta.




![Tab Latihan selama sebuah skenario.](images/screens_ots/04_02_exercise_tab.png)

*Tab Latihan selama sebuah skenario.*



Beberapa aturan membuat skenario yang baik. Awalnya satu gangguan per skenario; gabungkan gangguan hanya setelah peserta menangani masing-masing secara terpisah. Beri peserta semenit yang tenang sebelum gangguan pertama. Gunakan ramp: perubahan langkah adalah teka-teki, ramp adalah pabrik. Nilai hal yang penting: Avoid pada alarm HH, KeepInRange pada spesifikasi produk, OperatorAction untuk langkah prosedur yang Anda ajarkan. Berikan tenggat yang longgar pada kali pertama dan perketat pada skenario berikutnya.

#### Panel Operator (*Operator Panel*) dan faceplate

Peserta tidak pernah perlu melihat flowsheet. **Panel Operator** adalah jendela ruang kendali yang dibangun otomatis dari pabrik: satu ubin per pengendali, katup, saklar, blok masukan, dan peralatan, ditambah spanduk alarm dan jam. Buka dari menu Pelatihan Operator (*Operator Training*) atau dengan **Panel operator...** pada Stasiun Instruktur (*Instructor Station*). Pada satu PC, letakkan pada monitor kedua; bagian tentang stasiun jarak jauh menjelaskan cara menjalankannya di PC peserta. Jam menampilkan waktu simulasi dan berubah menjadi kuning dengan FROZEN atau STOPPED ketika instruktur menahan pabrik.




![Panel Operator saat terjadi lonjakan tekanan, dengan satu trip di dalamnya.](images/screens_ots/05_01_operator_panel.png)

*Panel Operator saat terjadi lonjakan tekanan, dengan satu trip di dalamnya.*



Ubin pengendali menampilkan PV, SP (ketik nilai dan tekan Enter), OUT, keluaran manual (dapat diedit saat pengendali dalam manual), dan mode, dengan tombol untuk beralih antara AUTO dan MANUAL; peralihan ke manual bersifat bumpless. Ubin katup menampilkan bukaan (dengan *stuck* berwarna merah ketika malfungsi telah mengunci batang), laju alir melaluinya, dan entri Set untuk katup manual atau catatan bahwa pengendali menggerakkannya. Ubin Saklar dan Masukan bekerja seperti blok flowsheet. Ubin peralatan adalah nilai hanya-baca dengan satu atau dua aksi: pompa memiliki kecepatan target serta tombol Start/Stop, pemanas atau pendingin pada mode beban tetap memiliki entri Set duty, bejana menampilkan tekanan, temperatur, dan level, kolom menampilkan kondisi dan beban bagian atas dan bawahnya. Pengukur menampilkan nilai terpantau dalam satuannya sendiri, dengan tingkat alarm berwarna merah saat dalam alarm. Tata letaknya mengikuti rekomendasi lazim untuk HMI proses : abu-abu tenang, nilai proses dalam teks terang, warna dicadangkan untuk alarm.

Setiap entri, tombol, dan sakelar melewati sesi sebagai **aksi operator**: diterapkan pada awal langkah berikutnya dan ditulis ke jurnal dengan kalimat peserta, sehingga sasaran dapat mencocokkannya.

Pada layar operator yang dijelaskan berikutnya, mengklik simbol peralatan, gelembung instrumen, atau tombol yang dikonfigurasi untuk itu membuka **faceplate**: jendela kecil dengan ubin yang sama seperti yang akan ditampilkan panel untuk objek tersebut. Faceplate adalah cara lazim mengoperasikan dari layar bergaya P&ID, dengan panel dipertahankan untuk gambaran umum.




![Faceplate pengendali yang dibuka dari gelembung instrumennya pada layar operator.](images/screens_ots/05_02_faceplate.png)

*Faceplate pengendali yang dibuka dari gelembung instrumennya pada layar operator.*



#### Layar Operator (*Operator Screens*)

Panel dihasilkan secara otomatis; **Layar Operator** dirancang. Layar ini adalah halaman bergaya P&ID dengan simbol peralatan, pipa yang berubah warna menurut aliran, gelembung instrumen yang digambar menurut ISA-5.1 , nilai langsung, tombol, tren, dan bendera yang berpindah dari satu layar ke layar lain. Buka **Perancang Layar Operator** (*Operator Screens Designer*) dari menu Pelatihan Operator.




![Perancang Layar Operator dengan widget tren terpilih.](images/screens_ots/06_01_designer.png)

*Perancang Layar Operator dengan widget tren terpilih.*



Perancang memiliki daftar layar (salah satunya ditandai sebagai Home), palet widget, daftar objek flowsheet, kanvas (seret untuk memindahkan, gagang untuk mengubah ukuran, roda untuk zoom, tombol tengah untuk menggeser), dan kisi properti untuk widget terpilih. **Impor tata letak dari flowsheet** (*Import layout from flowsheet*) membangun layar pertama dari yang ada pada gambar: simbol peralatan untuk setiap operasi unit pada posisi flowsheet-nya, dan pipa untuk setiap aliran material, yang sudah terikat ke aliran dan diwarnai menurut fasa. Dari sana, hapus yang tidak diperlukan operator dan tambahkan yang ditampilkan ruang kendali. **Simpan layar** (*Save screens*) menyimpannya di berkas flowsheet.

|  |  |
|:---|:---|
| **Widget** | **Yang ditampilkan atau dilakukannya** |
| Simbol peralatan | Gambar flowsheet objek dengan hingga tiga nilai langsung di bawahnya; mengkliknya pada tampilan operator membuka faceplate-nya. |
| Kotak nilai | Satu properti dari satu objek, beserta satuannya. |
| Label teks, kotak | Teks statis; persegi panjang untuk mengelompokkan hal-hal. |
| Pipa | Polyline dengan kepala panah. Jika terikat ke aliran material, pipa diwarnai menurut fasa, temperatur, tekanan, fraksi uap, atau laju alir massa, dengan skala yang sama seperti yang digunakan flowsheet; aliran tanpa laju alir digambar redup, sehingga katup tertutup tampak sebagai garis mati. Gaya garis untuk jalur proses, sinyal listrik (putus-putus), sinyal pneumatik, dan tautan perangkat lunak, seperti pada P&ID. |
| Bendera navigasi | Tombol berbentuk tag yang membuka layar lain. |
| Tombol | Aksi pada objek: buka faceplate, start atau stop pompa, buka atau tutup katup, atau atur properti ke suatu nilai. |
| Indikator batang | Batang vertikal di antara minimum dan maksimum untuk satu properti. |
| Gelembung instrumen ISA | Lingkaran (instrumen lapangan), lingkaran dalam persegi (tampilan bersama), segi enam (komputer), atau belah ketupat dalam persegi (PLC), dengan tanda lokasi dan teks tag; jika terikat ke pengukur atau transmiter, gelembung menampilkan nilai langsung dan tingkat alarm. Gelembung juga dapat dibiarkan tidak terikat, sebagai gambar, sehingga layar dapat menampilkan instrumentasi seperti yang didokumentasikan pabrik. |
| Tren | Bagan strip dengan hingga empat pena pada jendela waktu. |

**Buka tampilan operator** (*Open operator view*) di perancang, atau **Layar Operator** di menu, membuka sisi peserta: layar utama dengan tombol Home dan Back, pemilih layar, jam, baris alarm, serta tombol untuk panel faceplate dan status interlock. Mengklik simbol membuka faceplate-nya, mengklik bendera mengganti layar, mengklik tombol menjalankan aksinya dan mencatatnya di jurnal dengan teks tombol.




![Layar gambaran umum pada tampilan operator, dengan gelembung instrumen, garis sinyal, dan tren.](images/screens_ots/06_02_operator_view.png)

*Layar gambaran umum pada tampilan operator, dengan gelembung instrumen, garis sinyal, dan tren.*



#### Alarm

Alarm adalah cara pabrik berbicara kepada operator. Pada OTS, alarm berasal dari batas alarm pengukur dan transmiter (LL, L, H, dan HH, masing-masing dengan kotak aktifnya sendiri di editor objek), diumumkan pada panel dan layar, dan berada dalam **ringkasan alarm** dengan disiplin konfirmasi ruang kendali, sesuai semangat ISA-18.2 dan EEMUA 191 .

Pengukur menghitung benderanya pada setiap langkah; sesi mengawasi bendera dan mengubah setiap perubahan menjadi catatan alarm dan baris jurnal, misalnya *PIT-001 H alarm ACTIVE (value 752.3 kPa)* dan kemudian *PIT-001 H alarm cleared*. HH dan LL berprioritas Tinggi, H dan L berprioritas Rendah. Alarm meninggalkan ringkasan hanya jika sudah kembali normal dan sudah dikonfirmasi. Alarm yang kembali normal sebelum ada yang mengonfirmasinya tetap tercantum sebagai *normal, unacked*, sehingga penyimpangan sesaat tetap terlihat ketika peserta kembali.

Spanduk pada panel operator dan baris alarm pada layar menampilkan alarm terbaru yang belum dikonfirmasi dan berkedip merah sampai semuanya dikonfirmasi. **Konfirmasi** (*Acknowledge*) pada panel mengonfirmasi semuanya sekaligus. **Ringkasan...** (*Summary*) membuka ringkasan alarm, dengan waktu muncul, tag, tingkat, prioritas, nilai saat muncul, status, waktu hilang, dan waktu dikonfirmasi; **Konfirmasi yang dipilih** dan **Konfirmasi semua** melakukan sesuai namanya. Setiap konfirmasi adalah aksi operator di jurnal.




![Ringkasan alarm dengan H dan HH aktif pada dua instrumen.](images/screens_ots/07_01_alarm_summary.png)

*Ringkasan alarm dengan H dan HH aktif pada dua instrumen.*



#### Interlock

Sistem instrumentasi keselamatan men-trip pabrik ketika operator dan pengendali gagal menjaganya dalam batas . OTS memiliki mesin interlock: logika trip dengan kondisi, penundaan, latching, aksi yang menimpa segalanya selama trip berlangsung, bypass, reset, dan pencatatan first-out. **Interlock...** pada Stasiun Instruktur membuka editor; tombol yang sama pada panel operator dan layar membukanya dalam mode operator (hanya status, tanpa reset paksa).




![Sebuah interlock pada tab Konfigurasi: satu kondisi, dua aksi.](images/screens_ots/08_01_interlocks_config.png)

*Sebuah interlock pada tab Konfigurasi: satu kondisi, dua aksi.*



Setiap interlock memiliki nama, bendera aktif, bendera latching (trip yang di-latch tetap trip sampai direset; yang tidak di-latch hilang ketika kondisinya hilang), aturan Semua/Salah satu atas kondisinya, dan penundaan: kondisi harus bertahan selama sejumlah detik simulasi tersebut sebelum trip. Kondisi ada tiga tipe: **Bandingkan** (*Compare*) (properti sebuah tag terhadap suatu nilai), **Alarm active** (tingkat pada pengukur), dan **Interlock tripped** (interlock lain, untuk trip bertingkat). Aksinya adalah **CloseValve** dan **OpenValve** (katup digerakkan ke 0 % atau 100 % dan batangnya dikunci, sehingga pengendali dan operator tidak dapat menggerakkannya), **StopPump** (kecepatan target ditahan pada nol), **ControllerToManual** (dengan keluaran tertentu), dan **SetProperty** (properti yang ditulis pada setiap langkah). Aksi diterapkan ulang pada awal setiap langkah, setelah pengendali dan operator, sehingga tidak ada yang membatalkannya sampai trip dilepas.

Tab **Status** mencantumkan setiap interlock dengan statusnya (normal; kondisi terpenuhi, menghitung waktu; TRIPPED; di-bypass), waktu trip, kondisi **first-out** (kondisi yang melengkapi trip, beserta nilainya), dan aksinya. **Atur Ulang** (*Reset*) melepaskan trip yang di-latch dan ditolak selama kondisi masih bertahan, dengan penolakan dicatat di jurnal bersama first-out. **Force reset** melepaskannya bagaimanapun juga dan hanya ditawarkan kepada instruktur. **Bypass** membuat logika terus mengevaluasi dan mencatat di jurnal apa yang akan dilakukannya, tanpa bertindak, untuk skenario pemeliharaan. **Trip now** men-trip secara manual untuk pengujian.

#### Tren

Sesi merekam setiap pena yang diminta oleh widget tren mana pun pada layar mana pun, satu sampel per langkah, sejak sesi dimulai (7200 sampel terakhir per pena: sepuluh jam pada langkah 5 s). Layar yang dibuka kemudian menampilkan riwayat yang sudah direkam. Widget tren menggambar hingga empat pena, masing-masing diskalakan ke rentangnya sendiri, sehingga tekanan dalam kPa dan level dalam meter berbagi satu grafik tanpa yang satu meratakan yang lain; lebar sumbu waktu adalah properti widget, dan grafik terisi dari kiri, lalu bergulir. Tren adalah alat terbaik yang dimiliki peserta untuk menangkap malfungsi yang lambat (kegagalan katup berramp, sensor yang drift) sebelum alarm. Letakkan satu di layar utama.




![Tren tekanan dan level separator selama lima belas menit.](images/screens_ots/09_01_trend.png)

*Tren tekanan dan level separator selama lima belas menit.*



#### Server OPC UA

Sesi dapat menerbitkan dirinya sebagai server OPC UA . Gunakan untuk menggerakkan HMI pihak ketiga, mencatat latihan di historian, menghubungkan emulator PLC yang menjalankan logika interlock nyata, atau sekadar mengamati pabrik dari klien seperti UaExpert. **OPC UA...** pada Stasiun Instruktur membuka jendelanya: pilih port (4840 adalah default OPC UA), kebijakan keamanan yang ditawarkan (tanpa pengamanan, atau tanda tangan dan enkripsi dengan Basic256Sha256, atau keduanya), lalu tekan **Mulai server** (*Start server*). Start pertama membuat sertifikat bertanda tangan sendiri di bawah folder DWSIM pada data aplikasi lokal; start berikutnya menggunakannya kembali. Jendela menampilkan endpoint, jumlah tag, dan sesi klien yang terhubung. Server tetap berjalan ketika jendela ditutup dan berhenti bersama DWSIM.




![Jendela server OPC UA dengan satu sesi klien.](images/screens_ots/09_02_opc_server.png)

*Jendela server OPC UA dengan satu sesi klien.*



Ruang alamat, di bawah *Objects / DWSIM OTS*, memiliki tiga folder. **Sesi** (*Session*) menerbitkan waktu simulasi, status, langkah, faktor kecepatan (dapat ditulis), jumlah alarm aktif dan yang belum dikonfirmasi, node acknowledge-all, interlock yang trip, dan skor latihan. **Interlock** memiliki satu folder per interlock dengan node tripped, bypassed (dapat ditulis), reset, dan first-out. **Pabrik** (*Plant*) memiliki satu folder per tag: PV, SP, OUT, manual, dan active untuk pengendali (SP, OUT, manual, dan active dapat ditulis), nilai dan empat bendera alarm untuk pengukur atau transmiter, bukaan dan bendera terkunci untuk katup (bukaan dapat ditulis ketika tidak ada pengendali yang menggerakkannya), status saklar, kecepatan dan kecepatan target pompa, beban pemanas atau pendingin, serta tekanan, level, dan temperatur bejana. Nilai dinyatakan dalam satuan tampilan flowsheet dan disegarkan dua kali per detik. Setiap penulisan diantrekan sebagai aksi operator, diterapkan pada langkah berikutnya, dan dicatat di jurnal sebagai *OPC UA write*, sehingga sasaran dan laporan melihat klien OPC seperti melihat peserta.

#### Instruktur dan operator pada PC terpisah

Pada satu PC, instruktur dan peserta berbagi layar dan mouse. Bangku pelatihan memisahkan keduanya: DWSIM milik instruktur menjalankan pabrik, dan satu atau lebih **stasiun operator**, masing-masing DWSIM tersendiri pada PC mana pun dalam jaringan, mencerminkan sesi dan mengirim kembali aksi peserta. Tidak ada hal lain yang diperlukan: tanpa basis data bersama, tanpa hak administrator, hanya satu port TCP terbuka dari stasiun ke PC instruktur (4850 secara default). Kedua DWSIM memerlukan langganan level 3.

**Stasiun...** (*Stations*) pada Stasiun Instruktur membuka jendela server: pilih port, tekan **Mulai** (*Start*), dan jendela mencantumkan alamat tempat stasiun dapat terhubung serta, saat tiba, setiap stasiun dengan nama, alamat, frame yang dikirim, dan perintah yang diterima. **Jalankan stasiun operator di PC ini** (*Launch an operator station on this PC*) memulai DWSIM kedua dengan berkas yang sama, yang diinstruksikan untuk terhubung kembali secara otomatis: berguna untuk monitor kedua, atau untuk menguji penyiapan sebelum PC kedua tiba.




![Jendela Stasiun dengan satu stasiun terhubung.](images/screens_ots/10_01_stations.png)

*Jendela Stasiun dengan satu stasiun terhubung.*



Pada PC peserta, buka berkas flowsheet yang sama (folder bersama atau salinan; objeknya harus sama, layar dan interlock berasal dari instruktur), pilih **Stasiun Operator (Jarak Jauh)** (*Operator Station (Remote)*) di menu Pelatihan Operator, masukkan alamat PC instruktur, port, dan nama stasiun, lalu tekan **Hubungkan** (*Connect*). Panel operator terbuka, dan layar jika berkas memilikinya. Jendela tetap berfungsi sebagai monitor tautan, dengan frame yang diterima dan usia frame terakhir.




![Sisi stasiun dari tautan.](images/screens_ots/10_02_station.png)

*Sisi stasiun dari tautan.*



Stasiun menyimpan salinan lokal pabrik yang disinkronkan dengan instruktur: setiap frame membawa seluruh keadaan proses, terkompresi, dan stasiun memuatnya ke objeknya sendiri, sehingga panel, layar, faceplate, ringkasan alarm, status interlock, dan trennya semuanya bekerja persis seperti pada PC instruktur. Semua yang dilakukan peserta dikirim kembali sebagai perintah, diterapkan oleh sesi instruktur, dan dicatat di jurnal dengan nama stasiun. Start, Freeze, dan Stop, malfungsi, skenario, snapshot, perancang layar, konfigurasi interlock, dan reset paksa tetap pada instruktur. Frame dibatasi laju agar serialisasi pabrik membebani instruktur paling banyak seperlima waktu langkah; stasiun menampilkan pabrik dengan keterlambatan satu frame, dan perintah diterapkan pada langkah instruktur berikutnya.

#### Solver jaringan tekanan-laju alir

Mode dinamis DWSIM menentukan laju alir katup demi katup. Hal itu berfungsi selama setiap katup berada di antara dua hal yang mengetahui tekanannya. Ketika dua katup bertemu tanpa apa pun di antaranya, atau ketika katup mengumpan mixer atau mengosongkan splitter, tekanan di antaranya tidak memiliki pemilik: setiap katup menghitung laju alirnya dari asumsi yang berbeda dan massa tidak terjaga di antaranya. Secara fisik, tekanan tengah adalah tekanan yang menyamakan laju alir, yang merupakan masalah aljabar kecil: satu tekanan tak diketahui per persimpangan, satu neraca massa per persimpangan. Ini adalah gagasan yang sama dengan formulasi nodal yang digunakan untuk jaringan pipa , yang diterapkan pada segelintir aliran.

Sebelum setiap langkah, setelah malfungsi dan interlock menetapkan bukaan katup, OTS menemukan persimpangan (aliran di sekitar setiap mixer dan splitter, dan setiap aliran di antara dua katup Kv, dikelompokkan ke dalam himpunan yang berbagi satu tekanan; persimpangan yang menyentuh holdup atau batas bertekanan tertentu mengambil tekanan itu), menulis neraca massa setiap persimpangan yang tidak diketahui dengan persamaan aliran katup itu sendiri , dan menyelesaikan tekanan dengan iterasi Newton dengan sapuan bisection sebagai cadangan. Tekanan holdup di ujung tetap diekstrapolasi dari langkah sebelumnya, dan aliran persimpangan di-flash ulang pada tekanan hasil penyelesaian dengan penyelesaian diulang sekali, karena laju alir katup bergantung pada pembagian fasa di masukannya. Tekanan kemudian ditulis ke aliran persimpangan dan langkah berjalan seperti biasa.

Kotak centang **Jaringan P-F** (*P-F network*) pada Stasiun Instruktur mengaktifkan (default) atau menonaktifkan solver. Baris status menampilkan jumlah persimpangan, iterasi, dan waktu penyelesaian terakhir, serta *NOT CONVERGED* jika gagal; pada Start, jurnal mencantumkan apa yang ditemukan dan persimpangan mana yang tidak dapat diselesaikan (tidak diumpan apa pun melalui katup, atau dengan dua jangkar), yang dibiarkan sebagaimana ditentukan. Hanya katup pada mode Kv yang merupakan elemen aliran; pipa, pelat orifis, dan katup pelepas mempertahankan model dinamisnya sendiri dan diperlakukan sebagai penahan tekanan. Tidak ada aliran balik, dan persimpangan yang diumpan langsung oleh holdup tanpa katup tidak memiliki persamaan untuk laju alir itu, sehingga pasang katup pada setiap keluaran holdup. Pada pabrik yang setiap katupnya berada di antara holdup dan header, tidak ada persimpangan dan solver tidak melakukan apa-apa.




![Satu persimpangan diselesaikan pada setiap langkah, dilaporkan di baris status dan jurnal.](images/screens_ots/11_01_network_status.png)

*Satu persimpangan diselesaikan pada setiap langkah, dilaporkan di baris status dan jurnal.*



#### Operator lapangan

Ruang kendali bekerja dengan orang-orang di lapangan. Ketika katup macet, seseorang berjalan keluar, membuka bypass-nya secara manual, dan membaca pengukur lokal. OTS melatih kedua orang itu sekaligus: operator panel bekerja di Panel Operator (*Operator Panel*), dan operator lapangan berjalan di pabrik pada jendela DWSIM 3D, memutar katup manual, membaca dial analog, dan berbicara dengan panel melalui radio teks. Komputer operator lapangan hanya menjalankan jendela DWSIM 3D, yang terhubung ke DWSIM panel melalui jaringan dengan port dan kata sandi. Semua yang dilakukan operator lapangan masuk ke sesi DWSIM panel, dan jurnal mencatatnya dengan nama operator lapangan.

**Memulai stasiun lapangan:** pada komputer panel, buka jendela DWSIM 3D (Alat CAD (*CAD Tools*) \> Desainer/Penampil 3D). Di bawah Stasiun lapangan (*Field station*) pada panel Pengaturannya, pertahankan port 4851 atau ketik port yang bebas, pertahankan kata sandi yang disarankan atau ketik kata sandi Anda sendiri, dan tekan Start. Baris di bawah tombol menampilkan alamat komputer. Pada komputer operator lapangan, jalankan `DWSIM3D.exe -- --field` dari folder `viewer3d` pada instalasi DWSIM, lalu ketik alamat, port, nama Anda, dan kata sandi pada panelnya. Baris perintah juga dapat terhubung langsung, seperti pada `DWSIM3D.exe -- --connect=192.168.0.10:4851 --password=valve-42 --station-name=Ana`. Jendela mengunduh adegan, model pabrik, dan objek 3D lokasi satu kali dan menyimpannya, sehingga koneksi berikutnya cepat. Stasiun lapangan tidak menampilkan menu Peralatan dan mengunci tata letak, karena membangun pabrik adalah tugas panel. Jendela 3D milik panel memiliki mode berjalan yang sama, dan F2 masuk dan keluar dari mode itu di sana.

**Jam:** selama operator lapangan terhubung, jam sesi berjalan dalam waktu nyata, berapa pun kecepatan yang diminta skenario. Berjalan ke katup memerlukan waktu yang sebenarnya, dan jurnal mencatat kapan operator lapangan tiba dan kapan pergi. Selama operator lapangan terhubung, panel tidak lagi dapat mengatur bypass katup kendali dari faceplate-nya, sehingga panel memintanya melalui radio.




![Operator lapangan berjalan keluar dari ruang kendali dengan perlengkapan pelindung terpasang.](images/screens_ots/field_walk.png)

*Operator lapangan berjalan keluar dari ruang kendali dengan perlengkapan pelindung terpasang.*



**Perlengkapan pelindung:** pertama kali operator lapangan berjalan keluar dari ruang kendali, perangkat terbuka di pintu, dengan helm, kacamata pengaman, dan rompi keselamatan berwarna mencolok tercentang. Operator lapangan menambahkan sarung tangan, detektor gas H2S, atau pelindung telinga ketika pekerjaan memerlukannya, dan P membuka perangkat itu lagi hanya di dekat pintu. Dua hal dihitung sebagai pelanggaran keselamatan, yang dicatat jurnal pada kategori Keselamatan. Jika operator lapangan masuk ke area APD (area H2S atau area bising yang digambar di tanah dengan rambu) tanpa apa yang diminta area itu, sesi mencatat pelanggaran. Jika operator lapangan menabrak peralatan yang lebih panas dari 60 °C tanpa sarung tangan, sesi juga mencatat pelanggaran; DWSIM mengambil temperatur aliran terpanas pada peralatan. Jendela memperingatkan operator lapangan dalam kedua kasus.




![Perlengkapan pelindung di pintu ruang kendali.](images/screens_ots/field_kit.png)

*Perlengkapan pelindung di pintu ruang kendali.*



**Katup:** operator lapangan memutar katup manual pada flowsheet (katup yang tidak digerakkan pengendali), bypass di samping setiap katup kendali, dan katup yang hanya ada di lapangan. Di dekat katup, E mengambil roda tangan merahnya; W membuka dan S menutup dengan kecepatan yang ditentukan ukurannya, karena satu langkah penuh memerlukan 6 s ditambah 0.12 s per milimeter. Bukaan dikirim ke DWSIM ketika tangan berhenti, dan setiap 3 s selama tangan terus memutar, sehingga jurnal mendapat satu baris per gerakan.




![Memutar katup manual: label di atas roda tangan menampilkan bukaan.](images/screens_ots/field_valve.png)

*Memutar katup manual: label di atas roda tangan menampilkan bukaan.*



**Dial dan log keliling:** setiap indikator lokal pada flowsheet, dan setiap pengukur yang hanya ada di lapangan, memiliki dial analog dengan skala dan satuannya, dan jarumnya bergetar sedikit mengikuti proses. Di dekat dial, E membawa kamera mendekat dan membuka kotak untuk nilai. Nilai masuk ke log keliling dan ke DWSIM, dan jurnal mencatatnya di samping apa yang ditunjukkan dial.




![Sebuah dial, kotak pembacaan, dan log keliling.](images/screens_ots/field_dial.png)

*Sebuah dial, kotak pembacaan, dan log keliling.*



**Radio:** di lapangan, T membuka radio, dengan frasa siap pakai dan kotak untuk pesan sendiri; pesan dari panel muncul di kanan bawah dan berkedip saat tiba. Di panel, Radio... pada spanduk Panel Operator membuka jendela radio, dan Stasiun Instruktur memiliki jendela yang sama, yang pesannya keluar sebagai Instruktur. Setiap pesan masuk ke jurnal pada kategori Radio.




![Jendela radio milik panel.](images/screens_ots/field_radio_board.png)

*Jendela radio milik panel.*



**Item lapangan:** Item lapangan... (*Field items*) pada Stasiun Instruktur membuka editor untuk yang hanya ada di lapangan. Katup lapangan berada di dekat suatu objek (atau di suatu tempat) dan menggerakkan satu properti dari satu objek antara nilai tertutupnya dan terbuka penuh, secara linear terhadap bukaan. Pengukur lapangan membaca satu properti dari satu objek dalam satuannya, pada skala dengan jumlah divisinya. Area APD memiliki jenis (h2s, noise, atau other), mengelilingi suatu objek atau tempat dengan radiusnya, dan meminta daftar perlengkapan (h2s, ears, gloves). Item disimpan bersama flowsheet, dan muncul di antara target sasaran.




![Editor item lapangan: katup, pengukur, dan area APD yang hanya ada di lapangan.](images/screens_ots/field_items.png)

*Editor item lapangan: katup, pengukur, dan area APD yang hanya ada di lapangan.*



**Sasaran lapangan:** empat jenis sasaran menilai operator lapangan. FieldAction meminta katup diputar ke bukaan antara Min dan Maks sebelum tenggat. FieldReading meminta dial dibaca dalam toleransi pada Value, atau dalam setengah divisi skalanya ketika Value nol, dan setiap pembacaan yang salah dikenai penalti. FieldArrive meminta operator lapangan datang dalam jarak Value meter dari objek atau item lapangan (3 m ketika Value nol). FieldSafety mengenakan penalti untuk setiap pelanggaran keselamatan, dan gagal pada pelanggaran pertama ketika penalti nol. Laporan menampilkan skor operator panel dan skor operator lapangan secara terpisah.

**Contoh:** skenario 8 dari pabrik pemisahan dua tahap melatih kedua stasiun. LV-100 macet pada 01:00 dan umpan naik pada 01:30. Panel membawa LIC-100 ke manual dan memanggil lapangan, dan operator lapangan berjalan ke LV-100, membuka bypass-nya, membaca pengukur lokal PI-150, dan menjauhi area bising PV-100 tanpa pelindung telinga. Situs Tutorial menjelaskan seluruh latihan, dengan jurnal dari sebuah eksekusi.

#### Ruang Kendali di DWSIM 3D

Selama sesi pelatihan berjalan, meja-meja ruang kendali DWSIM 3D menjadi stasiun operator. Bagian tentang DWSIM 3D menjelaskan ruangannya sendiri (meja, area, dan tata letaknya); di sini, monitor menampilkan layar sesi, meja memiliki lampu suar alarm dan tombol-tombolnya, dan peserta pelatihan di komputer lain dapat duduk di meja sebagai konsol.

**Monitor:** sebuah meja dengan empat monitor menampilkan layar operator dari areanya (layar yang widget-nya menyebutkan sebagian besar unit pada meja tersebut), layar utama Panel Operator (*Operator Panel*), ringkasan alarm areanya, dan gambar area tersebut. Klik pada sebuah widget akan menavigasi atau membuka faceplate-nya di samping monitor, lengkap dengan kolom isian, tombol, dan lampunya. Setiap perintah masuk ke jurnal dengan nama meja, seperti pada pelatnya (`Console 1` atau unitnya), dan jurnal menandai perintah pada objek di luar area meja tersebut.




![Sebuah meja selama sesi: layar operator, ringkasan alarm area, lampu suar, dan radio.](images/screens_ots/room_desk.jpg)

*Sebuah meja selama sesi: layar operator, ringkasan alarm area, lampu suar, dan radio.*






![Sebuah faceplate yang dibuka dari monitor dan ditampilkan dari dekat.](images/screens_ots/room_faceplate.png)

*Sebuah faceplate yang dibuka dari monitor dan ditampilkan dari dekat.*



**Alarm dan tombol:** setiap alarm termasuk dalam area objek yang dibaca oleh pengukurnya. Lampu suar sebuah meja berkedip merah untuk alarm tinggi di areanya yang belum dikonfirmasi, berkedip kuning untuk alarm rendah, dan tetap menyala kuning selama alarm yang sudah dikonfirmasi masih aktif, dan klakson berbunyi di ruangan selama ada alarm yang menunggu. Tombol kuning pada meja mengonfirmasi alarm di areanya. Tombol merah di bawah penutup bening memerlukan dua klik, klik pertama mengangkat penutup, dan tombol itu memicu interlock yang mencentang Tombol darurat ruang kontrol memicunya di jendela Interlock.

**Area dan skor:** kolom Meja pada sasaran di Stasiun Instruktur (*Instructor Station*) menyebutkan meja yang menjadi sasaran tersebut, seperti yang ditampilkan pada platnya. Laporan latihan memberikan skor setiap meja di samping skor total.

**Konsol:** peserta pelatihan di komputer lain duduk di meja sebagai konsol (*Consoles*). Di komputer instruktur, mulai konsol di bawah Konsol pada panel Pengaturan jendela 3D (port 4853, sebuah kata sandi, TLS jika diinginkan). Setiap peserta memulai jendela dengan `DWSIM3D.exe -- --console` lalu mengetikkan alamat, port, nama, dan kata sandi, atau terhubung dari baris perintah, seperti pada `DWSIM3D.exe -- --console --connect=192.168.0.10:4853 --password=room-12 --station-name=Ana --desk=3`. Sebuah konsol menempati meja yang diminta, atau meja kosong pertama, dan dua konsol tidak pernah berbagi satu meja. Konsol hanya mengoperasikan monitor, faceplate, dan tombol mejanya sendiri, dan jurnal menyebutnya sebagai meja dengan nama peserta, seperti pada `Console 3 (Ana)`. Setiap jendela menampilkan peserta di meja mereka dengan nama di atas kepala, dan Keluarkan, di samping setiap nama pada baris Konsol, mengeluarkan sebuah konsol. Jika beberapa jendela melihat layar yang sama dengan ukuran yang sama, DWSIM menggambarnya satu kali.




![Baris Stasiun lapangan, Layar, dan Konsol pada panel Pengaturan, dengan dua konsol terhubung.](images/screens_ots/room_stations.png)

*Baris Stasiun lapangan, Layar, dan Konsol pada panel Pengaturan, dengan dua konsol terhubung.*



**Lapangan dan radio:** jika sebuah stasiun lapangan terhubung, operator lapangan berjalan di pabrik pada setiap jendela lain, dengan nama di atas kepala, sehingga jendela dan kamera keamanan menunjukkan di mana operator berada. Panel Radio pada sebuah meja menyimpan pesan antara papan kendali dan lapangan. T, sebuah pesan yang diketik atau frasa siap pakai berbicara ke lapangan, dan jurnal menyimpan pesan tersebut dengan nama meja, seperti pada radio papan kendali. Ketika lapangan memanggil, kamera yang paling dekat dengan operator lapangan berputar ke arah operator selama satu menit, pada layar pertama dinding.




![Operator lapangan terlihat di pabrik dari jendela instruktur.](images/screens_ots/room_field.jpg)

*Operator lapangan terlihat di pabrik dari jendela instruktur.*



#### Menjalankan kursus pelatihan

Semua yang disebutkan di atas adalah peralatan. Sebuah kursus adalah rangkaian sesi yang masing-masing berlangsung 45 sampai 60 menit: sekitar sepuluh menit untuk pengarahan, dua puluh lima menit untuk latihan pada kecepatan dua sampai lima kali waktu nyata, dan lima belas menit untuk tinjauan akhir berdasarkan jurnal dan laporan. Mulailah dengan satu atau dua sesi tanpa gangguan apa pun, agar peserta latihan mempelajari seperti apa kondisi normal: peserta yang belum pernah melihat pabrik berjalan normal tidak akan bisa mengenali pabrik yang berjalan tidak normal. Setelah itu berikan satu gangguan per sesi, diurutkan menurut tingkat kesulitan (katup yang macet, instrumen yang menunjukkan nilai salah, gangguan umpan, trip), dan terakhir berikan penilaian bernilai yang tidak diumumkan sebelumnya.

Sebelum peserta latihan tiba, buka file dan **Stasiun Instruktur** (*Instructor Station*), muat skenario, mulai server stasiun, lalu hubungkan stasiun peserta. Pada pengarahan, beri tahu peserta apa itu pabrik tersebut, seperti apa kondisi normal, berapa batas alarm, dan apa yang dilakukan trip; jangan beri tahu gangguannya. Selama latihan, bicaralah seperlunya dan amati tab Latihan serta jurnal; bekukan simulasi untuk menanyakan apa yang mereka lihat, mundurkan simulasi untuk membatalkan kesalahan yang layak dibahas, dan tambahkan gangguan secara manual jika mereka sudah melampaui rencana. Pada tinjauan akhir, akhiri latihan dan beri nilai, buka laporan, lalu telusuri garis waktu bersama-sama: setiap alarm, setiap tindakan, dan selang waktu di antaranya. Waktu simulasi dalam jurnal mengubah kalimat *Anda punya sembilan puluh detik antara alarm H dan alarm HH* menjadi fakta yang terukur.

Ketika Anda merancang latihan untuk pabrik Anda sendiri: buat model terlebih dahulu dan jalankan selama satu jam waktu simulasi tanpa gangguan; pasang instrumen berupa pengukur untuk setiap variabel yang diamati operator dan transmiter pada variabel yang dalam kenyataannya bisa rusak; buat satu layar ikhtisar dan satu layar detail untuk setiap unit, masing-masing dengan tren; salin matriks sebab-akibat pabrik ke dalam interlock dan uji masing-masing dengan Trip now; tulis satu skenario untuk setiap gangguan, dengan menilai hasil (Avoid, KeepInRange) maupun prosedur (OperatorAction); dan mainkan setiap skenario sendiri pada sebuah stasiun sebelum peserta latihan melihatnya. Gangguan yang membuat pabrik trip sebelum peserta sempat bereaksi tidak mengajarkan apa pun.

