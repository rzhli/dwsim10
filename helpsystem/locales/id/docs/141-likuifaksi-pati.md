# Likuifaksi Pati

Blok ini adalah jet cooker dan tangki likuifaksi dari pabrik dry-grind. Mash dan, jika berupa aliran flowsheet, uap jet cooker masuk; liquefact keluar pada temperatur likuifaksi dan tekanan masuk terendah, dan beban panas menutup neraca energi.

**Profil rantai:** alfa-amilase memotong pati secara acak, sehingga satuan glukosa berakhir dalam rantai $n$ satuan dengan distribusi paling mungkin, $w_n = n p^{n-1}(1-p)^2$ menurut massa. Blok menempatkan DP1, DP2, dan DP3 ke dalam glukosa, maltosa, dan maltotriosa, dan setiap rantai 4 satuan atau lebih ke dalam dekstrin, dan menyelesaikan $p$ sehingga keempat senyawa memiliki DE yang diminta. DE terendah yang dapat dibuatnya adalah 10.99, DE gumpalan dekstrin; jet cook saja memberikan sekitar DE 7.

**Kurva DE:** jika waktu tinggal dan dosis enzim diberikan, blok mengambil DE dari


\[
DE = DE_f - (DE_f - 7)\exp(-t/34.8\ \mathrm{min}),\qquad
DE_f = 15.65 + 3.70\ln(\mathrm{dose}/0.063),
\]


dengan dosis dalam KNU(S) per g padatan kering. Konstanta berasal dari titik jet cook dan 30 menit US 7,244,597 serta titik 90 menit US 8,216,817 pada tiga dosis \[10\], pada 80 sampai 85 °C.

**Neraca:** setiap rantai yang dibuat mengambil satu molekul air dari mash, dan hidrolisis melepaskan 4.31 kJ/mol per ikatan yang terpotong \[1\]. Uap jet adalah uap yang memanaskan mash dari temperaturnya ke temperatur jet cooker dan mengembun ke dalamnya (IAPWS-IF97).

#### Masukan {#masukan-4-.unnumbered}

- **Spesifikasi** (*Specification*): DE hidrolisat pati (15 secara bawaan), atau waktu tinggal dan dosis alfa-amilase pada kurva DE. Gula dan dekstrin dalam umpan tidak termasuk dalam DE hidrolisat.

- **Pati yang tidak terlikuifikasi**, % dari pati.

- **Temperatur likuifaksi** (85 °C), **temperatur jet cooker** (105 °C), **waktu tahan jet** (5 menit), dan **tekanan uap**.

#### Hasil {#hasil-23-.unnumbered}

Blok melaporkan DE umpan, hidrolisat, dan seluruh karbohidrat terlarut, profil DP1 sampai DP4+, panjang rantai rata-rata, pati yang diumpankan dan dilikuifikasi, air yang terserap, DE dari kurva dan waktu yang diperlukan kurva untuk DE yang diminta, padatan total masuk dan keluar, kalor hidrolisis, beban panas, uap jet, laju alir enzim, serta volume tangki dan tabung penahan.

Pada paten, kurva DE memberikan 15.00, 16.37, dan 17.37 setelah 90 menit dibandingkan 15.0, 16.3, dan 17.4 yang terukur pada tiga dosis. Pada DE 15, pemotongan acak memberikan 1.9, 3.2, 4.0, dan 90.9 % DP1, DP2, DP3, dan DP4+, dalam 2 poin dari profil HPLC. Panas dari 60 sampai 85 °C berada dalam 5.6 % dari $m\,c_p\,\Delta T$ dengan air dan padatan Choi-Okos.

