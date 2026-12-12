# Operasi Logika

#### Recycle

Prinsip Kerja

Pada setiap iterasi k, blok Recycle membaca properti aliran masukan (yang datang dari hilir) dan membandingkannya dengan properti aliran keluaran (yang menuju hulu). Galat konvergensi didefinisikan sebagai:



\[
\varepsilon_{T}^{(k)}=T_{\mathrm{in}}^{(k)}-T_{\mathrm{out}}^{(k)}
\]




\[
\varepsilon_{P}^{(k)}=P_{\mathrm{in}}^{(k)}-P_{\mathrm{out}}^{(k)}
\]




\[
\varepsilon_{W}^{(k)}=\sum_{i=1}^{N_{c}}\left|\dot{m}_{i,\mathrm{in}}^{(k)}-\dot{m}_{i,\mathrm{out}}^{(k)}\right|
\]


dengan $T$ adalah temperatur, $P$ adalah tekanan, $m_{i}$ adalah laju alir massa komponen i, dan $N_{c}$ adalah jumlah komponen.

Konvergensi tercapai ketika semua galat berada di bawah toleransinya masing-masing secara bersamaan:



\[
\left|\varepsilon_{T}^{(k)}\right|\leq\delta_{T}\quad\wedge\quad\left|\varepsilon_{P}^{(k)}\right|\leq\delta_{P}\quad\wedge\quad\left|\varepsilon_{W}^{(k)}\right|\leq\delta_{W}
\]


##### Penghalusan (Mode Non-Lama)

Ketika Mode Lama (*Legacy Mode*) dinonaktifkan, blok Recycle menerapkan faktor penghalusan alfa untuk meredam osilasi:



\[
T_{\mathrm{out}}^{(k+1)}=\alpha\,T_{\mathrm{in}}^{(k)}+(1-\alpha)\,T_{\mathrm{in}}^{(k-1)}
\]




\[
P_{\mathrm{out}}^{(k+1)}=\alpha\,P_{\mathrm{in}}^{(k)}+(1-\alpha)\,P_{\mathrm{in}}^{(k-1)}
\]




\[
\dot{m}_{i,\mathrm{out}}^{(k+1)}=\alpha\,\dot{m}_{i,\mathrm{in}}^{(k)}+(1-\alpha)\,\dot{m}_{i,\mathrm{out}}^{(k)}
\]


dengan alfa berada dalam (0, 1\] (default alfa = 1.0, setara dengan substitusi langsung).

##### Parameter

| **Parameter**             | **Simbol**     | **Bawaan** | **Satuan** |
|:--------------------------|:---------------|:-----------|:-----------|
| Toleransi Suhu            | $\delta_{T}$ | 0.1        | K          |
| Toleransi Tekanan         | $\delta_{P}$ | 0.1        | Pa         |
| Toleransi Laju Alir Massa | $\delta_{W}$ | 0.01       | kg/s       |
| Iterasi Maksimum          | $N_{\max}$   | 50         | –          |
| Faktor Penghalusan        | $\alpha$     | 1.0        | –          |

Parameter Blok Recycle

| **Parameter**        | **Bawaan** | **Deskripsi**                            |
|:---------------------|:-----------|:-----------------------------------------|
| Frekuensi Akselerasi | 4          | Terapkan akselerasi setiap $n$ iterasi |
| Tunda Akselerasi     | 2          | Iterasi awal sebelum akselerasi dimulai  |
| $q_{\max}$         | 0          | Batas atas faktor $q$ Wegstein         |
| $q_{\min}$         | $-20$    | Batas bawah faktor $q$ Wegstein        |

Parameter Akselerasi Wegstein

| **Properti**           | **Deskripsi**                                   |
|:-----------------------|:------------------------------------------------|
| Galat Suhu             | $\left|\varepsilon_{T}\right|$ saat konvergen |
| Galat Tekanan          | $\left|\varepsilon_{P}\right|$ saat konvergen |
| Galat Laju Alir Massa  | $\left|\varepsilon_{W}\right|$ saat konvergen |
| Iterasi yang Dilakukan | Jumlah iterasi sampai konvergen                 |

Properti Keluaran Blok Recycle

#### Recycle Energi (*Energy Recycle*)

##### Ikhtisar {#ikhtisar-47}

Blok logika Recycle Energi (*Energy Recycle*) analog dengan blok Recycle tetapi beroperasi pada aliran energi dan bukan aliran material. Blok ini digunakan ketika aliran energi dari unit hilir harus diumpankan kembali ke unit hulu.

##### Prinsip Kerja

Blok membandingkan laju energi aliran energi masukan dan keluaran. Galat konvergensinya adalah:



\[
\varepsilon_{E}^{(k)}=\dot{E}_{\mathrm{in}}^{(k)}-\dot{E}_{\mathrm{out}}^{(k-1)}
\]


Konvergensi tercapai ketika:



\[
\left|\varepsilon_{E}^{(k)}\right|\leq\delta_{E}
\]


##### Akselerasi Wegstein

Metode akselerasi Wegstein tersedia dan diterapkan secara identik dengan kasus Recycle material, tetapi beroperasi pada variabel laju energi tunggal:



\[
s_{E}^{(k)}=\frac{\varepsilon_{E}^{(k)}-\varepsilon_{E}^{(k-1)}}{\dot{E}^{(k)}-\dot{E}^{(k-1)}}
\]




\[
q_{E}^{(k)}=\frac{s_{E}^{(k)}}{s_{E}^{(k)}-1}
\]




\[
\dot{E}_{\mathrm{out}}^{(k+1)}=\varepsilon_{E}^{(k)}\left(1-q_{E}^{(k)}\right)+\dot{E}^{(k)}\,q_{E}^{(k)}
\]


Kondisi pembatas yang sama pada $q_{E}$ serta parameter tunda/frekuensi berlaku seperti pada blok Recycle material.

##### Parameter

| **Parameter**    | **Simbol**     | **Bawaan** | **Satuan** |
|:-----------------|:---------------|:-----------|:-----------|
| Toleransi Energi | $\delta_{E}$ | 0.1        | kW         |
| Iterasi Maksimum | $N_{\max}$   | 100        | –          |

Parameter Blok Recycle Energi

#### Adjust

##### Ikhtisar {#ikhtisar-48}

Blok logika Adjust mengimplementasikan pengendali umpan balik yang memanipulasi variabel pada satu objek untuk menggerakkan variabel terkendali pada objek lain ke set point yang diinginkan. Secara konseptual blok ini setara dengan pengendali lingkar tunggal dan dapat digunakan, misalnya, untuk menyesuaikan beban pemanas sampai suatu aliran mencapai temperatur target.

Definisi

Blok Adjust melibatkan tiga objek:

| **Peran** | **Deskripsi** |
|:---|:---|
| Variabel yang Dimanipulasi (MV) | Variabel yang diubah oleh solver (misalnya beban panas) |
| Variabel yang Dikendalikan (CV) | Variabel yang digerakkan menuju target (misalnya temperatur keluaran) |
| Variabel Acuan (RV) | Opsional. Jika dirujuk, target menjadi $\mathrm{RV}+\Delta$ |

Peran Objek Blok Adjust

##### Tujuan

Solver berupaya memenuhi CV = Set Point, dengan set point didefinisikan sebagai:



\[
\mathrm{Set\;Point}=\begin{cases}
V_{\mathrm{adj}} & \text{if no reference object is used}\\
\mathrm{RV}+V_{\mathrm{adj}} & \text{if a reference object is used}
\end{cases}
\]


dan $V_{a}dj$ adalah nilai adjust yang ditentukan pengguna.

Parameter

| **Parameter** | **Bawaan** | **Deskripsi** |
|:---|:---|:---|
| Nilai Adjust ($V_{\mathrm{adj}}$) | 1.0 | Nilai target atau offset dari acuan |
| Ukuran Langkah | 0.1 | Langkah perturbasi untuk turunan numerik |
| Toleransi | 0.0001 | Toleransi konvergensi untuk $\left|\mathrm{CV}-\mathrm{Set\;Point}\right|$ |
| Iterasi Maksimum | 10 | Iterasi solver maksimum |
| Nilai Minimum | – | Batas bawah opsional untuk variabel yang dimanipulasi |
| Nilai Maksimum | – | Batas atas opsional untuk variabel yang dimanipulasi |

Parameter Blok Adjust

##### Mode Adjust Simultan (*Simultaneous Adjust*)

Ketika diaktifkan, beberapa blok Adjust diselesaikan secara simultan sebagai sistem persamaan dan bukan secara berurutan. Hal ini disarankan ketika variabel yang dimanipulasi dari blok Adjust yang berbeda saling berinteraksi (misalnya dua pengendali yang memengaruhi operasi unit yang sama).

#### Spesifikasi (Spec)

##### Ikhtisar {#ikhtisar-49}

Blok logika Spesifikasi (Spec) menetapkan hubungan aljabar antara variabel sumber dan variabel target menggunakan ekspresi matematis yang ditentukan pengguna. Berbeda dengan blok Adjust (yang beriterasi), blok Spec secara langsung menghitung dan menetapkan nilai variabel target dari ekspresi. Sebuah objek dapat menjadi sumber atau target beberapa blok Spec, misalnya satu aliran energi yang mengumpankan perkiraan listrik sekaligus perkiraan panas yang dipulihkan; setiap blok berjalan pada titik perhitungannya sendiri.

##### Evaluasi Ekspresi

Pengguna mendefinisikan ekspresi f(X, Y) dengan X adalah nilai saat ini variabel sumber (hanya baca) dan Y adalah nilai saat ini variabel target (sebelum penetapan). Variabel target kemudian diatur menjadi:



\[
Y_{\mathrm{new}}=f(X,Y)
\]


Ekspresi mendukung semua fungsi matematika standar dari System.Math, termasuk Abs, Sqrt, Log, Log10, Exp, Sin, Cos, Tan, Pow, Min, Max, dan lainnya.

##### Contoh Ekspresi {#contoh-ekspresi}

| **Ekspresi** | **Arti** |
|:---|:---|
| `X` | Target sama dengan sumber secara langsung |
| `X ``*`` 1.05` | Target 5% lebih tinggi daripada sumber |
| `X + 10` | Target adalah sumber ditambah 10 (dalam satuan tampilan) |
| `Sqrt(X ``*`` Y)` | Target adalah rata-rata geometris sumber dan target sebelumnya |
| `Max(X, 300)` | Target setidaknya 300 |

Contoh Ekspresi Spec

##### Pembatasan Nilai

Batas minimum dan maksimum opsional dapat ditentukan. Ketika batas aktif, nilai yang ditetapkan dibatasi:



\[
Y_{\mathrm{new}}=\begin{cases}
Y_{\min} & \text{if }f(X,Y)<Y_{\min}\\
Y_{\max} & \text{if }f(X,Y)>Y_{\max}\\
f(X,Y) & \text{otherwise}
\end{cases}
\]


##### Parameter

| **Parameter** | **Deskripsi** |
|:---|:---|
| Objek Sumber / Properti | Objek dan properti yang dibaca sebagai $X$ |
| Objek Target / Properti | Objek dan properti yang ditulis sebagai $Y$ |
| Ekspresi | Ekspresi matematis $f(X,Y)$ |
| Nilai Minimum ($Y_{\min}$) | Batas bawah opsional untuk target |
| Nilai Maksimum ($Y_{\max}$) | Batas atas opsional untuk target |

Parameter Blok Spec

#### Pembawa Informasi (Information Carrier)

##### Ikhtisar {#ikhtisar-50}

Blok logika Pembawa Informasi (Information Carrier) mentransfer nilai properti dari objek sumber ke hingga tiga objek target. Blok ini digunakan untuk menyebarkan informasi di seluruh flowsheet tanpa memerlukan sambungan aliran fisik, sehingga memungkinkan aliran data nonstandar antar-operasi unit.

##### Konfigurasi

| **Parameter**             | **Deskripsi**                                   |
|:--------------------------|:------------------------------------------------|
| Objek Sumber / Properti   | Objek dan properti yang dibaca                  |
| Objek Target 1 / Properti | Target pertama: objek dan properti yang ditulis |
| Objek Target 2 / Properti | Target kedua (opsional)                         |
| Objek Target 3 / Properti | Target ketiga (opsional)                        |

Konfigurasi Blok Pembawa Informasi

##### Perilaku

Pembawa Informasi membaca properti yang ditentukan dari objek sumber dan menuliskannya langsung ke properti yang bersesuaian pada setiap objek target yang dikonfigurasi. Tidak ada transformasi matematis yang diterapkan. Blok ini mendukung mode simulasi keadaan tunak maupun dinamis.

##### Ringkasan

| **Blok** | **Tipe Aliran** | **Tujuan** | **Dukungan Dinamis** |
|:---|:---|:---|:---|
| Recycle | Material | Mengonvergenkan lingkar recycle material | Ya |
| Recycle Energi | Energi | Mengonvergenkan lingkar recycle energi | Ya |
| Adjust | – | Kendali umpan balik (MV $\to$ CV) | Tidak |
| Spec | – | Penetapan variabel aljabar | Ya |
| Pembawa Informasi | – | Penyebaran properti ke beberapa target | Ya |

Ringkasan Blok Logika (*Logical Blocks*) DWSIM

