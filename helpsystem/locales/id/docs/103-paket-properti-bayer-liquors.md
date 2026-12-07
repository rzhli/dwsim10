# Paket Properti Bayer Liquors

Paket ini dibangun di atas basis koefisien aktivitas DWSIM. Paket membaca lindi sebagai air dan garam terlarut (NaOH, natrium aluminat, $\ce{Na2CO3}$, $\ce{Na2SO4}$, NaCl, natrium oksalat, dan garam organik), serta mineral, hidrat, dan alumina sebagai padatan.

#### Properti {#properti-.unnumbered}

- **Densitas:** air ditambah volume molar semu NaOH dan natrium aluminat (aturan Young), dicocokkan dengan data Königsberger dkk. \[5\] dan Hnědkovský dkk. \[6\]. Garam natrium lainnya mengambil volume NaOH per mol natrium.

- **Kapasitas panas:** korelasi Langa \[3\], melalui SysCAD.

- **Kalor pelarutan:** tabel NaOH dari NBS \[4\] terhadap rasio air terhadap garam, dan kalor pelarutan garam lainnya. Kalor pelarutan $\ce{NaAlO2}$ dalam NaOH encer sesuai dengan Coulier dan Tremaine \[7\] dalam 3 kJ/mol.

- **Kenaikan titik didih dan aktivitas air:** Dewey \[3\], melalui SysCAD, pada molalitas garam per kg air bebas. Lindi pada T mendidih di bawah tekanan saturasi air pada T dikurangi kenaikan titik didih.

- **Kelarutan gibsit:** alumina kesetimbangan $A^{*}$ dari Rosenberg dan Healy \[8\], dengan pengaruh karbonat, klorida, sulfat, dan karbon organik. Misra \[9\] tersedia sebagai pemeriksaan.

- **Kelarutan oksalat:** Beckham dan Grocott \[10\], melalui SysCAD.

- **Viskositas:** korelasi EMA dengan rasio Alexandrov untuk molalitas kaustik, dan faktor pengguna.

#### Apa yang Diharapkan {#apa-yang-diharapkan-3-.unnumbered}







| Pemeriksaan | Hasil | Sumber |
|:---|:--:|:--:|
| Densitas, 124 titik | 2.4 kg/m<sup>3</sup> rms | \[5\] |
| Densitas hingga 573 K | 4.7 kg/m<sup>3</sup> rms | \[6\] |
| Kapasitas panas, lima lindi | dalam 0.001 kJ/(kg K) | \[3\] |
| Kelarutan gibsit, kolom model Tabel 6 | dalam 0.4 g/L | \[8\] |
| Kelarutan gibsit, 13 lindi terukur | 1.0 g/L rms (makalah: 1.2) | \[8\] |
| Kenaikan titik didih flash, 0.2 sampai 5 bar | dalam 0.02 K dari Dewey | \[3\] |



