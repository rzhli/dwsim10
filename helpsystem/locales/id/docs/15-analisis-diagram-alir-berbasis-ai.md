# Analisis Diagram Alir Berbasis AI

DWSIM mengintegrasikan Asisten AI langsung ke dalam alur kerja simulasi pada beberapa titik penting. Selama Wisaya Simulasi Baru (*New Simulation Wizard*), Asisten secara otomatis merekomendasikan paket properti termodinamika yang paling sesuai berdasarkan senyawa yang dimodelkan.




![Rekomendasi AI untuk Paket Properti.](images/screens100/a2.png)

*Rekomendasi AI untuk Paket Properti.*



Pada diagram alir yang terbuka, tombol **Dapatkan Wawasan** (*Get Insights*) dan **Pecahkan Masalah** (*Troubleshoot*) pada bilah alat mengirimkan seluruh keadaan diagram alir ke Asisten dan menampilkan analisis terstruktur pada penampil Markdown; yang pertama berfokus pada peluang optimasi, yang kedua pada diagnosis masalah konvergensi atau konfigurasi.




![Wawasan AI untuk diagram alir saat ini.](images/screens100/a4.png)

*Wawasan AI untuk diagram alir saat ini.*



Kedua tindakan tersebut juga tersedia melalui klik kanan pada kanvas PFD untuk operasi unit individual. Selain itu, mengeklik kanan objek tertentu dan memilih **Dapatkan Wawasan** menghasilkan analisis terarah yang berfokus pada operasi unit atau aliran tersebut. Semua fitur ini memerlukan server Asisten DWSIM (*DWSIM Assistant*) berjalan dan setidaknya satu backend LLM telah dikonfigurasi.




![Wawasan AI untuk operasi unit saat ini.](images/screens100/14.png)

*Wawasan AI untuk operasi unit saat ini.*



