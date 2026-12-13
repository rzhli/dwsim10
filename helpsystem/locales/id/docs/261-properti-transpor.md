# Properti Transpor

#### Densitas

###### *Fasa Cair* {#fasa-cair-.unnumbered}

Untuk paket properti non-EOS, volume molar fasa cair dihitung memakai persamaan Rackett termodifikasi jika data eksperimen tidak tersedia ,



<a id="eq:liqdens"></a>

\[
V_{s}=\frac{RT_{C}}{P_{C}}Z_{RA}^{\left[1+\left(1-T_{r}\right)^{2/7}\right]},\tag{1}
\]








dengan:

$V_{s}$ Volume molar jenuh (m³/mol)

$T_{c}$ Suhu kritis (K)

$P_{c}$ Tekanan kritis (Pa)

$T_{r}$ Suhu tereduksi

$Z_{RA}$ Konstanta Rackett komponen (atau campuran)

$R$ Konstanta gas ideal (8,314 J/\[mol.K\])



> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Jika $T\geqslant T_{cm},$ metode Rackett tidak memberikan nilai untuk $V_{s}$ dan, dalam hal ini, DWSIM memakai faktor kompresibilitas yang dihasilkan EOS untuk menghitung densitas fasa cair.*</span> |
> |:---|:--:|

Untuk campuran, persamaan [1](#eq:liqdens) menjadi



\[
V_{s}=R\left(\sum\frac{x_{i}T_{c_{i}}}{P_{c_{i}}}\right)Z_{RA}^{\left[1+\left(1-T_{r}\right)^{2/7}\right]},
\]








dengan $\:$ $T_{r}=T/T_{cm}$ , dan





\[
T_{c_{m}}=\sum\sum\phi_{i}\phi_{j}T_{c_{ij}},
\]




\[
\phi_{i}=\frac{x_{i}V_{c_{i}}}{\sum x_{i}V_{c_{i}}},
\]




\[
T_{c_{ij}}=\left[\frac{8\left(V_{c_{i}}V_{c_{j}}\right)^{1/2}}{\left(V_{c_{i}}^{1/3}+V_{c_{j}}^{1/3}\right)^{3}}\right]\left(T_{c_{i}}T_{c_{j}}\right)^{1/2},
\]








dengan:

$x_{i}$ Fraksi molar

$V_{c_{i}}$ Volume kritis (m³/mol)



Jika $Z_{RA}$ tidak tersedia, nilainya dihitung dari faktor asentrik komponen,



\[
Z_{RA}=0.2956-0.08775\omega,
\]


Jika komponen (atau campuran) tidak jenuh, koreksi diterapkan untuk memperhitungkan pengaruh tekanan terhadap volume,



\[
V=V_{s}\left[1-\left(0.0861488+0.0344483\omega\right)\ln\frac{\beta+P}{\beta+P_{vp}}\right],
\]








dengan





\[
\begin{eqnarray}
\frac{\beta}{P} & = & -1-9.070217\left(1-T_{r}\right)^{1/3}+62.45326\left(1-T_{r}\right)^{2/3}-135.1102\left(1-T_{r}\right)+ \\
 &  & +\exp\left(4.79594+0.250047\omega+1.14188\omega^{2}\right)\left(1-T_{r}\right)^{4/3},
\end{eqnarray}
\]








dengan:

$V$ Volume cairan terkompresi (m³/mol)

$P$ Tekanan (Pa)

$P_{vp}$ Tekanan uap / tekanan titik gelembung (Pa)



Terakhir, densitas dihitung dari volume molar dengan relasi berikut:



\[
\rho=\frac{MM}{1000V},
\]








dengan:

$\rho$ Densitas (kg/m³)

$V$ Volume spesifik fluida (m³/mol)

$MM$ Volume molekul fasa cair (kg/kmol)



###### *Fasa Uap* {#fasa-uap-.unnumbered}

> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Untuk Paket Properti* Gas Ideal*, faktor kompresibilitas dianggap sama dengan 1.*</span> |
> |:---|:--:|

Densitas fasa uap dihitung dari faktor kompresibilitas yang dihasilkan model EOS, menurut persamaan berikut:



\[
\rho=\frac{MM\,P}{1000ZRT},
\]








dengan:

$\rho$ Densitas (kg/m³)

$MM$ Bobot molekul fasa uap (kg/kmol)

$P$ Tekanan (Pa)

$Z$ Faktor kompresibilitas fasa uap

$R$ Konstanta gas ideal (8,314 J/\[mol.K\])

$T$ Suhu (K)



Untuk gas ideal, persamaan yang sama dipakai, dengan Z = 1.

###### *Campuran* {#campuran-.unnumbered}

Jika ada dua fasa pada suhu dan tekanan sistem, densitas campuran dihitung dengan ekspresi berikut:



\[
\rho_{m}=f_{l}\rho_{l}+f_{v}\rho_{v},
\]








dengan:

$\rho_{m,l,v}$ Densitas campuran / fasa cair / fasa uap (kg/m³)

$f_{l,v}$ Fraksi volume fasa cair / uap



#### Viskositas

###### *Fasa Cair* {#fasa-cair-1-.unnumbered}

Jika data campuran eksperimen tidak tersedia, viskositas campuran fasa cair diperkirakan memakai aturan pencampuran logaritmik:



\[
\eta_{L}=\exp\left(\sum_{i}x_{i}\ln\eta_{i}\right),
\]


dengan $\eta_{i}$ adalah viskositas cairan komponen murni pada suhu sistem, yang dievaluasi dari korelasi



\[
\eta=\exp\left(A+B/T+C\ln T+DT^{E}\right),
\]


dengan *A, B, C, D* dan *E* adalah koefisien eksperimen (atau dihasilkan DWSIM untuk pseudokomponen atau komponen hipotetis).

###### *Fasa Uap* {#fasa-uap-1-.unnumbered}

Viskositas fasa uap dihitung dalam dua langkah. Pertama, jika data eksperimen tidak tersedia, ketergantungan pada suhu diberikan oleh persamaan *Lucas* ,



\[
\eta\xi=\left[0,.807T_{r}^{0,618}-0.357\exp(-0.449T_{r})+0.34\exp(-4.058T_{r})+0.018\right]
\]




\[
\xi=0,176\left(\frac{T_{c}}{MM^{3}P_{c}^{4}}\right)^{1/6},
\]








dengan

$\eta$ Viskositas ( $\mu P$ )

$T_{c},P_{c}$ Properti kritis komponen (atau campuran)

$T_{r}$ Suhu tereduksi, $T/T_{c}$

$MM$ Bobot molekul (kg/kmol)



Pada langkah kedua, viskositas eksperimen atau hasil perhitungan dengan metode Lucas dikoreksi untuk memperhitungkan pengaruh tekanan, dengan metode *Jossi-Stiel-Thodos* ,



\[
\begin{eqnarray}
\left[\left(\eta-\eta_{0}\right)\left(\frac{T_{c}}{MM^{3}P_{c}^{4}}\right)^{1/6}+1\right]^{1/4} & = & 1.023+0.23364\rho_{r}+ \\
 & + & 0.58533\rho_{r}^{2}-0.40758\rho_{r}^{3}+0.093324\rho_{r}^{4},
\end{eqnarray}
\]








dengan

$\eta,\eta_{0}$ Viskositas terkoreksi / viskositas hasil perhitungan metode Lucas ( $\mu P$ )

$T_{c},P_{c}$ Properti kritis komponen

$\rho_{r}$ Densitas tereduksi, $\rho/\rho_{c}=V/V_{c}$

$MM$ Bobot molekul (kg/kmol)



Jika fasa uap memuat lebih dari satu komponen, viskositas dihitung dengan prosedur yang sama, tetapi dengan properti yang dibutuhkan dihitung sebagai rata-rata molar.

#### Tegangan Permukaan

Jika data eksperimen tidak tersedia, tegangan permukaan fasa cair dihitung dengan merata-ratakan secara molar tegangan setiap komponen, yang dihitung dengan persamaan *Brock*-*Bird* ,



\[
\frac{\sigma}{P_{c}^{2/3}T_{c}^{1/3}}=\left(0.132\alpha_{c}-0.279\right)\left(1-T_{r}\right)^{11/9}
\]




\[
\alpha_{c}=0.9076\left[1+\frac{T_{br}\ln(P_{c}/1.01325)}{1-T_{br}}\right],
\]








dengan

$\sigma$ Tegangan permukaan (N/m)

$T_{c}$ Suhu kritis (K)

$P_{c}$ Tekanan kritis (Pa)

$T_{br}$ Titik didih normal tereduksi, $T_{b}/T_{c}$



#### Kompresibilitas Isotermal

Kompresibilitas isotermal suatu fasa dihitung mengikuti definisi termodinamika:



\[
\beta=-\frac{1}{V}\frac{\partial V}{\partial P}
\]


Ekspresi di atas dihitung secara rigorous oleh persamaan keadaan PR dan SRK. Untuk model lain, dipakai aproksimasi turunan numerik.

#### Modulus Bulk

Modulus Bulk (*Bulk Modulus*) suatu fasa didefinisikan sebagai kebalikan kompresibilitas isotermal:



\[
K=\frac{1}{\beta}
\]

