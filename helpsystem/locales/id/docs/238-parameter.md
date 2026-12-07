# Parameter

| Kelompok | Parameter |
|:---|:---|
| Tipe | bed (teraduk atau diam), pelarut |
| Pengering dan Batch | luas yang dipanaskan yang berkontak dengan bed, padatan kering per batch, waktu pemuatan dan pembongkaran |
| Operasi | temperatur dinding, tekanan chamber, pelarut target pada produk, batas temperatur produk |
| Bed | densitas curah dan konduktivitas termal bed kering, kapasitas panas padatan, diameter partikel |
| Pengadukan | kecepatan pengaduk, bilangan pencampuran (diberikan atau dari korelasi), diameter pengering |
| Kontak | koefisien kontak (nol agar dihitung), cakupan permukaan, koefisien akomodasi, konduktivitas termal dan kapasitas panas uap |

Bilangan pencampuran berkaitan dengan pengering dan penggeraknya. Bilangan ini dapat diberikan, ketika telah disesuaikan dengan kurva pengeringan peralatan, atau diambil dari hukum pangkat pada karya asli \[1\], yang mengkorelasikannya dengan bilangan Froude pengaduk:



\[
N_{mix}=C\,\mathrm{Fr}^{x}\qquad\mathrm{Fr}=\frac{\left(2\pi n\right)^{2}D}{2g}
\]


dengan $D$ adalah diameter cakram atau drum.

| Pengering            | $C$ | $x$ |
|:---------------------|:-----:|:-----:|
| Pengering cakram     |  25   | 0.20  |
| Pengering drum putar |  16   | 0.20  |
| Pengering paddle     |   9   | 0.05  |

Nilai yang ditemukan pada karya tersebut berkisar dari 2 hingga 25. Nilai konstan 7 menggambarkan kurva laju pengeringannya dalam sekitar 50 %, sehingga bilangan pencampuran lebih tidak penting daripada koefisien kontak dan kandungan pelarut. Nilai bawaan blok adalah nilai yang diberikan sebesar 10.

