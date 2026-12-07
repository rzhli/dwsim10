# Ikhtisar

Pengimpor simulasi membaca kasus yang dibuat di simulator proses lain dan membangun diagram alir yang sama di DWSIM: komponen, paket properti, aliran beserta kondisinya, operasi unit beserta spesifikasinya, dan sambungan di antaranya. Setelah itu ia menyelesaikan diagram alir dan, bila berkas sumber membawa hasil, membandingkan kedua solusi aliran demi aliran.

Pengimpor adalah bagian dari edisi Patreon dan terbuka untuk setiap tingkat keanggotaan. Ia adalah butir **Impor berkas dari simulator proses lain** pada menu **Berkas**, di antarmuka Klasik dan Lintas Platform. Di antarmuka Lintas Platform menu tersebut milik jendela simulasi, sehingga butir ini muncul setelah diagram alir dibuka.

Pengimpor membaca berkasnya secara langsung. Ia dibangun tanpa antarmuka pemrograman (API) dari program lain mana pun, dan tidak membutuhkan satu pun dari program tersebut terpasang di komputer. Nama simulator adalah merek dagang pemiliknya.

#### Berkas yang dapat diimpor







| **Simulator** | **Berkas** | **Cara memperolehnya** |
|:---|:---|:---|
| Aspen Plus | `.bkp` | Di Aspen Plus, simpan kasus sebagai berkas cadangan. Format dokumen (`.apw`) bersifat biner dan harus diekspor terlebih dahulu sebagai berkas cadangan. |
| Aspen HYSYS | `.xml` | Di HYSYS, simpan kasus sebagai XML. Format kasus (`.hsc`) bersifat biner dan harus disimpan terlebih dahulu sebagai XML. |
| AVEVA Process Simulation | `.simx` | Berkas simulasi apa adanya. |
| CHEMCAD | `.cc7`, `.xlsx` | Berkas simulasi CHEMCAD 7 apa adanya. Untuk CHEMCAD 8 dan NXT, yang berkas simulasinya (`.ccsim`) tidak dapat dibaca, kirim laporan simulasi ke Excel dengan topologi, termodinamika, ringkasan peralatan, dan komposisi aliran, lalu impor buku kerjanya. |
| COCO (COFE) | `.fsd` | Dokumen diagram alir apa adanya. |
| PRO/II | `.prz`, `.inp` | Arsip kasus, yang membawa berkas kata kuncinya, atau berkas kata kunci yang diekspor dari PRO/II. |



Pengimpor mengenali format dari isi berkas, sehingga berkas yang diganti namanya tetap dikenali. Bila berkas berasal dari program yang dikenal dan tidak dapat dibaca apa adanya, halaman pertama wisaya menjelaskan cara mengekspornya.

#### Hasil sebuah konversi

Kasus yang dikonversi adalah simulasi DWSIM biasa, disimpan sebagai berkas `.dwxmz`. Tidak ada yang diubah pada berkas sumber. Setiap keputusan konversi ditampilkan sebelum apa pun dibangun, dengan salah satu dari empat status:

Dikonversi:  
unit memiliki padanan langsung di DWSIM dan menerima spesifikasi sumber apa adanya.

Aproksimasi:  
unit dikonversi dengan perbedaan yang dijelaskan oleh catatan, misalnya persamaan keadaan termodifikasi yang diganti dengan yang standar, atau spesifikasi yang diambil dari aliran sumber yang telah diselesaikan.

Disarankan:  
pilihan berasal dari Asisten AI dan perlu ditinjau.

Tidak dikonversi:  
DWSIM tidak memiliki padanan untuk unit tersebut, atau spesifikasinya tidak dapat diterjemahkan. Sebuah placeholder menggantikannya.

Unit yang dibiarkan sebagai placeholder tidak dihitung. Aliran yang keluar darinya tetap memiliki nilai yang dimiliki berkas sumber untuknya, sehingga sisa diagram alir tetap dapat dibangun dan diselesaikan.

