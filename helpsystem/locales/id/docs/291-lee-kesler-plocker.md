# Lee-Kesler-Plocker

Paket Lee-Kesler-Plocker adalah model keadaan berkesesuaian: campuran direpresentasikan oleh fluida sederhana dan fluida acuan, masing-masing mengikuti persamaan Benedict-Webb-Rubin, dan propertinya diinterpolasi dengan faktor asentrik campuran. Turunannya adalah yang paling rumit di antara paket-paket, sehingga setiap unsur dituliskan di bawah ini.

#### Aturan Pseudo-Kritis Campuran

Dengan besaran pasangan



<a id="eq:d-lkp-pair"></a>

\[
v_{cjk}=\tfrac{1}{8}\!\left(V_{c,j}^{1/3}+V_{c,k}^{1/3}\right)^{3},\qquad t_{cjk}=\sqrt{T_{c,j}T_{c,k}}\;k_{jk}\tag{1}
\]


properti kritis campuran adalah



<a id="eq:d-lkp-mix"></a>

\[
\begin{aligned}w_{m} & =\sum_{i}x_{i}w_{i},\qquad V_{cm}=\sum_{j}\sum_{k}x_{j}x_{k}v_{cjk},\qquad T_{cm}=V_{cm}^{-1/4}\sum_{j}\sum_{k}x_{j}x_{k}\,v_{cjk}^{1/4}\,t_{cjk}\\
P_{cm} & =(0.2905-0.085\,w_{m})\frac{RT_{cm}}{V_{cm}},\qquad z_{cm}=\frac{P_{cm}V_{cm}}{RT_{cm}}
\end{aligned}\tag{2}
\]


Hidrogen masuk ke dalam aturan ini dengan konstanta efektif (terkoreksi kuantum) dari Gunn, Chueh dan Prausnitz, yang dievaluasi pada temperatur perhitungan dengan massa molar $M$ (g/mol):



<a id="eq:d-lkp-h2"></a>

\[
T_{c}=\frac{43.6}{1+21.8/(MT)}\ \mathrm{K},\qquad P_{c}=\frac{20.5}{1+44.2/(MT)}\ \mathrm{atm},\qquad V_{c}=\frac{51.5}{1-9.91/(MT)}\ \mathrm{cm^{3}/mol},\qquad w=0\tag{3}
\]


$k_{jk}$ hidrogen pada tabel menggunakan konstanta ini. Pasangan hidrogen yang tidak ada di tabel menggunakan



<a id="eq:d-lkp-h2kij"></a>

\[
k_{\mathrm{H_{2}},k}=0.2036+0.002246\,T_{c,k}+0.8364\,w_{k}+1.2111\,V_{c,k}^{1/3}\tag{4}
\]


dengan $T_{c,k}$ dalam K dan $V_{c,k}$ dalam m3/kmol, yang dicocokkan dengan sebelas pasangan hidrogen pada tabel dan dengan kelarutan hidrogen dalam n-dodekana, benzena, toluena, sikloheksana dan metilsikloheksana. Nilai tabel dan nilai yang ditetapkan pengguna dipertahankan. Karena konstanta hidrogen bergantung pada temperatur, turunan koefisien fugasitas terhadap temperatur diambil dengan beda hingga ketika hidrogen ada.

Pasangan lain yang tidak ada di tabel mendapat estimasi ketika satu senyawa adalah hidrokarbon (hanya unsur C dan H, atau fraksi minyak bumi) dan yang lain adalah hidrokarbon yang lebih ringan, nitrogen atau karbon monoksida, dengan syarat $T_{c2}/T_{c1}\geq1.3$ (komponen 2 yang lebih berat):



<a id="eq:d-lkp-hckij"></a>

\[
k_{12}=1+0.2802\,\ln\frac{T_{c2}}{T_{c1}}\,\ln\frac{V_{c2}}{V_{c1}}-0.0561\,\ln\frac{T_{c2}}{T_{c1}}\tag{5}
\]


Karbon dioksida dengan hidrokarbon yang $T_{c}\geq304.21$ K menggunakan



<a id="eq:d-lkp-co2kij"></a>

\[
k_{\mathrm{CO_{2}},k}=0.9276+0.10719\,X+0.04505\,X^{2},\qquad X=\ln\frac{T_{c,k}}{304.21}\,\ln\frac{V_{c,k}}{0.094}\tag{6}
\]


dengan $V_{c,k}$ dalam m3/kmol, dan untuk hidrogen sulfida nilai karbon dioksida dikurangi 0.027. Persamaan [5](#eq:d-lkp-hckij) sesuai dengan 87 pasangan hidrokarbon pada tabel dengan deviasi rms 0.011, dan baris nitrogen dalam 0.02. Kedua korelasi dicocokkan dengan tabel dan dengan parameter yang diregresi dari sekitar 800 titik kelarutan metana, etana, nitrogen, karbon monoksida, karbon dioksida dan hidrogen sulfida dalam alkana berat, aromatik dan nafthena. Semua pasangan lain menggunakan 1. Nilai tabel dan nilai yang ditetapkan pengguna tidak pernah diganti, dan editor parameter menampilkan estimasinya.

#### Kompresibilitas dan Koefisien Fugasitas

Setiap fluida (sederhana $s$ dan acuan $h$ , dengan himpunan konstantanya sendiri) memberikan kompresibilitas dari volume tereduksi $V_{r}=P_{c}V/(RT_{c})$ , dan campuran menginterpolasi dengan $w_{h}=0.3978$ :



<a id="eq:d-lkp-bwr"></a>

\[
\begin{aligned}z=\frac{P_{r}V_{r}}{T_{r}} & =1+\frac{B}{V_{r}}+\frac{C}{V_{r}^{2}}+\frac{D}{V_{r}^{5}}+\frac{c_{4}}{T_{r}^{3}V_{r}^{2}}\!\left(\beta+\frac{\gamma}{V_{r}^{2}}\right)e^{-\gamma/V_{r}^{2}}\\
z_{m} & =z^{(s)}+\frac{w_{m}}{w_{h}}\!\left(z^{(h)}-z^{(s)}\right)
\end{aligned}\tag{7}
\]


dengan $B=b_{1}-b_{2}/T_{r}-b_{3}/T_{r}^{2}-b_{4}/T_{r}^{3}$ , $C=c_{1}-c_{2}/T_{r}+c_{3}/T_{r}^{3}$ , $D=d_{1}+d_{2}/T_{r}$ (kedua himpunan konstanta fluida adalah tabel Lee-Kesler standar). Koefisien fugasitas komponen dibangun dari turunan aturan pencampuran terhadap komposisi,



<a id="eq:d-lkp-lnphi"></a>

\[
\ln\varphi_{i}=\ln\varphi_{m}-\frac{\hat{H}}{T}\,S_{i}^{a}+\frac{z_{m}-1}{P_{cm}}\,S_{i}^{b}-\Big(\tfrac{\partial\ln\varphi_{m}}{\partial w_{m}}\Big)S_{i}^{c}\tag{8}
\]


dengan $\ln\varphi_{m}$ adalah koefisien fugasitas campuran (keadaan berkesesuaian), $\hat{H}=H_{m}^{\mathrm{dep}}M_{m}/(RT_{cm})$ adalah simpangan entalpi tereduksi, $\partial\ln\varphi_{m}/\partial w_{m}=(\ln\varphi^{(h)}-\ln\varphi^{(s)})/w_{h}$ , dan



<a id="eq:d-lkp-S"></a>

\[
S_{i}^{a}=\sum_{j\neq i}x_{j}\,T_{cm}^{(ij)},\qquad S_{i}^{b}=\sum_{j\neq i}x_{j}\,P_{cm}^{(ij)},\qquad S_{i}^{c}=\sum_{j\neq i}x_{j}(w_{j}-w_{i})\tag{9}
\]


Turunan aturan pencampuran berpasangan adalah



<a id="eq:d-lkp-pairderiv"></a>

\[
\begin{aligned}V_{cm}^{(ij)} & =2\sum_{l}x_{l}(v_{clj}-v_{cli}),\qquad Z_{cm}^{(ij)}=-0.085\,(w_{j}-w_{i})\\
T_{cm}^{(ij)} & =V_{cm}^{-1/4}\!\left[2\sum_{l}x_{l}\!\left(v_{clj}^{1/4}t_{clj}-v_{cli}^{1/4}t_{cli}\right)-\tfrac{1}{4}V_{cm}^{-3/4}V_{cm}^{(ij)}T_{cm}\right]\\
P_{cm}^{(ij)} & =P_{cm}\!\left(\frac{Z_{cm}^{(ij)}}{z_{cm}}+\frac{T_{cm}^{(ij)}}{T_{cm}}-\frac{V_{cm}^{(ij)}}{V_{cm}}\right)
\end{aligned}\tag{10}
\]


#### Turunan terhadap Temperatur

Karena $T_{r}=T/T_{cm}$ dan $P_{r}=P/P_{cm}$ konstan terhadap $T$ , setiap fluida memerlukan turunan Benedict-Webb-Rubin pada $P_{r}$ tetap. Dengan menuliskan residu $\mathcal{R}=P_{r}V_{r}/T_{r}-1-B/V_{r}-C/V_{r}^{2}-D/V_{r}^{5}-\phi_{4}=0$ dengan $\phi_{4}=(c_{4}/T_{r}^{3}V_{r}^{2})(\beta+\gamma/V_{r}^{2})e^{-\gamma/V_{r}^{2}}$ , diferensiasi implisit memberikan



<a id="eq:d-lkp-dVr"></a>

\[
\begin{aligned}\frac{dV_{r}}{dT_{r}} & =-\frac{\partial\mathcal{R}/\partial T_{r}}{\partial\mathcal{R}/\partial V_{r}},\qquad\frac{dz}{dT_{r}}=\frac{P_{r}}{T_{r}}\frac{dV_{r}}{dT_{r}}-\frac{P_{r}V_{r}}{T_{r}^{2}}\\
\frac{\partial\mathcal{R}}{\partial V_{r}} & =\frac{P_{r}}{T_{r}}+\frac{B}{V_{r}^{2}}+\frac{2C}{V_{r}^{3}}+\frac{5D}{V_{r}^{6}}-\frac{\partial\phi_{4}}{\partial V_{r}}\\
\frac{\partial\mathcal{R}}{\partial T_{r}} & =-\frac{P_{r}V_{r}}{T_{r}^{2}}-\frac{B'}{V_{r}}-\frac{C'}{V_{r}^{2}}-\frac{D'}{V_{r}^{5}}+\frac{3\phi_{4}}{T_{r}}
\end{aligned}\tag{11}
\]


dengan $B'=b_{2}/T_{r}^{2}+2b_{3}/T_{r}^{3}+3b_{4}/T_{r}^{4}$ , $C'=c_{2}/T_{r}^{2}-3c_{3}/T_{r}^{4}$ , $D'=-d_{2}/T_{r}^{2}$ . Koefisien fugasitas fluida tunggal dan turunannya terhadap temperatur adalah



<a id="eq:d-lkp-dlnfug"></a>

\[
\begin{aligned}\ln\varphi & =z-1-\ln z+\frac{B}{V_{r}}+\frac{C}{2V_{r}^{2}}+\frac{D}{5V_{r}^{5}}+E\\
\frac{d\ln\varphi}{dT_{r}} & =\frac{dz}{dT_{r}}\!\left(1-\frac{1}{z}\right)+\Big(\frac{B'}{V_{r}}-\frac{B}{V_{r}^{2}}\frac{dV_{r}}{dT_{r}}\Big)+\Big(\frac{C'}{2V_{r}^{2}}-\frac{C}{V_{r}^{3}}\frac{dV_{r}}{dT_{r}}\Big)\\
 & \quad{}+\Big(\frac{D'}{5V_{r}^{5}}-\frac{D}{V_{r}^{6}}\frac{dV_{r}}{dT_{r}}\Big)+\frac{dE}{dT_{r}}
\end{aligned}\tag{12}
\]


dengan $E=\dfrac{c_{4}}{2T_{r}^{3}\gamma}\big[\beta+1-(\beta+1+\gamma/V_{r}^{2})e^{-\gamma/V_{r}^{2}}\big]$ . Turunan campuran menginterpolasi kedua fluida, $dz_{m}/dT_{r}=dz^{(s)}/dT_{r}+(w_{m}/w_{h})(dz^{(h)}/dT_{r}-dz^{(s)}/dT_{r})$ dan demikian pula untuk $d\ln\varphi_{m}/dT_{r}$ , dan turunan komponen dirakit sebagai



<a id="eq:d-lkp-dT"></a>

\[
\frac{\partial\ln\varphi_{i}}{\partial T}=\frac{1}{T_{cm}}\frac{d\ln\varphi_{m}}{dT_{r}}+S_{i}^{a}\!\left(\frac{\hat{H}}{T^{2}}-\frac{1}{T}\frac{d\hat{H}}{dT}\right)+\frac{S_{i}^{b}}{P_{cm}T_{cm}}\frac{dz_{m}}{dT_{r}}-\frac{S_{i}^{c}}{T_{cm}}\frac{d}{dT_{r}}\!\Big(\tfrac{\partial\ln\varphi_{m}}{\partial w_{m}}\Big)\tag{13}
\]


Turunan simpangan entalpi tereduksi adalah satu-satunya unsur non-analitik dan diambil dengan beda hingga pusat yang rapat. Turunan terhadap komposisi mendiferensialkan ekspresi fugasitas yang sama melalui aturan pencampuran pseudo-kritis. Karena aturan tersebut masuk baik secara langsung maupun melalui fungsi keadaan berkesesuaian, beberapa suku campuran juga diambil dengan beda hingga, sehingga paket ini menggunakan turunan komposisi hibrida.

