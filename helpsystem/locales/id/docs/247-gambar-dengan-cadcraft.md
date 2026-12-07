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

Denah tata letak menampilkan setiap item pada denah di tempat model 3D menempatkannya, dengan tag dan koordinatnya, rak pipa beserta bentangnya, jalan akses di sekeliling pabrik dan batas baterai, grid koordinat, dimensi keseluruhan, panah utara, dan tabel lokasi peralatan, pada skala standar.




![Denah tata letak contoh biodiesel.](images/screens_cad/plot_plan.png)

*Denah tata letak contoh biodiesel.*



#### Memilih apa yang digambar

Gambar peralatan, isometrik, dan lembar data mencantumkan item, jalur, atau lembarnya di dialog. Yang dipilih pada flowsheet datang dalam keadaan tercentang, atau semuanya jika tidak ada yang dipilih, sehingga memilih dua item dan membuka Ekspor Gambar Peralatan (*Export Equipment Drawings*) menggambar kedua item itu. Ekspor parsial hanya menggantikan lembar item yang dipilih.




![Dua item dalam daftar yang tercentang, yaitu yang dipilih pada flowsheet.](images/screens_cad/dialog_items.png)

*Dua item dalam daftar yang tercentang, yaitu yang dipilih pada flowsheet.*



#### Isometrik, denah tata letak, dan model 3D

Isometrik dan denah tata letak menempatkan item di tempat model 3D memilikinya, dari posisi yang disimpan bersama simulasi. Jika desain disimpan di SolidCraft setelah DWSIM terakhir membacanya, item mungkin sudah berpindah di sana: dialog menyatakannya dengan warna oranye dan menawarkan untuk membaca posisinya terlebih dahulu, yang membutuhkan SolidCraft dan memakan waktu beberapa detik. Mengekspor model 3D juga membacanya.

#### Ekspor Semua Gambar dan set gambar

Ekspor Semua Gambar (*Export All Drawings*) membuat keenam jenis gambar dalam satu kali jalan, ke dalam satu folder. Jenis yang tidak dapat dibuat (flowsheet tanpa jalur tidak memiliki isometrik) dilaporkan dan yang lain dilanjutkan. Dengan *Set gambar* (*Drawing set*) dicentang, PDF dijilid menjadi satu file, `name - drawing set.pdf`, yang dibuka dengan daftar gambar (setiap gambar, item atau jalur yang ditampilkannya, halaman awalnya, dan filenya) dan memiliki penanda untuk setiap jenis gambar dan setiap lembar. Set gambar membutuhkan file PDF.




![Ekspor Semua Gambar di atas ekspor sebelumnya, dengan model 3D yang disimpan di SolidCraft sejak DWSIM terakhir membacanya.](images/screens_cad/dialog_all.png)

*Ekspor Semua Gambar di atas ekspor sebelumnya, dengan model 3D yang disimpan di SolidCraft sejak DWSIM terakhir membacanya.*






![Halaman pertama daftar gambar contoh biodiesel.](images/screens_cad/drawing_list.png)

*Halaman pertama daftar gambar contoh biodiesel.*



