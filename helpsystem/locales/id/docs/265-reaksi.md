# Reaksi

DWSIM mendukung reaksi kimia melalui Pengelola Reaksi Kimia (*Chemical Reactions Manager*). Tiga jenis reaksi tersedia bagi pengguna:







Konversi, tempat Anda harus menentukan konversi (%) reagen pembatas sebagai fungsi suhu

Kesetimbangan, tempat Anda harus menentukan konstanta kesetimbangan (K) sebagai fungsi suhu, nilai konstan, atau dihitung dari energi bebas Gibbs reaksi ( $\Delta G/R$ ). Orde reaksi komponen diperoleh dari koefisien stoikiometri.

Kinetik, tempat Anda sebaiknya menentukan faktor frekuensi (A) dan energi aktivasi (E) untuk reaksi maju (opsional untuk reaksi balik), termasuk orde reaksi (maju dan balik) setiap komponen.



Untuk setiap reaksi kimia perlu ditentukan koefisien stoikiometri senyawa dan senyawa basis, yang harus berupa reaktan. Komponen basis ini dipakai sebagai acuan untuk menghitung kalor reaksi.

#### Reaksi Konversi

Pada reaksi konversi diasumsikan bahwa pengguna memiliki informasi tentang konversi salah satu reaktan sebagai fungsi suhu. Dengan mengetahui konversi dan koefisien stoikiometri, jumlah komponen lain dalam reaksi dapat dihitung.

Tinjau reaksi kimia berikut:



\[
aA+bB\rightarrow cC,
\]


\
dengan *a*, *b* dan *c* adalah koefisien stoikiometri reaktan dan produk, secara berurutan. *A* adalah reaktan pembatas dan *B* berlebih. Jumlah setiap komponen pada akhir reaksi kemudian dapat dihitung dari hubungan stoikiometri berikut:



\[
\begin{eqnarray}
N_{A} & = & N_{A_{0}}-N_{A_{0}}X_{A}\\
N_{B} & = & N_{B_{0}}-\frac{b}{a}N_{A_{0}}X_{A}\\
N_{C} & = & N_{C_{0}}+\frac{c}{a}(N_{A_{0}}X_{A})
\end{eqnarray}
\]


\
dengan $N_{A,B,C}$ adalah jumlah molar komponen pada akhir reaksi, $N_{A_{0},B_{0},C_{0}}$ adalah jumlah molar komponen pada awal reaksi, dan $X_{A}$ adalah konversi reaktan basis *A*.

#### Reaksi Kesetimbangan

Pada reaksi kesetimbangan, jumlah setiap komponen pada kesetimbangan berhubungan dengan konstanta kesetimbangan melalui hubungan berikut:



\[
K=\underset{j=1}{\overset{n}{\prod}}(q_{j})^{\nu_{j}},
\]


\
dengan *K* adalah konstanta kesetimbangan, *q* adalah basis komponen (tekanan parsial pada fasa uap atau aktivitas pada fasa cair), $\nu$ adalah koefisien stoikiometri komponen *j* dan *n* adalah jumlah komponen dalam reaksi.

Konstanta kesetimbangan dapat diperoleh melalui tiga cara berbeda. Pertama, menganggapnya sebagai konstanta, kedua, menganggapnya sebagai fungsi suhu, dan terakhir menghitungnya secara otomatis dari energi bebas Gibbs pada suhu reaksi. Dua metode pertama membutuhkan masukan pengguna.

##### Metode penyelesaian

Untuk setiap reaksi yang berlangsung paralel dalam sistem, kita dapat mendefinisikan $\xi$ sebagai *perkembangan reaksi*, sehingga jumlah molar setiap komponen pada kesetimbangan diperoleh dari hubungan berikut:



\[
N_{j}=N_{j_{0}}+\underset{i}{\sum}\nu_{ij}\xi_{i},
\]


\
dengan $\xi_{i}$ adalah koordinat reaksi *i* dan $\nu_{ij}$ adalah koefisien stoikiometri komponen *j* pada reaksi *i*. Dengan mendefinisikan fraksi molar komponen *i* sebagai $x_{j}=n_{j}/n_{t}$ , dengan $n_{t}$ adalah jumlah total mol, termasuk inert, kita memperoleh ekspresi berikut untuk setiap reaksi *i*:



\[
f_{i}(\xi)=\underset{i}{\sum}\ln(x_{i})-\ln(K_{i})=0,
\]


\
dengan sistem persamaan F dapat diselesaikan dengan mudah memakai metode Newton-Raphson .

#### Reaksi Kinetik

Reaksi kinetik didefinisikan oleh parameter persamaan Arrhenius (faktor frekuensi dan energi aktivasi) baik untuk orde maju maupun orde balik. Misalkan kita memiliki reaksi kinetik berikut:



\[
aA+bB\rightarrow cC+dD
\]


\
Laju reaksi untuk komponen *A* dapat didefinisikan sebagai



\[
r_{A}=k[A][B]-k'[C][D]
\]


dengan



\[
\begin{eqnarray}
k & = & A\exp\left(-E/RT\right)\\
k' & = & A'\exp\left(-E'/RT\right)
\end{eqnarray}
\]


Reaksi kinetik dipakai pada Reaktor Plug-Flow (PFR) dan Reaktor Tangki Berpengaduk Kontinu (CSTR). Pada reaktor tersebut, hubungan antara konsentrasi molar dan laju reaksi diberikan oleh



\[
F_{A}=F_{A_{0}}+\intop^{V}r_{A}dV,
\]


\
dengan $F_{A}$ adalah laju alir molar komponen *A* dan *V* adalah volume reaktor.

