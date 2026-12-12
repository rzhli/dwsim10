# Menara Pencucian Kaustik

#### Model

Gas masuk di bawah tahap paling bawah dan kaustik di atas tahap paling atas. Pada setiap tahap $j$, CO<sub>2</sub> dari gas bergerak menuju tekanan CO<sub>2</sub> di atas cairan tahap tersebut menurut efisiensi Murphree $E$, pada rasio mol CO<sub>2</sub> terhadap gas inert:


\[
Y_j = Y_{j+1} + E\left(Y^*_j - Y_{j+1}\right)
\]


Yang tidak diketahui adalah karbon dalam cairan yang meninggalkan setiap tahap. Blok menjalankan beberapa substitusi teredam dan kemudian Newton dengan Jacobian beda hingga. Substitusi saja berosilasi setelah kaustik habis.

**Spesiasi:** $Y^*_j$ berasal dari spesiasi Na<sup>+</sup>, H<sup>+</sup>, OH<sup>-</sup>, $\ce{CO3^{2-}}$, $\ce{HCO3^-}$, dan CO<sub>2</sub> terlarut dalam air pada tahap tersebut. Neraca muatan


\[
m_{Na} + m_H = m_{OH} + m_{HCO3} + 2m_{CO3}
\]


diselesaikan terhadap $\log a_H$, bersama dengan neraca karbon dan kesetimbangan


\[
K_w = \frac{a_Ha_{OH}}{a_w},\quad K_1 = \frac{a_Ha_{HCO3}}{a_{CO2}a_w},\quad
K_2 = \frac{a_Ha_{CO3}}{a_{HCO3}},\quad K_H = \frac{m_{CO2}}{P_{CO2}}
\]


Konstanta kesetimbangan tersebut adalah ekspresi analitik dari basis data USGS PHREEQC (phreeqc.dat), yang untuk sistem karbonat berasal dari Plummer dan Busenberg \[6\]. Pada 25 °C konstanta tersebut memberikan $\log K_w=-14.00$, $\log K_1=-6.352$, $\log K_2=-10.329$, dan $\log K_H=-1.468$. Koefisien aktivitas ion dan aktivitas air diperoleh dari model Extended UNIQUAC pada paket elektrolit Plus, dengan parameter Thomsen \[7\] dari basis datanya. CO<sub>2</sub> terlarut memakai koefisien aktivitas sebesar 1.

**Aliran (*Streams*):** Aliran membawa senyawa semu Sodium Hydroxide, Sodium Carbonate, dan Sodium Bicarbonate, bersama CO<sub>2</sub> terlarut dan air; Peng-Robinson menjaga garam tetap berada di fasa cair. Jika senyawa Sodium Bicarbonate tidak ada, blok menuliskan setiap 2 mol bikarbonat sebagai 1 mol karbonat bersama CO<sub>2</sub> dan air. Gas yang telah dicuci keluar dalam keadaan jenuh dari tahap teratas. Senyawa gas lainnya tidak larut. Kedua keluaran meninggalkan blok pada satu temperatur yang diperoleh dari neraca energi dengan panas reaksi, dan tahap-tahapnya beroperasi pada temperatur tersebut.

**Hasil (*Results*):** Blok melaporkan CO<sub>2</sub> masuk dan keluar (ppm mol dan massa), NaOH yang diumpankan dan yang dikonsumsi, kelebihan NaOH terhadap 2 mol stoikiometri per mol CO<sub>2</sub>, NaOH bebas, karbonat, dan bikarbonat pada kaustik bekas, pH tahap atas dan bawah, CO<sub>2</sub> yang berada dalam kesetimbangan dengan tahap atas, panas reaksi, air yang terbawa gas, serta diameter menara (faktor kapasitas) dan tingginya.

#### Mengapa Menggunakan Blok

Paket Plus Extended UNIQUAC tidak dapat membawa gas dari pabrik etilena hijau melalui kolom absorpsi DWSIM karena dua alasan. Tabel Henry paket tersebut tidak memuat etilena, sehingga paket akan memperlakukan etilena sebagai spesies netral terlarut. Jika etilena didaftarkan, flash etilena mentah (99.8 % etilena, 30 kg/h air, 21.8 bar) tidak konvergen. Blok ini menjaga gas tetap pada paket diagram alir dan memakai model elektrolit hanya untuk cairan.

#### Pemeriksaan

- Keempat konstanta kesetimbangan sesuai dengan nilai log_k pada phreeqc.dat pada 25 °C dengan selisih dalam 0.006, dan $K_2$ sesuai dengan ekspresi \[6\] pada 10, 40, dan 80 °C.

- Larutan NaHCO<sub>3</sub> 0.01 mol/kg memiliki pH 8.25, dibandingkan dengan $(pK_1+pK_2)/2=8.34$.

- Menara kaustik Maia \[2\] (756 ppm CO<sub>2</sub> pada 21.8 bar, 5 tahap, 0.10 t/h NaOH) menghasilkan 1.84 ppm dibandingkan 2.05 ppm, dengan efisiensi tahap 70 % yang disesuaikan padanya. NaOH yang dipakai adalah 3 kali jumlah stoikiometri, dan sepertiganya bereaksi.

- Jika natrium lebih sedikit daripada CO<sub>2</sub>, kaustik habis terpakai menjadi bikarbonat dan CO<sub>2</sub> lolos (233 ppm mol).

- Neraca natrium, karbon, massa, dan energi tertutup pada setiap kasus.

