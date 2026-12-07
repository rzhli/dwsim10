# Senyawa

Minyak ditulis sebagai lima trigliserida sederhana dari basis data ChemSep (tripalmitin, tristearin, triolein, trilinolein, dan trilinolenin, yang terakhir dieja *Trilenollenin*) dan lima asam lemak bebas yang bersesuaian. Pelarutnya adalah n-heksana. Senyawa yang tidak dimiliki basis data berada dalam folder senyawa tambahan, dengan tag *Soybean*:







| Senyawa | Rumus | Sumber utama |
|:---|:---|:---|
| Soybean Protein | per 100 g, 16 % N | Domalski \[1\]; Choi dan Okos \[2\] |
| Soybean Soluble Sugars | $\ce{C12H22O11}$ | satuan sukrosa; Choi dan Okos \[2\] |
| Soybean Fibre | $\ce{C6H10O5}$ | satuan selulosa; Choi dan Okos \[2\] |
| Soybean Ash | $\ce{K2O}$ | mineral gabungan; Choi dan Okos \[2\] |
| Squalene | $\ce{C30H50}$ | tekanan uap Zafar dan Chickos \[3\] |
| alpha-Tocopherol, gamma-Tocopherol | $\ce{C29H50O2}$, $\ce{C28H48O2}$ | titik didih Damaceno dkk. \[4\] |
| beta-Sitosterol | $\ce{C29H50O}$ | tekanan uap dengan analogi (perlu diperiksa) |
| Linoleic and Linolenic acid (Wilson-Chickos) | $\ce{C18H32O2}$, $\ce{C18H30O2}$ | tekanan uap Wilson dan Chickos \[5\] |
| Soybean Phosphatides | campuran PC, PE, PI, dan PA | lesitin kedelai, AOCS \[6\] |
| Soybean Sodium Soaps | natrium linoleat |  |
| Caustic Soda, Phosphoric Acid, Sodium Phosphate | $\ce{NaOH}$, $\ce{H3PO4}$, $\ce{Na3PO4}$ | NBS 1982 \[7\] |
| Bleaching Earth | $\ce{Al2Si4O10(OH)2}$ | bentonit teraktivasi asam |



- **Padatan bungkil:** protein, gula terlarut, serat, dan abu mengambil polinomial kapasitas panas dan densitas Choi dan Okos \[2\]. Padatan ini selalu padat, dan tidak bereaksi di pabrik.

- **Asam lemak:** asam linoleat dan linolenat ChemSep memberikan 2.40 dan 2.26 kali tekanan uap Wilson dan Chickos \[5\] pada 250 °C, yang penting pada deodorizer. Kedua salinan Wilson-Chickos membawa kurva yang dikoreksi, dan setiap properti lainnya adalah properti ChemSep. Jika flowsheet memiliki kedua salinan, stream composer dan blok menggunakan yang dikoreksi.

- **Fosfatida:** satu ppm fosfor adalah 25.13 ppm Soybean Phosphatides, dibandingkan faktor sekitar 25 dari AOCS \[6\]. Fosfatida adalah lipid yang tidak mudah menguap.

- **Bahan kimia pemurnian:** sabun, soda kaustik, asam, fosfat, dan bleaching earth selalu padat, sehingga flash mengeluarkannya dari kesetimbangan fasa. Basis data elektrolit sudah memiliki *Sodium Hydroxide* dan *Trisodium Phosphate*, sehingga file-file ini mengambil nama lain.

- **Gliserol** (*Glycerol*) berasal dari ChemSep. Penetral dan pemucat memerlukannya ketika menyabunkan atau menghidrolisis minyak.

