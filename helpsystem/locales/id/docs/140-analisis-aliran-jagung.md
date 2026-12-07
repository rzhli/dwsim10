# Analisis Aliran Jagung

Utilitas ini berada pada menu Utilitas. Utilitas bekerja pada komposisi keseluruhan suatu aliran, sehingga aliran tidak perlu dihitung, dan melaporkan:

- **Komposisi, % aliran:** kelembapan, etanol, zat mudah menguap lainnya, padatan total (yang tersisa ketika sampel dikeringkan), padatan tersuspensi, padatan terlarut, minyak, pati, dan protein kasar.

- **Basis kering, % padatan total:** pati, protein kasar, minyak, serat, abu, dan sel ragi. Protein kasar adalah nitrogen senyawa tidak mudah menguap dikali 6.25, seperti pada analisis Kjeldahl, sehingga menghitung protein jagung dan ragi.

- **Cairan pada 20 °C, sebagai sampel HPLC yang disentrifus:** densitas, etanol dalam g/L dan % volume, DP1 (glukosa), DP2 (maltosa), DP3, DP4+ (dekstrin), gliserol, serta asam laktat, asetat, dan suksinat, dalam g/L. Aliran dengan air dan etanol kurang dari setengah, seperti jagung atau DDG, tidak mendapatkan nilai-nilai ini.

- **Karbohidrat:** DE karbohidrat terlarut menurut rumus Murthy ($100 \times 180.16/M$ untuk setiap rantai, dibobot massa), profil DP1 sampai DP4+, pati dan gula sebagai glukosa, serta etanol teoretis pada 0.511 kg per kg glukosa.

Utilitas ini juga menulis aliran dari besaran laboratorium pabrik: kelembapan atau padatan total, etanol dan asam asetat, serta pati, protein, minyak, serat, abu, ragi, gula, dan produk samping sebagai % padatan total. Serat ditulis sebagai 42 % selulosa dan 58 % xilan, dan minyak sebagai 51 % trilinolein dan 49 % triolein. Sepuluh nilai awal berasal dari satu neraca massa jagung desain, sehingga saling sesuai: jagung (kelembapan 14 %; 72 % pati, 9.5 % protein, 4.0 % minyak, 11.0 % serat, 1.5 % abu, dan 2.0 % gula basis kering \[5, 6\]), mash, liquefact, beer, stillage utuh dan thin stillage, wet cake, sirup, DDG protein tinggi \[8\], dan DDGS \[7\]. Gantilah dengan data pabrik.

Seperti alat analisis aliran lainnya, utilitas ini menyalin tabel aliran yang dipilih, mengekspornya ke file CSV atau teks, dan mengekspor satu tabel dengan satu kolom untuk setiap aliran material.







| Pemeriksaan | Utilitas | Acuan |
|:---|:---|:---|
| Etanol teoretis jagung desain | L/t | L/t pada pabrik Brasil (94.1 %) |
| Nilai awal beer, etanol dalam cairan | % v/v | % pada 32 % padatan \[13\] |
| Nilai awal DDG protein tinggi, protein kasar dan minyak sebagaimana diumpankan | dan 11.09 % | Embrapa \[8\] |
| Densitas cairan thin stillage pada 20 °C | kg/m$^3$ | sampai 1030 kg/m$^3$ dengan padatan \[21\] |



