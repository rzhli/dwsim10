# Ikhtisar

Alat **Kelarutan dan Penyaringan Pelarut** (*Solubility and Solvent Screening*) menghitung berapa banyak senyawa padat yang larut dalam senyawa lain pada flowsheet, dengan paket properti simulasi. Alat ini menjawab pertanyaan yang muncul ketika kristalisasi dirancang: pelarut mana yang melarutkan produk paling baik ketika panas dan paling buruk ketika dingin, bagaimana kelarutan berubah terhadap temperatur, dan berapa banyak produk yang dikeluarkan antisolven dari larutan.

Alat ini tidak memerlukan aliran atau operasi unit. Alat ini bekerja pada senyawa dan pada satu paket properti dari flowsheet yang terbuka, dan tidak mengubah simulasi.

Alat ini merupakan bagian dari edisi Patreon, untuk anggota Premium+. Alat ini adalah butir **Kelarutan dan Penyaringan Pelarut** (*Solubility and Solvent Screening*) pada menu **Utilitas** (*Utilities*) dari flowsheet, baik pada antarmuka Klasik maupun Lintas Platform.

#### Apa yang Diperlukan

Zat terlarut dengan data peleburan:  
senyawa harus memiliki titik leleh dan entalpi peleburan. Daftar zat terlarut hanya menampilkan senyawa yang memiliki keduanya, dengan titik leleh tertinggi lebih dahulu.

Pelarut sebagai senyawa simulasi:  
alat ini menyaring senyawa yang sudah ada dalam flowsheet. Tambahkan pelarut kandidat ke simulasi sebelum membukanya.

Paket properti yang menggambarkan cairan:  
model koefisien aktivitas (NRTL, UNIQUAC, UNIFAC, dan sejenisnya) atau persamaan keadaan. Dengan NRTL dan UNIQUAC, hasilnya bergantung pada parameter interaksi setiap pasangan zat terlarut dan pelarut.

