# Bioreaktor Lumpur Aktif

#### Tangki dan Kinetika

Blok memuat satu hingga sepuluh tangki teraduk sempurna secara seri. Setiap tangki $t$ mengikuti


<a id="eq:ww-tank"></a>

\[
\frac{dC_{t}}{dt}=\frac{Q_{t}}{V_{t}}\left(C_{t,in}-C_{t}\right)+r\left(C_{t}\right)+K_{L}a_{t}\left(S_{O}^{*}-S_{O,t}\right)\tag{1}
\]


dengan suku transfer hanya berlaku untuk oksigen. Tangki bersifat anoksik, diaerasi dengan $K_{L}a$ yang ditetapkan, atau dijaga pada set point oksigen terlarut; pada set point, blok mencari transfer yang menjaganya,


\[
K_{L}a=\frac{Q\left(S_{O}-S_{O,in}\right)+\mathrm{OUR}\,V}{V\left(S_{O}^{*}-S_{O}\right)}.
\]


Recycle internal membawa mixed liquor dari tangki terakhir ke tangki yang dipilih (tangki anoksik pertama pada pabrik penyisihan nutrien), dan lumpur kembali masuk ke tangki pertama.

Laju $r$ berasal dari ASM1 (Henze et al. 1987, dalam bentuk BSM1, dengan parameter BSM pada 15 C atau set Henze pada 20 C, dikoreksi oleh hukum temperatur BSM), atau dari ASM2d (Henze et al. 2000, STR 9), dengan penyisihan fosfor biologis dan presipitasi fosfat pada hidroksida logam. Blok membangun stoikiometri ASM2d dari kontinuitas COD, N, P, dan muatan, sehingga hasil atau kandungan yang telah dikalibrasi menjaga neraca tetap tertutup, dan blok menuliskan laju anoksik organisme fosfor dengan sakelar $K_{O}/(K_{O}+S_{O})$, yang tetap berhingga pada tangki anaerobik. Nitrifier dapat diperlambat oleh fenol dan sulfida pada masukan melalui suku inhibisi nonkompetitif ($K_{I}$ 7 mg/L untuk fenol, sehingga 3 mg/L mengurangi nitrifikasi 30 % seperti yang dilaporkan CWW BREF, dan 5 mg S/L untuk sulfida).

#### Klarifier

Dengan klarifier di dalamnya, blok menyertakan klarifier sepuluh lapisan dari Takacs et al. (1991) seperti yang dipakai pada BSM1. Kecepatan pengendapan adalah


\[
v_{s}=\max\left[0,\min\left(v_{0}',\,v_{0}\left(e^{-r_{h}\left(X-X_{min}\right)}-e^{-r_{p}\left(X-X_{min}\right)}\right)\right)\right],\qquad X_{min}=f_{ns}X_{f}
\]


dan lapisan di atas umpan membawa fluks klarifikasi hanya selama lapisan di bawahnya memuat kurang dari ambang $X_{t}$. Blok menghaluskan sakelar ini pada 2 g/m3 dan minimum dua fluks pada 0.05 g/(m$^{2}$ d), yang tidak mengubah lapisan yang jauh dari ambang dan mencegah iterasi Newton berosilasi. Fraksi partikulat pada underflow dan efluen mempertahankan proporsi umpan, seperti pada BSM1. Klarifier ideal dengan bagian terlarut, partikulat, dan buangan yang ditetapkan adalah opsi lainnya.

#### Aerasi, Energi, dan Emisi

Laju udara diperoleh dari oksigen yang ditransfer, efisiensi transfer oksigen standar per meter kedalaman, $\alpha$, $\beta$, faktor fouling, dan temperatur, dan daya blower dari kompresi adiabatik hingga kedalaman ditambah kehilangan diffuser,


\[
P=\frac{\dot m_{air}RT_{1}}{0.283\,M_{air}\,\eta}\left[\left(\frac{p_{2}}{p_{1}}\right)^{0.283}-1\right].
\]


Port daya membawa daya blower ditambah energi pemompaan BSM. Blok juga memberikan energi aerasi dan pemompaan BSM, indeks kualitas efluen, umur lumpur, rasio F/M, dan produksi lumpur, dan memperkirakan gas rumah kaca dengan faktor IPCC 2019 Tier 1 yang dapat diganti pengguna:


\[
\dot m_{N_{2}O}=EF\cdot\frac{44}{28}\,N_{in},\qquad\dot m_{CH_{4}}=MCF\cdot B_{o}\left(\mathrm{COD}_{in}-\mathrm{COD}_{sludge}\right)
\]


dengan $EF=0.016$ kg $\ce{N2O}$-N/kg N, $MCF=0.03$ untuk pabrik aerobik terpusat, dan $B_{o}=0.25$ kg $\ce{CH4}$/kg COD.

#### Penyelesaian

Keadaan tunak diperoleh dari kontinuasi pseudo-transien: langkah Euler implisit dengan langkah waktu yang membesar, masing-masing diselesaikan dengan Newton dengan Jacobian beda hingga, dan solusi Newton terakhir untuk persamaan keadaan tunak. Langkah-langkahnya mengikuti start-up pabrik, sehingga solusi tetap berada pada cabang dengan biomassa. Jika biomassa tercuci keluar di tengah jalan, blok mengembalikannya ketika benihnya akan tumbuh pada solusi tersebut. Blok menyimpan keadaan terakhirnya di dalam berkas, sehingga penyelesaian berikutnya dimulai darinya.

