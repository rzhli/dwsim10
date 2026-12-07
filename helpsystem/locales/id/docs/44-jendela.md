# Jendela

Masukan berada di sebelah kiri dan hasil di sebelah kanan. **Muat kasus** (*Load case*) dan **Simpan kasus** (*Save case*) membaca dan menulis semua yang dimuat jendela ke sebuah file dengan ekstensi `.dwrsc`. File kasus dengan nama flowsheet, yang disimpan di sampingnya, dimuat ketika jendela dibuka.

#### Simulator Reservoir

**Pemeriksaan** (*Check*) mencari shell Linux, Python, dan paket OPM dalam lingkungan Python yang jalurnya diberikan, lalu menyebutkan apa yang hilang. **Instal** (*Install*) membuat lingkungan dan mengunduh OPM Flow. Jalurnya berada di dalam lingkungan Linux (secara bawaan `~/dwsim-opm/venv`) dan menerima huruf, angka, serta karakter `/ . _ - ~`.

#### Model Reservoir

Model reservoir diberikan melalui jalur Windows-nya, atau melalui jalur di dalam WSL jika diawali dengan `/` atau `~`. Folder keluaran simulator reservoir adalah `rc_out` di samping model reservoir kecuali jika folder lain diberikan. **Baca model reservoir** (*Read the reservoir model*) menjalankan simulator, mencantumkan satuan model reservoir, langkah laporan, sumur, dan grupnya, lalu menghentikannya.

Alat ini menjalankan salinan model reservoir (dengan `_RC` pada namanya) yang meminta vektor ringkasan yang dibaca oleh kopling. File aslinya dibiarkan apa adanya.

#### Flowsheet

Jaringan Pipa sumur:  
jaringan yang blok Source-nya mewakili sumur produksi.

Komposisi minyak tangki penyimpanan dari, Komposisi gas separator dari:  
dua aliran material dari flowsheet. Hanya komposisinya yang digunakan. Laju minyak dan gas dari reservoir adalah volume permukaan; laju tersebut menjadi mol dari kedua campuran ini, dan menjadi air jika sumur menghasilkannya.

Senyawa air:  
senyawa yang menerima air terproduksi.

Densitas minyak tangki penyimpanan:  
mengonversi volume minyak menjadi massa. Densitas ini harus sama dengan densitas yang digunakan model reservoir (kata kunci `DENSITY`). Nol berarti mengambilnya dari paket properti flowsheet.

#### Sumur

Setiap sumur produksi dari model reservoir dipetakan ke satu blok Source pada jaringan. **Petakan sumur ke sumber berdasarkan nama** (*Map the wells to the sources by name*) mengisi tabel untuk sumber yang tag-nya memuat nama sumur. Selama proses berjalan, sumber diatur ke laju alir massa sumur, dan tekanan yang ditemukan jaringan pada sumber itulah yang dikembalikan ke reservoir.

#### Kopling

Relaksasi batas THP:  
bagian dari jarak antara batas saat ini dan tekanan jaringan yang ditempuh oleh batas pada setiap langkah. Nilai 0.5 merupakan awal yang baik; nilai 1 mengambil tekanan jaringan apa adanya.

Perubahan batas THP terbesar per langkah:  
dalam satuan tekanan model reservoir. Batas yang melonjak melebihi kemampuan sumur untuk menyalurkan akan membuat simulator reservoir menutup sumur, dan sumur tetap tertutup ketika batas turun kembali. Batas beberapa bar per langkah membuat laju mengikuti batas. Nol berarti tidak ada pembatasan.

Gunakan ulang solusi flowsheet:  
melewati penyelesaian flowsheet pada langkah yang laju setiap sumurnya berubah kurang dari fraksi ini sejak solusi terakhir.

Batas waktu penyelesaian flowsheet:  
langkah yang flowsheet-nya tidak terselesaikan dalam waktu ini dianggap gagal.

Langkah laporan yang dijalankan:  
nol berarti menjalankan model reservoir sampai akhir.

Jalankan reservoir saja:  
mempertahankan batas THP dari model reservoir dan mengecualikan flowsheet. Ini adalah acuan untuk membandingkan proses yang dikopel.

#### Pengembalian dari Flowsheet ke Reservoir

Sebuah pengembalian membaca nilai dari flowsheet setelah setiap langkah dan menetapkannya di reservoir untuk langkah berikutnya.







| **Pengembalian** (*Return*) | **Yang ditetapkan** |
|:---|:---|
| Injeksi gas, injeksi air | Laju injeksi suatu grup (`GCONINJE`; injektor dalam grup beralih ke kendali grup) atau satu injektor (`WCONINJE`). |
| Batas produksi minyak, gas, air, atau cairan | Batas suatu grup (`GCONPROD`). Simulator reservoir membagi pemotongan di antara sumur menurut aturan grup dari model reservoir. |
| Pasokan gas lift | Laju gas lift setiap sumur produksi dalam suatu grup (`WELTARG ... LIFT`), dibagi rata atau menurut bobot yang diberikan. Tabel lift sumur memerlukan sumbu gas lift. |



Nilai berasal dari aliran material yang dibaca sebagai gas, air, atau minyak tangki penyimpanan (volume standar), dari properti objek apa pun, atau dari sebuah konstanta. Nilai dikalikan dengan faktor, dijaga di antara minimum dan maksimum, dan dapat di-under-relax. Konstanta dan batas berada dalam satuan model reservoir; maksimum nol berarti tanpa batas. Targetnya adalah grup dari model reservoir, atau injektor untuk pengembalian injeksi.

#### Tabel untuk Model Reservoir

Dua tabel dapat dihasilkan dari fluida flowsheet, sehingga reservoir dan permukaan bekerja dengan fluida yang sama.

**PVT black-oil** (*Black-oil PVT*):  
kata kunci `DENSITY`, `PVTO`, `PVDG`, dan `PVTW`, melalui rekombinasi minyak tangki penyimpanan dengan gas separator pada setiap rasio gas-minyak, dibawa ke titik gelembung pada temperatur reservoir dengan paket properti flowsheet. Densitas minyak tangki penyimpanan dari tabel disalin ke jendela.

Tabel lift:  
tabel `VFPPROD` untuk tubing yang diberikan oleh panjang, kenaikan vertikal, dan diameternya, dihitung dengan operasi unit Pipe untuk laju minyak, tekanan kepala tubing, water cut, rasio gas-minyak, dan laju gas lift yang dicantumkan. Titik yang tidak dapat dialiri sumur diekstrapolasi dan dihitung pada baris status.

Setiap tabel disimpan sebagai file include. Tabel PVT ditempatkan pada bagian `PROPS` dari model reservoir, menggantikan kata kunci yang digantikannya; tabel lift ditempatkan pada bagian `SCHEDULE`, sebelum kendali sumur yang menggunakannya.

#### Menjalankan dan Hasil

**Jalankan** (*Run*) menyimpan salinan pribadi flowsheet dan bekerja pada salinan tersebut, sehingga flowsheet yang terbuka tetap seperti semula dan tetap dapat digunakan selama proses berjalan. **Hentikan** (*Stop*) mengakhiri proses setelah langkah saat ini dan mempertahankan apa yang telah dihitung. Hasil menyusul setelah proses berjalan:

Ringkasan:  
minyak kumulatif, laju dan tekanan akhir, penyelesaian flowsheet yang berhasil dan yang gagal, serta catatan proses.

Lapangan:  
minyak, gas, dan air dari sumur yang dikopel terhadap waktu, beserta injeksi dan tekanan rata-rata reservoir.

Sumur:  
laju minyak dan batas THP setiap sumur terhadap waktu, serta tabel dengan rasio gas-minyak, water cut, tekanan dasar sumur, batas THP, dan tekanan jaringan per langkah.

Pengembalian:  
nilai yang berlaku pada setiap pengembalian dan nilai yang dibaca dari flowsheet, langkah demi langkah.

Log:  
pesan dari proses.

**Ekspor CSV** (*Export CSV*) menulis ketiga tabel ke sebuah file.

#### Catatan Suatu Proses

Catatan pada tab Summary menunjuk pada hal yang layak diperhatikan:

Flowsheet tidak terselesaikan pada beberapa langkah:  
pada langkah tersebut, batas THP dan pengembalian mempertahankan nilai dari langkah terakhir yang baik. Salinan flowsheet dimuat ulang sebelum langkah berikutnya. Jaringan Pipa kurang baik terselesaikan pada laju yang sangat rendah; sumur yang dipotong oleh model reservoir hingga laju kecil dapat kehilangan produksi sementara batas tetap pada nilai dari langkah terakhir yang baik.

Reservoir menginjeksikan kurang dari target:  
injektor tertutup atau berada pada batas tekanannya.

Batas tidak pernah bekerja:  
grup tetap di bawah batas selama seluruh proses.

Sumur berhenti berproduksi:  
beserta langkah ketika masing-masing berhenti.

