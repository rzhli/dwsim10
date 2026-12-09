# Studi LOPA

#### Ikhtisar {#ikhtisar-74}

Analisis lapisan perlindungan (LOPA) mengambil skenario studi bahaya dengan konsekuensi terburuk dan memberinya angka. Untuk setiap skenario, analisis bermula dari frekuensi kejadian pemicu, mengalikannya dengan kondisi pemungkin dan pengubah kondisional, lalu dengan probabilitas kegagalan saat dibutuhkan (PFD) setiap lapisan perlindungan independen. Hasilnya adalah frekuensi termitigasi, yang dibandingkan studi dengan frekuensi yang dapat ditoleransi untuk keparahan konsekuensi tersebut. Jika frekuensi termitigasi berada di atas frekuensi yang dapat ditoleransi, selisihnya memberikan pengurangan risiko yang harus diberikan oleh fungsi instrumentasi keselamatan (SIF), dan dengan demikian level integritas keselamatannya (SIL). Metode ini dijelaskan dalam buku CCPS tentang LOPA \[1, 2, 3\], dan IEC 61511-1 \[4\] menetapkan persyaratan SIF.

Studi LOPA DWSIM mengikuti studi HAZOP pada diagram alir yang sama (Bagian [§](254-studi-hazop.md#sec:hazop)). Studi ini mengambil skenarionya dari penyebab yang diterima pada studi HAZOP dan lapisan kandidatnya dari pengaman penyebab tersebut, dan mengambil angkanya dari katalog yang setiap entrinya membawa sumbernya. Sebelum studi mengkreditkan suatu lapisan, DWSIM memeriksa lapisan tersebut terhadap diagram alir dan terhadap proses dinamis studi HAZOP. Apa pun yang diusulkan asisten AI menunggu tim.

Studi LOPA merupakan bagian dari DWSIM Patreon, level 2 (Premium), pada antarmuka Klasik dan antarmuka lintas platform. Setelah langganan aktif, menu **Keselamatan** (*Process Safety*) memiliki entri **Studi LOPA** (*LOPA Study*). Jendela memiliki tab **Studi**, **Kriteria**, **Katalog**, **Skenario**, dan **Hasil**, sesuai urutan kerja, dan tombol **Studi baru**, **Hapus**, **Simpan**, dan **Ekspor laporan...** di bagian atas. Tombol **Petunjuk**, di sebelahnya, menampilkan dan menyembunyikan panel petunjuk di sisi kanan tab. Garis abu-abu di bagian bawah jendela menyatakan posisi studi: skenario, skenario tanpa frekuensi kejadian pemicunya, dan kejadian berbahaya di atas kriteria. Label jendela berbahasa Inggris pada kedua bahasa. Studi disimpan di dalam berkas simulasi, sehingga ikut berpindah bersama diagram alir.

#### Studi

**Studi baru** (*New study*) memulai studi yang mengikuti studi HAZOP pertama pada diagram alir. Studi baru mengambil bahasa studi HAZOP tersebut dan level matriks risikonya. Ketika diagram alir memiliki lebih dari satu studi HAZOP, daftar **Studi HAZOP** (*HAZOP study*) pada tab Studi memilih studi yang diikuti, dan baris di bawahnya merangkum studi tersebut. Setelah studi LOPA memiliki skenario, studi ini mempertahankan studi HAZOP-nya, sehingga tim memulai studi baru untuk mengikuti studi lain. Tab Studi juga memuat nama, fasilitas, ruang lingkup, deskripsi, tim, dan sesi.



<a id="fig:lopa_study"></a>
![Tab Studi pada studi contoh, yang mengikuti studi HAZOP “Unit 100 HAZOP”.](images/screens_lopa/lopa_01_study.png)

*Gambar 1: Tab Studi pada studi contoh, yang mengikuti studi HAZOP “Unit 100 HAZOP”.*



#### Kriteria

Tab **Kriteria** (*Criterion*) memberikan frekuensi yang dapat ditoleransi untuk setiap level keparahan dan frekuensi tertinggi untuk setiap level peluang. Levelnya adalah level matriks risiko studi HAZOP. Ketika matriks tidak memberikan angka, DWSIM mengusulkan $10^{-2}$ per tahun untuk keparahan terendah dan sepuluh kali lebih kecil untuk setiap level di atasnya, serta 1 per tahun untuk peluang tertinggi dan sepuluh kali lebih kecil untuk setiap level di bawahnya. Tabel [1](#tab:lopa_criterion) memberikan nilai bawaan untuk templat IEC 61882 pada studi HAZOP. Perusahaan menuliskan kriteria risikonya sendiri pada sel.



<a id="tab:lopa_criterion"></a>



| **Keparahan** | **Frekuensi yang dapat ditoleransi** | **Peluang** | **Frekuensi tertinggi** |
|:---|:---|:---|:---|
| 1 Dapat diabaikan | $10^{-2}$ | A Jarang | $10^{-4}$ |
| 2 Kecil | $10^{-3}$ | B Tidak mungkin | $10^{-3}$ |
| 3 Sedang | $10^{-4}$ | C Mungkin | $10^{-2}$ |
| 4 Besar | $10^{-5}$ | D Cenderung | $10^{-1}$ |
| 5 Katastrofik | $10^{-6}$ | E Sering | 1 |

Tabel 1: Kriteria bawaan untuk templat IEC 61882, per tahun.



Frekuensi yang dapat ditoleransi menentukan apakah kejadian berbahaya memenuhi kriteria. Frekuensi tertinggi pada level peluang mengubah frekuensi termitigasi suatu skenario menjadi level peluang, yang dapat diusulkan studi ke lembar kerja HAZOP. Di bawah tabel, tim menetapkan keparahan yang membuat skenario masuk ke LOPA. Secara bawaan, nilainya adalah level kedua tertinggi, sehingga skenario dua level tertinggi masuk ke LOPA. Ketika opsi **Skenario pada kejadian berbahaya yang sama dijumlahkan terhadap frekuensi yang dapat ditoleransi** aktif, skenario yang mengarah ke kejadian berbahaya yang sama menjumlahkan frekuensinya, dan jumlahnya harus memenuhi frekuensi yang dapat ditoleransi terendah di antaranya.



<a id="fig:lopa_criterion"></a>
![Tab Kriteria dengan level templat IEC 61882.](images/screens_lopa/lopa_07_criterion.png)

*Gambar 2: Tab Kriteria dengan level templat IEC 61882.*



#### Katalog

Tab **Katalog** (*Catalog*) menampilkan katalog yang memberikan angka kepada studi. DWSIM menyertakan katalog “Open sources (DWSIM)”, dengan 18 kejadian pemicu dan 16 lapisan perlindungan. Nilainya berasal dari dokumen yang dapat dibaca siapa pun secara gratis, dan setiap nilai membawa sumbernya: sebagian besar berasal dari pedoman LOPA EGPC-PSM-GL-015 \[5\], yang mereproduksi tabel CCPS \[2\], dan sisanya dari edisi gratis Kenexis SIS Engineering Handbook \[6\]. Setiap kejadian pemicu mencantumkan malfungsi model HAZOP yang mengarah kepadanya, dan setiap lapisan perlindungan memberikan jenis pengaman yang mengarah kepadanya secara bawaan. Di antara entrinya adalah kegagalan loop kendali BPCS (yang mencakup transmiter dan katup kendalinya) sebesar 0.1 per tahun, kegagalan pompa, kompresor, kipas, atau blower, hilangnya utilitas, dan hilangnya daya sebesar 0.1 per tahun, kegagalan operator melakukan tugas rutin sebesar 0.01 per kesempatan, tanggapan operator terhadap alarm dengan 10 menit atau lebih pada PFD 0.1, katup pelepas berpegas sebesar 0.01, dan SIF SIL 1, 2, dan 3 sebesar 0.1, 0.01, dan 0.001.

Katalog DWSIM tetap seperti adanya. Tim menyalinnya untuk memasukkan angka perusahaan, mengekspor katalog sebagai berkas JSON yang diimpor pihak lain, dan menempatkan katalog pada studi, seperti yang dilakukannya dengan templat studi HAZOP.



<a id="fig:lopa_catalog"></a>
![Tab Katalog dengan katalog DWSIM berisi kejadian pemicu dan lapisan perlindungan.](images/screens_lopa/lopa_08_catalog.png)

*Gambar 3: Tab Katalog dengan katalog DWSIM berisi kejadian pemicu dan lapisan perlindungan.*



#### Skenario

**Ambil skenario dari studi HAZOP** (*Take the scenarios from the HAZOP study*) pada tab Skenario mengambil setiap penyebab yang diterima yang keparahannya sebelum rekomendasi berada pada atau di atas kriteria. Penyebab yang belum diberi peringkat oleh tim tidak diikutkan hingga tim memeringkatnya, dan tombol yang sama mengambilnya kemudian tanpa menyentuh skenario yang sudah ada. Ketika penyebab adalah malfungsi model, DWSIM memberikan skenario kejadian pemicunya dari katalog: katup kendali yang gagal atau sensor loop yang membaca salah mengambil kegagalan loop kendali BPCS, pompa atau kompresor yang berhenti mengambil kegagalan pompa atau kompresor, dan hilangnya utilitas atau daya mengambil entrinya sendiri. Untuk penyebab yang ditulis tim, tim memilih entri katalog atau menuliskan frekuensinya sendiri. Kesalahan operator terjadi sekali dalam sekian tugas, sehingga entrinya adalah probabilitas per kebutuhan, dan frekuensinya adalah probabilitas tersebut dikali kebutuhan per tahun.

Setiap skenario memiliki deskripsinya (node, penyimpangan, dan penyebab), konsekuensi, kejadian berbahaya, keparahan, kejadian pemicu dalam kata-kata katalog dan tim, frekuensi, kebutuhan per tahun, sumber frekuensi, dan catatan. Skenario juga menyimpan sidik jari penyebabnya: teks, konsekuensi, keparahan, malfungsi, dan objek. Ketika tim mengubah penyebab pada studi HAZOP, skenario menampilkan “Berubah di HAZOP” (*Changed in the HAZOP*), dan ketika penyebab keluar dari studi HAZOP atau jatuh di bawah kriteria, skenario menampilkan “Tidak ada di HAZOP” (*Not in the HAZOP*). **Take the change from the HAZOP** membawa teks, konsekuensi, dan keparahan yang baru ke dalam skenario dan mempertahankan kejadian pemicu serta faktornya.

Tab Skenario menampilkan daftar skenario di bagian atas dan bagian skenario terpilih pada empat subtab di bawahnya: **Skenario** (*Scenario*) (bidangnya dan usulan asisten), **Faktor** (*Factors*), **Lapisan pelindung** (*Protection layers*), dan **Hipotesis PrHA** (*PrHA hypotheses*). Setiap bagian muat pada layar laptop, sehingga daftar dan bagian yang dikerjakan tim tetap terlihat bersamaan.



<a id="fig:lopa_scenarios"></a>
![Enam skenario pada studi contoh, dengan skenario PV-200 gagal tertutup terpilih.](images/screens_lopa/lopa_02_scenarios.png)

*Gambar 4: Enam skenario pada studi contoh, dengan skenario PV-200 gagal tertutup terpilih.*



PrHA diagram alir juga dapat memberikan skenario. **Baca PrHA** (*Read the PrHA*) mencantumkan barisnya, dan **Tambahkan baris yang dipilih sebagai skenario** (*Add the selected lines as scenarios*) membuat skenario dari setiap baris terpilih, dengan frekuensi kebocoran sebagai kejadian pemicu dan penyalaan kebocoran sebagai faktor. Tim memberikan keparahan, karena PrHA memeringkat dengan matriks 5x4-nya sendiri.

#### Kondisi Pemungkin dan Pengubah Kondisional

Setiap skenario memiliki daftar faktor, masing-masing dengan jenis (pemungkin, penyalaan, kehadiran, fatalitas, atau lainnya), teks, probabilitas, dan sumber \[3\]. Kondisi pemungkin adalah keadaan yang harus dimiliki pabrik agar kejadian pemicu mengarah ke bahaya, dan pengubah kondisional adalah probabilitas bahwa bahaya mencelakai seseorang: pelepasan menyala, seseorang berada di area, atau paparan bersifat fatal. Frekuensi sebelum lapisan adalah kejadian pemicu dikali semua faktor.

Ketika PrHA telah dibaca, studi menawarkan penyalaan kebocoran pada objek skenario sebagai faktor. Untuk setiap kebocoran terdapat dua faktor: penyalaan total, seketika dan tertunda, yang bernilai 1 dengan pengaturan penyalaan tertunda bawaan PrHA (metode B pada Purple Book \[7\], tempat setiap awan yang tidak menyala seketika menyala kemudian), dan penyalaan seketika sendiri.



<a id="fig:lopa_factors"></a>
![Skenario drain V-100 yang dibiarkan terbuka setelah perawatan, dengan kejadian pemicunya per kebutuhan dan tiga faktornya.](images/screens_lopa/lopa_04_factors.png)

*Gambar 5: Skenario drain V-100 yang dibiarkan terbuka setelah perawatan, dengan kejadian pemicunya per kebutuhan dan tiga faktornya.*



#### Lapisan Perlindungan dan Pemeriksaan DWSIM

Lapisan kandidat suatu skenario adalah pengaman penyebabnya, dan masing-masing mengambil entri katalog jenisnya: alarm mengambil tanggapan operator terhadap alarm, pengendali mengambil loop kendali BPCS, interlock mengambil interlock BPCS, dan katup pelepas mengambil katup pelepas berpegas. Tim menambahkan lapisan, mengubah entri katalog atau PFD-nya, dan mengkreditkan atau mengecualikan setiap lapisan. Ketika interlock adalah SIF, tim memberinya salah satu entri SIF pada katalog, dan studi memperlakukannya sebagai SIF.

DWSIM memeriksa setiap lapisan sebelum studi mengkreditkannya, dan kolom Periksa menyatakan apakah lapisan lolos, ditolak, atau tidak diperiksa, dengan alasannya pada kolom Mengapa.

Independensi dari kejadian pemicu:  
lapisan tidak boleh memerlukan objek yang gagal, atau bagian dari loop kendali objek tersebut, karena kegagalan loop BPCS pada katalog mencakup transmiter, pengendali, dan katup loop.

Independensi dari lapisan lain:  
ketika dua lapisan berbagi sensor atau elemen akhir, keduanya dihitung sekali. DWSIM mempertahankan salah satunya dengan urutan ini: perangkat pelepas, SIF, trip BPCS, alarm, katup searah, pengendali.

BPCS:  
mengikuti IEC 61511-1:2016, klausul 9.3.4 \[4\], skenario mengkreditkan paling banyak satu lapisan BPCS ketika BPCS adalah kejadian pemicu, dan dua ketika bukan. Alarm dengan tanggapan operator dan trip yang bukan SIF dihitung sebagai lapisan BPCS.

Prosedur dan isolasi manual:  
prosedur bukan lapisan perlindungan dengan sendirinya \[1\]. Isolasi manual memerlukan alarm untuk memberi isyarat kepada operator, dan ketika skenario memilikinya, isolasi manual adalah tanggapan terhadap alarm tersebut dan dihitung sekali bersamanya.

Proses dinamis:  
ketika studi HAZOP menjalankan penyebab pada model dinamis, alarm harus menyisakan bagi operator waktu tanggap studi HAZOP (10 menit secara bawaan) sebelum batas, termasuk perjalanan operator lapangan ke katup, dan trip harus terjadi pada proses.

Katup pelepas:  
orifis PSV yang terpasang harus mencakup luas API 520 \[8\] dari beban pelepasan yang dihitung model tunak studi HAZOP untuk penyebab tersebut.

DWSIM mencabut kredit dari lapisan yang ditolak. Tim masih dapat mengkreditkannya setelah menuliskan alasannya, dan pemeriksaan berikutnya mempertahankan keputusan tersebut.



<a id="fig:lopa_layers"></a>
![Lapisan perlindungan pada skenario PV-200 gagal tertutup: DWSIM menolak alarm PIT-200, yang berbagi transmiternya dengan trip, dan isolasi manual, dan trip lolos.](images/screens_lopa/lopa_03_layers.png)

*Gambar 6: Lapisan perlindungan pada skenario PV-200 gagal tertutup: DWSIM menolak alarm PIT-200, yang berbagi transmiternya dengan trip, dan isolasi manual, dan trip lolos.*



#### Hasil dan Target SIL

**Hitung** (*Compute*) pada tab Hasil mengalikan frekuensi setiap skenario sebelum lapisan dengan PFD setiap lapisan yang dikreditkan, yang memberikan frekuensi termitigasi skenario dan level peluangnya. Skenario pada kejadian berbahaya dijumlahkan, dan rasio jumlah terhadap frekuensi yang dapat ditoleransi terendah di antaranya menyatakan apakah kejadian berada di dalam kriteria. Frekuensi tanpa SIF hanya menghitung lapisan yang dikreditkan yang bukan SIF, dan pengurangan risiko yang harus diberikan SIF adalah frekuensi tersebut dibagi frekuensi yang dapat ditoleransi. Pitanya memberikan target SIL kejadian (tabel [2](#tab:lopa_sil)), dan jendela menuliskan rekomendasi untuk setiap kejadian di atas kriteria.



<a id="tab:lopa_sil"></a>



| **Pengurangan risiko untuk SIF** | **Target SIL** |
|:---|:---|
| Hingga 10 | SIF tidak diperlukan; ketika kejadian di atas kriteria, lapisan lain dapat menutup selisihnya |
| Di atas 10, hingga 100 | SIL 1 |
| Di atas 100, hingga 1000 | SIL 2 |
| Di atas 1000, hingga 10000 | SIL 3 |
| Di atas 10000 | Melampaui SIL 3: ubah rancangan |

Tabel 2: Target SIL dari pengurangan risiko yang harus diberikan SIF (IEC 61511-1, mode kebutuhan rendah).





<a id="fig:lopa_results"></a>
![Tab Hasil pada studi contoh: kejadian berbahaya, skenario, dan SIF.](images/screens_lopa/lopa_05_results.png)

*Gambar 7: Tab Hasil pada studi contoh: kejadian berbahaya, skenario, dan SIF.*



#### Fungsi Instrumentasi Keselamatan

Setiap lapisan yang dikreditkan yang entri katalognya adalah SIF termasuk dalam SIF bernama sama, dan target SIL suatu SIF adalah target tertinggi di antara kejadian yang dilindunginya. Grid SIF memberikan SIL yang dikreditkan lapisan, target, dan status (cukup, naikkan ke SIL lebih tinggi, atau ubah rancangan). DWSIM menyusun draf spesifikasi persyaratan keselamatan (SRS) setiap SIF: sensor, logika, elemen akhir, dan keadaan aman berasal dari interlock bernama sama pada Simulator Pelatihan Operator (*Operator Training Simulator*), dan waktu trip setelah gangguan berasal dari proses dinamis studi HAZOP. Tim menuliskan keadaan aman, waktu keselamatan proses, waktu tanggap yang diperlukan, dan interval proof test, yang diusulkan DWSIM sebesar 12 bulan. Draf ini adalah permulaan yang dilengkapi dan diperiksa tim terhadap klausul 10 IEC 61511-1 \[4\].

#### Usulan ke Studi HAZOP

**Usulkan hasil ke studi HAZOP** (*Propose the results to the HAZOP study*) mengirim, untuk setiap skenario lengkap yang berasal dari penyebab, peringkat setelah lapisan (keparahan dan level peluang frekuensi termitigasi) dan rekomendasi kejadiannya ke penyebab tersebut sebagai usulan yang ditandai LOPA. Tim menerima atau menolaknya pada lembar kerja HAZOP. LOPA bukan asisten AI, sehingga usulan tersebut tidak termasuk dalam item yang dibantu AI.

#### Petunjuk

Panel **Petunjuk**, di sisi kanan tab, mencantumkan pemeriksaan DWSIM atas studi di samping petunjuk asisten AI. Tombol **Petunjuk** di bagian atas menunjukkan berapa banyak petunjuk yang terbuka, serta menampilkan dan menyembunyikan panel. Setiap petunjuk memiliki bola lampu: oranye untuk peringatan pemeriksaan DWSIM, kuning untuk informasi, dan biru untuk petunjuk asisten. Ketika tim memilih sebuah petunjuk, kotak di bawah daftar menampilkan seluruh teksnya, dan tombol **Terima**, **Sisihkan**, **Tampilkan skenario**, dan **Minta tinjauan dari asisten** menanggapinya. Pemeriksaan DWSIM berjalan setiap kali tab dibuka. Pemeriksaan tersebut menemukan skenario yang kekurangan angka, skenario yang penyebabnya berubah pada studi HAZOP atau keluar darinya, frekuensi kejadian pemicu buatan tim sendiri, faktor yang bersama-sama memotong frekuensi lebih dari 100 kali, lapisan ditolak yang dikreditkan tim, kejadian berbahaya di atas kriteria, dan SIF yang melampaui SIL 3, di bawah targetnya, tanpa waktu keselamatan proses, atau dengan tanggapan yang lebih lambat daripada separuhnya.



<a id="fig:lopa_hints"></a>
![Panel Petunjuk pada studi contoh, di samping tab Hasil, dengan lima temuan pemeriksaan DWSIM.](images/screens_lopa/lopa_06_hints.png)

*Gambar 8: Panel Petunjuk pada studi contoh, di samping tab Hasil, dengan lima temuan pemeriksaan DWSIM.*



#### Laporan

**Ekspor laporan** (*Export report*) menuliskan, ke dalam folder, laporan dalam Word dan PDF, workbook Excel dengan lembar Study, Scenarios, Layers, Events, SIF, dan Catalog, serta P&ID yang digambar CADCraft dengan sensor dan elemen akhir setiap SIF ditandai (untuk saat ini gelembung instrumennya tetap hitam). Laporan memuat studi dan tim, kriteria, hasil menurut kejadian, setiap skenario dengan faktor, lapisan, pemeriksaan DWSIM, dan tren proses dinamis HAZOP yang memeriksanya, SIF dengan draf SRS-nya, rekomendasi, skenario yang masih harus dilengkapi, item yang dibantu AI, dan entri katalog yang dipakai studi beserta sumbernya. **Formulir dokumen...** (*Document form...*) memilih formulir laporan, Petrobras N-381 atau ISO 7200, dan mengisi kolom-kolomnya (bagian [Formulir dokumen](247-gambar-dengan-cadcraft.md#sec:document_forms)).

Studi LOPA juga masuk ke laporan simulasi. Ketika diagram alir memiliki studi LOPA dan langganan adalah Premium, jendela Laporan pada menu Hasil menawarkan bagian **Studi LOPA** (*LOPA Study*), tempat Anda mencentang studi yang dimasukkan laporan. Bagian ini ditulis bersama bagian laporan lainnya, sebagai PDF, Word, Excel, atau HTML.

#### Asisten AI

Asisten AI DWSIM memiliki sembilan alat untuk studi LOPA. Namanya dimulai dengan `dwsim_lopa_` dan diakhiri dengan inspect, study, import, scenario, results, draft, tips, tip, dan export. Dengan alat tersebut, asisten membaca studi dan katalog, memulai studi, mengambil skenario, membaca skenario beserta pemeriksaannya, membaca hasil, mengusulkan kejadian pemicu, faktor, lapisan, atau rekomendasi untuk skenario, menuliskan petunjuk, dan mengekspor laporan. Semua yang ditulisnya menunggu tim: usulan menunggu pada skenarionya dengan **Terima usulan** (*Accept proposal*) dan **Tolak usulan** (*Reject proposal*), dan petunjuk menunggu pada panel Petunjuk. **Minta asisten meninjau skenario ini** (*Ask the assistant to review this scenario*) pada tab Skenario mengirim skenario terpilih ke asisten.

#### Contoh: Pabrik Pemisahan Dua Tahap

Berkas `hazop_two_stage_separation.dwxmz` pada tutorial memuat, bersama studi HAZOP pabrik pemisahan dua tahap, studi LOPA pada setiap bahasa (“Unit 100 LOPA” dan “LOPA da Unidade 100”). Studi mengambil 6 penyebab dengan keparahan 4 dan 5. Dua penyebab dengan keparahan 3 tetap berada di bawah kriteria, dan 49 penyebab yang diterima tidak diikutkan karena belum diberi peringkat. Tabel [3](#tab:lopa_example) memberikan keempat kejadian berbahaya.



<a id="tab:lopa_example"></a>



|  |  |  |  |  |  |
|:---|:---|:---|:---|:---|:---|
| **Kejadian berbahaya** | **Dapat ditoleransi** |  |  |  |  |
| **SIF** | **Termitigasi** |  |  |  |  |
| **risiko** |  |  |  |  |  |
| **SIL** |  |  |  |  |  |
| Over-tekanan V-200 akibat gas lolos | $10^{-5}$ | $10^{-3}$ | $10^{-3}$ | 100 | SIL 1 |
| Hilangnya penahanan V-100 pada drain | $10^{-6}$ | $2\times10^{-3}$ | $2\times10^{-3}$ | 2000 | SIL 3 |
| Over-tekanan V-100 | $10^{-6}$ | $3\times10^{-1}$ | $3\times10^{-3}$ | 300000 | melampaui SIL 3 |
| Over-tekanan V-200 | $10^{-5}$ | $3\times10^{-3}$ | $9\times10^{-6}$ | 300 | SIL 2 |

Tabel 3: Kejadian berbahaya pada studi contoh, per tahun.



Over-tekanan V-200 akibat gas lolos:  
ketika LV-100 gagal terbuka, kegagalan loop BPCS sebesar 0.1 per tahun, 2.62 t/h gas lolos masuk ke V-200. DWSIM menolak isolasi manual LV-100, karena alarm tidak memberi isyarat kepada operator pada skenario tersebut. Tim menambahkan PSV-200 terencana yang ukurannya sesuai untuk gas lolos (orifis H) pada PFD 0.01, yang membawa kejadian menjadi $10^{-3}$ per tahun. Kejadian tersebut tetap memerlukan SIF SIL 1 dengan pengurangan risiko 100.

Hilangnya penahanan V-100 pada drain:  
operator membiarkan drain V-100 terbuka setelah perawatan, dengan probabilitas 0.01 per tugas dan 4 tugas per tahun. Faktornya adalah perawatan saat unit beroperasi (0.5), penyalaan seketika kebocoran kecil dari ruang cair V-100 yang dihitung PrHA (0.4), dan teknisi di dekat drain (0.25). DWSIM menolak daftar periksa kembali dari perawatan karena merupakan prosedur, sehingga kejadian menjadi $2\times10^{-3}$ per tahun dan memerlukan SIL 3. Ketika kejadian pemicu adalah kesalahan operator, perbaikan inheren didahulukan: segel mobil atau kunci pada katup drain, atau katup blok kedua, menurunkan frekuensi kesalahan itu sendiri.

Over-tekanan V-100:  
tiga skenario mengarah kepadanya: sumbatan hidrat pada lini 3 (0.1 per tahun milik tim sendiri, dua sumbatan dalam 20 tahun), PV-100 gagal tertutup, dan pengukuran PIC-100 gagal rendah. Trip tekanan tinggi V-100 (PIT-100 HH, yang menutup FV-100) dikreditkan pada masing-masing sebagai SIF SIL 2. Pada skenario PV-100 dan PIC-100, DWSIM menolak alarm PIT-100 karena berbagi PIT-100 dengan trip. Pada skenario PV-100 gagal tertutup, trip lolos karena terjadi pada 03:45 pada proses dinamis, dengan gangguan pada 01:00. Ketiga skenario berjumlah $3\times10^{-3}$ per tahun terhadap $10^{-6}$, frekuensi yang dapat ditoleransi terendah dari ketiganya. Kejadian memerlukan pengurangan risiko 300000, melampaui SIL 3, sehingga rancangan harus berubah. Model tunak studi HAZOP menunjukkan bahwa V-100 dapat mencapai 44 bar g terhadap tekanan rancangan estimasinya 31.9 bar g, sehingga katup pelepas yang ukurannya sesuai untuk keluaran terblokir (1.13 t/h, orifis D) atau tekanan rancangan di atas 44 bar g adalah yang pertama dilihat tim.

Over-tekanan V-200:  
ketika PV-200 gagal tertutup, kegagalan loop BPCS sebesar 0.1 per tahun dikalikan dengan kehadiran seseorang di area (0.1, karena patroli memakan 2.4 jam per hari) dan dengan penyalaan pelepasan (0.3). Trip tekanan tinggi V-200 (PIT-200 HH, yang menutup LV-100 dan menempatkan PIC-200 pada manual) dikreditkan sebagai SIF SIL 2 dengan PFD $3\times10^{-3}$, dan DWSIM menolak alarm PIT-200 karena berbagi transmiter. Kejadian menjadi $9\times10^{-6}$ per tahun, di dalam $10^{-5}$, dan SIL 2 yang dikreditkan sudah cukup. Draf SRS-nya memberikan trip 02:05 setelah gangguan, waktu keselamatan proses 600 s, waktu tanggap 60 s, dan interval proof test 12 bulan.

Secara keseluruhan, satu peristiwa berbahaya berada dalam kriteria dan tiga peristiwa berada di atasnya. Petunjuk DWSIM mengulang ketiga peristiwa yang berada di atas kriteria, trip tekanan tinggi V-100 yang harus melampaui SIL 3, dan frekuensi skenario hidrat yang ditetapkan tim sendiri. Laporan studi contoh (14 halaman) diterbitkan bersama tutorial, lengkap dengan buku kerja Excel.

#### Keterbatasan

- Angka-angka dalam katalog adalah nilai tipikal dari sumber terbuka. Perusahaan yang memiliki data sendiri, atau kriteria risiko sendiri, memasukkannya ke dalam salinan katalog dan ke tab Kriteria.

- DWSIM memeriksa suatu lapisan terhadap model hanya jika studi HAZOP telah menjalankan penyebabnya: trip dan alarm memerlukan simulasi dinamis, dan katup pelepas memerlukan penentuan ukuran tunak dari penyebabnya. Lapisan yang tidak dimiliki flowsheet, seperti katup pelepas yang masih direncanakan, tetap tidak diperiksa.

- Faktor dan PFD yang ditulis tim menjadi tanggung jawab tim. SIF yang dikreditkan di bawah PFD katalog untuk SIL-nya memerlukan verifikasi SIL atas desainnya.

- SRS adalah draf. Tim melengkapinya dan memeriksanya terhadap IEC 61511-1 sebelum mendesain SIF.

#### Referensi

Center for Chemical Process Safety, Layer of Protection Analysis: Simplified Process Risk Assessment, AIChE, New York, 2001.

Center for Chemical Process Safety, Guidelines for Initiating Events and Independent Protection Layers in Layer of Protection Analysis, Wiley/AIChE, Hoboken, 2015.

Center for Chemical Process Safety, Guidelines for Enabling Conditions and Conditional Modifiers in Layer of Protection Analysis, Wiley/AIChE, Hoboken, 2013.

IEC 61511-1:2016, Functional safety, Safety instrumented systems for the process industry sector, Part 1: Framework, definitions, system, hardware and application programming requirements, International Electrotechnical Commission, Geneva, 2016.

EGPC-PSM-GL-015, Layer of Protection Analysis (LOPA) Guideline, EGPC PSM committee.

Kenexis, SIS Engineering Handbook, free edition.

Committee for the Prevention of Disasters, Guidelines for Quantitative Risk Assessment (Purple Book), CPR 18E, The Hague, 1999.

API Standard 520, Sizing, Selection, and Installation of Pressure-relieving Devices, Part I, Sizing and Selection, 10th ed., American Petroleum Institute, Washington, 2020.

