# Paket Properti Kraft Liquors

Paket ini dibangun di atas basis koefisien aktivitas DWSIM, seperti Sugar Solutions. Padatan terlarut dalam lindi digabung menurut kandungan padatan keringnya.

#### Peran Senyawa {#peran-senyawa-.unnumbered}

- **Air**.

- **Padatan terlarut:** garam dari basis data elektrolit, pseudosenyawa *Pulp* dan *Sugar*, dan senyawa apa pun yang mendidih di atas 800 K. Padatan ini tidak mengendap, sehingga tetap berada dalam lindi atau dalam smelt cair.

- **Padatan:** kayu, pulp, dan kapur, serta garam kalsium dari lumpur kapur. Semuanya adalah padatan paksa.

- **Senyawa mudah menguap:** semua yang lain (metanol, gas belerang tereduksi, udara, dan gas buang), dengan NRTL di antara mereka sendiri dan dengan air.

#### Aktivitas Air dan Kenaikan Titik Didih {#aktivitas-air-dan-kenaikan-titik-didih-.unnumbered}

Kandungan padatan kering $S$ adalah massa padatan terlarut dibagi air dan padatan terlarut dalam cairan. Aktivitas air adalah aktivitas yang menempatkan titik didih normal lindi pada kenaikan titik didih atmosferik dari korelasi, dan bergeser ke temperatur lain dengan entalpi ekses parsial air (Gibbs-Helmholtz):



\[
\ln a_{w}(T)=\ln\frac{101325}{P^{sat}_{w}(T_{b})}+\frac{\bar{h}^{E}_{w}}{R}\left(\frac{1}{T}-\frac{1}{T_{b}}\right),\qquad T_{b}=373.124+\Delta T_{b}(S)
\]


Tersedia dua korelasi kenaikan titik didih. **Eukaliptus** (*Eucalyptus*), yang bawaan, adalah korelasi Ferreira dkk. \[9\] untuk lindi E. globulus hingga 72 % padatan, dengan $X=S/(1-S)$:



\[
\Delta T_{b}=7.454\,X\quad(S<0.43),\qquad\Delta T_{b}=3.231+3.148\,X\quad(S\geq0.43)
\]


**Generic** adalah $\Delta T_{b}=BPR_{50}\cdot9.1\,S/(8.1-7.1\,S)$ \[10\], dengan $BPR_{50}=7.5$ K secara bawaan.

#### Entalpi dan Properti Lain {#entalpi-dan-properti-lain-.unnumbered}

- **Kapasitas panas dan entalpi:** bentuk laporan IR3 dari Fricke dkk. \[8\], dicocokkan dengan 32 entalpi pada Tabel 2 (10 sampai 80 % padatan, 45 sampai 120 °C, rms 0.52 kJ/kg), dengan $t$ dalam °C dan $x$ fraksi massa padatan:


\[
c_{p}=c_{p,w}(1-x)+(1.5420+0.009850\,t)\,x+(2.5611-0.047927\,t)(1-x)\,x^{2.5638}
\]


  Kalor pengenceran sampai pengenceran tak hingga pada 80 °C adalah $Q(x)=222.23\,x-84.29\,x^{2}+43.34\,x^{3}$ kJ/kg padatan, dan entalpi ekses lindi adalah $x\,(Q(x)-Q(1))$ pada 80 °C ditambah kapasitas panas ekses yang diintegrasikan dari 80 °C.

- **Densitas:** $\rho_{25}=997+649\,S$ (Frederick) hingga 60 % padatan, dan segmen kedua yang dicocokkan dengan Karlsson dkk. \[11\] di atasnya, dengan faktor temperatur Frederick.

- **Viskositas:** $\ln(\mu/\mu_{w})=(6.6359\,S-14.8325\,S^{2}+25.5113\,S^{3})\left(1+1.3625\,(373.15/T-1)\right)$, dicocokkan dengan Karlsson dkk. \[11\] dan Clay \[10\]. Viskositas lindi hitam sangat bervariasi dari pabrik ke pabrik, sehingga paket memiliki faktor viskositas untuk menyesuaikan dengan lindi yang terukur.

- **Konduktivitas termal dan tegangan permukaan:** Clay \[10\] dan Ferreira dkk.

Pengaturan paket (korelasi kenaikan titik didih, $BPR_{50}$, dan faktor viskositas) diubah pada jendela Analisis Aliran Pulp (*Pulp Stream Analysis*).

#### Apa yang Diharapkan {#apa-yang-diharapkan-2-.unnumbered}







| Besaran | Paket | Acuan |
|:---|:--:|:--:|
| Kenaikan titik didih pada 1 atm, 15 sampai 72 % padatan | dalam 0.02 K | \[9\] |
| Kenaikan titik didih, tabel generik | dalam 0.04 K | \[10\] |
| Densitas, 44 sampai 85 % padatan, 110 sampai 175 °C | dalam 1.4 % | \[11\] |
| Kapasitas panas pada 50 dan 65 % padatan, 104 °C | dalam 1.3 dan 3.2 % | IFRF |
| Kenaikan entalpi dari 80 sampai 100 °C, 20 sampai 80 % padatan | dalam 0.4 kJ/kg | \[8\] |



