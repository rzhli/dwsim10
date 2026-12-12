# Jendela

Masukan berada di sebelah kiri dan hasil di sebelah kanan. **Studi baru** (*New study*), **Muat studi** (*Load study*), dan **Simpan studi** (*Save study*) berada di bagian atas. Sebuah studi memuat semua yang ditampilkan jendela (komposisi, karakterisasi, percobaan beserta tabel terukurnya, bobot, dan fluida yang dicocokkan) dalam sebuah file dengan ekstensi `.dwpvt`. Studi dengan nama flowsheet, yang disimpan di sampingnya, dimuat ketika jendela dibuka.

Temperatur, tekanan, dan densitas ditampilkan dalam sistem satuan flowsheet. Besaran lainnya memiliki satuan yang tertulis pada labelnya.

#### Fluida dan Karakterisasi

Persamaan keadaan:  
Peng-Robinson, Peng-Robinson 1978, atau Soave-Redlich-Kwong, selalu dengan translasi volume.

Temperatur reservoir:  
temperatur percobaan yang tidak memberikan temperaturnya sendiri.

Fraksi berat:  
nama, jumlah, massa molar, dan specific gravity dari fraksi terakhir pada laporan. Jumlahnya berada pada basis komposisi.

Bentuk distribusi dan massa molar terendah:  
dua parameter distribusi gamma massa molar yang memecah fraksi berat. Bentuk 1 adalah distribusi eksponensial, pilihan yang lazim jika laporan tidak memiliki analisis yang diperluas. Massa molar terendah bawaan adalah 90 g/mol untuk C7+.

Bilangan karbon terakhir pada pemecahan:  
fraksi berjalan dari bilangan karbon pertama fraksi berat sampai bilangan ini, dan fraksi terakhir memuat sisanya.

Pseudokomponen fraksi berat:  
jumlah grup tempat fraksi-fraksi digabungkan. Nol mempertahankan setiap fraksi. Lima adalah pilihan yang umum untuk pekerjaan proses dan reservoir.

Properti kritis fraksi:  
Kesler-Lee, Twu, atau Riazi-Daubert.

Konstanta interaksi metana:  
konstanta aturan yang memberikan parameter interaksi metana dengan setiap fraksi berat. Nilai yang direkomendasikan adalah 0.18, dan nol membuat pasangan ini tidak memiliki parameter interaksi.

Model viskositas:  
Lohrenz-Bray-Clark, korelasi yang digunakan simulator reservoir komposisional, atau model keadaan berkorespondensi dari Pedersen.

#### Komposisi

Satu baris untuk setiap komponen, dengan jumlahnya dalam basis apa pun (persen mol atau fraksi mol). Nama komponen yang lazim pada laporan PVT dikenali: N2, CO2, H2S, C1, C2, C3, i-C4, n-C4, i-C5, n-C5, dan C6. Baris dengan massa molar dan specific gravity merupakan fraksi minyak bumi yang diberikan sendiri oleh laporan (misalnya C7, C8, atau C9 dari analisis yang diperluas). Baris dapat ditempelkan dari spreadsheet.

#### Percobaan dan Data Terukur

Daftar di sebelah kiri grup memilih sebuah percobaan, **Hapus** (*Remove*) menghapusnya, dan **Tambah** (*Add*) membuat percobaan dengan jenis yang dipilih pada daftar kedua. Setiap percobaan memiliki nama, temperatur (kosong untuk temperatur reservoir), nilai tunggal yang terukur, dan tabel dengan satu baris per tekanan. Sel kosong adalah nilai yang tidak diukur. Baris dapat ditempelkan dari spreadsheet, dengan Ctrl+V pada antarmuka Klasik dan dengan tombol **Tempel** (*Paste*) pada antarmuka Lintas Platform.

Pada percobaan yang dimulai dari titik saturasi, baris pertama tabel adalah titik tersebut: tekanannya adalah tekanan saturasi terukur.

Tekanan saturasi:  
titik gelembung atau titik embun pada temperatur percobaan, beserta densitas fluida di titik itu.

Ekspansi komposisi konstan:  
fluida diekspansikan dalam sel tertutup. Kolom: volume relatif (volume total terhadap volume pada saturasi), fungsi Y minyak di bawah titik gelembungnya, densitas, faktor Z, dan kompresibilitas fasa tunggal di atas saturasi, serta volume cairan sebagai fraksi dari volume pada saturasi untuk kondensat gas.

Pembebasan diferensial:  
minyak dideplesi secara bertahap pada temperatur reservoir dan gas dari setiap tahap dikeluarkan. Kolom: volume minyak dan gas kumulatif yang dikeluarkan, keduanya terhadap volume minyak pada titik gelembung, densitas minyak, faktor Z, faktor volume, dan specific gravity gas, Rs, Bo, dan Bt yang lazim, yang dirujuk terhadap minyak residu pada kondisi standar, serta viskositas minyak dan gas. Tekanan di atas titik gelembung menghasilkan baris minyak tak jenuh, yang merupakan cara viskositas minyak dalam laporan biasanya ditabulasikan. Baris disusun menurut tekanan yang menurun.

Deplesi volume konstan:  
sel dideplesi secara bertahap dan gas dikeluarkan sampai volume kembali ke volume pada tekanan saturasi. Kolom: volume cairan sebagai fraksi dari sel, mol kumulatif yang dihasilkan sebagai fraksi dari mol awal, faktor Z gas, faktor Z dua fasa, dan komposisi gas yang dihasilkan.

Uji separator:  
satu tahap atau lebih secara seri yang berakhir di tangki penyimpanan. Tabel memiliki satu baris per tahap, dengan tekanan dan temperaturnya. Nilai: rasio gas-minyak setiap tahap dan totalnya, faktor volume formasi pada titik gelembung, densitas minyak tangki penyimpanan, dan specific gravity gas.

Uji pembengkakan:  
gas injeksi, yang ditulis sebagai `component=amount, ...`, ditambahkan ke minyak secara bertahap. Kolom: fraksi mol gas dalam campuran, tekanan saturasi, faktor pembengkakan (volume jenuh terhadap volume jenuh minyak asli), dan densitas pada saturasi.

Tekanan miscibility minimum:  
tekanan terendah yang membuat gas injeksi, yang ditulis seperti pada uji pembengkakan, menjadi miscible dengan minyak setelah kontak berulang. Percobaan mengambil tekanan pertama dari pencarian, yang harus berada di bawah jawaban, dan nilai terukur jika ada (dari uji slim tube). Hasilnya berada pada tab Summary, beserta jenis pendesakannya, dan tab Experiments menampilkan tie line terpendek terhadap tekanan. Pencarian memerlukan waktu dari beberapa detik hingga sekitar setengah menit, dan pencocokan tidak mengulanginya.

Ekspansi komposisi konstan juga memiliki kolom viskositas untuk fasa tunggal, dan deplesi volume konstan memilikinya untuk gas.

#### Pencocokan dengan Data Terukur

Daftar pertama memuat variabel yang dapat digerakkan oleh pencocokan, dengan kotak centang dan batas masing-masing. Daftar kedua memuat bobot setiap besaran terukur. **Suggested steps** menjalankan pencocokan dalam urutan bertahap, dan **Starting points** mengulanginya dari beberapa nilai awal dan mempertahankan hasil terbaik.

#### Tindakan dan Hasil

**Jalankan** (*Run*) mengkarakterisasi fluida dan mensimulasikan setiap percobaan. **Paskan** (*Fit*) menjalankan regresi dan menyimpan fluida yang dicocokkan dalam studi; **Buang pencocokan** (*Discard fit*) kembali ke karakterisasi. **Kirim ke flowsheet** (*Send to flowsheet*) dan **Ekspor** (*Export*) dijelaskan di bawah.

Ringkasan:  
satu baris per besaran terukur dari setiap percobaan, dengan jumlah titik, deviasi absolut rata-rata dan deviasi terbesar, serta catatan pencocokan.

Fluida:  
komponen model beserta fraksi mol, massa molar, properti kritis, faktor asentrik, dan translasi volumenya.

Percobaan:  
tabel simulasi dari percobaan yang dipilih di samping nilai terukur, dan plot besaran yang dipilih terhadap tekanan.

Log:  
pesan dari sesi.

