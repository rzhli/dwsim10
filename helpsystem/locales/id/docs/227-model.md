# Model

#### Pembekuan

Produk dalam sebuah vial dianggap sebagai satu gumpalan yang bertukar panas dengan rak, dengan koefisien perpindahan panas pembekuan dan luas luar vial. Rak bergerak dari temperatur umpan ke temperatur rak pembekuan dengan laju ramp dan bertahan selama waktu tahan. Produk mendingin sebagai cairan hingga temperatur nukleasi, tempat supercooling dilepaskan sebagai es. Setelah itu produk membeku pada temperatur pembekuan dan mendingin sebagai padatan. Blok memberi peringatan ketika produk belum membeku sepenuhnya pada akhir langkah.

#### Pengeringan Primer

Es menyublim pada suatu front yang bergerak dari bagian atas kue ke dasar vial. Pada setiap saat, panas yang mencapai front sama dengan panas yang dibawa oleh uap yang meninggalkannya \[1\]:



\[
\frac{T_{sh}-T_{sub}}{\dfrac{1}{K_{v}A_{v}}+\dfrac{L_{f}}{k_{ice}A_{p}}}=\Delta H_{s}\,\frac{A_{p}\left(P_{ice}\left(T_{sub}\right)-P_{ch}\right)}{R_{p}}
\]


dengan $T_{sh}$ adalah temperatur rak, $T_{sub}$ temperatur front, $A_{v}$ dan $A_{p}$ luas luar dan dalam vial, $L_{f}$ ketebalan lapisan beku yang masih berada di dalam vial, $k_{ice}$ konduktivitas termal es, $\Delta H_{s}$ panas sublimasi, $P_{ice}$ tekanan uap es, dan $P_{ch}$ tekanan chamber. Koefisien perpindahan panas vial bergantung pada tekanan chamber, dan hambatan lapisan kering bergantung pada ketebalannya $L_{d}$:



\[
K_{v}=K_{C}+\frac{K_{P}\,P_{ch}}{1+K_{D}\,P_{ch}}\qquad R_{p}=R_{0}+\frac{A_{1}\,L_{d}}{1+A_{2}\,L_{d}}
\]


Persamaan diselesaikan untuk $T_{sub}$ dan front maju mengikuti laju sublimasi hingga es habis. Temperatur pada dasar vial, titik terhangat produk, dibandingkan dengan temperatur kolaps formulasi. Tekanan uap dan panas sublimasi es berasal dari korelasi Murphy dan Koop \[2\].

Ketebalan lapisan beku diperoleh dari volume es dan zat terlarut di dalam vial, dengan densitas umpan dari paket properti.

#### Pengeringan Sekunder

Air yang tetap terikat pada padatan setelah pengeringan primer keluar melalui desorpsi. Produk mengikuti temperatur rak, dan kelembapan $w$, dalam kg air per kg padatan kering, turun dengan laju yang sebanding dengan jaraknya dari kelembapan kesetimbangan:



\[
\frac{dw}{dt}=-k\left(T\right)\left(w-w_{eq}\right)\qquad k\left(T\right)=k_{ref}\exp\left[-\frac{E_{a}}{R}\left(\frac{1}{T}-\frac{1}{T_{ref}}\right)\right]
\]


Langkah berakhir ketika kelembapan mencapai target.

