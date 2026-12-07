# Ikhtisar

Perangkat air limbah memodelkan instalasi pengolahan perkotaan dan industri: karakterisasi influen, proses lumpur aktif dengan penyisihan nitrogen dan fosfor, clarifier, lini lumpur dengan digester anaerobik, reaktor UASB beserta pengolahan lanjutannya yang dipakai sebagian besar instalasi limbah domestik Brasil, pengolahan awal fisika-kimia untuk efluen industri, serta pemolesan dan disinfeksi efluen. Perangkat ini merupakan bagian dari edisi Patreon, untuk anggota Premium, pada antarmuka Klasik dan antarmuka Lintas Platform:

- enam puluh tiga **senyawa air limbah**: fraksi model IWA, spesies nitrogen model N2O, serta ion dan padatan fisika-kimia seluruh pabrik;

- utilitas **Analisis Aliran Air Limbah** (*Wastewater Stream Analysis*);

- tiga puluh operasi unit: **Influen Air Limbah** (*Wastewater Influent*), **Bioreaktor Lumpur Aktif** (*Activated Sludge Bioreactor*), **Klarifier Sekunder** (*Secondary Clarifier*), **Klarifier Primer** (*Primary Clarifier*), **Pengental Lumpur** (*Sludge Thickener*), **Dewatering Lumpur** (*Sludge Dewatering*), **Digester Lumpur (ADM1)** (*Sludge Digester (ADM1)*), **Reaktor UASB** (*UASB Reactor*), **Trickling Filter**, **Kolam Stabilisasi** (*Stabilization Pond*), **Separator Minyak-Air API** (*API Oil-Water Separator*), **Flotasi Udara Terlarut** (*Dissolved Air Flotation*), **Pembubuhan Bahan Kimia** (*Chemical Dosing*), **Netralisasi pH** (*pH Neutralization*), **Bak Ekualisasi** (*Equalization Tank*), **Filter Tersier** (*Tertiary Filter*), **Kontak Klorin** (*Chlorine Contact*), **Disinfeksi UV** (*UV Disinfection*), **Reaktor Biofilm Unggun Bergerak** (*Moving Bed Biofilm Reactor*), **Reaktor Biofilm Teraerasi Membran** (*Membrane Aerated Biofilm Reactor*), **Sequencing Batch Reactor**, **Reaktor Deamonifikasi** (*Deammonification Reactor*), **Reaktor Presipitasi Kimia** (*Chemical Precipitation Reactor*), **Sensor Air Limbah** (*Wastewater Sensor*), **Monitor Kualitas Efluen** (*Effluent Quality Monitor*), **Penampung Biogas** (*Biogas Holder*), **Mesin CHP Biogas** (*Biogas CHP Engine*), **Boiler Biogas** (*Biogas Boiler*), **Flare Biogas** (*Biogas Flare*), dan **Perancang Lumpur Aktif** (*Activated Sludge Designer*);

- utilitas **Ketidakpastian dan Kalibrasi** (*Uncertainty and Calibration*);

- baris air limbah pada Analisis Tekno-Ekonomi (*Techno-Economic Analysis*) dan pada Penilaian Siklus Hidup;

- tujuh belas instalasi pengolahan pada Pustaka Kasus (*Case Library*) dan empat proses pada wizard simulasi.

Blok-blok tersebut berada di bawah *Air dan Elektrolit* (*Water and Electrolytes*) dan *Bioproses* (*Bioprocess*) pada palet. Setiap blok juga berjalan pada mode dinamis DWSIM (Bagian [§](214-mode-dinamis.md#sec:ww-dynamic)).

#### Senyawa dan Aliran

Senyawa air limbah tersedia pada folder senyawa tambahan dengan tag *Wastewater*. Masing-masing merupakan fraksi dari model lumpur aktif IWA (ASM1, ASM2d), antarmuka digester BSM2, atau disinfeksi, dan massanya mengikuti basis yang dilaporkan laboratorium, sehingga aliran dapat dibaca langsung dalam mg/L:







| Fraksi | Basis | Jenis |
|:---|:---|:---|
| Inert terlarut, substrat yang dapat difermentasi, asam lemak volatil | g COD | zat terlarut |
| Inert partikulat, substrat yang lambat terurai secara hayati, heterotrof, autotrof, organisme pengakumulasi fosfor, PHA, produk peluruhan | g COD | selalu padat |
| Amonium, nitrat, $\ce{N2}$ terlarut, N organik terlarut dan partikulat | g N | zat terlarut atau padat |
| Ortofosfat, polifosfat | g P | zat terlarut, padat |
| Alkalinitas | g $\ce{HCO3-}$ | zat terlarut |
| Karbon anorganik | g C | zat terlarut |
| Oksigen terlarut, metana terlarut | g $\ce{O2}$, g COD | zat terlarut |
| Sulfat, sulfida | g S | zat terlarut |
| Hidroksida logam dan fosfat logam (ASM2d), padatan anorganik | massa fisik | selalu padat |
| Koliform feses | $10^{12}$ organisme per g | zat terlarut |
| Nitrit, NO dan $\ce{N2O}$ terlarut, hidroksilamin | g N | zat terlarut |
| Bakteri pengoksidasi amonia dan nitrit, bakteri anammox | g COD | selalu padat |
| Kalsium, magnesium, kalium, natrium, klorida, besi, aluminium | g unsur | zat terlarut |
| Tiga belas mineral, oksida feri terhidrasi, belerang unsur | g mineral, g Fe, g S | selalu padat |



Zat terlarut memiliki tekanan uap yang dapat diabaikan, sehingga tetap berada di dalam air. Kasus-kasusnya memakai NRTL atau hukum Raoult untuk air dan gas: Peng-Robinson akan menambahkan sekitar 1.6 % pada panas aliran melalui entalpi cairnya. Blok membaca konsentrasi suatu fraksi sebagai laju alir massanya dibagi laju alir volume aliran, $C = \dot m/Q$.

#### Analisis Aliran Air Limbah

*Utilitas \> Alat Air Limbah \> Analisis Aliran Air Limbah* (*Utilities \> Wastewater Tools \> Wastewater Stream Analysis*) memberikan besaran instalasi pengolahan untuk aliran apa pun: COD dan COD terlarut, BOD$_5$ (dengan rumus BSM untuk influen dan efluen, atau sebagai bagian dari COD yang dapat terurai secara hayati), TKN, nitrogen total, amonia dan nitrat, fosfor total dan fosfat, TSS dan VSS, alkalinitas dalam mg $\ce{CaCO3}$/L, pH karbonat, dan koliform feses. Blok memeriksa aliran terhadap Pasal 16 dan 21 CONAMA 430/2011 dan terhadap batas efluen BSM1.

