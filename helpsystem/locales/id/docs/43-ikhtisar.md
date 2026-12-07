# Ikhtisar

Alat **Kopling Reservoir** (*Reservoir Coupling*) menjalankan simulasi reservoir bersama dengan jaringan pengumpul dan pabrik proses dari flowsheet DWSIM. Reservoir diselesaikan oleh OPM Flow, simulator black-oil sumber terbuka dari inisiatif Open Porous Media, dari file model reservoir biasa, yang oleh para insinyur reservoir disebut deck (file `.DATA`). Permukaannya adalah flowsheet yang terbuka: sebuah **Jaringan Pipa** (*Pipe Network*) yang mengumpulkan sumur, diikuti oleh peralatan apa pun yang dimiliki simulasi.

Kedua model bertukar informasi satu kali pada setiap langkah laporan dari model reservoir:

1.  Reservoir menjalankan satu langkah laporan dengan batas tekanan kepala tubing (THP) pada setiap sumur produksi dan mengembalikan laju minyak, gas, dan air dari setiap sumur.

2.  Laju tersebut menjadi aliran komposisional pada setiap kepala sumur, flowsheet diselesaikan, dan **Jaringan Pipa** (*Pipe Network*) mengembalikan tekanan yang dibutuhkan setiap kepala sumur untuk menyalurkan produksinya.

3.  Tekanan tersebut, setelah di-under-relax, menjadi batas THP sumur pada langkah laporan berikutnya.

4.  Nilai yang dibaca dari flowsheet yang telah diselesaikan juga dapat dikirim ke reservoir untuk langkah berikutnya: laju injeksi, batas produksi suatu grup, atau gas lift yang tersedia bagi sumur.

Pertukaran ini bersifat eksplisit: masing-masing sisi melihat sisi lainnya dengan jeda satu langkah laporan. Langkah laporan yang pendek dan faktor relaksasi menjaga keduanya tetap konsisten.

Alat ini merupakan bagian dari edisi Patreon, untuk anggota Premium+. Alat ini adalah butir **Kopling Reservoir (OPM Flow)** (*Reservoir Coupling (OPM Flow)*) pada menu **Alat** (*Tools*) dari flowsheet, baik pada antarmuka Klasik maupun Lintas Platform.

#### Apa yang Diperlukan

Lingkungan Linux untuk OPM Flow:  
di Windows, simulator reservoir berjalan di dalam Windows Subsystem for Linux (WSL), yang harus dipasang dengan distribusi seperti Ubuntu. Di Linux, simulator berjalan secara langsung. OPM Flow tidak memiliki paket untuk macOS.

Python 3 di lingkungan tersebut:  
dengan modul `venv` (`sudo apt install python3 python3-venv` di Ubuntu).

OPM Flow:  
dipasang oleh alat itu sendiri, dari Python Package Index, ke dalam lingkungan Python tersendiri (sekitar 300 MB). OPM Flow adalah perangkat lunak bebas di bawah GPL dan tidak didistribusikan bersama DWSIM.

Model reservoir:  
yang setiap sumur produksi untuk dikopel memiliki batas THP dan tabel lift (`VFPPROD`) yang ditetapkan dalam `WCONPROD`.

Flowsheet:  
dengan Jaringan Pipa yang memiliki satu blok Source untuk setiap sumur produksi, masing-masing dihubungkan ke aliran material, serta dua aliran material yang memberikan komposisi minyak tangki penyimpanan dan gas separator.

