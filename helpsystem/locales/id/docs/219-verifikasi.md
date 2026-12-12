# Verifikasi

Setiap fase pekerjaan memiliki skrip validasi pada sumber Patreon (`plus/DWSIM.Extensions.Wastewater/validation`). Hasil utamanya:







| Pemeriksaan | Hasil |
|:---|:---|
| BSM1 loop terbuka (Alex et al. 2008, Lampiran 4) | setiap keadaan pada lima tangki dan sepuluh lapisan dalam $2\times10^{-4}$ |
| ASM1 pada 10 dan 20 C, set BSM dan Henze | 225 pemeriksaan terhadap model Python independen |
| BSM2 seluruh pabrik, influen konstan | efluen dalam 0.3 % model Lund Matlab setelah 200 hari |
| Digester ADM1 BSM2 | 21 keadaan dalam digit yang dicetak, pH 7.264 (7.263) |
| Matriks dan pabrik ASM2d | matriks dalam $4\times10^{-4}$ terhadap STR 9; pabrik dalam 0.05 % dari solusi independen |
| UASB pada limbah domestik Brasil | di dalam rentang Saliba (2016), Souza (2010), Lobato, dan UFMG |
| API, DAF, koagulasi, netralisasi | contoh API 421, pita BREF, contoh US EPA 9-2 |
| Klorin dan UV | data Kesar dan Bhatti (2022) dalam 4 %, WSA 2008 |
| BSM1 dinamis, influen diurnal | amonia efluen dalam 0.001 mg N/L dari solusi akurat dengan langkah 15 menit |
| BSM1 cuaca kering dan hujan (Alex et al. 2008, loop terbuka) | rata-rata, EQ, produksi lumpur, dan persentil ke-95 dalam 0.5 % |
| BSM1 loop tertutup, Lampiran 5 dan berkas cuaca | keadaan tunak dalam 0.002 %; rata-rata dan indeks dalam 0.2 % dari model Python |
| Generator influen BSM | acuan Python hingga $1.3\times10^{-7}$; beban 609 hari dalam 0.2 % berkas Lund |
| ASM3, uji cincin BSM1 (Saagi 2014) | efluen dalam 0.0015 % |
| Model NDHA $\ce{N2O}$ | laju dan matriks terhadap acuan Python; neraca N dengan $\ce{N2}$ dan gas |
| Benchmark biofilm IWA BM1 | substrat bulk dan fluks dalam 3 % |
| MBR, parit oksidasi, SBR | model Python hingga $4\times10^{-12}$ dan 0.03 %; rancangan membran buku teks tepat |
| Spesiasi, mineral, kimia digester | minteq.v4 terhadap acuan gaya PHREEQC; digester Flores-Alsina (2016) |
| Pemanfaatan biogas | CHP bsm2-python (248.9 kW$_{el}$), hasil Probiogas |
| Perancang Lumpur Aktif (*Activated Sludge Designer*) | contoh terselesaikan A 131, Metcalf dan Eddy, dan NBR 12209 dalam pembulatannya |
| Ketidakpastian dan estimasi | statistik terhadap numpy dan scipy; parameter BSM1 sintetis berhasil dipulihkan |



Melalui berkas cuaca badai BSM1, DWSIM dan model Python independen sesuai satu sama lain dalam 0.4 %, tetapi keduanya memberikan amonia efluen sekitar 6 % di bawah laporan BSM1 (5.36 dibandingkan 5.68 mg N/L) dan indeks kualitas efluen 2 % di bawahnya, sementara padatan, COD, dan nitrat sesuai dalam 1.6 %. Berkas tersebut memberikan indeks kualitas influen yang dipublikasikan, dan penyebabnya belum teridentifikasi.

Diagram alir regresi WaterTAP ASM2d berbeda dari model yang dipublikasikan pada lima keadaan (substrat terlarut, fosfat, PHA, dan alkalinitas), dan solusi independen sesuai dengan DWSIM pada keadaan tersebut; kode WaterTAP menuliskan koefisien alkalinitas dalam massa dan menghilangkan faktor 1.5 pada dua baris.

