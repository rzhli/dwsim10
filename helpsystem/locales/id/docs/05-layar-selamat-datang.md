# Layar Selamat Datang

Ketika DWSIM dimulai, DWSIM menampilkan layar selamat datang (Gambar [1](#fig:figura-boasvindas)). Layar ini memenuhi jendela utama sampai Anda membuat atau membuka simulasi. Anda dapat menutupnya dengan tombol di sudut kanan atasnya, dan Tampilan \> Layar Beranda (*View \> Home Screen*) menampilkannya kembali.



<a id="fig:figura-boasvindas"></a>
![Halaman awal pada layar selamat datang DWSIM.](images/screens110/welcome_classic.png)

*Gambar 1: Halaman awal pada layar selamat datang DWSIM.*



Bilah di sebelah kiri menampilkan nama dan versi DWSIM serta keempat halaman layar. Di bagian bawah bilah, DWSIM menampilkan tingkat keanggotaan Anda dan tautan yang membandingkan setiap tingkat. Keempat halaman tersebut adalah sebagai berikut:

- **Halaman Awal (*Start Page*):** Halaman ini menampilkan simulasi yang terakhir Anda buka dalam satu baris, beserta kartu yang memulai tugas-tugas utama. Kartu-kartu tersebut dibagi dalam lima kelompok: Simulasi, Keselamatan dan Pelepasan Tekanan (*Safety and Relief*), Aliran dan Produksi (*Flow and Production*), Operasi Pabrik (*Plant Operation*), dan Data.

- **Berkas Terbaru (*Recent Files*):** Halaman ini mencantumkan setiap simulasi yang baru-baru ini Anda buka. Ketika Anda mengeklik salah satunya, panel di sebelah kanan menampilkan paket properti, senyawa, dan ringkasan diagram alirnya, dan klik ganda akan membukanya.

- **Contoh dan Kasus (*Examples and Cases*):** Halaman ini mencantumkan contoh yang dipasang bersama DWSIM dan kasus dari Pustaka Kasus (*Case Library*) daring (Gambar [2](#fig:welcome-examples)). Anda dapat menyaringnya berdasarkan industri, jenis studi, dan sumber. Tautan di samping penyaring sumber membuka repositori Pustaka Kasus dan halaman tempat Anda dapat menyumbangkan kasus.

- **Belajar (*Learn*):** Halaman ini menautkan ke panduan pengguna ini dalam format PDF dan HTML, tutorial daring, dokumentasi API, literatur tentang DWSIM, dan halaman tempat Anda dapat mendukung proyek ini.



<a id="fig:welcome-examples"></a>
![Halaman Contoh dan Kasus pada layar selamat datang.](images/screens110/welcome_examples_classic.png)

*Gambar 2: Halaman Contoh dan Kasus pada layar selamat datang.*



Ketika Anda mengeklik sebuah kartu, DWSIM membuka wizard singkat. Wizard tersebut menanyakan hal-hal yang diperlukan tugas itu, membangun diagram alir, lalu membuka alatnya. Kartu-kartunya adalah sebagai berikut:

- **Simulasi Baru (*New Simulation*):** Anda memilih senyawa, paket properti, dan proses yang umum, lalu DWSIM memulai dari diagram alir yang sudah siap.

- **Simulasi Dinamis Baru (*New Dynamic Simulation*):** Wizard mengubah diagram alir keadaan tunak yang sudah konvergen menjadi model dinamis dengan pengendali, peristiwa, dan integrator.

- **Dari Gambar atau Simulator Lain (*From a Drawing or Another Simulator*):** DWSIM membangun diagram alir dari PFD atau P&ID, atau mengimpor simulasi yang dibuat di simulator lain. Kartu ini muncul jika impor gambar atau impor simulasi sudah terpasang.

- **Jelaskan kepada Asisten AI (*Describe It to the AI Assistant*):** Anda menjelaskan proses dengan kata-kata Anda sendiri, lalu asisten membangun diagram alirnya. Kartu ini muncul jika Asisten AI sudah terpasang.

- **Studi Depresurisasi (*Depressurization Study*):** Studi ini mengikuti tekanan dan suhu sebuah bejana selama pembuangan tekanan, dengan atau tanpa kebakaran.

- **Jaringan Flare (*Flare Network*):** Anda menilai kapasitas jaringan flare yang sudah ada, atau merancang jaringan baru dari beban pelepasan tekanan. Kartu ini memerlukan tingkat 3.

- **Sistem Air Pemadam Kebakaran (*Fire Water System*):** Anda merancang atau memeriksa sistem hidran, sprinkler, deluge, atau busa terhadap standar lokasi. Kartu ini memerlukan tingkat 3.

- **Studi Keselamatan Proses (*Process Safety Study*):** Anda menjalankan HAZOP, analisis bahaya pendahuluan, LOPA, atau manajemen perubahan pada sebuah diagram alir. Kartu ini memerlukan tingkat 2.

- **Produksi Terintegrasi (*Integrated Production*):** DWSIM menghubungkan reservoir, sumur, dan jaringan pengumpul hingga ke inlet pabrik. Kartu ini memerlukan tingkat 3.

- **Kembaran Digital (*Digital Twin*):** Anda menghubungkan diagram alir dengan data pabrik dan mengikuti proses saat berjalan. Kartu ini memerlukan tingkat 3.

- **Pelatihan Operator (*Operator Training*):** Anda membangun simulator pelatihan operator dari diagram alir dinamis, lengkap dengan HMI dan latihan terpandu. Kartu ini memerlukan tingkat 3.

- **Senyawa dan Data (*Compounds and Data*):** Anda membuat senyawa dan padatan, meregresi parameter interaksi, dan mengelola basis data senyawa.

Jika sebuah kartu memerlukan tingkat keanggotaan, kartu tersebut menampilkan tingkatnya sebagai lencana (L2 atau L3). Ketika tingkat Anda lebih rendah daripada yang diperlukan kartu, kartu juga menampilkan gembok, dan mengeklik gembok tersebut membuka perbandingan tingkat.

Item berikut ditampilkan pada jendela utama DWSIM:

- ***Bilah menu***, dengan tombol untuk membuka/menyimpan/membuat simulasi, pembuat senyawa dan kasus regresi data, mengonfigurasi simulasi aktif, preferensi umum, menjalankan alat, mengonfigurasi mode tampilan jendela anak, dan sebagainya;

- ***Strip tombol,*** untuk membuka, menyimpan, dan membuat simulasi keadaan tunak, pembuat senyawa, dan kasus regresi data yang baru.

Ada berbagai cara untuk mengakses operasi yang paling umum pada berkas simulasi dan kasus pembuat senyawa/regresi data, yaitu membuka, menyimpan, dan membuat. Pada bagian-bagian berikutnya, Anda akan dipandu melalui beberapa langkah yang diperlukan untuk membuat dan mengonfigurasi simulasi keadaan tunak, pembuat senyawa, dan/atau kasus regresi data.

