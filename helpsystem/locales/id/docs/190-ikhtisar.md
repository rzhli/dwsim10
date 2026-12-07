# Ikhtisar

Perangkat semen dan kapur memodelkan lini kiln semen proses kering dan kiln kapur yang membakar batu kapur dan dolomit. Perangkat ini merupakan bagian dari edisi Patreon, untuk anggota Premium, pada antarmuka Klasik dan antarmuka Lintas Platform:

- operasi unit **Prapemanas Siklon** (*Cyclone Preheater*), **Kalsiner** (*Calciner*), **Kiln Putar** (*Rotary Kiln*), dan **Pendingin Grate** (*Grate Cooler*);

- **Tanur Kapur** (*Lime Kiln*) pada perangkat pulp dan kertas, yang diperluas ke batu kapur dan dolomit;

- sepuluh senyawa tambahan, dan kapasitas panas baru untuk kalsium oksida, kuarsa, dan hematit hingga 1800 K;

- perubahan pada flash DWSIM, yang kini mempertahankan senyawa selalu padat pada fasa padat campuran;

- kasus *Dry-process cement clinker plant* pada Pustaka Kasus (*Case Library*) dan tutorial lanjutan tentang lini kiln semen.

Keempat blok lini kiln berada di bawah *Alumina dan Mineral* pada palet, dan berfungsi dengan paket properti apa pun (kasusnya memakai Peng-Robinson), karena mineral merupakan senyawa selalu padat. Blok mengambil setiap panas reaksi dari entalpi pembentukan yang disimpan DWSIM: entalpi suatu keadaan adalah entalpi padatan pada padatan dan entalpi gas ideal pada gas dari 25 °C, ditambah entalpi pembentukan setiap senyawa. Bahan bakar adalah senyawa apa pun dengan C, H, O, N, dan S, seperti Petroleum Coke, dengan kelembapannya sebagai Water dan abunya sebagai oksida; LHV-nya juga berasal dari entalpi pembentukan.

#### Senyawa

Sepuluh senyawa dengan tag *Cement* tersedia pada folder senyawa tambahan. Kapasitas panas mineral disesuaikan dengan entalpi tabulasi $H(T)-H(298.15)$ oleh Robie dan Hemingway (1995), sehingga panas transisi (kuarsa pada 844 K, hematit pada 950 K, polimorf belit) berada di dalam entalpi; C3A dan C4AF memakai kapasitas panas Hanein et al. (2020).







| Senyawa | Rumus | $\Delta_f H$ (kJ/mol) | Galat terbesar pada $H(T)$ |
|:---|:---|:---|:---|
| Calcium Carbonate (Limestone) | $\ce{CaCO3}$ | -1207.4 | 0.41 % hingga 1200 K |
| Magnesium Carbonate (Magnesite) | $\ce{MgCO3}$ | -1113.3 | 0.34 % hingga 1000 K |
| Calcium Magnesium Carbonate (Dolomite) | $\ce{CaMg(CO3)2}$ | -2324.5 | 0.22 % hingga 1100 K |
| Magnesium Oxide (Periclase) | $\ce{MgO}$ | -601.6 | 0.77 % hingga 1800 K |
| Tricalcium Silicate (Alite) | $\ce{Ca3SiO5}$ | -2933.1 | 0.53 % hingga 1800 K |
| Dicalcium Silicate (Belite) | $\ce{Ca2SiO4}$ | -2306.7 | 0.45 % hingga 1700 K |
| Dicalcium Ferrite | $\ce{Ca2Fe2O5}$ | -2138.3 | 1.00 % hingga 1700 K |
| Tricalcium Aluminate | $\ce{Ca3Al2O6}$ | -3587.8 | tepat (Hanein) |
| Tetracalcium Aluminoferrite | $\ce{Ca4Al2Fe2O10}$ | -5076.0 | tepat (Hanein) |
| Petroleum Coke | C, H, S, O, N | +10.31 | dari LHV |



Senyawa batu kapur terpisah dari *Calcium Carbonate (Calcite)* pada basis data elektrolit, yang memuat satu kapasitas panas konstan. Petroleum Coke adalah bagian kering bebas abu dari kokas green kelas kiln (Paula et al. 2010); entalpi pembentukannya memberikan LHV yang dipublikasikan sebesar 33974 kJ/kg sebagaimana diterima. Calcium Oxide, Silicon Dioxide (Quartz), dan Iron(III) Oxide (Hematite) memperoleh kapasitas panas yang disesuaikan dengan Robie dan Hemingway hingga 1800 K; di bawah 520 K, tempat kasus Bayer memakainya, entalpinya berubah kurang dari 0.5 %.

**Senyawa selalu padat dalam campuran:** sebelum rilis ini, senyawa yang ditandai selalu padat hanya masuk ke fasa padat ketika sendirian dalam aliran. Dalam campuran dengan gas, flash menempatkannya pada fasa cair dengan entalpi cair, sehingga aliran kalsit, C3S, dan nitrogen yang dipanaskan hingga 1000 K keluar 3 % terlalu rendah pada Peng-Robinson, 69 % terlalu rendah pada Hukum Raoult, dan 60 % terlalu tinggi pada NRTL. Flash kini memperlakukan setiap senyawa selalu padat yang dimuat aliran sebagai padatan paksa, dan aliran yang sama memanas dalam 0.01 % dari jumlah senyawanya pada ketiga paket. Sebanyak 162 sampel dan kasus Pustaka Kasus memberikan hasil yang identik sebelum dan sesudah perubahan.







| Reaksi atau besaran pada 25 °C | DWSIM | Acuan |
|:---|:---|:---|
| $\ce{CaCO3 -> CaO + CO2}$ | 178.80 kJ/mol | 3.2 GJ/t CaO (BREF) |
| $\ce{CaMg(CO3)2 -> CaO + MgO + 2 CO2}$ | 300.79 kJ/mol | 300.8 (Robie dan Hemingway) |
| $\ce{3 CaO + SiO2 -> C3S}$, $\ce{2 CaO + SiO2 -> C2S}$ | -117.13, -125.82 | -117.1, -125.8 |
| panas teoretis klinker CEMCAP, raw meal oksida | 1782 kJ/kg | 1650 hingga 1800 (ECRA) |
| sama dengan alumina dari kaolinit | 1859 kJ/kg |  |
| Petroleum Coke, LHV sebagaimana diterima | 33974 kJ/kg | 33974 (Paula et al.) |



