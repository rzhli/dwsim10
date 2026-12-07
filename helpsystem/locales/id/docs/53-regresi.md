# Regresi

#### Fungsi Objektif

Pencocokan meminimalkan jumlah kuadrat deviasi berbobot,


\[
F=\sum_{k}\left[w_{k}\,\frac{y_{k}^{\mathrm{calc}}-y_{k}^{\mathrm{meas}}}{y_{\max}}\right]^{2},
\]


dengan $y_{\max}$ adalah nilai terukur terbesar dari kolom titik tersebut. Pembagian dengan nilai terbesar kolom menjaga titik yang mendekati nol (cairan pertama di bawah titik embun, gas terakhir dalam larutan) agar tidak mendominasi. Nilai terukur yang tidak dapat dihasilkan simulasi dihitung sebagai deviasi 100 %. Bobot nol menampilkan besaran dalam hasil tanpa mencocokkannya.

Percobaan baru dimulai dengan bobot 5 pada tekanan saturasi dan 3 pada densitas. Rasio gas-minyak larutan, Bo, dan Bt dari pembebasan diferensial bergantung pada minyak residu dari tahap terakhir, yang diukur laboratorium dengan akurasi terendah; jika laporan memungkinkan, cocokkan volume minyak dan gas yang dikeluarkan, yang dirujuk ke titik gelembung, lalu atur ketiganya ke nol.

#### Variabel

Parameter interaksi metana (pengali):  
paling banyak menggeser tekanan saturasi.

Translasi volume fraksi berat (pengali):  
menggeser densitas cairan tanpa mengubah kesetimbangan fasa.

Tc, pc, dan faktor asentrik fraksi berat (pengali):  
mengubah kesetimbangan dan volume sekaligus.

Bentuk distribusi fraksi berat:  
mendistribusikan ulang fraksi berat antara fraksi ringan dan berat. Variabel ini sering menjadi yang dibutuhkan kondensat gas untuk mencocokkan liquid dropout-nya.

Massa molar fraksi berat (pengali):  
massa molar terukur dari C7+ dapat meleset beberapa persen, dan batas variabel ini harus mencerminkannya.

Viskositas (LBC): volume kritis fraksi berat (pengali):  
variabel yang lazim untuk mencocokkan viskositas terukur dengan korelasi Lohrenz-Bray-Clark. Variabel ini hanya mengubah viskositas.

Viskositas (LBC): koefisien 2 sampai 5 (pengali):  
koefisien polinomial dari korelasi. Koefisien ini berkorelasi kuat satu sama lain dan dengan volume kritis: gunakan satu atau dua.

Viskositas (keadaan berkorespondensi): koefisien dan eksponen massa molar (pengali):  
dua parameter massa molar campuran dari model Pedersen.

Viskositas terukur masuk ke fungsi objektif hanya ketika variabel model viskositas sedang dicocokkan, sehingga tidak menarik perilaku fasa. Jika hanya variabel viskositas yang dicocokkan, tidak ada yang lain yang masuk.

Minimisasi menggunakan metode Levenberg-Marquardt pada variabel yang diskalakan dengan batasnya. Langkah yang disarankan mencocokkan tekanan saturasi dengan pengali interaksi metana, lalu densitas dengan translasi volume, lalu setiap besaran dengan kedua variabel itu dan Tc, dan terakhir viskositas dengan volume kritis fraksi berat (Lohrenz-Bray-Clark) atau koefisien massa molar (keadaan berkorespondensi).

#### Apa yang Dilaporkan Pencocokan

Setelah pencocokan, tab Summary mencantumkan sensitivitas data terhadap setiap variabel dan peringatannya:

- variabel yang berakhir pada salah satu batasnya;

- variabel yang tidak direspons oleh data;

- dua variabel dengan korelasi di atas 0.95 dalam nilai absolut: data menetapkan kombinasi keduanya, dan salah satunya sebaiknya dikeluarkan dari pencocokan.

Cocokkan variabel sesedikit yang diminta oleh data. Jika translasi volume dan tekanan kritis sama-sama bebas, misalnya, data densitas jarang dapat memisahkan keduanya.

