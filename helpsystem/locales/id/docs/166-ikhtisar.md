# Ikhtisar

Perangkat pupuk memodelkan tiga proses besar nitrogen dan fosfat: urea pada loop stripping CO<sub>2</sub>, asam fosfat proses basah pada proses dihidrat, dan amonium nitrat dari neutralizer hingga prill. Perangkat ini merupakan bagian dari edisi Patreon, untuk anggota Premium, pada antarmuka Klasik dan antarmuka Lintas Platform:

- empat paket properti pada ekstensi elektrolit Plus: **Urea (Synthesis Loop)**, **Urea (Recirculation and Finishing)**, **Phosphoric Acid (H3PO4-H2O)**, dan **Ammonium Nitrate (NH4NO3-H2O)**;

- enam operasi unit: **Reaktor Urea** (*Urea Reactor*), **Stripper Urea** (*Urea Stripper*), **Menara Prilling** (*Prill Tower*), **Digester Asam Fosfat** (*Phosphoric Acid Digester*), **Filter Fosfogipsum** (*Phosphogypsum Filter*), dan **Netralisator AN** (*AN Neutralizer*);

- kasus *Urea CO2 stripping plant* dan *Phosphoric acid dihydrate plant* pada Pustaka Kasus (*Case Library*), serta tutorial lanjutan tentang pabrik amonium nitrat.

Blok-blok tersebut berada di bawah *Kimia dan Polimer* (*Chemicals and Polymers*) pada palet. Kondensor karbamat, scrubber, evaporator, bejana flash, dan konsentrator memakai blok Pendingin, Pemanas, Flash, dan Reaktor Konversi (*Conversion Reactor*) milik DWSIM dengan paket baru, sehingga tidak memerlukan blok tersendiri.

#### Senyawa

Delapan senyawa dengan tag *Fertilizers* tersedia pada folder senyawa tambahan. Setiap nilai di dalamnya berasal dari NBS 1982 atau NIST WebBook.







| Senyawa | Rumus | Jenis | Entalpi pembentukan (kJ/mol) |
|:---|:---|:---|:---|
| Fluorapatite | $\ce{Ca10(PO4)6F2}$ | padat | -13744 (kristal) |
| Hydroxyapatite | $\ce{Ca10(PO4)6(OH)2}$ | padat | -13477 (kristal) |
| Calcium Sulfate Hemihydrate | $\ce{CaSO4.0.5H2O}$ | padat | -1576.74 (alfa) |
| Orthophosphoric Acid | $\ce{H3PO4}$ | terlarut | -1266.9 (cair) |
| Fluorosilicic Acid | $\ce{H2SiF6}$ | terlarut | -2389.1 (berair) |
| Biuret | $\ce{C2H5N3O2}$ | lelehan | -437.0 (gas ideal) |
| Ammonium Nitrate (AN) | $\ce{NH4NO3}$ | lelehan | -181.17 (NH3 + HNO3 gas) |
| Silicon Tetrafluoride | $\ce{SiF4}$ | gas | -1614.94 (gas ideal) |



**Jenis:** Senyawa padat selalu berupa padatan dan mempertahankan entalpi pembentukan kristalnya. Senyawa terlarut tetap berada di fasa cair, dengan tekanan uap yang dapat diabaikan dan kapasitas panas gas ideal yang sama dengan kapasitas panas cairnya. Lelehan dibawa oleh paket urea atau paket amonium nitrat, yang membangun cairan dan kristal dari nilai kristal pada komentar di dalam berkas.

**Amonium nitrat:** Basis data elektrolit sudah memiliki garam Ammonium Nitrate untuk paket elektrolit, dan garam tersebut tidak diubah. Senyawa yang baru bersifat molekuler, sehingga satu paket dapat membawanya dari larutan hingga lelehan dan prill. Gas idealnya adalah gas terdisosiasi, karena amonium nitrat menguap sebagai NH<sub>3</sub> dan HNO<sub>3</sub>; dari kristal hingga gas tersebut dibutuhkan 184.39 kJ/mol, yaitu nilai NBS.

**Entalpi pembentukan pada basis data:** DWSIM menyimpan -245.62 kJ/mol untuk urea (NIST: -237.61), -272.60 untuk HF (NBS: -271.1), dan -801.14 untuk asam sulfat (JANAF: -735.13). Setiap paket baru menghitung entalpi sebenarnya dari suatu fasa berdasarkan data acuannya sendiri, lalu mengurangkan entalpi pembentukan yang disimpan DWSIM untuk setiap senyawa. Dengan demikian, blok yang menambahkan panas reaksi dari entalpi pembentukan DWSIM memperoleh panas reaksi yang sebenarnya, berapa pun nilai yang disimpan basis data.

