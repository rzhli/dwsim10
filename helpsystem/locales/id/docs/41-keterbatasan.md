# Keterbatasan

- Flowsheet yang terselesaikan di sumber mungkin perlu dikerjakan lebih lanjut agar terselesaikan di DWSIM. Kedua program berbeda dalam algoritma kolom, cara mengonvergensikan recycle, dan parameter paket propertinya. Bacalah galat pada halaman Build dan keterangan pada halaman Units terlebih dahulu.

- Hasil berbeda jika model propertinya berbeda. Perbandingan pada halaman Build menunjukkan seberapa besar perbedaannya.

- File kata kunci PRO/II memuat masukan kasus dan tidak memuat hasil, sehingga tidak ada yang dapat dibandingkan dengan solusinya, dan unit yang dibiarkan sebagai placeholder tidak memiliki nilai untuk diteruskan ke hilir.

- Komponen hipotetis dan minyak bumi dibuat dari properti dalam file jika berat molar, titik didih, dan densitas semuanya tersedia. Jika tidak, komponen tersebut harus dibuat secara manual.

- Kinetika dikonversi untuk reaksi hukum pangkat. Ekspresi laju lainnya disimpan sebagai teks dalam konversi agar Anda memasukkannya di DWSIM.

- Kolom dengan side draw, pumparound, atau side stripper dibiarkan sebagai placeholder.

- Data dinamis, estimasi biaya, perancangan ukuran peralatan, dan studi dari sumber (sensitivitas, optimasi, studi kasus) dikecualikan.

- Posisi unit pada gambar dipertahankan jika file memilikinya. Jika file tidak memilikinya, opsi perbaikan pada halaman Build menata flowsheet.

