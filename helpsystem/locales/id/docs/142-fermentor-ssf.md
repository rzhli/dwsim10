# Fermentor SSF

Blok memfermentasi liquefact dengan sakarifikasi dan fermentasi simultan, sebagai satu batch selama waktu fermentasi atau sebagai kaskade tangki berpengaduk. Liquefact dan, jika berupa aliran flowsheet, ragi dan nutrien masuk; beer dan ventilasi $\ce{CO2}$ keluar, dan beban panas (negatif untuk pendinginan) menutup neraca energi.

**Kinetika** (*Kinetics*): konsentrasi dalam g/L cairan pada 20 °C, dengan karbohidrat sebagai glukosa.

- Hidrolisis glukoamilase berorde pertama pada setiap kumpulan rantai, dengan inhibisi kompetitif oleh glukosa, $h = \mathrm{dose}/(1 + G/K_i)$. Pati dan dekstrin menjadi glukosa, dan bagian $\phi$ dari dekstrin melalui maltosa.

- Ragi membuat etanol pada $q_p = q_{p,\max}\,G/(K_s + G)\,f(E)$ per g sel. Jendela etanol Murthy \[11\] memberikan $f = 1$ di bawah 95 g/L, turun secara linear ke 0 pada 150 g/L, dan $\ce{CO2}$ bersifat stoikiometris.

- Gliserol, asam suksinat, dan asam laktat adalah yield tetap terhadap etanol.

- Batch dimulai dengan pitch 1 g/L sel. Jika umpan membawa kurang, blok menumbuhkan selisihnya pada glukosa mash.

Konstanta laju berasal dari pencocokan dengan gula Kumar dan Singh \[12\] selama 72 jam pada 30 % padatan dan 32 °C:







| Konstanta | Nilai |
|:---|:--:|
| Hidrolisis dekstrin, maltotriosa, dan maltosa | 0.522, 0.345, dan 0.235 1/jam |
| Dekstrin melalui maltosa, $\phi$ | 53.4 % |
| Inhibisi glukosa, $K_i$ | 197 g/L |
| Produksi etanol, $q_{p,\max}$ (pitch 1 g/L) | 4.47 g/(g jam) |
| Yield gliserol | 0.0992 g/g etanol |



Data hanya menetapkan $q_{p,\max}$ dikali massa ragi, sehingga laju pertumbuhan nol secara bawaan dan pitch adalah asumsi.

**Panas** (*Heat*): kalor reaksi pada 25 °C berasal dari perluasan reaksi pada entalpi yang dijangkarkan: 4.31 kJ/mol per ikatan yang dihidrolisis, 67.9 kJ per mol glukosa yang difermentasi menjadi etanol dan $\ce{CO2}$ (737 kJ per kg etanol), dan 65.9, 101.3, dan 163.7 kJ per mol glukosa menjadi gliserol, asam laktat, dan asam suksinat. Air menutup neraca massa dari yield gabungan.

#### Masukan {#masukan-5-.unnumbered}

- **Operasi** (*Operation*): batch, dengan waktu fermentasi (60 jam secara bawaan) dan waktu pergantian, atau kaskade kontinu, dengan jumlah tangki dan waktu tinggal.

- **Temperatur fermentasi** (32 °C), **pitch ragi**, dan **pengisian kerja**.

- **Kinetika:** faktor dosis glukoamilase, relatif terhadap dosis Kumar dan Singh, dan setiap konstanta yang dicocokkan, laju pertumbuhan, dan jendela etanol.

- **Yield** gliserol, asam suksinat, dan asam laktat.

#### Hasil {#hasil-24-.unnumbered}

Blok melaporkan etanol dalam beer dalam g/L dan % v/v, glukosa, dekstrin, dan gliserol yang tersisa, pati yang tersisa, etanol dan $\ce{CO2}$ yang dibuat, etanol yang hilang bersama ventilasi, efisiensi terhadap teori, puncak glukosa dan waktu menuju 1 g/L glukosa, kalor reaksi dan nilainya per kg etanol, beban panas, dan volume fermentor. Catatan memberikan gula dan etanol setiap 12 jam dari batch.







| Pemeriksaan | Blok | Acuan |
|:---|:---|:---|
| Etanol dan gliserol pada 72 jam | dan 13.8 g/L | seperti terukur \[12\] |
| Glukosa, deviasi rata-rata dan terbesar | dan 7.6 g/L | Kumar dan Singh \[12\] |
| Start pabrik Dai dan Hahn, etanol pada 60 jam | g/L | sekitar 135 g/L \[14\] |
| Liquefact 32 % padatan, 72 jam | % v/v, 93.9 % dari teori | % v/v, 92 % \[13\] |
| Panas yang dibuang per kg etanol | kJ | kJ untuk fermentasi saja |



