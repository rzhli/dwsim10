# Batasan

- Model reservoir adalah black-oil. Komposisi aliran sumur di permukaan diturunkan dari laju minyak, gas, dan air serta dari dua komposisi tetap.

- Kopling bersifat eksplisit, dengan jeda satu langkah laporan.

- Sumur produksi dengan kendali THP dan tabel lift dikopel. Optimasi gas lift dari simulator reservoir tidak dapat dikendalikan dari flowsheet; pengembalian gas lift menggunakan porsi tetap.

- Satu proses menyelesaikan flowsheet satu kali per langkah laporan, sehingga lama proses ditentukan oleh ukuran jaringan: detik per langkah untuk beberapa sumur, menit untuk puluhan sumur.

