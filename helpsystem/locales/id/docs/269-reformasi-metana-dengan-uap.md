# Reformasi Metana dengan Uap

#### Pendahuluan

Tutorial ini didasarkan pada dokumen berjudul ”Simulation of a Methane Steam Reforming Reactor”, yang dapat ditemukan [here](http://www.chem.mtu.edu/~jmkeith/fuel_cell_curriculum/kinetics/module8/ALL.doc).

Tutorial ini memperlihatkan cara membangun model simulasi yang memprediksi konversi metana dan perolehan hidrogen pada reaktor reformasi uap katalitik.

#### Latar Belakang

Gas alam banyak digunakan sebagai sumber hidrogen untuk sel bahan bakar dan aplikasi industri karena infrastruktur distribusinya sudah ada. Dalam reformasi uap, gas alam (terutama metana) bereaksi dengan uap di atas katalis menghasilkan gas sintesis (syngas) yang kaya hidrogen dan karbon monoksida, dengan karbon dioksida sebagai produk samping. Uap berlebih yang tidak bereaksi biasanya ada di dalam aliran reformat.

Reaksi reformasi uap diberikan sebagai:

CH4 + H2O ↔ 3 H2 + CO (1)

Di dalam reformer uap, reaksi pergeseran gas air juga terjadi sebagai:

CO + H2O ↔ H2 + CO2 (2)

Penjumlahan reaksi reformasi uap dan reaksi pergeseran gas air menghasilkan reaksi keseluruhan:

CH4 + 2 H2O ↔ 4 H2 + CO2 (3)

Konstanta kesetimbangan dapat dinyatakan dalam tekanan parsial (dalam atm) dan suhu dalam derajat Kelvin. Subskrip pada konstanta kesetimbangan berikut merujuk pada nomor persamaan di atas:

<span class="image placeholder" original-image-src="screens58/eq1.png" original-image-title="" width="40%">image</span>

Di dalam reaktor, metana (CH4) dan air (H2O) diumpankan sebagai reaktan, dan karbon dioksida (CO2), karbon monoksida (CO), dan hidrogen (H2) dihasilkan di atas katalis nikel pada penyangga alumina.

Dalam percobaan laboratorium, gas inert yang tidak bereaksi seperti helium (He) juga dapat hadir. Dalam bentuk yang paling umum, persamaan kekekalan untuk setiap spesies ini diberikan di bawah, dengan ***Fi*** menyatakan laju alir molar spesies i dalam mol/h, ***W*** menyatakan bobot katalis dalam g, dan ***Ri*** menyatakan laju reaksi persamaan i dalam satuan mol/(g-h):

<span class="image placeholder" original-image-src="screens58/eq2.png" original-image-title="" width="50%">image</span>

Laju reaksi diberikan oleh:

<span class="image placeholder" original-image-src="screens58/eq3.png" original-image-title="" width="50%">image</span>

Selanjutnya, koefisien dalam persamaan di atas diberikan oleh hubungan Arrhenius sebagai:

<span class="image placeholder" original-image-src="screens58/eq4.png" original-image-title="" width="40%">image</span>

Perhatikan bahwa dalam ekspresi di atas, R = 8.314 J/(mol-K) adalah konstanta gas.

#### Pernyataan Masalah

Tinjau umpan 10000 mol/h CH4, 10000 mol/h H2O, dan 100 mol/h H2 ke reaktor reformasi uap yang beroperasi pada 1000 K dan tekanan umpan 1 atm. Tentukan konversi metana keseluruhan sebagai fungsi bobot katalis hingga 382 g.

Konversi metana keseluruhan yang ditemukan pada referensi asli sama dengan **76%**. Kita akan mencoba memperoleh hasil yang sama di DWSIM.

#### Model DWSIM (Antarmuka Klasik)

1.  Buat Simulasi Keadaan Tunak Baru. Klik Batal pada wisaya Simulasi Baru.

    > 
    >
    > | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Ingat untuk* **Simpan <span class="sans-serif"></span>simulasi Anda di akhir setiap langkah.**</span> |
    > |:---|:--:|

2.  Buka **Sunting** (*Edit*) \> **Pengaturan Simulasi** (*Simulation Settings*) \> **Komponen** (*Compounds*), lalu pilih Metana, Hidrogen, Air, Karbon Monoksida, dan Karbon Dioksida untuk menambahkan senyawa tersebut ke simulasi. Tambahkan Metana sebelum Air: ekspresi laju reaksi merujuk pada reaktan dan produk menurut posisinya dalam daftar senyawa.

    


![Pemilihan Senyawa](images/screens58/tut1/tut1-1.png)

*Pemilihan Senyawa*



3.  Buka tab **Termodinamika**, pilih **Peng-Robinson (PR)** pada daftar paket properti; DWSIM langsung menambahkannya ke simulasi, dan paket itu muncul di bawah **Paket Properti yang Ditambahkan**.

    


![Pemilihan Paket Properti](images/screens58/tut1/tut1-2.png)

*Pemilihan Paket Properti*



4.  Buka tab **Sistem Satuan** dan buat Sistem Satuan baru dengan pengaturan berikut:

    


![Sistem Satuan Baru](images/screens58/tut1/tut1-6.png)

*Sistem Satuan Baru*



5.  Setelah Set Satuan ini dibuat, pilih set tersebut pada kotak kombo Sistem Satuan.

6.  Buka **Reaksi** dan buat tiga reaksi Katalitik Heterogen, dengan konfigurasi berikut (Basis: Tekanan Parsial, Fasa: Uap, Satuan Jumlah: atm, Satuan Laju: kmol/\[kg.h\]; pembilang ditampilkan pada gambar). Setiap reaksi memiliki penyebutnya sendiri: variabel R1, R2 (reaktan) dan P1, P2 (produk) dinomori menurut urutan senyawa dalam daftar, dan senyawa yang tidak ikut dalam suatu reaksi tidak memiliki variabel, sehingga suku adsorpsinya dihilangkan. Gambar memotong penyebut; ketik penyebut sebagai berikut. Overall Reaction: (1+6.65E-4\*exp(38280/8.314/T)\*R1+1.77E+5\*exp(-88680/8.314/T)\*R2/P1+6.12E-9\*exp(82900/8.314/T)\*P1)^2. Steam Reforming: (1+8.23E-5\*exp(70650/8.314/T)\*P2+6.65E-4\*exp(38280/8.314/T)\*R1+1.77E+5\*exp(-88680/8.314/T)\*R2/P1+6.12E-9\*exp(82900/8.314/T)\*P1)^2. Water Gas Shift: **(1+1.77E+5\*exp(-88680/8.314/T)\*R1/P1+6.12E-9\*exp(82900/8.314/T)\*P1+8.23E-5\*exp(70650/8.314/T)\*R2)^2**

    


![Pengaturan Overall Reaction](images/screens58/tut1/tut1-3.png)

*Pengaturan Overall Reaction*



    


![Pengaturan Steam Reforming Reaction](images/screens58/tut1/tut1-4.png)

*Pengaturan Steam Reforming Reaction*



    


![Pengaturan Water Gas Shift Reaction](images/screens58/tut1/tut1-5.png)

*Pengaturan Water Gas Shift Reaction*



7.  Tutup panel Pengaturan, lalu seret dua aliran material, satu aliran energi, dan satu PFR ke PFD Diagram Alir. Hubungkan aliran-aliran tersebut ke PFR seperti ditunjukkan pada gambar berikut:

    


![Pengaturan PFD](images/screens58/tut1/tut1-19.png)

*Pengaturan PFD*



8.  Konfigurasikan aliran masuk (MSTR-000) sebagai berikut: suhu 726.85 C (1000 K), tekanan 1.01325 bar (1 atm), dan jumlah senyawa pada tab Jumlah Senyawa dengan Basis diatur ke Laju Alir Molar (klik Terima Perubahan):

    


![Pengaturan Aliran Masuk](images/screens58/tut1/tut1-9.png)

*Pengaturan Aliran Masuk*



9.  Konfigurasikan PFR sebagai berikut. Pada tab Umum, atur Mode Perhitungan ke Isotermal. Pertahankan nilai bawaan tab Dimensi (Volume Reaktif 1 m3, Panjang Tabung 1 m). Pada tab Info Katalis, masukkan Muatan Katalis 0.386 kg/m3, Diameter Partikel Katalis 2 mm, dan Fraksi Rongga Katalis 0.4. Bobot katalis adalah Muatan Katalis dikali Volume Reaktif, yaitu 0.386 kg, mendekati 382 g pada pernyataan masalah:

    


![Pengaturan PFR](images/screens58/tut1/tut1-7.png)

*Pengaturan PFR*



10. **Catatan:** ketika Anda membuat reaksi baru, reaksi itu otomatis ditambahkan ke **Set Reaksi Bawaan**. Ketika Anda menambahkan reaktor baru ke diagram alir, reaktor tersebut otomatis dikonfigurasi untuk memakai semua reaksi yang didukung dan aktif pada Set Reaksi Bawaan. Anda dapat membuat, menyunting, dan menghapus Set Reaksi kapan saja, dan juga mengaitkan masing-masing reaktor dengan Set Reaksi yang berbeda.

11. Jalankan simulasi (tekan F5 atau klik tombol Selesaikan pada bilah alat). Tunggu hingga perhitungan selesai.

12. Setelah selesai, Anda akan mendapatkan hasil berikut (konversi metana ~ **76.1%**):

    


![Konversi akhir metana](images/screens58/tut1/tut1-11.png)

*Konversi akhir metana*



13. Buat kasus Analisis Sensitivitas baru untuk mempelajari pengaruh suhu terhadap konversi metana dari 700 sampai 1000 C. Buka **Analisis Diagram Alir** \> **Analisis Sensitivitas** lalu klik **Kasus Baru**.

14. Atur Variabel Bebas (MSTR-000, Suhu, Batas Bawah 700, Batas Atas 1000, 5 titik) dan Variabel Terikat (PFR-000, Metana: Konversi) sebagai berikut:

    


![Pengaturan kasus Analisis Sensitivitas](images/screens58/tut1/tut1-13.png)

*Pengaturan kasus Analisis Sensitivitas*



15. Buka tab Hasil lalu klik Mulai Analisis Sensitivitas. Tunggu hingga perhitungan selesai.

16. Setelah selesai, klik **Kirim Data ke Lembar Kerja Baru**.

    


![Hasil analisis](images/screens58/tut1/tut1-15.png)

*Hasil analisis*



17. Dengan rentang data terpilih pada lembar kerja, klik kanan pada rentang tersebut dan pilih **Buat Grafik XY 2D dari Pilihan**.

    


![Membuat Grafik dari Rentang Lembar Kerja](images/screens58/tut1/tut1-17.png)

*Membuat Grafik dari Rentang Lembar Kerja*



    


![Grafik yang Dibuat](images/screens58/tut1/tut1-18.png)

*Grafik yang Dibuat*



18. Anda juga dapat melihat profil konsentrasi PFR menggunakan utilitas Grafik. Buka tab Grafik pada jendela diagram alir dan klik **Tambah Grafik XY 2D Baru**, pada properti grafik atur Sumber Data ke FlowsheetObject dan Objek Sumber ke PFR-000, pilih *Profil Konsentrasi* sebagai **Jenis Grafik** dan klik **Perbarui Data Grafik:**

    


![Profil konsentrasi PFR](images/screens58/tut1/tut1-12.png)

*Profil konsentrasi PFR*



