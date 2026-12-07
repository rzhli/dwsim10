# Blok Flowsheet Simulasi Dinamis

#### Pengukur Analog (*Analog Gauge*)

Menampilkan pengukur analog pada flowsheet. Pengukur dikaitkan dengan properti sebuah objek pada flowsheet.

#### Pengukur Digital (*Digital Gauge*)

Menampilkan pengukur digital pada flowsheet. Pengukur dikaitkan dengan properti sebuah objek pada flowsheet.

#### Pengukur Level (*Level Gauge*)

Menampilkan pengukur level pada flowsheet. Pengukur dikaitkan dengan properti sebuah objek pada flowsheet.

#### Pengendali PID (*PID Controller*)

Teks pengantar diambil dari Wikipedia: <https://en.wikipedia.org/wiki/PID_controller>

##### Pendahuluan

Pengendali proporsional–integral–derivatif (pengendali PID atau pengendali tiga suku) adalah mekanisme lingkar kendali yang menggunakan umpan balik dan banyak digunakan dalam sistem kendali industri serta berbagai aplikasi lain yang memerlukan kendali termodulasi kontinu. Pengendali PID secara kontinu menghitung nilai galat ${\displaystyle e(t)}$ sebagai selisih antara set point (SP) yang diinginkan dan variabel proses (PV) terukur, lalu menerapkan koreksi berdasarkan suku proporsional, integral, dan derivatif (masing-masing dilambangkan P, I, dan D), sehingga dinamai demikian.

Secara praktis, pengendali ini secara otomatis menerapkan koreksi yang akurat dan responsif pada fungsi kendali. Contoh sehari-hari adalah cruise control pada mobil, ketika mendaki bukit akan menurunkan kecepatan jika hanya daya mesin konstan yang diterapkan. Algoritma PID pengendali mengembalikan kecepatan terukur ke kecepatan yang diinginkan dengan keterlambatan dan overshoot minimal dengan meningkatkan daya keluaran mesin.

##### Operasi Dasar

Ciri pembeda pengendali PID adalah kemampuan menggunakan tiga suku kendali, yaitu pengaruh proporsional, integral, dan derivatif terhadap keluaran pengendali, untuk menerapkan kendali yang akurat dan optimal. Diagram blok pada ([1](#fig:dyn1-1)) menunjukkan prinsip bagaimana suku-suku ini dihasilkan dan diterapkan. Diagram tersebut menunjukkan pengendali PID, yang secara kontinu menghitung nilai galat $e(t)$ sebagai selisih antara set point yang diinginkan $\textrm{SP}=r(t)$ dan variabel proses terukur $\textrm{PV}=y(t)$ , lalu menerapkan koreksi berdasarkan suku proporsional, integral, dan derivatif. Pengendali berupaya meminimalkan galat dari waktu ke waktu dengan menyesuaikan variabel kendali $u(t)$ , seperti bukaan katup kendali, ke nilai baru yang ditentukan oleh jumlah terbobot suku-suku kendali.



<a id="fig:dyn1-1"></a>
![<span id="fig:dyn1-1" data-label="fig:dyn1-1"></span>Diagram blok pengendali PID dalam lingkar umpan balik. r(t) adalah nilai proses yang diinginkan atau set point (SP), dan y(t) adalah nilai proses terukur (PV). (sumber: wikipedia)](images/screens60/PID_en.png)

*Gambar 1: <span id="fig:dyn1-1" data-label="fig:dyn1-1"></span>Diagram blok pengendali PID dalam lingkar umpan balik. r(t) adalah nilai proses yang diinginkan atau set point (SP), dan y(t) adalah nilai proses terukur (PV). (sumber: wikipedia)*



Dalam model ini:

- Suku **P** sebanding dengan nilai saat ini galat PV − SP $e(t)$ . Misalnya, jika galat besar dan positif, keluaran kendali akan besar dan positif secara proporsional, dengan memperhitungkan faktor penguatan “K”. Penggunaan kendali proporsional saja akan menghasilkan galat antara set point dan nilai proses aktual, karena kendali ini memerlukan galat untuk menghasilkan respons proporsional. Jika tidak ada galat, tidak ada respons korektif.

- Suku **I** memperhitungkan nilai-nilai galat PV − SP di masa lalu dan mengintegrasikannya terhadap waktu untuk menghasilkan suku I. Misalnya, jika masih ada galat PV − SP residu setelah penerapan kendali proporsional, suku integral berupaya menghilangkan galat residu tersebut dengan menambahkan efek kendali berdasarkan nilai kumulatif historis galat. Ketika galat telah hilang, suku integral berhenti bertambah. Akibatnya efek proporsional mengecil seiring galat berkurang, tetapi hal ini dikompensasi oleh efek integral yang bertambah.

- Suku **D** adalah perkiraan terbaik tren galat PV − SP di masa depan, berdasarkan laju perubahannya saat ini. Suku ini kadang-kadang disebut “kendali antisipatif”, karena secara efektif berupaya mengurangi efek galat SP − PV dengan memberikan pengaruh kendali yang dihasilkan oleh laju perubahan galat. Semakin cepat perubahannya, semakin besar efek pengendalian atau peredamannya.







Penalaan Keseimbangan efek-efek ini dicapai melalui penalaan lingkar untuk menghasilkan fungsi kendali yang optimal. Konstanta penalaan ditunjukkan sebagai “K” dan harus diturunkan untuk setiap aplikasi kendali, karena bergantung pada karakteristik respons seluruh lingkar di luar pengendali. Karakteristik ini bergantung pada perilaku sensor pengukur, elemen kendali akhir (seperti katup kendali), keterlambatan sinyal kendali apa pun, dan proses itu sendiri. Nilai perkiraan konstanta biasanya dapat dimasukkan terlebih dahulu dengan mengetahui jenis aplikasinya, tetapi nilai tersebut biasanya disempurnakan, atau ditala, dengan “menyentak” proses dalam praktik, yaitu memberikan perubahan set point dan mengamati respons sistem.

Aksi kendali Model matematis dan lingkar praktis di atas keduanya menggunakan aksi kendali “langsung” untuk semua suku, yang berarti galat positif yang meningkat menghasilkan keluaran kendali positif yang meningkat pada suku-suku yang dijumlahkan untuk menerapkan koreksi. Namun, keluaran disebut bekerja “balik” jika perlu menerapkan aksi korektif negatif. Misalnya, jika katup pada lingkar aliran bukaannya 100–0% untuk keluaran kendali 0–100%, berarti aksi pengendali harus dibalik. Beberapa skema kendali proses dan elemen kendali akhir memerlukan aksi balik ini. Contohnya adalah katup untuk air pendingin, yang mode fail-safe-nya, jika sinyal hilang, adalah bukaan katup 100%; karena itu keluaran pengendali 0% harus menyebabkan bukaan katup 100%.

Integral wind-up Integral wind-up, juga dikenal sebagai integrator wind-up atau reset wind-up, mengacu pada situasi dalam pengendali umpan balik PID ketika terjadi perubahan set point yang besar (misalnya perubahan positif) dan suku integral mengakumulasi galat yang signifikan selama kenaikan (wind-up), sehingga melampaui target (overshoot) dan terus meningkat selagi galat terakumulasi ini dibongkar (diimbangi oleh galat ke arah berlawanan). Masalah khususnya adalah overshoot yang berlebihan. Masalah ini dapat diatasi dengan mencegah suku integral terakumulasi di atas atau di bawah batas yang telah ditentukan (wind-up guard).



##### Bentuk matematis

Fungsi kendali keseluruhan


\[
{\displaystyle u(t)=K_{\text{p}}e(t)+K_{\text{i}}\int_{0}^{t}e(t')\,dt'+K_{\text{d}}{\frac{de(t)}{dt}},}
\]


dengan ${\displaystyle K_{\text{p}}}$ , ${\displaystyle K_{\text{i}}}$ , dan ${\displaystyle K_{\text{d}}}$ , semuanya non-negatif, menyatakan koefisien untuk suku proporsional, integral, dan derivatif (kadang dilambangkan P, I, dan D).

##### Penggunaan selektif suku kendali

Meskipun pengendali PID memiliki tiga suku kendali, beberapa aplikasi hanya memerlukan satu atau dua suku untuk memberikan kendali yang sesuai. Hal ini dicapai dengan mengatur parameter yang tidak digunakan ke nol dan disebut pengendali PI, PD, P, atau I jika aksi kendali lainnya tidak ada. Pengendali PI cukup umum pada aplikasi yang aksi derivatifnya akan sensitif terhadap derau pengukuran, tetapi suku integral sering diperlukan agar sistem mencapai nilai targetnya.

##### Tinjauan metode penalaan

Ada beberapa metode untuk menala lingkar PID. Metode yang paling efektif umumnya melibatkan pengembangan suatu bentuk model proses, kemudian memilih P, I, dan D berdasarkan parameter model dinamis. Metode penalaan manual dapat memakan waktu relatif lama, terutama untuk sistem dengan waktu lingkar yang panjang.

Pilihan metode akan sangat bergantung pada apakah lingkar dapat diambil luring untuk penalaan, dan pada waktu respons sistem. Jika sistem dapat diambil luring, metode penalaan terbaik sering kali melibatkan pemberian perubahan langkah pada masukan sistem, pengukuran keluaran sebagai fungsi waktu, dan penggunaan respons ini untuk menentukan parameter kendali.

###### Penalaan manual

Jika sistem harus tetap daring, salah satu metode penalaan adalah dengan terlebih dahulu mengatur nilai $K_{i}$ dan $K_{d}$ ke nol. Naikkan $K_{p}$ sampai keluaran lingkar berosilasi, lalu $K_{p}$ harus diatur sekitar setengah dari nilai itu untuk respons tipe “peluruhan seperempat amplitudo”. Kemudian naikkan $K_{i}$ sampai offset apa pun terkoreksi dalam waktu yang cukup untuk proses tersebut. Namun, $K_{i}$ yang terlalu besar akan menyebabkan ketidakstabilan. Terakhir, naikkan $K_{d}$ , jika diperlukan, sampai lingkar cukup cepat mencapai acuannya setelah gangguan beban. Namun, $K_{d}$ yang terlalu besar akan menyebabkan respons berlebihan dan overshoot. Penalaan lingkar PID yang cepat biasanya sedikit melampaui target agar mencapai set point lebih cepat; namun, beberapa sistem tidak dapat menerima overshoot, dalam hal ini diperlukan sistem lingkar tertutup teredam lebih (overdamped), yang memerlukan pengaturan $K_{p}$ yang jauh kurang dari setengah pengaturan $K_{p}$ yang menyebabkan osilasi.




![Ringkasan penalaan manual PID.](images/screens60/table2_pid.png)

*Ringkasan penalaan manual PID.*



###### Metode Ziegler–Nichols

Metode penalaan heuristik lainnya secara formal dikenal sebagai metode Ziegler–Nichols, yang diperkenalkan oleh John G. Ziegler dan Nathaniel B. Nichols pada tahun 1940-an. Seperti pada metode di atas, penguatan $K_{i}$ dan $K_{d}$ mula-mula diatur ke nol. Penguatan proporsional dinaikkan sampai mencapai penguatan puncak (ultimate gain), $K_{u}$ , yang pada titik itu keluaran lingkar mulai berosilasi secara konstan. $K_{u}$ dan periode osilasi $T_{u}$ digunakan untuk mengatur penguatan sebagai berikut:




![Penalaan Ziegler-Nichols.](images/screens60/table1_pid.png)

*Penalaan Ziegler-Nichols.*



Penguatan ini berlaku untuk bentuk PID paralel yang ideal. Jika diterapkan pada bentuk PID standar, hanya parameter waktu integral dan derivatif ${\displaystyle T_{i}}$ dan $T_{d}$ yang bergantung pada periode osilasi $T_{u}$ .

##### Implementasi DWSIM

Model Pengendali PID (*PID Controller*) di DWSIM memungkinkan Anda mengonfigurasi $K_{p}$ , $K_{i}$ , dan $K_{d}$ , menetapkan jenis aksi (langsung atau balik), menetapkan nilai Pelindung Wind-Up Integral (*Wind-Up Guard*), serta mengaktifkan/menonaktifkan pengendali. Pada mode Panel Kendali (*Control Panel*) (Waktu Nyata), mengklik ikon Pengendali PID akan menampilkan panel kecil tempat Anda dapat mengaktifkan atau menonaktifkannya, mengaturnya ke mode operasi AUTO atau MANUAL, dan mengubah nilai SP dan/atau MV.

###### Bentuk PID

DWSIM mendukung dua bentuk pengendali PID. Bentuk **Paralel** (default) menghitung ketiga suku secara independen:



\[
u=K_{p}\,e+K_{i}\int e\,dt+K_{d}\,\frac{de}{dt}+\mathrm{offset}
\]


Bentuk **ISA/Standar** menyatakan pengendali dalam penguatan proporsional $K_{p}$ , waktu integral $T_{i}=K_{p}/K_{i}$ , dan waktu derivatif $T_{d}=K_{d}/K_{p}$ :



\[
u=K_{p}\left(\beta\,e+\frac{1}{T_{i}}\int e\,dt+T_{d}\,\frac{de}{dt}\right)+\mathrm{offset}
\]


dengan $\beta$ adalah bobot set point untuk suku proporsional (lihat di bawah).

###### Peningkatan Derivatif

Dua opsi mengurangi sensitivitas terhadap derau dan derivative kick pada suku derivatif:

- **Koefisien Filter Derivatif** ( $\alpha$ , rentang 0 sampai 1): menerapkan filter eksponensial orde pertama pada derivatif mentah. $D_{\mathrm{filt}}=\alpha\,D_{\mathrm{filt}}+(1-\alpha)\,D_{\mathrm{raw}}$ . Nilai 0 menonaktifkan filter (default).

- **Derivatif pada PV**: ketika diaktifkan, suku derivatif dihitung dari perubahan variabel proses dan bukan dari perubahan sinyal galat. Hal ini menghilangkan derivative kick ketika set point berubah mendadak.

###### Pembobotan Set Point

Dua faktor bobot memungkinkan pengendali merespons secara berbeda terhadap perubahan set point dibandingkan gangguan beban:

- **Bobot Set Point P** ( $\beta$ , default 1.0): menskalakan kontribusi set point pada suku proporsional. Menurunkan $\beta$ di bawah 1.0 melunakkan respons awal terhadap perubahan set point, mengurangi overshoot sambil mempertahankan penolakan gangguan penuh.

- **Bobot Set Point D** ( $\gamma$ , default 1.0): menskalakan kontribusi set point pada suku derivatif, memberikan kendali tambahan atas respons transien.

###### Transfer Tanpa Hentakan (Bumpless Transfer)

Ketika pengendali beralih dari mode Manual ke Auto, suku integral dihitung ulang secara otomatis sehingga keluaran pengendali sesuai dengan nilai keluaran manual saat ini pada saat pengalihan. Hal ini mencegah lonjakan keluaran mendadak selama transisi mode.

###### Batas Keluaran

Keluaran pengendali dapat dibatasi di antara nilai minimum dan maksimum yang dapat dikonfigurasi. Selain itu, pelindung wind-up integral membatasi suku integral yang terakumulasi untuk mencegah overshoot berlebihan setelah perubahan set point yang besar atau galat yang berkelanjutan.

###### Kendali Kaskade

DWSIM mendukung kendali kaskade dengan menghubungkan dua pengendali PID. Atur properti **Cascade Master ID** (*Cascade Master*) pada pengendali dalam (slave) ke nama pengendali luar (master). Keluaran pengendali master kemudian menjadi set point pengendali slave pada setiap langkah waktu. Gunakan properti **Urutan Eksekusi** (*Execution Order*) untuk memastikan bahwa pengendali master dieksekusi sebelum slave.

###### Kendali Feedforward

Jalur kompensasi feedforward dapat ditambahkan ke pengendali PID mana pun untuk meningkatkan penolakan gangguan. Konfigurasikan properti berikut:

- **Variabel Gangguan** (*Disturbance Variable*): gangguan terukur (objek simulasi dan properti).

- **Gain Feedforward** (*Feedforward Gain*): gain statis yang menghubungkan perubahan gangguan dengan koreksi keluaran yang diperlukan.

- **Feedforward Lag Time**: menerapkan filter lag orde pertama pada pengukuran gangguan untuk menghaluskan aksi feedforward.

Keluaran feedforward ditambahkan ke keluaran PID sebelum pembatasan keluaran diterapkan.




![Parameter Pengendali PID.](images/screens60/pid_props.png)

*Parameter Pengendali PID.*






![Editor PID pada mode Panel Kendali (Waktu Nyata).](images/screens60/pid_cp.png)

*Editor PID pada mode Panel Kendali (Waktu Nyata).*



#### Pengendali MPC (*MPC Controller*)

##### Pendahuluan

Model Predictive Control (MPC) adalah strategi kendali proses lanjutan yang menggunakan model dinamis proses untuk memprediksi perilaku di masa depan dan mengoptimalkan aksi kendali pada horizon waktu terbatas. Berbeda dengan pengendali PID lingkar tunggal, MPC dapat menangani sistem multi-masukan multi-keluaran (MIMO) dengan kendala pada masukan maupun keluaran secara bersamaan.

DWSIM mengimplementasikan algoritma Dynamic Matrix Control (DMC), salah satu formulasi MPC yang paling banyak digunakan di industri proses. Pengendali menggunakan model respons tangga untuk menghubungkan perubahan variabel yang dimanipulasi (MV) dengan efeknya pada variabel terkendali (CV). Gangguan terukur (DV) dengan model tersendiri menambahkan feedforward.

##### Parameter Konfigurasi (*Configuration Parameters*)

Pengendali MPC memiliki parameter penalaan utama berikut:

- **Horizon Prediksi** (*Prediction Horizon*) ( $P$ ): jumlah langkah waktu ke depan yang digunakan pengendali untuk memprediksi keluaran proses. Horizon yang lebih panjang menangkap lebih banyak dinamika proses tetapi menambah komputasi. Default: 30.

- **Horizon Kendali** (*Control Horizon*) ( $M$ ): jumlah gerakan kendali ke depan yang dihitung oleh pengoptimal. Setelah $M$ langkah, gerakan kendali dipertahankan konstan selama sisa horizon prediksi. Default: 5.

- **Waktu Sampling** (*Sample Time*): selang waktu dalam detik antara aksi kendali yang berurutan. Pada eksekusi dinamis, pengendali bertindak pada kelipatan bulat dari interval kendali integrator (langkah integrasi dikali laju perhitungan kendali): waktu sampling dibulatkan ke kelipatan terdekat, dan waktu sampling yang lebih pendek dari satu interval membuat pengendali bertindak pada setiap interval. Koefisien respons tangga dihasilkan pada interval yang benar-benar digunakan. Default: 1.0 s.

- **Bobot Penekanan Perubahan** (*Move Suppression Weight*) ( $\lambda$ ): memberi penalti pada gerakan kendali yang besar untuk menghasilkan lintasan MV yang lebih mulus. Nilai yang lebih tinggi menghasilkan kendali yang lebih konservatif dan lebih lambat. Bobot ini relatif terhadap diagonal rata-rata $A^{T}QA$ untuk setiap MV, sehingga tidak memiliki satuan dan mempertahankan maknanya berapa pun besar gain proses. Nilai antara 0.1 dan 1 sesuai untuk sebagian besar lingkar; $\lambda=0$ memberikan respons tercepat dan terlalu agresif untuk proses integrasi. Default: 0.1.

- **Gunakan Gangguan Terukur** (*Use Measured Disturbances*): mengaktifkan atau menonaktifkan feedforward dari model gangguan. Jika dinonaktifkan, pengendali tetap membaca dan mencatat gangguan. Default: aktif.

Horizon prediksi dikali waktu sampling harus mencakup sebagian besar respons proses (waktu mati ditambah tiga sampai empat konstanta waktu). Horizon kendali 1 memberikan respons yang mulus dan lebih lambat; 3 sampai 5 gerakan memberikan respons yang lebih cepat.

##### Variabel Terkendali dan Variabel Manipulasi (*Manipulated Variables*)

Setiap variabel terkendali (CV) dikaitkan dengan properti objek simulasi dan dapat dikonfigurasi dengan:

- **Nilai Min/Maks**: rentang operasi yang diinginkan untuk CV. Pengendali mengarahkan CV ke titik tengah rentang ini.

- **Bobot** (*Weight*): kepentingan relatif CV ini dalam sasaran kendali. CV berbobot lebih tinggi diprioritaskan ketika pengendali harus membuat kompromi.

Setiap variabel yang dimanipulasi (MV) juga dikaitkan dengan properti objek simulasi dan dapat dikonfigurasi dengan kendala minimum dan maksimum yang membatasi rentang fisik MV.

##### Model Respons Tangga (*Step Response Models*)

Pengendali MPC memerlukan model respons tangga untuk setiap pasangan CV-MV yang menjelaskan bagaimana perubahan tangga satu satuan pada MV memengaruhi CV dari waktu ke waktu. Setiap model didefinisikan oleh fungsi transfer orde pertama ditambah waktu mati (FOPDT):



\[
G(s)=\frac{K}{\tau\,s+1}\,e^{-\theta\,s}
\]


dengan $K$ adalah gain proses, $\tau$ adalah konstanta waktu, dan $\theta$ adalah waktu mati. Koefisien respons tangga dihasilkan secara otomatis dari parameter ini menggunakan:



\[
y(t)=K\left(1-e^{-(t-\theta)/\tau}\right),\quad t\geq\theta
\]


Untuk mengidentifikasi parameter FOPDT bagi pasangan CV-MV tertentu, lakukan uji tangga: berikan perubahan tangga kecil pada MV dan catat respons CV dari waktu ke waktu. Dari kurva respons, tentukan gain (rasio perubahan CV keadaan tunak terhadap perubahan MV), konstanta waktu (waktu untuk mencapai 63.2% nilai akhir setelah respons dimulai), dan waktu mati (keterlambatan awal sebelum CV mulai merespons).

Level yang digerakkan oleh katup keluaran terus naik atau turun setelah tangga pada MV. Untuk CV semacam ini, tandai model sebagai**Integrating**: gain kemudian adalah kemiringan respons, dalam satuan CV per satuan MV per detik (untuk level, minus perubahan laju alir keluar per satuan bukaan dibagi massa jenis cairan dan luas penampang tangki), konstanta waktu adalah lag opsional sebelum ramp, dan respons tangga menjadi



\[
y(t)=K\left[(t-\theta)-\tau\left(1-e^{-(t-\theta)/\tau}\right)\right],\quad t\geq\theta
\]


Pengendali juga memperlakukan galat model dari CV integrasi sebagai ramp, sehingga level kembali ke set point setelah perubahan laju alir masuk.

##### Hukum Kendali

Pada setiap langkah kendali $k$ , pengendali menyimpan $\hat{y}(k+i)$ , nilai CV yang diprediksi dari semua gerakan MV sebelumnya. Prediksi digeser satu sampel, diperbarui dengan gerakan MV yang terukur sejak langkah terakhir, dan dipindahkan ke pengukuran oleh galat model $d(k)=y(k)-\hat{y}(k)$ . Respons bebas pada horizon prediksi adalah



\[
\hat{y}^{0}(k+i)=\hat{y}(k+i)+d(k)\quad\left(+\,i\,d(k)\ \text{for an integrating CV}\right),\quad i=1\ldots P
\]


$M$ gerakan ke depan $\Delta u$ meminimalkan $\left\Vert r-\hat{y}^{0}-A\Delta u\right\Vert _{Q}^{2}+\Delta u^{T}R\,\Delta u$ , dengan $r$ adalah set point (tengah rentang CV), $A$ adalah matriks dinamis yang dibangun dari koefisien respons tangga ( $A_{ij}=s_{i-j+1}$ untuk $i\geq j$ , nol selain itu), $Q$ memuat bobot CV, dan $R$ adalah $\lambda$ kali diagonal rata-rata $A^{T}QA$ :



\[
\Delta u=\left(A^{T}QA+R\right)^{-1}A^{T}Q\left(r-\hat{y}^{0}\right)
\]


Hanya gerakan pertama setiap MV yang diterapkan, dibatasi pada batas MV, dan perhitungan diulang pada langkah berikutnya. Gerakan yang dilakukan operator atau dibatasi oleh clamp masuk ke prediksi sebagaimana terukur.

##### Gangguan Terukur (*Measured Disturbances*)

Gangguan terukur (DV) adalah properti flowsheet yang dibaca pengendali dan tidak digerakkannya, seperti laju alir umpan ke tangki. Jika dihubungkan ke CV oleh model gangguan, DV bertindak sebagai feedforward: pengendali menggerakkan MV segera setelah gangguan berubah, sebelum CV menyimpang dari targetnya.

Model gangguan memiliki bentuk yang sama dengan model respons tangga, orde pertama ditambah waktu mati atau integrasi, dengan gain dalam satuan CV per satuan DV (per satuan DV per detik untuk model integrasi). Pada setiap langkah kendali, perubahan setiap DV sejak langkah terakhir, $\Delta v(k)=v(k)-v(k-1)$ , masuk ke prediksi seperti gerakan MV:



\[
\hat{y}(k+i)\leftarrow\hat{y}(k+i)+s_{i+1}^{d}\,\Delta v(k),\quad i=0,1,\ldots
\]


dengan $s^{d}$ adalah koefisien respons tangga model gangguan. Gangguan dianggap konstan sepanjang horizon, sehingga respons bebas membawa seluruh efek yang diprediksi dari perubahan masa lalunya dan galat model $d(k)$ hanya menyimpan apa yang tidak dijelaskan oleh model. Matriks dinamis dan hukum kendali tetap sebagaimana adanya, karena gangguan bukan variabel keputusan. Model gangguan integrasi menjadikan CV-nya CV integrasi, dengan ekstrapolasi ramp galat model. Perubahan ditempatkan satu sampel di masa lalu, seperti gerakan MV, yang tepat ketika waktu sampling sama dengan langkah integrasi: kejadian pada jadwal dinamis diterapkan tepat setelah pengendali.

Feedforward bermanfaat ketika gangguan mencapai CV melalui lag atau waktu mati. Pada level yang diumpan langsung oleh aliran gangguan, ekstrapolasi ramp galat model sudah melihat kemiringan baru satu sampel setelah tangga, dan pengendali menggerakkan katup dengan cara yang sama dengan atau tanpa model gangguan. Dengan tangki kedua di depan tangki terkendali, lag sekitar 115 s, model gangguan menurunkan deviasi level terbesar setelah tangga umpan dari 10 ke 15 kg/s dari 0.027 m menjadi 0.009 m.

Gangguan tanpa model, atau dengan Gunakan Gangguan Terukur dinonaktifkan, membiarkan gerakan persis seperti tanpa gangguan. Gangguan yang tidak dapat dibaca (objeknya telah dihapus) tidak menghasilkan gerakan. Grafik DV Trends menampilkan nilai gangguan yang dicatat pada setiap langkah kendali.

##### Implementasi DWSIM

Pengendali MPC tersedia di palet Blok Flowsheet Simulasi Dinamis. Untuk menyiapkan pengendali MPC:

1.  Tambahkan variabel terkendali (CV) dengan memilih objek simulasi dan propertinya. Tetapkan rentang operasi yang diinginkan (min/maks) dan bobot relatif untuk setiap CV.

2.  Tambahkan variabel yang dimanipulasi (MV) dengan memilih objek simulasi dan properti yang akan disesuaikan pengendali. Tetapkan kendala fisik (min/maks) untuk setiap MV.

3.  Tambahkan model respons tangga untuk setiap pasangan CV-MV. Masukkan parameter FOPDT (gain, konstanta waktu, waktu mati) yang diperoleh dari uji tangga atau pengetahuan proses, dan tandai model sebagai integrasi untuk level atau CV lain yang mengintegrasikan MV. Pengendali menghasilkan koefisien respons tangga diskret secara otomatis.

4.  Secara opsional, tambahkan gangguan terukur (DV) dan model gangguan untuk setiap CV yang dipengaruhi gangguan, dengan gain, konstanta waktu, waktu mati, dan opsi integrasinya, seperti pada model respons tangga.

5.  Konfigurasikan horizon prediksi, horizon kendali, waktu sampling, dan bobot penekanan perubahan.

Pengendali MPC dipanggil pada setiap perhitungan kendali integrator dinamis dan bertindak pada waktu sampling. Pengendali membaca nilai CV saat ini, menghitung gerakan MV optimal berdasarkan model respons tangga serta bobot dan kendala yang dikonfigurasi, dan menerapkan gerakan kendali pertama pada simulasi. Properti Urutan Eksekusi (*Execution Order*) menentukan urutan evaluasi beberapa pengendali jika lebih dari satu ada di flowsheet. Variabel, model respons tangga dan gangguan, serta penalaan disimpan bersama berkas simulasi.

#### Pengendali Python (*Python Controller*)

**Pengendali Python** adalah pengendali mode dinamis kustom yang hubungan antara Variabel Proses, Set-Point, dan Variabel yang Dimanipulasi (*Manipulated Variable*) didefinisikan oleh skrip IronPython.

Untuk informasi lebih lanjut, periksa contoh *Dynamic Water Tank Level Control with Custom Controller*.




![Contoh kode Pengendali Python.](images/screens83/v83-5.png)

*Contoh kode Pengendali Python.*



#### Kotak Masukan (*Input Box*)

Kotak Masukan dapat dikaitkan dengan properti sebuah objek pada flowsheet. Mengklik kotak akan menampilkan bidang masukan tempat pengguna dapat memperbarui nilai properti secara langsung.

#### Saklar (Switch)

Saklar dapat dikaitkan dengan properti sebuah objek pada flowsheet. Mengubah nilai saklar akan memperbarui properti terkait di antara dua nilai yang telah ditentukan.

