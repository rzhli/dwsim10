# Model 3D Pabrik

#### Apa yang dibangun

Dalam nama file di bawah ini, *nama* mewakili nama file simulasi. Ekspor Model 3D Pabrik (*Export 3D Plant Model*) mengubah setiap operasi unit menjadi satu peralatan, dengan ukuran dari datanya sendiri atau, jika tidak ada, diperkirakan dari alirannya, dan menempatkannya di tempat ikonnya pada flowsheet, diskalakan agar item yang bersebelahan mempertahankan jarak terkecil yang diatur di dialog. Setiap aliran material menjadi pipa di antara nozel item yang dihubungkannya, dirutekan dalam bagian lurus dan tikungan di sepanjang rak pipa, dan ukurannya adalah pipa standar untuk kecepatan khas fasanya: sekitar 2 m/s untuk cairan, 10 m/s untuk aliran dua fasa, dan 20 m/s untuk uap.

Jika profil hidrolik sebuah Segmen Pipa (*Pipe Segment*) memuat rute dalam denah (azimut pada salah satu ruasnya, atau titik awal, seperti yang dituliskan oleh tampilan 2.5D, impor isometrik, dan Jaringan Pipa (*Pipe Network*)), model menggambar segmen pipa di sepanjang rute itu sebagai jalur tersendiri. Ruas-ruasnya memiliki panjang, kenaikan, dan arah yang sebenarnya, katupnya mendapat badan, batang, dan flensa, tiang menopang ruas yang berjalan di atas tanah, dan jalur masuk dan keluar bergabung dengannya di kedua ujung rute. Rute hanya berbelok dalam seperempat putaran, sehingga jalur masuknya tetap di kiri dan jalur keluarnya di kanan, seperti pada flowsheet. Jika profil tidak memuat rute dalam denah, atau jika rute melebihi 250 m, segmen pipa tetap berupa spool pendek yang digambar oleh versi sebelumnya. DWSIM 3D menggambar segmen pipa dengan cara yang sama, dan jendelanya tidak dapat mengubah ukuran segmen pipa yang dirutekan, karena ukurannya berasal dari profil.

|  |  |
|:---|:---|
| **File** | **Isinya** |
| **`name.sc`** | Desain SolidCraft: satu badan per item dan per jalur, dengan data operasi masing-masing dan, untuk jalur, komposisi alirannya dalam % mol (sepuluh senyawa terbesar mulai dari 0.1 %, sisanya dijumlahkan sebagai senyawa lain). |
| **`name.step`** | Geometri, untuk program CAD lain. |
| **`name.png`** | Gambar model dari tampilan isometrik. |
| **`name - render.png`** | Gambar fotorealistis, jika diminta. |
| **`name - line list.csv`** | Jalur beserta ukuran, fasa, ujung, data operasi, dan komposisinya, dalam format regional komputer. |
| **`name - material take-off.csv`** | Panjang pipa dan fitting menurut ukuran, serta baja rak pipa menurut profil standarnya. |
| **`name - 3D viewer.html`** | Model dalam satu halaman web yang dapat dibuka di peramban mana pun: putar mengelilinginya, arahkan ke sebuah item atau jalur untuk membaca datanya, dan lihat aliran bergerak di sepanjang jalur. Tidak membutuhkan SolidCraft. |
| **`name - general arrangement.pdf`** | Gambar susunan umum: denah serta tampak depan dan tampak kanan model pada lembar A1, dengan tag item dan blok judul. SolidCraft menggambarnya, dan DXF-nya juga disimpan jika SolidCraft dapat menulisnya. |
| **`name.glb`** | Model sebagai glTF biner, untuk Blender, mesin game, dan penampil 3D lainnya, jika dipilih di dialog. |
| **`name - clashes.csv`** | Tempat sebuah jalur melewati sebuah item, dua jalur bertemu, atau dua item saling tumpang tindih, jika pemeriksaan menemukannya. |
| **`name - flow.gif`** | Animasi aliran, jika diminta. |

Opsi dialog:

- **Label di atas item:** tag dan data operasi utama setiap item, di atasnya.

- **Animasi aliran:** pita yang bergeser di sepanjang jalur, lebih cepat di tempat kecepatannya lebih tinggi. Di SolidCraft, putar studi gerak bernama Flow.

- **Insulasi:** selubung pada jalur yang panas atau dingin.

- **Platform dan tangga:** pada bejana dan kolom yang membutuhkannya.

- **Instrumen:** transmiter di tempat setiap pengendali mengambil pengukurannya, indikator lokal untuk setiap pengukur, dan katup kendali pada katup yang digerakkan pengendali.

- **Putar ulang simulasi dinamis terakhir:** variabel yang dipantau dari simulasi dinamis terakhir menggerakkan penanda pada pengukur di model (level naik dan turun di bagian depan bejananya). Putar studi gerak bernama Dynamic Replay; sebuah GIF juga disimpan. Data suatu simulasi tetap berada di memori, jadi jalankan jadwal sebelum mengekspor.

- **Gambar susunan umum (*General arrangement drawing*):** denah serta tampak depan dan tampak kanan pada lembar A1, yang digambar oleh SolidCraft dari model sebelum label dan penanda aliran ditambahkan. Tag item ditulis di bawahnya pada denah dan di bawah garis tanah pada tampak, dan kotak judul mengambil nomor proyek, revisi, status, orang, dan pemilik dari pengaturan gambar, beserta logo jika berupa gambar. Jika suatu objek tapak berjarak lebih dari 15 m dari pabrik, gambar tidak menyertakannya, agar jalan atau bangunan yang jauh tidak mengecilkan pabrik pada lembar. Proses ini menambah sekitar 40 s pada ekspor.

- **Model glTF (.glb, besar):** model sebagai glTF biner. SolidCraft membuat mesh permukaan lengkung dengan sangat halus, sehingga file mencapai sekitar 100 MB untuk pabrik kecil, dan opsi ini nonaktif kecuali Anda mengaktifkannya.

- **Tapak jendela 3D (bangunan, dinding, jalan, dan perkerasan):** tapak yang Anda bangun di sekitar pabrik dalam DWSIM 3D masuk ke dalam model sebagai benda padat sederhana dalam komponen bernama Site. Setiap bangunan dan utilitas besar menjadi balok dengan luas dasar dan tingginya, setiap dinding menjadi pita selebar dinding itu, setiap jalan dan jalan setapak menjadi pelat di bawah garis tanah, dan setiap area perkerasan menjadi pelat tipis. Pohon, kendaraan, dan objek kecil tidak dimasukkan ke dalam model. Jika simulasi tidak memiliki tapak, model sama seperti sebelumnya.

- **Puncak rak pipa** dan **Jarak terkecil antar item:** dalam satuan panjang flowsheet.

Dua pemeriksaan berjalan selama ekspor dan melaporkan hasilnya dalam pesan diagram alir. Pemeriksaan benturan menemukan jalur yang melewati item, jalur yang bertemu, dan item yang saling tumpang tindih. Jika simulasi memiliki tapak, pemeriksaan ini juga menemukan item yang berdiri di atas jalan atau jalan setapak, item yang menabrak bangunan atau dinding, dan jalur yang melewati bangunan atau dinding; jalur menyeberangi jalan di atasnya, sehingga tidak dilaporkan di sana. Penyaringan hidrolika jalur memperkirakan penurunan tekanan sepanjang setiap jalur yang dirutekan (Darcy-Weisbach dengan faktor gesekan Churchill, tikungan sebagai panjang ekuivalen, tinggi statik, dan jalur dua fasa dianggap homogen) dan menyebutkan jalur yang penurunan tekanannya penting: simulasi memberi setiap aliran satu tekanan, sehingga jalur-jalur ini adalah jalur yang memerlukan perhitungan hidrolika yang layak.




![Model 3D contoh biodiesel di SolidCraft, dengan label di atas item dan rak pipa.](images/screens_cad/model_snapshot.png)

*Model 3D contoh biodiesel di SolidCraft, dengan label di atas item dan rak pipa.*



#### Memindahkan item di SolidCraft

Item dapat dipindahkan dan diputar di SolidCraft. Ekspor berikutnya membaca ke mana setiap item pergi dari desain yang disimpan terakhir dan mempertahankan posisi tersebut bersama simulasi (simpan simulasi untuk mempertahankannya), sehingga ekspor baru tidak pernah menghilangkan susunan yang dibuat secara manual. Hanya putaran seperempat di sekitar sumbu vertikal yang dipertahankan; kemiringan dibuang, dan keduanya dilaporkan. Atur Ulang Tata Letak 3D Pabrik melupakan posisi tersebut, sehingga model berikutnya kembali mengikuti gambar flowsheet; desain terakhir disisihkan sebagai `name - before layout reset.sc`.

#### Memperbarui data

Perbarui Data Model 3D Pabrik (*Update 3D Plant Model Data*) mengirim data operasi flowsheet yang sudah diselesaikan ke model tanpa membangunnya lagi: ke jendela SolidCraft jika model terbuka di sana, atau jika tidak, ke desain yang tersimpan. Label di atas item dan di sepanjang jalur menampilkan suhu dan tekanan yang baru, dan daftar jalur serta rekapitulasi material ditulis ulang. Jika model diekspor dengan versi DWSIM sebelum 11.0, labelnya mempertahankan nilai dari ekspor sampai model diekspor lagi. Jika aliran saat ini meminta ukuran lain untuk sebuah jalur, jalur itu mempertahankan ukuran saat digambar, labelnya menampilkan ukuran itu, ukuran yang baru masuk ke properti Size for the current flow miliknya, dan sebuah pesan mencantumkan jalur yang membutuhkan ekspor baru agar digambar ulang.

#### Gambar fotorealistis

Dengan *Render a photorealistic picture* dicentang, SolidCraft merender model dengan path tracing pada kartu grafis, di bawah langit yang menerangi model dan dipantulkan oleh logam. Dialog mengatur gambar tersebut:

- **Resolusi:** salah satu preset, atau ukuran yang diketik sebagai lebar x tinggi, dari 320 x 200 sampai 7680 x 4320 piksel.

- **Sampel per piksel:** semakin banyak sampel, semakin sedikit derau dan semakin lama waktunya. 64 adalah nilai bawaan SolidCraft; 16 menghasilkan draf dan 4096 menghasilkan gambar akhir.

- **Tampilan:** empat tampilan isometrik (kanan depan, kiri depan, kiri belakang, kanan belakang), tampak depan dan samping, serta denah.

Dialog memperkirakan waktu render untuk ukuran dan sampel yang dipilih: sekitar 25 s untuk memuat adegan dan 0.03 s per sejuta sampel piksel pada kartu grafis terbaru, sehingga gambar Full HD pada 256 sampel memakan waktu kurang dari semenit dan gambar 4K pada 4096 sampel sekitar 17 menit. Perkiraan berubah oranye di atas 10 menit; kartu yang lebih lambat memakan waktu lebih lama. *Preview the view* merender tampilan yang dipilih dari model 3D yang disimpan terakhir, pada 800 x 500 dengan 16 sampel, dalam sekitar setengah menit, dan membuka gambarnya.




![Dialog model 3D pabrik.](images/screens_cad/dialog_plant_model.png)

*Dialog model 3D pabrik.*






![Gambar fotorealistis contoh biodiesel, tampilan isometrik dari kanan depan.](images/screens_cad/model_render.png)

*Gambar fotorealistis contoh biodiesel, tampilan isometrik dari kanan depan.*



