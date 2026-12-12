# Reaktor

Model reaktor DWSIM menyelesaikan sistem reaksi kimia yang digabungkan dengan neraca material dan energi. Tersedia enam jenis reaktor, masing-masing sesuai untuk kelas reaksi dan kebutuhan pemodelan yang berbeda:

- Reaktor Tangki Berpengaduk Kontinu (CSTR)

- Reaktor Alir Sumbat (PFR)

- Reaktor Minimisasi Gibbs

- Reaktor Kesetimbangan (*Equilibrium Reactor*)

- Reaktor Konversi (*Conversion Reactor*)

- Bioreaktor

Untuk menjalankan simulasi reaktor, pengguna perlu menentukan reaksi kimia yang akan terjadi di dalam reaktor. Hal ini dilakukan melalui **Pengelola Reaksi** (*Reactions Manager*), yang dapat diakses melalui panel **Pengaturan Simulasi** (*Simulation Settings*) (Antarmuka Klasik, *Classic UI*) atau dari **Alat \> Manajer Reaksi** (*Tools \> Reaction Manager*) (Antarmuka Lintas Platform, *Cross-Platform UI*), yang juga merupakan tab **Reaksi** (*Reactions*) pada jendela Pengaturan Simulasi.

Reaksi dapat bertipe Kesetimbangan, Konversi, Kinetik, atau Katalitik Heterogen (*Heterogeneous Catalytic*). Satu atau lebih reaksi dikelompokkan ke dalam sebuah Set Reaksi (*Reaction Set*), yang kemudian ditetapkan ke blok reaktor. Reaktor hanya menyelesaikan reaksi yang terdapat dalam set reaksi yang ditetapkan padanya.

Reaksi kesetimbangan dicirikan oleh konstanta kesetimbangan $K$ . Konstanta kesetimbangan dapat diperoleh dari energi Gibbs standar reaksi, dari ekspresi buatan pengguna (misalnya polinomial dalam temperatur), atau sebagai nilai numerik tetap. Reaksi kesetimbangan digunakan pada reaktor Kesetimbangan dan Gibbs.

Reaksi konversi didefinisikan oleh konversi fraksional dari reaktan basis yang ditunjuk. Konversi dapat berupa nilai tetap atau fungsi temperatur sistem. Reaksi konversi digunakan secara eksklusif pada reaktor Konversi.

Reaksi kinetik didefinisikan oleh ekspresi laju (biasanya bentuk hukum pangkat atau Arrhenius). Reaksi ini didukung oleh reaktor CSTR dan PFR.

Reaksi Katalitik Heterogen di DWSIM harus mengikuti mekanisme Langmuir-Hinshelwood, yaitu senyawa bereaksi di atas permukaan katalis padat. Dalam model ini, laju reaksi merupakan fungsi jumlah katalis (yaitu mol/kg kat.s). Reaksi ini didukung oleh reaktor PFR dan CSTR.

#### Reaktor Kinetik

DWSIM menyediakan dua model reaktor kinetik untuk mensimulasikan sistem yang diatur oleh ekspresi laju reaksi: Reaktor Tangki Berpengaduk Kontinu (CSTR) dan Reaktor Alir Sumbat (PFR). Keduanya mendukung reaksi kinetik dan katalitik heterogen serta dapat beroperasi dalam beberapa mode termal.

##### Ikhtisar {#ikhtisar-21}

###### Tipe Reaksi yang Didukung {#tipe-reaksi-yang-didukung-.unnumbered}

CSTR dan PFR sama-sama mendukung tipe reaksi berikut:

- Reaksi kinetik: didefinisikan oleh konstanta laju maju dan balik serta ketergantungan konsentrasi hukum pangkat.

- Reaksi katalitik heterogen: didefinisikan oleh ekspresi laju Langmuir-Hinshelwood (bentuk pembilang/penyebut) dengan laju yang sebanding dengan massa katalis.

- Kinetika berbasis skrip: skrip IronPython buatan pengguna yang mengembalikan laju reaksi berdasarkan konsentrasi dan temperatur.

Reaksi kesetimbangan dan konversi tidak didukung oleh kedua model reaktor ini; reaksi tersebut ditangani oleh operasi unit reaktor Kesetimbangan, Gibbs, dan Konversi.

###### Ekspresi Laju Reaksi (*Reaction Rate*) {#ekspresi-laju-reaksi-reaction-rate-.unnumbered}

###### Reaksi Kinetik {#reaksi-kinetik-.unnumbered}

Untuk reaksi kinetik dengan komponen basis B, laju volumetrik bersih reaksi adalah



\[
r=k_{f}\prod_{i}\bigl(C_{i}\,\alpha_{i}\bigr)^{n_{f,i}}-k_{r}\prod_{i}\bigl(C_{i}\,\alpha_{i}\bigr)^{n_{r,i}}
\]


dengan $C_{i}$ adalah konsentrasi molar komponen $i$ dalam fasa reaksi (mol/m3), $alpha_{i}$ adalah faktor konversi satuan (lihat Basis Konsentrasi dan Faktor Konversi), $n_{f,i}$ dan $n_{r,i}$ adalah orde kinetik maju dan balik, dan $k_{f}$ , $k_{r}$ adalah konstanta laju maju dan balik.







Bentuk Arrhenius Jika opsi Arrhenius dipilih, konstanta laju dihitung sebagai





\[
k=A\exp\!\left(-\frac{E_{a}}{R\,T}\right)
\]


dengan $A$ adalah faktor pra-eksponensial, $E_{a}$ energi aktivasi (J/mol), $R$ = 8.314 J/(mol.K) konstanta gas universal, dan $T$ temperatur reaksi (K).







Ekspresi buatan pengguna Sebagai alternatif, $k_{f}$ atau $k_{r}$ dapat diberikan sebagai ekspresi analitik sembarang dari temperatur $T$ , yang dikompilasi dan dievaluasi saat dijalankan.

Batas temperatur Jika $T<T_{min}$ atau $T>T_{max}$ (batas yang ditentukan pengguna), kedua konstanta laju diatur menjadi nol, sehingga secara efektif menonaktifkan reaksi di luar rentang yang valid.



###### Reaksi Katalitik Heterogen (*Heterogeneous Catalytic*) {#reaksi-katalitik-heterogen-heterogeneous-catalytic-.unnumbered}

Untuk reaksi yang mengikuti mekanisme Langmuir–Hinshelwood, laju dinyatakan sebagai



\[
r=\frac{f_{\text{num}}(R_{1},R_{2},\ldots,P_{1},P_{2},\ldots,T)}{f_{\text{den}}(R_{1},R_{2},\ldots,P_{1},P_{2},\ldots,T)}
\]


dengan $R_{j}$ dan $P_{j}$ masing-masing menyatakan konsentrasi reaktan dan produk ke-j, dan $T$ adalah temperatur. Pembilang dan penyebut keduanya merupakan ekspresi analitik yang diberikan pengguna. Variabel $R_{1}$ , $R_{2}$ , ... dan $P_{1}$ , $P_{2}$ , ... ditetapkan sesuai urutan kemunculan komponen dalam definisi reaksi.

###### Laju Produksi Komponen {#laju-produksi-komponen-.unnumbered}

Setelah laju reaksi basis r ditentukan dan dikonversi ke satuan SI, laju produksi (atau konsumsi) molar setiap komponen i yang berpartisipasi dalam reaksi j adalah



\[
R_{i,j}=\begin{cases}
\dfrac{\nu_{i}}{|\nu_{B}|}\;r_{j}\;V_{r} & \text{(kinetic reaction)}\\[10pt]
\dfrac{\nu_{i}}{|\nu_{B}|}\;r_{j}\;W_{\text{cat}} & \text{(heterogeneous catalytic)}
\end{cases}
\]


dengan $\nu_{i}$ adalah koefisien stoikiometris komponen $i$ (negatif untuk reaktan, positif untuk produk), $\nu_{B}$ adalah koefisien stoikiometris komponen basis, $V_{r}$ adalah volume fasa reaksi (m³), dan $W_{cat}$ adalah massa katalis (kg).

###### Panas Reaksi (*Reaction Heat*) {#panas-reaksi-reaction-heat-.unnumbered}

Kalor yang dilepaskan atau diserap oleh setiap reaksi dihitung sebagai



\[
\dot{Q}_{\text{rxn},j}=\Delta H_{\text{rxn},j}\;\dot{\xi}_{j}\times10^{-3}
\]


dengan $\Delta H_{rxn,j}$ adalah panas reaksi yang diberikan pengguna (kJ/kmol) dan $\xi_{j}$ adalah ekstensi molar reaksi j (mol/s). Faktor $10^{-3}$ mengonversi dari basis kmol ke basis mol.

###### Basis Konsentrasi dan Faktor Konversi {#basis-konsentrasi-dan-faktor-konversi-.unnumbered}

Secara internal, konsentrasi selalu disimpan sebagai konsentrasi molar (mol/m³). Namun, pengguna dapat mendefinisikan ekspresi laju reaksi dalam basis yang berbeda. Faktor konversi $\alpha_{i}$ yang diterapkan pada komponen $i$ mengubah konsentrasi molar internal ke basis yang dipilih pengguna sesuai tabel berikut.



<a id="tab:convfactors"></a>



| **Basis** | **Uap** | **Cair** | **Campuran** |
|:---|:---|:---|:---|
| Konsentrasi molar | $1$ | $1$ | $1$ |
| Fraksi mol | $\dfrac{ZRT}{P}$ | $\dfrac{\bar{M}}{1000\,\rho}$ | $\dfrac{\bar{M}}{1000\,\rho}$ |
| Konsentrasi massa | $\dfrac{1000}{\bar{M}}$ | $\dfrac{1000}{\bar{M}}$ | $\dfrac{1000}{\bar{M}}$ |
| Fraksi massa | $\dfrac{ZRT}{P}\,\dfrac{1000}{\bar{M}}$ | $\dfrac{1000\,\rho}{\bar{M}}$ | $\dfrac{1000\,\rho}{\bar{M}}$ |
| Aktivitas | — | $\dfrac{\gamma_i \bar{M}}{1000\,\rho}$ | — |
| Fugasitas | $\gamma_i Z R T$ | $\dfrac{\gamma_i \bar{M}\,P}{1000\,\rho}$ | $\dfrac{\gamma_i \bar{M}\,P}{1000\,\rho}$ |
| Tekanan parsial | $ZRT$ | — | — |

Tabel 1: Faktor konversi konsentrasi $\alpha_i$ untuk basis reaksi yang berbeda. $Z$: faktor kompresibilitas; $\bar{M}$: berat molekul rata-rata fasa (kg kmol$^{-1}$); $\rho$: massa jenis fasa (kg m$^{-3}$); $\gamma_i$: koefisien aktivitas/fugasitas komponen $i$; $P$: tekanan (Pa).



###### Fasa Reaksi dan Volume Reaksi {#fasa-reaksi-dan-volume-reaksi-.unnumbered}

Setiap reaksi ditetapkan pada suatu fasa reaksi, yang menentukan volume tempat reaksi berlangsung dan sumber konsentrasi komponen.



<a id="tab:rxn_phases"></a>



| **Fasa** | **Volume Reaksi $V_r$** | **Sumber Konsentrasi** |
|:---|:---|:---|
| Cair | $\dfrac{Q_L}{Q_L + Q_S}\,V$ $\dfrac{Q_L}{Q}\,V$ | Molaritas fasa cair |
| Uap | $V_h$ $\dfrac{Q_V}{Q}\,V$ | Molaritas fasa uap |
| Campuran | $V + V_h$ | $C_i = \dot{n}_i / Q$ |
| Padat | $\dfrac{Q_S}{Q_L + Q_S}\,V$ $\dfrac{Q_S}{Q}\,V$ | $C_i = \dot{n}_{i,S} / Q_S$ |
| Uap–Padat | $\dfrac{Q_S}{Q_L + Q_S}\,V$ $\dfrac{Q_S}{Q}\,V$ | $C_i = (\dot{n}_{i,V} + \dot{n}_{i,S}) / (Q_V + Q_S)$ |
| Cair–Padat | $V$ | $C_i = (\dot{n}_{i,L} + \dot{n}_{i,S}) / (Q_L + Q_S)$ |

Tabel 2: Volume reaksi $V_r$ dan sumber konsentrasi untuk setiap fasa reaksi. $V$: volume cairan reaktor; $V_h$: volume ruang kepala (headspace); $Q_L, Q_V, Q_S, Q$: laju alir volumetrik cairan, uap, padatan, dan campuran total.



Dalam mode keluaran tunggal, volume reaksi adalah bagian fraksional dari total volume reaktor $V$ (menggunakan laju alir total $Q$ sebagai penyebut). Dalam mode dua keluaran, volume cairan $V$ dibagi antara cairan dan padatan menggunakan fraksi alirnya, dan reaksi fasa uap berlangsung di ruang kepala $V_{h}$ .

##### Reaktor Tangki Berpengaduk Kontinu (CSTR)

CSTR memodelkan reaktor tercampur sempurna, yaitu komposisi dan temperatur di dalam bejana seragam dan sama dengan kondisi keluaran. Di DWSIM, solusi keadaan tunak diperoleh dengan algoritma pseudo-transien yang mengintegrasikan neraca molar tak tunak maju dalam waktu sampai keadaan tunak tercapai.

###### Parameter Masukan (*Input Parameters*) {#parameter-masukan-input-parameters-1-.unnumbered}



<a id="tab:cstr_params"></a>



<table>
<caption>Tabel 3: Parameter masukan CSTR.</caption>
<thead>
<tr>
<th style="text-align: left;"><strong>Parameter</strong></th>
<th style="text-align: left;"><strong>Simbol</strong></th>
<th style="text-align: left;"><strong>Satuan</strong></th>
<th style="text-align: left;"><strong>Deskripsi</strong></th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;">Volume reaktor</td>
<td style="text-align: left;"><span class="math inline">\(V\)</span></td>
<td style="text-align: left;">m<span class="math inline">\(^3\)</span></td>
<td style="text-align: left;">Volume reaksi cair/padat aktif</td>
</tr>
<tr>
<td style="text-align: left;">Ruang kepala</td>
<td style="text-align: left;"><span class="math inline">\(V_h\)</span></td>
<td style="text-align: left;">m<span class="math inline">\(^3\)</span></td>
<td style="text-align: left;">Volume fasa uap (di atas level cairan)</td>
</tr>
<tr>
<td style="text-align: left;">Jumlah katalis</td>
<td style="text-align: left;"><span class="math inline">\(W_{\text{cat}}\)</span></td>
<td style="text-align: left;">kg</td>
<td style="text-align: left;">Massa katalis untuk reaksi katalitik heterogen</td>
</tr>
<tr>
<td style="text-align: left;">Penurunan tekanan</td>
<td style="text-align: left;"><span class="math inline">\(\Delta P\)</span></td>
<td style="text-align: left;">Pa</td>
<td style="text-align: left;">Penurunan tekanan yang ditentukan melintasi reaktor</td>
</tr>
<tr>
<td style="text-align: left;">Temperatur keluaran</td>
<td style="text-align: left;"><span class="math inline">\(T_{\text{out}}\)</span></td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">Temperatur keluaran yang ditentukan (hanya mode temperatur keluaran)</td>
</tr>
<tr>
<td style="text-align: left;">Toleransi konvergensi</td>
<td style="text-align: left;"><span class="math inline">\(\varepsilon\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Kriteria konvergensi komposisi (default <span class="math inline">\(10^{-5}\)</span>)</td>
</tr>
<tr>
<td style="text-align: left;">Iterasi maks. </td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Jumlah maksimum iterasi konvergensi (default 1000)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Hanya mode Pertukaran Panas (lihat Bagian <a href="#eq:cstr_hx" data-reference-type="ref" data-reference="eq:cstr_hx">[eq:cstr_hx]</a>)</em></td>
</tr>
<tr>
<td style="text-align: left;">HTC keseluruhan</td>
<td style="text-align: left;"><span class="math inline">\(U\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Koefisien perpindahan panas keseluruhan (default 500)</td>
</tr>
<tr>
<td style="text-align: left;">Luas pertukaran panas</td>
<td style="text-align: left;"><span class="math inline">\(A\)</span></td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span></td>
<td style="text-align: left;">Luas pertukaran panas yang ditentukan pengguna</td>
</tr>
<tr>
<td style="text-align: left;">Temperatur masuk pendingin</td>
<td style="text-align: left;"><span class="math inline">\(T_{c,\text{in}}\)</span></td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">Temperatur masuk pendingin</td>
</tr>
<tr>
<td style="text-align: left;">Laju alir massa pendingin</td>
<td style="text-align: left;"><span class="math inline">\(\dot{m}_c\)</span></td>
<td style="text-align: left;">kg s<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Laju alir massa pendingin (mode variabel-<span class="math inline">\(T_c\)</span>)</td>
</tr>
<tr>
<td style="text-align: left;">Kalor jenis pendingin</td>
<td style="text-align: left;"><span class="math inline">\(c_{p,c}\)</span></td>
<td style="text-align: left;">J kg<span class="math inline">\(^{-1}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Kalor jenis pendingin (default 4180, air)</td>
</tr>
<tr>
<td style="text-align: left;">Arah aliran pendingin</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Temperatur konstan, searah, atau berlawanan arah</td>
</tr>
<tr>
<td style="text-align: left;">Mode perhitungan luas</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Otomatis dari geometri (<span class="math inline">\(A=4V/D\)</span>) atau ditentukan pengguna</td>
</tr>
<tr>
<td style="text-align: left;">Gunakan aliran utilitas</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Baca properti pendingin dari aliran material utilitas yang terhubung</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Tahanan termal dinding (opsional)</em></td>
</tr>
<tr>
<td style="text-align: left;">Gunakan properti dinding</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Aktifkan perhitungan tahanan dinding untuk <span class="math inline">\(U\)</span></td>
</tr>
<tr>
<td style="text-align: left;">Material dinding</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Baja, Baja Karbon, Besi Tuang, Baja Tahan Karat, PVC, atau Tembaga</td>
</tr>
<tr>
<td style="text-align: left;">Tebal dinding</td>
<td style="text-align: left;"><span class="math inline">\(\delta_w\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Tebal dinding reaktor (default 0.005)</td>
</tr>
<tr>
<td style="text-align: left;">Koef. Perpindahan Panas Internal</td>
<td style="text-align: left;"><span class="math inline">\(h_i\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Koefisien perpindahan panas sisi proses (pengguna atau otomatis)</td>
</tr>
<tr>
<td style="text-align: left;">Koef. Perpindahan Panas Eksternal</td>
<td style="text-align: left;"><span class="math inline">\(h_o\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Koefisien perpindahan panas sisi pendingin (pengguna atau otomatis)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Perhitungan HTC otomatis (opsional, memerlukan properti dinding)</em></td>
</tr>
<tr>
<td style="text-align: left;">Diameter impeler</td>
<td style="text-align: left;"><span class="math inline">\(d_{imp}\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Diameter impeler untuk bejana berpengaduk <span class="math inline">\(h_i\)</span> (default 0.05)</td>
</tr>
<tr>
<td style="text-align: left;">Kecepatan impeler</td>
<td style="text-align: left;"><span class="math inline">\(N\)</span></td>
<td style="text-align: left;">RPM</td>
<td style="text-align: left;">Kecepatan putar impeler (default 100)</td>
</tr>
<tr>
<td style="text-align: left;">Tipe impeler</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Pilihan tipe impeler (Flat Blade, Rushton, Pitched Blade, Propeller, Anchor, Helical Ribbon); menentukan konstanta Nusselt <span class="math inline">\(C\)</span> secara otomatis</td>
</tr>
<tr>
<td style="text-align: left;">Diameter jaket</td>
<td style="text-align: left;"><span class="math inline">\(D_j\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Diameter luar jaket anular (default 0.15)</td>
</tr>
<tr>
<td style="text-align: left;">Massa jenis pendingin</td>
<td style="text-align: left;"><span class="math inline">\(\rho_c\)</span></td>
<td style="text-align: left;">kg m<span class="math inline">\(^{-3}\)</span></td>
<td style="text-align: left;">Massa jenis pendingin (default 998, atau dari aliran utilitas)</td>
</tr>
<tr>
<td style="text-align: left;">Viskositas pendingin</td>
<td style="text-align: left;"><span class="math inline">\(\mu_c\)</span></td>
<td style="text-align: left;">Pa s</td>
<td style="text-align: left;">Viskositas dinamis pendingin (default 0.001, atau dari aliran utilitas)</td>
</tr>
<tr>
<td style="text-align: left;">Konduktivitas termal pendingin</td>
<td style="text-align: left;"><span class="math inline">\(k_c\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-1}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Konduktivitas termal pendingin (default 0.6, atau dari aliran utilitas)</td>
</tr>
</tbody>
</table>



###### Persamaan Pengatur {#persamaan-pengatur-.unnumbered}

Pada keadaan tunak, neraca molar untuk setiap komponen i di dalam reaktor adalah



<a id="eq:cstr_balance"></a>

\[
\dot{n}_{i,\text{out}}=\dot{n}_{i,\text{in}}+\sum_{j}R_{i,j}\tag{1}
\]


dengan $n_{i,in}$ dan $n_{i,out}$ adalah laju alir molar masuk dan keluar, dan $R_{i,j}$ adalah laju produksi komponen $i$ dalam reaksi $j$ , yang diberikan oleh ekspresi laju reaksi atas volume reaksi.

###### Waktu Tinggal (*Residence Time*) {#waktu-tinggal-residence-time-.unnumbered}

Waktu tinggal cairan dan uap didefinisikan sebagai



<a id="eq:cstr_restime"></a>

\[
\tau_{L}=\frac{V}{Q_{L}+Q_{S}},\qquad\tau_{V}=\frac{V_{h}}{Q_{V}}\tag{2}
\]


Dalam mode keluaran tunggal (tanpa jalur keluar uap terpisah), $tau_{L}=tau_{V}=V/Q$ .

###### Mode Operasi dan Neraca Energi (*Energy Balance*) {#mode-operasi-dan-neraca-energi-energy-balance-.unnumbered}

###### Mode Isotermal {#mode-isotermal-.unnumbered}

Temperatur reaktor dijaga konstan pada temperatur masuk $T_{0}$ . Beban panas yang diperlukan adalah



<a id="eq:cstr_iso"></a>

\[
\dot{Q}=\sum_{i}\Delta H_{f,i}^{\circ}\,M_{i}\,\frac{\dot{n}_{i,\text{out}}-\dot{n}_{i,\text{in}}}{1000}+\dot{H}_{\text{out}}-\dot{H}_{\text{in}}\tag{3}
\]


dengan <span class="roman">$\Delta H_{f,i}^{\circ}$</span> adalah entalpi pembentukan standar pada 25 °C (kJ/kmol), $M_{i}$ adalah massa molar (kg/kmol), dan <span class="roman">$\mathring{H}$</span> menyatakan laju alir entalpi (kW).

###### Mode Adiabatik {#mode-adiabatik-.unnumbered}

Tidak ada kalor yang dipertukarkan dengan lingkungan (Q = 0). Temperatur keluaran ditentukan oleh flash entalpi–tekanan. Pada setiap iterasi lingkar konvergensi, entalpi produk dihitung dari



<a id="eq:cstr_adiabatic"></a>

\[
\dot{H}_{\text{out}}=\dot{H}_{\text{in}}-\dot{Q}_{\text{rxn}}\tag{4}
\]


dengan $\dot{Q}_{\text{rxn}}=\sum_{j}\dot{Q}_{\text{rxn},j}$ adalah total kalor yang dilepaskan oleh reaksi. Flash tekanan–entalpi kemudian dilakukan untuk memperoleh temperatur yang baru.

###### Mode Suhu Keluaran (*Outlet Temperature*) {#mode-suhu-keluaran-outlet-temperature-.unnumbered}

Temperatur keluaran $T_{out}$ ditentukan oleh pengguna. Beban panas dihitung dari Pers.  [3](#eq:cstr_iso) dengan entalpi keluaran dievaluasi pada $T_{out}$ .

###### Mode Pertukaran Panas (*Heat Exchange*) {#mode-pertukaran-panas-heat-exchange-.unnumbered}

Dalam mode ini, reaktor mempertukarkan kalor dengan fluida utilitas (jaket atau penukar panas eksternal). Laju perpindahan panas dihitung dari hukum pendinginan Newton:



<a id="eq:cstr_hx"></a>

\[
\dot{Q}=U\,A\,(T_{c}-T)\tag{5}
\]


dengan $U$ adalah koefisien perpindahan panas keseluruhan (W/m $^{2}$ /K), $A$ adalah luas pertukaran panas (m $^{2}$ ), $T_{c}$ adalah temperatur pendingin efektif, dan $T$ adalah temperatur reaktor (sama dengan temperatur keluaran, karena CSTR tercampur sempurna). Entalpi produk pada setiap iterasi menjadi



<a id="eq:cstr_hx_balance"></a>

\[
\dot{H}_{\text{out}}=\dot{H}_{\text{in}}-\dot{Q}_{\text{rxn}}+\frac{\dot{Q}}{1000}\tag{6}
\]


Tiga konfigurasi aliran pendingin didukung:

- **Suhu Konstan** (*Constant Temperature*): temperatur pendingin dijaga tetap pada $T_{c,in}$ (misalnya utilitas yang mendidih/mengembun atau laju alir pendingin yang sangat besar).

- **Searah** (*Co-current*) atau **Berlawanan Arah** (*Counter-current*): temperatur pendingin berubah ketika menyerap atau melepaskan kalor. Karena CSTR tercampur sempurna (temperatur seragam di sisi proses), konfigurasi searah dan berlawanan arah memberikan hasil yang sama. Temperatur pendingin efektif adalah rata-rata aritmetika:



<a id="eq:cstr_Tc_eff"></a>

\[
T_{c,\text{eff}}=\frac{T_{c,\text{in}}+T_{c,\text{out}}}{2},\qquad T_{c,\text{out}}=T_{c,\text{in}}+\frac{\dot{Q}}{\dot{m}_{c}\,c_{p,c}}\tag{7}
\]


dengan $\dot{m}_{c}$ adalah laju alir massa pendingin (kg/s) dan $c_{p,c}$ adalah kalor jenis pendingin (J/kg/K). Temperatur keluar pendingin $T_{c,out}$ dihitung secara iteratif bersama dengan temperatur reaktor.

Properti pendingin dapat ditentukan sebagai parameter sederhana (temperatur masuk, laju alir massa, kalor jenis) atau dibaca dari aliran material utilitas yang terhubung. Jika aliran utilitas digunakan, properti fasa aliran tersebut menentukan $c_{p,c}$ dan $\dot{m}_{c}$ , dan aliran utilitas keluaran diperbarui dengan temperatur keluar pendingin yang dihitung.

Ketika mode perhitungan luas diatur ke**Otomatis dari Geometri**, luas pertukaran panas dihitung dari luas permukaan lateral bejana silinder:



<a id="eq:cstr_hx_area"></a>

\[
A=\pi\,D\,H=\frac{4\,V}{D}\tag{8}
\]


dengan $D$ adalah diameter reaktor dan $V$ adalah volume reaktor. Sebagai alternatif, luas dapat ditentukan langsung oleh pengguna.

###### Tahanan Termal Dinding {#tahanan-termal-dinding-.unnumbered}

Ketika **Gunakan Properti Dinding** (*Use Wall Properties*) diaktifkan, koefisien perpindahan panas keseluruhan $U$ dihitung dari tahanan individual film internal, dinding reaktor, dan film eksternal:



<a id="eq:cstr_wall_resistance"></a>

\[
\frac{1}{U}=\frac{1}{h_{i}}+\frac{\delta_{w}}{k_{w}}+\frac{1}{h_{o}}\tag{9}
\]


dengan $h_{i}$ adalah koefisien perpindahan panas sisi proses (internal), $h_{o}$ adalah koefisien perpindahan panas sisi pendingin (eksternal), $\delta_{w}$ adalah tebal dinding, dan $k_{w}$ adalah konduktivitas termal dinding. Konduktivitas termal dinding bergantung pada temperatur dan ditentukan dari material dinding yang dipilih (menggunakan korelasi yang sama dengan operasi unit Pipa). Material yang didukung adalah Baja, Baja Karbon, Besi Tuang, Baja Tahan Karat, PVC, dan Tembaga Komersial.

###### Perhitungan HTC Otomatis {#perhitungan-htc-otomatis-.unnumbered}

Ketika properti dinding diaktifkan, DWSIM dapat secara opsional menghitung otomatis koefisien perpindahan panas internal dan eksternal dari properti fluida proses dan pendingin.

**Koef. Perpindahan Panas Internal (sisi proses)** (*Internal HTC*). Korelasi Nusselt bejana berpengaduk digunakan:



<a id="eq:cstr_stirred_htc"></a>

\[
\text{Nu}=C\,\text{Re}_{imp}^{2/3}\,\text{Pr}^{1/3},\qquad h_{i}=\frac{\text{Nu}\,k}{D}\tag{10}
\]


dengan bilangan Reynolds impeler adalah $\text{Re}_{imp}=\rho\,N\,d_{imp}^{2}/\mu$ , $N$ adalah kecepatan impeler (rev/s), $d_{imp}$ adalah diameter impeler, $C$ adalah konstanta Nusselt yang bergantung pada impeler (ditentukan secara otomatis dari tipe impeler yang dipilih), dan $\rho$ , $\mu$ , $k$ , $D$ berturut-turut adalah massa jenis, viskositas, konduktivitas termal fluida proses, dan diameter reaktor.

**Koef. Perpindahan Panas Eksternal (sisi pendingin)** (*External HTC*). Korelasi Dittus–Boelter jaket anular digunakan:



<a id="eq:cstr_jacket_htc"></a>

\[
\text{Nu}=0.023\,\text{Re}^{0.8}\,\text{Pr}^{0.4},\qquad h_{o}=\frac{\text{Nu}\,k_{c}}{D_{h}}\tag{11}
\]


dengan $D_{h}=D_{j}-D_{o}$ adalah diameter hidraulik jaket anular, $D_{j}$ adalah diameter jaket, $D_{o}=D+2\delta_{w}$ adalah diameter luar dinding, dan bilangan Reynolds dihitung dari laju alir pendingin, massa jenis, dan viskositas pada penampang anular $A_{ann}=\tfrac{\pi}{4}(D_{j}^{2}-D_{o}^{2})$ . Properti pendingin (massa jenis, viskositas, konduktivitas termal, kalor jenis) dapat ditentukan secara manual atau dibaca dari aliran utilitas yang terhubung.

###### Algoritma Penyelesaian {#algoritma-penyelesaian-1-.unnumbered}

Karena komposisi keluaran bergantung pada laju reaksi, yang sendirinya bergantung pada komposisi keluaran (melalui asumsi tercampur sempurna), neraca keadaan tunak (Pers.  [1](#eq:cstr_balance) ) diselesaikan secara iteratif menggunakan pendekatan pseudo-transien. Algoritma ini melacak inventori molar $N_{i}$ (mol) setiap komponen di dalam reaktor dan maju dalam langkah waktu diskret sampai komposisi mencapai keadaan tunak.







Langkah 1: Inisialisasi Inventori reaktor diinisialisasi dari aliran masukan dan waktu tinggal:





<a id="eq:cstr_init"></a>

\[
N_{i}^{(0)}=\dot{n}_{i,\text{in}}\;\tau\tag{12}
\]


Langkah waktu awal adalah $\Delta t=0.2\,\tau_{L}$ , dengan nilai cadangan 1 s ketika $\tau_{L}=0$ .







Langkah 2: Neraca molar Pada setiap iterasi $k$ , laju reaksi $R_{i}$ dievaluasi pada komposisi dan temperatur saat ini. Residu neraca molar (mol/s) adalah





<a id="eq:cstr_residual"></a>

\[
b_{i}=\dot{n}_{i,\text{in}}+R_{i}-\dot{n}_{i,\text{out}}\tag{13}
\]








Langkah 3: Penyesuaian langkah waktu. Langkah waktu diatur ulang ke $\Delta t=0.2\,\tau_{L}$ pada awal setiap iterasi, kemudian dibatasi agar tidak ada komponen yang terkonsumsi lebih dari 80%:





<a id="eq:cstr_dt_limit"></a>

\[
\Delta t\leq\min_{i}\left\{ \frac{0.8\,N_{i}^{(k)}}{|b_{i}|}\;\bigg|\;b_{i}<0,\;N_{i}^{(k)}>0\right\}\tag{14}
\]


Mengatur ulang langkah waktu pada setiap iterasi (bukan hanya memperkecilnya) memungkinkan langkah besar ketika reaksi lambat dan langkah kecil ketika reaksi cepat.







Langkah 4: Pembaruan inventori Inventori diperbarui dan dibatasi ke nilai non-negatif:





<a id="eq:cstr_update"></a>

\[
N_{i}^{(k+1)}=\max\!\left(0,\;N_{i}^{(k)}+b_{i}\,\Delta t\right)\tag{15}
\]


Fraksi mol yang diperbarui $y_{i}=N_{i}^{(k+1)}/\sum N_{j}^{(k+1)}$ dikonversi menjadi fraksi massa, dan laju alir molar keluaran dihitung ulang.







Langkah 5: Peredaman osilasi Jika galat komposisi $E^{(k)}$ meningkat dibandingkan dengan iterasi sebelumnya $E^{(k-1)}$ , solusi diredam dengan mencampurkannya dengan komposisi sebelumnya:





<a id="eq:cstr_damping"></a>

\[
y_{i}^{(k+1)}\leftarrow(1-\lambda)\,y_{i}^{(k+1)}+\lambda\,y_{i}^{(k)},\qquad\lambda=\max\!\left(0.3,\;0.5^{n_{\text{osc}}}\right)\tag{16}
\]


dengan $n_{osc}$ adalah jumlah iterasi berosilasi berturut-turut. Hal ini mencegah algoritma memantul tanpa henti di antara dua keadaan.







Langkah 6: Perhitungan flash Properti aliran diperbarui. Untuk mode isotermal dan temperatur keluaran, flash temperatur–tekanan dilakukan. Untuk mode adiabatik dan pertukaran panas, flash tekanan–entalpi menentukan temperatur yang baru. Untuk mengurangi waktu komputasi, perhitungan flash dilewati pada beberapa iterasi ketika masih jauh dari konvergen pada mode non-adiabatik (flash selalu dilakukan pada mode adiabatik dan pertukaran panas karena temperatur merupakan variabel yang berpasangan).

Langkah 7: Pemeriksaan konvergensi Galat komposisi adalah





<a id="eq:cstr_comperr"></a>

\[
E^{(k)}=\sum_{i}\left|y_{i}^{(k+1)}-y_{i}^{(k)}\right|\tag{17}
\]


Lingkar berhenti ketika $E^{(k)}<\epsilon$ . Pada mode adiabatik dan pertukaran panas, pemeriksaan tambahan diterapkan pada perubahan temperatur relatif:



<a id="eq:cstr_temperr"></a>

\[
\frac{\left|T^{(k+1)}-T^{(k)}\right|}{T^{(k)}}<\varepsilon\tag{18}
\]


Kedua kondisi harus dipenuhi secara bersamaan agar algoritma konvergen pada mode adiabatik dan pertukaran panas.

###### Konversi Komponen {#konversi-komponen-.unnumbered}

Setelah konvergen, konversi setiap komponen dihitung sebagai



<a id="eq:cstr_conversion"></a>

\[
X_{i}=\frac{|\dot{n}_{i,\text{in}}-\dot{n}_{i,\text{out}}|}{\dot{n}_{i,\text{in}}},\qquad\dot{n}_{i,\text{in}}>0\tag{19}
\]


###### Mode Keluaran {#mode-keluaran-.unnumbered}

- Keluaran tunggal: semua fasa keluar melalui satu aliran; komposisi keluaran sama dengan komposisi campuran keseluruhan di dalam reaktor.

- Dua keluaran: uap keluar melalui keluaran 2; cairan dan padatan keluar melalui keluaran 1. Reaksi fasa uap terjadi di volume ruang kepala V_h; reaksi cair/padat terjadi di volume reaktor V.

###### Mode Dinamis {#mode-dinamis-5-.unnumbered}

Ketika dijalankan dalam mode dinamis, CSTR melakukan satu iterasi per langkah integrasi (langkah waktu ditentukan oleh integrator flowsheet). Aliran akumulasi melacak isi reaktor dari waktu ke waktu, dan temperatur serta tekanan diperbarui melalui perhitungan flash pada setiap langkah.

##### Reaktor Alir Sumbat (PFR)

PFR memodelkan reaktor tubular tempat fluida mengalir melalui pipa tanpa pencampuran aksial. Komposisi dan temperatur bervariasi sepanjang reaktor. Persamaan pengaturnya adalah sistem persamaan diferensial biasa (PDB) yang diintegrasikan atas volume reaktor.

###### Parameter Masukan (*Input Parameters*) {#parameter-masukan-input-parameters-2-.unnumbered}



<a id="tab:pfr_params"></a>



<table>
<caption>Tabel 4: Parameter masukan PFR.</caption>
<thead>
<tr>
<th style="text-align: left;"><strong>Parameter</strong></th>
<th style="text-align: left;"><strong>Simbol</strong></th>
<th style="text-align: left;"><strong>Satuan</strong></th>
<th style="text-align: left;"><strong>Deskripsi</strong></th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;">Volume reaktor</td>
<td style="text-align: left;"><span class="math inline">\(V\)</span></td>
<td style="text-align: left;">m<span class="math inline">\(^3\)</span></td>
<td style="text-align: left;">Total volume aktif semua pipa</td>
</tr>
<tr>
<td style="text-align: left;">Panjang</td>
<td style="text-align: left;"><span class="math inline">\(L\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Panjang pipa</td>
</tr>
<tr>
<td style="text-align: left;">Diameter</td>
<td style="text-align: left;"><span class="math inline">\(D\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Diameter dalam pipa</td>
</tr>
<tr>
<td style="text-align: left;">Jumlah pipa</td>
<td style="text-align: left;"><span class="math inline">\(N_t\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Jumlah pipa paralel</td>
</tr>
<tr>
<td style="text-align: left;">Langkah volume</td>
<td style="text-align: left;"><span class="math inline">\(\delta V\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Langkah volume fraksional untuk integrasi (default 0.01)</td>
</tr>
<tr>
<td style="text-align: left;">Muatan katalis</td>
<td style="text-align: left;"><span class="math inline">\(w_{\text{cat}}\)</span></td>
<td style="text-align: left;">kg m<span class="math inline">\(^{-3}\)</span></td>
<td style="text-align: left;">Massa katalis per satuan volume reaktor</td>
</tr>
<tr>
<td style="text-align: left;">Fraksi rongga katalis</td>
<td style="text-align: left;"><span class="math inline">\(\varepsilon_b\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Fraksi rongga hamparan</td>
</tr>
<tr>
<td style="text-align: left;">Diameter partikel katalis</td>
<td style="text-align: left;"><span class="math inline">\(d_p\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Diameter partikel katalis (untuk penurunan tekanan)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Hanya mode Pertukaran Panas (lihat Bagian <a href="#eq:pfr_hx" data-reference-type="ref" data-reference="eq:pfr_hx">[eq:pfr_hx]</a>)</em></td>
</tr>
<tr>
<td style="text-align: left;">HTC keseluruhan</td>
<td style="text-align: left;"><span class="math inline">\(U\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Koefisien perpindahan panas keseluruhan (default 500)</td>
</tr>
<tr>
<td style="text-align: left;">Luas pertukaran panas</td>
<td style="text-align: left;"><span class="math inline">\(A\)</span></td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span></td>
<td style="text-align: left;">Luas pertukaran panas yang ditentukan pengguna (atau otomatis dari geometri)</td>
</tr>
<tr>
<td style="text-align: left;">Mode perhitungan luas</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Otomatis dari geometri pipa atau ditentukan pengguna</td>
</tr>
<tr>
<td style="text-align: left;">Temperatur masuk pendingin</td>
<td style="text-align: left;"><span class="math inline">\(T_{c,\text{in}}\)</span></td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">Temperatur masuk pendingin</td>
</tr>
<tr>
<td style="text-align: left;">Laju alir massa pendingin</td>
<td style="text-align: left;"><span class="math inline">\(\dot{m}_c\)</span></td>
<td style="text-align: left;">kg s<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Laju alir massa pendingin (mode variabel-<span class="math inline">\(T_c\)</span>)</td>
</tr>
<tr>
<td style="text-align: left;">Kalor jenis pendingin</td>
<td style="text-align: left;"><span class="math inline">\(c_{p,c}\)</span></td>
<td style="text-align: left;">J kg<span class="math inline">\(^{-1}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Kalor jenis pendingin (default 4180, air)</td>
</tr>
<tr>
<td style="text-align: left;">Arah aliran pendingin</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Temperatur konstan, searah, atau berlawanan arah</td>
</tr>
<tr>
<td style="text-align: left;">Gunakan aliran utilitas</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Baca properti pendingin dari aliran material utilitas yang terhubung</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Tahanan termal dinding (opsional)</em></td>
</tr>
<tr>
<td style="text-align: left;">Gunakan properti dinding</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Aktifkan perhitungan tahanan dinding untuk <span class="math inline">\(U\)</span></td>
</tr>
<tr>
<td style="text-align: left;">Material dinding</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Baja, Baja Karbon, Besi Tuang, Baja Tahan Karat, PVC, atau Tembaga</td>
</tr>
<tr>
<td style="text-align: left;">Tebal dinding</td>
<td style="text-align: left;"><span class="math inline">\(\delta_w\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Tebal dinding pipa (default 0.005)</td>
</tr>
<tr>
<td style="text-align: left;">Koef. Perpindahan Panas Internal</td>
<td style="text-align: left;"><span class="math inline">\(h_i\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Koefisien perpindahan panas sisi proses (pengguna atau otomatis)</td>
</tr>
<tr>
<td style="text-align: left;">Koef. Perpindahan Panas Eksternal</td>
<td style="text-align: left;"><span class="math inline">\(h_o\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Koefisien perpindahan panas sisi pendingin (pengguna atau otomatis)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Perhitungan HTC otomatis (opsional, memerlukan properti dinding)</em></td>
</tr>
<tr>
<td style="text-align: left;">Diameter jaket</td>
<td style="text-align: left;"><span class="math inline">\(D_j\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Diameter luar jaket anular (default 0.15)</td>
</tr>
<tr>
<td style="text-align: left;">Massa jenis pendingin</td>
<td style="text-align: left;"><span class="math inline">\(\rho_c\)</span></td>
<td style="text-align: left;">kg m<span class="math inline">\(^{-3}\)</span></td>
<td style="text-align: left;">Massa jenis pendingin (default 998, atau dari aliran utilitas)</td>
</tr>
<tr>
<td style="text-align: left;">Viskositas pendingin</td>
<td style="text-align: left;"><span class="math inline">\(\mu_c\)</span></td>
<td style="text-align: left;">Pa s</td>
<td style="text-align: left;">Viskositas dinamis pendingin (default 0.001, atau dari aliran utilitas)</td>
</tr>
<tr>
<td style="text-align: left;">Konduktivitas termal pendingin</td>
<td style="text-align: left;"><span class="math inline">\(k_c\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-1}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Konduktivitas termal pendingin (default 0.6, atau dari aliran utilitas)</td>
</tr>
</tbody>
</table>



Geometri reaktor memenuhi



<a id="eq:pfr_geometry"></a>

\[
V=N_{t}\cdot\frac{\pi D^{2}}{4}\cdot L\tag{20}
\]


dan salah satu dari $L$ atau $D$ dapat dihitung dari dua besaran lainnya.

###### Persamaan Pengatur {#persamaan-pengatur-1-.unnumbered}

Laju alir molar setiap komponen i berubah sepanjang volume reaktor menurut



<a id="eq:pfr_ode"></a>

\[
\frac{d\dot{n}_{i}}{dV}=-R_{i}\tag{21}
\]


dengan $R_{i}$ adalah laju konsumsi bersih komponen $i$ (mol/(m³·s)), yang dievaluasi dari ekspresi laju reaksi. Sistem diintegrasikan dari $V=0$ (masuk) sampai $V=V_{total}$ (keluar).

###### Waktu Tinggal (*Residence Time*) {#waktu-tinggal-residence-time-1-.unnumbered}



<a id="eq:pfr_restime"></a>

\[
\tau=\frac{V}{Q}\tag{22}
\]


dengan $Q$ adalah laju alir volumetrik total pada masukan.

###### Mode Operasi dan Neraca Energi (*Energy Balance*) {#mode-operasi-dan-neraca-energi-energy-balance-1-.unnumbered}

###### Mode Isotermal {#mode-isotermal-1-.unnumbered}

Temperatur konstan sepanjang reaktor: $T(V)=T_{0}$ . Beban panas yang diperlukan untuk mempertahankan kondisi ini adalah



<a id="eq:pfr_iso"></a>

\[
\dot{Q}=\sum_{i}\Delta H_{f,i}^{\circ}\,M_{i}\,\frac{\dot{n}_{i,\text{out}}-\dot{n}_{i,\text{in}}}{1000}+\dot{H}_{\text{out}}-\dot{H}_{\text{in}}\tag{23}
\]


###### Mode Adiabatik {#mode-adiabatik-1-.unnumbered}

Tidak ada kalor yang dipertukarkan ( $Q=0$ ). Pada setiap langkah volume, temperatur diperbarui dari neraca entalpi:



<a id="eq:pfr_adiabatic"></a>

\[
H_{\text{out}}(V+\Delta V)=H_{\text{in}}(V)-\Delta H_{\text{rxn}}(V)\tag{24}
\]


Flash tekanan–entalpi pada setiap langkah menghasilkan temperatur baru T(V + Delta V).

###### Mode Non-isotermal, Non-adiabatik {#mode-non-isotermal-non-adiabatik-.unnumbered}

Aliran energi eksternal menyediakan beban panas $Q_{ext}$ . Pada setiap langkah volume, kenaikan entalpi mencakup kalor eksternal yang sebanding dengan fraksi volume:



<a id="eq:pfr_noniso"></a>

\[
H_{\text{out}}=H_{\text{in}}-\Delta H_{\text{rxn}}+\dot{Q}_{\text{ext}}\cdot\delta V\tag{25}
\]


###### Mode Suhu Keluaran (*Outlet Temperature*) {#mode-suhu-keluaran-outlet-temperature-1-.unnumbered}

Temperatur diinterpolasi secara linear dari $T_{0}$ pada masukan sampai $T_{out}$ pada keluaran:



<a id="eq:pfr_outletT"></a>

\[
T(V)=T_{0}+(T_{\text{out}}-T_{0})\cdot\frac{V}{V_{\text{total}}}\tag{26}
\]


Beban panas yang diperlukan dihitung setelah integrasi dari neraca entalpi keseluruhan.

###### Mode Pertukaran Panas (*Heat Exchange*) {#mode-pertukaran-panas-heat-exchange-1-.unnumbered}

Dalam mode ini, reaktor mempertukarkan kalor dengan fluida utilitas yang mengalir melalui jaket atau sisi shell. Pada setiap langkah volume $\delta V$ , laju perpindahan panas lokal adalah



<a id="eq:pfr_hx"></a>

\[
\delta\dot{Q}=U\,\delta A\,(T_{c}-T)\tag{27}
\]


dengan $U$ adalah koefisien perpindahan panas keseluruhan (W/m $^{2}$ /K), $T_{c}$ adalah temperatur pendingin lokal, dan $T$ adalah temperatur reaktor lokal. Luas pertukaran panas lokal $\delta A$ dapat dihitung secara otomatis dari geometri pipa:



<a id="eq:pfr_dA"></a>

\[
\delta A=\pi\,D\,L\,\delta V\,N_{t}\tag{28}
\]


atau sebagai fraksi dari luas total yang ditentukan pengguna: $\delta A=A_{\text{user}}\cdot\delta V$ . Neraca entalpi pada setiap langkah volume menjadi



<a id="eq:pfr_hx_balance"></a>

\[
\dot{H}_{\text{out}}=\dot{H}_{\text{in}}-\Delta H_{\text{rxn}}+\frac{\delta\dot{Q}}{1000}\tag{29}
\]


Tiga konfigurasi aliran pendingin didukung:

- **Suhu Konstan** (*Constant Temperature*): temperatur pendingin $T_{c}$ dijaga tetap sepanjang seluruh panjang reaktor.

- **Searah** (*Co-current*): pendingin mengalir searah dengan fluida proses. Temperatur pendingin diperbarui pada setiap langkah volume:



<a id="eq:pfr_cocurrent"></a>

\[
T_{c}(V+\delta V)=T_{c}(V)-\frac{\delta\dot{Q}}{\dot{m}_{c}\,c_{p,c}}\tag{30}
\]


- **Berlawanan Arah** (*Counter-current*): pendingin mengalir berlawanan arah. Hal ini memerlukan metode shooting iteratif: temperatur keluar pendingin (di ujung masukan reaktor) ditebak, reaktor diintegrasikan maju sambil melacak temperatur proses dan pendingin, lalu temperatur masuk pendingin di keluaran reaktor dibandingkan dengan nilai yang ditentukan. Tebakan diperbarui dengan relaksasi sampai konvergen (toleransi 0.1 K, faktor relaksasi 0.5, hingga 50 iterasi).

Properti pendingin dapat ditentukan sebagai parameter sederhana (temperatur masuk, laju alir massa, kalor jenis) atau dibaca dari aliran material utilitas yang terhubung. Jika aliran utilitas dihubungkan, properti fasanya digunakan untuk $c_{p,c}$ dan $\dot{m}_{c}$ , dan aliran utilitas keluaran diperbarui dengan kondisi keluar pendingin yang dihitung.

###### Tahanan Termal Dinding {#tahanan-termal-dinding-1-.unnumbered}

Ketika **Gunakan Properti Dinding** diaktifkan, koefisien perpindahan panas keseluruhan $U$ dihitung dari tahanan individual pada setiap langkah volume:



<a id="eq:pfr_wall_resistance"></a>

\[
\frac{1}{U}=\frac{1}{h_{i}}+\frac{\delta_{w}}{k_{w}}+\frac{1}{h_{o}}\tag{31}
\]


dengan $h_{i}$ adalah koefisien perpindahan panas sisi pipa (internal), $h_{o}$ adalah koefisien perpindahan panas sisi shell/jaket (eksternal), $\delta_{w}$ adalah tebal dinding pipa, dan $k_{w}$ adalah konduktivitas termal dinding. Konduktivitas termal dinding bergantung pada temperatur dan ditentukan dari material dinding yang dipilih (menggunakan korelasi yang sama dengan operasi unit Pipa). Material yang didukung adalah Baja, Baja Karbon, Besi Tuang, Baja Tahan Karat, PVC, dan Tembaga Komersial. Karena $U$ bergantung pada temperatur melalui $k_{w}(T)$ , nilainya dihitung ulang pada setiap langkah volume.

###### Perhitungan HTC Otomatis {#perhitungan-htc-otomatis-1-.unnumbered}

Ketika properti dinding diaktifkan, DWSIM dapat secara opsional menghitung otomatis koefisien perpindahan panas internal dan eksternal pada setiap langkah volume dari properti fluida proses dan pendingin lokal.

**Koef. Perpindahan Panas Internal (sisi pipa)** (*Internal HTC*). Korelasi Dittus–Boelter digunakan:



<a id="eq:pfr_tube_htc"></a>

\[
\text{Nu}=0.023\,\text{Re}^{0.8}\,\text{Pr}^{n},\qquad h_{i}=\frac{\text{Nu}\,k}{D}\tag{32}
\]


dengan $n=0.4$ untuk pemanasan ( $T_{c}>T$ ) dan $n=0.3$ untuk pendinginan, bilangan Reynolds adalah $\text{Re}=\rho\,v\,D/\mu$ dengan kecepatan $v=\dot{m}/(\rho\,N_{t}\,\pi D^{2}/4)$ per pipa, dan bilangan Nusselt minimum 3.66 diberlakukan untuk aliran laminar. Properti fluida proses (massa jenis $\rho$ , viskositas $\mu$ , kapasitas panas $c_{p}$ , konduktivitas termal $k$ ) diambil dari aliran proses pada setiap langkah.

**Koef. Perpindahan Panas Eksternal (sisi jaket/shell)** (*External HTC*). Korelasi Dittus–Boelter jaket anular digunakan:



<a id="eq:pfr_jacket_htc"></a>

\[
\text{Nu}=0.023\,\text{Re}^{0.8}\,\text{Pr}^{0.4},\qquad h_{o}=\frac{\text{Nu}\,k_{c}}{D_{h}}\tag{33}
\]


dengan $D_{h}=D_{j}-D_{o}$ adalah diameter hidraulik jaket anular, $D_{j}$ adalah diameter jaket, $D_{o}=D+2\delta_{w}$ adalah diameter luar pipa, dan bilangan Reynolds dihitung dari aliran pendingin pada penampang anular $A_{ann}=\tfrac{\pi}{4}(D_{j}^{2}-D_{o}^{2})$ . Properti pendingin (massa jenis, viskositas, konduktivitas termal) dapat ditentukan secara manual atau dibaca dari aliran utilitas yang terhubung.

###### Metode Integrasi PDB {#metode-integrasi-pdb-.unnumbered}

DWSIM menyediakan lima integrator numerik untuk PFR, yang dapat dipilih melalui opsi solver:



<a id="tab:pfr_solvers"></a>



| **Indeks** | **Metode** | **Catatan** |
|:--:|:---|:---|
| 0 | Implicit Runge–Kutta (orde ke-5) | Direkomendasikan untuk sistem kaku |
| 1 | Explicit Runge–Kutta 4(5) | Untuk masalah tidak kaku |
| 2 | Adams–Moulton | Prediktor–korektor multilangkah |
| 3 | Gear’s BDF | Untuk sistem yang sangat kaku |
| 4 | OSLO RK4(5) | Runge–Kutta adaptif dengan kendali langkah bawaan |

Tabel 5: Solver PDB yang tersedia untuk PFR.



###### Kendali Ukuran Langkah Adaptif (*Step Size*) {#kendali-ukuran-langkah-adaptif-step-size-.unnumbered}

PFR menggunakan strategi adaptif dua tingkat untuk memastikan solusi yang valid secara fisik (laju alir molar non-negatif).







Tingkat luar Jika laju alir molar negatif terdeteksi setelah integrasi dengan langkah volume default delta V, seluruh perhitungan diulang dengan fraksi yang lebih kecil:





<a id="eq:pfr_outer_adapt"></a>

\[
\delta V\;\longrightarrow\;0.1\,\delta V\;\longrightarrow\;0.05\,\delta V\tag{34}
\]








Tingkat dalam Pada setiap langkah volume, jika ditemukan konsentrasi negatif, langkah dibagi dua berulang kali:





<a id="eq:pfr_inner_adapt"></a>

\[
\delta V\;\leftarrow\;\frac{\delta V}{2}\tag{35}
\]


hingga 30 kali. Konsentrasi yang negatif tetapi berada di bawah ambang $|C_{i}|<10^{-6}$ mol/m³ dibulatkan ke nol alih-alih memicu pengurangan langkah.

###### Perhitungan Penurunan Tekanan (*Pressure Drop*) {#perhitungan-penurunan-tekanan-pressure-drop-.unnumbered}

PFR mendukung dua korelasi penurunan tekanan, yang dipilih secara otomatis berdasarkan ada tidaknya hamparan katalis.

###### Hamparan Terpadatkan: Persamaan Ergun {#hamparan-terpadatkan-persamaan-ergun-.unnumbered}

Untuk reaktor yang berisi hamparan katalis, penurunan tekanan per satuan panjang adalah



<a id="eq:ergun"></a>

\[
-\frac{dP}{dL}=\frac{150\,\mu\,(1-\varepsilon_{b})^{2}}{\varepsilon_{b}^{3}\,d_{p}^{2}}\,u+\frac{1.75\,\rho\,(1-\varepsilon_{b})}{\varepsilon_{b}^{3}\,d_{p}}\,u^{2}\tag{36}
\]


dengan $\mu$ adalah viskositas fluida (Pa·s), $\epsilon_{b}$ fraksi rongga hamparan, $d_{p}$ diameter partikel (m), $\rho$ massa jenis fluida (kg/m³), dan $u$ kecepatan superfisial (m/s).

###### Pipa Kosong: Korelasi Beggs & Brill {#pipa-kosong-korelasi-beggs-brill-.unnumbered}

Untuk pipa kosong (tanpa katalis), korelasi aliran multifasa Beggs & Brill digunakan, yang memperhitungkan holdup cairan, pola aliran, dan gesekan untuk sistem gas–cair.

###### Konversi Komponen {#konversi-komponen-1-.unnumbered}



<a id="eq:pfr_conversion"></a>

\[
X_{i}=\frac{|\dot{n}_{i,\text{in}}-\dot{n}_{i,\text{out}}|}{\dot{n}_{i,\text{in}}}\tag{37}
\]


###### Profil Keluaran {#profil-keluaran-.unnumbered}

PFR mencatat konsentrasi, temperatur, dan tekanan pada setiap langkah volume, sehingga menghasilkan profil aksial yang dapat divisualisasikan di antarmuka grafis DWSIM.

##### Perbandingan CSTR dan PFR



<a id="tab:comparison"></a>



| **Fitur** | **CSTR** | **PFR** |
|:---|:---|:---|
| Asumsi pencampuran | Tercampur sempurna | Tanpa pencampuran aksial |
| Metode penyelesaian | Iterasi pseudo-transien | Integrasi PDB atas volume |
| Variasi spasial | Tidak ada (seragam) | Sepanjang reaktor |
| Opsi solver PDB | T/A | 5 solver tersedia |
| Dua keluaran (pemisahan V/L) | Ya | Tidak |
| Volume ruang kepala | Ya | Tidak |
| Mode dinamis | Ya | Tidak |
| Penurunan tekanan | Ditentukan pengguna | Ergun / Beggs & Brill |
| Spesifikasi katalis | Massa total (kg) | Muatan (kg m$^{-3}$) |
| Profil aksial | T/A | T, P, komposisi vs. volume |
| Pertukaran panas | $U\!\cdot\!A\!\cdot\!(T_c-T)$ | $U\!\cdot\!\delta A\!\cdot\!(T_c-T)$ per langkah |
| Konfigurasi aliran pendingin | Konst. $T_c$, searah/berlawanan arah | Konst. $T_c$, searah/berlawanan arah |
| Aliran utilitas | Opsional | Opsional |
| Tahanan termal dinding | $1/U = 1/h_i +\delta_w/k_w + 1/h_o$ | Sama |
| HTC internal otomatis | Bejana berpengaduk (Nu $= C\,\text{Re}_{imp}^{2/3}\,\text{Pr}^{1/3}$) | Dittus–Boelter (sisi pipa) |
| HTC eksternal otomatis | Jaket anular (Dittus–Boelter) | Jaket anular (Dittus–Boelter) |

Tabel 6: Ringkasan perbandingan model CSTR dan PFR di DWSIM.



#### Reaktor Umum

##### Reaktor Konversi (*Conversion Reactor*)

###### Ikhtisar {#ikhtisar-22-.unnumbered}

Reaktor Konversi (*Conversion Reactor*) adalah model reaksi paling sederhana yang tersedia di DWSIM. Pengguna menentukan langsung konversi fraksional satu atau lebih reaksi, dan model menghitung komposisi keluaran serta neraca energi yang dihasilkan. Model ini tidak memerlukan ekspresi kinetik atau data kesetimbangan, sehingga ideal untuk studi pendahuluan, verifikasi neraca massa, atau situasi ketika hanya konversi keseluruhan yang diketahui.

###### Prinsip Kerja {#prinsip-kerja-.unnumbered}

Untuk setiap reaksi yang ditetapkan pada reaktor, pengguna mendefinisikan nilai konversi antara 0 dan 1 (atau ekspresi yang bergantung pada temperatur). Model mengonsumsi komponen basis sesuai konversi tersebut dan menyesuaikan semua spesies lain melalui stoikiometri reaksi.

Ketika terdapat beberapa reaksi, reaksi-reaksi tersebut dikelompokkan menurut peringkat (prioritas). Semua reaksi dengan peringkat yang sama diselesaikan secara simultan menggunakan algoritma optimasi Simplex yang mencari himpunan ekstensi reaksi yang memenuhi konversi yang ditentukan. Reaksi dengan peringkat berbeda diselesaikan secara berurutan, dari peringkat terendah ke tertinggi, sehingga produk satu kelompok menjadi reaktan kelompok berikutnya.

###### Definisi Konversi {#definisi-konversi-.unnumbered}

Konversi komponen basis reaksi \$j\$ didefinisikan sebagai:



<a id="eq:conv_def"></a>

\[
X_{j}=\frac{n_{0,j}-n_{f,j}}{n_{0,j}}\tag{38}
\]


dengan $n_{0,j}$ adalah laju alir molar awal komponen basis dan $n_{f,j}$ adalah laju alir molar akhirnya. Konversi dapat berupa nilai tetap atau fungsi temperatur $T$ (dalam Kelvin), yang dimasukkan sebagai ekspresi matematis pada pengaturan reaksi.

###### Perhitungan Laju Alir Molar (*Molar Flows*) {#perhitungan-laju-alir-molar-molar-flows-.unnumbered}

Untuk reaksi dengan koefisien stoikiometris $\nu_{i}$ (negatif untuk reaktan, positif untuk produk) dan komponen basis $b$ , laju alir molar setiap spesies pada keluaran adalah:



<a id="eq:conv_moles"></a>

\[
n_{i,\text{out}}=n_{i,\text{in}}+\frac{\nu_{i}}{\left|\nu_{b}\right|}\cdot X_{j}\cdot n_{b,\text{in}}\tag{39}
\]


###### Reaksi Paralel dan Optimasi Simplex {#reaksi-paralel-dan-optimasi-simplex-.unnumbered}

Ketika dua atau lebih reaksi dengan peringkat yang sama memiliki reaktan yang sama, ekstensinya ditentukan secara simultan. Model membangun fungsi objektif yang meminimalkan jumlah kuadrat selisih antara konversi yang dihitung dan konversi target:



<a id="eq:conv_simplex"></a>

\[
\min_{\xi_{1},\dots,\xi_{m}}\sum_{j=1}^{m}\left(X_{j}^{\text{calc}}-X_{j}^{\text{target}}\right)^{2}\tag{40}
\]


Masalah ini diselesaikan menggunakan metode Simplex Nelder-Mead.

###### Neraca Energi (*Energy Balance*) {#neraca-energi-energy-balance-.unnumbered}

Setelah komposisi keluaran ditentukan, perhitungan flash termodinamika (T-P atau P-H, bergantung pada mode operasi) memberikan distribusi fasa akhir dan properti. Panas reaksi $\Delta H_{r}$ untuk setiap reaksi dihitung dari entalpi komponen.

Pada mode isotermal, reaktor menghitung beban panas $Q$ yang diperlukan untuk mempertahankan temperatur yang ditentukan:



<a id="eq:conv_energy"></a>

\[
Q=H_{\text{out}}-H_{\text{in}}\tag{41}
\]


Pada mode adiabatik ( $Q=0$ ), temperatur keluaran ditemukan secara iteratif menggunakan flash P-H.

###### Mode Operasi yang Didukung {#mode-operasi-yang-didukung-.unnumbered}



<a id="tab:conv_modes"></a>



| **Mode**                    | **Ditentukan**            | **Terhitung**      |
|:----------------------------|:--------------------------|:-------------------|
| Isotermal                   | $T_{\text{out}}$, $P$ | $Q$              |
| Adiabatik                   | $P$ ($Q=0$)           | $T_{\text{out}}$ |
| Non-isotermal/non-adiabatik | $Q$, $P$              | $T_{\text{out}}$ |

Tabel 7: Mode operasi Reaktor Konversi



###### Tips Praktis {#tips-praktis-.unnumbered}

- Pastikan konversi yang ditentukan tidak melebihi batasan reaktan pembatas; jika tidak, model dapat menghasilkan laju alir molar negatif.

- Untuk konversi yang bergantung pada temperatur, ekspresi harus menggunakan $T$ sebagai variabel (temperatur dalam Kelvin). Contoh: `0.5 + 0.001*(T - 300)` .

- Gunakan peringkat reaksi untuk memodelkan langkah reaksi berurutan (misalnya A → B → C), dengan menetapkan peringkat yang lebih rendah pada langkah pertama.

##### Reaktor Kesetimbangan (*Equilibrium Reactor*)

###### Ikhtisar {#ikhtisar-23-.unnumbered}

Reaktor Kesetimbangan (*Equilibrium Reactor*) menghitung komposisi keluaran berdasarkan kesetimbangan kimia. Alih-alih menentukan seberapa cepat atau seberapa jauh suatu reaksi berlangsung, pengguna mendefinisikan hubungan kesetimbangan, dan model mencari himpunan ekstensi reaksi yang memenuhi kondisi kesetimbangan tersebut secara simultan.

Model ini sesuai ketika reaksi cukup cepat sehingga aliran keluaran mendekati kesetimbangan termodinamika, yang umum pada proses bertemperatur tinggi seperti reforming, water-gas shift, dan pembakaran.

###### Prinsip Kerja {#prinsip-kerja-1-.unnumbered}

Untuk setiap reaksi kesetimbangan, model memerlukan konstanta kesetimbangan \$K\_{eq}\$ sebagai fungsi temperatur. Berdasarkan ekspresi kesetimbangan dan komposisi umpan, model menyelesaikan sistem persamaan nonlinear untuk mencari ekstensi reaksi \$\xi_j\$ yang memenuhi semua kondisi kesetimbangan secara simultan.

###### Konstanta Kesetimbangan {#konstanta-kesetimbangan-.unnumbered}

Konstanta kesetimbangan dapat diberikan dengan beberapa cara:



<a id="tab:eq_Ke_bases"></a>



| **Basis**         | **Ekspresi**                        |
|:------------------|:------------------------------------|
| Aktivitas         | $K_a = \prod_i a_i^{\nu_i}$       |
| Fugasitas         | $K_f = \prod_i \hat{f}_i^{\nu_i}$ |
| Konsentrasi molar | $K_c = \prod_i C_i^{\nu_i}$       |
| Fraksi mol        | $K_x = \prod_i x_i^{\nu_i}$       |
| Tekanan parsial   | $K_p = \prod_i p_i^{\nu_i}$       |

Tabel 8: Basis yang tersedia untuk konstanta kesetimbangan



Ketergantungan $K_{eq}$ pada temperatur dapat diberikan dalam tiga bentuk:

1.  Nilai konstan: satu angka.

2.  Ekspresi: rumus matematis yang menggunakan \$T\$ (dalam Kelvin).

3.  Dari energi Gibbs: dihitung secara otomatis dari energi Gibbs pembentukan standar spesies:



<a id="eq:eq_Ke_gibbs"></a>

\[
\ln K_{eq}(T)=-\frac{\Delta G_{r}^{\circ}(T)}{RT}\tag{42}
\]


dengan $\Delta G_{r}^{\circ}=\sum_{i}\nu_{i},G_{f,i}^{\circ}$ adalah energi Gibbs reaksi standar.

###### Persamaan Kesetimbangan {#persamaan-kesetimbangan-.unnumbered}

Untuk setiap reaksi $j$ , kondisi kesetimbangan yang ditulis dalam bentuk logaritmik adalah:



<a id="eq:eq_condition"></a>

\[
f_{j}(\boldsymbol{\xi})=\sum_{i}\nu_{i,j}\ln\!\left(\frac{n_{i}(\boldsymbol{\xi})}{n_{\text{total}}(\boldsymbol{\xi})}\right)-\ln K_{eq,j}(T)=0\tag{43}
\]


dengan $n_{i}(\boldsymbol{\xi})$ adalah laju alir molar sebagai fungsi semua ekstensi reaksi, dan $n_{\text{total}}$ adalah laju alir molar total. Bentuk pastinya bergantung pada basis yang dipilih (aktivitas, fugasitas, dan seterusnya).

###### Metode Penyelesaian {#metode-penyelesaian-2-.unnumbered}

Sistem \$m\$ persamaan nonlinear (satu per reaksi) dengan $m$ variabel yang tidak diketahui (ekstensi reaksi $\xi_{1},\dots,\xi_{m}$ ) diselesaikan menggunakan metode Newton-Raphson. Jacobian diperkirakan secara numerik, dan ekstensi diperbarui secara iteratif:



<a id="eq:eq_newton"></a>

\[
\boldsymbol{\xi}^{(k+1)}=\boldsymbol{\xi}^{(k)}-\mathbf{J}^{-1}\cdot\mathbf{f}\!\left(\boldsymbol{\xi}^{(k)}\right)\tag{44}
\]


Iterasi berlanjut sampai residu berada di bawah toleransi yang ditentukan (default: $10^{-6}$ ). Untuk meningkatkan ketangguhan, model membatasi ukuran langkah setiap pembaruan ekstensi agar tidak melompat berlebihan ke daerah yang tidak fisis (laju alir molar negatif).

###### Neraca Energi (*Energy Balance*) {#neraca-energi-energy-balance-1-.unnumbered}

Neraca energi bekerja identik dengan Reaktor Konversi:

- **Mode isotermal:** model menghitung beban panas $Q$ yang diperlukan untuk mempertahankan temperatur yang ditentukan.

- **Mode adiabatik:** temperatur keluaran ditemukan secara iteratif (kesetimbangan harus diselesaikan ulang pada setiap temperatur kandidat sampai $Q=0$ ).

###### Tips Praktis {#tips-praktis-1-.unnumbered}

- Ketika menggunakan opsi “Dari energi Gibbs” untuk $K_{eq}$ , akurasinya bergantung pada kualitas data energi Gibbs pembentukan di basis data senyawa.

- Untuk reaksi dengan konstanta kesetimbangan yang sangat besar atau sangat kecil, formulasi logaritmik membantu menghindari luapan numerik.

- Solver Newton-Raphson mungkin memerlukan tebakan awal yang baik; untuk kasus yang sulit, coba berikan temperatur awal yang lebih dekat atau gunakan set reaksi yang lebih sederhana terlebih dahulu.

##### Reaktor Gibbs (*Gibbs Reactor*)

###### Ikhtisar {#ikhtisar-24-.unnumbered}

Reaktor Gibbs mencari komposisi keluaran yang meminimalkan total energi Gibbs sistem, dengan kendala neraca unsur. Berbeda dengan Reaktor Kesetimbangan (*Equilibrium Reactor*), reaktor ini tidak mengharuskan pengguna menentukan reaksi apa yang terjadi: model menentukan komposisi kesetimbangan secara otomatis berdasarkan prinsip termodinamika.

Ini adalah model kesetimbangan paling umum yang tersedia. Model ini sangat berguna ketika jaringan reaksi kompleks atau tidak diketahui, karena hanya daftar spesies produk yang mungkin yang perlu didefinisikan.

###### Landasan Termodinamika {#landasan-termodinamika-.unnumbered}

Pada temperatur dan tekanan konstan, sistem tertutup mencapai kesetimbangan ketika total energi Gibbs-nya minimum. Total energi Gibbs campuran adalah:



<a id="eq:gibbs_total"></a>

\[
G_{\text{total}}=\sum_{i=1}^{N}n_{i}\,\mu_{i}=\sum_{i=1}^{N}n_{i}\left[G_{f,i}^{\circ}+RT\ln\!\left(\frac{n_{i}}{\sum_{k}n_{k}}\right)\right]\tag{45}
\]


dengan $n_{i}$ adalah jumlah molar spesies \$i\$, \$\mu_i\$ adalah potensial kimianya, $G_{f,i}^{\circ}$ adalah energi Gibbs pembentukan standar, $R$ adalah konstanta gas, dan $T$ adalah temperatur absolut.

###### Masalah Optimasi {#masalah-optimasi-.unnumbered}

Model menyelesaikan minimisasi berkendala berikut:



<a id="eq:gibbs_min"></a>

\[
\min_{\mathbf{n}}\;G_{\text{total}}(\mathbf{n})\tag{46}
\]


dengan kendala neraca unsur:



<a id="eq:gibbs_elem"></a>

\[
\sum_{i=1}^{N}a_{e,i}\,n_{i}=b_{e},\quad e=1,\dots,E\tag{47}
\]


dan non-negativitas:



<a id="eq:gibbs_nonneg"></a>

\[
n_{i}\geq0,\quad i=1,\dots,N\tag{48}
\]


dengan $a_{e,i}$ adalah jumlah atom unsur $e$ dalam spesies $i$ , $b_{e}$ adalah total jumlah unsur $e$ dalam umpan (kekal), dan $E$ adalah jumlah unsur yang berbeda.

###### Metode Penyelesaian {#metode-penyelesaian-3-.unnumbered}

DWSIM menggunakan solver IPOPT (Interior Point OPTimizer), algoritma pemrograman nonlinear mutakhir. Fitur utama implementasinya adalah:

- **Pembangunan matriks unsur:** model membangun matriks $\mathbf{A}=[a_{e,i}]$ secara otomatis dari rumus molekul semua spesies yang ada.

- **Tebakan awal dengan pemrograman linear:** sebelum memanggil IPOPT, model menyelesaikan masalah LP yang disederhanakan untuk memperoleh titik awal yang layak, yang sangat meningkatkan keandalan konvergensi.

- **Dukungan multifasa:** energi Gibbs mencakup kontribusi dari fasa uap, cair, dan padat, dengan model fugasitas yang sesuai untuk masing-masing.

###### Mode Operasi {#mode-operasi-5-.unnumbered}

Reaktor Gibbs mendukung dua pendekatan perhitungan yang berbeda:



<a id="tab:gibbs_modes"></a>



| **Mode** | **Deskripsi** |
|:---|:---|
| Minimisasi langsung | Meminimalkan total energi Gibbs tanpa memerlukan definisi reaksi. Pengguna hanya memilih spesies mana yang boleh ada. |
| Ekstensi reaksi | Menggunakan reaksi yang ditentukan dan meminimalkan $G$ terhadap ekstensi reaksi $\xi_j$, serupa dengan Reaktor Kesetimbangan tetapi diselesaikan melalui optimasi, bukan pencarian akar. |

Tabel 9: Mode perhitungan Reaktor Gibbs



Untuk mode termal, opsi yang sama berlaku seperti pada reaktor lain (isotermal, adiabatik, dan beban panas yang ditentukan).

###### Tips Praktis {#tips-praktis-2-.unnumbered}

- Dalam mode minimisasi langsung, himpunan spesies yang Anda sertakan menentukan solusi. Jika spesies produk yang mungkin tidak ada dalam daftar, spesies tersebut tidak dapat muncul di keluaran. Sebaliknya, menyertakan terlalu banyak spesies yang secara termodinamika dapat diabaikan biasanya tidak menimbulkan masalah; jumlah kesetimbangannya akan sangat kecil.

- Reaktor Gibbs cenderung lebih mahal secara komputasi daripada Reaktor Kesetimbangan karena menyelesaikan masalah optimasi nonlinear penuh. Untuk sistem reaksi yang sederhana dan terdefinisi dengan baik, Reaktor Kesetimbangan mungkin lebih efisien.

- Mode adiabatik memerlukan lingkar iterasi luar pada temperatur, yang menambah waktu komputasi. Memberikan perkiraan temperatur awal yang wajar membantu konvergensi.

- Jika solver melaporkan ketidaklayakan, periksa bahwa neraca unsur konsisten (yaitu, semua unsur yang ada dalam umpan dapat dipertanggungjawabkan dalam spesies produk yang dipilih).

##### Reaktor Gibbs (Reaktoro)




![Model Reaktor Gibbs (Reaktoro)](images/screens80/reaktorogibbs.png)

*Model Reaktor Gibbs (Reaktoro)*



Versi Reaktoro dari Reaktor Gibbs adalah reaktor isotermal serba guna yang spesies produknya ditentukan secara langsung saat perhitungan. Pengguna mendefinisikan senyawa reaktif, unsur aktif, dan parameter lainnya. Produk yang terbentuk akan merupakan fungsi Energi Bebas Gibbs (*Gibbs Free Energy*) sistem global sesuai reaktan dan unsur yang dipilih.

###### Panduan Pengaturan dan Perhitungan {#panduan-pengaturan-dan-perhitungan-4-.unnumbered}

1.  Atur koneksi reaktor.

2.  Fasa: pilih fasa aktif (Berair, Gas, Cair, dan Mineral) pada keluaran reaktor. Anda harus memilih setidaknya satu fasa.

3.  Penurunan Tekanan (*Pressure Drop*): atur penurunan tekanan melintasi reaktor.

4.  Basis Data Komponen (*Component Database*): pilih basis data komponen yang akan digunakan.

5.  Paket Properti (*Property Package*): pilih Paket Properti yang akan digunakan.

6.  Senyawa: pilih senyawa yang akan diumpankan ke reaktor.

7.  Unsur: pilih unsur aktif di dalam reaktor.

8.  Nama Senyawa: Anda dapat mengubah pemetaan nama senyawa agar sesuai dengan senyawa tertentu dalam basis data yang sedang dipilih.

9.  Jalankan perhitungan satu kali untuk mendapatkan daftar spesies produk.

10. Kembali ke editor dan petakan spesies produk kembali ke senyawa DWSIM. Jika lebih dari satu spesies dipetakan ke senyawa yang sama, laju alir keluaran senyawa tersebut adalah jumlah laju alir spesies yang dipetakan.

11. Jalankan perhitungan sekali lagi untuk memperoleh laju alir produk yang benar.

