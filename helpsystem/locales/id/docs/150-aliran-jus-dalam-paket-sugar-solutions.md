# Aliran Jus dalam Paket Sugar Solutions

Jus jeruk tidak memerlukan paket sendiri. Paket Sugar Solutions mengenali senyawa jus menurut perannya:







| Peran | Senyawa | Perlakuan |
|:---|:---|:---|
| Asam sitrat | Citric acid (juice) | padatan terlarut, suku Margules dengan air |
| Nongula jus | Orange Juice Non-Sugars | padatan terlarut, suku Margules dengan air |
| Padatan tak larut | Orange Pulp Solids | selalu padat, di luar model cairan |
| Aroma | metanol, asetaldehida, ester, aldehida, linalool, dan terpena, jika senyawa memiliki tekanan uap | zat terlarut Henry dalam air jus |



Air, gula, dan etanol mempertahankan perannya, dan etanol mempertahankan NRTL-nya dengan air, sehingga kasus tebu dan jagung tidak berubah. Asam sitrat dan nongula dihitung dalam Brix.

**Asam sitrat:** satu konstanta Margules dengan air, $g/RT = x_w x_c A (x_w + x_c)$ dengan $A = -3.9624$, dicocokkan dengan aktivitas air pada 28 titik beku Apelblat dan Manzurola \[5\] dari 0.05 sampai 4.5 mol/kg. Aktivitas air menyimpang 0.0013 rata-rata dan 0.0034 paling besar.

**Nongula jus:** jus ditulis dengan gula dan asam dari konsentrat Florida Valencia Chen dkk. \[6\] sebagai 94 % padatan terlarutnya dan 6 % nongula. Konstantanya, $A = -0.5587$, dicocokkan dengan kenaikan titik didih jus jeruk Moresi dan Spinosi \[7\] dari 40 sampai 65 Brix:







| Brix |  Paket  | Moresi dan Spinosi \[7\] | Kurva beku Chen \[6\] |
|:----:|:-------:|:------------------------:|:---------------------:|
|  12  | 0.27 °C |         0.37 °C          |        0.30 °C        |
|  40  | 1.51 °C |         1.79 °C          |        1.56 °C        |
|  60  | 4.01 °C |         4.07 °C          |        3.68 °C        |
|  65  | 5.21 °C |         4.90 °C          |        4.61 °C        |



**Senyawa aroma:** senyawa aroma dan pelarut berair $S$ (air dan setiap padatan terlarut) membentuk satu suku energi Gibbs ekses,


\[
\frac{G^E}{RT} = \sum_a A_a(T)\, x_a x_S,\qquad
A_a(T) = \ln H_{px,a}(T) - \ln p^*_a(T),
\]


dengan $H_{px}$ konstanta Henry pada basis fraksi mol dan $p^*$ tekanan uap senyawa. Pada pengenceran tak hingga dalam air, tekanan parsial senyawa adalah $x_a H_{px,a}$, apa pun tekanan uapnya sendiri. Dalam fasa minyak ($x_S$ mendekati nol), senyawa aroma bercampur secara ideal dan menolak air, sehingga d-limonena dan air terpisah menjadi dua cairan. Konstanta Henry metanol, etil asetat, dan etil butirat adalah hasil pencocokan dengan koefisien aktivitas pengenceran tak hingga terukur \[8, 9\]; yang lainnya mengikuti van ’t Hoff dari nilai rekomendasi Sander \[10\].

Di atas 330 K, konstanta Henry mengekstrapolasi kemiringannya pada 298 K, yang melebih-lebihkan kemudahan menguap alkohol pada efek pertama evaporator sebesar 27 sampai 51 %. Blok menyatakannya dalam catatannya.

Jika suatu aliran membawa senyawa jus jeruk, paket menulis properti aliran *Orange: ...* setelah setiap perhitungan (Brix serum, keasaman, rasio Brix/asam, padatan tak larut, minyak yang dapat diperoleh, etanol, dan laju alir padatan terlarut), sehingga adjust, spesifikasi, dan spreadsheet dapat membacanya.

