# Ikhtisar

Perangkat klor-alkali memodelkan pabrik klor-alkali membran: brine, sel elektrolisis, rangkaian klorin, hidrogen, dan kaustik, serta loop brine yang mengembalikan brine terdeplesi ke sel. Perangkat ini merupakan bagian dari edisi Patreon, untuk anggota Premium, pada antarmuka Klasik dan antarmuka Lintas Platform:

- paket properti **Chlor-Alkali (NaCl-NaOH-H2O)** pada ekstensi elektrolit Plus;

- operasi unit **Elektroliser Membran** (*Membrane Electrolyzer*);

- empat senyawa tambahan, dan koreksi tekanan kritis serta faktor asentrik klorin pada basis data senyawa;

- opsi baru pada **Rangkaian Evaporator** (*Evaporator Train*), yang mengambil titik didih dari paket properti sebagai pengganti korelasi black liquor;

- kasus *Membrane chlor-alkali plant* pada Pustaka Kasus (*Case Library*) dan tutorial lanjutan tentang ruang sel klor-alkali.

Elektroliser Membran berada di bawah *Kimia dan Polimer* (*Chemicals and Polymers*) pada palet. Saturator, pemurnian brine, deklorinator, penyelesaian sulfit, pendingin klorin, kompresor, dan pencair memakai blok Mixer, Pemanas, Pendingin, Reaktor Konversi (*Conversion Reactor*), Pemisah Padatan (*Solids Separator*), Katup, Separator, dan Kompresor milik DWSIM. Menara pengering adalah Menara Asam Kuat (*Strong Acid Tower*) pada perangkat asam sulfat, dan evaporator kaustik adalah Rangkaian Evaporator.

#### Senyawa

Empat senyawa dengan tag *Klor-Alkali* (*Chlor-Alkali*) tersedia pada folder senyawa tambahan. Entalpi pembentukannya berasal dari NBS 1982, yang dibaca pada gambar halaman tabel.







| Senyawa | Rumus | Jenis | Entalpi pembentukan (kJ/mol) |
|:---|:---|:---|:---|
| Hypochlorous Acid | $\ce{HClO}$ | terlarut | -120.9 (terlarut, tidak terdisosiasi) |
| Sodium Hypochlorite | $\ce{NaClO}$ | terlarut | -347.3 (terlarut, terionisasi) |
| Sodium Bisulfite | $\ce{NaHSO3}$ | terlarut | -866.34 (terlarut, terionisasi) |
| Magnesium Hydroxide (Brucite) | $\ce{Mg(OH)2}$ | padat | -924.54 (kristal) |



Senyawa terlarut tetap berada di fasa cair dan tidak menguap; senyawa padat selalu tetap padat. Kapasitas panas ketiga senyawa terlarut tidak terdapat pada tabel terbuka, sehingga berkasnya memuat nilai kasar, yang ditandai pada komentarnya.

Basis data senyawa menyimpan tekanan kritis 77.0 bar dan faktor asentrik 0.073 untuk klorin. Tabel IUPAC (Angus et al. 1984) memberikan 79.914 bar, dan faktor asentrik yang sesuai dengan tekanan tersebut dan tekanan uap Stull adalah 0.090. Setelah kedua nilai dikoreksi, Peng-Robinson memberikan tekanan uap klorin dalam selisih 0.9 % dari 240 hingga 380 K, sedangkan sebelumnya menyimpang -2.4 hingga +5.2 %. Diagram alir yang disimpan sebelum perubahan ini mempertahankan salinan datanya sendiri untuk klorin.

