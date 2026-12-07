# Mengimpor Dokumen dengan Asisten AI

Tiga alat pada menu CAD (*CAD Tools*) bekerja dengan arah sebaliknya: alat-alat itu membaca dokumen pabrik ke dalam simulasi. Impor Diagram Alir dari Gambar (PFD, P&ID) membangun flowsheet dari diagram alir proses atau P&ID, Impor Segmen Pipa (*Pipe Segment*) dari Isometrik Perpipaan membuat profil hidrolik Segmen Pipa dari sebuah isometrik, dan Atur Peralatan dari Lembar Data mengatur pompa, kompresor, ekspander, penukar panas shell and tube, bejana, atau katup kendali dari lembar datanya. Masing-masing berjalan sebagai wisaya yang ditata seperti Wisaya Simulasi (*Simulation Wizard*), dengan langkah yang tercantum di sebelah kiri, sama pada antarmuka Classic dan Lintas Platform, dan dapat dimundurkan dan dimajukan selama pembacaan dikoreksi.

Asisten AI (*The AI Assistant*) membaca dokumen: gambar, PDF, atau gambar DXF atau DWG, yang diplot terlebih dahulu oleh CADCraft dan teksnya dibaca DWSIM dari file untuk memeriksa tag yang dilaporkan model. Halaman dikirim ke model secara utuh dan dalam ubin dengan detail penuh; untuk lembar data dalam PDF, teks halaman ikut dikirim, sehingga angka dibaca seperti yang tertulis. Model hanya membaca. DWSIM memeriksa hasil bacaan, menampilkannya untuk dikoreksi, dan membangun darinya, dan hasil bacaan dapat disimpan ke file dan dibuka lagi nanti, tanpa membaca dokumen untuk kedua kalinya.

Pembacaan membutuhkan model yang membaca gambar (model visi, seperti Claude, GPT-4o, atau Gemini), yang dipilih pada pengaturan Asisten AI. Halaman pertama setiap wisaya menyatakannya, menampilkan model yang dipakai Asisten AI untuk membaca, dan memiliki tombol yang membuka pengaturan itu: jendela pengaturan pada antarmuka Classic, halaman pengaturan di peramban web pada antarmuka Lintas Platform. Asisten AI menyimpan model dan kunci API yang dipilih di sana dari satu sesi ke sesi berikutnya (pada Windows kunci dienkripsi untuk pengguna), sehingga pilihan tetap berlaku bahkan ketika panel obrolan tidak dibuka. Jika diatur ke model yang berjalan di komputer (Ollama, LM Studio, atau llama.cpp), model semacam itu jarang membaca dokumen dengan baik: klik pertama pada tombol baca berhenti dengan catatan, dan tombol berubah menjadi Baca dengan model lokal, untuk tetap membaca dengannya.

Selama Asisten AI membaca, bilah bergerak di samping tombol, langkah yang sedang berjalan, dan waktu yang sudah dipakai menunjukkan bahwa ia sedang bekerja; satu pembacaan memakan waktu satu sampai tiga menit, dan Batal menghentikannya kapan saja. Setelah selesai, status menyebutkan model mana yang membaca dokumen dan berapa lama waktunya. Jika pembacaan gagal, status menyebutkan alasannya dan log flowsheet memuat rinciannya.

#### Flowsheet dari PFD atau P&ID

Wisaya ini memiliki lima halaman:

- **Gambar:** file dan jenisnya (deteksi, PFD, atau P&ID), pembacaan, dan gambar seperti yang dilihat model.

- **Peralatan:** item yang dibaca, dengan tag, kategori yang digambar, dan objek DWSIM yang menjadi wujudnya, yang dapat diubah; sebuah titik menandai setiap item pada gambar. Hapus centang sebuah item untuk mengecualikannya.

- **Jalur:** setiap jalur beserta asal dan tujuannya (sebuah item atau batas baterai) dan nilai pada tabel aliran, digambar sebagai panah di atas gambar.

- **Proses:** jenis proses yang disimpulkan model dari teks gambar (layanan peralatan, nama aliran, utilitas, catatan), yang memilih paket properti dari tabel proses dan paket (pemrosesan gas alam memakai Peng-Robinson, misalnya), senyawa, dan satuan gambar. Setiap pilihan dapat diubah di sini atau di Wisaya Simulasi, yang dibuka oleh halaman ini.

- **Periksa dan bangun:** pemeriksaan atas pembacaan dan pembangunan. Pemeriksaan menyebutkan jalur yang berakhir di mana pun, item dengan jalur lebih banyak daripada nozel objeknya, item yang tidak dialiri atau tidak mengalirkan apa pun, tabel aliran yang tidak setimbang di sekitar sebuah item, dan, untuk gambar CAD, tag yang tidak tertulis di dalamnya.

Pembangunan menempatkan setiap item di tempat gambar memilikinya, membuat aliran untuk setiap jalur pada nozel yang ditunjukkan gambar (bagian atas atau bawah bejana atau kolom, sisi penukar panas, keluaran uap atau cair menurut fraksi uap atau suhu pada tabel), menambahkan aliran energi yang dibutuhkan item dan recycle pada setiap loop. Dengan *Set the items up from the stream table* dicentang, umpan mengambil suhu, tekanan, laju alir, dan komposisinya dari tabel, dan item mengambil suhu dan tekanan keluarannya, rasio pembagian, dan kunci kolom shortcut. Kolom dengan satu umpan dan dua produk menjadi kolom shortcut; dengan lebih banyak umpan, penarikan samping, atau lebih banyak produk, menjadi kolom distilasi, atau kolom absorpsi jika jalur masuk ke bagian atas atau bawahnya dari luar (refluks, boil-up, pelarut, atau gas), dengan setiap umpan pada tahap yang ditunjuk nozelnya dan sebanyak tahap seperti jumlah tray yang tertulis pada gambar. Flowsheet kemudian diselesaikan dan dibandingkan dengan tabel aliran, dan nama simulasi, komentar, dan metadata flowsheet (jenis proses, deskripsinya, serta senyawa kunci, reaktan, dan produk) diisi dari gambar.

P&ID digambar sesuai cara pembangunannya, dan wisaya meluruskannya sebelum pemeriksaan: katup pelepas serta sambungan flare, drain, dan vent dikecualikan (tidak membawa aliran pada operasi normal), gas bahan bakar, gas pilot, udara pembakaran, dan udara instrumen sebuah heater berbahan bakar dikecualikan agar koil prosesnya tetap ada, item yang hanya membakar apa yang diterimanya (turbin gas) mengakhiri jalurnya, dan persimpangan tempat jalur bertemu menjadi mixer dan splitter. Masing-masing dicantumkan di antara pemeriksaan, dan apa pun yang dikecualikan dapat dicentang untuk dibangun.

Model DEXPI dapat dipilih sebagai pengganti gambar: file .xml, atau beberapa file yang dipilih bersama, dibaca oleh program dwsim-dexpi, tanpa Asisten AI, dan melewati halaman yang sama. Bagian Model DEXPI menjelaskan apa yang diberikan sebuah model.

Halaman terakhir memiliki, selain pembangunan, opsi yang berlaku untuk pembacaan yang sedang dikerjakan. *Update the items with the same tags, add nothing* muncul jika flowsheet sudah memiliki item dengan tag yang ada pada pembacaan: opsi ini memperbarui item dan alirannya dan membiarkan sisanya apa adanya, untuk revisi baru dari gambar yang sudah diimpor. *Pipe segments for the sized lines* muncul jika jalur memberikan ukurannya pada nomor jalur (DN80-..., 6"-P-1234): opsi ini membuat Segmen Pipa (*Pipe Segment*) untuk masing-masing, berupa lintasan lurus 10 m dengan diameter sesuai ukurannya. Katup pelepas yang dicentang pada halaman Peralatan dibangun sebagai objek Katup Pelepas; katup biasa tetap dapat dipilih di sana.




![Halaman jalur pada impor flowsheet, dengan pembacaan soal Cavett yang digambar di atas gambar.](images/screens_cad/import_lines.png)

*Halaman jalur pada impor flowsheet, dengan pembacaan soal Cavett yang digambar di atas gambar.*



#### Menyesuaikan dengan Tabel Aliran (Edisi Patreon)

Sebuah gambar jarang menyebutkan efisiensi mesinnya atau rasio refluks kolomnya. Pada Edisi Patreon, halaman terakhir impor flowsheet mencantumkan apa yang dapat disesuaikan dengan tabel aliran setelah flowsheet dibangun dan diselesaikan: efisiensi adiabatik setiap kompresor dan ekspander yang suhu keluarannya ada di tabel, efisiensi setiap pompa (ditawarkan dalam keadaan tidak tercentang, karena pompa nyaris tidak menghangatkan apa yang dipindahkannya) dan rasio refluks setiap kolom rigorous yang bekerja dengan rasio itu. Fit to the table menjalankan rekonsiliasi data pada suhu, tekanan, dan laju alir tabel, dan pada komposisi apa yang keluar dari kolom yang disesuaikan, dengan flowsheet diselesaikan oleh solver simultan pada setiap titik. Nilai yang disesuaikan tetap pada item, flowsheet diselesaikan sekali lagi, dan halaman melaporkan setiap nilai, nilai yang digantikannya, dan simpangan bakunya.




![Penyesuaian pada tutorial siklus refrigerasi: efisiensi kompresor kembali pada 80 %, nilai flowsheet aslinya, dan keempat aliran sesuai dengan tabel.](images/screens_cad/import_fit.png)

*Penyesuaian pada tutorial siklus refrigerasi: efisiensi kompresor kembali pada 80 %, nilai flowsheet aslinya, dan keempat aliran sesuai dengan tabel.*



#### Segmen Pipa dari Isometrik Perpipaan

Model mengikuti jalur dari awal sampai akhir dan melaporkan setiap ruas lurus beserta arahnya (utara, selatan, timur, barat, atas, atau bawah), panjangnya, dan seberapa naiknya, fitting dan katup di sepanjangnya, serta nomor jalur, ukuran, diameter luar dan dinding, schedule, material, elevasi awal dan akhir, dan daftar material. Halaman Rute menampilkan ruas untuk dikoreksi di samping sketsa isometrik yang menggambar ulang rute seiring perubahannya. Halaman Segmen pipa memeriksa rute terhadap daftar material (panjang pipa dan jumlah siku) dan terhadap elevasi awal dan akhir, mencantumkan bagian yang didapat profil, dan menempatkannya pada Segmen Pipa (*Pipe Segment*) yang dipilih atau pada yang baru dengan nama jalur:

- **Bagian lurus:** satu untuk setiap ruas, dengan panjang, kenaikan, dan azimutnya (arah heading-nya pada lembar), dalam sebanyak inkremen seperti jumlah meter (paling sedikit lima).

- **Fitting:** siku, bend, tee, reducer, dan katup gate, globe, ball, butterfly, check, dan angle, dengan fitting yang sama secara berurutan menjadi satu bagian dengan jumlah tersebut. Flensa, las, penyangga, dan instrumen dikecualikan.

- **Diameter:** dari diameter luar dan dinding jika isometrik menuliskannya, jika tidak dari ukuran nominal dan schedule pada tabel pipa milik Segmen Pipa (*Pipe Segment*).

- **Material:** baja karbon, baja tahan karat, PVC, tembaga, atau besi cor dari material atau kelas perpipaan, yang menentukan kekasaran.

Jika sebuah jalur berjalan melewati beberapa lembar, pengguna memilih semuanya pada halaman pertama, atau PDF dengan satu halaman per lembar, dan wisaya membaca setiap lembar dan menggabungkannya menjadi satu jalur. Lembar disusun menurut nomor lembar yang ditulis blok judulnya, atau menurut urutan yang diberikan jika lembar tidak menuliskannya, dan pemeriksaan memberi peringatan jika lembar membawa nomor jalur atau ukuran yang berbeda, jika sebuah lembar tidak dimulai di tempat lembar sebelumnya berakhir, dan jika sebuah lembar jalur hilang. Profil Hidraulik (*Hydraulic Profile*) pada editor Segmen Pipa membuka wisaya yang sama dengan Import from Isometric, pada kedua antarmuka, dan profil yang ditulisnya tampil di editor segera setelah wisaya ditutup. Jika lembar menuliskan koordinat awal jalur, profil dimulai di sana, sehingga Draw in 2.5D pada editor profil dan model 3D menggambar jalur di tempat lembar menempatkannya.




![Rute sebuah jalur pada tutorial loop recycle, dibaca dari isometriknya.](images/screens_cad/import_isometric.png)

*Rute sebuah jalur pada tutorial loop recycle, dibaca dari isometriknya.*



#### Peralatan dari Lembar Data

Model melaporkan setiap nilai pada lembar beserta label, satuan, dan kunci standar yang diwakilinya, kasus operasi tempat nilai itu berada jika lembar memiliki beberapa kolom, sisi penukar panas, dan aliran untuk nilai yang diberikan aliran demi aliran. Halaman Nilai menampilkannya untuk dikoreksi. Halaman Peralatan memilih item tempat lembar dimasukkan (yang bertag sama dengan lembar dipilih lebih dahulu) dan kasus operasinya, dan mencantumkan perubahan, masing-masing dengan nilai yang digantikannya, untuk dicentang satu per satu:

- **Pompa:** efisiensi, dan kenaikan tekanan (atau head dengan densitas); dengan kurva kinerja pada lembar, kurva head, efisiensi, daya, dan NPSH dengan kecepatan dan diameter impeler, dan pompa pada kurvanya.

- **Kompresor dan ekspander:** efisiensi adiabatik dan politropik, tekanan keluaran (atau rasio tekanan), dan kecepatan.

- **Penukar panas shell and tube:** rating shell and tube dengan tipe TEMA, diameter shell, tabung, jumlah lintasan, pitch, dan tata letaknya, baffle, fouling, dan sisi tempat fluida panas mengalir; tanpa geometri, atau sebagai alternatif yang tidak tercentang, luas dan koefisien keseluruhan.

- **Bejana:** diameter dalam, panjang antar tangen, kepala, dan orientasi, dengan volume dan tinggi cairan yang diambil darinya dalam mode dinamis.

- **Katup kendali:** Kv atau Cv terukur, karakteristik, dan bukaan: seperti yang ditulis lembar, jika tidak, bukaan yang membuat katup itu sendiri, diselesaikan bersama masukannya, membawa keluarannya ke tekanan pada lembar. Cairan yang mengalami flash melintasi katup membuatnya tersedak pada koefisien alirnya, sehingga katup semacam itu mempertahankan spesifikasi tekanannya dan perubahan koefisien ditawarkan dalam keadaan tidak tercentang.

Pemeriksaan membandingkan lembar dengan dirinya sendiri (kenaikan tekanan terhadap head dan densitas, daya poros terhadap daya hidrolik dan efisiensi, luas terhadap tabung, duty terhadap U, luas, dan LMTD, Kv terukur terhadap yang dibutuhkan) dan dengan titik operasi simulasi. Setelah perubahan dibuat, flowsheet diselesaikan dan keluarannya dibandingkan dengan lembar. Dengan pilihan peralatan baru, item baru dibuat dengan aliran masuk dan keluar yang dinamai seperti pada lembar, dan aliran masuk diatur pada suhu, tekanan, dan laju alir kasus operasi; komposisinya diatur secara manual kecuali fluida dinamai menurut salah satu senyawa.




![Lembar data kompresor pada contoh pemrosesan gas alam yang dimasukkan ke dalam kompresornya: keluarannya sesuai dengan lembar.](images/screens_cad/import_datasheet.png)

*Lembar data kompresor pada contoh pemrosesan gas alam yang dimasukkan ke dalam kompresornya: keluarannya sesuai dengan lembar.*



#### Batasan

- Gambar tanpa data aliran membangun topologi, dan komposisi serta spesifikasi diatur secara manual.

- Reaktor dibangun tanpa reaksi; tambahkan reaksi dan spesifikasi setiap reaktor setelah pembangunan.

- Penukar panas yang ditempatkan pada rating shell and tube mungkin tidak dapat diselesaikan jika solusi sebelumnya memiliki keluaran panas pada suhu masukan dingin, atau jika sisi panasnya mengembun.

