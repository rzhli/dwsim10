# Model

#### Bed Teraduk

Bed teraduk mengikuti model penetrasi Schlünder dan Mollekopf \[1\], dalam bentuk yang diberikan pada \[2\]. Panas melewati dua hambatan secara seri: kontak antara dinding dan lapisan pertama partikel, dengan koefisien $h_{ws}$, dan penetrasi ke dalam bed. Pengaduk mencampur bed setelah sejumlah putaran $N_{mix}$, bilangan pencampuran, sehingga bed tetap berkontak dengan dinding selama periode



\[
t_{R}=\frac{N_{mix}}{n}
\]


dengan $n$ adalah kecepatan pengaduk. Pada setiap periode, front pengeringan masuk ke dalam bed dari dinding. Posisi tereduksi front, $\xi$, diperoleh dari



\[
\xi\sqrt{\pi}\,\exp\left(\xi^{2}\right)\left[1+\left(\frac{h_{ws}}{h_{dry}}-1\right)\mathrm{erf}\left(\xi\right)\right]=\left(\frac{h_{ws}}{h_{dry}}-1\right)\frac{c_{p,s}\left(T_{w}-T_{b}\right)}{X\,\lambda}
\]


dengan $X$ adalah kandungan pelarut bed, dalam kg per kg padatan kering, $\lambda$ panas penguapan, $c_{p,s}$ kapasitas panas padatan, $T_{w}$ temperatur dinding, dan $T_{b}$ temperatur bed. Koefisiennya adalah



\[
h_{sb,dry}=\frac{2}{\sqrt{\pi}}\sqrt{\frac{k\,\rho\,c_{p,s}}{t_{R}}}\qquad\frac{1}{h_{dry}}=\frac{1}{h_{ws}}+\frac{1}{h_{sb,dry}}\qquad\frac{1}{h_{wet}}=\frac{1}{h_{ws}}+\frac{\mathrm{erf}\left(\xi\right)}{h_{sb,dry}}
\]


dengan $k$ konduktivitas termal dan $\rho$ densitas curah bed kering. Laju pengeringan per satuan luas yang dipanaskan adalah



\[
N_{v}=\frac{h_{wet}\left(T_{w}-T_{b}\right)\exp\left(-\xi^{2}\right)}{\lambda}
\]


Pada akhir periode, bed dicampur: kandungan pelarutnya turun sebesar jumlah yang menguap, dan temperaturnya naik dengan bagian panas yang tertinggal pada partikel kering. Selama bed memuat banyak cairan, hampir seluruh panas menguapkan pelarut dan bed tetap dekat dengan temperatur didih. Ketika bed mengering, bed menghangat menuju temperatur dinding dan lajunya turun. Model memberikan laju menurun tanpa kandungan kelembapan kritis.

Sebelum cairan mendidih, bed basah dipanaskan dari temperatur umpan hingga temperatur didih dengan dua hambatan yang sama.

#### Bed Diam

Pada pengering tray, bed tidak dicampur. Front pengeringan bergerak dari pelat yang dipanaskan ke dalam bed, dan panas melewati hambatan kontak dan lapisan kering di belakang front:



\[
N_{v}=\frac{T_{w}-T_{s}}{\lambda\left(\dfrac{1}{h_{ws}}+\dfrac{a}{k}\right)}
\]


dengan $T_{s}$ adalah temperatur didih dan $a$ ketebalan lapisan kering. Front maju hingga pelarut yang tersisa pada bed mencapai target. Kedalaman bed diperoleh dari padatan kering batch, densitas curah, dan luas yang dipanaskan. Pada mode ini, uap memiliki komposisi cairan pada kue.

#### Kontak antara Dinding dan Partikel

Koefisien kontak mengikuti Schlünder \[3\]. Koefisien ini bergantung pada diameter partikel, pada konduktivitas termal uap dan pada tekanan, melalui jalan bebas rata-rata molekul uap, dan turun ketika vakum semakin dalam. Suatu nilai dapat diberikan sebagai gantinya.

