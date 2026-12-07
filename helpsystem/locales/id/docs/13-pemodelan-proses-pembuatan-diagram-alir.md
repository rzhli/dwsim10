# Pemodelan Proses (Pembuatan Diagram Alir)

#### Menyisipkan Objek Diagram Alir

Objek ditambahkan ke diagram alir dengan salah satu dari tiga cara:

- Seret ikonnya dari palet **Objek** ke diagram.

- Klik ganda ikonnya pada palet, yang menempatkan objek di tengah tampilan saat ini.

- Klik kanan area kosong pada diagram lalu pilih dari **Tambah Objek Baru** (*Add New Object*).

Aliran material dan energi, tabel properti, grafik, dan blok teks juga ada di menu **Sisipkan**, yang menempatkannya di tengah tampilan. Palet mengelompokkan objek berdasarkan kategori; kategori dipilih di bagian atas panel.

Elemen simulasi (objek) yang dapat ditambahkan ke diagram alir adalah:

- **Aliran Material:** digunakan untuk merepresentasikan materi yang masuk dan keluar dari batas simulasi serta melewati operasi unit. Pengguna harus menentukan kondisi dan komposisinya agar DWSIM dapat menghitung propertinya;

- **Aliran Energi:** digunakan untuk merepresentasikan energi yang masuk dan keluar dari batas simulasi serta melewati operasi unit;

- **Mixer:** digunakan untuk mencampur hingga tiga aliran material menjadi satu, sambil menjalankan semua neraca massa dan energi;

- **Splitter:** operasi unit neraca massa, yang membagi satu aliran material menjadi dua atau tiga aliran lain;

- **Katup:** bekerja seperti penurunan tekanan tetap pada proses, dengan properti aliran material keluaran dihitung berdasarkan prinsip bahwa ekspansi adalah proses isentalpik;

- **Pipa:** mensimulasikan proses aliran fluida (satu fasa atau dua fasa). Implementasi pipa di DWSIM memberi pengguna berbagai opsi konfigurasi, termasuk perpindahan panas ke lingkungan atau bahkan ke tanah pada pipa yang ditanam. Dua korelasi untuk perhitungan penurunan tekanan tersedia: Beggs dan Brill serta Lockhart dan Martinelli. Keduanya direduksi menjadi persamaan Darcy untuk aliran satu fasa;

- **Pompa:** digunakan untuk memberikan energi kepada aliran cair dalam bentuk tekanan. Prosesnya isentalpik, dan ketidakidealan diperhitungkan berdasarkan efisiensi pompa yang ditentukan pengguna;

- **Bejana Pemisah:** digunakan untuk memisahkan fasa uap dan cair dari suatu aliran menjadi dua aliran terpisah;

- **Kompresor:** digunakan untuk memberikan energi kepada aliran uap dalam bentuk tekanan. Proses idealnya isentropik (entropi konstan), dan ketidakidealan diperhitungkan berdasarkan efisiensi kompresor yang ditentukan pengguna;

- **Ekspander:** ekspander digunakan untuk mengekstraksi energi dari aliran uap bertekanan tinggi. Proses idealnya isentropik (entropi konstan), dan ketidakidealan diperhitungkan berdasarkan efisiensi ekspander yang ditentukan pengguna;

- **Pemanas:** mensimulasikan proses pemanasan aliran;

- **Pendingin:** mensimulasikan proses pendinginan aliran;

- **Reaktor Konversi:** mensimulasikan reaktor tempat reaksi konversi terjadi;

- **Reaktor Kesetimbangan:** mensimulasikan reaktor tempat reaksi kesetimbangan terjadi;

- **PFR:** mensimulasikan Reaktor Aliran Sumbat (PFR);

- **CSTR:** mensimulasikan Reaktor Tangki Berpengaduk Kontinu (CSTR);

- **Kolom Shortcut:** mensimulasikan kolom distilasi sederhana dengan hasil perkiraan menggunakan perhitungan shortcut;

- **Kolom Distilasi:** mensimulasikan kolom distilasi menggunakan model termodinamika rigorous;

- **Kolom Absorpsi:** mensimulasikan kolom absorpsi menggunakan model termodinamika rigorous;

- **Penukar Panas:** mensimulasikan penukar panas arus berlawanan menggunakan model termodinamika rigorous.

- **Pemisah Komponen:** model untuk mensimulasikan proses umum pemisahan komponen.

- **Pemisah Padatan:** model untuk mensimulasikan proses umum pemisahan senyawa padat.

Selain itu, operasi logika berikut tersedia di DWSIM:

- **Adjust:** digunakan untuk membuat suatu variabel sama dengan nilai yang ditentukan pengguna dengan mengubah nilai variabel lain (bebas);

- **Recycle:** digunakan untuk mencampur material hilir dengan material hulu pada diagram alir.

#### Menghubungkan/Memutuskan hubungan objek

Aliran material dan energi merepresentasikan massa dan energi yang mengalir di antara operasi unit. Ada dua cara untuk menghubungkannya:

- Pilih objek lalu gunakan combobox pada tab **Koneksi** (*Connections*) di panel Editor. Ada satu combobox per port masukan dan keluaran, yang mencantumkan aliran yang dapat dihubungkan padanya; memilih entri kosong memutuskan port tersebut.

- Klik **Hubungkan Objek** pada bilah alat, lalu klik objek sumber dan objek target secara bergantian. Mode ini tetap aktif sampai tombol diklik lagi atau Esc ditekan.

Menahan Shift sambil mengeklik ganda objek membuka tab Koneksinya secara langsung. **Putuskan Semua Koneksi** (*Disconnect All*), pada menu Sunting dan pada menu konteks diagram alir, menghapus seluruh koneksi objek yang dipilih sekaligus.




![Tab Koneksi pada panel Editor.](images/screens102/Captura de tela 2026-08-21 101928.png)

*Tab Koneksi pada panel Editor.*



#### Pengelolaan data proses

##### Memasukkan data proses

Data proses suatu objek - suhu, tekanan, laju alir, komposisi, dan parameter lain apa pun - dimasukkan pada panel **Editor**, yang di-dock di sebelah kiri jendela. Mengeklik objek pada diagram memunculkan editornya; mengeklik gandanya atau **Sunting/Lihat** (*Edit/View*) pada menu konteks objek juga demikian. Aliran dan operasi unit membuka editor yang tata letaknya seperti pada Antarmuka Klasik: operasi unit menampilkan koneksi, parameter perhitungan, dan hasilnya sebagai bagian-bagian dari satu halaman, dan editor aliran memiliki tab Data Masukan (*Input Data*), Hasil, Anotasi, Tabel Mengambang (*Floating Tables*), dan Utilitas. Objek lain menggunakan editor generik yang dibagi menjadi tab:

- **Koneksi** - port masukan dan keluaran.

- **Properti** - mode perhitungan dan data masukan yang diperlukannya, ditambah paket properti yang ditetapkan pada objek.

- **Properti Kustom** - properti yang ditambahkan oleh ekstensi yang dilampirkan pada objek.

- **Dinamika** - parameter yang hanya digunakan pada mode dinamis.

- **Hasil** - nilai hasil perhitungan, tersedia setelah objek diselesaikan.

- **Tampilan** - ukuran, rotasi, warna, dan label gambar pada diagram.

Hanya tab yang berlaku untuk objek yang dipilih yang ditampilkan. **Tampilan \> Tutup Semua Editor yang Terbuka** (*View \> Close All Opened Editors*) mengosongkan panel.




![Panel Editor.](images/screens102/Captura de tela 2026-08-21 101949.png)

*Panel Editor.*



#### Menjalankan Simulasi

DWSIM adalah simulator proses modular sekuensial, artinya semua perhitungan dilakukan per modul, sesuai dengan koneksi antarobjek. Kalkulator memeriksa apakah sebuah objek memiliki semua properti yang telah ditentukan dan, jika ya, meneruskan datanya ke objek hilir lalu menghitungnya, dengan mengulangi proses tersebut dalam loop sampai mencapai objek yang tidak memiliki koneksi hilir yang terhubung ke objek mana pun. Dengan cara ini, seluruh diagram alir dapat dihitung sebanyak yang diperlukan tanpa harus “memberi tahu” DWSIM objek mana yang harus dihitung. Pada kenyataannya, hal ini dilakukan secara tidak langsung jika pengguna mendefinisikan semua properti dan membuat semua koneksi antarobjek dengan benar.

Untuk menyelesaikan diagram alir, tekan F5, klik **Selesaikan** (*Solve*) pada bilah alat, atau gunakan **Solver \> Selesaikan**. Saat solver DWSIM bekerja, pesan ditampilkan pada panel Log. Pesan-pesan ini memberi tahu pengguna apakah objek berhasil dihitung atau terjadi galat saat menghitungnya, dan objek yang gagal ditandai merah pada diagram.

Tiga perintah lagi berada di sampingnya:

- **Batalkan** menghentikan eksekusi yang sedang berlangsung.

- **Paksa Hitung** menghitung ulang setiap objek, termasuk objek yang dianggap solver sudah mutakhir.

- **Kalkulator Diagram Alir Aktif** (F6) menangguhkan perhitungan ulang otomatis. Matikan saat melakukan serangkaian perubahan, lalu nyalakan kembali dan selesaikan satu kali.

Jika perhitungan selesai tanpa galat, Anda dapat melanjutkan untuk melihat hasilnya.




![Solver Diagram Alir sedang bekerja.](images/screens58/cpui_solving.png)

*Solver Diagram Alir sedang bekerja.*



#### Melihat Hasil

Hasil dapat dibaca di empat tempat:

- Panel **Hasil**: pilih objek dari daftar di bagian atas lalu baca properti hasil perhitungannya, baik sebagai kisi properti, nilai, dan satuan, maupun sebagai laporan teks.

- Panel **Aliran Material**: setiap aliran material berdampingan, satu kolom masing-masing, dengan satu baris per properti. Properti yang ditentukan pada aliran umpan juga dapat diedit di sini.

- Tab **Hasil** pada panel Editor, untuk objek yang sedang dipilih.

- **Hasil \> Penampil Laporan Markdown**, yang membuat laporan atas objek dan properti yang Anda pilih.

Diagram itu sendiri dapat dituliskan sebagai gambar PNG, gambar SVG, atau berkas PDF dari **Berkas \> Ekspor Diagram Alir**.




![Panel Hasil.](images/screens58/cpui_results.png)

*Panel Hasil.*






![Tab Hasil pada panel Editor.](images/screens58/cpui_objresults.png)

*Tab Hasil pada panel Editor.*



#### Keadaan Diagram Alir

Kelompok **Keadaan Diagram Alir** (*Flowsheet States*) pada bilah alat menyimpan snapshot bernama dari diagram alir yang sudah diselesaikan. **Simpan Keadaan Saat Ini** menyimpan solusi saat ini dengan sebuah nama, **Pulihkan yang Dipilih** mengembalikannya, dan **Hapus yang Dipilih** membuangnya. Ini adalah cara cepat untuk membandingkan kasus operasi tanpa menyimpan beberapa berkas.

#### Lembar Kerja

Panel **Lembar Kerja** (*Spreadsheet*) adalah lembar kerja biasa yang selnya juga dapat membaca dari dan menulis ke diagram alir. Enam fungsi membuat tautan tersebut:

- **GETOBJID** dan **GETOBJNAME** - pengenal dan nama suatu objek.

- **GETNAME** - nama objek dengan pengenal tertentu.

- **GETPROPVAL** dan **GETPROPUNITS** - nilai suatu properti objek, dan satuan yang digunakan untuk menyatakannya.

- **SETPROPVAL** - menuliskan nilai ke dalam properti suatu objek.

Nilai yang dibaca dan ditulis melalui fungsi-fungsi ini dikonversi ke dan dari sistem satuan simulasi, sehingga lembar kerja tetap berfungsi ketika satuan diubah.

Bilah alat di atas lembar menambah, mengganti nama, dan menghapus lembar kerja, menghitung ulangnya, mengimpor dan mengekspor data terhadap diagram alir, membuat grafik dari rentang yang dipilih, membuka dan menyimpan lembar sebagai berkas terpisah, serta mengatur perataan, jumlah desimal, dan penggabungan sel. Isinya disimpan di dalam berkas simulasi.

#### Skrip

Skrip merupakan bagian dari simulasi dan disimpan bersamanya. Skrip ditulis dan dijalankan di **Alat \> Manajer Skrip** (*Tools \> Script Manager*), dalam Python, C#, atau Visual Basic, dengan penyorotan sintaks, daftar cuplikan yang dapat diedit, dan tautan ke dokumentasi API skrip. Skrip Python berjalan pada interpreter IronPython yang disertakan dengan DWSIM atau pada instalasi CPython yang dikonfigurasi di jendela Preferensi.

Skrip dijalankan dengan **Jalankan** (*Run*), atau dengan **Jalankan Async**, yang menjaga antarmuka tetap responsif saat skrip yang panjang bekerja. Skrip juga dapat dilampirkan pada peristiwa diagram alir - kotak centang **Jalankan saat peristiwa** (*Run on event*) serta pemilih objek dan peristiwa di sebelahnya - sehingga berjalan dengan sendirinya ketika peristiwa itu terjadi.

#### Analisis Diagram Alir

Menu **Analisis Diagram Alir** memuat studi yang menjalankan solver berulang kali:

- **Analisis Sensitivitas** - memvariasikan satu variabel bebas di antara dua batas pada sejumlah titik, menyelesaikan diagram alir pada setiap titik dan mencatat variabel yang dipilih untuk diamati.

- **Pengoptimal Multivariabel** - meminimalkan atau memaksimalkan fungsi objektif dengan menyesuaikan sekumpulan variabel keputusan dalam batasnya.

- **Ringkasan Neraca Massa dan Energi** - apa yang masuk dan apa yang keluar dari batas diagram alir, serta ketidakseimbangan yang dihasilkan.

- **Grafik Properti** - grafik satu properti pada semua objek dengan jenis tertentu.

Kasus sensitivitas dan optimasi disimpan di dalam berkas simulasi, sehingga studi yang sudah disiapkan sekali tetap ada ketika berkas dibuka berikutnya.

#### Inspektor

**Inspektor** mencatat apa yang terjadi di dalam setiap perhitungan: rutin mana yang dipanggil, dengan argumen apa, dan nilai antara yang dihasilkannya. Inspektor diaktifkan dengan tombol kaca pembesar pada bilah alat dan dibaca di **Alat \> Laporan Inspektor** (*Tools \> Inspector Reports*), yang menampilkan laporan objek yang dipilih di sebelah kiri. Karena inspektor menyimpan jejak lengkap setiap panggilan, solver menjadi lebih lambat dan inspektor sebaiknya dimatikan lagi setelah pertanyaan yang menjadi alasan pembukaannya terjawab.

#### Utilitas Diagram Alir

DWSIM menyertakan sejumlah utilitas yang memberi pengguna informasi lebih banyak tentang proses yang disimulasikan. Utilitas tersebut dikumpulkan pada menu **Utilitas**:

- **Selubung Fasa** - selubung kesetimbangan fasa suatu aliran material, pada salah satu dari dua belas pasangan properti.

- **Selubung Biner** - diagram Txy, Pxy, dan xy untuk campuran biner.

- **Selubung Terner (LLE)** - selubung cair-cair campuran terner pada suhu dan tekanan tetap.

- **Titik Kritis Sejati** - titik kritis sejati suatu campuran (hanya Peng-Robinson dan Soave-Redlich-Kwong).

- **Hidrat Gas Alam** - kondisi pembentukan hidrat suatu aliran.

- **Properti Aliran Dingin Minyak Bumi** - properti aliran dingin suatu aliran minyak bumi.

- **Kurva Distilasi** - kurva distilasi suatu aliran dan properti produk minyak bumi. Setiap titik kurva dan properti menjadi properti aliran.

- **Penentuan Ukuran Katup Pengaman Tekanan** - luas orifis yang diperlukan katup pelepas.

- **Penentuan Ukuran Separator Gas-Cair** - dimensi separator vertikal dan horizontal.

- **Depresurisasi Bejana** - riwayat tekanan, suhu, laju alir yang dilepaskan, dan suhu dinding bejana yang dibuang tekanannya melalui orifis atau katup, atau melepaskan tekanan di bawah kebakaran kolam; utilitas ini berada pada menu Dinamika (lihat Bagian[Depresurisasi Bejana (Blowdown) (*Vessel Depressurization*)](23-operasi-unit.md#sec:vessel_depressurization)).

- **Internal Kolom** - fraksi banjir, penurunan tekanan, weeping, entrainment, dan backup downcomer pada tray, atau penurunan tekanan, holdup, HETP, dan tinggi unggun pada packing kolom rigorous yang sudah diselesaikan, tahap demi tahap, dengan penentuan ukuran untuk fraksi banjir target (lihat Bagian[Internal Kolom (Tray dan Packing) (*Column Internals*)](23-operasi-unit.md#sec:column_internals)).

**Properti Senyawa Murni**, yang sama sekali tidak memerlukan aliran, berada pada menu **Alat** bersama alat pembuatan senyawa dan karakterisasi minyak bumi.

Utilitas menghitung propertinya hanya untuk satu aliran. Pada sebagian besar kasus, objek ini harus sudah dihitung agar tersedia untuk dipilih pada jendela utilitas.

##### Properti Komponen Murni

Utilitas Properti Komponen Murni digunakan untuk melihat dan mengedit konstanta komponen murni, melihat properti molekul, dan properti umum yang bergantung pada suhu seperti Cp gas ideal, tekanan uap, viskositas cairan, dan entalpi penguapan.




![Penampil Properti Senyawa Murni.](images/screens58/cpui_pcpv.png)

*Penampil Properti Senyawa Murni.*



##### Selubung Fasa

Utilitas Selubung Fasa memungkinkan visualisasi hubungan yang ada antara properti termodinamika campuran komponen pada aliran material. Selubung fasa berikut dapat dibuat di DWSIM: Tekanan-Suhu, Tekanan-Entalpi, Tekanan-Entropi, Tekanan-Volume, Suhu-Tekanan, Suhu-Entalpi, Suhu-Entropi, Suhu-Volume, Volume-Tekanan, Volume-Suhu, Volume-Entalpi, dan Volume-Entropi.

###### Opsi Selubung

Untuk jenis selubung Tekanan-Suhu, kurva dan overlay tambahan berikut dapat diaktifkan dari tab Opsi Selubung:

- **Garis Kualitas** - menambahkan garis iso-kualitas (fraksi uap konstan) di dalam daerah dua fasa. Nilai fraksi mol uap dapat dikonfigurasi antara 0 dan 1.

- **Kurva Stabilitas** - memplot batas ketidakstabilan kesetimbangan cair-cair (LLE). Berfungsi dengan paket properti Peng-Robinson (PR) dan Soave-Redlich-Kwong (SRK).

- **Kurva Identifikasi Fasa** - memisahkan perilaku satu fasa yang menyerupai cairan dari yang menyerupai uap menggunakan EOS Peng-Robinson. Daerah di atas kurva sesuai dengan fasa yang menyerupai cairan.

- **Titik Operasi** - menandai suhu dan tekanan aliran material saat ini pada diagram.

- **Kesetimbangan Padat-Cair** - menggambar kurva solidus dan likuidus yang menunjukkan tempat fasa padat mulai terbentuk dan tempat pemadatan sempurna terjadi. Memerlukan senyawa dengan data peleburan (suhu peleburan dan entalpi peleburan).

- **Garis Widom** - memplot lokus maksimum kapasitas panas (Cp) dan kompresibilitas isotermal pada daerah superkritis, yang memanjang dari titik kritis. Kurva rata-rata dari keduanya juga ditampilkan. Garis-garis ini membagi daerah superkritis menjadi zona menyerupai cairan dan menyerupai uap.

###### Pengisian Daerah Fasa

Diagram Tekanan-Suhu menampilkan daerah berwarna semi-transparan dengan label yang mengidentifikasi keadaan termodinamika: Padat (S), Padat+Cair (S+L), Cair (L), Uap+Cair (V+L), Uap (V), dan Padat+Uap+Cair (S+V+L). Ketika garis Widom diaktifkan, daerah superkritis dibagi lebih lanjut menjadi zona menyerupai cairan (L-like) dan menyerupai uap (V-like).

###### Inisialisasi Kustom

Tab Inisialisasi BP dan Inisialisasi DP memungkinkan parameter awal kustom (suhu awal, tekanan, ukuran langkah, dan jumlah titik maksimum) untuk algoritma penelusuran kurva titik gelembung dan titik embun. Gunakan opsi ini ketika inisialisasi otomatis default menghasilkan kurva yang tidak lengkap atau tidak valid.




![Utilitas Selubung Fasa.](images/screens58/cpui_penv.png)

*Utilitas Selubung Fasa.*



##### Selubung Biner

Utilitas Selubung Biner adalah pembuat selubung fasa khusus untuk melihat diagram dua komponen tertentu (T-x-y, P-x-y, dan sebagainya). Untuk jenis diagram T-x-y, garis kesetimbangan yang berbeda dapat dihitung, bergantung pada pilihan Paket Properti dan Algoritma Flash.




![Utilitas Selubung Biner.](images/screens58/cpui_benv.png)

*Utilitas Selubung Biner.*



#### Utilitas Elektrolit

DWSIM dikirim bersama tiga utilitas tingkat diagram alir yang khusus untuk sistem elektrolit berair. Utilitas ini ditambahkan ke menu **Utilitas** setiap kali paket ekstensi Elektrolit terpasang. Utilitas tidak bergantung pada paket properti yang saat ini ditetapkan pada diagram alir: utilitas bekerja pada basis data parameter sidecar-nya sendiri, sehingga berkas JSON kanonik yang dikirim bersama DWSIM tidak pernah diubah.

- Diagram Fasa Elektrolit: membuat diagram kelarutan garam dan diagram fasa untuk sistem elektrolit berair biner dan terner menggunakan model eNRTL atau UNIQUAC Diperluas.

- Pencocokan Parameter UNIQUAC Diperluas: meregresi parameter volume/permukaan UNIQUAC (r, q) dan energi interaksi biner (u<sup>0</sup>, u<sup>T</sup>) terhadap data koefisien aktivitas ionik rata-rata, koefisien osmotik, dan kelarutan.

- Pencocokan Parameter eNRTL: meregresi parameter interaksi air-elektrolit ( $\tau_{w,ca}$ , $\tau_{ca,w}$ ) dan, secara opsional, parameter non-keacakan $\alpha$ terhadap jenis data yang sama.

##### Diagram Fasa Elektrolit

Utilitas Diagram Fasa Elektrolit menggambar kurva kelarutan garam dan diagram kesetimbangan fasa cair pada suhu yang ditentukan pengguna untuk sistem garam/air biner dan sistem terner tertentu. Model eNRTL maupun UNIQUAC Diperluas dapat dipilih sebagai mesin koefisien aktivitas; pada keduanya, utilitas membaca nilai parameter langsung dari basis data JSON ekstensi Elektrolit. Diagram dirender dengan OxyPlot dan dapat diekspor sebagai gambar PNG atau sebagai data tabel dengan pemisah koma untuk digunakan pada alat eksternal.

Alur kerja umum:

1.  Pilih model koefisien aktivitas (eNRTL atau UNIQUAC Diperluas).

2.  Pilih garam (atau pasangan garam) yang diminati dari basis data bawaan.

3.  Pilih jenis diagram (kelarutan terhadap suhu, terner isotermal, koefisien aktivitas rata-rata terhadap molalitas, koefisien osmotik terhadap molalitas).

4.  Atur suhu (atau rentang suhu) dan rentang molalitas.

5.  Klik**Buat** untuk membuat diagram.

##### Pencocokan Parameter UNIQUAC Diperluas

Alat Pencocokan UNIQUAC Diperluas meregresi parameter model UNIQUAC Diperluas terhadap data eksperimen untuk satu sistem garam/air biner pada satu suhu. Kombinasi apa pun dari jenis data berikut dapat digunakan secara bersamaan:

- Koefisien aktivitas ionik rata-rata $\gamma_{\pm}$ sebagai fungsi molalitas.

- Koefisien osmotik $\phi$ sebagai fungsi molalitas.

- Hasil kali kelarutan $K_{\mathrm{sp}}$ pada kejenuhan (residu pada ruang log).

Pengguna memasukkan stoikiometri garam (nama spesies, muatan, koefisien stoikiometri), parameter UNIQUAC $r$ dan $q$ untuk ion, set parameter interaksi dasar, serta daftar pasangan interaksi yang akan diregresi (energi dasar $u_{ij}^{0}$ dan/atau koefisien suhu $u_{ij}^{T}$ , lihat Pers. $u_{ij}(T)=u_{ij}^{0}+u_{ij}^{T}(T-298.15)$ ). Titik eksperimen dimasukkan pada kisi tabel, dengan bobot per titik dan penanda yang menunjukkan mana dari $\gamma_{\pm}$ , $\phi$ , dan $K_{\mathrm{sp}}$ yang berlaku.

Optimasi dilakukan oleh simpleks Nelder-Mead berbatas yang meminimalkan jumlah kuadrat residu relatif pada semua jenis data yang diaktifkan. Kemajuan dilaporkan dalam log yang berjalan, dan kurva $\gamma_{\pm}$ dan $\phi$ eksperimen versus hasil perhitungan diplot berdampingan dengan titik eksperimen. Perintah**Simpan berkas pendamping…** (*Save sidecar…*) menuliskan parameter hasil pencocokan ke berkas JSON yang dipilih pengguna (sidecar) sehingga basis data kanonik`ExtendedUNIQUAC_Parameters.json` yang dikirim bersama DWSIM tidak pernah ditimpa. Berkas sidecar dapat dimuat oleh paket properti UNIQUAC Diperluas saat runtime sebagai penimpa.

##### Pencocokan Parameter eNRTL

Alat Pencocokan eNRTL adalah padanan NRTL elektrolit dari alat UNIQUAC Diperluas dan memakai antarmuka pengguna, solver, pemplotan, serta konvensi penyimpanan sidecar yang sama. Parameter yang dapat disesuaikan adalah dua energi interaksi air-elektrolit asimetris $\tau_{w,ca}$ (air di sekitar pasangan kation-anion) dan $\tau_{ca,w}$ (pasangan ion di sekitar air), dan, secara opsional, parameter non-keacakan $\alpha$ . Nilai dasar dapat dimuat dari basis data bawaan`ENRTL_Parameters.json` melalui tombol**Isi**; tebakan awal, batas bawah/atas, dan penanda yang menunjukkan apakah parameter aktif dalam regresi semuanya dapat diedit pengguna.

Seperti pada alat UNIQUAC Diperluas, fungsi objektifnya adalah jumlah kuadrat residu relatif untuk data $\gamma_{\pm}$ , $\phi$ , dan $K_{\mathrm{sp}}$ yang diaktifkan pada kisi data eksperimen, yang diminimalkan oleh simpleks Nelder-Mead berbatas. Parameter hasil pencocokan ditulis ke sidecar JSON yang dapat diambil saat runtime oleh paket properti eNRTL.

