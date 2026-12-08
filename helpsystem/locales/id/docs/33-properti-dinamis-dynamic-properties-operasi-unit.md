# Properti Dinamis (*Dynamic Properties*) Operasi Unit

Selain blok simulasi dinamis khusus (pengukur, pengendali), banyak operasi unit standar menyediakan properti dinamis lanjutan ketika flowsheet dijalankan dalam mode dinamis. Properti ini mengendalikan fenomena fisik seperti massa termal dinding, pertukaran kalor dengan lingkungan, inersia rotasi, dan fouling. Bagian ini menjelaskan peningkatan dinamis yang tersedia untuk setiap kategori operasi unit.

#### Tangki

Tangki kini mendukung neraca energi yang rigorus dengan kehilangan kalor ke lingkungan dan mode tangki tertutup dengan pelacakan tekanan ruang uap. Properti dinamis berikut tersedia:

- **Closed Tank**: ketika diaktifkan, tangki dimodelkan sebagai bejana tertutup. Tekanan dihitung dari flash volume-temperatur isi yang terakumulasi dan bukan ditetapkan pada tekanan atmosfer.

- **Ambient Temperature** dan **Ambient UA Product**: ketika UA \> 0, pertukaran kalor dengan lingkungan dihitung sebagai $Q_{amb}=UA\,(T_{amb}-T_{fluid})$ dan ditambahkan ke neraca energi pada setiap langkah waktu.

- **Tekanan Operasi** (*Operating Pressure*): melaporkan tekanan internal saat ini (hanya baca pada mode tangki terbuka; dihitung dari flash pada mode tangki tertutup).

#### Bejana (Separator)

Model Bejana dinamis telah diperbaiki agar menggunakan aliran akumulasi (bukan aliran campuran) untuk perhitungan fraksi cair dan laju alir massa, sehingga pelacakan fasa konsisten selama transien. PDB temperatur dinding kini menyertakan langkah waktu yang tepat dan massa termal dinding pada penyebutnya.

#### Pemanas dan Pendingin

Pemanas dan Pendingin sama-sama memiliki himpunan peningkatan dinamis yang sama:

- **Wall Thermal Mass** (J/K): ketika diatur ke nilai lebih besar dari nol, sumber panas tidak lagi mentransfer energi langsung ke fluida. Sebaliknya, sumber memanaskan dinding, dan dinding mempertukarkan kalor dengan fluida melalui kopling UA internal, sehingga menimbulkan lag termal yang realistis.

- **Wall Temperature** (K): temperatur dinding saat ini, yang diperbarui pada setiap langkah waktu oleh PDB $\frac{dT_{wall}}{dt}=\frac{Q_{source}+Q_{amb}-Q_{fluid}}{M_{wall}\,c_{p,wall}}$ .

- **Ambient Temperature** dan **Ambient UA Product**: pertukaran kalor dengan lingkungan, identik dengan model Tangki.

#### Katup {#sec:valve-dynamics}

Katup kini memodelkan dinamika aktuator dan deteksi kavitasi:

- **Actuator Time Constant** (s): menggantikan antrean penundaan diskret dengan lag orde pertama. Bukaan aktual bergerak menuju target menurut $OP(t+\Delta t)=OP+\left(OP_{target}-OP\right)\left(1-e^{-\Delta t/\tau}\right)$ .

- **Opening Setpoint** (%): bukaan katup target untuk lag aktuator.

- **Liquid Pressure Recovery Factor** ( $F_{L}$ ): digunakan untuk deteksi kavitasi menurut IEC 60534.

- **Cavitation Alarm**: diatur ke True ketika penurunan tekanan melebihi $F_{L}^{2}(P_{1}-P_{v})$ .

Ketika aliran yang masuk ke katup atau keluar dari katup mempertahankan laju alirnya dalam mode dinamis, katup menghitung tekanan di sisi lainnya. Jika opsi **Mode dinamis: selesaikan laju alir yang ditetapkan dengan persamaan katup lengkap** (*Dynamic mode: solve flow specs with the full valve equation*) diaktifkan, katup menemukan tekanan tersebut dengan menginversi persamaan yang sama dengan yang digunakannya ketika kedua tekanan diketahui, termasuk batas aliran tercekik dari IEC 60534. Jika aliran keluaran meminta laju alir yang lebih besar daripada yang dapat dilewatkan katup ketika aliran tercekik, simulasi berhenti dengan pesan yang memberikan laju alir terbesar yang dapat dilewatkan katup. Jika opsi tersebut dinonaktifkan, katup menggunakan bentuk sederhana dari versi-versi sebelumnya, yang tidak memperhitungkan aliran tercekik. Katup baru dan katup yang ukurannya ditentukan oleh Wisaya Dinamika (*Dynamics Wizard*) memiliki opsi ini dalam keadaan aktif. Ketika file yang disimpan oleh versi sebelumnya dibuka, katup-katupnya tetap memiliki opsi ini dalam keadaan nonaktif, sehingga file tersebut memberikan hasil yang sama seperti sebelumnya. Opsi ini terdapat di editor katup, dan opsi ini dapat digunakan dalam mode perhitungan Kv dan Cv.

Pada keadaan tunak, ketika katup dalam mode Kv atau Cv mencapai batas aliran tercekik, tekanan keluaran yang dihitungnya adalah tekanan saat aliran mulai tercekik, dan DWSIM menampilkan peringatan, karena tekanan hilir yang lebih rendah melewatkan laju alir yang sama.

#### Penukar Panas

Penukar Panas (*Heat Exchanger*) dinamis menambahkan pertumbuhan fouling dan massa termal dinding:

- **Fouling Rate**: laju pertumbuhan tahanan fouling linear (m2.K/kW per detik). Tahanan fouling saat ini meningkat pada setiap langkah: $R_{f}(t)=R_{f}(t-\Delta t)+\dot{R}_{f}\,\Delta t$ . Koefisien keseluruhan efektif menjadi $U_{eff}=1/(1/U_{clean}+R_{f})$ .

- **Wall Thermal Mass** (J/K) dan **Wall Temperature** (K): ketika massa termal dinding \> 0, perpindahan panas dibagi menjadi dua tahanan (fluida panas ke dinding, dinding ke fluida dingin), dan temperatur dinding berevolusi secara dinamis di antara kedua fluida.

#### Pompa, Kompresor, dan Ekspander

Ketiga operasi unit peralatan berputar ini, yang sebelumnya terbatas pada delegasi keadaan tunak dalam mode dinamis, kini memiliki model dinamis penuh dengan akumulasi material, pelacakan tekanan, dan inersia rotasi:

- **Volume**: volume casing internal yang digunakan untuk aliran akumulasi dan flash tekanan-volume.

- **Rotational Inertia** ( $J$ , kg.m2): momen inersia rakitan berputar (motor/generator + impeler/rotor). Ketika \> 0, kecepatan naik secara bertahap menuju target menurut $J\,d\omega/dt=\pm\tau_{motor}$ dan tidak berubah seketika.

- **Current Speed** dan **Target Speed** (RPM): kecepatan putar saat ini dan set point.

- **Motor Torque** / **Generator Torque** (N.m): torsi penggerak atau pengereman yang tersedia.

- **Surge Flow Fraction** dan **Surge Alarm** (hanya Kompresor): ketika laju alir volumetrik turun di bawah fraksi laju alir desain yang ditentukan, alarm surge diatur ke True.

#### Kolom Distilasi Rigorous

Model dinamis kolom rigorus mencakup kemampuan baru berikut:

- **Souders-Brown Coefficient** ( $C_{SB}$ , m/s): ketika \> 0, mengaktifkan pemeriksaan flooding dan weeping pada setiap tray di setiap langkah waktu. Flooding terdeteksi ketika kecepatan uap melebihi $v_{flood}=C_{SB}\sqrt{(\rho_{L}-\rho_{V})/\rho_{V}}$ ; weeping terdeteksi ketika turun di bawah 10% kecepatan flooding.

- **Flooding Alarm** dan **Weeping Alarm**: indikator Boolean yang diatur ketika tahap mana pun melampaui batas masing-masing.

- **Apply Murphree Efficiency**: ketika diaktifkan, efisiensi tahap Murphree setiap tray diterapkan pada laju alir uap dalam mode dinamis, sehingga mengurangi perpindahan massa efektif secara proporsional.

- **Time Step Discretization**: jumlah sub-langkah internal per langkah integrasi, yang memungkinkan resolusi lebih halus untuk dinamika kolom yang kaku.

#### Kolom Distilasi Shortcut (*Shortcut Column*)

Kolom Shortcut kini mendukung mode dinamis dengan volume akumulasi kondensor dan reboiler yang terpisah. Perhitungan keadaan tunak Fenske-Underwood-Gilliland digunakan untuk inisialisasi; langkah waktu berikutnya melacak inventori kondensor dan reboiler secara independen, mempertukarkan uap (ke atas) dan cairan refluks (ke bawah) pada setiap langkah. Properti dinamis yang tersedia:

- **Condenser Volume** dan **Reboiler Volume** (m3): volume holdup cairan untuk drum refluks dan sump reboiler.

- **Condenser UA** dan **Reboiler UA** (W/K): kapasitas perpindahan panas masing-masing penukar panas.

#### Filter

Filter kini mendukung pertumbuhan kue dinamis dan siklus backwash periodik:

- **Cake Mass** (kg): massa kue yang terakumulasi, bertambah pada setiap langkah sebagai $\Delta m_{cake}=W_{solids}\,\eta\,\Delta t$ dengan $\eta$ adalah efisiensi pemisahan.

- **Backwash Interval** dan **Backwash Duration** (s): ketika interval \> 0, filter bergantian antara filtrasi dan backwash. Selama backwash, kue dihilangkan dan aliran filtrat berhenti.

Laju alir filtrat dihitung dari hukum Darcy menggunakan massa kue saat ini, tahanan kue spesifik, dan tahanan media filter.

#### Pemisah Komponen

Pemisah Komponen (*Component Separator*) kini mendukung mode dinamis dengan holdup internal. Material terakumulasi dalam volume yang ditentukan oleh properti **Volume**, dan fraksi pemisahan komponen diterapkan pada isi yang terakumulasi pada setiap langkah waktu.

#### Pemisah Padatan

Pemisah Padatan (*Solids Separator*) kini mendukung mode dinamis dengan holdup padatan dan pembuangan batch:

- **Solids Holdup** (kg): massa padatan terakumulasi saat ini, bertambah sesuai efisiensi pemisahan yang dikonfigurasi.

- **Maximum Solids Holdup** (kg): ketika \> 0, padatan terakumulasi sampai maksimum tercapai, lalu pembuangan batch dipicu dan holdup diatur ulang ke nol. Jika diatur ke 0, pembuangan bersifat kontinu.

