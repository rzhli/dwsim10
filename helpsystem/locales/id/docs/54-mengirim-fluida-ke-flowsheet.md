# Mengirim Fluida ke Flowsheet

**Kirim ke flowsheet** (*Send to flowsheet*) menuliskan fluida dari proses atau pencocokan terakhir ke flowsheet yang terbuka:

- komponen yang terdefinisi menjadi senyawa dari basis data, dan pseudokomponen menjadi pseudosenyawa minyak bumi, semuanya dengan properti kritis, faktor asentrik, dan massa molar dari fluida;

- paket properti dari persamaan keadaan studi, dengan tag `PVT Analysis`, menerima setiap parameter interaksi dan translasi volume;

- aliran material dengan tag `PVT fluid` menerima komposisi, pada temperatur reservoir dan tekanan saturasi.

Pengiriman ulang memperbarui senyawa, paket, dan aliran yang sama. Algoritma flash flowsheet tidak diubah. Sangat dekat dengan titik kritis fluida, flash flowsheet dapat berbeda dari flash alat ini.

