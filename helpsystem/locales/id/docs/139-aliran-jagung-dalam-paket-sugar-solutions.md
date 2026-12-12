# Aliran Jagung dalam Paket Sugar Solutions

Mash jagung tidak memerlukan paket sendiri. Paket Sugar Solutions mengenali senyawa jagung menurut perannya:







| Peran | Senyawa | Perlakuan |
|:---|:---|:---|
| Maltosa, maltotriosa, dekstrin | Maltose, Maltotriose (DP3), Corn Dextrins (DP10) | padatan terlarut, suku Margules dengan air |
| Padatan tak larut | setiap senyawa yang ditandai sebagai padatan (pati, protein, abu, selulosa, xilan) dan sel ragi | selalu padat, di luar model cairan |



Glukosa, air, dan etanol mempertahankan perannya, dan gliserol serta asam organik tetap pada bagian NRTL. Oligosakarida dihitung sebagai padatan terlarut untuk densitas, kapasitas panas, viskositas, konduktivitas termal, dan tegangan permukaan larutan, seperti pengotor tebu, dan tidak pernah mengkristal.

**Aktivitas air:** ketika ditulis sebagai glukan dalam gugus S-UNIFAC, oligosakarida keluar terlalu ideal, dan rantai DP10 menempatkan aktivitas air di atas 1. Sehingga masing-masing mengambil suku Margules dengan air, $g/RT = x_w x_s (A_{21} x_w + A_{12} x_s)$, dengan satu konstanta $A_{12} = A_{21} = -4.4679$ yang dicocokkan dengan 25 titik maltosa dari Jamehbozorg dan Sadeghi \[4\] (298 sampai 308 K, hingga 1.8 mol/kg). Maltotriosa dan dekstrin mengambil 1.5 dan 5 kali konstanta maltosa, karena hidrasi rantai bertambah seiring panjangnya. Sumber terbuka tidak memberikan aktivitas air untuk keduanya, sehingga perlu diperiksa.

**Ragi:** senyawa biomassa ragi (nomor CAS yang diawali *BIO-*) adalah padatan tak larut, sehingga ragi pada wine atau beer tetap berada dalam fasa padat. Kasus tebu dari versi sebelumnya memberikan etanol yang sama dengan perubahan ini.







| Pemeriksaan | Paket | Acuan |
|:---|:---|:---|
| Aktivitas air maltosa, deviasi rata-rata dan terbesar | dan 0.0013 | Jamehbozorg dan Sadeghi \[4\] |
| Titik didih beer dengan 14 % etanol dan 4.3 % padatan terlarut | K di atas air dan etanol |  |
| Densitas larutan dekstrin 7 dan 26 % pada 25 °C | dalam 3 % | thin stillage dan sirup \[21\] |



Jika suatu aliran membawa senyawa jagung, paket menulis properti aliran *Corn: ...* setelah setiap perhitungan (padatan total dan tersuspensi, kelembapan, pati, protein kasar dan minyak basis kering, etanol dalam g/L dan % volume, glukosa, gliserol, dan dextrose equivalent), sehingga adjust, spesifikasi, dan spreadsheet dapat membacanya. Flowsheet tebu tidak mendapatkannya.

