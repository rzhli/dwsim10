# Ikhtisar

Menu CAD (*CAD Tools*) pada jendela flowsheet mengubah simulasi yang sudah diselesaikan menjadi dokumen desain pabrik: model 3D pabrik, yang dibangun di SolidCraft, serta gambar proses dan gambar peralatannya, yang digambar di CADCraft. Gambar-gambar tersebut adalah diagram alir proses (PFD), diagram perpipaan dan instrumentasi (P&ID), gambar susunan umum setiap peralatan, isometrik setiap jalur, lembar data, dan denah tata letak. Menu dan dialognya sama pada antarmuka Classic maupun Lintas Platform.

SolidCraft dan CADCraft adalah program terpisah yang Anda pasang sendiri; CADCraft juga hadir dalam paket ArtCraft, bersama SolidCraft. DWSIM menjalankan program baris perintah keduanya, `solidcraft-cli` dan `cadcraft-cli`, dan tidak menautkan apa pun dari keduanya, sehingga sebuah alat hanya berjalan di tempat programnya terpasang. DWSIM mencari setiap program di folder yang dipilih pada dialog Alat CAD, lalu di folder yang disebut oleh variabel lingkungan `SOLIDCRAFT_HOME` atau `CADCRAFT_HOME`, lalu di folder pemasangan yang umum dan pada `PATH`.

|  |  |
|:---|:---|
| **Item menu** | **Fungsinya** |
| **Ekspor Model 3D Pabrik** | Membangun model 3D flowsheet dan menyimpannya sebagai desain SolidCraft, file STEP, gambar, daftar jalur, rekapitulasi material, dan penampil web. |
| **Perbarui Data Model 3D Pabrik** | Mengirim data operasi flowsheet yang sudah diselesaikan ke model 3D tanpa membangunnya lagi. |
| **Atur Ulang Tata Letak 3D Pabrik** | Melupakan posisi item yang dipindahkan di SolidCraft, sehingga model berikutnya kembali mengikuti gambar flowsheet. |
| **Ekspor Diagram Alir Proses** | PFD beserta tabel alirannya. |
| **Ekspor P&ID** | P&ID dengan nomor jalur, loop kendali, indikator, katup pelepas, dan lembar legenda. |
| **Ekspor Gambar Peralatan** | Gambar susunan umum setiap bejana, kolom, tangki, penukar panas, pompa, dan kompresor. |
| **Ekspor Isometrik Perpipaan** | Isometrik setiap jalur pada model 3D, beserta data jalur dan daftar materialnya. |
| **Ekspor Lembar Data** | Lembar data untuk setiap peralatan, setiap loop kendali, dan setiap indikator lokal. |
| **Ekspor Denah Tata Letak** | Denah tata letak model 3D beserta koordinat peralatan. |
| **Ekspor Semua Gambar** | Semua gambar di atas dalam satu kali jalan, dijilid menjadi satu PDF set gambar. |

#### Dialog sebuah alat

Setiap item menu membuka dialog sebelum dijalankan. Kelompok yang ditampilkannya bergantung pada alat:

- **Program:** folder SolidCraft atau CADCraft yang ditemukan DWSIM, dan versi program baris perintahnya. Telusuri memilih folder lain. Versi yang lebih lama daripada versi yang dipakai untuk membuat ekspor (SolidCraft 0.30, CADCraft 0.17) tampil berwarna oranye: alat tetap berjalan, tetapi sebagian ekspor mungkin gagal.

- **Keluaran:** folder keluaran, atau file DXF untuk gambar satu lembar, dan apakah hasil dibuka setelah alat selesai. Pilihan ini disimpan bersama simulasi, relatif terhadap foldernya jika berada di dalamnya, sehingga ekspor berikutnya dari simulasi yang sama masuk ke tempat yang sama.

- **Gambar dan Blok judul:** standar gambar, file yang disimpan, dan kolom blok judul, yang dijelaskan bersama gambar di bawah.

- **Item yang digambar:** untuk alat yang menggambar satu lembar per item atau jalur, daftar yang dapat dipilih.

- **Model 3D:** untuk isometrik dan denah tata letak, apakah model 3D berubah di SolidCraft sejak terakhir dibaca DWSIM.

- **Bawaan:** mengembalikan opsi dialog dan keluarannya ke nilai bawaan.




![Dialog diagram alir proses, dengan blok judul yang sudah diisi.](images/screens_cad/dialog_pfd.png)

*Dialog diagram alir proses, dengan blok judul yang sudah diisi.*



#### File dari ekspor sebelumnya

Jika sebuah ekspor akan menggantikan file dari ekspor sebelumnya, klik pertama pada Ekspor mencantumkan file tersebut dan mengubah tombol menjadi Ganti; klik kedua menjalankan alat. Gambar yang disunting di CADCraft atau di program CAD lain kehilangan suntingan itu ketika digantikan, sehingga dialog menawarkan untuk menyimpan file lama: centang *Keep the old files* dan file tersebut dipindahkan ke folder bernama Superseded, dengan tanggal dan waktu, di samping file baru. Model 3D dikecualikan dari pemeriksaan ini, karena mengekspornya lagi adalah cara memperbaruinya dan item yang dipindahkan di SolidCraft tetap dipertahankan.

#### Kemajuan dan pembatalan

Sebuah alat berjalan di latar belakang, sehingga DWSIM tetap bebas selama SolidCraft atau CADCraft bekerja. Jendela kecil menampilkan langkah yang sedang dikerjakan alat (untuk alat yang menggambar banyak lembar, lembar keberapa dari berapa) dan waktu yang sudah dipakai. Batal langsung menutup SolidCraft atau CADCraft dan mengakhiri alat; apa yang sudah selesai tetap berada di folder keluaran. Ketika alat selesai, jendela menyebutkan apa yang terjadi dan dapat membuka folder keluaran, dan pesan flowsheet mencantumkan file yang disimpan dan apa pun yang tertinggal. Menutup jendela tidak menghentikan alat.




![Jendela kemajuan selama proses render.](images/screens_cad/progress.png)

*Jendela kemajuan selama proses render.*



