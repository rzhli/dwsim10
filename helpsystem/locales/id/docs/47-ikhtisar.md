# Ikhtisar

Alat **Analisis PVT** (*PVT Analysis*) membawa fluida reservoir dari laporan PVT laboratoriumnya ke model persamaan keadaan yang dapat digunakan oleh flowsheet dan simulator reservoir. Alat ini melakukan empat hal:

1.  Alat ini mengkarakterisasi fluida: fraksi berat dari komposisi yang dilaporkan (C7+ atau fraksi yang lebih belakang) dipecah menjadi fraksi bilangan karbon tunggal, setiap fraksi menerima properti kritis, dan fraksi-fraksi tersebut digabung menjadi beberapa pseudokomponen.

2.  Alat ini mensimulasikan percobaan dari laporan PVT dengan persamaan keadaan kubik: tekanan saturasi, ekspansi komposisi konstan, pembebasan diferensial, deplesi volume konstan, uji separator, dan uji pembengkakan, beserta viskositas minyak dan gas.

3.  Alat ini mencocokkan properti fraksi berat dengan data terukur melalui regresi, dan melaporkan seberapa baik data menentukan setiap variabel yang dicocokkan.

4.  Alat ini menghitung tekanan miscibility minimum fluida dengan gas injeksi.

5.  Alat ini mengirim fluida ke flowsheet (senyawa, paket properti, dan sebuah aliran) dan menuliskannya untuk simulator reservoir, sebagai model komposisional atau sebagai tabel black-oil.

Alat ini merupakan bagian dari edisi Patreon, untuk anggota Premium dan Premium+. Alat ini adalah butir **Analisis PVT** (*PVT Analysis*) pada menu **Alat** (*Tools*) dari flowsheet, baik pada antarmuka Klasik maupun Lintas Platform. Jendela ini dapat dibuka oleh siapa saja; **Jalankan** (*Run*), **Paskan** (*Fit*), **Kirim ke flowsheet** (*Send to flowsheet*), dan **Ekspor** (*Export*) meminta keanggotaan.

Alat ini memiliki perhitungan kesetimbangan fasa sendiri. Perhitungan tersebut tidak bergantung pada algoritma flash yang dipilih di flowsheet, dan alat ini tidak mengubahnya.

