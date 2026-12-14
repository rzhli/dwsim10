# DWSIM 3D: Flowsheet sebagai Pabrik 3D

DWSIM 3D menampilkan flowsheet sebagai pabrik 3D di jendelanya sendiri, dan jendela itu tetap selaras dengan flowsheet selama Anda bekerja. DWSIM 3D adalah bagian dari DWSIM pada kedua antarmuka dan pada Windows, Linux, dan macOS, dan tidak membutuhkan SolidCraft: DWSIM menentukan ukuran peralatan dari simulasi, seperti pada model 3D pabrik, dan jendela menggambarnya dengan mesin game (Godot), dengan cahaya, bayangan, cuaca, dan suara. Selain melihat pabrik, Anda dapat menata peralatan, membangun flowsheet dalam 3D, merekam video yang terbang melintasi pabrik, dan membangun lokasi di sekitar pabrik, yang biaya dan materialnya dapat masuk ke Analisis Tekno-Ekonomi (*Techno-Economic Analysis*) dan Penilaian Siklus Hidup.

#### Membuka jendela

CAD \> Desainer/Penampil 3D (*CAD Tools \> 3D Designer/Viewer*) membuka jendela untuk flowsheet yang ada di depan Anda. DWSIM memulai jendela sebagai program terpisah dan berkomunikasi dengannya melalui koneksi lokal, sehingga jika jendela tertutup atau gagal, DWSIM tetap bekerja dan menu membukanya lagi. Jendela tertutup ketika Anda menutup flowsheet. Jendela memakai Vulkan (dan Metal pada Mac Apple Silicon); jika komputer tidak memiliki Vulkan, seperti pada beberapa mesin virtual, jendela memakai OpenGL dengan efek yang lebih sedikit.




![Jendela 3D dengan contoh Unit Pengolahan Gas Alam dalam mode edit. Bilah kiri dan bilah bawah bertemu di sudut kiri bawah, kartu kompresor yang dipilih ada di kanan atas, panel Place untuk koordinat yang tepat ada di kanan bawah, dan panel Pengaturan, yang dilipat hingga tersisa judulnya, ada di atas bilah bawah.](images/screens_3d/window.png)

*Jendela 3D dengan contoh Unit Pengolahan Gas Alam dalam mode edit. Bilah kiri dan bilah bawah bertemu di sudut kiri bawah, kartu kompresor yang dipilih ada di kanan atas, panel Place untuk koordinat yang tepat ada di kanan bawah, dan panel Pengaturan, yang dilipat hingga tersisa judulnya, ada di atas bilah bawah.*



DWSIM menentukan ukuran setiap item dari simulasi: bejana dan kolom dari diameter dan tingginya, penukar panas dari luasnya, pompa, kompresor, dan ekspander dari dayanya, dan reaktor dari volumenya. Aliran material menjadi pipa yang berjalan di atas rak pipa, aliran energi adalah baut emas yang berputar dengan tautan putus-putus ke nozel yang dihubungkannya, blok logika (adjust, spesifikasi, recycle) adalah bola dengan dua cincin pada tiang, dan pengendali adalah lemari komputer tua dengan lampu berkedip. Kolom CAPE-OPEN, seperti kolom ChemSep, digambar sebagai kolom dengan kondensor, reboiler, dan platformnya, dengan diameter yang diperkirakan dari umpannya. Operasi unit dari ekstensi berupa balok sebesar ukurannya, kecuali jika operasi itu menggambar dirinya sendiri (lihat Operasi unit yang menggambar dirinya sendiri, di bawah).

#### Bilah, menu, dan pencarian

Jendela menyimpan alatnya dalam dua bilah ikon, seperti pada Stellarium dan game pembangun kota: satu bilah berjalan di sepanjang tepi kiri dan yang lain di sepanjang bagian bawah, dan keduanya bertemu di sudut kiri bawah. Tombol di sudut itu menyembunyikan kedua bilah dan menampilkannya lagi. Jika Anda menaruh mouse di atas sebuah ikon, tip menyebutkan nama dan tombolnya. Sebuah ikon langsung menjalankan tugasnya atau membuka menu di samping bilah. Hanya satu menu yang tetap terbuka pada satu waktu, dan Esc atau klik di luar menutupnya. Strip di kiri atas menyebutkan nama flowsheet, jumlah item dan jalurnya, peringatan, mode jendela, dan tombol untuk Asisten DWSIM (*DWSIM Assistant*).

- **Bilah kiri:** Bilah ini memuat apa yang Anda tempatkan di adegan atau tampilkan di dalamnya. **Peralatan** (*Equipment*, P) mencantumkan kelompok palet DWSIM, **Lokasi** (*Site*, U) mencantumkan kategori objek lokasi, **Lapisan** (*Layers*) menyalakan dan mematikan label, nilai, pengukur hidup, insulasi, rak pipa, grid, dan animasi, dan **Lingkungan sekitar** (*Surroundings*) berpindah antara siang dan malam, menelusuri cuaca, dan menyalakan serta mematikan suara.

- **Bilah bawah:** Bilah ini memuat apa yang Anda lakukan sekarang. Kunci menyalakan dan mematikan mode edit (F3). **Pilihan** (*Selection*) membuka editor item yang dipilih, membingkainya, menanyakannya kepada Asisten DWSIM, memutarnya, menaikkannya, atau menurunkannya, dan **Tampilan** (*View*) memiliki tampilan isometrik, denah, tampak depan, tampak samping, putaran 90 derajat, dan zoom. Ikon berikutnya memungkinkan Anda menyusuri pabrik sebagai operator lapangan (F2), memulai terbang lintas (B), mengikuti seseorang (J), dan mengobrol dengan Asisten DWSIM (*DWSIM Assistant*, F12). Ikon terakhir melipat panel hingga tersisa judulnya, membuka pencarian (Ctrl+K), dan membuka daftar tombol dan mouse (F1).

- **Menu dengan ubin:** Pada menu Peralatan dan Lokasi, ketika mouse melewati sebuah kelompok, panel ubin terbuka di samping menu, dengan gambar dan nama setiap objek, dan pada menu Lokasi juga biayanya. Ketika Anda mengklik sebuah ubin, menu tertutup, objek mengikuti mouse, dan strip di bagian bawah jendela menyebutkan apa yang dilakukan alat di tangan. Esc atau tombol kanan meletakkan alat itu.

- **Panel Pengaturan:** Panel di atas bilah bawah memuat pengaturan yang membutuhkan nilai: jam, siklus hari, cuaca, kualitas gambar, label, tampilan HDR, suara, aliran pada pipa, perhentian terbang lintas, serta baris model pabrik, awan titik, dan stasiun lapangan. Klik pada judulnya melipat dan membukanya kembali.




![Menu Peralatan dengan kelompok Penukar panas terbuka. Kotak di bagian atas menu mencari palet menurut nama atau fungsi.](images/screens_3d/equipment_menu.png)

*Menu Peralatan dengan kelompok Penukar panas terbuka. Kotak di bagian atas menu mencari palet menurut nama atau fungsi.*



**Pencarian:** Ctrl+K, atau kaca pembesar pada bilah bawah, membuka kotak di bagian atas jendela. Saat Anda mengetik, kotak mencantumkan perintah dari semua menu, dengan menu yang memuat masing-masing dan tombolnya, kelompok dan objek palet, serta objek pabrik menurut tag-nya. Tombol panah bergerak melalui daftar, dan Enter atau klik menjalankan baris yang menyala. Sebuah perintah dijalankan, sebuah kelompok membuka menu Peralatan padanya, sebuah objek palet mengikuti mouse untuk ditempatkan, dan sebuah tag memilih objeknya dan memusatkan tampilan padanya. Jika tata letak terkunci, perintah yang akan mengubahnya ditandai (edit mode), dan perintah itu hanya memberi tahu cara membuka kunci tata letak. Esc mengosongkan kotak terlebih dahulu, lalu menutupnya.




![Pencarian untuk exch: penukar panas pada palet, masing-masing dengan kelompoknya, ditandai (edit mode) karena tata letak terkunci.](images/screens_3d/search.png)

*Pencarian untuk exch: penukar panas pada palet, masing-masing dengan kelompoknya, ditandai (edit mode) karena tata letak terkunci.*



**Mode simulasi dan mode edit:** Jendela terbuka dalam mode simulasi, dengan tata letak terkunci, sehingga klik atau seretan tidak dapat memindahkan peralatan secara tidak sengaja. Dalam mode ini Anda melihat-lihat, memilih item, membuka editornya, menyusuri pabrik, dan memakai setiap alat yang tidak mengubah pabrik. F3, kunci pada bilah bawah, atau tombol mode pada strip atas berpindah ke mode edit, tempat Anda memindahkan, menambah, menghubungkan, dan menghapus peralatan serta membangun lokasi. Strip atas menyebutkan mode mana yang aktif, dan jika Anda mencoba mengubah pabrik dalam mode simulasi, jendela memberi tahu cara membuka kuncinya. Stasiun lapangan dan layar ruang kendali selalu tetap dalam mode simulasi.

**Bahasa:** Jendela mengikuti bahasa DWSIM. Ketika DWSIM berjalan dalam bahasa Portugis, menu, panel, bantuan, dan pesan jendela dalam bahasa Portugis. Nama peralatan dan propertinya berasal dari DWSIM apa adanya, begitu juga teks yang ditulis DWSIM sendiri untuk jendela, seperti status kembaran digital, instruksi sebuah putaran, legenda studi flare, dan peringatan lapangan. Teks-teks ini tetap dalam bahasa Inggris.

#### Denah tata letak

Ketika DWSIM menempatkan peralatan untuk pertama kalinya, DWSIM mempertahankan kolom dan baris gambar flowsheet dan merapatkannya, sehingga pabrik tampak seperti denah tata letak pabrik sungguhan. Tata letak menyisakan ruang bagi orang dan kendaraan yang harus menjangkau peralatan:

- **Jalan setapak:** ada ruang bebas paling sedikit 3 m di antara dua item, sehingga orang dan forklift dapat menjangkau setiap item.

- **Jalur akses:** jika pabrik lebih panjang dari 25 m pada satu arah, DWSIM membuka jalur akses selebar 6 m melintasinya, satu untuk setiap 40 m pabrik, sehingga truk pemadam kebakaran atau derek bergerak dapat masuk.

- **Pipa di atas:** jika sebuah pipa akan berjalan rendah melintasi jalan setapak atau jalur, DWSIM mengangkatnya sehingga tersisa ruang kepala 2.5 m di atas jalan setapak dan 5 m di atas jalur. Ruas yang turun ke nozel tetap di tempatnya.

- **Penyangga pipa:** pipa yang tidak berjalan di rak pipa berdiri di atas penyangga baja pada grid 6 m, dan jika beberapa pipa berjalan berdampingan, pipa-pipa itu berbagi satu rangka dengan palang. Penyangga tidak berdiri di atas item, di atas rak, atau di dalam jalur.

Susunan ini hanya permulaan. Ketika Anda memindahkan sebuah item, DWSIM mempertahankan posisi yang Anda berikan, dan merutekan pipa serta menempatkan penyangga lagi di sekitarnya.




![Contoh Unit Pengolahan Gas Alam dengan Turbo-Ekspansi pada jendela 3D: jalan setapak di antara item, pipa yang diangkat di atasnya, dan penyangga yang menopang pipa yang keluar dari rak.](images/screens_3d/layout.jpg)

*Contoh Unit Pengolahan Gas Alam dengan Turbo-Ekspansi pada jendela 3D: jalan setapak di antara item, pipa yang diangkat di atasnya, dan penyangga yang menopang pipa yang keluar dari rak.*



#### Operasi Unit yang Menggambar Dirinya Sendiri

Operasi unit dari sebuah ekstensi dapat membawa model 3D-nya sendiri, dan jendela kemudian menggambar model itu sebagai pengganti balok operasi. Jaringan Pipa (*Pipe Network*) pada DWSIM Plus (Patreon) melakukan hal ini jika simpulnya memiliki posisi pabrik: pipa, hidran, monitor, pompa, reservoir, tangki yang dilindungi, dan bangunannya muncul di tempat desainernya menaruhnya, berpusat pada balok. Jika simpul sebuah jaringan tidak memiliki posisi pabrik, jaringan tetap berupa balok.

Jendela menampilkan model ini hanya-baca. Ketika Anda mengklik bagian mana pun dari model, jendela memilih seluruh operasi, sehingga seretan memindahkannya dan T memutarnya sebagai satu kesatuan. Klik ganda membuka editor operasi, tempat Anda mengubah pipa, simpul, dan peralatannya, dan tampilan 3D mengikuti perubahan yang Anda buat di sana.




![Contoh Jaringan Pipa - Jaringan Air Pemadam pada jendela 3D: jaringan digambar di dalam balok dan dipilih sebagai satu item.](images/screens_3d/network.jpg)

*Contoh Jaringan Pipa - Jaringan Air Pemadam pada jendela 3D: jaringan digambar di dalam balok dan dipilih sebagai satu item.*



#### Tampilan dan tombol

Kamera mengikuti tampilan tetap, seperti pada gambar teknik, sehingga pabrik selalu terbaca dengan cara yang sama. Jika mouse berada di atas sebuah item atau jalur, jendela menggarisinya dan menampilkan tag dan ukurannya.

- **Tampilan:** tombol 1 sampai 4 memberikan empat tampilan isometrik, 5 denah, dan 6 serta 7 tampak depan dan tampak kanan. Q dan E memutar tampilan sebesar 90 derajat, dan F menyesuaikan seluruh pabrik ke layar.

- **Mouse:** klik kiri memilih item (Ctrl menambah pilihan), dan klik ganda membuka editornya. Tombol kanan memutar tampilan, tombol tengah (atau Shift dan tombol kanan) menggesernya, dan roda men-zoom. Ketika Anda menyeret tanah dengan tombol kiri, tampilan bergeser, dan dengan Shift atau Alt tampilan berputar. Shift+F membingkai pilihan. Hanya item yang dipilih yang menampilkan tag-nya, agar tag tidak memenuhi pabrik, dan L, atau Semua label pada menu Lapisan, menampilkan tag setiap item.

- **Lapisan:** menu Lapisan pada bilah kiri, beserta tombolnya, menampilkan atau menyembunyikan tag setiap item (L), nilai pada pabrik (V), pengukur hidup dan label kembaran (H), insulasi (I), rak pipa (R), grid (G), dan animasi (A). O menampilkan atau menyembunyikan lokasi di sekitar pabrik, dan F1 membuka daftar tombol dan mouse, yang dikelompokkan menurut fungsinya.

**Label yang memberi ruang:** Jika tag atau nilai memenuhi pabrik, jendela menggeser label agar tidak saling menutupi atau menutupi panel, dan menyembunyikan label yang tidak mendapat ruang. Dalam hal itu tombol dengan jumlah label tersembunyi muncul di bilah bawah. Menunya mencantumkan label tersebut, dan ketika Anda mengklik sebuah baris, jendela memilih objek dan memusatkan tampilan padanya, atau mendekatkan tampilan ke tempat label.




![Nilai pada pabrik (V) dengan tampilan diperkecil. Tombol dengan angka pada bilah bawah mencantumkan label yang tidak mendapat ruang.](images/screens_3d/hidden_labels.png)

*Nilai pada pabrik (V) dengan tampilan diperkecil. Tombol dengan angka pada bilah bawah mencantumkan label yang tidak mendapat ruang.*



#### Bagaimana jendela mengikuti flowsheet

Objek dan sambungannya sama pada gambar 2D dan pada jendela 3D. Jika Anda menambah, menghubungkan, mengganti nama, atau menghapus sebuah objek pada gambar, pabrik 3D berubah sesaat kemudian, dan jika Anda melakukan hal yang sama di jendela 3D, gambar juga berubah. Pilihan pada salah satunya memilih objek yang sama pada yang lain, dan hasil baru memperbarui pabrik setelah setiap perhitungan. Posisinya terpisah: jika Anda memindahkan ikon pada gambar, peralatan tetap di tempatnya pada 3D, dan sebaliknya. Jika sebuah objek belum memiliki tempat di 3D, DWSIM menempatkannya dari gambar, di dekat objek yang terhubung dengannya.

Susunan peralatan disimpan dalam berkas simulasi, dan susunan itu sama dengan yang digunakan Export 3D Plant Model, sehingga pabrik yang Anda susun di jendela 3D adalah pabrik yang dibangun oleh SolidCraft. Tapak yang Anda bangun di sekitarnya masuk ke dalam denah tata letak, dan bangunan, dinding, jalan, serta perkerasannya masuk ke dalam model SolidCraft sebagai benda padat sederhana.

#### Menata peralatan dan membangun flowsheet

Alat pada bagian ini mengubah pabrik, sehingga bekerja dalam mode edit (F3). Sebagian besar juga merupakan baris pada menu Peralatan dan Pilihan.

- **Memindahkan:** seret sebuah item untuk memindahkannya di atas tanah pada grid 0.5 m (Alt memindahkannya dengan bebas). Tombol panah menggeser pilihan sebesar 0.5 m (dengan Shift, 0.1 m), Page Up dan Page Down menaikkan dan menurunkannya, dan T serta Shift+T memutarnya seperempat putaran. Panel Place menerima koordinat yang tepat dan meluruskan beberapa item.

- **Menambahkan:** P membuka menu Peralatan. Pilih objek pada ubin kelompoknya, atau ketik sebagian nama atau fungsinya di kotak pada bagian atas menu (jika hasil pencarian hanya menyisakan satu objek, Enter mengambilnya), lalu klik pada tanah. Kelompoknya adalah kelompok palet DWSIM, dengan peralatan bawaan dan blok logika, dan operasi unit dari ekstensi yang dimuat DWSIM berada di kelompok kelasnya, seperti pada palet 2D. Objek baru juga muncul pada gambar 2D di samping yang lain.

- **Menghubungkan:** C menampilkan nozel setiap item, hijau untuk keluaran, biru untuk masukan, oranye untuk energi, dan abu-abu untuk yang sedang dipakai. Jika Anda mengklik sebuah nozel lalu nozel item lain, DWSIM menghubungkannya dengan aliran baru; jika Anda mengklik tanah, DWSIM membuat umpan (dari masukan) atau produk (dari keluaran).

- **Menghapus dan mengganti nama:** Delete menghapus pilihan dari flowsheet, dan kolom Tag pada panel Place mengganti nama sebuah item.

- **Editor:** klik ganda (atau Enter) membuka editor item dalam jendela mengambang yang tetap berada di atas tampilan 3D, editor yang sama dengan yang ditampilkan jendela flowsheet.

- **Urungkan:** Ctrl+Z dan Ctrl+Y membatalkan dan mengulangi apa yang Anda lakukan di jendela 3D, langkah demi langkah.

#### Lingkungan

Panel Pengaturan mengatur jam dalam sehari (atau membiarkan satu hari berlalu dalam 4 menit), cuaca, kualitas gambar, dan suara, dan jendela menyimpan pengaturan ini di antara sesi. Pada menu Lingkungan sekitar di bilah kiri, N berpindah antara siang dan malam, W menelusuri cuaca, dan M mematikan dan menyalakan suara.

- **Siang dan malam:** matahari mengikuti jam, dan bulan serta bintang menerangi malam. Pada malam hari lampu tiang menyala, jendela bangunan menyala, dan lampu peringatan merah berkedip di atas setiap item yang lebih tinggi dari 15 m.

- **Cuaca:** cerah, berawan, hujan, badai dengan petir, salju, dan kabut. Hujan menggelapkan dan membasahi tanah, salju memutihkannya, dan angin memiringkan hujan dan salju. Suara sekitar mengikuti jam dan cuaca.

- **Kualitas:** Rendah, Sedang, dan Tinggi menukar detail dengan kecepatan. Sedang dan Tinggi menambahkan ambient occlusion dan bloom, dan Tinggi menambahkan antialiasing, cahaya tidak langsung, dan bayangan yang lebih besar.

- **Bloom dan HDR:** lampu, jendela yang menyala, nyala api, busur las, dan alarm lebih terang daripada tanah yang terkena sinar matahari, sehingga tampak berpendar. Jika layar dan sistem mengaktifkan HDR, opsi tampilan HDR mengirim gambar dalam rentang dinamis tinggi, sehingga cahaya ini bisa lebih terang daripada putih; jika tidak, opsi itu berwarna abu-abu.

- **Logo perusahaan:** Pilih pada baris Logo perusahaan mengambil gambar logo perusahaan Anda (PNG, JPEG, atau WebP, paling baik dengan latar transparan). Orang-orang realistis lalu memakainya di punggung dan di saku dada coverall mereka, dan setiap tangki menampilkannya di sisi dindingnya yang menghadap ke luar pabrik. Kotak Coverall dan Tangki mematikan masing-masing tempat, Hapus menghilangkan logo, dan jendela menyimpan salinan gambar itu di antara sesi.




![Pabrik dan lokasinya yang sama pada pukul 21:00, dengan lampu tiang, jendela yang menyala, dan lampu peringatan yang berpendar.](images/screens_3d/night.jpg)

*Pabrik dan lokasinya yang sama pada pukul 21:00, dengan lampu tiang, jendela yang menyala, dan lampu peringatan yang berpendar.*



#### Pabrik yang hidup

- **Aliran:** garis putus-putus berjalan di sepanjang setiap pipa searah aliran, dengan laju yang mengikuti kecepatan aliran.

- **Simulasi dinamis:** selama simulasi dinamis berjalan, nilai pada pabrik (V) dan kartu item yang dipilih mengikuti simulasi.

- **Alarm dan kesalahan:** jika sebuah pengukur masuk ke alarm, pengukur itu berkedip merah bersama objek yang diukurnya, dan objek yang mengalami kesalahan berubah oranye.

- **Api dan uap:** heater berbahan bakar mengeluarkan asap dari cerobongnya dan berpendar pada pembakarnya, flare menyala dengan api dan asap, dan menara pendingin mengeluarkan kepulan uap.

- **Suara:** pompa berdengung, kompresor dan ekspander mendesing, dan pembakar serta flare menderu. Anda mendengar peralatan di dekat bagian tengah tampilan.

#### Mewarnai pabrik menurut variabel proses

Shift+V, atau Warnai pabrik menurut variabel proses (Colour the plant by a process variable) di menu Lapisan (Layers), mewarnai setiap jalur menurut nilai aliran yang dibawanya: suhu, tekanan, fraksi uap, laju alir massa, kecepatan, densitas, atau fraksi mol atau massa suatu senyawa yang Anda pilih. Jika pabrik diwarnai menurut suhu atau tekanan, peralatan mengambil warna kondisi operasinya, yang dibaca DWSIM dari aliran keluar pertamanya. Dengan variabel lain, peralatan memudar di belakang jalur, dan jalur yang tidak membawa aliran menjadi abu-abu.




![Pabrik yang diwarnai menurut suhu: jalur dan peralatan yang panas berwarna merah, yang dingin berwarna biru, dan panel di kiri bawah menunjukkan skala.](images/screens_3d/colour_temperature.jpg)

*Pabrik yang diwarnai menurut suhu: jalur dan peralatan yang panas berwarna merah, yang dingin berwarna biru, dan panel di kiri bawah menunjukkan skala.*



- **Skala:** suhu dan tekanan berjalan dari biru melalui abu-abu ke merah, dengan abu-abu pada 25 °C dan 1 atm, sehingga Anda dapat membedakan jalur panas dari yang dingin dan tekanan dari vakum dalam sekilas. Variabel lain berjalan dari biru muda ke biru tua. Laju alir massa dimulai pada skala logaritmik, karena laju alir sebuah pabrik sering mencakup beberapa orde besaran, dan kotak Log menyalakan atau mematikan skala itu untuk variabel lain yang tidak bisa negatif.

- **Rentang:** skala berjalan dari nilai terendah sampai tertinggi di pabrik. Jika Anda mengetik batas bawah atau atas di panel, dalam satuan diagram alir, skala mempertahankannya, dan Auto mengembalikannya ke rentang pabrik.

- **Membaca nilai:** saat Anda mengarahkan penunjuk ke sebuah jalur atau item, kartu di bawah penunjuk menambahkan nilainya. Insulasi disembunyikan selama mode menyala, agar Anda dapat melihat warna jalur.

- **Simulasi dinamis:** selama simulasi dinamis berjalan, warna mengikuti nilai baru, dan kecepatannya adalah kecepatan di pipa yang digambar jendela.

- **Penyimpanan dan skrip:** DWSIM menyimpan mode bersama simulasi, dan jendela mengambilnya lagi saat dibuka, juga saat merekam penerbangan (flyby). Dalam skrip, Plant3D.Of(fs).Colour mengatur mode (By, ByFraction, Range, Log, dan Off) dan membaca nilai yang mewarnai setiap jalur (Values).




![Jalur yang diwarnai menurut fraksi mol etanol, dengan peralatan memudar di belakangnya.](images/screens_3d/colour_fraction.jpg)

*Jalur yang diwarnai menurut fraksi mol etanol, dengan peralatan memudar di belakangnya.*



#### Jarak antarperalatan

Tombol X, atau Pemeriksaan jarak antarperalatan di menu Lapisan, memeriksa jarak minimum antarperalatan dan antara peralatan dengan tapak. DWSIM memberi setiap item sebuah kelas berdasarkan operasi unit dan ukurannya (pemanas berapi, kompresor, pompa, reaktor, kolom, bejana, penukar panas, pendingin udara, tangki, penyimpanan bertekanan, flare, menara pendingin, dan pipe rack), dan setiap objek tapak juga mendapat kelas (bangunan berpenghuni, bangunan lain, jalan, dan pagar). Sebuah tabel jarak tipikal antarkelas, yang diambil dari praktik publik, menentukan seberapa jauh keduanya harus berjarak, diukur dari tepi ke tepi pada denah. Jika dua di antaranya lebih dekat dari jarak itu, sebuah garis merah menghubungkan titik-titik terdekatnya, dengan jarak yang ada dan jarak yang diminta tabel.




![Pemeriksaan jarak saat sebuah pompa diseret: garis berwarna amber menunjukkan pasangan yang akan terlalu dekat, dan panel mencantumkan pasangan tersebut serta menyunting tabelnya.](images/screens_3d/spacing.jpg)

*Pemeriksaan jarak saat sebuah pompa diseret: garis berwarna amber menunjukkan pasangan yang akan terlalu dekat, dan panel mencantumkan pasangan tersebut serta menyunting tabelnya.*



- **Saat Anda menyeret:** dalam mode edit, jendela mengukur jarak item yang Anda seret terhadap item di sekitarnya pada setiap frame dan menggambar pasangan yang akan terlalu dekat dengan warna amber. Saat Anda melepaskannya, DWSIM memeriksa pabrik sekali lagi, dan hasil pemeriksaan itulah yang berlaku.

- **Tabel:** panel di kiri bawah mencantumkan pasangan (klik pada pasangan akan membingkainya), mengatur jarak untuk sepasang kelas atau mengembalikannya ke nilai bawaan, dan mengubah kelas item yang dipilih atau mengecualikannya dari pemeriksaan. Jarak tipikal tersebut hanyalah titik awal, jadi gantilah dengan jarak dari perusahaan Anda atau dari standar proyek. Dalam skrip, Plant3D.Of(fs).Spacing mengatur jarak dan kelas, memeriksa pabrik, serta mengekspor dan mengimpor tabel sebagai CSV.

- **Pemeriksaan Diagram Alir:** setelah pabrik ditata di jendela 3D, Pemeriksaan Diagram Alir juga mencantumkan pasangan yang terlalu dekat.

#### Amplop pemeliharaan, area penumpukan, dan landasan crane

Tombol Shift+X, atau Amplop pemeliharaan dan landasan crane di menu Lapisan, menampilkan ruang yang dibutuhkan untuk pemeliharaan pabrik. DWSIM menyediakan sebuah amplop untuk setiap pekerjaan berdasarkan templat dan ukuran item: bundel tabung penukar panas shell and tube dikeluarkan di sisi channel, tabung pendingin udara dikeluarkan sepanjang panjangnya, rotor dan motor pompa atau kompresor dikeluarkan di sisi penggerak, sedangkan internal kolom dan katalis reaktor diturunkan ke zona penurunan di permukaan tanah. Filter mendapat ruang untuk menarik keluar elemennya, dan katup pada jalur berukuran 8 in ke atas mendapat ruang untuk mengangkatnya keluar. Sebuah amplop berwarna hijau jika bebas dan merah jika ada item, jalur, atau bangunan tapak di dalamnya, dan labelnya menyebutkan apa yang menghalangi. Jalur milik item itu sendiri tidak dihitung, karena jalur tersebut terhubung ke nozelnya.




![Lapisan pemeliharaan: amplop pompa dan penukar panas, area penumpukan berwarna amber, dan landasan crane untuk bundel tabung dengan lintasan kait dari landasan ke titik angkat.](images/screens_3d/maintenance.jpg)

*Lapisan pemeliharaan: amplop pompa dan penukar panas, area penumpukan berwarna amber, dan landasan crane untuk bundel tabung dengan lintasan kait dari landasan ke titik angkat.*



- **Area penumpukan:** DWSIM mengusulkan sebuah area penumpukan di samping setiap kelompok peralatan, yang cukup panjang agar bagian terbesar dari kelompok itu dapat dikeluarkan, pada sisi pertama yang bebas. Dalam mode edit, Anda dapat menyeret area penumpukan ke tempat lain, dan DWSIM akan mempertahankannya di sana.

- **Akses:** kendaraan selebar 3 m harus dapat mencapai setiap zona penurunan, bundel, dan area penumpukan dari jalan di tapak, tanpa melewati item, bangunan, pagar, atau dinding. Jika sebuah jalan memotong pagar, titik potong itu menjadi gerbangnya. Jika tapak tidak memiliki jalan, kendaraan datang dari tepi pabrik. Tempat yang tidak dapat dicapai kendaraan berubah menjadi merah.

- **Landasan crane:** setiap pengangkatan berat (bundel tabung, rotor kompresor, internal kolom, atau katalis reaktor) mendapat landasan crane berukuran 8 kali 8 m di lahan bebas yang berada dalam radius kerja crane, 20 m secara bawaan, dan dapat dicapai dari jalan. Garis biru menunjukkan lintasan kait: naik dari landasan, melintas pada ketinggian benda tertinggi di antara landasan dan titik angkat ditambah ruang bebas 3 m, lalu turun ke titik angkat. Sebuah pengangkatan berubah menjadi merah jika ada sesuatu di atasnya, jika ayunan itu lebih tinggi daripada kait tertinggi crane (40 m secara bawaan), atau jika landasan berada di luar radius kerja. Anda dapat menyeret landasan ke tempat lain dalam mode edit. DWSIM tidak memeriksa kapasitas crane, karena DWSIM tidak mengetahui berat peralatan.

- **Panel:** panel di kiri bawah mencantumkan lebih dahulu tempat-tempat yang membutuhkan ruang atau akses. Jika Anda memilih sebuah amplop, Sisi lain memutarnya ke sisi lain itemnya, dan Kecualikan mengeluarkannya dari pabrik jika tim mengerjakan pekerjaan itu dengan cara lain. Daftar di sebelahnya mengembalikan amplop yang telah Anda kecualikan, dan radius kerja crane serta kait tertingginya diatur di bawahnya.

- **Skrip dan asisten:** Plant3D.Of(fs).Maintenance mencantumkan amplop, area penumpukan, akses, dan landasan crane, serta memutar, mengecualikan, dan menempatkannya. Asisten AI membaca dan mengubah hal yang sama melalui alat spacing, maintenance, dan maintenance_edit miliknya.

- **Lokasi milik jendela:** selama jendela menggambar lokasi miliknya sendiri (pagar, jalan, ruang kontrol, dan kendaraan) karena Anda belum mengadopsi lokasi, DWSIM memperhitungkan lokasi itu untuk area penumpukan, akses, dan landasan crane, sama seperti lokasi yang Anda adopsi.

#### Mengukur dan kotak potong

Tombol Shift+M, atau Ukur antara dua titik pabrik di menu Lapisan, melakukan pengukuran pada pabrik. Klik tempat pengukuran dimulai dan tempat pengukuran berakhir: setiap klik menempatkan sebuah titik pada permukaan di bawah penunjuk (sebuah item, jalur, struktur, atau bangunan tapak, atau tanah jika tidak ada benda lain di sana). Jendela menggambar jarak beserta kaki horizontal dan vertikalnya, dan panel di kiri bawah memberikan kedua titik dalam sistem koordinat pabrik, jaraknya, bagian horizontalnya beserta komponen timur dan utaranya, serta selisih ketinggiannya. Klik ketiga memulai pengukuran baru, dan Esc atau klik kanan mengakhiri pengukuran.




![Pengukuran antara platform katup dan pengendali level: jarak, kaki horizontal dan vertikalnya, serta kedua titik di panel.](images/screens_3d/measure.jpg)

*Pengukuran antara platform katup dan pengendali level: jarak, kaki horizontal dan vertikalnya, serta kedua titik di panel.*



Tombol Shift+S, atau Kotak potong di menu Lapisan, memotong pabrik dengan sebuah kotak, sehingga Anda dapat melihat bagian dalam sebuah unit, satu tingkat struktur, atau pipa di balik bejana. Kotak itu mula-mula mengelilingi seluruh pabrik, dan panel menggeser masing-masing dari keenam sisinya. Sesuaikan dengan pilihan menempatkan kotak di sekeliling peralatan yang dipilih, 2 m di luarnya, dan Seluruh pabrik mengembalikannya ke sekeliling pabrik. Jendela memotong bagian-bagian itu di kartu grafis dan mewarnai bagian dalamnya dengan oranye, sehingga bejana atau pipa yang terpotong tampak pejal. Label dan bagian yang memiliki material sendiri, seperti kaca dan orang, hanya tampil selama berada di dalam kotak, dan awan titik dipotong dengan kotak yang sama. Selama kotak aktif, pengukuran hanya mengenai apa yang ditampilkan kotak, dan kotak mengikuti perubahan pabrik sampai Anda menonaktifkannya.




![Pabrik yang dipotong pada 2.5 m oleh kotak potong: bejana dan pipa menampilkan bagian dalamnya dengan warna oranye.](images/screens_3d/section.jpg)

*Pabrik yang dipotong pada 2.5 m oleh kotak potong: bejana dan pipa menampilkan bagian dalamnya dengan warna oranye.*



#### Mengekspor pabrik

Ekspor pabrik di bilah bawah menulis pabrik ke sebuah file untuk program lain, atau untuk orang yang tidak memiliki DWSIM. Secara bawaan, file disimpan di samping simulasi, dan Anda memilih salah satu dari tiga format:

- **Model 3D (glTF, .glb):** pabrik sebagaimana digambar, dengan peralatan, jalur, pipe rack, insulasi, model pabrik, struktur, dan tapaknya. Setiap item dan jalur menjadi sebuah node yang dinamai menurut tag-nya, dan node itu membawa jenisnya serta nilai-nilai kartunya sebagai extras glTF. Blender, penampil web, mesin game, dan PowerPoint dapat membacanya.

- **Model IFC 4 (.ifc):** setiap item dan jalur menjadi elemen IFC sesuai jenisnya (pompa, kompresor, penukar panas, tangki, katup, atau segmen pipa, dan jika bukan salah satunya, sebuah proxy), dengan segitiganya dalam meter pada sistem koordinat pabrik, warnanya, dan sebuah property set bernama DWSIM yang berisi tag, jenis, dan nilai-nilai kartunya. Pipe rack, struktur, dan bangunan tapak masuk sebagai proxy. Navisworks, Revit, BIMcollab, dan penampil IFC lainnya dapat membukanya.

- **Halaman web untuk peramban apa pun (.html):** satu file yang berisi pabrik dan penampil kecilnya sendiri, yang terbuka di peramban apa pun tanpa DWSIM dan tanpa jaringan. Seret untuk memutar pabrik, seret dengan tombol kanan untuk menggesernya, dan gunakan roda tetikus untuk memperbesar atau memperkecil. Jika Anda mengklik sebuah item, halaman menampilkan kartunya.




![Halaman web hasil ekspor di peramban: klik pada V-200 menampilkan kartunya.](images/screens_3d/web_page.jpg)

*Halaman web hasil ekspor di peramban: klik pada V-200 menampilkan kartunya.*



Dalam skrip, Plant3D.Of(fs).Export(path) menulis file yang sama tanpa membuka jendela, menurut ekstensi path, dan asisten AI melakukannya dengan alat dwsim_3d_export miliknya.

Pohon, kendaraan, dan orang di sekitar pabrik tidak dimasukkan ke dalam GLB dan halaman web, karena membuat berkas beberapa kali lebih besar. Jika Anda menginginkannya, centang **Sertakan pohon, kendaraan, dan orang di sekitar pabrik** di dialog simpan. Menu CAD pada flowsheet memiliki ekspor yang sama sebagai **Ekspor Pabrik 3D (GLB, IFC, Halaman Web)**, dan dialog simpannya menawarkan setiap format dengan atau tanpa lingkungan sekitar. DWSIM menulis berkas di latar belakang dan memberi tahu di log saat berkas siap.

#### Urutan konstruksi (4D)

Tombol Shift+C, atau **Urutan konstruksi (4D)** di menu Lapisan, menampilkan pabrik pada suatu tanggal selama konstruksinya. DWSIM mengusulkan urutan dalam enam tahap selama periode konstruksi: periode dari analisis tekno-ekonomi (TEA) jika flowsheet memilikinya, atau 24 bulan jika tidak.

- **Persiapan lahan dan fondasi:** dari awal sampai 20 % periode: lokasi, bangunannya, dan properti pelengkapnya.

- **Struktur baja dan rak pipa:** dari 12 % sampai 40 %: rak pipa dan struktur akses.

- **Pemasangan peralatan:** dari 30 % sampai 62 %: peralatan satu per satu, dimulai dari yang terbesar.

- **Perpipaan dan instrumen:** dari 45 % sampai 82 %: jalur setelah peralatan yang dihubungkannya, lalu katup kendali dan instrumen.

- **Insulasi dan pengecatan:** dari 72 % sampai 92 %: insulasi.

- **Komisioning:** dari 90 % sampai akhir.

Slider pada panel memilih hari, dan **Putar** menjalankannya maju dengan kecepatan satu minggu, satu bulan, atau tiga bulan per detik. Item yang sudah selesai tampil seperti biasa, peralatan yang sedang dibangun dikelilingi kotak oranye yang tembus pandang, jalur yang sedang dibangun berwarna oranye, dan item yang belum dimulai disembunyikan. Panel menampilkan tanggal, tahap, porsi peralatan dan jalur yang sudah selesai, dan jika flowsheet memiliki analisis TEA, panel juga menampilkan biaya sampai tanggal itu. Perhitungan biaya menyebarkan harga beli setiap peralatan ke hari-hari pembangunannya, dan sisa modal ke tahap-tahap lain menurut panjangnya. Tabel pada panel mengubah tahap, awal, dan durasi sebuah item, sedangkan **Kembali ke tanggal DWSIM** dan **Atur ulang urutan** mengembalikan sebuah item atau seluruh urutan ke nilai DWSIM; setiap perubahan menjadi satu langkah undo. Awal dan durasi konstruksi berada di bagian atas panel.




![Pabrik pemisahan dua tahap pada hari pertama tahun kedua konstruksinya: V-200 sedang dipasang dan tiga jalur sedang dipasangi pipa.](images/screens_3d/construction.jpg)

*Pabrik pemisahan dua tahap pada hari pertama tahun kedua konstruksinya: V-200 sedang dipasang dan tiga jalur sedang dipasangi pipa.*



Dalam skrip, Plant3D.Of(fs).Construction memberikan rencana beserta tanggal dan biayanya, serta mengubah awal, durasi, sebuah tahap, atau sebuah item; asisten AI melakukan hal yang sama dengan alat konstruksinya.

#### Realitas virtual

Anda dapat menjelajahi pabrik sebagai operator lapangan dengan headset VR untuk PC, seperti Meta Quest dengan Link atau Air Link, Valve Index, HTC Vive, atau headset Windows Mixed Reality. Jalankan terlebih dahulu runtime OpenXR headset tersebut (SteamVR atau aplikasi Meta Quest Link) dan atur runtime itu sebagai runtime aktif. Lalu pilih **CAD \> Jelajahi Pabrik dalam VR (DWSIM 3D)** di DWSIM. Jika jendela 3D sudah terbuka untuk flowsheet tersebut, DWSIM menutupnya dan membukanya kembali dalam VR, karena headset dimulai bersama jendela. Anda mulai di pintu ruang kendali, seperti operator lapangan di layar, dan kit alat pelindung diri terbuka di tablet. Kontroler menggantikan tombol keyboard:

- **Stik kiri:** berjalan ke arah pandangan Anda, dan berlari jika Anda menekannya.

- **Stik kanan:** memutar Anda 30 derajat ke kiri atau ke kanan. Jika Anda mendorongnya ke depan, stik ini membidikkan busur teleportasi, dan Anda melompat ke ujung busur saat Anda melepaskannya.

- **Pelatuk kanan:** menunjuk sebuah item dan menampilkan kartunya di atas pergelangan tangan kiri Anda.

- **A:** menggunakan apa yang ada di dekat Anda: memegang katup, membaca penunjuk, dan menaiki atau meninggalkan tangga vertikal.

- **B:** melepaskan katup atau menutup panel yang sedang terbuka.

- **X:** membuka radio.

- **Y atau tombol menu:** menampilkan atau menyembunyikan tablet di tangan kiri Anda.

Selama Anda memegang katup, stik kanan membuka dan menutupnya. Saat Anda membaca penunjuk, papan angka muncul di tablet, dan Anda mengetikkan hasil bacaan dengan penunjuk kanan dan pelatuk. Tablet memuat panel-panel jendela, sehingga radio, kit, dan menu bekerja dalam VR dengan cara yang sama seperti di layar. Dalam VR, jendela memakai kualitas paling tinggi sedang, sehingga headset dapat mempertahankan laju bingkainya. Jika headset tidak mau mulai, jendela menjelaskan alasannya dan tetap tampil di layar.




![Operator lapangan dalam VR di samping V-200, dengan kartu bejana di atas pergelangan tangan kiri.](images/screens_3d/vr.jpg)

*Operator lapangan dalam VR di samping V-200, dengan kartu bejana di atas pergelangan tangan kiri.*



#### Ruang kendali, putaran, dan pemeliharaan

Anda dapat membangun ruang kendali dari kategori Bangunan (*Buildings*) pada menu Lokasi (lihat Membangun lokasi, di bawah). Dari waktu ke waktu seorang operator atau insinyur keluar dari ruang itu, mengunjungi dua sampai empat unit (yang beralarm lebih dahulu), berhenti di setiap unit untuk menulis catatan tentang alarm, kesalahan, atau nilai utamanya, lalu berjalan kembali. Kru pemeliharaan juga keluar, memasang kerucut dan pita di sekitar sebuah unit, dan mengelas, menggerinda, memalu, atau mengencangkan baut di sana untuk beberapa waktu, dengan percikan api dan suara, sementara orang kedua berjaga api selama tukang las bekerja. K, atau baris terakhir menu Lokasi, menampilkan panel berisi catatan dan pekerjaan terbaru.

Orang-orangnya memiliki beragam warna kulit, dan mereka mengenakan alat pelindung yang dibutuhkan pekerjaannya: semua orang memakai helm pengaman (putih untuk insinyur), kacamata pengaman, sarung tangan, dan rompi berdaya lihat tinggi, tukang las menambahkan topeng las dan celemek kulit, siapa pun yang menggerinda menambahkan pelindung wajah, dan siapa pun yang menggerinda atau memalu menambahkan penutup telinga.

Orang-orang yang berpatroli adalah tim pabrik, yang disimpan DWSIM bersama flowsheet. Sebuah flowsheet dimulai dengan empat orang, Carlos Lima, Ana Ribeiro, Daniel Wagner, dan Nicolas Spogis, satu untuk setiap karakter realistis, dan panel patroli (K) mencantumkan mereka. Di sana Anda dapat mengganti nama seseorang, mengubah perannya (operator, mekanik, atau insinyur), karakternya, dan warna coverall-nya, menambah orang, atau menghapusnya. Orang yang sedang di luar tidak keluar lagi sampai ia kembali.

Baris Inspeksi pada panel mengirim seseorang untuk menginspeksi semua unit atau unit yang dipilih. Orang itu mendatanginya sesuai urutan jalan, menulis catatan di setiap unit, dan setelah kembali ke dalam mengirim laporan ke DWSIM: catatan, keadaan, dan nilai setiap unit, waktu, serta jarak yang ditempuh. DWSIM menyimpan 50 laporan terakhir bersama flowsheet. FluentAPI melakukan hal yang sama dengan Plant3D.Of(flowsheet).Crew: Inspect menjalankan inspeksi di jendela yang terbuka dan menunggu laporannya, atau langsung menghitungnya saat jendela tidak terbuka, dan Reports membaca laporan-laporannya. DWSIM Assistant memiliki alat dwsim_3d_crew, dwsim_3d_crew_edit, dwsim_3d_crew_inspect, dan dwsim_3d_crew_inspections.

#### Di dalam ruang kendali

Ruang kendali lokasi memiliki bagian dalam yang dapat Anda masuki dan gunakan untuk bekerja. Bangunannya memiliki ruang utama, ruang peralatan dengan rak server dan kabinet PLC, sebuah pantri, dua toilet, dan koridor yang menghubungkan semuanya. Ruang utama memiliki meja operator di sepanjang tiga dinding dan membiarkan bagian tengahnya kosong, seperti ruang kendali pabrik dengan beberapa unit. Dinding keempat memuat pintu, jam, dan layar kamera keamanan, dan deretan jendela tinggi menghadap ke pabrik di atas meja-meja.




![Ruang kendali lokasi, dengan pabrik di sampingnya.](images/screens_3d/room_building.jpg)

*Ruang kendali lokasi, dengan pabrik di sampingnya.*



**Masuk dan duduk:** Masuk ke ruang kendali dan Duduk di meja Anda, pada menu Ruang kendali di bilah bawah, membawa sosok mode berjalan ke pintu masuk bangunan atau ke meja yang kosong. Ketika Anda masuk, pintu terbuka, kamera hanya melihat bagian dalam, dan ruangan memiliki pencahayaannya sendiri. Di meja yang kosong, E untuk duduk dan tampilan berpindah ke mata operator. Tombol kanan mouse memutar kepala, dan E atau Esc untuk berdiri lagi.

**Monitor:** setiap meja bertanggung jawab atas satu area pabrik. DWSIM membagi operasi unit, menurut urutan aliran material melaluinya, menjadi area sebanyak jumlah meja, dan meja yang melebihi jumlah unit memantau seluruh flowsheet. Pada meja dengan empat monitor, dua menampilkan area meja tersebut, satu menampilkan seluruh flowsheet, dan satu menampilkan tren area tersebut, seperti yang digambar DWSIM. Klik pada sebuah monitor membawanya ke tampilan dekat: kemudian klik memilih objek di bawah penunjuk, klik ganda membuka editornya di DWSIM, seret menggeser tampilan, roda mouse memperbesar atau memperkecil, Home membingkai layar kembali, dan Esc kembali ke meja. Jendela hanya meminta kepada DWSIM monitor yang terlihat oleh kamera, dengan ukuran yang dimilikinya di layar.




![Ruang utama ruang kendali, dengan para operator di meja mereka dan supervisor shift.](images/screens_3d/room_main.jpg)

*Ruang utama ruang kendali, dengan para operator di meja mereka dan supervisor shift.*



**Kamera keamanan:** layar pada dinding depan menampilkan objek Kamera Keamanan (*Security Camera*) milik lokasi (kamera pada tiang 6 m, dalam kategori Keselamatan pada menu Lokasi). Jika lokasi tidak memiliki kamera, jendela menempatkan satu kamera di samping setiap area meja, yang menghadap ke area tersebut. Jika kamera lebih banyak daripada layar, layar terakhir menampilkan empat kamera sekaligus, dan nama setiap kamera serta waktu ditampilkan di atas gambarnya.




![Layar kamera keamanan pada dinding depan ruang utama.](images/screens_3d/room_cameras.jpg)

*Layar kamera keamanan pada dinding depan ruang utama.*



**Tata letak:** Tata letak ruang kendali, pada menu Ruang kendali, mengatur jumlah meja (1 sampai 12), unit pada plat setiap meja, jumlah monitor setiap meja (2 sampai 4), dan kisi layar kamera. Terapkan menyimpan tata letak tersebut dalam flowsheet, dan bangunan menyesuaikan ukurannya.




![Tata letak ruang kendali, dari menu Ruang kendali.](images/screens_3d/room_arrangement.jpg)

*Tata letak ruang kendali, dari menu Ruang kendali.*



**Ukuran dan orang:** ukurannya mengikuti nilai acuan ergonomis. Ruang utama memiliki setidaknya 9 m² untuk setiap meja, tinggi meja 0.74 m, dan monitor berada sekitar 0.88 m dari mata orang yang duduk. Pada tumpukan 2 x 2, baris atas miring ke arah mata, dan meja dengan dua atau tiga monitor menjaga semuanya di bawah garis pandang. Operator duduk di meja, seseorang berdiri di dekat mesin kopi, dan supervisor shift berjalan di belakang meja. Di dalam ruang kendali, orang-orangnya selalu realistis, apa pun gaya jendelanya. Pada malam hari, lampu ruangan meredup sedikit.

#### Menyusuri pabrik

F2, atau ikon pejalan pada bilah bawah, menempatkan seseorang di pabrik, terlihat dari belakang: W, A, S, dan D (atau tombol panah) untuk berjalan, Shift untuk berlari, tombol kanan mouse memutar tampilan, roda mendekatkan kamera, dan Esc untuk keluar. Peralatan, objek lokasi di permukaan tanah, dan pagar menghalangi jalan, sedangkan pipa di rak lewat di atas kepala. Orang itu keluar dari pintu ruang kendali, dan jika ada dinding di belakangnya, kamera mendekat.

Mode berjalan adalah operator lapangan pada Simulator Pelatihan Operator: dengan mode ini, peserta latihan memutar katup dan membaca penunjuk di pabrik, berbicara dengan ruang kendali melalui radio, dan mengenakan alat pelindung. Baris Stasiun lapangan pada panel Pengaturan memungkinkan jendela 3D seorang operator lapangan di komputer lain terhubung ke simulasi. Bagian tentang Simulator Pelatihan Operator (*Operator Training*) menjelaskan semuanya.

#### Video terbang lintas

B, atau ikon drone pada bilah bawah, memulai terbang lintas: kamera terbuka pada seluruh pabrik, terbang ke setiap unit menurut urutan material melewatinya (dari umpan ke produk), mengitarinya sementara sebuah kartu menampilkan tag, jenis, dan nilai utamanya, lalu berakhir pada seluruh pabrik lagi. B atau Esc menghentikannya. Perhentian terbang lintas (*Flyby stop*), pada panel Pengaturan, mengatur berapa detik kamera tinggal di setiap unit, agar kartu dapat dibaca.

CAD \> Rekam Video Terbang Lintas 3D (*CAD Tools \> Record 3D Flyby Video*) merekam terbang lintas pada 1920 x 1080 dan menyimpannya di samping simulasi. Jika ffmpeg terpasang dan ada di path, videonya berupa file MP4; jika tidak, berupa file AVI.

#### Membangun lokasi

U, atau ikon Lokasi pada bilah kiri, membuka menu Lokasi (*Site*), seperti pada game pembangun kota, untuk lokasi di sekitar pabrik, dan lokasi dibangun dalam mode edit. Kategorinya adalah Bangunan, Jalan dan perkerasan, Pagar dan pembatas, Alam, Kendaraan, Keselamatan, dan Utilitas, dengan 60 jenis objek seluruhnya, mulai dari ruang kendali, gudang, dan gardu listrik sampai jalan, tempat parkir, pagar, pohon, batu, hidran kebakaran, pancuran keselamatan, tiang lampu, tangki, dan turbin angin. Dua kategori lagi memuat objek Anda sendiri dan kuas medan. Ketika mouse melewati sebuah kategori, ubinnya terbuka di samping menu, masing-masing dengan gambar objek, nama, dan perkiraan biayanya.

- **Menempatkan:** ketika Anda mengklik sebuah ubin, bayangan objek mengikuti mouse pada grid 1 m. Bayangan berwarna hijau di tempat objek muat dan merah di tempat objek akan berdiri di atas peralatan atau objek lain. R memutarnya, V menampilkan rupa berikutnya (pohon, batu, dan banyak bangunan memiliki beberapa rupa), dan klik membangunnya.

- **Jalur:** jalan, jalan setapak, pagar, dinding, pagar tanaman, dan deretan pohon digambar dengan menyeret, atau dengan mengklik titik-titiknya dan mengakhirinya dengan klik ganda atau Enter. Shift menahan jalur pada langkah 45 derajat.

- **Area:** perkerasan, kerikil, rumput, hutan kecil, tempat parkir, dan tanggul tangki digambar sebagai persegi panjang dengan menyeret, atau sebagai kontur dengan mengklik sudut-sudutnya.

- **Mengubah:** seret objek yang sudah dibangun untuk memindahkannya, T memutarnya, Del membongkarnya, dan Ctrl+Z membatalkan setiap langkah. Bongkar (*Demolish*), pada menu Lokasi, adalah buldoser yang menyingkirkan apa yang Anda klik, atau semua yang disentuh persegi panjang yang diseret, dan tidak menyentuh peralatan.

- **Lokasi otomatis:** sampai Anda membuka sebuah kategori pada menu Lokasi untuk pertama kalinya, jendela menggambar pagar, jalan, mobil, dan hutan kecil di sekitar pabrik dengan sendirinya. Ketika Anda membukanya, semua itu menjadi objek yang dapat Anda pindahkan atau bongkar seperti apa pun yang Anda bangun.

- **Contoh:** contoh yang disertakan dengan DWSIM, dan banyak kasus pada Pustaka Kasus (*Case Library*), sudah memiliki lokasi yang dibangun di sekitar pabrik, dengan ruang kendali, gedung administrasi, bengkel, gardu listrik, pos jaga, tempat parkir, dan hutan kecil, sehingga contoh itu terbuka pada jendela 3D sebagai pabrik yang lengkap.

Objek naik dari dalam tanah dengan debu ketika dibangun dan tenggelam ketika dibongkar, dengan suara yang mengikuti pengaturan suara. Lokasi disimpan dalam file simulasi.




![Menu Lokasi dengan kategori Bangunan terbuka. Baris Anggaran lokasi menyebutkan biaya lokasi sejauh ini.](images/screens_3d/site_menu.png)

*Menu Lokasi dengan kategori Bangunan terbuka. Baris Anggaran lokasi menyebutkan biaya lokasi sejauh ini.*



#### Medan

Medan (*Terrain*), kategori terakhir menu Lokasi, membentuk tanah dengan kuas dalam tiga ukuran: Tinggikan, Turunkan, Ratakan (ke ketinggian tempat Anda menekan), Haluskan, Kolam (yang menggali cekungan dan mengisinya dengan air), dan Keringkan. Tahan tombol kiri dan gerakkan di atas tanah. Landasan pabrik (peralatan, alas beton, dan kerikil di sekitarnya) tetap datar, dan cincin kuas berubah merah di atasnya. Tanah berubah dari rumput menjadi tanah gundul pada lereng yang curam, dan bangunan, pohon, jalan, dan pagar mengikuti tanah di tempatnya berdiri.




![Lokasi yang dibangun di sekitar pabrik: ruang kendali, gedung administrasi, jalan akses, tempat parkir, kolam, dan hutan kecil.](images/screens_3d/site.jpg)

*Lokasi yang dibangun di sekitar pabrik: ruang kendali, gedung administrasi, jalan akses, tempat parkir, kolam, dan hutan kecil.*



#### Objek Anda sendiri

Kategori Objek saya (*My objects*) pada menu Lokasi memuat model 3D yang Anda bawa sendiri, seperti pohon, kendaraan, atau bangunan yang dibeli dari toko model. Ubin Impor... membaca file dalam format yang sama dengan model pabrik: glTF, GLB, FBX, OBJ, STL, PLY, 3D DWF, dan IFC, serta STEP, IGES, Rhino, dan FreeCAD melalui SolidCraft. DWSIM menegakkan model pada alasnya, menebak satuannya dari ukurannya jika file tidak memberikannya, dan menyimpannya di pustaka pada folder data pengguna Anda, dengan gambar untuk ubinnya. Nama file memberi objek namanya dan sebuah kategori: pohon termasuk alam, truk termasuk kendaraan, dan yang lain termasuk utilitas.

Setelah sebuah objek berada di pustaka, Anda menempatkan, memutar, memindahkan, dan membongkarnya seperti yang lain, dan objek itu juga muncul di antara objek kategorinya. Klik kanan pada ubinnya membuka panel tempat Anda mengubah nama, kategori, biaya, dan tingginya, atau mengeluarkannya dari pustaka; model diskalakan ke tinggi yang baru dengan sama rata ke segala arah. Kategori menentukan baris anggaran, dan baris Analisis Tekno-Ekonomi (*Techno-Economic Analysis*), tempat biaya dimasukkan, dan biaya tetap nol sampai Anda memberikannya.

Simulasi hanya menyimpan nama, ukuran, biaya, dan sidik jari setiap objek yang dipakainya, dan tidak pernah menyimpan modelnya, karena lisensi model yang dibeli jarang mengizinkan Anda meneruskannya. Jika simulasi dibuka pada komputer yang pustakanya tidak memiliki objek itu, jendela menggambar kotak tembus pandang seukuran objek dengan tanda tanya, dan anggaran tetap menghitungnya.

Model yang terperinci dapat memiliki jutaan segitiga. Jika sebuah objek kecil di layar, jendela menggambar gambarnya sebagai gantinya, sehingga hutan kecil dengan pohon semacam itu murah jika dilihat dari jauh. Jika dilihat dari dekat, banyak salinan model yang berat tetap memperlambat jendela, dan pesan impor menyebutkannya jika sebuah model memiliki lebih dari 300 000 segitiga.




![Kategori Objek saya pada menu Lokasi, dengan ubin Impor... dan sebuah pohon yang diimpor.](images/screens_3d/site_my_objects.png)

*Kategori Objek saya pada menu Lokasi, dengan ubin Impor... dan sebuah pohon yang diimpor.*



#### Anggaran lokasi, TEA, dan LCA

Setiap jenis objek memiliki perkiraan biaya (per buah, per meter, atau per meter persegi) dalam dolar AS tahun 2026, yang ditampilkan pada ubinnya sebelum Anda membangunnya. Baris Anggaran lokasi pada menu Lokasi menampilkan biaya seluruh lokasi, dan klik padanya membuka panel berisi jumlah dan biaya setiap kategori, pekerjaan tanah (volume tanah yang dipindahkan oleh kuas medan), dan CO2 yang terkandung dalam beton, baja, dan aspal lokasi serta dalam solar untuk pekerjaan tanah. Ini adalah perkiraan kasar untuk perencanaan, dan tidak menggantikan penawaran harga.

DWSIM menyimpan ringkasan lokasi dalam simulasi, dan dua alat pada DWSIM Plus (Patreon) dapat memakainya:

- **Analisis Tekno-Ekonomi:** sebuah opsi pada tab Biaya modal (*Capital cost*) mengambil Auxiliary Buildings (bangunan lokasi), Site Preparation (jalan, perkerasan, pagar, alam, dan pekerjaan tanah), dan butir Site Facilities (keselamatan, utilitas, dan kendaraan) dari lokasi, disesuaikan dengan tanggal, lokasi, dan mata uang kasus, sebagai pengganti persentase biaya peralatan yang dibeli. Kolom Persentase dari menampilkan 3D site pada baris-baris ini, dan menonaktifkan opsi mengembalikan persentase.

- **Penilaian Siklus Hidup:** sebuah opsi menambahkan konstruksi lokasi ke inventaris sebagai beton, baja, aspal, dan solar pekerjaan tanah yang dibutuhkannya, disebar selama umur lokasi yang Anda atur (secara bawaan 20 tahun).

Kedua opsi nonaktif secara bawaan, dan hanya tersedia jika simulasi memiliki lokasi yang dibangun pada jendela 3D.




![Tab Biaya modal pada Analisis Tekno-Ekonomi dengan opsi aktif: Site Preparation, Auxiliary Buildings, dan Site Facilities berasal dari lokasi yang dibangun pada jendela 3D.](images/screens_3d/tea_site.png)

*Tab Biaya modal pada Analisis Tekno-Ekonomi dengan opsi aktif: Site Preparation, Auxiliary Buildings, dan Site Facilities berasal dari lokasi yang dibangun pada jendela 3D.*



#### Platform, Tangga Vertikal, dan Tangga

DWSIM menggambar akses yang digunakan operator untuk mencapai bagian-bagian pabrik. Bejana vertikal yang lebih tinggi dari 8 m mendapat cincin platform setiap 6 m, lengkap dengan pegangan tangan, rel tengah, dan papan kaki, serta tangga vertikal bersangkar dari permukaan tanah. Jika roda tangan katup manual berada lebih tinggi dari 1.83 m di atas permukaan tanah dan tidak terjangkau oleh platform, DWSIM menambahkan platform di bawah roda tangan itu, dengan roda tangan berjarak 300 mm di dalam tepinya. Jalur naiknya berupa tangga jika katup itu mengatur aliran (katup globe atau katup sudut) karena sering dioperasikan, dan berupa tangga vertikal untuk katup lainnya, dengan sangkar pengaman di atas 3 m (ISO 14122).

Ketika roda tangan atau tuas berada di atas kepala bejana yang memiliki cincin, platform bertumpu pada bejana dan menjorok di atas cincin tertingginya, tempat sebuah tangga vertikal pendek dimulai. Operator menaiki tangga vertikal bersangkar milik bejana sampai cincin itu lalu tangga pendek tersebut, sehingga satu bagian tangga tidak naik lebih dari 10 m (ISO 14122-4).




![Operator dalam mode berjalan menaiki tangga vertikal bersangkar pada sebuah kolom, dengan cincin-cincin platform di atasnya.](images/screens_3d/access_climb.jpg)

*Operator dalam mode berjalan menaiki tangga vertikal bersangkar pada sebuah kolom, dengan cincin-cincin platform di atasnya.*



**Memanjat:** dalam mode berjalan, E di kaki tangga vertikal atau di atas platform akan menaiki tangga itu. W memanjat dengan kecepatan 0.45 m/s dan S turun, pemanjatan berhenti di setiap platform, dan E melangkah keluar di sana atau di kaki tangga. Operator berjalan naik dan turun pada tangga dan berjalan di atas cincin serta platform, dan pagar pengaman menahan operator kecuali di tempat tangga vertikal atau tangga tiba. Katup atau alat ukur dapat dijangkau pada ketinggian dari 0.6 m di bawah kaki hingga 2.4 m di atasnya.

**Menggambar akses Anda sendiri:** jika Anda mengimpor model pabrik atau membangunnya, kategori Akses (*Access*) pada menu Lokasi (*Site*) memiliki alat-alat untuk platformnya. Platform menggambar platform sebagai garis luar: klik sudut-sudutnya dan akhiri dengan klik ganda atau Enter. PgUp dan PgDn mengubah ketinggiannya, klik pada model mengambil ketinggian titik yang Anda klik, dan klik pada roda tangan menempatkan platform pada ketinggian yang menjangkau roda tangan itu. Tangga vertikal (*Ladder*) memasang tangga vertikal di tepi platform, turun ke lantai di bawahnya, dengan sangkar pengaman di atas 3 m. Tangga (*Stairway*) memasang tangga di sebuah tepi, dan \[ serta \] mengubah kemiringannya dari 30 hingga 45 derajat. Sunting (*Edit*) mengubah pelindung, nama, ketinggian, atau sangkar pengaman suatu item, atau menghapusnya. Pada model yang diimpor, platform hanyalah data di atas bajanya: platform itu memberikan lantai, pemanjatan, dan studi, dan garis luar menampilkannya selama Anda menyunting.




![Platform yang digambar sebagai garis luar dengan alat Platform dari kategori Akses.](images/screens_3d/access_platform.jpg)

*Platform yang digambar sebagai garis luar dengan alat Platform dari kategori Akses.*



**Usulan dan pengenalan:** jika flowsheet memiliki model yang diimpor atau akses buatan pengguna, DWSIM tidak menambahkan platform dengan sendirinya. Usulan (*Proposals*) mendaftar katup yang belum terjangkau oleh suatu akses, dengan sebuah platform untuk masing-masing, dan Anda menerima atau membuang setiap usulan. Cari di model (*Find in the model*) membaca model yang diimpor serta bidang-bidang awan titik, lalu menemukan platform (pelat datar yang lebih tinggi dari 0.5 m dengan luas lebih dari 1 m²), tangga vertikal (pasangan rel dengan anak tangga, beserta sangkarnya), dan tangga (balok tepi dengan pijakan). Anda menyimpan atau membuang apa yang ditemukannya. Kelas-kelas pada berkas IFC dan nama-nama pada pohon E3D membantu jika bentuknya saja tidak menentukan.




![Platform yang diusulkan DWSIM pada katup-katup yang belum terjangkau oleh suatu akses.](images/screens_3d/access_proposals.jpg)

*Platform yang diusulkan DWSIM pada katup-katup yang belum terjangkau oleh suatu akses.*



**Disimpan bersama flowsheet:** akses buatan pengguna disimpan dalam flowsheet beserta sumber setiap itemnya: digambar oleh pengguna, diterima dari usulan, ditemukan di model yang diimpor, atau ditemukan di awan titik. Studi bekerja di ketinggian pada PrHA membaca semuanya, bersama dengan akses yang digambar DWSIM.

#### Sistem Pelepasan

Kategori Pelepasan (*Relief*) pada menu Lokasi menggambar sistem pelepasan yang dibutuhkan pabrik, berdasarkan penapisan menurut API 520 dan API 521. Setiap bejana, drum, kolom, dan tangki bertekanan mendapat katup pelepas tekanan yang disetel pada tekanan desainnya, yaitu nilai yang lebih besar antara tekanan operasi ditambah 10 % dan ditambah 1.7 bar (gauge), kecuali jika Anda mengetikkan nilai sendiri. Bebannya adalah nilai yang lebih besar antara beban kebakaran, dari luas permukaan basah hingga 7.6 m di atas permukaan tanah, dan beban keluaran uap yang tersumbat, dan orifisnya adalah huruf API 526 yang diminta oleh API 520. Fluida yang terbakar atau beracun dialirkan ke flare, sedangkan air, nitrogen, oksigen, argon, karbon dioksida, helium, dan udara dialirkan ke atmosfer. Tangki atmosferik bernapas melalui katup tekanan dan vakum (API 2000), sehingga tidak mendapat katup pelepas tekanan.

**Panel:** Sistem pelepasan (*Relief system*) membuka panel. Panel ini memiliki sakelar yang menggambar sistem itu di pabrik, sebuah kalimat tentang flare, rentang jenis flare, dan satu baris untuk setiap katup yang memuat peralatannya, tekanan setelannya (ketikkan tekanan Anda di sana), bebannya, kasus yang menentukan, orifisnya, dan tujuan pelepasannya. Sebuah katup dapat dikecualikan.




![Panel sistem pelepasan, dengan katup-katup pabrik dan flare yang dibutuhkannya.](images/screens_3d/relief_panel.png)

*Panel sistem pelepasan, dengan katup-katup pabrik dan flare yang dibutuhkannya.*



**Di pabrik:** setiap katup berdiri pada pipa tegak di atas peralatannya, dengan tuas pengangkatnya, sehingga akses pabrik menjangkaunya. Pipa cabang turun 1 banding 100 menuju header, dan header berjalan di atas rak pipa serta turun 1 banding 500 menuju knock-out drum, 15 m sebelum flare. Flare darat tertutup menerima hingga 50 t/h, flare elevasi hingga 500 t/h, dan di atas itu digunakan flare elevasi dengan knock-out drum yang lebih besar dan seal drum. Anda dapat mengubah rentang ini di panel. DWSIM menempatkan flare di sisi pabrik yang jauh dari ruang kendali, pada jarak yang menjaga 1.58 kW/m² pada peralatan terdekat, dan Pindahkan flare (*Move the flare*) menempatkannya di tempat Anda mengklik. Katup yang melepas ke atmosfer mendapat ventilasi yang berakhir 3 m di atas platform dalam radius 15 m darinya.




![Katup pelepas tekanan pada separator, header menuju knock-out drum, dan flare elevasi.](images/screens_3d/relief_plant.jpg)

*Katup pelepas tekanan pada separator, header menuju knock-out drum, dan flare elevasi.*



**Jaringan flare:** dengan Jaringan Pipa (*Pipe Network*) dari DWSIM Premium+, Bangun jaringan flare di flowsheet mengubah sistem itu menjadi jaringan yang dihitung oleh flowsheet (RELIEF-NET). Jaringan ini memiliki perangkat pelepas untuk setiap katup, pipa cabang dan header dengan panjang serta kenaikan rutenya di pabrik, knock-out drum, jalur menuju flare, cerobong, dan ujungnya. Setiap katup melepas bebannya yang menentukan sekaligus, sehingga jaringan memeriksa tekanan balik header secara konservatif, dan Skenario Pelepasan (*Relief Scenarios*) membagi beban menurut kontingensi. Untuk membangunnya kembali, hapus jaringan itu terlebih dahulu. Tanpa Premium+, panel hanya menampilkan penapisan.

#### Drainase

Kategori Drainase (*Drainage*) pada menu Lokasi menggambar drainase pabrik. Katup drain manual dipasang di dasar setiap bejana, kolom, dan tangki, pada rumah setiap pompa, dan pada titik-titik rendah jalur cairan. Jika drain menerima fluida yang terbakar atau beracun, drain itu menuju drain tertutup: header terkubur menuju drum drain tertutup, yang pompanya mengirim cairan ke tangki slop. Jika drain menerima air atau fluida inert, drain itu menuju corong drain air berminyak, yang mengalir ke separator minyak-air. Drain berbahaya di atas 10 barg mendapat dua katup yang dipasang seri.

**Air hujan:** area proses yang diperkeras, 3 m di sekeliling peralatan, memiliki tepi beton, dan air hujannya mengalir melalui satu bak penangkap untuk setiap 400 m² menuju separator. Aliran mengikuti metode rasional, Q = C i A, dengan 120 mm/h dan C = 0.9 kecuali jika Anda mengubahnya, dan pipa menuju separator diukur menurut Manning, mengalir penuh. Separator mengikuti API 421: tetesan minyak 150 µm naik pada 1.8 mm/s, luas horizontalnya adalah 1.6 Q / Vt, dan panjangnya lima kali lebarnya. Separator mengirim minyaknya ke tangki slop dan airnya ke pengolahan efluen, yang membuang di titik keluaran.




![Drainase di samping pabrik: drum drain tertutup di dalam lubangnya dengan pompanya, separator minyak-air, tangki slop di dalam tanggulnya, dan pengolahan efluen.](images/screens_3d/drainage_plant.jpg)

*Drainase di samping pabrik: drum drain tertutup di dalam lubangnya dengan pompanya, separator minyak-air, tangki slop di dalam tanggulnya, dan pengolahan efluen.*



**Panel:** Drainase (*Drainage*) membuka panel. Panel ini memiliki sakelar, tiga kalimat tentang drum beserta pompanya, air hujan, dan separator, kolom isian untuk hujan, limpasan, dan tekanan blok ganda, serta satu baris untuk setiap titik drain yang memuat jenisnya, fluidanya, suhu dan tekanannya, drain tujuannya, dan katup-katupnya. Anda dapat mengirim sebuah drain ke drain yang lain atau mengecualikannya, dan dua alat memindahkan separator dan tangki slop. Jalur yang terkubur tetap berada di bawah tanah, dan jendela menjaga tanah pada permukaan tanah di atasnya.




![Panel drainase, dengan titik-titik drain pabrik.](images/screens_3d/drainage_panel.png)

*Panel drainase, dengan titik-titik drain pabrik.*



**Dalam studi:** katup drain adalah katup manual pabrik, sehingga akses dan ergonomi pada PrHA menemukannya. PrHA juga memeriksa apa yang diterima setiap drain, ke mana drain itu mengalir, dan melalui berapa banyak katup.

#### Mengimpor model 3D pabrik

Jika pabrik sudah memiliki model 3D, seperti model dari program desain pabrik, file IFC atau STEP dari para perancang, atau pindaian pabrik yang beroperasi, jendela 3D dapat menampilkan model itu sebagai pengganti peralatan yang digambar DWSIM. Jendela membagi model menjadi peralatan, perpipaan, struktur, dan pekerjaan sipil, mengusulkan objek flowsheet yang diwakili setiap peralatan, dan memungkinkan Anda memeriksa dan memperbaiki usulan dalam sebuah tinjauan. File model tetap di tempatnya: simulasi menyimpan path-nya, apa adanya dan relatif terhadap file simulasi, dan DWSIM menyimpan salinan model yang sudah disiapkan di folder data pengguna Anda.

##### Format

- **glTF, GLB, OBJ, STL, dan PLY:** DWSIM membacanya, dengan nama dan warna objek jika file memilikinya.

- **FBX:** jendela 3D mengonversinya.

- **3D DWF dan DWFX:** file yang dipublikasikan Navisworks dan program desain pabrik. DWSIM membaca pohon model (area, peralatan, jalur) dan nama setiap objek.

- **IFC (IFC2x3 dan IFC4):** DWSIM membaca tag dan nama setiap elemen, rakitan yang memuatnya, warnanya, dan kelasnya. Kelas menyatakan apakah elemen itu peralatan (tangki, pompa), pipa, atau bagian struktur.

- **STEP, IGES, Rhino (.3dm), dan FreeCAD (.fcstd):** SolidCraft mengonversinya, jadi harus sudah terpasang. Produk dalam file mempertahankan namanya.

Jika sebuah file tidak menyebutkan satuan atau sumbu vertikalnya, DWSIM menebaknya dari ukuran model. Impor pertama memindahkan model sehingga bagian tengah denahnya berada di titik asal dan titik terendahnya berada di tanah.

##### Mengimpor model

Impor... pada baris Model pabrik (*Plant model*) di panel Pengaturan membuka dialog file. DWSIM membaca model di latar belakang, dan baris status memberi tahu bagaimana impor berjalan; model dengan beberapa juta segitiga memakan waktu dari beberapa detik sampai satu menit. Model kemudian muncul di pabrik, dan baris Tampilkan menyalakan dan mematikan model dan peralatan yang digambar DWSIM. Hapus mengeluarkan model dari simulasi, dan Ctrl+Z mengembalikannya.

Jika Anda membuka simulasi di komputer lain, DWSIM mencari file model pada path-nya dan di samping file simulasi, dan menyiapkan model lagi setelah menemukan file. Jika DWSIM tidak menemukan file, jendela menggambar peralatan seperti tanpa model.

Jika para perancang menyimpan revisi baru file model di atas yang lama, DWSIM menyadarinya selama jendela 3D terbuka dan membaca model lagi di tempat model lama berada. Kelompok yang Anda buat mempertahankan pulau-pulaunya, setiap objek flowsheet mempertahankan kelompok yang memuat sebagian besar pulau lamanya, dan potongan dibuat lagi di tempat semula. Baris status menyebutkan apa yang dipertahankan, dan apa yang tidak ditemukan lagi tampil di tinjauan. Ctrl+Z kembali ke revisi sebelumnya sampai Anda membuka jendela lagi.

##### Peralatan, perpipaan, dan struktur

DWSIM membagi model menjadi kelompok, dan setiap kelompok adalah peralatan, perpipaan, struktur, atau pekerjaan sipil. Jika file menyimpan pohon objek, kelompok berasal dari pohon itu: kata-kata pada nama menyatakan apa yang dimuat sebuah cabang (EQUIPMENT, PIPING, STRUCTURE, CIVIL, dan bentuk bahasa Portugisnya), dan objek yang namanya memuat tag, seperti V-100 atau P-250A, adalah peralatan. Jika model berupa satu mesh, kelompok berasal dari bentuknya. Badan bundar seukuran bejana adalah bejana atau kolom, dan mengambil nozel, kepala, skirt, dan platform yang menyentuhnya; pipa dan fitting yang saling bersentuhan membentuk jalur; kotak padat seukuran mesin adalah mesin; dan sisanya adalah struktur. Jika sebuah jalur menyentuh dua peralatan, jalur itu menghubungkannya, seperti pipa pabrik.

DWSIM kemudian mengusulkan, untuk setiap peralatan, objek flowsheet yang diwakilinya. Tag paling berbobot: jika peralatan dan objek memiliki tag yang sama, atau jika nama peralatan adalah tag objek, usulan itu hampir pasti. Jika peralatan tidak membawa tag, DWSIM membandingkan jenis peralatan, ukurannya, tempatnya di pabrik, dan jalur yang menghubungkannya dengan yang lain, dan hanya mengusulkan kasus yang jelas. Cocokkan (*Match*) mengusulkan lagi setelah Anda mengubah flowsheet, dan mempertahankan pilihan yang sudah Anda buat.

##### Tinjauan

Tinjau (*Review*) menampilkan model dengan kelompoknya berwarna: hijau untuk peralatan yang mewakili objek flowsheet, kuning untuk usulan, abu-abu untuk peralatan tanpa objek, biru untuk perpipaan, serta pasir dan cokelat untuk struktur dan pekerjaan sipil. Panel mencantumkan peralatan beserta usulannya, dan untuk kelompok yang dipilih panel menampilkan ukuran, jumlah pulau, dan alasan usulan.

- **Memilih:** klik memilih sebuah kelompok, Ctrl+klik menambahkan kelompok ke pilihan, Alt+klik memilih pulau tunggal dari sebuah kelompok, dan klik ganda membingkai kelompok.

- **Memilih objek:** Terima mengambil usulan, Bersihkan membuang objek, dan Tetapkan memilih objek lain dari daftar. Tambah membuat kelompok mewakili satu objek lagi, seperti ketika flowsheet menggambar satu penukar panas sebagai dua heater. Buat di diagram alir menambahkan objek flowsheet sejenis kelompok, di tempat kelompok berada.

- **Memperbaiki kelompok:** Atur peran mengubah jenis kelompok yang dipilih (peralatan, perpipaan, struktur, pekerjaan sipil, atau tersembunyi), Gabungkan menjadikan kelompok yang dipilih satu, dan Pisahkan menjadikan pulau yang dipilih dengan Alt+klik kelompok tersendiri.

- **Sambungan yang hilang:** daftar menampilkan pasangan objek yang dihubungkan oleh sebuah jalur pada model sementara tidak ada aliran flowsheet yang menghubungkannya. Connect -\> dan Connect \<- menambahkan aliran pada arah yang Anda pilih.

Setiap perubahan adalah satu langkah Ctrl+Z di jendela, dan DWSIM menyimpan kelompok dan pilihan dalam simulasi.




![Tinjauan model yang diekspor dari contoh Unit Pengolahan Gas Alam. Setiap item membawa tag objek flowsheet-nya, sehingga kesepuluh item diusulkan (kuning), dan jalurnya berwarna biru.](images/screens_3d/model_review.png)

*Tinjauan model yang diekspor dari contoh Unit Pengolahan Gas Alam. Setiap item membawa tag objek flowsheet-nya, sehingga kesepuluh item diusulkan (kuning), dan jalurnya berwarna biru.*



Setelah sebuah kelompok mewakili objek flowsheet, jendela menggambar kelompok model sebagai pengganti peralatan yang dibangun DWSIM, dan objek mengambil tempatnya dalam tata letak 3D dari kelompok itu, sehingga Anda tidak dapat memindahkannya di sana secara manual. Jika model memiliki perpipaan sendiri di antara dua itemnya, jalur yang dirutekan DWSIM di antara keduanya mengalah kepadanya.




![Pabrik yang sama setelah usulan diterima: model menggantikan peralatan, dan jalur yang dirutekan DWSIM mengalah kepada perpipaan model.](images/screens_3d/model_in_place.png)

*Pabrik yang sama setelah usulan diterima: model menggantikan peralatan, dan jalur yang dirutekan DWSIM mengalah kepada perpipaan model.*



##### Pindaian dan mesh yang menyatu

Fotogrametri atau pindaian laser memberikan seluruh pabrik sebagai satu permukaan kontinu, begitu pula program yang menyatukan dan membuat ulang mesh sebuah model. Dalam hal ini DWSIM terlebih dahulu mengeluarkan lantai, yaitu bidang tempat sebagian besar permukaan yang menghadap ke atas berada, lalu membagi sisanya di tempat permukaan menekuk menjadi lipatan cekung, seperti tempat pipa masuk ke bejana atau bejana berdiri di atas skid. Wilayah berbentuk rangkaian pipa dihitung sebagai jalur, bahkan di tempat ia menekuk. Wilayah-wilayah itu kemudian melalui pengelompokan dan pencocokan yang sama seperti objek pada file CAD.

Jika sebuah wilayah masih memuat dua benda, seperti drum beserta penyangganya pada pindaian yang berderau, baris Potong (*Cut*) pada tinjauan membaginya. Pilih pulau atau kelompok, pilih Horizontal, *Melintang X* (*Across X*), atau *Melintang Y* (*Across Y*), gerakkan bidang dengan penggeser, dan klik Potong: permukaan di balik bidang menjadi pulau baru. DWSIM menyimpan potongan bersama model dan membuatnya lagi setiap kali menyiapkan model.




![Pabrik yang di-mesh sebagai satu permukaan kontinu: lantai, dua drum, jalur, dan skid pompa muncul sebagai kelompok tersendiri, dan bidang baris Potong memotong drum yang dipilih.](images/screens_3d/model_scan_cut.png)

*Pabrik yang di-mesh sebagai satu permukaan kontinu: lantai, dua drum, jalur, dan skid pompa muncul sebagai kelompok tersendiri, dan bidang baris Potong memotong drum yang dipilih.*



#### Awan titik: pindaian laser pabrik

Pindaian laser pabrik yang sudah dibangun dapat ditampilkan di jendela 3D, di atas pabrik flowsheet. Anda dapat mengukur di atasnya, membiarkan DWSIM menemukan jalur dan bejana di dalamnya, membawa rute jalur hasil pindaian ke Segmen Pipa (*Pipe Segment*) pada simulasi, dan memeriksa peralatan baru terhadap apa yang sudah ada. Simulasi hanya berubah ketika Anda menerima sebuah nilai.

##### Mengimpor awan

Impor... pada baris Awan titik (*Point cloud*) di panel Pengaturan menerima file E57, LAS, PTS, PTX, XYZ (juga TXT, ASC, dan CSV), atau PLY. Program pemindai menyimpan format sendiri (RCP, LGS, LFD, FLS), jadi ekspor E57 dari program tersebut. Pindaian dalam file harus sudah teregistrasi, yaitu harus memakai satu sistem koordinat yang sama.

DWSIM mengindeks file sekali, dan baris status menunjukkan seberapa jauh prosesnya. Pindaian beberapa gigabita memakan waktu beberapa menit, dan setelah itu awan terbuka seketika. File simulasi menyimpan path file awan dan tempat awan berada di pabrik, dan tidak menyimpan titiknya. Indeks disimpan dalam cache di komputer Anda. Jika Anda membuka simulasi di komputer lain, DWSIM mencari file awan pada path-nya dan di samping file simulasi, dan membuat indeks lagi setelah menemukan file.

Awan baru ditempatkan dengan bagian tengah alasnya di titik asal pabrik, karena koordinat sebuah lokasi bisa berjarak kilometer darinya. Baris di bagian bawah panel Ukur (*Measure*) memindahkan dan memutar awan, dan Jadikan ketinggian ini nol, setelah Anda mengukur sebuah titik tanah, membawa tanah pindaian ke tanah pabrik.

Baris di bawah Awan titik memilih apa yang mewarnai titik (warna pindaian, intensitas, ketinggian, kelas, atau deviasi), ukuran titik, pemotongan di bawah dan di atas suatu ketinggian, dan kotak potong di sekitar item yang dipilih, sehingga Anda melihat satu lantai atau satu unit saja. Jendela menggambar titik sebanyak yang diizinkan kualitas gambar (2 juta pada Rendah, 5 juta pada Sedang, dan 10 juta pada Tinggi) dan mengambil lebih banyak detail di tempat tampilan dekat.

##### Mengukur

Ukur membuka panel di kanan atas, dan sejak saat itu klik pada awan mengukur. Esc menghapus apa yang diukur.

- **Titik, jarak, dan sudut:** satu titik memberikan tempat dan elevasinya, dua titik memberikan jarak, jarak pada denah, dan selisih tinggi, dan tiga titik memberikan sudut pada titik kedua.

- **Pipa atau shell:** klik pada sisi pipa atau bejana mencocokkan silinder dengan titik di sekitarnya. Panel menampilkan diameter luar, panjang, kemiringan, dan galat pencocokan.

- **Ikuti jalur:** klik yang sama, dan DWSIM kemudian mengikuti pipa melalui tikungannya sampai titik berakhir. Panel menampilkan panjang di sepanjang garis tengah dan jumlah tikungan.

- **Bidang dan bola:** lantai, dinding, atau pelat, dan tangki bola atau kepala.

Jika diameter berada dalam 3 mm atau 2 % dari ukuran nominal, panel menampilkan ukuran itu. Jika berada di antara dua ukuran, jalur kemungkinan terinsulasi, dan panel mencantumkan pasangan ukuran dan ketebalan insulasi yang lazim yang menjelaskannya. Pemindai di tanah tidak melihat bagian atas jalur, jadi klik pada sisinya.

Buat membuat operasi unit dari silinder atau bola yang dicocokkan, di tempat pindaian memilikinya: bejana mengambil diameter dan panjang shell dan berbaring jika shell berbaring. Terapkan ke objek yang dipilih memberikan tempat dan ukuran kepada objek yang sudah dimiliki flowsheet.

##### Menemukan pabrik

Cari pabrik (*Find plant*) mencari seluruh pabrik dalam awan tanpa klik. Proses ini berjalan di latar belakang, dan tombol yang sama membatalkannya. DWSIM menemukan tanah, dinding, dan platform, mencocokkan pipa dan menggabungkannya menjadi jalur dengan tikungan dan tee-nya, dan mengambil silinder dan bola yang lebih besar sebagai bejana, kolom, dan tangki bola. Yang tersisa di dekat shell adalah bagian darinya, yang tersisa pada jalur adalah fitting, dan yang berdiri sendiri adalah sebuah benda.

Hasilnya terbuka pada tinjauan model pabrik, yang dijelaskan di atas, tempat setiap peralatan dicocokkan dengan objek flowsheet menurut jenis, ukuran, tempat, dan jalurnya, dan tempat Anda menerima, menetapkan, menggabungkan, memisahkan, atau membuat objek. Dengan Warna awan \> Kelas (*Cloud colour \> Class*), tanah tampak cokelat, dinding dan platform abu-abu, pipa hijau, shell biru, bola ungu, benda oranye, dan fitting kuning. Titik yang tidak dipakai ekstraksi tampak abu-abu tua, dan di sanalah tempat mencari apa yang terlewat.

##### Dari lapangan ke simulasi

Ke simulasi... (*To the simulation...*) pada baris Data lapangan (*Field data*) menampilkan apa yang ditemukan Cari pabrik di samping apa yang dimiliki flowsheet.

- **Jalur:** setiap jalur lapangan menjadi profil hidrolik sebuah Segmen Pipa (*Pipe Segment*): bagian lurus untuk setiap ruas, dengan panjang dan kenaikannya, siku pada setiap perubahan arah, serta tee dan reducer pada jalur. Pindaian hanya melihat sisi luar pipa, jadi DWSIM membaca ukuran nominal dari diameter terukur dan mengambil tebal dinding dari schedule yang Anda pilih. Terapkan menuliskan profil ke Segmen Pipa, atau menempatkan Segmen Pipa baru sebagai pengganti sebuah aliran.

- **Peralatan:** untuk setiap objek yang diwakili peralatan pada pindaian, tabel menampilkan diameter, panjang, orientasi, dan elevasi pada simulasi dan di lapangan, dan nilai lapangan berwarna merah jika keduanya berbeda lebih dari 2 % atau 2 cm. Tulis memberikan nilai yang dicentang kepada objek. Bejana separator mengambil diameter, panjang, dan orientasi, dan tangki mengambil volume yang diberikannya.

Ekstraksi tidak membedakan katup, flensa, dan penyangga, sehingga semuanya tidak ada dalam profil: panel menyebutkan berapa fitting yang dimiliki jalur, dan Anda menambahkan katup di editor Segmen Pipa. Selesaikan flowsheet setelah Terapkan untuk melihat penurunan tekanan.

##### Memeriksa pabrik yang sudah ada

Pabrik yang ada... (*Existing plant...*) pada baris Data lapangan memuat pemeriksaan revamp terhadap pindaian pabrik.

- **Volume tersembunyi:** tempatkan kotak potong di sekitar bagian awan yang sudah dibongkar atau yang menghalangi, dan tekan Sembunyikan kotak potong. Titik-titiknya dikeluarkan dari gambar, dari klik, dari daftar benturan, dan dari peta deviasi, dan Pulihkan menampilkannya lagi.

- **Tabrakan:** Periksa benturan menguji objek baru flowsheet terhadap awan. Sebuah objek baru jika pindaian tidak melihatnya, yaitu jika objek itu tidak mengambil bagian dari ekstraksi, bentuk yang dicocokkan, atau jalur lapangan, dan sebuah jalur baru jika dimulai atau berakhir pada peralatan baru. Daftar memuat objek dengan titik awan yang lebih dalam daripada toleransi di bawah permukaannya, dan klik pada sebuah baris membawa tampilan ke sana.

- **Peta deviasi:** Bandingkan mengukur jarak setiap titik awan ke peralatan dan jalur flowsheet, atau ke model pabrik yang diimpor. Dengan Warna awan \> Deviasi, awan berwarna biru pada acuan, merah pada rentang yang Anda berikan, dan abu-abu di luarnya, dan panel menyebutkan berapa titik yang berada dalam rentang dan seberapa jauh rata-ratanya.

- **Posisi pemindai:** jika file menyebutkan tempat pemindai berdiri (E57 dengan pose setiap pindaian, atau PTX), Pergi membawa tampilan ke tempat itu dan Jalan memulai operator lapangan dari sana.

##### Asisten, skrip, dan contoh

Asisten AI (*The AI Assistant*) mencantumkan awan, mengimpor file yang path-nya Anda berikan, mengukur pipa, shell, atau level pada suatu tempat, menemukan pabrik, mencantumkan apa yang dimiliki lapangan terhadap simulasi, mencantumkan benturan, dan menulis peta deviasi. Asisten membaca awan dan tidak menulis ke flowsheet. Skrip mengakses alat yang sama melalui bagian Clouds pada pabrik 3D di Fluent API, yang juga dapat menulis pindaian sintetis pabrik sebuah flowsheet untuk mencoba alat-alat tersebut.

Contoh DWSIM 3D - Existing Plant against a Point Cloud hadir dengan pindaian sintetis kecil di sampingnya. Drum V-201 miliknya baru, jadi pindaian tidak memilikinya, dan drum itu berdiri melintasi jalur hasil pindaian.

Ekstraksi diuji pada pindaian sintetis, yang digambar dari flowsheet dengan derau dan bayangan instrumen sungguhan, dan menemukan 96 sampai 100 % panjang pipa dan setiap bejana dan kolom. Ekstraksi belum dijalankan pada pindaian nyata. Perkirakan ekstraksi melewatkan pipa yang lebih tipis daripada tiga kali jarak titik, pipa yang tersembunyi di balik pipa lain, dan peralatan yang tidak bundar, seperti pompa, kompresor, dan pendingin udara, dan singkirkan pada tinjauan pagar tangan dan tiang yang muncul sebagai jalur.

#### Catatan dan batasan

- **Model:** jendela menggambar model low-poly sederhana. Peralatan berasal dari ukuran simulasinya, sehingga proporsinya mirip pabrik tetapi tidak dalam setiap detail, dan orang serta kendaraannya digayakan.

- **Posisi:** gambar 2D dan jendela 3D menyimpan posisi terpisah, sehingga menata yang satu tidak menata ulang yang lain.

- **Bahasa:** jendela mengikuti bahasa DWSIM, tetapi nama peralatan dan propertinya, serta teks yang ditulis DWSIM untuk jendela (status kembaran, instruksi sebuah putaran, legenda studi flare, peringatan lapangan), tetap dalam bahasa Inggris.

- **Simulasi:** lokasi, orang, dan efeknya tidak ikut dalam simulasi.

- **Model pabrik:** jendela menampilkan model yang diimpor apa adanya dan tidak menyunting geometrinya. Bukaan dinding dan pelat IFC tidak dipotong, dan tepi IFC yang melengkung digambar melalui titik kendalinya. Pindaian tanpa tag membutuhkan tinjauan, karena bentuknya menyatakan jenis setiap peralatan tetapi tidak menyatakan objek flowsheet yang mana.

- **Awan titik:** pindaian dalam sebuah file harus sudah teregistrasi, karena DWSIM tidak menyelaraskan satu pindaian dengan yang lain. Stasiun lapangan dan layar ruang kendali tidak menggambar awan, karena indeksnya berada di komputer yang menjalankan DWSIM. Deviasi tidak memiliki tanda, sehingga titik di dalam benda padat menampilkan warna yang sama dengan titik yang sejauh itu di luarnya.

