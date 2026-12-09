# Manajemen Perubahan

#### Ikhtisar {#ikhtisar-75}

Sebuah pabrik berubah setelah studi bahayanya selesai: set point naik, alarm berpindah, katup diganti, atau senyawa baru masuk. OSHA 29 CFR 1910.119(l) \[1\] dan pedoman CCPS \[2, 3\] meminta perusahaan meninjau setiap perubahan sebelum perubahan itu beroperasi, serta melatih operator dan memeriksa pabrik sebelum start-up (tinjauan keselamatan pra-start-up pada 1910.119(i)). Peninjauan itu perlu mengetahui bagian mana yang disentuh oleh perubahan tersebut.

Manajemen perubahan (MOC) di DWSIM membandingkan flowsheet yang terbuka, yaitu pabrik setelah perubahan, dengan pabrik sebelum perubahan. Fitur ini menimbang setiap kondisi operasi terhadap batasnya, lalu mencari bagian mana yang dicapai oleh perubahan itu dalam studi HAZOP (Bagian [§](254-studi-hazop.md#sec:hazop)), PrHA, studi LOPA (Bagian [§](255-studi-lopa.md#sec:lopa)) dan pelatihan operator. Fitur ini menjalankan ulang penyebab yang tercapai pada pabrik yang baru, dan menyimpan catatan perubahan hingga penutupannya. Apa pun yang diusulkan asisten AI menunggu keputusan tim.

Manajemen perubahan adalah bagian dari DWSIM Patreon, level 2 (Premium), baik di antarmuka Klasik maupun di antarmuka lintas platform. Setelah langganan aktif, menu **Keselamatan** (*Process Safety*) memiliki entri **Manajemen Perubahan** (*Management of Change*). Jendela ini memiliki tab **Baseline**, **Perubahan**, **Perbandingan**, **Dampak**, **Kuantifikasi ulang**, **Dokumen** dan **Catatan**, sesuai urutan pekerjaan, dan tombol **Perubahan baru**, **Hapus**, **Simpan** dan **Ekspor laporan...** di bagian atas. Tombol **Petunjuk**, di sebelahnya, menampilkan dan menyembunyikan panel petunjuk di sisi kanan tab. Jendela terbuka pada tab Baseline selama flowsheet belum memiliki perubahan, dan pada tab Perubahan setelah flowsheet memilikinya. Baris abu-abu di dasar jendela menunjukkan posisi perubahan yang dipilih: apakah sudah dibandingkan, baris dampak dan dokumen yang masih tertunda, serta butir catatan yang masih terbuka. Label jendela berbahasa Inggris, dan setiap perubahan memiliki bahasanya sendiri (Inggris atau Portugis) untuk laporan dan untuk jawaban DWSIM. Perubahan dan baseline disimpan di dalam berkas simulasi.

#### Baseline

Baseline adalah salinan flowsheet yang disimpan di dalam berkas simulasi: objek beserta koneksinya, senyawa, paket properti, reaksi, serta interlock dan skenario pelatihan operator. Studi tidak ikut disalin, karena angka dalam studi sudah merupakan pabrik sebelum perubahan. Tim mengambil baseline pada tab Baseline ketika flowsheet adalah pabrik yang telah dipelajarinya, lalu mencentang studi yang menjadi acuan baseline tersebut. Pada contoh di bagian ini, yaitu pabrik pemisahan dua tahap pada bagian HAZOP dan LOPA, baseline menyimpan 31 objek dalam 137 kB. Ketika perubahan ditutup, baseline baru dari pabrik setelah perubahan menjadi baseline terbaru.

#### Perubahan dan pabrik sebelum perubahan

**Perubahan baru** memberi nomor pada perubahan (MOC-001, MOC-002, ...) dan membandingkannya dengan baseline terbaru. Tab Perubahan memuat judul, deskripsi, pihak yang meminta perubahan, jenisnya (permanen, sementara, darurat, atau penggantian sejenis), tanggal berakhirnya perubahan sementara, status (draf, penyaringan, peninjauan, disetujui, diimplementasikan, ditutup) dan bahasa. Sebagai pengganti baseline, pabrik sebelum perubahan dapat berupa berkas simulasi lain, yang dibaca DWSIM sebagai XML tanpa membukanya. Flowsheet yang terbuka selalu menjadi pabrik setelah perubahan.



<a id="fig:moc_changes"></a>
![Tab Perubahan dengan perubahan pada contoh, MOC-001, dalam bahasa Inggris, dan perubahan yang sama dalam bahasa Portugis, MOC-002.](images/screens_moc/moc_01_changes.png)

*Gambar 1: Tab Perubahan dengan perubahan pada contoh, MOC-001, dalam bahasa Inggris, dan perubahan yang sama dalam bahasa Portugis, MOC-002.*



Pada contoh ini, bagian operasi ingin mengirim lebih banyak gas ke header gas bahan bakar, sehingga mengajukan kenaikan set point PIC-200, yang menahan tekanan V-200, dari 8 menjadi 9 bar. Perubahan ini juga menaikkan alarm H pada PIT-200 dari 10.5 menjadi 11 bar, agar alarm tidak berbunyi pada operasi normal. Alarm HH pada 12 bar dan trip tekanan tinggi V-200 tidak diubah.

#### Perbandingan

Tab Perbandingan membangun ulang objek pabrik sebelum perubahan dari XML-nya, dengan tipe flowsheet yang terbuka, sehingga kedua pabrik membaca nilainya melalui properti, nama dan satuan yang sama. Tabel [1](#tab:moc_kinds) mencantumkan apa saja yang diperiksa oleh perbandingan.



<a id="tab:moc_kinds"></a>



| **Jenis** | **Yang dibandingkan** |
|:---|:---|
| Objek | Objek yang ditambah, dihapus dan diganti namanya; koneksi, berdasarkan id objek |
| Masukan | Properti yang dapat ditulis pada operasi unit dan aliran umpan; set point, gain, mode dan rentang keluaran pengendali; tekanan set dan orifis katup pelepas |
| Alarm | Alarm H, HH, L dan LL pada instrumen beserta variabel yang diukurnya |
| Interlock | Interlock pada pelatihan operator, bidang demi bidang |
| Model | Senyawa, paket properti dan reaksi |
| Kondisi operasi | Ditimbang terhadap batasnya |

Tabel 1: Apa yang diperiksa oleh perbandingan.



Suatu kondisi operasi diperhitungkan jika sebuah batas mengawasinya dan perubahan melewati batas tersebut, atau menghilangkan lebih dari 25 % margin terhadapnya. Batasnya adalah alarm pada instrumen, tekanan set katup pelepas terhadap tekanan masukannya, dan batas desain studi HAZOP terhadap tekanan dan suhu tertinggi pada aliran peralatan tersebut. Kondisi sebelum perubahan ditimbang terhadap batas sebelumnya, dan kondisi sesudahnya terhadap batas sesudahnya, sehingga set katup pelepas yang turun tetap terlihat meskipun tekanannya tidak berubah. Aliran yang tidak diawasi batas apa pun diperhitungkan jika tekanannya bergeser lebih dari 5 %, suhunya lebih dari 10 K, laju alir massanya lebih dari 10 % atau fraksi molnya lebih dari 0.02. Setiap perbedaan dikategorikan *melewati batas*, memerlukan *perhatian* (margin yang menyusut, pengaman yang berubah), atau *berubah*. Pada contoh ini, perbandingan menemukan dua penyuntingan, yang keduanya memerlukan perhatian.



<a id="fig:moc_comparison"></a>
![Perbandingan MOC-001: alarm H pada PIT-200 dan set point PIC-200.](images/screens_moc/moc_03_comparison.png)

*Gambar 2: Perbandingan MOC-001: alarm H pada PIT-200 dan set point PIC-200.*



#### Apa yang dicapai oleh perubahan

Tab Dampak mencantumkan bagian studi, pelatihan operator, atau penyaringan yang dicapai oleh perubahan, masing-masing dengan alasannya. Sebuah node HAZOP tercapai jika salah satu objeknya berubah, sebuah penyebab tercapai jika objeknya atau salah satu pengamannya berubah, dan sebuah deviasi tercapai jika suatu kondisi pada node bergeser menuju batas pada arahnya. PrHA mencantumkan kebocoran pada setiap jalur atau peralatan yang inventori atau kondisinya berubah. LOPA mencantumkan skenario yang objek atau lapisannya berubah, serta SIF yang interlock, sensor, atau elemen akhirnya berubah. Pelatihan mencantumkan operator untuk alarm, interlock dan pengendali yang berubah, serta skenario OTS yang menggunakan objek yang berubah. Perubahan alarm hanya mencapai hal yang bergantung pada level alarm tersebut: pengaman alarm yang mencantumkan level itu, serta interlock atau SIF yang membacanya. Jika flowsheet tidak memiliki studi, penyaringan pada model menggantikannya, dan menyarankan studi HAZOP jika menemukan sesuatu yang serius.

Tim menandai setiap butir sebagai direvalidasi atau tidak berlaku, disertai catatan, dan perbandingan baru mempertahankan jawabannya. Daftar **Studi** dan **Status** di bagian atas menampilkan baris dari satu studi atau baris yang masih tertunda, dan tombol di sebelah **Tandai baris yang dipilih** menjawab beberapa baris terpilih sekaligus. Pada contoh ini, perubahan mencapai 20 butir: node 3 V-200 dan enam penyebabnya pada setiap studi HAZOP, skenario 6 (PV-200 gagal tertutup) pada setiap studi LOPA melalui lapisan alarm PIT-200, serta empat butir pelatihan.



<a id="fig:moc_impact"></a>
![Dampak MOC-001.](images/screens_moc/moc_04_impact.png)

*Gambar 3: Dampak MOC-001.*



#### Angka sebelum dan sesudah

Tab Kuantifikasi ulang menjalankan kembali, pada flowsheet yang terbuka, kuantifikasi tunak dan, jika diminta, simulasi dinamis untuk penyebab HAZOP yang tercapai, lalu memeriksa ulang lapisan skenario LOPA yang mengikutinya. Fitur ini bekerja pada salinan studi, sehingga studi tetap menyimpan angka yang disetujui tim, dan angka itu adalah angka sebelum perubahan. Studi HAZOP memulai simulasi dinamisnya dari keadaan tersimpan, yang akan membatalkan perubahan. Karena itu, simulasi mulai dari salinan sementara keadaan tersebut dengan bidang yang diubah oleh perubahan di atasnya, dan DWSIM menghapus salinan itu setelah simulasi selesai. Tabel [2](#tab:moc_example) memberikan angka pada contoh untuk penyebab ketika PV-200 gagal tertutup.



<a id="tab:moc_example"></a>



| **Angka**                       | **Sebelum** | **Sesudah** |
|:--------------------------------|:------------|:------------|
| Alarm pertama (H pada PIT-200)  | 02:15       | 02:25       |
| Batas (HH dan trip pada 12 bar) | 03:00       | 02:55       |
| Waktu keselamatan proses        | 00:45       | 00:30       |
| Trip tekanan tinggi V-200       | 03:05       | 03:00       |

Tabel 2: PV-200 gagal tertutup, sebelum dan sesudah MOC-001 (simulasi dinamis, gangguan pada 01:00).



Dengan V-200 pada 9 bar, alarm H berbunyi lebih lambat dan batas tercapai lebih cepat, sehingga operator mendapat waktu 30 s, bukan 45 s. Trip tetap bekerja sebelum batas HH tercapai, sehingga pemeriksaan SIF pada studi LOPA tetap lulus. Batas yang tercapai lebih lambat dibaca sebagai berubah, bukan sebagai lebih baik, karena perubahan dapat memindahkan alarm atau trip yang menetapkan batas tersebut.



<a id="fig:moc_before_after"></a>
![Tab Kuantifikasi ulang pada MOC-001: 12 penyebab, 8 simulasi dinamis dan 2 skenario LOPA.](images/screens_moc/moc_05_before_after.png)

*Gambar 4: Tab Kuantifikasi ulang pada MOC-001: 12 penyebab, 8 simulasi dinamis dan 2 skenario LOPA.*



#### Dokumen

Tab Dokumen mencantumkan dokumen yang diminta untuk direvisi oleh perubahan kepada tim, masing-masing dengan alasannya. DWSIM menyusun daftar ini dari tiga sumber:

- **Perbedaan:** jika sebuah objek ditambah, dihapus atau dihubungkan dengan cara lain, daftar memuat diagram alir proses, P&ID, daftar jalur, peralatan atau instrumen, isometrik, rencana tata letak, atau konfigurasi sistem kendali, serta lembar data untuk peralatan baru. Alarm yang berubah meminta daftar alarm dan set point, interlock yang berubah meminta matriks sebab dan akibat, tekanan set atau orifis katup pelepas meminta perhitungan dan lembar data perangkat pelepas, kondisi aliran meminta neraca panas dan material, dan masukan peralatan meminta lembar datanya.

- **Studi:** laporan setiap studi HAZOP, PrHA dan LOPA yang memiliki butir pada tab Dampak, serta materi pelatihan operator ketika perubahan mencapai skenario pelatihan.

- **Penyaringan:** dokumen untuk setiap pertanyaan kuesioner yang dijawab Ya, seperti lembar data keselamatan untuk senyawa baru, spesifikasi persyaratan keselamatan untuk SIF, dan prosedur.

Pada setiap baris, tim menulis nomor dokumen, revisi yang membawa perubahan, pemilik dan catatan, lalu menetapkan status menjadi Tertunda, Direvisi atau Tidak berlaku. **Direvisi**, **Tidak berlaku** dan **Tertunda** menandai semua baris yang dipilih, dan daftar **Status** menyaring tabel. **Tambah dokumen** menambahkan dokumen yang hanya diketahui tim, dan **Hapus dokumen** menghapusnya. Jika baris yang dicantumkan DWSIM tidak memerlukan revisi, tandai sebagai Tidak berlaku disertai catatan. Daftar mengikuti perubahan selama perubahan itu terbuka: ketika tim membandingkan ulang atau menjawab penyaringan, baris mempertahankan jawabannya, baris baru masuk dan baris yang alasannya sudah hilang dikeluarkan. Setelah perubahan ditutup, daftar tetap seperti semula.

**Tulis draf...** menulis, dari flowsheet yang terbuka, dokumen yang dapat dibuat DWSIM, ke dalam folder yang Anda pilih. Jika lebih dari satu baris terpilih, fitur ini menulis baris-baris tersebut; jika tidak, fitur ini menulis setiap baris yang dapat ditulisnya. Kolom Draf menunjukkan apa yang dapat ditulis DWSIM untuk setiap baris dan, setelah dokumen ditulis, berkas dan tanggalnya. Draf tersebut adalah:

- PFD beserta tabel aliran, P&ID dengan objek yang berubah dan yang ditambahkan ditandai, lembar data suatu butir, rencana tata letak dan isometrik pipa, semuanya digambar oleh CADCraft (jika CADCraft tidak terpasang, PFD berupa gambar flowsheet dengan perubahan yang ditandai);

- neraca panas dan material dari generator laporan, dalam PDF dan Excel;

- daftar peralatan, daftar instrumen, daftar alarm dan set point, serta matriks sebab dan akibat, sebagai buku kerja Excel yang ditulis dari model, tempat baris objek yang disentuh perubahan diisi dan menyatakan apa yang berubah;

- daftar jalur, sebagai berkas CSV;

- draf spesifikasi persyaratan keselamatan untuk setiap SIF pada studi LOPA, sebagai buku kerja Excel;

- laporan setiap studi HAZOP dan LOPA, serta buku kerja inventori untuk PrHA.

DWSIM tidak memiliki generator untuk konfigurasi sistem kendali, perhitungan perangkat pelepas, lembar data keselamatan, materi pelatihan, prosedur dan rencana darurat, maupun untuk dokumen yang ditambahkan tim. Draf adalah titik awal revisi, sehingga status baris tetap menjadi wewenang tim.



<a id="fig:moc_documents"></a>
![Tab Dokumen pada MOC-001: delapan dokumen dari DWSIM dan satu dokumen yang ditambahkan tim.](images/screens_moc/moc_07_documents.png)

*Gambar 5: Tab Dokumen pada MOC-001: delapan dokumen dari DWSIM dan satu dokumen yang ditambahkan tim.*



#### Catatan dan penutupan

Tab Catatan memuat penyaringan (dua belas pertanyaan, yang dijawab DWSIM dari perbandingan dan dampak jika memungkinkan, dan dijawab atau diubah oleh tim), tindakan, persetujuan, serta tinjauan keselamatan pra-start-up (delapan butir). Sebuah baris di atas bagian-bagian ini mencantumkan apa yang masih menghalangi perubahan untuk ditutup, termasuk dokumen yang masih tertunda. **Tutup perubahan...** menutupnya, dengan butir yang masih terbuka dituliskan ke dalam catatan penutupan. Setiap studi HAZOP, PrHA dan LOPA yang dicapai perubahan mendapat revisi dengan nomor perubahan dan butirnya, yang ditampilkan oleh laporan studi tersebut. Baseline baru dari pabrik setelah perubahan menjadi baseline terbaru.



<a id="fig:moc_record"></a>
![Penyaringan MOC-001, dengan jawaban DWSIM dan tim.](images/screens_moc/moc_06_record.png)

*Gambar 6: Penyaringan MOC-001, dengan jawaban DWSIM dan tim.*



Penyaringan dan tinjauan pra-start-up mengajukan pertanyaan dari sebuah kuesioner, dan baris di atas tabel penyaringan menyebutkan namanya. Perusahaan yang memiliki kuesioner manajemen perubahan sendiri dapat memuatnya sebagai pengganti kuesioner DWSIM. **Ekspor kuesioner...** menulis kuesioner saat ini ke berkas JSON, yang menjadi titik awal untuk kuesioner perusahaan sendiri, dan **Impor kuesioner...** memuat sebuah berkas. Berkas ini memiliki `Name`, daftar `Screening` dan daftar `Pssr`. Setiap pertanyaan memiliki `Key`, `Text` dalam bahasa Inggris, `TextPt` dalam bahasa Portugis, `Rule` dan daftar `Documents`. Rule adalah kunci pertanyaan DWSIM yang jawaban otomatisnya diambil oleh pertanyaan tersebut (`chemistry`, `limits`, `safeguards`, `equipment`, `studies`, `sif`, `training`, `documents`, `temporary`, `people` atau `newstudy` pada penyaringan); jika kosong, hanya tim yang menjawab. Daftar `Documents` memuat apa yang masuk ke tab Dokumen ketika jawabannya Ya: jenis yang dikenal DWSIM (`pfd`, `pid`, `balance`, `equipment`, `lines`, `instruments`, `alarms`, `cause-effect`, `control`, `relief`, `layout`, `isometrics`, `sds`, `srs`, `training`, `procedures`, `emergency`) atau nama dokumen milik perusahaan. Perubahan saat ini memakai kuesioner yang diimpor selama perubahan itu terbuka, begitu juga perubahan baru pada flowsheet; jawaban untuk pertanyaan yang kuncinya tidak berubah tetap dipertahankan. Setiap perubahan menyimpan salinannya sendiri, sehingga kuesioner yang dimuat kemudian tidak menimpa catatan perubahan yang sudah ditutup. **Gunakan milik DWSIM** kembali ke kuesioner DWSIM.

#### Tanda, laporan dan asisten AI

**Tandai di diagram alir dan di 3D** memberi halo pada objek flowsheet yang berubah (oranye) dan yang ditambahkan (hijau), serta menyorot dan melabelinya di jendela 3D. **Ekspor laporan...**, di bagian atas jendela, menulis laporan dalam Word dan PDF, buku kerja, dan P&ID dengan perubahan yang ditandai. Laporan memiliki bagian berisi dokumen dan menyebutkan kuesioner penyaringan. Pada P&ID, jalur, peralatan dan instrumen yang ditandai memakai warna tandanya. Panel Petunjuk mencantumkan temuan dari pemeriksaan DWSIM terhadap perubahan: perbandingan yang belum dilakukan, kondisi yang melewati batas, katup pelepas atau interlock dengan butir tertunda, angka yang memburuk tanpa tindakan, target SIL yang naik, perubahan sementara yang melewati tanggalnya, pelatihan yang tertunda setelah perubahan disetujui, dokumen yang tertunda setelah perubahan diimplementasikan, dan perubahan yang beroperasi tanpa tinjauan pra-start-up. Asisten AI membaca perubahan melalui alat-alatnya, menulis petunjuk, dan dapat meninggalkan satu usulan (deskripsi, jawaban penyaringan dan tindakan), yang baru masuk ke dalam perubahan jika tim menerimanya. Hanya tim yang menyetujui, mengimplementasikan, atau menutup perubahan, menjawab butir dampak, menandai dokumen dan menandatangani persetujuan. **Formulir dokumen...** (*Document form...*) memilih formulir laporan, Petrobras N-381 atau ISO 7200, dan mengisi kolom-kolomnya (bagian [Formulir dokumen](247-gambar-dengan-cadcraft.md#sec:document_forms)).

Perubahan juga masuk ke laporan simulasi. Jika flowsheet memiliki perubahan dan langganannya Premium, jendela Laporan pada menu Hasil menawarkan bagian **Manajemen Perubahan** (*Management of Change*), tempat Anda mencentang perubahan yang dimuat laporan. Bagian ini ditulis bersama bagian laporan lainnya, dalam format PDF, Word, Excel atau HTML.

#### Keterbatasan

- Perbandingan membaca apa yang dimuat flowsheet. Perubahan di luar model, seperti prosedur baru, bahan konstruksi baru atau perubahan staf, memerlukan jawaban tim pada penyaringan.

- Model tunak mengambil kondisi flowsheet yang terbuka apa adanya. Jika perubahan menggeser titik operasi, flowsheet harus diselesaikan pada titik yang baru sebelum perbandingan.

- Kuantifikasi ulang menjalankan penyebab yang dicapai perubahan. Penyebab yang dipengaruhi perubahan melalui jalur lain, yang tidak ditunjukkan oleh tautan studi, memerlukan peninjauan tim atau kuantifikasi ulang seluruh studi di jendela HAZOP.

- DWSIM menyimpan nama dan tanggal sebagai persetujuan; DWSIM tidak memiliki pengguna, tanda tangan atau notifikasi. Perusahaan yang memerlukannya menyimpan perubahan itu juga di sistem alur kerjanya dan melampirkan laporan.

#### Referensi

OSHA 29 CFR 1910.119, Process Safety Management of Highly Hazardous Chemicals, paragraphs (i) Pre-startup safety review and (l) Management of change, U.S. Department of Labor.

Center for Chemical Process Safety, Guidelines for the Management of Change for Process Safety, Wiley/AIChE, Hoboken, 2008.

Center for Chemical Process Safety, Guidelines for Risk Based Process Safety, Wiley/AIChE, Hoboken, 2007.

