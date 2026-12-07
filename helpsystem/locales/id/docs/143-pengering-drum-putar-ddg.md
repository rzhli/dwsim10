# Pengering Drum Putar DDG

Blok ini adalah drum putar arus searah dengan pembakaran langsung yang mengeringkan wet cake dan sirup menjadi DDG. Umpan dan gas panas dari burner masuk; DDG dan gas buang keluar.

- **Produk** (*Product*): DDG mempertahankan semua padatan dan air dari kelembapan produk, dan keluar pada temperatur produk (95 °C secara bawaan; 93 sampai 102 °C di pabrik \[15\]).

- **Gas buang:** air yang diuapkan, senyawa mudah menguap dari umpan, dan gas panas keluar pada temperatur gas buang. Air dihitung sebagai uap, karena tetap menjadi uap pada tekanan parsialnya yang rendah bahkan di bawah 100 °C.

- **Kehilangan panas** (*Heat loss*): 5 % dari panas yang dilepas gas hilang melalui shell dan siklon (perkiraan).

- **Daur ulang produk:** produk kering yang didaur ulang tidak mengubah neraca. Daur ulang ini menetapkan kelembapan umpan campuran dalam drum dan beban drum.

- **Ukuran drum:** laju lapisan tipis Newton dari Bhadra dkk. \[16\], $k = 0.0351\exp(0.00898(T - 100))$ 1/menit pada temperatur gas rata-rata, memberikan waktu menuju kelembapan produk, dan holdup terhadap densitas curah dan pengisian memberikan volume drum (perkiraan).

#### Masukan {#masukan-6-.unnumbered}

- **Kelembapan produk** (10 % secara bawaan), **temperatur produk**, dan **daur ulang produk**.

- **Spesifikasi** (*Specification*): temperatur gas buang, yang untuknya blok menyelesaikan laju alir gas dan menulisnya ke aliran gas panas (yang kemudian harus berupa umpan flowsheet), atau laju alir aliran gas panas, yang untuknya blok menyelesaikan temperatur gas buang.

- **Kehilangan panas**, **densitas curah produk**, dan **pengisian drum**.

#### Hasil {#hasil-25-.unnumbered}

Blok melaporkan laju alir dan kelembapan produk, kelembapan umpan campuran, laju alir dan temperatur gas, air dan zat mudah menguap yang diuapkan, titik embun air dan kelembapan relatif gas buang, panas gas di atas 25 °C (beban burner pada nilai kalor bawah), panas per kg air, kehilangan panas, laju dan waktu pengeringan, dan volume drum. Blok memberi peringatan jika gas masuk di atas 593 °C, batas api Kingsly dkk. \[15\], jika umpan lebih basah daripada 65 sampai 68 % yang membuat campuran menempel pada flight, dan jika gas buang berada dalam 10 K dari titik embunnya.

Untuk contoh US 10,605,528 \[17\], umpan 51,429 dan 77,143 lb/jam pada kelembapan 65 % yang dikeringkan sampai 12 % dengan gas pada 700 °F dan gas buang pada 190 °F, blok memberikan 3045 kJ per kg air, 2.5 dan 1.3 % di bawah 3122 dan 3085 kJ/kg dari paten, dan aliran produk dalam 0.2 %.

