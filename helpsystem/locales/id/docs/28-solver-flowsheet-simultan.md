# Solver Flowsheet Simultan

#### Ikhtisar {#ikhtisar-51}

Solver sequential-modular menyelesaikan flowsheet satu blok demi satu blok: setiap Recycle melakukan iterasi pada aliran robeknya sendiri (dengan substitusi berturut-turut, akselerasi Wegstein atau Broyden), dan setiap Adjust menjalankan loop-nya sendiri, yang bersarang di dalam loop recycle di sekelilingnya. Pada flowsheet yang beberapa recycle-nya berbagi senyawa, atau yang adjust-nya bekerja pada variabel di dalam recycle, loop bersarang itu saling berinteraksi dan dapat memerlukan banyak putaran atau gagal konvergen.

**Solver Flowsheet Simultan** (Edisi Patreon) menyelesaikan setiap Recycle, Recycle Energi (*Energy Recycle*), dan Adjust pada flowsheet sekaligus. Operasi unit dihitung persis seperti sebelumnya, oleh model masing-masing; hanya iterasi luarnya yang berubah.

Edisi Patreon juga memiliki **solver berorientasi persamaan** (Bagian [Solver Berorientasi Persamaan](#sec:equation_oriented)), yang menyelesaikan persamaan operasi unit itu sendiri bersama dengan recycle dan adjust, sebagai satu sistem. Bagian [Memilih solver](#sec:choosing_solver) membandingkan ketiganya.

#### Memilih strategi solver

Strategi ini merupakan properti flowsheet dan disimpan bersamanya:







| **Antarmuka** | **Lokasi** |
|:---|:---|
| Klasik (Windows) | Tombol `Solver:` pada toolbar flowsheet, di samping tombol adjust simultan |
| Lintas platform | Menu `Solver > Solver Strategy` |



###### Sequential-Modular

Nilai bawaan, dan strategi yang digunakan setiap berkas yang disimpan dengan versi sebelumnya saat dibuka. Recycle dan adjust diselesaikan oleh blok masing-masing.

###### Simultaneous

Setiap penyelesaian keadaan tunak flowsheet diserahkan ke solver simultan.

###### Auto

Solver simultan mengambil flowsheet jika sudah pernah menyelesaikannya satu kali (solver menyimpan solusi penyelesaian sebelumnya, lihat di bawah) atau jika sebuah Adjust bekerja di dalam recycle, tempat solver sequential menyarangkan loop-nya; jika tidak, solver sequential yang berjalan.

Tanpa keanggotaan Patreon, log menyatakannya dan solver sequential yang berjalan. Simulasi dinamis selalu diselesaikan secara sequential, satu putaran per langkah waktu.

#### Metode

##### Variabel yang tidak diketahui dan persamaan

Variabel yang tidak diketahui $\mathbf{x}$ adalah keadaan setiap aliran robek (temperatur, tekanan, dan laju alir massa setiap senyawa), setiap aliran energi recycle, dan setiap variabel yang dimanipulasi oleh sebuah Adjust. Aliran robek yang dihitung DWSIM dari tekanan dan entalpinya mengambil entalpi massanya sebagai pengganti temperatur: temperatur yang dituliskan ke dalamnya akan diabaikan, dan pada dua fasa temperatur tidak menetapkan keadaan. Ini adalah aliran satu senyawa, dan setiap aliran dari paket properti yang memperlakukan campurannya sebagai satu fluida (campuran takmampat CoolProp, termasuk larutan litium bromida). Fungsi $\mathbf{g}(\mathbf{x})$ adalah satu putaran sequential flowsheet dengan blok recycle dan adjust dikeluarkan: solver menuliskan $\mathbf{x}$ ke aliran robek dan variabel yang dimanipulasi, operasi unit dihitung dalam urutan biasa, dan putaran mengembalikan aliran robek yang dihitung ulang dan variabel yang dikendalikan. Residunya adalah


<a id="eq:simultaneous_residuals"></a>

\[
\mathbf{r}(\mathbf{x}) =
\begin{bmatrix}
\mathbf{g}_{\mathrm{tear}}(\mathbf{x}) - \mathbf{x}_{\mathrm{tear}} \\
y_{\mathrm{adjust}}(\mathbf{x}) - y_{\mathrm{target}}
\end{bmatrix} = \mathbf{0}\tag{1}
\]


dan sebuah recycle atau adjust dianggap konvergen dengan toleransi yang ditetapkan pada blok itu sendiri, dengan aturan yang sama yang diterapkan blok tersebut.

##### Iterasi Newton

Sistem diselesaikan dengan metode Newton teredam,


<a id="eq:simultaneous_newton"></a>

\[
\mathbf{J}\,\Delta\mathbf{x} = -\mathbf{r}(\mathbf{x}_k), \qquad
\mathbf{x}_{k+1} = \mathbf{x}_k + \lambda\,\Delta\mathbf{x}\tag{2}
\]


dengan pencarian garis mundur (backtracking) pada $\lambda$, batas perubahan setiap variabel dalam satu langkah, dan aliran yang dijaga tetap tidak negatif. Matriks pertama adalah minus matriks identitas untuk variabel yang di-tear, sehingga langkah pertama adalah langkah substitusi berturut-turut biasa, ditambah satu kolom beda hingga untuk setiap adjust. Pembaruan Broyden kemudian membentuk matriks dari lintasan yang tetap dilakukan oleh iterasi. Jacobian beda hingga penuh hanya dibangun ketika pencarian garis gagal dengan matriks yang diperbarui, atau ketika matriks singular, yang terjadi bila variabel terkendali sebuah adjust berada di hulu variabel yang dimanipulasinya melintasi aliran yang di-tear (kolom minus-identitas tidak membawa turunan darinya). Kolomnya dievaluasi secara paralel pada salinan diagram alir yang disimpan di memori; bila ada operasi unit CAPE-OPEN dalam loop, kolom dievaluasi satu demi satu pada diagram alir itu sendiri, karena komponen tersebut hanya menjawab satu panggilan pada satu waktu dan salinannya gagal pada penyelesaian pertamanya. Bila Jacobian harus dibangun kembali dalam penyelesaian yang sama, kolom yang menggerakkan himpunan residu yang saling lepas pada yang pertama diganggu bersama-sama, satu lintasan untuk setiap kelompok.

##### Awal hangat

Solusi, dan Jacobian bila ada yang dibangun, disimpan bersama diagram alir. Penyelesaian berikutnya, dalam sesi yang sama atau setelah berkas dibuka lagi, dimulai dari keduanya, dan perubahan kecil pada sebuah umpan biasanya konvergen dalam satu atau dua iterasi. Bila titik saat ini tidak dapat dievaluasi (sebuah operasi unit gagal), solver mencoba solusi yang tersimpan, lalu titik di tengah jalan dan seperempat jalan menuju solusi tersebut.

##### Konfirmasi

Bila penyelesaian konvergen, solver membaca kembali aliran yang di-tear dari diagram alir dan menjalankan satu lintasan lagi. Jawaban yang tidak menutup pada lintasan itu (operasi unit yang membawa keadaan dari satu lintasan ke lintasan berikutnya) diselesaikan lagi dari titik tersebut, dan diserahkan ke solver sekuensial bila masih tidak menutup.

##### Bila penyelesaian tidak konvergen

###### Mulai ulang

Penyelesaian yang dimulai dari matriks substitusi dan berhenti pada batas derau (di bawah) dimulai lagi dari titik yang sama dengan Jacobian beda hingga. Kedua awal itu menempuh jalur yang berbeda, dan derau sebuah kolom dapat menghentikan salah satunya sebelum toleransi tercapai dan tidak menghentikan yang lain. Bila mulai ulang juga tidak menutup, diagram alir kembali ke jawaban pertama.

###### Cadangan

Penyelesaian yang tidak konvergen diserahkan ke solver sekuensial, dan log menyatakannya.

###### Batas derau

Kolom dan operasi unit lain yang beriterasi secara internal mengembalikan hasil dengan derau kecil. Bila pencarian garis berhenti maju, setelah Jacobian beda hingga dibangun, dengan setiap galat berada dalam sepuluh kali toleransinya, solver berhenti pada titik terbaik, tanpa menyerahkan diagram alir ke solver sekuensial, dan log menyatakan berapa kali toleransi terlampaui; longgarkan toleransi recycle atau adjust, atau perketat toleransi konvergensi kolom. Matriks yang dibentuk oleh pembaruan Broyden dari awal substitusi yang berhenti maju diganti terlebih dahulu dengan Jacobian beda hingga.

###### Spesifikasi tanpa keadaan tunak

Bila Jacobian beda hingga hampir singular (bilangan kondisi di atas $10^{8}$), spesifikasi mungkin tidak menetapkan keadaan tunak apa pun, atau menetapkan banyak (loop tertutup yang inventarisnya tidak ditetapkan oleh apa pun). Log menyatakannya dan menyebutkan variabel recycle atau adjust di sepanjang arah singular, yang merupakan variabel yang perlu diperiksa.

#### Pesan

Penyelesaian yang konvergen menulis satu baris ke log berisi jumlah iterasi Newton, jumlah lintasan pada diagram alir, kolom Jacobian yang dibangun (bila ada), apakah dimulai dengan awal hangat, dan waktu yang dibutuhkan. Penyelesaian yang tidak konvergen memberikan peringatan dengan alasannya dan apa yang perlu diubah.

#### Kinerja

Jumlah lintasan bergantung pada seberapa kuat recycle saling berinteraksi. Dengan toleransi ketat (0.01 K, 0.1 Pa dan $10^{-4}$ kg/s pada setiap recycle):







| **Kasus** | **Sekuensial** | **Simultan** |
|:---|---:|---:|
| Masalah Cavett, aliran yang di-tear dikurangi setengah dan 10 K lebih panas | 25 lintasan | 11 lintasan |
| Produksi biodiesel (adjust di dalam recycle), umpan $\times$ 1.2 | tidak konvergen | 8 lintasan |



Pada 59 diagram alir dari contoh dan pustaka kasus, diselesaikan sebagaimana disimpan dan lagi setelah umpan diubah, kedua solver menutup setiap recycle dan adjust dan sepakat dalam batas toleransi; satu-satunya pengecualian adalah diagram alir yang hampir tidak memiliki keadaan tunak, di mana keduanya berhenti pada titik yang berbeda di dalam toleransi. Pada diagram alir dengan satu recycle yang kopelnya longgar, solver sekuensial sama cepatnya.

#### Keterbatasan

- Blok Spec yang diatur berjalan setelah diagram alir tidak diulang di dalam setiap lintasan; blok Spec yang dilekatkan pada sebuah objek diulang.

- Recycle dan adjust yang ditandai khusus dinamis tetap berada di luar sistem keadaan tunak, seperti pada solver sekuensial.

- Adjust yang variabel manipulasinya tidak memengaruhi variabel terkendalinya pada keadaan tunak membuat sistem menjadi singular, dan tidak ada solver yang dapat menutupnya.

- Toleransi di bawah derau operasi unit yang beriterasi secara internal tidak dapat dicapai oleh kedua solver.

- Dengan operasi unit CAPE-OPEN (kolom ChemSep) di dalam loop, Jacobian dibangun satu kolom pada satu waktu, dan penyelesaian dapat berhenti beberapa kali di atas toleransi, pada resolusi konvergensi kolom itu sendiri.

#### Spesifikasi Desain, Optimisasi, dan Rekonsiliasi Data

Dengan solver simultan, diagram alir yang telah konvergen adalah model yang dapat diselesaikan untuk target, dioptimalkan, dan dicocokkan dengan data pabrik (Patreon Edition). Ketiga masalah itu disiapkan dalam satu jendela, **Spesifikasi Desain, Optimisasi, dan Rekonsiliasi**, yang dibuka dari menu `Flowsheet Analysis` di antarmuka klasik dan dari menu `Tools` di antarmuka lintas platform. Setiap baris tabelnya memilih sebuah objek dan salah satu propertinya dari daftar; angkanya diketik dan ditampilkan dalam satuan diagram alir. Masalah beserta hasil dari proses terakhirnya disimpan bersama berkas.

Gambar di bawah berasal dari pabrik flash: dua umpan hidrokarbon dicampur, didinginkan, dan dipisahkan menjadi uap dan cairan.

##### Spesifikasi desain



<a id="fig:simultaneous_specifications"></a>
![Spesifikasi desain: fraksi mol metana pada uap dibawa ke targetnya oleh temperatur keluaran pendingin.](images/screens_simultaneous/editor_specifications.png)

*Gambar 1: Spesifikasi desain: fraksi mol metana pada uap dibawa ke targetnya oleh temperatur keluaran pendingin.*



Spesifikasi desain meminta sebuah properti mencapai target; solver mencapainya dengan menggerakkan properti yang tercantum di bawah **Variabel yang dimanipulasi**, dalam batasnya, sebanyak jumlah spesifikasi (Gambar [1](#fig:simultaneous_specifications)). Ini melakukan pekerjaan blok Adjust tanpa blok tersebut: setiap spesifikasi menambahkan persamaan


<a id="eq:simultaneous_specification"></a>

\[
y_{\mathrm{spec}}(\mathbf{x}) - y_{\mathrm{target}} = 0\tag{3}
\]


ke residu Persamaan [1](#eq:simultaneous_residuals), dan setiap variabel yang dimanipulasi menambah satu variabel yang tidak diketahui, sehingga spesifikasi dipenuhi bersama-sama, dan bersama dengan recycle, tidak sebagai satu loop di dalam loop lainnya. Spesifikasi dipasangkan dengan variabel sebagai satu himpunan; sebuah spesifikasi tidak terikat pada satu variabel.

###### Target dan toleransi

Target berada dalam satuan yang ditampilkan. Toleransi yang kosong berarti $10^{-6}$ dari target, atau dari 1 bila target lebih kecil.

###### Bila dipenuhi

Pada setiap penyelesaian keadaan tunak dengan strategi solver diatur ke Simultaneous atau Auto (Auto memakai solver simultan selama ada spesifikasi aktif), selama **Penuhi spesifikasi pada setiap penyelesaian solver simultan** dicentang. Baris di bawah kotak centang menyatakan apakah spesifikasi dipenuhi, dan mengapa tidak bila tidak dipenuhi. Penyelesaian dengan spesifikasi yang tidak konvergen dilaporkan sebagai gagal: solver sekuensial tidak mengetahui apa pun tentang spesifikasi tersebut, sehingga diagram alir tidak diserahkan kepadanya. Alasan yang umum adalah target di luar jangkauan dalam batas variabel, dan pesan menyebutkan variabel yang tertahan pada batasnya. Bila **Selesaikan diagram alir sebagai satu sistem persamaan (berorientasi persamaan)** dicentang, spesifikasi menjadi persamaan dari solver berorientasi persamaan (Bagian [Solver Berorientasi Persamaan](#sec:equation_oriented)).

##### Optimisasi



<a id="fig:simultaneous_optimization"></a>
![Optimisasi: produk cair, dikurangi setengah umpan berat yang menghasilkannya, dimaksimalkan oleh laju alir umpan berat, dengan batas atas pada cairan.](images/screens_simultaneous/editor_optimization.png)

*Gambar 2: Optimisasi: produk cair, dikurangi setengah umpan berat yang menghasilkannya, dimaksimalkan oleh laju alir umpan berat, dengan batas atas pada cairan.*



Optimisasi menggerakkan properti umpan dan unit, yaitu **Variabel**, dalam batasnya, untuk memaksimalkan atau meminimalkan fungsi tujuan dari diagram alir yang telah konvergen, dengan batas pada properti lain sebagai **Kendala**:


<a id="eq:simultaneous_optimization"></a>

\[
\max_{\mathbf{u}}\ \mathrm{or}\ \min_{\mathbf{u}}\ f\left(\mathbf{y}(\mathbf{u})\right)
\quad \mathrm{subject\ to} \quad
\mathbf{u}_{L} \le \mathbf{u} \le \mathbf{u}_{U}, \qquad
\mathbf{c}_{L} \le \mathbf{c}(\mathbf{u}) \le \mathbf{c}_{U}\tag{4}
\]


di mana $\mathbf{y}$ dan $\mathbf{c}$ adalah properti diagram alir yang diselesaikan pada $\mathbf{u}$, dengan recycle-nya tertutup dan spesifikasi desainnya dipenuhi. Batas yang sama pada sebuah kendala menjadikannya persamaan.

###### Fungsi tujuan

Setiap baris **Suku tujuan** adalah sebuah properti. Bila kotak ekspresi kosong, fungsi tujuan adalah jumlah suku dikalikan bobotnya, dengan bobot per satuan yang ditampilkan. Dengan ekspresi, setiap suku masuk melalui **Nama**-nya, dalam satuan barisnya (satuan yang digunakan saat properti dipilih), dan bobot tidak digunakan: `50.0*L - 0.02*Q`, `(x - 0.95)^2`, `max(a, b)`. Ekspresi ditulis dalam bahasa blok Spec. Dua aturannya mengubah angka tanpa galat, dan baris di bawah kotak menunjukkannya: tanda minus di depan lebih kuat mengikat daripada pangkat, sehingga `-x^2` adalah $(-x)^2$ (tulis `0.0 - x^2`), dan dua bilangan bulat dibagi sebagai bilangan bulat, sehingga `1/2` adalah 0 (tulis `1.0/2.0`). Gambar [2](#fig:simultaneous_optimization) memaksimalkan `L - 0.5*F`, produk cair dikurangi setengah umpan berat, keduanya dalam kg/h.

###### Metode

Pemrograman kuadratik berurutan dengan daerah kepercayaan. Pada setiap titik, gradien fungsi tujuan dan kendala yang dilinearkan berasal dari sensitivitas operasi unit bila memungkinkan, dan dari beda hingga bila tidak; model kuadratik, dengan kelengkungannya dibangun oleh pembaruan BFGS, diselesaikan dengan metode titik interior tanpa menyelesaikan diagram alir, dan diagram alir diselesaikan sekali pada langkah yang diusulkannya. Langkah yang tidak memperbaiki fungsi tujuan dan kendala secara bersama-sama cukup besar ditolak dan daerah kepercayaan menyusut.

###### Pengaturan dan hasil

**Iterasi maksimum**; **Toleransi**, perubahan relatif fungsi tujuan di bawah mana optimisasi berhenti; **Toleransi kendala**, pelanggaran relatif yang diizinkan; dan apakah turunan berasal dari sensitivitas. **Jalankan** memulai optimisasi dan **Hentikan** mengakhirinya sebelum iterasi berikutnya. Baris di bawah tombol memberikan jumlah iterasi, penyelesaian diagram alir, waktu, fungsi tujuan pada akhir dan pada awal, dan pelanggaran terbesar pada kendala; log mencantumkan setiap suku, variabel, dan kendala dalam satuan diagram alir. Diagram alir ditinggalkan pada titik terbaik yang ditemukan. Fungsi tujuan kuadrat, seperti deviasi dari target, memenuhi toleransi hanya dengan akar kuadratnya pada deviasi itu sendiri: perketat toleransi (misalnya ke $10^{-10}$) agar deviasi turun hingga $10^{-5}$.

##### Rekonsiliasi data



<a id="fig:simultaneous_reconciliation"></a>
![Rekonsiliasi data: lima aliran massa yang diukur dengan simpangan baku 1 %, aliran cair menyimpang 12 simpangan baku, direkonsiliasi dengan menggerakkan kedua laju alir umpan.](images/screens_simultaneous/editor_reconciliation.png)

*Gambar 3: Rekonsiliasi data: lima aliran massa yang diukur dengan simpangan baku 1 %, aliran cair menyimpang 12 simpangan baku, direkonsiliasi dengan menggerakkan kedua laju alir umpan.*



Rekonsiliasi membawa diagram alir sedekat mungkin ke pengukuran pabrik sejauh ketidakpastiannya mengizinkan. Ini menggerakkan **Masukan yang disesuaikan**, yaitu umpan dan parameter unit yang tidak diketahui secara tepat, dalam batasnya, untuk meminimalkan


<a id="eq:simultaneous_reconciliation"></a>

\[
\sum_{i} \left( \frac{m_i - y_i(\mathbf{u})}{\sigma_i} \right)^2\tag{5}
\]


di mana $m_i$ adalah nilai terukur, $\sigma_i$ simpangan baku instrumennya, dan $y_i$ properti yang sama pada diagram alir yang telah konvergen. Karena diagram alir adalah modelnya, neraca massa dan energinya berlaku pada setiap titik yang dikunjungi. **Kendala** membatasi properti lain pada titik hasil rekonsiliasi.

###### Pengukuran

Memilih sebuah properti mengisi nilai terukur dengan nilai yang dimiliki diagram alir, untuk diganti dengan nilai dari pabrik; simpangan baku, dalam satuan yang ditampilkan, harus diberikan. Setelah dijalankan, tabel menampilkan nilai hasil rekonsiliasi dan residu ternormalisasi setiap pengukuran, dan tabel masukan menampilkan nilai hasil rekonsiliasi dan simpangan bakunya.

###### Metode

**Otomatis** memakai Levenberg-Marquardt tanpa kendala dan pemrograman kuadratik berurutan Gauss-Newton bila ada kendala; metode titik interior dapat dipilih juga. Turunan berasal dari sensitivitas operasi unit bila memungkinkan, dan dari beda hingga bila tidak.

###### Uji

Redundansi adalah jumlah pengukuran dikurangi jumlah masukan yang digerakkan (masukan yang berakhir pada batas dihitung sebagai tetap). Dengan redundansi, uji global membandingkan jumlah kuadrat terbobot dengan kuantil khi-kuadrat pada tingkat kepercayaan: di atasnya, pengukuran tidak sesuai dengan model dalam batas simpangan bakunya. Residu ternormalisasi sebuah pengukuran adalah penyesuaiannya dibagi simpangan bakunya sendiri; yang terbesar di atas kuantil normal menandai pengukuran yang dicurigai, yang disorot di tabel. Pada Gambar [3](#fig:simultaneous_reconciliation) jumlah kuadratnya adalah 101.6 terhadap nilai kritis 7.81, dan aliran cair ditunjuk dengan residu ternormalisasi 10.07 terhadap 1.96. Dengan pengukuran yang lebih sedikit, galat kasar dapat mustahil ditentukan letaknya: bila hanya kedua umpan, uap, dan cairan yang diukur, cairan dan umpan berat yang menghasilkan sebagian besarnya memiliki residu yang hampir sama.

###### Hasil

Baris di bawah tombol memberikan jumlah iterasi, penyelesaian diagram alir, metode, jumlah kuadrat, redundansi, uji global, dan pengukuran yang dicurigai; log mencantumkan setiap pengukuran dan masukan dalam satuan diagram alir. Diagram alir ditinggalkan pada masukan hasil rekonsiliasi.

#### Solver Berorientasi Persamaan {#sec:equation_oriented}

Solver berorientasi persamaan (Patreon Edition) menyelesaikan seluruh diagram alir sebagai satu sistem persamaan. Variabel yang tidak diketahui adalah temperatur, tekanan, dan laju alir molar setiap komponen pada setiap aliran material; setiap operasi unit menuliskan persamaan yang mengaitkan keluarannya dengan masukannya, dan metode Newton teredam menyelesaikan semuanya sekaligus, tanpa lintasan operasi unit di dalam iterasi. Solver ini diaktifkan dengan **Selesaikan diagram alir sebagai satu sistem persamaan (berorientasi persamaan)** pada tab **Spesifikasi Desain** dari jendela di atas (Gambar [1](#fig:simultaneous_specifications)), dan pilihannya disimpan bersama berkas. Sejak saat itu setiap penyelesaian keadaan tunak dengan strategi solver diatur ke Simultaneous atau Auto menuju ke solver ini terlebih dahulu; Auto memakainya selama kotak dicentang.

##### Persamaan

Setiap residu dibagi dengan toleransi jenisnya: $10^{-3}$ K untuk temperatur, 1 Pa untuk tekanan, $10^{-7}$ dari laju alir molar aliran untuk laju alir sebuah komponen, dan $10^{-4}$ kW per mol/s untuk neraca energi. Sistem dinyatakan konvergen bila


<a id="eq:eo_converged"></a>

\[
\max_i \frac{\left|r_i(\mathbf{x})\right|}{\varepsilon_i} \le 1\tag{6}
\]


Kesetimbangan fasa adalah submodel: flash PT dari paket properti, dengan entalpi dan entropi setiap fasa. Turunan pemisahan fasa, entalpi, dan entropi terhadap temperatur, tekanan, dan mol diperoleh dari teorema fungsi implisit pada kesamaan fugasitas, sehingga operasi unit di bawah memberikan Jacobian-nya secara analitis:







| **Operasi unit** | **Mode dengan persamaan sendiri** |
|:---|:---|
| Mixer | tanpa masukan energi: laju alir, tekanan menurut aturannya, neraca energi |
| Splitter | rasio pemisahan, atau laju alir molar atau massa keluaran pertama dengan keluaran terakhir mengambil sisanya |
| Heater, Cooler | temperatur keluaran, perubahan temperatur, atau duty (diskalakan oleh efisiensi, seperti yang dilakukan unit) |
| Valve | penurunan tekanan atau tekanan keluaran (isentalpik) |
| Pump | kenaikan tekanan atau tekanan keluaran: cairan mengambil $\Delta P/(\rho_L\,\eta)$ kali laju alir massanya |
| Compressor | lintasan adiabatik, dengan kenaikan tekanan, tekanan keluaran, atau rasio tekanan: kenaikan entalpi isentropik dibagi efisiensi |
| Expander | lintasan adiabatik, dengan penurunan tekanan, tekanan keluaran, atau rasio tekanan: efisiensi dikalikan penurunan entalpi isentropik, keluaran isentropik dari flash PS paket |
| Pemisah Komponen | setiap komponen dengan spesifikasi: kedua keluaran pada temperatur dan tekanan masukan, keluaran yang ditentukan dengan laju alir atau bagian yang ditetapkan untuk setiap komponen |
| Separator Gas-Cair | adiabatik atau pada temperatur tetap, pada tekanan masukannya, dua keluaran |
| Penukar Panas | temperatur keluaran salah satu sisi, beban panas, $U$ dan $A$ dengan $Q = U A F\,\Delta T_{\mathrm{lm}}$, atau fraksi uap salah satu keluaran: temperaturnya di mana komponennya, pada tekanannya, mengalami flash ke fraksi tersebut (titik gelembung pada 0, titik embun pada 1) |
| Reaktor Konversi | reaksi dalam campuran; adiabatik dengan satu kelompok reaksi, isotermal atau pada temperatur keluaran |
| Reaktor Kesetimbangan | reaksi dalam uap atau cairan, dengan aktivitas, fugasitas, fraksi mol, atau tekanan parsial sebagai basis |
| Reaktor Gibbs | bereaksi dalam uap, dalam cairan, atau dalam fasa yang diberikan oleh flash |
| CSTR | satu keluaran; isotermal, adiabatik, atau pada temperatur keluaran; reaksi kinetik dan katalitik dengan ekspresi laju |
| Kolom Distilasi, Absorber | solver kolom itu sendiri dengan turunan persamaan Naphtali-Sandholm (di bawah) |



Umpan mempertahankan keadaannya, dan blok Recycle membuat keluarannya sama dengan masukannya.

###### Reaktor Kesetimbangan dan Gibbs

Keduanya menuliskan persamaan yang sama. Mol total $\mathbf{z}$ dari kedua keluaran berbeda dari masukan sebesar kombinasi kolom matriks stoikiometri $\mathbf{S}$, dan setiap kolom berada pada kesetimbangan:


<a id="eq:eo_chemical_equilibrium"></a>

\[
\sum_i S_{ir} \ln b_i = \ln K_r\tag{7}
\]


Pada Reaktor Kesetimbangan kolomnya adalah reaksinya, $K_r$ adalah konstanta reaksi pada temperatur ditambah pendekatannya, dan basis $b_i$ adalah basis reaktor itu sendiri, diambil pada komposisi total. Pada Reaktor Gibbs kolomnya adalah basis reaksi yang diizinkan oleh unsur-unsur komponen yang bereaksi, $\ln K_r = -\sum_i S_{ir}\,\Delta G_{f,i}/RT$, dan $b_i$ adalah fugasitas dibagi 1 atm pada fasa yang bereaksi, sehingga persamaan berlaku pada minimum energi Gibbs. Keluaran dipisahkan oleh flash $\mathbf{z}$, dan reaktor adiabatik membawa panas reaksi dalam neraca energinya.

###### CSTR

Mol keluaran adalah mol masukan ditambah apa yang dihasilkan reaksi di dalam reaktor pada keadaan keluaran, keadaan tunak yang didekati oleh langkah waktu reaktor itu sendiri; konsentrasi, volume reaksi, dan faktor konversi dihitung dari aliran keluaran sebagaimana reaktor menghitungnya dari isinya.

###### Kolom

Kolom distilasi atau absorber (tanpa efisiensi berbasis laju, spesifikasi sekunder, produk air bebas, atau solver eksternal) memberikan produknya dari umpannya dengan solver miliknya sendiri, hangat dari solusi terakhir, dan turunannya dari solver Naphtali-Sandholm yang dimulai dari solusi tersebut: turunan laju alir, temperatur, dan komposisi setiap tahap terhadap mol dan entalpi umpan dan terhadap kedua spesifikasi, dengan teorema fungsi implisit pada persamaan MESH. Beda hingga akan memerlukan dua penyelesaian kolom untuk setiap variabel umpan.

###### Blok Spec

Blok Spec yang aktif adalah sebuah persamaan: properti targetnya menjadi variabel yang tidak diketahui, sama dengan ekspresi blok dari sumber (X) dan dari target itu sendiri (Y) dalam satuan diagram alir, ditahan di antara batas blok bila memiliki keduanya.

###### Kotak hitam

Operasi unit dalam mode lain, Tank, Kolom Shortcut, PFR (yang integrasinya di sepanjang panjangnya adalah miliknya sendiri), atau kolom yang tidak dicakup turunan di atas (spesifikasi sekunder, efisiensi berbasis laju, solver eksternal), atau operasi unit CAPE-OPEN (satu panggilan pada satu waktu, seperti yang dibutuhkan kolom ChemSep) masuk melalui perhitungannya sendiri: masukannya ditempatkan pada variabelnya dan di-flash di sana, unit dihitung, dan residunya adalah


<a id="eq:eo_blackbox"></a>

\[
\mathbf{r} = \mathbf{x}_{\mathrm{out}} - \mathbf{f}_{\mathrm{unit}}(\mathbf{x}_{\mathrm{in}})\tag{8}
\]


dengan turunan dengan beda tengah 0.1 %, satu sisi bila solver unit itu sendiri gagal di sisi lainnya (dan tidak ada bila gagal di keduanya, seperti yang dilakukan kolom ChemSep untuk komponen yang tidak ada pada umpan). Derau konvergensi unit itu sendiri membuat unit ini lebih lambat daripada unit dengan persamaan. Unit CAPE-OPEN yang solver-nya berhenti pada kotak pesan dihitung sekali lagi; kegagalan kedua adalah galat. Blok Jacobian kotak hitam diturunkan dengan beda hingga hanya pada iterasi pertama dan diperbarui dengan rumus Broyden pada setiap langkah setelahnya; blok tersebut diturunkan lagi dengan beda hingga bila pencarian garis gagal atau memotong langkah yang diambil dengannya, atau iterasi macet. Pada iterasi pertama, blok sebuah kotak hitam yang memisahkan tanpa bereaksi (kolom), bila beda hingganya memakan waktu lebih dari dua detik dan umpannya membawa enam komponen atau lebih, diperkirakan sebagai gantinya: setiap keluaran mempertahankan pembagiannya untuk setiap komponen, temperatur umpan dan parameter unit diderivasi dengan beda hingga, dan blok dikoreksi di sepanjang aliran setiap umpan. Itu adalah empat penyelesaian unit untuk setiap umpan.

###### Recycle energi

Daya aliran energi yang ditulis oleh recycle energi menjadi variabel yang tidak diketahui, yang dibaca oleh unit di hilir (kompresor yang digerakkan oleh ekspander) melalui perhitungannya sendiri, dan persamaan recycle menyamakannya dengan daya yang ditulis unit di hulu, melalui perhitungannya sendiri, ke dalam aliran yang dibaca recycle; ekspander dengan persamaan sendiri menuliskan entalpi yang dilepaskan fluidanya.

###### Adjust dan spesifikasi desain

Setiap Adjust aktif dan setiap spesifikasi desain aktif menambahkan variabel yang tidak diketahui, yaitu properti yang dimanipulasinya, dan satu persamaan, yaitu properti terkendali pada targetnya dibagi toleransi (toleransi Adjust itu sendiri). Properti yang dimanipulasi adalah angka yang dibaca persamaan unit (temperatur keluaran, penurunan tekanan, rasio pemisahan, laju alir umpan) atau, untuk kotak hitam, properti yang ditulis ke dalam unit sebelum dihitung.

###### Aliran jenuh

Aliran satu komponen, atau azeotrop, dalam dua fasa atau pada titik gelembung atau embunnya memiliki temperatur jenuh berapa pun entalpinya, sehingga temperatur, tekanan, dan laju alirnya tidak menunjukkan keadaannya. Aliran seperti itu mengambil fraksi uapnya $\beta$ sebagai satu variabel tidak diketahui tambahan: setiap aliran satu komponen di bawah 95 % tekanan kritisnya, dalam fasa apa pun, karena solusi dapat membawanya ke dua fasa, dan campuran yang titik gelembung dan embunnya berada dalam 0.5 K satu sama lain, dengan temperaturnya di antara keduanya. $\beta$ adalah variabel tidak diketahui, dan temperaturnya menjadi persamaan darinya: temperatur di mana komponennya, pada tekanannya, mengalami flash ke $\beta$ (temperatur jenuh komponen; untuk campuran, flash PVF paket). Entalpinya berasal dari fasa pada keadaan tersebut. Umpan jenuh menahan fraksi uapnya sebagai ganti temperaturnya, recycle menyamakan kedua fraksi uap, keluaran jenuh kotak hitam cocok dengan fraksi uap yang dihitung unit, dan unit dengan persamaan sendiri di sebelah aliran jenuh dianggap sebagai kotak hitam. $\beta$ adalah fraksi uap yang diperluas: di bawah 0 aliran adalah cairan yang 100 K per satuan di bawah titik gelembungnya, di atas 1 uap yang 100 K per satuan di atas titik embunnya, dengan entalpi satu fasa itu. Persamaan temperatur adalah sama di ketiga daerah dan kontinu melintasi 0 dan 1, sehingga aliran jenuh yang oleh solusi dikeluarkan dari dua fasa, atau dikembalikan ke dalamnya, tidak memerlukan perubahan formulasi.

###### Solver simultan mengambil alih

Diagram alir dengan aliran dari paket yang menganggap setiap aliran sebagai satu fluida (Steam Tables, CoolProp, air laut), operasi unit di luar tabel dan daftar kotak hitam (misalnya unit skrip Python), dua fasa cair dalam flash, atau iterasi Newton yang tidak konvergen (atau macet: lima iterasi yang tidak menurunkan separuh jumlah kuadrat residu) diserahkan ke solver simultan, dengan pesan yang memberikan alasannya. Loop tanpa pengganti atas apa yang hilang (loop glikol yang kehilangannya hanya menuju produk) tidak memiliki inventaris yang terdefinisi baik pada keadaan tunak, dan langkah Newton macet padanya.

###### Setelah penyelesaian

Solusi ditulis ke dalam aliran dan satu lintasan operasi unit dijalankan padanya, sehingga setiap unit menyimpan hasilnya. Log mencantumkan residu terbesar setiap iterasi beserta persamaannya, dan baris terakhir memberikan jumlah iterasi, persamaan, flash, perhitungan kotak hitam, dan waktu.

###### Kinerja

Pada masalah Cavett (empat drum flash pada temperatur tetap, tiga kompresor, satu mixer, dan tiga recycle) solver menutup 360 persamaan dalam 3 iterasi Newton dan 1.1 s, dengan recycle tertutup hingga $3\times10^{-10}$ kg/s; solver simultan lewat lintasan membutuhkan 14 s pada berkas yang sama. Pada diagram alir dengan kolom ChemSep (CAPE-OPEN), masing-masing diselesaikan sebagaimana disimpan:







| **Diagram Alir** | **Persamaan** | **Sekuensial** | **Berorientasi persamaan** |
|:---|---:|---:|---:|
| Sintesis metanol (loop reaktor, satu kolom) | 253 | 119 s | 4.9 s |
| Kolom bertumpuk (tiga kolom) | 61 | 19.5 s | 13.2 s |
| Metanol dan kloroform, ayunan tekanan | 26 | 2.8 s | 6.6 s |
| Pengolahan gas alam dengan turbo-ekspansi (tiga kolom) | 1576 | 5.8 s | 38 s |



Solver berorientasi persamaan unggul di mana solver sekuensial membutuhkan banyak lintasan mengitari loop yang saling berinteraksi, dan kalah di mana ia menghabiskan waktu pada solver kolom itu sendiri di dalam iterasi Newton dan solver sekuensial menutup dalam satu atau dua lintasan.

###### Keterbatasan

- Konversi yang tidak dapat ditopang oleh reaktan tidak dibatasi seperti solver milik Reaktor Konversi membatasinya.

- Lintasan akhir menghitung ulang unit, yang flash tekanan-entalpinya menutup hingga toleransinya sendiri: temperatur keluaran dapat berbeda dari solusi berorientasi persamaan sebesar beberapa perseribu kelvin.

- Iterasi Penukar Panas itu sendiri pada $U$ dan $A$ berhenti bila beban bergerak kurang dari 0.1 %; solver berorientasi persamaan menutup $Q = U A F\,\Delta T_{\mathrm{lm}}$, sehingga keduanya berbeda sebesar itu.

- Solver Reaktor Kesetimbangan itu sendiri berhenti bila kuadrat $\ln(\prod b_i^{\nu_i}/K)$ berjumlah $10^{-3}$, dan minimisasi Reaktor Gibbs dalam margin yang serupa; Persamaan [7](#eq:eo_chemical_equilibrium) ditutup hingga $10^{-6}$, sehingga hasilnya berbeda sebesar itu.

- Loop yang inventarisnya dibiarkan bebas oleh spesifikasi membuat langkah Newton macet: loop glikol tanpa pengganti, atau dua kolom mengitari recycle yang keduanya menetapkan laju alir bawahnya, sehingga umpan saja menutup neraca keseluruhan.

- Unit dengan persamaan sendiri di sebelah aliran satu komponen dianggap sebagai kotak hitam, sehingga diagram alir fluida murni diselesaikan lebih lambat.

#### Memilih solver {#sec:choosing_solver}







|  | **Sekuensial-modular** | **Simultan** | **Berorientasi persamaan** |
|:---|:---|:---|:---|
| Variabel tidak diketahui | aliran yang di-tear pada setiap recycle, variabel setiap adjust, satu per satu | setiap aliran yang di-tear dan variabel adjust sekaligus | T, P, dan laju alir setiap aliran, dan variabel adjust |
| Operasi unit | modelnya sendiri, lintasan demi lintasan | modelnya sendiri, satu lintasan untuk setiap evaluasi | persamaannya, dengan turunan analitis; yang lain melalui modelnya sendiri |
| Iterasi | substitusi, Wegstein atau Broyden per recycle; loop adjust bersarang | Newton teredam atas lintasan | Newton teredam atas semua persamaan |
| Turunan | tidak ada | beda hingga lintasan, atau sensitivitas unit | analitis (flash dengan teorema fungsi implisit), beda hingga untuk kotak hitam |
| Recycle ditutup hingga | toleransi recycle | toleransi recycle | $10^{-7}$ dari laju alir setiap aliran |
| Terbaik pada | diagram alir dengan kopel longgar, satu recycle | recycle yang berinteraksi, adjust di dalam recycle, penyelesaian berulang | diagram alir dengan kopel erat dari unit dengan persamaan; spesifikasi desain |
| Lemah pada | loop yang berinteraksi, adjust di dalam recycle | diagram alir yang lintasannya lambat (kolom), karena Jacobian membutuhkan banyak lintasan | diagram alir yang didominasi kotak hitam (kolom CAPE-OPEN); loop dengan inventaris bebas |



Ketiganya memberikan jawaban yang sama dalam batas toleransinya. Masing-masing beralih ke solver sebelumnya: solver berorientasi persamaan ke solver simultan, dan solver simultan ke solver sekuensial.

