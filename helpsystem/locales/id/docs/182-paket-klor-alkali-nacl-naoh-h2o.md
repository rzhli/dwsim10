# Paket Klor-Alkali (NaCl-NaOH-H2O)

#### Cairan

Air, Sodium Hydroxide, dan Sodium Chloride membentuk fasa cair. Aktivitas air dan kelarutan halit berasal dari model Pitzer oleh Lach et al. (2015), yang mencakup pasangan ion $\ce{NaOH^0}$ dan berlaku dari 0 hingga 250 °C untuk NaOH dan hingga 150 °C untuk campuran NaOH-NaCl. Koefisien aktivitas dan aktivitas air merupakan turunan dari satu energi Gibbs lebih, sehingga keduanya saling konsisten. Sodium Chloride di atas kejenuhan masuk ke fasa padat sebagai halit: flash memindahkan sejumlah halit yang membuat cairan tetap jenuh.

Garam dan zat terlarut lainnya (klorat, sulfat, karbonat, sulfit, hipoklorit, asam hipoklorit, HCl, serta klorida kalsium dan magnesium) tetap terlarut dan tidak menguap. Kalsit, barit, viterit, gipsum, anhidrit, fluorit, dan magnesium hidroksida tetap padat. Klorin larut menurut hukum Henry dengan konstanta NBS 1982 (6.08 $\times$ 10<sup>-4</sup> mol/(m<sup>3</sup> Pa) pada 25 °C dan -23.4 kJ/mol), dan gas lainnya mengikuti konstanta Henry DWSIM atau tekanan uapnya.

Paket Extended UNIQUAC yang sudah ada diuji lebih dahulu. Paket ini mereproduksi brine NaCl, tetapi untuk kaustik pekat tidak: NaOH 50 % mendidih 5.6 K terlalu dingin, panas pengencerannya keluar 60 % terlalu rendah, dan koefisien aktivitas rata-rata pada 20 mol/kg keluar 46 % terlalu rendah. Itulah sebabnya paket baru memakai model Lach.

#### Entalpi

Lach et al. hanya menyesuaikan aktivitas air, dan kapasitas panas model mereka pada 40 hingga 50 % NaOH tidak menentu. Karena itu, paket membangun entalpi cairan dari data: entalpi pembentukan NaOH dan NaCl terlarut dalam $n$ mol air pada 25 °C (NBS 1982), ditambah panas sensibel pada komposisi tetap, dari panas jenis pada handbook soda kaustik (0 hingga 50 % NaOH, 16 hingga 149 °C) dan entalpi spesifik larutan NaCl dari Pitzer, Peiper, dan Busey (1984, 0 hingga 6 mol/kg, 0 hingga 170 °C). Paket mengurangkan entalpi pembentukan yang disimpan DWSIM untuk setiap senyawa, seperti pada paket asam sulfat dan asam fosfat, sehingga panas larutan, pengenceran, dan penguapan muncul, dan reaktor atau elektroliser yang menambahkan panas reaksi dari entalpi pembentukan tersebut memperoleh panas yang sebenarnya. Halit mengambil entalpi kristalnya dari NBS 1982.

#### Pemeriksaan







| Besaran | Paket | Acuan |
|:---|:---|:---|
| NaCl, 1 hingga 6.1 mol/kg, 25 °C: $\gamma_\pm$ | dalam 0.2 % | Hamer dan Wu (1972) |
| NaOH, 0.1 hingga 29 mol/kg, 25 °C: $\gamma_\pm$ | dalam 2.5 % | Hamer dan Wu (1972) |
| NaCl, 3 hingga 6 mol/kg, 25 hingga 100 °C: $\phi$ | dalam 0.006 | PPB (1984) |
| NaOH 10, 20, 30 %, mendidih pada 1 atm | -1.2, -0.4, +0.7 K | handbook soda kaustik |
| NaOH 40, 50 %, mendidih pada 1 atm | +3.4, +3.2 K | handbook soda kaustik |
| Brine 210 g/L mendidih pada 49 dan 60 kPa | 84.9 dan 90.1 °C | 85 dan 90 °C |
| Kelarutan NaCl pada 25, 60, 90 °C | dalam 0.11 % berat | Potter et al. (1977) |
| NaOH 50 % pada 120 °F diencerkan menjadi 20 % dengan air pada 80 °F | 143.1 °F | 143 °F (bagan handbook) |
| NaOH 32 % dan brine 300 g/L dipanaskan 25 hingga 90 °C | dalam 0.06 % | handbook, PPB |
| panas larutan NaCl dalam 555 H<sub>2</sub>O | 4.25 kJ/mol | 4.22 (NBS 1982) |
| air dalam klorin yang didinginkan hingga 15 dan 20 °C pada 1 atm | 1.68, 2.31 % vol | 1.7 hingga 2.3 (BREF) |



