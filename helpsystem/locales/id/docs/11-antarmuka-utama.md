# Antarmuka Utama

#### Layar Selamat Datang {#layar-selamat-datang}

DWSIM terbuka pada layar selamat datang, yang berada di jendela yang sama dengan simulasi. Ketika Anda membuat atau membuka simulasi pertama, simulasi tersebut menggantikan layar selamat datang, dan layar selamat datang kembali ketika Anda menutup simulasi terakhir.

Layar ini sama dengan layar selamat datang pada Antarmuka Klasik (Bagian [§](05-layar-selamat-datang.md#sec:welcome-screen)), dengan halaman, kartu, dan wizard yang sama (Gambar [1](#fig:welcome-crossplatform)). Halaman awal Antarmuka Lintas Platform tidak memiliki tombol tutup seperti pada Antarmuka Klasik, karena simulasi pertama yang Anda buka menggantikan layar tersebut.

Pada edisi sumber terbuka DWSIM, bilah di sebelah kiri hanya menampilkan nama DWSIM, dan kartu yang memerlukan Edisi Patreon menampilkan label “Edisi Patreon”. Ketika Anda mengeklik salah satu kartu tersebut, DWSIM membuka halaman Edisi Patreon.



<a id="fig:welcome-crossplatform"></a>
![Layar selamat datang pada Antarmuka Lintas Platform.](images/screens110/welcome_crossplatform.png)

*Gambar 1: Layar selamat datang pada Antarmuka Lintas Platform.*



#### Jendela Simulasi

Simulasi dibuka sebagai tab pada satu jendela, bukan sebagai jendela terpisah. Tab yang berada di depan menyediakan bilah menu, bilah alat, dan panel, dan judul jendela menampilkan namanya. Sebuah tab dapat diseret keluar dari jendela jika Anda menginginkan dua simulasi berdampingan, lalu diletakkan kembali setelahnya. Menutup tab meminta konfirmasi, karena perubahan yang belum disimpan akan hilang.

Ketika Anda membuat simulasi, wisaya **Simulasi Baru** (*New Simulation*) terbuka di atasnya (Gambar [2](#fig:newsim-start-cp)). Wisaya ini sama dengan wisaya pada Antarmuka Klasik, dengan langkah-langkah yang sama (Bagian [Wisaya Simulasi Baru](06-simulasi.md#sec:new-simulation-wizard)).



<a id="fig:newsim-start-cp"></a>
![<span id="fig:newsim-start-cp" data-label="fig:newsim-start-cp"></span>Wisaya Simulasi Baru (<em>New Simulation</em>) pada Antarmuka Lintas Platform.](images/screens111/newsim_start_cp.png)

*Gambar 2: <span id="fig:newsim-start-cp" data-label="fig:newsim-start-cp"></span>Wisaya Simulasi Baru (<em>New Simulation</em>) pada Antarmuka Lintas Platform.*



#### Panel

Jendela simulasi adalah kumpulan panel yang dapat di-dock. Setiap panel dapat diubah ukurannya, dipindahkan ke tepi lain, ditumpuk sebagai tab di samping panel lain, atau disematkan agar menciut menjadi strip ketika tidak digunakan. Penataan default-nya adalah:

- **Editor** (kiri) - editor properti objek yang dipilih pada diagram alir. Aliran dan operasi unit membuka editor yang tata letaknya seperti pada Antarmuka Klasik; objek lain menggunakan editor generik dengan tab Koneksi, Properti, Properti Kustom, Dinamika, Hasil, dan Tampilan, dan hanya menampilkan tab yang berlaku.

- **Diagram Alir** (tengah) - diagram alir proses.

- **Hasil** (tengah) - daftar objek diagram alir, dengan kisi properti dan laporan teks untuk objek yang dipilih.

- **Aliran Material** (tengah) - satu kolom per aliran material dan satu baris per properti. Properti yang ditentukan pada aliran umpan dapat diedit langsung pada kisi ini.

- **Lembar Kerja** (tengah) - lembar kerja yang selnya dapat membaca dari dan menulis ke diagram alir.

- **Manajer Dinamika** (tengah) - set peristiwa, matriks sebab-akibat, integrator, dan jadwal.

- **Objek** (kanan) - palet objek, dikelompokkan berdasarkan kategori. Objek ditambahkan dengan menyeretnya ke diagram atau dengan mengeklik gandanya.

- **Log** (bawah) - pesan solver dan aplikasi, yang terbaru di atas.

- **Kontrol Integrator** (bawah) - menjalankan jadwal simulasi dinamis.

Panel ditampilkan dan disembunyikan dari menu **Tampilan**. Penataannya disimpan di dalam berkas simulasi, sehingga diagram alir dibuka kembali dengan tata letak saat disimpan. Antarmuka Klasik menyimpan tata letaknya sendiri di berkas yang sama, dan keduanya tidak saling mengganggu.

#### Menu dan Bilah Alat

Bilah menu milik simulasi yang berada di depan:

- **Berkas** - baru, buka, dan berkas terbaru, simpan dan simpan sebagai, ekspor diagram alir sebagai gambar PNG, gambar SVG, atau berkas PDF, serta tutup.

- **Sunting** - urungkan dan ulangi, perintah papan klip dan pemilihan, kloning dan putuskan koneksi, serta dua jendela konfigurasi: Pengaturan Simulasi (Alt+M) dan Pengaturan Umum (Alt+G).

- **Solver** - Selesaikan (F5), Paksa Hitung, dan Batalkan, serta sakelar Kalkulator Diagram Alir Aktif (F6) dan Solver Adjust Simultan (F7).

- **Sisipkan** - aliran material dan energi, tabel properti, tabel properti induk, tabel lembar kerja, grafik, dan blok teks.

- **Alat** - pengelola ekstensi operasi unit, alat pembuatan senyawa dan karakterisasi minyak bumi, pengelola reaksi, regresi data, manajer skrip, editor sistem satuan, laporan inspektor, dan alat AI.

- **Dinamika** - sakelar mode dinamis, manajer dinamika, kontrol integrator, dan alat penyetelan pengendali PID.

- **Utilitas** - perhitungan mandiri yang dijelaskan di bagian selanjutnya.

- **Analisis Diagram Alir** - analisis sensitivitas, pengoptimal multivariabel, ringkasan neraca massa dan energi, serta grafik properti.

- **Hasil** - penampil laporan Markdown.

- **Plugin** - plugin yang ditemukan pada folder plugin di samping aplikasi.

- **Tampilan** - menampilkan atau menyembunyikan panel Editor, Palet Objek, panel Log, dan bilah alat sekunder, menutup semua editor yang terbuka, serta perintah zoom.

- **Bantuan** - panduan pengguna, dukungan, pelaporan bug, dan jendela Tentang.

Ekstensi yang terpasang menambahkan entrinya sendiri ke menu Berkas, Sunting, Tampilan, Alat, Utilitas, Dinamika, Hasil, dan Bantuan, sesuai kategori yang dinyatakan masing-masing ekstensi.

Bilah alat utama di bawah menu dibagi menjadi beberapa kelompok: simpan dan pengaturan simulasi; solver keadaan tunak, dengan sakelar kalkulator, Paksa Hitung, Selesaikan, dan Batalkan; urungkan dan ulangi; solver dinamis; **keadaan diagram alir**, tempat solusi saat ini dapat disimpan dengan sebuah nama, dipulihkan nanti, atau dihapus; serta perintah zoom, hubungkan, hapus, dan inspektor.

Bilah alat kedua, yang disembunyikan secara default dan diaktifkan dari Tampilan \> Tampilkan Bilah Alat Sekunder, memuat sakelar Grid, Snap, dan Multi-Select, delapan perintah perataan dan penjarakan, serta kotak yang mencari objek berdasarkan namanya dan menampilkannya.

Bilah status di bagian bawah jendela melaporkan tindakan terakhir di sebelah kiri dan tingkat zoom saat ini di sebelah kanan.

#### Tampilan Aplikasi

Tampilan aplikasi diatur pada tab **Antarmuka** (*Interface*) di jendela Preferensi:

- **Tema** - Terang, Gelap, atau Default sistem. Terang dan Gelap diingat di antara sesi dan diterapkan sejak layar pembuka.

- **Faktor Skala** - antara 0.2 dan 3.0, untuk layar berkepadatan tinggi. Pengaturan ini berlaku saat DWSIM dimulai berikutnya.

- **Budaya** - Inggris, Portugis (Brasil), Jerman, Spanyol, Rusia, Prancis, dan Tionghoa Sederhana.

Ukuran font yang digunakan oleh editor objek dan laporan teks berada pada tab **Diagram Alir** (*Flowsheet*) di jendela yang sama.

