# Sistem Pabrik dan Sistem Pendukung

#### Ikhtisar {#ikhtisar-72}

Sebuah pabrik proses tidak hanya terdiri atas proses utamanya. Di sekitarnya terdapat sistem pelepasan tekanan dan flare, drainase, pengolahan limbah cair, dan utilitas: air pendingin, steam, gas bahan bakar, nitrogen, udara instrumen, dan air pemadam kebakaran. Masing-masing sistem ini memiliki diagram alir, daftar jalur, dan lembar data sendiri, dan para insinyur yang merancangnya biasanya mengerjakannya secara terpisah dari proses.

DWSIM menyimpan sistem-sistem ini dalam diagram alir yang sama dengan proses utama. Setiap objek dan setiap aliran mencatat sistem pabrik tempatnya berada, dan juga dapat mencatat area atau unit pabrik. Jika sebuah objek tidak memiliki sistem, objek tersebut termasuk proses utama, sehingga diagram alir yang disimpan dengan versi sebelumnya terbuka dengan semua objek berada di proses utama. Ketika sistem-sistem sudah ditetapkan, diagram alir, pabrik 3D, gambar CAD, dan laporan dapat menampilkan satu sistem pada satu waktu, dan DWSIM dapat membuat dokumen setiap sistem dalam foldernya sendiri.

Sistem pabrik, tampilan, dan dokumen sebuah sistem merupakan bagian dari DWSIM versi terbuka, di kedua antarmuka. Wisaya Sistem Pendukung (*Auxiliary Systems*), yang menambahkan seluruh sistem ke pabrik, merupakan bagian dari DWSIM Patreon, dan setiap sistem yang ditambahkannya memerlukan level dari blok-blok yang digunakannya (Bagian [Wisaya Sistem Pendukung](#sec:aux-wizard)).

#### Sistem-Sistem Pabrik

Sebuah diagram alir selalu memiliki proses utama. Sistem-sistem lainnya termasuk dalam jenis-jenis berikut, masing-masing dengan nama bawaan, kode untuk nomor gambar, dan warna:

- pelepasan tekanan dan flare (REL);

- drainase tertutup (CDR), drainase air berminyak dan air hujan (ODR, SDR);

- pengolahan limbah cair (ETP);

- air pendingin (CWS), steam dan kondensat (STM), gas bahan bakar (FGS), nitrogen (NIT), udara instrumen (IAS), dan air pemadam kebakaran (FWS).

Anda dapat mengganti nama sebuah sistem serta mengubah kode dan warnanya. Jika Anda menghapus sebuah sistem, objek-objeknya kembali ke proses utama, sedangkan proses utama itu sendiri tidak dapat dihapus.

##### Menetapkan Objek

Buka **Tampilan \> Sistem Pabrik \> Pengelola Sistem Pabrik...** (*View \> Plant Systems \> Plant Systems Manager...*) di jendela diagram alir. Jendela ini mencantumkan sistem-sistem pabrik di bagian atas, beserta nama, kode, jenis, dan warnanya, serta objek-objek di bawahnya, yang disaring berdasarkan sistem yang dipilih dalam daftar. Daftar objek menampilkan sistem dan area setiap objek, dan Anda dapat mengubah keduanya di sana. Tombol **Tambah Sistem** (*Add System*) dan **Hapus Sistem** (*Remove System*) mengelola daftar sistem.

Anda juga dapat memilih objek pada diagram alir dan menggunakan entri **Sistem Pabrik** (*Plant System*) pada menu klik kanan untuk memasukkannya ke dalam sebuah sistem. Pada antarmuka lintas platform, bagian Informasi Umum (*General Info*) pada setiap editor memiliki baris **Sistem pabrik** (*Plant system*) dan **Area atau unit** (*Area or unit*).

##### Usulan

DWSIM mengenali beberapa objek dan mengusulkan sistem untuk objek tersebut. Ketika Anda mengklik **Usulkan Sistem** (*Propose Systems*), jendela mencantumkan setiap usulan beserta alasannya dan sebuah kotak centang, dan **Terapkan Usulan yang Dicentang** (*Apply the Checked Proposals*) menerapkan usulan yang Anda pertahankan. DWSIM mengusulkan sistem-sistem berikut:

- jaringan flare (RELIEF-NET dan FLARE) dan flare masuk ke pelepasan tekanan dan flare, dan jaringan air pemadam kebakaran (FW-NET) masuk ke air pemadam kebakaran;

- aliran keluaran sebuah katup pelepas masuk ke pelepasan tekanan dan flare, sedangkan katup itu sendiri tetap bersama peralatan yang dilindunginya, seperti pada P&ID;

- blok-blok air limbah masuk ke pengolahan limbah cair, tetapi hanya jika diagram alir juga memiliki operasi unit lain, karena dalam pabrik pengolahan air limbah blok-blok tersebut merupakan proses utama;

- aliran uap air murni masuk ke steam, dan aliran nitrogen murni masuk ke nitrogen;

- aliran di antara dua objek dari sistem pendukung yang sama ikut bersama objek-objek tersebut, demikian pula aliran yang memiliki objek pendukung di satu ujung dan tidak terhubung ke apa pun di ujung lainnya.

##### Tampilan

Menu **Tampilan \> Sistem Pabrik** (*View \> Plant Systems*) memiliki tiga tampilan diagram alir:

- **Warnai per sistem** (*Colour by system*) menggambar halo dengan warna sistemnya di sekeliling setiap objek dari sistem pendukung, dengan legenda di kanan bawah;

- **Tampilkan satu sistem** (*Show one system*) menggambar sistem yang dipilih secara penuh dan memudarkan bagian pabrik lainnya;

- **Sembunyikan sistem** (*Hide the systems*) kembali ke diagram alir biasa.

Jendela 3D mengikuti tampilan tersebut: item-item setiap sistem mengambil warna sistemnya, atau memudar ketika sistem lain ditampilkan. Ketika Anda mengubah sebuah sistem atau tampilan, adegan 3D dibangun ulang.

#### Dokumen Sebuah Sistem

Dialog CAD (*CAD Tools*), yang dijelaskan di bagian Gambar dengan CADCraft, memiliki baris **Sistem pabrik** (*Plant system*) ketika pabrik memiliki sistem pendukung. Baris ini bekerja sebagai berikut:

- untuk PFD dan P&ID, DWSIM hanya menggambar sistem yang dipilih. Sebuah jalur yang melintasi batas sistem berakhir pada konektor antarhalaman (off-page connector) yang menyebutkan peralatan di sisi lain, seperti “FROM PRO E-101”, dan nomor gambar memuat kode sistem, seperti PFD-CWS-001;

- untuk gambar peralatan, isometrik, dan lembar data, DWSIM hanya mencentang item dari sistem yang dipilih;

- untuk denah tata letak (plot plan), DWSIM menggambar seluruh pabrik dan memberi peralatan dari sistem yang dipilih garis luar yang lebih tebal dengan warna sistem tersebut, beserta catatan yang menyebutkan nama sistem tersebut.

Jendela laporan di kedua antarmuka memiliki kolom **Sistem pabrik**, dengan **Seluruh pabrik** (*Whole plant*) sebagai bawaan. Jika Anda memilih sebuah sistem, bagian-bagian yang mencantumkan setiap objek hanya mencantumkan objek dari sistem tersebut, gambar diagram alir menampilkan sistem itu dengan bagian lainnya dipudarkan, dan subjudul menyebutkan nama sistem tersebut. Bagian-bagian yang objeknya Anda pilih sendiri tetap mempertahankan pilihan Anda.

Jendela Sistem Pabrik (*Plant Systems*) memiliki dua tombol lagi untuk sistem yang dipilih:

- **Buat Dokumen** (*Make the Documents*) membuat PFD, P&ID, denah tata letak, lembar data, dan gambar peralatan sistem tersebut, beserta daftar peralatan dan daftar jalurnya sebagai file CSV serta sebuah file simulasi sistem tersebut, dalam folder tersendiri (misalnya “CWS - Air pendingin”) di samping gambar-gambar lainnya, lalu membuka folder tersebut. Gambar-gambar tersebut memerlukan CADCraft;

- **Simpan sebagai Simulasi...** (*Save as Simulation...*) menulis sistem tersebut ke file simulasi tersendiri. File tersebut berisi objek-objek sistem dan aliran-aliran yang melintasi batasnya, beserta kondisinya, sehingga file tersebut terbuka dengan umpan dan produknya sendiri.

#### Wisaya Sistem Pendukung {#sec:aux-wizard}

Wisaya Sistem Pendukung (*Auxiliary Systems*) menambahkan seluruh sistem ke pabrik. Buka wisaya ini dari **Tampilan \> Sistem Pabrik \> Tambah Sistem Pendukung...** (*View \> Plant Systems \> Add Auxiliary Systems...*) di jendela diagram alir, atau dari tombol **Tambah Sistem Pendukung...** pada jendela Sistem Pabrik. Jalankan perhitungan diagram alir sebelum Anda membuka wisaya, karena ukuran sistem-sistem ditentukan dari hasil proses.

Wisaya ini memiliki langkah-langkah berikut:

1.  **Proses Utama** (*Main Process*) menawarkan untuk menerapkan usulan DWSIM terlebih dahulu, sehingga objek-objek yang dikenalinya keluar dari proses utama;

2.  **Sistem** (*Systems*) mencantumkan sistem-sistem yang dapat ditambahkan oleh wisaya, masing-masing dengan deskripsi singkat. Jika sebuah sistem tidak dapat ditambahkan ke diagram alir ini, sistem tersebut ditampilkan sebagai tidak tersedia beserta alasannya, dan jika sebuah sistem memerlukan level DWSIM Patreon yang lebih tinggi, sistem tersebut menampilkan levelnya dan tetap terkunci;

3.  satu langkah untuk setiap sistem yang dipilih, dengan basis desainnya dan pratinjau dari apa yang akan ditambahkannya;

4.  **Tinjau** (*Review*) merangkum sistem-sistem sebelum DWSIM membangunnya.

Ketika Anda mengklik Selesai (*Finish*), DWSIM menambahkan objek-objek setiap sistem di bawah gambar, dalam wilayahnya sendiri, menghubungkannya satu sama lain dan ke aliran-aliran pabrik, lalu memasukkannya ke dalam sistemnya. Objek-objek yang sudah ada di diagram alir tetap berada di tempatnya. Jika sebuah tag sudah digunakan, objek baru mendapat akhiran, seperti E-1-2. Seluruh pekerjaan wisaya dapat dibatalkan dengan satu langkah undo.

##### Pelepasan Tekanan dan Flare

Langkah ini menanyakan tekanan balik pada keluaran katup pelepas yang membuang ke flare (1.5 bar secara bawaan) dan apakah pabrik mengosongkan cairan dari header flare. Pratinjau menampilkan jumlah katup pelepas, beban terbesar ke flare, jenis flare, dan ukuran header. DWSIM mengaktifkan sistem pelepasan tekanan pada pabrik 3D (lihat bagian DWSIM 3D: Diagram Alir sebagai Pabrik 3D) dengan basis ini. Pada level 3 DWSIM Patreon, wisaya juga dapat menempatkan jaringan flare RELIEF-NET pada diagram alir, beserta aliran-alirannya, dalam sistem pelepasan tekanan.

##### Drainase Tertutup

Drainase fluida yang mudah terbakar atau beracun dialirkan ke drum drainase tertutup, dan pompanya mengosongkan drum tersebut dalam satu jam ke tangki slop. Langkah ini menanyakan tekanan batas yang di atasnya sebuah drainase berbahaya diberi dua katup seri (10 bar gauge secara bawaan). Pada diagram alir, umpan drum adalah cairan dari hold-up berbahaya terbesar, pada laju alir pompa. Objek-objeknya adalah drum V-CDR, pompa P-CDR, mixer MIX-SLOP, dan tangki slop TK-SLOP.

##### Drainase Air Berminyak dan Air Hujan

Corong drainase air dan fluida inert serta air hujan dari area proses yang diperkeras dialirkan ke separator minyak-air (API 421). Langkah ini menanyakan intensitas hujan desain dari kurva IDF setempat (120 mm/h secara bawaan), koefisien limpasan (0.9), dan kandungan minyak dalam air berminyak (1 %). Debit hujan adalah Q = C i A pada area yang diperkeras. Separator OWS mengirim minyaknya ke tangki slop jika drainase tertutup ditambahkan dalam penggunaan wisaya yang sama, dan mengirim airnya, OWS-WATER, ke pengolahan limbah cair. Sistem ini memerlukan air di antara senyawa-senyawa simulasi.

##### Pengolahan Limbah Cair

Langkah **Sumber Limbah Cair** (*Effluent Sources*) mencantumkan produk air dari pabrik, yaitu aliran produk yang setidaknya 90 % berupa air, dan Anda dapat memilih hingga enam di antaranya. Air dari separator minyak-air masuk dalam daftar ketika drainase air berminyak ditambahkan dalam penggunaan wisaya yang sama.

Langkah **Kualitas Limbah Cair** (*Effluent Quality*) menampilkan COD yang diperkirakan DWSIM dari kebutuhan oksigen teoretis senyawa organik terlarut dari sumber-sumber tersebut, serta minyak yang diperkirakannya dari hidrokarbon berat. Koreksi COD dan masukkan total padatan tersuspensi, total nitrogen Kjeldahl, amonia, alkalinitas, dan pH dari data pabrik.

Langkah **Rangkaian Pengolahan** (*Treatment Train*) mengusulkan tahapan berdasarkan kualitas tersebut, dan Anda dapat mengubahnya:

- flotasi udara terlarut (dissolved air flotation) jika terdapat minyak;

- netralisasi pH jika pH berada di luar rentang 6 sampai 9;

- lumpur aktif, atau reaktor UASB sebelum lumpur aktif jika COD di atas 2 000 mg/L;

- filter tersier opsional dengan disinfeksi UV.

Rangkaian ini dimulai dengan karakterisasi influen dari blok-blok air limbah (lihat bagian tentang karakterisasi influen blok air limbah) dan berakhir pada aliran ETP-EFFLUENT. Wisaya menambahkan senyawa-senyawa blok air limbah ke simulasi (serta gas-gas biogas jika reaktor UASB dipilih), dan rangkaian tersebut mendapat paket properti NRTL tersendiri, sehingga paket properti proses tidak berubah. Lumpur aktif menggunakan klarifier ideal di dalam blok. Pengolahan limbah cair memerlukan level 2 DWSIM Patreon.

##### Air Pendingin

Setiap cooler dan setiap kondensor proses yang keluarannya setidaknya 5 K di atas temperatur suplai mendapat satu pengguna air pendingin. Langkah ini menanyakan temperatur suplai dan temperatur kembali (30 dan 40 °C secara bawaan), dan pratinjau menampilkan laju alir air pendingin, penguapan menara pendingin, serta make-up-nya beserta blowdown pada 5 siklus konsentrasi. Jika keluaran sebuah cooler terlalu dingin untuk air pendingin, pratinjau menyebutkannya dan cooler tersebut tidak diikutsertakan.

Setiap pengguna adalah sebuah pemanas yang membaca bebannya dari aliran energi cooler-nya, sehingga air pendingin mengikuti proses ketika beban-bebannya berubah. Aliran balik bergabung dan melewati menara pendingin, yang mendinginkan air kembali ke temperatur suplai, lalu pompa P-CW dan sebuah recycle menutup loop.

##### Steam

Setiap pemanas dan reboiler hingga 240 °C mengambil steam pada level terendah yang mencapai temperatur keluarannya: tekanan rendah (5 bar) hingga 130 °C, tekanan menengah (12 bar) hingga 170 °C, dan tekanan tinggi (42 bar) hingga 240 °C. Sebuah pompa air umpan dan boiler B-STM menghasilkan steam pada level tertinggi yang dibutuhkan, dan katup penurun tekanan (let-down valve) mengumpankan level yang lebih rendah. Setiap pengguna mendapat sebuah kondensor steam, dan kondensatnya dikumpulkan. Langkah ini menanyakan temperatur air umpan (105 °C secara bawaan). Laju alir steam berasal dari beban diagram alir yang sudah diselesaikan, sehingga laju alir tersebut tidak mengikuti proses jika proses berubah kemudian.

##### Gas Bahan Bakar

Pemanas di atas 240 °C adalah fired heater. Gas alam mengalir melalui knock-out drum V-FG dan katup kontrol tekanan PCV-FG ke burner fired heater dan boiler steam, jika steam ditambahkan dalam penggunaan wisaya yang sama. Bahan bakar setiap burner adalah bebannya dibagi dengan efisiensi (85 % secara bawaan) dan dengan nilai kalor gas alam. Wisaya menambahkan metana ke simulasi jika senyawa tersebut belum ada.

##### Nitrogen

Sebuah kompresor udara, after-cooler, dan generator PSA menghasilkan nitrogen dengan kemurnian sekitar 99.5 %, yang dialirkan ke pengguna melalui sebuah receiver. Setiap tangki mengambil nitrogen yang menggantikan cairan yang dipompanya keluar, setiap bejana dan kolom mengambil purge (2 Nm<sup>3</sup>/h secara bawaan), dan Anda dapat menambahkan pengguna lain. Wisaya menambahkan nitrogen dan oksigen ke simulasi jika senyawa tersebut belum ada.

##### Udara Instrumen

Sebuah kompresor, after-cooler, dan receiver mengumpankan katup-katup kontrol pabrik. DWSIM menghitung satu loop kontrol untuk setiap katup, bejana, tangki, pemanas, cooler, penukar panas, pompa, dan kompresor proses, dan tiga untuk setiap kolom, dan setiap katup kontrol mengambil 1.5 Nm<sup>3</sup>/h secara bawaan. Anda dapat menambahkan pengguna lain, seperti analyzer dan udara pabrik.

##### Air Pemadam Kebakaran

Wisaya Sistem Air Pemadam Kebakaran (*Fire Water System*) membangun jaringan FW-NET pada pabrik dengan pengaturan bawaannya: hidran pada jaringan cincin dan standar terbaru untuk lokasi tersebut. Langkah ini menanyakan jenis sistem dan lokasinya, dan jendela proteksi kebakaran digunakan untuk mengedit jaringan setelahnya. Air pemadam kebakaran memerlukan level 3 DWSIM Patreon.

#### Dari Skrip

FluentAPI menyediakan sistem-sistem melalui `flowsheet.Systems`: API ini menambahkan, mengedit, dan menghapus sistem, menetapkan objek dan area, mencantumkan anggota sebuah sistem, serta mengusulkan dan menerapkan sistem yang dikenali DWSIM. `flowsheet.Systems.SaveSystem(id, path)` menyimpan sebuah sistem sebagai simulasi, dan `CadExport.ExportSystemPFD` serta `CadExport.ExportSystemDocuments` membuat gambar dan dokumennya.

#### Catatan dan Batasan

- Ukuran sistem pendukung ditentukan dari hasil proses pada saat wisaya dijalankan. Hanya air pendingin yang membaca beban proses; sistem lainnya mempertahankan laju alir pada saat itu, jadi jalankan wisaya lagi pada salinan pabrik setelah terjadi perubahan besar.

- Reaktor biofilm moving bed (MBBR) tidak ditawarkan dalam pengolahan limbah cair, karena keadaan tunaknya tidak konvergen dengan klarifier terpisah pada penentuan ukuran pertama.

- Udara instrumen dan nitrogen merupakan perkiraan berdasarkan aturan praktis dan jumlah peralatan pada diagram alir; gantilah dengan data proyek jika Anda memilikinya.

- Editor objek klasik tidak memiliki baris sistem dan area. Gunakan menu klik kanan dan jendela Sistem Pabrik (*Plant Systems*) sebagai gantinya.

