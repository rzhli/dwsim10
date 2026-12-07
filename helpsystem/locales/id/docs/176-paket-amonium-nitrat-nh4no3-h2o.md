# Paket Amonium Nitrat (NH4NO3-H2O)

#### Cairan

Air dan Amonium Nitrat (*Ammonium Nitrate*, AN) membentuk satu cairan dari larutan encer hingga lelehan kering, dengan cairan murni sebagai acuan; di bawah titik lelehnya, lelehan berada dalam keadaan subdingin. NRTL molekuler meleset 5 hingga 10 % pada aktivitas air, karena larutan encer menurunkan aktivitas air seperti garam yang menghasilkan dua ion, sedangkan lelehan berperilaku sebagai cairan molekuler. Karena itu, paket melakukan spesiasi garam menjadi ion bebas dan pasangan ion,


\[
\ce{NH4+ + NO3- <=> NH4NO3}^{\circ},\qquad
K = \frac{x_{pair}}{x_+x_-} = \exp\left(K_A + \frac{K_B}{T}\right)
\]


dengan $K_A = 1.8867$ dan $K_B = -0.13247$ K. Untuk $n$ mol AN dalam $n_w$ mol air, fraksi terdisosiasi $\alpha$ diselesaikan oleh


\[
(K+1)\,n\,\alpha^2 + n_w\alpha - (n_w + n) = 0
\]


Ion bebas, pasangan, dan air bercampur secara ideal, dan lelehan murni dengan pasangannya sendiri adalah acuan AN, sehingga $\ln a_{AN} = 2\ln(x_{ion}/x_{ion}^0)$. Deret Redlich-Kister empat suku pada fraksi mol rumus menambahkan kelebihannya:


\[
\frac{g^E}{RT} = x_1x_2\sum_{k=0}^{3}\left(A_k + \frac{B_k}{T}\right)(x_1-x_2)^k
\]


Entalpi lebihnya tidak bergantung pada temperatur, sehingga kapasitas panas larutan adalah kapasitas ideal. NRTL dengan suku temperatur memberikan 4 J/(g K) pada larutan 60 hingga 90 % pada 150 °C, yang menjadi alasan kelebihan ini memiliki bentuk tersebut.

#### Kristal dan Lelehan

Kristalnya adalah kristal NBS 1982 ($-365.56$ kJ/mol, 151.08 J/(mol K), $c_p$ 139.3 J/(mol K)) dengan transisi Kiiski \[13\] saat pemanasan, masing-masing tersebar pada 1 K sehingga flash PH dapat berhenti di dalam sebuah transisi:







| Transisi     | T (°C) | Panas (J/mol) |
|:-------------|:-------|:--------------|
| IV ke III    | 32.3   | 1473          |
| III ke II    | 84.2   | 1241          |
| II ke I      | 125.2  | 4210          |
| I ke lelehan | 169.6  | 5899          |



Kapasitas panas lelehan, 146.7 J/(mol K), berasal dari penyesuaian. Cairan jenuh ketika $\ln a_{AN} = -(G_l - G_s)/RT$, dan flash kemudian mengkristalkan AN hingga cairan jenuh. Batu kapur dan senyawa padat lainnya tetap padat, sehingga campuran kalsium amonium nitrat mempertahankan pengisinya.

#### Uap

**Amonium nitrat:** NH<sub>4</sub>NO<sub>3</sub> meninggalkan cairan melalui disosiasinya, $\ce{NH4NO3(l) <=> NH3(g) + HNO3(g)}$, dengan $K$ dari gas NBS 1982 dan lelehan. Uap membawa pasangan tersebut sebagai senyawa AN. Amonia bebas pada cairan menurunkan tekanan HNO<sub>3</sub>, karena $p_{HNO3}(p_{HNO3} + p_{NH3}) = K a_{AN}$.

**Amonia:** NH<sub>3</sub> bebas mengikuti hukum Henry (Sander, 2015) ketika encer dan tekanan uapnya ketika murni, dengan


\[
\ln\gamma_{NH3} = \ln\frac{H}{P^{sat}}\,(1-x_{NH3})^2
\]


di antaranya, sehingga umpan amonia tetap berupa gas atau cairan seperti amonia murni. Dengan hukum Henry saja, umpan amonia gas pada neutralizer keluar sebagai cairan, dan loop US 4,645,656 berjalan 12 K lebih dingin.

**Asam nitrat:** HNO<sub>3</sub> tidak menguap pada paket ini. Asam ini mengencerkan cairan secara ideal dan membawa panas pengenceran NBS 1982 dari HNO<sub>3</sub> dalam $n$ H<sub>2</sub>O.

#### Regresi dan Pemeriksaan







| Data | Titik | Deviasi |
|:---|:---|:---|
| aktivitas air isopiestik pada 25 °C | 53 | rms 0.5 % |
| Campbell et al. (1956), 40, 60, 70, dan 80 % | 29 | dalam 1.8 % |
| Campbell et al. (1956), 90 % | 7 | 9 hingga 10 % terlalu rendah |
| Othmer dan Frohlich (1960) | 35 | rms 2.5 % |
| Keadaan didih US 4,645,656, 76.9 hingga 98 % | 4 | dalam 1.5 K |
| Kelarutan Linke (1965), 0 hingga 160 °C | 32 | dalam 0.7 % hingga 70 °C, 1.0 hingga 1.4 % terlalu larut dari 80 hingga 130 °C |
| Panas larutan NBS 1982, 3 hingga 20 H<sub>2</sub>O | 12 | dalam 0.42 kJ/mol |



Seri Campbell 90 % dan keadaan paten 94.1 % pada 121 °C tidak sesuai satu sama lain, dan penyesuaian mempertahankan keadaan paten, yang berasal dari pabrik.

- **Keadaan didih:** Neutralizer BREF pada 76 % dan 180 °C mendidih pada 4.22 bar (BREF 4 bar), dan 73.5 % pada 169.5 °C pada 3.55 bar (BREF 3.5 bar).

- **Panas reaksi:** NH<sub>3</sub>(g) dan HNO<sub>3</sub>(l) menjadi kristal memberikan -145.56 kJ/mol (NBS -145.35), dan dengan asam 54 % menjadi larutan -104.52 kJ/mol (US 4,645,656: sekitar 104 MJ/kmol).

- **Kristalisasi:** Temperatur kristalisasi adalah 117.7, 133.2, 157.2, dan 167.1 °C untuk AN 95, 97, 99, dan 99.8 %, dibandingkan 126, 141, 157, dan 168 °C dari Linke dan Kiiski.

- **Lelehan menjadi prill:** Dari lelehan 175 °C menjadi padatan 30 °C, AN melepaskan 408 kJ/kg (sekitar 420 kJ/kg diestimasi dari kapasitas panas padatan).

- **Disosiasi:** Lelehan murni menahan 99, 161, dan 402 Pa untuk masing-masing gas pada 170, 180, dan 200 °C. Di atas AN 97 % pada 160 °C uap membawa 1284 ppm (mol) AN, dan 0.1 % NH<sub>3</sub> bebas menurunkannya menjadi 9 ppm.

