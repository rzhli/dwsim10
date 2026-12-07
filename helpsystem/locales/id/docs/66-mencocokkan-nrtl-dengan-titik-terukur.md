# Mencocokkan NRTL dengan Titik Terukur

Model prediktif jarang memberikan kelarutan molekul baru dalam akurasi yang dibutuhkan perancangan kristalisasi. Jika beberapa kelarutan telah diukur, model NRTL dapat dicocokkan dengannya dan kemudian digunakan di flowsheet.

Dengan paket properti NRTL yang dipilih dan kelarutan terukur yang sudah diketik, **Cocokkan NRTL dengan titik terukur** (*Fit NRTL to measured points*) menyesuaikan dua energi interaksi zat terlarut dengan setiap pelarut yang memiliki titik terukur. Tab Messages menampilkan, untuk setiap pasangan, energi yang dicocokkan, energi yang dimiliki paket, deviasi sebelum dan sesudah, serta kelarutan model pada setiap temperatur terukur di samping nilai terukurnya. Pelarut dengan satu titik saja memperoleh satu nilai untuk kedua energi. Faktor non-randomness mempertahankan nilai yang sudah dimiliki pasangan tersebut, atau 0.3.

Pencocokan dibuat pada salinan pribadi paket, sehingga tidak ada yang berubah di flowsheet pada tahap ini. **Simpan di paket** (*Store in package*) menuliskan pasangan yang dicocokkan ke paket properti flowsheet, menggantikan parameter yang dimiliki pasangan tersebut. Tekan **Jalankan** (*Run*) setelahnya untuk melihat kurva yang baru, dan simpan flowsheet untuk mempertahankan parameternya.

Beberapa kaidah praktis:

- Dua energi yang dicocokkan dengan dua atau tiga titik mereproduksi titik-titik tersebut dan hanya sedikit mengatakan tentang apa yang ada di antara dan di luar titik-titik itu. Lima titik atau lebih pada rentang temperatur proses memberikan kurva yang dapat dipercaya di dalam rentang tersebut.

- Pencocokan mengikuti temperatur terukur. Di atas temperatur tertinggi, kurva yang dicocokkan dapat naik lebih cepat daripada yang sebenarnya; periksalah sebelum menggunakan model untuk merancang ukuran langkah pelarutan.

- Pencocokan mengambil data peleburan zat terlarut, atau bentuk padat yang dipilih, sebagaimana adanya. Galat pada entalpi peleburan diserap oleh energi interaksi di dalam rentang yang dicocokkan dan muncul di luarnya.

- Hanya pasangan zat terlarut dengan setiap pelarut yang dicocokkan. Pasangan antarpelarut mempertahankan parameter paket.

