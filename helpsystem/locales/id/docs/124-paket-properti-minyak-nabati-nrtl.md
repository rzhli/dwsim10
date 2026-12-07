# Paket Properti Minyak Nabati (NRTL)

#### Model {#model-4-.unnumbered}

Paket ini adalah NRTL dengan uap ideal. Paket membawa tiga pasangan yang dicocokkan:







| Pasangan | Data | Bentuk | Pencocokan |
|:---|:---|:---|:---|
| n-heksana dan trigliserida | 24 titik gelembung heksana dan minyak biji kapas \[8\] | atermal, $\alpha$ = 0.10 | rata-rata 3.7 K |
| n-heksana dan air | kelarutan timbal balik IUPAC-NIST SDS-81 \[9\] | $A + BT + CT^{2}$, $\alpha$ = 0.2 | dalam 16 % |
| air dan lipid | air dalam minyak kedelai pada 25 °C \[10\] | $A + BT + CT^{2}$, $\alpha$ = 0.2 | dalam 5 % |



Trigliserida, asam lemak bebas, dan komponen minor bercampur secara ideal satu sama lain, sehingga zat mudah menguap pada deodorizer mengikuti hukum Raoult. Pasangan yang tidak ditetapkan paket mengambil basis data NRTL DWSIM atau estimasi UNIFAC-nya. Pasangan heksana dan minyak bersifat atermal, karena data titik gelembung bergerak melalui temperatur dan komposisi sekaligus dan tidak dapat memisahkan pengaruhnya. $\alpha$-nya yang bernilai 0.10 adalah nilai terkecil yang membuat air yang terlarut dalam miscella turun dari nilai minyak ke nilai heksana ketika heksana ditambahkan. $\alpha$ yang lebih kecil mencocokkan titik gelembung dengan lebih baik, tetapi membuat minyak mengambil air tanpa batas pada beberapa persen heksana.

#### Properti Minyak {#properti-minyak-.unnumbered}

- **Densitas, kapasitas panas, dan viskositas:** data minyak kedelai Garcia Rojas dkk. \[11\], dari 293 sampai 433 K. Viskositas mengambil fit Vogel dari titik-titiknya.

- **Kalor penguapan trigliserida:** kemiringan kurva tekanan uap ChemSep, karena ChemSep tidak memberikannya dan estimasi DWSIM memberikan setengah dari nilai terukur untuk tristearin pada 25 °C.

- **Viskositas miscella:** rata-rata massa $\ln\mu$ ditambah suku Grunberg-Nissan yang dicocokkan dengan tabel miscella Othmer dan Agarwal \[12\].

#### Flash {#flash-.unnumbered}

Campuran heksana, air, dan minyak membentuk uap, fasa minyak, dan fasa air pada sebagian besar pabrik penggilingan, dan padatan bungkil berada di samping mereka. Paket memiliki flash sendiri untuk campuran tersebut:

1.  Padatan bungkil dan bahan kimia pemurnian keluar sebagai fasa padat murni.

2.  Fluida melalui substitusi berurutan tiga fasa dari beberapa titik awal, termasuk jawaban flash tiga fasa dan air tak bercampur DWSIM.

3.  Di antara jawaban yang menutup neraca, flash mempertahankan yang setiap senyawanya memiliki fugasitas yang sama pada setiap fasa dan yang lulus uji stabilitas untuk fasa yang tidak dimilikinya. Jawaban dengan energi Gibbs terendah menang.

Flash PH dan PS menjalankan loop bersarang DWSIM di sekitar flash PT ini.

#### Apa yang Diharapkan {#apa-yang-diharapkan-5-.unnumbered}







| Pemeriksaan | Paket | Acuan |
|:---|:--:|:--:|
| Titik gelembung heksana dan minyak pada 310 mm Hg | rata-rata 3.7 K, terbesar 10.2 K | Câmara dkk. \[8\] |
| Heteroazeotrop heksana dan air pada 1 atm | 61.5 °C, 5.3 wt % air | 61.6 °C, sekitar 5 % \[6\] |
| Air dalam heksana pada 25, 60, dan 100 °C | dalam 2 % | SDS-81 \[9\] |
| Densitas, kapasitas panas, viskositas minyak kedelai | dalam 0.2, 1.6, dan 2.6 % | Garcia Rojas dkk. \[11\] |
| Densitas dan viskositas miscella | dalam 2.1 dan 14 % | Othmer dan Agarwal \[12\] |
| Kalor penguapan tristearin, 298 dan 539 K | dalam 3.4 % | Verevkin dan Nagrimanov \[13\] |



