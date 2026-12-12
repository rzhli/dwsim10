# Senyawa

Pabrik mengambil sukrosa, glukosa, dan fruktosa dari FoodProp, serta air, etanol, metanol, asetaldehida, etil asetat, heksanal, oktanal, dan dekanal dari ChemSep. Senyawa yang tidak dimiliki basis data berada dalam folder senyawa tambahan, dengan tag *Orange*:







| Senyawa | Rumus | Jenis | Tekanan uap |
|:---|:---|:---|:---|
| d-Limonene | $\ce{C10H16}$ | cair | Stejfa dkk. dan Clara dkk. \[1, 2\] |
| alpha-Pinene | $\ce{C10H16}$ | cair | Antoine NIST WebBook |
| Myrcene | $\ce{C10H16}$ | cair | Antoine NIST WebBook |
| Valencene | $\ce{C15H24}$ | cair | perlu diperiksa (titik didih Joback) |
| Linalool (aroma) | $\ce{C10H18O}$ | cair | Zaitsau dkk. dan Clara dkk. \[2, 3\] |
| Ethyl butyrate | $\ce{C6H12O2}$ | cair | Antoine NIST WebBook |
| Citric acid (juice) | $\ce{C6H8O7}$ | terlarut | tidak mudah menguap |
| Orange Juice Non-Sugars | per 100 g | terlarut | tidak mudah menguap |
| Orange Pulp Solids | $\ce{C6H10O5}$ | padat | tidak mudah menguap |



- **Cairan minyak dan aroma:** masing-masing adalah catatan ChemSep dari senyawa serupa (p-simena untuk terpena, 1-dekanol untuk linalool, n-butil asetat untuk etil butirat) dengan identitas, tekanan uap, konstanta kritis, kalor penguapan, densitas, dan entalpi pembentukan yang diganti. Tekanan uap adalah persamaan DIPPR 101 yang dicocokkan dengan data setiap sumber, dalam 3 % rms. FoodProp sudah memiliki Limonene, Linalool, dan Beta-myrcene tanpa konstanta tekanan uap, sehingga senyawa-senyawa ini mengambil nama lain.

- **Asam sitrat:** entalpi pembentukan padatannya ($-$<!-- -->1543.8 kJ/mol), kapasitas panasnya (226.51 J/(mol K) pada 300 K), dan densitasnya (1665 kg/m$^3$) berasal dari NIST WebBook dan CRC Handbook.

- **Nongula jus:** padatan terlarut yang bukan gula maupun asam sitrat, yaitu asam amino dan mineral, digabung per 100 g dalam proporsi protein dan abu jus jeruk mentah (USDA).

- **Padatan pulp:** dinding sel pulp, rag, dan kulit, sebagai satuan anhidroglukosa dengan properti serat Choi dan Okos \[4\]. Padatan ini selalu padat dan tidak dihitung dalam Brix.

