# Wisaya Impor

Wisaya ini ditata seperti wisaya Simulasi Baru (*New Simulation*): langkah-langkahnya tercantum di sebelah kiri, dan Kembali serta Berikutnya berpindah di antaranya. Tidak ada yang dibangun sampai langkah terakhir.

#### Berkas simulasi

Pilih berkas dengan **Telusuri**. Wisaya menampilkan simulator dan versi mana yang menulisnya dan apakah berkas siap dibaca. **Baca berkas** membaca kasus dan menyiapkan konversi. Tabel di bawahnya mencantumkan apa yang harus dikatakan pembaca dan pengonversi tentang kasus secara keseluruhan: bagian yang dilewati, komponen tanpa kecocokan, satuan ukuran yang diasumsikan.

Halaman yang sama menampilkan model yang digunakan Asisten AI untuk menjawab dan tautan ke pengaturannya. Jika **Ask the AI Assistant about what could not be converted** dicentang, Asisten akan ditanya tentang butir-butir yang dibiarkan terbuka oleh importer: senyawa yang tidak dapat dicocokkan, metode properti tanpa paket yang ditetapkan, kinetika suatu reaksi, atau satuan tanpa padanan. Jawabannya masuk ke dalam konversi sebagai saran dan dicantumkan dalam tabel. Opsi ini sudah tercentang ketika Asisten diatur ke model yang tidak berjalan di komputer; model lokal jarang menjawab pertanyaan ini dengan baik.

#### Unit

Satu baris untuk setiap operasi unit dari sumber: namanya, tipenya, menjadi apa di DWSIM, status konversi, dan keterangannya. Bacalah keterangan pada baris yang berwarna, karena keterangan itu menyebutkan apa yang diasumsikan dan apa yang harus diperiksa atau diatur secara manual setelah impor.

Hapus centang pada kotak di kolom **Bangun** (*Build*) untuk mengecualikan suatu unit. Hal ini berguna jika suatu unit diketahui bermasalah, atau untuk mengimpor sebagian dari flowsheet yang besar terlebih dahulu.

#### Aliran

Aliran material, asal dan tujuan masing-masing, serta temperatur, tekanan, dan laju alir molarnya. Aliran umpan menampilkan apa yang ditetapkan oleh sumber. Aliran lainnya menampilkan apa yang dihitung oleh sumber, jika file memuat hasil.

#### Termodinamika

Tabel atas mencocokkan senyawa dari sumber dengan senyawa DWSIM. Sebagian besar dicocokkan berdasarkan nomor CAS atau nama. Untuk senyawa yang tidak cocok, ketikkan nama senyawa tersebut di DWSIM atau nomor CAS-nya pada baris yang bersangkutan.

Tabel bawah menampilkan paket properti yang dipilih untuk metode properti dari sumber. Pilih paket lain dalam daftar untuk mengubahnya.

#### Bangun

Pilih lokasi penyimpanan simulasi DWSIM, lalu klik **Build and solve**. Tabel menampilkan hasilnya: berapa banyak objek yang dibangun, apakah flowsheet terselesaikan, galat dari solver, serta temperatur dan laju alir aliran di samping nilai dari sumber.

Jika **Coba perbaiki yang tidak terselesaikan** (*Try to repair what does not solve*) dicentang, importer melakukan beberapa percobaan sebelum menampilkan hasilnya. Importer dapat menggambar ulang flowsheet jika sumber tidak memiliki gambar yang dapat digunakan, memberi solver lebih banyak waktu, memberi kolom lebih banyak iterasi, meminta Asisten AI untuk memperbaiki, dan sebagai langkah terakhir mengecualikan unit yang gagal. Setiap percobaan dicantumkan, dan yang terbaik dipertahankan. Perbaikan ini tidak pernah mengubah data proses: kondisi umpan dan spesifikasi unit tetap sama seperti di sumber. Jika Asisten menganggap salah satunya keliru, Asisten menyampaikannya dalam sebuah usulan yang ditampilkan dan diserahkan kepada Anda untuk diterapkan.

**Selesai** (*Finish*) menutup wizard dan membuka simulasi yang telah disimpan.

