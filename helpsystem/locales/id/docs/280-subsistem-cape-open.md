# Subsistem CAPE-OPEN

#### Pendahuluan

CAPE-OPEN (Computer-Aided Process Engineering – Open) adalah seperangkat standar antarmuka internasional untuk interoperabilitas antar komponen perangkat lunak pemodelan proses. CAPE-OPEN dibangun di atas middleware COM (dan secara historis CORBA), sehingga paket properti termodinamika, model operasi unit, dan objek pemantau diagram alir dari berbagai vendor dapat digabungkan dalam satu simulasi. Standar ini terbuka, tidak bergantung pada platform, dan tersedia secara gratis.

DWSIM mendukung sejumlah fitur CAPE-OPEN, termasuk:

###### Paket Properti (Thermo Specs 1.0 dan 1.1) {#paket-properti-thermo-specs-1.0-dan-1.1}

Anda dapat menggunakan kalkulator kesetimbangan dan properti termodinamika CAPE-OPEN eksternal sebagai Paket Properti di DWSIM. Integrasinya dilakukan secara transparan. Anda hanya perlu memetakan komponen dan fasa pada paket properti eksternal ke komponen dan fasa pada basis data internal DWSIM.




![](images/screens64/Snap0038.png)



###### Operasi Unit

Operasi Unit CAPE-OPEN dapat ditambahkan ke diagram alir DWSIM dan dihubungkan ke/dari aliran energi dan material seperti Operasi Unit DWSIM biasa. DWSIM juga mengimplementasikan antarmuka Reaksi CAPE-OPEN sehingga Anda dapat menggunakan Model Reaktor CAPE-OPEN bersama DWSIM dan mengelola reaksi Anda menggunakan Pengelola Reaksi (*Reactions Manager*) seperti biasa.




![](images/screens64/Snap0042.png)



###### Objek Pemantau Diagram Alir

DWSIM mendukung Objek Pemantau Diagram Alir (FMO) CAPE-OPEN, seperti Add-in WAR yang dibuat oleh William Barrett, USEPA:




![](images/screens64/Snap0043.png)



Paket Properti CAPE-OPEN, Operasi Unit CAPE-OPEN, Paket Properti DWSIM dan Operasi Unit DWSIM dapat bekerja bersama dalam kombinasi apa pun. Misalnya, Anda dapat menggunakan Paket Properti DWSIM sebagai penyedia termodinamika untuk Operasi Unit CAPE-OPEN, sama seperti Anda dapat menggunakan Paket Properti CAPE-OPEN sebagai penyedia termodinamika untuk Operasi Unit DWSIM.

#### Menggunakan komponen eksternal

##### Paket Properti

Untuk menggunakan Paket Properti CAPE-OPEN eksternal di DWSIM, tambahkan Paket Properti bertipe “CAPE-OPEN” ke diagram alir:




![](images/screens64/Snap0051.png)



Setelah itu, klik “Konfigurasi” (*Configure*) untuk menyiapkan paket properti Anda. Pada jendela yang muncul, pilih Thermo Server atau Property Package Manager, bergantung pada versi CAPE yang Anda pilih. Setelah memilih server, daftar Paket Properti yang tersedia untuk server/penyedia tersebut akan muncul dan dapat dipilih pada kotak kombo PP:




![](images/screens64/Snap0052.png)



Setelah memilih Paket Properti Anda, Anda dapat menyuntingnya dengan mengklik tombol “Sunting” (*Edit*). Jika paket tersebut baru saja dipilih atau Anda telah mengubah senyawa atau fasanya, Anda HARUS memetakan senyawa dan fasa ke padanannya di DWSIM pada tab “Pemetaan Senyawa/Komponen” (*Compound/Component Mapping*) dan “Pemetaan Fasa” (*Phase Mapping*):




![](images/screens64/Snap0053.png)






![](images/screens64/Snap0054.png)



**Perhatian:** Jika PP Anda mencantumkan “Keseluruhan” (*Overall*) atau “Campuran” (*Mixture*) sebagai suatu fasa, Anda tidak boleh mengaitkannya dengan fasa DWSIM mana pun. Jika sebuah fasa DWSIM tidak ada di PP, pilih “Disable” sebagai labelnya - JANGAN dibiarkan kosong! DWSIM dan PP CAPE-OPEN harus memiliki jumlah senyawa yang persis sama, meskipun sebagian di antaranya tidak digunakan oleh DWSIM atau oleh Paket Properti. Setelah langkah pemetaan senyawa dan fasa, klik “OK” dan Anda siap melanjutkan.

##### Operasi Unit

Untuk menambahkan Operasi Unit CAPE-OPEN ke diagram alir DWSIM, seret dan lepas ikon “CAPEOPEN Unit Operation” ke diagram alir. Sebuah jendela pemilihan akan muncul, tempat Anda memilih Operasi yang akan ditambahkan:




![](images/screens64/Snap0048.png)



Setelah Unit ditambahkan, unit tersebut bekerja dengan cara yang sama seperti Operasi Unit DWSIM. Anda dapat menyunting koneksinya ke Aliran Material dan Energi serta parameternya, dan mengakses jendela “Sunting” (*Edit*)-nya melalui Editor Properti.

**Perhatian:** Pengaturan “Paket Properti” pada Operasi Unit CAPE-OPEN tidak berpengaruh. Operasi Unit tersebut mengakses paket properti yang terhubung ke Aliran Material untuk melakukan perhitungan. Disarankan agar semua aliran yang terhubung ke sebuah UO CAPE-OPEN memiliki Paket Properti terkait yang sama untuk memastikan konsistensi hasil yang diperoleh setelah perhitungan diagram alir.

##### Objek Pemantau Diagram Alir

Add-in CAPE-OPEN dapat diakses melalui item menu “Plugins”:




![](images/screens64/Snap0050.png)



#### Fitur lainnya

##### Menggunakan DWSIM sebagai Pengelola Paket Properti CAPE-OPEN (Thermo 1.1) {#menggunakan-dwsim-sebagai-pengelola-paket-properti-cape-open-thermo-1.1}

Jika Anda meregistrasi tipe DWSIM selama proses instalasi, DWSIM akan mengekspos Paket Propertinya ke simulator yang sesuai dengan CAPE-OPEN melalui Antarmuka Thermo 1.1 (jika simulator Anda hanya sesuai dengan Thermo 1.0, DWSIM Thermo Server tidak dapat dipilih). Jendela konfigurasi memungkinkan Anda menambah/menghapus senyawa, mengonfigurasi pengaturan flash, mengatur bahasa GUI, serta menyunting parameter model dan parameter interaksi biner (BIP). Anda dapat mengunduh contoh Paket Properti DWSIM yang digunakan sebagai kalkulator properti dan kesetimbangan di COCO/COFE di SourceForge.




![](images/screens64/Snap0045.png)



##### Menggunakan Operasi Unit Skrip pada simulator yang sesuai dengan CAPE-OPEN

Jika Anda meregistrasi tipe DWSIM selama proses instalasi, Operasi Unit Kustom akan diekspos ke simulator yang sesuai dengan CAPE-OPEN sebagai “IronPython Script Unit Operation”. Anda dapat mengunduh contoh UO Skrip yang digunakan untuk memodelkan proses pemisahan membran sederhana di COCO/COFE di SourceForge.




![](images/screens64/Snap0056.png)






![](images/screens64/Snap0044.png)



