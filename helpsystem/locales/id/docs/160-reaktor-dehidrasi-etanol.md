# Reaktor Dehidrasi Etanol

#### Reaksi dan Laju

Pada alumina asam, etanol terdehidrasi menjadi etilena secara langsung dan melalui dietil eter, dan sejumlah kecil asetaldehida, hidrogen, butena, etana, dan CO<sub>2</sub> terbentuk dalam prosesnya. Blok menggunakan sembilan laju hukum pangkat Ovchinnikova dkk. \[1\], yang dicocokkan dari 350 sampai 400 °C pada 1.03 sampai 1.07 bar pada katalis yang digerus:



\[
w_j = k_j \prod_i P_i^{n_{ij}}\,\beta_j,\qquad k_j = k_{0j}\exp\left(-\frac{E_j}{RT}\right)
\]


dengan tekanan parsial dalam atm dan $w_j$ dalam mol/(kg<sub>kat</sub> s).







|  | Reaksi | Laju | $k_{0j}$ | $E_j$ (kJ/mol) |
|:---|:---|:---|:---|:---|
| R1 | $\ce{C2H5OH <=> C2H4 + H2O}$ | $k_1 P_E$ | 1.412e10 | 141.5 |
| R2 | $\ce{2 C2H5OH <=> (C2H5)2O + H2O}$ | $k_2 P_E^2$ | 7.434e9 | 125.1 |
| R3 | $\ce{(C2H5)2O -> 2 C2H4 + H2O}$ | $k_3 P_D$ | 1.587e4 | 52.1 |
| R4 | $\ce{C2H5OH -> CH3CHO + H2}$ | $k_4 P_E$ | 2.069e7 | 119.7 |
| R5 | $\ce{2 C2H4 -> C4H8}$ | $k_5 P_{C2}^2$ | 0.9027 | 63.6 |
| R6 | $\ce{(C2H5)2O -> C4H8 + H2O}$ | $k_6 P_D$ | 9.041e5 | 95.2 |
| R7 | $\ce{CH3CHO + 3 H2O -> 2 CO2 + 5 H2}$ | $k_7 P_A P_W^3$ | 0.0195 | 1.0 |
| R8 | $\ce{C2H4 + H2 -> C2H6}$ | $k_8 P_{C2} P_H$ | 0.2254 | 1.0 |
| R9 | $\ce{C3H7OH -> C3H6 + H2O}$ | $k_9 P_P$ | 1.331e9 | 120.0 |



Faktor $\beta_j=(1+a_jP_P)/(1+b_jP_P)^2$, dengan $a_j$ dan $b_j$ berbentuk Arrhenius, menggambarkan bagaimana propanol dari fusel oil menghambat setiap laju \[1\]; nilainya 1 tanpa propanol. Propilena terbentuk dari 1-propanol dan dari isopropanol dengan konstanta yang sama. Isomer butena apa pun mewakili butena.

**Reversibilitas:** R1 dan R2 reversibel:


\[
w_1 = k_1\beta_1\left(P_E - \frac{P_{C2}P_W}{K_1}\right),\qquad
w_2 = k_2\beta_2\left(P_E^2 - \frac{P_DP_W}{K_2}\right)
\]


Konstanta kesetimbangan berasal dari entalpi pembentukan, entropi, dan kapasitas panas gas ideal NIST WebBook, dicocokkan dari 450 sampai 900 K dalam 0.0007 pada $\ln K$ (keadaan standar 1 bar):


\[
\ln K_1 = 5.627532 - \frac{5195.3581}{T} + 1.604540\ln T - 1.444183\times10^{-3}\,T
\]




\[
\ln K_2 = -17.876046 + \frac{3362.6183}{T} + 2.284726\ln T - 1.255468\times10^{-3}\,T
\]


$K_1$ adalah 2869 pada 450 °C, sehingga dehidrasi menjadi etilena berlangsung tuntas, sedangkan $K_2$ adalah 2.5 dan eter tetap mendekati kesetimbangannya.

**Air di atas rentang pencocokan:** R7 berorde tiga terhadap air, dan data hanya mencapai sekitar 0.6 atm air. Di atas tekanan itu, blok mempertahankan suku air pada nilainya pada 0.6 atm. Jika pangkat tiga diekstrapolasi, unggun yang diencerkan dengan 3 kg uap per kg etanol pada 8.6 bar akan mengubah sebagian besar etilenanya menjadi etana melalui R7 dan R8.

#### Faktor Efektivitas

Laju bersifat intrinsik, dan pelet komersial bekerja di bawah kendali difusi internal. Setiap reaktan $s$ mendapat satu faktor efektivitas dari modulus Thiele umum dengan konsumsi totalnya, dan semua reaksinya berbagi faktor itu, karena semuanya melihat konsentrasi terkuras yang sama di dalam pelet:


\[
\phi_s = L_c\sqrt{\frac{n_s+1}{2}\,\frac{\rho_p\sum_j(-\nu_{sj})w_j}{D_{e,s}\,C_s}},\qquad
\eta_s = \frac{\tanh\phi_s}{\phi_s}
\]


$L_c$ adalah volume pelet terhadap permukaannya (bola, silinder, atau cincin), $\rho_p$ densitas pelet, $C_s$ konsentrasi pada permukaan, dan $n_s$ orde terbobot laju. Difusivitas efektif menggabungkan difusivitas molekuler Fuller dalam campuran dan difusivitas Knudsen pada pori berdiameter $d_p$:


\[
D_{e,s} = \frac{\varepsilon_p}{\tau}\left(\frac{1}{D_{m,s}} + \frac{1}{D_{K,s}}\right)^{-1},\qquad
D_{K,s} = \frac{d_p}{3}\sqrt{\frac{8RT}{\pi M_s}}
\]


Faktor permeabilitas $\varepsilon_p/\tau$ adalah 0.2, seperti pada model butir \[1\]. Diameter pori bawaan 200 nm mereproduksi konversi yang dilaporkan \[1\] untuk reaktor multitubularnya, dan mewakili makropori di antara butir alumina berbentuk. Dengan satu faktor per reaksi dan bukan satu per reaktan, reaksi asetaldehida yang lambat berjalan dengan kecepatan penuh sementara difusi membatasi dehidrasi, dan produk samping keluar sepuluh kali terlalu tinggi.

**Aktivitas produk samping:** suatu faktor mengalikan R4 sampai R8. Nilainya 1 untuk kinetika intrinsik, dan 0.45 secara bawaan, yang mereproduksi selektivitas etilena 98.1 % dari rancangan multitubular \[1\]. Unggun adiabatik yang diencerkan dengan uap pada beberapa bar memerlukan sekitar 0.1, dicocokkan dengan contoh 13 dari US 4,232,179 \[5\]. Faktor aktivitas katalis mengalikan semua laju, untuk unggun yang berada lebih akhir dalam kampanyenya.

#### Unggun

Blok mengintegrasikan unggun pseudo-homogen satu dimensi sepanjang unggun dengan metode Dormand-Prince adaptif:


\[
\frac{dF_i}{dz} = \rho_bA\sum_j\nu_{ij}\eta_jw_j,\qquad
\frac{dT}{dz} = \frac{\rho_bA\sum_j(-\Delta H_j)\eta_jw_j + q}{\sum_iF_iC_{p,i}}
\]


Kalor reaksi berasal dari entalpi pembentukan dan kapasitas panas gas ideal paket properti. Penurunan tekanan mengikuti persamaan Ergun dengan diameter bola yang volume terhadap permukaannya sama. Pada ketiga mode, $q$ adalah sebagai berikut:

- **Unggun adiabatik:** $q=0$.

- **Unggun isotermal:** unggun tetap pada temperatur umpan, dan blok melaporkan bebannya.

- **Tabung berpemanas:** $q = N_t U\pi d_t(T_m-T)$, dengan koefisien dinding Li dan Finlayson (1977) pada sisi unggun ($h_wd_p/\lambda = 0.17Re^{0.79}$ untuk bola, $0.16Re^{0.93}$ untuk silinder dan cincin) secara seri dengan koefisien sisi shell.

Katalis berasal dari massanya, WHSV (kg etanol per kg katalis per jam) atau LHSV (m<sup>3</sup> etanol cair pada 20 °C per m<sup>3</sup> unggun per jam), dan diameter unggun memberikan tingginya. Unggun mengintegrasikan gas ideal, dan keluarannya ditulis dengan flash PH pada $H_{out}=H_{in}+Q-\sum_i\Delta F_i\Delta_fH_i$, sehingga neraca energi flowsheet dari paket menutup dengan tepat.

Hasilnya adalah konversi etanol, yield etilena, selektivitas pada basis C<sub>2</sub>, konversi propanol, temperatur keluaran, terendah, dan tertinggi, beban, koefisien dinding, massa katalis, volume dan ukuran unggun, WHSV dan LHSV, penurunan tekanan, faktor efektivitas R1 pada masukan dan keluaran, dan pendekatan terhadap kesetimbangan eter. Catatan memberi peringatan jika unggun berjalan di luar 350 sampai 400 °C.

#### Pemeriksaan







| Kasus | Blok | Acuan |
|:---|:---|:---|
| PFR laboratorium, 400 °C, 1.112 g: yield etilena | 89.6 % | 88.5 % \[1\] |
| Sama, 0.3 mol % alkohol C3: selektivitas etilena | 97.6 % | 97.6 % \[1\] |
| Reaktor multitubular, baris 1: konversi, yield | 99.06, 97.20 % | 99.0, 97.2 % \[1\] |
| Reaktor multitubular, baris 2: konversi, yield | 99.92, 97.87 % | 99.9, 98.0 % \[1\] |
| Tabung pilot: konversi, selektivitas | 99.9, 98.1 % | 98.9, 98.6 % \[3, 4\] |
| US 4,232,179 contoh 13: keluaran | 357 °C | 360 °C \[5\] |
| US 4,232,179 contoh 16, reaktor 2: keluaran | 352 °C | 360 °C \[5\] |
| Rangkaian empat unggun 200 kt/tahun: konversi, yield | 99.23, 98.26 % | 99.86, 98.49 % \[2\] |



Tabung pilot menggunakan alumina lain, yang bereaksi sepanjang seluruh panjangnya, sedangkan alumina \[1\] menyelesaikan reaksi pada 0.2 m pertama. Karena itu blok menempatkan titik dingin dengan benar (pada seperlima pertama tabung) tetapi membuatnya 28 K lebih dalam. Setiap kasus menutup neraca massa, karbon, dan energinya.

