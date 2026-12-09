# Gambar dengan CADCraft

#### Standar gambar dan blok judul

Setiap gambar memiliki lembar dengan bingkai, zona referensi, tabel revisi, dan blok judul dalam salah satu dari tiga standar:

- **ISO:** lembar seri A dengan bingkai ISO 5457 dan blok judul ISO 7200.

- **ASME:** lembar ANSI dalam inci menurut ASME Y14.1, dengan persetujuan dan blok revisi.

- **Petrobras:** lembar seri A dengan legenda N-381 dan kode dokumen N-1710.

Gambar ditulis dalam osifont, font ISO 3098 gratis untuk CAD. Jika font tidak terpasang, CADCraft menulisnya dengan font sendiri dan DWSIM menyimpan file font di folder keluaran, untuk dipasang. Blok judul mengambil kolom dari dialog:

|  |  |
|:---|:---|
| **Kolom** | **Pada blok judul** |
| **Perusahaan** | Pemilik yang sah (klien). |
| **Nomor proyek** | Ditempatkan sebelum setiap nomor dokumen: P-1234-PFD-001. |
| **Revisi dan deskripsinya** | Kolom revisi dan baris pertama tabel revisi. |
| **Status** | Preliminary, for review, for approval, approved, for construction, as built, atau teks apa pun. |
| **Disusun, diperiksa, dan disetujui oleh** | Orang-orangnya; Disusun oleh yang kosong membiarkan penulis simulasi. |
| **Departemen dan area** | Di tempat standar memiliki kolomnya. |
| **Logo** | Gambar DXF atau DWG, atau gambar PNG, JPEG, atau BMP, diskalakan ke dalam kolom di samping pemilik (ISO, ASME) atau ke dalam kolom merek (Petrobras). Sebuah gambar juga masuk ke blok judul gambar susunan umum model 3D. |

Setiap gambar disimpan sebagai file DXF; DWG, PDF, dan PNG di sampingnya masing-masing dapat dikecualikan. Alat gambar berbagi pilihan ini, yang disimpan dalam pengaturan.




![Blok judul ISO yang diisi dari dialog, dengan logo.](images/screens_cad/title_block.png)

*Blok judul ISO yang diisi dari dialog, dengan logo.*



#### Formulir dokumen<span id="sec:document_forms" label="sec:document_forms"></span>

Tombol Formulir dokumen... (*Document form...*) pada dialog membuka kolom-kolom yang dipakai bersama oleh formulir dokumen. Tombol yang sama ada di jendela studi HAZOP dan LOPA, Manajemen Perubahan, dan Analisis Bahaya Pendahuluan, sehingga gambar dan laporan dari alat Keselamatan Proses memakai data yang sama. DWSIM menyimpan kolom-kolom itu bersama pengaturan alat CAD.

- **Proyek** (*Project*): perusahaan pemilik dokumen, nomor proyek, klien, program, area, departemen, permintaan perubahan, kerahasiaan, kolom bebas, dan logo. Daftar kerahasiaan memuat empat tingkat N-381 (PÚBLICA, INTERNA, RESERVADA, dan CONFIDENCIAL), dan Anda dapat mengetik tingkat lain.

- **Revisi dan penanggung jawab** (*Revision and people*): huruf atau nomor revisi saat ini, statusnya dan deskripsinya, serta siapa yang menyiapkan, memeriksa, dan menyetujuinya.

- **Kontraktor:** perusahaan, kontrak, penanggung jawab teknis, nomor registrasi, dan nomor dokumen di kontraktor, yang mengisi kolom 18 N-381.

- **Revisi sebelumnya** (*Earlier revisions*): revisi sebelum revisi saat ini, yang terlama lebih dulu. Lembar pertama N-381 mencantumkannya di indeks revisi, dan gambar mencantumkannya di tabel revisi.

- **Catatan kaki N-381** (*Footer of N-381*): teks di kaki lembar pertama dan legenda (butir 4.3.3 standar). Jika Anda membiarkannya kosong, formulir memakai teks standar.

Formulir laporan (*Form of the reports*) memilih formulir berkas Word, PDF, dan Excel yang ditulis oleh alat Keselamatan Proses:

- **Tidak Ada** (*None*): tata letak DWSIM, yang dipakai laporan sebelumnya.

- **Petrobras N-381:** berkas Word dan PDF dimulai dengan lembar pertama Lampiran A (Gambar A.1), dengan indeks revisi. Halaman berikutnya memuat kepala Gambar A.2 jika halaman tegak dan legenda Gambar A.3 jika halaman mendatar. Label formulir berbahasa Portugis, sebagaimana standar menuliskannya, dan teksnya memakai Arial.

- **ISO 7200:** halaman pertama dimulai dengan kepala dokumen ISO 7200, dan halaman berikutnya memuat jalur dengan pemilik, judul, nomor, revisi, dan halaman. Labelnya berbahasa Inggris.

Jika sebuah formulir dipilih, buku kerja Excel memuat pemilik, judul, nomor, dan revisi di kepala halaman, dan nomor halaman di kaki halaman. Poster peta risiko NR-5 memuat legenda N-381 atau kepala ISO 7200 di sudut kanan bawahnya. Revisi sebuah studi menjadi revisi laporannya: yang pertama adalah terbitan asli (0), dan berikutnya A, B, C pada N-381 atau 1, 2, 3 pada ISO 7200. Logo masuk ke kolom 1 N-381 dan ke kolom di samping pemilik pada ISO 7200. DWSIM tidak menggambar merek Petrobras, sehingga perusahaan menaruh logonya sendiri di sana, dan DWSIM membiarkan kolom 31 (kode QR) kosong.

#### Diagram alir proses

Setiap operasi unit digambar sebagai simbol peralatannya di tempat ikonnya pada flowsheet, dan setiap aliran sepanjang rute segmen horizontal dan vertikal yang menjaga jarak dari item dan dari jalur lain (jarak jalur pada dialog, dalam mm pada lembar). Aliran diberi nomor, dan tabel aliran menyajikan kondisi, laju alir, dan laju alir senyawa setiap aliran dalam satuan flowsheet.




![Diagram alir proses contoh biodiesel.](images/screens_cad/pfd.png)

*Diagram alir proses contoh biodiesel.*



#### Diagram perpipaan dan instrumentasi

P&ID menambahkan apa yang tidak disertakan PFD: nomor jalur dengan bentuk ukuran, layanan, nomor, dan insulasi (2"-P-14-H), nozel item, loop kendali beserta transmiter, pengendali, dan katup kendalinya, indikator lokal, katup pelepas, dan sambungan utilitas. Lembar legenda menampilkan simbol yang dipakai diagram; lembar ini disimpan sebagai PDF dan PNG tersendiri, `name - PID legend`.




![P&amp;ID contoh biodiesel.](images/screens_cad/pid.png)

*P&amp;ID contoh biodiesel.*



#### Gambar peralatan

Setiap bejana, kolom, tangki, penukar panas, pompa, dan kompresor mendapat gambar susunan umum dari geometri model 3D: tampak depan dan denah pada skala standar, dimensi utama, nozel yang ditandai N1, N2, dan seterusnya beserta jadwal nozel, data item dari simulasi, dan kondisi desain awalnya. Kondisi ini mengambil tekanan desain 10 % di atas tekanan operasi (paling sedikit 1 bar), suhu desain 25 °C di atasnya, material menurut suhu, dan kelas flensa dari peringkat ASME B16.5.




![Susunan umum separator gas-cair.](images/screens_cad/ga_separator.png)

*Susunan umum separator gas-cair.*



#### Isometrik perpipaan

Setiap jalur pada model 3D mendapat isometrik: rutenya dari nozel ke nozel, atau ke batas baterai, dalam proyeksi isometrik dan tidak berskala, dengan siku, flensa, dan las (bengkel dan lapangan), spool hingga 12 m, panjang sebenarnya setiap ruas, elevasi, koordinat ujung, arah aliran, dan panah utara. Di samping gambar terdapat data jalur (kondisi operasi dan desain awal, material, peringkat flensa, kecepatan, penurunan tekanan) dan daftar material.




![Isometrik jalur produk biodiesel.](images/screens_cad/isometric.png)

*Isometrik jalur produk biodiesel.*



#### Lembar data

Ada lembar data untuk setiap peralatan (kondisi operasinya aliran demi aliran, data proses, kondisi desain awal dan material, dimensi utama, dan nozel), untuk setiap loop kendali (transmiter, pengendali, dan katup kendali, dengan koefisien aliran katup), dan untuk setiap indikator lokal, dalam satuan teknik metrik.




![Lembar data sebuah pompa.](images/screens_cad/datasheet_pump.png)

*Lembar data sebuah pompa.*



#### Denah tata letak

Denah tata letak menampilkan setiap item dalam tampak atas di tempat model 3D menempatkannya, dengan tag dan koordinatnya, rak pipa beserta bay-nya, batas baterai, kisi koordinat, dimensi keseluruhan, panah utara, dan tabel lokasi peralatan, pada skala standar. Denah ini juga menggambar tapak yang Anda bangun di DWSIM 3D: bangunan dengan namanya dan sebuah tag (B-1, B-2, dan seterusnya) yang tercantum dalam tabel lokasi, jalan dengan garis tengahnya, area perkerasan, pagar dan dinding, pohon, serta kontur tanah jika Anda membentuknya. Selama jendela 3D masih menggambar tapaknya sendiri di sekitar pabrik, denah tata letak juga menggambar jalan akses di sekitar pabrik; setelah Anda mengambil alih tapak sebagai objek, denah tata letak hanya menggambar jalan Anda.




![Denah tata letak contoh biodiesel.](images/screens_cad/plot_plan.png)

*Denah tata letak contoh biodiesel.*



#### Memilih apa yang digambar

Gambar peralatan, isometrik, dan lembar data mencantumkan item, jalur, atau lembarnya di dialog. Yang dipilih pada flowsheet datang dalam keadaan tercentang, atau semuanya jika tidak ada yang dipilih, sehingga memilih dua item dan membuka Ekspor Gambar Peralatan (*Export Equipment Drawings*) menggambar kedua item itu. Ekspor parsial hanya menggantikan lembar item yang dipilih.




![Dua item dalam daftar yang tercentang, yaitu yang dipilih pada flowsheet.](images/screens_cad/dialog_items.png)

*Dua item dalam daftar yang tercentang, yaitu yang dipilih pada flowsheet.*



#### Isometrik, denah tata letak, dan model 3D

Isometrik dan denah tata letak menempatkan item di tempat model 3D memilikinya, dari posisi yang disimpan bersama simulasi. Jika desain disimpan di SolidCraft setelah DWSIM terakhir membacanya, item mungkin sudah berpindah di sana: dialog menyatakannya dengan warna oranye dan menawarkan untuk membaca posisinya terlebih dahulu, yang membutuhkan SolidCraft dan memakan waktu beberapa detik. Mengekspor model 3D juga membacanya.

Jika Anda memindahkan atau mengubah ukuran item di DWSIM 3D, atau mengubah tapak, setelah model 3D diekspor, desain di SolidCraft masih memiliki posisi yang lama. Gambar selalu menggunakan posisi yang dimiliki DWSIM, sehingga gambar itu mutakhir, dan dialog menyatakan bahwa model SolidCraft akan menampilkan perubahan setelah ekspor berikutnya. Update 3D Plant Model Data juga memberi peringatan tentang hal ini, karena pembaruan data tidak memindahkan apa pun.

#### Ekspor Semua Gambar dan set gambar

Ekspor Semua Gambar (*Export All Drawings*) membuat keenam jenis gambar dalam satu kali jalan, ke dalam satu folder. Jenis yang tidak dapat dibuat (flowsheet tanpa jalur tidak memiliki isometrik) dilaporkan dan yang lain dilanjutkan. Dengan *Set gambar* (*Drawing set*) dicentang, PDF dijilid menjadi satu file, `name - drawing set.pdf`, yang dibuka dengan daftar gambar (setiap gambar, item atau jalur yang ditampilkannya, halaman awalnya, dan filenya) dan memiliki penanda untuk setiap jenis gambar dan setiap lembar. Set gambar membutuhkan file PDF.




![Ekspor Semua Gambar di atas ekspor sebelumnya, dengan model 3D yang disimpan di SolidCraft sejak DWSIM terakhir membacanya.](images/screens_cad/dialog_all.png)

*Ekspor Semua Gambar di atas ekspor sebelumnya, dengan model 3D yang disimpan di SolidCraft sejak DWSIM terakhir membacanya.*






![Halaman pertama daftar gambar contoh biodiesel.](images/screens_cad/drawing_list.png)

*Halaman pertama daftar gambar contoh biodiesel.*



