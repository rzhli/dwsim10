# Model Aktivitas Elektrolit

Model elektrolit menambahkan kontribusi elektrostatik dan, dalam penggunaannya, dikopel dengan kesetimbangan spesiasi kimia yang itu sendiri diselesaikan dengan iterasi Newton. Turunan koefisien aktivitas analitik melayani dua pengguna. Yang pertama adalah solver spesiasi tersebut, yang menerima Jacobian eksak sebagai pengganti pembangunan ulang seluruh model dengan beda hingga pada setiap iterasi. Yang kedua adalah paket properti itu sendiri: turunan koefisien aktivitas dirakit menjadi turunan nilai K, yang dibutuhkan oleh solver kolom rigorus, dan dijelaskan pada subbagian terakhir di bawah ini.

#### UNIQUAC Diperluas (*Extended UNIQUAC*)

Koefisien aktivitas adalah suku kombinatorial dan residual UNIQUAC (seperti di atas) ditambah suku elektrostatik Debye-Huckel. Bagian residual menggunakan $\psi_{ji}=\exp\!\big[-(u_{ji}-u_{ii})/T\big]$ dengan $u_{ij}(T)=u_{ij}^{0}+u_{ij}^{T}(T-298.15)$ , sehingga, dengan menuliskan $\Delta u_{ji}=u_{ji}-u_{ii}$ dan $\Delta u_{ji}^{T}=u_{ji}^{T}-u_{ii}^{T}$ ,



<a id="eq:d-exu-dpsidt"></a>

\[
\frac{\partial\psi_{ji}}{\partial T}=\psi_{ji}\!\left(-\frac{\Delta u_{ji}^{T}}{T}+\frac{\Delta u_{ji}}{T^{2}}\right)\tag{1}
\]


yang memasok turunan residual UNIQUAC terhadap temperatur yang diberikan di atas. Suku Debye-Huckel linear terhadap parameter $A(T)$ , sehingga $\ln\gamma_{i}^{\mathrm{DH}}=A(T)f_{i}(I_{x})$ dan $\partial\ln\gamma_{i}^{\mathrm{DH}}/\partial T=(A'(T)/A(T))\ln\gamma_{i}^{\mathrm{DH}}$ . Di sini $I_{x}=\tfrac{1}{2}\sum_{k}m_{k}z_{k}^{2}$ adalah kekuatan ionik berbasis molalitas, $m_{k}=x_{k}/(x_{w}M_{w})$ , dan, dengan $s=\sqrt{I_{x}}$ , $b=1.5$ , $\beta=1+bs$ , bagian air dan ion adalah $f_{w}=\tfrac{2M_{w}}{b^{3}}(1+bs-1/\beta-2\ln\beta)$ dan $f_{i}=-z_{i}^{2}s/\beta$ . Turunan terhadap komposisi masuk melalui $s$ :



<a id="eq:d-exu-dx"></a>

\[
\begin{aligned}\frac{\partial\ln\gamma_{w}^{\mathrm{DH}}}{\partial x_{k}} & =\frac{2AM_{w}s^{2}}{\beta^{2}}\frac{\partial s}{\partial x_{k}},\qquad\frac{\partial\ln\gamma_{i}^{\mathrm{DH}}}{\partial x_{k}}=-\frac{Az_{i}^{2}}{\beta^{2}}\frac{\partial s}{\partial x_{k}}\\
\frac{\partial s}{\partial x_{k}} & =\frac{1}{2s}\frac{\partial I_{x}}{\partial x_{k}},\qquad\frac{\partial I_{x}}{\partial x_{k}}=\frac{z_{k}^{2}}{2M_{w}x_{w}}-\frac{I_{x}\delta_{wk}}{x_{w}}
\end{aligned}\tag{2}
\]


Acuan ion pada pengenceran tak hingga konstan terhadap komposisi. Bagian residualnya bergantung pada temperatur, dan turunannya terhadap temperatur dikurangkan untuk ion.

#### NRTL Elektrolit (*Electrolyte NRTL*, eNRTL)

Koefisien aktivitas eNRTL adalah suku jarak jauh Pitzer-Debye-Huckel ditambah suku jarak pendek komposisi lokal. Parameter interaksinya tidak bergantung pada temperatur, sehingga satu-satunya ketergantungan pada temperatur adalah konstanta Debye-Huckel $A_{\varphi}(T)\propto T^{-3/2}$ . Karena suku jarak jauh linear terhadap $A_{\varphi}$ , turunan terhadap temperatur bersifat eksak:



<a id="eq:d-enr-dt"></a>

\[
\frac{\partial\ln\gamma_{i}}{\partial T}=-\frac{3}{2T}\,\ln\gamma_{i}^{\mathrm{LR}}\tag{3}
\]


Turunan jarak jauh terhadap komposisi berbentuk tertutup melalui kekuatan ionik fraksi mol $I_{x}=\tfrac{1}{2}\sum_{k}x_{k}z_{k}^{2}$ (sehingga $\partial I_{x}/\partial x_{k}=\tfrac{1}{2}z_{k}^{2}$ ): dengan $s=\sqrt{I_{x}}$ , $\rho=14.9$ , $\beta=1+\rho s$ dan faktor pengali $P=(1000/M_{s})^{1/2}A_{\varphi}$ , turunan ion dan pelarut adalah



<a id="eq:d-enr-lr"></a>

\[
\begin{aligned}\frac{\partial\ln\gamma_{i}^{\mathrm{LR}}}{\partial x_{k}} & =-P\!\left[\frac{2z_{i}^{2}}{\beta}+\frac{(z_{i}^{2}-6I_{x})\beta-(z_{i}^{2}s-2I_{x}s)\rho}{\beta^{2}}\right]\!\frac{\partial s}{\partial x_{k}}\\
\frac{\partial\ln\gamma_{m}^{\mathrm{LR}}}{\partial x_{k}} & =(1000/M_{s})^{1/2}\,2A_{\varphi}M_{s}\frac{s^{2}}{\beta^{2}}\frac{\partial s}{\partial x_{k}}
\end{aligned}\tag{4}
\]


Suku jarak pendek multipasangan adalah fungsi eksplisit komposisi yang dibangun hanya dari jumlah, hasil kali, hasil bagi dan eksponensial. Turunannya terhadap komposisi diperoleh secara eksak, hingga presisi mesin, dengan diferensiasi otomatis mode maju terhadap ekspresi yang sama, sehingga menghindari penurunan manual yang rawan galat.

#### Dari Koefisien Aktivitas ke Nilai K

Kedua subbagian di atas memberikan $\partial\ln\gamma_{i}/\partial T$ dan $\partial\ln\gamma_{i}/\partial n_{j}$ untuk modelnya sendiri. Untuk sampai ke nilai K diperlukan ekspresi yang benar-benar dievaluasi paket di sekitarnya, yang bersifat sepotong-sepotong: elektrolit berair membawa spesies ionik, zat terlarut di atas temperatur kritisnya, dan komponen biasa yang dapat mengembun, dan masing-masing mengambil bentuk yang berbeda. Dengan menuliskan $m_{i}$ untuk molalitas spesies $i$ dan $w$ untuk massa pelarut per mol campuran,



<a id="eq:d-elec-phi"></a>

\[
\varphi_{i}^{L}=\begin{cases}
m_{i}\,\gamma_{i} & \text{ions and salts}\\
K_{H,i}(T)/P & \text{supercritical solutes}\\
\gamma_{i}\,P_{i}^{\mathrm{sat}}(T)/P & \text{condensable components}
\end{cases}\tag{5}
\]


Setiap cabang didiferensialkan menurut ketentuannya sendiri. Molalitas tidak membawa temperatur, sehingga untuk ion $\partial\ln\varphi_{i}/\partial T=\partial\ln\gamma_{i}/\partial T$ . Untuk komponen yang dapat mengembun, tekanan uap juga berkontribusi, sehingga $\partial\ln\gamma_{i}/\partial T+\partial\ln P_{i}^{\mathrm{sat}}/\partial T$ . Cabang superkritis sama sekali tidak bergantung pada komposisi. Karbon dioksida dan hidrogen sulfida adalah pengecualian yang perlu disebut: konstanta Henry keduanya diberikan oleh korelasi eksplisit berbentuk $\exp\!\left(a-b/T-c\ln T+eT\right)$ , yang turunan logaritmiknya $b/T^{2}-c/T+e$ eksak. Konstanta Henry yang lain dan tekanan uap berasal dari salah satu dari selusin korelasi per senyawa dan diturunkan dengan beda pusat terhadap temperatur. Masing-masing adalah satu fungsi mulus dari satu variabel, sehingga hasilnya pada dasarnya eksak dan tidak sama dengan menurunkan seluruh nilai K dengan beda hingga.

Turunan terhadap komposisi mengikuti pembagian yang sama. Hanya cabang ionik yang membawa komposisi di luar koefisien aktivitas, melalui molalitas $m_{i}=x_{i}/w$ dengan $w=\sum_{k\in\mathrm{solv}}x_{k}M_{k}$ . Pada basis total mol yang digunakan solver, dua suku satuan dari $\partial\ln x_{i}/\partial n_{j}$ dan $\partial\ln w/\partial n_{j}$ saling menghilangkan dan menyisakan



<a id="eq:d-elec-dlnm"></a>

\[
\frac{\partial\ln m_{i}}{\partial n_{j}}=\frac{\delta_{ij}}{x_{i}}-\begin{cases}
M_{j}/w & j\in\mathrm{solv}\\
0 & \text{otherwise}
\end{cases}\tag{6}
\]


Fasa uap bersifat ideal secara bawaan, sehingga koefisien fugasitasnya konstan dan tidak ikut dihitung. Dengan opsi gas nyata, fasa uap adalah Peng-Robinson dan memakai kembali bentuk tertutup pada bagian pertama. Turunan nilai K kemudian mengikuti hubungan umum pada bagian Cakupan dan Notasi.

Satu hal praktis berlaku untuk setiap model aktivitas yang dicapai dengan cara ini. Turunan dan nilainya harus dievaluasi pada komposisi yang sama. Hal itu terdengar sepele, dan merupakan cara paling umum sebuah bentuk tertutup yang benar menjadi salah: model yang menormalkan ulang komposisi yang diberikan kepadanya, dan dipanggil dari tengah rutin turunan yang sudah membaca komposisi yang belum dinormalkan, akan mengembalikan nilai pada satu basis dan turunan pada basis lain. Selisihnya cukup kecil untuk lolos dari pemeriksaan sekilas dan cukup besar untuk merusak arah Newton.

