# Senyawa

Pabrik mengambil glukosa dan maltosa dari FoodProp, air, etanol, $\ce{CO2}$, gliserol, dan asam asetat dari ChemSep, asam L-laktat dari FoodProp, serat sebagai senyawa tambahan *Cellulose* dan *Xylan*, ragi sebagai *Biomass_Yeast*, dan minyak jagung sebagai trilinolein dan triolein. Senyawa yang tidak dimiliki basis data berada dalam folder senyawa tambahan, dengan tag *Corn*:







| Senyawa | Rumus | Jenis | Entalpi pembentukan |
|:---|:---|:---|:---|
| Corn Starch | $\ce{C6H10O5}$ (satuan anhidroglukosa) | padat | dijangkarkan pada glukosa \[1\] |
| Corn Protein | per 100 g, 16.0 % N | padat | pembakaran gluten \[2\] |
| Corn Ash | $\ce{K2O}$ | padat | NBS 1982 |
| Corn Dextrins (DP10) | $\ce{C60H102O51}$ | terlarut | dijangkarkan pada glukosa \[1\] |
| Maltotriose (DP3) | $\ce{C18H32O16}$ | terlarut | dijangkarkan pada glukosa \[1\] |
| Succinic acid | $\ce{C4H6O4}$ | terlarut | NIST WebBook |



- **Entalpi karbohidrat:** entalpi pembentukan pati, dekstrin, dan maltotriosa dijangkarkan pada glukosa kristalin ($-$<!-- -->1271.1 kJ/mol) dan pada kalor hidrolisis kalorimetrik Goldberg dan Tewari \[1\], $-$<!-- -->4.31 kJ/mol per ikatan glikosidik. Jika entalpi pati berasal dari kalor pembakarannya, hidrolisis akan melepaskan $-$<!-- -->43.8 kJ/mol, sepuluh kali kalor terukur. Pati yang dijangkarkan tetap terbakar dengan 17.33 kJ/g, 1.4 % di bawah nilai Domalski \[2\].

- **Gula basis data:** glukosa dan maltosa dari basis data membawa entalpi pembentukan yang bukan milik padatannya ($-$<!-- -->1035.0 kJ/mol untuk glukosa), sehingga blok jagung menghitung kalor reaksinya dari nilai yang dijangkarkan pada 25 °C dan perluasan reaksi.

- **Dekstrin:** dekstrin gabungan adalah rantai linear 10 satuan glukosa dengan DE 10.99. Dengan 1 % glukosa, 4 % maltosa, dan 6 % maltotriosa, dekstrin memberikan liquefact dengan DE 15.

- **Maltotriosa:** catatan FoodProp bernama Maltotriose adalah maltotriosa yang dipermetilasi ($\ce{C29H54O16}$), sehingga senyawa jagung mengambil namanya sendiri, Maltotriose (DP3).

- **Padatan** (*Solids*): pati, protein, dan abu mengambil kapasitas panas dan densitas komponen karbohidrat, protein, dan abu dari Choi dan Okos \[3\]. Pati alami dan tergelatinisasi tidak dibedakan, karena sumber terbuka tidak memberikan kalor gelatinisasi.

