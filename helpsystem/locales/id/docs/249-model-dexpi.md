# Model DEXPI

DEXPI adalah format pertukaran terbuka industri proses untuk P&ID dan diagram alir proses: file yang membawa peralatan, perpipaan, instrumentasi, dan data proses sebagai objek, dengan gambar di sampingnya, sehingga satu alat teknik membaca apa yang ditulis alat lain. File DEXPI memuat salah satu dari dua model. Model proses menggambarkan proses seperti yang dilakukan simulator: langkah proses, aliran dengan kondisi dan komposisinya, aliran energi, dan kendali. Model pabrik adalah isi sebuah P&ID: peralatan dengan nozel, perpipaan dengan katup dan fitting-nya, instrumen, dan loop kendali.

DWSIM bekerja dengan keduanya, dalam kedua arah, dari menu CAD (*CAD Tools*):

- **Ekspor Model Proses DEXPI:** menulis flowsheet sebagai model proses.

- **Ekspor Model P&ID DEXPI:** menulis P&ID flowsheet sebagai model pabrik.

- **Impor Diagram Alir dari Gambar (PFD, P&ID):** membangun flowsheet dari satu file DEXPI atau dari beberapa file, dan memperbarui flowsheet yang sudah ada dengan revisi baru modelnya.

Kedua ekspor adalah bagian dari DWSIM dan tidak membutuhkan SolidCraft, CADCraft, atau Asisten AI. Impor membaca file dengan dwsim-dexpi, program kecil yang dipasang sekali, yang dijelaskan berikutnya.

#### Program dwsim-dexpi

File DEXPI dibaca oleh dwsim-dexpi, program gratis yang didistribusikan tersendiri. Program ini dibangun di atas pustaka pyDEXPI dan dilisensikan, seperti pustaka itu, di bawah GNU Affero General Public License; DWSIM hanya menjalankannya dan membaca file yang ditulisnya. Program ini membaca file DEXPI 2.0 dan 2.0.1 serta file XML Proteus dari DEXPI 1.3, dan tidak membutuhkan Python atau apa pun yang lain terpasang. Untuk memasangnya:

1.  Unduh paket untuk sistem Anda (Windows, Linux, atau macOS) dari https://github.com/DanWBR/dwsim-dexpi/releases/latest.

2.  Ekstrak ke folder `extenders/dexpi` di bawah folder tempat DWSIM terpasang. Program juga dapat berada di folder mana pun yang disebut oleh variabel lingkungan `DWSIM_DEXPI_HOME`, atau di folder pada `PATH`.

3.  Baca file DEXPI lagi.

Jika program tidak ada, impor menyatakannya, dengan halaman unduhan dan folder tempat mengekstraknya, dan menawarkan untuk membuka halaman itu. Setiap pembacaan memakan waktu beberapa detik, sebagian besar untuk memulai program.

#### Mengekspor Flowsheet sebagai Model Proses DEXPI

CAD \> Ekspor Model Proses DEXPI (*CAD Tools \> Export DEXPI Process Model*) meminta nama file dan menulis flowsheet sebagai model proses DEXPI 2.0.1 (file .xml). Log flowsheet menyebutkan berapa banyak langkah proses, aliran, aliran energi, dan loop kendali yang ditulis, dan apa yang dikecualikan. Selesaikan flowsheet terlebih dahulu: nilai yang ditulis adalah nilai yang dimilikinya pada saat itu. File memuat:

- **Langkah proses:** setiap operasi unit sebagai langkah proses DEXPI sesuai jenisnya (pompa sebagai pumping, kompresor sebagai compressing, heater, cooler, dan penukar panas sebagai langkah perpindahan panasnya, kolom sebagai distilling atau absorbing, reaktor sebagai reacting chemicals, bejana separator sebagai separating by flash, katup sebagai regulating flow, mixer dan splitter, tangki, filter, dan pipa), dinamai menurut tag-nya.

- **Port:** satu untuk setiap aliran material yang terhubung, dengan perannya jika model memilikinya: keluaran uap dan cair sebuah bejana, produk atas dan bawah sebuah kolom, umpan.

- **Umpan dan produk:** aliran yang masuk dan meninggalkan flowsheet dimulai pada sebuah source dan berakhir pada sebuah sink.

- **Aliran:** suhu, tekanan, dan laju alir massa, masing-masing ditandai sebagai ditetapkan (umpan) atau dihitung, dan komposisi sebagai fraksi mol dan sebagai laju alir massa setiap senyawa. Semuanya diberikan untuk aliran secara keseluruhan dan untuk setiap fasa yang ada (uap, cair, cairan kedua, dan padat), dengan laju alir, densitas, viskositas, laju alir volume, dan entalpi spesifik fasa tersebut.

- **Komponen:** dicantumkan sekali, masing-masing dengan nomor CAS-nya dan, untuk senyawa pada basis data DWSIM yang memilikinya, nama IUPAC dan pengenal ChEBI, dua pengenal yang dipakai standar untuk menamai senyawa murni. Senyawa yang ditambahkan pengguna, tanpa nomor CAS, ditulis dengan namanya saja.

- **Data peralatan:** apa yang dimiliki flowsheet yang sudah diselesaikan untuk setiap item: kenaikan tekanan dan head pompa, daya dan efisiensi kompresor atau ekspander, duty heater atau cooler, duty dan luas penukar panas, penurunan tekanan katup, pipa, atau orifice, volume CSTR atau PFR.

- **Kolom rigorous:** tray di antara kondensor dan reboiler, setiap umpan dan penarikan samping pada tray tempatnya berada, rasio refluks, serta duty kondensor dan reboiler. Umpan pada tahap kondensor atau reboiler ditulis sebagai refluks atau sebagai boil-up.

- **Aliran energi:** masing-masing sebagai aliran energi dengan nilainya, termal untuk duty panas dan mekanis untuk daya poros pompa, kompresor, dan ekspander.

- **Kendali:** setiap pengendali PID sebagai sistem instrumentasi: aktivitas yang mengukur tekanan, suhu, laju alir, atau level sebuah aliran atau item, aktivitas yang mengendalikannya, dengan setpoint, dan katup yang dikenainya. Pengukur ditulis sebagai aktivitas pengukuran.

- **Diagram:** sebuah blok dengan tag untuk setiap item di tempat flowsheet memilikinya, dan aliran digambar di antara portnya, sehingga tata letak ikut bersama model.

Adjust, spesifikasi, pengendali Python dan MPC, dan blok lain tanpa aliran material dikecualikan, dan log mencantumkannya.

#### Mengekspor P&ID sebagai Model Pabrik DEXPI

CAD \> Ekspor Model P&ID DEXPI (*CAD Tools \> Export DEXPI P&ID Model*) menulis P&ID flowsheet sebagai model pabrik DEXPI 2.0.1, bentuk yang dipakai alat P&ID untuk bertukar gambar. Isinya sama dengan yang dinyatakan gambar P&ID pada menu CAD, dengan tag, nomor jalur, tanda nozel, dan nomor loop yang sama. File memuat:

- **Peralatan:** setiap operasi unit sebagai kelas peralatan sesuai jenisnya, dengan tag dan satu nozel untuk setiap aliran yang terhubung.

- **Bagian dalam jalur:** katup, mixer dan splitter sebagai tee, katup pelepas, dan pelat orifice.

- **Jalur:** setiap aliran material sebagai jalur dengan nomor, kode fluida, dan ukuran nominalnya, dari nozel atau bagian yang ditinggalkannya ke yang dimasukinya. Umpan dan produk berakhir pada konektor di luar halaman.

- **Instrumen:** setiap pengendali dan pengukur sebagai instrumen dengan huruf dan nomor loopnya, titik yang diindranya (nozel peralatan atau jalur) dan, untuk pengendali yang menggerakkan katup, aktuator dan katupnya.

- **Data desain:** head, daya, dan laju alir pompa, daya kompresor atau turbin, duty dan luas heater atau penukar panas, dan volume tangki atau bejana, dari flowsheet yang sudah diselesaikan.

- **Diagram:** setiap item di tempat flowsheet memilikinya, digambar sebagai kontur polos dengan tag-nya, jalur dengan nomornya, dan gelembung instrumen dengan jalur sinyalnya.

Aliran yang dinamai menurut nomor jalur, seperti impor P&ID menamainya (DN80-MNb-47121-75HB13), mempertahankan nomor itu, dengan ukuran, kode fluida, dan kelas perpipaannya, pada model ini, pada gambar P&ID, dan pada daftar jalur. Karena itu flowsheet yang dibangun dari P&ID keluar kembali dengan nomor jalur asalnya. Aliran energi, adjust, dan blok logika lainnya dikecualikan, dan catatan pada log flowsheet menyatakannya. Simbol diagram berupa kontur polos, lebih sederhana daripada simbol gambar P&ID.

#### Mengimpor Model DEXPI

File DEXPI dibuka dengan CAD \> Impor Diagram Alir dari Gambar (PFD, P&ID) (*CAD Tools \> Import Flowsheet from Drawing (PFD, P&ID)*), wisaya pada bagian sebelumnya: pilih file .xml pada halaman Gambar dan klik Baca gambar. File dibaca apa adanya, sehingga Asisten AI tidak dibutuhkan dan file yang sama selalu memberikan pembacaan yang sama. Halaman kemudian menampilkan diagram model, jika file memilikinya, dengan titik pada setiap item, dan keempat halaman lainnya bekerja seperti pada gambar: peralatan dan jalur dapat dikoreksi, senyawa dan paket properti dipilih pada halaman Proses, dan halaman terakhir memeriksa, membangun, menyelesaikan, dan membandingkan.

##### Dari model proses

- **Peralatan:** setiap langkah proses sebagai objek DWSIM sesuai jenisnya, dengan tag langkah tersebut. Source dan sink menjadi ujung terbuka umpan dan produk. Katup penutup dan katup searah serta langkah transpor biasa dilewati, dan langkah pencampuran dan pemisahan menjadi mixer dan splitter.

- **Aliran:** suhu, tekanan, dan laju alir massa, dan komposisi, yang diberikan sebagai laju alir massa setiap senyawa, sebagai fraksi massa, atau sebagai fraksi mol. Fraksi mol diubah menjadi laju alir massa dengan bobot molekul senyawa setelah senyawa dipilih pada halaman Proses. Jika model memberikan fasa sebuah aliran, bagian uap ikut bersamanya dan membedakan keluaran uap dari keluaran cair.

- **Keluaran:** peran setiap port (produk atas atau bawah, uap, cair) menempatkan aliran pada keluaran yang sesuai pada bejana atau kolom.

- **Kolom:** kolom yang tray-nya diberikan model menjadi kolom rigorous dengan jumlah tahap tersebut di antara kondensor dan reboiler dan dengan rasio refluks dari model. Umpan atau penarikan samping yang portnya milik sebuah tray ditempatkan pada tray itu; yang dibiarkan model pada kolom itu sendiri ditempatkan pada tahap tengah, untuk dipindahkan di editor kolom.

- **Data peralatan:** duty, suhu, tekanan, efisiensi, rasio tekanan, luas, koefisien keseluruhan, dan volume yang diberikan sebuah langkah untuk dirinya sendiri. Data ini dipakai di tempat aliran membiarkan item terbuka: heater atau cooler tanpa suhu keluaran mengambil dutynya, penukar panas tanpa suhu keluaran mengambil duty atau luas dan koefisien keseluruhannya, kompresor tanpa tekanan keluaran mengambil rasio tekanannya. Halaman Periksa dan bangun mencantumkan setiap nilai yang diambil dari model.

- **Loop kendali:** setiap sistem instrumentasi yang mengukur sebuah variabel dan mengendalikannya menjadi pengendali PID yang membaca aliran atau item yang diukur dan menggerakkan katup yang dikenai aktivitas pengendali.

- **Komponen:** menurut namanya. Senyawa yang namanya tidak ada pada basis data dicari melalui nama lain yang diberikan model untuknya: pengenalnya, nama IUPAC-nya, pengenal ChEBI-nya, atau nomor CAS pada deskripsinya. Jadi model yang menamai air hanya sebagai oxidane atau sebagai CHEBI:15377 tetap menemukan Water. Halaman Periksa dan bangun menyebutkan senyawa mana yang ditemukan dengan cara itu.

##### Dari model pabrik (sebuah P&ID)

- **Peralatan:** peralatan bertag, menurut kelasnya: pompa, kompresor, penukar panas, bejana, tangki, kolom, filter, dan lainnya.

- **Katup:** katup yang digerakkan aktuator menjadi katup kendali, dengan tag loopnya, dan katup pengaman menjadi katup pelepas, masing-masing dengan tekanan setnya. Katup blok, katup searah, reducer, dan flensa dilewati.

- **Perpipaan:** jalur di antara item, masing-masing dengan nomor jalurnya (ukuran, kode fluida, nomor, dan kelas perpipaan). Cabang buntu, seperti drain dan sambungan instrumen, dikecualikan, dan tee dengan lebih dari dua jalur menjadi mixer atau splitter. Konektor di luar halaman adalah ujung terbuka umpan dan produk.

- **Nozel:** ketinggian setiap nozel pada peralatannya, yang membedakan bagian atas dari bagian bawah bejana, tangki, atau kolom.

- **Data desain:** duty dan luas desain penukar panas, head desain pompa, dan kapasitas tangki, dipakai sebagai spesifikasi item. Pompa mengambil kenaikan tekanan dari headnya pada air (1000 kg/m3), untuk dikoreksi sesuai fluida. Tekanan dan suhu desain setiap item disimpan untuk pemeriksaan yang dijelaskan di bawah.

- **Loop kendali:** setiap loop yang mengendalikan tekanan, suhu, laju alir, atau level menjadi pengendali PID yang membaca jalur, nozel, atau item yang diindra transmiternya dan menggerakkan katupnya.

P&ID tidak membawa suhu, tekanan, laju alir, atau komposisi, sehingga flowsheet yang dihasilkannya adalah peralatan dan sambungannya: masukkan umpan dan spesifikasi sebelum menyelesaikan, atau baca bersama model proses, seperti yang dijelaskan berikutnya. Wisaya memperlakukannya seperti gambar P&ID dan mengecualikan katup pelepas serta sambungan flare, drain, dan vent.

##### Beberapa file sebagai satu pabrik

Beberapa file DEXPI dapat dibaca sebagai satu pabrik: pilih bersama-sama pada dialog file, dan file-file itu tampil di kotak dipisahkan oleh titik koma. Dua kombinasi dipahami:

- **Lembar-lembar sebuah P&ID:** digabungkan di tempat jalur meninggalkan satu lembar pada konektor di luar halaman dan memasuki lembar lain. Konektor dipasangkan menurut rujukan yang dibuat satu terhadap nomor yang lain, menurut nomor yang dibagi keduanya, atau menurut nomor jalur yang diakhirinya, dan hanya jika satu pasangan cocok. Gambar menampilkan lembar-lembar berdampingan.

- **P&ID dan model proses dari pabrik yang sama:** model proses memberikan kondisi aliran, laju alir, komposisi, dan data peralatannya kepada jalur dan item P&ID yang bertag sama, sehingga flowsheet memiliki detail P&ID (katup kendali, loop kendali, nomor jalur) dan data model proses. Sebuah aliran menuju jalur yang menghubungkan dua item yang sama, melalui bagian yang hanya dimiliki P&ID. Persimpangan, yang tidak bertag pada P&ID, dicocokkan menurut item yang dihubungkannya. Catatan pada halaman terakhir menyebutkan berapa item dan aliran yang dicocokkan.

##### Apa yang ditambahkan halaman terakhir untuk sebuah model

- **Loop kendali:** pengendali PID dibangun dalam keadaan tidak aktif. Setelah flowsheet diselesaikan, loop tekanan, suhu, atau laju alir mengambil nilai terselesaikan dari apa yang diukurnya sebagai setpoint, dan setiap pengendali mengambil bukaan katupnya sebagai keluaran awalnya. Atur penalaan, dan setpoint loop level, sebelum simulasi dinamis.

- **Batas desain:** jika sebuah P&ID memberikan tekanan dan suhu desain peralatannya, flowsheet yang sudah diselesaikan diperiksa terhadapnya: hasil mencantumkan setiap aliran pada item yang berada di atas tekanan atau suhu desainnya, atau di bawah yang terendah. Penukar panas diperiksa terhadap batas terlebar dari kedua sisinya.

- **Katup pelepas:** katup pelepas hadir dengan tekanan setnya, yang ditampilkan pada catatan yang mengecualikannya. Jika dicentang pada halaman Peralatan, katup itu dibangun sebagai objek Katup Pelepas dengan tekanan set tersebut, terbuka penuh pada 10 % di atasnya.

- **Segmen pipa:** jika jalur memberikan ukurannya pada nomor jalur, Pipe segments for the sized lines membuat Segmen Pipa untuk masing-masing, dinamai menurut jalurnya, berupa lintasan lurus 10 m dengan diameter sesuai ukurannya, untuk diberi rute sebenarnya secara manual atau dengan Impor Segmen Pipa (*Pipe Segment*) dari Isometrik Perpipaan.

#### Memperbarui Flowsheet dari Revisi Baru

Flowsheet yang dibangun dari gambar atau model DEXPI dapat diperbarui ketika revisi baru tiba. Buka flowsheet, impor revisi baru dengan CAD \> Impor Diagram Alir dari Gambar (PFD, P&ID) (*CAD Tools \> Import Flowsheet from Drawing (PFD, P&ID)*) dan, pada halaman Periksa dan bangun, centang Update the items with the same tags, add nothing. Opsi ini muncul jika flowsheet sudah memiliki item dengan tag yang ada pada pembacaan, dan tombol kemudian bertuliskan Update the flowsheet.

Pembaruan menemukan setiap item menurut tag-nya, dan setiap aliran menurut tag-nya atau menurut dua item yang dihubungkannya. Umpan mengambil suhu, tekanan, laju alir, dan komposisi revisi baru, item mengambil spesifikasinya (suhu dan tekanan keluaran, rasio pembagian, dan data peralatan), dan dengan Solve and compare with the table dicentang, flowsheet diselesaikan dan dibandingkan dengan data aliran. Hasil mencantumkan berapa banyak item dan jalur yang ditemukan, item dan jalur revisi yang tidak dimiliki flowsheet, dan item flowsheet yang tidak ada pada revisi. Semuanya dibiarkan apa adanya: pembaruan tidak menambah, menghapus, atau menyambung ulang apa pun, sehingga perubahan pada peralatan atau perpipaan dilakukan secara manual atau dengan impor baru.

#### Pemeriksaan dengan Contoh

Ekspor dan impor diperiksa satu terhadap yang lain dengan contoh yang disertakan DWSIM dan dengan P&ID acuan dari spesifikasi DEXPI:

- **Soal Cavett, model proses:** setelah diekspor dan diimpor kembali, hasilnya memberikan bejana, katup, kompresor, dan mixer yang sama dengan aliran yang sama, ketiga recycle ditemukan lagi sebagai loop, dan aliran yang diselesaikan sesuai dengan nilai yang diekspor. Blok recycle ditulis sebagai langkah transpor biasa.

- **Soal Cavett, P&ID dan model proses bersama-sama:** kedua file yang diekspor, dibaca sebagai satu pabrik, mengembalikan 12 item dan 17 aliran beserta datanya, dan flowsheet yang dibangun ulang diselesaikan ke nilai yang diekspor.

- **Perbarui:** dengan umpan dinaikkan 10 % pada model yang diekspor, pembaruan menemukan semua 12 item dan 17 aliran, tidak menambahkan apa pun, dan setelah penyelesaian setiap laju alir aliran 10 % lebih tinggi.

- **Kolom:** kedua kolom contoh Distilasi Ekstraktif kembali sebagai kolom rigorous dengan 18 dan 38 tray, rasio refluks, dan umpannya pada tahap yang dimilikinya. Flowsheet yang dibangun ulang masih membutuhkan estimasi recycle-nya agar dapat diselesaikan, yang tidak dibawa oleh sebuah model.

- **Kendali:** kedua pengendali contoh Kendali Tekanan dan Level Separator kembali pada katupnya, dengan loop tekanan memakai tekanan terselesaikan sebagai setpoint-nya.

- **P&ID acuan:** setelah diimpor dan diekspor lagi, P&ID ini mempertahankan nomor jalur semua jalur yang dibangun, dan kedua loop kendalinya menjadi pengendali pada katupnya.

#### File DEXPI dan Asisten AI

Asisten AI (*The AI Assistant*) dapat bekerja pada file DEXPI di samping simulasi melalui server yang disertakan pyDEXPI (Model Context Protocol): asisten memuat file, mencari item menurut tag, mengikuti perpipaan, dan mencantumkan peralatan, jalur, dan instrumen, sehingga pertanyaan seperti jalur mana yang mencapai sebuah tangki, atau bagaimana tekanan desain sebuah P&ID dibandingkan dengan tekanan flowsheet, dapat diajukan di obrolan. pyDEXPI dipasang tersendiri (`pip install "pydexpi[mcp]"`, dengan Python 3.12 atau lebih baru) dan ditambahkan ke file `mcp_servers.json` milik asisten sebagai server yang perintahnya adalah `pydexpi-mcp`.

#### Dari Skrip

Alat yang sama berjalan dari skrip, dengan flowsheet Automation API atau flowsheet `Inner` milik FluentAPI:

- **CadExport.ExportDexpi(flowsheet, file):** menulis model proses.

- **CadExport.ExportDexpiPid(flowsheet, file):** menulis model P&ID.

- **ImportFromDrawing(flowsheet, file, ...):** dari impor CAD menerima file .xml DEXPI di tempat ia menerima gambar atau pembacaan yang tersimpan; beberapa file dimasukkan dalam satu teks, dipisahkan titik koma, dan `pipeSegments: true` membuat segmen pipa.

- **UpdateFromDrawing(flowsheet, file, ...):** memperbarui flowsheet dari revisi baru.

Program dwsim-dexpi juga dapat berjalan sendiri: `dwsim-dexpi model.xml -o model.reading.json` menulis pembacaan sebagai file JSON, yang dibuka wisaya dengan Open a saved reading, dan beberapa file dapat diberikan sekaligus. Jika sebuah model memberikan nilainya untuk beberapa kasus (kasus desain, kasus musim panas, dan kasus musim dingin), nilai tanpa kasus yang dibaca, jika tidak yang pertama; `--case NAME` membaca nilai kasus tersebut, dan catatan pembacaan mencantumkan kasus yang dimiliki model.

#### Batasan

- **Paket properti dan reaksi:** model DEXPI tidak memiliki keduanya. Impor meminta senyawa dan paket properti pada halaman Proses, dan reaktor dibangun tanpa reaksi.

- **Nama senyawa:** model yang menamai senyawanya dengan huruf atau kode internal, dan tidak memberikan nomor CAS atau pengenal lain, membutuhkan senyawa itu dipilih secara manual.

- **Model tidak lengkap:** banyak model proses DEXPI hanya membawa kondisi untuk sebagian aliran. Pemeriksaan mencantumkan umpan yang tidak memiliki suhu, tekanan, atau laju alir.

- **Recycle dan estimasi:** model tidak membawa estimasi awal untuk recycle atau kolom, sehingga flowsheet dengan recycle di antara kolom mungkin membutuhkannya dimasukkan sebelum dapat diselesaikan.

- **Pompa:** head pompa menjadi kenaikan tekanan dengan densitas air.

- **Loop kendali:** loop dibaca dengan satu pengukuran dan satu katup dan hadir dalam keadaan tidak aktif; loop level mempertahankan setpoint bawaan, karena keadaan tunak tidak menahan cairan di dalam bejana. Pengendali selain PID dikecualikan dari ekspor.

- **Katup pelepas:** katup pelepas dibangun sendiri; katup itu tidak terhubung ke jaringan flare.

- **Penukar panas:** kedua sisinya ditulis sebagai masukan dan keluaran biasa, dan ditemukan lagi saat impor menurut suhunya.

- **Kasus:** wisaya impor membaca satu kasus; kasus lain dibaca dengan program dwsim-dexpi dan dibuka sebagai pembacaan tersimpan.

- **Ekspor P&ID:** simbolnya berupa kontur polos, dan tanda insulasi pada nomor jalur ditulis sebagai jenis insulasi jalur.

