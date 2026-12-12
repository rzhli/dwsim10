# Penetral Kaustik

Minyak dan lye masuk ke mixer retensi, dan separator cakram mengambil soapstock. Jika air pencuci terhubung, separator kedua mencuci minyak.

- **Reaksi** (*Reactions*): lye menetralkan asam fosfat terlebih dahulu dan kemudian asam lemak bebas, sampai FFA residu yang diberikan (0.03 %).

- **Minyak netral dalam soapstock:** blok mengambilnya dari kelebihan lye dengan tabel Logan \[18\], atau pengguna memberikan faktor pemurnian. Sebagian kelebihan lye (67 % secara bawaan) menyabunkan minyak netral menjadi sabun dan gliserol, yang memberikan faktor pemurnian nyata dari tabel yang sama.

- **Separator dan pencucian:** setelah separator minyak mempertahankan 10 ppm fosfor dan 250 ppm sabun, dan setelah pencucian 2 ppm dan 40 ppm. Minyak netral mempertahankan kelembapan 0.5 %.

- **Energi** (*Energy*): entalpi aliran DWSIM tidak menyertakan entalpi pembentukan, sehingga blok menambahkan kalor reaksi: $-$<!-- -->55.84 kJ/mol per asam lemak, $-$<!-- -->156.6 kJ/mol untuk $\ce{H3PO4}$, dan tiga netralisasi per trigliserida yang disabunkan.

Blok tidak mengubah aliran lye. Blok melaporkan kelebihan lye dan laju alir lye yang memberikan kelebihan target, sehingga pengguna dapat menetapkan lye atau menggunakan adjust. Blok juga melaporkan kekuatan lye dalam wt %, Baumé, dan normalitas, faktor pemurnian, kehilangan pemurnian, rendemen, sabun dan fosfor dalam minyak netral, soapstock, kalor reaksi, dan ukuran. Untuk minyak 2.5 % FFA dari Logan \[18\] pada kelebihan 5, 40, dan 80 %, faktor pemurnian nyatanya adalah 1.85, 1.61, dan 1.81, dibandingkan 1.86, 1.61, dan 1.81.

