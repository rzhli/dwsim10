# Chao-Seader dan Grayson-Streed

Keduanya adalah korelasi semi-empiris dan bukan persamaan keadaan, dan keduanya eksplisit terhadap temperatur: pada sisi cairan tidak ada akar kubik yang harus dilacak dan tidak ada iterasi yang harus diurai, sehingga turunannya adalah yang paling langsung dalam lampiran ini. Koefisien fugasitas cairan adalah hasil kali suku komponen murni dan koefisien aktivitas larutan teratur,



<a id="eq:d-cs-phi"></a>

\[
\varphi_{i}^{L}=\nu_{i}\,\gamma_{i},\qquad\log_{10}\nu_{i}=\log_{10}\nu_{i}^{(0)}+\omega_{i}^{\mathrm{CS}}\log_{10}\nu_{i}^{(1)}\tag{1}
\]


dengan $\log_{10}\nu_{i}^{(0)}$ adalah polinomial dalam temperatur tereduksi $T_{r,i}$ dengan suku ekor yang bergantung pada tekanan, $\log_{10}\nu_{i}^{(1)}$ adalah polinomial kedua dalam $T_{r,i}$ saja, dan $\omega_{i}^{\mathrm{CS}}$ adalah faktor asentrik Chao-Seader. Besaran terakhir itu ditabulasikan terpisah dari faktor asentrik biasa dan keduanya tidak boleh saling ditukar: menggantikan satu dengan yang lain tidak mengubah koefisien fugasitas itu sendiri tetapi menimbulkan galat sistematis puluhan persen pada turunan cairan saja, yang persis merupakan jenis cacat yang harus ditangkap oleh verifikasi terhadap beda hingga. Dengan mendiferensialkan suku demi suku dan mengonversi dari logaritma desimal,



<a id="eq:d-cs-dnudt"></a>

\[
\frac{\partial\ln\nu_{i}}{\partial T}=\frac{\ln10}{T_{c,i}}\left(\frac{d\log_{10}\nu_{i}^{(0)}}{dT_{r,i}}+\omega_{i}^{\mathrm{CS}}\frac{d\log_{10}\nu_{i}^{(1)}}{dT_{r,i}}\right)\tag{2}
\]


Koefisien aktivitas adalah ekspresi larutan teratur $\ln\gamma_{i}=V_{i}\left(\delta_{i}-\bar{\delta}\right)^{2}/(RT)$ , dengan $\bar{\delta}=\sum_{j}x_{j}V_{j}\delta_{j}\big/\sum_{j}x_{j}V_{j}$ . Volume molar dan parameter kelarutan diambil sebagai konstanta, sehingga seluruh ketergantungan pada temperatur berada di $1/T$ dan



<a id="eq:d-cs-dgammadt"></a>

\[
\frac{\partial\ln\gamma_{i}}{\partial T}=-\frac{\ln\gamma_{i}}{T}\tag{3}
\]


Fasa uap pada kedua korelasi adalah Redlich-Kwong, dan dua sifat persamaan tersebut melakukan sebagian besar pekerjaan. Pertama, $a_{i}\propto T^{-1/2}$ sementara $b_{i}$ konstan, sehingga $a_{m}$ campuran mewarisi pangkat yang sama dan



<a id="eq:d-cs-dabdt"></a>

\[
\frac{\partial A}{\partial T}=-\frac{5A}{2T},\qquad\frac{\partial B}{\partial T}=-\frac{B}{T}\tag{4}
\]


Kedua, rasio $a_{i}/a_{m}$ yang muncul di bawah akar kuadrat pada ekspresi fugasitas sama sekali tidak bergantung pada temperatur, karena $T^{-1/2}$ saling menghilangkan secara tepat antara pembilang dan penyebut. Dengan menuliskan suku fugasitas yang membawanya sebagai $t_{i}=(A/B)\left(b_{i}/b_{m}-2\sqrt{a_{i}/a_{m}}\right)$ , isi kurung hanyalah komposisi dan hanya $A/B$ yang berubah, sehingga diperoleh $\partial t_{i}/\partial T=-3t_{i}/(2T)$ dalam satu langkah. Turunan kompresibilitas mengikuti diferensiasi implisit dari persamaan kubik tepat seperti pada bagian sebelumnya, diambil pada akar yang sama dengan yang dipilih rutin fugasitas.

Hanya turunan terhadap temperatur yang tersedia untuk kedua paket ini, sedangkan turunan terhadap komposisi kembali menggunakan beda hingga.

