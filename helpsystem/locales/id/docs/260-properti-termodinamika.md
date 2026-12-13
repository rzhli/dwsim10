# Properti Termodinamika

#### Perhitungan Kesetimbangan Fasa

Pada kesetimbangan uap–cair (VLE), fugasitas setiap komponen sama di semua fasa yang berdampingan :



<a id="eq:elv1"></a>

\[
f_{i}^{L}=f_{i}^{V}\tag{1}
\]


Fugasitas komponen dalam campuran bergantung pada suhu, tekanan, dan komposisi. Untuk menghubungkan $f_{i}^{V}$ dengan variabel-variabel ini, koefisien fugasitas didefinisikan sebagai



\[
\phi_{i}=\frac{f_{i}^{V}}{y_{i}P},
\]


yang dapat dihitung dari data PVT, yang umumnya diperoleh dari persamaan keadaan. Untuk campuran gas ideal, $\phi_{i}=1$ .

Fugasitas komponen ke- $i$ pada fasa cair berhubungan dengan komposisi fasa tersebut melalui koefisien aktivitas $\gamma_{i}$ , yang sendirinya berhubungan dengan $x_{i}$ dan fugasitas keadaan standar $f_{i}^{0}$ melalui



\[
\gamma_{i}=\frac{f_{i}^{L}}{x_{i}f_{i}^{0}}.
\]


Fugasitas keadaan standar $f_{i}^{0}$ adalah fugasitas komponen murni $i$ pada suhu sistem dan tekanan serta komposisi acuan. Di DWSIM, fugasitas keadaan standar setiap komponen diambil sebagai fugasitas cairan murni pada suhu dan tekanan sistem (konvensi Lewis–Randall).

Jika Persamaan Keadaan dipakai untuk menghitung kesetimbangan, fugasitas komponen ke- $i$ pada fasa cair dihitung dengan



\[
\phi_{i}=\frac{f_{i}^{L}}{x_{i}P},
\]


dengan koefisien fugasitas $\phi_{i}$ dihitung oleh EOS, sama seperti untuk komponen yang sama pada fasa uap.

Koefisien fugasitas komponen ke- $i$ baik pada fasa cair maupun fasa uap diperoleh dari Persamaan Keadaan yang sama melalui ekspresi berikut


\[
\begin{eqnarray}
RT\ln\phi_{i}^{L} & = & \intop_{V^{L}}^{\infty}\left[\left(\frac{\partial P}{\partial n_{i}}\right)_{T,V,n_{j}}-\frac{RT}{V}\right]dV-RT\ln Z^{L},
\end{eqnarray}
\]


\[
RT\ln\phi_{i}^{V}=\intop_{V^{V}}^{\infty}\left[\left(\frac{\partial P}{\partial n_{i}}\right)_{T,V,n_{j}}-\frac{RT}{V}\right]dV-RT\ln Z^{V},
\]


dengan faktor kompresibilitas $Z$ diberikan oleh



\[
Z^{L}=\frac{PV^{L}}{RT}
\]


\[
Z^{V}=\frac{PV^{V}}{RT}
\]


##### Model Perhitungan Koefisien Fugasitas

###### *Persamaan Keadaan Peng-Robinson* {#persamaan-keadaan-peng-robinson-.unnumbered}

Persamaan Peng–Robinson (PR) adalah persamaan keadaan kubik yang menghubungkan suhu, tekanan, dan volume molar untuk komponen murni dan campuran. Persamaan keadaan kubik adalah model paling sederhana yang mampu merepresentasikan fasa cair dan fasa uap sekaligus. EOS PR ditulis sebagai


<a id="eq:PR"></a>

\[
P=\frac{RT}{(V-b)}-\frac{a(T)}{V(V+b)+b(V-b)}\tag{2}
\]








dengan

$P$ tekanan

$R$ konstanta gas universal

$v$ volume molar

$b$ parameter kovolume (berhubungan dengan ukuran molekul)

$a$ parameter tarik-menarik (berhubungan dengan gaya antarmolekul)



Untuk zat murni, parameter $a$ dan $b$ diberikan oleh:



\[
a(T)=[1+(0.37464+1.54226\omega-0.26992\omega^{2})(1-T_{r}^{(1/2)})]^{2}0.45724(R^{2}T_{c}^{2})/P_{c}
\]




\[
b=0.07780(RT_{c})/P_{c}
\]








dengan

$\omega$ faktor asentrik

$T_{c}$ suhu kritis

$P_{c}$ tekanan kritis

$T_{r}$ suhu tereduksi, $T/Tc$



Untuk campuran, Persamaan[2](#eq:PR) diterapkan dengan parameter rata-rata campuran $a_{m}$ dan $b_{m}$ yang dihitung dari aturan pencampuran satu fluida van der Waals:



<a id="eq:mixrule1"></a>

\[
a_{m}=\sum_{i}\sum_{j}x_{i}x_{j}\sqrt{(a_{i}a_{j})}(1-k_{ij})\tag{3}
\]




<a id="eq:mixrule2"></a>

\[
b_{m}=\sum_{i}x_{i}b_{i}\tag{4}
\]








dengan

$x_{i,j}$ fraksi molar komponen $i$ atau $j$ dalam fasa (cair atau uap)

$a_{i,j}$ konstanta $a$ komponen $i$ atau $j$

$b_{i,j}$ konstanta $b$ komponen $i$ atau $j$

$k_{ij}$ parameter interaksi biner untuk pasangan $i$ – $j$ (disesuaikan dengan data VLE eksperimen)



> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Parameter interaksi biner yang dipakai DWSIM dimuat dari databank (file) dan dapat diubah pada jendela konfigurasi Paket Properti (Property Package*).</span> |
> |:---|:--:|

Koefisien fugasitas yang diperoleh dari EOS Peng–Robinson diberikan oleh



\[
\ln\dfrac{f_{i}}{x_{i}P}=\frac{b_{i}}{b_{m}}\left(Z-1\right)-\ln\left(Z-B\right)-\frac{A}{2\sqrt{2}B}\left(\frac{\sum_{k}x_{k}a_{ki}}{a_{m}}-\frac{b_{i}}{b_{m}}\right)\ln\left(\frac{Z+2,414B}{Z-0,414B}\right),
\]


dengan $Z$ adalah faktor kompresibilitas fasa (cair atau uap), yang diperoleh dengan menyelesaikan polinomial kubik yang diturunkan dari Persamaan [2](#eq:PR),



<a id="eq:PR_Z"></a>

\[
Z^{3}-(1-B)Z^{2}+(A-3B^{2}-2B)Z-(AB-B^{2}-2B)=0,\tag{5}
\]




\[
A=\frac{a_{m}P}{R^{2}T^{2}}
\]




\[
B=\frac{b_{m}P}{RT}
\]




\[
Z=\frac{PV}{RT}
\]


###### *Persamaan Keadaan Peng-Robinson (1978)* {#persamaan-keadaan-peng-robinson-1978-.unnumbered}

Versi 1978 dari EOS PR memperkenalkan modifikasi pada suku $a$ :

Jika $\omega_{i}\leq0.491$ :



\[
c_{i}=0.37464+1.5422\omega_{i}-0.26992\omega_{i}^{2}
\]


Jika tidak:



\[
c_{i}=0.379642+1.48503\omega_{i}-0.164423\omega{}_{i}^{2}+0.016666\omega_{i}^{3}
\]




\[
a_{i}=[1+c_{i}(1-T_{r}^{(1/2)})]^{2}0.45724(R^{2}T_{c}^{2})/P_{c}
\]


###### *Persamaan Keadaan Soave-Redlich-Kwong* {#persamaan-keadaan-soave-redlich-kwong-.unnumbered}

Persamaan Soave-Redlich-Kwong juga merupakan persamaan keadaan kubik dalam volume,



<a id="eq:SRK"></a>

\[
P=\frac{RT}{(V-b)}-\frac{a(T)}{V(V+b)},\tag{6}
\]


Parameter $a$ dan $b$ diberikan oleh:



\[
a(T)=[1+(0.48+1.574\omega-0.176\omega^{2})(1-T_{r}^{(1/2)})]^{2}0.42747(R^{2}T_{c}^{2})/P_{c}
\]




\[
b=0.08664(RT_{c})/P_{c}
\]


Persamaan [3](#eq:mixrule1) dan [4](#eq:mixrule2) dipakai untuk menghitung parameter campuran. Fugasitas dihitung dengan



\[
\ln\dfrac{f_{i}}{x_{i}P}=\frac{b_{i}}{b_{m}}\left(Z-1\right)-\ln\left(Z-B\right)-\frac{A}{B}\left(\frac{\sum_{k}x_{k}a_{ki}}{a_{m}}-\frac{b_{i}}{b_{m}}\right)\ln\left(\frac{Z+B}{Z}\right)
\]


Faktor kompresibilitas fasa $Z$ diperoleh dari persamaan [6](#eq:SRK),



<a id="eq:SRK_Z"></a>

\[
Z^{3}-Z^{2}+(A-B-B^{2})Z-AB=0,\tag{7}
\]




\[
A=\frac{a_{m}P}{R^{2}T^{2}}
\]




\[
B=\frac{b_{m}P}{RT}
\]




\[
Z=\frac{PV}{RT}
\]


Persamaan [5](#eq:PR_Z) dan [7](#eq:SRK_Z), pada kondisi suhu dan tekanan rendah, dapat memberikan tiga akar untuk $Z$ . Dalam hal ini, jika properti cairan sedang dihitung, akar terkecil dipakai. Jika fasanya uap, akar terbesar dipakai. Akar yang tersisa tidak memiliki arti fisik; pada suhu dan tekanan tinggi (kondisi di atas titik pseudokritis), persamaan [5](#eq:PR_Z) dan [7](#eq:SRK_Z) hanya memberikan satu akar real.

###### *Peng-Robinson dengan Translasi Volume* {#peng-robinson-dengan-translasi-volume-.unnumbered}

Translasi volume mengatasi kekurangan persamaan keadaan kubik dua parameter yang sudah dikenal: prediksi volume molar cairan yang tidak akurat. Konstanta khusus komponen dikurangkan dari volume molar hasil perhitungan EOS:



\[
v=v^{EOS}-c,
\]


dengan $v=$ volume molar terkoreksi, $v^{EOS}=$ volume hasil perhitungan EOS, dan $c=$ konstanta khusus komponen. Pergeseran volume ini setara dengan memasukkan parameter ketiga ke dalam EOS, tetapi memiliki sifat penting bahwa kondisi kesetimbangan fasa (kesamaan fugasitas) tidak berubah.

Telah ditunjukkan pula bahwa VLE multikomponen tidak berubah dengan memasukkan suku pergeseran volume *c* sebagai rata-rata fraksi mol,



\[
v_{L}=v_{L}^{EOS}-\sum x_{i}c_{i}
\]


Translasi volume dapat diterapkan pada persamaan keadaan kubik dua parameter mana pun, yang secara substansial mengurangi kesalahan prediksi densitas cairan yang melekat pada semua model semacam itu .

###### *Peng-Robinson-Stryjek-Vera* {#peng-robinson-stryjek-vera-.unnumbered}







PRSV1



Modifikasi pada suku tarik-menarik dalam persamaan keadaan Peng-Robinson yang dipublikasikan Stryjek dan Vera pada 1986 (PRSV) secara signifikan meningkatkan akurasi model dengan memperkenalkan parameter komponen murni yang dapat disesuaikan dan dengan memodifikasi kecocokan polinomial faktor asentrik.

Modifikasinya adalah:



\[
\kappa=\kappa_{0}+\kappa_{1}\left(1+T_{r}^{0.5}\right)\left(0.7-T_{r}\right)
\]




\[
\kappa_{0}=0.378893+1.4897153\,\omega-0.17131848\,\omega^{2}+0.0196554\,\omega^{3}
\]


dengan $\kappa_{1}$ adalah parameter komponen murni yang dapat disesuaikan. Stryjek dan Vera mempublikasikan parameter komponen murni untuk banyak senyawa yang menarik bagi industri dalam artikel jurnal aslinya.







PRSV2



Modifikasi berikutnya yang dipublikasikan pada 1986 (PRSV2) meningkatkan lebih lanjut akurasi model dengan memperkenalkan dua parameter komponen murni tambahan pada modifikasi suku tarik-menarik sebelumnya.

Modifikasinya adalah:



\[
\kappa=\kappa_{0}+\left[\kappa_{1}+\kappa_{2}\left(\kappa_{3}-T_{r}\right)\left(1-T_{r}^{0}.5\right)\right]\left(1+T_{r}^{0.5}\right)\left(0.7-T_{r}\right)
\]




\[
\kappa_{0}=0.378893+1.4897153\,\omega-0.17131848\,\omega^{2}+0.0196554\,\omega^{3}
\]


dengan $\kappa_{1}$ , $\kappa_{2}$ , dan $\kappa_{3}$ adalah parameter komponen murni yang dapat disesuaikan.

PRSV2 sangat menguntungkan untuk perhitungan VLE. Meskipun PRSV1 memang menawarkan keunggulan dibandingkan model Peng-Robinson untuk menggambarkan perilaku termodinamika, secara umum ia masih belum cukup akurat untuk perhitungan kesetimbangan fasa. Perilaku sangat non-linear dari metode perhitungan kesetimbangan fasa cenderung memperbesar kesalahan yang jika tidak demikian cukup kecil untuk diterima. Karena itu disarankan agar PRSV2 dipakai untuk perhitungan kesetimbangan ketika menerapkan model-model ini pada desain. Namun, setelah keadaan kesetimbangan ditentukan, nilai termodinamika spesifik fasa pada kesetimbangan dapat ditentukan oleh salah satu dari beberapa model yang lebih sederhana dengan tingkat akurasi yang wajar.

##### Model Chao-Seader dan Grayson-Streed

Chao-Seader () dan Grayson-Streed () adalah model semi-empiris yang lebih tua. Korelasi Grayson-Streed merupakan perluasan metode Chao-Seader dengan penerapan khusus untuk hidrogen. Di DWSIM, hanya nilai kesetimbangan yang dihasilkan korelasi ini yang dipakai dalam perhitungan. Metode Lee-Kesler dipakai untuk menentukan entalpi dan entropi fasa cair dan uap.

###### *Chao Seader* {#chao-seader-.unnumbered}

Metode ini berlaku untuk sistem hidrokarbon berat pada tekanan di bawah 10 342 kPa (1 500 psia) dan suhu antara -18 °C dan 260 °C.

###### *Grayson Streed* {#grayson-streed-.unnumbered}

Direkomendasikan untuk mensimulasikan sistem hidrokarbon berat dengan kandungan hidrogen tinggi.

##### Model Perhitungan Koefisien Aktivitas Fasa Cair

Koefisien aktivitas $\gamma_{i}$ mengukur penyimpangan komponen $i$ dalam fasa cair dari perilaku larutan ideal (hukum Raoult). Pada larutan ideal, entalpi pencampuran adalah nol dan semua interaksi antarmolekul identik; koefisien aktivitas sama dengan satu untuk setiap komponen. Campuran non-ideal membutuhkan $\gamma_{i}\neq1$ untuk mengoreksi konsentrasi efektif. Koefisien aktivitas secara formal didefinisikan sebagai



\[
\gamma_{i}=[\frac{\partial(nG^{E}/RT)}{\partial n{}_{i}}]_{P,T,n_{j\neq i}}
\]


dengan $G^{E}$ menyatakan energi Gibbs ekses larutan cair, yang merupakan ukuran seberapa jauh larutan dari perilaku ideal. Untuk larutan ideal, $\gamma_{i}$ = 1. Ekspresi untuk $G^{E}/RT$ memberikan nilai koefisien aktivitas.

###### *Model UNIQUAC dan UNIFAC* {#model-uniquac-dan-unifac-.unnumbered}

Model UNIQUAC (Universal Quasi-Chemical) menyatakan energi Gibbs ekses tanpa dimensi $g\equiv G^{E}/RT$ sebagai jumlah dua kontribusi: suku kombinatorial $g^{C}$ yang memperhitungkan perbedaan ukuran dan bentuk molekul, dan suku residual $g^{R}$ yang memperhitungkan interaksi energetik antarmolekul:



\[
g\equiv g^{C}+g^{R}
\]


Fungsi $g^{C}$ hanya memuat parameter spesies murni, sedangkan fungsi $g^{R}$ memuat dua parameter biner untuk setiap pasangan molekul. Untuk sistem multikomponen,


\[
g^{C}=\sum_{i}x_{i}\ln\phi_{i}/x_{i}+5\sum_{i}q_{i}x_{i}\ln\theta_{i}/\phi_{i}
\]


dan



\[
g^{R}=-\sum_{i}q_{i}x_{i}\ln(\sum_{j}\theta_{j}\tau_{j}i)
\]


dengan



\[
\phi_{i}\equiv(x_{i}r_{i})/(\sum_{j}x_{j}r_{j})
\]


dan



\[
\theta_{i}\equiv(x_{i}q_{i})/(\sum_{j}x_{j}q_{j})
\]


Subskrip $i$ menunjukkan spesies, dan $j$ adalah indeks yang mewakili semua spesies, termasuk $i$ . Semua penjumlahan dilakukan atas semua spesies. Perhatikan bahwa $\tau_{ij}\neq\tau_{ji}$ . Jika $i=j$ , $\tau_{ii}=\tau_{jj}=1$ . Dalam persamaan ini, $r_{i}$ (volume molekul relatif) dan $q_{i}$ (luas permukaan molekul relatif) adalah parameter spesies murni. Pengaruh suhu pada $g$ masuk melalui parameter $\tau_{ij}$ , yang bergantung pada suhu:



\[
\tau_{ij}=\exp(u_{ij}-u_{jj})/RT
\]


Dengan cara ini, parameter UNIQUAC adalah nilai $(u_{ij}-u_{jj})$ .

Ekspresi untuk $\gamma_{i}$ diperoleh melalui penerapan relasi berikut:



<a id="eq:gamaiuniquac"></a>

\[
\ln\gamma_{i}=\left[\partial(nG^{E}/RT)/\partial n_{i}\right]{}_{(P,T,n_{j\neq i})}\tag{8}
\]


Hasilnya diwakili oleh persamaan berikut:



\[
\ln\gamma_{i}=\ln\gamma_{i}^{C}+\ln\gamma_{i}^{R}
\]




<a id="eq:gic"></a>

\[
\ln\gamma_{i}^{C}=1-J_{i}+\ln J_{i}-5q_{i}(1-J_{i}/L_{i}+\ln J_{i}/L_{i})\tag{9}
\]




<a id="eq:ric"></a>

\[
\ln\gamma_{i}^{R}=q_{i}(1-\ln s_{i}-\sum_{j}\theta_{j}\tau_{ij}/s_{j})\tag{10}
\]


dengan



<a id="eq:ji"></a><a id="eq:li"></a>

\[
\begin{eqnarray}
J_{i}=r_{i}/(\sum_{j}r_{j}x_{j})\tag{11}\\
L=q_{i}/(\sum_{j}q_{j}x_{j})\tag{12}
\end{eqnarray}
\]




\[
s_{i}=\sum_{l}\theta_{l}\tau_{li}
\]


Sekali lagi subskrip $i$ menunjukkan spesies, $j$ dan $l$ adalah indeks yang mewakili semua spesies, termasuk $i$ . Semua penjumlahan dilakukan atas semua spesies, dan $\tau_{ij}=1$ untuk $i=j$ . Nilai parameter $(u_{ij}-u_{jj})$ diperoleh dengan regresi data VLE/LLE biner.

Metode UNIFAC untuk memperkirakan koefisien aktivitas bergantung pada konsep bahwa campuran cair dapat dipandang sebagai larutan molekulnya sendiri. Satuan struktural ini disebut subgrup. Keunggulan terbesar metode ini adalah bahwa sejumlah kecil subgrup dapat dikombinasikan untuk membentuk sangat banyak molekul.

Koefisien aktivitas tidak hanya bergantung pada properti subgrup, tetapi juga pada interaksi antara grup-grup ini. Subgrup yang serupa dikaitkan dengan satu grup utama, seperti “CH2”, “OH”, “ACH” dan seterusnya; penamaan grup utama hanya bersifat deskriptif. Semua subgrup yang termasuk dalam grup utama yang sama dianggap identik terhadap interaksi antargrup. Akibatnya, parameter yang mencirikan interaksi antargrup diidentifikasi dengan pasangan grup utama.

Metode UNIFAC didasarkan pada persamaan UNIQUAC, tempat koefisien aktivitas diberikan oleh persamaan [8](#eq:gamaiuniquac). Jika diterapkan pada larutan grup, persamaan [9](#eq:gic) dan [10](#eq:ric) ditulis dalam bentuk:



\[
\ln\gamma_{i}^{C}=1-J_{i}+\ln J_{i}-5q_{i}(1-J_{i}/L_{i}+\ln J_{i}/L_{i})
\]




\[
\ln\gamma_{i}^{R}=q_{i}(1-\sum_{k}(\theta_{k}\beta_{ik}/s_{k})-e_{ki}ln\beta_{ik}/s_{k})
\]


Parameter $J_{i}$ dan $L_{i}$ tetap diberikan oleh pers. [11](#eq:ji) dan [12](#eq:li). Selain itu, definisi berikut berlaku:


\[
r_{i}=\sum_{k}\nu_{k}^{(i)}R_{k}
\]




\[
q_{i}=\sum_{k}\nu_{k}^{(i)}Q_{k}
\]




\[
e_{ki}=(\nu_{k}^{(i)}Q_{k})/q_{i}
\]




\[
\beta_{ik}=\sum_{m}e_{mk}\tau_{mk}
\]




\[
\theta_{k}=(\sum_{i}x_{i}q_{i}e_{ki})/(\sum_{i}x_{j}q_{j})
\]




\[
s_{k}=\sum_{m}\theta_{m}\tau_{mk}
\]




\[
s_{i}=\sum_{l}\theta_{l}\tau_{li}
\]




\[
\tau_{mk}=\exp(-a_{mk})/T
\]


Subskrip $i$ menunjukkan spesies, dan $j$ adalah indeks yang berjalan melalui semua spesies. Subskrip $k$ menunjukkan subgrup, dan $m$ adalah indeks yang berjalan melalui semua subgrup. Parameter $\nu_{k}^{(i)}$ adalah jumlah subgrup $k$ dalam satu molekul spesies $i$ . Nilai parameter subgrup $R_{k}$ dan $Q_{k}$ serta parameter interaksi $-a_{mk}$ diperoleh dari literatur.

###### ***Model UNIFAC Termodifikasi (Dortmund)*** {#model-unifac-termodifikasi-dortmund-.unnumbered}

Model UNIFAC, meskipun banyak dipakai dalam berbagai penerapan, memiliki beberapa keterbatasan yang, dalam cara tertentu, melekat pada modelnya. Beberapa keterbatasan tersebut adalah:

1.  UNIFAC tidak dapat membedakan beberapa jenis isomer.

2.  Pendekatan $\gamma-\phi$ membatasi pemakaian UNIFAC untuk penerapan di bawah rentang tekanan 10-15 atm.

3.  Suhu dibatasi dalam rentang sekitar 275-425 K.

4.  Gas tidak terkondensasi dan komponen superkritis tidak termasuk.

5.  Efek kedekatan tidak diperhitungkan.

6.  Parameter kesetimbangan cair-cair berbeda dari parameter kesetimbangan uap-cair.

7.  Polimer tidak termasuk.

8.  Elektrolit tidak termasuk.

Sebagian keterbatasan ini dapat diatasi. Ketidakpekaan terhadap beberapa jenis isomer dapat dihilangkan melalui pemilihan grup yang cermat untuk merepresentasikan molekul. Fakta bahwa parameter untuk kesetimbangan cair-cair berbeda dari parameter untuk kesetimbangan uap-cair tampaknya belum memiliki solusi teoretis saat ini. Salah satu solusinya adalah memakai data dari kedua kesetimbangan untuk menentukan parameter sebagai model UNIFAC termodifikasi. Keterbatasan pada tekanan dan suhu dapat diatasi jika model UNIFAC dipakai bersama persamaan keadaan, yang membawa serta ketergantungan pada tekanan dan suhu.

Keterbatasan model UNIFAC asli ini telah mendorong beberapa penulis mengusulkan perubahan pada bagian kombinatorial maupun residual. Untuk memodifikasi bagian kombinatorial, dasarnya adalah saran yang diberikan Kikic dkk. (1980) bahwa koreksi Staverman-Guggenheim pada suku asli Flory-Huggins sangat kecil dan, dalam kebanyakan kasus, dapat diabaikan. Akibatnya, koreksi ini dihapus secara empiris dari model UNIFAC. Di antara modifikasi tersebut, yang diusulkan Gmehling dan rekan-rekannya \[Weidlich dan Gmehling, 1986; Weidlich dan Gmehling, 1987; Gmehling dkk., 1993\], yang dikenal sebagai model UNIFAC-Dortmund, adalah salah satu yang paling menjanjikan. Pada model ini, bagian kombinatorial UNIFAC asli diganti dengan:



\[
\ln\gamma_{i}^{C}=1-J_{i}+\ln J_{i}-5q_{i}(1-J_{i}/L_{i}+\ln J_{i}/L_{i})
\]




<a id="eq:ji2"></a>

\[
\begin{eqnarray}
J_{i}=r_{i}^{3/4}/(\sum_{j}r_{j}^{3/4}x_{j})\tag{13}
\end{eqnarray}
\]


dengan besaran lainnya didefinisikan dengan cara yang sama seperti pada UNIFAC asli. Jadi, koreksi Staverman-Guggenheim diambil secara empiris dari templat. Penting untuk dicatat bahwa pada model UNIFAC-Dortmund, besaran $R_{k}$ dan $Q_{k}$ tidak lagi dihitung dari volume dan luas permukaan gaya Van der Waals, seperti yang diusulkan Bondi (1968), melainkan merupakan parameter tambahan model yang dapat disesuaikan.

Bagian residual tetap diberikan oleh larutan untuk grup, seperti pada UNIFAC asli, tetapi sekarang parameter interaksi grup dianggap bergantung pada suhu, menurut:



\[
\tau_{mk}=\exp(-a_{mk}^{(0)}+a_{mk}^{(1)}T+a_{mk}^{(2)}T^{2})/T
\]


Parameter ini harus diperkirakan dari data kesetimbangan fasa eksperimen. Gmehling dkk. (1993) menyajikan sekumpulan parameter untuk 45 grup utama, yang disesuaikan memakai data kesetimbangan uap-cair, entalpi ekses, koefisien aktivitas pada pengenceran tak hingga, dan kesetimbangan cair-cair. entalpi dan entropi cairan dan uap.

###### *Model UNIFAC Termodifikasi (NIST)* {#model-unifac-termodifikasi-nist-.unnumbered}

Model ini mirip dengan UNIFAC Termodifikasi (Dortmund), dengan parameter UNIFAC termodifikasi baru yang dilaporkan untuk 89 grup utama dan 984 interaksi grup–grup memakai data kesetimbangan fasa yang dievaluasi secara kritis, termasuk data kesetimbangan uap–cair (VLE), kesetimbangan cair–cair (LLE), kesetimbangan padat–cair (SLE), entalpi ekses (HE), koefisien aktivitas pengenceran tak hingga (AINF), dan kapasitas panas ekses (CPE). Kerangka algoritmik baru untuk penilaian kualitas data kesetimbangan fasa diterapkan untuk menilai konsistensi data dan menyaring data yang mungkin keliru. Peningkatan substansial dibandingkan versi UNIFAC sebelumnya teramati karena dimasukkannya data eksperimen dari publikasi terbaru dan pembobotan yang tepat berdasarkan prosedur penilaian kualitas. Sistem yang membutuhkan verifikasi data kesetimbangan fasa lebih lanjut diidentifikasi, yaitu yang jumlah titik data eksperimennya tidak mencukupi atau yang data yang ada saling bertentangan.

###### *Model NRTL* {#model-nrtl-.unnumbered}

Wilson (1964) menyajikan model yang menghubungkan $g^{E}$ dengan fraksi molar, yang terutama didasarkan pada pertimbangan molekuler, memakai konsep komposisi lokal. Pada dasarnya, konsep komposisi lokal menyatakan bahwa komposisi sistem di sekitar suatu molekul tidak sama dengan komposisi keseluruhan sistem, karena gaya antarmolekul.

Persamaan Wilson memberikan representasi energi bebas ekses Gibbs yang baik untuk berbagai campuran, dan sangat berguna pada larutan senyawa polar atau yang cenderung berasosiasi dalam pelarut apolar, tempat persamaan Van Laar atau Margules tidak memadai. Persamaan Wilson memiliki keunggulan mudah diperluas ke larutan multikomponen tetapi memiliki dua kekurangan: pertama, yang kurang penting, persamaannya tidak berlaku untuk sistem yang logaritma koefisien aktivitasnya, jika digambarkan sebagai fungsi *x*, menunjukkan maksimum atau minimum. Namun sistem seperti itu tidak umum. Yang kedua, sedikit lebih serius, adalah bahwa model Wilson tidak dapat memprediksi kemampucampuran terbatas, yaitu tidak berguna untuk perhitungan LLE.

Renon dan Prausnitz mengembangkan persamaan *NRTL* *(Non-Random, Two-Liquid)* berdasarkan konsep komposisi lokal tetapi, tidak seperti model Wilson, model NRTL berlaku untuk sistem dengan kemampucampuran sebagian. Persamaan modelnya adalah:



\[
\ln\gamma_{i}=\frac{\underset{j=1}{\overset{n}{\sum}}\tau_{ji}x_{j}G_{ji}}{\underset{k=1}{\overset{n}{\sum}}x_{k}G_{ki}}+\underset{j=1}{\overset{n}{\sum}}\frac{x_{j}G_{ij}}{\underset{k=1}{\overset{n}{\sum}}x_{k}G_{kj}}\left(\tau_{ij}-\frac{\underset{m=1}{\overset{n}{\sum}}\tau_{mj}x_{m}G_{mj}}{\underset{k=1}{\overset{n}{\sum}}x_{k}G_{kj}}\right),
\]




\[
G_{ij}=exp(-\tau_{ij}\alpha_{ij}),
\]




\[
\tau_{ij}=a_{ij}/RT,
\]


\
dengan







$\gamma_{i}$ Koefisien aktivitas komponen *i*

$x_{i}$ Fraksi molar komponen *i*

$a_{ij}$ Parameter interaksi antara *i-j* $(a_{ij}\neq a_{ji})$ (cal/mol)

$T$ Suhu (K)

$\alpha_{ij}$ parameter ketidakacakan untuk pasangan *i-j* $(\alpha_{ij}=\alpha_{ji})$



Arti $G_{ij}$ serupa dengan $\Lambda_{ij}$ dari persamaan Wilson, yaitu keduanya adalah parameter energi karakteristik interaksi *ij*. Parameter ini berhubungan dengan ketidakacakan campuran, yaitu bahwa komponen dalam campuran tidak terdistribusi secara acak tetapi mengikuti pola yang ditentukan oleh komposisi lokal. Jika bernilai nol, campuran sepenuhnya acak, dan persamaan tereduksi menjadi persamaan Margules dua-sufiks.

Untuk sistem ideal atau cukup ideal, model NRTL tidak menawarkan banyak keunggulan dibandingkan Van Laar dan Margules tiga-sufiks, tetapi untuk sistem yang sangat non-ideal, persamaan ini dapat memberikan representasi data eksperimen yang baik, meskipun data berkualitas baik diperlukan untuk memperkirakan ketiga parameter yang dibutuhkan.

#### Entalpi, Entropi, dan Kapasitas Panas

###### *Peng-Robinson, Soave-Redlich-Kwong* {#peng-robinson-soave-redlich-kwong-.unnumbered}

> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Nilai $H^{id}$ dihitung dari kapasitas panas gas ideal. Untuk campuran, dipakai rata-rata molar.*</span> <span class="sans-serif">*Nilai yang dihitung oleh EOS berlaku untuk fasa, terlepas dari jumlah komponen dalam campuran.*</span> |
> |:---|:--:|

Untuk persamaan keadaan kubik, entalpi, entropi, dan kapasitas panas dihitung memakai *fungsi simpangan*, yang mengukur selisih antara properti fluida nyata dan properti campuran gas ideal yang bersesuaian pada suhu dan komposisi yang sama. Fungsi simpangan didefinisikan sebagai ,



\[
\frac{H-H^{id}}{RT}=X;\:\frac{S-S^{id}}{R}=Y
\]


Nilai untuk $X$ dan $Y$ dihitung oleh EOS PR dan SRK, menurut tabel [1](#tab:Entalpia/Entropia-por-equações):\



<a id="tab:Entalpia/Entropia-por-equações"></a>



|  |  |  |
|:--:|:--:|:--:|
|  | <span class="roman">$\frac{H-H^{id}}{RT}$</span> | $\frac{S-S^{id}}{R}$ |
| PR | $Z-1-\frac{1}{2^{1,5}bRT}\left[a-T\frac{da}{dT}\right]\times$ | $\ln(Z-B)-\ln\frac{P}{P^{0}}-\frac{A}{2^{1,5}bRT}\left[\frac{T}{a}\frac{da}{dT}\right]\times$ |
|  | <span class="roman">$\times\ln\left[\frac{V+2,414b}{V+0,414b}\right]$</span> | $\times\ln\left[\frac{V+2,414b}{V+0,414b}\right]$ |
| SRK | $Z-1-\frac{1}{bRT}\left[a-T\frac{da}{dT}\right]\times$ | $\ln(Z-B)-\ln\frac{P}{P^{0}}-\frac{A}{B}\left[\frac{T}{a}\frac{da}{dT}\right]\times$ |
|  | $\times\ln\left[1+\frac{b}{V}\right]$ | $\times\ln\left[1+\frac{B}{Z}\right]$ |

Tabel 1: Perhitungan entalpi/entropi dengan EOS



> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Di DWSIM, $P_{o}$ = 1 atm.*</span> |
> |:---|:--:|

Kapasitas panas diperoleh langsung dari EOS, dengan memakai relasi termodinamika berikut:



\[
C_{p}-C_{p}^{id}=T\intop_{\infty}^{V}\left(\frac{\partial^{2}P}{\partial T^{2}}\right)dV-\frac{T(\partial P/\partial T)_{V}^{2}}{(\partial P/\partial V)_{T}}-R
\]




\[
C_{p}-C_{v}=-T\frac{\left(\frac{\partial P}{\partial T}\right)_{V}^{2}}{\left(\frac{\partial P}{\partial V}\right)_{T}}
\]


###### *Lee-Kesler* {#lee-kesler-.unnumbered}

Entalpi, entropi, dan kapasitas panas dihitung oleh model Lee-Kesler melalui persamaan berikut:



<a id="eq:LKH"></a>

\[
\frac{H-H^{id}}{RT_{c}}=T_{r}\left(Z-1-\frac{b_{2}+2b_{3}/T_{r}+3b_{4}/T_{r}^{2}}{T_{r}V_{r}}-\frac{c_{2}-3c_{3}/T_{r}^{2}}{2T_{r}V_{r}^{2}}+\frac{d_{2}}{5T_{r}V_{r}^{2}}+3E\right)\tag{14}
\]




\[
\frac{S-S^{id}}{R}+\ln\left(\frac{P}{P_{0}}\right)=\ln Z-\frac{b_{2}+b_{3}/T_{r}^{2}+2b_{4}/T_{r}^{3}}{V_{r}}-\frac{c_{1}-2c_{3}/T_{r}^{3}}{2V_{r}^{2}}+\frac{d_{1}}{5V_{r}^{5}}+2E
\]




\[
\frac{C_{v}-C_{v}^{id}}{R}=\frac{2\left(b_{3}+3b_{4}/T_{r}\right)}{T_{r}^{2}V_{r}}-\frac{3c_{3}}{T_{r}^{3}V_{r}^{2}}-6E
\]




\[
\frac{C_{p}-C_{p}^{id}}{R}=\frac{C_{v}-C_{v}^{id}}{R}-1-T_{r}\frac{\left(\frac{\partial P_{r}}{\partial T_{r}^{}}\right)_{V_{r}}^{2}}{\left(\frac{\partial P_{r}}{\partial V_{r}}\right)_{T_{r}}}
\]




\[
E=\frac{c_{4}}{2T_{r}^{3}\gamma}\left[\beta+1-\left(\beta+1+\frac{\gamma}{V_{r}^{2}}\right)\exp\left(-\frac{\gamma}{V_{r}^{2}}\right)\right]
\]


> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Metode iteratif diperlukan untuk menghitung $V_{r}$ . Pengguna harus selalu mengamati nilai yang dihasilkan DWSIM untuk mendeteksi masalah apa pun pada faktor kompresibilitas yang dihasilkan model Lee-Kesler.*</span> |
> |:---|:--:|



\[
Z=\frac{P_{r}V_{r}}{T_{r}}=1+\frac{B}{V_{r}}+\frac{C}{V_{r}^{2}}+\frac{D}{V_{r}^{5}}+\frac{c_{4}}{T_{r}^{3}V_{r}^{2}}\left(\beta+\frac{\gamma}{V_{r}^{2}}\right)\exp\left(-\frac{\gamma}{V_{r}^{2}}\right)
\]




\[
B=b_{1}-b_{2}/T_{r}-b_{3}/T_{r}^{2}-b_{4}/T_{r}^{3}
\]




\[
C=c_{1}-c_{2}/T_{r}+c_{3}/T_{r}^{3}
\]




\[
D=d_{1}+d_{2}/T_{r}
\]


Setiap properti harus dihitung berdasarkan dua fluida selain fluida utama, satu fluida sederhana dan yang lain sebagai acuan. Misalnya, untuk faktor kompresibilitas,



\[
Z=Z^{(0)}+\frac{\omega}{\omega^{(r)}}\left(Z^{(r)}-Z^{(0)}\right),
\]


dengan superskrip $(0)$ merujuk pada fluida sederhana sedangkan superskrip $(r)$ merujuk pada fluida acuan. Dengan cara ini, perhitungan properti oleh model Lee-Kesler hendaknya mengikuti urutan di bawah (contoh perhitungan entalpi):

1.  $V_{r}$ dan $Z^{(0)}$ dihitung untuk fluida sederhana pada $T_{r}$ dan $P_{r}$ fluida, memakai persamaan [14](#eq:LKH), dan dengan konstanta untuk fluida sederhana, seperti yang ditunjukkan pada tabel [2](#tab:Constantes-para-o), $(H-H^{0})/RT_{c}$ dihitung. Suku ini adalah $\left[(H-H^{0})/RT_{c}\right]^{(0)}$ . Dalam perhitungan ini, $Z$ pada persamaan [14](#eq:LKH) adalah $Z^{(0)}$ .

2.  Langkah 1 diulang, memakai $T_{r}$ dan $P_{r}$ yang sama, tetapi memakai konstanta untuk fluida acuan seperti yang ditunjukkan pada tabel [2](#tab:Constantes-para-o). Dengan nilai-nilai ini, persamaan [14](#eq:LKH) memungkinkan perhitungan $\left[(H-H^{0})/RT_{c}\right]^{(r)}$ . Pada langkah ini, $Z$ pada persamaan [14](#eq:LKH) adalah $Z^{(r)}$ .

3.  Terakhir, entalpi residual untuk fluida yang diminati ditentukan dengan



\[
\begin{eqnarray}
\left[(H-H^{0})/RT_{c}\right] & = & \left[(H-H^{0})/RT_{c}\right]^{(0)}+ \\
 &  & \frac{\omega}{\omega^{(r)}}\left(\left[(H-H^{0})/RT_{c}\right]^{(r)}-\left[(H-H^{0})/RT_{c}\right]^{(0)}\right),
\end{eqnarray}
\]


dengan $\omega^{(r)}=0,3978$ .\



<a id="tab:Constantes-para-o"></a>



|                       |                  |              |
|:---------------------:|:----------------:|:------------:|
|       Konstanta       | Fluida Sederhana | Fluida Acuan |
|       $b_{1}$       |    0.1181193     |  0.2026579   |
|       $b_{2}$       |     0.265728     |   0.331511   |
|       $b_{3}$       |     0.154790     |   0.027655   |
|       $b_{4}$       |     0.030323     |   0.203488   |
|       $c_{1}$       |    0.0236744     |  0.0313385   |
|       $c_{2}$       |    0.0186984     |  0.0503618   |
|       $c_{3}$       |       0.0        |   0.016901   |
|       $c_{4}$       |     0.042724     |   0.041577   |
| $d_{1}\times10^{4}$ |     0155488      |   0.48736    |
| $d_{2}\times10^{4}$ |     0.623689     |  0.0740336   |
|       $\beta$       |     0.65392      |    1.226     |
|      $\gamma$       |     0.060167     |   0.03754    |

Tabel 2: Konstanta untuk model Lee-Kesler



#### Kecepatan Suara

Kecepatan suara pada suatu fasa dihitung dengan persamaan berikut:



\[
c=\sqrt{\frac{K}{\rho}},
\]








dengan:

$c$ Kecepatan suara (m/s)

$K$ Modulus bulk (Pa)

$\rho$ Densitas fasa (kg/m³)



#### Koefisien Joule-Thomson

Dalam termodinamika, efek Joule–Thomson (juga dikenal sebagai efek Joule–Kelvin, efek Kelvin–Joule, atau ekspansi Joule–Thomson) menggambarkan perubahan suhu gas atau cairan nyata ketika dipaksa melewati katup atau sumbat berpori sambil tetap terinsulasi sehingga tidak ada panas yang dipertukarkan dengan lingkungan. Prosedur ini disebut proses pencekikan atau proses Joule–Thomson. Pada suhu ruang, semua gas kecuali hidrogen, helium, dan neon mendingin ketika berekspansi melalui proses Joule–Thomson. Laju perubahan suhu terhadap tekanan dalam proses Joule–Thomson adalah koefisien Joule–Thomson.

Koefisien Joule-Thomson untuk suatu fasa dihitung dengan definisi berikut:



\[
\mu=\left(\frac{\partial T}{\partial P}\right)_{H},
\]


Koefisien JT dihitung secara rigorous oleh persamaan keadaan PR dan SRK, sedangkan korelasi Goldzberg dipakai untuk semua model lain,



\[
\mu=\frac{0.0048823T_{pc}\left(18/T_{pr}^{2}-1\right)}{P_{pc}C_{p}\gamma},
\]


untuk gas, dan



\[
\mu=-\frac{1}{\rho C_{p}},
\]


untuk cairan.

