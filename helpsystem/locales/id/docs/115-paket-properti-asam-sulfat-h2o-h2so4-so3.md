# Paket Properti Asam Sulfat (H2O-H2SO4-SO3)

#### Senyawa dan Model {#senyawa-dan-model-.unnumbered}

Flowsheet memuat tiga senyawa semu: Water, Sulfuric acid, dan Sulfur trioxide. Cairan dapat ditulis sebagai $\ce{H2SO4}$ dan air atau sebagai air dan $\ce{SO3}$, karena paket hanya membaca satuan $\ce{H2O}$ dan $\ce{SO3}$-nya. Di dalam cairan, model chemical-NRTL menspesiasi asam menjadi delapan spesies sebenarnya: $\ce{H2O}$, $\ce{H2SO4}$, $\ce{H3O+}$, $\ce{HSO4-}$, $\ce{SO4^2-}$, $\ce{H5O2+}$, $\ce{SO3}$, dan $\ce{H2S2O7}$, yang terakhir untuk oleum. Konstanta kesetimbangan dan parameter NRTL diregresi pada data terbuka: aktivitas Zeleznik \[1\], tekanan parsial Gmitro dan Vermeulen \[2\], titik didih Li dkk. \[3\], kalor pengenceran NBS \[4\], dan tekanan uap oleum dari buletin produk \[5\]. Di bawah 5 mol/kg (sekitar 33 wt %), energi Gibbs pencampuran menyatu secara mulus dengan model Pitzer Sippola \[6\], yang membawa suku elektrostatik jarak jauh yang diperlukan asam encer.

#### Uap {#uap-.unnumbered}

Uap adalah gas ideal yang $\ce{H2SO4 <=> H2O + SO3}$ berada dalam kesetimbangan, dengan konstanta Gmitro dan Vermeulen \[2\]. Sehingga aliran air dan $\ce{H2SO4}$ saja menempatkan $\ce{SO3}$ dalam uapnya, seperti asam kuat. Paket memiliki flash sendiri, yang mencari kekuatan cairan dan menutup neraca satuan $\ce{H2O}$ dan $\ce{SO3}$. Flash kemudian menulis uap dengan senyawa umpan, sehingga setiap senyawa setimbang.

#### Entalpi {#entalpi-.unnumbered}

Entalpi cairan adalah entalpi cairan murninya (air dan asam 100 % dari JANAF \[7\], $\ce{SO3}$ cair dari NBS \[4\]) ditambah entalpi pencampuran model. Entalpi uap adalah entalpi pembentukan gas yang bereaksi ditambah panas gas idealnya. Keduanya kemudian dibawa ke acuan gas ideal DWSIM, sehingga kalor absorpsi dan pengenceran muncul pada setiap blok yang menggunakan paket. Misalnya, $\ce{SO3(g) + H2O(l) -> H2SO4(l)}$ melepaskan 132.39 kJ/mol, seperti yang diberikan NBS dan JANAF.

#### Properti Lain {#properti-lain-.unnumbered}

- **Densitas:** tabel Domke untuk asam dan Knietsch untuk oleum.

- **Kapasitas panas:** turunan entalpi.

- **Viskositas dan konduktivitas termal:** metode dasar DWSIM, yang tidak dicocokkan dengan data asam.

- **Senyawa lain:** $\ce{N2}$, $\ce{O2}$, $\ce{SO2}$, dan sisanya mengikuti gas ideal dalam uap, serta hukum Henry atau tekanan uapnya dalam cairan.

#### Apa yang Diharapkan {#apa-yang-diharapkan-4-.unnumbered}







| Pemeriksaan | Paket | Acuan |
|:---|:--:|:--:|
| Azeotrop pada 1 atm | 98.5 wt %, 322 °C | Gmitro dan Vermeulen \[2\] |
| Titik didih, 8.9 dan 28.2 wt % | dalam 0.4 K | Li dkk. \[3\] |
| Kalor pelarutan pada 25 °C, n = 1, 10, 1000 | $-$<!-- -->29.2, $-$<!-- -->66.9, $-$<!-- -->77.8 kJ/mol | $-$<!-- -->27.8, $-$<!-- -->66.5, $-$<!-- -->78.4 \[4\] |
| $\ce{SO3(g) + H2O(l)}$ pada 25 °C | $-$<!-- -->132.39 kJ/mol | $-$<!-- -->132.4 \[4, 7\] |
| Kapasitas panas asam 96 % pada 60 °C | 1.544 J/(g K) | 1.523 (Savarizky) |
| Udara dengan 3 % air di atas asam 96 % pada 40 °C | 1.9 mg $\ce{H2O}$/Nm<sup>3</sup> | di bawah 50 \[8\] |
| Oleum 65 % pada 30 °C | 199 mm Hg | 186.5 (Miles dkk.) \[5\] |
| Oleum 20 % pada 1 atm | mendidih pada 144 °C | 142 °C \[5\] |



Antara 88 dan 96 wt % dan di bawah 75 °C, tekanan air berada 1.1 sampai 1.5 kali di atas Zeleznik, karena sumber-sumber tidak sepakat di sana dan model mengikuti sisi azeotrop. Data oleum dibaca dari grafik, sehingga tekanan oleum akurat sampai sekitar 20 %.

